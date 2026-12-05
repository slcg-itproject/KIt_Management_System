$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\login-staging').Path
$chrome = 'C:\Program Files\Google\Chrome\Application\chrome.exe'
$profile = Join-Path (Resolve-Path 'tests').Path 'login-chrome-profile'
$server = Start-Process -FilePath 'C:\Program Files (x86)\IIS Express\iisexpress.exe' -ArgumentList @("/path:$site",'/port:13076','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 3
    foreach ($view in @(@{Name='desktop';Width=1440;Height=900},@{Name='mobile';Width=500;Height=844})) {
        $output = Join-Path (Resolve-Path 'tests').Path ("login-" + $view.Name + '.png')
        $arguments = @('--headless','--disable-gpu','--no-first-run','--hide-scrollbars',"--user-data-dir=$profile", "--window-size=$($view.Width),$($view.Height)","--screenshot=$output",'--virtual-time-budget=3000','http://localhost:13076/UserLogin.aspx')
        & $chrome $arguments | Out-Null
        if (-not (Test-Path $output)) { throw "Missing $($view.Name) screenshot" }
        Write-Output "$($view.Name) screenshot: $output"
    }
} finally { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
