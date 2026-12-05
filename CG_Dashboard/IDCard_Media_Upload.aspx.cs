using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class IDCard_Media_Upload : Page
    {
        protected Label lblMessage, lblReference, lblPerson, lblUploadStatus, lblSelected;
        protected TextBox txtPersonSearch;
        protected Button btnPersonSearch, btnUpload;
        protected GridView gvPeople, gvRequests;
        protected Panel pnlUpload, pnlAction;
        protected Image imgCurrent;
        protected HiddenField hfSelectedNIC;
        protected FileUpload fuPhoto;
        protected bool CanAct { get { return IDCardWorkflow.CanUse(Session["NIC_Number"] as string, IDCardWorkflow.MediaPage, true); } }
        private string Reference { get { return Request.QueryString["ref"] ?? ""; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IDCardWorkflow.CanUse(Session["NIC_Number"] as string, IDCardWorkflow.MediaPage, false))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack)
            {
                BindRequests();
                if (Reference.Length > 0) LoadSelected();
            }
        }

        private void BindRequests()
        {
            try
            {
                DataTable table = IDCardWorkflow.Requests("", null, null, "All");
                var view = new DataView(table);
                view.RowFilter = "DirectorStatus='Approved' AND PrintingStatus<>'Issued'";
                gvRequests.DataSource = view;
                gvRequests.DataBind();
            }
            catch (Exception ex) { Message(ex.Message, "danger"); }
        }

        private void LoadSelected()
        {
            try
            {
                DataRow row = IDCardWorkflow.GetRequest(Reference);
                if (Convert.ToString(row["DirectorApproval"]) != "Approved" ||
                    Convert.ToString(row["CurrentStage"]) != "Approved")
                    throw new InvalidOperationException("This request has not completed Director approval.");
                lblReference.Text = Server.HtmlEncode(Reference);
                lblPerson.Text = Server.HtmlEncode(Convert.ToString(row["Surname"]) + " " +
                    Convert.ToString(row["OtherNames"]) + " · " + Convert.ToString(row["OfficialNumber"]) +
                    " · " + Convert.ToString(row["NationalIdentityCardNo"]));
                bool uploaded = row["UploadedAt"] != DBNull.Value && row["HRMS_PHOTO"] != DBNull.Value;
                lblUploadStatus.Text = uploaded ? "Upload completed" : "Awaiting photograph";
                pnlUpload.Visible = true;
                pnlAction.Visible = CanAct && row["IssuedAt"] == DBNull.Value;
                if (uploaded)
                {
                    imgCurrent.ImageUrl = "data:image/jpeg;base64," + Convert.ToBase64String((byte[])row["HRMS_PHOTO"]);
                    imgCurrent.Visible = true;
                }
                txtPersonSearch.Text = Convert.ToString(row["NationalIdentityCardNo"]);
                BindPeople();
            }
            catch (Exception ex) { Message(ex.Message, "danger"); pnlUpload.Visible = false; }
        }

        private void BindPeople()
        {
            try { gvPeople.DataSource = IDCardWorkflow.SearchPersonnel(txtPersonSearch.Text); gvPeople.DataBind(); }
            catch (Exception ex) { Message(ex.Message, "danger"); }
        }
        protected void btnPersonSearch_Click(object sender, EventArgs e) { BindPeople(); }
        protected void gvPeople_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SelectPerson") return;
            if (!CanAct) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                DataRow request = IDCardWorkflow.GetRequest(Reference);
                string nic = Convert.ToString(e.CommandArgument).Trim();
                if (!string.Equals(nic, Convert.ToString(request["NationalIdentityCardNo"]).Trim(),
                    StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Selected personnel NIC does not match this request.");
                hfSelectedNIC.Value = nic;
                lblSelected.Text = Server.HtmlEncode(nic);
            }
            catch (Exception ex) { Message(ex.Message, "danger"); }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (!CanAct) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                if (!fuPhoto.HasFile) throw new InvalidOperationException("Select a photograph first.");
                if (fuPhoto.PostedFile.ContentLength > 5 * 1024 * 1024)
                    throw new InvalidOperationException("Photograph must be no larger than 5 MB.");
                string extension = System.IO.Path.GetExtension(fuPhoto.FileName).ToLowerInvariant();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                    throw new InvalidOperationException("Only JPG and PNG photographs are supported.");
                byte[] file = new byte[fuPhoto.PostedFile.ContentLength];
                int offset = 0;
                while (offset < file.Length)
                {
                    int count = fuPhoto.PostedFile.InputStream.Read(file, offset, file.Length - offset);
                    if (count <= 0) throw new InvalidOperationException("Photograph upload was incomplete.");
                    offset += count;
                }
                IDCardWorkflow.Upload(Reference, hfSelectedNIC.Value, file, Session["NIC_Number"] as string);
                Message("Official HRMS photograph uploaded and recorded for request " + Reference + ".", "success");
                LoadSelected();
                BindRequests();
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
