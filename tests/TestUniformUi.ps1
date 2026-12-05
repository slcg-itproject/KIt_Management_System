$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Web
$testRoot = (Resolve-Path 'tests').Path
$source = (Resolve-Path 'CG_Dashboard').Path
$stage = [IO.Path]::GetFullPath((Join-Path $testRoot 'uniform-ui-staging'))
if (-not $stage.StartsWith($testRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe staging path' }
if (Test-Path -LiteralPath $stage) { throw 'Uniform UI staging already exists' }
$server = $null
try {
    New-Item -ItemType Directory -Path $stage, (Join-Path $stage 'bin') | Out-Null
    Copy-Item (Join-Path $source 'Web.config'), (Join-Path $source 'Global.asax'), (Join-Path $source 'Site1.Master') $stage
    Copy-Item (Join-Path $source 'bin\*') (Join-Path $stage 'bin') -Recurse
    foreach ($page in @('Uniform_Handover','Uniform_Return','Uniform_Handover_Approval',
                       'Uniform_Handover_Inspection','Uniform_Reusable_Stock','Uniform_Destroyed_Items',
                       'Uniform_Issue_History','Uniform_Handover_Report')) {
        Copy-Item (Join-Path $source ($page + '.aspx')) $stage
    }
    Copy-Item (Join-Path $source 'SLCG_PersonalRegister.aspx') $stage
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e) {
    if (Request.QueryString["nic"] != null) {
        Session["NIC_Number"] = Request.QueryString["nic"];
        Session["Login_ID"] = Request.QueryString["nic"];
        Session["User_type"] = Request.QueryString["nic"] == "882403211v" ? "Admin" : "User";
        CG_Dashboard.AccessControlService.InvalidateCurrentSession();
    }
    Response.Write("Local UI session ready");
}
</script>
'@ | Set-Content (Join-Path $stage 'UserLogin.aspx')
    '<%@ Page Language="C#" %>Access denied' | Set-Content (Join-Path $stage 'AccessDenied.aspx')
    $server = Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' `
        -ArgumentList @("/path:$stage", '/port:13171', '/systray:false') -WindowStyle Hidden -PassThru
    Start-Sleep -Seconds 4
    $base = 'http://localhost:13171'
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $null = Invoke-WebRequest "$base/UserLogin.aspx?nic=198724502559" -WebSession $session -UseBasicParsing -TimeoutSec 30
    $handover = Invoke-WebRequest "$base/Uniform_Handover.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 30
    if ($handover.BaseResponse.ResponseUri.AbsolutePath -ne '/Uniform_Handover.aspx' -or
        $handover.Content -notmatch 'My Uniform Handover / Return') { throw 'User handover UI did not render' }
    if ($handover.Content -notmatch 'href="Uniform_Handover.aspx"' -or
        $handover.Content -match 'href="Uniform_Handover_Inspection.aspx"') {
        throw 'User navigation did not show self service or exposed the inspection link'
    }
    $return = Invoke-WebRequest "$base/Uniform_Return.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 30
    if ($return.BaseResponse.ResponseUri.AbsolutePath -ne '/Uniform_Handover.aspx') { throw 'Return alias did not open handover UI' }
    $null = Invoke-WebRequest "$base/UserLogin.aspx?nic=882403211v" -WebSession $session -UseBasicParsing -TimeoutSec 30
    foreach ($page in @('Uniform_Handover_Approval','Uniform_Handover_Inspection',
                       'Uniform_Reusable_Stock','Uniform_Destroyed_Items','Uniform_Issue_History',
                       'Uniform_Handover_Report')) {
        $response = Invoke-WebRequest ($base + '/' + $page + '.aspx') -WebSession $session -UseBasicParsing -TimeoutSec 30
        if ($response.BaseResponse.ResponseUri.AbsolutePath -ne '/' + $page + '.aspx' -or
            $response.Content -match 'Server Error in') { throw "$page did not render" }
    }
    $register = Invoke-WebRequest "$base/SLCG_PersonalRegister.aspx" -WebSession $session -UseBasicParsing -TimeoutSec 30
    $searchName = [regex]::Match($register.Content, 'name="([^"]*ddlSearchType)"').Groups[1].Value
    $viewState = [regex]::Match($register.Content, 'name="__VIEWSTATE"[^>]*value="([^"]*)"').Groups[1].Value
    $generator = [regex]::Match($register.Content, 'name="__VIEWSTATEGENERATOR"[^>]*value="([^"]*)"').Groups[1].Value
    $validation = [regex]::Match($register.Content, 'name="__EVENTVALIDATION"[^>]*value="([^"]*)"').Groups[1].Value
    if (-not $searchName -or -not $viewState) { throw 'Personal Register search form did not render' }
    $selectBody = @{__VIEWSTATE=$viewState;__VIEWSTATEGENERATOR=$generator;__EVENTVALIDATION=$validation;
                    __EVENTTARGET=$searchName;__EVENTARGUMENT=''}
    $selectBody[$searchName] = 'SLCG'
    $register = Invoke-WebRequest "$base/SLCG_PersonalRegister.aspx" -Method Post -Body $selectBody `
        -WebSession $session -UseBasicParsing -TimeoutSec 30
    foreach ($type in @('SCGNR','SCGN','SCGNV','OCGN','OCGNV','SCGNN')) {
        if ($register.Content -notmatch ('value="' + $type + '"')) { throw "SLCG type $type missing from dropdown" }
    }
    if ($register.Content -match 'value="EE 112455"') { throw 'Excluded SLCG type appeared in dropdown' }
    [xml]$liveConfig = Get-Content (Join-Path $stage 'Web.config')
    $dashString = ($liveConfig.configuration.connectionStrings.add | Where-Object name -eq 'CGDash').connectionString
    $hrmsString = ($liveConfig.configuration.connectionStrings.add | Where-Object name -eq 'CGHRMS').connectionString
    $dashConnection = New-Object System.Data.SqlClient.SqlConnection($dashString)
    $hrmsConnection = New-Object System.Data.SqlClient.SqlConnection($hrmsString)
    try {
        $dashConnection.Open(); $hrmsConnection.Open()
        $cmd = $dashConnection.CreateCommand()
        $cmd.CommandText = @'
SELECT TOP 1 c.NATIONAL_ID,c.Course_NAME,f.Conference_NAME
FROM dbo.Course_Enrollment c JOIN dbo.Conference_Enrollment f ON f.NATIONAL_ID=c.NATIONAL_ID
WHERE NULLIF(LTRIM(RTRIM(c.NATIONAL_ID)),'') IS NOT NULL
AND c.Course_NAME IS NOT NULL AND f.Conference_NAME IS NOT NULL
ORDER BY c.Enrollment_ID DESC
'@
        $reader = $cmd.ExecuteReader()
        if (-not $reader.Read()) { throw 'No course and conference test subject is available' }
        $personA = $reader.GetString(0); $courseA = $reader.GetString(1); $conferenceA = $reader.GetString(2)
        $reader.Close()
        $cmd = $hrmsConnection.CreateCommand()
        $cmd.CommandText = @'
SELECT TOP 1 p.NATIONAL_ID FROM dbo.SLCG_Person p
WHERE p.NATIONAL_ID<>@a AND NULLIF(LTRIM(RTRIM(p.NATIONAL_ID)),'') IS NOT NULL
AND NOT EXISTS (SELECT 1 FROM CG_Dashboard.dbo.Course_Enrollment c WHERE c.NATIONAL_ID=p.NATIONAL_ID)
AND NOT EXISTS (SELECT 1 FROM CG_Dashboard.dbo.Conference_Enrollment c WHERE c.NATIONAL_ID=p.NATIONAL_ID)
ORDER BY p.NATIONAL_ID
'@
        $null = $cmd.Parameters.AddWithValue('@a', $personA)
        $personB = [string]$cmd.ExecuteScalar()
        if (-not $personB) { throw 'No no-enrollment test subject is available' }
    } finally { $dashConnection.Dispose(); $hrmsConnection.Dispose() }
    function FormBody([string]$html) {
        $body = @{}
        foreach ($name in @('__VIEWSTATE','__VIEWSTATEGENERATOR','__EVENTVALIDATION')) {
            $body[$name] = [regex]::Match($html, 'name="' + $name + '"[^>]*value="([^"]*)"').Groups[1].Value
        }
        return $body
    }
    $nicSelection = FormBody $register.Content
    $nicSelection[$searchName] = 'NIC'
    $nicSelection['__EVENTTARGET'] = $searchName
    $nicSelection['__EVENTARGUMENT'] = ''
    $register = Invoke-WebRequest "$base/SLCG_PersonalRegister.aspx" -Method Post -Body $nicSelection `
        -WebSession $session -UseBasicParsing -TimeoutSec 30
    $valueName = [regex]::Match($register.Content, 'name="([^"]*txtSearch)"').Groups[1].Value
    $buttonName = [regex]::Match($register.Content, 'name="([^"]*btnSearch)"').Groups[1].Value
    if (-not $valueName -or -not $buttonName) { throw 'Personal Register search controls missing' }
    $searchA = FormBody $register.Content
    $searchA[$searchName] = 'NIC'; $searchA[$valueName] = $personA; $searchA[$buttonName] = 'Search'
    $foundA = Invoke-WebRequest "$base/SLCG_PersonalRegister.aspx" -Method Post -Body $searchA `
        -WebSession $session -UseBasicParsing -TimeoutSec 30
    $plainA = [System.Web.HttpUtility]::HtmlDecode($foundA.Content)
    if ($plainA -notlike ('*' + $courseA + '*') -or $plainA -notlike ('*' + $conferenceA + '*')) {
        throw 'Course or conference finding missing for the selected individual'
    }
    $searchB = FormBody $foundA.Content
    $searchB[$searchName] = 'NIC'; $searchB[$valueName] = $personB; $searchB[$buttonName] = 'Search'
    $foundB = Invoke-WebRequest "$base/SLCG_PersonalRegister.aspx" -Method Post -Body $searchB `
        -WebSession $session -UseBasicParsing -TimeoutSec 30
    if ($foundB.Content -notmatch 'No course enrollment findings found' -or
        $foundB.Content -notmatch 'No conference enrollment findings found') {
        throw 'Enrollment findings did not clear after searching a different individual'
    }
    Write-Output 'Actual handover, return, approval, inspection, stock, destroyed, issue-history, and handover-report pages rendered.'
    Write-Output 'Personal Register rendered all six required live SLCG ID types and excluded EE 112455.'
    Write-Output 'Personal Register loaded one person’s course and conference records, then cleared both for another person.'
} finally {
    if ($server) { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
    if (Test-Path -LiteralPath $stage) {
        for ($attempt = 0; $attempt -lt 5; $attempt++) {
            try { Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction Stop; break }
            catch { Start-Sleep -Seconds 2 }
        }
    }
    if (Test-Path -LiteralPath $stage) { Write-Warning 'UI staging directory remains in tests.' }
}
