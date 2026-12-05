using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Text;

namespace CG_Dashboard
{
    public partial class CourseEnrollmentReport : System.Web.UI.Page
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

                    // Load Courses
                    string courseQuery = "SELECT DISTINCT Course_NAME FROM Course_Enrollment WHERE Course_NAME IS NOT NULL ORDER BY Course_NAME";
                    SqlCommand courseCmd = new SqlCommand(courseQuery, conn);
                    SqlDataReader courseDr = courseCmd.ExecuteReader();
                    ddlCourseFilter.Items.Clear();
                    ddlCourseFilter.Items.Add(new ListItem("-- All Courses --", ""));
                    while (courseDr.Read())
                    {
                        ddlCourseFilter.Items.Add(new ListItem(courseDr["Course_NAME"].ToString(), courseDr["Course_NAME"].ToString()));
                    }
                    courseDr.Close();

                    // Load Ranks
                    string rankQuery = "SELECT DISTINCT RANK_RATE FROM Course_Enrollment WHERE RANK_RATE IS NOT NULL ORDER BY RANK_RATE";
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
                    string baseQuery = "SELECT DISTINCT BASE FROM Course_Enrollment WHERE BASE IS NOT NULL ORDER BY BASE";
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
                    query.Append(@"SELECT Enrollment_ID, Course_NAME, Course_Type, OFFICIAL_NO_Navy, FULL_NAME, RANK_RATE, 
                                  BASE, Station, Duration_From, Duration_To, Course_Duration_Days, Enrollment_Date, Status, 
                                  Created_By_Name, Cancel_Reason, Cancelled_By, Cancelled_Date
                                  FROM Course_Enrollment WHERE 1=1");

                    // Apply filters
                    if (!string.IsNullOrEmpty(ddlCourseFilter.SelectedValue))
                    {
                        query.Append(" AND Course_NAME = @courseName");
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
                    if (!string.IsNullOrEmpty(txtCourseStartFrom.Text))
                    {
                        query.Append(" AND Duration_From >= @courseStartFrom");
                    }
                    if (!string.IsNullOrEmpty(txtCourseStartTo.Text))
                    {
                        query.Append(" AND Duration_From <= @courseStartTo");
                    }

                    query.Append(" ORDER BY Enrollment_ID DESC");

                    SqlCommand cmd = new SqlCommand(query.ToString(), conn);

                    if (!string.IsNullOrEmpty(ddlCourseFilter.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@courseName", ddlCourseFilter.SelectedValue);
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
                    if (!string.IsNullOrEmpty(txtCourseStartFrom.Text))
                    {
                        cmd.Parameters.AddWithValue("@courseStartFrom", DateTime.Parse(txtCourseStartFrom.Text));
                    }
                    if (!string.IsNullOrEmpty(txtCourseStartTo.Text))
                    {
                        cmd.Parameters.AddWithValue("@courseStartTo", DateTime.Parse(txtCourseStartTo.Text));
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
            ddlCourseFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            ddlRankFilter.SelectedIndex = 0;
            ddlBaseFilter.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtCourseStartFrom.Text = "";
            txtCourseStartTo.Text = "";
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

                    string query = @"SELECT Enrollment_ID AS 'ID', Course_NAME AS 'Course Name', Course_Type AS 'Type',
                                  OFFICIAL_NO_Navy AS 'Official No', FULL_NAME AS 'Person Name', RANK_RATE AS 'Rank',
                                  BASE AS 'Base', Station AS 'Station', Duration_From AS 'Start Date', 
                                  Duration_To AS 'End Date', Course_Duration_Days AS 'Duration Days',
                                  Enrollment_Date AS 'Enrolled Date', Status AS 'Status', Created_By_Name AS 'Enrolled By'
                                  FROM Course_Enrollment ORDER BY Enrollment_ID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    conn.Close();

                    // Set response headers for Excel file
                    Response.Clear();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", "attachment;filename=CourseEnrollmentReport.xls");
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.ms-excel";

                    // Write HTML table for Excel
                    Response.Write("<html><head><meta charset='UTF-8'></head><body>");
                    Response.Write("<h2>Course Enrollment Report</h2>");
                    Response.Write("<p>Generated on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "</p>");
                    Response.Write("<table border='1' cellpadding='2' cellspacing='0' style='border-collapse:collapse;'>");

                    // Write headers
                    Response.Write("<tr>");
                    foreach (DataColumn col in dt.Columns)
                    {
                        Response.Write("<th style='background:#667eea;color:white;'>" + col.ColumnName + "</th>");
                    }
                    Response.Write("</tr>");

                    // Write data
                    foreach (DataRow row in dt.Rows)
                    {
                        Response.Write("<tr>");
                        foreach (DataColumn col in dt.Columns)
                        {
                            Response.Write("<td>" + row[col].ToString() + "</td>");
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