<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="Equipment Database Import and Synchronization" %>
<%@ Import Namespace="CG_Dashboard" %>
<%@ Import Namespace="System.Linq" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if(Session!=null) ViewStateUserKey=Session.SessionID; }
protected void Page_Load(object sender,EventArgs e) {
 if(!ITEquipmentService.CanView("IT_Equipment_Import.aspx")) { Response.Redirect("~/AccessDenied.aspx"); return; }
 var allowed=ITEquipmentService.CanImport(); uploadButton.Visible=allowed; applyButton.Visible=allowed && Session["ITEquipmentPreviewPath"]!=null;
 notice.Visible=!allowed;
 if(!allowed) notice.Text="Import and synchronization require administrator status and Allow Actions permission for this page.";
 if(!IsPostBack) BindHistory();
}
private void BindHistory() { history.DataSource=ITEquipmentService.Query("SELECT TOP (20) BatchID,UploadedFileName,FileSizeBytes,UploadedBy,UploadedUtc,StartedUtc,CompletedUtc,Status,Examined,Inserted,Updated,Unchanged,Skipped,Failed FROM dbo.ITEquipmentImportBatch ORDER BY BatchID DESC"); history.DataBind(); }
protected void Upload_Click(object sender,EventArgs e) {
 if(!ITEquipmentService.CanImport()) { Response.Redirect("~/AccessDenied.aspx"); return; }
 try {
  ITEquipmentImportService.DeleteTemporary(Convert.ToString(Session["ITEquipmentPreviewPath"]));
  Session.Remove("ITEquipmentPreviewPath");
  var path=ITEquipmentImportService.SaveUpload(file);
  try {
   var preview=ITEquipmentImportService.Preview(path);
   Session["ITEquipmentPreviewPath"]=path; Session["ITEquipmentPreviewName"]=System.IO.Path.GetFileName(file.FileName);
   Session["ITEquipmentPreviewSize"]=(long)file.PostedFile.ContentLength;
   summary.Text="Uploaded "+Server.HtmlEncode(System.IO.Path.GetFileName(file.FileName))+" ("+(file.PostedFile.ContentLength/1048576.0).ToString("N1")+" MB). Examined "+preview.Examined+
      " rows: "+preview.NewRecords+" new, "+preview.ChangedRecords+" changed, "+preview.UnchangedRecords+" unchanged, "+preview.InvalidRecords+" records with missing or duplicate keys.";
   tables.Text=string.Join("<br />",preview.Tables.Select(Server.HtmlEncode));
   issues.Text=string.Join("<br />",preview.Issues.Select(Server.HtmlEncode));
   applyButton.Visible=true;
  } catch { ITEquipmentImportService.DeleteTemporary(path); throw; }
 } catch(Exception ex) { summary.Text=Server.HtmlEncode(ex is System.Data.OleDb.OleDbException ? "The Access file could not be read. Install the 64-bit ACE OLEDB 16.0 provider on the server and verify the file." : ex.Message); }
}
protected void Apply_Click(object sender,EventArgs e) {
 if(!ITEquipmentService.CanImport()) { Response.Redirect("~/AccessDenied.aspx"); return; }
 var path=Convert.ToString(Session["ITEquipmentPreviewPath"]);
 if(string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) { summary.Text="The preview file has expired. Upload it again."; return; }
 try {
  var batch=ITEquipmentImportService.Import(path,Convert.ToString(Session["ITEquipmentPreviewName"]),Convert.ToInt64(Session["ITEquipmentPreviewSize"]));
  summary.Text="Import "+batch+" completed. Review the import history for counts and issues."; BindHistory();
 } catch(Exception ex) { summary.Text=Server.HtmlEncode(ex is System.Data.SqlClient.SqlException ? "Import failed and SQL changes were rolled back. Review the import history and server log." : ex.Message); BindHistory(); }
 finally { ITEquipmentImportService.DeleteTemporary(path); Session.Remove("ITEquipmentPreviewPath"); Session.Remove("ITEquipmentPreviewName"); Session.Remove("ITEquipmentPreviewSize"); applyButton.Visible=false; }
}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Database Import and Synchronization</h1><p>Preview a verified Access database before updating SQL Server.</p></div></div>
 <asp:Label ID="notice" runat="server" CssClass="equipment-warning" /><asp:Label ID="summary" runat="server" CssClass="equipment-message" />
 <section class="equipment-panel"><h2>Upload Access database</h2><p class="equipment-note">Choose an updated .accdb file (up to 750 MB). The file is stored temporarily outside the website and removed after processing. The original reference file is never changed.</p>
  <div class="equipment-fields"><label>Access database<asp:FileUpload ID="file" runat="server" accept=".accdb" /></label></div>
  <div class="equipment-actions"><asp:Button ID="uploadButton" runat="server" Text="Upload and preview" CssClass="btn btn-primary" OnClick="Upload_Click" /></div>
 </section>
 <section class="equipment-panel"><h2>Preview</h2><asp:Literal ID="tables" runat="server" /><p><asp:Literal ID="issues" runat="server" /></p>
  <div class="equipment-actions"><asp:Button ID="applyButton" runat="server" Text="Synchronize with SQL Server" CssClass="btn btn-primary" OnClick="Apply_Click" OnClientClick="return confirm('Synchronize the previewed Access records with SQL Server? Existing SQL records will be preserved.');" /></div>
 </section>
 <section class="equipment-panel"><h2>Recent imports</h2><div class="equipment-scroll"><asp:GridView ID="history" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No import history yet." /></div><p><a href="IT_Equipment_Import_History.aspx">View full import history and issues</a></p></section>
</div></asp:Content>
