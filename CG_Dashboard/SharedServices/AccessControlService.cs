using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    // One policy for Global.asax, the master page, standalone pages and page services.
    public static class AccessControlService
    {
        public sealed class Grant
        {
            public bool Access { get; set; }
            public bool Actions { get; set; }
            public Grant(bool access, bool actions) { Access = access; Actions = access && actions; }
        }

        private sealed class Snapshot
        {
            public string Nic;
            public DateTime LoadedUtc;
            public bool Active;
            public bool Administrator;
            public bool ProtectedOfficial;
            public readonly Dictionary<string, Grant> Grants = new Dictionary<string, Grant>(StringComparer.OrdinalIgnoreCase);
        }

        private static readonly Dictionary<string, Grant> Baseline = new Dictionary<string, Grant>(StringComparer.OrdinalIgnoreCase)
        {
            { "/Home.aspx", new Grant(true, false) },
            { "/PersonalProfile.aspx", new Grant(true, true) },
            { "/UserLogin.aspx", new Grant(true, true) },
            { "/UserSignup.aspx", new Grant(true, true) },
            { "/AccessDenied.aspx", new Grant(true, false) }
        };

        public static string NormalizeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            try
            {
                var source = HttpUtility.UrlDecode(url).Trim().Replace("\\.", ".");
                if (Uri.IsWellFormedUriString(source, UriKind.Absolute)) source = new Uri(source).PathAndQuery;
                var question = source.IndexOf('?');
                var path = question < 0 ? source : source.Substring(0, question);
                var file = System.IO.Path.GetFileName(path.Replace('\\', '/')).Trim();
                file = Regex.Replace(file, @"\s+\.aspx$", ".aspx", RegexOptions.IgnoreCase);
                if (!file.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase)) return null;
                if (file.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase))
                {
                    return "/" + file + "?bar=Officers";
                }
                return "/" + file;
            }
            catch { return null; }
        }

        public static Grant BaselineFor(string url)
        {
            var key = NormalizeUrl(url);
            Grant grant;
            return key != null && Baseline.TryGetValue(key, out grant) ? grant : new Grant(false, false);
        }

        public static bool IsQuickActivationUrl(string url)
        {
            if (!string.Equals(NormalizeUrl(url), "/Member_Management.aspx", StringComparison.OrdinalIgnoreCase)) return false;
            var question = (url ?? "").IndexOf('?');
            if (question < 0) return false;
            return string.Equals(HttpUtility.ParseQueryString(url.Substring(question + 1))["quick"], "activate", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsQuickActivationPostback(HttpRequest request)
        {
            if (request == null || !string.Equals(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase)) return true;
            var target = request.Form["__EVENTTARGET"];
            if (!string.IsNullOrWhiteSpace(target))
                return Regex.IsMatch(target.Split('$').Last(), @"^(btnLookupActivation|btnActivateQuick)$", RegexOptions.IgnoreCase);
            return request.Form.AllKeys.Any(key => key != null &&
                Regex.IsMatch(key.Split('$').Last(), @"^(btnLookupActivation|btnActivateQuick)$", RegexOptions.IgnoreCase));
        }

        private static Snapshot Current()
        {
            var context = HttpContext.Current;
            var nic = Convert.ToString(context == null || context.Session == null ? null : context.Session["NIC_Number"]);
            if (string.IsNullOrWhiteSpace(nic)) return null;
            var cached = context.Session["SLCG_RbacSnapshot"] as Snapshot;
            if (cached != null && string.Equals(cached.Nic, nic, StringComparison.OrdinalIgnoreCase) &&
                DateTime.UtcNow - cached.LoadedUtc < TimeSpan.FromSeconds(30)) return cached;

            var snapshot = new Snapshot { Nic = nic, LoadedUtc = DateTime.UtcNow };
            var foundMember = false;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand("SELECT TOP 1 U_Status,User_type,NAVY_Official_Number,SLCG_Official_Number FROM dbo.Member_Sign_Up WHERE NIC_Number=@nic", connection))
                {
                    command.Parameters.AddWithValue("@nic", nic);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            foundMember = true;
                            snapshot.Active = string.Equals(Convert.ToString(reader[0]).Trim(), "Active", StringComparison.OrdinalIgnoreCase);
                            var role = Convert.ToString(reader[1]).Trim();
                            snapshot.ProtectedOfficial =
                                string.Equals(Regex.Replace(nic, @"[^A-Za-z0-9]", ""), "882403211V", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(Regex.Replace(nic, @"[^A-Za-z0-9]", ""), "198211200870", StringComparison.OrdinalIgnoreCase) ||
                                IsProtectedOfficial(Convert.ToString(reader[2])) || IsProtectedOfficial(Convert.ToString(reader[3]));
                            snapshot.Administrator = IsAdminRole(role) ||
                                PermissionManager.IsSuperAdminNic(nic) ||
                                snapshot.ProtectedOfficial;
                        }
                    }
                }
                if (!foundMember)
                {
                    using (var command = new SqlCommand("SELECT TOP 1 1 FROM dbo.Admin_Table WHERE NIC_Number=@nic", connection))
                    {
                        command.Parameters.AddWithValue("@nic", nic);
                        snapshot.Active = command.ExecuteScalar() != null;
                        if (snapshot.Active) snapshot.Administrator = true;
                    }
                }
                using (var command = new SqlCommand(@"SELECT PageUrl,AllowAccess,AllowActions FROM dbo.UserPagePermissions
WHERE NIC_Number=@nic ORDER BY ISNULL(ModifiedDate,CreatedDate) DESC", connection))
                {
                    command.Parameters.AddWithValue("@nic", nic);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var key = NormalizeUrl(Convert.ToString(reader[0]));
                            if (key != null && !snapshot.Grants.ContainsKey(key))
                                snapshot.Grants.Add(key, new Grant(!reader.IsDBNull(1) && Convert.ToBoolean(reader[1]),
                                    !reader.IsDBNull(2) && Convert.ToBoolean(reader[2])));
                        }
                    }
                }
            }
            context.Session["SLCG_RbacSnapshot"] = snapshot;
            return snapshot;
        }

        private static bool IsAdminRole(string role)
        {
            return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "System Administrator", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "System Admin", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsProtectedOfficial(string official)
        {
            var compact = Regex.Replace(official ?? "", @"[^A-Za-z0-9]", "");
            return string.Equals(compact, "NRT3354", StringComparison.OrdinalIgnoreCase);
        }

        public static void InvalidateCurrentSession()
        {
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            if (session != null) session.Remove("SLCG_RbacSnapshot");
        }

        public static bool IsAdministratorForCurrentUser()
        {
            try { var snapshot = Current(); return snapshot != null && snapshot.Active && snapshot.Administrator; }
            catch { return false; }
        }

        public static bool IsActiveForCurrentUser(string nic)
        {
            try
            {
                var snapshot = Current();
                if (snapshot != null && string.Equals(snapshot.Nic, (nic ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
                    return snapshot.Active;
                return false;
            }
            catch { return false; }
        }

        public static bool IsProtectedSuperAdminForCurrentUser()
        {
            try { var snapshot = Current(); return snapshot != null && snapshot.ProtectedOfficial; }
            catch { return false; }
        }

        public static bool HasAnyBarGrantForCurrentUser()
        {
            try
            {
                var snapshot = Current();
                if (snapshot == null || !snapshot.Active) return false;
                if (snapshot.Administrator) return true;
                foreach (var kvp in snapshot.Grants)
                {
                    if (kvp.Value != null && kvp.Value.Access &&
                        kvp.Key.StartsWith("/Bar_", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                return false;
            }
            catch { return false; }
        }

        private static string ExtractQueryParam(string url, string paramName)
        {
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(paramName)) return null;
            int qIdx = url.IndexOf('?');
            if (qIdx < 0 || qIdx >= url.Length - 1) return null;
            var query = HttpUtility.ParseQueryString(url.Substring(qIdx + 1));
            return query[paramName];
        }

        private static string BarFromReference(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference)) return null;
            if (reference.StartsWith("BAR-O-", StringComparison.OrdinalIgnoreCase)) return BarDatabaseHelper.SystemOfficers;
            return null;
        }

        public static bool HasAccess(string url)
        {
            var key = NormalizeUrl(url);
            if (key == null) return false;
            if (key.Equals("/UserLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                key.Equals("/UserSignup.aspx", StringComparison.OrdinalIgnoreCase) ||
                key.Equals("/AccessDenied.aspx", StringComparison.OrdinalIgnoreCase)) return true;
            if (IsQuickActivationUrl(url))
            {
                try { var quick = Current(); return quick != null && quick.Active; }
                catch { return false; }
            }
            try
            {
                var snapshot = Current();
                if (snapshot == null || !snapshot.Active) return false;
                if (snapshot.Administrator) return true;
                if (key.Equals("/Bar_Purchase_Approval.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    string reference = ExtractQueryParam(url, "ref");
                    if (!string.IsNullOrWhiteSpace(reference))
                        return StockAuthorizationService.CanViewReference(snapshot.Nic, reference);
                    return StockAuthorizationService.HasBarPagePermission(snapshot.Nic, BarDatabaseHelper.SystemOfficers, false);
                }
                if (key.Equals("/Officers_Bar_Quick_Access.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    return HasAccess("/Bar_POS_Sales.aspx?bar=Officers") ||
                           HasAccess("/Bar_Item_Management.aspx?bar=Officers") ||
                           HasAccess("/Bar_Purchase_Management.aspx?bar=Officers") ||
                           HasAccess("/Bar_Settlement_Recovery.aspx?bar=Officers") ||
                           HasAccess("/Bar_Reports.aspx?bar=Officers") ||
                           (HasAccess("/Officer_Bar_Stock_Authorization.aspx") &&
                            StockAuthorizationService.HasBarPagePermission(snapshot.Nic, BarDatabaseHelper.SystemOfficers, false));
                }
                if (key.Equals("/Bill_Management_Quick_Access.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    Grant hubGrant;
                    if (snapshot.Grants.TryGetValue(key, out hubGrant) && hubGrant.Access)
                        return true;
                    return HasAccess("/Bill_Register.aspx") ||
                           HasAccess("/Bill_Payment.aspx") ||
                           HasAccess("/Bill_Approval.aspx") ||
                           HasAccess("/Bill_Analysis_Dashboard.aspx") ||
                           HasAccess("/Bill_Reports.aspx") ||
                           HasAccess("/Bill_Search.aspx") ||
                           HasAccess("/Bill_Officer_Setup.aspx");
                }
                if (key.Equals("/Kit_Management_Quick_Access.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    Grant hubGrant;
                    if (snapshot.Grants.TryGetValue(key, out hubGrant) && hubGrant.Access)
                        return true;
                    return HasAccess("/Kit_Register.aspx") ||
                           HasAccess("/Kit_Oncharge.aspx") ||
                           BaselineFor(key).Access;
                }
                Grant grant;
                if (snapshot.Grants.TryGetValue(key, out grant)) return grant.Access;
                return BaselineFor(key).Access;
            }
            catch { return false; }
        }

        public static bool HasActions(string url)
        {
            var key = NormalizeUrl(url);
            if (key == null || !HasAccess(url)) return false;
            if (key.Equals("/UserLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                key.Equals("/UserSignup.aspx", StringComparison.OrdinalIgnoreCase)) return true;
            if (IsQuickActivationUrl(url)) return true;
            try
            {
                var snapshot = Current();
                if (snapshot == null || !snapshot.Active) return false;
                if (snapshot.Administrator) return true;
                if (key.Equals("/Bar_Purchase_Approval.aspx", StringComparison.OrdinalIgnoreCase))
                {
                    string bar = BarFromReference(ExtractQueryParam(url, "ref"));
                    return bar != null && StockAuthorizationService.HasBarPagePermission(snapshot.Nic, bar, true);
                }
                Grant grant;
                if (snapshot.Grants.TryGetValue(key, out grant)) return grant.Access && grant.Actions;
                var baseline = BaselineFor(key);
                return baseline.Access && baseline.Actions;
            }
            catch { return false; }
        }

        public static void EnforceAccess(string url)
        {
            if (HasAccess(url)) return;
            var context = HttpContext.Current;
            context.Response.Redirect(string.IsNullOrWhiteSpace(Convert.ToString(context.Session?["NIC_Number"])) ?
                "~/UserLogin.aspx" : "~/AccessDenied.aspx", false);
            context.ApplicationInstance.CompleteRequest();
        }

        private static bool ReadOnlyControl(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            var text = value.ToLowerInvariant();
            if (Regex.IsMatch(text, @"(save|insert|update|delete|remove|submit|approve|reject|activate|deactivate|suspend|issue|create|upload|import|synchroni[sz]e|complete|settle|authorize|assign|transfer|return|dispose|purchase|recover|pay)", RegexOptions.IgnoreCase))
                return false;
            return Regex.IsMatch(text, @"(^|[^a-z])(search|find|filter|view|print|export|download|refresh|clear|back|next|previous|page|sort|select|lookup|load|cancel|close|navigate)([^a-z]|$)") ||
                   Regex.IsMatch(text, @"^(btn|lnk|cmd|button|linkbutton)?(search|find|filter|view|print|export|download|refresh|clear|back|next|previous|page|sort|select|lookup|load|cancel|close)", RegexOptions.IgnoreCase);
        }

        private static bool IsMasterNavigation(Control control)
        {
            if (!(control?.NamingContainer is Site1)) return false;
            return Regex.IsMatch(control.ID ?? "", @"^(LinkButton[1-4]|homeLogout)$", RegexOptions.IgnoreCase);
        }

        private static bool IsMasterNavigationTarget(string target)
        {
            var parts = (target ?? "").Split('$');
            return parts.Length == 2 && string.Equals(parts[0], "ctl00", StringComparison.OrdinalIgnoreCase) &&
                Regex.IsMatch(parts[1], @"^(LinkButton[1-4]|homeLogout)$", RegexOptions.IgnoreCase);
        }

        public static bool IsReadOnlyPostback(HttpRequest request)
        {
            if (request == null || !string.Equals(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase)) return true;
            foreach (var key in request.Form.AllKeys)
            {
                if (string.IsNullOrEmpty(key) || key.StartsWith("__", StringComparison.Ordinal)) continue;
                var last = key.Split('$').Last();
                if (last.EndsWith(".x", StringComparison.OrdinalIgnoreCase) || last.EndsWith(".y", StringComparison.OrdinalIgnoreCase))
                    last = last.Substring(0, last.Length - 2);
                if (Regex.IsMatch(last, @"^(btn|button|cmd|lnk|linkbutton)", RegexOptions.IgnoreCase) && !ReadOnlyControl(last))
                    return false;
            }
            var target = request.Form["__EVENTTARGET"];
            var argument = request.Form["__EVENTARGUMENT"];
            if (!string.IsNullOrWhiteSpace(target))
            {
                if (!string.IsNullOrWhiteSpace(argument))
                    return Regex.IsMatch(argument, @"^(Page|Sort|Select)\$", RegexOptions.IgnoreCase) ||
                        (ReadOnlyControl(argument) && ReadOnlyControl(target.Split('$').Last()));
                return IsMasterNavigationTarget(target) || ReadOnlyControl(target.Split('$').Last());
            }
            var foundReadOnlyButton = false;
            foreach (var key in request.Form.AllKeys)
            {
                if (string.IsNullOrEmpty(key) || key.StartsWith("__", StringComparison.Ordinal)) continue;
                var last = key.Split('$').Last();
                var imageButton = last.EndsWith(".x", StringComparison.OrdinalIgnoreCase) || last.EndsWith(".y", StringComparison.OrdinalIgnoreCase);
                if (imageButton) last = last.Substring(0, last.Length - 2);
                if (!imageButton && !Regex.IsMatch(last, @"^(btn|button|cmd|lnk|linkbutton)", RegexOptions.IgnoreCase)) continue;
                if (!ReadOnlyControl(last)) return false;
                foundReadOnlyButton = true;
            }
            return foundReadOnlyButton;
        }

        public static void EnforceActions(Page page)
        {
            if (page == null) return;
            ApplyActionControls(page, HasActions(page.Request.RawUrl));
        }

        private static void ApplyActionControls(Control root, bool allowed)
        {
            if (root == null) return;
            var grid = root as GridView;
            if (grid != null)
            {
                foreach (DataControlField field in grid.Columns)
                {
                    var command = field as CommandField;
                    var button = field as ButtonField;
                    if (!allowed && ((command != null && (command.ShowEditButton || command.ShowDeleteButton || command.ShowInsertButton)) ||
                        (button != null && !ReadOnlyControl(button.CommandName)) ||
                        (!string.IsNullOrWhiteSpace(field.HeaderText) &&
                         Regex.IsMatch(field.HeaderText, @"^(action|actions|edit|delete|remove|approve|submit)$", RegexOptions.IgnoreCase))))
                        field.Visible = false;
                }
            }
            var web = root as WebControl;
            if (web != null && (web is Button || web is LinkButton || web is ImageButton))
            {
                var button = web as Button;
                var link = web as LinkButton;
                var label = (button == null ? link == null ? "" : link.Text : button.Text) + " " + web.ID;
                var commandName = button == null ? link == null ? "" : link.CommandName : button.CommandName;
                if (!IsMasterNavigation(web) && (web.CssClass.IndexOf("action-control", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    string.Equals(web.Attributes["data-action"], "true", StringComparison.OrdinalIgnoreCase) ||
                    (!ReadOnlyControl(label) && !ReadOnlyControl(commandName))))
                {
                    web.Attributes["data-action"] = "true";
                    if (!allowed) web.Visible = false;
                }
            }
            var html = root as HtmlControl;
            if (html != null && (html is HtmlButton || html is HtmlInputButton))
            {
                if (string.Equals(html.Attributes["data-action"], "true", StringComparison.OrdinalIgnoreCase) ||
                    !ReadOnlyControl(html.ID + " " + html.Attributes["value"] + " " +
                        ((html as HtmlContainerControl)?.InnerText ?? "")))
                {
                    html.Attributes["data-action"] = "true";
                    if (!allowed) html.Visible = false;
                }
            }
            foreach (Control child in root.Controls) ApplyActionControls(child, allowed);
        }
    }
}
