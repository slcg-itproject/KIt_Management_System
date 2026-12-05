<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="IT Equipment Register" %>
<%@ Import Namespace="CG_Dashboard" %>
<%@ Import Namespace="System.Xml.Linq" %>
<%@ Import Namespace="System.Linq" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if (Session != null) ViewStateUserKey = Session.SessionID; }
protected void Page_Load(object sender, EventArgs e) {
    if (!ITEquipmentService.CanView("IT_Equipment_Register.aspx")) { Response.Redirect("~/AccessDenied.aspx"); return; }
    save.Visible=ITEquipmentService.CanAct("IT_Equipment_Register.aspx");
    if (!IsPostBack) {
        int id; if (int.TryParse(Request.QueryString["id"],out id) && id>0) LoadAsset(id);
        BindGrid();
    }
}
private void LoadAsset(int id) {
    var table=ITEquipmentService.Asset(id); if(table.Rows.Count==0) { message.Text="Equipment not found."; return; }
    var r=table.Rows[0]; assetId.Value=id.ToString(); serial.Text=Convert.ToString(r["DepartmentSerialNo"]); serial.ReadOnly=true;
    category.SelectedValue=Convert.ToString(r["Category"]); equipment.Text=Convert.ToString(r["EquipmentName"]);
    brand.Text=Convert.ToString(r["Brand"]); model.Text=Convert.ToString(r["Model"]); serialNumber.Text=Convert.ToString(r["SerialNumber"]);
    purchaseDate.Text=r["PurchaseDate"]==DBNull.Value?"":Convert.ToDateTime(r["PurchaseDate"]).ToString("yyyy-MM-dd");
    cost.Text=r["PurchaseCost"]==DBNull.Value?"":Convert.ToDecimal(r["PurchaseCost"]).ToString("0.00");
    warranty.Text=Convert.ToString(r["WarrantyText"]); remarks.Text=Convert.ToString(r["Remarks"]);
    warrantyExpiry.Text=r["WarrantyExpiryDate"]==DBNull.Value?"":Convert.ToDateTime(r["WarrantyExpiryDate"]).ToString("yyyy-MM-dd");
    purchasedFrom.Text=Convert.ToString(r["PurchasedFrom"]);purchaseDocument.Text=Convert.ToString(r["PurchaseDocument"]);
    department.Text=Convert.ToString(r["CurrentDepartment"]);
    var xml=Convert.ToString(r["SpecificationsXml"]);
    if (!string.IsNullOrEmpty(xml)) {
        try { var root=XElement.Parse(xml); details.Text=string.Join("",root.Elements("field").Select(f=>"<div><strong>"+Server.HtmlEncode((string)f.Attribute("name"))+":</strong> "+Server.HtmlEncode(f.Value)+"</div>")); }
        catch { details.Text="Stored specification data is available in the source archive."; }
    }
}
private void BindGrid() { grid.DataSource=ITEquipmentService.Search(search.Text.Trim(),filterCategory.SelectedValue,filterStatus.SelectedValue,station.Text.Trim()); grid.DataBind(); }
protected void Search_Click(object sender,EventArgs e) { BindGrid(); }
protected void Save_Click(object sender,EventArgs e) {
    try {
        int id; int.TryParse(assetId.Value,out id);
        var date=ITEquipmentService.Date(purchaseDate.Text); var amount=ITEquipmentService.Money(cost.Text);
        if (!string.IsNullOrWhiteSpace(purchaseDate.Text) && !date.HasValue) throw new ArgumentException("Enter a valid purchase date.");
        if (!string.IsNullOrWhiteSpace(cost.Text) && !amount.HasValue) throw new ArgumentException("Enter a valid purchase value.");
        var expiry=ITEquipmentService.Date(warrantyExpiry.Text);
        if(!string.IsNullOrWhiteSpace(warrantyExpiry.Text) && !expiry.HasValue)throw new ArgumentException("Enter a valid warranty expiry date.");
        var spec=string.IsNullOrWhiteSpace(specifications.Text) && id>0 ? null :
            new XElement("manualSpecifications",new XElement("description",specifications.Text.Trim())).ToString(SaveOptions.DisableFormatting);
        ITEquipmentService.SaveAsset(id,serial.Text,category.SelectedValue,equipment.Text,brand.Text,model.Text,serialNumber.Text,date,amount,warranty.Text,remarks.Text,spec,department.Text,expiry,purchasedFrom.Text,purchaseDocument.Text);
        message.Text="Equipment saved successfully."; BindGrid();
    } catch (UnauthorizedAccessException) { Response.Redirect("~/AccessDenied.aspx"); }
      catch (Exception ex) { message.Text=Server.HtmlEncode(ex is System.Data.SqlClient.SqlException?"Unable to save equipment. Check the identifier and try again.":ex.Message); }
}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Equipment Register</h1><p>Register, search and inspect the original category specific details.</p></div></div>
 <asp:Label ID="message" runat="server" CssClass="equipment-message" />
 <section class="equipment-panel"><h2>Equipment details</h2><asp:HiddenField ID="assetId" runat="server" />
  <div class="equipment-fields">
   <label>Department serial number *<asp:TextBox ID="serial" runat="server" MaxLength="100" /></label>
   <label>Category *<asp:DropDownList ID="category" runat="server"><asp:ListItem Value="Desktop">Desktop</asp:ListItem><asp:ListItem Value="Laptop">Laptop</asp:ListItem><asp:ListItem Value="Printer">Printer</asp:ListItem><asp:ListItem Value="UPS">UPS</asp:ListItem><asp:ListItem Value="Monitor">Monitor</asp:ListItem><asp:ListItem Value="Scanner">Scanner</asp:ListItem><asp:ListItem Value="Tablet">Tablet</asp:ListItem><asp:ListItem Value="Multimedia Projector">Multimedia Projector</asp:ListItem><asp:ListItem Value="Other">Other</asp:ListItem></asp:DropDownList></label>
   <label>Equipment<asp:TextBox ID="equipment" runat="server" MaxLength="150" /></label>
   <label>Brand<asp:TextBox ID="brand" runat="server" MaxLength="150" /></label>
   <label>Model<asp:TextBox ID="model" runat="server" MaxLength="150" /></label>
   <label>Serial / IMEI number<asp:TextBox ID="serialNumber" runat="server" MaxLength="150" /></label>
   <label>Current department or unit<asp:TextBox ID="department" runat="server" MaxLength="150" /></label>
   <label>Purchase or donation date<asp:TextBox ID="purchaseDate" runat="server" TextMode="Date" /></label>
   <label>Purchase value (Rs.)<asp:TextBox ID="cost" runat="server" /></label>
   <label>Purchased from / supplier<asp:TextBox ID="purchasedFrom" runat="server" MaxLength="250" /></label>
   <label>Purchase document / invoice<asp:TextBox ID="purchaseDocument" runat="server" MaxLength="500" /></label>
   <label>Warranty<asp:TextBox ID="warranty" runat="server" MaxLength="250" /></label>
   <label>Warranty expiry date<asp:TextBox ID="warrantyExpiry" runat="server" TextMode="Date" /></label>
   <label>Specifications or description<asp:TextBox ID="specifications" runat="server" TextMode="MultiLine" /></label>
   <label>Remarks<asp:TextBox ID="remarks" runat="server" TextMode="MultiLine" /></label>
  </div>
  <asp:Literal ID="details" runat="server" />
  <div class="equipment-actions"><asp:Button ID="save" runat="server" Text="Save equipment" CssClass="btn btn-primary" OnClick="Save_Click" /><a href="IT_Equipment_Register.aspx" class="btn btn-outline-secondary">New record</a></div>
 </section>
 <section class="equipment-panel"><h2>Search equipment</h2><div class="equipment-fields equipment-filters">
  <label>Search ID, serial, brand, person, official number or NIC<asp:TextBox ID="search" runat="server" /></label>
  <label>Category<asp:DropDownList ID="filterCategory" runat="server"><asp:ListItem Value="">All</asp:ListItem><asp:ListItem>Desktop</asp:ListItem><asp:ListItem>Laptop</asp:ListItem><asp:ListItem>Printer</asp:ListItem><asp:ListItem>UPS</asp:ListItem><asp:ListItem>Monitor</asp:ListItem><asp:ListItem>Scanner</asp:ListItem><asp:ListItem>Tablet</asp:ListItem><asp:ListItem>Multimedia Projector</asp:ListItem><asp:ListItem>Other</asp:ListItem></asp:DropDownList></label>
  <label>Status<asp:DropDownList ID="filterStatus" runat="server"><asp:ListItem Value="">All</asp:ListItem><asp:ListItem>Available</asp:ListItem><asp:ListItem>Allocated</asp:ListItem><asp:ListItem>Under Repair</asp:ListItem><asp:ListItem>Condemned</asp:ListItem><asp:ListItem>Disposed</asp:ListItem></asp:DropDownList></label>
  <label>Station / base<asp:TextBox ID="station" runat="server" /></label>
 </div><div class="equipment-actions"><asp:Button ID="find" runat="server" Text="Search" CssClass="btn btn-outline-primary" OnClick="Search_Click" /></div>
 <div class="equipment-scroll"><asp:GridView ID="grid" runat="server" AutoGenerateColumns="false" CssClass="equipment-grid" EmptyDataText="No matching equipment."><Columns>
  <asp:HyperLinkField DataTextField="DepartmentSerialNo" DataNavigateUrlFields="AssetID" DataNavigateUrlFormatString="IT_Equipment_Register.aspx?id={0}" HeaderText="Equipment ID" />
  <asp:BoundField DataField="Category" HeaderText="Category" /><asp:BoundField DataField="Brand" HeaderText="Brand" />
  <asp:BoundField DataField="Model" HeaderText="Model" /><asp:BoundField DataField="SerialNumber" HeaderText="Serial / IMEI" />
  <asp:BoundField DataField="CurrentDepartment" HeaderText="Department" /><asp:BoundField DataField="CurrentBase" HeaderText="Base" /><asp:BoundField DataField="CurrentEndUser" HeaderText="End user" />
  <asp:BoundField DataField="Status" HeaderText="Status" />
 </Columns></asp:GridView></div></section>
</div>
</asp:Content>
