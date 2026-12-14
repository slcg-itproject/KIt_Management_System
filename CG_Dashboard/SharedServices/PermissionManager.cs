using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

namespace CG_Dashboard
{
    public static class PermissionManager
    {
        private static readonly string ConnStr =
            ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        #region Temporary Directive Authorization State

        public class DirectiveAuthorization
        {
            public string Nic { get; set; }
            public string PageUrl { get; set; }
            public string DirectiveRecordId { get; set; }
            public string MsgRefId { get; set; }
            public DateTime ExpiryTime { get; set; }
        }

        // Thread-safe dictionary tracking active directive temporary access tickets keyed by a unique token or (nic_page)
        private static readonly ConcurrentDictionary<string, DirectiveAuthorization> ActiveDirectiveAuths =
            new ConcurrentDictionary<string, DirectiveAuthorization>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Registers a temporary full-access directive ticket for the recipient.
        /// Valid for 2 hours by default or until explicitly revoked/completed.
        /// </summary>
        public static string IssueDirectiveTemporaryTicket(string nic, string pageUrl, string directiveRecordId, string msgRefId, int durationMinutes = 120)
        {
            if (string.IsNullOrEmpty(nic) || string.IsNullOrEmpty(pageUrl)) return null;

            string normPage = NormalizePath(pageUrl);
            string token = Guid.NewGuid().ToString("N");
            var auth = new DirectiveAuthorization
            {
                Nic = nic.Trim(),
                PageUrl = normPage,
                DirectiveRecordId = directiveRecordId,
                MsgRefId = msgRefId,
                ExpiryTime = DateTime.UtcNow.AddMinutes(durationMinutes)
            };

            ActiveDirectiveAuths[token] = auth;

            // Also associate with session for transparent navigation
            var ctx = HttpContext.Current;
            if (ctx?.Session != null)
            {
                ctx.Session["ActiveDirectiveToken"] = token;
                ctx.Session["DirectivePage_" + normPage.ToLowerInvariant()] = token;
            }

            return token;
        }

        /// <summary>
        /// Validates whether the current authenticated user has active temporary directive authorization for the requested page.
        /// </summary>
        public static bool HasValidDirectiveAuthorization(string nic, string pageUrl)
        {
            if (string.IsNullOrEmpty(nic) || string.IsNullOrEmpty(pageUrl)) return false;

            string normPage = NormalizePath(pageUrl);
            var ctx = HttpContext.Current;
            if (ctx == null) return false;

            // Check if there is a token passed via query string or stored in session
            string token = ctx.Request?.QueryString["dtoken"];
            if (string.IsNullOrEmpty(token))
            {
                token = ctx.Session?["DirectivePage_" + normPage.ToLowerInvariant()] as string;
            }
            if (string.IsNullOrEmpty(token))
            {
                token = ctx.Session?["ActiveDirectiveToken"] as string;
            }

            if (!string.IsNullOrEmpty(token) && ActiveDirectiveAuths.TryGetValue(token, out var auth))
            {
                // Verify intended recipient and destination page match, and not expired
                if (DateTime.UtcNow <= auth.ExpiryTime &&
                    string.Equals(auth.Nic, nic.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(auth.PageUrl, normPage, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                else if (DateTime.UtcNow > auth.ExpiryTime)
                {
                    ActiveDirectiveAuths.TryRemove(token, out _);
                }
            }

            return false;
        }

        /// <summary>
        /// Revokes any temporary authorization associated with the given directive or token upon completion.
        /// </summary>
        public static void RevokeDirectiveTemporaryTicket(string tokenOrRecordId)
        {
            if (string.IsNullOrEmpty(tokenOrRecordId)) return;

            ActiveDirectiveAuths.TryRemove(tokenOrRecordId, out _);

            foreach (var kvp in ActiveDirectiveAuths)
            {
                if (string.Equals(kvp.Value.DirectiveRecordId, tokenOrRecordId, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(kvp.Value.MsgRefId, tokenOrRecordId, StringComparison.OrdinalIgnoreCase))
                {
                    ActiveDirectiveAuths.TryRemove(kvp.Key, out _);
                }
            }
        }

        #endregion

        #region User Status Check

        /// <summary>
        /// Checks if the user's account is active in Member_Sign_Up.
        /// If suspended ('Pending') or deactivated ('Deactive'), returns false.
        /// </summary>
        public static bool IsAccountActive(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return false;

            if (AccessControlService.IsActiveForCurrentUser(nic))
                return true;

            try
            {
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SELECT TOP 1 U_Status FROM Member_Sign_Up WHERE NIC_Number = @nic", conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic.Trim());
                    conn.Open();
                    var status = cmd.ExecuteScalar() as string;
                    if (string.IsNullOrEmpty(status))
                    {
                        // Check Admin_Table fallback if applicable
                        using (var cmd2 = new SqlCommand("SELECT TOP 1 1 FROM Admin_Table WHERE NIC_Number = @nic", conn))
                        {
                            cmd2.Parameters.AddWithValue("@nic", nic.Trim());
                            var r = cmd2.ExecuteScalar();
                            return r != null;
                        }
                    }
                    return string.Equals(status.Trim(), "Active", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Permission Checking

        /// <summary>
        /// Returns all permission keys for a user (direct grants + role grants).
        /// Cached in HttpContext.Items for the duration of the request.
        /// </summary>
        public static HashSet<string> GetUserPermissions(string loginId)
        {
            if (string.IsNullOrEmpty(loginId)) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var cacheKey = "Perms_" + loginId;
            if (HttpContext.Current?.Items[cacheKey] is HashSet<string> cached)
                return cached;

            var perms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"
                SELECT PermissionKey FROM UserPermissions
                WHERE LoginID = @uid AND IsGranted = 1
                UNION
                SELECT rp.PermissionKey
                FROM UserRoles ur
                JOIN RolePermissions rp ON rp.RoleID = ur.RoleID
                WHERE ur.LoginID = @uid", conn))
            {
                cmd.Parameters.AddWithValue("@uid", loginId);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read())
                        perms.Add(rdr.GetString(0));
            }

            if (HttpContext.Current != null)
                HttpContext.Current.Items[cacheKey] = perms;

            return perms;
        }

        /// <summary>True if the current logged-in user has the given permission.</summary>
        public static bool Has(string permissionKey)
        {
            var loginId = HttpContext.Current?.Session?["Login_ID"] as string;
            if (string.IsNullOrEmpty(loginId)) return false;
            return GetUserPermissions(loginId).Contains(permissionKey);
        }

        /// <summary>
        /// Public landing and authentication pages that do not require explicit per-user permissions.
        /// </summary>
        public static readonly HashSet<string> PublicOrCommonPages = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "/Home.aspx",
            "/UserLogin.aspx",
            "/UserSignup.aspx",
            "/AccessDenied.aspx"
        };

        public static bool IsSuperAdminNic(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return false;
            try
            {
                var protectedNic = System.Text.RegularExpressions.Regex.Replace(nic.Trim().ToLowerInvariant(), "[^a-z0-9]", "");
                if (protectedNic == "882403211v" || protectedNic == "198211200870") return true;
                var configured = ConfigurationManager.AppSettings["SuperAdminNICs"] ?? "";
                var list = configured.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                var n = nic.Trim().ToLowerInvariant();
                var cleaned = System.Text.RegularExpressions.Regex.Replace(n, "[^a-z0-9]", "");
                foreach (var s in list)
                {
                    var cs = System.Text.RegularExpressions.Regex.Replace(s.Trim().ToLowerInvariant(), "[^a-z0-9]", "");
                    if (string.Equals(cleaned, cs, StringComparison.OrdinalIgnoreCase)) return true;
                }
            }
            catch { }
            return false;
        }

        public static bool IsProtectedSuperAdminNic(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return false;
            var cleaned = System.Text.RegularExpressions.Regex.Replace(nic.Trim().ToLowerInvariant(), "[^a-z0-9]", "");
            if (cleaned == "882403211v" || cleaned == "198211200870") return true;
            var currentNic = HttpContext.Current?.Session?["NIC_Number"] as string;
            if (!string.IsNullOrWhiteSpace(currentNic) &&
                string.Equals(currentNic.Trim(), nic.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return AccessControlService.IsProtectedSuperAdminForCurrentUser();
            }
            try
            {
                using (var connection = new SqlConnection(ConnStr))
                using (var command = new SqlCommand("SELECT TOP 1 NAVY_Official_Number FROM dbo.Member_Sign_Up WHERE NIC_Number=@nic", connection))
                {
                    command.Parameters.AddWithValue("@nic", nic.Trim());
                    connection.Open();
                    return AccessControlService.IsProtectedOfficial(Convert.ToString(command.ExecuteScalar()));
                }
            }
            catch { return false; }
        }

        public static bool IsCurrentUserSuperAdmin()
        {
            try
            {
                var nic = HttpContext.Current?.Session?["NIC_Number"] as string;
                return IsSuperAdminNic(nic);
            }
            catch { return false; }
        }

        public static bool IsAuthenticated()
        {
            try
            {
                var nic = HttpContext.Current?.Session?["NIC_Number"] as string;
                return !string.IsNullOrWhiteSpace(nic);
            }
            catch { return false; }
        }

        public static bool VerifyActiveUserPassword(string nic, string loginId, string enteredPassword, out string errorMessage)
        {
            errorMessage = null;
            string cleanNic = (nic ?? "").Trim();
            string cleanLogin = (loginId ?? "").Trim();
            if (string.IsNullOrEmpty(cleanNic))
            {
                errorMessage = "Session expired. Please log in again.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(enteredPassword))
            {
                errorMessage = "Please enter your account password to confirm.";
                return false;
            }

            try
            {
                using (var conn = new SqlConnection(ConnStr))
                {
                    conn.Open();
                    string sql = !string.IsNullOrEmpty(cleanLogin)
                        ? @"SELECT TOP 1 UPassword FROM dbo.Member_Sign_Up
                            WHERE U_Status = 'Active'
                              AND LTRIM(RTRIM(NIC_Number)) = @nic
                              AND LTRIM(RTRIM(Login_ID)) = @login"
                        : @"SELECT TOP 1 UPassword FROM dbo.Member_Sign_Up
                            WHERE U_Status = 'Active'
                              AND LTRIM(RTRIM(NIC_Number)) = @nic";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nic", cleanNic);
                        if (!string.IsNullOrEmpty(cleanLogin))
                            cmd.Parameters.AddWithValue("@login", cleanLogin);

                        object res = cmd.ExecuteScalar();
                        if (res == null || res == DBNull.Value)
                        {
                            errorMessage = "Active user account could not be verified.";
                            return false;
                        }

                        string dbPwd = Convert.ToString(res);
                        if (!string.Equals(dbPwd.Trim(), enteredPassword.Trim(), StringComparison.Ordinal))
                        {
                            errorMessage = "Incorrect password for the logged-in user.";
                            return false;
                        }
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Password verification failed: " + ex.Message;
                return false;
            }
        }

        private static string NormalizePath(string href)
        {
            if (string.IsNullOrEmpty(href)) return null;
            try
            {
                if (href.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    var u = new Uri(href);
                    href = u.AbsolutePath;
                }
                var idx = href.IndexOfAny(new[] { '?', '#' });
                if (idx >= 0) href = href.Substring(0, idx);

                var fname = System.IO.Path.GetFileName(href.Replace("\\", "/"));
                if (string.IsNullOrEmpty(fname)) return null;

                if (fname.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase))
                {
                    return "/" + fname + "?bar=Officers";
                }

                return "/" + fname;
            }
            catch { return href; }
        }

        public static bool HasAnyBarAccess(string nic, string barSystem)
        {
            if (string.IsNullOrEmpty(nic)) return false;
            try
            {
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM UserPagePermissions WHERE NIC_Number = @nic AND PageUrl LIKE '%?bar=' + @bar AND AllowAccess = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic);
                    cmd.Parameters.AddWithValue("@bar", barSystem);
                    conn.Open();
                    var r = cmd.ExecuteScalar();
                    return r != null && Convert.ToInt32(r) > 0;
                }
            }
            catch { return false; }
        }

        /// <summary>Uses the application-wide baseline and explicit per-user grants.</summary>
        public static bool CanAccessUrlForCurrentUser(string href)
        {
            return AccessControlService.HasAccess(href);
        }

        /// <summary>Actions require both page access and the action grant.</summary>
        public static bool CanPerformActionsForCurrentUser(string href)
        {
            return AccessControlService.HasActions(href);
        }

        public static string NormalizeUrl(string href)
        {
            return AccessControlService.NormalizeUrl(href);
        }

        public static void LogUserActivity(string targetLoginOrNic, string actionType, string details, string pageUrl = null, string performedBy = null)
        {
            try
            {
                string actor = performedBy;
                if (string.IsNullOrWhiteSpace(actor))
                {
                    actor = HttpContext.Current?.Session?["Login_ID"] as string;
                }
                if (string.IsNullOrWhiteSpace(actor)) actor = "system";

                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO dbo.PermissionAuditLog (TargetLoginID, ActionType, PageUrl, PermissionDetails, PerformedBy) VALUES (@t, @a, @p, @d, @by)";
                    cmd.Parameters.AddWithValue("@t", string.IsNullOrWhiteSpace(targetLoginOrNic) ? (object)DBNull.Value : targetLoginOrNic.Trim());
                    cmd.Parameters.AddWithValue("@a", string.IsNullOrWhiteSpace(actionType) ? "Activity" : actionType.Trim());
                    cmd.Parameters.AddWithValue("@p", string.IsNullOrWhiteSpace(pageUrl) ? (object)DBNull.Value : pageUrl.Trim());
                    cmd.Parameters.AddWithValue("@d", string.IsNullOrWhiteSpace(details) ? (object)DBNull.Value : details.Trim());
                    cmd.Parameters.AddWithValue("@by", actor.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        public static void AuditAccessDenied(string nic, string pageUrl, string reason)
        {
            try
            {
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t,@a,@d,@by)";
                    cmd.Parameters.AddWithValue("@t", nic ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@a", "AccessDenied");
                    cmd.Parameters.AddWithValue("@d", (pageUrl ?? "") + " - " + (reason ?? ""));
                    cmd.Parameters.AddWithValue("@by", HttpContext.Current?.Session?["Login_ID"] ?? "system");
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        #endregion
    }
}
