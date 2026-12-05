SET NOCOUNT ON;

-- =====================================================================
-- 01. CLEAR TODAY'S TEST SALES FROM OFFICERS' BAR DATABASE
-- =====================================================================
USE [OfficersBarDB];
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- Capture today's sales into a temporary table
    DECLARE @TodayOfficersReceipts TABLE (SaleID BIGINT, ReceiptNo VARCHAR(50));

    INSERT INTO @TodayOfficersReceipts (SaleID, ReceiptNo)
    SELECT SaleID, ReceiptNo
    FROM dbo.Bar_Sales_Headers
    WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE);

    -- 1. Delete item detail rows
    DELETE FROM dbo.Bar_Sale_Details
    WHERE SaleID IN (SELECT SaleID FROM @TodayOfficersReceipts);

    -- 2. Delete stock ledger deductions (restoring stock)
    DELETE FROM dbo.Bar_Stock_Ledger
    WHERE ReferenceNo IN (SELECT ReceiptNo FROM @TodayOfficersReceipts)
       OR (MovementType = 'POS_SALE' AND CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE));

    -- 3. Delete cash transaction entries (if any cash sales were made)
    DELETE FROM dbo.Bar_Cash_Transactions
    WHERE ReferenceNo IN (SELECT ReceiptNo FROM @TodayOfficersReceipts)
       OR (TransType = 'CASH_SALE' AND CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE));

    -- 4. Delete sales header rows
    DELETE FROM dbo.Bar_Sales_Headers
    WHERE SaleID IN (SELECT SaleID FROM @TodayOfficersReceipts);

    -- 5. Optional: Delete test visitor customer records registered today (uncomment if needed)
    -- DELETE FROM dbo.Bar_Visitor_Customers WHERE CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE);

    COMMIT TRANSACTION;
    PRINT 'OfficersBarDB: Today''s test sales data cleared successfully.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'OfficersBarDB Error: ' + ERROR_MESSAGE();
END CATCH;
GO


-- =====================================================================
-- 02. CLEAR TODAY'S TEST SALES FROM SENIOR SAILORS' BAR DATABASE
-- =====================================================================
USE [SeniorSailorsBarDB];
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- Capture today's sales into a temporary table
    DECLARE @TodaySailorsReceipts TABLE (SaleID BIGINT, ReceiptNo VARCHAR(50));

    INSERT INTO @TodaySailorsReceipts (SaleID, ReceiptNo)
    SELECT SaleID, ReceiptNo
    FROM dbo.Bar_Sales_Headers
    WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE);

    -- 1. Delete item detail rows
    DELETE FROM dbo.Bar_Sale_Details
    WHERE SaleID IN (SELECT SaleID FROM @TodaySailorsReceipts);

    -- 2. Delete stock ledger deductions (restoring stock)
    DELETE FROM dbo.Bar_Stock_Ledger
    WHERE ReferenceNo IN (SELECT ReceiptNo FROM @TodaySailorsReceipts)
       OR (MovementType = 'POS_SALE' AND CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE));

    -- 3. Delete cash transaction entries (if any cash sales were made)
    DELETE FROM dbo.Bar_Cash_Transactions
    WHERE ReferenceNo IN (SELECT ReceiptNo FROM @TodaySailorsReceipts)
       OR (TransType = 'CASH_SALE' AND CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE));

    -- 4. Delete sales header rows
    DELETE FROM dbo.Bar_Sales_Headers
    WHERE SaleID IN (SELECT SaleID FROM @TodaySailorsReceipts);

    -- 5. Optional: Delete test visitor customer records registered today (uncomment if needed)
    -- DELETE FROM dbo.Bar_Visitor_Customers WHERE CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE);

    COMMIT TRANSACTION;
    PRINT 'SeniorSailorsBarDB: Today''s test sales data cleared successfully.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'SeniorSailorsBarDB Error: ' + ERROR_MESSAGE();
END CATCH;
GO