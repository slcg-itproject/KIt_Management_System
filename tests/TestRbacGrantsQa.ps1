$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path
$testRoot=(Resolve-Path 'tests').Path
$stage=[IO.Path]::GetFullPath((Join-Path $testRoot 'rbac-grants-staging'))
if(-not $stage.StartsWith($testRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe staging path'}
if(Test-Path -LiteralPath $stage){throw 'QA staging path already exists'}
$nic='198724502559'
$marker='RBAC_QA_TEST_'+[guid]::NewGuid().ToString('N')
$pages=@('/AuthorizedRecords.aspx','/Bar_Reports.aspx?bar=Officers','/Admin_Meeting.aspx')
$server=$null;$connection=$null
try {
 New-Item -ItemType Directory -Path $stage,(Join-Path $stage 'bin')|Out-Null
 Copy-Item (Join-Path $source 'Web.config') (Join-Path $stage 'Web.config')
 [xml]$config=Get-Content (Join-Path $stage 'Web.config')
 $entry=$config.configuration.connectionStrings.add|Where-Object name -eq 'CGDash'
 $builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
 $builder['Initial Catalog']='CG_Dashboard_EquipmentQA'
 $entry.connectionString=$builder.ConnectionString
 $config.Save((Join-Path $stage 'Web.config'))
 Get-ChildItem (Join-Path $source 'bin') -File|Where-Object Extension -in @('.dll','.pdb')|Copy-Item -Destination (Join-Path $stage 'bin')
 Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $stage 'bin\roslyn') -Recurse
 Copy-Item (Join-Path $source 'Global.asax') (Join-Path $stage 'Global.asax')
@'
<%@ Page Language="C#" %><%@ Import Namespace="CG_Dashboard" %>
<script runat="server">
protected void Page_Load(object sender,EventArgs e){
 Session["NIC_Number"]="198724502559";Session["User_type"]="User";Session["Login_ID"]="198724502559";
 AccessControlService.InvalidateCurrentSession();
 var url=Request.QueryString["page"];
 Response.Write("Access="+AccessControlService.HasAccess(url)+" Actions="+AccessControlService.HasActions(url));
}
</script>
'@ | Set-Content (Join-Path $stage 'Home.aspx')
 $connection=New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
 $connection.Open()
 $check=$connection.CreateCommand()
 $check.CommandText='SELECT COUNT(*) FROM dbo.UserPagePermissions WHERE NIC_Number=@nic AND PageUrl IN (@a,@b,@c)'
 $null=$check.Parameters.AddWithValue('@nic',$nic)
 $null=$check.Parameters.AddWithValue('@a',$pages[0]);$null=$check.Parameters.AddWithValue('@b',$pages[1]);$null=$check.Parameters.AddWithValue('@c',$pages[2])
 if([int]$check.ExecuteScalar() -ne 0){throw 'QA fixture user already has permission rows for the test pages'}
 $server=Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' -ArgumentList @("/path:$stage",'/port:13163','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 4
 function Check([string]$page,[string]$expected){
  $encoded=[uri]::EscapeDataString($page)
  $response=Invoke-WebRequest "http://localhost:13163/Home.aspx?page=$encoded" -UseBasicParsing -TimeoutSec 90
  if($response.Content -notmatch [regex]::Escape($expected)){throw "$page expected $expected but received $($response.Content)"}
 }
 function SetGrant([string]$page,[bool]$access,[bool]$actions){
  $command=$connection.CreateCommand()
  $command.CommandText=@'
IF EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number=@nic AND PageUrl=@url AND CreatedBy=@marker)
 UPDATE dbo.UserPagePermissions SET AllowAccess=@access,AllowActions=@actions WHERE NIC_Number=@nic AND PageUrl=@url AND CreatedBy=@marker
ELSE
 INSERT INTO dbo.UserPagePermissions(NIC_Number,PageUrl,AllowAccess,AllowActions,CreatedBy,CreatedDate)
 VALUES(@nic,@url,@access,@actions,@marker,GETDATE())
'@
  $null=$command.Parameters.AddWithValue('@nic',$nic);$null=$command.Parameters.AddWithValue('@url',$page)
  $null=$command.Parameters.AddWithValue('@access',$access);$null=$command.Parameters.AddWithValue('@actions',$actions)
  $null=$command.Parameters.AddWithValue('@marker',$marker)
  $null=$command.ExecuteNonQuery()
 }
 Check '/Admin_Meeting.aspx' 'Access=True Actions=False'
 Check '/AuthorizedRecords.aspx' 'Access=False Actions=False'
 SetGrant '/AuthorizedRecords.aspx' $true $false
 Check '/AuthorizedRecords.aspx' 'Access=True Actions=False'
 SetGrant '/AuthorizedRecords.aspx' $true $true
 Check '/AuthorizedRecords.aspx' 'Access=True Actions=True'
 SetGrant '/AuthorizedRecords.aspx' $false $false
 Check '/AuthorizedRecords.aspx' 'Access=False Actions=False'
 SetGrant '/Admin_Meeting.aspx' $false $true
 Check '/Admin_Meeting.aspx' 'Access=False Actions=False'
 SetGrant '/Bar_Reports.aspx?bar=Officers' $true $true
 Check '/Bar_Reports.aspx?bar=Officers' 'Access=True Actions=True'
 Check '/Bar_Reports.aspx?bar=SeniorSailors' 'Access=False Actions=False'
 Write-Output 'QA grants, revocation, invalid combination, baseline override and bar URL separation passed'
} finally {
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue;Wait-Process -Id $server.Id -Timeout 10 -ErrorAction SilentlyContinue}
 if($connection -and $connection.State -eq 'Open'){
  $cleanup=$connection.CreateCommand()
  $cleanup.CommandText='DELETE FROM dbo.UserPagePermissions WHERE NIC_Number=@nic AND CreatedBy=@marker AND PageUrl IN (@a,@b,@c)'
  $null=$cleanup.Parameters.AddWithValue('@nic',$nic);$null=$cleanup.Parameters.AddWithValue('@marker',$marker)
  $null=$cleanup.Parameters.AddWithValue('@a',$pages[0]);$null=$cleanup.Parameters.AddWithValue('@b',$pages[1]);$null=$cleanup.Parameters.AddWithValue('@c',$pages[2])
  $null=$cleanup.ExecuteNonQuery()
  $connection.Dispose()
 }
 for($attempt=0;$attempt -lt 10 -and (Test-Path -LiteralPath $stage);$attempt++){
  try{Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction Stop}catch{Start-Sleep -Seconds 1}
 }
 if(Test-Path -LiteralPath $stage){Write-Warning 'IIS Express still holds a copied compiler DLL; remove tests\rbac-grants-staging after this PowerShell process exits.'}
}
