using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Password_Management : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (hdnPwdQueueAdminPassword != null)
                hdnPwdQueueAdminPassword.Value = string.Empty;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() && !AccessControlService.HasAccess(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadPendingPasswordRequests();
                LoadUsers();
            }
        }

        private void LoadPendingPasswordRequests()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var ensure = new SqlCommand(@"
IF OBJECT_ID('dbo.PasswordResetRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetRequests
    (
        RequestID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number NVARCHAR(30) NOT NULL,
        Login_ID NVARCHAR(100) NULL,
        FullName NVARCHAR(200) NULL,
        OfficialNumber NVARCHAR(60) NULL,
        PhoneNumber NVARCHAR(50) NULL,
        RequestStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        RequestedDate DATETIME NOT NULL DEFAULT GETDATE(),
        HandledBy NVARCHAR(100) NULL,
        HandledDate DATETIME NULL
    );
END", conn))
                    {
                        ensure.ExecuteNonQuery();
                    }

                    using (var cmd = new SqlCommand(@"
                        SELECT RequestID, RequestedDate, ISNULL(FullName, '-') AS FullName,
                               NIC_Number, ISNULL(Login_ID, '-') AS Login_ID,
                               ISNULL(OfficialNumber, '-') AS OfficialNumber,
                               ISNULL(PhoneNumber, '-') AS PhoneNumber
                        FROM dbo.PasswordResetRequests
                        WHERE RequestStatus = 'Pending'
                        ORDER BY RequestedDate DESC, RequestID DESC", conn))
                    {
                        var dt = new DataTable();
                        new SqlDataAdapter(cmd).Fill(dt);
                        gvPendingPwdQueue.DataSource = dt;
                        gvPendingPwdQueue.DataBind();
                        int count = dt.Rows.Count;
                        lblPendingPwdCount.Text = count == 1 ? "1 Pending" : $"{count} Pending";
                        pnlNoPendingPwd.Visible = count == 0;
                        gvPendingPwdQueue.Visible = count > 0;
                    }
                }
            }
            catch
            {
                lblPendingPwdCount.Text = "0 Pending";
                pnlNoPendingPwd.Visible = true;
                gvPendingPwdQueue.Visible = false;
            }
        }

        protected void btnRefreshPwdQueue_Click(object sender, EventArgs e)
        {
            LoadPendingPasswordRequests();
            LoadUsers(txtPwdUserSearch.Text);
        }

        protected void gvPendingPwdQueue_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int reqId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out reqId) || reqId <= 0) return;

            bool isHandle = string.Equals(e.CommandName, "HandlePwdRequest", StringComparison.OrdinalIgnoreCase);
            bool isReject = string.Equals(e.CommandName, "RejectPwdRequest", StringComparison.OrdinalIgnoreCase);
            if (!isHandle && !isReject) return;

            string adminPwd = hdnPwdQueueAdminPassword.Value ?? "";
            hdnPwdQueueAdminPassword.Value = string.Empty;

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(Session["NIC_Number"] as string, Session["Login_ID"] as string, adminPwd, out pwdError))
            {
                ShowFeedback(string.IsNullOrWhiteSpace(pwdError) ? "Administrator password verification failed." : pwdError, false);
                return;
            }

            if (isHandle)
            {
                string nic = null;
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT TOP 1 NIC_Number FROM dbo.PasswordResetRequests WHERE RequestID = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", reqId);
                    conn.Open();
                    nic = Convert.ToString(cmd.ExecuteScalar());
                }
                if (!string.IsNullOrWhiteSpace(nic))
                {
                    hfPendingRequestId.Value = reqId.ToString();
                    OpenResetPanelForNic(nic);
                }
            }
            else if (isReject)
            {

                string targetLogin = null;
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var getCmd = new SqlCommand("SELECT TOP 1 COALESCE(NULLIF(Login_ID,''), NIC_Number) FROM dbo.PasswordResetRequests WHERE RequestID = @rid", conn))
                    {
                        getCmd.Parameters.AddWithValue("@rid", reqId);
                        targetLogin = Convert.ToString(getCmd.ExecuteScalar());
                    }
                    using (var upd = new SqlCommand("UPDATE dbo.PasswordResetRequests SET RequestStatus = 'Rejected', HandledBy = @by, HandledDate = GETDATE() WHERE RequestID = @rid", conn))
                    {
                        upd.Parameters.AddWithValue("@by", Convert.ToString(Session["Login_ID"]) ?? "system");
                        upd.Parameters.AddWithValue("@rid", reqId);
                        upd.ExecuteNonQuery();
                    }
                }

                PermissionManager.LogUserActivity(targetLogin, "PasswordRequestRejected", $"Password reset request #{reqId} rejected", "/Password_Management.aspx");
                LoadPendingPasswordRequests();
                ShowFeedback("Password change request rejected.", true);
            }
        }

        private void LoadUsers(string filter = null)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                string sql = @"
                    SELECT
                        NIC_Number,
                        COALESCE(NULLIF(LTRIM(RTRIM(Name_with_Initials)), ''), LTRIM(RTRIM(ISNULL(Initials, '') + ' ' + ISNULL(SurName, '')))) AS DisplayName,
                        Login_ID,
                        ISNULL(NULLIF(LTRIM(RTRIM(NAVY_Official_Number)), ''), '-') AS NAVY_Official_Number,
                        User_type,
                        U_Status
                    FROM dbo.Member_Sign_Up
                    WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    sql += @" AND (NIC_Number LIKE @q
                                   OR Name_with_Initials LIKE @q
                                   OR Initials LIKE @q
                                   OR SurName LIKE @q
                                   OR Login_ID LIKE @q
                                   OR NAVY_Official_Number LIKE @q
                                   OR SLCG_Official_Number LIKE @q
                                   OR email LIKE @q)";
                    cmd.Parameters.AddWithValue("@q", "%" + filter.Trim() + "%");
                }

                sql += " ORDER BY DisplayName, NIC_Number";
                cmd.CommandText = sql;

                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                gvPwdUsers.DataSource = dt;
                gvPwdUsers.DataBind();
            }
        }

        protected void btnSearchPwdUsers_Click(object sender, EventArgs e)
        {
            LoadUsers(txtPwdUserSearch.Text);
        }

        protected void btnClearPwdUsers_Click(object sender, EventArgs e)
        {
            txtPwdUserSearch.Text = "";
            LoadUsers();
        }

        protected void gvPwdUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "SelectUserPwd", StringComparison.OrdinalIgnoreCase)) return;

            string nic = Convert.ToString(e.CommandArgument)?.Trim();
            if (string.IsNullOrWhiteSpace(nic)) return;

            hfPendingRequestId.Value = "";
            OpenResetPanelForNic(nic);
        }

        private void OpenResetPanelForNic(string nic)
        {

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 NIC_Number, Name_with_Initials, Login_ID, U_Status, User_type FROM dbo.Member_Sign_Up WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        hfTargetNic.Value = Convert.ToString(rdr["NIC_Number"]);
                        hfTargetLoginId.Value = Convert.ToString(rdr["Login_ID"]);
                        lblTargetUserInfo.Text =
                            $"<b>Name:</b> {Server.HtmlEncode(Convert.ToString(rdr["Name_with_Initials"]))} &nbsp;|&nbsp; " +
                            $"<b>NIC:</b> {Server.HtmlEncode(hfTargetNic.Value)} &nbsp;|&nbsp; " +
                            $"<b>Login ID:</b> {Server.HtmlEncode(hfTargetLoginId.Value)} &nbsp;|&nbsp; " +
                            $"<b>Status:</b> {Server.HtmlEncode(Convert.ToString(rdr["U_Status"]))}";
                        pnlResetUserPwd.Visible = true;
                        lblPwdMessage.Text = "";
                    }
                }
            }
        }

        protected void btnClosePwdPanel_Click(object sender, EventArgs e)
        {
            pnlResetUserPwd.Visible = false;
            hfTargetNic.Value = "";
            hfTargetLoginId.Value = "";
        }

        protected void btnSaveNewPwd_Click(object sender, EventArgs e)
        {
            string newPwd = txtNewUserPwd.Text ?? "";
            string confirmPwd = txtConfirmNewUserPwd.Text ?? "";

            if (string.IsNullOrWhiteSpace(newPwd) || newPwd.Length < 4)
            {
                ShowFeedback("Please enter a new password (at least 4 characters).", false);
                return;
            }
            if (!string.Equals(newPwd, confirmPwd, StringComparison.Ordinal))
            {
                ShowFeedback("New Password and Confirm Password do not match.", false);
                return;
            }

            ExecutePasswordUpdate(newPwd, false);
        }

        protected void btnSetDefaultPwd_Click(object sender, EventArgs e)
        {
            ExecutePasswordUpdate("Test@123", true);
        }

        private void ExecutePasswordUpdate(string newPassword, bool isDefaultReset)
        {
            string targetNic = (hfTargetNic.Value ?? "").Trim();
            string targetLogin = (hfTargetLoginId.Value ?? "").Trim();
            if (string.IsNullOrWhiteSpace(targetNic))
            {
                ShowFeedback("Please select a user first.", false);
                return;
            }

            string currentNic = Session["NIC_Number"] as string;
            if (PermissionManager.IsProtectedSuperAdminNic(targetNic) &&
                !string.Equals(currentNic?.Trim(), targetNic, StringComparison.OrdinalIgnoreCase))
            {
                ShowFeedback("A protected System Administrator password cannot be changed by another user.", false);
                return;
            }

            string adminPwd = txtAdminVerifyPwd.Text ?? "";
            txtAdminVerifyPwd.Text = string.Empty;
            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(currentNic, Session["Login_ID"] as string, adminPwd, out pwdError))
            {
                ShowFeedback(string.IsNullOrWhiteSpace(pwdError) ? "Administrator password verification failed." : pwdError, false);
                return;
            }

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE dbo.Member_Sign_Up SET UPassword = @pwd WHERE NIC_Number = @nic", conn))
                {
                    cmd.Parameters.AddWithValue("@pwd", newPassword);
                    cmd.Parameters.AddWithValue("@nic", targetNic);
                    cmd.ExecuteNonQuery();
                }

                try
                {
                    using (var updReq = new SqlCommand(
                        "UPDATE dbo.PasswordResetRequests SET RequestStatus = 'Completed', HandledBy = @by, HandledDate = GETDATE() WHERE NIC_Number = @nic AND RequestStatus = 'Pending'", conn))
                    {
                        updReq.Parameters.AddWithValue("@by", Convert.ToString(Session["Login_ID"]) ?? "system");
                        updReq.Parameters.AddWithValue("@nic", targetNic);
                        updReq.ExecuteNonQuery();
                    }
                }
                catch { }
            }

            hfPendingRequestId.Value = "";
            LoadPendingPasswordRequests();

            PermissionManager.LogUserActivity(
                string.IsNullOrWhiteSpace(targetLogin) ? targetNic : targetLogin,
                isDefaultReset ? "PasswordResetDefault" : "PasswordChangedByAdmin",
                isDefaultReset ? $"Password reset to default for {targetLogin} ({targetNic})" : $"Password updated by administrator for {targetLogin} ({targetNic})",
                "/Password_Management.aspx");

            txtNewUserPwd.Text = "";
            txtConfirmNewUserPwd.Text = "";
            ShowFeedback(isDefaultReset
                ? $"Password for {targetLogin} reset to default (Test@123)."
                : $"Password updated successfully for {targetLogin}.", true);
        }

        private void ShowFeedback(string message, bool success)
        {
            lblPwdMessage.CssClass = success ? "d-block font-weight-bold mb-3 text-success" : "d-block font-weight-bold mb-3 text-danger";
            lblPwdMessage.Text = Server.HtmlEncode(message);
            string safe = (message ?? "").Replace("'", "\\'");
            string icon = success ? "success" : "error";
            string title = success ? "Success" : "Error";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "pwdAlert_" + Guid.NewGuid().ToString("N"),
                $"if(typeof Swal!=='undefined'){{Swal.fire({{title:'{title}',text:'{safe}',icon:'{icon}'}});}}", true);
        }
    }
}
