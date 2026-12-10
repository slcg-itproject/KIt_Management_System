param(
    [Parameter(Mandatory = $true)]
    [string]$ServerInstance,
    [switch]$VerifyOnly
)

$ErrorActionPreference = 'Stop'

# Reuse the configured SQL authentication without putting passwords on the
# command line, in generated SQL files, or in deployment output.
$configPath = Join-Path $PSScriptRoot '../CG_Dashboard/Web.config'
. (Join-Path $PSScriptRoot '../scripts/ConnectionConfiguration.ps1')
$connectionConfig = Read-ConnectionConfiguration -WebConfig $configPath
$connectionEntry = $connectionConfig.Node.add |
    Where-Object { $_.name -eq 'CGDash' }
if ($null -eq $connectionEntry) { throw 'CGDash connection is not configured.' }

$builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($connectionEntry.connectionString)
$builder['Data Source'] = $ServerInstance
$builder['Initial Catalog'] = 'master'
$builder['Connect Timeout'] = 10
if ($builder['Data Source'] -ne $ServerInstance) { throw 'SQL target does not match the requested server.' }

$schema = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Bill_Management_Tables.sql') -Raw
$verification = Get-Content -LiteralPath (Join-Path $PSScriptRoot '00_Verify_BillManagementDB.sql') -Raw
if ($VerifyOnly) {
    $sql = $verification
} else {
    $sql = Get-Content -LiteralPath (Join-Path $PSScriptRoot '00_Create_BillManagementDB.sql') -Raw
    $sql = $sql.Replace(':r Bill_Management_Tables.sql', $schema)
    $sql = $sql.Replace(':r 01_Bill_Isolation_And_Audit.sql', (Get-Content -LiteralPath (Join-Path $PSScriptRoot '01_Bill_Isolation_And_Audit.sql') -Raw))
    $sql = $sql.Replace(':r 00_Verify_BillManagementDB.sql', $verification)
    $sql = [regex]::Replace($sql, '(?im)^:On Error exit\s*$', '')
}

$connection = New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
try {
    $connection.Open()
    $identityCommand = $connection.CreateCommand()
    $identityCommand.CommandText = "SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')) AS ServerName, CONVERT(nvarchar(128),CONNECTIONPROPERTY('local_net_address')) AS ServerAddress;"
    $identityAdapter = New-Object System.Data.SqlClient.SqlDataAdapter($identityCommand)
    $identity = New-Object System.Data.DataTable
    [void]$identityAdapter.Fill($identity)
    $identity | Format-Table -AutoSize | Out-Host

    # Fail before any write if an IP endpoint connects to a different address.
    $parsedAddress = $null
    if ([System.Net.IPAddress]::TryParse($ServerInstance, [ref]$parsedAddress) -and
        [string]$identity.Rows[0]['ServerAddress'] -ne $ServerInstance) {
        throw 'Connected server address does not match the requested IP address.'
    }

    foreach ($batch in [regex]::Split($sql, '(?im)^\s*GO\s*\r?$')) {
        if ([string]::IsNullOrWhiteSpace($batch)) { continue }
        $command = $connection.CreateCommand()
        $command.CommandText = $batch
        $command.CommandTimeout = 60
        $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
        $results = New-Object System.Data.DataSet
        [void]$adapter.Fill($results)
        foreach ($table in $results.Tables) {
            $table | Format-Table -AutoSize | Out-Host
        }
    }
    Write-Output "BillManagementDB deployment/verification completed on $ServerInstance."
} finally {
    $connection.Dispose()
}
