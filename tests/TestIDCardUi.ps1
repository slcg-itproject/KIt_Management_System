$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site", '/port:13074', '/systray:false') -WindowStyle Hidden -PassThru
function Get-Page($session, $path) {
    try { return Invoke-WebRequest "http://localhost:13074/$path" -WebSession $session -UseBasicParsing }
    catch {
        $response = $_.Exception.Response
        if ($response) {
            $reader = New-Object IO.StreamReader($response.GetResponseStream())
            $body = $reader.ReadToEnd()
            $reader.Dispose()
            $matches = [regex]::Matches($body, '(?s)(Parser Error Message|Exception Details|<span><H1>).*?(</span>|</H1>)')
            foreach ($match in $matches) { Write-Output ([regex]::Replace($match.Value, '<[^>]+>', ' ')) }
            throw "HTTP $([int]$response.StatusCode) at $path"
        }
        throw
    }
}
try {
    Start-Sleep -Seconds 3
    foreach ($user in @('TEST-APP', 'TEST-APP2', 'TEST-OTHER', 'TEST-NO', '882403211v')) {
        $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        Get-Page $session "Home.aspx?user=$user" | Out-Null
        foreach ($page in @('IDCard_Media_Upload.aspx', 'IDCard_Printing.aspx')) {
            $result = Get-Page $session $page
            $content = $result.Content
            $alert = [regex]::Match($content, '(?s)<span[^>]*class="alert[^>]*>(.*?)</span>')
            Write-Output "$user $page $($result.StatusCode) final=$($result.BaseResponse.ResponseUri.AbsolutePath) ref=$($content.Contains('CARD-APPROVED-1')) pending=$($content.Contains('CARD-PENDING-1')) upload=$($content.Contains('Submit Photograph')) print=$($content.Contains('Print ID Card')) alert=$($alert.Groups[1].Value)"
            $allowed = if ($page -eq 'IDCard_Media_Upload.aspx') { $user -in @('TEST-APP','TEST-OTHER','882403211v') } else { $user -in @('TEST-APP2','TEST-OTHER','882403211v') }
            if ($allowed -ne ($result.BaseResponse.ResponseUri.AbsolutePath -eq "/$page")) { throw "$user $page access mismatch" }
            if ($allowed -and -not $content.Contains('CARD-APPROVED-2')) { throw "$user $page missing approved fixture" }
            if ($allowed -and -not $content.Contains('href="' + $page + '"')) { throw "$user $page navigation link missing" }
            if ($allowed -and $page -eq 'IDCard_Printing.aspx' -and $user -eq 'TEST-APP2' -and $content.Contains('href="IDCard_Media_Upload.aspx"')) { throw 'Printing-only user sees Media Unit link' }
            if ($page -eq 'IDCard_Printing.aspx' -and $allowed) {
                if (($user -eq 'TEST-OTHER') -eq $content.Contains('Print ID Card')) { throw "$user print action visibility mismatch" }
            }
        }
        if ($user -in @('TEST-APP','TEST-OTHER','882403211v')) {
            $result = Get-Page $session 'IDCard_Media_Upload.aspx?ref=CARD-APPROVED-2'
            if (($user -eq 'TEST-OTHER') -eq $result.Content.Contains('Submit Photograph')) { throw "$user upload action visibility mismatch" }
        }
        if ($user -in @('TEST-APP2','882403211v')) {
            $result = Get-Page $session 'IDCard_Printing.aspx?ref=CARD-APPROVED-2'
            if (-not $result.Content.Contains('Confirm Printed')) { throw "$user issue confirmation absent" }
            foreach ($side in @('front','back')) {
                $pdf = Get-Page $session "IDCard_Printing.aspx?ref=CARD-APPROVED-2&pdf=$side"
                if ($pdf.Headers['Content-Type'] -notlike 'application/pdf*' -or $pdf.RawContentLength -lt 5000) { throw "$side PDF endpoint failed" }
                Write-Output "$user $side PDF endpoint passed"
            }
        }
    }
} finally { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
