$ErrorActionPreference = 'Stop'
$server = '(localdb)\MSSQLLocalDB'
$master = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=master;Integrated Security=True;Encrypt=False")
function Invoke-Sql([System.Data.SqlClient.SqlConnection]$connection, [string]$sql) {
    $command = $connection.CreateCommand()
    $command.CommandTimeout = 60
    $command.CommandText = $sql
    try { $command.ExecuteNonQuery() | Out-Null } finally { $command.Dispose() }
}
try {
    $master.Open()
    $check = $master.CreateCommand()
    $check.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name IN ('CG_Dashboard','SLCG_HRMS','OfficersBarDB','SeniorSailorsBarDB')"
    if ([int]$check.ExecuteScalar() -ne 0) { throw 'A staging database name is already in use; refusing to modify it.' }
    foreach ($name in @('CG_Dashboard','SLCG_HRMS')) { Invoke-Sql $master "CREATE DATABASE [$name]" }
    foreach ($file in @('CG_Dashboard_SQL\01_Create_Wardroom_Bar_Databases_And_Tables.sql',
                        'CG_Dashboard_SQL\02_Seed_Wardroom_Bar_Initial_Data.sql')) {
        $sql = [System.IO.File]::ReadAllText((Resolve-Path $file))
        foreach ($batch in [regex]::Split($sql, '(?im)^\s*GO\s*$')) {
            if (-not [string]::IsNullOrWhiteSpace($batch)) { Invoke-Sql $master $batch }
        }
    }
    $app = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=CG_Dashboard;Integrated Security=True;Encrypt=False")
    try {
        $app.Open()
        Invoke-Sql $app @'
CREATE TABLE dbo.Member_Sign_Up(NIC_Number char(20) NOT NULL PRIMARY KEY,
 Name_with_Initials varchar(100), U_Status varchar(20), Is_SuperAdmin bit, User_type varchar(20));
CREATE TABLE dbo.UserPagePermissions(NIC_Number varchar(50),PageUrl varchar(150),AllowAccess bit,AllowActions bit);
CREATE TABLE dbo.ApplicationPages(PageID int IDENTITY(1,1) PRIMARY KEY,PageName nvarchar(150),PageUrl varchar(150),ModuleName nvarchar(100),IsActive bit);
CREATE TABLE dbo.INBOX(Record_ID int IDENTITY(1,1) PRIMARY KEY,MSG_RefID varchar(50),MSG_Type nvarchar(100),
 Certified_officer_ID nvarchar(50),MSG_Status varchar(20),CreatedDate datetime);
CREATE TABLE dbo.PersonnelDetails(Record_ID varchar(50),FullName nvarchar(100),SubmissionDate datetime);
CREATE TABLE dbo.Uniform_Request(RequestID nvarchar(50),FullName nvarchar(100),RequestDate datetime);
CREATE TABLE dbo.Water_Forward(MSG_RefID varchar(50),Certified_Officer_ID nvarchar(50),
 Certified_Officer nvarchar(100),Authorise_Date datetime);
INSERT dbo.Member_Sign_Up VALUES
 ('TEST-SUB','Test submitter','Active',0,'User'),
 ('TEST-APP','Test approver','Active',0,'User'),
 ('TEST-OTHER','Unassigned user','Active',0,'User'),
 ('TEST-APP2','Second approver','Active',0,'User'),
 ('TEST-ADMIN','Test administrator','Active',0,'Admin'),
 ('882403211v','Test super administrator','Active',1,'Admin');
INSERT dbo.UserPagePermissions VALUES
 ('TEST-SUB','/Bar_Purchase_Management.aspx?bar=Officers',1,1),
 ('TEST-SUB','/Bar_Purchase_Management.aspx?bar=SeniorSailors',1,1),
 ('TEST-APP','/Bar_Purchase_Management.aspx?bar=Officers',1,1),
 ('TEST-APP','/Bar_Purchase_Management.aspx?bar=SeniorSailors',1,1),
 ('TEST-APP2','/Bar_Purchase_Management.aspx?bar=Officers',1,1),
 ('TEST-APP2','/Bar_Purchase_Management.aspx?bar=SeniorSailors',1,1),
 ('TEST-OTHER','/Bar_Purchase_Management.aspx?bar=Officers',1,0),
 ('TEST-OTHER','/Bar_Purchase_Management.aspx?bar=SeniorSailors',1,0);
INSERT dbo.UserPagePermissions VALUES
 ('TEST-SUB','/Inbox.aspx',1,0),('TEST-APP','/Inbox.aspx',1,0),('TEST-APP2','/Inbox.aspx',1,0);
INSERT dbo.UserPagePermissions VALUES
 ('TEST-SUB','/Bar_POS_Sales.aspx?bar=Officers',1,1),
 ('TEST-SUB','/Bar_POS_Sales.aspx?bar=SeniorSailors',1,1);
INSERT dbo.UserPagePermissions VALUES
 ('TEST-APP','/Officer_Bar_Stock_Authorization.aspx',1,1),
 ('TEST-APP2','/Officer_Bar_Stock_Authorization.aspx',1,1),
 ('TEST-APP','/Senior_Sailors_Bar_Stock_Authorization.aspx',1,1),
 ('TEST-APP2','/Senior_Sailors_Bar_Stock_Authorization.aspx',1,1);
'@
    } finally { $app.Dispose() }
    $hrms = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=SLCG_HRMS;Integrated Security=True;Encrypt=False")
    try {
        $hrms.Open()
        Invoke-Sql $hrms @'
CREATE TABLE dbo.SLCG_Person(NATIONAL_ID varchar(50) PRIMARY KEY,
 OFFICIAL_NO_Navy varchar(50),OCGN_SLCG_number varchar(50),NAME_initial varchar(100),
 FULL_NAME varchar(150),AVAILABILITY varchar(30),PersonType varchar(20));
INSERT dbo.SLCG_Person VALUES
 ('TEST-SUB','1001','OCGN-1001','Test Submitter','Test Submitter','ON STATION','SAILOR'),
 ('TEST-APP','1002','OCGN-1002','Test Approver','Test Approver','ON STATION','OFFICER'),
 ('TEST-OTHER','1003','OCGN-1003','Unassigned User','Unassigned User','ON STATION','SAILOR'),
 ('TEST-APP2','1004','OCGN-1004','Second Approver','Second Approver','ON STATION','OFFICER'),
 ('TEST-ADMIN','1005','OCGN-1005','Test Administrator','Test Administrator','ON STATION','OFFICER'),
 ('882403211v','NRT 3354','0771','Test Super Administrator','Test Super Administrator','ON STATION','OFFICER');
'@
    } finally { $hrms.Dispose() }
    $assignSql = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\05_Stock_Authorizing_Officers.sql'))
    $app = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=CG_Dashboard;Integrated Security=True;Encrypt=False")
    try {
        $app.Open()
        Invoke-Sql $app $assignSql
        Invoke-Sql $app "INSERT dbo.Stock_Authorizing_Officers(SlotNumber,OfficerNIC,IsActive,UpdatedByNIC) VALUES(1,'TEST-APP',1,'TEST-ADMIN'),(2,'TEST-APP2',1,'TEST-ADMIN')"
    } finally { $app.Dispose() }
    $migration = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\03_Bar_Purchase_Approval_FIFO.sql'))
    $decisionSql = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\06_Stock_Authorization_Decision_Details.sql'))
    $pageSql = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\07_Separate_Bar_Stock_Authorization_Pages.sql'))
    $adjustmentSql = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\08_Bar_Adjustment_Batch_Allocations.sql'))
    $app = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=CG_Dashboard;Integrated Security=True;Encrypt=False")
    try { $app.Open(); Invoke-Sql $app $pageSql } finally { $app.Dispose() }
    foreach ($bar in @('OfficersBarDB','SeniorSailorsBarDB')) {
        $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=$bar;Integrated Security=True;Encrypt=False")
        try { $connection.Open(); Invoke-Sql $connection $migration; Invoke-Sql $connection $decisionSql; Invoke-Sql $connection $adjustmentSql }
        finally { $connection.Dispose() }
    }
    Write-Output 'Isolated LocalDB bar test databases created and migrated.'
}
finally { $master.Dispose() }
