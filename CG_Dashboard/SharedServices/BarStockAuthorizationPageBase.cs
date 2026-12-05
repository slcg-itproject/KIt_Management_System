using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public abstract class BarStockAuthorizationPageBase : Page
    {
        protected Label lblTitle, lblMessage, lblPendingCount, lblApprovedCount, lblRejectedCount, lblRoleNotice;
        protected Literal litAuthorizingOfficers;
        protected HyperLink lnkManageOfficers;
        protected DropDownList ddlStatus;
        protected TextBox txtSearch, txtFrom, txtTo;
        protected Button btnFilter;
        protected GridView gvTransactions;
        protected abstract string BarSystem { get; }

        protected string CurrentUserNic
        {
            get { return Convert.ToString(Session["NIC_Number"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (!StockAuthorizationService.HasBarPagePermission(nic, BarSystem, false))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            if (lnkManageOfficers != null)
            {
                lnkManageOfficers.Visible = StockAuthorizationService.CanManageCurrentUser();
                lnkManageOfficers.NavigateUrl = "Stock_Authorization_Management.aspx?bar=" + Server.UrlEncode(BarSystem);
            }
            if (!IsPostBack)
            {
                lblTitle.Text = BarSystem == BarDatabaseHelper.SystemOfficers
                    ? "Officers' Bar Stock Authorization" : "Senior Sailors' Bar Stock Authorization";
                BindOfficerSummary(nic);
                BindTransactions();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (!StockAuthorizationService.HasBarPagePermission(nic, BarSystem, false))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            BindOfficerSummary(nic);
            BindTransactions();
        }

        private void BindOfficerSummary(string nic)
        {
            try
            {
                bool canAct = StockAuthorizationService.HasBarPagePermission(nic, BarSystem, true);
                if (lblRoleNotice != null)
                {
                    lblRoleNotice.Text = canAct
                        ? "Authorized Officer Mode: You can review and Approve/Reject invoices submitted by other personnel."
                        : "Reviewer Mode (View Only): Contact an Administrator if you require Approve/Reject authorization rights.";
                    lblRoleNotice.CssClass = canAct
                        ? "badge badge-success px-2 py-1"
                        : "badge badge-secondary px-2 py-1";
                }
                if (litAuthorizingOfficers != null)
                {
                    DataTable officers = StockAuthorizationService.GetAuthorizingOfficers(BarSystem, true);
                    if (officers.Rows.Count == 0)
                    {
                        litAuthorizingOfficers.Text = "<span class='text-danger font-weight-bold'>No active Authorizing Officers explicitly assigned yet</span> <small class='text-muted'>(Super Administrator fallback only)</small>";
                    }
                    else
                    {
                        var badges = new System.Text.StringBuilder();
                        foreach (DataRow r in officers.Rows)
                        {
                            badges.Append("<span class='badge badge-light border border-primary text-primary mr-1 mb-1 px-2 py-1'>")
                                  .Append("<i class='fas fa-user-check mr-1'></i>")
                                  .Append(Server.HtmlEncode(Convert.ToString(r["DisplayName"])))
                                  .Append("</span>");
                        }
                        litAuthorizingOfficers.Text = badges.ToString();
                    }
                }
            }
            catch { }
        }

        private void BindTransactions()
        {
            try
            {
                DateTime parsed;
                DateTime? from = String.IsNullOrWhiteSpace(txtFrom.Text) ? (DateTime?)null :
                    (DateTime.TryParse(txtFrom.Text, out parsed) ? parsed.Date : (DateTime?)null);
                DateTime? to = String.IsNullOrWhiteSpace(txtTo.Text) ? (DateTime?)null :
                    (DateTime.TryParse(txtTo.Text, out parsed) ? parsed.Date : (DateTime?)null);
                if ((!String.IsNullOrWhiteSpace(txtFrom.Text) && !from.HasValue) ||
                    (!String.IsNullOrWhiteSpace(txtTo.Text) && !to.HasValue) ||
                    (from.HasValue && to.HasValue && from > to))
                    throw new InvalidOperationException("Enter a valid date range.");
                DataTable rows = StockAuthorizationService.Dashboard(BarSystem, ddlStatus.SelectedValue,
                    txtSearch.Text, from, to);
                gvTransactions.DataSource = rows;
                gvTransactions.DataBind();

                int pending, approved, rejected;
                StockAuthorizationService.GetStatusCounts(BarSystem, out pending, out approved, out rejected);
                lblPendingCount.Text = pending.ToString();
                if (lblApprovedCount != null) lblApprovedCount.Text = approved.ToString();
                if (lblRejectedCount != null) lblRejectedCount.Text = rejected.ToString();

                lblMessage.CssClass = "d-block mb-3 text-muted";
                lblMessage.Text = rows.Rows.Count == 0 ? "No matching stock on-charge records." : "";
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "alert alert-danger d-block mb-3";
                lblMessage.Text = Server.HtmlEncode(ex.Message);
            }
        }
    }
}
