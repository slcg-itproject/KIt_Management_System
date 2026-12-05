param()
$ErrorActionPreference='Stop'
[xml]$config=Get-Content 'CG_Dashboard\Web.config'
$entry=$config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash'
$builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
$builder['Initial Catalog']='CG_Dashboard_EquipmentQA'
$connection=New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
$connection.Open()
function Scalar([string]$sql) { $command=$connection.CreateCommand(); $command.CommandText=$sql; return [int]$command.ExecuteScalar() }
function Execute([string]$sql) { $command=$connection.CreateCommand(); $command.CommandText=$sql; [void]$command.ExecuteNonQuery() }
try {
 $beforeAssets=Scalar 'SELECT COUNT(*) FROM dbo.ITEquipmentAsset'
 $beforeRows=Scalar 'SELECT COUNT(*) FROM dbo.ITEquipmentLegacyRow'
 $beforeStage=Scalar 'SELECT COUNT(*) FROM dbo.ITEquipmentLegacyStage'
 Execute "CREATE TRIGGER dbo.trg_ITEquipmentRollbackTest ON dbo.ITEquipmentImportBatch AFTER UPDATE AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Status='Completed') RAISERROR('Equipment rollback test',16,1); END"
 try {
  $result=& powershell.exe -NoProfile -ExecutionPolicy Bypass -File '.\tests\TestEquipmentImport.ps1' -Qa -Apply -ExpectFailure
  if($LASTEXITCODE -ne 0){throw "Import fixture failed unexpectedly: $result"}
  if(($result -join ' ') -notmatch 'Equipment rollback test'){throw "Unexpected import failure: $result"}
 } finally { Execute 'DROP TRIGGER dbo.trg_ITEquipmentRollbackTest' }
 $afterAssets=Scalar 'SELECT COUNT(*) FROM dbo.ITEquipmentAsset'
 $afterRows=Scalar 'SELECT COUNT(*) FROM dbo.ITEquipmentLegacyRow'
 $afterStage=Scalar 'SELECT COUNT(*) FROM dbo.ITEquipmentLegacyStage'
 $failed=Scalar "SELECT COUNT(*) FROM dbo.ITEquipmentImportBatch WHERE Status='Failed' AND Failed=1 AND Summary LIKE '%Equipment rollback test%'"
 if($beforeAssets -ne $afterAssets -or $beforeRows -ne $afterRows -or $beforeStage -ne $afterStage -or $failed -lt 1){throw 'Rollback or failure audit did not match expectations.'}
 Write-Output "Rollback PASS; assets=$afterAssets legacyRows=$afterRows stageRows=$afterStage failedBatches=$failed"
} finally { $connection.Dispose() }
