-- =========================================================================
-- TELECOMMUNICATION BILL PAYMENT MANAGEMENT SYSTEM - DATABASE SCHEMA
-- Sri Lanka Coast Guard (SLCG) Dashboard
-- =========================================================================

-- 1. SLCG_Telecommunication_Accounts table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SLCG_Telecommunication_Accounts')
BEGIN
    CREATE TABLE [dbo].[SLCG_Telecommunication_Accounts]
    (
        [Account_Number]        VARCHAR(30) NOT NULL PRIMARY KEY,
        [Location]              VARCHAR(50) NOT NULL,
        [Account_type]          VARCHAR(50) NULL,
        [Certified_officer]     VARCHAR(100) NULL,
        [Certified_officer_ID]  VARCHAR(50) NULL
    );
    PRINT 'Table SLCG_Telecommunication_Accounts created successfully.';
END
ELSE
BEGIN
    PRINT 'Table SLCG_Telecommunication_Accounts already exists.';
END
GO

-- 2. SLCG_Telecommunication_Masterbill table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SLCG_Telecommunication_Masterbill')
BEGIN
    CREATE TABLE [dbo].[SLCG_Telecommunication_Masterbill]
    (
        [ID]                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Invoice_Number]    VARCHAR(50) NOT NULL,
        [Document_Name]     VARCHAR(300) NULL,
        [Invoice]           VARBINARY(MAX) NULL
    );
    PRINT 'Table SLCG_Telecommunication_Masterbill created successfully.';
END
ELSE
BEGIN
    PRINT 'Table SLCG_Telecommunication_Masterbill already exists.';
END
GO

-- 3. Telecommunication_Forward table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Telecommunication_Forward')
BEGIN
    CREATE TABLE [dbo].[Telecommunication_Forward]
    (
        [TRecord_ID]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MSG_Type]              VARCHAR(50) NULL DEFAULT 'TELB',
        [MSG_RefID]             VARCHAR(50) NULL,
        [Invoice_Number]        VARCHAR(50) NOT NULL,
        [Account_Number]        VARCHAR(30) NULL,
        [Certified_Officer]     VARCHAR(100) NULL,
        [Certified_Officer_ID]  VARCHAR(50) NULL,
        [Remarks]               VARCHAR(3000) NULL,
        [Bill_Status]           VARCHAR(20) NULL DEFAULT 'Pending',
        [Authorise_Date]        DATETIME NULL
    );
    PRINT 'Table Telecommunication_Forward created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Telecommunication_Forward already exists.';
END
GO

-- 4. Telecommunication_Conformation table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Telecommunication_Conformation')
BEGIN
    CREATE TABLE [dbo].[Telecommunication_Conformation]
    (
        [TRecord_ID]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MSG_RefID]             VARCHAR(50) NULL,
        [Invoice_Number]        VARCHAR(50) NOT NULL,
        [Certified_Officer]     VARCHAR(100) NULL,
        [Certified_Officer_ID]  VARCHAR(50) NULL,
        [SLCG_Appoinment]       VARCHAR(100) NULL,
        [C_Status]              VARCHAR(20) NULL DEFAULT 'Pending',
        [Authorise_Date]        DATETIME NULL,
        [stage]                 INT NULL
    );
    PRINT 'Table Telecommunication_Conformation created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Telecommunication_Conformation already exists.';
END
GO

-- Indexes for optimal query performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Telecommunication_Forward_Invoice' AND object_id = OBJECT_ID('Telecommunication_Forward'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Telecommunication_Forward_Invoice] ON [dbo].[Telecommunication_Forward] ([Invoice_Number]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Telecommunication_Forward_MSGRef' AND object_id = OBJECT_ID('Telecommunication_Forward'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Telecommunication_Forward_MSGRef] ON [dbo].[Telecommunication_Forward] ([MSG_RefID]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Telecommunication_Conformation_Invoice' AND object_id = OBJECT_ID('Telecommunication_Conformation'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Telecommunication_Conformation_Invoice] ON [dbo].[Telecommunication_Conformation] ([Invoice_Number]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Telecommunication_Conformation_MSGRef' AND object_id = OBJECT_ID('Telecommunication_Conformation'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Telecommunication_Conformation_MSGRef] ON [dbo].[Telecommunication_Conformation] ([MSG_RefID]);
END
GO

-- 5. Optional Seed into ApplicationPages if Permission Management system is installed
IF OBJECT_ID('dbo.ApplicationPages', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Telecommunication_Accounts.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Telecommunication Accounts', '/Telecommunication_Accounts.aspx', 'Electrical Department');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Master_Telecommunication_Bill_Circulation.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Master Telecommunication Bill Circulation', '/Master_Telecommunication_Bill_Circulation.aspx', 'Electrical Department');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/AddTelecommunication_Confirmation.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Telecommunication Payment Confirmation', '/AddTelecommunication_Confirmation.aspx', 'Electrical Department');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Telecommunication_Bill_History.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Telecommunication Bill History', '/Telecommunication_Bill_History.aspx', 'Electrical Department');

    IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Telecommunication_View.aspx')
        INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Telecommunication Bill Verification', '/Telecommunication_View.aspx', 'Electrical Department');

    PRINT 'ApplicationPages registered for Electrical Department Telecommunication Bill module.';
END
GO

