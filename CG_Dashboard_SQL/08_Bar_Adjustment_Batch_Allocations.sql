-- Run once in EACH bar database. Preserves existing ledger and batch history.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.Bar_Stock_Adjustment_Batch_Allocations','U') IS NULL
BEGIN
    CREATE TABLE dbo.Bar_Stock_Adjustment_Batch_Allocations (
        AdjustmentAllocationID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LedgerID BIGINT NOT NULL REFERENCES dbo.Bar_Stock_Ledger(LedgerID),
        BatchID BIGINT NOT NULL REFERENCES dbo.Bar_Stock_Batches(BatchID),
        Quantity DECIMAL(18,2) NOT NULL CHECK (Quantity>0),
        CONSTRAINT UX_Bar_Stock_Adjustment_Batch UNIQUE(LedgerID,BatchID)
    );
    CREATE INDEX IX_Bar_Stock_Adjustment_Batch_Batch
        ON dbo.Bar_Stock_Adjustment_Batch_Allocations(BatchID);
END;
COMMIT TRANSACTION;
