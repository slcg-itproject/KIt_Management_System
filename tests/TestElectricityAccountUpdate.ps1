$ErrorActionPreference = 'Stop'
$config = [xml](Get-Content (Join-Path $PSScriptRoot '..\CG_Dashboard\Web.config'))
$dashboardString = ($config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash').connectionString
$hrmsString = ($config.configuration.connectionStrings.add | Where-Object name -eq 'CGHRMS').connectionString

$people = New-Object System.Data.DataTable
$hrms = New-Object System.Data.SqlClient.SqlConnection($hrmsString)
try {
    $command = $hrms.CreateCommand()
    $command.CommandText = @'
SELECT TOP (2) NATIONAL_ID, OFFICIAL_NO_Navy, RANK_RATE, FULL_NAME
FROM dbo.SLCG_Person
WHERE NULLIF(LTRIM(RTRIM(FULL_NAME)), '') IS NOT NULL
  AND (NULLIF(LTRIM(RTRIM(NATIONAL_ID)), '') IS NOT NULL OR NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)), '') IS NOT NULL)
ORDER BY LEN(CONCAT(RANK_RATE, ' ', FULL_NAME)) DESC, NATIONAL_ID
'@
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    [void]$adapter.Fill($people)
} finally { $hrms.Dispose() }
if ($people.Rows.Count -ne 2) { throw 'Two valid HRMS people were not available.' }
if (([string]$people.Rows[0].NATIONAL_ID).Trim() -eq ([string]$people.Rows[1].NATIONAL_ID).Trim()) { throw 'The HRMS test people are not distinct.' }

$dashboard = New-Object System.Data.SqlClient.SqlConnection($dashboardString)
try {
    $dashboard.Open()
    $command = $dashboard.CreateCommand()
    $command.CommandText = @'
CREATE TABLE #Accounts (Account_Number char(30) PRIMARY KEY, Location varchar(30), Account_type varchar(20), Certified_officer varchar(900), Certified_officer_ID varchar(50));
INSERT INTO #Accounts VALUES ('TEST-ONLY', 'Original location', 'EDL', 'Original officer', 'Original ID');
'@
    [void]$command.ExecuteNonQuery()
    foreach ($person in $people.Rows) {
        $name = (([string]$person.RANK_RATE) + ' ' + ([string]$person.FULL_NAME)).Trim()
        $identifier = ([string]$person.NATIONAL_ID).Trim()
        if (!$identifier) { $identifier = ([string]$person.OFFICIAL_NO_Navy).Trim() }
        $command = $dashboard.CreateCommand()
        $command.CommandText = @'
UPDATE #Accounts SET Certified_officer=@Name, Certified_officer_ID=@ID WHERE Account_Number=@Account;
SELECT COUNT(*) FROM #Accounts WHERE Account_Number=@Account AND Certified_officer=@Name AND Certified_officer_ID=@ID AND Location='Original location' AND Account_type='EDL';
'@
        [void]$command.Parameters.Add('@Name', [System.Data.SqlDbType]::VarChar, 900)
        [void]$command.Parameters.Add('@ID', [System.Data.SqlDbType]::VarChar, 50)
        [void]$command.Parameters.Add('@Account', [System.Data.SqlDbType]::Char, 30)
        $command.Parameters['@Name'].Value = $name
        $command.Parameters['@ID'].Value = $identifier
        $command.Parameters['@Account'].Value = 'TEST-ONLY'
        if ([int]$command.ExecuteScalar() -ne 1) { throw 'Account reassignment check failed.' }
    }
    Write-Output 'PASS: two HRMS people reassigned to one isolated account; name, ID, unchanged fields, and row count verified.'
} finally { $dashboard.Dispose() }
