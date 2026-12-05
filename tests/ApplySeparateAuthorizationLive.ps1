$ErrorActionPreference = 'Stop'
[xml]$config = Get-Content 'CG_Dashboard\Web.config'
$targets = @(
    @{ Name='CGDash'; Database='CG_Dashboard'; Script='CG_Dashboard_SQL\07_Separate_Bar_Stock_Authorization_Pages.sql' },
    @{ Name='OfficersBar'; Database='OfficersBarDB'; Script='CG_Dashboard_SQL\08_Bar_Adjustment_Batch_Allocations.sql' },
    @{ Name='SeniorSailorsBar'; Database='SeniorSailorsBarDB'; Script='CG_Dashboard_SQL\08_Bar_Adjustment_Batch_Allocations.sql' }
)
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
foreach ($target in $targets) {
    $entry = $config.configuration.connectionStrings.add | Where-Object name -eq $target.Name
    if (-not $entry) { throw "Connection missing: $($target.Name)" }
    $connection = New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandTimeout = 600
        $command.CommandText = 'SELECT DB_NAME()'
        if ($command.ExecuteScalar() -ne $target.Database) { throw "Unexpected database for $($target.Name)" }
        $command.CommandText = "SELECT TOP 1 physical_device_name FROM msdb.dbo.backupset s JOIN msdb.dbo.backupmediafamily m ON s.media_set_id=m.media_set_id WHERE database_name=DB_NAME() AND type='D' ORDER BY backup_finish_date DESC"
        $previousBackup = [string]$command.ExecuteScalar()
        if (-not $previousBackup) { throw "No established backup path for $($target.Database)" }
        $backupFolder = [System.IO.Path]::GetDirectoryName($previousBackup)
        $backupPath = [System.IO.Path]::Combine($backupFolder, $target.Database + '_PreSeparateAuthorization_' + $stamp + '.bak')
        $command.Parameters.Clear()
        $command.CommandText = "BACKUP DATABASE [$($target.Database)] TO DISK=@path WITH COPY_ONLY, INIT, CHECKSUM"
        $command.Parameters.AddWithValue('@path', $backupPath) | Out-Null
        $command.ExecuteNonQuery() | Out-Null
        $command.CommandText = 'RESTORE VERIFYONLY FROM DISK=@path WITH CHECKSUM'
        $command.ExecuteNonQuery() | Out-Null
        $command.Parameters.Clear()
        $command.CommandText = [System.IO.File]::ReadAllText((Resolve-Path $target.Script))
        $command.ExecuteNonQuery() | Out-Null
        Write-Output "$($target.Database): backup verified and migration applied"
    } finally { $connection.Dispose() }
}
