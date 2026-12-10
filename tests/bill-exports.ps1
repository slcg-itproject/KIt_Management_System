param([string]$BaseUrl='http://localhost:13068')
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'bill-http.ps1') -BaseUrl $BaseUrl
$exports=0
function Get-BillForm($response) {
    $form=@{}
    foreach($field in $response.InputFields){
        if($field.name -and $field.type -in @('hidden','text','date','number')){$form[$field.name]=$field.value}
    }
    foreach($select in [regex]::Matches($response.Content,'(?s)<select\b[^>]*name="([^"]+)"[^>]*>(.*?)</select>')){
        $options=[regex]::Matches($select.Groups[2].Value,'(?s)<option\b([^>]*)>(.*?)</option>')
        $selected=$options | Where-Object {$_.Groups[1].Value -match '\bselected\b'} | Select-Object -First 1
        if($null -eq $selected){$selected=$options | Select-Object -First 1}
        $value=[regex]::Match($selected.Groups[1].Value,'value="([^"]*)"').Groups[1].Value
        $form[$select.Groups[1].Value]=[System.Net.WebUtility]::HtmlDecode($value)
    }
    return $form
}
function Assert-Binary($response,[string]$kind,[string]$description){
    $bytes=$response.RawContentStream.ToArray()
    $signature=if($bytes.Length -ge 4){[Text.Encoding]::ASCII.GetString($bytes,0,4)}else{''}
    if(($kind -eq 'PDF' -and $signature -ne '%PDF') -or ($kind -eq 'Excel' -and -not $signature.StartsWith('PK'))){throw "Invalid $kind output for $description"}
    $script:exports++
    Write-Output "PASS: $description $kind export"
}
$reportUrl="$BaseUrl/Bill_Reports.aspx"
foreach($reportType in @('PaymentSummary','DetailedLedger','LocationCategory','TelUsage','RegisteredDirectory')){
    $page=Invoke-WebRequest $reportUrl -WebSession $webSession -UseBasicParsing -TimeoutSec 45
    $form=Get-BillForm $page
    $reportField=@($form.Keys | Where-Object {$_ -like '*$ddlReportType'})[0]
    $form[$reportField]=$reportType
    $form['__EVENTTARGET']=$reportField
    $form['__EVENTARGUMENT']=''
    $page=Invoke-WebRequest $reportUrl -Method Post -Body $form -WebSession $webSession -UseBasicParsing -TimeoutSec 45
    foreach($kind in @('Excel','PDF')){
        $form=Get-BillForm $page
        $button=$page.InputFields | Where-Object {$_.name -like $(if($kind -eq 'Excel'){'*$btnExportExcel'}else{'*$btnExportPdf'})} | Select-Object -First 1
        if($null -eq $button){throw 'Export button missing from report.'}
        $form[$button.name]=$button.value
        $form['__EVENTTARGET']=''
        $result=Invoke-WebRequest $reportUrl -Method Post -Body $form -WebSession $webSession -UseBasicParsing -TimeoutSec 45
        Assert-Binary $result $kind $reportType
    }
}
$paymentUrl="$BaseUrl/Bill_Payment.aspx"
$payment=Invoke-WebRequest $paymentUrl -WebSession $webSession -UseBasicParsing -TimeoutSec 45
foreach($kind in @('Excel','PDF')){
    $suffix=if($kind -eq 'Excel'){'lnkExportExcel'}else{'lnkExportPdf'}
    $targets=[regex]::Matches([System.Net.WebUtility]::HtmlDecode($payment.Content),"__doPostBack\('([^']+$suffix)'\s*,\s*'[^']*'\)")
    if($targets.Count -ne 4){throw "Expected four isolated local format fixtures; found $($targets.Count)."}
    foreach($target in $targets){
        $form=Get-BillForm $payment
        $form['__EVENTTARGET']=$target.Groups[1].Value
        $form['__EVENTARGUMENT']=''
        $result=Invoke-WebRequest $paymentUrl -Method Post -Body $form -WebSession $webSession -UseBasicParsing -TimeoutSec 45
        Assert-Binary $result $kind 'Local invoice format'
    }
}
$document=Invoke-WebRequest "$BaseUrl/Bill_Document.ashx?id=1" -WebSession $webSession -UseBasicParsing -TimeoutSec 45
Assert-Binary $document 'PDF' 'Authenticated supporting document'
Write-Output "$exports published-release export/document checks passed using local fixtures only."
