$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path
$testRoot=(Resolve-Path 'tests').Path
$stage=[IO.Path]::GetFullPath((Join-Path $testRoot 'equipment-staging'))
if (-not $stage.StartsWith($testRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe staging path' }
if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Path $stage,(Join-Path $stage 'bin'),(Join-Path $stage 'css'),(Join-Path $stage 'bootstrap\css'),(Join-Path $stage 'bootstrap\js'),(Join-Path $stage 'datatables\css'),(Join-Path $stage 'datatables\js'),(Join-Path $stage 'fontawesome\css'),(Join-Path $stage 'imgs') -Force | Out-Null
foreach($name in @('Site1.Master','Web.config','AccessDenied.aspx','Home.aspx','IT_Equipment_Dashboard.aspx','IT_Equipment_Register.aspx','IT_Equipment_Movement.aspx','IT_Equipment_Repair.aspx','IT_Equipment_Reports.aspx','IT_Equipment_Import.aspx','IT_Equipment_Import_History.aspx')) { Copy-Item (Join-Path $source $name) (Join-Path $stage $name) }
foreach($name in @('home-dashboard.css','slcg-theme.css','it-equipment.css','CustomStyleSheet.css')) { Copy-Item (Join-Path $source "css\$name") (Join-Path $stage 'css') }
foreach($name in @('bootstrap\css\bootstrap.min.css','bootstrap\js\bootstrap.bundle.min.js','bootstrap\js\jquery.slim.min.js','bootstrap\js\sweetalert2@11.js','datatables\css\dataTables.dataTables.min.css','datatables\js\dataTables.min.js','fontawesome\css\all.css','imgs\slcg-crest.png')) { $destination=Join-Path $stage $name; Copy-Item (Join-Path $source $name) $destination }
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object Extension -in @('.dll','.pdb') | Copy-Item -Destination (Join-Path $stage 'bin')
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $stage 'bin\roslyn') -Recurse
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender,EventArgs e){ Session["NIC_Number"]="882403211v";Session["User_type"]="Admin";Session["Login_ID"]="882403211v";Session["Name_with_Initials"]="Equipment Test Admin";Response.Redirect(Request.QueryString["return"]??"Home.aspx"); }
</script>
'@ | Set-Content (Join-Path $stage 'FixtureSession.aspx')
$server=$null
try {
 $server=Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$stage",'/port:13155','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 3
 $session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
 foreach($page in @('IT_Equipment_Dashboard.aspx','IT_Equipment_Register.aspx','IT_Equipment_Movement.aspx','IT_Equipment_Repair.aspx','IT_Equipment_Reports.aspx','IT_Equipment_Import.aspx','IT_Equipment_Import_History.aspx')) {
  try {
   $response=Invoke-WebRequest "http://localhost:13155/FixtureSession.aspx?return=$page" -WebSession $session -UseBasicParsing
   if($response.BaseResponse.ResponseUri.AbsolutePath -ne "/$page") { throw "Redirected to $($response.BaseResponse.ResponseUri)" }
   if($response.Content -notmatch 'IT Equipment Management') { throw 'Equipment heading missing' }
   if($response.Content -notmatch 'Equipment Test Admin') { throw 'Session user header missing' }
   if($response.Content -notmatch 'IT_Equipment_Register.aspx') { throw 'Equipment navigation missing' }
   if($page -eq 'IT_Equipment_Reports.aspx') { $reportResponse=$response }
   Write-Output "$page rendered"
  } catch {
   if($_.Exception.Response){$reader=New-Object IO.StreamReader($_.Exception.Response.GetResponseStream());$body=$reader.ReadToEnd();$reader.Dispose();$match=[regex]::Match($body,'(?s)(Compiler Error Message|Parser Error Message|Exception Details).*?</span>'); throw "$page : $([regex]::Replace($match.Value,'<[^>]+>',' '))"}
   throw
  }
 }
 $post=@{}
 foreach($field in $reportResponse.InputFields){ if($field.name -like '__*'){$post[$field.name]=$field.value} }
 $post['ctl00$ContentPlaceHolder3$report']='Repairs'
 $post['ctl00$ContentPlaceHolder3$export']='Export Excel CSV'
 $csv=Invoke-WebRequest 'http://localhost:13155/IT_Equipment_Reports.aspx' -WebSession $session -UseBasicParsing -Method Post -Body $post
 if($csv.Headers['Content-Disposition'] -notmatch 'IT_Equipment_Repairs.csv' -or $csv.Content -notmatch 'JobNumber'){throw 'Report CSV export failed'}
 Write-Output 'Filtered repair report CSV exported'
 [xml]$appConfig=Get-Content (Join-Path $source 'Web.config')
 $entry=$appConfig.configuration.connectionStrings.add|Where-Object name -eq 'CGDash'
 $connection=New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
 $connection.Open()
 try{$command=$connection.CreateCommand();$command.CommandText='SELECT TOP 1 JobNumber FROM dbo.ITEquipmentRepair WHERE ReplacedItemsXml IS NOT NULL ORDER BY JobNumber';$sampleJob=[string]$command.ExecuteScalar()}finally{$connection.Dispose()}
 if([string]::IsNullOrWhiteSpace($sampleJob)){throw 'No imported replacement-item job available for report verification'}
 $jobUrl=[uri]::EscapeDataString($sampleJob)
 $repairPage=Invoke-WebRequest "http://localhost:13155/IT_Equipment_Repair.aspx?job=$jobUrl" -WebSession $session -UseBasicParsing
 if($repairPage.Content -notmatch 'Replacement items for selected job' -or $repairPage.Content -notmatch 'type=Technical'){throw 'Imported repair detail did not render'}
 foreach($type in @('Technical','G47','NAV190','176','RepairRequest')){
  $paper=Invoke-WebRequest "http://localhost:13155/IT_Equipment_Reports.aspx?job=$jobUrl&type=$type" -WebSession $session -UseBasicParsing
  if($paper.Content -notmatch [regex]::Escape($sampleJob) -or $paper.Content -notmatch 'Prepared by / date'){throw "$type repair report failed"}
  Write-Output "$type repair report rendered"
 }
} finally {
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue}
 if(Test-Path -LiteralPath $stage){Start-Sleep -Seconds 3; Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue}
}
