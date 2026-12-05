$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$exe = 'C:\Program Files (x86)\IIS Express\iisexpress.exe'
$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13072','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 2
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest 'http://localhost:13072/Home.aspx?user=TEST-APP2' -WebSession $session -UseBasicParsing | Out-Null
    $dashboard = Invoke-WebRequest 'http://localhost:13072/Stock_Authorization_Dashboard.aspx' -WebSession $session -UseBasicParsing
    foreach ($database in @('OfficersBarDB','SeniorSailorsBarDB')) {
        $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
        try {
            $connection.Open()
            $command = $connection.CreateCommand()
            $command.CommandText = "SELECT TOP 1 PurchaseReference FROM dbo.Bar_Purchases WHERE ApprovalStatus='Pending' AND ApproverNIC='TEST-APP' ORDER BY PurchaseID DESC"
            $reference = [string]$command.ExecuteScalar()
            if (-not $reference -or -not $dashboard.Content.Contains($reference)) { throw "$database pending request missing from second nominee dashboard" }
            $url = 'http://localhost:13072/Bar_Purchase_Approval.aspx?ref=' + [Uri]::EscapeDataString($reference)
            $review = Invoke-WebRequest $url -WebSession $session -UseBasicParsing
            if (-not $review.Content.Contains('Approve and Update Stock')) { throw "$database second nominee cannot review selected officer request" }
            $fields = @{}
            foreach ($field in $review.InputFields) {
                if ($field.Type -eq 'hidden' -and $field.Name) { $fields[$field.Name] = $field.Value }
            }
            $button = $review.InputFields | Where-Object Name -like '*btnApprove*' | Select-Object -First 1
            $fields[$button.Name] = $button.Value
            $pairs = foreach ($entry in $fields.GetEnumerator()) {
                [Uri]::EscapeDataString($entry.Key) + '=' + [Uri]::EscapeDataString([string]$entry.Value)
            }
            $result = Invoke-WebRequest $url -Method Post -Body ($pairs -join '&') -ContentType 'application/x-www-form-urlencoded' -WebSession $session -UseBasicParsing
            if (-not $result.Content.Contains('Purchase status: Approved')) { throw "$database dashboard authorization did not complete" }
            $command.CommandText = "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID WHERE p.PurchaseReference=@ref AND p.DecisionByNIC='TEST-APP2'"
            $command.Parameters.AddWithValue('@ref',$reference) | Out-Null
            if ([int]$command.ExecuteScalar() -ne 1) { throw "$database second nominee decision/stock batch incorrect" }
            Write-Output "${database}: second nominee authorized selected officer's request via dashboard."
        }
        finally { $connection.Dispose() }
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
