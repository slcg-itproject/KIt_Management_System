using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Reflection;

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
            frameworkAssets.Visible = !isHomePage;
            legacyNavigationScripts.Visible = !isHomePage;
            siteBody.Attributes["class"] = isHomePage ? "slcg-app home-dashboard" : "slcg-app";
            siteBrandImage.Src = ResolveUrl("~/imgs/slcg-crest.png");
            homePlatformTitle.Visible = true;
            if (isHomePage)
            {
                homeLinksToggle.Visible = true;
            }
            // Ensure authenticated users are not redirected to login during normal navigation
            try
            {
                var path = Request.RawUrl;
                var lower = (path ?? "").ToLowerInvariant();
                // Determine requested file name (handles app virtual directory and root requests)
                var tmpFile = System.IO.Path.GetFileName(path ?? string.Empty);
                var file = (tmpFile ?? string.Empty).ToLowerInvariant();

                // Treat the following pages as public landing / auth pages
                // Also treat requests that do not include a filename (directory requests) as public
                bool isPublicPage = file == "userlogin.aspx"
                                    || file == "login.aspx"
                                    || file == "usersignup.aspx"
                                    || file == "personneldetails.aspx"
                                    || string.IsNullOrEmpty(file) // root request
                                    || !file.Contains("."); // directory/default-document request (e.g. /CG_Dashboard/)

                var nic = Session?["NIC_Number"] as string;
                bool isAuthenticated = !string.IsNullOrWhiteSpace(nic);

                // Do not redirect public pages. Only redirect when requesting a protected page.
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
                    string userType = Session["User_type"].ToString();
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

            // Now filter sidebar links (controls are available after Page_Load)
            try { FilterSidebarLinks(); } catch { }

            // Centralized server-side page access enforcement for all content pages using this master page.
            try
            {
                var path = Request.RawUrl;
                // normalize
                if (!string.IsNullOrEmpty(path))
                {
                    // allow the AccessDenied and login/signup pages to render
                    var lower = path.ToLowerInvariant();
                    if (!lower.EndsWith("/accessdenied.aspx") && !lower.EndsWith("/userlogin.aspx") && !lower.EndsWith("/usersignup.aspx") && !lower.EndsWith("/personneldetails.aspx"))
                    {
                        // If page is not allowed for current user, redirect
                        if (!PermissionManager.CanAccessUrlForCurrentUser(path))
                        {
                            Response.Redirect("~/AccessDenied.aspx");
                            return;
                        }
                    }
                }
            }
            catch { }

            // expose whether actions are allowed on the current page to client scripts
            try
            {
                var canActions = CanPerformActionsForCurrentUserLocal(Request.RawUrl);
                var script = $"window.canPerformActionsOnPage = {(canActions ? "true" : "false")};";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "permActionsFlag", script, true);
            }
            catch { }

            if (isHomePage)
            {
                bool signedIn = !string.IsNullOrWhiteSpace(Session["NIC_Number"] as string);
                homeProfile.Visible = signedIn;
                liLogout.Visible = false;
                if (signedIn)
                {
                    string displayName = Convert.ToString(Session["Name_with_Initials"]).Trim();
                    homeProfileName.InnerText = displayName.Length == 0 ? "My account" : displayName;
                    homeAvatar.InnerText = displayName.Length == 0 ? "S" : displayName.Substring(0, 1).ToUpperInvariant();
                    homeInboxLink.Visible = CanAccessUrlForCurrentUserLocal("Inbox.aspx");
                }
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            AccessControlService.EnforceActions(Page);
        }

        private void EnforceActionControlsHidden(Control root, bool allowProductCreate = false)
        {
            if (root == null) return;

            // If control is GridView, hide Action/Delete columns
            if (root is GridView gv)
            {
                for (int i = 0; i < gv.Columns.Count; i++)
                {
                    var col = gv.Columns[i];
                    var h = col.HeaderText?.Trim() ?? string.Empty;
                    if (h.Equals("Action", StringComparison.OrdinalIgnoreCase) ||
                        h.Equals("Actions", StringComparison.OrdinalIgnoreCase) ||
                        h.Equals("Delete", StringComparison.OrdinalIgnoreCase) ||
                        h.Equals("Remove", StringComparison.OrdinalIgnoreCase) ||
                        h.Equals("Edit", StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = false;
                    }
                }
            }

            // If control is a Button / LinkButton / ImageButton
            if (root is Button || root is LinkButton || root is ImageButton)
            {
                var w = (WebControl)root;
                var id = root.ID ?? string.Empty;
                var text = (root as Button)?.Text ?? (root as LinkButton)?.Text ?? string.Empty;
                var cmd = (root as Button)?.CommandName ?? (root as LinkButton)?.CommandName ?? string.Empty;

                bool isAction = false;

                // Check action verbs in ID or CommandName
                if (id.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Remove", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Save", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Insert", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cmd.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cmd.IndexOf("Remove", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cmd.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    isAction = true;
                }

                // Check button text
                var cleanText = text.Trim();
                if (cleanText.Equals("Save", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Update", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Delete", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Delete Record", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Cancel Update", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Load Record", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Submit", StringComparison.OrdinalIgnoreCase) ||
                    cleanText.Equals("Save Draft", StringComparison.OrdinalIgnoreCase))
                {
                    isAction = true;
                }

                // Exclude read-only / search / navigation / cancel / filter buttons
                if (id.IndexOf("Search", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Clear", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Print", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Export", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Download", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Refresh", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("View", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Filter", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.IndexOf("Close", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    id.Equals("LinkButton1", StringComparison.OrdinalIgnoreCase) ||
                    id.Equals("LinkButton2", StringComparison.OrdinalIgnoreCase) ||
                    id.Equals("LinkButton3", StringComparison.OrdinalIgnoreCase) ||
                    id.Equals("LinkButton4", StringComparison.OrdinalIgnoreCase))
                {
                    isAction = false;
                }

                if (allowProductCreate && id.Equals("btnSaveItem", StringComparison.OrdinalIgnoreCase))
                    isAction = false;

                if (isAction)
                {
                    w.Visible = false;
                }
            }

            foreach (Control child in root.Controls)
            {
                EnforceActionControlsHidden(child, allowProductCreate);
            }
        }

        private void FilterSidebarLinks()
        {
            try
            {
                if (itMainMenu.Visible) itEquipmentSubUnit.Visible = true;
                var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                var fields = this.GetType().GetFields(flags);
                foreach (var f in fields)
                {
                    if (f.FieldType == typeof(HtmlAnchor))
                    {
                        var anchor = f.GetValue(this) as HtmlAnchor;
                        if (anchor == null) continue;
                        // keep login/signup and user controls
                        if (anchor.ID == "LinkButton1" || anchor.ID == "LinkButton2" || anchor.ID == "LinkButton3" || anchor.ID == "LinkButton4") continue;
                        // ignore non-navigation anchors
                        var href = anchor.HRef ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(href)) { anchor.Visible = false; continue; }
                        href = href.Trim();
                        if (href.StartsWith("javascript", StringComparison.OrdinalIgnoreCase) || href.StartsWith("#")) { anchor.Visible = false; continue; }

                        bool allowed = false;
                        try
                        {
                            // normalize and check permission using local helper
                            allowed = CanAccessUrlForCurrentUserLocal(href);
                        }
                        catch { }
                        // Ensure SLCGService.aspx is NOT treated as always-visible: leave allowed as returned by DB
                        anchor.Visible = allowed;
                    }
                }

                try
                {
                    bool importAdmin = AccessControlService.IsAdministratorForCurrentUser();
                    lnkITEquipmentImport.Visible = importAdmin && lnkITEquipmentImport.Visible;
                    lnkITEquipmentImportHistory.Visible = importAdmin && lnkITEquipmentImportHistory.Visible;
                    bool equipmentVisible = lnkITEquipmentDashboard.Visible || lnkITEquipmentRegister.Visible ||
                        lnkITEquipmentMovement.Visible || lnkITEquipmentRepair.Visible || lnkITEquipmentReports.Visible ||
                        lnkITEquipmentImport.Visible || lnkITEquipmentImportHistory.Visible;
                    itEquipmentSubUnit.Visible = equipmentVisible;
                    bool itVisible = (lnkMemberManagement != null && lnkMemberManagement.Visible) ||
                                     (lnkQuickActivate != null && lnkQuickActivate.Visible) ||
                                     (lnkPermissionManagement != null && lnkPermissionManagement.Visible) || equipmentVisible;
                    if (itMainMenu != null) itMainMenu.Visible = itVisible;
                    mediaMainMenu.Visible = lnkIDCardMediaUpload.Visible;
                }
                catch { }
            }
            catch { }
        }

        // Expose helper methods so content pages can perform server-side permission checks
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

        // Local wrappers to avoid referencing PermissionManager type issues during compilation ordering
        // Local implementation mirroring PermissionManager to avoid compile-order issues
        private static readonly System.Collections.Generic.HashSet<string> AlwaysVisiblePagesLocal = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "/Home.aspx",
            "/UserLogin.aspx",
            "/Login.aspx",
            "/AdminLogin.aspx",
            "/UserSignup.aspx",
            "/AccessDenied.aspx"
        };

        private string NormalizePathLocal(string href)
        {
            if (string.IsNullOrEmpty(href)) return null;
            try
            {
                string barParam = null;
                if (href.IndexOf("bar=Officers", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    barParam = "?bar=Officers";
                }
                else if (href.IndexOf("bar=SeniorSailors", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    barParam = "?bar=SeniorSailors";
                }

                if (href.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    var u = new Uri(href);
                    href = u.PathAndQuery;
                }
                if (!href.StartsWith("/")) href = "/" + href.TrimStart('~', '/');
                var idx = href.IndexOfAny(new[] { '?', '#' });
                if (idx >= 0) href = href.Substring(0, idx);

                var fname = System.IO.Path.GetFileName(href.Replace("\\", "/"));
                if (string.IsNullOrEmpty(fname)) return null;

                if (!string.IsNullOrEmpty(barParam) && fname.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase))
                {
                    return "/" + fname + barParam;
                }

                return "/" + fname;
            }
            catch { return href; }
        }

        private bool CanAccessUrlForCurrentUserLocal(string href)
        {
            return AccessControlService.HasAccess(href);
        }

        private bool CanPerformActionsForCurrentUserLocal(string href)
        {
            return AccessControlService.HasActions(href);
        }

        #region User Station and Base Loading Method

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
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine("SQL Error loading Station/Base: " + sqlEx.Message);
                Label14.Text = "Database Error";
                Label16.Text = "Database Error";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading Station/Base: " + ex.Message);
                Label14.Text = "Error Loading";
                Label16.Text = "Error Loading";
            }
        }

        #endregion

        private bool HasManagePermission()
        {
            var login = Session["Login_ID"] as string;
            if (string.IsNullOrEmpty(login)) return false;

            try
            {
                using (var conn = GetCGDashboardConnection())
                {
                    conn.Open();
                    string loginCol = null;
                    using (var chk = new SqlCommand("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'UserPermissions' AND COLUMN_NAME IN ('LoginID','Login_ID')", conn))
                    {
                        var obj = chk.ExecuteScalar();
                        if (obj != null) loginCol = obj.ToString();
                    }
                    if (!string.IsNullOrEmpty(loginCol))
                    {
                        string sql = $"SELECT COUNT(1) FROM UserPermissions WHERE {loginCol} = @login AND PermissionKey = 'PERM_MANAGE' AND IsGranted = 1";
                        using (var cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@login", login);
                            var r = cmd.ExecuteScalar();
                            if (r != null && Convert.ToInt32(r) > 0) return true;
                        }
                    }

                    loginCol = null;
                    using (var chk = new SqlCommand("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'UserRoles' AND COLUMN_NAME IN ('LoginID','Login_ID')", conn))
                    {
                        var obj = chk.ExecuteScalar();
                        if (obj != null) loginCol = obj.ToString();
                    }
                    if (!string.IsNullOrEmpty(loginCol))
                    {
                        string sql = $@"
                SELECT COUNT(1)
                FROM UserRoles ur
                JOIN RolePermissions rp ON rp.RoleID = ur.RoleID
                WHERE (ur.{loginCol} = @login) AND rp.PermissionKey = 'PERM_MANAGE' AND ur.IsActive = 1 AND rp.IsActive = 1";
                        using (var cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@login", login);
                            var r = cmd.ExecuteScalar();
                            if (r != null && Convert.ToInt32(r) > 0) return true;
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        #region Navbar Visibility Methods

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

        #endregion

        #region User Info Panel Methods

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
                    if (Session["User_type"].ToString() == "User")
                        LinkButton4.Text = "Hello " + (Session["Name_with_Initials"]?.ToString() ?? "User");
                    else if (Session["User_type"].ToString() == "Admin")
                        LinkButton4.Text = "Hello Admin";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error Populating User Info: " + ex.Message);
            }
        }

        #endregion

        #region Sidebar Menu Visibility Methods

        private void HideAllSidebarMenus()
        {
            personnelMainMenu.Visible = false;
            mediaMainMenu.Visible = false;
            operationsMainMenu.Visible = false;
            electricalMainMenu.Visible = false;
            provostMainMenu.Visible = false;
            trainingMainMenu.Visible = false;
            try { civilMainMenu.Visible = false; } catch { }
            try { itMainMenu.Visible = false; } catch { }
            // hide logistics/uniform by default
            try { var f = this.GetType().GetField("logisticsMainMenu", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public); if (f != null) f.SetValue(this, f.GetValue(this)); } catch { }
            try { var f2 = this.GetType().GetField("uniformMainMenu", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public); if (f2 != null) f2.SetValue(this, f2.GetValue(this)); } catch { }
            try { officersBarMainMenu.Visible = false; } catch { }
            try { seniorSailorsBarMainMenu.Visible = false; } catch { }
            try { internalAuditMainMenu.Visible = false; } catch { }
        }

        private void ShowUserSidebarMenu()
        {
            personnelMainMenu.Visible = true;
            mediaMainMenu.Visible = true;
            operationsMainMenu.Visible = true;
            electricalMainMenu.Visible = true;
            provostMainMenu.Visible = true;
            trainingMainMenu.Visible = true;
            try { civilMainMenu.Visible = true; } catch { }
            try { itMainMenu.Visible = CanAccessUrlForCurrentUserLocal("Member_Management.aspx") || CanAccessUrlForCurrentUserLocal("Permission_Management.aspx") ||
                CanAccessUrlForCurrentUserLocal("IT_Equipment_Dashboard.aspx") || CanAccessUrlForCurrentUserLocal("IT_Equipment_Register.aspx") ||
                CanAccessUrlForCurrentUserLocal("IT_Equipment_Movement.aspx") || CanAccessUrlForCurrentUserLocal("IT_Equipment_Repair.aspx") ||
                CanAccessUrlForCurrentUserLocal("IT_Equipment_Reports.aspx") || CanAccessUrlForCurrentUserLocal("IT_Equipment_Import.aspx") ||
                CanAccessUrlForCurrentUserLocal("Member_Management.aspx?quick=activate"); } catch { }
            // ensure logistics and uniform menus are visible for all logged-in users
            try { logisticsMainMenu.Visible = true; } catch { }
            try { uniformMainMenu.Visible = true; } catch { }
            try { internalAuditMainMenu.Visible = true; } catch { }

            // Determine bar menu visibility based on rank/classification
            ConfigureBarMenuVisibility(false);
        }

        private void ShowAdminSidebarMenu()
        {
            personnelMainMenu.Visible = true;
            mediaMainMenu.Visible = true;
            operationsMainMenu.Visible = true;
            electricalMainMenu.Visible = true;
            provostMainMenu.Visible = true;
            trainingMainMenu.Visible = true;
            try { civilMainMenu.Visible = true; } catch { }
            try { itMainMenu.Visible = true; } catch { }
            try { logisticsMainMenu.Visible = true; } catch { }
            try { uniformMainMenu.Visible = true; } catch { }
            try { internalAuditMainMenu.Visible = true; } catch { }

            // Admin has access to both bar menus
            ConfigureBarMenuVisibility(true);
        }

        private void ConfigureBarMenuVisibility(bool isAdmin)
        {
            try
            {
                if (isAdmin)
                {
                    officersBarMainMenu.Visible = true;
                    seniorSailorsBarMainMenu.Visible = true;
                    return;
                }

                string nic = Session["NIC_Number"] as string;
                if (string.IsNullOrEmpty(nic))
                {
                    officersBarMainMenu.Visible = false;
                    seniorSailorsBarMainMenu.Visible = false;
                    return;
                }

                // Check independent admin-granted permissions in UserPagePermissions
                bool hasOfficersPerm = PermissionManager.HasAnyBarAccess(nic, "Officers");
                bool hasSailorsPerm = PermissionManager.HasAnyBarAccess(nic, "SeniorSailors");

                officersBarMainMenu.Visible = hasOfficersPerm;
                seniorSailorsBarMainMenu.Visible = hasSailorsPerm;
            }
            catch
            {
                officersBarMainMenu.Visible = false;
                seniorSailorsBarMainMenu.Visible = false;
            }
        }

        #endregion

        #region Button Click Events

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

        #endregion
    }
}
