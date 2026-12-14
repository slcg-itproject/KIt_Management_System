-- Bill Management Module: Bill_Types, Bill_SubCategories, Bill_Registrations
SET NOCOUNT ON;

IF OBJECT_ID('dbo.Bill_Types', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Types (
        BillTypeID INT IDENTITY(1,1) PRIMARY KEY,
        TypeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Bill_Types_TypeName UNIQUE,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Types_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Types_CreatedDate DEFAULT (GETDATE())
    );
END;

IF OBJECT_ID('dbo.Bill_SubCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_SubCategories (
        SubCategoryID INT IDENTITY(1,1) PRIMARY KEY,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_SubCategories_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID),
        SubCategoryName NVARCHAR(150) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_SubCategories_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_SubCategories_CreatedDate DEFAULT (GETDATE()),
        CONSTRAINT UQ_Bill_SubCategories_Type_Name UNIQUE (BillTypeID, SubCategoryName)
    );
END;

IF OBJECT_ID('dbo.Bill_Locations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Locations (
        LocationID INT IDENTITY(1,1) PRIMARY KEY,
        LocationName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Bill_Locations_Name UNIQUE,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Locations_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Locations_CreatedDate DEFAULT (GETDATE())
    );
END;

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

IF OBJECT_ID('dbo.Bill_Registrations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Registrations (
        BillRegID INT IDENTITY(1,1) PRIMARY KEY,
        LocationID INT NULL CONSTRAINT FK_Bill_Registrations_Location FOREIGN KEY REFERENCES dbo.Bill_Locations(LocationID),
        StationName NVARCHAR(150) NOT NULL,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_Registrations_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID),
        SubCategoryID INT NOT NULL CONSTRAINT FK_Bill_Registrations_SubCat FOREIGN KEY REFERENCES dbo.Bill_SubCategories(SubCategoryID),
        AccountNumber NVARCHAR(100) NOT NULL,
        CertifyingOfficer NVARCHAR(200) NULL,
        ConnectionName NVARCHAR(200) NULL,
        BillingCycle NVARCHAR(50) NOT NULL CONSTRAINT DF_Bill_Registrations_Cycle DEFAULT ('Monthly'),
        Remarks NVARCHAR(500) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Registrations_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Registrations_CreatedDate DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF COL_LENGTH('dbo.Bill_Registrations', 'LocationID') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD LocationID INT NULL CONSTRAINT FK_Bill_Registrations_Location FOREIGN KEY REFERENCES dbo.Bill_Locations(LocationID);

IF COL_LENGTH('dbo.Bill_Registrations', 'CertifyingOfficer') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD CertifyingOfficer NVARCHAR(200) NULL;

IF COL_LENGTH('dbo.Bill_Registrations', 'MaxUsageAmount') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD MaxUsageAmount DECIMAL(18,2) NULL;

IF COL_LENGTH('dbo.Bill_Registrations', 'PhoneNumber') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD PhoneNumber NVARCHAR(50) NULL;

IF COL_LENGTH('dbo.Bill_Registrations', 'EndUser') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD EndUser NVARCHAR(200) NULL;

IF OBJECT_ID('dbo.Bill_Custom_Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Custom_Users (
        CustomUserID INT IDENTITY(1,1) PRIMARY KEY,
        EntryType NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_Custom_Users_Type DEFAULT (N'User'),
        FullName NVARCHAR(200) NOT NULL,
        DesignationOrRank NVARCHAR(100) NULL,
        ReferenceNo NVARCHAR(100) NULL,
        ContactNo NVARCHAR(50) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Custom_Users_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Custom_Users_Created DEFAULT (GETDATE())
    );
END;
IF COL_LENGTH('dbo.Bill_Custom_Users', 'EntryType') IS NULL
    ALTER TABLE dbo.Bill_Custom_Users ADD EntryType NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_Custom_Users_Type DEFAULT (N'User');

-- Seed default Locations
IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Locations WHERE LocationName = N'SLCG HQ')
    INSERT INTO dbo.Bill_Locations (LocationName, CreatedBy) VALUES (N'SLCG HQ', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Locations WHERE LocationName = N'Rohana')
    INSERT INTO dbo.Bill_Locations (LocationName, CreatedBy) VALUES (N'Rohana', N'system');

IF OBJECT_ID('dbo.Bill_Payment_Headers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Payment_Headers (
        PaymentBatchID INT IDENTITY(1,1) PRIMARY KEY,
        PaymentMode NVARCHAR(20) NOT NULL,
        MasterInvoiceNo NVARCHAR(100) NULL,
        InvoiceTitle NVARCHAR(250) NULL,
        CategorySubtitle NVARCHAR(300) NULL,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_PayHdr_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID),
        SubCategoryID INT NOT NULL CONSTRAINT FK_Bill_PayHdr_SubCat FOREIGN KEY REFERENCES dbo.Bill_SubCategories(SubCategoryID),
        FormatType NVARCHAR(20) NOT NULL CONSTRAINT DF_Bill_PayHdr_Format DEFAULT ('STANDARD'),
        BillPeriod NVARCHAR(100) NULL,
        BillPeriodFrom DATE NULL,
        BillPeriodTo DATE NULL,
        PaymentDate DATE NOT NULL CONSTRAINT DF_Bill_PayHdr_PayDate DEFAULT (GETDATE()),
        BillImagePath NVARCHAR(500) NULL,
        ImageRotation INT NOT NULL CONSTRAINT DF_Bill_PayHdr_Rot DEFAULT (0),
        TotalPaymentDue DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayHdr_Due DEFAULT (0),
        TotalNetCharge DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayHdr_Net DEFAULT (0),
        Remarks NVARCHAR(500) NULL,
        ApprovalStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_PayHdr_AppStatus DEFAULT (N'Pending'),
        ApprovedBy NVARCHAR(100) NULL,
        ApprovedDate DATETIME NULL,
        ApprovalRemarks NVARCHAR(500) NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_PayHdr_Created DEFAULT (GETDATE())
    );
END;
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovalStatus') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovalStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_PayHdr_AppStatus DEFAULT (N'Pending');
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovedBy') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovedBy NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovedDate') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovedDate DATETIME NULL;
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovalRemarks') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovalRemarks NVARCHAR(500) NULL;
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

IF OBJECT_ID('dbo.Bill_Designated_Officers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Designated_Officers (
        OfficerAssignID INT IDENTITY(1,1) PRIMARY KEY,
        OfficerNIC NVARCHAR(50) NOT NULL,
        OfficerRole NVARCHAR(50) NOT NULL,
        OfficerName NVARCHAR(200) NOT NULL,
        OfficialNo NVARCHAR(60) NULL,
        RankRate NVARCHAR(80) NULL,
        LoginID NVARCHAR(100) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_DesigOff_Active DEFAULT (1),
        ApprovalLevel INT NOT NULL CONSTRAINT DF_Bill_DesigOff_Level DEFAULT (1),
        AssignedBy NVARCHAR(100) NULL,
        AssignedDate DATETIME NOT NULL CONSTRAINT DF_Bill_DesigOff_Date DEFAULT (GETDATE()),
        CONSTRAINT UQ_Bill_DesigOff_NIC_Role UNIQUE (OfficerNIC, OfficerRole)
    );
END;
IF COL_LENGTH('dbo.Bill_Designated_Officers', 'ApprovalLevel') IS NULL
    ALTER TABLE dbo.Bill_Designated_Officers ADD ApprovalLevel INT NOT NULL CONSTRAINT DF_Bill_DesigOff_Level DEFAULT (1);

IF OBJECT_ID('dbo.Bill_Payment_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Payment_Items (
        PaymentItemID INT IDENTITY(1,1) PRIMARY KEY,
        PaymentBatchID INT NOT NULL CONSTRAINT FK_Bill_PayItem_Hdr FOREIGN KEY REFERENCES dbo.Bill_Payment_Headers(PaymentBatchID) ON DELETE CASCADE,
        BillRegID INT NOT NULL CONSTRAINT FK_Bill_PayItem_Reg FOREIGN KEY REFERENCES dbo.Bill_Registrations(BillRegID),
        SerialNo INT NOT NULL,
        RegionCode NVARCHAR(50) NULL,
        LocationName NVARCHAR(150) NOT NULL,
        ConnectionType NVARCHAR(80) NULL,
        AccountNumber NVARCHAR(100) NOT NULL,
        FromDate DATE NULL,
        ToDate DATE NULL,
        Units DECIMAL(18,2) NULL,
        OpeningBalance DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Open DEFAULT (0),
        ElectricityCharge DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Elec DEFAULT (0),
        FAC DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_FAC DEFAULT (0),
        TaxAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Tax DEFAULT (0),
        DrAdjustment DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Dr DEFAULT (0),
        CrAdjustment DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Cr DEFAULT (0),
        PaymentsAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Pay DEFAULT (0),
        PaymentDue DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Due DEFAULT (0),
        NetMonthlyCharge DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Net DEFAULT (0),
        BillMonth NVARCHAR(60) NULL,
        MeterReading NVARCHAR(80) NULL,
        MonthlyCharges DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Mon DEFAULT (0),
        Remarks NVARCHAR(300) NULL
    );
END;

-- Seed default Bill Types
IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Types WHERE TypeName = N'Electricity')
    INSERT INTO dbo.Bill_Types (TypeName, CreatedBy) VALUES (N'Electricity', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Types WHERE TypeName = N'Telephone')
    INSERT INTO dbo.Bill_Types (TypeName, CreatedBy) VALUES (N'Telephone', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Types WHERE TypeName = N'Water')
    INSERT INTO dbo.Bill_Types (TypeName, CreatedBy) VALUES (N'Water', N'system');

DECLARE @ElecId INT = (SELECT TOP 1 BillTypeID FROM dbo.Bill_Types WHERE TypeName = N'Electricity');
DECLARE @TelId INT = (SELECT TOP 1 BillTypeID FROM dbo.Bill_Types WHERE TypeName = N'Telephone');
DECLARE @WaterId INT = (SELECT TOP 1 BillTypeID FROM dbo.Bill_Types WHERE TypeName = N'Water');

-- Seed default Sub Categories
IF @ElecId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @ElecId AND SubCategoryName = N'LECO')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@ElecId, N'LECO', N'system');
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @ElecId AND SubCategoryName = N'EDL')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@ElecId, N'EDL', N'system');
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @ElecId AND SubCategoryName = N'HARBOUR')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@ElecId, N'HARBOUR', N'system');
END;

IF @TelId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @TelId AND SubCategoryName = N'Dialog TV')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@TelId, N'Dialog TV', N'system');
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @TelId AND SubCategoryName = N'Pure TV')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@TelId, N'Pure TV', N'system');
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @TelId AND SubCategoryName = N'LSLT')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@TelId, N'LSLT', N'system');
END;

IF @WaterId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Bill_SubCategories WHERE BillTypeID = @WaterId AND SubCategoryName = N'NWSDB')
        INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@WaterId, N'NWSDB', N'system');
END;
