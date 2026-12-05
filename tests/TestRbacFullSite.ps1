$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path
$fixtureDir=[IO.Path]::GetFullPath((Join-Path $source 'RbacFullSiteTest'))
if(-not $fixtureDir.StartsWith($source+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe fixture path'}
if(Test-Path -LiteralPath $fixtureDir){throw 'A fixture directory already exists at the test path'}
$server=$null
try {
 New-Item -ItemType Directory -Path $fixtureDir|Out-Null
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender,EventArgs e){
 if(Request.QueryString["probe"]=="1") {Response.Write("Writes="+(Session["RbacWrites"]??0)+" Searches="+(Session["RbacSearches"]??0));return;}
 Session["NIC_Number"]=Request.QueryString["admin"]=="1"?"882403211v":"198724502559";
 Session["User_type"]=Request.QueryString["admin"]=="1"?"Admin":"User";
 Session["Login_ID"]=Session["NIC_Number"];
 Response.Write("Session ready");
}
</script>
'@ | Set-Content -LiteralPath (Join-Path $fixtureDir 'Home.aspx')
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void btnSearch_Click(object sender,EventArgs e){Session["RbacSearches"]=(int)(Session["RbacSearches"]??0)+1;}
protected void btnSave_Click(object sender,EventArgs e){Session["RbacWrites"]=(int)(Session["RbacWrites"]??0)+1;}
</script>
<form runat="server"><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/><asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"/><asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnSave_Click">Write</asp:LinkButton></form>
'@ | Set-Content -LiteralPath (Join-Path $fixtureDir 'Admin_Meeting.aspx')
 $server=Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' -ArgumentList @("/path:$source",'/port:13162','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 4
 $session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
 $base='http://localhost:13162'
 $null=Invoke-WebRequest "$base/RbacFullSiteTest/Home.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 $read=Invoke-WebRequest "$base/RbacFullSiteTest/Admin_Meeting.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($read.BaseResponse.ResponseUri.AbsolutePath -ne '/RbacFullSiteTest/Admin_Meeting.aspx'){throw 'Baseline read-only page was denied'}
 if($read.Content -notmatch 'btnSearch' -or $read.Content -match 'btnSave|LinkButton1'){throw 'Read-only action controls were not hidden correctly'}
 Write-Output 'Baseline read-only page shows Search and hides Save'
 $realRead=Invoke-WebRequest "$base/Admin_Meeting.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($realRead.BaseResponse.ResponseUri.AbsolutePath -ne '/Admin_Meeting.aspx' -or $realRead.Content -notmatch 'Logout'){
  throw 'Real read-only page did not retain the session navigation and logout'
 }
 Write-Output 'Real read-only page retains navigation and logout'
 $restricted=Invoke-WebRequest "$base/AuthorizedRecords.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($restricted.BaseResponse.ResponseUri.AbsolutePath -ne '/AccessDenied.aspx'){throw 'Restricted page was not denied'}
 $member=Invoke-WebRequest "$base/Member_Management.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($member.BaseResponse.ResponseUri.AbsolutePath -ne '/AccessDenied.aspx'){throw 'Member Management general access was not denied'}
 $quick=Invoke-WebRequest "$base/Member_Management.aspx?quick=activate" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($quick.Content -notmatch 'Quick Actions / Activate Account' -or $quick.Content -match 'Administrator Control Panel'){throw 'Quick activation isolation failed'}
 Write-Output 'Restricted pages denied; quick activation route isolated'
 $quickState=[regex]::Match($quick.Content,'name="__VIEWSTATE"[^>]*value="([^"]*)"').Groups[1].Value
 $quickGenerator=[regex]::Match($quick.Content,'name="__VIEWSTATEGENERATOR"[^>]*value="([^"]*)"').Groups[1].Value
 $quickValidation=[regex]::Match($quick.Content,'name="__EVENTVALIDATION"[^>]*value="([^"]*)"').Groups[1].Value
 $quickNicName=[regex]::Match($quick.Content,'name="([^"]*quickNic)"').Groups[1].Value
 $lookupName=[regex]::Match($quick.Content,'name="([^"]*btnLookupActivation)"').Groups[1].Value
 if(-not $quickState -or -not $quickNicName -or -not $lookupName){throw 'Quick activation form fields missing'}
 $quickBody=@{__VIEWSTATE=$quickState;__VIEWSTATEGENERATOR=$quickGenerator;__EVENTVALIDATION=$quickValidation}
 $quickBody[$quickNicName]='198822101045';$quickBody[$lookupName]='Check member'
 $blocked=Invoke-WebRequest "$base/Member_Management.aspx?quick=activate" -Method Post -Body $quickBody -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($blocked.Content -notmatch 'OUT OF STATION' -or $blocked.Content -notmatch 'disabled="disabled"'){throw 'OUT OF STATION activation was not disabled'}
 Write-Output 'OUT OF STATION member lookup disables activation'
 $viewstate=[regex]::Match($read.Content,'name="__VIEWSTATE"[^>]*value="([^"]*)"').Groups[1].Value
 $generator=[regex]::Match($read.Content,'name="__VIEWSTATEGENERATOR"[^>]*value="([^"]*)"').Groups[1].Value
 $validation=[regex]::Match($read.Content,'name="__EVENTVALIDATION"[^>]*value="([^"]*)"').Groups[1].Value
 if(-not $viewstate){throw 'Test page did not render ASP.NET viewstate'}
 $postBase=@{__VIEWSTATE=$viewstate;__VIEWSTATEGENERATOR=$generator;__EVENTVALIDATION=$validation}
 $searchBody=$postBase.Clone();$searchBody['btnSearch']='Search'
 $null=Invoke-WebRequest "$base/RbacFullSiteTest/Admin_Meeting.aspx" -Method Post -Body $searchBody -WebSession $session -UseBasicParsing -TimeoutSec 90
 $saveBody=$postBase.Clone();$saveBody['btnSave']='Save'
 $null=Invoke-WebRequest "$base/RbacFullSiteTest/Admin_Meeting.aspx" -Method Post -Body $saveBody -WebSession $session -UseBasicParsing -TimeoutSec 90
 $linkBody=$postBase.Clone();$linkBody['__EVENTTARGET']='LinkButton1'
 $null=Invoke-WebRequest "$base/RbacFullSiteTest/Admin_Meeting.aspx" -Method Post -Body $linkBody -WebSession $session -UseBasicParsing -TimeoutSec 90
 $probe=Invoke-WebRequest "$base/RbacFullSiteTest/Home.aspx?probe=1" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($probe.Content -notmatch 'Writes=0 Searches=1'){throw "Read-only POST enforcement failed: $($probe.Content)"}
 Write-Output 'Search postback executed; Save postback was blocked server-side'
 $null=Invoke-WebRequest "$base/RbacFullSiteTest/Home.aspx?admin=1" -WebSession $session -UseBasicParsing -TimeoutSec 90
 $admin=Invoke-WebRequest "$base/AuthorizedRecords.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($admin.BaseResponse.ResponseUri.AbsolutePath -ne '/AuthorizedRecords.aspx'){throw 'Admin role override did not grant page access'}
 $adminRead=Invoke-WebRequest "$base/RbacFullSiteTest/Admin_Meeting.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($adminRead.Content -notmatch 'btnSave'){throw 'Admin role override did not retain actions'}
 Write-Output 'Admin role override permits restricted page and action button'
 $protected=Invoke-WebRequest "$base/Member_Management.aspx?nic=882403211v" -WebSession $session -UseBasicParsing -TimeoutSec 90
 foreach($control in @('btnDeactivate','btnSuspend','btnDeleteUser','ddlUserType')){
  $tag=[regex]::Match($protected.Content,'<[^>]*id="[^"]*'+$control+'"[^>]*>')
  if(-not $tag.Success -or $tag.Value -notmatch 'disabled="disabled"|aspNetDisabled'){throw "Protected member control $control is not disabled: $($tag.Value)"}
 }
 Write-Output 'Protected Super Admin role and deactivation controls disabled'
 $homeResponse=Invoke-WebRequest "$base/Home.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 90
 $homeState=[regex]::Match($homeResponse.Content,'name="__VIEWSTATE"[^>]*value="([^"]*)"').Groups[1].Value
 $homeGenerator=[regex]::Match($homeResponse.Content,'name="__VIEWSTATEGENERATOR"[^>]*value="([^"]*)"').Groups[1].Value
 $homeValidation=[regex]::Match($homeResponse.Content,'name="__EVENTVALIDATION"[^>]*value="([^"]*)"').Groups[1].Value
 if(-not $homeState){throw 'Home did not render viewstate'}
 $homeBody=@{__VIEWSTATE=$homeState;__VIEWSTATEGENERATOR=$homeGenerator;__EVENTVALIDATION=$homeValidation}
 $homePost=Invoke-WebRequest "$base/Home.aspx" -Method Post -Body $homeBody -WebSession $session -UseBasicParsing -TimeoutSec 90
 if($homePost.BaseResponse.ResponseUri.AbsolutePath -ne '/Home.aspx' -or $homePost.Content -notmatch 'Internal Technology Platform'){
  throw 'Home postback failed or lost the banner'
 }
 Write-Output 'Real Home postback passed ViewState validation and retained the banner'
} finally {
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue}
 if(Test-Path -LiteralPath $fixtureDir){Remove-Item -LiteralPath $fixtureDir -Recurse -Force}
}
