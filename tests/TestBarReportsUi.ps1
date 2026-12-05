$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$process = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site",'/port:13072','/systray:false') -WindowStyle Hidden -PassThru
function PostBack($session, $url, $page, [string]$target, $fields) {
    $body = @{}
    foreach ($m in [regex]::Matches($page.Content, '<input[^>]*type="hidden"[^>]*>')) {
        $n = [regex]::Match($m.Value, 'name="([^"]+)"')
        $v = [regex]::Match($m.Value, 'value="([^"]*)"')
        if ($n.Success) { $body[$n.Groups[1].Value] = [System.Net.WebUtility]::HtmlDecode($v.Groups[1].Value) }
    }
    foreach ($m in [regex]::Matches($page.Content, '(?s)<select[^>]*name="([^"]+)"[^>]*>(.*?)</select>')) {
        $options = [regex]::Matches($m.Groups[2].Value, '<option[^>]*value="([^"]*)"[^>]*>')
        if ($options.Count -gt 0) {
            $selected = $options | Where-Object { $_.Value -match 'selected' } | Select-Object -First 1
            if (-not $selected) { $selected = $options[0] }
            $body[$m.Groups[1].Value] = [System.Net.WebUtility]::HtmlDecode($selected.Groups[1].Value)
        }
    }
    $body['__EVENTTARGET'] = 'ctl00$ContentPlaceHolder3$' + $target
    $body['__EVENTARGUMENT'] = ''
    foreach ($key in $fields.Keys) { $body['ctl00$ContentPlaceHolder3$' + $key] = $fields[$key] }
    $response = Invoke-WebRequest $url -WebSession $session -UseBasicParsing -Method Post -Body $body
    if ($response.Content -match 'Error (generating|loading|calculating|searching)|Server Error|Invalid column|Conversion failed') {
        throw "$target returned a report error: $($Matches[0])"
    }
    return $response
}
try {
    Start-Sleep -Seconds 2
    foreach ($bar in @('Officers','SeniorSailors')) {
        $db = if ($bar -eq 'Officers') { 'OfficersBarDB' } else { 'SeniorSailorsBarDB' }
        $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$db;Integrated Security=True;Encrypt=False")
        try {
            $connection.Open()
            $command = $connection.CreateCommand()
            $command.CommandText = "SELECT TOP 1 ItemName FROM dbo.Bar_Items WHERE ItemName LIKE 'REPORT-FIXTURE-%' ORDER BY ItemID DESC"
            $fixtureName = [string]$command.ExecuteScalar()
        } finally { $connection.Dispose() }
        if (-not $fixtureName) { throw "$bar report fixture missing; run BarIntegrationHarness first" }
        $suffix = $fixtureName.Substring($fixtureName.LastIndexOf('-') + 1)
        $receipt = 'RF-' + $suffix
        $customer = 'REPORT-CUST-' + $suffix
        $cashRef = 'RF-CASH-' + $suffix
        $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        Invoke-WebRequest "http://localhost:13072/Home.aspx?user=TEST-APP&bar=$bar" -WebSession $session -UseBasicParsing | Out-Null
        $url = "http://localhost:13072/Bar_Reports.aspx?bar=$bar"
        $page = Invoke-WebRequest $url -WebSession $session -UseBasicParsing
        $month = Get-Date -Format 'yyyy-MM'
        $today = Get-Date -Format 'yyyy-MM-dd'
        $start = Get-Date -Format 'yyyy-MM-01'
        $cases = @(
            @{ tab='tabBtnCrossAccount'; action='btnGenerateCrossAccount'; export='btnExportCrossExcel'; fields=@{txtCrossMonth=$month} },
            @{ tab='tabBtnDailySales'; action='btnFilterDailySales'; export='btnExportDailySalesExcel'; fields=@{txtSalesFromDate=$start;txtSalesToDate=$today;ddlSalesTypeFilter='ALL'} },
            @{ tab='tabBtnCashBook'; action=''; export='btnExportCashExcel'; fields=@{} },
            @{ tab='tabBtnProfitLoss'; action='btnGeneratePL'; fields=@{txtPLMonth=$month} },
            @{ tab='tabBtnMemberStatement'; action='btnSearchMemberStatement'; fields=@{txtMemberStatementSearch=$customer} }
        )
        foreach ($case in $cases) {
            $page = PostBack $session $url $page $case.tab @{}
            if ($case.action) { $page = PostBack $session $url $page $case.action $case.fields }
            Write-Output "$bar $($case.tab) $($case.action) HTTP $($page.StatusCode)"
            if ($case.tab -eq 'tabBtnProfitLoss') {
                $values = @{}
                foreach ($field in @('lblPLGrossRevenue','lblPLCostOfSales','lblPLGrossProfit','lblPLDamageLoss','lblPLNetSurplus')) {
                    $match = [regex]::Match($page.Content, 'id="[^"]*' + $field + '"[^>]*>([^<]+)')
                    if (-not $match.Success) { throw "$bar $field missing" }
                    $values[$field] = [decimal]::Parse(($match.Groups[1].Value -replace ',',''), [System.Globalization.CultureInfo]::InvariantCulture)
                }
                if ($values.lblPLGrossRevenue -lt 3600 -or
                    $values.lblPLGrossRevenue - $values.lblPLCostOfSales -ne $values.lblPLGrossProfit -or
                    $values.lblPLGrossProfit - $values.lblPLDamageLoss -ne $values.lblPLNetSurplus) {
                    throw "$bar Profit & Loss totals are inconsistent"
                }
                Write-Output "$bar Profit & Loss totals reconcile"
            }
            if ($case.tab -eq 'tabBtnMemberStatement') {
                if ($page.Content -notmatch [regex]::Escape($receipt) -or
                    $page.Content -notmatch 'window.print\(\)' -or
                    $page.Content -notmatch '3,600.00') {
                    throw "$bar member statement amount or print control incorrect"
                }
                Write-Output "$bar member statement amount and print control verified"
            }
            if ($case.export) {
                $csv = PostBack $session $url $page $case.export @{}
                if ($csv.Headers['Content-Type'] -notmatch 'text/csv' -or $csv.Content.Length -eq 0) {
                    throw "$bar $($case.export) did not return CSV"
                }
                Write-Output "$bar $($case.export) CSV $($csv.Content.Length) bytes"
                if ($case.export -eq 'btnExportCrossExcel') {
                    $rows = @($csv.Content | ConvertFrom-Csv)
                    $row = $rows | Where-Object { $_.'Item Name' -eq $fixtureName } | Select-Object -First 1
                    if (-not $row) { throw "$bar fixture missing from stock cross account" }
                    $culture = [System.Globalization.CultureInfo]::InvariantCulture
                    $expected = @{
                        'Purchases (+)'=15; 'Sales (-)'=7; 'Closing Stock'=8; 'Available Now'=8;
                        'Revenue (Rs.)'=3600; 'COGS (Rs.)'=2900; 'Gross Profit (Rs.)'=700
                    }
                    foreach ($field in $expected.Keys) {
                        $actual = [decimal]::Parse(($row.$field -replace ',',''), $culture)
                        if ($actual -ne $expected[$field]) { throw "$bar $field expected $($expected[$field]), got $actual" }
                    }
                    Write-Output "$bar cross account fixture quantities and FIFO values verified"
                }
                if ($case.export -eq 'btnExportDailySalesExcel') {
                    $row = @($csv.Content | ConvertFrom-Csv) | Where-Object { $_.'Receipt No' -eq $receipt } | Select-Object -First 1
                    if (-not $row -or $row.'Amount (Rs.)' -ne '3,600.00') { throw "$bar daily sale fixture missing or amount incorrect" }
                    Write-Output "$bar daily sale fixture verified"
                }
                if ($case.export -eq 'btnExportCashExcel') {
                    $row = @($csv.Content | ConvertFrom-Csv) | Where-Object { $_.'Ref No' -eq $cashRef } | Select-Object -First 1
                    if (-not $row) { throw "$bar approved cash purchase missing from cashbook" }
                    Write-Output "$bar cashbook purchase fixture verified"
                }
            }
        }
    }
}
finally { if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force } }
