-- ==============================================================================
-- SRI LANKA COAST GUARD - WARDROOM BAR MANAGEMENT SYSTEM
-- SCRIPT 01: Database Creation and Master Schema for OfficersBarDB & SeniorSailorsBarDB
-- Compatible with SQL Server 2012+ / 2019 / 2022
-- ==============================================================================

USE master;
GO

-- 1. CREATE OfficersBarDB IF NOT EXISTS
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'OfficersBarDB')
BEGIN
    CREATE DATABASE [OfficersBarDB];
    PRINT 'Database [OfficersBarDB] created successfully.';
END
ELSE
BEGIN
    PRINT 'Database [OfficersBarDB] already exists.';
END
GO

-- 2. CREATE SeniorSailorsBarDB IF NOT EXISTS
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'SeniorSailorsBarDB')
BEGIN
    CREATE DATABASE [SeniorSailorsBarDB];
    PRINT 'Database [SeniorSailorsBarDB] created successfully.';
END
ELSE
BEGIN
    PRINT 'Database [SeniorSailorsBarDB] already exists.';
END
GO

-- ==============================================================================
-- PROCEDURE TO CREATE SCHEMA IN A TARGET DATABASE
-- ==============================================================================
DECLARE @DbName NVARCHAR(100);

-- Loop through both databases: 'OfficersBarDB' and 'SeniorSailorsBarDB'
DECLARE db_cursor CURSOR FOR 
SELECT 'OfficersBarDB' UNION ALL SELECT 'SeniorSailorsBarDB';

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @DbName;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @SQL NVARCHAR(MAX);
    PRINT '------------------------------------------------------------';
    PRINT 'Applying Schema to Database: [' + @DbName + ']';
    PRINT '------------------------------------------------------------';

    SET @SQL = N'
    USE [' + @DbName + '];

    -- 1. Table: Bar_Locations
    IF OBJECT_ID(''dbo.Bar_Locations'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Locations (
            LocationID INT IDENTITY(1,1) PRIMARY KEY,
            StationName NVARCHAR(100) NOT NULL UNIQUE,
            BaseName NVARCHAR(100) NOT NULL,
            PrinterName NVARCHAR(150) NULL,
            PrinterType VARCHAR(10) NOT NULL DEFAULT ''58mm'', -- 58mm or 80mm
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Locations_Station ON dbo.Bar_Locations(StationName);
        PRINT ''Created table: Bar_Locations'';
    END;

    -- 2. Table: Bar_Item_Categories
    IF OBJECT_ID(''dbo.Bar_Item_Categories'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Item_Categories (
            CategoryID INT IDENTITY(1,1) PRIMARY KEY,
            CategoryName NVARCHAR(100) NOT NULL UNIQUE,
            CategoryType VARCHAR(30) NOT NULL DEFAULT ''Spirits'', -- Spirits, Beer, Wine, SoftDrink, Tobacco, Snack
            DisplayOrder INT NOT NULL DEFAULT 0,
            IsActive BIT NOT NULL DEFAULT 1
        );
        PRINT ''Created table: Bar_Item_Categories'';
    END;

    -- 3. Table: Bar_Items
    IF OBJECT_ID(''dbo.Bar_Items'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Items (
            ItemID INT IDENTITY(1,1) PRIMARY KEY,
            ItemCode VARCHAR(30) NOT NULL UNIQUE,
            ItemName NVARCHAR(150) NOT NULL,
            CategoryID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Item_Categories(CategoryID),
            BottleVolumeML DECIMAL(10,2) NOT NULL DEFAULT 750.00,
            TotVolumeML DECIMAL(10,2) NOT NULL DEFAULT 30.00,
            PurchaseUnit VARCHAR(20) NOT NULL DEFAULT ''Bottle'', -- Bottle, Can, Packet
            SalesUnit VARCHAR(20) NOT NULL DEFAULT ''Tot'',       -- Tot, Bottle, Can, Packet
            CurrentPurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            CurrentSalesPrice DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            MinStockAlert INT NOT NULL DEFAULT 5,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Items_Category ON dbo.Bar_Items(CategoryID);
        PRINT ''Created table: Bar_Items'';
    END;

    -- 4. Table: Bar_Item_Prices (Historical audit of pricing)
    IF OBJECT_ID(''dbo.Bar_Item_Prices'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Item_Prices (
            PriceID INT IDENTITY(1,1) PRIMARY KEY,
            ItemID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Items(ItemID),
            PurchasePrice DECIMAL(18,2) NOT NULL,
            SalesPrice DECIMAL(18,2) NOT NULL,
            EffectiveFrom DATETIME NOT NULL DEFAULT GETDATE(),
            EffectiveTo DATETIME NULL,
            CreatedBy VARCHAR(50) NOT NULL
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Item_Prices_Item ON dbo.Bar_Item_Prices(ItemID, EffectiveFrom);
        PRINT ''Created table: Bar_Item_Prices'';
    END;

    -- 5. Table: Bar_Suppliers
    IF OBJECT_ID(''dbo.Bar_Suppliers'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Suppliers (
            SupplierID INT IDENTITY(1,1) PRIMARY KEY,
            SupplierName NVARCHAR(200) NOT NULL UNIQUE,
            ContactPerson NVARCHAR(100) NULL,
            ContactNo VARCHAR(50) NULL,
            Address NVARCHAR(300) NULL,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        PRINT ''Created table: Bar_Suppliers'';
    END;

    -- 6. Table: Bar_Purchases
    IF OBJECT_ID(''dbo.Bar_Purchases'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Purchases (
            PurchaseID INT IDENTITY(1,1) PRIMARY KEY,
            InvoiceNumber VARCHAR(50) NOT NULL,
            SupplierID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Suppliers(SupplierID),
            LocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            PurchaseDate DATE NOT NULL,
            TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            PaymentMethod VARCHAR(100) NOT NULL DEFAULT ''Cash'', -- Cash, Credit, Cheque, or combination
            InvoiceAttachmentPath NVARCHAR(300) NULL,
            ReceivedByNIC VARCHAR(50) NULL,
            OperatorLoginID VARCHAR(50) NOT NULL,
            Remarks NVARCHAR(500) NULL,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Purchases_Date ON dbo.Bar_Purchases(PurchaseDate, LocationID);
        PRINT ''Created table: Bar_Purchases'';
    END;

    -- 7. Table: Bar_Purchase_Items
    IF OBJECT_ID(''dbo.Bar_Purchase_Items'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Purchase_Items (
            PurchaseItemID INT IDENTITY(1,1) PRIMARY KEY,
            PurchaseID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Purchases(PurchaseID) ON DELETE CASCADE,
            ItemID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Items(ItemID),
            ReceivedQuantity DECIMAL(18,2) NOT NULL,
            UnitCostPrice DECIMAL(18,2) NOT NULL,
            SubTotal DECIMAL(18,2) NOT NULL
        );
        PRINT ''Created table: Bar_Purchase_Items'';
    END;

    -- 7b. Table: Bar_Purchase_Payments (Single, split Cash/Credit/Cheque & multi-cheque breakdown)
    IF OBJECT_ID(''dbo.Bar_Purchase_Payments'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Purchase_Payments (
            PurchasePaymentID INT IDENTITY(1,1) PRIMARY KEY,
            PurchaseID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Purchases(PurchaseID) ON DELETE CASCADE,
            PaymentType VARCHAR(20) NOT NULL, -- Cash, Credit, Cheque
            Amount DECIMAL(18,2) NOT NULL,
            ChequeNo VARCHAR(100) NULL,
            BankName NVARCHAR(150) NULL,
            ChequeDate DATE NULL,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Purchase_Payments_Purchase ON dbo.Bar_Purchase_Payments(PurchaseID);
        PRINT ''Created table: Bar_Purchase_Payments'';
    END;

    -- 8. Table: Bar_Stock_Ledger (Complete movement audit)
    IF OBJECT_ID(''dbo.Bar_Stock_Ledger'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Stock_Ledger (
            LedgerID BIGINT IDENTITY(1,1) PRIMARY KEY,
            LocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            ItemID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Items(ItemID),
            TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
            MovementType VARCHAR(30) NOT NULL, -- PURCHASE_RECEIPT, POS_SALE, DAMAGE_EXPIRED, STOCK_ADJUSTMENT, TRANSFER_IN, TRANSFER_OUT
            QtyTotsOrUnits DECIMAL(18,2) NOT NULL, -- Positive for stock increase, Negative for stock deduction
            BalanceStockTotsOrUnits DECIMAL(18,2) NOT NULL,
            ReferenceNo VARCHAR(50) NULL,
            Remarks NVARCHAR(500) NULL,
            OperatorLoginID VARCHAR(50) NOT NULL
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Stock_Ledger_Lookup ON dbo.Bar_Stock_Ledger(LocationID, ItemID, TransactionDate);
        PRINT ''Created table: Bar_Stock_Ledger'';
    END;

    -- 9. Table: Bar_Sales_Headers
    IF OBJECT_ID(''dbo.Bar_Sales_Headers'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Sales_Headers (
            SaleID BIGINT IDENTITY(1,1) PRIMARY KEY,
            ReceiptNo VARCHAR(50) NOT NULL UNIQUE,
            SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
            LocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            CustomerType VARCHAR(20) NOT NULL DEFAULT ''MonthlyAccount'', -- MonthlyAccount, DirectCash
            CustomerNIC VARCHAR(50) NULL,
            CustomerOfficialNo VARCHAR(30) NULL,
            CustomerName NVARCHAR(150) NOT NULL,
            TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            CashReceived DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            BalanceReturned DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            OperatorLoginID VARCHAR(50) NOT NULL,
            IsReprinted BIT NOT NULL DEFAULT 0,
            ReprintCount INT NOT NULL DEFAULT 0,
            IsCancelled BIT NOT NULL DEFAULT 0,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Sales_Headers_Filter ON dbo.Bar_Sales_Headers(SaleDate, LocationID, CustomerNIC);
        PRINT ''Created table: Bar_Sales_Headers'';
    END;

    -- 10. Table: Bar_Sale_Details
    IF OBJECT_ID(''dbo.Bar_Sale_Details'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Sale_Details (
            SaleDetailID BIGINT IDENTITY(1,1) PRIMARY KEY,
            SaleID BIGINT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Sales_Headers(SaleID) ON DELETE CASCADE,
            ItemID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Items(ItemID),
            ServingUnit VARCHAR(20) NOT NULL,
            Quantity DECIMAL(10,2) NOT NULL,
            UnitPrice DECIMAL(18,2) NOT NULL,
            SubTotal DECIMAL(18,2) NOT NULL
        );
        PRINT ''Created table: Bar_Sale_Details'';
    END;

    -- 11. Table: Bar_Monthly_Bills
    IF OBJECT_ID(''dbo.Bar_Monthly_Bills'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Monthly_Bills (
            BillID BIGINT IDENTITY(1,1) PRIMARY KEY,
            BillingMonthYear VARCHAR(7) NOT NULL, -- Format: YYYY-MM
            CustomerNIC VARCHAR(50) NOT NULL,
            CustomerOfficialNo VARCHAR(30) NOT NULL,
            CustomerName NVARCHAR(150) NOT NULL,
            PreviousOutstanding DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            CurrentConsumption DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            MessSubAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ConsolidatedTotal DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            DirectPaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ConfirmedSalaryDeduction DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            PendingRecoveryBalance DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            BillStatus VARCHAR(30) NOT NULL DEFAULT ''Unsettled'', -- Unsettled, PartiallySettled, RecoveryRequested, FullySettled
            GeneratedDate DATETIME NOT NULL DEFAULT GETDATE(),
            GeneratedBy VARCHAR(50) NOT NULL,
            CONSTRAINT UQ_MonthlyBill UNIQUE(BillingMonthYear, CustomerNIC)
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Monthly_Bills_Cust ON dbo.Bar_Monthly_Bills(CustomerNIC, BillingMonthYear);
        PRINT ''Created table: Bar_Monthly_Bills'';
    END;

    -- 11b. Table: Bar_Monthly_Mess_Subscriptions
    IF OBJECT_ID(''dbo.Bar_Monthly_Mess_Subscriptions'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Monthly_Mess_Subscriptions (
            MessSubID BIGINT IDENTITY(1,1) PRIMARY KEY,
            BillingMonthYear VARCHAR(7) NOT NULL,
            CustomerNIC VARCHAR(50) NOT NULL,
            CustomerOfficialNo VARCHAR(50) NOT NULL,
            CustomerName NVARCHAR(150) NOT NULL,
            RankRate NVARCHAR(50) NULL,
            Station NVARCHAR(100) NULL,
            MessSubAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            SubStatus VARCHAR(20) NOT NULL DEFAULT ''Active'',
            Remarks NVARCHAR(250) NULL,
            AppliedByNIC VARCHAR(50) NOT NULL,
            AppliedDate DATETIME NOT NULL DEFAULT GETDATE(),
            CONSTRAINT UQ_Bar_Monthly_Mess_Sub UNIQUE(BillingMonthYear, CustomerNIC)
        );
        PRINT ''Created table: Bar_Monthly_Mess_Subscriptions'';
    END;

    -- 12. Table: Bar_Monthly_Bill_Breakdown (Preserving original location breakdown)
    IF OBJECT_ID(''dbo.Bar_Monthly_Bill_Breakdown'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Monthly_Bill_Breakdown (
            BreakdownID BIGINT IDENTITY(1,1) PRIMARY KEY,
            BillID BIGINT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Monthly_Bills(BillID) ON DELETE CASCADE,
            ConsumptionLocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            LocationSubTotal DECIMAL(18,2) NOT NULL DEFAULT 0.00
        );
        PRINT ''Created table: Bar_Monthly_Bill_Breakdown'';
    END;

    -- 13. Table: Bar_Recoveries (Settlements and payments)
    IF OBJECT_ID(''dbo.Bar_Recoveries'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Recoveries (
            RecoveryID BIGINT IDENTITY(1,1) PRIMARY KEY,
            RecoveryReceiptNo VARCHAR(50) NOT NULL UNIQUE,
            CustomerNIC VARCHAR(50) NOT NULL,
            CustomerOfficialNo VARCHAR(30) NULL,
            ProcessingLocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            PaymentType VARCHAR(30) NOT NULL, -- Cash, SalaryDeduction, BankTransfer
            AmountReceived DECIMAL(18,2) NOT NULL,
            SalaryDeductionRef VARCHAR(100) NULL,
            ConfirmationDate DATE NULL,
            RecoveryStatus VARCHAR(30) NOT NULL DEFAULT ''Requested'', -- Requested, Confirmed, Reversed
            OperatorLoginID VARCHAR(50) NOT NULL,
            Remarks NVARCHAR(500) NULL,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Recoveries_NIC ON dbo.Bar_Recoveries(CustomerNIC, RecoveryStatus);
        PRINT ''Created table: Bar_Recoveries'';
    END;

    -- 14. Table: Bar_Recovery_Allocations (Allocating recovery to monthly bills)
    IF OBJECT_ID(''dbo.Bar_Recovery_Allocations'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Recovery_Allocations (
            AllocationID BIGINT IDENTITY(1,1) PRIMARY KEY,
            RecoveryID BIGINT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Recoveries(RecoveryID) ON DELETE CASCADE,
            BillID BIGINT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Monthly_Bills(BillID),
            AllocatedAmount DECIMAL(18,2) NOT NULL
        );
        PRINT ''Created table: Bar_Recovery_Allocations'';
    END;

    -- 15. Table: Bar_Cash_Transactions (Cashbook Ledger)
    IF OBJECT_ID(''dbo.Bar_Cash_Transactions'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Cash_Transactions (
            CashTransID BIGINT IDENTITY(1,1) PRIMARY KEY,
            LocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
            TransType VARCHAR(30) NOT NULL, -- OPENING_BAL, CASH_SALE, DIRECT_BILL_PAYMENT, CASH_PURCHASE, EXPENSE, TREASURER_TRANSFER
            CashIn DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            CashOut DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            Balance DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ReferenceNo VARCHAR(50) NULL,
            Description NVARCHAR(300) NULL,
            OperatorLoginID VARCHAR(50) NOT NULL
        );
        CREATE NONCLUSTERED INDEX IX_Bar_Cash_Transactions ON dbo.Bar_Cash_Transactions(LocationID, TransactionDate);
        PRINT ''Created table: Bar_Cash_Transactions'';
    END;

    -- 16. Table: Bar_Daily_Closing
    IF OBJECT_ID(''dbo.Bar_Daily_Closing'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Daily_Closing (
            DailyClosingID INT IDENTITY(1,1) PRIMARY KEY,
            LocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            ClosingDate DATE NOT NULL,
            OpeningCashBalance DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            TotalSales DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            CashSales DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            AccountSales DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            CashPurchases DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            Expenses DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ExpectedCashBalance DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            PhysicalCashBalance DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ShortageExcess DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ClosingNotes NVARCHAR(500) NULL,
            ClosedBy VARCHAR(50) NOT NULL,
            IsApproved BIT NOT NULL DEFAULT 0,
            ApprovedBy VARCHAR(50) NULL,
            CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
            CONSTRAINT UQ_DailyClosing UNIQUE(LocationID, ClosingDate)
        );
        PRINT ''Created table: Bar_Daily_Closing'';
    END;

    -- 17. Table: Bar_Monthly_Stock_Summary (Cross Account & Stock Balances)
    IF OBJECT_ID(''dbo.Bar_Monthly_Stock_Summary'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Monthly_Stock_Summary (
            StockSummaryID INT IDENTITY(1,1) PRIMARY KEY,
            LocationID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Locations(LocationID),
            MonthYear VARCHAR(7) NOT NULL, -- YYYY-MM
            ItemID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Items(ItemID),
            OpeningStockQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            OpeningStockValue DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            PurchasedQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            PurchasedValue DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            SoldQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            SoldValue DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            DamagedQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ClosingStockQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            ClosingStockValue DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            PhysicalStockQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            DifferenceQty DECIMAL(18,2) NOT NULL DEFAULT 0.00,
            IsLocked BIT NOT NULL DEFAULT 0,
            ApprovedBy VARCHAR(50) NULL,
            CONSTRAINT UQ_MonthlyStockSummary UNIQUE(LocationID, MonthYear, ItemID)
        );
        PRINT ''Created table: Bar_Monthly_Stock_Summary'';
    END;

    -- 18. Table: Bar_Audit_Log
    IF OBJECT_ID(''dbo.Bar_Audit_Log'', ''U'') IS NULL
    BEGIN
        CREATE TABLE dbo.Bar_Audit_Log (
            AuditID BIGINT IDENTITY(1,1) PRIMARY KEY,
            EventTime DATETIME NOT NULL DEFAULT GETDATE(),
            OperatorLoginID VARCHAR(50) NOT NULL,
            LocationID INT NULL,
            ActionType VARCHAR(50) NOT NULL,
            Details NVARCHAR(MAX) NOT NULL,
            IPAddress VARCHAR(50) NULL
        );
        PRINT ''Created table: Bar_Audit_Log'';
    END;
    ';

    EXEC sp_executesql @SQL;

    FETCH NEXT FROM db_cursor INTO @DbName;
END;

CLOSE db_cursor;
DEALLOCATE db_cursor;
GO

PRINT '==============================================================================';
PRINT 'Completed Database and Schema deployment for OfficersBarDB & SeniorSailorsBarDB';
PRINT '==============================================================================';

