-- Kit Management Module: Categories, Size Groups, Kit Items, Entitlement Scales (SLCGO 202), and Audit Log
SET NOCOUNT ON;

IF OBJECT_ID('dbo.Kit_Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Categories (
        CategoryID INT IDENTITY(1,1) PRIMARY KEY,
        CategoryCode NVARCHAR(20) NULL,
        CategoryName NVARCHAR(120) NOT NULL CONSTRAINT UQ_Kit_Categories_Name UNIQUE,
        Description NVARCHAR(300) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_Categories_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Categories_CreatedDate DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Size_Groups', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Size_Groups (
        SizeGroupID INT IDENTITY(1,1) PRIMARY KEY,
        GroupName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Kit_Size_Groups_Name UNIQUE,
        AvailableSizes NVARCHAR(500) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_Size_Groups_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Size_Groups_CreatedDate DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF COL_LENGTH('dbo.Kit_Size_Groups', 'ModifiedBy') IS NULL
    ALTER TABLE dbo.Kit_Size_Groups ADD ModifiedBy NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Kit_Size_Groups', 'ModifiedDate') IS NULL
    ALTER TABLE dbo.Kit_Size_Groups ADD ModifiedDate DATETIME NULL;

IF OBJECT_ID('dbo.Kit_Sources', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Sources (
        SourceID INT IDENTITY(1,1) PRIMARY KEY,
        SourceCode NVARCHAR(30) NOT NULL CONSTRAINT UQ_Kit_Sources_Code UNIQUE,
        SourceName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Kit_Sources_Name UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Kit_Sources_Sort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_Sources_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Sources_Created DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Units', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Units (
        UnitID INT IDENTITY(1,1) PRIMARY KEY,
        UnitCode NVARCHAR(30) NOT NULL CONSTRAINT UQ_Kit_Units_Code UNIQUE,
        UnitName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Kit_Units_Name UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Kit_Units_Sort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_Units_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Units_Created DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Replacement_Rules', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Replacement_Rules (
        RuleID INT IDENTITY(1,1) PRIMARY KEY,
        RuleCode NVARCHAR(30) NOT NULL CONSTRAINT UQ_Kit_RepRules_Code UNIQUE,
        RuleName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Kit_RepRules_Name UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Kit_RepRules_Sort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_RepRules_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_RepRules_Created DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Personnel_Groups', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Personnel_Groups (
        PersonnelGroupID INT IDENTITY(1,1) PRIMARY KEY,
        GroupKey NVARCHAR(80) NOT NULL CONSTRAINT UQ_Kit_PersGrp_Key UNIQUE,
        GroupName NVARCHAR(180) NOT NULL CONSTRAINT UQ_Kit_PersGrp_Name UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Kit_PersGrp_Sort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_PersGrp_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_PersGrp_Created DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Rank_Notes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Rank_Notes (
        RankNoteID INT IDENTITY(1,1) PRIMARY KEY,
        NoteText NVARCHAR(150) NOT NULL CONSTRAINT UQ_Kit_RankNotes_Text UNIQUE,
        Description NVARCHAR(250) NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_Kit_RankNotes_Sort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_RankNotes_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_RankNotes_Created DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Items (
        KitItemID INT IDENTITY(1,1) PRIMARY KEY,
        ItemCode NVARCHAR(50) NOT NULL CONSTRAINT UQ_Kit_Items_Code UNIQUE,
        ItemName NVARCHAR(200) NOT NULL,
        CategoryID INT NOT NULL CONSTRAINT FK_Kit_Items_Category FOREIGN KEY REFERENCES dbo.Kit_Categories(CategoryID),
        SourceType NVARCHAR(30) NOT NULL CONSTRAINT DF_Kit_Items_Source DEFAULT (N'SLCG'),
        UnitOfMeasure NVARCHAR(30) NOT NULL CONSTRAINT DF_Kit_Items_UOM DEFAULT (N'Nos'),
        RequiresSize BIT NOT NULL CONSTRAINT DF_Kit_Items_ReqSize DEFAULT (0),
        SizeGroupID INT NULL CONSTRAINT FK_Kit_Items_SizeGroup FOREIGN KEY REFERENCES dbo.Kit_Size_Groups(SizeGroupID),
        IsStitchable BIT NOT NULL CONSTRAINT DF_Kit_Items_Stitchable DEFAULT (0),
        AllowUsedReissue BIT NOT NULL CONSTRAINT DF_Kit_Items_UsedReissue DEFAULT (0),
        DefaultReplacementMode NVARCHAR(30) NOT NULL CONSTRAINT DF_Kit_Items_RepMode DEFAULT (N'Periodic'),
        ReOrderLevel DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Items_ReOrder DEFAULT (0),
        MinimumStock DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Items_MinStock DEFAULT (0),
        MaximumStock DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Items_MaxStock DEFAULT (0),
        Remarks NVARCHAR(500) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_Items_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Items_CreatedDate DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Item_Entitlements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Item_Entitlements (
        EntitlementID INT IDENTITY(1,1) PRIMARY KEY,
        KitItemID INT NOT NULL CONSTRAINT FK_Kit_Entitlements_Item FOREIGN KEY REFERENCES dbo.Kit_Items(KitItemID) ON DELETE CASCADE,
        PersonnelCategory NVARCHAR(80) NOT NULL,
        RankOrNote NVARCHAR(150) NULL,
        InitialQty DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Ent_Initial DEFAULT (0),
        PeriodicQty DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Ent_Periodic DEFAULT (0),
        PeriodicYears INT NULL,
        IsOnCondemnation BIT NOT NULL CONSTRAINT DF_Kit_Ent_Condemnation DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_Ent_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Ent_CreatedDate DEFAULT (GETDATE())
    );
END;

IF OBJECT_ID('dbo.Kit_Stock_Balances', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Stock_Balances (
        StockBalanceID INT IDENTITY(1,1) PRIMARY KEY,
        KitItemID INT NOT NULL CONSTRAINT FK_Kit_Stock_Item FOREIGN KEY REFERENCES dbo.Kit_Items(KitItemID),
        StoreLocation NVARCHAR(150) NOT NULL,
        ItemSize NVARCHAR(50) NOT NULL CONSTRAINT DF_Kit_Stock_Size DEFAULT (N'Standard'),
        StockCondition NVARCHAR(30) NOT NULL CONSTRAINT DF_Kit_Stock_Cond DEFAULT (N'New'),
        QuantityOnHand DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Stock_Qty DEFAULT (0),
        LastOnchargedDate DATETIME NULL,
        LastIssuedDate DATETIME NULL,
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL,
        CONSTRAINT UQ_Kit_Stock_Unique UNIQUE (KitItemID, StoreLocation, ItemSize, StockCondition)
    );
END;

IF OBJECT_ID('dbo.Kit_Oncharge_Headers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Oncharge_Headers (
        OnchargeID INT IDENTITY(1,1) PRIMARY KEY,
        EntryToken UNIQUEIDENTIFIER NULL,
        VoucherNo NVARCHAR(60) NOT NULL CONSTRAINT UQ_Kit_Oncharge_Voucher UNIQUE,
        OnchargeDate DATE NOT NULL,
        ReceiptType NVARCHAR(50) NOT NULL,
        StoreLocation NVARCHAR(150) NOT NULL,
        AuthorityRef NVARCHAR(150) NULL,
        SupplierOrUnit NVARCHAR(200) NULL,
        Remarks NVARCHAR(500) NULL,
        TotalLines INT NOT NULL CONSTRAINT DF_Kit_Oncharge_Lines DEFAULT (0),
        TotalQuantity DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_Oncharge_Qty DEFAULT (0),
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Kit_Oncharge_Status DEFAULT (N'Posted'),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Oncharge_Created DEFAULT (GETDATE())
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Oncharge_Headers') AND name = N'UX_Kit_Oncharge_EntryToken')
    EXEC(N'CREATE UNIQUE INDEX UX_Kit_Oncharge_EntryToken ON dbo.Kit_Oncharge_Headers(EntryToken) WHERE EntryToken IS NOT NULL');

IF OBJECT_ID('dbo.Kit_Oncharge_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Oncharge_Items (
        OnchargeItemID INT IDENTITY(1,1) PRIMARY KEY,
        OnchargeID INT NOT NULL CONSTRAINT FK_Kit_OnchargeItems_Hdr FOREIGN KEY REFERENCES dbo.Kit_Oncharge_Headers(OnchargeID) ON DELETE CASCADE,
        KitItemID INT NOT NULL CONSTRAINT FK_Kit_OnchargeItems_Item FOREIGN KEY REFERENCES dbo.Kit_Items(KitItemID),
        ItemSize NVARCHAR(50) NOT NULL CONSTRAINT DF_Kit_OnchargeItem_Size DEFAULT (N'Standard'),
        StockCondition NVARCHAR(30) NOT NULL CONSTRAINT DF_Kit_OnchargeItem_Cond DEFAULT (N'New'),
        Quantity DECIMAL(18,2) NOT NULL,
        UnitCost DECIMAL(18,2) NOT NULL CONSTRAINT DF_Kit_OnchargeItem_Cost DEFAULT (0),
        LineRemarks NVARCHAR(300) NULL
    );
END;

IF OBJECT_ID('dbo.Kit_Stock_Ledger', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Stock_Ledger (
        LedgerID BIGINT IDENTITY(1,1) PRIMARY KEY,
        KitItemID INT NOT NULL CONSTRAINT FK_Kit_Ledger_Item FOREIGN KEY REFERENCES dbo.Kit_Items(KitItemID),
        StoreLocation NVARCHAR(150) NOT NULL,
        ItemSize NVARCHAR(50) NOT NULL,
        StockCondition NVARCHAR(30) NOT NULL,
        MovementType NVARCHAR(30) NOT NULL,
        ReferenceNo NVARCHAR(60) NOT NULL,
        QtyChange DECIMAL(18,2) NOT NULL,
        BalanceAfter DECIMAL(18,2) NOT NULL,
        Notes NVARCHAR(300) NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_Ledger_Created DEFAULT (GETDATE())
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Stock_Balances') AND name = N'IX_Kit_Stock_Balances_Item')
    CREATE INDEX IX_Kit_Stock_Balances_Item ON dbo.Kit_Stock_Balances(KitItemID, StoreLocation);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Oncharge_Headers') AND name = N'IX_Kit_Oncharge_Headers_Date')
    CREATE INDEX IX_Kit_Oncharge_Headers_Date ON dbo.Kit_Oncharge_Headers(OnchargeDate DESC, OnchargeID DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Oncharge_Items') AND name = N'IX_Kit_Oncharge_Items_Hdr')
    CREATE INDEX IX_Kit_Oncharge_Items_Hdr ON dbo.Kit_Oncharge_Items(OnchargeID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Stock_Ledger') AND name = N'IX_Kit_Stock_Ledger_Item')
    CREATE INDEX IX_Kit_Stock_Ledger_Item ON dbo.Kit_Stock_Ledger(KitItemID, CreatedDate DESC);

IF OBJECT_ID('dbo.Kit_Audit_Log', 'U') IS NOT NULL AND COL_LENGTH('dbo.Kit_Audit_Log', 'SqlPrincipal') IS NULL
    DROP TABLE dbo.Kit_Audit_Log;

IF OBJECT_ID('dbo.Kit_Audit_Log', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Audit_Log (
        AuditID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TableName SYSNAME NOT NULL,
        Operation NVARCHAR(10) NOT NULL,
        Actor NVARCHAR(64) NULL,
        SqlPrincipal SYSNAME NOT NULL,
        OccurredUtc DATETIME2 NOT NULL CONSTRAINT DF_Kit_Audit_Utc DEFAULT SYSUTCDATETIME(),
        BeforeData XML NULL,
        AfterData XML NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Items') AND name = N'IX_Kit_Items_Category')
    CREATE INDEX IX_Kit_Items_Category ON dbo.Kit_Items(CategoryID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Items') AND name = N'IX_Kit_Items_Source_Active')
    CREATE INDEX IX_Kit_Items_Source_Active ON dbo.Kit_Items(SourceType, IsActive);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Kit_Item_Entitlements') AND name = N'IX_Kit_Entitlements_Item')
    CREATE INDEX IX_Kit_Entitlements_Item ON dbo.Kit_Item_Entitlements(KitItemID);

-- Seed Kit Categories
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Uniform Clothing (Beige)')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'UCB', N'Uniform Clothing (Beige)', N'Beige shirts, trousers and standard Coast Guard working uniforms', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Ceremonial & Mess Dress')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'CMD', N'Ceremonial & Mess Dress', N'White/Blue tunics, bush jackets, mess dress and ceremonial attire', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Footwear')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'FTW', N'Footwear', N'Leather shoes, rubber shoes, deck shoes, boots and sandals', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Headgear & Caps')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'HGC', N'Headgear & Caps', N'Peaked caps, cap covers, duck caps and head caps', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Badges, Insignia & Ribbons')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'BIR', N'Badges, Insignia & Ribbons', N'Cap badges, shoulder straps, loops, aiguillettes, ribbons and name tallies', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Belts, Buckles & Buttons')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'BBB', N'Belts, Buckles & Buttons', N'Waist belts, embossed steel buckles and gilt buttons', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'PT & Sports Kit')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'PTS', N'PT & Sports Kit', N'PT T-shirts, shorts, socks and vests', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Life Saving & Sea Rig')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'LSR', N'Life Saving & Sea Rig', N'Life guard kit, sea rig T-shirts, shorts and body fit kits', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Protective & Rain Gear')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'PRG', N'Protective & Rain Gear', N'Rain coats, overalls, gloves and safety gear', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Categories WHERE CategoryName = N'Bags & Linen')
    INSERT INTO dbo.Kit_Categories (CategoryCode, CategoryName, Description, CreatedBy) VALUES (N'BGL', N'Bags & Linen', N'Kit bags, bath towels and mosquito nets', N'system');

-- Seed Size Groups
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Size_Groups WHERE GroupName = N'Clothing Size (XS - XXXL)')
    INSERT INTO dbo.Kit_Size_Groups (GroupName, AvailableSizes, CreatedBy) VALUES (N'Clothing Size (XS - XXXL)', N'XS, S, M, L, XL, XXL, XXXL', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Size_Groups WHERE GroupName = N'Shirt / Collar Size')
    INSERT INTO dbo.Kit_Size_Groups (GroupName, AvailableSizes, CreatedBy) VALUES (N'Shirt / Collar Size', N'14, 14.5, 15, 15.5, 16, 16.5, 17, 17.5, 18', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Size_Groups WHERE GroupName = N'Trouser / Waist Size')
    INSERT INTO dbo.Kit_Size_Groups (GroupName, AvailableSizes, CreatedBy) VALUES (N'Trouser / Waist Size', N'28, 30, 32, 34, 36, 38, 40, 42', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Size_Groups WHERE GroupName = N'Footwear Size (UK)')
    INSERT INTO dbo.Kit_Size_Groups (GroupName, AvailableSizes, CreatedBy) VALUES (N'Footwear Size (UK)', N'5, 6, 7, 8, 9, 10, 11, 12', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Size_Groups WHERE GroupName = N'Cap / Headgear Size (cm)')
    INSERT INTO dbo.Kit_Size_Groups (GroupName, AvailableSizes, CreatedBy) VALUES (N'Cap / Headgear Size (cm)', N'54, 55, 56, 57, 58, 59, 60, 61', N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Size_Groups WHERE GroupName = N'Standard / Free Size')
    INSERT INTO dbo.Kit_Size_Groups (GroupName, AvailableSizes, CreatedBy) VALUES (N'Standard / Free Size', N'Free Size', N'system');

-- Seed Representative SLCGO 202 Kit Items (Annexes K, L, M, N, P) if empty
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Items)
BEGIN
    DECLARE @CatUCB INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Uniform Clothing (Beige)');
    DECLARE @CatCMD INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Ceremonial & Mess Dress');
    DECLARE @CatFTW INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Footwear');
    DECLARE @CatHGC INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Headgear & Caps');
    DECLARE @CatBIR INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Badges, Insignia & Ribbons');
    DECLARE @CatBBB INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Belts, Buckles & Buttons');
    DECLARE @CatPTS INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'PT & Sports Kit');
    DECLARE @CatLSR INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Life Saving & Sea Rig');
    DECLARE @CatPRG INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Protective & Rain Gear');
    DECLARE @CatBGL INT = (SELECT CategoryID FROM dbo.Kit_Categories WHERE CategoryName = N'Bags & Linen');

    DECLARE @SzCloth INT = (SELECT SizeGroupID FROM dbo.Kit_Size_Groups WHERE GroupName = N'Clothing Size (XS - XXXL)');
    DECLARE @SzShirt INT = (SELECT SizeGroupID FROM dbo.Kit_Size_Groups WHERE GroupName = N'Shirt / Collar Size');
    DECLARE @SzWaist INT = (SELECT SizeGroupID FROM dbo.Kit_Size_Groups WHERE GroupName = N'Trouser / Waist Size');
    DECLARE @SzFoot  INT = (SELECT SizeGroupID FROM dbo.Kit_Size_Groups WHERE GroupName = N'Footwear Size (UK)');
    DECLARE @SzCap   INT = (SELECT SizeGroupID FROM dbo.Kit_Size_Groups WHERE GroupName = N'Cap / Headgear Size (cm)');

    INSERT INTO dbo.Kit_Items (ItemCode, ItemName, CategoryID, SourceType, UnitOfMeasure, RequiresSize, SizeGroupID, IsStitchable, AllowUsedReissue, DefaultReplacementMode, ReOrderLevel, MinimumStock, MaximumStock, Remarks, CreatedBy)
    VALUES
        (N'SLCG-001', N'SHIRT S/S BEIGE', @CatUCB, N'SLCG', N'Nos', 1, @SzShirt, 1, 1, N'Periodic', 50, 25, 400, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-002', N'TROUSER BEIGE', @CatUCB, N'SLCG', N'Nos', 1, @SzWaist, 1, 1, N'Periodic', 50, 25, 400, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-003', N'WAIST BELT BEIGE', @CatBBB, N'SLCG', N'Nos', 0, NULL, 0, 1, N'OnCondemnation', 30, 15, 250, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-004', N'BUCKLE STEEL CG CREST EMBOSSED', @CatBBB, N'SLCG', N'Nos', 0, NULL, 0, 1, N'OnCondemnation', 30, 15, 250, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-005', N'SHOES RUBBER BROWN', @CatFTW, N'SLCG', N'Pair', 1, @SzFoot, 0, 0, N'OnCondemnation', 30, 15, 250, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-006', N'SOCKS BEIGE', @CatPTS, N'SLCG', N'Pair', 0, NULL, 0, 0, N'Periodic', 60, 30, 500, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-007', N'SHOULDER STRAPS', @CatBIR, N'SLCG', N'Pair', 0, NULL, 0, 1, N'OnCondemnation', 25, 10, 200, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-008', N'SHOULDER LOOPS', @CatBIR, N'SLCG', N'Pair', 0, NULL, 0, 1, N'OnCondemnation', 25, 10, 200, N'SLCGO 202 Annex K, L', N'system'),
        (N'SLCG-009', N'T-SHIRT (PT)', @CatPTS, N'SLCG', N'Nos', 1, @SzCloth, 0, 0, N'Periodic', 40, 20, 300, N'SLCGO 202 Annex K, L, M, N', N'system'),
        (N'SLCG-010', N'SHORT (PT)', @CatPTS, N'SLCG', N'Nos', 1, @SzCloth, 0, 0, N'Periodic', 40, 20, 300, N'SLCGO 202 Annex K, L, M, N', N'system'),
        (N'SLCG-011', N'CAP PEAK CLOTH BEIGE CG CREST EMBOSSED (SLT TO LCDR)', @CatHGC, N'SLCG', N'Nos', 1, @SzCap, 0, 1, N'OnCondemnation', 15, 10, 100, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-012', N'BADGE ANODIZE CAP PEAK WHITE', @CatBIR, N'SLCG', N'Nos', 0, NULL, 0, 1, N'OnCondemnation', 30, 15, 200, N'SLCGO 202 Annex K, L, M', N'system'),
        (N'SLCG-013', N'NAME TALLY', @CatBIR, N'SLCG', N'Nos', 0, NULL, 0, 0, N'OnCondemnation', 30, 15, 250, N'SLCGO 202 Annex K, M', N'system'),
        (N'SLCG-014', N'BODY FIT KIT (TOP AND TIGHT SHORT)', @CatLSR, N'SLCG', N'Nos', 1, @SzCloth, 0, 0, N'Periodic', 20, 10, 150, N'SLCGO 202 Annex N - Life Saving', N'system'),
        (N'SLCG-015', N'LIFE GUARD T-SHIRT CREW NECK (SHORT SLEEVE)', @CatLSR, N'SLCG', N'Nos', 1, @SzCloth, 0, 0, N'Periodic', 20, 10, 150, N'SLCGO 202 Annex N - Life Saving', N'system'),
        (N'SLCG-016', N'T-SHIRT BEIGE (SEA RIG)', @CatLSR, N'SLCG', N'Nos', 1, @SzCloth, 0, 0, N'Periodic', 40, 20, 300, N'SLCGO 202 Annex N - Sea Rig', N'system'),
        (N'SLCG-017', N'SHORT BROWN (SEA RIG)', @CatLSR, N'SLCG', N'Nos', 1, @SzCloth, 0, 0, N'Periodic', 30, 15, 250, N'SLCGO 202 Annex N - Sea Rig', N'system'),
        (N'101012',   N'AIGUILLETTE FULL GOLD', @CatBIR, N'SLN', N'Nos', 0, NULL, 0, 1, N'OneTime', 5, 2, 30, N'SLCGO 202 Annex P (SLN Code 101012)', N'system'),
        (N'281200',   N'BAG KIT', @CatBGL, N'SLN', N'Nos', 0, NULL, 0, 1, N'Periodic', 25, 10, 200, N'SLCGO 202 Annex P (SLN Code 281200)', N'system'),
        (N'151010',   N'BLUE NO 1 (JACKET & TROUSER)', @CatCMD, N'SLN', N'Set', 1, @SzCloth, 1, 1, N'Periodic', 10, 5, 80, N'SLCGO 202 Annex P (SLN Code 151010)', N'system'),
        (N'1712XX',   N'CAP PEAKED WHITE CLOTH', @CatHGC, N'SLN', N'Nos', 1, @SzCap, 0, 1, N'Periodic', 20, 10, 150, N'SLCGO 202 Annex P (SLN Code 1712XX)', N'system'),
        (N'292010',   N'RAIN COAT', @CatPRG, N'SLN', N'Nos', 1, @SzCloth, 0, 1, N'Periodic', 20, 10, 150, N'SLCGO 202 Annex P (SLN Code 292010)', N'system'),
        (N'201110',   N'SHIRT WHITE SYNTHETIC', @CatCMD, N'SLN', N'Nos', 1, @SzShirt, 1, 1, N'Periodic', 40, 20, 350, N'SLCGO 202 Annex P (SLN Code 201110)', N'system'),
        (N'201111',   N'TROUSER WHITE SYNTHETIC', @CatCMD, N'SLN', N'Nos', 1, @SzWaist, 1, 1, N'Periodic', 40, 20, 350, N'SLCGO 202 Annex P (SLN Code 201111)', N'system'),
        (N'241010',   N'SOCKS BLACK', @CatPTS, N'SLN', N'Pair', 0, NULL, 0, 0, N'Periodic', 50, 25, 400, N'SLCGO 202 Annex P (SLN Code 241010)', N'system'),
        (N'271411',   N'WAIST BELT WHITE', @CatBBB, N'SLN', N'Nos', 0, NULL, 0, 1, N'Periodic', 20, 10, 150, N'SLCGO 202 Annex P (SLN Code 271411)', N'system');

    -- Seed key Entitlement Scales from SLCGO 202
    DECLARE @IdShirt INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'SLCG-001');
    DECLARE @IdTrouser INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'SLCG-002');
    DECLARE @IdBelt INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'SLCG-003');
    DECLARE @IdSocks INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'SLCG-006');
    DECLARE @IdPtShirt INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'SLCG-009');
    DECLARE @IdPtShort INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'SLCG-010');
    DECLARE @IdWhiteShirt INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'201110');
    DECLARE @IdWhiteTrouser INT = (SELECT KitItemID FROM dbo.Kit_Items WHERE ItemCode = N'201111');

    INSERT INTO dbo.Kit_Item_Entitlements (KitItemID, PersonnelCategory, RankOrNote, InitialQty, PeriodicQty, PeriodicYears, IsOnCondemnation, CreatedBy)
    VALUES
        (@IdShirt, N'Officers (Substantive)', NULL, 2, 1, 1, 0, N'system'),
        (@IdShirt, N'Senior Sailors (Substantive)', NULL, 2, 1, 1, 0, N'system'),
        (@IdShirt, N'Junior Sailors (Substantive)', NULL, 2, 1, 1, 0, N'system'),
        (@IdTrouser, N'Officers (Substantive)', NULL, 2, 1, 1, 0, N'system'),
        (@IdTrouser, N'Senior Sailors (Substantive)', NULL, 2, 1, 1, 0, N'system'),
        (@IdTrouser, N'Junior Sailors (Substantive)', NULL, 2, 1, 1, 0, N'system'),
        (@IdBelt, N'Officers (Substantive)', NULL, 1, 0, NULL, 1, N'system'),
        (@IdBelt, N'Senior Sailors (Substantive)', NULL, 1, 0, NULL, 1, N'system'),
        (@IdBelt, N'Junior Sailors (Substantive)', NULL, 1, 0, NULL, 1, N'system'),
        (@IdSocks, N'Officers (Substantive)', NULL, 2, 2, 1, 0, N'system'),
        (@IdSocks, N'Senior Sailors (Substantive)', NULL, 2, 2, 1, 0, N'system'),
        (@IdPtShirt, N'Officers (Substantive)', NULL, 1, 1, 1, 0, N'system'),
        (@IdPtShirt, N'Senior Sailors (Substantive)', NULL, 1, 1, 1, 0, N'system'),
        (@IdPtShirt, N'Junior Sailors (Substantive)', NULL, 1, 1, 1, 0, N'system'),
        (@IdPtShort, N'Officers (Substantive)', NULL, 1, 1, 1, 0, N'system'),
        (@IdPtShort, N'Senior Sailors (Substantive)', NULL, 1, 1, 1, 0, N'system'),
        (@IdPtShort, N'Junior Sailors (Substantive)', NULL, 1, 1, 1, 0, N'system'),
        (@IdWhiteShirt, N'SLN Entitlement - Officers', NULL, 3, 1, 1, 0, N'system'),
        (@IdWhiteShirt, N'SLN Entitlement - Senior Sailors', NULL, 1, 1, 1, 0, N'system'),
        (@IdWhiteShirt, N'SLN Entitlement - Junior Sailors', NULL, 4, 1, 1, 0, N'system'),
        (@IdWhiteTrouser, N'SLN Entitlement - Officers', NULL, 3, 1, 1, 0, N'system'),
        (@IdWhiteTrouser, N'SLN Entitlement - Senior Sailors', NULL, 1, 1, 1, 0, N'system'),
        (@IdWhiteTrouser, N'SLN Entitlement - Junior Sailors', NULL, 4, 1, 1, 0, N'system');
END;
GO

-- Seed Issued / Supplied By (Sources)
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Sources WHERE SourceCode = N'SLCG')
    INSERT INTO dbo.Kit_Sources (SourceCode, SourceName, SortOrder, CreatedBy) VALUES (N'SLCG', N'Coast Guard Issued Item (SLCG - Annexes K to N)', 1, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Sources WHERE SourceCode = N'SLN')
    INSERT INTO dbo.Kit_Sources (SourceCode, SourceName, SortOrder, CreatedBy) VALUES (N'SLN', N'Navy Issued Item (SLN - Annex P)', 2, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Sources WHERE SourceCode = N'Common')
    INSERT INTO dbo.Kit_Sources (SourceCode, SourceName, SortOrder, CreatedBy) VALUES (N'Common', N'Both Coast Guard & Navy (Annexes K to P)', 3, N'system');

-- Seed Counting Units
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Units WHERE UnitCode = N'Nos')
    INSERT INTO dbo.Kit_Units (UnitCode, UnitName, SortOrder, CreatedBy) VALUES (N'Nos', N'Pieces / Numbers (Nos)', 1, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Units WHERE UnitCode = N'Pair')
    INSERT INTO dbo.Kit_Units (UnitCode, UnitName, SortOrder, CreatedBy) VALUES (N'Pair', N'Pair (e.g. Shoes, Socks, Straps)', 2, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Units WHERE UnitCode = N'Set')
    INSERT INTO dbo.Kit_Units (UnitCode, UnitName, SortOrder, CreatedBy) VALUES (N'Set', N'Complete Set (e.g. Jacket & Trouser)', 3, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Units WHERE UnitCode = N'Meter')
    INSERT INTO dbo.Kit_Units (UnitCode, UnitName, SortOrder, CreatedBy) VALUES (N'Meter', N'Meters (Cloth / Material)', 4, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Units WHERE UnitCode = N'Roll')
    INSERT INTO dbo.Kit_Units (UnitCode, UnitName, SortOrder, CreatedBy) VALUES (N'Roll', N'Roll', 5, N'system');

-- Seed Replacement Rules
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Replacement_Rules WHERE RuleCode = N'Periodic')
    INSERT INTO dbo.Kit_Replacement_Rules (RuleCode, RuleName, SortOrder, CreatedBy) VALUES (N'Periodic', N'Replace Every Fixed Number of Years', 1, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Replacement_Rules WHERE RuleCode = N'OnCondemnation')
    INSERT INTO dbo.Kit_Replacement_Rules (RuleCode, RuleName, SortOrder, CreatedBy) VALUES (N'OnCondemnation', N'Replace Only When Worn Out / Damaged (On Condemnation)', 2, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Replacement_Rules WHERE RuleCode = N'OneTime')
    INSERT INTO dbo.Kit_Replacement_Rules (RuleCode, RuleName, SortOrder, CreatedBy) VALUES (N'OneTime', N'Issued Once Only (No Repeat Issue)', 3, N'system');

-- Seed Staff / Personnel Groups (SLCGO 202 Annexes K-P)
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Officers (Substantive)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Officers (Substantive)', N'Officers - Normal Issue Scale (Annex K)', 1, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Officers (On Promotion)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Officers (On Promotion)', N'Officers - On Promotion (Annex K)', 2, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Senior Sailors (Substantive)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Senior Sailors (Substantive)', N'Senior Sailors - Normal Issue Scale (Annex L)', 3, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Senior Sailors (On Advancement)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Senior Sailors (On Advancement)', N'Senior Sailors - On Advancement (Annex L)', 4, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Junior Sailors (Substantive)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Junior Sailors (Substantive)', N'Junior Sailors - Normal Issue Scale (Annex M)', 5, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Junior Sailors (On Advancement)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Junior Sailors (On Advancement)', N'Junior Sailors - On Advancement (Annex M)', 6, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Life Saving (Officers & Sailors)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Life Saving (Officers & Sailors)', N'Life Saving Duty - Officers & Sailors (Annex N)', 7, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Sea Rig (Officers & Sailors)')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Sea Rig (Officers & Sailors)', N'Sea Rig / Ship Duty - Officers & Sailors (Annex N)', 8, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'Transport Assistants & VAS Sailors')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'Transport Assistants & VAS Sailors', N'Transport Assistants & VAS Sailors (Annex N)', 9, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'SLN Entitlement - Officers')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'SLN Entitlement - Officers', N'Navy Issue Scale - Officers (Annex P)', 10, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'SLN Entitlement - Senior Sailors')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'SLN Entitlement - Senior Sailors', N'Navy Issue Scale - Senior Sailors (Annex P)', 11, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Personnel_Groups WHERE GroupKey = N'SLN Entitlement - Junior Sailors')
    INSERT INTO dbo.Kit_Personnel_Groups (GroupKey, GroupName, SortOrder, CreatedBy) VALUES (N'SLN Entitlement - Junior Sailors', N'Navy Issue Scale - Junior Sailors (Annex P)', 12, N'system');

-- Seed Rank / Notes (SLCGO 202)
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'SLT to LCDR')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'SLT to LCDR', N'Officers from Sub-Lieutenant to Lieutenant Commander (Annex K)', 1, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'CAPT / CDR')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'CAPT / CDR', N'Captain and Commander ranks (Annex K)', 2, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'RADM / CMDE')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'RADM / CMDE', N'Rear Admiral and Commodore ranks (Annex K)', 3, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'On Promotion to CDR')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'On Promotion to CDR', N'Additional issue on promotion to Commander (Annex K)', 4, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'On Promotion to CMDE')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'On Promotion to CMDE', N'Additional issue on promotion to Commodore (Annex K)', 5, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'Only OD to L/Rate')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'Only OD to L/Rate', N'Ordinary Seaman to Leading Rate only (Annex M)', 6, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'LSEA to PO')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'LSEA to PO', N'On advancement from Leading Seaman to Petty Officer (Annex M)', 7, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'With Straps (Officers & Senior Sailors)')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'With Straps (Officers & Senior Sailors)', N'Sea Rig item with shoulder straps (Annex N)', 8, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'Without Straps (Junior Sailors)')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'Without Straps (Junior Sailors)', N'Sea Rig item without shoulder straps (Annex N)', 9, N'system');
IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Rank_Notes WHERE NoteText = N'Provost Branch Sailors')
    INSERT INTO dbo.Kit_Rank_Notes (NoteText, Description, SortOrder, CreatedBy) VALUES (N'Provost Branch Sailors', N'Eligible for Kit Voucher stitching (Para 18b)', 10, N'system');

-- Audit Triggers (SQL Server 2012+ compatible)
DECLARE @KitTable SYSNAME, @KitAuditSql NVARCHAR(MAX);
DECLARE KitAuditTables CURSOR LOCAL FAST_FORWARD FOR
    SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN
    ('Kit_Categories','Kit_Size_Groups','Kit_Sources','Kit_Units','Kit_Replacement_Rules','Kit_Personnel_Groups','Kit_Rank_Notes','Kit_Items','Kit_Item_Entitlements','Kit_Stock_Balances','Kit_Oncharge_Headers','Kit_Oncharge_Items');
OPEN KitAuditTables;
FETCH NEXT FROM KitAuditTables INTO @KitTable;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @KitAuditSql = CASE WHEN OBJECT_ID(N'dbo.TR_Audit_' + @KitTable, N'TR') IS NULL THEN N'CREATE' ELSE N'ALTER' END +
    N' TRIGGER dbo.' + QUOTENAME(N'TR_Audit_' + @KitTable) + N' ON dbo.' + QUOTENAME(@KitTable) + N'
    AFTER INSERT, UPDATE, DELETE AS
    BEGIN
        SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted) RETURN;
        INSERT dbo.Kit_Audit_Log(TableName, Operation, Actor, SqlPrincipal, BeforeData, AfterData)
        SELECT N''' + @KitTable + N''',
            CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N''Update''
                 WHEN EXISTS(SELECT 1 FROM inserted) THEN N''Insert'' ELSE N''Delete'' END,
            NULLIF(CONVERT(NVARCHAR(64), CONTEXT_INFO()), N''''), ORIGINAL_LOGIN(),
            (SELECT * FROM deleted FOR XML PATH(''row''), ROOT(''rows''), TYPE),
            (SELECT * FROM inserted FOR XML PATH(''row''), ROOT(''rows''), TYPE);
    END;';
    EXEC sys.sp_executesql @KitAuditSql;
    FETCH NEXT FROM KitAuditTables INTO @KitTable;
END;
CLOSE KitAuditTables;
DEALLOCATE KitAuditTables;
GO
