using System;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace CG_Dashboard
{
    public class Global : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            try
            {
                Response.ContentEncoding = System.Text.Encoding.UTF8;
                Response.Charset = "utf-8";
                Response.HeaderEncoding = System.Text.Encoding.UTF8;
                Request.ContentEncoding = System.Text.Encoding.UTF8;
            }
            catch { }
            // Preserve old bookmarks for the formerly misspelled physical page.
            if (string.Equals(System.IO.Path.GetFileName(Request.Path),
                "Whale_Watching_Kalpitiya .aspx", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Whale_Watching_Kalpitiya.aspx", false);
                CompleteRequest();
            }
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            var ctx = HttpContext.Current;
            if (ctx == null) return;
            if (ctx.Request.AppRelativeCurrentExecutionFilePath == "~/" ||
                string.Equals(ctx.Request.AppRelativeCurrentExecutionFilePath, "~", StringComparison.Ordinal))
            {
                ctx.Response.Redirect("~/UserLogin.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            var page = AccessControlService.NormalizeUrl(ctx.Request.RawUrl);
            if (page == null) return;

            var anonymous = page.Equals("/UserLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                page.Equals("/UserSignup.aspx", StringComparison.OrdinalIgnoreCase) ||
                page.Equals("/AccessDenied.aspx", StringComparison.OrdinalIgnoreCase) ||
                page.Equals("/PersonnelDetails.aspx", StringComparison.OrdinalIgnoreCase);
            if (!anonymous)
            {
                ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                ctx.Response.Cache.SetNoStore();
                ctx.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            }
            var nic = Convert.ToString(ctx.Session == null ? null : ctx.Session["NIC_Number"]);
            if (!anonymous && string.IsNullOrWhiteSpace(nic))
            {
                ctx.Response.Redirect("~/UserLogin.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!AccessControlService.HasAccess(ctx.Request.RawUrl))
            {
                PermissionManager.AuditAccessDenied(nic, ctx.Request.RawUrl, "Page access");
                ctx.Response.Redirect("~/AccessDenied.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            if (AccessControlService.IsQuickActivationUrl(ctx.Request.RawUrl) &&
                !AccessControlService.IsQuickActivationPostback(ctx.Request))
            {
                PermissionManager.AuditAccessDenied(nic, ctx.Request.RawUrl, "Quick activation only");
                ctx.Response.Redirect("~/AccessDenied.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
                return;
            }
            if (string.Equals(ctx.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) &&
                !AccessControlService.HasActions(ctx.Request.RawUrl) &&
                !AccessControlService.IsReadOnlyPostback(ctx.Request))
            {
                PermissionManager.AuditAccessDenied(nic, ctx.Request.RawUrl, "Action postback");
                ctx.Response.Redirect("~/AccessDenied.aspx", false);
                ctx.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            var page = Context.CurrentHandler as System.Web.UI.Page;
            if (page != null)
                page.PreRenderComplete += (source, args) => AccessControlService.EnforceActions(page);
        }
    }
}
