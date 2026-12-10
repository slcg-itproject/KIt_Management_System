function Read-ConnectionConfiguration {
    param([Parameter(Mandatory=$true)][string]$WebConfig)
    $path=(Resolve-Path -LiteralPath $WebConfig).Path
    [xml]$document=Get-Content -LiteralPath $path
    $node=$document.SelectSingleNode('/configuration/connectionStrings')
    if($null -eq $node){throw 'The application has no connectionStrings configuration.'}
    $external=$node.GetAttribute('configSource')
    if(-not [string]::IsNullOrWhiteSpace($external)){
        $path=Join-Path (Split-Path -Parent $path) $external
        [xml]$document=Get-Content -LiteralPath $path
        $node=$document.SelectSingleNode('/connectionStrings')
        if($null -eq $node){throw 'The external connection file has an invalid root element.'}
    }
    [pscustomobject]@{Document=$document;Node=$node;Path=$path}
}
