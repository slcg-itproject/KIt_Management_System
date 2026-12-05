$ErrorActionPreference = 'Stop'
$testRoot = (Resolve-Path 'tests').Path
$source = (Resolve-Path 'CG_Dashboard').Path
$stage = [IO.Path]::GetFullPath((Join-Path $testRoot 'uniform-access-staging'))
if (-not $stage.StartsWith($testRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe staging path' }
if (Test-Path -LiteralPath $stage) { throw 'Uniform access staging already exists' }
$server = $null
$qaConnection = $null
$grantMarker = 'UNIFORM_ACCESS_QA_' + [guid]::NewGuid().ToString('N')
try {
    New-Item -ItemType Directory -Path $stage, (Join-Path $stage 'bin') | Out-Null
    Copy-Item (Join-Path $source 'Web.config') (Join-Path $stage 'Web.config')
    [xml]$config = Get-Content (Join-Path $stage 'Web.config')
    $entry = $config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash'
    $builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
    $builder['Initial Catalog'] = 'CG_Dashboard_EquipmentQA'
    $entry.connectionString = $builder.ConnectionString
    $config.Save((Join-Path $stage 'Web.config'))
    Copy-Item (Join-Path $source 'Global.asax') $stage
    Copy-Item (Join-Path $source 'bin\*') (Join-Path $stage 'bin') -Recurse
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e) {
    if (Request.QueryString["nic"] != null) {
        Session["NIC_Number"] = Request.QueryString["nic"];
        Session["Login_ID"] = Request.QueryString["nic"];
        CG_Dashboard.AccessControlService.InvalidateCurrentSession();
    }
    Response.Write("Session ready");
}
</script>
'@ | Set-Content (Join-Path $stage 'UserLogin.aspx')
    '<%@ Page Language="C#" %>Home' | Set-Content (Join-Path $stage 'Home.aspx')
    '<%@ Page Language="C#" %>Access denied' | Set-Content (Join-Path $stage 'AccessDenied.aspx')
    foreach ($page in @('Uniform_Handover','Uniform_Return','Uniform_Handover_Approval',
                       'Uniform_Handover_Inspection','Uniform_Reusable_Stock','Uniform_Destroyed_Items',
                       'Uniform_Issue_History','Uniform_Handover_Report','Uniform_Issue','Permission_Management')) {
        ('<%@ Page Language="C#" %>' + $page + ' opened') | Set-Content (Join-Path $stage ($page + '.aspx'))
    }
    $server = Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' `
        -ArgumentList @("/path:$stage", '/port:13170', '/systray:false') -WindowStyle Hidden -PassThru
    Start-Sleep -Seconds 4
    $base = 'http://localhost:13170'
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    function AssertRoute([string]$path, [string]$expected) {
        $response = Invoke-WebRequest ($base + $path) -WebSession $session -UseBasicParsing -TimeoutSec 30
        if ($response.BaseResponse.ResponseUri.AbsolutePath -ne $expected) {
            throw "$path expected $expected but reached $($response.BaseResponse.ResponseUri.AbsolutePath)"
        }
    }
    AssertRoute '/Uniform_Handover.aspx' '/UserLogin.aspx'
    $null = Invoke-WebRequest "$base/UserLogin.aspx?nic=198724502559" -WebSession $session -UseBasicParsing -TimeoutSec 30
    AssertRoute '/Uniform_Handover.aspx' '/Uniform_Handover.aspx'
    AssertRoute '/Uniform_Return.aspx' '/Uniform_Return.aspx'
    AssertRoute '/Uniform_Handover_Approval.aspx' '/AccessDenied.aspx'
    AssertRoute '/Uniform_Handover_Inspection.aspx' '/AccessDenied.aspx'
    AssertRoute '/Uniform_Reusable_Stock.aspx' '/AccessDenied.aspx'
    AssertRoute '/Uniform_Destroyed_Items.aspx' '/AccessDenied.aspx'
    AssertRoute '/Uniform_Issue_History.aspx' '/AccessDenied.aspx'
    AssertRoute '/Uniform_Handover_Report.aspx' '/AccessDenied.aspx'
    AssertRoute '/Uniform_Issue.aspx' '/AccessDenied.aspx'
    AssertRoute '/Permission_Management.aspx' '/AccessDenied.aspx'
    $qaConnection = New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
    $qaConnection.Open()
    $grant = $qaConnection.CreateCommand()
    $grant.CommandText = @'
INSERT dbo.UserPagePermissions (NIC_Number,PageUrl,AllowAccess,AllowActions,CreatedBy,CreatedDate)
VALUES (@nic,@url,1,0,@marker,GETDATE())
'@
    $null = $grant.Parameters.AddWithValue('@nic', '198724502559')
    $null = $grant.Parameters.AddWithValue('@url', '/Uniform_Reusable_Stock.aspx')
    $null = $grant.Parameters.AddWithValue('@marker', $grantMarker)
    $null = $grant.ExecuteNonQuery()
    $null = Invoke-WebRequest "$base/UserLogin.aspx?nic=198724502559" -WebSession $session -UseBasicParsing -TimeoutSec 30
    AssertRoute '/Uniform_Reusable_Stock.aspx' '/Uniform_Reusable_Stock.aspx'
    $post = Invoke-WebRequest "$base/Uniform_Reusable_Stock.aspx" -Method Post `
        -Body @{btnSave='Save'} -WebSession $session -UseBasicParsing -TimeoutSec 30
    if ($post.BaseResponse.ResponseUri.AbsolutePath -ne '/AccessDenied.aspx') {
        throw 'Manual action POST was not denied for a view-only grant'
    }
    $null = Invoke-WebRequest "$base/UserLogin.aspx?nic=882403211v" -WebSession $session -UseBasicParsing -TimeoutSec 30
    AssertRoute '/Uniform_Handover.aspx' '/Uniform_Handover.aspx'
    AssertRoute '/Uniform_Return.aspx' '/Uniform_Return.aspx'
    AssertRoute '/Uniform_Handover_Inspection.aspx' '/Uniform_Handover_Inspection.aspx'
    Write-Output 'Anonymous, general user, and administrator direct URL checks passed against QA accounts; view-only action POST was denied.'
} finally {
    if ($server) { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
    if ($qaConnection -and $qaConnection.State -eq 'Open') {
        $cleanup = $qaConnection.CreateCommand()
        $cleanup.CommandText = 'DELETE FROM dbo.UserPagePermissions WHERE NIC_Number=@nic AND PageUrl=@url AND CreatedBy=@marker'
        $null = $cleanup.Parameters.AddWithValue('@nic', '198724502559')
        $null = $cleanup.Parameters.AddWithValue('@url', '/Uniform_Reusable_Stock.aspx')
        $null = $cleanup.Parameters.AddWithValue('@marker', $grantMarker)
        $null = $cleanup.ExecuteNonQuery()
        $qaConnection.Dispose()
    }
    if (Test-Path -LiteralPath $stage) {
        for ($attempt = 0; $attempt -lt 5; $attempt++) {
            try { Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction Stop; break }
            catch { Start-Sleep -Seconds 2 }
        }
    }
    if (Test-Path -LiteralPath $stage) { Write-Warning 'QA staging directory remains in tests.' }
}
