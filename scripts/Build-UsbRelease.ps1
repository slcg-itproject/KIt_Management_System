param(
    [Parameter(Mandatory=$true)][string]$ReleaseDirectory,
    [string]$PrivateConnections=(Join-Path $PSScriptRoot '../.vs/Production.ConnectionStrings.config')
)
$ErrorActionPreference='Stop'
$repository=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$source=(Resolve-Path -LiteralPath $ReleaseDirectory).Path
$sourceManifest=Join-Path $source 'manifest.json'
if(-not(Test-Path -LiteralPath $sourceManifest)){throw 'Select a verified, completed release directory.'}
$manifest=Get-Content -LiteralPath $sourceManifest -Raw | ConvertFrom-Json
foreach($entry in $manifest.Files){
    if((Get-FileHash -LiteralPath (Join-Path $source $entry.Path) -Algorithm SHA256).Hash -ne $entry.SHA256){
        throw 'Source release checksum verification failed.'
    }
}

[xml]$connections=Get-Content -LiteralPath $PrivateConnections
foreach($name in @('CGDash','BillManagement','CGHRMS','OfficersBar')){
    $entry=@($connections.connectionStrings.add | Where-Object {$_.name -eq $name})
    if($entry.Count -ne 1){throw "Missing or duplicate connection: $name"}
    $builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry[0].connectionString)
    if($builder['Password'] -eq 'CONFIGURE_PRIVATELY'){throw 'A placeholder connection file cannot be bundled.'}
    if($name -eq 'BillManagement' -and ($builder['Data Source'] -ne '10.30.38.5' -or $builder['Initial Catalog'] -ne 'BillManagementDB' -or $builder['User ID'] -ne 'BillManagementApp')){
        throw 'The bill connection does not target the approved production database/account.'
    }
    if($name -eq 'CGDash' -and ($builder['Data Source'] -ne '10.30.38.5' -or $builder['Initial Catalog'] -ne 'User_DB')){
        throw 'The shared user connection does not target the approved existing user database.'
    }
    $probe=New-Object System.Data.SqlClient.SqlConnection($entry[0].connectionString)
    try{$probe.Open()}finally{$probe.Dispose()}
}

$destination=Join-Path $repository ('artifacts/BillManagement-PRIVATE-USB-'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmssfff'))
[void](New-Item -ItemType Directory -Path $destination)
Get-ChildItem -LiteralPath $source -Force | Copy-Item -Destination $destination -Recurse -Force
$bundledConnections=Join-Path $destination 'site/ConnectionStrings.config'
Copy-Item -LiteralPath $PrivateConnections -Destination $bundledConnections
[xml]$web=Get-Content -LiteralPath (Join-Path $destination 'site/Web.config')
if($web.configuration.connectionStrings.configSource -ne 'ConnectionStrings.config'){
    throw 'The website does not reference the bundled connection file.'
}

# Keep the checked installer, but default its credential file to the one already
# in this USB package. Installation still requires the real IIS website path.
$installerPath=Join-Path $destination 'Install-BillRelease.ps1'
$installer=Get-Content -LiteralPath $installerPath -Raw
$anchor='[Parameter(Mandatory=$true)][string]$PrivateConnections,'
if(-not $installer.Contains($anchor)){throw 'Unexpected installer parameters; stop instead of producing an incomplete package.'}
$installer=$installer.Replace($anchor,'[string]$PrivateConnections=(Join-Path $PSScriptRoot ''site/ConnectionStrings.config''),')
[System.IO.File]::WriteAllText($installerPath,$installer,[System.Text.Encoding]::UTF8)

$guidePath=Join-Path $destination 'DEPLOYMENT.txt'
$guide=Get-Content -LiteralPath $guidePath -Raw
$guide=[regex]::Replace($guide,'\r?\n',"`r`n")
$guide=$guide.Replace("- A valid external ConnectionStrings.config supplied PRIVATELY. The release ZIP`r`n  contains a template only. Do not publish the private file in source control.",
    '- ConnectionStrings.config is already included in site/. No separate credentials or connection edits are required. Keep this USB package private.')
$guide=$guide.Replace("3. Obtain Production.ConnectionStrings.config through a trusted separate channel.`r`n   Its BillManagement password belongs to the already provisioned restricted`r`n   account. It is never included in the ZIP. Review shared connections before use.",
    '3. The working connection file is already included in site/ConnectionStrings.config. Its BillManagement password belongs to the provisioned restricted account.')
$guide=[regex]::Replace($guide,'(?m)^\s*-PrivateConnections[^\r\n]*\r?\n','')
$guide=$guide.Replace('Share the release ZIP and manifest. Do not share the whole development workspace:',
    'This PRIVATE USB ZIP includes working database passwords. Transfer it only on the intended trusted USB drive and retain it securely. Do not upload it publicly. Do not share the whole development workspace:')
[System.IO.File]::WriteAllText($guidePath,$guide,[System.Text.Encoding]::UTF8)
$quickStart=@'
PRIVATE USB DEPLOYMENT PACKAGE

All application runtime files and the working ConnectionStrings.config are
included. No separate credential file or database connection editing is needed.

Extract this ZIP. Deploy the contents of site/ to your existing IIS application,
retaining existing Uploads. For an upgrade, back up the existing website and stop
its IIS application pool before replacing application files. Start the pool again
after deployment. The server must already have IIS/ASP.NET and .NET Framework
4.7.2 or a compatible runtime. See DEPLOYMENT.txt for the checked installer.

The production database is already prepared on 10.30.38.5. Existing shared users
and permissions are retained. Local test bills, test attachments and database
backups are NOT included. No existing database records are removed by this ZIP.

This archive contains database passwords. Keep the USB and archive private.
'@
[System.IO.File]::WriteAllText((Join-Path $destination 'READ-ME-FIRST.txt'),$quickStart,[System.Text.Encoding]::UTF8)
$hashes=Get-ChildItem -LiteralPath $destination -Recurse -File | Where-Object {$_.FullName -ne (Join-Path $destination 'manifest.json')} | ForEach-Object {
    [pscustomobject]@{Path=$_.FullName.Substring($destination.Length+1);SHA256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}
}
$manifest.CreatedUtc=[DateTime]::UtcNow.ToString('o')
$manifest.ContainsCredentials=$true
$manifest.Files=$hashes
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $destination 'manifest.json') -Encoding UTF8
$archive=$destination+'.zip'
Compress-Archive -LiteralPath $destination -DestinationPath $archive -CompressionLevel Optimal
Write-Output "USB_RELEASE=$destination"
Write-Output "USB_ARCHIVE=$archive"
Write-Output 'Working connection file included; no passwords were printed.'
