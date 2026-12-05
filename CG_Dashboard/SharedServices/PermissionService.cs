using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;

namespace CG_Dashboard
{
    public static class PermissionService
    {
        private static readonly string ConnStr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        public static string GetLoginIdForNic(string nic)
        {
            if (string.IsNullOrEmpty(nic)) return null;
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 Login_ID FROM Member_Sign_Up WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                var r = cmd.ExecuteScalar();
                if (r != null) return r.ToString();
            }

            // fallback
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 Login_ID FROM Admin_Table WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                var r = cmd.ExecuteScalar();
                if (r != null) return r.ToString();
            }
            return null;
        }

        public static HashSet<string> GetPermissionsForLogin(string loginId)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(loginId)) return set;
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"
                SELECT PermissionKey FROM UserPermissions WHERE LoginID = @login AND IsGranted = 1
                UNION
                SELECT rp.PermissionKey FROM UserRoles ur JOIN RolePermissions rp ON rp.RoleID = ur.RoleID WHERE ur.LoginID = @login AND ur.IsActive = 1 AND rp.IsActive = 1", conn))
            {
                cmd.Parameters.AddWithValue("@login", loginId);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read()) set.Add(rdr.GetString(0));
                }
            }
            return set;
        }

        public static bool HasPermissionByNic(string nic, string permissionKey)
        {
            var login = GetLoginIdForNic(nic);
            if (string.IsNullOrEmpty(login)) return false;
            var perms = GetPermissionsForLogin(login);
            return perms.Contains(permissionKey);
        }

        public static bool IsInRoleByNic(string nic, string roleName)
        {
            var login = GetLoginIdForNic(nic);
            if (string.IsNullOrEmpty(login)) return false;
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM UserRoles ur JOIN Roles r ON ur.RoleID = r.RoleID WHERE ur.LoginID = @login AND r.RoleName = @rname AND ur.IsActive = 1", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@rname", roleName);
                conn.Open();
                var r = cmd.ExecuteScalar();
                return (r != null && Convert.ToInt32(r) > 0);
            }
        }

        public static void RegisterAllPagesFromFileSystem(Page page)
        {
            try
            {
                string root = page.Server.MapPath("~");
                var files = Directory.GetFiles(root, "*.aspx", SearchOption.AllDirectories);
                using (var conn = new SqlConnection(ConnStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    foreach (var f in files)
                    {
                        // compute relative url
                        var rel = f.Substring(root.Length).Replace("\\", "/").TrimStart('/');
                        // ignore master and folders like App_Code, bin
                        if (rel.StartsWith("App_Code", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.IndexOf("Site1.Master", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        if (rel.IndexOf("Login", StringComparison.OrdinalIgnoreCase) >= 0 && rel.EndsWith("Login.aspx", StringComparison.OrdinalIgnoreCase)) continue;
                        string url = "/" + rel;
                        // simple name
                        string name = Path.GetFileNameWithoutExtension(f);
                        cmd.CommandText = "IF NOT EXISTS (SELECT 1 FROM ApplicationPages WHERE PageUrl = @url) INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName) VALUES (@pname, @url, @module)";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@url", url);
                        cmd.Parameters.AddWithValue("@pname", name);
                        cmd.Parameters.AddWithValue("@module", "Uncategorized");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { /* safe to ignore on failures */ }
        }

        public static bool UpdateUserPasswordByNic(string nic, string newPassword)
        {
            if (string.IsNullOrEmpty(nic) || newPassword == null) return false;
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                var tx = conn.BeginTransaction();
                cmd.Transaction = tx;
                try
                {
                    // Update Member_Sign_Up
                    cmd.CommandText = "UPDATE Member_Sign_Up SET UPassword = @pwd WHERE NIC_Number = @nic";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@pwd", newPassword);
                    cmd.Parameters.AddWithValue("@nic", nic);
                    cmd.ExecuteNonQuery();

                    // Update Admin_Table
                    cmd.CommandText = "IF EXISTS (SELECT 1 FROM Admin_Table WHERE NIC_Number = @nic) UPDATE Admin_Table SET UPassword = @pwd WHERE NIC_Number = @nic";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@pwd", newPassword);
                    cmd.Parameters.AddWithValue("@nic", nic);
                    cmd.ExecuteNonQuery();

                    // Optionally insert audit
                    cmd.CommandText = "INSERT INTO PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t, @a, @d, @by)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@t", nic);
                    cmd.Parameters.AddWithValue("@a", "PasswordChange");
                    cmd.Parameters.AddWithValue("@d", "User changed password (via PermissionService)");
                    cmd.Parameters.AddWithValue("@by", HttpContext.Current?.Session?["Login_ID"] ?? "system");
                    cmd.ExecuteNonQuery();

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    return false;
                }
            }
        }

        public static void UpsertUserPagePermission(string nic, string pageUrl, bool allowAccess, bool allowActions, string performedBy)
        {
            if (string.IsNullOrEmpty(nic) || string.IsNullOrEmpty(pageUrl)) return;
            if (allowActions && !allowAccess) throw new ArgumentException("Allow Actions requires Allow Access.");
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                // Upsert into UserPagePermissions table (create if not exists)
                cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
    INSERT INTO UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, @url, @a, @b, @by, GETDATE())
ELSE
    UPDATE UserPagePermissions SET AllowAccess = @a, AllowActions = @b, ModifiedBy = @by, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = @url";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@nic", nic);
                cmd.Parameters.AddWithValue("@url", pageUrl);
                cmd.Parameters.AddWithValue("@a", allowAccess ? 1 : 0);
                cmd.Parameters.AddWithValue("@b", allowActions ? 1 : 0);
                cmd.Parameters.AddWithValue("@by", performedBy ?? (object)DBNull.Value);
                try { cmd.ExecuteNonQuery(); } catch { }
            }
        }
    }
}
