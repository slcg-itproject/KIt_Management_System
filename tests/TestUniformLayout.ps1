param([switch]$VisualOnly)
$ErrorActionPreference = 'Stop'
$testRoot = (Resolve-Path 'tests').Path
$source = (Resolve-Path 'CG_Dashboard').Path
$stage = [IO.Path]::GetFullPath((Join-Path $testRoot 'uniform-layout-staging'))
if (-not $stage.StartsWith($testRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe staging path' }
if (Test-Path -LiteralPath $stage) { throw 'Uniform layout staging already exists' }
$edge = 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
if (-not (Test-Path -LiteralPath $edge)) { throw 'Microsoft Edge is unavailable' }
$pages = @('Uniform_Handover','Uniform_Return','Uniform_Handover_Approval',
    'Uniform_Handover_Inspection','Uniform_Reusable_Stock','Uniform_Destroyed_Items',
    'Uniform_Issue_History','Uniform_Handover_Report','Uniform_Issue')
$server = $null
try {
    New-Item -ItemType Directory -Path $stage, (Join-Path $stage 'bin') | Out-Null
    Copy-Item (Join-Path $source 'Web.config'), (Join-Path $source 'Global.asax') $stage
    Copy-Item (Join-Path $source 'bin\*') (Join-Path $stage 'bin') -Recurse
    foreach ($folder in @('bootstrap','css','datatables','fontawesome','Content')) {
        $path = Join-Path $source $folder
        if (Test-Path -LiteralPath $path) { Copy-Item -LiteralPath $path -Destination $stage -Recurse }
    }
    foreach ($page in $pages) { Copy-Item (Join-Path $source ($page + '.aspx')) $stage }
    $master = Get-Content (Join-Path $source 'Site1.Master') -Raw
    $probe = @'
<script>
window.addEventListener('load', function () {
    var main = document.getElementById('page-content-wrapper');
    var side = document.getElementById('sidebar-wrapper');
    var card = main && main.querySelector('.card, .issue-container');
    var a = main && main.getBoundingClientRect();
    var b = side && !side.classList.contains('d-none') && side.getBoundingClientRect();
    var c = card && card.getBoundingClientRect();
    var marker = document.createElement('div');
    marker.id = 'layout-metrics';
    marker.setAttribute('data-debug', [document.body.className,
        window.matchMedia('(max-width: 920px)').matches,
        window.matchMedia('(max-width: 600px)').matches,
        getComputedStyle(document.getElementById('wrapper')).display].join('|'));
    marker.textContent = [window.innerWidth, document.documentElement.scrollWidth,
        a ? Math.round(a.left) : -1, a ? Math.round(a.right) : -1,
        b ? Math.round(b.right) : -1, c ? Math.round(c.right) : -1].join('|');
    document.body.appendChild(marker);
});
</script>
'@
    $master = $master.Replace('</body>', $probe + '</body>')
    Set-Content (Join-Path $stage 'Site1.Master') $master
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e) {
    Session["NIC_Number"] = "882403211v";
    Session["Login_ID"] = "882403211v";
    Session["User_type"] = "Admin";
    CG_Dashboard.AccessControlService.InvalidateCurrentSession();
    string next = Request.QueryString["next"];
    if (!string.IsNullOrEmpty(next) && next.StartsWith("Uniform_") && next.EndsWith(".aspx"))
        Response.Redirect("~/" + next, false);
}
</script>
'@ | Set-Content (Join-Path $stage 'UserLogin.aspx')
    '<%@ Page Language="C#" %>Access denied' | Set-Content (Join-Path $stage 'AccessDenied.aspx')
    $server = Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' `
        -ArgumentList @("/path:$stage", '/port:13172', '/systray:false') -WindowStyle Hidden -PassThru
    Start-Sleep -Seconds 4
    $cases = foreach ($page in $pages) { [pscustomobject]@{Page=$page; Width=1366; Height=768} }
    $cases += foreach ($size in @(@(1920,1080),@(1280,720),@(768,900),@(390,844))) {
        foreach ($page in @('Uniform_Handover','Uniform_Handover_Approval','Uniform_Handover_Inspection','Uniform_Issue_History')) {
            [pscustomobject]@{Page=$page; Width=$size[0]; Height=$size[1]}
        }
    }
    if ($VisualOnly) {
        $cases = @(
            [pscustomobject]@{Page='Uniform_Handover'; Width=390; Height=844}
        )
    }
    foreach ($case in $cases) {
        $profile = Join-Path $stage 'edge-profile'
        $url = 'http://localhost:13172/UserLogin.aspx?next=' + $case.Page + '.aspx'
        $stdout = Join-Path $stage 'edge-out.html'
        $stderr = Join-Path $stage 'edge-err.txt'
        $browser = Start-Process -FilePath $edge -ArgumentList @('--headless=new','--disable-gpu',
            '--no-first-run','--no-default-browser-check','--disable-background-networking',
            '--virtual-time-budget=4000',"--user-data-dir=$profile",
            "--window-size=$($case.Width),$($case.Height)",'--dump-dom',$url) `
            -WindowStyle Hidden -RedirectStandardOutput $stdout -RedirectStandardError $stderr -PassThru -Wait
        $html = Get-Content -LiteralPath $stdout -Raw
        $match = [regex]::Match($html, 'id="layout-metrics"[^>]*>([0-9|\-]+)</div>')
        if (-not $match.Success) { throw "Browser did not render $($case.Page) at $($case.Width)x$($case.Height)" }
        if ($VisualOnly) { Write-Output ([regex]::Match($html, 'data-debug="([^"]+)"').Groups[1].Value) }
        $numbers = @($match.Groups[1].Value.Split('|') | ForEach-Object { [int]$_ })
        $sideBySide = [regex]::Match($html, 'data-debug="([^"]+)"').Groups[1].Value.EndsWith('|flex')
        if ($numbers[1] -gt $numbers[0] + 2 -or $numbers[3] -gt $numbers[0] + 2 -or
            $numbers[5] -gt $numbers[0] + 2 -or
            ($sideBySide -and $numbers[4] -gt 0 -and $numbers[2] -lt $numbers[4] - 2)) {
            throw "Layout overflow: $($case.Page) $($case.Width)x$($case.Height) metrics=$($match.Groups[1].Value)"
        }
        Write-Output "$($case.Page) $($case.Width)x$($case.Height) OK ($($match.Groups[1].Value))"
        if ($VisualOnly) {
            $image = Join-Path $testRoot ("uniform-layout-$($case.Page)-$($case.Width).png")
            $capture = Start-Process -FilePath $edge -ArgumentList @('--headless=new','--disable-gpu',
                '--no-first-run','--no-default-browser-check','--disable-background-networking',
                '--virtual-time-budget=4000',"--user-data-dir=$profile",
                "--window-size=$($case.Width),$($case.Height)","--screenshot=$image",$url) `
                -WindowStyle Hidden -PassThru -Wait
            if (-not (Test-Path -LiteralPath $image)) { throw "Screenshot missing: $image" }
            Write-Output "Screenshot: $image"
        }
    }
} finally {
    if ($server) { Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue }
    if (Test-Path -LiteralPath $stage) {
        for ($attempt=0; $attempt -lt 5; $attempt++) {
            try { Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction Stop; break }
            catch { Start-Sleep -Seconds 2 }
        }
    }
    if (Test-Path -LiteralPath $stage) { Write-Warning 'Layout staging directory remains in tests.' }
}
