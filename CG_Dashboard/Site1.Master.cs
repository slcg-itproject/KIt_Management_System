using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        private string username;
        public static string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        public static string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        public static SqlConnection GetCGDashboardConnection() => new SqlConnection(PCGDASHBOARD);
        public static SqlConnection GetCGHRMSConnection() => new SqlConnection(PCGHRMS);

        public string getUserName => username;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Response.ContentEncoding = System.Text.Encoding.UTF8;
                Response.Charset = "utf-8";
            }
            catch { }

            bool isHomePage = string.Equals(System.IO.Path.GetFileName(Request.Path),
                "Home.aspx", StringComparison.OrdinalIgnoreCase);
            frameworkAssets.Visible = true;
            legacyNavigationScripts.Visible = true;
            siteBody.Attributes["class"] = isHomePage ? "slcg-app home-dashboard" : "slcg-app";
            homePlatformTitle.Visible = true;
            homeLinksToggle.Visible = false;
            homeProfile.Visible = false;

            try
            {
                var path = Request.RawUrl;
                var tmpFile = System.IO.Path.GetFileName(path ?? string.Empty);
                var file = (tmpFile ?? string.Empty).ToLowerInvariant();

                bool isPublicPage = file == "userlogin.aspx"
                                    || file == "usersignup.aspx"
                                    || string.IsNullOrEmpty(file)
                                    || !file.Contains(".");

                var nic = Session?["NIC_Number"] as string;
                bool isAuthenticated = !string.IsNullOrWhiteSpace(nic);

                if (!isPublicPage && !isAuthenticated)
                {
                    Response.Redirect("~/UserLogin.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }
            catch { }

            SetDefaultNavbarVisibility();

            try
            {
                if (Session["User_type"] != null && !string.IsNullOrEmpty(Session["User_type"].ToString()))
                {
                    userInfoPanel.Visible = true;
                    PopulateUserInfo();
                    LoadUserStationAndBase();

                    if (AccessControlService.IsAdministratorForCurrentUser())
                    {
                        ShowAdminLoggedInNavbar();
                        ShowAdminSidebarMenu();
                    }
                    else
                    {
                        ShowUserLoggedInNavbar();
                        ShowUserSidebarMenu();
                    }
                }
                else
                {
                    ShowLoggedOutNavbar();
                    HideAllSidebarMenus();
                    userInfoPanel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowLoggedOutNavbar();
                HideAllSidebarMenus();
                userInfoPanel.Visible = false;
                System.Diagnostics.Debug.WriteLine("Error in Page_Load: " + ex.Message);
            }

            try { FilterSidebarLinks(); } catch { }

            try
            {
                var path = Request.RawUrl;
                if (!string.IsNullOrEmpty(path))
                {
                    var lower = path.ToLowerInvariant();
                    if (!lower.EndsWith("/accessdenied.aspx") && !lower.EndsWith("/userlogin.aspx") && !lower.EndsWith("/usersignup.aspx"))
                    {
                        if (!PermissionManager.CanAccessUrlForCurrentUser(path))
                        {
                            Response.Redirect("~/AccessDenied.aspx");
                            return;
                        }
                    }
                }
            }
            catch { }

            try
            {
                var canActions = CanPerformActionsForCurrentUserLocal(Request.RawUrl);
                var script = $"window.canPerformActionsOnPage = {(canActions ? "true" : "false")};";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "permActionsFlag", script, true);
            }
            catch { }

            if (isHomePage)
            {
                homeProfile.Visible = false;
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            UpdatePendingRegistrationBadge();
            AccessControlService.EnforceActions(Page);
        }

        private sealed class NotifSummaryCache
        {
            public DateTime LoadedUtc;
            public string Nic;
            public bool CanViewReg;
            public bool CanViewPwd;
            public bool CanViewBill;
            public int PendingRegCount;
            public int PendingPwdCount;
            public int PendingBillCount;
            public System.Collections.Generic.List<string> RegNames;
            public System.Collections.Generic.List<string> PwdNames;
            public System.Collections.Generic.List<string> BillNames;
        }

        private void UpdatePendingRegistrationBadge()
        {
            try
            {
                string nic = Session?["NIC_Number"] as string;
                bool isAuthed = !string.IsNullOrWhiteSpace(nic);
                if (!isAuthed)
                {
                    if (liNotifications != null) liNotifications.Visible = false;
                    return;
                }

                bool canViewReg = (lnkNotifRegRequests != null && lnkNotifRegRequests.Visible) ||
                                  (lnkMemberManagement != null && lnkMemberManagement.Visible) ||
                                  AccessControlService.IsAdministratorForCurrentUser();
                bool canViewPwd = (lnkNotifPwdRequests != null && lnkNotifPwdRequests.Visible) ||
                                  (lnkPasswordManagement != null && lnkPasswordManagement.Visible) ||
                                  AccessControlService.IsAdministratorForCurrentUser();
                bool canViewBillApproval = (lnkNotifBillApprovals != null && lnkNotifBillApprovals.Visible) ||
                                           (lnkBillApproval != null && lnkBillApproval.Visible) ||
                                           AccessControlService.IsAdministratorForCurrentUser();

                var cache = Session?["SLCG_NotifSummaryCache"] as NotifSummaryCache;
                bool cacheHit = cache != null &&
                                string.Equals(cache.Nic, nic, StringComparison.OrdinalIgnoreCase) &&
                                cache.CanViewReg == canViewReg &&
                                cache.CanViewPwd == canViewPwd &&
                                cache.CanViewBill == canViewBillApproval &&
                                DateTime.UtcNow - cache.LoadedUtc < TimeSpan.FromSeconds(30);

                int pendingRegCount = 0;
                int pendingPwdCount = 0;
                int pendingBillCount = 0;
                var regNames = new System.Collections.Generic.List<string>();
                var pwdNames = new System.Collections.Generic.List<string>();
                var billNames = new System.Collections.Generic.List<string>();

                if (cacheHit)
                {
                    pendingRegCount = cache.PendingRegCount;
                    pendingPwdCount = cache.PendingPwdCount;
                    pendingBillCount = cache.PendingBillCount;
                    regNames = cache.RegNames;
                    pwdNames = cache.PwdNames;
                    billNames = cache.BillNames;
                }
                else
                {
                    if (canViewReg || canViewPwd)
                    {
                        using (var conn = GetCGDashboardConnection())
                        {
                            conn.Open();
                            if (canViewReg)
                            {
                                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Member_Sign_Up WHERE LTRIM(RTRIM(ISNULL(U_Status, ''))) = 'Pending'", conn))
                                {
                                    pendingRegCount = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                                if (pendingRegCount > 0)
                                {
                                    using (var listCmd = new SqlCommand(
                                        "SELECT TOP 3 COALESCE(NULLIF(LTRIM(RTRIM(Initials + ' ' + SurName)), ''), NIC_Number) + ' (' + ISNULL(NULLIF(NAVY_Official_Number,''), NIC_Number) + ')' FROM dbo.Member_Sign_Up WHERE LTRIM(RTRIM(ISNULL(U_Status, ''))) = 'Pending' ORDER BY Name_with_Initials", conn))
                                    using (var rdr = listCmd.ExecuteReader())
                                    {
                                        while (rdr.Read()) regNames.Add(Server.HtmlEncode(Convert.ToString(rdr[0])));
                                    }
                                }
                            }
                            if (canViewPwd)
                            {
                                using (var cmd = new SqlCommand(
                                    "IF OBJECT_ID('dbo.PasswordResetRequests','U') IS NOT NULL SELECT COUNT(1) FROM dbo.PasswordResetRequests WHERE RequestStatus = 'Pending' ELSE SELECT 0", conn))
                                {
                                    pendingPwdCount = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                                if (pendingPwdCount > 0)
                                {
                                    using (var listCmd = new SqlCommand(
                                        "SELECT TOP 3 ISNULL(NULLIF(FullName,''), NIC_Number) + ' (' + ISNULL(NULLIF(OfficialNumber,''), NIC_Number) + ')' FROM dbo.PasswordResetRequests WHERE RequestStatus = 'Pending' ORDER BY RequestedDate DESC", conn))
                                    using (var rdr = listCmd.ExecuteReader())
                                    {
                                        while (rdr.Read()) pwdNames.Add(Server.HtmlEncode(Convert.ToString(rdr[0])));
                                    }
                                }
                            }
                        }
                    }

                    if (canViewBillApproval)
                    {
                        try
                        {
                            using (var billConn = BillDatabase.CreateConnection())
                            {
                                billConn.Open();
                                using (var cmd = new SqlCommand(
                                    "IF OBJECT_ID('dbo.Bill_Payment_Headers','U') IS NOT NULL SELECT COUNT(1) FROM dbo.Bill_Payment_Headers WHERE ISNULL(ApprovalStatus, N'Pending') = N'Pending' ELSE SELECT 0", billConn))
                                {
                                    pendingBillCount = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                                if (pendingBillCount > 0)
                                {
                                    using (var listCmd = new SqlCommand(@"
SELECT TOP 3
    N'#' + CONVERT(NVARCHAR(10), h.PaymentBatchID) + N' ' + t.TypeName + N' (' + s.SubCategoryName + N')' +
    CASE WHEN NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), N'') IS NOT NULL THEN N' - Inv ' + h.MasterInvoiceNo ELSE N'' END
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
WHERE ISNULL(h.ApprovalStatus, N'Pending') = N'Pending'
ORDER BY h.PaymentBatchID DESC", billConn))
                                    using (var rdr = listCmd.ExecuteReader())
                                    {
                                        while (rdr.Read()) billNames.Add(Server.HtmlEncode(Convert.ToString(rdr[0])));
                                    }
                                }
                            }
                        }
                        catch { }
                    }

                    if (Session != null)
                    {
                        Session["SLCG_NotifSummaryCache"] = new NotifSummaryCache
                        {
                            LoadedUtc = DateTime.UtcNow,
                            Nic = nic,
                            CanViewReg = canViewReg,
                            CanViewPwd = canViewPwd,
                            CanViewBill = canViewBillApproval,
                            PendingRegCount = pendingRegCount,
                            PendingPwdCount = pendingPwdCount,
                            PendingBillCount = pendingBillCount,
                            RegNames = regNames,
                            PwdNames = pwdNames,
                            BillNames = billNames
                        };
                    }
                }

                if (lnkMemberManagement != null && lnkMemberManagement.Visible)
                {
                    lnkMemberManagement.InnerHtml = pendingRegCount > 0
                        ? "<i class=\"fas fa-users-cog\"></i> &#x25B8; User Registration Requests " +
                          $"<span class=\"badge badge-warning bg-warning text-dark ml-2\">{pendingRegCount} Pending</span>"
                        : "<i class=\"fas fa-users-cog\"></i> &#x25B8; User Registration Requests";
                }

                if (lnkPasswordManagement != null && lnkPasswordManagement.Visible)
                {
                    lnkPasswordManagement.InnerHtml = pendingPwdCount > 0
                        ? "<i class=\"fas fa-key\"></i> &#x25B8; Password Management " +
                          $"<span class=\"badge badge-warning bg-warning text-dark ml-2\">{pendingPwdCount} Pending</span>"
                        : "<i class=\"fas fa-key\"></i> &#x25B8; Password Management";
                }

                if (lnkBillApproval != null && lnkBillApproval.Visible)
                {
                    lnkBillApproval.InnerHtml = pendingBillCount > 0
                        ? "<i class=\"fas fa-check-double me-1\"></i> &#x25B8; Grant Bill Approval " +
                          $"<span class=\"badge badge-warning bg-warning text-dark ml-2\">{pendingBillCount} Pending</span>"
                        : "<i class=\"fas fa-check-double me-1\"></i> &#x25B8; Grant Bill Approval";
                }

                if (liNotifications != null)
                {
                    liNotifications.Visible = canViewReg || canViewPwd || canViewBillApproval;
                    if (lnkNotifRegRequests != null) lnkNotifRegRequests.Visible = canViewReg;
                    if (lnkNotifPwdRequests != null) lnkNotifPwdRequests.Visible = canViewPwd;
                    if (lnkNotifBillApprovals != null) lnkNotifBillApprovals.Visible = canViewBillApproval;
                    if (lblNotifRegCount != null) lblNotifRegCount.Text = pendingRegCount + " Pending";
                    if (lblNotifPwdCount != null) lblNotifPwdCount.Text = pendingPwdCount + " Pending";
                    if (lblNotifBillCount != null) lblNotifBillCount.Text = pendingBillCount + " Pending";
                    if (lblNotifRegPreview != null)
                        lblNotifRegPreview.Text = pendingRegCount == 0 ? "No pending registration requests."
                            : string.Join("<br/>", regNames) + (pendingRegCount > 3 ? $"<br/>+{pendingRegCount - 3} more — Click to review" : " — Click to review");
                    if (lblNotifPwdPreview != null)
                        lblNotifPwdPreview.Text = pendingPwdCount == 0 ? "No pending password requests."
                            : string.Join("<br/>", pwdNames) + (pendingPwdCount > 3 ? $"<br/>+{pendingPwdCount - 3} more — Click to manage" : " — Click to manage");
                    if (lblNotifBillPreview != null)
                        lblNotifBillPreview.Text = pendingBillCount == 0 ? "No pending bill payments."
                            : string.Join("<br/>", billNames) + (pendingBillCount > 3 ? $"<br/>+{pendingBillCount - 3} more — Click to review" : " — Click to review");

                    int total = (canViewReg ? pendingRegCount : 0) + (canViewPwd ? pendingPwdCount : 0) + (canViewBillApproval ? pendingBillCount : 0);
                    if (lblNotifTotalBadge != null)
                    {
                        lblNotifTotalBadge.Text = total.ToString();
                        lblNotifTotalBadge.Visible = total > 0;
                    }
                }
            }
            catch { }
        }

        private void FilterSidebarLinks()
        {
            try
            {
                var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                var fields = this.GetType().GetFields(flags);
                foreach (var f in fields)
                {
                    if (f.FieldType == typeof(HtmlAnchor))
                    {
                        var anchor = f.GetValue(this) as HtmlAnchor;
                        if (anchor == null) continue;
                        if (anchor.ID == "LinkButton1" || anchor.ID == "LinkButton2" || anchor.ID == "LinkButton3" || anchor.ID == "LinkButton4") continue;
                        var href = anchor.HRef ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(href)) { anchor.Visible = false; continue; }
                        href = href.Trim();
                        if (href.StartsWith("javascript", StringComparison.OrdinalIgnoreCase) || href.StartsWith("#")) { anchor.Visible = false; continue; }

                        bool allowed = false;
                        try { allowed = CanAccessUrlForCurrentUserLocal(href); } catch { }
                        anchor.Visible = allowed;
                    }
                }

                try
                {
                    bool billVisible = (lnkBillQuickAccess != null && lnkBillQuickAccess.Visible) ||
                                       (lnkBillRegister != null && lnkBillRegister.Visible) ||
                                       (lnkBillPayment != null && lnkBillPayment.Visible) ||
                                       (lnkBillApproval != null && lnkBillApproval.Visible) ||
                                       (lnkBillDashboard != null && lnkBillDashboard.Visible) ||
                                       (lnkBillReports != null && lnkBillReports.Visible) ||
                                       (lnkBillSearch != null && lnkBillSearch.Visible) ||
                                       (lnkBillOfficerSetup != null && lnkBillOfficerSetup.Visible) ||
                                       (lnkBillManageLocation != null && lnkBillManageLocation.Visible);
                    if (billManagementMainMenu != null) billManagementMainMenu.Visible = billVisible;
                }
                catch { }

                try
                {
                    bool kitVisible = (lnkKitQuickAccess != null && lnkKitQuickAccess.Visible) ||
                                      (lnkKitRegister != null && lnkKitRegister.Visible) ||
                                      (lnkKitOncharge != null && lnkKitOncharge.Visible);
                    if (kitManagementMainMenu != null) kitManagementMainMenu.Visible = kitVisible;
                }
                catch { }

                try
                {
                    bool itVisible = (lnkMemberManagement != null && lnkMemberManagement.Visible) ||
                                     (lnkManageUserRoles != null && lnkManageUserRoles.Visible) ||
                                     (lnkPasswordManagement != null && lnkPasswordManagement.Visible) ||
                                     (lnkUserActivityLog != null && lnkUserActivityLog.Visible);
                    if (itMainMenu != null) itMainMenu.Visible = itVisible;
                }
                catch { }
            }
            catch { }
        }

        public bool UserHasPageAccess(string href = null)
        {
            try
            {
                if (string.IsNullOrEmpty(href)) href = Request.RawUrl;
                return CanAccessUrlForCurrentUserLocal(href);
            }
            catch { return false; }
        }

        public bool UserHasActionPermission(string href = null)
        {
            try
            {
                if (string.IsNullOrEmpty(href)) href = Request.RawUrl;
                return CanPerformActionsForCurrentUserLocal(href);
            }
            catch { return false; }
        }

        private bool CanAccessUrlForCurrentUserLocal(string href)
        {
            return AccessControlService.HasAccess(href);
        }

        private bool CanPerformActionsForCurrentUserLocal(string href)
        {
            return AccessControlService.HasActions(href);
        }

        private void LoadUserStationAndBase()
        {
            try
            {
                if (Session["NIC_Number"] != null && !string.IsNullOrEmpty(Session["NIC_Number"].ToString()))
                {
                    string cachedStation = Session["Station"] as string;
                    string cachedBase = Session["BASE"] as string;
                    if (Session["HRMS_StationLoaded"] is bool loaded && loaded)
                    {
                        Label14.Text = string.IsNullOrWhiteSpace(cachedStation) ? "Not Assigned" : cachedStation;
                        Label16.Text = string.IsNullOrWhiteSpace(cachedBase) ? "Not Assigned" : cachedBase;
                        return;
                    }

                    string nationalId = Session["NIC_Number"].ToString();
                    Label14.Text = "Not Assigned";
                    Label16.Text = "Not Assigned";
                    Session["HRMS_StationLoaded"] = true;

                    var cb = new SqlConnectionStringBuilder(PCGHRMS);
                    if (cb.ConnectTimeout > 3 || cb.ConnectTimeout == 15) cb.ConnectTimeout = 3;
                    using (SqlConnection conn = new SqlConnection(cb.ConnectionString))
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 [Station], [BASE] FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @NationalId", conn))
                    {
                        cmd.CommandTimeout = 3;
                        cmd.Parameters.AddWithValue("@NationalId", nationalId);
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader["Station"] != DBNull.Value && !string.IsNullOrEmpty(reader["Station"].ToString()))
                                {
                                    Label14.Text = reader["Station"].ToString();
                                    Session["Station"] = reader["Station"].ToString();
                                }
                                if (reader["BASE"] != DBNull.Value && !string.IsNullOrEmpty(reader["BASE"].ToString()))
                                {
                                    Label16.Text = reader["BASE"].ToString();
                                    Session["BASE"] = reader["BASE"].ToString();
                                }
                            }
                        }
                    }
                }
                else
                {
                    Label14.Text = "NIC Not Found";
                    Label16.Text = "NIC Not Found";
                }
            }
            catch
            {
                Label14.Text = "Not Assigned";
                Label16.Text = "Not Assigned";
            }
        }

        private void SetDefaultNavbarVisibility()
        {
            liLogin.Visible = false;
            liSignUp.Visible = false;
            liNewUser.Visible = false;
            liLogout.Visible = false;
        }

        private void ShowLoggedOutNavbar()
        {
            liLogin.Visible = true;
            liSignUp.Visible = true;
            liNewUser.Visible = false;
            liLogout.Visible = false;
        }

        private void ShowUserLoggedInNavbar()
        {
            liLogin.Visible = false;
            liSignUp.Visible = false;
            liNewUser.Visible = true;
            liLogout.Visible = true;
        }

        private void ShowAdminLoggedInNavbar()
        {
            liLogin.Visible = false;
            liSignUp.Visible = false;
            liNewUser.Visible = true;
            liLogout.Visible = true;
        }

        private void PopulateUserInfo()
        {
            try
            {
                if (Session["Login_ID"] != null)
                {
                    Label1.Text = Session["Login_ID"].ToString();
                    Label7.Visible = true;
                    Label1.Visible = true;
                }
                if (Session["NIC_Number"] != null)
                {
                    Label2.Text = Session["NIC_Number"].ToString();
                    Label8.Visible = true;
                    Label2.Visible = true;
                }
                if (Session["User_type"] != null)
                {
                    Label3.Text = PermissionManager.IsProtectedSuperAdminNic(Convert.ToString(Session["NIC_Number"]))
                        ? "Super Admin" : Session["User_type"].ToString();
                    Label9.Visible = true;
                    Label3.Visible = true;
                }
                if (Session["Clearance_level"] != null)
                {
                    Label4.Text = Session["Clearance_level"].ToString();
                    Label10.Visible = false;
                    Label4.Visible = false;
                }
                if (Session["U_Status"] != null)
                {
                    Label5.Text = Session["U_Status"].ToString();
                    Label11.Visible = true;
                    Label5.Visible = true;
                }
                if (Session["Name_with_Initials"] != null)
                {
                    Label6.Text = Session["Name_with_Initials"].ToString();
                    Label12.Visible = true;
                    Label6.Visible = true;
                }

                if (Session["User_type"] != null)
                {
                    var role = Session["User_type"].ToString();
                    if (PermissionManager.IsSuperAdminNic(Convert.ToString(Session["NIC_Number"])) ||
                        string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(role, "System Administrator", StringComparison.OrdinalIgnoreCase))
                        LinkButton4.Text = "Hello System Admin";
                    else if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                        LinkButton4.Text = "Hello Admin";
                    else
                        LinkButton4.Text = "Hello " + (Session["Name_with_Initials"]?.ToString() ?? "User");
                }
            }
            catch { }
        }

        private void HideAllSidebarMenus()
        {
            try { itMainMenu.Visible = false; } catch { }
            try { officersBarMainMenu.Visible = false; } catch { }
            try { billManagementMainMenu.Visible = false; } catch { }
            try { kitManagementMainMenu.Visible = false; } catch { }
        }

        private void ShowUserSidebarMenu()
        {
            try
            {
                itMainMenu.Visible = CanAccessUrlForCurrentUserLocal("Member_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Permission_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Password_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("User_Activity_Log.aspx");
            }
            catch { }
            ConfigureBarMenuVisibility(false);
            ConfigureBillMenuVisibility(false);
            ConfigureKitMenuVisibility(false);
        }

        private void ShowAdminSidebarMenu()
        {
            try { itMainMenu.Visible = true; } catch { }
            ConfigureBarMenuVisibility(true);
            ConfigureBillMenuVisibility(true);
            ConfigureKitMenuVisibility(true);
        }

        private void ConfigureKitMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    kitManagementMainMenu.Visible = true;
                    return;
                }

                kitManagementMainMenu.Visible =
                    CanAccessUrlForCurrentUserLocal("Kit_Management_Quick_Access.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Register.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Kit_Oncharge.aspx");
            }
            catch
            {
                kitManagementMainMenu.Visible = false;
            }
        }

        private void ConfigureBillMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    billManagementMainMenu.Visible = true;
                    return;
                }

                billManagementMainMenu.Visible =
                    CanAccessUrlForCurrentUserLocal("Bill_Management_Quick_Access.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Register.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Payment.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Approval.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Analysis_Dashboard.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Reports.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Search.aspx") ||
                    CanAccessUrlForCurrentUserLocal("Bill_Officer_Setup.aspx");
            }
            catch
            {
                billManagementMainMenu.Visible = false;
            }
        }

        private void ConfigureBarMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    officersBarMainMenu.Visible = true;
                    return;
                }

                string nic = Session["NIC_Number"] as string;
                if (string.IsNullOrEmpty(nic))
                {
                    officersBarMainMenu.Visible = false;
                    return;
                }

                bool hasOfficersPerm = AccessControlService.HasAnyBarGrantForCurrentUser() ||
                    AccessControlService.HasAccess("Officer_Bar_Stock_Authorization.aspx");
                officersBarMainMenu.Visible = hasOfficersPerm;
            }
            catch
            {
                officersBarMainMenu.Visible = false;
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserLogin.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserSignup.aspx");
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            Response.Redirect("PersonalProfile.aspx");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            PermissionManager.LogUserActivity(
                Convert.ToString(Session["NIC_Number"]),
                "UserLogout",
                "User signed out from system",
                Request.RawUrl,
                Convert.ToString(Session["Login_ID"]));
            Session.Clear();
            Session.Abandon();
            if (Request.Cookies["ASP.NET_SessionId"] != null)
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
            string clearStorageScript = @"
            <script>
                localStorage.removeItem('CG_Dashboard_MenuStates');
                localStorage.removeItem('sidebarVisible');
            </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "ClearStorage", clearStorageScript);
            Response.Redirect("UserLogin.aspx");
        }
    }
}
