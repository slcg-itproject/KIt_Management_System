--........kit start 
-- =============================================
-- Database: CG_Dashboard
-- Complete setup script (ItemCode = SizeID enforced at DB level)
-- =============================================

USE CG_Dashboard;
GO

-- ============================================
-- 0. DROP existing objects (children first)
-- ============================================
DROP TRIGGER IF EXISTS trg_Stock_ResolveSizeID;
DROP TRIGGER IF EXISTS trg_StagingItems_ResolveSizeID;
DROP TRIGGER IF EXISTS trg_UniformRequestItems_ResolveSizeID;
DROP TRIGGER IF EXISTS trg_UniformIssueItems_ResolveSizeID;
GO

DROP TABLE IF EXISTS Uniform_Issue_Items;
DROP TABLE IF EXISTS Uniform_Issue;
DROP TABLE IF EXISTS Uniform_Request_Items;
DROP TABLE IF EXISTS Uniform_Request;
DROP TABLE IF EXISTS INBOX;
DROP TABLE IF EXISTS Stock;
DROP TABLE IF EXISTS Staging_Stock_Items;
DROP TABLE IF EXISTS Staging_Stock_Entry;
DROP TABLE IF EXISTS AuthorizationPersonnel;
DROP TABLE IF EXISTS Personal_Uniform_Size;
DROP TABLE IF EXISTS AuditLog;
DROP TABLE IF EXISTS UniformSizes;
DROP TABLE IF EXISTS UniformKitGroups;
GO

-- ============================================
-- 1. AUDIT LOG
-- ============================================
CREATE TABLE AuditLog (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    ActionType NVARCHAR(20) NOT NULL,
    TableName NVARCHAR(50) NOT NULL,
    RecordID NVARCHAR(100),
    OldValue NVARCHAR(MAX),
    NewValue NVARCHAR(MAX),
    PerformedBy NVARCHAR(100),
    PerformedDate DATETIME DEFAULT GETDATE()
);
GO

CREATE INDEX IX_AuditLog_TableName ON AuditLog(TableName);
CREATE INDEX IX_AuditLog_PerformedDate ON AuditLog(PerformedDate);
CREATE INDEX IX_AuditLog_ActionType ON AuditLog(ActionType);
CREATE INDEX IX_AuditLog_PerformedBy ON AuditLog(PerformedBy);
CREATE INDEX IX_AuditLog_TableName_PerformedDate ON AuditLog(TableName, PerformedDate);
GO

-- ============================================
-- 2. UNIFORM KIT GROUPS
-- ============================================
CREATE TABLE UniformKitGroups (
    GroupID INT PRIMARY KEY IDENTITY(1,1),
    GroupName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    LastModified DATETIME DEFAULT GETDATE()
);
GO

CREATE INDEX IX_UniformKitGroups_IsActive ON UniformKitGroups(IsActive);
GO

-- ============================================
-- 3. UNIFORM SIZES (source of truth for ItemCode)
-- ============================================
CREATE TABLE UniformSizes (
    SizeID INT PRIMARY KEY IDENTITY(1,1),
    KitGroup NVARCHAR(100) NOT NULL,
    KitSize NVARCHAR(50) NOT NULL,
    Gender NVARCHAR(20) NOT NULL,
    Priority INT NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    LastModified DATETIME DEFAULT GETDATE(),
    CreatedBy NVARCHAR(100),
    ModifiedBy NVARCHAR(100),
    CONSTRAINT UK_KitGroup_Size UNIQUE (KitGroup, KitSize, Gender)
);
GO

CREATE INDEX IX_UniformSizes_KitGroup ON UniformSizes(KitGroup);
CREATE INDEX IX_UniformSizes_IsActive ON UniformSizes(IsActive);
CREATE INDEX IX_UniformSizes_Gender ON UniformSizes(Gender);
CREATE INDEX IX_UniformSizes_KitGroup_IsActive ON UniformSizes(KitGroup, IsActive);
CREATE INDEX IX_UniformSizes_KitGroup_Gender_IsActive ON UniformSizes(KitGroup, Gender, IsActive);
CREATE INDEX IX_UniformSizes_Priority ON UniformSizes(Priority);
GO

-- Insert Uniform Kit Groups
INSERT INTO UniformKitGroups (GroupName, Description, IsActive) VALUES
('Badge Peak Anodice', 'Anodized peak badge for dress uniforms', 1),
('Badge Beret Brass', 'Brass beret badge', 1),
('Button Gilt', 'Gilt buttons in various sizes', 1),
('Cap Beret', 'Beret cap in various sizes', 1),
('Cap Peak Cloth Beige', 'Baseball style beige peak cap with rank variations', 1),
('Epaulette', 'Rank epaulettes for officers and senior sailors', 1),
('Shoulder Loops', 'Rank shoulder loops for officers and senior sailors', 1),
('Shoes Rubber Brown', 'Brown rubber shoes', 1),
('T-Shirt PT', 'Physical Training t-shirt', 1),
('Short PT', 'Physical Training shorts', 1),
('Shirt Short Sleeve Beige', 'Short sleeve beige shirt', 1),
('Trouser Beige', 'Beige trousers', 1),
('Badges SUB Embroidered', 'Embroidered submarine badges for junior sailors', 1),
('Badges SUB Printed', 'Printed submarine badges for junior sailors', 1),
('Buckle Steel CG Embossed', 'Steel embossed buckle', 1),
('Belt Beige', 'Beige belt', 1),
('Socks Beige', 'Beige socks', 1),
('Ribbon Duck Cap', 'Duck cap ribbon', 1),
('Name Tag', 'Name identification tag', 1),
('Twill Material Beige', 'Beige twill fabric material', 1),
('Popline White', 'White poplin fabric material', 1),
('Warm Cloth', 'Warm/winter clothing material', 1),
('Armler CGP', 'CGP armlet insignia', 1),
('Insignia CGP', 'CGP general insignia', 1),
('Sea Rig T-Shirt with Shoulder Loop', 'Sea rig t-shirt with shoulder loops', 1),
('Sea Rig T-Shirt without Shoulder Loop', 'Sea rig t-shirt without shoulder loops', 1),
('Sea Rig Short', 'Sea rig shorts', 1),
('Life Guard Body Fit', 'Life guard body fit uniform', 1),
('Life Guard T-Shirt', 'Life guard t-shirt', 1),
('Life Guard Short', 'Life guard shorts', 1),
('Life Guard Bottom', 'Life guard bottom wear', 1),
('Cap Life Guard', 'Life guard cap', 1),
('Cap Head for Life Saving', 'Life saving head cap', 1),
('OIL SPILL RESPONSE OVERALL', 'OIL SPILL RESPONSE OVERALL', 1);
GO

-- Insert Uniform Sizes
INSERT INTO UniformSizes (KitGroup, KitSize, Gender, Priority, IsActive) VALUES
-- Badge Peak Anodice
('Badge Peak Anodice', 'Officers', 'Unisex', 11, 1),
('Badge Peak Anodice', 'Senior Sailors', 'Unisex', 12, 1),
('Badge Peak Anodice', 'Junior Sailors', 'Unisex', 13, 1),
-- Badge Beret Brass
('Badge Beret Brass', 'Officers', 'Unisex', 11, 1),
('Badge Beret Brass', 'Senior Sailors', 'Unisex', 12, 1),
('Badge Beret Brass', 'Junior Sailors', 'Unisex', 13, 1),
-- Button Gilt
('Button Gilt', '1 inch', 'Unisex', 11, 1),
('Button Gilt', '5/8 inch', 'Unisex', 12, 1),
('Button Gilt', '7/8 inch', 'Unisex', 13, 1),
-- Cap Beret
('Cap Beret', '6 7/8"', 'Unisex', 11, 1),
('Cap Beret', '7"', 'Unisex', 12, 1),
('Cap Beret', '7 1/2"', 'Unisex', 13, 1),
-- Cap Peak Cloth Beige
('Cap Peak Cloth Beige', 'Officers - LCDR & Below', 'Unisex', 11, 1),
('Cap Peak Cloth Beige', 'Officers - CAPT/CDR (S/WREATH)', 'Unisex', 12, 1),
('Cap Peak Cloth Beige', 'Officers - RADM/CMDE (D/WREATH)', 'Unisex', 13, 1),
('Cap Peak Cloth Beige', 'Senior Sailors', 'Unisex', 14, 1),
('Cap Peak Cloth Beige', 'Junior Sailors', 'Unisex', 15, 1),
-- Epaulette
('Epaulette', 'RADM', 'Unisex', 41, 1),
('Epaulette', 'CMDE', 'Unisex', 42, 1),
('Epaulette', 'CAPT', 'Unisex', 43, 1),
('Epaulette', 'CDR', 'Unisex', 44, 1),
('Epaulette', 'LCDR', 'Unisex', 45, 1),
('Epaulette', 'LT', 'Unisex', 46, 1),
('Epaulette', 'SLT', 'Unisex', 47, 1),
('Epaulette', 'MCPO', 'Unisex', 48, 1),
('Epaulette', 'FCPO', 'Unisex', 49, 1),
('Epaulette', 'CPO', 'Unisex', 50, 1),
('Epaulette', 'PO', 'Unisex', 51, 1),
-- Shoulder Loops
('Shoulder Loops', 'RADM', 'Unisex', 41, 1),
('Shoulder Loops', 'CMDE', 'Unisex', 42, 1),
('Shoulder Loops', 'CAPT', 'Unisex', 43, 1),
('Shoulder Loops', 'CDR', 'Unisex', 44, 1),
('Shoulder Loops', 'LCDR', 'Unisex', 45, 1),
('Shoulder Loops', 'LT', 'Unisex', 46, 1),
('Shoulder Loops', 'SLT', 'Unisex', 47, 1),
('Shoulder Loops', 'MCPO', 'Unisex', 48, 1),
('Shoulder Loops', 'FCPO', 'Unisex', 49, 1),
('Shoulder Loops', 'CPO', 'Unisex', 50, 1),
('Shoulder Loops', 'PO', 'Unisex', 51, 1),
-- Shoes Rubber Brown
('Shoes Rubber Brown', '7"', 'Unisex', 11, 1),
('Shoes Rubber Brown', '8"', 'Unisex', 12, 1),
('Shoes Rubber Brown', '9"', 'Unisex', 13, 1),
('Shoes Rubber Brown', '10"', 'Unisex', 14, 1),
-- T-Shirt PT
('T-Shirt PT', 'S', 'Unisex', 21, 1),
('T-Shirt PT', 'M', 'Unisex', 22, 1),
('T-Shirt PT', 'L', 'Unisex', 23, 1),
('T-Shirt PT', 'XL', 'Unisex', 24, 1),
('T-Shirt PT', 'XXL', 'Unisex', 25, 1),
-- Short PT
('Short PT', 'S', 'Unisex', 21, 1),
('Short PT', 'M', 'Unisex', 22, 1),
('Short PT', 'L', 'Unisex', 23, 1),
('Short PT', 'XL', 'Unisex', 24, 1),
('Short PT', 'XXL', 'Unisex', 25, 1),
-- Shirt Short Sleeve Beige
('Shirt Short Sleeve Beige', '14 1/2"', 'Male', 21, 1),
('Shirt Short Sleeve Beige', '15"', 'Male', 22, 1),
('Shirt Short Sleeve Beige', '15 1/2"', 'Male', 23, 1),
('Shirt Short Sleeve Beige', '16"', 'Male', 24, 1),
('Shirt Short Sleeve Beige', '16 1/2"', 'Male', 25, 1),
('Shirt Short Sleeve Beige', '17"', 'Male', 26, 1),
-- Trouser Beige
('Trouser Beige', '28"', 'Male', 21, 1),
('Trouser Beige', '30"', 'Male', 22, 1),
('Trouser Beige', '32"', 'Male', 23, 1),
('Trouser Beige', '34"', 'Male', 24, 1),
('Trouser Beige', '36"', 'Male', 25, 1),
('Trouser Beige', '38"', 'Male', 26, 1),
-- Badges SUB Embroidered
('Badges SUB Embroidered', 'Leading Rate', 'Unisex', 11, 1),
('Badges SUB Embroidered', 'Able Rate', 'Unisex', 12, 1),
('Badges SUB Embroidered', 'Ordinary Rate', 'Unisex', 13, 1),
-- Badges SUB Printed
('Badges SUB Printed', 'Leading Rate', 'Unisex', 11, 1),
('Badges SUB Printed', 'Able Rate', 'Unisex', 12, 1),
('Badges SUB Printed', 'Ordinary Rate', 'Unisex', 13, 1),
-- Standard Items
('Buckle Steel CG Embossed', 'Standard', 'Unisex', 99, 1),
('Belt Beige', 'Standard', 'Unisex', 99, 1),
('Socks Beige', 'Standard', 'Unisex', 99, 1),
('Ribbon Duck Cap', 'Standard', 'Unisex', 99, 1),
('Name Tag', 'Standard', 'Unisex', 99, 1),
('Twill Material Beige', 'Standard', 'Unisex', 99, 1),
('Popline White', 'Standard', 'Unisex', 99, 1),
('Warm Cloth', 'Standard', 'Unisex', 99, 1),
('Armler CGP', 'Standard', 'Unisex', 99, 1),
('Insignia CGP', 'Standard', 'Unisex', 99, 1),
-- Sea Rig T-Shirt with Shoulder Loop
('Sea Rig T-Shirt with Shoulder Loop', 'S', 'Unisex', 21, 1),
('Sea Rig T-Shirt with Shoulder Loop', 'M', 'Unisex', 22, 1),
('Sea Rig T-Shirt with Shoulder Loop', 'L', 'Unisex', 23, 1),
('Sea Rig T-Shirt with Shoulder Loop', 'XL', 'Unisex', 24, 1),
('Sea Rig T-Shirt with Shoulder Loop', 'XXL', 'Unisex', 25, 1),
-- Sea Rig Short
('Sea Rig Short', 'S', 'Unisex', 21, 1),
('Sea Rig Short', 'M', 'Unisex', 22, 1),
('Sea Rig Short', 'L', 'Unisex', 23, 1),
('Sea Rig Short', 'XL', 'Unisex', 24, 1),
('Sea Rig Short', 'XXL', 'Unisex', 25, 1);
GO

INSERT INTO UniformSizes (KitGroup, KitSize, Gender, Priority, IsActive, CreatedBy) VALUES
('Life Guard Body Fit', 'S', 'Unisex', 1, 1, 'System'),
('Life Guard Body Fit', 'M', 'Unisex', 1, 1, 'System'),
('Life Guard Body Fit', 'L', 'Unisex', 1, 1, 'System'),
('Life Guard T-Shirt', 'S', 'Unisex', 1, 1, 'System'),
('Life Guard T-Shirt', 'M', 'Unisex', 1, 1, 'System'),
('Life Guard T-Shirt', 'L', 'Unisex', 1, 1, 'System'),
('Life Guard T-Shirt', 'XL', 'Unisex', 1, 1, 'System'),
('Life Guard T-Shirt', 'XXL', 'Unisex', 1, 1, 'System'),
('Life Guard Short', 'S', 'Unisex', 1, 1, 'System'),
('Life Guard Short', 'M', 'Unisex', 1, 1, 'System'),
('Life Guard Short', 'L', 'Unisex', 1, 1, 'System'),
('Life Guard Short', 'XL', 'Unisex', 1, 1, 'System'),
('Life Guard Short', 'XXL', 'Unisex', 1, 1, 'System'),
('Life Guard Bottom', 'S', 'Unisex', 1, 1, 'System'),
('Life Guard Bottom', 'M', 'Unisex', 1, 1, 'System'),
('Life Guard Bottom', 'L', 'Unisex', 1, 1, 'System'),
('Life Guard Bottom', 'XL', 'Unisex', 1, 1, 'System'),
('Life Guard Bottom', 'XXL', 'Unisex', 1, 1, 'System'),
('Cap Life Guard', 'Standard', 'Unisex', 1, 1, 'System'),
('Cap Head for Life Saving', 'Standard', 'Unisex', 1, 1, 'System');
GO

-- ============================================
-- 4. PERSONAL UNIFORM SIZE
-- ============================================
CREATE TABLE Personal_Uniform_Size (
    ID BIGINT IDENTITY(1,1) NOT NULL,
    NATIONAL_ID VARCHAR(30) NOT NULL,
    SizeID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    Date_Assigned DATE NULL,
    Remarks NVARCHAR(200) NULL,
    Created_Date DATETIME NOT NULL DEFAULT GETDATE(),
    Modified_Date DATETIME NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Active',
    CourseVerified BIT NULL DEFAULT 0,
    CONSTRAINT PK_Personal_Uniform_Size PRIMARY KEY CLUSTERED (ID ASC),
    CONSTRAINT FK_Personal_Uniform_Size_UniformSizes FOREIGN KEY (SizeID) REFERENCES UniformSizes(SizeID)
);
GO

CREATE NONCLUSTERED INDEX IX_Personal_Uniform_Size_NATIONAL_ID ON Personal_Uniform_Size(NATIONAL_ID ASC);
CREATE NONCLUSTERED INDEX IX_Personal_Uniform_Size_SizeID ON Personal_Uniform_Size(SizeID ASC);
GO

-- ============================================
-- 5. AUTHORIZATION PERSONNEL
-- ============================================
CREATE TABLE AuthorizationPersonnel (
    AuthID INT PRIMARY KEY IDENTITY(1,1),
    OfficialNo VARCHAR(30),
    NationalID VARCHAR(30) NOT NULL,
    FullName NVARCHAR(800) NOT NULL,
    RankRate NVARCHAR(50),
    Status VARCHAR(20) DEFAULT 'Active',
    Role NVARCHAR(50) DEFAULT 'Authorizer',
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedDate DATETIME DEFAULT GETDATE(),
    CreatedBy NVARCHAR(50),
    ModifiedBy NVARCHAR(50)
);
GO

CREATE INDEX IX_AuthPersonnel_Status ON AuthorizationPersonnel(Status);
CREATE INDEX IX_AuthPersonnel_NationalID ON AuthorizationPersonnel(NationalID);
GO

-- ============================================
-- 6. STAGING TABLES
-- ============================================
CREATE TABLE Staging_Stock_Entry (
    StagingID INT PRIMARY KEY IDENTITY(1,1),
    ReferenceNo NVARCHAR(50) NOT NULL UNIQUE,
    OrderNo NVARCHAR(50) NOT NULL,
    BillNumber NVARCHAR(50),
    SupplierName NVARCHAR(200),
    EntryDate DATE,
    SubmittedBy VARCHAR(30),
    SubmissionDateTime DATETIME DEFAULT GETDATE(),
    Status VARCHAR(20) DEFAULT 'Pending',
    RejectReason NVARCHAR(500)
);
GO

CREATE INDEX IX_Staging_Status ON Staging_Stock_Entry(Status);
CREATE INDEX IX_Staging_RefNo ON Staging_Stock_Entry(ReferenceNo);
GO

-- Staging items: ItemCode is a computed column (SizeID as string).
-- SizeID is nullable so a trigger can resolve it from incoming ItemCode/ItemName.
CREATE TABLE Staging_Stock_Items (
    StagingItemID INT PRIMARY KEY IDENTITY(1,1),
    StagingID INT FOREIGN KEY REFERENCES Staging_Stock_Entry(StagingID),
    SizeID INT NULL,
    ItemCode AS (CAST(SizeID AS NVARCHAR(50))) PERSISTED,
    ItemName NVARCHAR(200),
    Quantity INT,
    Price DECIMAL(18,2),
    Total AS (Quantity * Price) PERSISTED
);
GO

CREATE INDEX IX_StagingItems_SizeID ON Staging_Stock_Items(SizeID);
GO

-- ============================================
-- 7. MAIN STOCK TABLE
-- ============================================
-- SizeID is nullable so the trigger below can resolve it from
-- an incoming ItemCode or ItemName. Existing code that inserts ItemCode
-- keeps working thanks to the INSTEAD OF INSERT trigger.
CREATE TABLE Stock (
    StockID INT PRIMARY KEY IDENTITY(1,1),
    ReferenceNo NVARCHAR(50),
    OrderNo NVARCHAR(50),
    BillNumber NVARCHAR(50),
    SupplierName NVARCHAR(200),
    EntryDate DATE,
    SizeID INT NULL,
    ItemCode AS (CAST(SizeID AS NVARCHAR(50))) PERSISTED,
    ItemName NVARCHAR(200),
    Quantity INT,
    Price DECIMAL(18,2),
    Total AS (Quantity * Price) PERSISTED,
    AuthorizedBy VARCHAR(30),
    AuthorizationDate DATETIME DEFAULT GETDATE()
);
GO

CREATE INDEX IX_Stock_ItemName ON Stock(ItemName);
CREATE INDEX IX_Stock_ItemCode ON Stock(ItemCode);
CREATE INDEX IX_Stock_SizeID ON Stock(SizeID);
CREATE INDEX IX_Stock_ReferenceNo ON Stock(ReferenceNo);
GO

-- ============================================
-- 7a. Trigger: resolve SizeID for Stock inserts
-- ============================================
IF OBJECT_ID('trg_Stock_ResolveSizeID', 'TR') IS NOT NULL
    DROP TRIGGER trg_Stock_ResolveSizeID;
GO

CREATE TRIGGER trg_Stock_ResolveSizeID
ON Stock
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Stock
        (ReferenceNo, OrderNo, BillNumber, SupplierName, EntryDate,
         SizeID, ItemName, Quantity, Price, AuthorizedBy, AuthorizationDate)
    SELECT 
        i.ReferenceNo, i.OrderNo, i.BillNumber, i.SupplierName, i.EntryDate,
        COALESCE(
            i.SizeID,
            TRY_CAST(i.ItemCode AS INT),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' - ' + us.KitSize + ' (' + us.Gender + ')'),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' (' + us.KitSize + ')'),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName LIKE us.KitGroup + '%'
               AND i.ItemName LIKE '%' + us.KitSize + '%'
             ORDER BY 
                 CASE WHEN i.ItemName LIKE us.KitGroup + '%' + us.KitSize + '%' THEN 0 ELSE 1 END,
                 us.Priority)
        ) AS SizeID,
        i.ItemName, i.Quantity, i.Price, i.AuthorizedBy,
        ISNULL(i.AuthorizationDate, GETDATE())
    FROM inserted i;
END
GO

-- ============================================
-- 7b. Trigger: resolve SizeID for Staging inserts
-- ============================================
IF OBJECT_ID('trg_StagingItems_ResolveSizeID', 'TR') IS NOT NULL
    DROP TRIGGER trg_StagingItems_ResolveSizeID;
GO

CREATE TRIGGER trg_StagingItems_ResolveSizeID
ON Staging_Stock_Items
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Staging_Stock_Items
        (StagingID, SizeID, ItemName, Quantity, Price)
    SELECT 
        i.StagingID,
        COALESCE(
            i.SizeID,
            TRY_CAST(i.ItemCode AS INT),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' - ' + us.KitSize + ' (' + us.Gender + ')'),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' (' + us.KitSize + ')'),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName LIKE us.KitGroup + '%'
               AND i.ItemName LIKE '%' + us.KitSize + '%'
             ORDER BY 
                 CASE WHEN i.ItemName LIKE us.KitGroup + '%' + us.KitSize + '%' THEN 0 ELSE 1 END,
                 us.Priority)
        ) AS SizeID,
        i.ItemName, i.Quantity, i.Price
    FROM inserted i;
END
GO




-- ============================================
-- 8. INBOX
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='INBOX' AND xtype='U')
BEGIN
    CREATE TABLE INBOX (
        Record_ID INT IDENTITY(1,1) PRIMARY KEY,
        MSG_RefID VARCHAR(50) NOT NULL,
        MSG_Type NVARCHAR(50),
        Certified_officer_ID NVARCHAR(50),
        MSG_Status VARCHAR(20) DEFAULT 'Pending',
        FormID INT NULL,
        CreatedDate DATETIME DEFAULT GETDATE()
    );
END
GO

-- ============================================
-- 9. STORED PROCEDURES
-- ============================================
IF OBJECT_ID('sp_GenerateReferenceNumber', 'P') IS NOT NULL
    DROP PROCEDURE sp_GenerateReferenceNumber;
GO

CREATE PROCEDURE sp_GenerateReferenceNumber
    @Prefix VARCHAR(10) = 'REF',
    @ReferenceNo NVARCHAR(50) OUTPUT
AS
BEGIN
    DECLARE @DatePart VARCHAR(20)
    SET @DatePart = FORMAT(GETDATE(), 'yyyyMMddHHmmss')
    DECLARE @Seq INT
    SELECT @Seq = ISNULL(MAX(CAST(SUBSTRING(ReferenceNo, LEN(@Prefix) + LEN(@DatePart) + 2, 3) AS INT)), 0) + 1
    FROM Staging_Stock_Entry
    WHERE ReferenceNo LIKE @Prefix + '-' + FORMAT(GETDATE(), 'yyyyMMdd') + '%'

    SET @ReferenceNo = @Prefix + '-' + @DatePart + '-' + RIGHT('000' + CAST(@Seq AS VARCHAR), 3)
END
GO

IF OBJECT_ID('sp_AuthorizeStockEntry', 'P') IS NOT NULL
    DROP PROCEDURE sp_AuthorizeStockEntry;
GO

CREATE PROCEDURE sp_AuthorizeStockEntry
    @ReferenceNo NVARCHAR(50),
    @Action VARCHAR(20),
    @AuthorizedBy VARCHAR(30),
    @RejectReason NVARCHAR(500) = NULL
AS
BEGIN
    BEGIN TRANSACTION

    IF @Action = 'Approve'
    BEGIN
        INSERT INTO Stock (ReferenceNo, OrderNo, BillNumber, SupplierName, EntryDate,
                           SizeID, ItemName, Quantity, Price, AuthorizedBy)
        SELECT 
            sse.ReferenceNo, sse.OrderNo, sse.BillNumber, sse.SupplierName, sse.EntryDate,
            ssi.SizeID, ssi.ItemName, ssi.Quantity, ssi.Price, @AuthorizedBy
        FROM Staging_Stock_Entry sse
        INNER JOIN Staging_Stock_Items ssi ON sse.StagingID = ssi.StagingID
        WHERE sse.ReferenceNo = @ReferenceNo

        UPDATE Staging_Stock_Entry 
        SET Status = 'Approved'
        WHERE ReferenceNo = @ReferenceNo

        UPDATE INBOX 
        SET MSG_Status = 'Approved'
        WHERE MSG_RefID = @ReferenceNo
    END
    ELSE IF @Action = 'Reject'
    BEGIN
        UPDATE Staging_Stock_Entry 
        SET Status = 'Rejected',
            RejectReason = @RejectReason
        WHERE ReferenceNo = @ReferenceNo

        UPDATE INBOX 
        SET MSG_Status = 'Rejected'
        WHERE MSG_RefID = @ReferenceNo
    END

    COMMIT TRANSACTION
END
GO

IF OBJECT_ID('sp_GetStockSummary', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetStockSummary;
GO

CREATE PROCEDURE sp_GetStockSummary
    @ItemName VARCHAR(200) = NULL
AS
BEGIN
    IF @ItemName IS NULL
    BEGIN
        SELECT 
            ItemCode,
            ItemName,
            SUM(Quantity) AS TotalQuantity,
            AVG(Price) AS AveragePrice,
            COUNT(*) AS Entries
        FROM Stock
        GROUP BY ItemCode, ItemName
        ORDER BY ItemName
    END
    ELSE
    BEGIN
        SELECT 
            ItemCode,
            ItemName,
            SUM(Quantity) AS TotalQuantity,
            AVG(Price) AS AveragePrice,
            COUNT(*) AS Entries
        FROM Stock
        WHERE ItemName LIKE '%' + @ItemName + '%'
        GROUP BY ItemCode, ItemName
        ORDER BY ItemName
    END
END
GO


-----
IF OBJECT_ID('sp_DeductStockFIFO', 'P') IS NOT NULL
    DROP PROCEDURE sp_DeductStockFIFO;
GO

CREATE PROCEDURE sp_DeductStockFIFO
    @SizeID INT,
    @Qty INT,
    @PerformedBy NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- First check overall availability
    DECLARE @Available INT;
    SELECT @Available = ISNULL(SUM(Quantity), 0) 
    FROM Stock 
    WHERE ItemCode = CAST(@SizeID AS NVARCHAR(50)) AND Quantity > 0;

    IF @Available < @Qty
    BEGIN
        DECLARE @Msg NVARCHAR(200) = 
            CONCAT('Insufficient stock for SizeID ', @SizeID, 
                   '. Requested: ', @Qty, ', Available: ', @Available);
        THROW 50010, @Msg, 1;
    END

    -- FIFO deduction by StockID
    DECLARE @Remaining INT = @Qty;

    DECLARE @Rows TABLE (StockID INT, Quantity INT);
    INSERT INTO @Rows (StockID, Quantity)
    SELECT StockID, Quantity
    FROM Stock
    WHERE ItemCode = CAST(@SizeID AS NVARCHAR(50)) AND Quantity > 0
    ORDER BY StockID ASC;

    DECLARE @StockID INT, @RowQty INT;

    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT StockID, Quantity FROM @Rows ORDER BY StockID;

    OPEN cur;
    FETCH NEXT FROM cur INTO @StockID, @RowQty;

    WHILE @@FETCH_STATUS = 0 AND @Remaining > 0
    BEGIN
        DECLARE @Deduct INT = CASE WHEN @RowQty < @Remaining THEN @RowQty ELSE @Remaining END;

        UPDATE Stock
        SET Quantity = Quantity - @Deduct
        WHERE StockID = @StockID;

        SET @Remaining = @Remaining - @Deduct;

        FETCH NEXT FROM cur INTO @StockID, @RowQty;
    END

    CLOSE cur;
    DEALLOCATE cur;
END
GO

-- ============================================
-- 10. UNIFORM REQUEST TABLES
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Uniform_Request' AND xtype='U')
BEGIN
    CREATE TABLE Uniform_Request (
        RequestID NVARCHAR(50) PRIMARY KEY,
        NICNumber NVARCHAR(50) NOT NULL,
        OfficialNo NVARCHAR(50),
        FullName NVARCHAR(200),
        RankRate NVARCHAR(100),
        [Base] NVARCHAR(100),
        Station NVARCHAR(100),
        SLCGIDType NVARCHAR(20),
        OCGN_SLCG_Number NVARCHAR(50),
        DivisionalOfficerNIC NVARCHAR(50),
        DivisionalOfficerName NVARCHAR(200),
        RequestDate DATETIME DEFAULT GETDATE(),
        RequestStatus NVARCHAR(50) DEFAULT 'Pending',
        KITOIC_NIC NVARCHAR(50),
        KITOIC_Name NVARCHAR(200),
        KITOIC_ApprovalDate DATETIME,
        SubjectClerk_NIC NVARCHAR(50),
        SubjectClerk_Name NVARCHAR(200),
        RejectionReason NVARCHAR(500),
        CreatedBy NVARCHAR(50),
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedBy NVARCHAR(50),
        ModifiedDate DATETIME
    )
END
GO

-- Request items: SizeID is the real key; ItemCode is auto-derived.
-- A trigger resolves SizeID from incoming ItemCode/ItemName for
-- compatibility with existing app code that inserts ItemCode.
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Uniform_Request_Items' AND xtype='U')
BEGIN
    CREATE TABLE Uniform_Request_Items (
        RequestItemID INT IDENTITY(1,1) PRIMARY KEY,
        RequestID NVARCHAR(50) NOT NULL,
        SizeID INT NULL,
        ItemCode AS (CAST(SizeID AS NVARCHAR(50))) PERSISTED,
        ItemName NVARCHAR(200) NOT NULL,
        RequestedQuantity INT NOT NULL,
        DO_RecommendedQuantity INT,
        KIT_ApprovedQuantity INT,
        FinalIssuedQuantity INT,
        Status NVARCHAR(50) DEFAULT 'Requested',
        Remarks NVARCHAR(500),
        CreatedBy NVARCHAR(50),
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedBy NVARCHAR(50),
        ModifiedDate DATETIME,
        FOREIGN KEY (RequestID) REFERENCES Uniform_Request(RequestID)
    )
END
GO

CREATE INDEX IX_URI_RequestID ON Uniform_Request_Items(RequestID);
CREATE INDEX IX_URI_SizeID ON Uniform_Request_Items(SizeID);
CREATE INDEX IX_URI_ItemCode ON Uniform_Request_Items(ItemCode);
GO

-- Trigger: resolve SizeID for Uniform_Request_Items inserts
IF OBJECT_ID('trg_UniformRequestItems_ResolveSizeID', 'TR') IS NOT NULL
    DROP TRIGGER trg_UniformRequestItems_ResolveSizeID;
GO

CREATE TRIGGER trg_UniformRequestItems_ResolveSizeID
ON Uniform_Request_Items
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Uniform_Request_Items
        (RequestID, SizeID, ItemName, RequestedQuantity, DO_RecommendedQuantity,
         KIT_ApprovedQuantity, FinalIssuedQuantity, Status, Remarks,
         CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
    SELECT 
        i.RequestID,
        COALESCE(
            i.SizeID,
            -- numeric ItemCode -> SizeID
            TRY_CAST(i.ItemCode AS INT),
            -- exact match against standard display format
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' - ' + us.KitSize + ' (' + us.Gender + ')'),
            -- legacy "KitGroup (KitSize)" format
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' (' + us.KitSize + ')'),
            -- partial match
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName LIKE us.KitGroup + '%'
               AND i.ItemName LIKE '%' + us.KitSize + '%'
             ORDER BY 
                 CASE WHEN i.ItemName LIKE us.KitGroup + '%' + us.KitSize + '%' THEN 0 ELSE 1 END,
                 us.Priority)
        ) AS SizeID,
        i.ItemName,
        i.RequestedQuantity, i.DO_RecommendedQuantity, i.KIT_ApprovedQuantity,
        i.FinalIssuedQuantity, i.Status, i.Remarks,
        i.CreatedBy, i.CreatedDate, i.ModifiedBy, i.ModifiedDate
    FROM inserted i;
END
GO

-- ============================================
-- 11. UNIFORM ISSUE TABLES
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Uniform_Issue' AND xtype='U')
BEGIN
    CREATE TABLE Uniform_Issue (
        IssueReferenceID NVARCHAR(50) PRIMARY KEY,
        RequestID NVARCHAR(50) NOT NULL,
        NICNumber NVARCHAR(50) NOT NULL,
        OfficialNo NVARCHAR(50),
        FullName NVARCHAR(200),
        RankRate NVARCHAR(100),
        [Base] NVARCHAR(100),
        Station NVARCHAR(100),
        IssueDate DATETIME DEFAULT GETDATE(),
        IssuedBy_NIC NVARCHAR(50),
        IssuedByName NVARCHAR(200),
        ConfirmedBy_NIC NVARCHAR(50),
        ConfirmedByName NVARCHAR(200),
        ConfirmedDate DATETIME,
        IssueStatus NVARCHAR(50) DEFAULT 'Pending_Confirmation',
        RejectionReason NVARCHAR(500),
        CreatedBy NVARCHAR(50),
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedBy NVARCHAR(50),
        ModifiedDate DATETIME,
        FOREIGN KEY (RequestID) REFERENCES Uniform_Request(RequestID)
    )
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Uniform_Issue_Items' AND xtype='U')
BEGIN
    CREATE TABLE Uniform_Issue_Items (
        IssueItemID INT IDENTITY(1,1) PRIMARY KEY,
        IssueReferenceID NVARCHAR(50) NOT NULL,
        SizeID INT NULL,
        ItemCode AS (CAST(SizeID AS NVARCHAR(50))) PERSISTED,
        ItemName NVARCHAR(200) NOT NULL,
        IssuedQuantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) DEFAULT 0,
        TotalPrice DECIMAL(18,2) DEFAULT 0,
        Remarks NVARCHAR(500),
        CreatedBy NVARCHAR(50),
        CreatedDate DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (IssueReferenceID) REFERENCES Uniform_Issue(IssueReferenceID)
    )
END
GO

CREATE INDEX IX_UII_IssueRefID ON Uniform_Issue_Items(IssueReferenceID);
CREATE INDEX IX_UII_SizeID ON Uniform_Issue_Items(SizeID);
CREATE INDEX IX_UII_ItemCode ON Uniform_Issue_Items(ItemCode);
GO

-- Trigger: resolve SizeID for Uniform_Issue_Items inserts
IF OBJECT_ID('trg_UniformIssueItems_ResolveSizeID', 'TR') IS NOT NULL
    DROP TRIGGER trg_UniformIssueItems_ResolveSizeID;
GO

CREATE TRIGGER trg_UniformIssueItems_ResolveSizeID
ON Uniform_Issue_Items
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Uniform_Issue_Items
        (IssueReferenceID, SizeID, ItemName, IssuedQuantity, UnitPrice,
         TotalPrice, Remarks, CreatedBy, CreatedDate)
    SELECT 
        i.IssueReferenceID,
        COALESCE(
            i.SizeID,
            TRY_CAST(i.ItemCode AS INT),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' - ' + us.KitSize + ' (' + us.Gender + ')'),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName = us.KitGroup + ' (' + us.KitSize + ')'),
            (SELECT TOP 1 us.SizeID FROM UniformSizes us
             WHERE i.ItemName LIKE us.KitGroup + '%'
               AND i.ItemName LIKE '%' + us.KitSize + '%'
             ORDER BY 
                 CASE WHEN i.ItemName LIKE us.KitGroup + '%' + us.KitSize + '%' THEN 0 ELSE 1 END,
                 us.Priority)
        ) AS SizeID,
        i.ItemName, i.IssuedQuantity, i.UnitPrice, i.TotalPrice,
        i.Remarks, i.CreatedBy, i.CreatedDate
    FROM inserted i;
END
GO


--USE CG_Dashboard;
--GO

--ALTER TABLE Uniform_Issue          ALTER COLUMN IssueStatus   NVARCHAR(50) NULL;
--ALTER TABLE Uniform_Request        ALTER COLUMN RequestStatus NVARCHAR(50) NOT NULL;
--ALTER TABLE Uniform_Request_Items  ALTER COLUMN Status        NVARCHAR(50) NOT NULL;
--GO

-- ============================================
-- 12. FINAL VERIFY
-- ============================================
SELECT 'Setup Complete!' AS Status;
SELECT 'UniformKitGroups' AS TableName, COUNT(*) AS [Count] FROM UniformKitGroups
UNION ALL
SELECT 'UniformSizes', COUNT(*) FROM UniformSizes
UNION ALL
SELECT 'Stock', COUNT(*) FROM Stock
UNION ALL
SELECT 'Uniform_Request_Items', COUNT(*) FROM Uniform_Request_Items;
GO



