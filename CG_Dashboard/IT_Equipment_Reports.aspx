<%@ Page Language="C#" MasterPageFile="~/Site1.Master" Title="IT Equipment Reports" %>
<%@ Import Namespace="CG_Dashboard" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Text" %>
<%@ Import Namespace="System.Xml.Linq" %>
<%@ Import Namespace="System.Linq" %>
<script runat="server">
protected override void OnInit(EventArgs e) { base.OnInit(e); if(Session!=null) ViewStateUserKey=Session.SessionID; }
protected void Page_Load(object sender,EventArgs e) {
 if(!ITEquipmentService.CanView("IT_Equipment_Reports.aspx")) { Response.Redirect("~/AccessDenied.aspx"); return; }
 if(!string.IsNullOrWhiteSpace(Request.QueryString["job"])) { RenderJobReport(); return; }
 if(!IsPostBack) BindReport();
}
private string SourceField(XElement root,string name){
 var field=root==null?null:root.Elements("field").FirstOrDefault(f=>string.Equals((string)f.Attribute("name"),name,StringComparison.OrdinalIgnoreCase));
 return field==null?"":field.Value;
}
private XElement ParseSource(object value){
 var text=Convert.ToString(value);if(string.IsNullOrWhiteSpace(text))return null;
 try{return XDocument.Parse(text).Root;}catch{return null;}
}
private void RenderJobReport(){
 filtersSection.Visible=false;resultsSection.Visible=false;legacyPanel.Visible=true;
 var jobNumber=Request.QueryString["job"].Trim();
 if(jobNumber.Length>100){legacyBody.Text="Invalid job number.";return;}
 var type=(Request.QueryString["type"]??"Technical").Trim();
 var headings=new System.Collections.Generic.Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
  {"Technical","TECHNICIAN REPORT"},{"G47","G 47 ACTION FOR IT EQUIPMENT"},
  {"NAV190","NAV 190 REPAIR NOTE"},{"176","176 EQUIPMENT ACTION"},
  {"RepairRequest","REPAIR REQUISITION"}};
 if(!headings.ContainsKey(type)){legacyBody.Text="Unknown report type.";return;}
 var data=ITEquipmentService.Query(@"SELECT r.JobNumber,r.ReportedUtc,r.Defect,r.ActionTaken,r.G47Action,r.G47Recommendation,
r.OutsideReference,r.Supplier,r.EstimatedCost,r.Status,r.CompletedUtc,
CAST(r.SourcePayloadXml AS nvarchar(max)) AS SourceXml,CAST(r.InvoiceDetails AS nvarchar(max)) AS InvoiceXml,
CAST(r.ReplacedItemsXml AS nvarchar(max)) AS ItemsXml,
a.DepartmentSerialNo,a.EquipmentName,a.Brand,a.Model,a.SerialNumber,a.LedgerNumber,a.CurrentEndUser,
a.CurrentBase,a.WarrantyText FROM dbo.ITEquipmentRepair r LEFT JOIN dbo.ITEquipmentAsset a ON a.AssetID=r.AssetID
WHERE r.JobNumber=@job",ITEquipmentService.P("@job",SqlDbType.NVarChar,jobNumber,100));
 if(data.Rows.Count==0){legacyBody.Text="Repair job not found.";return;}
 var r=data.Rows[0];var source=ParseSource(r["SourceXml"]);var invoice=ParseSource(r["InvoiceXml"]);
 XElement outside=null,ledger=null;var reference=Convert.ToString(r["OutsideReference"]);
 if(!string.IsNullOrWhiteSpace(reference)){
  var outsideRows=ITEquipmentService.Query("SELECT CAST(PayloadXml AS nvarchar(max)) AS Payload FROM dbo.ITEquipmentLegacyRow WHERE SourceTable='Repair_Out_Side' AND SourceKey=@key",
   ITEquipmentService.P("@key",SqlDbType.NVarChar,reference,150));
  if(outsideRows.Rows.Count>0)outside=ParseSource(outsideRows.Rows[0][0]);
 }
 var equipmentId=Convert.ToString(r["DepartmentSerialNo"]);
 if(!string.IsNullOrWhiteSpace(equipmentId)){
  var ledgerRows=ITEquipmentService.Query("SELECT CAST(PayloadXml AS nvarchar(max)) AS Payload FROM dbo.ITEquipmentLegacyRow WHERE SourceTable='Ladger_Page' AND SourceKey=@key",
   ITEquipmentService.P("@key",SqlDbType.NVarChar,equipmentId,150));
  if(ledgerRows.Rows.Count>0)ledger=ParseSource(ledgerRows.Rows[0][0]);
 }
 var html=new StringBuilder();
 html.Append("<div class='equipment-report-head'><span>SRI LANKA COAST GUARD · IT TECHNOLOGY DEPARTMENT</span><h2>").Append(Server.HtmlEncode(headings[type])).Append("</h2><p>Job number: ").Append(Server.HtmlEncode(jobNumber)).Append("</p></div>");
 Action<string,string> line=(label,value)=>html.Append("<div><dt>").Append(Server.HtmlEncode(label)).Append("</dt><dd>").Append(Server.HtmlEncode(string.IsNullOrWhiteSpace(value)?"—":value)).Append("</dd></div>");
 html.Append("<dl class='equipment-report-fields'>");
 line("Reported date",Convert.ToString(r["ReportedUtc"]));line("Equipment ID",Convert.ToString(r["DepartmentSerialNo"]));
 line("Ledger number",Convert.ToString(r["LedgerNumber"]));line("Equipment",Convert.ToString(r["EquipmentName"]));
 line("Brand / model",(Convert.ToString(r["Brand"])+" "+Convert.ToString(r["Model"])).Trim());
 line("Equipment serial",Convert.ToString(r["SerialNumber"]));line("End user",Convert.ToString(r["CurrentEndUser"]));
 line("Base / ship",Convert.ToString(r["CurrentBase"]));
 if(type.Equals("Technical",StringComparison.OrdinalIgnoreCase)){
  line("Telephone",SourceField(source,"Telephone_Number"));line("Warranty",SourceField(source,"Warranty"));
 }
 line("Description of defect",Convert.ToString(r["Defect"]));line("Action taken",Convert.ToString(r["ActionTaken"]));
 if(type.Equals("G47",StringComparison.OrdinalIgnoreCase)||type.Equals("176",StringComparison.OrdinalIgnoreCase)){
  line("G47 action / attention",Convert.ToString(r["G47Action"]));line("G47 recommendation",Convert.ToString(r["G47Recommendation"]));
 }
 if(type.Equals("NAV190",StringComparison.OrdinalIgnoreCase)||type.Equals("Technical",StringComparison.OrdinalIgnoreCase)||type.Equals("RepairRequest",StringComparison.OrdinalIgnoreCase)){
  line("NAV190 reference",reference);line("Repair request date",SourceField(outside,"Jod_Req_Date"));
  line("Items handed over",SourceField(outside,"Hand_Over_Items"));
  line("Previous repair detail",SourceField(outside,"Last_Previous_Repair_Detail"));
  line("Outside repair handover",SourceField(invoice,"Out_Side_Repair_HO_Date"));
  line("Service provider",Convert.ToString(r["Supplier"]));line("Estimated repair cost (Rs.)",Convert.ToString(r["EstimatedCost"]));
  line("Invoice photo filename",SourceField(invoice,"Repair_Invoice_Photo"));
 }
 if(!string.IsNullOrWhiteSpace(SourceField(ledger,"Ledger_Page_Photo")))
  line("Ledger photo filename",SourceField(ledger,"Ledger_Page_Photo"));
 line("Repair status",Convert.ToString(r["Status"]));line("Completed date",Convert.ToString(r["CompletedUtc"]));
 html.Append("</dl>");
 if(type.Equals("Technical",StringComparison.OrdinalIgnoreCase)||type.Equals("G47",StringComparison.OrdinalIgnoreCase)||type.Equals("176",StringComparison.OrdinalIgnoreCase)){
  var items=ITEquipmentService.ReplacementItems(jobNumber);
  html.Append("<h3>Replaced or upgraded items</h3><table class='equipment-grid'><thead><tr><th>Slot</th><th>Item</th><th>Brand</th><th>Model / pattern</th><th>Serial</th><th>Quantity</th><th>How used</th></tr></thead><tbody>");
  foreach(DataRow item in items.Rows){html.Append("<tr>");foreach(var value in item.ItemArray)html.Append("<td>").Append(Server.HtmlEncode(Convert.ToString(value))).Append("</td>");html.Append("</tr>");}
  if(items.Rows.Count==0)html.Append("<tr><td colspan='7'>No replacement items recorded.</td></tr>");
  html.Append("</tbody></table>");
 }
 html.Append("<div class='equipment-report-signatures'><div>Prepared by / date: __________________________</div><div>Reviewed or approved by / date: __________________________</div></div>");
 legacyBody.Text=html.ToString();
}
private DataTable ReportData() {
 var cat=ITEquipmentService.P("@category",SqlDbType.NVarChar,category.SelectedValue,60);
 var loc=ITEquipmentService.P("@station",SqlDbType.NVarChar,station.Text.Trim(),150);
 var like=ITEquipmentService.P("@stationLike",SqlDbType.NVarChar,string.IsNullOrWhiteSpace(station.Text)?null:"%"+station.Text.Trim()+"%",350);
 var dept=ITEquipmentService.P("@department",SqlDbType.NVarChar,department.Text.Trim(),150);
 var deptLike=ITEquipmentService.P("@departmentLike",SqlDbType.NVarChar,string.IsNullOrWhiteSpace(department.Text)?null:"%"+department.Text.Trim()+"%",350);
 DateTime? start=ITEquipmentService.Date(fromDate.Text), end=ITEquipmentService.Date(toDate.Text);
 if(!string.IsNullOrWhiteSpace(fromDate.Text)&&!start.HasValue || !string.IsNullOrWhiteSpace(toDate.Text)&&!end.HasValue) throw new ArgumentException("Enter valid dates.");
 if(start.HasValue&&end.HasValue&&end<start) throw new ArgumentException("End date must follow start date.");
 string where=" WHERE (@category IS NULL OR a.Category=@category) AND (@station IS NULL OR a.CurrentBase LIKE @stationLike) AND (@department IS NULL OR a.CurrentDepartment LIKE @departmentLike)";
 string sql;
 switch(report.SelectedValue) {
  case "ByCategory": sql="SELECT Category,COUNT(*) AS EquipmentCount,SUM(PurchaseCost) AS PurchaseValue FROM dbo.ITEquipmentAsset a"+where+" GROUP BY Category ORDER BY Category"; break;
  case "ByStation": sql="SELECT ISNULL(CurrentBase,'Unassigned') AS Station,COUNT(*) AS EquipmentCount,SUM(PurchaseCost) AS PurchaseValue FROM dbo.ITEquipmentAsset a"+where+" GROUP BY CurrentBase ORDER BY Station"; break;
  case "ByDepartment": sql="SELECT ISNULL(CurrentDepartment,'Unassigned') AS Department,COUNT(*) AS EquipmentCount,SUM(PurchaseCost) AS PurchaseValue FROM dbo.ITEquipmentAsset a"+where+" GROUP BY CurrentDepartment ORDER BY Department"; break;
  case "ByPersonnel": sql="SELECT CurrentEndUser,CurrentOfficialNumber,CurrentNic,CurrentBase,COUNT(*) AS EquipmentCount FROM dbo.ITEquipmentAsset a"+where+" AND CurrentEndUser IS NOT NULL GROUP BY CurrentEndUser,CurrentOfficialNumber,CurrentNic,CurrentBase ORDER BY CurrentEndUser"; break;
  case "Movements": sql="SELECT a.DepartmentSerialNo,a.Category,m.MovementType,m.MovementUtc,m.FromDepartment,m.ToDepartment,m.FromBase,m.ToBase,m.FromEndUser,m.ToEndUser,m.ToOfficialNumber,m.ConditionOnMovement,m.ReferenceNumber,m.Reason,m.PerformedBy FROM dbo.ITEquipmentMovement m JOIN dbo.ITEquipmentAsset a ON a.AssetID=m.AssetID"+where+" AND (@start IS NULL OR m.MovementUtc>=@start) AND (@end IS NULL OR m.MovementUtc<DATEADD(day,1,@end)) ORDER BY m.MovementUtc DESC"; break;
  case "Repairs": sql="SELECT r.JobNumber,a.DepartmentSerialNo,a.Category,r.ReportedUtc,r.Defect,r.ActionTaken,r.G47Action,r.G47Recommendation,r.OutsideReference,r.Supplier,r.EstimatedCost,r.Status,r.CompletedUtc FROM dbo.ITEquipmentRepair r LEFT JOIN dbo.ITEquipmentAsset a ON a.AssetID=r.AssetID"+where+" AND (@start IS NULL OR r.ReportedUtc>=@start) AND (@end IS NULL OR r.ReportedUtc<DATEADD(day,1,@end)) ORDER BY r.ReportedUtc DESC"; break;
  case "Warranty": sql="SELECT DepartmentSerialNo,Category,Brand,Model,SerialNumber,PurchaseDate,WarrantyText,WarrantyExpiryDate,CurrentBase FROM dbo.ITEquipmentAsset a"+where+" AND (WarrantyText IS NOT NULL OR WarrantyExpiryDate IS NOT NULL) AND (@start IS NULL OR WarrantyExpiryDate>=@start) AND (@end IS NULL OR WarrantyExpiryDate<DATEADD(day,1,@end)) ORDER BY WarrantyExpiryDate,DepartmentSerialNo"; break;
  case "ExpiringWarranty": sql="SELECT DepartmentSerialNo,Category,Brand,Model,SerialNumber,WarrantyText,WarrantyExpiryDate,CurrentBase FROM dbo.ITEquipmentAsset a"+where+" AND WarrantyExpiryDate>=CONVERT(date,GETDATE()) AND WarrantyExpiryDate<DATEADD(day,61,CONVERT(date,GETDATE())) ORDER BY WarrantyExpiryDate,DepartmentSerialNo"; break;
  case "Disposal": sql="SELECT DepartmentSerialNo,Category,Brand,Model,CurrentBase,CurrentEndUser,CurrentCondition,Status FROM dbo.ITEquipmentAsset a"+where+" AND Status IN ('Condemned','Disposed') ORDER BY DepartmentSerialNo"; break;
  case "Value": sql="SELECT DepartmentSerialNo,Category,Brand,Model,PurchaseDate,PurchasedFrom,PurchaseDocument,PurchaseCost FROM dbo.ITEquipmentAsset a"+where+" ORDER BY PurchaseDate DESC"; break;
  case "Audit": sql="SELECT a.DepartmentSerialNo,a.Category,e.EventUtc,e.EventType,e.PerformedBy,e.Details FROM dbo.ITEquipmentAudit e LEFT JOIN dbo.ITEquipmentAsset a ON a.AssetID=e.AssetID"+where+" AND (@start IS NULL OR e.EventUtc>=@start) AND (@end IS NULL OR e.EventUtc<DATEADD(day,1,@end)) ORDER BY e.EventUtc DESC"; break;
  default: sql="SELECT DepartmentSerialNo,Category,EquipmentName,Brand,Model,SerialNumber,PurchaseDate,PurchaseCost,WarrantyText,WarrantyExpiryDate,LedgerNumber,CurrentDepartment,CurrentBase,CurrentEndUser,CurrentOfficialNumber,CurrentNic,CurrentCondition,Status FROM dbo.ITEquipmentAsset a"+where+" AND (@start IS NULL OR a.CreatedUtc>=@start) AND (@end IS NULL OR a.CreatedUtc<DATEADD(day,1,@end)) ORDER BY DepartmentSerialNo"; break;
 }
 return ITEquipmentService.Query(sql,cat,loc,like,dept,deptLike,ITEquipmentService.P("@start",SqlDbType.Date,start),ITEquipmentService.P("@end",SqlDbType.Date,end));
}
private void BindReport() { try { var data=ReportData(); results.DataSource=data; results.DataBind(); count.Text=data.Rows.Count.ToString()+" result(s)"; } catch(Exception ex) { message.Text=Server.HtmlEncode(ex.Message); } }
protected void Run_Click(object sender,EventArgs e) { BindReport(); }
protected void Export_Click(object sender,EventArgs e) {
 try { var data=ReportData(); var csv=new StringBuilder();
  for(int i=0;i<data.Columns.Count;i++){if(i>0) csv.Append(','); CsvCell(csv,data.Columns[i].ColumnName);} csv.AppendLine();
  foreach(DataRow row in data.Rows){for(int i=0;i<data.Columns.Count;i++){if(i>0) csv.Append(','); CsvCell(csv,Convert.ToString(row[i]));} csv.AppendLine();}
  Response.Clear(); Response.ContentType="text/csv"; Response.AddHeader("Content-Disposition","attachment; filename=IT_Equipment_"+report.SelectedValue+".csv");
  Response.ContentEncoding=Encoding.UTF8; Response.Write('\uFEFF'); Response.Write(csv.ToString()); Response.Flush(); Context.ApplicationInstance.CompleteRequest(); }
 catch(Exception ex) { message.Text=Server.HtmlEncode(ex.Message); }
}
private void CsvCell(StringBuilder b,string value){
 value=value??"";
 if(value.TrimStart().Length>0 && "=+-@".IndexOf(value.TrimStart()[0])>=0) value="'"+value;
 b.Append('"').Append(value.Replace("\"","\"\"")).Append('"');
}
</script>
<asp:Content ContentPlaceHolderID="head" runat="server"><link href="css/it-equipment.css" rel="stylesheet" /></asp:Content>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><div class="equipment-page">
 <div class="equipment-heading"><div><span class="kicker">IT Technology Department / IT Equipment Management</span><h1>Equipment Reports</h1><p>Searchable, print friendly SQL Server reports.</p></div></div>
 <asp:Label ID="message" runat="server" CssClass="equipment-message" />
 <section id="legacyPanel" runat="server" visible="false" class="equipment-panel equipment-print-report"><asp:Literal ID="legacyBody" runat="server" /><div class="equipment-actions"><button type="button" class="btn btn-primary" onclick="window.print()">Print / Save PDF</button></div></section>
 <section id="filtersSection" runat="server" class="equipment-panel"><h2>Report filters</h2><div class="equipment-fields equipment-filters">
  <label>Report<asp:DropDownList ID="report" runat="server"><asp:ListItem Value="Register">Complete register</asp:ListItem><asp:ListItem Value="ByCategory">By category</asp:ListItem><asp:ListItem Value="ByStation">By station</asp:ListItem><asp:ListItem Value="ByDepartment">By department</asp:ListItem><asp:ListItem Value="ByPersonnel">By personnel</asp:ListItem><asp:ListItem Value="Movements">Allocation, transfer and return history</asp:ListItem><asp:ListItem Value="Repairs">Repair and maintenance</asp:ListItem><asp:ListItem Value="Warranty">Warranty records</asp:ListItem><asp:ListItem Value="ExpiringWarranty">Warranty expiry within 60 days</asp:ListItem><asp:ListItem Value="Disposal">Condemnation and disposal</asp:ListItem><asp:ListItem Value="Value">Purchase and value</asp:ListItem><asp:ListItem Value="Audit">Audit history</asp:ListItem></asp:DropDownList></label>
  <label>Category<asp:DropDownList ID="category" runat="server"><asp:ListItem Value="">All</asp:ListItem><asp:ListItem>Desktop</asp:ListItem><asp:ListItem>Laptop</asp:ListItem><asp:ListItem>Printer</asp:ListItem><asp:ListItem>UPS</asp:ListItem><asp:ListItem>Monitor</asp:ListItem><asp:ListItem>Scanner</asp:ListItem><asp:ListItem>Tablet</asp:ListItem><asp:ListItem>Multimedia Projector</asp:ListItem><asp:ListItem>Other</asp:ListItem></asp:DropDownList></label>
  <label>Station or base<asp:TextBox ID="station" runat="server" /></label>
  <label>Department or unit<asp:TextBox ID="department" runat="server" /></label>
  <label>From date<asp:TextBox ID="fromDate" runat="server" TextMode="Date" /></label><label>To date<asp:TextBox ID="toDate" runat="server" TextMode="Date" /></label>
 </div><div class="equipment-actions"><asp:Button ID="run" runat="server" Text="Run report" CssClass="btn btn-primary" OnClick="Run_Click" /><asp:Button ID="export" runat="server" Text="Export Excel CSV" CssClass="btn btn-outline-primary" OnClick="Export_Click" /><button type="button" class="btn btn-outline-secondary" onclick="window.print()">Print / Save PDF</button></div>
 <p class="equipment-note">Original Access warranty values are free text. The expiry report uses dates entered for new or reviewed equipment.</p></section>
 <section id="resultsSection" runat="server" class="equipment-panel"><h2>Results <asp:Label ID="count" runat="server" /></h2><div class="equipment-scroll"><asp:GridView ID="results" runat="server" AutoGenerateColumns="true" CssClass="equipment-grid" EmptyDataText="No matching records." /></div></section>
</div></asp:Content>
