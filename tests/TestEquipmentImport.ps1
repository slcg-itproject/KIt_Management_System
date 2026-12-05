param([switch]$Apply,[switch]$Qa,[string]$AccessPath='D:\ONGOING\CG_Dashboard\IT Equipment Management System For Many Users.accdb',[switch]$ExpectFailure)
$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path
$testRoot=(Resolve-Path 'tests').Path
$stage=[IO.Path]::GetFullPath((Join-Path $testRoot 'equipment-import-staging'))
if(-not $stage.StartsWith($testRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe staging path'}
if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force}
New-Item -ItemType Directory -Path $stage,(Join-Path $stage 'bin') -Force | Out-Null
Copy-Item (Join-Path $source 'Web.config') (Join-Path $stage 'Web.config')
if($Qa){[xml]$config=Get-Content (Join-Path $stage 'Web.config');$entry=$config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash';$builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString);$builder['Initial Catalog']='CG_Dashboard_EquipmentQA';$entry.connectionString=$builder.ConnectionString;$config.Save((Join-Path $stage 'Web.config'))}
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object Extension -in @('.dll','.pdb') | Copy-Item -Destination (Join-Path $stage 'bin')
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $stage 'bin\roslyn') -Recurse
$fixture=@'
<%@ Page Language="C#" %>
<%@ Import Namespace="CG_Dashboard" %>
<script runat="server">
protected void Page_Load(object sender,EventArgs e){
 try {
 Session["NIC_Number"]="882403211v"; Session["User_type"]="Admin"; Session["Login_ID"]="882403211v";
 string path="__ACCESS_PATH__";
 var preview=ITEquipmentImportService.Preview(path);
 Response.Write("Examined="+preview.Examined+" New="+preview.NewRecords+" Changed="+preview.ChangedRecords+" Unchanged="+preview.UnchangedRecords+" Invalid="+preview.InvalidRecords+"\n");
 foreach(var issue in preview.Issues) Response.Write(Server.HtmlEncode(issue)+"\n");
 if(Request.QueryString["apply"]=="1"){
  long batch=ITEquipmentImportService.Import(path,System.IO.Path.GetFileName(path),new System.IO.FileInfo(path).Length);
  Response.Write("Batch="+batch);
 }
 } catch(Exception error) { Response.Write("ERROR "+Server.HtmlEncode(error.GetType().FullName+": "+error.Message)); }
}
</script>
'@
$fixture.Replace('__ACCESS_PATH__',$AccessPath.Replace('\','\\')) | Set-Content (Join-Path $stage 'ImportFixture.aspx')
$server=$null
try{
 $server=Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' -ArgumentList @("/path:$stage",'/port:13156','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 3
 $url='http://localhost:13156/ImportFixture.aspx'
 if($Apply){$url+='?apply=1'}
 try{$response=Invoke-WebRequest $url -UseBasicParsing -TimeoutSec 600; if($response.Content -notmatch 'Examined='){throw "Import fixture did not render: $($response.Content.Substring(0,[Math]::Min(500,$response.Content.Length)))"};if($ExpectFailure -and $response.Content -notmatch 'ERROR'){throw "Expected import failure did not occur: $($response.Content.Substring(0,[Math]::Min(500,$response.Content.Length)))"};if(-not $ExpectFailure -and $response.Content -match 'ERROR'){throw $response.Content};Write-Output $response.Content}
 catch{if($_.Exception.Response){$reader=New-Object IO.StreamReader($_.Exception.Response.GetResponseStream());$body=$reader.ReadToEnd();$reader.Dispose();$match=[regex]::Match($body,'(?s)(Compiler Error Message|Parser Error Message|Exception Details).*?</span>');$detail=if($match.Success){[regex]::Replace($match.Value,'<[^>]+>',' ')}else{[regex]::Replace($body.Substring(0,[Math]::Min(1500,$body.Length)),'<[^>]+>',' ')};throw "HTTP $([int]$_.Exception.Response.StatusCode): $detail"}throw}
}finally{
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue}
 Start-Sleep -Seconds 3
 if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue}
}
