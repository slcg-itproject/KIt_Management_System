$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\home-staging').Path
$profile = Join-Path (Resolve-Path 'tests').Path 'home-cdp-profile'
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site",'/port:13078','/systray:false') -WindowStyle Hidden -PassThru
$browser = $null
$socket = $null
function Send-Cdp($id, $method, $parameters) {
    $message = @{id=$id;method=$method;params=$parameters} | ConvertTo-Json -Compress -Depth 8
    $bytes = [Text.Encoding]::UTF8.GetBytes($message)
    $socket.SendAsync((New-Object 'System.ArraySegment[byte]' -ArgumentList (,$bytes)),[System.Net.WebSockets.WebSocketMessageType]::Text,$true,[Threading.CancellationToken]::None).GetAwaiter().GetResult() | Out-Null
    while ($true) {
        $buffer = New-Object byte[] 262144
        $response = $socket.ReceiveAsync((New-Object 'System.ArraySegment[byte]' -ArgumentList (,$buffer)),[Threading.CancellationToken]::None).GetAwaiter().GetResult()
        if ($response.MessageType -eq [System.Net.WebSockets.WebSocketMessageType]::Close) { throw 'Browser socket closed.' }
        $data = [Text.Encoding]::UTF8.GetString($buffer,0,$response.Count) | ConvertFrom-Json
        if ($data.id -eq $id) {
            if ($data.error) { throw $data.error.message }
            return $data
        }
    }
}
function Evaluate($id, $expression) {
    $result = Send-Cdp $id 'Runtime.evaluate' @{expression=$expression;returnByValue=$true}
    return $result.result.result.value
}
try {
    Start-Sleep -Seconds 2
    $browser = Start-Process -FilePath 'C:\Program Files\Google\Chrome\Application\chrome.exe' -ArgumentList @('--headless','--disable-gpu','--no-first-run',"--user-data-dir=$profile",'--remote-debugging-port=13079','--window-size=1440,900','http://localhost:13078/FixtureSession.aspx?user=882403211v&return=1') -WindowStyle Hidden -PassThru
    $targets = $null
    for ($attempt=0; $attempt -lt 30 -and -not $targets; $attempt++) {
        try { $targets = Invoke-RestMethod 'http://localhost:13079/json/list' } catch { Start-Sleep -Milliseconds 300 }
    }
    $target = $targets | Where-Object { $_.url -like '*Home.aspx*' } | Select-Object -First 1
    if (-not $target) { throw 'Home tab missing.' }
    $socket = New-Object System.Net.WebSockets.ClientWebSocket
    $socket.ConnectAsync([Uri]$target.webSocketDebuggerUrl,[Threading.CancellationToken]::None).GetAwaiter().GetResult() | Out-Null
    $reset = Evaluate 0 "(function(){localStorage.removeItem('homeSidebarCollapsed');localStorage.removeItem('homeMenuGroups');document.body.classList.remove('sidebar-collapsed');document.getElementById('personnelSubMenu').classList.remove('show');document.querySelector('#sidebar-wrapper a[href=`"#personnelSubMenu`"]')?.setAttribute('aria-expanded','false');return true})()"
    $expanded = Evaluate 1 "(function(){var t=document.querySelector('#sidebar-wrapper a[href=`"#personnelSubMenu`"]');t.click();return document.getElementById('personnelSubMenu').classList.contains('show')+'|'+t.getAttribute('aria-expanded')})()"
    if ($expanded -ne 'true|true') { throw "Sidebar group did not expand: $expanded" }
    $collapsed = Evaluate 2 "(function(){document.getElementById('sidebarToggle').click();return document.body.classList.contains('sidebar-collapsed')})()"
    if ($collapsed -ne $true) { throw 'Desktop sidebar did not collapse.' }
    $metrics = Send-Cdp 3 'Emulation.setDeviceMetricsOverride' @{width=390;height=844;deviceScaleFactor=1;mobile=$true}
    $layout = Evaluate 4 "document.documentElement.scrollWidth+'|'+document.documentElement.clientWidth"
    $parts = $layout.Split('|')
    if ([double]$parts[0] -gt [double]$parts[1]) { throw "Mobile horizontal overflow: $layout" }
    $mobileOpen = Evaluate 5 "(function(){document.getElementById('sidebarToggle').click();return document.body.classList.contains('sidebar-open')+'|'+Math.round(document.getElementById('sidebar-wrapper').getBoundingClientRect().left)})()"
    if ($mobileOpen -ne 'true|0') { throw "Mobile sidebar did not open: $mobileOpen" }
    $linksOpen = Evaluate 6 "(function(){document.getElementById('homeLinksToggle').click();return document.body.classList.contains('top-links-open')})()"
    if ($linksOpen -ne $true) { throw 'Mobile top navigation did not open.' }
    Write-Output "Desktop group and sidebar toggles, mobile sidebar and top links, and 390px overflow check passed ($layout)."
} finally {
    if ($socket) { $socket.Dispose() }
    if ($browser) { Stop-Process -Id $browser.Id -Force -ErrorAction SilentlyContinue }
    Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue
}
