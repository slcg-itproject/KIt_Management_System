using System;

namespace CG_Dashboard
{
    public partial class Home : System.Web.UI.Page
    {
        protected string WelcomeName
        {
            get
            {
                string name = Convert.ToString(Session["Name_with_Initials"]).Trim();
                return name.Length == 0 ? "Welcome to the Bill Management System" :
                    "Welcome, " + Server.HtmlEncode(name);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session?["NIC_Number"] as string;
            bool isAuthenticated = !string.IsNullOrWhiteSpace(nic);
            if (!isAuthenticated)
            {
                return;
            }

            bool hasSpeedAccess = PermissionManager.CanAccessUrlForCurrentUser("Officers_Bar_Quick_Access.aspx");
            bool hasBillSpeedAccess = PermissionManager.CanAccessUrlForCurrentUser("Bill_Management_Quick_Access.aspx");
            bool hasKitSpeedAccess = PermissionManager.CanAccessUrlForCurrentUser("Kit_Management_Quick_Access.aspx");
            pnlHomeSpeedAccess.Visible = hasSpeedAccess;
            pnlHomeBillSpeedAccess.Visible = hasBillSpeedAccess;
            pnlHomeKitSpeedAccess.Visible = hasKitSpeedAccess;
            pnlHomeNoAccess.Visible = !hasSpeedAccess && !hasBillSpeedAccess && !hasKitSpeedAccess;
        }
    }
}
