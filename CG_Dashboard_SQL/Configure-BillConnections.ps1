param(
    [Parameter(Mandatory = $true)][string]$ServerInstance,
    [Parameter(Mandatory = $true)][string]$SharedUserDatabase
)
$ErrorActionPreference = 'Stop'
$configPath = Join-Path $PSScriptRoot '../CG_Dashboard/Web.config'
. (Join-Path $PSScriptRoot '../scripts/ConnectionConfiguration.ps1')
$connectionConfig = Read-ConnectionConfiguration -WebConfig $configPath
$shared = $connectionConfig.Node.add | Where-Object { $_.name -eq 'CGDash' }
$adminBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($shared.connectionString)
$adminBuilder['Data Source'] = $ServerInstance
$adminBuilder['Initial Catalog'] = $SharedUserDatabase
$adminBuilder['Connect Timeout'] = 10
$connection = New-Object System.Data.SqlClient.SqlConnection($adminBuilder.ConnectionString)
$billEntry = $connectionConfig.Node.add | Where-Object { $_.name -eq 'BillManagement' }
$billBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$billBuilder['Data Source'] = $ServerInstance
$billBuilder['Initial Catalog'] = 'BillManagementDB'
$billBuilder['User ID'] = 'BillManagementApp'
$billBuilder['Application Name'] = 'SLCG Bill Management'

try {
    $connection.Open()
    $cmd = $connection.CreateCommand()
    # Verify identity schema before changing the local configuration.
    $cmd.CommandText = "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') AND name IN ('Member_Sign_Up','UserPagePermissions','Roles','UserRoles','PermissionAuditLog');"
    if ([int]$cmd.ExecuteScalar() -ne 5) { throw 'The selected shared database does not have the required existing identity/permission tables.' }
    $cmd.CommandText = "SELECT COUNT(*) FROM master.sys.server_principals WHERE name=N'BillManagementApp';"
    $exists = [int]$cmd.ExecuteScalar() -gt 0
    if ($exists) {
        if ($null -eq $billEntry) { throw 'BillManagementApp already exists; configure its existing password instead of resetting it.' }
        $oldBill = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($billEntry.connectionString)
        if ($oldBill['User ID'] -ne 'BillManagementApp') { throw 'Existing bill credentials do not belong to BillManagementApp.' }
        $billBuilder['Password'] = $oldBill['Password']
    } else {
        $bytes = New-Object byte[] 32
        $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
        try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
        $billBuilder['Password'] = 'aA7!' + [Convert]::ToBase64String($bytes)
        $cmd.CommandText = "DECLARE @sql nvarchar(max) = N'CREATE LOGIN [BillManagementApp] WITH PASSWORD = ' + QUOTENAME(@secret,'''') + N', DEFAULT_DATABASE=[BillManagementDB], CHECK_POLICY=ON, CHECK_EXPIRATION=OFF'; EXEC sys.sp_executesql @sql;"
        [void]$cmd.Parameters.Add('@secret',[System.Data.SqlDbType]::NVarChar,128)
        $cmd.Parameters['@secret'].Value = $billBuilder['Password']
        [void]$cmd.ExecuteNonQuery()
        $cmd.Parameters.Clear()
    }
    $cmd.CommandText = "USE [BillManagementDB]; IF DATABASE_PRINCIPAL_ID(N'BillManagementApp') IS NULL CREATE USER [BillManagementApp] FOR LOGIN [BillManagementApp]; IF NOT EXISTS (SELECT 1 FROM sys.database_role_members WHERE role_principal_id=DATABASE_PRINCIPAL_ID(N'BillManagementRuntime') AND member_principal_id=DATABASE_PRINCIPAL_ID(N'BillManagementApp')) ALTER ROLE [BillManagementRuntime] ADD MEMBER [BillManagementApp];"
    [void]$cmd.ExecuteNonQuery()
} finally { $connection.Dispose() }

# Validate the actual restricted login before switching any app connections.
$testConnection = New-Object System.Data.SqlClient.SqlConnection($billBuilder.ConnectionString)
try {
    $testConnection.Open()
    $testCommand = $testConnection.CreateCommand()
    $testCommand.CommandText = "SELECT COUNT(*) FROM dbo.Bill_Registrations;"
    [void]$testCommand.ExecuteScalar()
} finally { $testConnection.Dispose() }

$privateDirectory = Join-Path $PSScriptRoot '../.vs'
if (-not (Test-Path -LiteralPath $privateDirectory)) { [void](New-Item -ItemType Directory -Path $privateDirectory) }
$backupPath = Join-Path $privateDirectory 'connections-before-bill-isolation.config'
if (-not (Test-Path -LiteralPath $backupPath)) { Copy-Item -LiteralPath $configPath -Destination $backupPath }
$shared.SetAttribute('connectionString', $adminBuilder.ConnectionString)
if ($null -eq $billEntry) {
    $billEntry = $connectionConfig.Document.CreateElement('add')
    $billEntry.SetAttribute('name','BillManagement')
    [void]$connectionConfig.Node.AppendChild($billEntry)
}
$billEntry.SetAttribute('connectionString',$billBuilder.ConnectionString)

# The bar module keeps its original database; only its host becomes the actual
# server. HRMS keeps the already verified personnel connection.
$barEntry = $connectionConfig.Node.add | Where-Object { $_.name -eq 'OfficersBar' }
if ($null -ne $barEntry) {
    $barBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($barEntry.connectionString)
    $barBuilder['Data Source'] = $ServerInstance
    $barEntry.SetAttribute('connectionString',$barBuilder.ConnectionString)
}
$connectionConfig.Document.Save($connectionConfig.Path)
Write-Output "Shared users remain in $ServerInstance / $SharedUserDatabase."
Write-Output "Bills now use $ServerInstance / BillManagementDB through BillManagementApp."
Write-Output 'No user or business records were copied, deleted, or modified.'
