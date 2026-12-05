using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Officers_Bar_Quick_Access : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Officers_Bar_Quick_Access.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            Session["Bar_System_Mode"] = BarDatabaseHelper.SystemOfficers;

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                pnlPOS.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bar_POS_Sales.aspx?bar=Officers");
                pnlProductStock.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bar_Item_Management.aspx?bar=Officers");
                pnlPurchases.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bar_Purchase_Management.aspx?bar=Officers");
                pnlStockAdjustment.Visible = pnlPurchases.Visible;
                bool canAccessSettlement = PermissionManager.CanAccessUrlForCurrentUser("Bar_Settlement_Recovery.aspx?bar=Officers");
                pnlCashPayment.Visible = canAccessSettlement;
                pnlIndividualConsumption.Visible = canAccessSettlement || PermissionManager.CanAccessUrlForCurrentUser("Bar_Reports.aspx?bar=Officers");
                pnlReports.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bar_Reports.aspx?bar=Officers");
                pnlQuickItemSearch.Visible = pnlPOS.Visible || pnlProductStock.Visible || pnlPurchases.Visible || pnlReports.Visible;
                pnlAdminUser.Visible = canAccessSettlement &&
                    (AccessControlService.IsAdministratorForCurrentUser() || PermissionManager.CanPerformActionsForCurrentUser("Bar_Settlement_Recovery.aspx?bar=Officers"));

                pnlNoLinks.Visible = !(pnlPOS.Visible || pnlCashPayment.Visible || pnlQuickItemSearch.Visible || pnlProductStock.Visible || pnlPurchases.Visible ||
                                       pnlStockAdjustment.Visible || pnlIndividualConsumption.Visible || pnlReports.Visible || pnlAdminUser.Visible);
            }
        }
    }
}
