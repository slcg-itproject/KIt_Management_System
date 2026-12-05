$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$exe = 'C:\Program Files (x86)\IIS Express\iisexpress.exe'

function Invoke-PostBack($page, $url, $session, $target, $values) {
    $fields = @{}
    foreach ($field in $page.InputFields) {
        if ($field.Type -eq 'hidden' -and $field.Name) { $fields[$field.Name] = $field.Value }
    }
    $fields['__EVENTTARGET'] = $target
    $fields['__EVENTARGUMENT'] = ''
    foreach ($key in $values.Keys) { $fields[$key] = $values[$key] }
    $pairs = foreach ($entry in $fields.GetEnumerator()) {
        [Uri]::EscapeDataString($entry.Key) + '=' + [Uri]::EscapeDataString([string]$entry.Value)
    }
    Invoke-WebRequest -Uri $url -Method Post -Body ($pairs -join '&') -ContentType 'application/x-www-form-urlencoded' -WebSession $session -UseBasicParsing
}

$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13070','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 2
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest -Uri 'http://localhost:13070/Home.aspx?user=TEST-SUB' -WebSession $session -UseBasicParsing | Out-Null
    foreach ($bar in @('Officers','SeniorSailors')) {
        $url = "http://localhost:13070/Bar_Purchase_Management.aspx?bar=$bar"
        $page = Invoke-WebRequest -Uri $url -WebSession $session -UseBasicParsing
        if (-not $page.Content.Contains('TEST-APP')) { throw "${bar}: eligible officer missing from purchase form." }
        $officerOption = [regex]::Match($page.Content, '<option value="(TEST-APP\s*)">')
        if (-not $officerOption.Success) { throw "${bar}: nominated officer option missing." }
        $database = if ($bar -eq 'Officers') { 'OfficersBarDB' } else { 'SeniorSailorsBarDB' }
        $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
        try {
            $connection.Open()
            $command = $connection.CreateCommand()
            $command.CommandText = "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 AND SalesUnit='Bottle' AND ItemName<>'BEER L/L' ORDER BY ItemID"
            $item = [int]$command.ExecuteScalar()
            $command.CommandText = 'SELECT TOP 1 SupplierID FROM dbo.Bar_Suppliers ORDER BY SupplierID'
            $supplier = [int]$command.ExecuteScalar()
            $invoice = 'HTTP-' + $bar.Substring(0,1) + '-' + [guid]::NewGuid().ToString('N').Substring(0,10)
            $values = @{
                'ctl00$ContentPlaceHolder3$txtInvoiceNo' = $invoice
                'ctl00$ContentPlaceHolder3$txtInvoiceDate' = (Get-Date -Format 'yyyy-MM-dd')
                'ctl00$ContentPlaceHolder3$ddlSupplier' = [string]$supplier
                'ctl00$ContentPlaceHolder3$ddlPaymentMethod' = 'Credit'
                'ctl00$ContentPlaceHolder3$ddlApprovingOfficer' = $officerOption.Groups[1].Value
                'ctl00$ContentPlaceHolder3$ddlPurchaseItem' = [string]$item
            }
            $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$ddlPurchaseItem' $values
            $values['ctl00$ContentPlaceHolder3$txtReceivedQty'] = '3'
            $values['ctl00$ContentPlaceHolder3$txtUnitCost'] = '120'
            $values['ctl00$ContentPlaceHolder3$txtBatchSellingPrice'] = '175'
            $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$btnAddInvoiceItem' $values
            if (-not $page.Content.Contains('175.00') -or -not $page.Content.Contains('360.00')) {
                throw "${bar}: invoice line or selling price missing from purchase form."
            }
            $values['ctl00$ContentPlaceHolder3$ddlPurchaseItem'] = '0'
            $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$btnSavePurchaseInvoice' $values
            $command.CommandText = @"
SELECT COUNT(*) FROM dbo.Bar_Purchases p
JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseID=p.PurchaseID
WHERE p.InvoiceNumber='$invoice' AND p.ApprovalStatus='Pending' AND p.ApproverNIC='TEST-APP'
  AND pi.ItemID=$item AND pi.ReceivedQuantity=3 AND pi.UnitCostPrice=120
  AND pi.SellingPricePerSalesUnit=175
"@
            if ([int]$command.ExecuteScalar() -ne 1) {
                throw "${bar}: HTTP purchase submission did not save a pending price-bearing line."
            }
            $command.CommandText = "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID WHERE p.InvoiceNumber='$invoice'"
            if ([int]$command.ExecuteScalar() -ne 0) { throw "${bar}: pending purchase increased stock." }
            Write-Output "${bar}: HTTP purchase saved pending with selling price and no stock update ($invoice)."
        }
        finally { $connection.Dispose() }
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
