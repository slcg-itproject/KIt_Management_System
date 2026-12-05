using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class UniformHistory : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NIC_Number"] == null)
            {
                Response.Redirect("UserLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Default range: last 30 days
                txtFromDate.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                // Auto-run a search so the user sees data
                RunSearch();
            }
        }

        // ============================================================
        // SEARCH
        // ============================================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            RunSearch();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtOfficialNo.Text = "";
            txtName.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            ddlStatus.SelectedIndex = 0;

            pnlResults.Visible = false;
            pnlDetails.Visible = false;
            pnlPrint.Visible = false;
        }

        private void RunSearch()
        {
            try
            {
                string official = txtOfficialNo.Text.Trim();
                string name = txtName.Text.Trim();
                string fromDate = txtFromDate.Text.Trim();
                string toDate = txtToDate.Text.Trim();
                string status = ddlStatus.SelectedValue;

                // Build the WHERE clause
                var conditions = new List<string>();
                var parameters = new Dictionary<string, object>();

                if (!string.IsNullOrEmpty(official))
                {
                    conditions.Add(@"(ui.OfficialNo LIKE @Official 
                                   OR ui.NICNumber LIKE @Official 
                                   OR ui.FullName LIKE @Official)");
                    parameters["@Official"] = "%" + official + "%";
                }

                if (!string.IsNullOrEmpty(name))
                {
                    conditions.Add("ui.FullName LIKE @Name");
                    parameters["@Name"] = "%" + name + "%";
                }

                if (!string.IsNullOrEmpty(fromDate))
                {
                    DateTime fd;
                    if (DateTime.TryParse(fromDate, out fd))
                    {
                        conditions.Add("ui.IssueDate >= @FromDate");
                        parameters["@FromDate"] = fd;
                    }
                }

                if (!string.IsNullOrEmpty(toDate))
                {
                    DateTime td;
                    if (DateTime.TryParse(toDate, out td))
                    {
                        conditions.Add("ui.IssueDate < @ToDate");
                        parameters["@ToDate"] = td.AddDays(1);
                    }
                }

                if (!string.IsNullOrEmpty(status))
                {
                    conditions.Add("ui.IssueStatus = @Status");
                    parameters["@Status"] = status;
                }

                string whereClause = conditions.Count > 0
                    ? " WHERE " + string.Join(" AND ", conditions)
                    : "";

                string query = @"
                    SELECT 
                        ui.IssueReferenceID,
                        ui.RequestID,
                        ui.OfficialNo,
                        ui.NICNumber,
                        ui.FullName,
                        ui.RankRate,
                        ui.[Base],
                        ui.Station,
                        ui.IssueDate,
                        ui.IssueStatus,
                        COUNT(uii.IssueItemID) AS TotalItems,
                        ISNULL(SUM(uii.TotalPrice), 0) AS TotalAmount
                    FROM Uniform_Issue ui
                    LEFT JOIN Uniform_Issue_Items uii ON ui.IssueReferenceID = uii.IssueReferenceID
                    " + whereClause + @"
                    GROUP BY ui.IssueReferenceID, ui.RequestID, ui.OfficialNo, ui.NICNumber,
                             ui.FullName, ui.RankRate, ui.[Base], ui.Station, ui.IssueDate, ui.IssueStatus
                    ORDER BY ui.IssueDate DESC";

                DataTable dt = GetData(query, parameters);

                gvHistory.DataSource = dt;
                gvHistory.DataBind();
                resultCount.InnerText = dt.Rows.Count.ToString();

                pnlResults.Visible = true;
                pnlDetails.Visible = false;
                pnlPrint.Visible = false;

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("No records found for the specified criteria.", "info");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error searching: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        protected void gvHistory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvHistory.PageIndex = e.NewPageIndex;
            RunSearch();
        }

        protected void gvHistory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;
                string selectedId = ViewState["SelectedIssueRef"] as string;
                if (!string.IsNullOrEmpty(selectedId) &&
                    drv["IssueReferenceID"].ToString() == selectedId)
                {
                    e.Row.CssClass = "selected-row";
                }
            }
        }

        // ============================================================
        // SELECT RECORD → load details + load print area
        // ============================================================
        protected void gvHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRecord")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string issueRef = gvHistory.DataKeys[index].Value.ToString();
                ViewState["SelectedIssueRef"] = issueRef;

                LoadDetails(issueRef);
                LoadPrintArea(issueRef);

                pnlDetails.Visible = true;
                pnlPrint.Visible = true;
            }
        }

        private void LoadDetails(string issueRef)
        {
            try
            {
                string hdrQ = @"
                    SELECT 
                        ui.IssueReferenceID, ui.RequestID, ui.OfficialNo, ui.NICNumber,
                        ui.FullName, ui.RankRate, ui.[Base], ui.Station, ui.IssueDate,
                        ui.ConfirmedDate, ui.IssueStatus,
                        ui.IssuedByName, ui.ConfirmedByName,
                        ur.DivisionalOfficerName, ur.SubjectClerk_Name, ur.KITOIC_Name
                    FROM Uniform_Issue ui
                    LEFT JOIN Uniform_Request ur ON ui.RequestID = ur.RequestID
                    WHERE ui.IssueReferenceID = @IssueRef";
                DataTable dt = GetData(hdrQ, new Dictionary<string, object> { { "@IssueRef", issueRef } });

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("Issue record not found.", "danger");
                    return;
                }

                DataRow r = dt.Rows[0];
                lblIssueRef.Text = r["IssueReferenceID"].ToString();
                lblRequestID.Text = r["RequestID"].ToString();
                lblIssueDate.Text = r["IssueDate"] != DBNull.Value
                    ? Convert.ToDateTime(r["IssueDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "-";
                lblConfirmedDate.Text = r["ConfirmedDate"] != DBNull.Value
                    ? Convert.ToDateTime(r["ConfirmedDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "-";
                lblStatus.Text = r["IssueStatus"].ToString();
                lblStatus.CssClass = "status-badge badge-" + r["IssueStatus"].ToString().Replace(" ", "").Replace("_", "");

                lblOfficialNo.Text = r["OfficialNo"].ToString();
                lblNIC.Text = r["NICNumber"].ToString();
                lblFullName.Text = r["FullName"].ToString();
                lblRank.Text = r["RankRate"].ToString();
                lblBase.Text = r["Base"].ToString();
                lblStation.Text = r["Station"].ToString();
                lblDO.Text = r["DivisionalOfficerName"].ToString();
                lblClerk.Text = r["SubjectClerk_Name"].ToString();
                lblKIT.Text = r["KITOIC_Name"].ToString();

                // Load items
                string itemsQ = @"
                    SELECT 
                        i.ItemCode, i.ItemName,
                        ri.RequestedQuantity,
                        ISNULL(ri.DO_RecommendedQuantity, 0) AS DO_RecommendedQuantity,
                        ISNULL(ri.KIT_ApprovedQuantity, 0)   AS KIT_ApprovedQuantity,
                        ISNULL(ri.FinalIssuedQuantity, 0)    AS FinalIssuedQuantity,
                        i.IssuedQuantity,
                        i.UnitPrice,
                        i.TotalPrice,
                        (i.UnitPrice * i.IssuedQuantity)     AS LineTotal,
                        ISNULL(ri.Status, i.IssueStatus)     AS Status
                    FROM Uniform_Issue_Items i
                    LEFT JOIN Uniform_Request_Items ri ON ri.RequestID = i.IssueReferenceID  -- placeholder
                    WHERE i.IssueReferenceID = @IssueRef
                    ORDER BY i.ItemName";

                // Fix the join — Request_Items relates by RequestID, not IssueReferenceID
                itemsQ = @"
                    SELECT 
                        i.ItemCode, i.ItemName,
                        ISNULL(ri.RequestedQuantity, 0)         AS RequestedQuantity,
                        ISNULL(ri.DO_RecommendedQuantity, 0)    AS DO_RecommendedQuantity,
                        ISNULL(ri.KIT_ApprovedQuantity, 0)      AS KIT_ApprovedQuantity,
                        ISNULL(ri.FinalIssuedQuantity, 0)       AS FinalIssuedQuantity,
                        i.IssuedQuantity,
                        i.UnitPrice,
                        i.TotalPrice,
                        (i.UnitPrice * i.IssuedQuantity)        AS LineTotal,
                        ISNULL(ri.Status, ui2.IssueStatus)      AS Status
                    FROM Uniform_Issue_Items i
                    INNER JOIN Uniform_Issue ui2 ON i.IssueReferenceID = ui2.IssueReferenceID
                    LEFT JOIN Uniform_Request_Items ri 
                        ON ri.RequestID = ui2.RequestID 
                        AND ri.SizeID = i.SizeID
                    WHERE i.IssueReferenceID = @IssueRef
                    ORDER BY i.ItemName";

                DataTable dtItems = GetData(itemsQ, new Dictionary<string, object> { { "@IssueRef", issueRef } });
                gvDetailItems.DataSource = dtItems;
                gvDetailItems.DataBind();

                pnlDetails.Visible = true;
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // ============================================================
        // PRINT AREA
        // ============================================================
        private void LoadPrintArea(string issueRef)
        {
            try
            {
                string q = @"
                    SELECT 
                        ui.IssueReferenceID, ui.RequestID, ui.NICNumber, ui.FullName, ui.RankRate,
                        ui.[Base], ui.Station, ui.IssueDate, ui.ConfirmedDate, ui.IssuedByName,
                        ur.DivisionalOfficerName, ur.SubjectClerk_Name, ur.KITOIC_Name
                    FROM Uniform_Issue ui
                    INNER JOIN Uniform_Request ur ON ui.RequestID = ur.RequestID
                    WHERE ui.IssueReferenceID = @IssueRef";
                DataTable dt = GetData(q, new Dictionary<string, object> { { "@IssueRef", issueRef } });
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                lblPrintIssueRef.Text = r["IssueReferenceID"].ToString();
                lblPrintRequestID.Text = r["RequestID"].ToString();
                lblPrintIssueDate.Text = r["IssueDate"] != DBNull.Value
                    ? Convert.ToDateTime(r["IssueDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "-";
                lblPrintApprovedDate.Text = r["ConfirmedDate"] != DBNull.Value
                    ? Convert.ToDateTime(r["ConfirmedDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "-";
                lblPrintFullName.Text = r["FullName"].ToString();
                lblPrintNIC.Text = r["NICNumber"].ToString();
                lblPrintRank.Text = r["RankRate"].ToString();
                lblPrintBase.Text = r["Base"].ToString();
                lblPrintStation.Text = r["Station"].ToString();
                lblPrintDO.Text = r["DivisionalOfficerName"].ToString();
                lblPrintClerk.Text = r["SubjectClerk_Name"].ToString();
                lblPrintKIT.Text = r["KITOIC_Name"].ToString();

                string itemsQ = @"
                    SELECT ItemCode, ItemName, IssuedQuantity, UnitPrice, TotalPrice
                    FROM Uniform_Issue_Items
                    WHERE IssueReferenceID = @IssueRef AND IssuedQuantity > 0
                    ORDER BY ItemName";
                DataTable dtItems = GetData(itemsQ, new Dictionary<string, object> { { "@IssueRef", issueRef } });
                gvPrintItems.DataSource = dtItems;
                gvPrintItems.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadPrintArea: " + ex.Message);
            }
        }

        // ============================================================
        // HELPERS
        // ============================================================
        private DataTable GetData(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strcon))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }

        private void ShowMessage(string msg, string type)
        {
            lblMessage.Text = msg;
            pnlMessage.CssClass = "alert alert-" + type + " alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}