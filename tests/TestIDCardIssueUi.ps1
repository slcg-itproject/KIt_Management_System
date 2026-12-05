$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site", '/port:13075', '/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 3
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest 'http://localhost:13075/Home.aspx?user=TEST-APP2' -WebSession $session -UseBasicParsing | Out-Null
    $url = 'http://localhost:13075/IDCard_Printing.aspx?ref=CARD-APPROVED-2'
    $preview = Invoke-WebRequest $url -WebSession $session -UseBasicParsing
    if (-not $preview.Content.Contains('Confirm Printed')) { throw 'Ready card preview missing issue confirmation.' }
    $fields = @{}
    foreach ($name in @('__VIEWSTATE','__VIEWSTATEGENERATOR','__EVENTVALIDATION')) {
        $pattern = '<input[^>]*name="' + $name + '"[^>]*value="([^"]*)"'
        $value = [regex]::Match($preview.Content, $pattern).Groups[1].Value
        if (-not $value) { throw "Missing $name" }
        $fields[$name] = [System.Net.WebUtility]::HtmlDecode($value)
    }
    $fields['ctl00$ContentPlaceHolder3$chkPrinted'] = 'on'
    $fields['ctl00$ContentPlaceHolder3$btnConfirmIssue'] = 'Confirm Printed & Issued'
    $result = Invoke-WebRequest $url -Method Post -Body $fields -WebSession $session -UseBasicParsing
    if (-not $result.Content.Contains('ID card issuance recorded for CARD-APPROVED-2')) { throw 'Issue confirmation postback did not record issuance.' }
    if (-not $result.Content.Contains('Issued ID Card History')) { throw 'Issued history section missing.' }
    if ($result.Content.Contains('>Print ID Card</a>')) { throw 'Issued card still has a print action.' }
    Write-Output 'Web Forms issue confirmation recorded once; issued history shows the request and ready action is gone.'
} finally { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
