using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace CG_Dashboard
{
    public class IA_DownloadHandler : IHttpHandler, IRequiresSessionState
    {
        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }

        public void ProcessRequest(HttpContext context)
        {
            var session = context.Session;
            string actor = Convert.ToString(session?["NIC_Number"]);
            if (string.IsNullOrWhiteSpace(actor))
            {
                context.Response.StatusCode = 401;
                context.Response.Write("Authentication required.");
                return;
            }

            long docId;
            if (!long.TryParse(context.Request.QueryString["docId"], out docId) || docId <= 0)
            {
                context.Response.StatusCode = 400;
                context.Response.Write("Invalid document ID.");
                return;
            }

            string mode = (context.Request.QueryString["mode"] ?? "download").ToLowerInvariant();
            if (mode != "view" && mode != "download") mode = "download";

            string filePath = null;
            string originalFileName = null;
            string extension = null;
            string visibilityType = null;
            string categoryPageUrl = null;

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"SELECT d.FilePath, d.UploadedFileName, d.FileExtension, c.VisibilityType, c.PageUrl 
                                              FROM dbo.IA_Documents d
                                              INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID = c.CategoryID
                                              WHERE d.DocumentID = @id AND d.IsActive = 1", conn))
            {
                cmd.Parameters.AddWithValue("@id", docId);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        filePath = Convert.ToString(rdr["FilePath"]);
                        originalFileName = Convert.ToString(rdr["UploadedFileName"]);
                        extension = Convert.ToString(rdr["FileExtension"]).ToLowerInvariant();
                        visibilityType = Convert.ToString(rdr["VisibilityType"]);
                        categoryPageUrl = rdr["PageUrl"] != DBNull.Value ? Convert.ToString(rdr["PageUrl"]) : null;
                    }
                }
            }

            if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(originalFileName))
            {
                context.Response.StatusCode = 404;
                context.Response.Write("Document not found.");
                return;
            }

            // Permission check: If category is RESTRICTED, user must have access to that category
            if (visibilityType == "RESTRICTED")
            {
                bool isAdmin = AccessControlService.IsAdministratorForCurrentUser();
                bool hasCatAccess = !string.IsNullOrEmpty(categoryPageUrl) && AccessControlService.HasAccess(categoryPageUrl);

                if (!isAdmin && !hasCatAccess)
                {
                    context.Response.StatusCode = 403;
                    context.Response.Write("Access denied: You do not have permission to view or download this restricted document.");
                    return;
                }
            }

            // Security: Path traversal protection
            string appRoot = Path.GetFullPath(context.Server.MapPath("~/"));
            string physicalFile = Path.GetFullPath(context.Server.MapPath(filePath));

            if (!physicalFile.StartsWith(appRoot, StringComparison.OrdinalIgnoreCase) || !File.Exists(physicalFile))
            {
                context.Response.StatusCode = 404;
                context.Response.Write("Physical document file not found.");
                return;
            }

            // Audit log
            string actionType = mode == "view" ? "VIEW" : "DOWNLOAD";
            string clientIp = context.Request.UserHostAddress;
            LogAudit(docId, actionType, actor, "Mode: " + mode + ", IP: " + clientIp);

            // Response headers
            context.Response.Clear();
            context.Response.ContentType = GetMimeType(extension);

            string disposition = mode == "view" ? "inline" : "attachment";
            string safeFileName = originalFileName.Replace("\"", "").Replace(";", "");
            context.Response.AddHeader("Content-Disposition", disposition + "; filename=\"" + safeFileName + "\"");

            context.Response.TransmitFile(physicalFile);
            context.Response.Flush();
        }

        private void LogAudit(long docId, string action, string actor, string remarks)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand(@"INSERT INTO dbo.IA_DocumentAuditLog (DocumentID, ActionType, ActionBy, ActionDate, Remarks)
                                                  VALUES (@docId, @action, @actor, SYSUTCDATETIME(), @remarks)", conn))
                {
                    cmd.Parameters.AddWithValue("@docId", docId);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@actor", actor);
                    cmd.Parameters.AddWithValue("@remarks", remarks);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private static string GetMimeType(string ext)
        {
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".ppt": return "application/vnd.ms-powerpoint";
                case ".pptx": return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".txt": return "text/plain";
                default: return "application/octet-stream";
            }
        }

        public bool IsReusable { get { return false; } }
    }
}

