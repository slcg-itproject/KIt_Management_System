$ErrorActionPreference = 'Stop'
$server = '(localdb)\MSSQLLocalDB'
function Invoke-Sql([string]$database, [string]$sql) {
    $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandTimeout = 60
        $command.CommandText = $sql
        try { $command.ExecuteNonQuery() | Out-Null } finally { $command.Dispose() }
    } finally { $connection.Dispose() }
}
Invoke-Sql 'CG_Dashboard' @'
IF OBJECT_ID('dbo.ApplicationPages','U') IS NULL
 CREATE TABLE dbo.ApplicationPages(PageID int IDENTITY(1,1) PRIMARY KEY,
 PageName nvarchar(150),PageUrl varchar(150),ModuleName nvarchar(100),IsActive bit);
IF NOT EXISTS (SELECT 1 FROM dbo.Member_Sign_Up WHERE NIC_Number='882403211v')
 INSERT dbo.Member_Sign_Up VALUES ('882403211v','Test super administrator','Active',1,'Admin');
DELETE dbo.UserPagePermissions WHERE PageUrl IN
 ('/Officer_Bar_Stock_Authorization.aspx','/Senior_Sailors_Bar_Stock_Authorization.aspx')
 AND NIC_Number IN ('TEST-APP','TEST-APP2','TEST-OTHER','TEST-SUB');
INSERT dbo.UserPagePermissions VALUES
 ('TEST-APP','/Officer_Bar_Stock_Authorization.aspx',1,1),
 ('TEST-APP2','/Officer_Bar_Stock_Authorization.aspx',1,1),
 ('TEST-APP','/Senior_Sailors_Bar_Stock_Authorization.aspx',1,1),
 ('TEST-APP2','/Senior_Sailors_Bar_Stock_Authorization.aspx',1,1);
DELETE dbo.UserPagePermissions WHERE PageUrl LIKE '/Bar_Reports.aspx?bar=%'
 AND NIC_Number IN ('TEST-APP','TEST-APP2','TEST-OTHER','TEST-SUB','TEST-ADMIN');
INSERT dbo.UserPagePermissions VALUES
 ('TEST-APP','/Bar_Reports.aspx?bar=Officers',1,1),
 ('TEST-APP','/Bar_Reports.aspx?bar=SeniorSailors',1,1),
 ('TEST-APP2','/Bar_Reports.aspx?bar=Officers',1,1),
 ('TEST-APP2','/Bar_Reports.aspx?bar=SeniorSailors',1,1);
'@
Invoke-Sql 'SLCG_HRMS' @'
IF NOT EXISTS (SELECT 1 FROM dbo.SLCG_Person WHERE NATIONAL_ID='882403211v')
 INSERT dbo.SLCG_Person VALUES ('882403211v','NRT 3354','0771','Test Super Administrator',
 'Test Super Administrator','ON STATION','OFFICER');
'@
Invoke-Sql 'CG_Dashboard' ([System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\07_Separate_Bar_Stock_Authorization_Pages.sql')))
$adjustment = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\08_Bar_Adjustment_Batch_Allocations.sql'))
foreach ($bar in @('OfficersBarDB','SeniorSailorsBarDB')) { Invoke-Sql $bar $adjustment }
Write-Output 'Isolated LocalDB databases prepared for separate authorization tests.'
