-- =========================================================================
-- WATER BILL PAYMENT MANAGEMENT SYSTEM - DATABASE SCHEMA
-- =========================================================================

-- 1. SLCG_Water_Accounts table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SLCG_Water_Accounts')
BEGIN
    CREATE TABLE [dbo].[SLCG_Water_Accounts]
    (
        [Account_Number]        VARCHAR(30) NOT NULL PRIMARY KEY,
        [Location]              VARCHAR(50) NOT NULL,
        [Account_type]          VARCHAR(50) NULL,
        [Certified_officer]     VARCHAR(100) NULL,
        [Certified_officer_ID]  VARCHAR(50) NULL
    );
    PRINT 'Table SLCG_Water_Accounts created successfully.';
END
ELSE
BEGIN
    PRINT 'Table SLCG_Water_Accounts already exists.';
END
GO

-- 2. SLCG_Water_Masterbill table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SLCG_Water_Masterbill')
BEGIN
    CREATE TABLE [dbo].[SLCG_Water_Masterbill]
    (
        [ID]                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Invoice_Number]    VARCHAR(50) NOT NULL,
        [Document_Name]     VARCHAR(300) NULL,
        [Invoice]           VARBINARY(MAX) NULL
    );
    PRINT 'Table SLCG_Water_Masterbill created successfully.';
END
ELSE
BEGIN
    PRINT 'Table SLCG_Water_Masterbill already exists.';
END
GO

-- 3. Water_Forward table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Water_Forward')
BEGIN
    CREATE TABLE [dbo].[Water_Forward]
    (
        [WRecord_ID]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MSG_Type]              VARCHAR(50) NULL DEFAULT 'WTB',
        [MSG_RefID]             VARCHAR(50) NULL,
        [Invoice_Number]        VARCHAR(50) NOT NULL,
        [Account_Number]        VARCHAR(30) NULL,
        [Certified_Officer]     VARCHAR(100) NULL,
        [Certified_Officer_ID]  VARCHAR(50) NULL,
        [Remarks]               VARCHAR(3000) NULL,
        [Bill_Status]           VARCHAR(20) NULL DEFAULT 'Pending',
        [Authorise_Date]        DATETIME NULL
    );
    PRINT 'Table Water_Forward created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Water_Forward already exists.';
END
GO

-- 4. Water_Conformation table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Water_Conformation')
BEGIN
    CREATE TABLE [dbo].[Water_Conformation]
    (
        [WRecord_ID]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MSG_RefID]             VARCHAR(50) NULL,
        [Invoice_Number]        VARCHAR(50) NOT NULL,
        [Certified_Officer]     VARCHAR(100) NULL,
        [Certified_Officer_ID]  VARCHAR(50) NULL,
        [SLCG_Appoinment]       VARCHAR(100) NULL,
        [C_Status]              VARCHAR(20) NULL DEFAULT 'Pending',
        [Authorise_Date]        DATETIME NULL,
        [stage]                 INT NULL
    );
    PRINT 'Table Water_Conformation created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Water_Conformation already exists.';
END
GO

-- Indexes for optimal query performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Water_Forward_Invoice' AND object_id = OBJECT_ID('Water_Forward'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Water_Forward_Invoice] ON [dbo].[Water_Forward] ([Invoice_Number]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Water_Forward_MSGRef' AND object_id = OBJECT_ID('Water_Forward'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Water_Forward_MSGRef] ON [dbo].[Water_Forward] ([MSG_RefID]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Water_Conformation_Invoice' AND object_id = OBJECT_ID('Water_Conformation'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Water_Conformation_Invoice] ON [dbo].[Water_Conformation] ([Invoice_Number]);
END
GO

-- 5. Optional Seed into ApplicationPages if Permission Management system is installed
IF OBJECT_ID('dbo.ApplicationPages', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Water_Accounts.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Water Accounts', '/Water_Accounts.aspx', 'Civil Engineering');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Master_Water_Bill_Circulation.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Master Water Bill Circulation', '/Master_Water_Bill_Circulation.aspx', 'Civil Engineering');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/AddWater_Confirmation.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Water Payment Confirmation', '/AddWater_Confirmation.aspx', 'Civil Engineering');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Water_Bill_History.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Water Bill History', '/Water_Bill_History.aspx', 'Civil Engineering');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Water_View.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Water Bill Verification', '/Water_View.aspx', 'Civil Engineering');

    PRINT 'ApplicationPages registered for Civil Engineering Water Bill module.';
END
GO

