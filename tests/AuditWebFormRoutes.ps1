$ErrorActionPreference = 'Stop'
$site = (Resolve-Path (Join-Path $PSScriptRoot '..\CG_Dashboard')).Path
$pages = Get-ChildItem -LiteralPath $site -File -Filter '*.aspx'
$pageNames = @{}
foreach ($page in $pages) { $pageNames[$page.Name.ToLowerInvariant()] = $true }
$pattern = [regex]'(?i)(?:\b(?:href|NavigateUrl)\s*=\s*|\bResponse\.Redirect\s*\(\s*|\bwindow\.location(?:\.href)?\s*=\s*)["''](?<url>[^"''<>]+?\.aspx)(?:\?[^"'']*)?["'']'
$missing = @()
foreach ($file in (Get-ChildItem -LiteralPath $site -File | Where-Object { $_.Extension -in @('.aspx','.ascx','.master','.cs','.js') })) {
    $source = Get-Content -LiteralPath $file.FullName -Raw
    foreach ($match in $pattern.Matches($source)) {
        $url = [System.Net.WebUtility]::UrlDecode($match.Groups['url'].Value)
        if ($url.Contains('<%') -or $url.StartsWith('http', [StringComparison]::OrdinalIgnoreCase)) { continue }
        $name = [IO.Path]::GetFileName($url.Replace('\','/'))
        if ($name -and -not $pageNames.ContainsKey($name.ToLowerInvariant())) {
            $line = ($source.Substring(0, $match.Index).ToCharArray() | Where-Object { $_ -eq "`n" } | Measure-Object).Count + 1
            $missing += [pscustomobject]@{ Source=$file.Name; Line=$line; Route=$url }
        }
    }
}
$missing | Sort-Object Route,Source,Line -Unique | Format-Table -AutoSize
Write-Output ('Pages=' + $pages.Count + ' MissingRoutes=' + $missing.Count)
if ($missing.Count -gt 0) { throw 'One or more Web Forms routes have no matching page.' }
