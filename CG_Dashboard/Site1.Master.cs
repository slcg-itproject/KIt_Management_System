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

        private void UpdatePendingRegistrationBadge()
        {
            try
            {
                if (lnkMemberManagement == null || !lnkMemberManagement.Visible || !AccessControlService.IsAdministratorForCurrentUser())
                    return;

                int pendingCount = 0;
                using (var conn = GetCGDashboardConnection())
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Member_Sign_Up WHERE LTRIM(RTRIM(ISNULL(U_Status, ''))) = 'Pending'", conn))
                {
                    conn.Open();
                    pendingCount = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (pendingCount > 0)
                {
                    lnkMemberManagement.InnerHtml =
                        "<i class=\"fas fa-users-cog\"></i> &#x25B8; Member Management " +
                        $"<span class=\"badge badge-warning bg-warning text-dark ml-2\">{pendingCount} Pending</span>";
                }
                else
                {
                    lnkMemberManagement.InnerHtml = "<i class=\"fas fa-users-cog\"></i> &#x25B8; Member Management";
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
                    bool itVisible = (lnkMemberManagement != null && lnkMemberManagement.Visible) ||
                                     (lnkQuickActivate != null && lnkQuickActivate.Visible) ||
                                     (lnkPermissionManagement != null && lnkPermissionManagement.Visible) ||
                                     (lnkStockAuthMgmt != null && lnkStockAuthMgmt.Visible);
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
                    string nationalId = Session["NIC_Number"].ToString();
                    Label14.Text = "Not Assigned";
                    Label16.Text = "Not Assigned";

                    using (SqlConnection conn = GetCGHRMSConnection())
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 [Station], [BASE] FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @NationalId", conn))
                    {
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
                Label14.Text = "Error Loading";
                Label16.Text = "Error Loading";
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
                    Label10.Visible = true;
                    Label4.Visible = true;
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
        }

        private void ShowUserSidebarMenu()
        {
            try
            {
                itMainMenu.Visible = CanAccessUrlForCurrentUserLocal("Member_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Permission_Management.aspx") ||
                                     CanAccessUrlForCurrentUserLocal("Stock_Authorization_Management.aspx");
            }
            catch { }
            ConfigureBarMenuVisibility(false);
        }

        private void ShowAdminSidebarMenu()
        {
            try { itMainMenu.Visible = true; } catch { }
            ConfigureBarMenuVisibility(true);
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

                bool hasOfficersPerm = PermissionManager.HasAnyBarAccess(nic, "Officers") ||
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
