$ErrorActionPreference = 'Stop'
$site = (Resolve-Path 'tests\site-staging').Path
$exe = 'C:\Program Files (x86)\IIS Express\iisexpress.exe'
function Save-Slot($url, $session, $nic, $reason) {
    $page = Invoke-WebRequest $url -WebSession $session -UseBasicParsing
    $option = [regex]::Match($page.Content, '<option value="(' + [regex]::Escape($nic) + '\s*)">')
    if (-not $option.Success) { throw "Personnel option $nic missing" }
    $fields = @{}
    foreach ($field in $page.InputFields) {
        if ($field.Type -eq 'hidden' -and $field.Name) { $fields[$field.Name] = $field.Value }
    }
    $fields['ctl00$ContentPlaceHolder3$ddlSlot'] = '2'
    $fields['ctl00$ContentPlaceHolder3$ddlOfficer'] = $option.Groups[1].Value
    $fields['ctl00$ContentPlaceHolder3$chkActive'] = 'on'
    $fields['ctl00$ContentPlaceHolder3$txtReason'] = $reason
    $button = $page.InputFields | Where-Object Name -like '*btnSave*' | Select-Object -First 1
    $fields[$button.Name] = $button.Value
    $pairs = foreach ($entry in $fields.GetEnumerator()) {
        [Uri]::EscapeDataString($entry.Key) + '=' + [Uri]::EscapeDataString([string]$entry.Value)
    }
    $result = Invoke-WebRequest $url -Method Post -Body ($pairs -join '&') -ContentType 'application/x-www-form-urlencoded' -WebSession $session -UseBasicParsing
    if (-not $result.Content.Contains('Assignment saved for both bars.')) { throw "Assignment save did not succeed for $nic" }
}
$process = Start-Process -FilePath $exe -ArgumentList @("/path:$site",'/port:13073','/systray:false') -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Seconds 2
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    Invoke-WebRequest 'http://localhost:13073/Home.aspx?user=TEST-ADMIN' -WebSession $session -UseBasicParsing | Out-Null
    $url = 'http://localhost:13073/Stock_Authorization_Management.aspx'
    Save-Slot $url $session 'TEST-ADMIN' 'HTTP replacement test'
    $connection = New-Object System.Data.SqlClient.SqlConnection('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CG_Dashboard;Integrated Security=True;Encrypt=False')
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandText = "SELECT COUNT(*) FROM dbo.Stock_Authorizing_Officers WHERE SlotNumber=2 AND OfficerNIC='TEST-ADMIN' AND IsActive=1"
        if ([int]$command.ExecuteScalar() -ne 1) { throw 'HTTP management change did not update shared assignment' }
        $command.CommandText = "SELECT COUNT(*) FROM dbo.Stock_Authorizing_Officer_Audit WHERE SlotNumber=2 AND NewOfficerNIC='TEST-ADMIN' AND Reason='HTTP replacement test'"
        if ([int]$command.ExecuteScalar() -ne 1) { throw 'HTTP management audit missing' }
        Write-Output 'Administrator HTTP nomination replacement and audit passed.'
    }
    finally { $connection.Dispose() }
    Save-Slot $url $session 'TEST-APP2' 'Restore isolated HTTP test nominee'
    Write-Output 'Original isolated nominee restored through management interface.'
}
finally {
    if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force }
}
