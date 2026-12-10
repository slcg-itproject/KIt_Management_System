param(
    [Parameter(Mandatory=$true)][string]$SitePath,
    [Parameter(Mandatory=$true)][string]$PrivateConnections,
    [Parameter(Mandatory=$true)][string]$BackupPath
)
$ErrorActionPreference='Stop'
$source=Join-Path $PSScriptRoot 'site'
if(-not(Test-Path -LiteralPath (Join-Path $source 'Web.config'))){throw 'Run the installer from an extracted release.'}
$target=[System.IO.Path]::GetFullPath($SitePath).TrimEnd('\')
$backup=[System.IO.Path]::GetFullPath($BackupPath).TrimEnd('\')
if($target -eq [System.IO.Path]::GetPathRoot($target).TrimEnd('\') -or $target -eq $backup -or $backup.StartsWith($target+'\',[StringComparison]::OrdinalIgnoreCase)){
    throw 'Choose a dedicated website directory and a separate backup directory.'
}
if(Test-Path -LiteralPath $backup){throw 'BackupPath must be a new directory, to preserve previous backups.'}
[xml]$connections=Get-Content -LiteralPath $PrivateConnections
if($null -eq $connections.connectionStrings){throw 'PrivateConnections must contain a connectionStrings root element.'}
$bill=$connections.connectionStrings.add | Where-Object {$_.name -eq 'BillManagement'}
$shared=$connections.connectionStrings.add | Where-Object {$_.name -eq 'CGDash'}
if($null -eq $bill -or $null -eq $shared){throw 'BillManagement and CGDash connections are required.'}
$billBuilder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($bill.connectionString)
$sharedBuilder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($shared.connectionString)
if($billBuilder['Initial Catalog'] -ne 'BillManagementDB' -or $sharedBuilder['Initial Catalog'] -eq 'BillManagementDB'){
    throw 'Bills and shared identity must use their separate databases.'
}
foreach($entry in $connections.connectionStrings.add){
    $builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
    if($builder['Password'] -eq 'CONFIGURE_PRIVATELY'){throw 'The example connection file cannot be used for deployment.'}
    $probe=New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
    try{
        $probe.Open()
        if($entry.name -eq 'BillManagement'){
            $permission=$probe.CreateCommand()
            $permission.CommandText="SELECT CASE WHEN IS_SRVROLEMEMBER('sysadmin')=0 AND IS_MEMBER('BillManagementRuntime')=1 THEN 1 ELSE 0 END"
            if([int]$permission.ExecuteScalar() -ne 1){throw 'BillManagement must use its restricted application account.'}
        }
    }finally{$probe.Dispose()}
}
# The operator takes the IIS application offline first. Preserve the existing
# website, configurations, and uploads in a separate rollback directory.
if(Test-Path -LiteralPath $target){
    [void](New-Item -ItemType Directory -Path $backup)
    Get-ChildItem -LiteralPath $target -Force | Copy-Item -Destination $backup -Recurse -Force
}else{
    [void](New-Item -ItemType Directory -Path $target)
    [void](New-Item -ItemType Directory -Path $backup)
}
Get-ChildItem -LiteralPath $source -Force | Copy-Item -Destination $target -Recurse -Force
Copy-Item -LiteralPath $PrivateConnections -Destination (Join-Path $target 'ConnectionStrings.config') -Force
Write-Output 'Website files installed; existing uploads and all database records were retained.'
Write-Output 'Restrict the private connection file ACL to administrators and the IIS app-pool identity, then start the application pool and run the deployment checks.'
