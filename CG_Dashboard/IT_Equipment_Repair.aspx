<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="IT Equipment Repair and Maintenance" %>
<%@ Import Namespace="CG_Dashboard" %>
<%@ Import Namespace="System.Linq" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if (Session != null) ViewStateUserKey=Session.SessionID; }
protected void Page_Load(object sender,EventArgs e) {
 if (!ITEquipmentService.CanView("IT_Equipment_Repair.aspx")) { Response.Redirect("~/AccessDenied.aspx"); return; }
 save.Visible=ITEquipmentService.CanAct("IT_Equipment_Repair.aspx");
 saveItem.Visible=ITEquipmentService.CanAct("IT_Equipment_Repair.aspx");
 if(!IsPostBack) { BindGrid(); var selected=Request.QueryString["job"]; if(!string.IsNullOrWhiteSpace(selected)) LoadJob(selected); }
}
private void LoadJob(string selected) {
 var rows=ITEquipmentService.Query("SELECT * FROM dbo.ITEquipmentRepair WHERE JobNumber=@job",ITEquipmentService.P("@job",System.Data.SqlDbType.NVarChar,selected,100));
 if(rows.Rows.Count==0){message.Text="Repair job not found.";return;}
 var r=rows.Rows[0];job.Text=Convert.ToString(r["JobNumber"]);assetId.Text=Convert.ToString(r["AssetID"]);
 reported.Text=r["ReportedUtc"]==DBNull.Value?"":Convert.ToDateTime(r["ReportedUtc"]).ToString("yyyy-MM-dd");
 defect.Text=Convert.ToString(r["Defect"]);action.Text=Convert.ToString(r["ActionTaken"]);supplier.Text=Convert.ToString(r["Supplier"]);
 estimate.Text=r["EstimatedCost"]==DBNull.Value?"":Convert.ToDecimal(r["EstimatedCost"]).ToString("0.00");
 status.SelectedValue=Convert.ToString(r["Status"]);g47Action.Text=Convert.ToString(r["G47Action"]);
 g47Recommendation.Text=Convert.ToString(r["G47Recommendation"]);outsideReference.Text=Convert.ToString(r["OutsideReference"]);
 if(ITEquipmentService.CanView("IT_Equipment_Reports.aspx")){
  var query=Server.UrlEncode(job.Text);var labels=new[]{"Technical","G47","NAV190","176","RepairRequest"};
  reportLinks.Text=string.Join("",labels.Select(t=>"<a href='IT_Equipment_Reports.aspx?job="+query+"&amp;type="+t+"'>"+Server.HtmlEncode(t=="RepairRequest"?"Repair requisition":t+" report")+"</a>"));
 }
 BindItems();
}
private void BindItems(){ items.DataSource=ITEquipmentService.ReplacementItems(job.Text);items.DataBind(); }
private void BindGrid() {
 grid.DataSource=ITEquipmentService.Query(@"SELECT TOP (300) r.JobNumber,a.DepartmentSerialNo,r.ReportedUtc,r.Defect,r.ActionTaken,
r.G47Action,r.G47Recommendation,r.OutsideReference,r.Supplier,r.EstimatedCost,r.Status,r.CompletedUtc
FROM dbo.ITEquipmentRepair r LEFT JOIN dbo.ITEquipmentAsset a ON a.AssetID=r.AssetID
WHERE (@term IS NULL OR r.JobNumber LIKE @like OR a.DepartmentSerialNo LIKE @like OR r.Supplier LIKE @like)
ORDER BY r.RepairID DESC",ITEquipmentService.P("@term",System.Data.SqlDbType.NVarChar,search.Text.Trim(),100),
 ITEquipmentService.P("@like",System.Data.SqlDbType.NVarChar,string.IsNullOrWhiteSpace(search.Text)?null:"%"+search.Text.Trim()+"%",250)); grid.DataBind();
}
protected void Find_Click(object sender,EventArgs e) { BindGrid(); }
protected void Save_Click(object sender,EventArgs e) {
 try { int id; int.TryParse(assetId.Text,out id); var date=ITEquipmentService.Date(reported.Text); var value=ITEquipmentService.Money(estimate.Text);
  if(!string.IsNullOrWhiteSpace(reported.Text) && !date.HasValue) throw new ArgumentException("Enter a valid report date.");
  if(!string.IsNullOrWhiteSpace(estimate.Text) && !value.HasValue) throw new ArgumentException("Enter a valid repair cost.");
  ITEquipmentService.SaveRepair(id,job.Text,date,defect.Text,action.Text,supplier.Text,value,status.SelectedValue,g47Action.Text,g47Recommendation.Text,outsideReference.Text);
  message.Text="Repair record saved."; BindGrid(); BindItems(); }
 catch(UnauthorizedAccessException) { Response.Redirect("~/AccessDenied.aspx"); }
 catch(Exception ex) { message.Text=Server.HtmlEncode(ex is System.Data.SqlClient.SqlException?"Unable to save the repair. Check the job number and asset.":ex.Message); }
}
protected void SaveItem_Click(object sender,EventArgs e){
 try { int slot; if(!int.TryParse(itemSlot.Text,out slot))throw new ArgumentException("Enter an item slot from 1 to 9.");
  ITEquipmentService.SaveReplacementItem(job.Text,slot,itemName.Text,itemBrand.Text,itemModel.Text,itemSerial.Text,itemQuantity.Text,itemUse.Text);
  message.Text="Replacement item saved for job "+Server.HtmlEncode(job.Text)+"."; BindItems(); }
 catch(UnauthorizedAccessException){Response.Redirect("~/AccessDenied.aspx");}
 catch(Exception ex){message.Text=Server.HtmlEncode(ex is System.Data.SqlClient.SqlException?"Unable to save the replacement item.":ex.Message);}
}
protected void LoadItem_Click(object sender,EventArgs e){
 try {int slot;if(!int.TryParse(itemSlot.Text,out slot))throw new ArgumentException("Enter an item slot from 1 to 9.");
  var rows=ITEquipmentService.ReplacementItems(job.Text);foreach(System.Data.DataRow r in rows.Rows){if(Convert.ToString(r["Slot"])!=slot.ToString())continue;
   itemName.Text=Convert.ToString(r["Item"]);itemBrand.Text=Convert.ToString(r["Brand"]);itemModel.Text=Convert.ToString(r["Model or pattern"]);
   itemSerial.Text=Convert.ToString(r["Serial number"]);itemQuantity.Text=Convert.ToString(r["Quantity"]);itemUse.Text=Convert.ToString(r["How used"]);return;}
  message.Text="That item slot is empty.";
 }catch(Exception ex){message.Text=Server.HtmlEncode(ex.Message);}
}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Repair and Maintenance</h1><p>Manage job registration, defects, action, outside repair and cost.</p></div></div>
 <asp:Label ID="message" runat="server" CssClass="equipment-message" />
 <section class="equipment-panel"><h2>Repair job</h2><div class="equipment-fields">
  <label>Asset ID<asp:TextBox ID="assetId" runat="server" TextMode="Number" /></label><label>Job number *<asp:TextBox ID="job" runat="server" MaxLength="100" /></label>
  <label>Reported date<asp:TextBox ID="reported" runat="server" TextMode="Date" /></label><label>Status<asp:DropDownList ID="status" runat="server"><asp:ListItem>Open</asp:ListItem><asp:ListItem>In Progress</asp:ListItem><asp:ListItem>Outside Repair</asp:ListItem><asp:ListItem>Completed</asp:ListItem><asp:ListItem>Cancelled</asp:ListItem></asp:DropDownList></label>
  <label>Defect *<asp:TextBox ID="defect" runat="server" TextMode="MultiLine" /></label><label>Action taken<asp:TextBox ID="action" runat="server" TextMode="MultiLine" /></label>
  <label>Service provider<asp:TextBox ID="supplier" runat="server" MaxLength="250" /></label><label>Repair cost (Rs.)<asp:TextBox ID="estimate" runat="server" /></label>
  <label>G47 action / attention<asp:TextBox ID="g47Action" runat="server" TextMode="MultiLine" /></label>
  <label>G47 recommendation<asp:TextBox ID="g47Recommendation" runat="server" TextMode="MultiLine" /></label>
  <label>NAV190 / outside repair reference<asp:TextBox ID="outsideReference" runat="server" MaxLength="100" /></label>
 </div><div class="equipment-actions"><asp:Button ID="save" runat="server" Text="Save repair" CssClass="btn btn-primary" OnClick="Save_Click" /></div></section>
 <div class="equipment-quicklinks"><asp:Literal ID="reportLinks" runat="server" /></div>
 <section class="equipment-panel"><h2>Replacement items for selected job</h2><p class="equipment-note">The original Access form has nine item slots. Enter the job number above, select a slot, and load or save its details.</p>
  <div class="equipment-fields">
   <label>Item slot (1–9)<asp:TextBox ID="itemSlot" runat="server" TextMode="Number" Text="1" /></label>
   <label>Item *<asp:TextBox ID="itemName" runat="server" MaxLength="250" /></label>
   <label>Brand<asp:TextBox ID="itemBrand" runat="server" MaxLength="250" /></label>
   <label>Model or pattern<asp:TextBox ID="itemModel" runat="server" MaxLength="250" /></label>
   <label>Serial number<asp:TextBox ID="itemSerial" runat="server" MaxLength="250" /></label>
   <label>Quantity<asp:TextBox ID="itemQuantity" runat="server" MaxLength="100" /></label>
   <label>How used<asp:TextBox ID="itemUse" runat="server" MaxLength="500" /></label>
  </div><div class="equipment-actions"><asp:Button ID="loadItem" runat="server" Text="Load slot" CssClass="btn btn-outline-primary" OnClick="LoadItem_Click" /><asp:Button ID="saveItem" runat="server" Text="Save item" CssClass="btn btn-primary" OnClick="SaveItem_Click" /></div>
  <div class="equipment-scroll"><asp:GridView ID="items" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No replacement items for the selected job." /></div>
 </section>
 <section class="equipment-panel"><h2>Repair history</h2><div class="equipment-fields equipment-filters"><label>Search job, equipment ID or supplier<asp:TextBox ID="search" runat="server" /></label></div><div class="equipment-actions"><asp:Button ID="find" runat="server" Text="Search" CssClass="btn btn-outline-primary" OnClick="Find_Click" /></div><div class="equipment-scroll"><asp:GridView ID="grid" runat="server" AutoGenerateColumns="false" CssClass="equipment-grid" EmptyDataText="No repair jobs recorded."><Columns>
  <asp:HyperLinkField HeaderText="Job number" DataTextField="JobNumber" DataNavigateUrlFields="JobNumber" DataNavigateUrlFormatString="IT_Equipment_Repair.aspx?job={0}" />
  <asp:BoundField DataField="DepartmentSerialNo" HeaderText="Equipment ID" /><asp:BoundField DataField="ReportedUtc" HeaderText="Reported" />
  <asp:BoundField DataField="Defect" HeaderText="Defect" /><asp:BoundField DataField="ActionTaken" HeaderText="Action" />
  <asp:BoundField DataField="Supplier" HeaderText="Provider" /><asp:BoundField DataField="Status" HeaderText="Status" />
 </Columns></asp:GridView></div></section>
</div></asp:Content>
