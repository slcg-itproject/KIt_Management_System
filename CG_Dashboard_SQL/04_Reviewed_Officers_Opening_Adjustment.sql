-- OfficersBarDB only. Run after a stock officer has reviewed the legacy
-- negative balances and supplied their active application NIC below.
-- This offsets the old negative ledger balances to zero. It creates NO
-- sellable stock batch and changes NO historical ledger or sale row.
USE [OfficersBarDB];
SET XACT_ABORT ON;
DECLARE @ReviewerNIC VARCHAR(50) = '882403211v'; -- Reviewer supplied for this opening adjustment.
IF @ReviewerNIC = '' THROW 50010, 'Reviewer NIC is required', 1;
IF NOT EXISTS (SELECT 1 FROM [CG_Dashboard].dbo.Member_Sign_Up
               WHERE NIC_Number=@ReviewerNIC AND U_Status='Active')
    THROW 50011, 'Reviewer must have an active application account', 1;

DECLARE @Expected TABLE (LocationID INT, ItemID INT, Deficit DECIMAL(18,2));
INSERT @Expected VALUES (5,2,-2.00),(5,12,-1.00),(5,15,-1.00);

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
IF EXISTS (
    SELECT 1 FROM @Expected e
    OUTER APPLY (SELECT ISNULL(SUM(l.QtyTotsOrUnits),0) AS Balance
                 FROM dbo.Bar_Stock_Ledger l WITH (UPDLOCK,HOLDLOCK)
                 WHERE l.LocationID=e.LocationID AND l.ItemID=e.ItemID) b
    WHERE b.Balance <> e.Deficit)
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50012, 'A legacy balance changed; review again before adjustment', 1;
END;

INSERT dbo.Bar_Stock_Ledger
    (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
     BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
SELECT LocationID,ItemID,GETDATE(),'STOCK_ADJUSTMENT',-Deficit,0,
       'LEGACY-FIFO-OPEN',
       'Reviewed opening correction of pre-existing negative stock; no physical stock added',
       @ReviewerNIC
FROM @Expected;

INSERT dbo.Bar_Audit_Log(OperatorLoginID,LocationID,ActionType,Details,IPAddress)
SELECT @ReviewerNIC,LocationID,'LEGACY_STOCK_REVIEW',
       'Item '+CONVERT(varchar(20),ItemID)+' old balance '+CONVERT(varchar(30),Deficit)
       +'; reviewed correction to zero; no batch created','127.0.0.1'
FROM @Expected;

COMMIT TRANSACTION;
SELECT LocationID,ItemID,Deficit AS OriginalDeficit,0 AS CorrectedBalance FROM @Expected;
