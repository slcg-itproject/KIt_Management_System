-- Additive migration; run only in BillManagementDB.
-- Adds configurable multi-level approval workflow (Bill_Approval_Config,
-- Bill_Designated_Officers.ApprovalLevel, Bill_Payment_Headers.CurrentApprovalLevel/TotalApprovalLevels,
-- and Bill_Payment_Approval_Steps) with audit triggers and runtime permissions.
IF DB_NAME() <> N'BillManagementDB'
    THROW 51013, 'Multi-level approval migration requires BillManagementDB.', 1;

IF COL_LENGTH('dbo.Bill_Designated_Officers', 'ApprovalLevel') IS NULL
    ALTER TABLE dbo.Bill_Designated_Officers ADD ApprovalLevel INT NOT NULL CONSTRAINT DF_Bill_DesigOff_Level DEFAULT (1);

IF COL_LENGTH('dbo.Bill_Payment_Headers', 'CurrentApprovalLevel') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD CurrentApprovalLevel INT NOT NULL CONSTRAINT DF_Bill_PayHdr_CurLevel DEFAULT (1);

IF COL_LENGTH('dbo.Bill_Payment_Headers', 'TotalApprovalLevels') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD TotalApprovalLevels INT NOT NULL CONSTRAINT DF_Bill_PayHdr_TotLevels DEFAULT (1);

IF OBJECT_ID('dbo.Bill_Approval_Config', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Approval_Config (
        ConfigID INT NOT NULL CONSTRAINT PK_Bill_Approval_Config PRIMARY KEY,
        TotalLevels INT NOT NULL CONSTRAINT DF_Bill_Approval_Config_Levels DEFAULT (1),
        UpdatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Approval_Config_Updated DEFAULT (GETDATE()),
        CONSTRAINT CK_Bill_Approval_Config_Singleton CHECK (ConfigID = 1),
        CONSTRAINT CK_Bill_Approval_Config_Range CHECK (TotalLevels BETWEEN 1 AND 5)
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Approval_Config WHERE ConfigID = 1)
    INSERT INTO dbo.Bill_Approval_Config (ConfigID, TotalLevels, UpdatedBy) VALUES (1, 1, N'system');

IF OBJECT_ID('dbo.Bill_Payment_Approval_Steps', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Payment_Approval_Steps (
        ApprovalStepID INT IDENTITY(1,1) PRIMARY KEY,
        PaymentBatchID INT NOT NULL CONSTRAINT FK_Bill_AppStep_Hdr FOREIGN KEY REFERENCES dbo.Bill_Payment_Headers(PaymentBatchID) ON DELETE CASCADE,
        ApprovalLevel INT NOT NULL,
        Decision NVARCHAR(30) NOT NULL,
        DecidedByNIC NVARCHAR(50) NULL,
        DecidedByName NVARCHAR(200) NULL,
        DecidedByLogin NVARCHAR(100) NULL,
        DecisionDate DATETIME NOT NULL CONSTRAINT DF_Bill_AppStep_Date DEFAULT (GETDATE()),
        Remarks NVARCHAR(500) NULL,
        CONSTRAINT UQ_Bill_AppStep_Batch_Level UNIQUE (PaymentBatchID, ApprovalLevel)
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Payment_Approval_Steps') AND name = N'IX_Bill_AppStep_Batch')
    CREATE INDEX IX_Bill_AppStep_Batch ON dbo.Bill_Payment_Approval_Steps(PaymentBatchID);

DECLARE @Tbl sysname, @Sql nvarchar(max);
DECLARE Cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN (N'Bill_Approval_Config', N'Bill_Payment_Approval_Steps');
OPEN Cur;
FETCH NEXT FROM Cur INTO @Tbl;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Sql = CASE WHEN OBJECT_ID(N'dbo.TR_Audit_' + @Tbl, N'TR') IS NULL THEN N'CREATE' ELSE N'ALTER' END +
    N' TRIGGER dbo.' + QUOTENAME(N'TR_Audit_' + @Tbl) + N' ON dbo.' + QUOTENAME(@Tbl) + N'
    AFTER INSERT, UPDATE, DELETE AS
    BEGIN
        SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;
        INSERT dbo.Bill_Audit_Log(TableName, Operation, Actor, SqlPrincipal, BeforeData, AfterData)
        SELECT N''' + @Tbl + N''',
            CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N''Update''
                 WHEN EXISTS(SELECT 1 FROM inserted) THEN N''Insert'' ELSE N''Delete'' END,
            NULLIF(CONVERT(nvarchar(64),CONTEXT_INFO()),N''''), ORIGINAL_LOGIN(),
            (SELECT * FROM deleted FOR XML PATH(''row''), ROOT(''rows''), TYPE),
            (SELECT * FROM inserted FOR XML PATH(''row''), ROOT(''rows''), TYPE);
    END;';
    EXEC sys.sp_executesql @Sql;
    FETCH NEXT FROM Cur INTO @Tbl;
END;
CLOSE Cur;
DEALLOCATE Cur;

GRANT SELECT, INSERT, UPDATE ON dbo.Bill_Approval_Config TO BillManagementRuntime;
GRANT SELECT, INSERT, UPDATE ON dbo.Bill_Payment_Approval_Steps TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Approval_Config TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Payment_Approval_Steps TO BillManagementRuntime;
