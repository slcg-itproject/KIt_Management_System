using System;

namespace CG_Dashboard
{
    public partial class Uniform_Return : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/Uniform_Handover.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
