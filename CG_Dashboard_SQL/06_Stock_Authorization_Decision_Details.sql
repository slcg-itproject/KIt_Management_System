-- Run once in EACH bar database after 03_Bar_Purchase_Approval_FIFO.sql.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.Bar_Purchases','DecisionByNIC') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD DecisionByNIC VARCHAR(50) NULL;
IF COL_LENGTH('dbo.Bar_Purchases','DecisionOfficerName') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD DecisionOfficerName NVARCHAR(150) NULL;
IF COL_LENGTH('dbo.Bar_Purchases','DecisionOfficerOfficialNo') IS NULL
    ALTER TABLE dbo.Bar_Purchases ADD DecisionOfficerOfficialNo VARCHAR(50) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.Bar_Sale_Details') AND name='CK_Bar_Sale_Details_PositiveIssue')
    ALTER TABLE dbo.Bar_Sale_Details ADD CONSTRAINT CK_Bar_Sale_Details_PositiveIssue CHECK (Quantity>0);
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.Bar_Purchase_Items') AND name='CK_Bar_Purchase_Items_PositiveReceived')
    ALTER TABLE dbo.Bar_Purchase_Items ADD CONSTRAINT CK_Bar_Purchase_Items_PositiveReceived CHECK (ReceivedQuantity>0 AND (StockUnitsReceived IS NULL OR StockUnitsReceived>0));
COMMIT TRANSACTION;
