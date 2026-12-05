$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$exe = 'C:\Program Files (x86)\IIS Express\iisexpress.exe'
$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13068','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 2
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest -Uri 'http://localhost:13068/Home.aspx?user=TEST-APP' -WebSession $session -UseBasicParsing | Out-Null
    $inbox = Invoke-WebRequest -Uri 'http://localhost:13068/Inbox.aspx' -WebSession $session -UseBasicParsing
    if (-not $inbox.Content.Contains('BAR PURCHASE - STOCK UPDATE APPROVAL REQUIRED')) {
        throw 'Approval notification title missing from Inbox.'
    }
    $cases = @()
    foreach ($database in @('OfficersBarDB','SeniorSailorsBarDB')) {
        $lookup = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
        try {
            $lookup.Open()
            $query = $lookup.CreateCommand()
            $query.CommandText = "SELECT TOP 1 PurchaseReference FROM dbo.Bar_Purchases WHERE ApprovalStatus='Pending' ORDER BY PurchaseID DESC"
            $pendingReference = [string]$query.ExecuteScalar()
            if (-not $pendingReference) { throw "No pending test purchase in $database" }
            $cases += @{ Database = $database; Reference = $pendingReference }
        }
        finally { $lookup.Dispose() }
    }
    foreach ($testCase in $cases) {
    $inbox = Invoke-WebRequest -Uri 'http://localhost:13068/Inbox.aspx' -WebSession $session -UseBasicParsing
    $reference = $testCase.Reference
    $position = $inbox.Content.IndexOf($reference)
    if ($position -lt 0) { throw 'Officers purchase request missing from Inbox.' }
    $row = $inbox.Content.Substring($position, [Math]::Min(800, $inbox.Content.Length - $position))
    $match = [regex]::Match($row, '__doPostBack\(&#39;([^&]+)&#39;')
    if (-not $match.Success) { throw 'Inbox Take Action link missing.' }
    $fields = @{}
    foreach ($field in $inbox.InputFields) {
        if ($field.Type -eq 'hidden' -and $field.Name) { $fields[$field.Name] = $field.Value }
    }
    $fields['__EVENTTARGET'] = $match.Groups[1].Value
    $fields['__EVENTARGUMENT'] = ''
    $pairs = foreach ($entry in $fields.GetEnumerator()) {
        [Uri]::EscapeDataString($entry.Key) + '=' + [Uri]::EscapeDataString([string]$entry.Value)
    }
    $bytes = [Text.Encoding]::UTF8.GetBytes(($pairs -join '&'))
    $request = [System.Net.WebRequest]::Create('http://localhost:13068/Inbox.aspx')
    $request.Method = 'POST'
    $request.ContentType = 'application/x-www-form-urlencoded'
    $request.CookieContainer = $session.Cookies
    $request.AllowAutoRedirect = $false
    $request.ContentLength = $bytes.Length
    $stream = $request.GetRequestStream()
    $stream.Write($bytes,0,$bytes.Length)
    $stream.Close()
    try { $response = $request.GetResponse() }
    catch [System.Net.WebException] { $response = $_.Exception.Response }
    $location = $response.Headers.Get('Location')
    $status = [int]$response.StatusCode
    $response.Close()
    if ($status -ne 302 -or $location -notmatch 'Bar_Purchase_Approval.aspx' -or
        $location -notmatch [regex]::Escape($reference)) {
        throw "Inbox route incorrect: status=$status location=$location"
    }
    $approval = Invoke-WebRequest -Uri ('http://localhost:13068' + $location) -WebSession $session -UseBasicParsing
    if ($approval.StatusCode -ne 200 -or -not $approval.Content.Contains($reference) -or
        -not $approval.Content.Contains('Approve and Update Stock')) {
        throw 'Assigned officer could not review the purchase.'
    }
    $fields = @{}
    foreach ($field in $approval.InputFields) {
        if ($field.Type -eq 'hidden' -and $field.Name) { $fields[$field.Name] = $field.Value }
    }
    $button = $approval.InputFields | Where-Object Name -like '*btnApprove*' | Select-Object -First 1
    if (-not $button) { throw 'Approval button was not rendered for assigned officer.' }
    $fields[$button.Name] = $button.Value
    $pairs = foreach ($entry in $fields.GetEnumerator()) {
        [Uri]::EscapeDataString($entry.Key) + '=' + [Uri]::EscapeDataString([string]$entry.Value)
    }
    $post = Invoke-WebRequest -Uri ('http://localhost:13068' + $location) -Method Post -Body ($pairs -join '&') -ContentType 'application/x-www-form-urlencoded' -WebSession $session -UseBasicParsing -TimeoutSec 15
    if ($post.StatusCode -ne 200 -or -not $post.Content.Contains('Purchase status: Approved')) {
        throw 'Approval postback did not mark the purchase approved.'
    }
    $bar = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$($testCase.Database);Integrated Security=True;Encrypt=False")
    try {
        $bar.Open()
        $command = $bar.CreateCommand()
        $command.CommandText = "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID WHERE p.PurchaseReference=@ref AND p.ApprovalStatus='Approved'"
        $command.Parameters.AddWithValue('@ref', $reference) | Out-Null
        if ([int]$command.ExecuteScalar() -ne 1) { throw 'HTTP approval failed to create exactly one batch.' }
    }
    finally { $bar.Dispose() }
    Write-Output "$($testCase.Database): Inbox route, assigned-officer approval, and stock update passed."
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
