using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class CourseEnrollment : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["NIC_Number"] == null || string.IsNullOrEmpty(Session["NIC_Number"].ToString()))
                {
                    ShowMessage("Please login to access this page", "danger");
                    return;
                }

                LoadCourses();
                LoadEnrollments();
            }
        }

        private void LoadCourses()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Course_ID, Course_NAME, Course_Type, Duration_From, Duration_To, Course_Location FROM Course_Register ORDER BY Course_NAME";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    ddlCourseName.Items.Clear();
                    ddlCourseName.Items.Add(new ListItem("-- Select Course --", ""));

                    while (dr.Read())
                    {
                        ListItem item = new ListItem();
                        item.Text = dr["Course_NAME"].ToString();
                        item.Value = dr["Course_ID"].ToString();
                        ddlCourseName.Items.Add(item);
                    }
                    dr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading courses: " + ex.Message, "danger");
            }
        }

        protected void ddlCourseName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlCourseName.SelectedValue))
            {
                LoadCourseDetails(Convert.ToInt32(ddlCourseName.SelectedValue));
            }
            else
            {
                ClearCourseDetails();
            }
        }

        private void LoadCourseDetails(int courseId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Course_ID, Course_NAME, Course_Type, Duration_From, Duration_To, Course_Location FROM Course_Register WHERE Course_ID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", courseId);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        hfCourseID.Value = dr["Course_ID"].ToString();
                        txtCourseType.Text = dr["Course_Type"].ToString();
                        txtCourseLocation.Text = dr["Course_Location"].ToString();

                        DateTime fromDate = Convert.ToDateTime(dr["Duration_From"]);
                        DateTime toDate = Convert.ToDateTime(dr["Duration_To"]);

                        txtDurationFrom.Text = fromDate.ToString("yyyy-MM-dd");
                        txtDurationTo.Text = toDate.ToString("yyyy-MM-dd");

                        // Calculate duration in days
                        int durationDays = (toDate - fromDate).Days + 1;
                        txtDurationDays.Text = durationDays.ToString() + " days";
                    }
                    dr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading course details: " + ex.Message, "danger");
            }
        }

        private void ClearCourseDetails()
        {
            hfCourseID.Value = "0";
            txtCourseType.Text = "";
            txtCourseLocation.Text = "";
            txtDurationFrom.Text = "";
            txtDurationTo.Text = "";
            txtDurationDays.Text = "";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SearchPerson();
        }

        private void SearchPerson()
        {
            string searchOfficialNo = txtSearchOfficialNo.Text.Trim();
            string searchNIC = txtSearchNIC.Text.Trim();
            string searchIDType = txtSearchIDType.Text.Trim();
            string searchIDNumber = txtSearchIDNumber.Text.Trim();

            if (string.IsNullOrEmpty(searchOfficialNo) && string.IsNullOrEmpty(searchNIC) &&
                (string.IsNullOrEmpty(searchIDType) || string.IsNullOrEmpty(searchIDNumber)))
            {
                ShowMessage("Please enter at least one search criteria", "warning");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(PCGHRMS))
                {
                    conn.Open();
                    string query = "SELECT TOP 1 * FROM SLCG_Person WHERE 1=1";

                    if (!string.IsNullOrEmpty(searchOfficialNo))
                        query += " AND OFFICIAL_NO_Navy = @officialNo";
                    if (!string.IsNullOrEmpty(searchNIC))
                        query += " AND NATIONAL_ID = @nic";
                    if (!string.IsNullOrEmpty(searchIDType) && !string.IsNullOrEmpty(searchIDNumber))
                        query += " AND SLCG_ID_TYPE = @idType AND OCGN_SLCG_number = @idNumber";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (!string.IsNullOrEmpty(searchOfficialNo))
                        cmd.Parameters.AddWithValue("@officialNo", searchOfficialNo);
                    if (!string.IsNullOrEmpty(searchNIC))
                        cmd.Parameters.AddWithValue("@nic", searchNIC);
                    if (!string.IsNullOrEmpty(searchIDType) && !string.IsNullOrEmpty(searchIDNumber))
                    {
                        cmd.Parameters.AddWithValue("@idType", searchIDType);
                        cmd.Parameters.AddWithValue("@idNumber", searchIDNumber);
                    }

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // Load person details
                        txtOfficialNo.Text = dr["OFFICIAL_NO_Navy"].ToString();
                        txtNationalID.Text = dr["NATIONAL_ID"].ToString();
                        txtSLCGIDType.Text = dr["SLCG_ID_TYPE"].ToString();
                        txtOCGNNumber.Text = dr["OCGN_SLCG_number"].ToString();
                        txtNameInitial.Text = dr["NAME_initial"].ToString();
                        txtNameSurname.Text = dr["NAME_surname"].ToString();

                        string fullName = (txtNameInitial.Text + " " + txtNameSurname.Text).Trim();
                        txtFullName.Text = fullName;

                        txtRankRate.Text = dr["RANK_RATE"].ToString();
                        txtBase.Text = dr["BASE"].ToString();
                        txtStation.Text = dr["Station"].ToString();

                        if (dr["DATE_OF_ENLISTMENT"] != DBNull.Value)
                            txtDateOfEnlistment.Text = Convert.ToDateTime(dr["DATE_OF_ENLISTMENT"]).ToString("yyyy-MM-dd");
                        if (dr["DATE_OF_JOIN_SLCG"] != DBNull.Value)
                            txtDateOfJoin.Text = Convert.ToDateTime(dr["DATE_OF_JOIN_SLCG"]).ToString("yyyy-MM-dd");
                        if (dr["Seniority_Date"] != DBNull.Value)
                            txtSeniorityDate.Text = Convert.ToDateTime(dr["Seniority_Date"]).ToString("yyyy-MM-dd");

                        // Store official no for enrollment
                        hfOfficialNo.Value = dr["OFFICIAL_NO_Navy"].ToString();

                        // Load photo if exists
                        if (dr["HRMS_PHOTO"] != DBNull.Value)
                        {
                            byte[] imageData = (byte[])dr["HRMS_PHOTO"];
                            string base64String = Convert.ToBase64String(imageData);
                            imgPersonPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                        }
                        else
                        {
                            imgPersonPhoto.ImageUrl = "~/images/no-image.png";
                        }

                        personDetailsDiv.Visible = true;
                        ShowMessage("Person found successfully!", "success");
                    }
                    else
                    {
                        personDetailsDiv.Visible = false;
                        ShowMessage("No person found with the given criteria", "warning");
                    }
                    dr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error searching person: " + ex.Message, "danger");
            }
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchOfficialNo.Text = "";
            txtSearchNIC.Text = "";
            txtSearchIDType.Text = "";
            txtSearchIDNumber.Text = "";
            personDetailsDiv.Visible = false;
            hfOfficialNo.Value = "";
        }

        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["NIC_Number"] == null || string.IsNullOrEmpty(Session["NIC_Number"].ToString()))
            {
                ShowMessage("Please login to enroll", "danger");
                return;
            }

            if (string.IsNullOrEmpty(ddlCourseName.SelectedValue))
            {
                ShowMessage("Please select a course", "danger");
                return;
            }

            if (string.IsNullOrEmpty(hfOfficialNo.Value))
            {
                ShowMessage("Please search and select a person first", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if already enrolled in this course
                    string checkQuery = "SELECT COUNT(*) FROM Course_Enrollment WHERE Course_ID = @courseId AND OFFICIAL_NO_Navy = @officialNo AND Status = 'Enrolled'";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@courseId", Convert.ToInt32(ddlCourseName.SelectedValue));
                    checkCmd.Parameters.AddWithValue("@officialNo", hfOfficialNo.Value);
                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existingCount > 0)
                    {
                        ShowMessage("This person is already enrolled in this course!", "danger");
                        conn.Close();
                        return;
                    }

                    // Calculate duration days
                    DateTime fromDate = DateTime.Parse(txtDurationFrom.Text);
                    DateTime toDate = DateTime.Parse(txtDurationTo.Text);
                    int durationDays = (toDate - fromDate).Days + 1;

                    // Get session values from masterpage
                    string createdByNIC = Session["NIC_Number"]?.ToString() ?? "Unknown";
                    string createdByName = Session["Name_with_Initials"]?.ToString() ?? "Unknown";

                    // Insert enrollment with captured duration and session values
                    string query = @"INSERT INTO Course_Enrollment 
                                   (Course_ID, Course_NAME, Course_Type, Duration_From, Duration_To, Course_Location, Course_Duration_Days,
                                    OFFICIAL_NO_Navy, NATIONAL_ID, SLCG_ID_TYPE, OCGN_SLCG_number,
                                    NAME_initial, NAME_surname, FULL_NAME, RANK_RATE, BASE, Station,
                                    DATE_OF_ENLISTMENT, DATE_OF_JOIN_SLCG, Seniority_Date, Remarks, Status, 
                                    Created_By, Created_By_Name)
                                   VALUES 
                                   (@courseId, @courseName, @courseType, @durationFrom, @durationTo, @courseLocation, @durationDays,
                                    @officialNo, @nationalId, @slcgIdType, @ocgnNumber,
                                    @nameInitial, @nameSurname, @fullName, @rankRate, @base, @station,
                                    @dateOfEnlistment, @dateOfJoin, @seniorityDate, @remarks, 'Enrolled', 
                                    @createdBy, @createdByName)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@courseId", Convert.ToInt32(ddlCourseName.SelectedValue));
                    cmd.Parameters.AddWithValue("@courseName", ddlCourseName.SelectedItem.Text);
                    cmd.Parameters.AddWithValue("@courseType", txtCourseType.Text);
                    cmd.Parameters.AddWithValue("@durationFrom", fromDate);
                    cmd.Parameters.AddWithValue("@durationTo", toDate);
                    cmd.Parameters.AddWithValue("@courseLocation", txtCourseLocation.Text);
                    cmd.Parameters.AddWithValue("@durationDays", durationDays);
                    cmd.Parameters.AddWithValue("@officialNo", txtOfficialNo.Text);
                    cmd.Parameters.AddWithValue("@nationalId", txtNationalID.Text);
                    cmd.Parameters.AddWithValue("@slcgIdType", txtSLCGIDType.Text);
                    cmd.Parameters.AddWithValue("@ocgnNumber", txtOCGNNumber.Text);
                    cmd.Parameters.AddWithValue("@nameInitial", txtNameInitial.Text);
                    cmd.Parameters.AddWithValue("@nameSurname", txtNameSurname.Text);
                    cmd.Parameters.AddWithValue("@fullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@rankRate", txtRankRate.Text);
                    cmd.Parameters.AddWithValue("@base", txtBase.Text);
                    cmd.Parameters.AddWithValue("@station", txtStation.Text);

                    cmd.Parameters.AddWithValue("@dateOfEnlistment", string.IsNullOrEmpty(txtDateOfEnlistment.Text) ? (object)DBNull.Value : DateTime.Parse(txtDateOfEnlistment.Text));
                    cmd.Parameters.AddWithValue("@dateOfJoin", string.IsNullOrEmpty(txtDateOfJoin.Text) ? (object)DBNull.Value : DateTime.Parse(txtDateOfJoin.Text));
                    cmd.Parameters.AddWithValue("@seniorityDate", string.IsNullOrEmpty(txtSeniorityDate.Text) ? (object)DBNull.Value : DateTime.Parse(txtSeniorityDate.Text));
                    cmd.Parameters.AddWithValue("@remarks", string.IsNullOrEmpty(txtRemarks.Text) ? "" : txtRemarks.Text);
                    cmd.Parameters.AddWithValue("@createdBy", createdByNIC);
                    cmd.Parameters.AddWithValue("@createdByName", createdByName);

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("✅ Person enrolled successfully to the course!", "success");
                        LoadEnrollments();
                        btnReset_Click(sender, e);
                    }
                    else
                    {
                        ShowMessage("❌ Failed to enroll person", "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private void LoadEnrollments()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT Enrollment_ID, Course_NAME, OFFICIAL_NO_Navy, FULL_NAME, RANK_RATE, 
                                    Duration_From, Duration_To, Enrollment_Date, Status, Created_By, Created_By_Name
                                    FROM Course_Enrollment 
                                    ORDER BY Enrollment_ID DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvEnrollments.DataSource = dt;
                    gvEnrollments.DataBind();
                    litTotalEnrollments.Text = dt.Rows.Count.ToString();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading enrollments: " + ex.Message, "danger");
            }
        }

        protected void gvEnrollments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CancelEnrollment")
            {
                // This is handled by the OnClientClick which calls SweetAlert
                // The actual cancellation is done via btnConfirmCancel_Click
            }
            else if (e.CommandName == "ViewDetails")
            {
                int enrollmentId = Convert.ToInt32(e.CommandArgument);
                LoadEnrollmentDetails(enrollmentId);
            }
        }

        protected void btnConfirmCancel_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hfCancelEnrollmentId.Value))
            {
                CancelEnrollment(Convert.ToInt32(hfCancelEnrollmentId.Value), hfCancelReason.Value);
                hfCancelEnrollmentId.Value = "0";
                hfCancelReason.Value = "";
            }
        }

        private void CancelEnrollment(int enrollmentId, string reason)
        {
            // Check if user is logged in and is Admin
            if (Session["User_type"] == null || Session["User_type"].ToString() != "Admin")
            {
                ShowMessage("Only Administrators can cancel enrollments", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Course_Enrollment 
                                   SET Status = 'Cancelled', 
                                       Cancel_Reason = @reason, 
                                       Cancelled_By = @cancelledBy, 
                                       Cancelled_Date = GETDATE() 
                                   WHERE Enrollment_ID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", enrollmentId);
                    cmd.Parameters.AddWithValue("@reason", reason);
                    cmd.Parameters.AddWithValue("@cancelledBy", Session["NIC_Number"]?.ToString() ?? "Unknown");
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("Enrollment cancelled successfully!", "success");
                        LoadEnrollments();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error cancelling enrollment: " + ex.Message, "danger");
            }
        }

        private void LoadEnrollmentDetails(int enrollmentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT Enrollment_ID, Course_NAME, OFFICIAL_NO_Navy, FULL_NAME, RANK_RATE, 
                                    Duration_From, Duration_To, Enrollment_Date, Status, Created_By, Created_By_Name
                                    FROM Course_Enrollment WHERE Enrollment_ID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", enrollmentId);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        string enrollmentIdVal = dr["Enrollment_ID"].ToString();
                        string courseName = dr["Course_NAME"].ToString();
                        string officialNo = dr["OFFICIAL_NO_Navy"].ToString();
                        string personName = dr["FULL_NAME"].ToString();
                        string rank = dr["RANK_RATE"].ToString();
                        string durationFrom = Convert.ToDateTime(dr["Duration_From"]).ToString("dddd, MMMM dd, yyyy");
                        string durationTo = Convert.ToDateTime(dr["Duration_To"]).ToString("dddd, MMMM dd, yyyy");
                        string status = dr["Status"].ToString();
                        string enrolledDate = Convert.ToDateTime(dr["Enrollment_Date"]).ToString("dddd, MMMM dd, yyyy");
                        string createdBy = dr["Created_By"].ToString();
                        string createdByName = dr["Created_By_Name"]?.ToString() ?? "";

                        // Escape for JavaScript
                        courseName = courseName.Replace("'", "\\'").Replace("\"", "\\\"");
                        personName = personName.Replace("'", "\\'").Replace("\"", "\\\"");

                        string script = $"showEnrollmentDetails('{enrollmentIdVal}', '{courseName}', '{officialNo}', '{personName}', '{rank}', '{durationFrom}', '{durationTo}', '{status}', '{enrolledDate}', '{createdBy}', '{createdByName}');";
                        ClientScript.RegisterStartupScript(this.GetType(), "ShowDetails", script, true);
                    }
                    dr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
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

                // Check if user is Admin to show cancel button
                LinkButton lnkCancel = (LinkButton)e.Row.FindControl("lnkCancel");
                if (lnkCancel != null)
                {
                    string status = DataBinder.Eval(e.Row.DataItem, "Status").ToString();
                    string userType = Session["User_type"]?.ToString() ?? "";

                    // Only show cancel button for Admin and only for Enrolled status
                    lnkCancel.Visible = (userType == "Admin" && status == "Enrolled");
                }
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlCourseName.SelectedIndex = 0;
            ClearCourseDetails();
            txtSearchOfficialNo.Text = "";
            txtSearchNIC.Text = "";
            txtSearchIDType.Text = "";
            txtSearchIDNumber.Text = "";
            personDetailsDiv.Visible = false;
            txtRemarks.Text = "";
            hfOfficialNo.Value = "";
            hfCourseID.Value = "0";
            ShowMessage("Form reset", "info");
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