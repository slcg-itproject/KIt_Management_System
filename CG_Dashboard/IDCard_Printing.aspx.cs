using System;
using System.Data;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace CG_Dashboard
{
    public partial class IDCard_Printing : Page
    {
        protected Label lblMessage, lblReadyCount, lblPendingCount, lblIssuedCount, lblReference, lblPerson;
        protected TextBox txtSearch, txtFrom, txtTo;
        protected Button btnFilter, btnConfirmIssue;
        protected GridView gvReady, gvPending, gvIssued;
        protected Panel pnlPreview, pnlConfirm;
        protected CheckBox chkPrinted;
        protected HyperLink lnkFront, lnkBack;
        protected HtmlIframe frameFront, frameBack;
        private string Reference { get { return Request.QueryString["ref"] ?? ""; } }
        private string Actor { get { return Session["NIC_Number"] as string; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IDCardWorkflow.CanUse(Actor, IDCardWorkflow.PrintingPage, false))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            string side = Request.QueryString["pdf"];
            if (!string.IsNullOrEmpty(side))
            {
                RenderPdf(side);
                return;
            }
            if (!IsPostBack)
            {
                BindLists();
                if (Reference.Length > 0) LoadPreview();
            }
        }

        private void RenderPdf(string side)
        {
            if (side != "front" && side != "back") throw new InvalidOperationException("Invalid card side.");
            if (Reference.Length == 0) throw new InvalidOperationException("Request reference is required.");
            DataRow card = IDCardWorkflow.Printable(Reference, Actor);
            string file = side == "front" ? "IDPRINT.rdlc" : "ReportBack.rdlc";
            byte[] bytes = IDCardWorkflow.RenderPdf(card, Server.MapPath("~/Reports/" + file));
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "inline; filename=IDCard_" + side + ".pdf");
            Response.BinaryWrite(bytes);
            Response.End();
        }

        private void BindLists()
        {
            try
            {
                DateTime parsed;
                DateTime? from = string.IsNullOrWhiteSpace(txtFrom.Text) ? (DateTime?)null :
                    (DateTime.TryParse(txtFrom.Text, out parsed) ? parsed.Date : (DateTime?)null);
                DateTime? to = string.IsNullOrWhiteSpace(txtTo.Text) ? (DateTime?)null :
                    (DateTime.TryParse(txtTo.Text, out parsed) ? parsed.Date : (DateTime?)null);
                if ((!string.IsNullOrWhiteSpace(txtFrom.Text) && !from.HasValue) ||
                    (!string.IsNullOrWhiteSpace(txtTo.Text) && !to.HasValue) ||
                    (from.HasValue && to.HasValue && from > to))
                    throw new InvalidOperationException("Enter a valid date range.");
                DataTable all = IDCardWorkflow.Requests(txtSearch.Text, from, to, "All");
                var pending = new DataView(all) { RowFilter = "PrintingStatus NOT IN ('Issued','Ready to Print')" };
                var ready = new DataView(all) { RowFilter = "PrintingStatus='Ready to Print'" };
                var issued = new DataView(all) { RowFilter = "PrintingStatus='Issued'" };
                gvReady.Columns[0].Visible = IDCardWorkflow.CanUse(Actor, IDCardWorkflow.PrintingPage, true);
                gvPending.DataSource = pending; gvPending.DataBind();
                gvReady.DataSource = ready; gvReady.DataBind();
                gvIssued.DataSource = issued; gvIssued.DataBind();
                lblPendingCount.Text = pending.Count.ToString();
                lblReadyCount.Text = ready.Count.ToString();
                lblIssuedCount.Text = issued.Count.ToString();
            }
            catch (Exception ex) { Message(ex.Message, "danger"); }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (!IDCardWorkflow.CanUse(Actor, IDCardWorkflow.PrintingPage, false))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            BindLists();
        }
        private void LoadPreview()
        {
            try
            {
                DataRow card = IDCardWorkflow.Printable(Reference, Actor);
                if (card["IssuedAt"] != DBNull.Value)
                    throw new InvalidOperationException("This ID card has already been issued.");
                lblReference.Text = Server.HtmlEncode(Reference);
                lblPerson.Text = Server.HtmlEncode(Convert.ToString(card["Surname"]) + " " +
                    Convert.ToString(card["OtherNames"]) + " · " + Convert.ToString(card["OfficialNumber"]));
                string url = "IDCard_Printing.aspx?ref=" + Server.UrlEncode(Reference) + "&pdf=";
                lnkFront.NavigateUrl = url + "front";
                lnkBack.NavigateUrl = url + "back";
                frameFront.Attributes["src"] = url + "front";
                frameBack.Attributes["src"] = url + "back";
                pnlPreview.Visible = true;
                pnlConfirm.Visible = IDCardWorkflow.CanUse(Actor, IDCardWorkflow.PrintingPage, true);
            }
            catch (Exception ex) { Message(ex.Message, "warning"); pnlPreview.Visible = false; }
        }
        protected void btnConfirmIssue_Click(object sender, EventArgs e)
        {
            if (!IDCardWorkflow.CanUse(Actor, IDCardWorkflow.PrintingPage, true))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                if (!chkPrinted.Checked)
                    throw new InvalidOperationException("Confirm that both sides were printed and the card was handed over.");
                IDCardWorkflow.ConfirmIssue(Reference, Actor);
                pnlPreview.Visible = false;
                BindLists();
                Message("ID card issuance recorded for " + Reference + ".", "success");
            }
            catch (Exception ex) { Message(ex.Message, "danger"); }
        }
        private void Message(string message, string type)
        {
            lblMessage.CssClass = "alert alert-" + type + " d-block mb-3";
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
