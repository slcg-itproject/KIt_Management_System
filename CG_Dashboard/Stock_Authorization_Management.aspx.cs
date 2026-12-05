using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Stock_Authorization_Management : Page
    {
        protected Label lblMessage;
        protected Label lblOfficersAuthCount;
        protected Label lblOfficersPendingCount;
        protected Label lblSailorsAuthCount;
        protected Label lblSailorsPendingCount;
        protected Panel pnlOfficerSearch;
        protected TextBox txtSearchOfficer;
        protected Button btnSearchOfficer;
        protected Button btnClearSearch;
        protected Label lblSearchHint;
        protected DropDownList ddlCandidateOfficer;
        protected DropDownList ddlAssignBar;
        protected DropDownList ddlAssignLevel;
        protected TextBox txtAssignReason;
        protected Button btnAssignOfficer;
        protected DropDownList ddlFilterBar;
        protected GridView gvAssignedOfficers;
        protected GridView gvAuditHistory;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!StockAuthorizationService.CanManageCurrentUser())
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            if (!IsPostBack)
            {
                string barQs = Request.QueryString["bar"];
                if (string.Equals(barQs, BarDatabaseHelper.SystemSeniorSailors, StringComparison.OrdinalIgnoreCase))
                {
                    ddlAssignBar.SelectedValue = BarDatabaseHelper.SystemSeniorSailors;
                    ddlFilterBar.SelectedValue = BarDatabaseHelper.SystemSeniorSailors;
                }
                else if (string.Equals(barQs, BarDatabaseHelper.SystemOfficers, StringComparison.OrdinalIgnoreCase))
                {
                    ddlAssignBar.SelectedValue = BarDatabaseHelper.SystemOfficers;
                    ddlFilterBar.SelectedValue = BarDatabaseHelper.SystemOfficers;
                }
                LoadCandidates("");
                BindDashboard();
            }
        }

        private void LoadCandidates(string search)
        {
            ddlCandidateOfficer.Items.Clear();
            lblSearchHint.Visible = false;
            lblSearchHint.Text = string.Empty;
            string term = (search ?? "").Trim();
            try
            {
                DataTable dt = StockAuthorizationService.Candidates(term);
                ddlCandidateOfficer.Items.Add(new ListItem("-- Select Active Officer (" + dt.Rows.Count + " found) --", ""));
                foreach (DataRow r in dt.Rows)
                {
                    ddlCandidateOfficer.Items.Add(new ListItem(
                        Convert.ToString(r["DisplayName"]),
                        Convert.ToString(r["NIC_Number"])));
                }

                if (!string.IsNullOrEmpty(term))
                {
                    if (dt.Rows.Count > 0)
                    {
                        ddlCandidateOfficer.SelectedIndex = 1;
                        lblSearchHint.Text = dt.Rows.Count == 1
                            ? "1 eligible active officer found and selected."
                            : dt.Rows.Count + " eligible active officers found (first match selected — review dropdown).";
                        lblSearchHint.CssClass = "small d-block mt-2 text-success font-weight-bold";
                        lblSearchHint.Visible = true;
                    }
                    else
                    {
                        lblSearchHint.Text = Server.HtmlEncode(StockAuthorizationService.DiagnoseOfficerSearch(term));
                        lblSearchHint.CssClass = "small d-block mt-2 text-warning font-weight-bold";
                        lblSearchHint.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ddlCandidateOfficer.Items.Add(new ListItem("-- Error loading officers --", ""));
                ShowMessage("Unable to retrieve officer list: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void BindDashboard()
        {
            try
            {
                lblOfficersAuthCount.Text = StockAuthorizationService.GetAuthorizingOfficers(BarDatabaseHelper.SystemOfficers, true).Rows.Count.ToString();
                lblSailorsAuthCount.Text = StockAuthorizationService.GetAuthorizingOfficers(BarDatabaseHelper.SystemSeniorSailors, true).Rows.Count.ToString();
                lblOfficersPendingCount.Text = StockAuthorizationService.PendingCount(BarDatabaseHelper.SystemOfficers).ToString();
                lblSailorsPendingCount.Text = StockAuthorizationService.PendingCount(BarDatabaseHelper.SystemSeniorSailors).ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load bar KPI summary: " + Server.HtmlEncode(ex.Message), "warning");
            }

            try
            {
                gvAssignedOfficers.DataSource = StockAuthorizationService.GetAuthorizationAssignmentsForManagement(ddlFilterBar.SelectedValue);
                gvAssignedOfficers.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load assigned authorization officers: " + Server.HtmlEncode(ex.Message), "danger");
            }

            try
            {
                gvAuditHistory.DataSource = StockAuthorizationService.GetAuthorizationAuditHistory();
                gvAuditHistory.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load authorization audit history: " + Server.HtmlEncode(ex.Message), "warning");
            }
        }

        private void ShowMessage(string text, string type)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = "alert alert-" + type + " d-block mb-3";
            lblMessage.Visible = true;
        }

        protected void btnSearchOfficer_Click(object sender, EventArgs e)
        {
            if (!StockAuthorizationService.CanManageCurrentUser()) { Response.Redirect("~/AccessDenied.aspx"); return; }
            lblMessage.Visible = false;
            LoadCandidates(txtSearchOfficer.Text);
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            if (!StockAuthorizationService.CanManageCurrentUser()) { Response.Redirect("~/AccessDenied.aspx"); return; }
            txtSearchOfficer.Text = string.Empty;
            lblMessage.Visible = false;
            LoadCandidates("");
        }

        protected void btnAssignOfficer_Click(object sender, EventArgs e)
        {
            if (!StockAuthorizationService.CanManageCurrentUser()) { Response.Redirect("~/AccessDenied.aspx"); return; }
            string officerNic = ddlCandidateOfficer.SelectedValue;
            if (string.IsNullOrWhiteSpace(officerNic))
            {
                ShowMessage("Please select an active officer to assign.", "warning");
                return;
            }
            string barSel = ddlAssignBar.SelectedValue;
            bool allowActions = string.Equals(ddlAssignLevel.SelectedValue, "Authorizer", StringComparison.OrdinalIgnoreCase);
            string actorNic = Session["NIC_Number"] as string;
            string actorLogin = Session["Login_ID"] as string;
            string reason = txtAssignReason.Text.Trim();

            try
            {
                if (barSel == "Both" || barSel == BarDatabaseHelper.SystemOfficers)
                    StockAuthorizationService.SetBarAuthorizationPermission(officerNic, BarDatabaseHelper.SystemOfficers, true, allowActions, actorNic, actorLogin, reason);
                if (barSel == "Both" || barSel == BarDatabaseHelper.SystemSeniorSailors)
                    StockAuthorizationService.SetBarAuthorizationPermission(officerNic, BarDatabaseHelper.SystemSeniorSailors, true, allowActions, actorNic, actorLogin, reason);

                txtAssignReason.Text = string.Empty;
                BindDashboard();
                ShowMessage("Authorization officer assignment saved successfully.", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to assign officer: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void ddlFilterBar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!StockAuthorizationService.CanManageCurrentUser()) { Response.Redirect("~/AccessDenied.aspx"); return; }
            BindDashboard();
        }

        protected void gvAssignedOfficers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!StockAuthorizationService.CanManageCurrentUser()) { Response.Redirect("~/AccessDenied.aspx"); return; }
            string arg = Convert.ToString(e.CommandArgument);
            if (string.IsNullOrWhiteSpace(arg) || !arg.Contains("|")) return;
            string[] parts = arg.Split('|');
            if (parts.Length < 2) return;
            string bar = parts[0];
            string nic = parts[1].Trim();
            string actorNic = Session["NIC_Number"] as string;
            string actorLogin = Session["Login_ID"] as string;

            try
            {
                if (e.CommandName == "SetAuthorizer")
                {
                    StockAuthorizationService.SetBarAuthorizationPermission(nic, bar, true, true, actorNic, actorLogin, "Granted Approve/Reject actions");
                    ShowMessage("Officer updated to Full Authorizer (Approve & Reject).", "success");
                }
                else if (e.CommandName == "SetViewer")
                {
                    StockAuthorizationService.SetBarAuthorizationPermission(nic, bar, true, false, actorNic, actorLogin, "Updated to View Only");
                    ShowMessage("Officer updated to Reviewer Only (View Queue).", "info");
                }
                else if (e.CommandName == "Revoke")
                {
                    StockAuthorizationService.SetBarAuthorizationPermission(nic, bar, false, false, actorNic, actorLogin, "Revoked via Authorization Officers console");
                    ShowMessage("Stock authorization permission revoked.", "warning");
                }
                BindDashboard();
            }
            catch (Exception ex)
            {
                ShowMessage("Action failed: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }
    }
}
