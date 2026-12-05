using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class PersonalProfile : System.Web.UI.Page
    {
        // Connection strings
        string connectionString = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        // Property to get current NIC from session
        private string CurrentNIC
        {
            get
            {
                if (Session["NIC_Number"] == null)
                {
                    throw new UnauthorizedAccessException("A signed-in account is required to view a personal profile.");
                }
                return Session["NIC_Number"].ToString();
            }
        }

        // Flag to track edit mode
        private bool IsEditMode
        {
            get { return ViewState["IsEditMode"] != null && (bool)ViewState["IsEditMode"]; }
            set { ViewState["IsEditMode"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPersonalDetails();
                LoadServiceDetails();
                LoadLoginCredentials();
                LoadUniformSizes();
                LoadBarAccountDetails();
                SetControlsEditMode(false);
                IsEditMode = false;
                lblStatus.Text = "View Mode";
                lblStatus.CssClass = "badge bg-secondary";

                // Set default active tab
                hfActiveTab.Value = "personalDetails";

                if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
                {
                    btnEdit.Visible = false;
                    btnSave.Visible = false;
                    btnCancel.Visible = false;
                    btnAddUniform.Visible = false;
                    btnSaveUniform.Visible = false;
                    btnUpdateCredentials.Visible = false;
                }
            }
            else
            {
                // Handle postback - keep the active tab
                string activeTab = hfActiveTab.Value;
                if (!string.IsNullOrEmpty(activeTab))
                {
                    string script = $@"
                        setTimeout(function() {{
                            var tabElement = document.getElementById('{activeTab}-tab');
                            if (tabElement) {{
                                var tab = new bootstrap.Tab(tabElement);
                                tab.show();
                            }}
                        }}, 100);
                    ";
                    ScriptManager.RegisterStartupScript(this, GetType(), "ShowActiveTab", script, true);
                }
            }
        }

        #region Data Loading Methods

        private void LoadPersonalDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        DATE_OF_BIRTH, GENDER, RELIGION, NATIONAL_ID,
                        HEIGHT, BLOOD_GROUP, RACE,
                        PERMANENT_ADDRESS, PRESENT_ADDRESS, PROVINCE, DISTRICT,
                        ELECTORATE, GA_DIVISION, GS_DIVISION, NEAREST_POLICE_STATION,
                        mobile, PERMANENT_TELEPHONE,
                        MARITAL_STATUS, MARITAL_STATUS_Date, NEXT_OF_KIN_NAME,
                        RELATION_SHIP, NOK_ADDRESS
                        FROM SLCG_Person 
                        WHERE NATIONAL_ID = @NIC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        if (reader["DATE_OF_BIRTH"] != DBNull.Value)
                            txtDOB.Text = Convert.ToDateTime(reader["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd");

                        SetDropDownValue(ddlGender, GetSafeString(reader["GENDER"]));
                        SetDropDownValue(ddlReligion, GetSafeString(reader["RELIGION"]));
                        txtNIC.Text = GetSafeString(reader["NATIONAL_ID"]);

                        txtHeight.Text = GetSafeString(reader["HEIGHT"]);
                        SetDropDownValue(ddlBloodGroup, GetSafeString(reader["BLOOD_GROUP"]));
                        SetDropDownValue(ddlRace, GetSafeString(reader["RACE"]));

                        txtPermanentAddress.Text = GetSafeString(reader["PERMANENT_ADDRESS"]);
                        txtPresentAddress.Text = GetSafeString(reader["PRESENT_ADDRESS"]);

                        SetDropDownValue(ddlProvince, GetSafeString(reader["PROVINCE"]));

                        if (!string.IsNullOrEmpty(GetSafeString(reader["PROVINCE"])))
                        {
                            LoadDistricts();
                            SetDropDownValue(ddlDistrict, GetSafeString(reader["DISTRICT"]));
                        }

                        txtElectorate.Text = GetSafeString(reader["ELECTORATE"]);
                        txtGADivision.Text = GetSafeString(reader["GA_DIVISION"]);
                        txtGSDivision.Text = GetSafeString(reader["GS_DIVISION"]);
                        txtNearestPolice.Text = GetSafeString(reader["NEAREST_POLICE_STATION"]);
                        txtMobile.Text = GetSafeString(reader["mobile"]);
                        txtPermanentTelephone.Text = GetSafeString(reader["PERMANENT_TELEPHONE"]);

                        SetDropDownValue(ddlMaritalStatus, GetSafeString(reader["MARITAL_STATUS"]));

                        if (reader["MARITAL_STATUS_Date"] != DBNull.Value)
                            txtMarriageDate.Text = Convert.ToDateTime(reader["MARITAL_STATUS_Date"]).ToString("yyyy-MM-dd");

                        txtNOKName.Text = GetSafeString(reader["NEXT_OF_KIN_NAME"]);
                        SetDropDownValue(ddlRelationship, GetSafeString(reader["RELATION_SHIP"]));
                        txtNOKAddress.Text = GetSafeString(reader["NOK_ADDRESS"]);
                    }
                    reader.Close();
                }

                EnableMarriageDate();
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error loading personal details: " + ex.Message, "error");
            }
        }

        private void LoadServiceDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT 
                        OFFICIAL_NO_Navy, OCGN_SLCG_number,
                        NAME_initial, FULL_NAME,
                        RANK_RATE, SERVICE_TYPE, BATCH, BRANCH,
                        Training_Course, DATE_OF_ENLISTMENT, DATE_OF_JOIN_SLCG,
                        [BASE], Station
                        FROM SLCG_Person 
                        WHERE NATIONAL_ID = @NIC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtOfficialNo.Text = GetSafeString(reader["OFFICIAL_NO_Navy"]);
                        txtSLCGOfficialNo.Text = GetSafeString(reader["OCGN_SLCG_number"]);
                        txtNameInitials.Text = GetSafeString(reader["NAME_initial"]);
                        txtFullName.Text = GetSafeString(reader["FULL_NAME"]);

                        SetDropDownValue(ddlRank, GetSafeString(reader["RANK_RATE"]));
                        SetDropDownValue(ddlForce, GetSafeString(reader["SERVICE_TYPE"]));
                        txtIntake.Text = GetSafeString(reader["BATCH"]);
                        SetDropDownValue(ddlBranch, GetSafeString(reader["BRANCH"]));
                        txtSpecialization.Text = GetSafeString(reader["Training_Course"]);

                        if (reader["DATE_OF_ENLISTMENT"] != DBNull.Value)
                            txtDateOfEnlistment.Text = Convert.ToDateTime(reader["DATE_OF_ENLISTMENT"]).ToString("yyyy-MM-dd");

                        if (reader["DATE_OF_JOIN_SLCG"] != DBNull.Value)
                            txtDateOfJoining.Text = Convert.ToDateTime(reader["DATE_OF_JOIN_SLCG"]).ToString("yyyy-MM-dd");

                        txtShipEstablishment.Text = GetSafeString(reader["BASE"]);
                        txtSubStation.Text = GetSafeString(reader["Station"]);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error loading service details: " + ex.Message, "error");
            }
        }

        private void LoadLoginCredentials()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"SELECT Login_ID, UPassword FROM Member_Sign_Up WHERE NIC_Number = @NIC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtCurrentUsername.Text = GetSafeString(reader["Login_ID"]);
                    }
                    else
                    {
                        txtCurrentUsername.Text = "Not Assigned";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                txtCurrentUsername.Text = "Not Available";
            }
        }

        #endregion

        #region Uniform Methods

        private void LoadUniformSizes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"
                        SELECT 
                            p.ID,
                            p.NATIONAL_ID,
                            p.SizeID,
                            p.Created_Date,
                            p.Status,
                            u.KitGroup,
                            u.KitSize,
                            u.Gender,
                            u.Priority,
                            ISNULL(p.CourseVerified, 0) AS CourseVerified
                        FROM Personal_Uniform_Size p
                        INNER JOIN UniformSizes u ON p.SizeID = u.SizeID
                        WHERE p.NATIONAL_ID = @NIC AND p.Status = 'Active'
                        ORDER BY u.KitGroup, u.KitSize";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count > 0)
                    {
                        rptUniforms.DataSource = dt;
                        rptUniforms.DataBind();
                        pnlEmptyUniform.Visible = false;
                    }
                    else
                    {
                        pnlEmptyUniform.Visible = true;
                        rptUniforms.DataSource = null;
                        rptUniforms.DataBind();
                    }
                    conn.Close();

                    // Load kit groups for dropdown
                    LoadKitGroups();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error loading uniform sizes: " + ex.Message, "error");
            }
        }

        private void LoadKitGroups()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string gender = ddlGender.SelectedValue;
                    if (string.IsNullOrEmpty(gender))
                        gender = "Male";

                    // Include both user's gender and 'Unisex' to get all relevant KitGroups
                    string query = @"
                        SELECT DISTINCT KitGroup, Priority
                        FROM UniformSizes 
                        WHERE IsActive = 1 
                        AND (Gender = @Gender OR Gender = 'Unisex')
                        ORDER BY KitGroup";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Gender", gender);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlKitGroup.Items.Clear();
                    ddlKitGroup.Items.Add(new ListItem("Select Kit Group", ""));

                    // Use a set to avoid duplicates (database may return similar values with different casing/spaces)
                    var added = new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
                    while (reader.Read())
                    {
                        var kg = reader["KitGroup"].ToString().Trim();
                        if (string.IsNullOrEmpty(kg)) continue;
                        if (!added.Contains(kg))
                        {
                            ddlKitGroup.Items.Add(new ListItem(kg, kg));
                            added.Add(kg);
                        }
                    }
                    conn.Close();

                    // If no KitGroups found, show a message
                    if (ddlKitGroup.Items.Count <= 1)
                    {
                        ddlKitGroup.Items.Clear();
                        ddlKitGroup.Items.Add(new ListItem("No Kit Groups Available", ""));
                        ddlKitGroup.Enabled = false;
                        ddlKitSize.Enabled = false;
                    }
                    else
                    {
                        ddlKitGroup.Enabled = true;
                        // If we're adding a new uniform, filter out already used kit groups
                        if (hfEditUniformID.Value == "0")
                        {
                            FilterUsedKitGroups();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error loading kit groups: " + ex.Message, "error");
            }
        }

        private void FilterUsedKitGroups()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    // Get list of kit groups already used by this user
                    string query = @"
                        SELECT DISTINCT u.KitGroup
                        FROM Personal_Uniform_Size p
                        INNER JOIN UniformSizes u ON p.SizeID = u.SizeID
                        WHERE p.NATIONAL_ID = @NIC AND p.Status = 'Active'";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    var usedKitGroups = new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
                    while (reader.Read())
                    {
                        var kg = reader["KitGroup"].ToString().Trim();
                        if (!string.IsNullOrEmpty(kg)) usedKitGroups.Add(kg);
                    }
                    conn.Close();

                    // Remove used kit groups from dropdown (keep "Select Kit Group" option)
                    if (usedKitGroups.Count > 0)
                    {
                        for (int i = ddlKitGroup.Items.Count - 1; i >= 0; i--)
                        {
                            string itemValue = ddlKitGroup.Items[i].Value?.Trim();
                            if (!string.IsNullOrEmpty(itemValue) && usedKitGroups.Contains(itemValue))
                            {
                                ddlKitGroup.Items.RemoveAt(i);
                            }
                        }
                    }

                    // If after filtering there are no KitGroups left, show a message
                    if (ddlKitGroup.Items.Count <= 1)
                    {
                        ddlKitGroup.Items.Clear();
                        ddlKitGroup.Items.Add(new ListItem("All Kit Groups Assigned", ""));
                        ddlKitGroup.Enabled = false;
                        ddlKitSize.Enabled = false;
                    }
                    else
                    {
                        ddlKitGroup.Enabled = true;
                        ddlKitSize.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Silent fail - just don't filter
            }
        }

        protected void ddlKitGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedKitGroup = ddlKitGroup.SelectedValue;
            if (!string.IsNullOrEmpty(selectedKitGroup))
            {
                // Check priority of selected Kit Group
                int priority = GetKitGroupPriority(selectedKitGroup);
                hfSelectedPriority.Value = priority.ToString();

                // If priority < 5, show course selection panel
                if (priority < 5)
                {
                    courseSelectionPanel.Style["display"] = "block";
                    LoadUserCourses();
                    lblCourseStatus.Text = "Please select a course to verify your eligibility.";
                    lblCourseStatus.CssClass = "text-warning";
                    hfCourseVerified.Value = "false";
                }
                else
                {
                    courseSelectionPanel.Style["display"] = "none";
                    hfCourseVerified.Value = "true";
                }

                LoadKitSizes(selectedKitGroup);
            }
        }

        private int GetKitGroupPriority(string kitGroup)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = "SELECT TOP 1 Priority FROM UniformSizes WHERE KitGroup = @KitGroup AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@KitGroup", kitGroup);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    conn.Close();

                    if (result != null)
                        return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                // Return default high priority
            }
            return 5; // Default to high priority (no course required)
        }

        private void LoadUserCourses()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    // Only load courses where the user is enrolled - using NATIONAL_ID column
                    // Include 'Enrolled' status as well
                    string query = @"
                        SELECT DISTINCT 
                            cr.Course_ID, 
                            cr.Course_NAME, 
                            cr.Course_Type, 
                            cr.Duration_From, 
                            cr.Duration_To
                        FROM Course_Register cr
                        INNER JOIN Course_Enrollment ce ON cr.Course_ID = ce.Course_ID
                        WHERE ce.NATIONAL_ID = @NIC 
                        AND (ce.Status = 'Active' OR ce.Status = 'Enrolled' OR ce.Status IS NULL OR ce.Status = '')
                        ORDER BY cr.Course_NAME";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlCourse.Items.Clear();
                    ddlCourse.Items.Add(new ListItem("Select Course", ""));

                    while (reader.Read())
                    {
                        string courseName = reader["Course_NAME"].ToString();
                        string courseType = reader["Course_Type"]?.ToString() ?? "";
                        string displayText = courseName;
                        if (!string.IsNullOrEmpty(courseType))
                            displayText += " (" + courseType + ")";

                        ddlCourse.Items.Add(new ListItem(displayText, reader["Course_ID"].ToString()));
                    }
                    conn.Close();

                    // If no courses found, show message
                    if (ddlCourse.Items.Count <= 1)
                    {
                        ddlCourse.Items.Clear();
                        ddlCourse.Items.Add(new ListItem("No courses assigned to you", ""));
                        ddlCourse.Enabled = false;
                        btnVerifyCourse.Enabled = false;
                        lblCourseStatus.Text = "You are not enrolled in any courses. Please contact HR.";
                        lblCourseStatus.CssClass = "text-danger";
                    }
                    else
                    {
                        ddlCourse.Enabled = true;
                        btnVerifyCourse.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error loading courses: " + ex.Message, "error");
                lblCourseStatus.Text = "Error loading courses: " + ex.Message;
                lblCourseStatus.CssClass = "text-danger";
            }
        }

        protected void btnVerifyCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlCourse.SelectedValue))
            {
                ShowAlert("Validation Error", "Please select a course.", "warning");
                return;
            }

            int courseId = int.Parse(ddlCourse.SelectedValue);
            string courseName = ddlCourse.SelectedItem.Text;

            // Check if user is enrolled in this course (double verification)
            if (IsUserEnrolledInCourse(courseId))
            {
                hfCourseVerified.Value = "true";
                lblCourseStatus.Text = "✓ Course verified successfully! You can now add this uniform size.";
                lblCourseStatus.CssClass = "text-success";
                ShowAlert("Success", "Course verified successfully! You can now add this uniform size.", "success");
            }
            else
            {
                hfCourseVerified.Value = "false";
                lblCourseStatus.Text = "✗ You are not enrolled in this course. Please select a valid course.";
                lblCourseStatus.CssClass = "text-danger";
                ShowAlert("Verification Failed", "You are not enrolled in the selected course.", "error");
            }
        }

        private bool IsUserEnrolledInCourse(int courseId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Course_Enrollment 
                        WHERE Course_ID = @CourseID 
                        AND NATIONAL_ID = @NIC 
                        AND (Status = 'Active' OR Status = 'Enrolled' OR Status IS NULL OR Status = '')";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    conn.Close();

                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error verifying course enrollment: " + ex.Message, "error");
                return false;
            }
        }

        private void LoadKitSizes(string kitGroup)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string gender = ddlGender.SelectedValue;
                    if (string.IsNullOrEmpty(gender))
                        gender = "Male";

                    string query = @"
                        SELECT SizeID, KitSize, KitGroup
                        FROM UniformSizes 
                        WHERE KitGroup = @KitGroup 
                        AND (Gender = @Gender OR Gender = 'Unisex')
                        AND IsActive = 1
                        ORDER BY Priority";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@KitGroup", kitGroup);
                    cmd.Parameters.AddWithValue("@Gender", gender);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlKitSize.Items.Clear();
                    ddlKitSize.Items.Add(new ListItem("Select Size", ""));

                    while (reader.Read())
                    {
                        ddlKitSize.Items.Add(new ListItem(
                            reader["KitSize"].ToString(),
                            reader["SizeID"].ToString()
                        ));
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error loading kit sizes: " + ex.Message, "error");
            }
        }

        protected void btnAddUniform_Click(object sender, EventArgs e)
        {
            addUniformPanel.Style["display"] = "block";
            btnAddUniform.Enabled = false;
            LoadKitGroups();
            ClearUniformForm();
            courseSelectionPanel.Style["display"] = "none";
            hfCourseVerified.Value = "false";

            // Keep the tab active
            hfActiveTab.Value = "uniformDetails";
        }

        protected void btnCancelUniform_Click(object sender, EventArgs e)
        {
            addUniformPanel.Style["display"] = "none";
            btnAddUniform.Enabled = true;
            ClearUniformForm();
            hfEditUniformID.Value = "0";
            courseSelectionPanel.Style["display"] = "none";
            hfCourseVerified.Value = "false";

            // Keep the tab active
            hfActiveTab.Value = "uniformDetails";
        }

        protected void btnSaveUniform_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowAlert("Access Denied", "You do not have permission to perform this action.", "error");
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(ddlKitGroup.SelectedValue))
                {
                    ShowAlert("Validation Error", "Please select a Kit Group.", "warning");
                    return;
                }

                if (string.IsNullOrEmpty(ddlKitSize.SelectedValue))
                {
                    ShowAlert("Validation Error", "Please select a Kit Size.", "warning");
                    return;
                }

                int sizeID = int.Parse(ddlKitSize.SelectedValue);
                string kitGroup = ddlKitGroup.SelectedValue;
                int priority = int.Parse(hfSelectedPriority.Value);

                // Check if course verification is required
                if (priority < 5)
                {
                    if (hfCourseVerified.Value != "true")
                    {
                        ShowAlert("Verification Required", "Please verify your course enrollment before saving.", "warning");
                        return;
                    }
                }

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();

                    // Check if user already has this Kit Group
                    string checkQuery = @"
                        SELECT COUNT(*) 
                        FROM Personal_Uniform_Size p
                        INNER JOIN UniformSizes u ON p.SizeID = u.SizeID
                        WHERE p.NATIONAL_ID = @NIC 
                        AND u.KitGroup = @KitGroup
                        AND p.Status = 'Active'";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@NIC", CurrentNIC);
                    checkCmd.Parameters.AddWithValue("@KitGroup", kitGroup);

                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        ShowAlert("Error", "You already have a size for '" + kitGroup + "'. Please edit the existing one or select a different Kit Group.", "error");
                        conn.Close();
                        return;
                    }

                    // Insert new record
                    string query = @"
                        INSERT INTO Personal_Uniform_Size 
                        (NATIONAL_ID, SizeID, Status, Created_Date, CourseVerified)
                        VALUES 
                        (@NIC, @SizeID, 'Active', GETDATE(), @CourseVerified)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);
                    cmd.Parameters.AddWithValue("@SizeID", sizeID);
                    cmd.Parameters.AddWithValue("@CourseVerified", priority < 5 ? true : false);

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    ShowAlert("Success", "Uniform size added successfully!", "success");
                    ClearUniformForm();
                    addUniformPanel.Style["display"] = "none";
                    btnAddUniform.Enabled = true;
                    hfEditUniformID.Value = "0";
                    courseSelectionPanel.Style["display"] = "none";
                    hfCourseVerified.Value = "false";
                    LoadUniformSizes();

                    // Keep the tab active
                    hfActiveTab.Value = "uniformDetails";
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error saving uniform: " + ex.Message, "error");
            }
        }

        protected void rptUniforms_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUniform")
            {
                int id = int.Parse(e.CommandArgument.ToString());
                DeleteUniform(id);
            }
        }

        private void DeleteUniform(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"
                        UPDATE Personal_Uniform_Size 
                        SET Status = 'Inactive', Modified_Date = GETDATE()
                        WHERE ID = @ID AND NATIONAL_ID = @NIC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rowsAffected > 0)
                    {
                        ShowAlert("Success", "Uniform size removed successfully.", "success");
                        LoadUniformSizes();

                        // Keep the tab active
                        hfActiveTab.Value = "uniformDetails";
                    }
                    else
                    {
                        ShowAlert("Error", "Failed to remove uniform size.", "error");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error removing uniform: " + ex.Message, "error");
            }
        }

        private void ClearUniformForm()
        {
            ddlKitGroup.SelectedIndex = 0;
            ddlKitSize.Items.Clear();
            ddlKitSize.Items.Add(new ListItem("Select Size", ""));
            hfEditUniformID.Value = "0";
            ddlCourse.SelectedIndex = 0;
            lblCourseStatus.Text = "";
            courseSelectionPanel.Style["display"] = "none";
            hfCourseVerified.Value = "false";
        }

        protected string GetSizeClass(string size)
        {
            size = size.ToUpper().Trim();
            if (size == "XS" || size == "XXS" || size == "26" || size == "28" || size == "4" || size == "5" || size == "6")
                return "sm";
            if (size == "S" || size == "30" || size == "32" || size == "7" || size == "8")
                return "sm";
            if (size == "M" || size == "34" || size == "36" || size == "9" || size == "10")
                return "md";
            if (size == "L" || size == "38" || size == "40" || size == "11" || size == "12")
                return "lg";
            if (size == "XL" || size == "42" || size == "44" || size == "13" || size == "14")
                return "xl";
            return "xxl";
        }

        protected string GetPriorityClass(object priority)
        {
            int p = Convert.ToInt32(priority);
            if (p <= 2) return "high";
            if (p <= 4) return "medium";
            return "low";
        }

        #endregion

        #region Save Methods

        private void SavePersonalDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE SLCG_Person SET 
                        DATE_OF_BIRTH = @DOB,
                        GENDER = @Gender,
                        RELIGION = @Religion,
                        HEIGHT = @Height,
                        BLOOD_GROUP = @BloodGroup,
                        RACE = @Race,
                        PERMANENT_ADDRESS = @PermanentAddress,
                        PRESENT_ADDRESS = @PresentAddress,
                        PROVINCE = @Province,
                        DISTRICT = @District,
                        ELECTORATE = @Electorate,
                        GA_DIVISION = @GADivision,
                        GS_DIVISION = @GSDivision,
                        NEAREST_POLICE_STATION = @NearestPolice,
                        mobile = @Mobile,
                        PERMANENT_TELEPHONE = @PermanentTelephone,
                        MARITAL_STATUS = @MaritalStatus,
                        MARITAL_STATUS_Date = @MarriageDate,
                        NEXT_OF_KIN_NAME = @NOKName,
                        RELATION_SHIP = @Relationship,
                        NOK_ADDRESS = @NOKAddress
                        WHERE NATIONAL_ID = @NIC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@DOB", ToNullableDateTime(txtDOB.Text));
                    cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                    cmd.Parameters.AddWithValue("@Religion", ddlReligion.SelectedValue);
                    cmd.Parameters.AddWithValue("@Height", string.IsNullOrEmpty(txtHeight.Text) ? DBNull.Value : (object)Convert.ToDecimal(txtHeight.Text));
                    cmd.Parameters.AddWithValue("@BloodGroup", ddlBloodGroup.SelectedValue);
                    cmd.Parameters.AddWithValue("@Race", ddlRace.SelectedValue);
                    cmd.Parameters.AddWithValue("@PermanentAddress", txtPermanentAddress.Text);
                    cmd.Parameters.AddWithValue("@PresentAddress", txtPresentAddress.Text);
                    cmd.Parameters.AddWithValue("@Province", ddlProvince.SelectedValue);
                    cmd.Parameters.AddWithValue("@District", ddlDistrict.SelectedValue);
                    cmd.Parameters.AddWithValue("@Electorate", txtElectorate.Text);
                    cmd.Parameters.AddWithValue("@GADivision", txtGADivision.Text);
                    cmd.Parameters.AddWithValue("@GSDivision", txtGSDivision.Text);
                    cmd.Parameters.AddWithValue("@NearestPolice", txtNearestPolice.Text);
                    cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text);
                    cmd.Parameters.AddWithValue("@PermanentTelephone", txtPermanentTelephone.Text);
                    cmd.Parameters.AddWithValue("@MaritalStatus", ddlMaritalStatus.SelectedValue);
                    cmd.Parameters.AddWithValue("@MarriageDate", ToNullableDateTime(txtMarriageDate.Text));
                    cmd.Parameters.AddWithValue("@NOKName", txtNOKName.Text);
                    cmd.Parameters.AddWithValue("@Relationship", ddlRelationship.SelectedValue);
                    cmd.Parameters.AddWithValue("@NOKAddress", txtNOKAddress.Text);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error saving personal details: " + ex.Message, "error");
                throw;
            }
        }

        private void SaveServiceDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE SLCG_Person SET 
                        OFFICIAL_NO_Navy = @OfficialNo,
                        OCGN_SLCG_number = @SLCGOfficialNo,
                        NAME_initial = @NameInitials,
                        FULL_NAME = @FullName,
                        RANK_RATE = @Rank,
                        SERVICE_TYPE = @Force,
                        BATCH = @Intake,
                        BRANCH = @Branch,
                        Training_Course = @Specialization,
                        DATE_OF_ENLISTMENT = @DateOfEnlistment,
                        DATE_OF_JOIN_SLCG = @DateOfJoining,
                        [BASE] = @ShipEstablishment,
                        Station = @SubStation
                        WHERE NATIONAL_ID = @NIC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@OfficialNo", txtOfficialNo.Text);
                    cmd.Parameters.AddWithValue("@SLCGOfficialNo", txtSLCGOfficialNo.Text);
                    cmd.Parameters.AddWithValue("@NameInitials", txtNameInitials.Text);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Rank", ddlRank.SelectedValue);
                    cmd.Parameters.AddWithValue("@Force", ddlForce.SelectedValue);
                    cmd.Parameters.AddWithValue("@Intake", txtIntake.Text);
                    cmd.Parameters.AddWithValue("@Branch", ddlBranch.SelectedValue);
                    cmd.Parameters.AddWithValue("@Specialization", txtSpecialization.Text);
                    cmd.Parameters.AddWithValue("@DateOfEnlistment", ToNullableDateTime(txtDateOfEnlistment.Text));
                    cmd.Parameters.AddWithValue("@DateOfJoining", ToNullableDateTime(txtDateOfJoining.Text));
                    cmd.Parameters.AddWithValue("@ShipEstablishment", txtShipEstablishment.Text);
                    cmd.Parameters.AddWithValue("@SubStation", txtSubStation.Text);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error saving service details: " + ex.Message, "error");
                throw;
            }
        }

        #endregion

        #region Login Credentials Update

        protected void btnUpdateCredentials_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowAlert("Access Denied", "You do not have permission to perform this action.", "error");
                return;
            }

            bool hasChanges = false;
            string successMessage = "";

            // Update Username if provided
            if (!string.IsNullOrEmpty(txtNewUsername.Text))
            {
                if (UpdateUsername())
                {
                    hasChanges = true;
                    successMessage += "Username updated successfully. ";
                    txtCurrentUsername.Text = txtNewUsername.Text;
                    txtNewUsername.Text = "";
                }
            }

            // Update Password if provided
            if (!string.IsNullOrEmpty(txtNewPassword.Text))
            {
                // Validate password match
                if (txtNewPassword.Text != txtConfirmPassword.Text)
                {
                    ShowAlert("Validation Error", "New password and confirm password do not match.", "error");
                    return;
                }

                if (txtNewPassword.Text.Length < 4)
                {
                    ShowAlert("Validation Error", "Password must be at least 4 characters long.", "error");
                    return;
                }

                if (UpdatePassword())
                {
                    hasChanges = true;
                    successMessage += "Password updated successfully.";
                    txtCurrentPassword.Text = "";
                    txtNewPassword.Text = "";
                    txtConfirmPassword.Text = "";
                }
            }

            if (hasChanges)
            {
                ShowAlert("Success", successMessage, "success");
            }
            else if (string.IsNullOrEmpty(txtNewUsername.Text) && string.IsNullOrEmpty(txtNewPassword.Text))
            {
                ShowAlert("Info", "No changes were made. Please enter new username or password.", "info");
            }
        }

        private bool UpdateUsername()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    // Check if username already exists
                    string checkQuery = "SELECT COUNT(*) FROM Member_Sign_Up WHERE Login_ID = @NewUsername AND NIC_Number != @NIC";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@NewUsername", txtNewUsername.Text);
                    checkCmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowAlert("Error", "Username already exists. Please choose a different username.", "error");
                        return false;
                    }

                    // Update username
                    string query = "UPDATE Member_Sign_Up SET Login_ID = @NewUsername WHERE NIC_Number = @NIC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NewUsername", txtNewUsername.Text);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error updating username: " + ex.Message, "error");
                return false;
            }
        }

        private bool UpdatePassword()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    // First verify current password
                    string verifyQuery = "SELECT COUNT(*) FROM Member_Sign_Up WHERE NIC_Number = @NIC AND UPassword = @CurrentPassword";
                    SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn);
                    verifyCmd.Parameters.AddWithValue("@NIC", CurrentNIC);
                    verifyCmd.Parameters.AddWithValue("@CurrentPassword", txtCurrentPassword.Text);

                    conn.Open();
                    int count = (int)verifyCmd.ExecuteScalar();

                    if (count == 0 && !string.IsNullOrEmpty(txtCurrentPassword.Text))
                    {
                        ShowAlert("Authentication Failed", "Current password is incorrect.", "error");
                        return false;
                    }

                    // Update password
                    string query = "UPDATE Member_Sign_Up SET UPassword = @NewPassword WHERE NIC_Number = @NIC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NewPassword", txtNewPassword.Text);
                    cmd.Parameters.AddWithValue("@NIC", CurrentNIC);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error updating password: " + ex.Message, "error");
                return false;
            }
        }

        protected void btnClearCredentials_Click(object sender, EventArgs e)
        {
            txtNewUsername.Text = "";
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
            ShowAlert("Cleared", "Form fields have been cleared.", "info");
        }

        #endregion

        #region Button Events

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowAlert("Access Denied", "You do not have permission to perform this action.", "error");
                return;
            }

            IsEditMode = true;
            SetControlsEditMode(true);
            lblStatus.Text = "Edit Mode";
            lblStatus.CssClass = "badge bg-warning";
            btnEdit.Enabled = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            ShowAlert("Edit Mode", "You can now edit your profile details.", "info");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowAlert("Access Denied", "You do not have permission to perform this action.", "error");
                return;
            }

            try
            {
                SavePersonalDetails();
                SaveServiceDetails();
                ShowAlert("Success", "All details saved successfully!", "success");
                IsEditMode = false;
                SetControlsEditMode(false);
                lblStatus.Text = "View Mode";
                lblStatus.CssClass = "badge bg-secondary";
                btnEdit.Enabled = true;
                btnSave.Enabled = false;
                btnCancel.Enabled = false;
            }
            catch (Exception ex)
            {
                ShowAlert("Error", "Error saving data: " + ex.Message, "error");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LoadPersonalDetails();
            LoadServiceDetails();
            IsEditMode = false;
            SetControlsEditMode(false);
            lblStatus.Text = "View Mode";
            lblStatus.CssClass = "badge bg-secondary";
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            ShowAlert("Cancelled", "Changes have been discarded.", "info");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPersonalDetails();
            LoadServiceDetails();
            LoadLoginCredentials();
            LoadUniformSizes();
            ClearUniformForm();
            addUniformPanel.Style["display"] = "none";
            btnAddUniform.Enabled = true;
            ShowAlert("Refreshed", "Data has been refreshed from database.", "success");
        }

        #endregion

        #region Helper Methods

        private void SetControlsEditMode(bool isEdit)
        {
            // Personal Details Controls (excluding NIC which is always read-only)
            SetControlEnable(isEdit, txtDOB, ddlGender, ddlReligion, txtHeight,
                ddlBloodGroup, ddlRace, txtPermanentAddress, txtPresentAddress,
                ddlProvince, ddlDistrict, txtElectorate, txtGADivision, txtGSDivision,
                txtNearestPolice, txtMobile, txtPermanentTelephone, ddlMaritalStatus,
                txtMarriageDate, txtNOKName, ddlRelationship, txtNOKAddress,
                ddlVaccineType, txtFirstDose, txtSecondDose, txtBoosterDose, ddlCovidPositive);

            // Service Details Controls
            SetControlEnable(isEdit, txtOfficialNo, txtSLCGOfficialNo, txtNameInitials, txtFullName,
                ddlRank, ddlForce, txtIntake, ddlBranch, txtSpecialization,
                txtDateOfEnlistment, txtDateOfJoining, txtShipEstablishment, txtSubStation);
        }

        private void SetControlEnable(bool isEdit, params Control[] controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is TextBox && ctrl.ID != "txtNIC")
                {
                    ((TextBox)ctrl).Enabled = isEdit;
                    if (!isEdit)
                        ((TextBox)ctrl).CssClass = "form-control bg-light-disabled";
                    else
                        ((TextBox)ctrl).CssClass = "form-control";
                }
                else if (ctrl is DropDownList)
                {
                    ((DropDownList)ctrl).Enabled = isEdit;
                    if (!isEdit)
                        ((DropDownList)ctrl).CssClass = "form-select bg-light-disabled";
                    else
                        ((DropDownList)ctrl).CssClass = "form-select";
                }
            }

            // Handle Marriage Date separately
            EnableMarriageDate();
        }

        private string GetSafeString(object value)
        {
            return value == DBNull.Value ? "" : value.ToString();
        }

        private void SetDropDownValue(DropDownList ddl, string value)
        {
            if (!string.IsNullOrEmpty(value) && ddl.Items.FindByValue(value) != null)
            {
                ddl.SelectedValue = value;
            }
        }

        private object ToNullableDateTime(string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
                return DBNull.Value;

            DateTime dt;
            if (DateTime.TryParse(dateString, out dt))
                return dt;

            return DBNull.Value;
        }

        protected void ddlProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDistricts();
        }

        protected void ddlMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableMarriageDate();
        }

        private void EnableMarriageDate()
        {
            if (ddlMaritalStatus.SelectedValue == "Married")
            {
                txtMarriageDate.Enabled = IsEditMode;
                if (IsEditMode)
                    txtMarriageDate.CssClass = "form-control";
                else
                    txtMarriageDate.CssClass = "form-control bg-light-disabled";
            }
            else
            {
                txtMarriageDate.Enabled = false;
                txtMarriageDate.CssClass = "form-control bg-light-disabled";
                if (!IsEditMode)
                    txtMarriageDate.Text = "";
            }
        }

        private void LoadDistricts()
        {
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add(new ListItem("Select District", ""));

            string province = ddlProvince.SelectedValue;

            if (string.IsNullOrEmpty(province))
                return;

            var districts = GetDistrictsByProvince(province);

            foreach (var district in districts)
            {
                ddlDistrict.Items.Add(new ListItem(district, district));
            }
        }

        private System.Collections.Generic.List<string> GetDistrictsByProvince(string province)
        {
            var districts = new System.Collections.Generic.List<string>();

            switch (province)
            {
                case "Western":
                    districts.AddRange(new[] { "Colombo", "Gampaha", "Kalutara" });
                    break;
                case "Central":
                    districts.AddRange(new[] { "Kandy", "Matale", "Nuwara Eliya" });
                    break;
                case "Southern":
                    districts.AddRange(new[] { "Galle", "Matara", "Hambantota" });
                    break;
                case "Northern":
                    districts.AddRange(new[] { "Jaffna", "Kilinochchi", "Mannar", "Mullaitivu", "Vavuniya" });
                    break;
                case "Eastern":
                    districts.AddRange(new[] { "Ampara", "Batticaloa", "Trincomalee" });
                    break;
                case "North Western":
                    districts.AddRange(new[] { "Kurunegala", "Puttalam" });
                    break;
                case "North Central":
                    districts.AddRange(new[] { "Anuradhapura", "Polonnaruwa" });
                    break;
                case "Uva":
                    districts.AddRange(new[] { "Badulla", "Monaragala" });
                    break;
                case "Sabaragamuwa":
                    districts.AddRange(new[] { "Ratnapura", "Kegalle" });
                    break;
            }

            return districts;
        }

        private void ShowAlert(string title, string message, string type)
        {
            string script = $@"
                Swal.fire({{
                    title: '{title.Replace("'", "\\'")}',
                    text: '{message.Replace("'", "\\'")}',
                    icon: '{type}',
                    confirmButtonText: 'OK'
                }});
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", script, true);
        }

        #endregion

        #region Wardroom Bar Account Integration

        private void LoadBarAccountDetails()
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic))
            {
                pnlBarAccountNotEligible.Visible = true;
                pnlBarAccountEligible.Visible = false;
                return;
            }

            try
            {
                // 1. Resolve User Classification from SLCG_Person
                string barCategory = BarDatabaseHelper.ResolveUserBarCategory(nic);
                string hrmsConnStr = System.Configuration.ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                bool isEligible = false;

                using (SqlConnection hrmsConn = new SqlConnection(hrmsConnStr))
                using (SqlCommand cmd = new SqlCommand("SELECT SLCG_ID_TYPE, RANK_RATE FROM dbo.SLCG_Person WHERE NATIONAL_ID = @nic", hrmsConn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic.Trim());
                    hrmsConn.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string idType = rdr["SLCG_ID_TYPE"]?.ToString() ?? "";
                            string rank = rdr["RANK_RATE"]?.ToString() ?? "";

                            if (SLCGPersonnelHelper.IsOfficer(idType) || BarDatabaseHelper.IsSeniorSailorRank(rank))
                            {
                                isEligible = true;
                            }
                        }
                    }
                }

                if (!isEligible)
                {
                    pnlBarAccountNotEligible.Visible = true;
                    pnlBarAccountEligible.Visible = false;
                    return;
                }

                pnlBarAccountNotEligible.Visible = false;
                pnlBarAccountEligible.Visible = true;

                lblBarSystemType.Text = (barCategory == BarDatabaseHelper.SystemSeniorSailors)
                    ? "Senior Sailors' Wardroom Bar"
                    : "Officers' Wardroom Bar";

                // 2. Query target Bar DB
                using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection(barCategory))
                {
                    barConn.Open();

                    // Load Monthly Bills History
                    string billsSql = @"
                        SELECT 
                            BillingMonthYear, 
                            PreviousOutstanding, 
                            CurrentConsumption, 
                            ConsolidatedTotal, 
                            DirectPaidAmount, 
                            ConfirmedSalaryDeduction, 
                            PendingRecoveryBalance, 
                            BillStatus 
                        FROM dbo.Bar_Monthly_Bills 
                        WHERE CustomerNIC = @nic 
                        ORDER BY BillingMonthYear DESC";

                    DataTable dtBills = new DataTable();
                    using (SqlCommand cmdBills = new SqlCommand(billsSql, barConn))
                    {
                        cmdBills.Parameters.AddWithValue("@nic", nic.Trim());
                        SqlDataAdapter da = new SqlDataAdapter(cmdBills);
                        da.Fill(dtBills);
                    }
                    gvProfileBarBills.DataSource = dtBills;
                    gvProfileBarBills.DataBind();

                    // Load KPI Summaries from current month or latest bill
                    string currentMonth = DateTime.Now.ToString("yyyy-MM");
                    DataRow currentBill = null;
                    foreach (DataRow r in dtBills.Rows)
                    {
                        if (r["BillingMonthYear"].ToString() == currentMonth)
                        {
                            currentBill = r;
                            break;
                        }
                    }

                    if (currentBill != null)
                    {
                        lblBarCurrMonthCons.Text = Convert.ToDecimal(currentBill["CurrentConsumption"]).ToString("N2");
                        lblBarPrevOutstanding.Text = Convert.ToDecimal(currentBill["PreviousOutstanding"]).ToString("N2");
                        lblBarDirectPaid.Text = Convert.ToDecimal(currentBill["DirectPaidAmount"]).ToString("N2");
                        lblBarSalaryDeduct.Text = Convert.ToDecimal(currentBill["ConfirmedSalaryDeduction"]).ToString("N2");
                        lblBarPendingBalance.Text = Convert.ToDecimal(currentBill["PendingRecoveryBalance"]).ToString("N2");
                    }
                    else
                    {
                        // Calculate live consumption in current month if no bill generated yet
                        DateTime mStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        using (SqlCommand cmdLive = new SqlCommand("SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Bar_Sales_Headers WHERE CustomerNIC = @nic AND CustomerType = 'MonthlyAccount' AND SaleDate >= @mStart", barConn))
                        {
                            cmdLive.Parameters.AddWithValue("@nic", nic.Trim());
                            cmdLive.Parameters.AddWithValue("@mStart", mStart);
                            var obj = cmdLive.ExecuteScalar();
                            decimal curr = (obj != null && obj != DBNull.Value) ? Convert.ToDecimal(obj) : 0;
                            lblBarCurrMonthCons.Text = curr.ToString("N2");
                        }

                        // Pending balance sum
                        using (SqlCommand cmdPending = new SqlCommand("SELECT ISNULL(SUM(PendingRecoveryBalance), 0) FROM dbo.Bar_Monthly_Bills WHERE CustomerNIC = @nic", barConn))
                        {
                            cmdPending.Parameters.AddWithValue("@nic", nic.Trim());
                            var obj = cmdPending.ExecuteScalar();
                            decimal p = (obj != null && obj != DBNull.Value) ? Convert.ToDecimal(obj) : 0;
                            lblBarPendingBalance.Text = p.ToString("N2");
                        }
                    }

                    // Load Recent Consumption Tickets
                    string ticketsSql = @"
                        SELECT TOP 15 
                            s.ReceiptNo, 
                            s.SaleDate, 
                            l.StationName, 
                            s.TotalAmount 
                        FROM dbo.Bar_Sales_Headers s
                        INNER JOIN dbo.Bar_Locations l ON s.LocationID = l.LocationID
                        WHERE s.CustomerNIC = @nic 
                        ORDER BY s.SaleID DESC";

                    using (SqlCommand cmdTickets = new SqlCommand(ticketsSql, barConn))
                    {
                        cmdTickets.Parameters.AddWithValue("@nic", nic.Trim());
                        SqlDataAdapter da = new SqlDataAdapter(cmdTickets);
                        DataTable dtTickets = new DataTable();
                        da.Fill(dtTickets);

                        gvProfileRecentConsumption.DataSource = dtTickets;
                        gvProfileRecentConsumption.DataBind();
                    }

                    // Populate statement filter years and load current month statement
                    PopulateStatementYearFilter(barConn, nic.Trim());
                    int currYear = DateTime.Now.Year;
                    int currMonth = DateTime.Now.Month;
                    if (ddlStatementMonth.Items.FindByValue(currMonth.ToString()) != null)
                    {
                        ddlStatementMonth.SelectedValue = currMonth.ToString();
                    }
                    LoadFilteredBarAccountStatement(currYear, currMonth);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading bar account details: " + ex.Message);
            }
        }

        private void PopulateStatementYearFilter(SqlConnection barConn, string nic)
        {
            if (ddlStatementYear.Items.Count > 0) return;

            int currentYear = DateTime.Now.Year;
            var years = new HashSet<int> { currentYear, currentYear - 1, currentYear - 2 };

            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT YEAR(SaleDate) AS TxYear FROM dbo.Bar_Sales_Headers WHERE CustomerNIC = @nic AND SaleDate IS NOT NULL", barConn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            if (int.TryParse(rdr["TxYear"]?.ToString(), out int y))
                                years.Add(y);
                        }
                    }
                }
            }
            catch { }

            ddlStatementYear.Items.Clear();
            ddlStatementYear.Items.Add(new ListItem("All Years", "0"));

            var sortedYears = years.OrderByDescending(y => y);
            foreach (var y in sortedYears)
            {
                ddlStatementYear.Items.Add(new ListItem(y.ToString(), y.ToString()));
            }

            if (ddlStatementYear.Items.FindByValue(currentYear.ToString()) != null)
            {
                ddlStatementYear.SelectedValue = currentYear.ToString();
            }
        }

        private void LoadFilteredBarAccountStatement(int year, int month)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic)) return;

            try
            {
                string barCategory = BarDatabaseHelper.ResolveUserBarCategory(nic);
                using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection(barCategory))
                {
                    barConn.Open();

                    string sql = @"
                        SELECT 
                            s.SaleID,
                            s.ReceiptNo,
                            s.SaleDate,
                            ISNULL(l.StationName, 'Main Station') AS StationName,
                            i.ItemName,
                            d.Quantity,
                            ISNULL(d.ServingUnit, i.SalesUnit) AS ServingUnit,
                            d.UnitPrice,
                            d.SubTotal,
                            s.TotalAmount AS BillTotal,
                            s.CustomerType,
                            ISNULL(b.BillStatus, CASE WHEN s.CustomerType = 'DirectCash' THEN 'Paid (Cash)' ELSE 'Monthly Account' END) AS PaymentStatus
                        FROM dbo.Bar_Sales_Headers s
                        INNER JOIN dbo.Bar_Sale_Details d ON s.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        LEFT JOIN dbo.Bar_Locations l ON s.LocationID = l.LocationID
                        LEFT JOIN dbo.Bar_Monthly_Bills b ON b.CustomerNIC = s.CustomerNIC 
                            AND b.BillingMonthYear = FORMAT(s.SaleDate, 'yyyy-MM')
                        WHERE s.CustomerNIC = @nic ";

                    if (year > 0)
                    {
                        sql += " AND YEAR(s.SaleDate) = @year ";
                    }
                    if (month > 0)
                    {
                        sql += " AND MONTH(s.SaleDate) = @month ";
                    }

                    sql += " ORDER BY s.SaleDate DESC, s.SaleID DESC, d.SaleDetailID ASC";

                    DataTable dt = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, barConn))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic.Trim());
                        if (year > 0) cmd.Parameters.AddWithValue("@year", year);
                        if (month > 0) cmd.Parameters.AddWithValue("@month", month);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }

                    decimal periodTotal = 0;
                    var distinctReceipts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (DataRow r in dt.Rows)
                    {
                        periodTotal += Convert.ToDecimal(r["SubTotal"]);
                        string rcpt = r["ReceiptNo"]?.ToString();
                        if (!string.IsNullOrEmpty(rcpt))
                            distinctReceipts.Add(rcpt);
                    }

                    lblStatementMonthlyTotal.Text = periodTotal.ToString("N2");
                    lblStatementTxCount.Text = distinctReceipts.Count.ToString();

                    if (year > 0 && month > 0)
                    {
                        string monthName = new DateTime(year, month, 1).ToString("MMMM");
                        lblActiveStatementPeriod.Text = $"{monthName} {year}";
                    }
                    else if (year > 0 && month == 0)
                    {
                        lblActiveStatementPeriod.Text = $"Full Year {year}";
                    }
                    else
                    {
                        lblActiveStatementPeriod.Text = "All Historical Statements";
                    }

                    if (year > 0 && month > 0)
                    {
                        string ym = $"{year:D4}-{month:D2}";
                        using (SqlCommand cmdBill = new SqlCommand("SELECT TOP 1 BillStatus FROM dbo.Bar_Monthly_Bills WHERE CustomerNIC = @nic AND BillingMonthYear = @ym", barConn))
                        {
                            cmdBill.Parameters.AddWithValue("@nic", nic.Trim());
                            cmdBill.Parameters.AddWithValue("@ym", ym);
                            var obj = cmdBill.ExecuteScalar();
                            if (obj != null && obj != DBNull.Value)
                            {
                                string status = obj.ToString();
                                lblStatementBillStatus.Text = status;
                                lblStatementBillStatus.CssClass = GetBillBadge(status);
                                divStatementPeriodStatus.Visible = true;
                            }
                            else
                            {
                                lblStatementBillStatus.Text = "In Progress";
                                lblStatementBillStatus.CssClass = "badge bg-info text-dark";
                                divStatementPeriodStatus.Visible = true;
                            }
                        }
                    }
                    else
                    {
                        divStatementPeriodStatus.Visible = false;
                    }

                    if (dt.Rows.Count > 0)
                    {
                        pnlNoStatementTransactions.Visible = false;
                        pnlItemizedStatementTable.Visible = true;
                        gvProfileItemizedStatement.DataSource = dt;
                        gvProfileItemizedStatement.DataBind();
                    }
                    else
                    {
                        pnlNoStatementTransactions.Visible = true;
                        pnlItemizedStatementTable.Visible = false;
                        gvProfileItemizedStatement.DataSource = null;
                        gvProfileItemizedStatement.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadFilteredBarAccountStatement error: " + ex.Message);
            }
        }

        protected void btnFilterStatement_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "barAccount";
            int y = 0, m = 0;
            int.TryParse(ddlStatementYear.SelectedValue, out y);
            int.TryParse(ddlStatementMonth.SelectedValue, out m);
            LoadFilteredBarAccountStatement(y, m);
        }

        protected void btnResetStatementFilter_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "barAccount";
            int currYear = DateTime.Now.Year;
            int currMonth = DateTime.Now.Month;
            if (ddlStatementYear.Items.FindByValue(currYear.ToString()) != null)
                ddlStatementYear.SelectedValue = currYear.ToString();
            if (ddlStatementMonth.Items.FindByValue(currMonth.ToString()) != null)
                ddlStatementMonth.SelectedValue = currMonth.ToString();

            LoadFilteredBarAccountStatement(currYear, currMonth);
        }

        protected void btnViewAllStatements_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "barAccount";
            ddlStatementYear.SelectedValue = "0";
            ddlStatementMonth.SelectedValue = "0";
            LoadFilteredBarAccountStatement(0, 0);
        }

        public string GetPaymentStatusBadge(string status)
        {
            switch (status)
            {
                case "FullySettled":
                case "Paid (Cash)":
                    return "badge bg-success";
                case "PartiallySettled":
                    return "badge bg-info text-dark";
                case "RecoveryRequested":
                    return "badge bg-warning text-dark";
                case "Monthly Account":
                    return "badge bg-primary";
                default:
                    return "badge bg-secondary";
            }
        }

        public string GetBillBadge(string status)
        {
            switch (status)
            {
                case "FullySettled": return "badge bg-success";
                case "PartiallySettled": return "badge bg-info text-dark";
                case "RecoveryRequested": return "badge bg-warning text-dark";
                default: return "badge bg-danger";
            }
        }

        #endregion
    }
}
