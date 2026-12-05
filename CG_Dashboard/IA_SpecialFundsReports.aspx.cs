using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class IA_SpecialFundsReports : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Convert.ToString(Session["NIC_Number"])))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AccessControlService.HasAccess(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }
    }
}