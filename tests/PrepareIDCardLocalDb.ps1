$ErrorActionPreference = 'Stop'
$server = '(localdb)\MSSQLLocalDB'
function Invoke-Sql([string]$database,[string]$sql) {
    $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=$server;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
    try {
        $connection.Open()
        $command=$connection.CreateCommand();$command.CommandTimeout=90;$command.CommandText=$sql
        try { $command.ExecuteNonQuery() | Out-Null } finally { $command.Dispose() }
    } finally { $connection.Dispose() }
}
Invoke-Sql 'SLCG_HRMS' @'
IF COL_LENGTH('dbo.SLCG_Person','HRMS_PHOTO') IS NULL ALTER TABLE dbo.SLCG_Person ADD HRMS_PHOTO image NULL;
IF COL_LENGTH('dbo.SLCG_Person','SLCG_ID_TYPE') IS NULL ALTER TABLE dbo.SLCG_Person ADD SLCG_ID_TYPE varchar(30) NULL;
IF COL_LENGTH('dbo.SLCG_Person','RANK_RATE') IS NULL ALTER TABLE dbo.SLCG_Person ADD RANK_RATE varchar(50) NULL;
IF COL_LENGTH('dbo.SLCG_Person','Station') IS NULL ALTER TABLE dbo.SLCG_Person ADD Station varchar(100) NULL;
'@
Invoke-Sql 'SLCG_HRMS' @'
IF NOT EXISTS (SELECT 1 FROM dbo.SLCG_Person WHERE NATIONAL_ID='CARD-NIC-1')
 INSERT dbo.SLCG_Person(NATIONAL_ID,OFFICIAL_NO_Navy,OCGN_SLCG_number,NAME_initial,FULL_NAME,AVAILABILITY,PersonType,SLCG_ID_TYPE,RANK_RATE,Station)
 VALUES('CARD-NIC-1','NRT 9001','9001','T C Person','Test Card Person One','ON STATION','OFFICER','NRT','Lieutenant','Colombo');
IF NOT EXISTS (SELECT 1 FROM dbo.SLCG_Person WHERE NATIONAL_ID='CARD-NIC-2')
 INSERT dbo.SLCG_Person(NATIONAL_ID,OFFICIAL_NO_Navy,OCGN_SLCG_number,NAME_initial,FULL_NAME,AVAILABILITY,PersonType,SLCG_ID_TYPE,RANK_RATE,Station)
 VALUES('CARD-NIC-2','NRT 9002','9002','T C Two','Test Card Person Two','ON STATION','OFFICER','NRT','Lieutenant','Colombo');
'@
Invoke-Sql 'CG_Dashboard' @'
IF OBJECT_ID('dbo.CG_IdentityCard','U') IS NULL
 CREATE TABLE dbo.CG_IdentityCard (
  ID int IDENTITY(1,1) NOT NULL PRIMARY KEY,MSG_RefID varchar(100),Surname varchar(100),OtherNames varchar(100),
  RankRate varchar(50),OfficialNumber varchar(50),NationalIdentityCardNo varchar(50),DirectorApproval varchar(30),
  CurrentStage varchar(30),CreatedDate datetime,Height varchar(20),BloodGroup varchar(20),
  IdentificationMark varchar(300),NewIdentityCardIssueDate date,NewIdentityCardValidTill date,
  CG204ACardNumber varchar(50),ShipEstablishment varchar(100),PersonSignature varbinary(max),
  IssuerSignature varbinary(max),QRCode varbinary(max));
IF NOT EXISTS (SELECT 1 FROM dbo.CG_IdentityCard WHERE MSG_RefID='CARD-PENDING-1')
 INSERT dbo.CG_IdentityCard(MSG_RefID,Surname,OtherNames,RankRate,OfficialNumber,NationalIdentityCardNo,
 DirectorApproval,CurrentStage,CreatedDate,CG204ACardNumber)
 VALUES('CARD-PENDING-1','Person','One','Lieutenant','NRT 9001','CARD-NIC-1',
 'Pending','Director',GETDATE(),'CG-9001');
IF NOT EXISTS (SELECT 1 FROM dbo.CG_IdentityCard WHERE MSG_RefID='CARD-APPROVED-1')
 INSERT dbo.CG_IdentityCard(MSG_RefID,Surname,OtherNames,RankRate,OfficialNumber,NationalIdentityCardNo,
 DirectorApproval,CurrentStage,CreatedDate,Height,BloodGroup,IdentificationMark,
 NewIdentityCardIssueDate,NewIdentityCardValidTill,CG204ACardNumber,ShipEstablishment)
 VALUES('CARD-APPROVED-1','Person','One','Lieutenant','NRT 9001','CARD-NIC-1',
 'Approved','Approved',GETDATE(),'170','O+','None',GETDATE(),DATEADD(year,5,GETDATE()),'CG-9001','SLCG Colombo');
IF NOT EXISTS (SELECT 1 FROM dbo.CG_IdentityCard WHERE MSG_RefID='CARD-APPROVED-2')
 INSERT dbo.CG_IdentityCard(MSG_RefID,Surname,OtherNames,RankRate,OfficialNumber,NationalIdentityCardNo,
 DirectorApproval,CurrentStage,CreatedDate,Height,BloodGroup,IdentificationMark,
 NewIdentityCardIssueDate,NewIdentityCardValidTill,CG204ACardNumber,ShipEstablishment)
 VALUES('CARD-APPROVED-2','Person','Two','Lieutenant','NRT 9002','CARD-NIC-2',
 'Approved','Approved',GETDATE(),'175','A+','None',GETDATE(),DATEADD(year,5,GETDATE()),'CG-9002','SLCG Colombo');
DELETE dbo.UserPagePermissions WHERE PageUrl IN ('/IDCard_Media_Upload.aspx','/IDCard_Printing.aspx')
 AND NIC_Number IN ('TEST-APP','TEST-APP2','TEST-OTHER','TEST-SUB','882403211v');
INSERT dbo.UserPagePermissions VALUES
 ('TEST-APP','/IDCard_Media_Upload.aspx',1,1),
 ('TEST-APP2','/IDCard_Printing.aspx',1,1),
 ('TEST-OTHER','/IDCard_Media_Upload.aspx',1,0),
 ('TEST-OTHER','/IDCard_Printing.aspx',1,0);
'@
Invoke-Sql 'CG_Dashboard' ([System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\09_ID_Card_Media_Issuance.sql')))
Invoke-Sql 'CG_Dashboard' @'
DELETE dbo.IDCard_Issuance WHERE MSG_RefID IN ('CARD-APPROVED-1','CARD-APPROVED-2');
DELETE dbo.IDCard_Media_Audit WHERE MSG_RefID IN ('CARD-APPROVED-1','CARD-APPROVED-2');
DELETE dbo.IDCard_Media_Upload WHERE MSG_RefID IN ('CARD-APPROVED-1','CARD-APPROVED-2');
'@
Invoke-Sql 'SLCG_HRMS' "UPDATE dbo.SLCG_Person SET HRMS_PHOTO=NULL WHERE NATIONAL_ID IN ('CARD-NIC-1','CARD-NIC-2')"
Write-Output 'Isolated identity card requests, HRMS records, permissions, and migration are ready.'
