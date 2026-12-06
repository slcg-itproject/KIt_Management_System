using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class User_Activity_Log : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser())
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                BindActionTypes();
                LoadActivityLogs();
            }
        }

        private void BindActionTypes()
        {
            ddlActionType.Items.Clear();
            ddlActionType.Items.Add(new ListItem("All Actions", ""));
            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT DISTINCT ActionType FROM dbo.PermissionAuditLog WHERE ActionType IS NOT NULL AND LTRIM(RTRIM(ActionType)) <> '' ORDER BY ActionType", conn))
                {
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string val = Convert.ToString(rdr[0]);
                            ddlActionType.Items.Add(new ListItem(val, val));
                        }
                    }
                }
            }
            catch { }
        }

        private void LoadActivityLogs()
        {
            try
            {
                DateTime fromDate;
                DateTime toDate;
                bool hasFrom = DateTime.TryParse(txtFromDate.Text, out fromDate);
                bool hasTo = DateTime.TryParse(txtToDate.Text, out toDate);

                string q = (txtLogSearch.Text ?? "").Trim();
                string actionType = ddlActionType.SelectedValue;

                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    string sql = @"
                        SELECT TOP 500
                            AuditID,
                            PerformedDate,
                            ISNULL(NULLIF(LTRIM(RTRIM(PerformedBy)), ''), 'system') AS PerformedBy,
                            ISNULL(ActionType, '') AS ActionType,
                            ISNULL(TargetLoginID, '-') AS TargetLoginID,
                            ISNULL(PermissionDetails, '-') AS PermissionDetails,
                            ISNULL(PageUrl, '-') AS PageUrl
                        FROM dbo.PermissionAuditLog
                        WHERE 1=1";

                    if (hasFrom)
                    {
                        sql += " AND PerformedDate >= @fromDate";
                        cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                    }
                    if (hasTo)
                    {
                        sql += " AND PerformedDate < @toDate";
                        cmd.Parameters.AddWithValue("@toDate", toDate.Date.AddDays(1));
                    }
                    if (!string.IsNullOrWhiteSpace(actionType))
                    {
                        sql += " AND ActionType = @actionType";
                        cmd.Parameters.AddWithValue("@actionType", actionType);
                    }
                    if (!string.IsNullOrWhiteSpace(q))
                    {
                        sql += @" AND (TargetLoginID LIKE @q
                                       OR PerformedBy LIKE @q
                                       OR ActionType LIKE @q
                                       OR PermissionDetails LIKE @q
                                       OR PageUrl LIKE @q)";
                        cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                    }

                    sql += " ORDER BY PerformedDate DESC, AuditID DESC";
                    cmd.CommandText = sql;

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    gvActivityLog.DataSource = dt;
                    gvActivityLog.DataBind();

                    lblTotalLogs.Text = dt.Rows.Count == 1 ? "1 Record" : $"{dt.Rows.Count} Records";
                    pnlNoLogs.Visible = dt.Rows.Count == 0;
                    gvActivityLog.Visible = dt.Rows.Count > 0;
                }
            }
            catch
            {
                lblTotalLogs.Text = "0 Records";
                pnlNoLogs.Visible = true;
                gvActivityLog.Visible = false;
            }
        }

        protected void btnFilterLog_Click(object sender, EventArgs e)
        {
            LoadActivityLogs();
        }

        protected void btnResetLog_Click(object sender, EventArgs e)
        {
            txtLogSearch.Text = "";
            ddlActionType.SelectedIndex = 0;
            txtFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            LoadActivityLogs();
        }

        protected void gvActivityLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            string action = e.Row.Cells[2].Text ?? "";
            string lower = action.ToLowerInvariant();
            string cls = "badge-act-info";
            if (lower.Contains("login")) cls = "badge-act-login";
            else if (lower.Contains("logout")) cls = "badge-act-logout";
            else if (lower.Contains("approve") || lower.Contains("activate")) cls = "badge-act-approve";
            else if (lower.Contains("denied") || lower.Contains("reject") || lower.Contains("deactive") || lower.Contains("delete")) cls = "badge-act-danger";
            else if (lower.Contains("reset") || lower.Contains("suspend")) cls = "badge-act-warn";

            e.Row.Cells[2].Text = $"<span class='activity-badge {cls}'>{Server.HtmlEncode(action)}</span>";
        }
    }
}
