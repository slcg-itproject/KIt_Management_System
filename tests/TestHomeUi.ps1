$ErrorActionPreference = 'Stop'
$source = (Resolve-Path 'CG_Dashboard').Path
$site = Join-Path (Resolve-Path 'tests').Path 'home-staging'
foreach ($folder in @($site,(Join-Path $site 'bin'),(Join-Path $site 'css'),(Join-Path $site 'js'),(Join-Path $site 'imgs'),(Join-Path $site 'icons'))) { New-Item -ItemType Directory -Path $folder -Force | Out-Null }
foreach ($file in @('Home.aspx','Site1.Master','Web.config','AccessDenied.aspx','UserLogin.aspx')) { Copy-Item (Join-Path $source $file) (Join-Path $site $file) -Force }
Copy-Item (Join-Path $source 'StandaloneSessionHeader.ascx') (Join-Path $site 'StandaloneSessionHeader.ascx') -Force
foreach ($file in @('home-dashboard.css','user-login.css','slcg-theme.css')) { Copy-Item (Join-Path $source "css\$file") (Join-Path $site 'css') -Force }
foreach ($file in @('home-dashboard.js','user-login.js')) { Copy-Item (Join-Path $source "js\$file") (Join-Path $site 'js') -Force }
foreach ($file in @('banner.png','slcg-crest.png')) { Copy-Item (Join-Path $source "imgs\$file") (Join-Path $site 'imgs') -Force }
Get-ChildItem (Join-Path $source 'icons') -Filter '*.svg' | Copy-Item -Destination (Join-Path $site 'icons') -Force
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object Extension -in @('.dll','.pdb') | Copy-Item -Destination (Join-Path $site 'bin') -Force
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $site 'bin\roslyn') -Recurse -Force
[xml]$config = Get-Content (Join-Path $site 'Web.config')
foreach ($entry in $config.configuration.connectionStrings.add) {
    $database = switch ($entry.name) { 'CGDash' { 'CG_Dashboard' } 'CGHRMS' { 'SLCG_HRMS' } 'OfficersBar' { 'OfficersBarDB' } 'SeniorSailorsBar' { 'SeniorSailorsBarDB' } default { $null } }
    if ($database) { $entry.connectionString = "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False" }
}
$config.Save((Join-Path $site 'Web.config'))
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e) {
    string account = Request.QueryString["user"];
    if (account != "TEST-NO" && account != "TEST-APP" && account != "TEST-OTHER" && account != "882403211v")
        throw new InvalidOperationException("Unknown test account");
    Session["NIC_Number"] = account == "TEST-NO" ? null : account;
    Session["User_type"] = account == "882403211v" ? "Admin" : "User";
    Session["Login_ID"] = account;
    Session["Name_with_Initials"] = account == "882403211v" ? "SLCG Administrator" : "Fixture Member";
    if (Request.QueryString["return"] == "1") { Response.Redirect("Home.aspx"); return; }
    Response.Write("Fixture session ready");
}
</script>
'@ | Set-Content (Join-Path $site 'FixtureSession.aspx')
@'
<%@ Page Language="C#" %>
<%@ Register Src="~/StandaloneSessionHeader.ascx" TagPrefix="slcg" TagName="SessionHeader" %>
<html><head><title>Session header fixture</title></head><body><form runat="server"><slcg:SessionHeader runat="server" ID="SessionHeader" /></form></body></html>
'@ | Set-Content (Join-Path $site 'SessionHeaderFixture.aspx')

function Get-Page($session, $path) {
    try { return Invoke-WebRequest "http://localhost:13078/$path" -WebSession $session -UseBasicParsing }
    catch {
        if ($_.Exception.Response) {
            $reader = New-Object IO.StreamReader($_.Exception.Response.GetResponseStream())
            $body = $reader.ReadToEnd(); $reader.Dispose()
            $match = [regex]::Match($body,'(?s)(Parser Error Message|Exception Details).*?</span>')
            throw "HTTP $([int]$_.Exception.Response.StatusCode) $path $([regex]::Replace($match.Value,'<[^>]+>',' '))"
        }
        throw
    }
}
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site",'/port:13078','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 3
    foreach ($user in @('TEST-NO','TEST-APP','TEST-OTHER','882403211v')) {
        $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        Get-Page $session "FixtureSession.aspx?user=$user" | Out-Null
        $page = Get-Page $session 'Home.aspx'
        $html = $page.Content
        if ($user -eq 'TEST-NO') {
            if ($page.BaseResponse.ResponseUri.AbsolutePath -ne '/UserLogin.aspx') { throw 'Unauthenticated Home access was not redirected to login.' }
            Write-Output 'Unauthenticated Home access redirected to login.'
            continue
        }
        if ($page.BaseResponse.ResponseUri.AbsolutePath -ne '/Home.aspx') { throw "$user Home redirect mismatch: $($page.BaseResponse.ResponseUri.AbsolutePath)" }
        if ($html -notmatch 'Internal Technology Platform' -or $html -notmatch 'Daily operational reports' -or $html -notmatch 'id="sidebar-wrapper"') { throw "$user Home controls missing" }
        if ($html -match 'bootstrap/css|fontawesome/css|datatables/css|jquery.slim|bootstrap.bundle') { throw "$user Home loaded framework assets" }
        if ($user -eq '882403211v' -and ($html -notmatch 'SLCG Administrator' -or $html -notmatch 'Permission_Management.aspx')) { throw 'Super administrator navigation or profile missing' }
        if ($user -eq 'TEST-OTHER' -and $html -match 'Permission_Management.aspx') { throw 'Ordinary view-only user saw Permission Management.' }
        if ($user -eq 'TEST-OTHER' -and $html -match 'Member_Management.aspx') { throw 'Ordinary view-only user saw Member Management.' }
        if ($html -notmatch 'href="Inbox.aspx"') { throw "$user Inbox link missing" }
        if ($html -notmatch 'id="userInfoPanel"' -or $html -notmatch 'Name with Initials') { throw "$user session details missing from Home header" }
        $standalone = Get-Page $session 'SessionHeaderFixture.aspx'
        if ($standalone.Content -notmatch 'Fixture Member|SLCG Administrator' -or $standalone.Content -notmatch 'Logout') { throw "$user standalone session header missing" }
        Write-Output "$user Home.aspx parsed, themed, and permission menu rendered"
    }
    foreach ($asset in @('css/home-dashboard.css','css/slcg-theme.css','js/home-dashboard.js','imgs/banner.png','imgs/slcg-crest.png','icons/menu.svg','icons/inbox.svg')) {
        if ((Get-Page $session $asset).StatusCode -ne 200) { throw "Local Home asset failed: $asset" }
    }
    Write-Output 'Local dashboard assets loaded.'
    $calendarEvent = [regex]::Match([System.Net.WebUtility]::HtmlDecode($html), "__doPostBack\('([^']*Calendar1)','([^']+)'\)")
    if (-not $calendarEvent.Success) { throw 'Calendar date links are missing.' }
    $calendarFields = @{'__EVENTTARGET'=$calendarEvent.Groups[1].Value;'__EVENTARGUMENT'=$calendarEvent.Groups[2].Value}
    foreach ($name in @('__VIEWSTATE','__VIEWSTATEGENERATOR','__EVENTVALIDATION')) {
        $value = [regex]::Match($html, '<input[^>]*name="' + $name + '"[^>]*value="([^"]*)"').Groups[1].Value
        if ($value) { $calendarFields[$name] = [System.Net.WebUtility]::HtmlDecode($value) }
    }
    $calendarResult = Invoke-WebRequest 'http://localhost:13078/Home.aspx' -Method Post -Body $calendarFields -WebSession $session -UseBasicParsing
    if ($calendarResult.BaseResponse.ResponseUri.AbsolutePath -ne '/Home.aspx' -or $calendarResult.Content -notmatch 'Daily operational reports') { throw 'Calendar selection postback failed.' }
    Write-Output 'Existing calendar date-selection postback returned the dashboard.'
    $html = $calendarResult.Content
    $logoutTarget = [regex]::Match([System.Net.WebUtility]::HtmlDecode($html), "__doPostBack\('([^']*homeLogout)',''\)").Groups[1].Value
    if (-not $logoutTarget) { throw 'Existing logout event was not available in the profile menu.' }
    $fields = @{'__EVENTTARGET'=$logoutTarget;'__EVENTARGUMENT'=''}
    foreach ($name in @('__VIEWSTATE','__VIEWSTATEGENERATOR','__EVENTVALIDATION')) {
        $value = [regex]::Match($html, '<input[^>]*name="' + $name + '"[^>]*value="([^"]*)"').Groups[1].Value
        if ($value) { $fields[$name] = [System.Net.WebUtility]::HtmlDecode($value) }
    }
    $afterLogout = Invoke-WebRequest 'http://localhost:13078/Home.aspx' -Method Post -Body $fields -WebSession $session -UseBasicParsing
    if ($afterLogout.BaseResponse.ResponseUri.AbsolutePath -ne '/UserLogin.aspx') { throw 'Logout did not clear the session and return to login.' }
    Write-Output 'Profile sign-out reused the existing logout handler and cleared the session.'
} finally { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
