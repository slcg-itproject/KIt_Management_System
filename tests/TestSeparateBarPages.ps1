$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$exe = 'C:\Program Files (x86)\IIS Express\iisexpress.exe'
$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13071','/systray:false') -WindowStyle Hidden -PassThru
function Status([Microsoft.PowerShell.Commands.WebRequestSession]$session, [string]$url) {
    $request = [System.Net.WebRequest]::Create($url)
    $request.CookieContainer = $session.Cookies
    $request.AllowAutoRedirect = $false
    try { $response = $request.GetResponse() }
    catch [System.Net.WebException] { $response = $_.Exception.Response }
    try { return [int]$response.StatusCode } finally { $response.Close() }
}
try {
    Start-Sleep -Seconds 2
    foreach ($user in @('TEST-APP','TEST-APP2','TEST-OTHER','TEST-SUB','882403211v')) {
        $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        Invoke-WebRequest "http://localhost:13071/Home.aspx?user=$user" -WebSession $session -UseBasicParsing | Out-Null
        foreach ($page in @('Officer_Bar_Stock_Authorization.aspx','Senior_Sailors_Bar_Stock_Authorization.aspx')) {
            $result = Status $session "http://localhost:13071/$page"
            $expected = if ($user -in @('TEST-APP','TEST-APP2','882403211v')) { 200 } else { 302 }
            if ($result -ne $expected) { throw "$user $page expected $expected, got $result" }
            if ($expected -eq 200) {
                $html = (Invoke-WebRequest "http://localhost:13071/$page" -WebSession $session -UseBasicParsing).Content
                $expectedPrefix = if ($page -like 'Officer_*') { 'BAR-O-' } else { 'BAR-S-' }
                $wrongPrefix = if ($page -like 'Officer_*') { 'BAR-S-' } else { 'BAR-O-' }
                if ($html -notmatch $expectedPrefix -or $html -match $wrongPrefix) {
                    throw "$user $page pending records crossed bar boundaries"
                }
            }
            Write-Output "$user $page HTTP $result"
        }
        if ($user -in @('TEST-APP','882403211v')) {
            $menu = (Invoke-WebRequest 'http://localhost:13071/Officer_Bar_Stock_Authorization.aspx' -WebSession $session -UseBasicParsing).Content
            if ($menu -notmatch 'href="Officer_Bar_Stock_Authorization.aspx"' -or
                $menu -notmatch 'href="Senior_Sailors_Bar_Stock_Authorization.aspx"') {
                throw 'Granted authorization links missing from navigation'
            }
        }
        if ($user -eq 'TEST-OTHER') {
            $menu = (Invoke-WebRequest 'http://localhost:13071/Bar_Purchase_Management.aspx?bar=Officers' -WebSession $session -UseBasicParsing).Content
            if ($menu -match 'href="Officer_Bar_Stock_Authorization.aspx"' -or
                $menu -match 'href="Senior_Sailors_Bar_Stock_Authorization.aspx"') {
                throw 'Unpermitted authorization link appears in navigation'
            }
        }
        if ($user -eq '882403211v') {
            foreach ($url in @('Bar_Item_Management.aspx?bar=Officers',
                               'Bar_Item_Management.aspx?bar=SeniorSailors',
                               'Bar_Reports.aspx?bar=Officers',
                               'Bar_Reports.aspx?bar=SeniorSailors')) {
                if ((Status $session "http://localhost:13071/$url") -ne 200) {
                    throw "Super administrator cannot access $url"
                }
            }
            $connection = New-Object System.Data.SqlClient.SqlConnection('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=OfficersBarDB;Integrated Security=True;Encrypt=False')
            try {
                $connection.Open()
                $command = $connection.CreateCommand()
                $command.CommandText = "SELECT TOP 1 PurchaseReference FROM dbo.Bar_Purchases WHERE ApprovalStatus='Pending' AND InvoiceNumber='TEST-UI-PENDING' ORDER BY PurchaseID DESC"
                $reference = [string]$command.ExecuteScalar()
            } finally { $connection.Dispose() }
            if (-not $reference) { throw 'Pending review fixture missing for super administrator' }
            $review = (Invoke-WebRequest "http://localhost:13071/Bar_Purchase_Approval.aspx?ref=$reference" -WebSession $session -UseBasicParsing).Content
            if ($review -notmatch 'Authorize Stock' -or $review -notmatch 'Reject Stock') {
                throw 'Super administrator review actions missing'
            }
            Write-Output 'Super administrator inventory, reports, and review actions HTTP 200'
        }
        if ($user -eq 'TEST-APP') {
            foreach ($bar in @('Officers','SeniorSailors')) {
                Invoke-WebRequest "http://localhost:13071/Home.aspx?user=$user&bar=$bar" -WebSession $session -UseBasicParsing | Out-Null
                $page = Invoke-WebRequest "http://localhost:13071/Bar_Reports.aspx?bar=$bar" -WebSession $session -UseBasicParsing
                if ($page.Content -match 'Error generating Cross-Account|Server Error|Invalid column') {
                    throw "$bar report initial load error: $($page.Content.Substring(0,[Math]::Min(1000,$page.Content.Length)))"
                }
                Write-Output "$bar report initial load HTTP $($page.StatusCode)"
            }
        }
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
