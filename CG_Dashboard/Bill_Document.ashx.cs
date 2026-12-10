using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace CG_Dashboard
{
    public sealed class BillDocument : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session == null || string.IsNullOrWhiteSpace(Convert.ToString(context.Session["NIC_Number"])) ||
                !(AccessControlService.HasAccess("Bill_Payment.aspx") || AccessControlService.HasAccess("Bill_Approval.aspx")))
            {
                context.Response.StatusCode = 403;
                return;
            }
            int batchId;
            if (!int.TryParse(context.Request.QueryString["id"], out batchId))
            {
                context.Response.StatusCode = 400;
                return;
            }
            string relativePath;
            using (var connection = BillDatabase.CreateConnection())
            using (var command = new SqlCommand("SELECT BillImagePath FROM dbo.Bill_Payment_Headers WHERE PaymentBatchID=@id", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = batchId;
                connection.Open();
                relativePath = Convert.ToString(command.ExecuteScalar());
            }
            if (string.IsNullOrWhiteSpace(relativePath)) { context.Response.StatusCode = 404; return; }
            var root = Path.GetFullPath(context.Server.MapPath("~/Uploads/BillImages/"));
            var file = Path.GetFullPath(context.Server.MapPath(relativePath));
            if (!file.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || !File.Exists(file))
            { context.Response.StatusCode = 404; return; }
            var extension = Path.GetExtension(file).ToLowerInvariant();
            if (extension != ".pdf" && extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".bmp" && extension != ".gif" && extension != ".webp")
            { context.Response.StatusCode = 404; return; }
            context.Response.ContentType = MimeMapping.GetMimeMapping(file);
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.AddHeader("X-Content-Type-Options", "nosniff");
            context.Response.TransmitFile(file);
        }
    }
}
