<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="Equipment Import History" %>
<%@ Import Namespace="CG_Dashboard" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if(Session!=null) ViewStateUserKey=Session.SessionID; }
protected void Page_Load(object sender,EventArgs e) {
 if(!ITEquipmentService.CanView("IT_Equipment_Import_History.aspx") || !ITEquipmentImportAllowed()) { Response.Redirect("~/AccessDenied.aspx"); return; }
 if(IsPostBack) return;
 history.DataSource=ITEquipmentService.Query("SELECT TOP (200) BatchID,UploadedFileName,FileSizeBytes,UploadedBy,UploadedUtc,StartedUtc,CompletedUtc,Status,Examined,Inserted,Updated,Unchanged,Skipped,Failed,Summary FROM dbo.ITEquipmentImportBatch ORDER BY BatchID DESC"); history.DataBind();
 long batch; if(long.TryParse(Request.QueryString["batch"],out batch) && batch>0) {
  issues.DataSource=ITEquipmentService.Query("SELECT SourceTable,SourceKey,Severity,Message,RecordedUtc FROM dbo.ITEquipmentImportIssue WHERE BatchID=@batch ORDER BY IssueID",ITEquipmentService.P("@batch",System.Data.SqlDbType.BigInt,batch)); issues.DataBind();
 }
}
private bool ITEquipmentImportAllowed(){return AccessControlService.IsAdministratorForCurrentUser();}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Import History</h1><p>Previous uploads and synchronization results.</p></div></div>
 <section class="equipment-panel"><h2>Imports</h2><div class="equipment-scroll"><asp:GridView ID="history" runat="server" AutoGenerateColumns="false" CssClass="equipment-grid" EmptyDataText="No imports yet."><Columns>
  <asp:HyperLinkField DataTextField="BatchID" DataNavigateUrlFields="BatchID" DataNavigateUrlFormatString="IT_Equipment_Import_History.aspx?batch={0}" HeaderText="Import ID" />
  <asp:BoundField DataField="UploadedFileName" HeaderText="Filename" /><asp:BoundField DataField="UploadedBy" HeaderText="Uploaded by" />
  <asp:BoundField DataField="UploadedUtc" HeaderText="Uploaded UTC" /><asp:BoundField DataField="Status" HeaderText="Status" />
  <asp:BoundField DataField="Examined" HeaderText="Examined" /><asp:BoundField DataField="Inserted" HeaderText="Inserted" />
  <asp:BoundField DataField="Updated" HeaderText="Updated" /><asp:BoundField DataField="Unchanged" HeaderText="Unchanged" />
  <asp:BoundField DataField="Skipped" HeaderText="Skipped" /><asp:BoundField DataField="Failed" HeaderText="Failed" />
  <asp:BoundField DataField="Summary" HeaderText="Summary" />
 </Columns></asp:GridView></div></section>
 <section class="equipment-panel"><h2>Issues for selected import</h2><div class="equipment-scroll"><asp:GridView ID="issues" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="Select an import ID to view issues." /></div></section>
</div></asp:Content>
