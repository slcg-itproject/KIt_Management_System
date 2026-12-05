$ErrorActionPreference = 'Stop'
$sourcePath = 'D:\ONGOING\CG_Dashboard\IT Equipment Management System For Many Users.accdb'
$copyPath = Join-Path $PSScriptRoot 'equipment-inspection-copy.accdb'
$outputPath = Join-Path $PSScriptRoot 'equipment-access-objects.json'
$exportPath = Join-Path $PSScriptRoot 'equipment-access-exports'
New-Item -ItemType Directory -Path $exportPath -Force | Out-Null
if (-not (Test-Path -LiteralPath $copyPath)) { Copy-Item -LiteralPath $sourcePath -Destination $copyPath }
$result = [ordered]@{ Forms = @(); Reports = @(); Macros = @(); Modules = @(); Queries = @(); Relations = @(); Errors = @() }
$app = $null
try {
    $app = New-Object -ComObject Access.Application
    $app.Visible = $false
    $app.OpenCurrentDatabase($copyPath)
    foreach ($kind in @('Forms','Reports','Macros','Modules')) {
        $collection = $app.CurrentProject."All$kind"
        foreach ($item in $collection) {
            $name = [string]$item.Name
            $result[$kind] += $name
            try {
                $type = switch ($kind) { 'Forms' { 2 } 'Reports' { 3 } 'Macros' { 4 } 'Modules' { 5 } }
                $safeName = [regex]::Replace($name, '[^A-Za-z0-9_-]', '_')
                $app.SaveAsText($type, $name, (Join-Path $exportPath "$kind-$safeName.txt"))
            } catch { $result.Errors += "Export $kind $name : $($_.Exception.Message)" }
        }
    }
    foreach ($query in $app.CurrentDb().QueryDefs) {
        $name = [string]$query.Name
        if (-not $name.StartsWith('~')) { $result.Queries += [ordered]@{ Name = $name; Sql = [string]$query.SQL } }
    }
    foreach ($relation in $app.CurrentDb().Relations) {
        $fields = @()
        foreach ($field in $relation.Fields) { $fields += [ordered]@{ Parent = [string]$field.Name; Child = [string]$field.ForeignName } }
        $result.Relations += [ordered]@{ Name = [string]$relation.Name; ParentTable = [string]$relation.Table; ChildTable = [string]$relation.ForeignTable; Attributes = $relation.Attributes; Fields = $fields }
    }
} catch { $result.Errors += $_.Exception.Message }
finally {
    if ($app) {
        try { $app.CloseCurrentDatabase() } catch {}
        try { $app.Quit() } catch {}
        [Runtime.InteropServices.Marshal]::FinalReleaseComObject($app) | Out-Null
    }
}
$result | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $outputPath -Encoding UTF8
Write-Output "Objects written to $outputPath"
Write-Output "Forms=$($result.Forms.Count) Reports=$($result.Reports.Count) Macros=$($result.Macros.Count) Modules=$($result.Modules.Count) Queries=$($result.Queries.Count) Relations=$($result.Relations.Count)"
$result.Errors | ForEach-Object { Write-Output "Inspection issue: $_" }
