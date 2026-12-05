using System;
using System.Web.UI;

namespace CG_Dashboard
{
    // Optional base for new pages. Global.asax applies the same policy to existing pages.
    public abstract class BaseSecurePage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            AccessControlService.EnforceAccess(Request.RawUrl);
            base.OnInit(e);
        }

        protected override void OnPreRender(EventArgs e)
        {
            AccessControlService.EnforceActions(this);
            base.OnPreRender(e);
        }
    }
}
