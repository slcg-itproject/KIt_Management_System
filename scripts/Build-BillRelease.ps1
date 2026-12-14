param([string]$MSBuildPath='C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe')
$ErrorActionPreference='Stop'
$repository=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$release=Join-Path $repository ('artifacts/BillManagement-'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
$site=Join-Path $release 'site'
[void](New-Item -ItemType Directory -Path $site)
$project=Join-Path $repository 'CG_Dashboard/CG_Dashboard.csproj'
$buildLog=Join-Path $repository '.vs/bill-release-build.log'
& $MSBuildPath $project /t:Build /p:Configuration=Release /p:DeployOnBuild=true /p:DeployDefaultTarget=WebPublish /p:PublishProfile=FolderProfile /p:WebPublishMethod=FileSystem "/p:PublishUrl=$site" /p:DeleteExistingFiles=false /p:ExcludeApp_Data=true /p:DebugSymbols=false /p:DebugType=None /nologo /verbosity:minimal *> $buildLog
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath $buildLog -Tail 20;throw 'Release build/publish failed.'}
$configPath=Join-Path $site 'Web.config'
if(-not(Test-Path -LiteralPath $configPath)){throw 'Publish did not produce Web.config.'}
. (Join-Path $PSScriptRoot 'ConnectionConfiguration.ps1')
$connectionConfig=Read-ConnectionConfiguration -WebConfig (Join-Path $repository 'CG_Dashboard/Web.config')
$privateConfig=Join-Path $repository '.vs/Production.ConnectionStrings.config'
[System.IO.File]::WriteAllText($privateConfig,$connectionConfig.Node.OuterXml,[System.Text.Encoding]::UTF8)
[xml]$published=Get-Content -LiteralPath $configPath
$connectionNode=$published.SelectSingleNode('/configuration/connectionStrings')
$connectionNode.RemoveAll()
$connectionNode.SetAttribute('configSource','ConnectionStrings.config')
$published.configuration.'system.web'.compilation.SetAttribute('debug','false')
$errors=$published.configuration.'system.web'.customErrors
if($null -eq $errors){$errors=$published.CreateElement('customErrors');[void]$published.configuration.'system.web'.AppendChild($errors)}
$errors.SetAttribute('mode','RemoteOnly')
$published.Save($configPath)

# Keep credentials outside the shareable release. This template intentionally
# cannot authenticate until an operator supplies the private connection file.
$template=$connectionConfig.Node.CloneNode($true)
foreach($entry in $template.add){
    $builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
    $builder['Password']='CONFIGURE_PRIVATELY'
    $entry.SetAttribute('connectionString',$builder.ConnectionString)
}
[System.IO.File]::WriteAllText((Join-Path $release 'ConnectionStrings.example.config'),$template.OuterXml,[System.Text.Encoding]::UTF8)
$sqlDirectory=Join-Path $release 'sql'
[void](New-Item -ItemType Directory -Path $sqlDirectory)
foreach($file in @('00_Create_BillManagementDB.sql','00_Verify_BillManagementDB.sql','01_Bill_Isolation_And_Audit.sql','02_Add_Shared_Bill_Roles.sql','03_Allow_Bill_Master_Delete.sql','04_Bill_Type_Locations.sql','05_MultiLevel_Bill_Approval.sql','Bill_Management_Tables.sql')){
    Copy-Item -LiteralPath (Join-Path $repository "CG_Dashboard_SQL/$file") -Destination $sqlDirectory
}
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install-BillRelease.ps1') -Destination $release
Copy-Item -LiteralPath (Join-Path $repository 'DEPLOYMENT.txt') -Destination $release
[void](New-Item -ItemType Directory -Path (Join-Path $site 'Uploads/BillImages') -Force)

$forbidden=Get-ChildItem -LiteralPath $site -Recurse -File | Where-Object {$_.Extension -in @('.cs','.csproj','.bak','.mdf','.ldf') -or $_.Name -eq 'ConnectionStrings.config'}
if($forbidden){throw 'Source, backup, database or private connection files were included in the release.'}
if(Get-ChildItem -LiteralPath (Join-Path $site 'Uploads') -Recurse -File){throw 'Local uploads must not be shipped as production data.'}
$secrets=@($connectionConfig.Node.add | ForEach-Object {
    $builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($_.connectionString)
    if(-not [string]::IsNullOrEmpty($builder['Password'])){$builder['Password']}
})
foreach($file in Get-ChildItem -LiteralPath $release -Recurse -File | Where-Object {$_.Extension -in @('.config','.aspx','.ashx','.js','.css','.sql','.ps1','.txt','.json','.html')}){
    $content=[System.IO.File]::ReadAllText($file.FullName)
    foreach($secret in $secrets){
        # Very short legacy passwords also occur inside ordinary numeric UI
        # examples. Check those in credential context, not as arbitrary digits.
        $found=if($secret.Length -ge 8){$content.IndexOf($secret,[StringComparison]::Ordinal) -ge 0}else{
            [regex]::IsMatch($content,'(?i)(?:Password|Pwd)\s*=\s*'+[regex]::Escape($secret)+'(?:;|["'']|$)')
        }
        if($found){throw "A database secret was found in release file $($file.Name)."}
    }
}
$hashes=Get-ChildItem -LiteralPath $release -Recurse -File | ForEach-Object {
    [pscustomobject]@{Path=$_.FullName.Substring($release.Length+1);SHA256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}
}
[pscustomobject]@{CreatedUtc=[DateTime]::UtcNow.ToString('o');BillServer='10.30.38.5';BillDatabase='BillManagementDB';SharedUserDatabase='User_DB';IncludesBarModule=$true;ContainsCredentials=$false;ContainsLocalTestData=$false;Files=$hashes} |
    ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $release 'manifest.json') -Encoding UTF8
$archive=$release+'.zip'
Compress-Archive -LiteralPath $release -DestinationPath $archive -CompressionLevel Optimal
Write-Output "RELEASE=$release"
Write-Output "ARCHIVE=$archive"
Write-Output "PRIVATE_CONNECTIONS=$privateConfig (excluded from archive; deliver separately through a trusted channel)"
