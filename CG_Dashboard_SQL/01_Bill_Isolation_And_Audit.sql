-- Additive migration; run only in BillManagementDB through 00_Create_BillManagementDB.sql.
IF DB_NAME() <> N'BillManagementDB'
    THROW 51010, 'Bill isolation migration requires BillManagementDB.', 1;

IF COL_LENGTH('dbo.Bill_Payment_Headers', 'EntryToken') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD EntryToken uniqueidentifier NULL;
-- Dynamic DDL avoids SQL Server 2012 compiling a newly added column too early.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Bill_Payment_Headers') AND name='UX_Bill_Payment_EntryToken')
    EXEC(N'CREATE UNIQUE INDEX UX_Bill_Payment_EntryToken ON dbo.Bill_Payment_Headers(EntryToken) WHERE EntryToken IS NOT NULL');

IF OBJECT_ID(N'dbo.Bill_Audit_Log', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Audit_Log (
        AuditID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TableName sysname NOT NULL,
        Operation nvarchar(10) NOT NULL,
        Actor nvarchar(64) NULL,
        SqlPrincipal sysname NOT NULL,
        OccurredUtc datetime2 NOT NULL CONSTRAINT DF_Bill_Audit_Utc DEFAULT SYSUTCDATETIME(),
        BeforeData xml NULL,
        AfterData xml NULL
    );
END;

-- Audit complete rows, including changes made outside the application. The
-- audit record is committed/rolled back in the same transaction as its change.
DECLARE @BillTable sysname, @AuditSql nvarchar(max);
DECLARE BillAuditTables CURSOR LOCAL FAST_FORWARD FOR
    SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN
    ('Bill_Types','Bill_SubCategories','Bill_Locations','Bill_Type_Locations','Bill_Registrations',
     'Bill_Custom_Users','Bill_Designated_Officers','Bill_Approval_Config','Bill_Payment_Headers','Bill_Payment_Items','Bill_Payment_Approval_Steps');
OPEN BillAuditTables;
FETCH NEXT FROM BillAuditTables INTO @BillTable;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @AuditSql = CASE WHEN OBJECT_ID(N'dbo.TR_Audit_' + @BillTable, N'TR') IS NULL THEN N'CREATE' ELSE N'ALTER' END +
    N' TRIGGER dbo.' + QUOTENAME(N'TR_Audit_' + @BillTable) + N' ON dbo.' + QUOTENAME(@BillTable) + N'
    AFTER INSERT, UPDATE, DELETE AS
    BEGIN
        SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;
        INSERT dbo.Bill_Audit_Log(TableName, Operation, Actor, SqlPrincipal, BeforeData, AfterData)
        SELECT N''' + @BillTable + N''',
            CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N''Update''
                 WHEN EXISTS(SELECT 1 FROM inserted) THEN N''Insert'' ELSE N''Delete'' END,
            NULLIF(CONVERT(nvarchar(64),CONTEXT_INFO()),N''''), ORIGINAL_LOGIN(),
            (SELECT * FROM deleted FOR XML PATH(''row''), ROOT(''rows''), TYPE),
            (SELECT * FROM inserted FOR XML PATH(''row''), ROOT(''rows''), TYPE);
    END;';
    EXEC sys.sp_executesql @AuditSql;
    FETCH NEXT FROM BillAuditTables INTO @BillTable;
END;
CLOSE BillAuditTables;
DEALLOCATE BillAuditTables;

REVOKE DELETE ON SCHEMA::dbo FROM BillManagementRuntime;
GRANT SELECT, INSERT, UPDATE ON SCHEMA::dbo TO BillManagementRuntime;
GRANT DELETE ON dbo.Bill_Types TO BillManagementRuntime;
GRANT DELETE ON dbo.Bill_SubCategories TO BillManagementRuntime;
GRANT DELETE ON dbo.Bill_Locations TO BillManagementRuntime;
GRANT DELETE ON dbo.Bill_Type_Locations TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Registrations TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Custom_Users TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Designated_Officers TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Approval_Config TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Payment_Headers TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Payment_Items TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Payment_Approval_Steps TO BillManagementRuntime;
DENY INSERT, UPDATE, DELETE ON dbo.Bill_Audit_Log TO BillManagementRuntime;
