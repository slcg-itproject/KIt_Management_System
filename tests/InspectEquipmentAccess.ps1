$ErrorActionPreference = 'Stop'
$sourcePath = 'D:\ONGOING\CG_Dashboard\IT Equipment Management System For Many Users.accdb'
$outputPath = Join-Path $PSScriptRoot 'equipment-access-schema.json'
$result = [ordered]@{ Source = [IO.Path]::GetFileName($sourcePath); Tables = @(); Views = @(); Columns = @(); Indexes = @(); ForeignKeys = @(); SchemaCollections = @(); Errors = @() }
$connection = New-Object System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.16.0;Data Source=$sourcePath;Mode=Read;")
try {
    $connection.Open()
    $result.SchemaCollections = @($connection.GetSchema('MetaDataCollections') | ForEach-Object { $_.CollectionName })
    $objects = $connection.GetSchema('Tables')
    foreach ($row in $objects.Rows) {
        $name = [string]$row['TABLE_NAME']
        $type = [string]$row['TABLE_TYPE']
        if ($name.StartsWith('MSys') -or $name.StartsWith('~')) { continue }
        if ($type -eq 'TABLE') {
            $count = $null
            try {
                $command = $connection.CreateCommand()
                $command.CommandText = 'SELECT COUNT(*) FROM [' + $name.Replace(']', ']]') + ']'
                $count = [int]$command.ExecuteScalar()
            } catch { $result.Errors += "Count $name : $($_.Exception.Message)" }
            $result.Tables += [ordered]@{ Name = $name; Count = $count }
        } elseif ($type -eq 'VIEW') { $result.Views += $name }
    }
    foreach ($collection in @('Columns','Indexes','Foreign_Keys')) {
        if ($result.SchemaCollections -notcontains $collection) { continue }
        try {
            $rows = $connection.GetSchema($collection)
            foreach ($row in $rows.Rows) {
                $table = @{}
                foreach ($col in $rows.Columns) {
                    if ($col.ColumnName -match 'TABLE_NAME|COLUMN_NAME|DATA_TYPE|CHARACTER_MAXIMUM_LENGTH|IS_NULLABLE|ORDINAL_POSITION|INDEX_NAME|PRIMARY_KEY|UNIQUE|FKEY|PK_TABLE|FK_TABLE|UPDATE_RULE|DELETE_RULE') {
                        $value = $row[$col.ColumnName]
                        if ($value -ne [DBNull]::Value) { $table[$col.ColumnName] = $value }
                    }
                }
                if ($table.TABLE_NAME -and -not ([string]$table.TABLE_NAME).StartsWith('MSys')) {
                    $result[$collection -replace 'Foreign_Keys','ForeignKeys'] += $table
                }
            }
        } catch { $result.Errors += "$collection : $($_.Exception.Message)" }
    }
} catch { $result.Errors += "Connection : $($_.Exception.Message)" }
finally { try { $connection.Close() } catch {} }
$result | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $outputPath -Encoding UTF8
Write-Output "Schema written to $outputPath"
Write-Output "Tables=$($result.Tables.Count) Views=$($result.Views.Count) Columns=$($result.Columns.Count) Indexes=$($result.Indexes.Count) ForeignKeys=$($result.ForeignKeys.Count)"
if ($result.Errors.Count) { $result.Errors | ForEach-Object { Write-Output "Inspection issue: $_" } }
