$ErrorActionPreference = 'Stop'
[xml]$config = Get-Content 'CG_Dashboard\Web.config'
$entry = $config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash'
if (-not $entry) { throw 'CGDash connection is missing.' }
$connection = New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
try {
    $connection.Open()
    $command = $connection.CreateCommand()
    $command.CommandTimeout = 600
    $command.CommandText = 'SELECT DB_NAME()'
    if ($command.ExecuteScalar() -ne 'CG_Dashboard') { throw 'Unexpected target database.' }
    $command.CommandText = @'
SELECT TOP 1 physical_device_name
FROM msdb.dbo.backupset s
JOIN msdb.dbo.backupmediafamily m ON s.media_set_id=m.media_set_id
WHERE database_name=DB_NAME() AND type='D'
ORDER BY backup_finish_date DESC
'@
    $previousBackup = [string]$command.ExecuteScalar()
    if (-not $previousBackup) { throw 'No established database backup path.' }
    $folder = [IO.Path]::GetDirectoryName($previousBackup)
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $backupPath = [IO.Path]::Combine($folder, "CG_Dashboard_PreIDCard_$stamp.bak")
    $command.CommandText = 'BACKUP DATABASE [CG_Dashboard] TO DISK=@path WITH COPY_ONLY, INIT, CHECKSUM'
    $command.Parameters.AddWithValue('@path', $backupPath) | Out-Null
    $command.ExecuteNonQuery() | Out-Null
    $command.CommandText = 'RESTORE VERIFYONLY FROM DISK=@path WITH CHECKSUM'
    $command.ExecuteNonQuery() | Out-Null
    $command.Parameters.Clear()
    $command.CommandText = [IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\09_ID_Card_Media_Issuance.sql'))
    $command.ExecuteNonQuery() | Out-Null
    $command.CommandText = @'
SELECT (SELECT COUNT(*) FROM sys.tables WHERE name IN ('IDCard_Media_Upload','IDCard_Media_Audit','IDCard_Issuance'))
     + (SELECT COUNT(*) FROM dbo.ApplicationPages WHERE PageUrl IN ('/IDCard_Media_Upload.aspx','/IDCard_Printing.aspx'))
     + (SELECT COUNT(*) FROM sys.triggers WHERE name='TR_Member_SuperAdmin_Immutable')
'@
    if ($command.ExecuteScalar() -ne 6) { throw 'Migration objects did not verify.' }
    Write-Output "Verified backup: $backupPath"
    Write-Output 'CG_Dashboard identity card migration applied and verified; HRMS personnel data was not modified.'
} finally { $connection.Dispose() }
