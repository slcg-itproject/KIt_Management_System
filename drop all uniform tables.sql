-- =============================================
-- DROP ALL RELATED TABLES AND STORED PROCEDURES
-- WITH FOREIGN KEY CONSIDERATIONS
-- =============================================

USE CG_Dashboard;
GO

-- =============================================
-- 1. FIRST DROP TABLES WITH FOREIGN KEY DEPENDENCIES
-- (In reverse order of dependency)
-- =============================================

-- Drop mapping table (depends on UniformSizes)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'UniformSizeStockMapping')
BEGIN
    -- Check and drop foreign key constraint
    IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_UniformSizeStockMapping_SizeID')
    BEGIN
        ALTER TABLE UniformSizeStockMapping DROP CONSTRAINT FK_UniformSizeStockMapping_SizeID;
    END
    DROP TABLE UniformSizeStockMapping;
    PRINT 'Dropped table: UniformSizeStockMapping';
END
GO

-- Drop issue items (depends on Uniform_Issue)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Uniform_Issue_Items')
BEGIN
    -- Check and drop foreign key constraint if exists
    IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Uniform_Issue_Items_Uniform_Issue')
    BEGIN
        ALTER TABLE Uniform_Issue_Items DROP CONSTRAINT FK_Uniform_Issue_Items_Uniform_Issue;
    END
    DROP TABLE Uniform_Issue_Items;
    PRINT 'Dropped table: Uniform_Issue_Items';
END
GO

-- Drop uniform issue (depends on Uniform_Request)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Uniform_Issue')
BEGIN
    -- Check and drop foreign key constraint if exists
    IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Uniform_Issue_Uniform_Request')
    BEGIN
        ALTER TABLE Uniform_Issue DROP CONSTRAINT FK_Uniform_Issue_Uniform_Request;
    END
    DROP TABLE Uniform_Issue;
    PRINT 'Dropped table: Uniform_Issue';
END
GO

-- Drop request items (depends on Uniform_Request)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Uniform_Request_Items')
BEGIN
    -- Check and drop foreign key constraint if exists
    IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Uniform_Request_Items_Uniform_Request')
    BEGIN
        ALTER TABLE Uniform_Request_Items DROP CONSTRAINT FK_Uniform_Request_Items_Uniform_Request;
    END
    DROP TABLE Uniform_Request_Items;
    PRINT 'Dropped table: Uniform_Request_Items';
END
GO

-- Drop uniform request (main table)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Uniform_Request')
BEGIN
    DROP TABLE Uniform_Request;
    PRINT 'Dropped table: Uniform_Request';
END
GO

-- Drop staging items (depends on Staging_Stock_Entry)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Staging_Stock_Items')
BEGIN
    -- Check and drop foreign key constraint if exists
    IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Staging_Stock_Items_Staging_Stock_Entry')
    BEGIN
        ALTER TABLE Staging_Stock_Items DROP CONSTRAINT FK_Staging_Stock_Items_Staging_Stock_Entry;
    END
    DROP TABLE Staging_Stock_Items;
    PRINT 'Dropped table: Staging_Stock_Items';
END
GO

-- Drop personal uniform size (depends on UniformSizes)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Personal_Uniform_Size')
BEGIN
    -- Check and drop foreign key constraint if exists
    IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Personal_Uniform_Size_UniformSizes')
    BEGIN
        ALTER TABLE Personal_Uniform_Size DROP CONSTRAINT FK_Personal_Uniform_Size_UniformSizes;
    END
    DROP TABLE Personal_Uniform_Size;
    PRINT 'Dropped table: Personal_Uniform_Size';
END
GO

-- Drop Staging_Stock_Entry (parent table)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Staging_Stock_Entry')
BEGIN
    DROP TABLE Staging_Stock_Entry;
    PRINT 'Dropped table: Staging_Stock_Entry';
END
GO

-- Drop stock table
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Stock')
BEGIN
    DROP TABLE Stock;
    PRINT 'Dropped table: Stock';
END
GO

-- Drop AuthorizationPersonnel table
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AuthorizationPersonnel')
BEGIN
    DROP TABLE AuthorizationPersonnel;
    PRINT 'Dropped table: AuthorizationPersonnel';
END
GO

-- Drop UniformSizes (depends on UniformKitGroups through KitGroup column)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'UniformSizes')
BEGIN
    -- Check if there are any foreign keys referencing this table
    DECLARE @FKName NVARCHAR(200)
    DECLARE fk_cursor CURSOR FOR
    SELECT name 
    FROM sys.foreign_keys 
    WHERE parent_object_id = OBJECT_ID('UniformSizes')
    
    OPEN fk_cursor
    FETCH NEXT FROM fk_cursor INTO @FKName
    
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXEC('ALTER TABLE UniformSizes DROP CONSTRAINT ' + @FKName)
        FETCH NEXT FROM fk_cursor INTO @FKName
    END
    
    CLOSE fk_cursor
    DEALLOCATE fk_cursor
    
    DROP TABLE UniformSizes;
    PRINT 'Dropped table: UniformSizes';
END
GO

-- Drop UniformKitGroups
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'UniformKitGroups')
BEGIN
    DROP TABLE UniformKitGroups;
    PRINT 'Dropped table: UniformKitGroups';
END
GO

-- Drop AuditLog (no dependencies)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLog')
BEGIN
    DROP TABLE AuditLog;
    PRINT 'Dropped table: AuditLog';
END
GO

-- Drop INBOX table
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'INBOX')
BEGIN
    DROP TABLE INBOX;
    PRINT 'Dropped table: INBOX';
END
GO

-- =============================================
-- 2. DROP STORED PROCEDURES
-- =============================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GenerateReferenceNumber')
BEGIN
    DROP PROCEDURE sp_GenerateReferenceNumber;
    PRINT 'Dropped procedure: sp_GenerateReferenceNumber';
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AuthorizeStockEntry')
BEGIN
    DROP PROCEDURE sp_AuthorizeStockEntry;
    PRINT 'Dropped procedure: sp_AuthorizeStockEntry';
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetStockSummary')
BEGIN
    DROP PROCEDURE sp_GetStockSummary;
    PRINT 'Dropped procedure: sp_GetStockSummary';
END
GO

-- =============================================
-- 3. DROP INDEXES (if you want to clean up completely)
-- =============================================

-- Drop indexes from UniformSizes (if they still exist)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UniformSizes_KitGroup' AND object_id = OBJECT_ID('UniformSizes'))
BEGIN
    DROP INDEX IX_UniformSizes_KitGroup ON UniformSizes;
    PRINT 'Dropped index: IX_UniformSizes_KitGroup';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UniformSizes_Gender' AND object_id = OBJECT_ID('UniformSizes'))
BEGIN
    DROP INDEX IX_UniformSizes_Gender ON UniformSizes;
    PRINT 'Dropped index: IX_UniformSizes_Gender';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UniformSizes_IsActive' AND object_id = OBJECT_ID('UniformSizes'))
BEGIN
    DROP INDEX IX_UniformSizes_IsActive ON UniformSizes;
    PRINT 'Dropped index: IX_UniformSizes_IsActive';
END
GO

-- Drop indexes from AuditLog
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AuditLog_PerformedDate' AND object_id = OBJECT_ID('AuditLog'))
BEGIN
    DROP INDEX IX_AuditLog_PerformedDate ON AuditLog;
    PRINT 'Dropped index: IX_AuditLog_PerformedDate';
END
GO

-- Drop indexes from Personal_Uniform_Size
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Personal_Uniform_Size_NATIONAL_ID' AND object_id = OBJECT_ID('Personal_Uniform_Size'))
BEGIN
    DROP INDEX IX_Personal_Uniform_Size_NATIONAL_ID ON Personal_Uniform_Size;
    PRINT 'Dropped index: IX_Personal_Uniform_Size_NATIONAL_ID';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Personal_Uniform_Size_SizeID' AND object_id = OBJECT_ID('Personal_Uniform_Size'))
BEGIN
    DROP INDEX IX_Personal_Uniform_Size_SizeID ON Personal_Uniform_Size;
    PRINT 'Dropped index: IX_Personal_Uniform_Size_SizeID';
END
GO

-- Drop indexes from AuthorizationPersonnel
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AuthPersonnel_Status' AND object_id = OBJECT_ID('AuthorizationPersonnel'))
BEGIN
    DROP INDEX IX_AuthPersonnel_Status ON AuthorizationPersonnel;
    PRINT 'Dropped index: IX_AuthPersonnel_Status';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AuthPersonnel_NationalID' AND object_id = OBJECT_ID('AuthorizationPersonnel'))
BEGIN
    DROP INDEX IX_AuthPersonnel_NationalID ON AuthorizationPersonnel;
    PRINT 'Dropped index: IX_AuthPersonnel_NationalID';
END
GO

-- Drop indexes from Staging tables
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Staging_Status' AND object_id = OBJECT_ID('Staging_Stock_Entry'))
BEGIN
    DROP INDEX IX_Staging_Status ON Staging_Stock_Entry;
    PRINT 'Dropped index: IX_Staging_Status';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Staging_RefNo' AND object_id = OBJECT_ID('Staging_Stock_Entry'))
BEGIN
    DROP INDEX IX_Staging_RefNo ON Staging_Stock_Entry;
    PRINT 'Dropped index: IX_Staging_RefNo';
END
GO

-- Drop indexes from Stock
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Stock_ItemName' AND object_id = OBJECT_ID('Stock'))
BEGIN
    DROP INDEX IX_Stock_ItemName ON Stock;
    PRINT 'Dropped index: IX_Stock_ItemName';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Stock_ItemCode' AND object_id = OBJECT_ID('Stock'))
BEGIN
    DROP INDEX IX_Stock_ItemCode ON Stock;
    PRINT 'Dropped index: IX_Stock_ItemCode';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Stock_ReferenceNo' AND object_id = OBJECT_ID('Stock'))
BEGIN
    DROP INDEX IX_Stock_ReferenceNo ON Stock;
    PRINT 'Dropped index: IX_Stock_ReferenceNo';
END
GO

-- Drop indexes from UniformSizeStockMapping (if table still exists)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UniformSizeStockMapping_SizeID' AND object_id = OBJECT_ID('UniformSizeStockMapping'))
BEGIN
    DROP INDEX IX_UniformSizeStockMapping_SizeID ON UniformSizeStockMapping;
    PRINT 'Dropped index: IX_UniformSizeStockMapping_SizeID';
END
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UniformSizeStockMapping_ItemCode' AND object_id = OBJECT_ID('UniformSizeStockMapping'))
BEGIN
    DROP INDEX IX_UniformSizeStockMapping_ItemCode ON UniformSizeStockMapping;
    PRINT 'Dropped index: IX_UniformSizeStockMapping_ItemCode';
END
GO

PRINT '=============================================';
PRINT 'ALL TABLES, PROCEDURES, AND INDEXES DROPPED!';
PRINT '=============================================';