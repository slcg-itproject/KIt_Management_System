using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Member_Management : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (AccessControlService.IsQuickActivationUrl(Request.RawUrl))
            {
                adminPanel.Visible = false;
                quickActivatePanel.Visible = true;
                if (!IsPostBack) btnActivateQuick.Enabled = false;
                return;
            }
            quickActivatePanel.Visible = false;
            bool canManageQueue = AccessControlService.IsAdministratorForCurrentUser() || AccessControlService.HasAccess(Request.RawUrl);
            pnlPendingRequests.Visible = canManageQueue;
            if (!IsPostBack)
            {
                if (canManageQueue)
                {
                    LoadPendingRegistrationRequests();
                }
                LoadAllMembers();
                ClearForm();

                // Check if directed here to suspend a specific member (e.g. from SLCGService)
                string reqNic = Request.QueryString["nic"];
                if (!string.IsNullOrEmpty(reqNic))
                {
                    txtMemberSearchValue.Text = reqNic.Trim();
                    ddlMemberSearchType.SelectedValue = "NIC_Number";
                    GetMemberByNIC(reqNic.Trim());
                }
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (hdnAdminVerifyPassword != null)
                hdnAdminVerifyPassword.Value = string.Empty;
        }

        private void LoadPendingRegistrationRequests()
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() && !AccessControlService.HasAccess(Request.RawUrl))
            {
                pnlPendingRequests.Visible = false;
                return;
            }

            pnlPendingRequests.Visible = true;
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        NIC_Number,
                        COALESCE(NULLIF(LTRIM(RTRIM(Name_with_Initials)), ''), LTRIM(RTRIM(ISNULL(Initials, '') + ' ' + ISNULL(SurName, '')))) AS DisplayName,
                        Login_ID,
                        LTRIM(RTRIM(ISNULL(NAVY_Official_Number, ''))) AS NAVY_Official_Number,
                        LTRIM(RTRIM(ISNULL(SLCG_Official_Number, ''))) AS SLCG_Official_Number,
                        ISNULL(NULLIF(LTRIM(RTRIM(SLCG_Appoinment)), ''), '-') AS SLCG_Appoinment,
                        ISNULL(NULLIF(LTRIM(RTRIM(email)), ''), '-') AS email,
                        ISNULL(NULLIF(LTRIM(RTRIM(Contact_No)), ''), '-') AS Contact_No,
                        LTRIM(RTRIM(ISNULL(U_Status, ''))) AS U_Status
                    FROM dbo.Member_Sign_Up
                    WHERE LTRIM(RTRIM(ISNULL(U_Status, ''))) = 'Pending'
                    ORDER BY DisplayName, NIC_Number", con))
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    gvPendingRequests.DataSource = dt;
                    gvPendingRequests.DataBind();

                    int count = dt.Rows.Count;
                    lblPendingRequestCount.Text = count == 1 ? "1 Pending Request" : $"{count} Pending Requests";
                    pnlNoPendingRequests.Visible = count == 0;
                    gvPendingRequests.Visible = count > 0;
                }
            }
            catch (Exception ex)
            {
                lblPendingRequestCount.Text = "Error";
                ShowAlert("Error loading pending registration queue: " + ex.Message, "error");
            }
        }

        private void OpenReviewModal(string nicNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP 1 NIC_Number, Initials, SurName, Name_with_Initials, Login_ID,
                           NAVY_Official_Number, SLCG_ID_TYPE, SLCG_Official_Number,
                           SLCG_Appoinment, email, Contact_No, Contact_No1
                    FROM dbo.Member_Sign_Up
                    WHERE NIC_Number = @NIC", con))
                {
                    cmd.Parameters.AddWithValue("@NIC", nicNumber);
                    con.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            ShowAlert("Member record not found.", "error");
                            return;
                        }

                        string fullName = Convert.ToString(dr["Name_with_Initials"]);
                        if (string.IsNullOrWhiteSpace(fullName))
                            fullName = (Convert.ToString(dr["Initials"]) + " " + Convert.ToString(dr["SurName"])).Trim();

                        string loginId = Convert.ToString(dr["Login_ID"]);
                        hfReviewNic.Value = Convert.ToString(dr["NIC_Number"]);
                        hfReviewLoginId.Value = loginId;

                        lblRevName.Text = Server.HtmlEncode(fullName);
                        lblRevNic.Text = Server.HtmlEncode(Convert.ToString(dr["NIC_Number"]));
                        lblRevLoginId.Text = Server.HtmlEncode(loginId);
                        lblRevNavyNo.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(Convert.ToString(dr["NAVY_Official_Number"])) ? "-" : Convert.ToString(dr["NAVY_Official_Number"]));
                        string slcgCombined = (Convert.ToString(dr["SLCG_ID_TYPE"]) + " " + Convert.ToString(dr["SLCG_Official_Number"])).Trim();
                        lblRevSlcgNo.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(slcgCombined) ? "-" : slcgCombined);
                        lblRevAppointment.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(Convert.ToString(dr["SLCG_Appoinment"])) ? "-" : Convert.ToString(dr["SLCG_Appoinment"]));
                        lblRevEmail.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(Convert.ToString(dr["email"])) ? "-" : Convert.ToString(dr["email"]));

                        string c1 = Convert.ToString(dr["Contact_No"]);
                        string c2 = Convert.ToString(dr["Contact_No1"]);
                        lblRevContact.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(c2) ? (string.IsNullOrWhiteSpace(c1) ? "-" : c1) : $"{c1} / {c2}");

                        string block = ActivationBlockReason(nicNumber);
                        if (block == null)
                        {
                            lblRevHrmsStatus.Text = "Verified Active in HRMS";
                            lblRevHrmsStatus.CssClass = "small font-weight-bold text-success";
                        }
                        else
                        {
                            lblRevHrmsStatus.Text = Server.HtmlEncode(block);
                            lblRevHrmsStatus.CssClass = "small font-weight-bold text-warning";
                        }
                    }
                }

                pnlMemberReviewModal.Visible = true;
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading review details: " + ex.Message, "error");
            }
        }

        protected void btnCloseReviewModal_Click(object sender, EventArgs e)
        {
            pnlMemberReviewModal.Visible = false;
        }

        protected void btnLoadToFormOnly_Click(object sender, EventArgs e)
        {
            string nicNumber = hfReviewNic.Value;
            pnlMemberReviewModal.Visible = false;
            if (!string.IsNullOrWhiteSpace(nicNumber))
            {
                txtNICNumber.Text = nicNumber;
                txtMemberSearchValue.Text = nicNumber;
                ddlMemberSearchType.SelectedValue = "NIC_Number";
                GetMemberByNIC(nicNumber);
            }
        }

        protected void btnProceedToApproval_Click(object sender, EventArgs e)
        {
            string nicNumber = hfReviewNic.Value;
            string loginId = hfReviewLoginId.Value;
            if (string.IsNullOrWhiteSpace(nicNumber))
            {
                pnlMemberReviewModal.Visible = false;
                return;
            }
            Response.Redirect(
                $"~/Permission_Management.aspx?nic={Server.UrlEncode(nicNumber)}&login={Server.UrlEncode(loginId ?? "")}&approve=1",
                false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnRefreshPending_Click(object sender, EventArgs e)
        {
            LoadPendingRegistrationRequests();
            LoadAllMembers();
        }

        private bool VerifyCurrentAdminPassword(string actionDescription)
        {
            string enteredPassword = hdnAdminVerifyPassword.Value ?? "";
            hdnAdminVerifyPassword.Value = string.Empty;

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                Session["NIC_Number"] as string,
                Session["Login_ID"] as string,
                enteredPassword,
                out pwdError))
            {
                ShowAlert(string.IsNullOrWhiteSpace(pwdError)
                    ? $"Password verification failed. {actionDescription} cancelled."
                    : pwdError, "error");
                return false;
            }
            return true;
        }

        protected void gvPendingRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() && !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            string nicNumber = Convert.ToString(e.CommandArgument)?.Trim();
            if (string.IsNullOrWhiteSpace(nicNumber))
            {
                ShowAlert("Invalid member NIC.", "error");
                return;
            }

            if (string.Equals(e.CommandName, "ReviewRequest", StringComparison.OrdinalIgnoreCase))
            {
                OpenReviewModal(nicNumber);
                return;
            }

            if (string.Equals(e.CommandName, "ApproveRequest", StringComparison.OrdinalIgnoreCase))
            {
                if (!VerifyCurrentAdminPassword("Approval"))
                    return;

                var block = ActivationBlockReason(nicNumber);
                if (block != null)
                {
                    ShowAlert(block, "warning");
                    return;
                }

                try
                {
                    using (SqlConnection con = new SqlConnection(strcon))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Member_Sign_Up SET U_Status = 'Active' WHERE NIC_Number = @NIC", con))
                        {
                            cmd.Parameters.AddWithValue("@NIC", nicNumber);
                            int affected = cmd.ExecuteNonQuery();
                            if (affected == 0)
                            {
                                ShowAlert("Registration request record not found.", "error");
                                return;
                            }
                        }

                        try
                        {
                            using (SqlCommand audit = new SqlCommand(
                                "INSERT INTO dbo.PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@target, 'RegistrationApproved', 'Pending user registration approved by System Administrator', @actor)", con))
                            {
                                audit.Parameters.AddWithValue("@target", nicNumber);
                                audit.Parameters.AddWithValue("@actor", Convert.ToString(Session["Login_ID"]) ?? "system");
                                audit.ExecuteNonQuery();
                            }
                        }
                        catch { }
                    }

                    LoadPendingRegistrationRequests();
                    LoadAllMembers();
                    GetMemberByNIC(nicNumber);
                    ShowAlert("Registration request approved and account activated.", "success");
                }
                catch (Exception ex)
                {
                    ShowAlert("Error approving registration request: " + ex.Message, "error");
                }
                return;
            }

            if (string.Equals(e.CommandName, "RejectRequest", StringComparison.OrdinalIgnoreCase))
            {
                if (!VerifyCurrentAdminPassword("Rejection"))
                    return;

                if (PermissionManager.IsProtectedSuperAdminNic(nicNumber))
                {
                    ShowAlert("This protected administrator account cannot be rejected.", "warning");
                    return;
                }

                try
                {
                    using (SqlConnection con = new SqlConnection(strcon))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Member_Sign_Up SET U_Status = 'Deactive' WHERE NIC_Number = @NIC", con))
                        {
                            cmd.Parameters.AddWithValue("@NIC", nicNumber);
                            int affected = cmd.ExecuteNonQuery();
                            if (affected == 0)
                            {
                                ShowAlert("Registration request record not found.", "error");
                                return;
                            }
                        }

                        try
                        {
                            using (SqlCommand audit = new SqlCommand(
                                "INSERT INTO dbo.PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@target, 'RegistrationRejected', 'Pending user registration rejected by System Administrator', @actor)", con))
                            {
                                audit.Parameters.AddWithValue("@target", nicNumber);
                                audit.Parameters.AddWithValue("@actor", Convert.ToString(Session["Login_ID"]) ?? "system");
                                audit.ExecuteNonQuery();
                            }
                        }
                        catch { }
                    }

                    LoadPendingRegistrationRequests();
                    LoadAllMembers();
                    if (string.Equals(txtNICNumber.Text.Trim(), nicNumber, StringComparison.OrdinalIgnoreCase))
                    {
                        GetMemberByNIC(nicNumber);
                    }
                    ShowAlert("Registration request rejected and account set to Deactive.", "success");
                }
                catch (Exception ex)
                {
                    ShowAlert("Error rejecting registration request: " + ex.Message, "error");
                }
            }
        }

        protected void btnLookupActivation_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.IsQuickActivationUrl(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            var nic = quickNic.Text.Trim();
            if (string.IsNullOrWhiteSpace(nic)) { quickStatus.Text = "Enter a member NIC."; btnActivateQuick.Enabled = false; return; }
            using (var connection = new SqlConnection(strcon))
            using (var command = new SqlCommand("SELECT TOP 1 Name_with_Initials,U_Status FROM dbo.Member_Sign_Up WHERE NIC_Number=@nic", connection))
            {
                command.Parameters.AddWithValue("@nic", nic);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) { quickStatus.Text = "Member not found."; btnActivateQuick.Enabled = false; return; }
                    quickStatus.Text = Server.HtmlEncode(Convert.ToString(reader[0])) + " — current status: " + Server.HtmlEncode(Convert.ToString(reader[1]));
                }
            }
            var block = ActivationBlockReason(nic);
            btnActivateQuick.Enabled = block == null;
            btnActivateQuick.ToolTip = block ?? "Activate Account";
            if (block != null) quickStatus.Text += " · " + Server.HtmlEncode(block);
        }

        protected void btnActivateQuick_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.IsQuickActivationUrl(Request.RawUrl) || !AccessControlService.HasAccess(Request.RawUrl))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            var nic = quickNic.Text.Trim();
            var block = ActivationBlockReason(nic);
            if (block != null) { quickStatus.Text = Server.HtmlEncode(block); btnActivateQuick.Enabled = false; return; }
            try
            {
                using (var connection = new SqlConnection(strcon))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var command = new SqlCommand("UPDATE dbo.Member_Sign_Up SET U_Status='Active' WHERE NIC_Number=@nic", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@nic", nic);
                            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Member was not found.");
                        }
                        using (var audit = new SqlCommand("INSERT INTO dbo.PermissionAuditLog(TargetLoginID,ActionType,PermissionDetails,PerformedBy) VALUES(@target,'QuickActivate','Account activated after HRMS availability check',@actor)", connection, transaction))
                        {
                            audit.Parameters.AddWithValue("@target", nic);
                            audit.Parameters.AddWithValue("@actor", Convert.ToString(Session["Login_ID"]));
                            audit.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
                quickStatus.Text = "Account activated for " + Server.HtmlEncode(nic) + ".";
            }
            catch { quickStatus.Text = "Account activation failed. Please contact an administrator."; }
        }

        // Load all members into grid
        private void LoadAllMembers(string filterColumn = null, string filterValue = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    string query = @"
                        SELECT 
                            NIC_Number, 
                            ISNULL(Initials, '') + ' ' + ISNULL(SurName, '') AS Name_with_Initials,
                            email, 
                            Contact_No, 
                            NAVY_Official_Number,
                            Login_ID, 
                            User_type, 
                            U_Status, 
                            Clearance_level 
                        FROM Member_Sign_Up";

                    if (!string.IsNullOrEmpty(filterValue))
                    {
                        if (string.Equals(filterColumn, "ALL", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(filterColumn))
                        {
                            query += @" WHERE NIC_Number LIKE @FilterValue
                                           OR Initials LIKE @FilterValue
                                           OR SurName LIKE @FilterValue
                                           OR Name_with_Initials LIKE @FilterValue
                                           OR NAVY_Official_Number LIKE @FilterValue
                                           OR SLCG_Official_Number LIKE @FilterValue
                                           OR Login_ID LIKE @FilterValue
                                           OR email LIKE @FilterValue
                                           OR Contact_No LIKE @FilterValue";
                        }
                        else
                        {
                            query += " WHERE " + filterColumn + " LIKE @FilterValue";
                        }
                    }

                    query += " ORDER BY Name_with_Initials";

                    SqlCommand cmd = new SqlCommand(query, con);

                    if (!string.IsNullOrEmpty(filterValue))
                    {
                        cmd.Parameters.AddWithValue("@FilterValue", "%" + filterValue + "%");
                    }

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }

                ClientScript.RegisterStartupScript(this.GetType(), "refreshTable", "refreshDataTable();", true);
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading members: " + ex.Message, "error");
            }
        }

        // Search member by multiple criteria
        protected void btnSearchMember_Click(object sender, EventArgs e)
        {
            string searchType = ddlMemberSearchType.SelectedValue;
            string searchValue = txtMemberSearchValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                ShowAlert("Please enter a search value", "warning");
                return;
            }

            GetMemberByMultipleCriteria(searchType, searchValue);
        }

        // Get member by multiple search criteria
        private void GetMemberByMultipleCriteria(string searchType, string searchValue)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    string query = "SELECT * FROM Member_Sign_Up WHERE " + searchType + " = @SearchValue";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SearchValue", searchValue);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            LoadMemberDataToForm(dr);
                        }
                        ShowAlert("Member found successfully", "success");

                        // Refresh grid with filtered results
                        LoadAllMembers(searchType, searchValue);
                    }
                    else
                    {
                        ShowAlert("No member found with this " + ddlMemberSearchType.SelectedItem.Text, "info");
                        ClearForm();
                        LoadAllMembers();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error searching member: " + ex.Message, "error");
            }
        }

        // Load member data from DataReader to form
        private void LoadMemberDataToForm(SqlDataReader dr)
        {
            // NIC Number
            txtMemberSearchValue.Text = dr["NIC_Number"]?.ToString() ?? "";
            txtNICNumber.Text = dr["NIC_Number"]?.ToString() ?? "";

            // Name with Initials - combine Initials and Surname
            string initials = dr["Initials"]?.ToString() ?? "";
            string surname = dr["SurName"]?.ToString() ?? "";
            string nameWithInitials = "";

            if (!string.IsNullOrEmpty(initials) && !string.IsNullOrEmpty(surname))
            {
                nameWithInitials = initials + " " + surname;
                txtNameWithInitials.Text = nameWithInitials;
            }
            else if (!string.IsNullOrEmpty(dr["Name_with_Initials"]?.ToString()))
            {
                txtNameWithInitials.Text = dr["Name_with_Initials"]?.ToString() ?? "";
            }

            // Store initials and surname separately
            txtInitials.Text = initials;
            txtSurname.Text = surname;

            // Contact numbers
            txtPrimaryContact.Text = dr["Contact_No"]?.ToString() ?? "";
            txtSecondaryContact.Text = dr["Contact_No1"]?.ToString() ?? "";

            // Email
            txtEmail.Text = dr["email"]?.ToString() ?? "";

            // NAVY Official Number
            txtNavyNumber.Text = dr["NAVY_Official_Number"]?.ToString() ?? "";

            // Login Credentials
            txtLoginID.Text = dr["Login_ID"]?.ToString() ?? "";
            txtCurrentPassword.Text = dr["UPassword"]?.ToString() ?? "";

            // Status
            txtAccountStatus.Text = dr["U_Status"]?.ToString() ?? "";

            // Additional fields
            txtSLCGIDType.Text = dr["SLCG_ID_TYPE"]?.ToString() ?? "";
            txtSLCGOfficialNumber.Text = dr["SLCG_Official_Number"]?.ToString() ?? "";

            // Set dropdown values
            if (ddlUserType.Items.FindByValue(dr["User_type"]?.ToString() ?? "") != null)
                ddlUserType.SelectedValue = dr["User_type"]?.ToString() ?? "";

            if (ddlClearanceLevel.Items.FindByValue(dr["Clearance_level"]?.ToString() ?? "") != null)
                ddlClearanceLevel.SelectedValue = dr["Clearance_level"]?.ToString() ?? "";
            ApplySelectedMemberControls();
        }

        private void ApplySelectedMemberControls()
        {
            var protectedAccount = PermissionManager.IsProtectedSuperAdminNic(txtNICNumber.Text) ||
                AccessControlService.IsProtectedOfficial(txtNavyNumber.Text);
            btnDeactivate.Enabled = !protectedAccount;
            btnSuspend.Enabled = !protectedAccount;
            btnDeleteUser.Enabled = !protectedAccount;
            btnUpdateAdditional.Enabled = !protectedAccount;
            ddlUserType.Enabled = !protectedAccount;
            if (protectedAccount)
            {
                ddlUserType.SelectedValue = "Super Admin";
                btnDeactivate.ToolTip = btnSuspend.ToolTip = btnDeleteUser.ToolTip =
                    "Protected System Administrator account cannot be deactivated or downgraded.";
            }
            var block = ActivationBlockReason(txtNICNumber.Text);
            btnActivate.Enabled = block == null;
            btnActivate.ToolTip = block ?? "Activate Account";
        }

        private string ActivationBlockReason(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return "Select a member first.";
            try
            {
                string navy, slcg;
                using (var members = new SqlConnection(strcon))
                using (var command = new SqlCommand("SELECT TOP 1 NAVY_Official_Number,SLCG_Official_Number FROM dbo.Member_Sign_Up WHERE NIC_Number=@nic", members))
                {
                    command.Parameters.AddWithValue("@nic", nic.Trim());
                    members.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return "Member record was not found.";
                        navy = Convert.ToString(reader[0]); slcg = Convert.ToString(reader[1]);
                    }
                }
                var hrms = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
                using (var connection = new SqlConnection(hrms))
                using (var command = new SqlCommand(@"SELECT TOP 1 AVAILABILITY FROM dbo.SLCG_Person
WHERE NATIONAL_ID=@nic OR (@navy IS NOT NULL AND OCGN_SLCG_number=@navy)
OR (@slcg IS NOT NULL AND OCGN_SLCG_number=@slcg)
ORDER BY CASE WHEN NATIONAL_ID=@nic THEN 0 ELSE 1 END", connection))
                {
                    command.Parameters.AddWithValue("@nic", nic.Trim());
                    command.Parameters.AddWithValue("@navy", string.IsNullOrWhiteSpace(navy) ? (object)DBNull.Value : navy.Trim());
                    command.Parameters.AddWithValue("@slcg", string.IsNullOrWhiteSpace(slcg) ? (object)DBNull.Value : slcg.Trim());
                    connection.Open();
                    var value = command.ExecuteScalar();
                    if (value == null || value == DBNull.Value) return "Account activation suspended: HRMS availability could not be verified.";
                    return string.Equals(Convert.ToString(value).Trim(), "OUT OF STATION", StringComparison.OrdinalIgnoreCase)
                        ? "Account activation suspended: member is OUT OF STATION." : null;
                }
            }
            catch { return "Account activation suspended: HRMS availability could not be verified."; }
        }

        // Update Additional Information (User Type and Clearance Level)
        protected void btnUpdateAdditional_Click(object sender, EventArgs e)
        {
            if (PermissionManager.IsProtectedSuperAdminNic(txtNICNumber.Text))
            { ShowAlert("This super administrator's role and clearance cannot be changed.", "warning"); return; }
            if (string.IsNullOrWhiteSpace(txtNICNumber.Text))
            {
                ShowAlert("Please search for a member first", "warning");
                return;
            }

            if (!CheckIfMemberExists(txtNICNumber.Text))
            {
                ShowAlert("Member not found. Please enter a valid NIC Number", "error");
                return;
            }

            string userType = ddlUserType.SelectedValue;
            string clearanceLevel = ddlClearanceLevel.SelectedValue;

            if (string.IsNullOrEmpty(userType) || string.IsNullOrEmpty(clearanceLevel))
            {
                ShowAlert("Please select both User Type and Clearance Level", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Member_Sign_Up SET User_type = @UserType, Clearance_level = @ClearanceLevel WHERE NIC_Number = @NIC", con);
                    cmd.Parameters.AddWithValue("@UserType", userType);
                    cmd.Parameters.AddWithValue("@ClearanceLevel", clearanceLevel);
                    cmd.Parameters.AddWithValue("@NIC", txtNICNumber.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("User Type and Clearance Level updated successfully", "success");
                LoadPendingRegistrationRequests();
                LoadAllMembers();

                // Refresh current member details
                GetMemberByNIC(txtNICNumber.Text);
            }
            catch (Exception ex)
            {
                ShowAlert("Error updating user settings: " + ex.Message, "error");
            }
        }

        // Reset password to default
        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (PermissionManager.IsProtectedSuperAdminNic(txtNICNumber.Text))
            { ShowAlert("This protected super administrator's password cannot be reset here.", "warning"); return; }
            if (string.IsNullOrWhiteSpace(txtNICNumber.Text))
            {
                ShowAlert("Please search for a member first", "warning");
                return;
            }

            if (!CheckIfMemberExists(txtNICNumber.Text))
            {
                ShowAlert("Member not found. Please enter a valid NIC Number", "error");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Member_Sign_Up SET UPassword = 'Test@123' WHERE NIC_Number = @NIC", con);
                    cmd.Parameters.AddWithValue("@NIC", txtNICNumber.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Password has been reset to: Test@123", "success");
                LoadAllMembers();
                GetMemberByNIC(txtNICNumber.Text);
            }
            catch (Exception ex)
            {
                ShowAlert("Error updating password: " + ex.Message, "error");
            }
        }

        // Activate account - Update U_Status to Active
        protected void btnActivate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNICNumber.Text))
            {
                ShowAlert("Please search for a member first", "warning");
                return;
            }
            UpdateMemberStatus(txtNICNumber.Text, "Active");
        }

        // Suspend account - Update U_Status to Pending
        protected void btnSuspend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNICNumber.Text))
            {
                ShowAlert("Please search for a member first", "warning");
                return;
            }
            UpdateMemberStatus(txtNICNumber.Text, "Pending");
        }

        // Deactivate account - Update U_Status to Deactive
        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNICNumber.Text))
            {
                ShowAlert("Please search for a member first", "warning");
                return;
            }
            UpdateMemberStatus(txtNICNumber.Text, "Deactive");
        }

        // Update member status
        private void UpdateMemberStatus(string nicNumber, string status)
        {
            if (!string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) &&
                PermissionManager.IsProtectedSuperAdminNic(nicNumber))
            { ShowAlert("This super administrator account cannot be suspended or deactivated.", "warning"); return; }
            if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                var block = ActivationBlockReason(nicNumber);
                if (block != null) { ShowAlert(block, "warning"); return; }
            }
            if (CheckIfMemberExists(nicNumber))
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strcon))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Member_Sign_Up SET U_Status = @Status WHERE NIC_Number = @NIC", con);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@NIC", nicNumber);
                        cmd.ExecuteNonQuery();
                    }

                    PermissionManager.LogUserActivity(
                        nicNumber,
                        status == "Active" ? "AccountActivated" : (status == "Deactive" ? "AccountDeactivated" : "AccountStatusUpdated"),
                        $"Account status updated to {status}",
                        "/Member_Management.aspx");

                    ShowAlert($"Member status has been updated to: {status}", "success");
                    LoadPendingRegistrationRequests();
                    LoadAllMembers();
                    GetMemberByNIC(nicNumber);
                }
                catch (Exception ex)
                {
                    ShowAlert("Error updating status: " + ex.Message, "error");
                }
            }
            else
            {
                ShowAlert("Member not found", "error");
            }
        }

        // Get member by NIC
        private void GetMemberByNIC(string nicNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Member_Sign_Up WHERE NIC_Number = @NIC", con);
                    cmd.Parameters.AddWithValue("@NIC", nicNumber);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            LoadMemberDataToForm(dr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading member details: " + ex.Message, "error");
            }
        }

        // Check if member exists
        private bool CheckIfMemberExists(string nicNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Member_Sign_Up WHERE NIC_Number = @NIC", con);
                    cmd.Parameters.AddWithValue("@NIC", nicNumber);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + ex.Message, "error");
                return false;
            }
        }

        // Delete member permanently
        private void DeleteMemberByID(string nicNumber)
        {
            if (PermissionManager.IsProtectedSuperAdminNic(nicNumber))
            { ShowAlert("This super administrator account cannot be deleted.", "warning"); return; }
            if (CheckIfMemberExists(nicNumber))
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strcon))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Member_Sign_Up WHERE NIC_Number = @NIC", con);
                        cmd.Parameters.AddWithValue("@NIC", nicNumber);
                        cmd.ExecuteNonQuery();
                    }

                    ShowAlert("Member has been permanently deleted", "success");
                    ClearForm();
                    LoadPendingRegistrationRequests();
                    LoadAllMembers();
                }
                catch (Exception ex)
                {
                    ShowAlert("Error deleting member: " + ex.Message, "error");
                }
            }
            else
            {
                ShowAlert("Member not found. Please enter a valid NIC Number", "error");
            }
        }

        // Delete button click handler
        protected void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNICNumber.Text))
            {
                ShowAlert("Please search for a member first", "warning");
                return;
            }
            DeleteMemberByID(txtNICNumber.Text);
        }

        // Clear form fields
        private void ClearForm()
        {
            txtMemberSearchValue.Text = "";
            txtNICNumber.Text = "";
            txtNameWithInitials.Text = "";
            txtInitials.Text = "";
            txtSurname.Text = "";
            txtPrimaryContact.Text = "";
            txtSecondaryContact.Text = "";
            txtEmail.Text = "";
            txtNavyNumber.Text = "";
            txtLoginID.Text = "";
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtAccountStatus.Text = "";
            txtSLCGIDType.Text = "";
            txtSLCGOfficialNumber.Text = "";
            txtSystemUserSearch.Text = "";

            if (ddlUserType.Items.Count > 0)
                ddlUserType.SelectedIndex = 0;
            if (ddlClearanceLevel.Items.Count > 0)
                ddlClearanceLevel.SelectedIndex = 0;
            btnActivate.Enabled = true;
            btnActivate.ToolTip = "Activate Account";
            btnSuspend.Enabled = btnDeactivate.Enabled = btnDeleteUser.Enabled = btnUpdateAdditional.Enabled = ddlUserType.Enabled = true;
        }

        // Unified LIKE Filter for System Users
        protected void btnFilterUsers_Click(object sender, EventArgs e)
        {
            string searchValue = txtSystemUserSearch.Text.Trim();
            LoadAllMembers("ALL", searchValue);
        }

        protected void btnClearUserFilter_Click(object sender, EventArgs e)
        {
            txtSystemUserSearch.Text = "";
            LoadAllMembers();
        }

        // GridView Row DataBound for custom styling
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer'";

                // Find status column (usually column 8)
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string cellText = e.Row.Cells[i].Text;
                    if (cellText == "Active")
                    {
                        e.Row.Cells[i].Text = "<span class='badge-status badge-active'><i class='fas fa-check-circle me-1'></i> Active</span>";
                    }
                    else if (cellText == "Pending")
                    {
                        e.Row.Cells[i].Text = "<span class='badge-status badge-pending'><i class='fas fa-clock me-1'></i> Pending</span>";
                    }
                    else if (cellText == "Deactive")
                    {
                        e.Row.Cells[i].Text = "<span class='badge-status badge-deactive'><i class='fas fa-ban me-1'></i> Deactivated</span>";
                    }
                }
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (string.Equals(e.CommandName, "ActivateUser", StringComparison.OrdinalIgnoreCase))
            {
                if (!VerifyCurrentAdminPassword("Activation")) return;
                string nicNumber = Convert.ToString(e.CommandArgument)?.Trim();
                if (!string.IsNullOrWhiteSpace(nicNumber))
                    UpdateMemberStatus(nicNumber, "Active");
            }
            else if (string.Equals(e.CommandName, "DeactivateUser", StringComparison.OrdinalIgnoreCase))
            {
                if (!VerifyCurrentAdminPassword("Deactivation")) return;
                string nicNumber = Convert.ToString(e.CommandArgument)?.Trim();
                if (!string.IsNullOrWhiteSpace(nicNumber))
                    UpdateMemberStatus(nicNumber, "Deactive");
            }
        }

        // GridView Selected Index Changed - Open Member Details Popup
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = GridView1.SelectedRow;
            if (row != null)
            {
                string nicNumber = GridView1.DataKeys[row.RowIndex].Value.ToString();
                OpenReviewModal(nicNumber);
            }
        }

        // Show SweetAlert notifications (C# 7.3 compatible)
        private void ShowAlert(string message, string type)
        {
            string icon = "";
            string title = "";

            if (type == "success")
            {
                icon = "success";
                title = "Success!";
            }
            else if (type == "error")
            {
                icon = "error";
                title = "Error!";
            }
            else if (type == "warning")
            {
                icon = "warning";
                title = "Warning!";
            }
            else
            {
                icon = "info";
                title = "Info";
            }

            string script = $@"<script>
                Swal.fire({{
                    title: '{title}',
                    text: '{message.Replace("'", "\\'")}',
                    icon: '{icon}',
                    confirmButtonColor: '#667eea'
                }});
            </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "alert", script);
        }
    }
}
