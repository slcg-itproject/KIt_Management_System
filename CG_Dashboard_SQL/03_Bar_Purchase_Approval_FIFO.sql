-- Run once in EACH bar database (OfficersBarDB and SeniorSailorsBarDB),
-- after backing up the database. No historical purchase, sale, or ledger row is changed.
-- Stop and reconcile negative legacy balances before enabling FIFO sales.
SET XACT_ABORT ON;
-- For each positive legacy balance, enter its reviewed historical unit prices
-- here before running. An empty list is valid only when no positive balance exists.
DECLARE @OpeningReview TABLE (
    LocationID INT NOT NULL, ItemID INT NOT NULL, ReviewedQuantity DECIMAL(18,2) NOT NULL,
    CostPerPurchaseUnit DECIMAL(18,2) NOT NULL,
    SellingPricePerSalesUnit DECIMAL(18,2) NOT NULL,
    ReviewerNIC VARCHAR(50) NOT NULL,
    PRIMARY KEY (LocationID, ItemID)
);
-- Example: INSERT @OpeningReview VALUES (5, 6, 50, 400, 500, 'ACTIVE-REVIEWER-NIC');
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.Bar_Stock_Batches', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bar_Stock_Batches (
        BatchID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LocationID INT NOT NULL REFERENCES dbo.Bar_Locations(LocationID),
        ItemID INT NOT NULL REFERENCES dbo.Bar_Items(ItemID),
        PurchaseItemID INT NULL REFERENCES dbo.Bar_Purchase_Items(PurchaseItemID),
        ReceivedDate DATETIME2(0) NOT NULL,
        ReceivedQuantity DECIMAL(18,2) NOT NULL,
        RemainingQuantity DECIMAL(18,2) NOT NULL,
        CostPerPurchaseUnit DECIMAL(18,2) NOT NULL,
        SellingPricePerSalesUnit DECIMAL(18,2) NOT NULL,
        IsOpeningStock BIT NOT NULL DEFAULT 0,
        CreatedDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT CK_Bar_Stock_Batches_Qty CHECK (ReceivedQuantity > 0 AND RemainingQuantity >= 0 AND RemainingQuantity <= ReceivedQuantity),
        CONSTRAINT CK_Bar_Stock_Batches_Price CHECK (SellingPricePerSalesUnit > 0)
    );
    CREATE INDEX IX_Bar_Stock_Batches_FIFO ON dbo.Bar_Stock_Batches(LocationID, ItemID, ReceivedDate, BatchID) INCLUDE (RemainingQuantity, SellingPricePerSalesUnit);
    CREATE UNIQUE INDEX UX_Bar_Stock_Batches_PurchaseItem ON dbo.Bar_Stock_Batches(PurchaseItemID) WHERE PurchaseItemID IS NOT NULL;
END;

IF OBJECT_ID('dbo.Bar_Sale_Batch_Allocations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bar_Sale_Batch_Allocations (
        AllocationID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SaleDetailID BIGINT NOT NULL REFERENCES dbo.Bar_Sale_Details(SaleDetailID),
        BatchID BIGINT NOT NULL REFERENCES dbo.Bar_Stock_Batches(BatchID),
        Quantity DECIMAL(18,2) NOT NULL CHECK (Quantity > 0),
        UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice > 0),
        CreatedDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UX_Bar_Sale_Batch_Allocation UNIQUE(SaleDetailID, BatchID)
    );
    CREATE INDEX IX_Bar_Sale_Batch_Allocations_Batch ON dbo.Bar_Sale_Batch_Allocations(BatchID);
END;

IF OBJECT_ID('dbo.Bar_Purchase_Approval_Audit', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bar_Purchase_Approval_Audit (
        AuditID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PurchaseID INT NOT NULL REFERENCES dbo.Bar_Purchases(PurchaseID),
        EventType VARCHAR(30) NOT NULL,
        ActorNIC VARCHAR(50) NOT NULL,
        EventDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        Reason NVARCHAR(500) NULL,
        RevisionNumber INT NOT NULL,
        Details NVARCHAR(1000) NULL
    );
END;

IF OBJECT_ID('dbo.Bar_Stock_Approval_Audit', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bar_Stock_Approval_Audit (
        StockAuditID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PurchaseReference VARCHAR(50) NOT NULL,
        PurchaseID INT NOT NULL REFERENCES dbo.Bar_Purchases(PurchaseID),
        PurchaseItemID INT NOT NULL REFERENCES dbo.Bar_Purchase_Items(PurchaseItemID),
        ItemID INT NOT NULL REFERENCES dbo.Bar_Items(ItemID),
        LocationID INT NOT NULL REFERENCES dbo.Bar_Locations(LocationID),
        ReceivedQuantity DECIMAL(18,2) NOT NULL,
        StockUnitsReceived DECIMAL(18,2) NOT NULL,
        CostPerPurchaseUnit DECIMAL(18,2) NOT NULL,
        SellingPricePerSalesUnit DECIMAL(18,2) NOT NULL,
        SubmittedByNIC VARCHAR(50) NOT NULL,
        SubmittedDate DATETIME2(0) NOT NULL,
        ApprovedByNIC VARCHAR(50) NOT NULL,
        ApprovedDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        PreviousStockQuantity DECIMAL(18,2) NOT NULL,
        UpdatedStockQuantity DECIMAL(18,2) NOT NULL,
        BatchID BIGINT NOT NULL REFERENCES dbo.Bar_Stock_Batches(BatchID),
        InvoiceNumber VARCHAR(50) NOT NULL,
        CONSTRAINT UX_Bar_Stock_Approval_Audit_Line UNIQUE(PurchaseItemID)
    );
END;

IF COL_LENGTH('dbo.Bar_Purchases', 'ApprovalStatus') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD ApprovalStatus VARCHAR(20) NOT NULL CONSTRAINT DF_Bar_Purchases_ApprovalStatus DEFAULT 'Approved';
IF COL_LENGTH('dbo.Bar_Purchases', 'PurchaseReference') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD PurchaseReference VARCHAR(50) NULL;
IF COL_LENGTH('dbo.Bar_Purchases', 'ApproverNIC') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD ApproverNIC VARCHAR(50) NULL;
IF COL_LENGTH('dbo.Bar_Purchases', 'SubmittedDate') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD SubmittedDate DATETIME2(0) NULL;
IF COL_LENGTH('dbo.Bar_Purchases', 'DecisionDate') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD DecisionDate DATETIME2(0) NULL;
IF COL_LENGTH('dbo.Bar_Purchases', 'DecisionReason') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD DecisionReason NVARCHAR(500) NULL;
IF COL_LENGTH('dbo.Bar_Purchases', 'RevisionNumber') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD RevisionNumber INT NOT NULL CONSTRAINT DF_Bar_Purchases_Revision DEFAULT 1;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Bar_Purchases') AND name = 'UX_Bar_Purchases_Reference')
    EXEC('CREATE UNIQUE INDEX UX_Bar_Purchases_Reference ON dbo.Bar_Purchases(PurchaseReference) WHERE PurchaseReference IS NOT NULL');

IF COL_LENGTH('dbo.Bar_Purchase_Items', 'SellingPricePerSalesUnit') IS NULL
    ALTER TABLE dbo.Bar_Purchase_Items ADD SellingPricePerSalesUnit DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.Bar_Purchase_Items', 'StockUnitsReceived') IS NULL
    ALTER TABLE dbo.Bar_Purchase_Items ADD StockUnitsReceived DECIMAL(18,2) NULL;

IF OBJECT_ID('dbo.Bar_Opening_Stock_Review', 'U') IS NULL
    CREATE TABLE dbo.Bar_Opening_Stock_Review (
        LocationID INT NOT NULL REFERENCES dbo.Bar_Locations(LocationID),
        ItemID INT NOT NULL REFERENCES dbo.Bar_Items(ItemID),
        ReviewedQuantity DECIMAL(18,2) NOT NULL,
        CostPerPurchaseUnit DECIMAL(18,2) NOT NULL,
        SellingPricePerSalesUnit DECIMAL(18,2) NOT NULL,
        ReviewerNIC VARCHAR(50) NOT NULL,
        ReviewedDate DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_Bar_Opening_Stock_Review PRIMARY KEY (LocationID,ItemID)
    );

-- The current product master price is not evidence of the price of older stock.
-- Stop the migration if any positive legacy balance lacks an exact reviewed price.
IF EXISTS (
    SELECT 1 FROM dbo.Bar_Stock_Ledger l
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Bar_Stock_Batches b
                      WHERE b.LocationID=l.LocationID AND b.ItemID=l.ItemID)
    GROUP BY l.LocationID,l.ItemID
    HAVING SUM(l.QtyTotsOrUnits)>0
       AND NOT EXISTS (SELECT 1 FROM @OpeningReview r
                       WHERE r.LocationID=l.LocationID AND r.ItemID=l.ItemID
                         AND r.ReviewedQuantity=SUM(l.QtyTotsOrUnits)
                         AND r.CostPerPurchaseUnit>=0 AND r.SellingPricePerSalesUnit>0
                         AND EXISTS (SELECT 1 FROM [CG_Dashboard].dbo.Member_Sign_Up u
                                     WHERE u.NIC_Number=r.ReviewerNIC AND u.U_Status='Active'))
)
    THROW 50013, 'Positive opening stock requires reviewed quantity, historical cost and selling price', 1;

INSERT dbo.Bar_Opening_Stock_Review
    (LocationID,ItemID,ReviewedQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit,ReviewerNIC)
SELECT r.LocationID,r.ItemID,r.ReviewedQuantity,r.CostPerPurchaseUnit,
       r.SellingPricePerSalesUnit,r.ReviewerNIC
FROM @OpeningReview r
WHERE NOT EXISTS (SELECT 1 FROM dbo.Bar_Opening_Stock_Review x
                  WHERE x.LocationID=r.LocationID AND x.ItemID=r.ItemID);

-- Zero and negative balances produce no sellable opening stock.
INSERT dbo.Bar_Stock_Batches
    (LocationID, ItemID, PurchaseItemID, ReceivedDate, ReceivedQuantity,
     RemainingQuantity, CostPerPurchaseUnit, SellingPricePerSalesUnit, IsOpeningStock)
SELECT l.LocationID, l.ItemID, NULL, MIN(l.TransactionDate), SUM(l.QtyTotsOrUnits),
       SUM(l.QtyTotsOrUnits), r.CostPerPurchaseUnit, r.SellingPricePerSalesUnit, 1
FROM dbo.Bar_Stock_Ledger l
JOIN dbo.Bar_Opening_Stock_Review r ON r.LocationID=l.LocationID AND r.ItemID=l.ItemID
WHERE NOT EXISTS (SELECT 1 FROM dbo.Bar_Stock_Batches b
                  WHERE b.LocationID = l.LocationID AND b.ItemID = l.ItemID)
GROUP BY l.LocationID, l.ItemID, r.CostPerPurchaseUnit, r.SellingPricePerSalesUnit
HAVING SUM(l.QtyTotsOrUnits) > 0;

COMMIT TRANSACTION;

SELECT l.LocationID, l.ItemID, SUM(l.QtyTotsOrUnits) AS LegacyBalance
FROM dbo.Bar_Stock_Ledger l
GROUP BY l.LocationID, l.ItemID
HAVING SUM(l.QtyTotsOrUnits) < 0;
