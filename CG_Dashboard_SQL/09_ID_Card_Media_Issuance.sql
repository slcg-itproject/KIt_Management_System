-- Run in CG_Dashboard. Keeps CG_IdentityCard and HRMS personnel history intact.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.IDCard_Media_Upload','U') IS NULL
BEGIN
    CREATE TABLE dbo.IDCard_Media_Upload (
        CardID int NOT NULL PRIMARY KEY REFERENCES dbo.CG_IdentityCard(ID),
        MSG_RefID varchar(100) NOT NULL,
        PersonNIC varchar(50) NOT NULL,
        PhotoSHA256 binary(32) NOT NULL,
        PhotoBytes int NOT NULL CHECK (PhotoBytes > 0),
        UploadedByNIC varchar(50) NOT NULL,
        UploadedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UX_IDCard_Media_Reference UNIQUE(MSG_RefID)
    );
    CREATE INDEX IX_IDCard_Media_Person ON dbo.IDCard_Media_Upload(PersonNIC);
END;

IF OBJECT_ID('dbo.IDCard_Media_Audit','U') IS NULL
BEGIN
    CREATE TABLE dbo.IDCard_Media_Audit (
        AuditID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CardID int NOT NULL REFERENCES dbo.CG_IdentityCard(ID),
        MSG_RefID varchar(100) NOT NULL,
        PersonNIC varchar(50) NOT NULL,
        PhotoSHA256 binary(32) NOT NULL,
        PhotoBytes int NOT NULL,
        PreviousPhotoSHA256 binary(32) NULL,
        UploadedByNIC varchar(50) NOT NULL,
        UploadedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_IDCard_Media_Audit_Card ON dbo.IDCard_Media_Audit(CardID,UploadedAt);
END;

IF OBJECT_ID('dbo.IDCard_Issuance','U') IS NULL
BEGIN
    CREATE TABLE dbo.IDCard_Issuance (
        CardID int NOT NULL PRIMARY KEY REFERENCES dbo.CG_IdentityCard(ID),
        MSG_RefID varchar(100) NOT NULL,
        PersonNIC varchar(50) NOT NULL,
        IssuedByNIC varchar(50) NOT NULL,
        IssuedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UX_IDCard_Issuance_Reference UNIQUE(MSG_RefID)
    );
    CREATE INDEX IX_IDCard_Issuance_Date ON dbo.IDCard_Issuance(IssuedAt);
END;

-- The same verified NIC belongs to the HRMS officer NRT 3354. Permission
-- records cannot downgrade this account, and this trigger protects its
-- account status/role even if a management UI misses a guard.
IF OBJECT_ID('dbo.TR_Member_SuperAdmin_Immutable','TR') IS NULL
    EXEC('CREATE TRIGGER dbo.TR_Member_SuperAdmin_Immutable ON dbo.Member_Sign_Up AFTER INSERT, UPDATE, DELETE AS BEGIN SET NOCOUNT ON; END');
EXEC('ALTER TRIGGER dbo.TR_Member_SuperAdmin_Immutable ON dbo.Member_Sign_Up
AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM deleted d
        WHERE LOWER(LTRIM(RTRIM(d.NIC_Number))) = ''882403211v''
          AND NOT EXISTS (SELECT 1 FROM inserted i
                          WHERE LOWER(LTRIM(RTRIM(i.NIC_Number))) = ''882403211v'')
    ) THROW 51001, ''Protected super administrator account cannot be deleted or renumbered.'', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE LOWER(LTRIM(RTRIM(i.NIC_Number))) = ''882403211v''
          AND (i.Is_SuperAdmin <> 1 OR i.Is_SuperAdmin IS NULL
               OR UPPER(LTRIM(RTRIM(i.U_Status))) <> ''ACTIVE''
               OR UPPER(LTRIM(RTRIM(i.User_type))) <> ''ADMIN'')
    ) THROW 51002, ''Protected super administrator privileges cannot be downgraded.'', 1;
END');

IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl='/IDCard_Media_Upload.aspx')
    INSERT dbo.ApplicationPages(PageName,PageUrl,ModuleName,IsActive)
    VALUES('ID Card Photo Upload','/IDCard_Media_Upload.aspx','Media Unit',1);
ELSE UPDATE dbo.ApplicationPages SET IsActive=1,ModuleName='Media Unit'
    WHERE PageUrl='/IDCard_Media_Upload.aspx';
IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl='/IDCard_Printing.aspx')
    INSERT dbo.ApplicationPages(PageName,PageUrl,ModuleName,IsActive)
    VALUES('ID Card Printing','/IDCard_Printing.aspx','Personal and Administration Department',1);
ELSE UPDATE dbo.ApplicationPages SET IsActive=1,ModuleName='Personal and Administration Department'
    WHERE PageUrl='/IDCard_Printing.aspx';

COMMIT TRANSACTION;
