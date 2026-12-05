using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Stock_Authorization_Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (StockAuthorizationService.HasBarPagePermission(nic, BarDatabaseHelper.SystemOfficers, false))
                Response.Redirect("~/Officer_Bar_Stock_Authorization.aspx");
            else if (StockAuthorizationService.HasBarPagePermission(nic, BarDatabaseHelper.SystemSeniorSailors, false))
                Response.Redirect("~/Senior_Sailors_Bar_Stock_Authorization.aspx");
            else
                Response.Redirect("~/AccessDenied.aspx");
        }
    }
}
