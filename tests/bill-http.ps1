param(
    [string]$BaseUrl='http://localhost:13067',
    [string]$WebConfig=(Join-Path $PSScriptRoot '../CG_Dashboard/Web.config')
)
$ErrorActionPreference='Stop'
$passed=0
function Assert-Web([bool]$condition,[string]$message) {
    if(-not $condition){throw $message}
    $script:passed++
    Write-Output "PASS: $message"
}
$anonymous=Invoke-WebRequest "$BaseUrl/Bill_Register.aspx" -UseBasicParsing -TimeoutSec 45
Assert-Web ($anonymous.BaseResponse.ResponseUri.AbsolutePath.EndsWith('/UserLogin.aspx')) 'Anonymous bill access requires the shared login'
foreach($path in @('/Bill_Document.ashx?id=1','/Uploads/BillImages/nonexistent.pdf')) {
    $status=0
    try{$response=Invoke-WebRequest ($BaseUrl+$path) -UseBasicParsing -TimeoutSec 20; $status=[int]$response.StatusCode}
    catch [System.Net.WebException]{if($null -eq $_.Exception.Response){throw};$status=[int]$_.Exception.Response.StatusCode}
    Assert-Web ($status -in @(403,404)) "Anonymous/static bill document access is blocked: $path"
}

# Exercise the existing shared login without creating accounts or changing
# passwords. Credentials remain in memory and are never written to test output.
. (Join-Path $PSScriptRoot '../scripts/ConnectionConfiguration.ps1')
$connectionConfig=Read-ConnectionConfiguration -WebConfig $WebConfig
$entry=$connectionConfig.Node.add | Where-Object {$_.name -eq 'CGDash'}
$connection=New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
try {
    $connection.Open()
    $command=$connection.CreateCommand()
    $command.CommandText="SELECT TOP 1 Login_ID,UPassword FROM dbo.Member_Sign_Up WHERE U_Status='Active' AND User_type IN('Admin','Super Admin','SuperAdmin','System Administrator','System Admin') AND Login_ID IS NOT NULL ORDER BY Login_ID"
    $adapter=New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $account=New-Object System.Data.DataTable
    [void]$adapter.Fill($account)
    if($account.Rows.Count -eq 0){throw 'No existing active shared administrator is available for the authorized smoke test.'}
} finally {$connection.Dispose()}
$login=Invoke-WebRequest "$BaseUrl/UserLogin.aspx" -UseBasicParsing -SessionVariable webSession -TimeoutSec 45
$body=@{}
foreach($field in $login.InputFields){if($field.type -eq 'hidden'){$body[$field.name]=$field.value}}
$body['TextBox1']=[string]$account.Rows[0]['Login_ID']
$body['TextBox2']=[string]$account.Rows[0]['UPassword']
$body['Button1']='Sign In'
$signedIn=Invoke-WebRequest "$BaseUrl/UserLogin.aspx" -Method Post -Body $body -WebSession $webSession -UseBasicParsing -TimeoutSec 60
$body.Clear(); $account.Clear()
Assert-Web ($signedIn.BaseResponse.ResponseUri.AbsolutePath.EndsWith('/Home.aspx')) 'Existing shared account signs in without a new billing account'
foreach($page in @('Bill_Management_Quick_Access.aspx','Bill_Register.aspx','Bill_Payment.aspx','Bill_Approval.aspx','Bill_Analysis_Dashboard.aspx','Bill_Reports.aspx','Bill_Search.aspx','Bill_Officer_Setup.aspx','Officers_Bar_Quick_Access.aspx')) {
    $response=Invoke-WebRequest "$BaseUrl/$page" -WebSession $webSession -UseBasicParsing -TimeoutSec 60
    Assert-Web ($response.StatusCode -eq 200 -and $response.BaseResponse.ResponseUri.AbsolutePath.EndsWith('/'+$page) -and $response.Content -notmatch 'Server Error in|Compilation Error|Parser Error') "Shared login opens $page"
}
Write-Output "$passed HTTP checks passed; no bill records created. Normal sign-in audit events are retained."
