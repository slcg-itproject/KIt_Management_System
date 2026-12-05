<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="IT Equipment Dashboard" %>
<%@ Import Namespace="CG_Dashboard" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if (Session != null) ViewStateUserKey = Session.SessionID; }
protected void Page_Load(object sender, EventArgs e) {
    if (!ITEquipmentService.CanView("IT_Equipment_Dashboard.aspx")) { Response.Redirect("~/AccessDenied.aspx"); return; }
    if (IsPostBack) return;
    var metrics = ITEquipmentService.Query(@"SELECT COUNT(*) Total,
SUM(CASE WHEN Status='Allocated' THEN 1 ELSE 0 END) Allocated,
SUM(CASE WHEN Status='Available' THEN 1 ELSE 0 END) Available,
SUM(CASE WHEN Status='Under Repair' THEN 1 ELSE 0 END) UnderRepair,
SUM(CASE WHEN Status IN ('Condemned','Disposed') THEN 1 ELSE 0 END) Disposed,
SUM(CASE WHEN WarrantyExpiryDate>=CONVERT(date,GETDATE()) AND WarrantyExpiryDate<DATEADD(day,61,CONVERT(date,GETDATE())) THEN 1 ELSE 0 END) ExpiringWarranty,
SUM(PurchaseCost) PurchaseValue FROM dbo.ITEquipmentAsset");
    if (metrics.Rows.Count > 0) {
        var r=metrics.Rows[0]; total.Text=Convert.ToString(r["Total"]); allocated.Text=Convert.ToString(r["Allocated"]);
        available.Text=Convert.ToString(r["Available"]); repair.Text=Convert.ToString(r["UnderRepair"]);
        disposed.Text=Convert.ToString(r["Disposed"]); expiringWarranty.Text=Convert.ToString(r["ExpiringWarranty"]);
        value.Text=r["PurchaseValue"]==DBNull.Value?"0.00":Convert.ToDecimal(r["PurchaseValue"]).ToString("N2");
    }
    categories.DataSource=ITEquipmentService.Query("SELECT Category,COUNT(*) AS Total FROM dbo.ITEquipmentAsset GROUP BY Category ORDER BY Total DESC"); categories.DataBind();
    stations.DataSource=ITEquipmentService.Query("SELECT ISNULL(CurrentBase,'Unassigned') AS Station,COUNT(*) AS Total FROM dbo.ITEquipmentAsset GROUP BY CurrentBase ORDER BY Total DESC"); stations.DataBind();
    departments.DataSource=ITEquipmentService.Query("SELECT ISNULL(CurrentDepartment,'Unassigned') AS Department,COUNT(*) AS Total FROM dbo.ITEquipmentAsset GROUP BY CurrentDepartment ORDER BY Total DESC"); departments.DataBind();
    recent.DataSource=ITEquipmentService.Query("SELECT TOP (12) m.MovementUtc,m.MovementType,a.DepartmentSerialNo,m.FromBase,m.ToBase,m.PerformedBy FROM dbo.ITEquipmentMovement m JOIN dbo.ITEquipmentAsset a ON a.AssetID=m.AssetID ORDER BY m.MovementID DESC"); recent.DataBind();
    var costs=ITEquipmentService.Query("SELECT ISNULL(SUM(EstimatedCost),0) FROM dbo.ITEquipmentRepair");
    repairCost.Text=Convert.ToDecimal(costs.Rows[0][0]).ToString("N2");
}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Equipment Dashboard</h1><p>Live inventory and movement information from SQL Server.</p></div></div>
 <div class="equipment-cards">
  <div class="equipment-metric"><span>Registered equipment</span><strong><asp:Label ID="total" runat="server" Text="0" /></strong></div>
  <div class="equipment-metric"><span>Allocated</span><strong><asp:Label ID="allocated" runat="server" Text="0" /></strong></div>
  <div class="equipment-metric"><span>Available</span><strong><asp:Label ID="available" runat="server" Text="0" /></strong></div>
  <div class="equipment-metric"><span>Under repair</span><strong><asp:Label ID="repair" runat="server" Text="0" /></strong></div>
  <div class="equipment-metric"><span>Condemned or disposed</span><strong><asp:Label ID="disposed" runat="server" Text="0" /></strong></div>
  <div class="equipment-metric"><span>Warranty expiry within 60 days</span><strong><asp:Label ID="expiringWarranty" runat="server" Text="0" /></strong></div>
  <div class="equipment-metric"><span>Recorded purchase value (Rs.)</span><strong><asp:Label ID="value" runat="server" Text="0.00" /></strong></div>
  <div class="equipment-metric"><span>Estimated repair cost (Rs.)</span><strong><asp:Label ID="repairCost" runat="server" Text="0.00" /></strong></div>
 </div>
 <div class="row g-3">
  <div class="col-lg-6"><section class="equipment-panel"><h2>By category</h2><asp:GridView ID="categories" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No equipment imported yet." /></section></div>
  <div class="col-lg-6"><section class="equipment-panel"><h2>By station or base</h2><asp:GridView ID="stations" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No equipment imported yet." /></section></div>
  <div class="col-lg-6"><section class="equipment-panel"><h2>By department or unit</h2><asp:GridView ID="departments" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No equipment imported yet." /></section></div>
 </div>
 <section class="equipment-panel"><h2>Recent movement</h2><div class="equipment-scroll"><asp:GridView ID="recent" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No movement has been recorded." /></div></section>
</div>
</asp:Content>
