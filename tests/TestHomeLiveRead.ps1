$ErrorActionPreference = 'Stop'
$source = (Resolve-Path 'tests\home-staging').Path
$target = Join-Path (Resolve-Path 'tests').Path 'home-live-staging'
New-Item -ItemType Directory -Path $target -Force | Out-Null
Copy-Item (Join-Path $source '*') $target -Recurse -Force
Copy-Item 'CG_Dashboard\Web.config' (Join-Path $target 'Web.config') -Force
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$target",'/port:13080','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 3
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest 'http://localhost:13080/FixtureSession.aspx?user=882403211v' -WebSession $session -UseBasicParsing | Out-Null
    $page = Invoke-WebRequest 'http://localhost:13080/Home.aspx' -WebSession $session -UseBasicParsing -TimeoutSec 120
    if ($page.BaseResponse.ResponseUri.AbsolutePath -ne '/Home.aspx') { throw 'Configured database Home render redirected unexpectedly.' }
    foreach ($name in @('Deployment','Whale Watching Monitoring Duty','Leisure Boats Yacht Movement','Court Details')) {
        if (-not $page.Content.Contains($name)) { throw "Missing existing dashboard panel: $name" }
    }
    if ($page.Content -match 'Server Error in|Parser Error|Exception Details') { throw 'Configured database Home render contained a runtime error.' }
    $emptyRows = ([regex]::Matches($page.Content,'No records for the selected date')).Count
    if ($emptyRows -eq 0) { throw 'Configured database report queries did not render empty-state rows.' }
    Write-Output "Configured-database Home rendered read-only with existing operational panels, $emptyRows empty report panels, and no page error."
} finally { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
