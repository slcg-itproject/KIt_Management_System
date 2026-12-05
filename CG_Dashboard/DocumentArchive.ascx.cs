using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class DocumentArchive : UserControl
    {
        public string Kind { get; set; }
        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }
        private string Table { get { return Kind == "CG" ? "dbo.CG" : Kind == "DG" ? "dbo.DG_Memo" : "dbo.AdminMeeting"; } }
        private string DateColumn { get { return Kind == "CG" ? "SignalDate" : Kind == "DG" ? "MemoDate" : "AdminDate"; } }
        private string DescriptionColumn { get { return Kind == "CG" ? "DTG" : Kind == "DG" ? "Memo_Description" : "Admin_Minute_Description"; } }
        private string Heading { get { return Kind == "CG" ? "CG Generals" : Kind == "DG" ? "DG Memorandums" : "Admin Meeting Minutes"; } }
        private bool IsMeeting { get { return Kind == "Meeting"; } }
        private bool CanEdit { get { return AccessControlService.HasActions(Page.Request.RawUrl); } }
        private int PageNumber { get { return (int?)ViewState["ArchivePage"] ?? 0; } set { ViewState["ArchivePage"] = value; } }
        private const int PageSize = 20;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Kind != "CG" && Kind != "DG" && Kind != "Meeting") throw new InvalidOperationException("Invalid document archive.");
            if (!string.IsNullOrEmpty(Request.QueryString["document"])) { ServeFile(); return; }
            litHeading.Text = Heading;
            litEntryHeading.Text = string.IsNullOrEmpty(hfEditId.Value) ? "Add PDF record" : "Edit PDF record";
            litFileRequirement.Text = string.IsNullOrEmpty(hfEditId.Value) ? "*" : "(optional replacement)";
            pnlParticipants.Visible = IsMeeting;
            pnlEntry.Visible = CanEdit;
            if (!IsPostBack) BindGrid();
        }

        private static bool Date(string value, out DateTime date)
        { return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date); }
        private static string Like(string value) { return "%" + (value ?? "").Trim() + "%"; }

        private bool Filters(out string where, out Action<SqlCommand> parameters)
        {
            var sql = new StringBuilder(" WHERE IsActive=1");
            var values = new System.Collections.Generic.Dictionary<string, object>();
            if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
            {
                sql.Append(" AND (SubjectTitle LIKE @keyword OR ReferenceNo LIKE @keyword OR PersonName LIKE @keyword OR ").Append(DescriptionColumn)
                    .Append(" LIKE @keyword OR OriginalFileName LIKE @keyword");
                if (IsMeeting) sql.Append(" OR Participants LIKE @keyword");
                sql.Append(")"); values["@keyword"] = Like(txtKeyword.Text);
            }
            if (!string.IsNullOrWhiteSpace(txtFilterTitle.Text)) { sql.Append(" AND (SubjectTitle LIKE @title OR ").Append(DescriptionColumn).Append(" LIKE @title)"); values["@title"] = Like(txtFilterTitle.Text); }
            if (!string.IsNullOrWhiteSpace(txtFilterName.Text))
            {
                sql.Append(" AND (PersonName LIKE @name OR ").Append(DescriptionColumn).Append(" LIKE @name");
                if (IsMeeting) sql.Append(" OR Participants LIKE @name");
                sql.Append(")");
                values["@name"] = Like(txtFilterName.Text);
            }
            if (!string.IsNullOrWhiteSpace(txtFilterReference.Text)) { sql.Append(" AND (ReferenceNo LIKE @ref OR ").Append(DescriptionColumn).Append(" LIKE @ref)"); values["@ref"] = Like(txtFilterReference.Text); }
            foreach (var pair in new[] { new { Value = txtFilterDate.Text, Param = "@exact", Op = "=" }, new { Value = txtFrom.Text, Param = "@from", Op = ">=" }, new { Value = txtTo.Text, Param = "@to", Op = "<=" } })
            {
                if (string.IsNullOrWhiteSpace(pair.Value)) continue;
                DateTime parsed;
                if (!Date(pair.Value, out parsed)) { where = null; parameters = null; Show("Enter valid filter dates.", false); return false; }
                sql.Append(" AND ").Append(DateColumn).Append(pair.Op).Append(pair.Param); values[pair.Param] = parsed;
            }
            DateTime from, to;
            if (Date(txtFrom.Text, out from) && Date(txtTo.Text, out to) && from > to)
            { where = null; parameters = null; Show("From date must be before To date.", false); return false; }
            if (!string.IsNullOrEmpty(ddlMonth.SelectedValue))
            { sql.Append(" AND MONTH(").Append(DateColumn).Append(")=@month"); values["@month"] = int.Parse(ddlMonth.SelectedValue); }
            if (!string.IsNullOrWhiteSpace(txtYear.Text))
            {
                int year;
                if (!int.TryParse(txtYear.Text, out year) || year < 1900 || year > 2100)
                { where = null; parameters = null; Show("Enter a valid year.", false); return false; }
                sql.Append(" AND YEAR(").Append(DateColumn).Append(")=@year"); values["@year"] = year;
            }
            where = sql.ToString();
            parameters = cmd => { foreach (var pair in values) cmd.Parameters.AddWithValue(pair.Key, pair.Value); };
            return true;
        }

        private void BindGrid()
        {
            string where; Action<SqlCommand> add;
            if (!Filters(out where, out add)) return;
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var count = new SqlCommand("SELECT COUNT(1) FROM " + Table + where, connection))
                {
                    add(count);
                    int total = Convert.ToInt32(count.ExecuteScalar());
                    if (PageNumber * PageSize >= total && PageNumber > 0) PageNumber = Math.Max(0, (total - 1) / PageSize);
                    lblCount.Text = total + " matching record(s)";
                    btnPrevious.Enabled = PageNumber > 0;
                    btnNext.Enabled = (PageNumber + 1) * PageSize < total;
                    lblPage.Text = "Page " + (PageNumber + 1) + " of " + Math.Max(1, (total + PageSize - 1) / PageSize);
                }
                string columns = "ID," + DateColumn + " AS DocumentDate,SubjectTitle,ReferenceNo,PersonName," + DescriptionColumn + " AS Description,PdfPath";
                string query = "SELECT ID,DocumentDate,SubjectTitle,ReferenceNo,PersonName,Description,PdfPath FROM (SELECT " + columns + ",ROW_NUMBER() OVER (ORDER BY " + DateColumn + " DESC,ID DESC) AS RowNo FROM " + Table + where + ") AS P WHERE RowNo BETWEEN @first AND @last ORDER BY RowNo";
                using (var command = new SqlCommand(query, connection))
                {
                    add(command);
                    command.Parameters.Add("@first", SqlDbType.Int).Value = PageNumber * PageSize + 1;
                    command.Parameters.Add("@last", SqlDbType.Int).Value = (PageNumber + 1) * PageSize;
                    var table = new DataTable();
                    using (var adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                    gvDocuments.DataSource = table; gvDocuments.DataBind();
                }
            }
        }

        public string FileUrl(object id, string mode)
        { return ResolveUrl(Page.AppRelativeVirtualPath + "?document=" + HttpUtility.UrlEncode(Convert.ToString(id)) + "&mode=" + mode); }

        private void ServeFile()
        {
            int id;
            if (!int.TryParse(Request.QueryString["document"], out id) || id <= 0) { Response.StatusCode = 400; return; }
            string path;
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand("SELECT PdfPath FROM " + Table + " WHERE ID=@id AND IsActive=1", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open(); path = Convert.ToString(command.ExecuteScalar());
            }
            if (string.IsNullOrWhiteSpace(path) || !path.StartsWith("~/", StringComparison.Ordinal)) { Response.StatusCode = 404; return; }
            string root = Path.GetFullPath(Server.MapPath("~/"));
            string file = Path.GetFullPath(Server.MapPath(path));
            if (!file.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                !file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || !File.Exists(file))
            { Response.StatusCode = 404; return; }
            Response.Clear(); Response.ContentType = "application/pdf";
            string disposition = Request.QueryString["mode"] == "download" ? "attachment" : "inline";
            Response.AddHeader("Content-Disposition", disposition + "; filename=\"document.pdf\"");
            Response.TransmitFile(file); Response.End();
        }

        protected void Search_Click(object sender, EventArgs e) { PageNumber = 0; BindGrid(); }
        protected void Refresh_Click(object sender, EventArgs e) { BindGrid(); }
        protected void Reset_Click(object sender, EventArgs e)
        {
            foreach (var control in new[] { txtKeyword, txtFilterTitle, txtFilterName, txtFilterReference, txtFilterDate, txtFrom, txtTo, txtYear }) control.Text = "";
            ddlMonth.SelectedIndex = 0; PageNumber = 0; BindGrid();
        }
        protected void Previous_Click(object sender, EventArgs e) { if (PageNumber > 0) PageNumber--; BindGrid(); }
        protected void Next_Click(object sender, EventArgs e) { PageNumber++; BindGrid(); }
        protected void RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            var edit = e.Row.FindControl("lnkEdit") as LinkButton; var delete = e.Row.FindControl("lnkDelete") as LinkButton;
            if (edit != null) edit.Visible = CanEdit;
            if (delete != null) delete.Visible = CanEdit;
        }

        protected void RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;
            if (e.CommandName == "EditRecord") LoadForEdit(id);
            if (e.CommandName == "DeleteRecord") Delete(id);
        }

        private void LoadForEdit(int id)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand("SELECT " + DateColumn + ",SubjectTitle,ReferenceNo,PersonName," + DescriptionColumn + (IsMeeting ? ",Participants" : "") + " FROM " + Table + " WHERE ID=@id AND IsActive=1", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) { Show("Record no longer exists.", false); return; }
                    hfEditId.Value = id.ToString(); txtEntryDate.Text = Convert.ToDateTime(reader[0]).ToString("yyyy-MM-dd");
                    txtEntryTitle.Text = Convert.ToString(reader[1]); txtEntryReference.Text = Convert.ToString(reader[2]);
                    txtEntryName.Text = Convert.ToString(reader[3]); txtEntryDescription.Text = Convert.ToString(reader[4]);
                    if (IsMeeting) txtEntryParticipants.Text = Convert.ToString(reader[5]);
                }
            }
            litEntryHeading.Text = "Edit PDF record"; litFileRequirement.Text = "(optional replacement)";
        }

        private void Delete(int id)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand("UPDATE " + Table + " SET IsActive=0 WHERE ID=@id AND IsActive=1", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open(); Show(command.ExecuteNonQuery() == 1 ? "Record deleted." : "Record no longer exists.", true);
            }
            BindGrid();
        }

        protected void Cancel_Click(object sender, EventArgs e) { ClearEntry(); }
        private void ClearEntry()
        {
            hfEditId.Value = "";
            foreach (var control in new[] { txtEntryDate, txtEntryTitle, txtEntryReference, txtEntryName, txtEntryParticipants, txtEntryDescription }) control.Text = "";
            litEntryHeading.Text = "Add PDF record"; litFileRequirement.Text = "*";
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }
            DateTime documentDate;
            if (!Date(txtEntryDate.Text, out documentDate) ||
                (string.IsNullOrWhiteSpace(txtEntryTitle.Text) && string.IsNullOrWhiteSpace(txtEntryDescription.Text)))
            { Show("Enter a date and a title or description.", false); return; }
            if (txtEntryTitle.Text.Length > 250 || txtEntryReference.Text.Length > 100 || txtEntryName.Text.Length > 200 ||
                txtEntryDescription.Text.Length > 800 || txtEntryParticipants.Text.Length > 500)
            { Show("One or more details exceed the allowed length.", false); return; }
            int editId;
            bool editing = int.TryParse(hfEditId.Value, out editId) && editId > 0;
            var files = fuPdf.PostedFiles.Cast<HttpPostedFile>().Where(f => f.ContentLength > 0).ToList();
            if ((!editing && files.Count == 0) || (editing && files.Count > 1))
            { Show("Select a PDF file. A replacement accepts one file.", false); return; }
            foreach (var file in files)
            {
                if (!ValidPdf(file)) { Show("Only PDF files up to 20 MB are accepted.", false); return; }
            }
            try
            {
                if (editing) Update(editId, documentDate, files.FirstOrDefault());
                else foreach (var file in files) Insert(documentDate, file);
                ClearEntry(); BindGrid(); Show("Document record saved successfully.", true);
            }
            catch (Exception error)
            {
                System.Diagnostics.Trace.TraceError("Document archive save failed: " + error);
                Show("Document could not be saved. Check for a duplicate file or try again.", false);
            }
        }

        private static bool ValidPdf(HttpPostedFile file)
        {
            if (file.ContentLength <= 0 || file.ContentLength > 20 * 1024 * 1024 ||
                !Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase)) return false;
            byte[] header = new byte[5];
            var stream = file.InputStream; long position = stream.Position;
            int read = stream.Read(header, 0, 5); stream.Position = position;
            return read == 5 && Encoding.ASCII.GetString(header) == "%PDF-";
        }

        private string SavePdf(HttpPostedFile file)
        {
            string folder = "~/App_Data/DocumentArchive/" + Kind;
            Directory.CreateDirectory(Server.MapPath(folder));
            string path = folder + "/" + Guid.NewGuid().ToString("N") + ".pdf";
            file.SaveAs(Server.MapPath(path)); return path;
        }

        private void AddMetadata(SqlCommand command, DateTime date, string path, string filename)
        {
            command.Parameters.Add("@date", SqlDbType.Date).Value = date;
            command.Parameters.Add("@path", SqlDbType.VarChar, 300).Value = path;
            command.Parameters.Add("@description", SqlDbType.NVarChar, 800).Value = txtEntryDescription.Text.Trim();
            command.Parameters.Add("@title", SqlDbType.NVarChar, 250).Value = txtEntryTitle.Text.Trim();
            command.Parameters.Add("@reference", SqlDbType.NVarChar, 100).Value = txtEntryReference.Text.Trim();
            command.Parameters.Add("@person", SqlDbType.NVarChar, 200).Value = txtEntryName.Text.Trim();
            command.Parameters.Add("@participants", SqlDbType.NVarChar, 500).Value = txtEntryParticipants.Text.Trim();
            command.Parameters.Add("@filename", SqlDbType.NVarChar, 260).Value = filename;
        }

        private void Insert(DateTime date, HttpPostedFile file)
        {
            string filename = Path.GetFileName(file.FileName);
            if (filename.Length > 260) throw new InvalidOperationException("Filename too long.");
            string path = SavePdf(file);
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    using (var duplicate = new SqlCommand("SELECT COUNT(1) FROM " + Table + " WITH (UPDLOCK,HOLDLOCK) WHERE IsActive=1 AND " + DateColumn + "=@date AND OriginalFileName=@filename AND ISNULL(ReferenceNo,'')=@reference", connection, transaction))
                    {
                        duplicate.Parameters.Add("@date", SqlDbType.Date).Value = date;
                        duplicate.Parameters.Add("@filename", SqlDbType.NVarChar, 260).Value = filename;
                        duplicate.Parameters.Add("@reference", SqlDbType.NVarChar, 100).Value = txtEntryReference.Text.Trim();
                        if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0) throw new InvalidOperationException("Duplicate document.");
                        string sql = "INSERT INTO " + Table + " (" + DateColumn + ",PdfPath," + DescriptionColumn + ",SubjectTitle,ReferenceNo,PersonName,OriginalFileName" + (IsMeeting ? ",Participants" : "") + ") VALUES (@date,@path,@description,@title,@reference,@person,@filename" + (IsMeeting ? ",@participants" : "") + ")";
                        using (var command = new SqlCommand(sql, connection, transaction))
                        { AddMetadata(command, date, path, filename); command.ExecuteNonQuery(); }
                        transaction.Commit();
                    }
                }
            }
            catch { File.Delete(Server.MapPath(path)); throw; }
        }

        private void Update(int id, DateTime date, HttpPostedFile file)
        {
            string path = file == null ? null : SavePdf(file);
            try
            {
                string sql = "UPDATE " + Table + " SET " + DateColumn + "=@date," + DescriptionColumn + "=@description,SubjectTitle=@title,ReferenceNo=@reference,PersonName=@person" + (IsMeeting ? ",Participants=@participants" : "") + (file != null ? ",PdfPath=@path,OriginalFileName=@filename" : "") + " WHERE ID=@id AND IsActive=1";
                using (var connection = new SqlConnection(ConnectionString))
                using (var command = new SqlCommand(sql, connection))
                {
                    AddMetadata(command, date, path ?? "", file == null ? "" : Path.GetFileName(file.FileName));
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Record no longer exists.");
                }
            }
            catch { if (path != null) File.Delete(Server.MapPath(path)); throw; }
        }

        private void Show(string message, bool success)
        { lblMessage.Text = HttpUtility.HtmlEncode(message); lblMessage.CssClass = success ? "d-block mb-3 text-success fw-bold" : "d-block mb-3 text-danger fw-bold"; }
    }
}
