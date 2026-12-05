$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\login-staging').Path
$profile = Join-Path (Resolve-Path 'tests').Path 'login-cdp-profile'
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site",'/port:13076','/systray:false') -WindowStyle Hidden -PassThru
$browser = $null
$socket = $null
function Send-Cdp($id, $method, $parameters) {
    $message = @{id=$id;method=$method;params=$parameters} | ConvertTo-Json -Compress -Depth 8
    $bytes = [Text.Encoding]::UTF8.GetBytes($message)
    $socket.SendAsync((New-Object 'System.ArraySegment[byte]' -ArgumentList (,$bytes)),[System.Net.WebSockets.WebSocketMessageType]::Text,$true,[Threading.CancellationToken]::None).GetAwaiter().GetResult() | Out-Null
    while ($true) {
        $buffer = New-Object byte[] 262144
        $segment = New-Object 'System.ArraySegment[byte]' -ArgumentList (,$buffer)
        $received = $socket.ReceiveAsync($segment,[Threading.CancellationToken]::None).GetAwaiter().GetResult()
        if ($received.MessageType -eq [System.Net.WebSockets.WebSocketMessageType]::Close) { throw 'Browser DevTools socket closed.' }
        $response = [Text.Encoding]::UTF8.GetString($buffer,0,$received.Count) | ConvertFrom-Json
        if ($response.id -eq $id) {
            if ($response.error) { throw "Browser DevTools error: $($response.error.message)" }
            return $response
        }
    }
}
try {
    Start-Sleep -Seconds 2
    $browser = Start-Process -FilePath 'C:\Program Files\Google\Chrome\Application\chrome.exe' -ArgumentList @('--headless','--disable-gpu','--no-first-run',"--user-data-dir=$profile",'--remote-debugging-port=13077','--window-size=500,844','http://localhost:13076/UserLogin.aspx') -WindowStyle Hidden -PassThru
    $targets = $null
    for ($attempt=0; $attempt -lt 30 -and -not $targets; $attempt++) {
        try { $targets = Invoke-RestMethod 'http://localhost:13077/json/list' } catch { Start-Sleep -Milliseconds 300 }
    }
    $target = $targets | Where-Object { $_.url -like '*UserLogin.aspx*' } | Select-Object -First 1
    if (-not $target) { throw 'Login tab was not available to browser verification.' }
    $socket = New-Object System.Net.WebSockets.ClientWebSocket
    $socket.ConnectAsync([Uri]$target.webSocketDebuggerUrl,[Threading.CancellationToken]::None).GetAwaiter().GetResult()
    $result = Send-Cdp 1 'Runtime.evaluate' @{expression="(function(){var p=document.getElementById('TextBox2'),b=document.getElementById('passwordToggle');if(!p||!b)return 'missing';var initial=p.type;b.click();var shown=p.type+'|'+b.getAttribute('aria-label');b.click();return initial+'|'+shown+'|'+p.type+'|'+b.getAttribute('aria-label')})()";returnByValue=$true}
    if ($result.result.result.value -ne 'password|text|Hide password|password|Show password') { throw "Password toggle failed: $($result.result.result.value)" }
    $metrics = Send-Cdp 2 'Emulation.setDeviceMetricsOverride' @{width=390;height=844;deviceScaleFactor=1;mobile=$true}
    $layout = Send-Cdp 3 'Runtime.evaluate' @{expression="document.documentElement.scrollWidth+'|'+document.documentElement.clientWidth+'|'+document.querySelector('.login-card').getBoundingClientRect().width";returnByValue=$true}
    $parts = $layout.result.result.value.Split('|')
    if ([double]$parts[0] -gt [double]$parts[1]) { throw "Narrow mobile layout overflow: $($layout.result.result.value)" }
    Write-Output "Password visibility toggle and 390px mobile layout passed ($($layout.result.result.value))."
} finally {
    if ($socket) { $socket.Dispose() }
    if ($browser) { Stop-Process -Id $browser.Id -Force -ErrorAction SilentlyContinue }
    Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue
}
