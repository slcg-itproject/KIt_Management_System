$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$process = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site",'/port:13073','/systray:false') -WindowStyle Hidden -PassThru
function Open-Bar([string]$bar) {
    $db = if ($bar -eq 'Officers') { 'OfficersBarDB' } else { 'SeniorSailorsBarDB' }
    $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$db;Integrated Security=True;Encrypt=False")
    $connection.Open()
    return $connection
}
function Scalar($connection, [string]$sql, [string]$reference) {
    $command = $connection.CreateCommand()
    $command.CommandText = $sql
    $command.Parameters.AddWithValue('@ref', $reference) | Out-Null
    try { return $command.ExecuteScalar() } finally { $command.Dispose() }
}
function Login([string]$user, [string]$bar) {
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest "http://localhost:13073/Home.aspx?user=$user&bar=$bar" -WebSession $session -UseBasicParsing | Out-Null
    return $session
}
function PostDecision($session, [string]$url, $page, [string]$button, [string]$reason) {
    $body = @{}
    foreach ($m in [regex]::Matches($page.Content, '<input[^>]*type="hidden"[^>]*>')) {
        $n = [regex]::Match($m.Value, 'name="([^"]+)"')
        $v = [regex]::Match($m.Value, 'value="([^"]*)"')
        if ($n.Success) { $body[$n.Groups[1].Value] = [System.Net.WebUtility]::HtmlDecode($v.Groups[1].Value) }
    }
    $body['ctl00$ContentPlaceHolder3$txtReason'] = $reason
    $body['ctl00$ContentPlaceHolder3$' + $button] = if ($button -eq 'btnApprove') { 'Authorize Stock' } else { 'Reject Stock' }
    return Invoke-WebRequest $url -WebSession $session -UseBasicParsing -Method Post -Body $body
}
try {
    Start-Sleep -Seconds 2
    foreach ($bar in @('Officers','SeniorSailors')) {
        $connection = Open-Bar $bar
        try {
            $reference = [string](Scalar $connection "SELECT TOP 1 PurchaseReference FROM dbo.Bar_Purchases WHERE InvoiceNumber='TEST-UI-PENDING' AND ApprovalStatus='Pending' ORDER BY PurchaseID DESC" '')
            if (-not $reference) { throw "$bar pending UI fixture missing; run BarIntegrationHarness first" }
            $url = "http://localhost:13073/Bar_Purchase_Approval.aspx?ref=$reference"
            $wrong = Login 'TEST-OTHER' $bar
            $request = [System.Net.WebRequest]::Create($url)
            $request.CookieContainer = $wrong.Cookies
            $request.AllowAutoRedirect = $false
            try { $reply = $request.GetResponse() } catch [System.Net.WebException] { $reply = $_.Exception.Response }
            try { if ([int]$reply.StatusCode -ne 302) { throw "$bar unauthorized detail access not denied" } } finally { $reply.Close() }
            $session = Login 'TEST-APP' $bar
            $page = Invoke-WebRequest $url -WebSession $session -UseBasicParsing
            if ($page.Content -notmatch 'TEST-UI-PENDING' -or $page.Content -notmatch 'Authorize Stock') { throw "$bar review details/buttons missing" }
            $before = [int](Scalar $connection "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID WHERE p.PurchaseReference=@ref" $reference)
            if ($before -ne 0) { throw "$bar pending stock already available" }
            if ($bar -eq 'Officers') {
                $page = PostDecision $session $url $page 'btnApprove' ''
                $expectedStatus = 'Approved'
                $expectedBatches = 1
            } else {
                $page = PostDecision $session $url $page 'btnReject' 'Wrong invoice'
                $expectedStatus = 'Rejected'
                $expectedBatches = 0
            }
            $actual = [string](Scalar $connection 'SELECT ApprovalStatus FROM dbo.Bar_Purchases WHERE PurchaseReference=@ref' $reference)
            $batches = [int](Scalar $connection "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID WHERE p.PurchaseReference=@ref" $reference)
            if ($actual -ne $expectedStatus -or $batches -ne $expectedBatches) { throw "$bar decision or stock result incorrect: $actual / $batches" }
            $inbox = [int](Scalar $connection 'SELECT COUNT(*) FROM [CG_Dashboard].dbo.INBOX WHERE MSG_RefID=@ref' $reference)
            if ($inbox -ne 0) { throw "$bar review created an Inbox notification" }
            Write-Output "$bar review UI: $expectedStatus, batches=$batches, unauthorized denied, no Inbox"
        } finally { $connection.Dispose() }
    }
} finally { if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force } }
