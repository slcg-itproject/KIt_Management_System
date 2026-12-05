using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Text;

namespace CG_Dashboard
{
    public partial class ConferenceEnrollmentReport : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["NIC_Number"] == null || string.IsNullOrEmpty(Session["NIC_Number"].ToString()))
                {
                    Response.Redirect("UserLogin.aspx");
                    return;
                }

                LoadFilters();
                LoadReport();
                litReportDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        private void LoadFilters()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load Conferences
                    string conferenceQuery = "SELECT DISTINCT Conference_NAME FROM Conference_Enrollment WHERE Conference_NAME IS NOT NULL ORDER BY Conference_NAME";
                    SqlCommand conferenceCmd = new SqlCommand(conferenceQuery, conn);
                    SqlDataReader conferenceDr = conferenceCmd.ExecuteReader();
                    ddlConferenceFilter.Items.Clear();
                    ddlConferenceFilter.Items.Add(new ListItem("-- All Conferences --", ""));
                    while (conferenceDr.Read())
                    {
                        ddlConferenceFilter.Items.Add(new ListItem(conferenceDr["Conference_NAME"].ToString(), conferenceDr["Conference_NAME"].ToString()));
                    }
                    conferenceDr.Close();

                    // Load Ranks
                    string rankQuery = "SELECT DISTINCT RANK_RATE FROM Conference_Enrollment WHERE RANK_RATE IS NOT NULL ORDER BY RANK_RATE";
                    SqlCommand rankCmd = new SqlCommand(rankQuery, conn);
                    SqlDataReader rankDr = rankCmd.ExecuteReader();
                    ddlRankFilter.Items.Clear();
                    ddlRankFilter.Items.Add(new ListItem("-- All Ranks --", ""));
                    while (rankDr.Read())
                    {
                        ddlRankFilter.Items.Add(new ListItem(rankDr["RANK_RATE"].ToString(), rankDr["RANK_RATE"].ToString()));
                    }
                    rankDr.Close();

                    // Load Bases
                    string baseQuery = "SELECT DISTINCT BASE FROM Conference_Enrollment WHERE BASE IS NOT NULL ORDER BY BASE";
                    SqlCommand baseCmd = new SqlCommand(baseQuery, conn);
                    SqlDataReader baseDr = baseCmd.ExecuteReader();
                    ddlBaseFilter.Items.Clear();
                    ddlBaseFilter.Items.Add(new ListItem("-- All Bases --", ""));
                    while (baseDr.Read())
                    {
                        ddlBaseFilter.Items.Add(new ListItem(baseDr["BASE"].ToString(), baseDr["BASE"].ToString()));
                    }
                    baseDr.Close();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading filters: " + ex.Message, "danger");
            }
        }

        private void LoadReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    StringBuilder query = new StringBuilder();
                    query.Append(@"SELECT Enrollment_ID, Conference_NAME, Conference_Type, OFFICIAL_NO_Navy, FULL_NAME, RANK_RATE, 
                                  BASE, Station, Duration_From, Duration_To, Conference_Duration_Days, Enrollment_Date, Status, 
                                  Created_By_Name, Cancel_Reason, Cancelled_By, Cancelled_Date
                                  FROM Conference_Enrollment WHERE 1=1");

                    // Apply filters
                    if (!string.IsNullOrEmpty(ddlConferenceFilter.SelectedValue))
                    {
                        query.Append(" AND Conference_NAME = @conferenceName");
                    }
                    if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                    {
                        query.Append(" AND Status = @status");
                    }
                    if (!string.IsNullOrEmpty(ddlRankFilter.SelectedValue))
                    {
                        query.Append(" AND RANK_RATE = @rank");
                    }
                    if (!string.IsNullOrEmpty(ddlBaseFilter.SelectedValue))
                    {
                        query.Append(" AND BASE = @base");
                    }
                    if (!string.IsNullOrEmpty(txtFromDate.Text))
                    {
                        query.Append(" AND Enrollment_Date >= @fromDate");
                    }
                    if (!string.IsNullOrEmpty(txtToDate.Text))
                    {
                        query.Append(" AND Enrollment_Date <= @toDate");
                    }
                    if (!string.IsNullOrEmpty(txtConferenceStartFrom.Text))
                    {
                        query.Append(" AND Duration_From >= @conferenceStartFrom");
                    }
                    if (!string.IsNullOrEmpty(txtConferenceStartTo.Text))
                    {
                        query.Append(" AND Duration_From <= @conferenceStartTo");
                    }

                    query.Append(" ORDER BY Enrollment_ID DESC");

                    SqlCommand cmd = new SqlCommand(query.ToString(), conn);

                    if (!string.IsNullOrEmpty(ddlConferenceFilter.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@conferenceName", ddlConferenceFilter.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@status", ddlStatusFilter.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(ddlRankFilter.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@rank", ddlRankFilter.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(ddlBaseFilter.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@base", ddlBaseFilter.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(txtFromDate.Text))
                    {
                        cmd.Parameters.AddWithValue("@fromDate", DateTime.Parse(txtFromDate.Text));
                    }
                    if (!string.IsNullOrEmpty(txtToDate.Text))
                    {
                        cmd.Parameters.AddWithValue("@toDate", DateTime.Parse(txtToDate.Text).AddDays(1));
                    }
                    if (!string.IsNullOrEmpty(txtConferenceStartFrom.Text))
                    {
                        cmd.Parameters.AddWithValue("@conferenceStartFrom", DateTime.Parse(txtConferenceStartFrom.Text));
                    }
                    if (!string.IsNullOrEmpty(txtConferenceStartTo.Text))
                    {
                        cmd.Parameters.AddWithValue("@conferenceStartTo", DateTime.Parse(txtConferenceStartTo.Text));
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvEnrollments.DataSource = dt;
                    gvEnrollments.DataBind();

                    // Calculate summary statistics
                    int totalEnrollments = dt.Rows.Count;
                    int activeEnrollments = dt.Select("Status = 'Enrolled'").Length;
                    int cancelledEnrollments = dt.Select("Status = 'Cancelled'").Length;

                    // Count unique personnel
                    DataView dv = new DataView(dt);
                    DataTable distinctDt = dv.ToTable(true, "OFFICIAL_NO_Navy");
                    int uniquePersonnel = distinctDt.Rows.Count;

                    litTotalEnrollments.Text = totalEnrollments.ToString("N0");
                    litActiveEnrollments.Text = activeEnrollments.ToString("N0");
                    litCancelledEnrollments.Text = cancelledEnrollments.ToString("N0");
                    litUniquePersonnel.Text = uniquePersonnel.ToString("N0");

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading report: " + ex.Message, "danger");
            }
        }

        protected void gvEnrollments_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                if (lblStatus != null)
                {
                    string status = lblStatus.Text;
                    if (status == "Enrolled")
                    {
                        lblStatus.CssClass = "badge-enrolled";
                        lblStatus.Text = "✅ Enrolled";
                    }
                    else
                    {
                        lblStatus.CssClass = "badge-cancelled";
                        lblStatus.Text = "❌ Cancelled";
                    }
                }
            }
        }

        protected void gvEnrollments_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvEnrollments.PageIndex = e.NewPageIndex;
            LoadReport();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadReport();
            ShowMessage("Report refreshed successfully!", "success");
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlConferenceFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            ddlRankFilter.SelectedIndex = 0;
            ddlBaseFilter.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtConferenceStartFrom.Text = "";
            txtConferenceStartTo.Text = "";
            LoadReport();
            ShowMessage("All filters have been reset", "info");
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT Enrollment_ID AS 'ID', Conference_NAME AS 'Conference Name', Conference_Type AS 'Type',
                                  OFFICIAL_NO_Navy AS 'Official No', FULL_NAME AS 'Person Name', RANK_RATE AS 'Rank',
                                  BASE AS 'Base', Station AS 'Station', Duration_From AS 'Start Date', 
                                  Duration_To AS 'End Date', Conference_Duration_Days AS 'Duration Days',
                                  Enrollment_Date AS 'Enrolled Date', Status AS 'Status', Created_By_Name AS 'Enrolled By'
                                  FROM Conference_Enrollment ORDER BY Enrollment_ID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    conn.Close();

                    // Set response headers for Excel file
                    Response.Clear();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", "attachment;filename=ConferenceEnrollmentReport.xls");
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.ms-excel";

                    // Write HTML table for Excel
                    Response.Write("<html><head><meta charset='UTF-8'></head><body>");
                    Response.Write("<h2>Conference Enrollment Report</h2>");
                    Response.Write("<p>Generated on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "</p>");
                    Response.Write("<table border='1' cellpadding='2' cellspacing='0' style='border-collapse:collapse;'>");

                    // Write headers
                    Response.Write("<tr>");
                    foreach (DataColumn col in dt.Columns)
                    {
                        Response.Write("<th style='background:#f5576c;color:white;'>" + col.ColumnName + "</th>");
                    }
                    Response.Write("</tr>");

                    // Write data
                    foreach (DataRow row in dt.Rows)
                    {
                        Response.Write("<tr>");
                        foreach (DataColumn col in dt.Columns)
                        {
                            Response.Write("也具有" + row[col].ToString() + "也具有");
                        }
                        Response.Write("</tr>");
                    }
                    Response.Write("</table>");
                    Response.Write("<p><i>Report generated from CG Dashboard System</i></p>");
                    Response.Write("</body></html>");
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting to Excel: " + ex.Message, "danger");
            }
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            switch (type)
            {
                case "success":
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    break;
                case "danger":
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    break;
                case "warning":
                    lblMessage.ForeColor = System.Drawing.Color.Orange;
                    break;
                default:
                    lblMessage.ForeColor = System.Drawing.Color.Blue;
                    break;
            }
        }
    }
}