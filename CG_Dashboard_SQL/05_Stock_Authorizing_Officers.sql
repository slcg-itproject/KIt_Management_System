-- Run once in CG_Dashboard. The two numbered slots are shared by both bars.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.Stock_Authorizing_Officers','U') IS NULL
BEGIN
    CREATE TABLE dbo.Stock_Authorizing_Officers (
        SlotNumber TINYINT NOT NULL CONSTRAINT PK_Stock_Authorizing_Officers PRIMARY KEY,
        OfficerNIC CHAR(20) NOT NULL REFERENCES dbo.Member_Sign_Up(NIC_Number),
        IsActive BIT NOT NULL,
        UpdatedByNIC CHAR(20) NOT NULL,
        UpdatedDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT CK_Stock_Authorizing_Officers_Slot CHECK (SlotNumber IN (1,2))
    );
    CREATE UNIQUE INDEX UX_Stock_Authorizing_Officers_ActiveNIC
        ON dbo.Stock_Authorizing_Officers(OfficerNIC) WHERE IsActive=1;
END;
IF OBJECT_ID('dbo.Stock_Authorizing_Officer_Audit','U') IS NULL
BEGIN
    CREATE TABLE dbo.Stock_Authorizing_Officer_Audit (
        AuditID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SlotNumber TINYINT NOT NULL CHECK (SlotNumber IN (1,2)),
        PreviousOfficerNIC CHAR(20) NULL,
        NewOfficerNIC CHAR(20) NULL,
        PreviousIsActive BIT NULL,
        NewIsActive BIT NOT NULL,
        ChangedByNIC CHAR(20) NOT NULL,
        ChangedDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        Reason NVARCHAR(500) NOT NULL
    );
END;
COMMIT TRANSACTION;
