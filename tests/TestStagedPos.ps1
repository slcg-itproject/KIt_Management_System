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

$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13069','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 2
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest -Uri 'http://localhost:13069/Home.aspx?user=TEST-SUB' -WebSession $session -UseBasicParsing | Out-Null
    foreach ($bar in @('Officers','SeniorSailors')) {
        $url = "http://localhost:13069/Bar_POS_Sales.aspx?bar=$bar"
        $page = Invoke-WebRequest -Uri $url -WebSession $session -UseBasicParsing
        $itemMatch = [regex]::Match($page.Content, '<option value="(\d+)">BEER L/L \(Bottle @ Rs\. 500\.00\)</option>')
        if (-not $itemMatch.Success) { throw "${bar}: oldest batch price not rendered in POS." }
        $item = [int]$itemMatch.Groups[1].Value
        $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$rblCustomerType' @{
            'ctl00$ContentPlaceHolder3$rblCustomerType' = 'DirectCash'
        }
        $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$ddlItem' @{
            'ctl00$ContentPlaceHolder3$ddlItem' = [string]$item
            'ctl00$ContentPlaceHolder3$rblCustomerType' = 'DirectCash'
        }
        $database = if ($bar -eq 'Officers') { 'OfficersBarDB' } else { 'SeniorSailorsBarDB' }
        $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
        try {
            $connection.Open()
            $command = $connection.CreateCommand()
            $command.CommandText = "SELECT COUNT(*) FROM dbo.Bar_Sales_Headers WHERE OperatorLoginID='TEST-SUB'"
            $before = [int]$command.ExecuteScalar()
            $values = @{
                'ctl00$ContentPlaceHolder3$ddlItem' = [string]$item
                'ctl00$ContentPlaceHolder3$txtQuantity' = '60'
                'ctl00$ContentPlaceHolder3$txtBillDate' = (Get-Date -Format 'yyyy-MM-dd')
                'ctl00$ContentPlaceHolder3$rblCustomerType' = 'DirectCash'
                'ctl00$ContentPlaceHolder3$txtCashReceived' = '40000'
            }
            $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$btnAddToCart' $values
            if (-not $page.Content.Contains('25,000.00') -or -not $page.Content.Contains('5,500.00')) {
                $page.Content -split "`n" | Where-Object { $_ -match 'alert|Invalid|available|stock|BEER L/L|25,000|5,500|30,500|Quantity' } | Select-Object -Last 20 | Write-Output
                throw "${bar}: FIFO price split missing from POS cart."
            }
            $page = Invoke-PostBack $page $url $session 'ctl00$ContentPlaceHolder3$btnProcessSale' $values
            $command.CommandText = "SELECT COUNT(*) FROM dbo.Bar_Sales_Headers WHERE OperatorLoginID='TEST-SUB'"
            if ([int]$command.ExecuteScalar() -ne $before + 1) {
                throw "${bar}: POS checkout did not create a sale."
            }
            $command.CommandText = @"
SELECT COUNT(*) FROM dbo.Bar_Sale_Batch_Allocations a
JOIN dbo.Bar_Sale_Details d ON d.SaleDetailID=a.SaleDetailID
JOIN dbo.Bar_Sales_Headers s ON s.SaleID=d.SaleID
WHERE s.SaleID=(SELECT MAX(SaleID) FROM dbo.Bar_Sales_Headers WHERE OperatorLoginID='TEST-SUB')
  AND d.ItemID=$item AND ((a.Quantity=50 AND d.UnitPrice=500) OR (a.Quantity=10 AND d.UnitPrice=550))
"@
            if ([int]$command.ExecuteScalar() -ne 2) {
                throw "${bar}: POS sale batch allocations or prices are incorrect."
            }
            Write-Output "${bar}: HTTP POS checkout issued 50 at Rs. 500 and 10 at Rs. 550."
        }
        finally { $connection.Dispose() }
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}

