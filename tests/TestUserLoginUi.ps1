$ErrorActionPreference = 'Stop'
$source = (Resolve-Path 'CG_Dashboard').Path
$target = Join-Path (Resolve-Path 'tests').Path 'login-staging'
New-Item -ItemType Directory -Path $target, (Join-Path $target 'bin'), (Join-Path $target 'css'), (Join-Path $target 'js'), (Join-Path $target 'imgs') -Force | Out-Null
foreach ($file in @('UserLogin.aspx','Web.config')) { Copy-Item (Join-Path $source $file) (Join-Path $target $file) -Force }
Copy-Item (Join-Path $source 'css\user-login.css') (Join-Path $target 'css') -Force
Copy-Item (Join-Path $source 'js\user-login.js') (Join-Path $target 'js') -Force
Copy-Item (Join-Path $source 'imgs\slcg-crest.png') (Join-Path $target 'imgs') -Force
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object Extension -in @('.dll','.pdb') | Copy-Item -Destination (Join-Path $target 'bin') -Force
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $target 'bin\roslyn') -Recurse -Force
[xml]$config = Get-Content (Join-Path $target 'Web.config')
foreach ($entry in $config.configuration.connectionStrings.add) {
    $database = switch ($entry.name) { 'CGDash' { 'CG_Dashboard' } 'CGHRMS' { 'SLCG_HRMS' } 'OfficersBar' { 'OfficersBarDB' } 'SeniorSailorsBar' { 'SeniorSailorsBarDB' } default { $null } }
    if ($database) { $entry.connectionString = "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False" }
}
$config.Save((Join-Path $target 'Web.config'))
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e) {
    if (Session["Login_ID"] == null) { Response.StatusCode = 401; Response.Write("AUTH_TEST_DENIED"); return; }
    Response.Write("AUTH_TEST_OK|" + Server.HtmlEncode(Convert.ToString(Session["Login_ID"])) + "|" +
        Server.HtmlEncode(Convert.ToString(Session["NIC_Number"]).Trim()) + "|" +
        Server.HtmlEncode(Convert.ToString(Session["User_type"])) + "|" +
        Server.HtmlEncode(Convert.ToString(Session["Clearance_level"])) + "|" +
        Server.HtmlEncode(Convert.ToString(Session["U_Status"])) + "|" +
        Server.HtmlEncode(Convert.ToString(Session["Name_with_Initials"])));
}
</script>
'@ | Set-Content (Join-Path $target 'Home.aspx')

$connection = New-Object System.Data.SqlClient.SqlConnection('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CG_Dashboard;Integrated Security=True;Encrypt=False')
$fixturePassword = 'Fixture-' + [guid]::NewGuid().ToString('N')
try {
    $connection.Open()
    $command = $connection.CreateCommand()
    $command.CommandText = @'
IF COL_LENGTH('dbo.Member_Sign_Up','Login_ID') IS NULL ALTER TABLE dbo.Member_Sign_Up ADD Login_ID varchar(100) NULL;
IF COL_LENGTH('dbo.Member_Sign_Up','UPassword') IS NULL ALTER TABLE dbo.Member_Sign_Up ADD UPassword varchar(100) NULL;
IF COL_LENGTH('dbo.Member_Sign_Up','Clearance_level') IS NULL ALTER TABLE dbo.Member_Sign_Up ADD Clearance_level varchar(50) NULL;
IF COL_LENGTH('dbo.Member_Sign_Up','Initials') IS NULL ALTER TABLE dbo.Member_Sign_Up ADD Initials varchar(50) NULL;
IF COL_LENGTH('dbo.Member_Sign_Up','SurName') IS NULL ALTER TABLE dbo.Member_Sign_Up ADD SurName varchar(100) NULL;
'@
    $command.ExecuteNonQuery() | Out-Null
    $command.CommandText = @'
UPDATE dbo.Member_Sign_Up SET Login_ID='LOGIN_FIXTURE_1', UPassword=@pwd,
    Clearance_level='Fixture', Initials='T', SurName='Member', Name_with_Initials='T Member',
    U_Status='Active', User_type='User'
WHERE NIC_Number='TEST-APP'
'@
    $command.Parameters.AddWithValue('@pwd', $fixturePassword) | Out-Null
    if ($command.ExecuteNonQuery() -ne 1) { throw 'LocalDB member fixture is missing.' }
} finally { $connection.Dispose() }

function New-FormFields($content) {
    $fields = @{}
    foreach ($name in @('__VIEWSTATE','__VIEWSTATEGENERATOR','__EVENTVALIDATION')) {
        $match = [regex]::Match($content, '<input[^>]*name="' + $name + '"[^>]*value="([^"]*)"')
        if ($match.Success) { $fields[$name] = [System.Net.WebUtility]::HtmlDecode($match.Groups[1].Value) }
    }
    return $fields
}
function Try-Login($session, $login, $password) {
    $page = Invoke-WebRequest 'http://localhost:13076/UserLogin.aspx' -WebSession $session -UseBasicParsing
    $fields = New-FormFields $page.Content
    $fields['TextBox1'] = $login
    $fields['TextBox2'] = $password
    $fields['Button1'] = 'Sign In'
    return Invoke-WebRequest 'http://localhost:13076/UserLogin.aspx' -Method Post -Body $fields -WebSession $session -UseBasicParsing
}

$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$target",'/port:13076','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 3
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $page = Invoke-WebRequest 'http://localhost:13076/UserLogin.aspx' -WebSession $session -UseBasicParsing
    if ($page.StatusCode -ne 200 -or $page.Content -notmatch 'id="TextBox1"' -or $page.Content -notmatch 'id="TextBox2"' -or $page.Content -notmatch 'name="Button1"') { throw 'Login Web Forms controls did not render.' }
    if ($page.Content -match 'https?://|bootstrap|fontawesome|jquery|cdn') { throw 'Login page contains an external or framework dependency.' }
    foreach ($asset in @('css/user-login.css','js/user-login.js','imgs/slcg-crest.png')) {
        $assetResult = Invoke-WebRequest "http://localhost:13076/$asset" -WebSession $session -UseBasicParsing
        if ($assetResult.StatusCode -ne 200 -or $assetResult.RawContentLength -eq 0) { throw "Local asset failed: $asset" }
    }
    $wrongPassword = Try-Login $session 'LOGIN_FIXTURE_1' 'WrongFixturePassword'
    if ($wrongPassword.BaseResponse.ResponseUri.AbsolutePath -ne '/UserLogin.aspx' -or $wrongPassword.Content -notmatch 'Invalid credentials') { throw 'Wrong password handling changed.' }
    $wrongUser = Try-Login $session 'INVALID_FIXTURE_LOGIN' $fixturePassword
    if ($wrongUser.BaseResponse.ResponseUri.AbsolutePath -ne '/UserLogin.aspx' -or $wrongUser.Content -notmatch 'Invalid credentials') { throw 'Wrong username handling changed.' }
    $good = Try-Login $session 'LOGIN_FIXTURE_1' $fixturePassword
    if ($good.BaseResponse.ResponseUri.AbsolutePath -ne '/Home.aspx' -or $good.Content -notmatch 'AUTH_TEST_OK\|LOGIN_FIXTURE_1\|TEST-APP\|User\|Fixture\|Active\|T Member') { throw 'Successful login redirect or session values changed.' }
    Write-Output 'Login page, local assets, wrong username/password handling, successful redirect, and session variables passed.'
} finally { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
