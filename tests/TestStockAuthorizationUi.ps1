$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$exe = 'C:\Program Files (x86)\IIS Express\iisexpress.exe'
$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13071','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 2
    foreach ($user in @('TEST-ADMIN','TEST-APP','TEST-APP2','TEST-OTHER')) {
        $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        Invoke-WebRequest "http://localhost:13071/Home.aspx?user=$user" -WebSession $session -UseBasicParsing | Out-Null
        foreach ($page in @('Stock_Authorization_Management.aspx','Stock_Authorization_Dashboard.aspx')) {
            $request = [System.Net.WebRequest]::Create("http://localhost:13071/$page")
            $request.CookieContainer = $session.Cookies
            $request.AllowAutoRedirect = $false
            try { $response = $request.GetResponse() }
            catch [System.Net.WebException] { $response = $_.Exception.Response }
            $status = [int]$response.StatusCode
            $response.Close()
            $expected = if ($page -eq 'Stock_Authorization_Management.aspx') {
                if ($user -eq 'TEST-ADMIN') { 200 } else { 302 }
            } else {
                if ($user -eq 'TEST-OTHER') { 302 } else { 200 }
            }
            if ($status -ne $expected) { throw "$user $page expected $expected, got $status" }
            Write-Output "$user $page HTTP $status"
        }
    }
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
