using System;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Bill_Management_Quick_Access : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Management_Quick_Access.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                pnlBillOfficers.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Officer_Setup.aspx");
                pnlRegisterBill.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Register.aspx");
                pnlManageLocation.Visible = pnlRegisterBill.Visible;
                pnlBillPayment.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Payment.aspx");
                pnlGrantBillApproval.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Approval.aspx");
                pnlAnalysisDashboard.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Analysis_Dashboard.aspx");
                pnlBillReports.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Reports.aspx");
                pnlSearchBill.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Search.aspx");
                pnlNoLinks.Visible = !(pnlBillOfficers.Visible || pnlRegisterBill.Visible || pnlManageLocation.Visible || pnlBillPayment.Visible || pnlGrantBillApproval.Visible || pnlAnalysisDashboard.Visible || pnlBillReports.Visible || pnlSearchBill.Visible);
            }
        }
    }
}
