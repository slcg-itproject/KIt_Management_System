-- Additive migration; run only in BillManagementDB.
-- Adds dbo.Bill_Type_Locations for mapping available locations to each Bill Type,
-- attaches the standard audit trigger, and grants runtime CRUD permissions.
IF DB_NAME() <> N'BillManagementDB'
    THROW 51012, 'Bill_Type_Locations migration requires BillManagementDB.', 1;

IF OBJECT_ID('dbo.Bill_Type_Locations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Type_Locations (
        BillTypeLocationID INT IDENTITY(1,1) PRIMARY KEY,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_Type_Locations_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID) ON DELETE CASCADE,
        LocationID INT NOT NULL CONSTRAINT FK_Bill_Type_Locations_Location FOREIGN KEY REFERENCES dbo.Bill_Locations(LocationID) ON DELETE CASCADE,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Type_Locations_CreatedDate DEFAULT (GETDATE()),
        CONSTRAINT UQ_Bill_Type_Locations_Type_Loc UNIQUE (BillTypeID, LocationID)
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Type_Locations') AND name = N'IX_Bill_Type_Locations_Location')
    CREATE INDEX IX_Bill_Type_Locations_Location ON dbo.Bill_Type_Locations(LocationID);

DECLARE @AuditSql nvarchar(max);
SET @AuditSql = CASE WHEN OBJECT_ID(N'dbo.TR_Audit_Bill_Type_Locations', N'TR') IS NULL THEN N'CREATE' ELSE N'ALTER' END +
N' TRIGGER dbo.[TR_Audit_Bill_Type_Locations] ON dbo.[Bill_Type_Locations]
AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;
    INSERT dbo.Bill_Audit_Log(TableName, Operation, Actor, SqlPrincipal, BeforeData, AfterData)
    SELECT N''Bill_Type_Locations'',
        CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N''Update''
             WHEN EXISTS(SELECT 1 FROM inserted) THEN N''Insert'' ELSE N''Delete'' END,
        NULLIF(CONVERT(nvarchar(64),CONTEXT_INFO()),N''''), ORIGINAL_LOGIN(),
        (SELECT * FROM deleted FOR XML PATH(''row''), ROOT(''rows''), TYPE),
        (SELECT * FROM inserted FOR XML PATH(''row''), ROOT(''rows''), TYPE);
END;';
EXEC sys.sp_executesql @AuditSql;

GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Bill_Type_Locations TO BillManagementRuntime;
