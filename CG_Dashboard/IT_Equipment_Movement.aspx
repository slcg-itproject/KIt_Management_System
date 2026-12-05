<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="IT Equipment Allocation and Movement" %>
<%@ Import Namespace="CG_Dashboard" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if (Session != null) ViewStateUserKey=Session.SessionID; }
protected void Page_Load(object sender,EventArgs e) {
 if (!ITEquipmentService.CanView("IT_Equipment_Movement.aspx")) { Response.Redirect("~/AccessDenied.aspx"); return; }
 save.Visible=ITEquipmentService.CanAct("IT_Equipment_Movement.aspx");
 if(!IsPostBack) BindGrid();
}
private void BindGrid() {
 grid.DataSource=ITEquipmentService.Query(@"SELECT TOP (200) m.MovementID,a.DepartmentSerialNo,m.MovementType,m.MovementUtc,
m.FromBase,m.ToBase,m.FromEndUser,m.ToEndUser,m.ToOfficialNumber,m.ConditionOnMovement,m.Reason,m.ReferenceNumber,m.PerformedBy
FROM dbo.ITEquipmentMovement m JOIN dbo.ITEquipmentAsset a ON a.AssetID=m.AssetID
WHERE (@term IS NULL OR a.DepartmentSerialNo LIKE @like OR m.ToEndUser LIKE @like OR m.ToOfficialNumber LIKE @like)
ORDER BY m.MovementID DESC",ITEquipmentService.P("@term",System.Data.SqlDbType.NVarChar,search.Text.Trim(),100),
 ITEquipmentService.P("@like",System.Data.SqlDbType.NVarChar,string.IsNullOrWhiteSpace(search.Text)?null:"%"+search.Text.Trim()+"%",250)); grid.DataBind();
}
protected void Find_Click(object sender,EventArgs e) { BindGrid(); }
protected void Save_Click(object sender,EventArgs e) {
 try { int id; if(!int.TryParse(assetId.Text,out id)) throw new ArgumentException("Enter a valid asset ID from the register.");
  ITEquipmentService.Move(id,movement.SelectedValue,toBase.Text,toUser.Text,official.Text,nic.Text,condition.Text,reason.Text,reference.Text,releasing.Text,receiving.Text,toDepartment.Text);
  message.Text="Movement recorded successfully."; BindGrid(); }
 catch(UnauthorizedAccessException) { Response.Redirect("~/AccessDenied.aspx"); }
 catch(Exception ex) { message.Text=Server.HtmlEncode(ex is System.Data.SqlClient.SqlException?"Unable to record movement. Please verify the asset and try again.":ex.Message); }
}
protected void Lookup_Click(object sender,EventArgs e) {
 try { var person=ITEquipmentService.FindPersonnel(string.IsNullOrWhiteSpace(nic.Text)?official.Text:nic.Text);
  if(person.Rows.Count==0){message.Text="No matching HRMS personnel record was found.";return;}
  var r=person.Rows[0];nic.Text=Convert.ToString(r["NATIONAL_ID"]);official.Text=Convert.ToString(r["OCGN_SLCG_number"]);
  toUser.Text=Convert.ToString(r["FULL_NAME"]);toBase.Text=Convert.ToString(r["BASE"]);message.Text="Personnel details loaded from HRMS.";
 }catch(Exception ex){message.Text=Server.HtmlEncode(ex is System.Data.SqlClient.SqlException?"HRMS lookup is unavailable.":ex.Message);}
}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Allocation, Transfer and Return</h1><p>Each action records a dated movement and preserves the previous assignment.</p></div></div>
 <asp:Label ID="message" runat="server" CssClass="equipment-message" />
 <section class="equipment-panel"><h2>Record movement</h2><div class="equipment-fields">
  <label>Asset ID *<asp:TextBox ID="assetId" runat="server" TextMode="Number" /></label>
  <label>Action *<asp:DropDownList ID="movement" runat="server"><asp:ListItem>Allocation</asp:ListItem><asp:ListItem>Transfer</asp:ListItem><asp:ListItem>Return</asp:ListItem><asp:ListItem>Disposal</asp:ListItem></asp:DropDownList></label>
  <label>Receiving base or station<asp:TextBox ID="toBase" runat="server" MaxLength="150" /></label>
  <label>Receiving department or unit<asp:TextBox ID="toDepartment" runat="server" MaxLength="150" /></label>
  <label>Receiving officer or sailor<asp:TextBox ID="toUser" runat="server" MaxLength="250" /></label>
  <label>Official number<asp:TextBox ID="official" runat="server" MaxLength="100" /></label>
  <label>NIC number<asp:TextBox ID="nic" runat="server" MaxLength="30" /></label>
  <label>Condition on movement<asp:TextBox ID="condition" runat="server" MaxLength="100" /></label>
  <label>Reference / approval number<asp:TextBox ID="reference" runat="server" MaxLength="150" /></label>
  <label>Releasing authority<asp:TextBox ID="releasing" runat="server" MaxLength="250" /></label>
  <label>Receiving authority<asp:TextBox ID="receiving" runat="server" MaxLength="250" /></label>
  <label>Reason *<asp:TextBox ID="reason" runat="server" TextMode="MultiLine" MaxLength="1000" /></label>
 </div><div class="equipment-actions"><asp:Button ID="lookup" runat="server" Text="Find personnel in HRMS" CssClass="btn btn-outline-primary" OnClick="Lookup_Click" /></div>
 <p class="equipment-warning">Disposal requires administrator status, an approval reference and a releasing authority.</p>
 <div class="equipment-actions"><asp:Button ID="save" runat="server" Text="Record movement" CssClass="btn btn-primary" OnClick="Save_Click" OnClientClick="return confirm('Record this equipment movement?');" /></div></section>
 <section class="equipment-panel"><h2>Movement history</h2><div class="equipment-fields equipment-filters"><label>Search equipment ID or receiving person<asp:TextBox ID="search" runat="server" /></label></div><div class="equipment-actions"><asp:Button ID="find" runat="server" Text="Search" CssClass="btn btn-outline-primary" OnClick="Find_Click" /></div><div class="equipment-scroll"><asp:GridView ID="grid" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No movements recorded." /></div></section>
</div></asp:Content>
