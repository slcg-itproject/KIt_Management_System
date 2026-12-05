using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bar_Purchase_Approval : Page
    {
        protected HyperLink lnkBackToQueue;
        protected HyperLink lnkBackToOncharge;
        protected Label lblStatus;
        protected Label lblActionError;
        protected Literal litPurchase;
        protected Literal litDesignatedOfficersNotice;
        protected Literal litReadOnlyOfficersNotice;
        protected GridView gvPurchaseLines;
        protected Panel pnlSelfSubmitNotice;
        protected Panel pnlNoActionPermissionNotice;
        protected Panel pnlDecision;
        protected TextBox txtReason;
        protected Button btnApprove;
        protected Button btnReject;

        private string Reference { get { return Request.QueryString["ref"] ?? ""; } }
        private string Bar
        {
            get
            {
                if (Reference.StartsWith("BAR-O-", StringComparison.Ordinal)) return BarDatabaseHelper.SystemOfficers;
                if (Reference.StartsWith("BAR-S-", StringComparison.Ordinal)) return BarDatabaseHelper.SystemSeniorSailors;
                return null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrWhiteSpace(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }
            ConfigureBackLinks(nic);
            if (Bar == null)
            {
                lblStatus.CssClass = "d-block alert alert-danger mb-3 font-weight-bold";
                lblStatus.Text = "Invalid purchase reference.";
                return;
            }
            if (!IsPostBack) LoadPurchase();
        }

        private void ConfigureBackLinks(string nic)
        {
            bool isSenior = Bar == BarDatabaseHelper.SystemSeniorSailors;
            lnkBackToOncharge.NavigateUrl = isSenior
                ? "Bar_Purchase_Management.aspx?bar=SeniorSailors"
                : "Bar_Purchase_Management.aspx?bar=Officers";
            lnkBackToQueue.NavigateUrl = isSenior
                ? "Senior_Sailors_Bar_Stock_Authorization.aspx"
                : "Officer_Bar_Stock_Authorization.aspx";
            lnkBackToQueue.Visible = Bar != null && StockAuthorizationService.HasBarPagePermission(nic, Bar, false);
        }

        private void LoadPurchase()
        {
            lblActionError.Visible = false;
            lblActionError.Text = string.Empty;
            pnlSelfSubmitNotice.Visible = false;
            pnlNoActionPermissionNotice.Visible = false;
            try
            {
                string nic = Session["NIC_Number"] as string;
                DataSet ds = BarPurchaseWorkflow.GetForOfficer(Bar, Reference, nic);
                if (ds.Tables["Purchase"].Rows.Count == 0)
                {
                    lblStatus.CssClass = "d-block alert alert-danger mb-3 font-weight-bold";
                    lblStatus.Text = "Purchase not found or access denied.";
                    pnlDecision.Visible = false;
                    return;
                }
                DataRow p = ds.Tables["Purchase"].Rows[0];
                string status = Convert.ToString(p["ApprovalStatus"]);
                string statusText = status == "Pending" ? "Pending Authorization" : status == "Approved" ? "Authorized" : "Rejected";
                lblStatus.CssClass = status == "Approved"
                    ? "d-block alert alert-success mb-3 font-weight-bold"
                    : status == "Rejected"
                        ? "d-block alert alert-danger mb-3 font-weight-bold"
                        : "d-block alert alert-warning mb-3 font-weight-bold";
                lblStatus.Text = "Stock authorization: " + Server.HtmlEncode(statusText);

                string paymentMethod = p.Table.Columns.Contains("PaymentMethod") ? Convert.ToString(p["PaymentMethod"]) : "";
                string remarks = p.Table.Columns.Contains("Remarks") ? Convert.ToString(p["Remarks"]) : "";
                string remarksHtml = string.IsNullOrWhiteSpace(remarks)
                    ? ""
                    : string.Format("<dt class='col-sm-3'>Remarks</dt><dd class='col-sm-9'>{0}</dd>", Server.HtmlEncode(remarks));

                litPurchase.Text = string.Format(
                    "<dl class='row mb-0 bar-approval-dl'><dt class='col-sm-3'>Reference</dt><dd class='col-sm-9 font-weight-bold'>{0}</dd>" +
                    "<dt class='col-sm-3'>Bar</dt><dd class='col-sm-9'>{1}</dd>" +
                    "<dt class='col-sm-3'>Supplier</dt><dd class='col-sm-9'>{2}</dd>" +
                    "<dt class='col-sm-3'>Invoice</dt><dd class='col-sm-9'>{3}</dd>" +
                    "<dt class='col-sm-3'>Invoice date</dt><dd class='col-sm-9'>{4:yyyy-MM-dd}</dd>" +
                    "<dt class='col-sm-3'>Payment method</dt><dd class='col-sm-9'>{5}</dd>" +
                    "<dt class='col-sm-3'>Total (Rs.)</dt><dd class='col-sm-9 font-weight-bold'>{6:N2}</dd>" +
                    "<dt class='col-sm-3'>Submitted by</dt><dd class='col-sm-9'>{7}</dd>" +
                    "<dt class='col-sm-3'>Submitted at</dt><dd class='col-sm-9'>{8:yyyy-MM-dd HH:mm}</dd>{9}</dl>",
                    Server.HtmlEncode(Convert.ToString(p["PurchaseReference"])),
                    Server.HtmlEncode(Convert.ToString(p["BarType"])),
                    Server.HtmlEncode(Convert.ToString(p["SupplierName"])),
                    Server.HtmlEncode(Convert.ToString(p["InvoiceNumber"])),
                    p["PurchaseDate"],
                    Server.HtmlEncode(string.IsNullOrWhiteSpace(paymentMethod) ? "-" : paymentMethod),
                    p["TotalAmount"],
                    Server.HtmlEncode(Convert.ToString(p["ReceivedByNIC"])),
                    p["SubmittedDate"],
                    remarksHtml);

                if (status != "Pending")
                {
                    string officerName = Convert.ToString(p["DecisionOfficerName"]).Trim();
                    string officialNo = Convert.ToString(p["DecisionOfficerOfficialNo"]).Trim();
                    string decisionNic = Convert.ToString(p["DecisionByNIC"]).Trim();
                    string actor = string.IsNullOrEmpty(officerName) ? decisionNic : officerName;
                    if (!string.IsNullOrEmpty(officialNo)) actor += " (" + officialNo + ")";
                    if (!string.IsNullOrEmpty(officerName) && !string.IsNullOrEmpty(decisionNic)) actor += " / " + decisionNic;
                    string decisionDateStr = p["DecisionDate"] == DBNull.Value
                        ? ""
                        : string.Format("{0:yyyy-MM-dd HH:mm}", p["DecisionDate"]);
                    string alertCls = status == "Approved" ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
                    litPurchase.Text += "<div class='" + alertCls + "'><strong>" + Server.HtmlEncode(statusText) + "</strong> by " +
                        Server.HtmlEncode(actor) +
                        (string.IsNullOrEmpty(decisionDateStr) ? "" : " at " + Server.HtmlEncode(decisionDateStr)) +
                        (p["DecisionReason"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(p["DecisionReason"]))
                            ? ""
                            : "<br/>Reason: " + Server.HtmlEncode(Convert.ToString(p["DecisionReason"]))) +
                        "</div>";
                }

                gvPurchaseLines.DataSource = ds.Tables["Items"];
                gvPurchaseLines.DataBind();

                string submitterNic = Convert.ToString(p["ReceivedByNIC"]);
                bool isSelfSubmission = string.Equals((nic ?? "").Trim(), (submitterNic ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
                bool canAuthorize = StockAuthorizationService.HasBarPagePermission(nic, Bar, true);
                pnlSelfSubmitNotice.Visible = status == "Pending" && isSelfSubmission;
                if (pnlSelfSubmitNotice.Visible)
                {
                    litDesignatedOfficersNotice.Text = BuildAuthorizersSummaryHtml(submitterNic);
                }
                pnlNoActionPermissionNotice.Visible = status == "Pending" && !isSelfSubmission && !canAuthorize;
                if (pnlNoActionPermissionNotice.Visible)
                {
                    litReadOnlyOfficersNotice.Text = BuildAuthorizersSummaryHtml(submitterNic);
                }
                pnlDecision.Visible = status == "Pending" && canAuthorize && !isSelfSubmission;
            }
            catch (Exception ex)
            {
                lblStatus.CssClass = "d-block alert alert-danger mb-3 font-weight-bold";
                lblStatus.Text = "Unable to load purchase: " + Server.HtmlEncode(ex.Message);
                pnlDecision.Visible = false;
            }
        }

        private string BuildAuthorizersSummaryHtml(string excludeNic)
        {
            try
            {
                DataTable officers = StockAuthorizationService.GetAuthorizingOfficers(Bar, true);
                var eligible = new System.Text.StringBuilder();
                int count = 0;
                foreach (DataRow r in officers.Rows)
                {
                    string officerNic = Convert.ToString(r["NIC_Number"]);
                    if (string.Equals(officerNic, excludeNic, StringComparison.OrdinalIgnoreCase)) continue;
                    if (count > 0) eligible.Append(" ");
                    eligible.Append("<span class='badge badge-light border border-primary text-primary px-2 py-1 mr-1 mb-1'>")
                            .Append("<i class='fas fa-user-check mr-1'></i>")
                            .Append(Server.HtmlEncode(Convert.ToString(r["DisplayName"])))
                            .Append("</span>");
                    count++;
                }

                if (count > 0)
                {
                    return "<strong>Designated Authorizing Officer(s):</strong> " + eligible.ToString() +
                           "<div class='small text-muted mt-1'>Any of the officers above can open <strong>Stock Authorization</strong> from the menu to approve or reject this entry.</div>";
                }

                string manageLink = StockAuthorizationService.CanManageCurrentUser()
                    ? " <a href='Stock_Authorization_Management.aspx?bar=" + Server.UrlEncode(Bar) + "' class='alert-link ml-1'>Assign Authorizing Officers</a>"
                    : "";
                return "<span class='text-danger font-weight-bold'>No other active Authorizing Officers are assigned for this bar.</span>" +
                       " Ask an Administrator to assign an Authorizing Officer (or a Super Administrator may review it)." + manageLink;
            }
            catch
            {
                return "";
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e) { Decide(true); }
        protected void btnReject_Click(object sender, EventArgs e) { Decide(false); }

        private void Decide(bool approve)
        {
            lblActionError.Visible = false;
            lblActionError.Text = string.Empty;
            try
            {
                BarPurchaseWorkflow.Decide(Bar, Reference, Session["NIC_Number"] as string,
                    approve, txtReason.Text.Trim());
                txtReason.Text = string.Empty;
                LoadPurchase();
            }
            catch (Exception ex)
            {
                lblActionError.Text = "Decision failed: " + Server.HtmlEncode(ex.Message);
                lblActionError.Visible = true;
            }
        }
    }
}
