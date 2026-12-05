$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path;$testRoot=(Resolve-Path 'tests').Path
$stage=[IO.Path]::GetFullPath((Join-Path $testRoot 'equipment-operations-staging'))
if(-not $stage.StartsWith($testRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe staging path'}
if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force}
New-Item -ItemType Directory -Path $stage,(Join-Path $stage 'bin') -Force | Out-Null
Copy-Item (Join-Path $source 'Web.config') (Join-Path $stage 'Web.config')
[xml]$config=Get-Content (Join-Path $stage 'Web.config')
$entry=$config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash'
$builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
$builder['Initial Catalog']='CG_Dashboard_EquipmentQA';$entry.connectionString=$builder.ConnectionString
$config.Save((Join-Path $stage 'Web.config'))
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object Extension -in @('.dll','.pdb') | Copy-Item -Destination (Join-Path $stage 'bin')
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $stage 'bin\roslyn') -Recurse
@'
<%@ Page Language="C#" %><%@ Import Namespace="CG_Dashboard" %><%@ Import Namespace="System.Data" %>
<script runat="server">
protected void Page_Load(object sender,EventArgs e){
 try{
  Session["NIC_Number"]="882403211v";Session["User_type"]="Admin";Session["Login_ID"]="882403211v";
  string serial="QA-EQUIPMENT-"+Guid.NewGuid().ToString("N").Substring(0,8);
  string jobNumber="QA-JOB-"+Guid.NewGuid().ToString("N").Substring(0,8);
  if(!ITEquipmentService.CanAct("IT_Equipment_Register.aspx")) throw new Exception("Admin action permission failed");
  ITEquipmentService.SaveAsset(0,serial,"Desktop","Test desktop","SLCG QA","Model A","QA-SERIAL-1",DateTime.Today,12345m,"12 months","QA only","<manualSpecifications><description>QA</description></manualSpecifications>","IT QA",DateTime.Today.AddDays(30),"QA Supplier","QA Invoice");
  var asset=ITEquipmentService.Query("SELECT AssetID,Status FROM dbo.ITEquipmentAsset WHERE DepartmentSerialNo=@serial",ITEquipmentService.P("@serial",SqlDbType.NVarChar,serial,100));
  int id=Convert.ToInt32(asset.Rows[0]["AssetID"]);Response.Write("Registered="+id+"\n");
  ITEquipmentService.SaveAsset(id,serial,"Desktop","Test desktop","SLCG QA Updated","Model A","QA-SERIAL-1",DateTime.Today,12345m,"12 months","QA update","<manualSpecifications><description>QA</description></manualSpecifications>","IT QA",DateTime.Today.AddDays(30),"QA Supplier","QA Invoice");
  asset=ITEquipmentService.Asset(id);if(Convert.ToString(asset.Rows[0]["Brand"])!="SLCG QA Updated" || Convert.ToString(asset.Rows[0]["PurchasedFrom"])!="QA Supplier" || Convert.ToDateTime(asset.Rows[0]["WarrantyExpiryDate"]).Date!=DateTime.Today.AddDays(30)) throw new Exception("Update failed");Response.Write("Update and warranty passed\n");
  ITEquipmentService.Move(id,"Allocation","CG HQ","QA Officer","QA-001","QA-NIC","Working","QA allocation","QA-REF-1","IT Officer","QA Officer","IT QA");
  ITEquipmentService.Move(id,"Transfer","SLCG Waruna","QA Sailor","QA-002","QA-NIC-2","Working","QA transfer","QA-REF-2","IT Officer","QA Sailor","Operations QA");
  ITEquipmentService.Move(id,"Return",null,null,null,null,"Working","QA return","QA-REF-3","QA Sailor","IT Officer");
  var moves=ITEquipmentService.Query("SELECT COUNT(*) AS Total FROM dbo.ITEquipmentMovement WHERE AssetID=@id",ITEquipmentService.P("@id",SqlDbType.Int,id));
  if(Convert.ToInt32(moves.Rows[0][0])!=3) throw new Exception("Movement history missing"); Response.Write("Allocation, transfer, return passed\n");
  ITEquipmentService.SaveRepair(id,jobNumber,DateTime.Today,"QA fault","Inspected","QA supplier",100m,"Open");
  ITEquipmentService.SaveRepair(id,jobNumber,DateTime.Today,"QA fault","Repaired","QA supplier",100m,"Completed");
  asset=ITEquipmentService.Asset(id);if(Convert.ToString(asset.Rows[0]["Status"])!="Available")throw new Exception("Repair completion status wrong");Response.Write("Repair and completion passed\n");
  ITEquipmentService.SaveReplacementItem(jobNumber,1,"SSD","QA Brand","1TB","QA-SSD-1","1","Installed");
  ITEquipmentService.SaveReplacementItem(jobNumber,2,"RAM","QA Brand","16GB","QA-RAM-1","2","Upgraded");
  ITEquipmentService.SaveReplacementItem(jobNumber,1,"SSD","QA Brand","2TB","QA-SSD-1","1","Installed");
  var parts=ITEquipmentService.ReplacementItems(jobNumber);
  if(parts.Rows.Count!=2 || Convert.ToString(parts.Rows[0]["Model or pattern"])!="2TB" || Convert.ToString(parts.Rows[1]["Item"])!="RAM")throw new Exception("Replacement item slots were not preserved");
  Response.Write("Replacement item slots passed\n");
  ITEquipmentService.Move(id,"Disposal",null,null,null,null,"Condemned","QA disposal","QA-APPROVAL","IT Administrator","Stores");
  asset=ITEquipmentService.Asset(id);if(Convert.ToString(asset.Rows[0]["Status"])!="Disposed")throw new Exception("Disposal status wrong");Response.Write("Disposal passed\n");
  Session["NIC_Number"]="NOT-A-REAL-ACCOUNT";Session["User_type"]="User";Session["Login_ID"]="QA-NO-ACCESS";
  if(ITEquipmentService.CanAct("IT_Equipment_Register.aspx") || ITEquipmentService.CanImport()) throw new Exception("Unauthorized user received actions");
  try{ITEquipmentService.SaveAsset(0,"BAD","Desktop",null,null,null,null,null,null,null,null,null);throw new Exception("Unauthorized save succeeded");}
  catch(UnauthorizedAccessException){Response.Write("Unauthorized action blocked\n");}
  try{ITEquipmentService.SaveReplacementItem(jobNumber,3,"BAD",null,null,null,null,null);throw new Exception("Unauthorized replacement item save succeeded");}
  catch(UnauthorizedAccessException){Response.Write("Unauthorized replacement item blocked\n");}
 }catch(Exception error){Response.Write("ERROR "+Server.HtmlEncode(error.GetType().Name+": "+error.Message));}
}
</script>
'@ | Set-Content (Join-Path $stage 'FixtureOps.aspx')
$server=$null
try{
 $server=Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' -ArgumentList @("/path:$stage",'/port:13158','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 3
 $response=Invoke-WebRequest 'http://localhost:13158/FixtureOps.aspx' -UseBasicParsing -TimeoutSec 180
 if($response.Content -match 'ERROR'){throw $response.Content}
 if($response.Content -notmatch 'Unauthorized action blocked'){throw 'Operation test incomplete'}
 Write-Output $response.Content
}finally{
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue}
 Start-Sleep -Seconds 3
 if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue}
}
