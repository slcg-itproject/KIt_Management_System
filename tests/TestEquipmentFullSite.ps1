$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path
$fixtureDir=[IO.Path]::GetFullPath((Join-Path $source 'EquipmentFullSiteTest'))
$fixture=[IO.Path]::GetFullPath((Join-Path $fixtureDir 'Home.aspx'))
if(-not $fixtureDir.StartsWith($source+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or -not $fixture.StartsWith($fixtureDir+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe fixture path'}
if(Test-Path -LiteralPath $fixtureDir){throw 'A fixture directory already exists at the test path'}
$server=$null
try{
 New-Item -ItemType Directory -Path $fixtureDir|Out-Null
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender,EventArgs e){
 Session["NIC_Number"]="882403211v";Session["User_type"]="Admin";
 Session["Login_ID"]="882403211v";Session["Name_with_Initials"]="Equipment Full Site Test";
 Response.Redirect("~/"+(Request.QueryString["return"]??"Home.aspx"));
}
</script>
'@ | Set-Content -LiteralPath $fixture
 $server=Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' -ArgumentList @("/path:$source",'/port:13161','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 4
 $session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
 foreach($page in @('Home.aspx','Member_Management.aspx','Permission_Management.aspx','IT_Equipment_Dashboard.aspx','IT_Equipment_Register.aspx','IT_Equipment_Movement.aspx','IT_Equipment_Repair.aspx','IT_Equipment_Reports.aspx','IT_Equipment_Import.aspx','IT_Equipment_Import_History.aspx')){
  try{
   $response=Invoke-WebRequest "http://localhost:13161/EquipmentFullSiteTest/Home.aspx?return=$page" -WebSession $session -UseBasicParsing -TimeoutSec 90
   if($response.BaseResponse.ResponseUri.AbsolutePath -ne "/$page"){throw "Redirected to $($response.BaseResponse.ResponseUri)"}
   if($response.Content -match "CS0433|Compiler Error Message|Server Error in '/' Application"){throw 'Runtime compilation error in page response'}
   if($response.Content -notmatch 'Equipment Full Site Test'){throw 'Session header did not render'}
   Write-Output "$page rendered from full project"
  }catch{
   if($_.Exception.Response){$reader=New-Object IO.StreamReader($_.Exception.Response.GetResponseStream());$body=$reader.ReadToEnd();$reader.Dispose();$match=[regex]::Match($body,'(?s)(Compiler Error Message|Parser Error Message|Exception Details).*?</span>');$detail=if($match.Success){[regex]::Replace($match.Value,'<[^>]+>',' ')}else{[regex]::Replace($body.Substring(0,[Math]::Min(1000,$body.Length)),'<[^>]+>',' ')};throw "$page HTTP $([int]$_.Exception.Response.StatusCode): $detail"}
   throw
  }
 }
 $quick=Invoke-WebRequest 'http://localhost:13161/Member_Management.aspx?quick=activate' -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($quick.Content -notmatch 'Quick Actions / Activate Account' -or $quick.Content -match 'Administrator Control Panel'){throw 'Quick activation mode did not isolate its controls'}
 Write-Output 'Quick activation mode rendered without administrator controls'
}finally{
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue}
 if(Test-Path -LiteralPath $fixtureDir){Remove-Item -LiteralPath $fixtureDir -Recurse -Force}
}
