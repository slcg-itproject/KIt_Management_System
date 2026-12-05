# Runs against each configured bar database inside a transaction that is always rolled back.
# Requires the project to be built first. Does not persist test stock or sales.
$ErrorActionPreference = 'Stop'
Add-Type -Path (Resolve-Path 'CG_Dashboard\bin\CG_Dashboard.dll')
[xml]$config = Get-Content 'CG_Dashboard\Web.config'
$migration = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\03_Bar_Purchase_Approval_FIFO.sql'))

foreach ($name in @('OfficersBar', 'SeniorSailorsBar')) {
    $entry = $config.configuration.connectionStrings.add | Where-Object name -eq $name
    $connection = New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
    $transaction = $null
    try {
        $connection.Open()
        $transaction = $connection.BeginTransaction([System.Data.IsolationLevel]::Serializable)
        function Invoke-Scalar([string]$sql) {
            $command = $connection.CreateCommand()
            $command.Transaction = $transaction
            $command.CommandTimeout = 60
            $command.CommandText = $sql
            try { return $command.ExecuteScalar() } finally { $command.Dispose() }
        }
        function Invoke-NonQuery([string]$sql) {
            $command = $connection.CreateCommand()
            $command.Transaction = $transaction
            $command.CommandTimeout = 60
            $command.CommandText = $sql
            try { $command.ExecuteNonQuery() | Out-Null } finally { $command.Dispose() }
        }

        Invoke-NonQuery $migration
        $itemId = [int](Invoke-Scalar "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 AND SalesUnit='Bottle' ORDER BY ItemID")
        if ($itemId -le 0) { throw 'No active bottle item available for the smoke test.' }
        $locationName = 'FIFO-ROLLBACK-' + [guid]::NewGuid().ToString('N')
        $locationId = [int](Invoke-Scalar "INSERT dbo.Bar_Locations(StationName,BaseName,PrinterType,IsActive) VALUES('$locationName','TEST','58mm',1); SELECT CONVERT(int,SCOPE_IDENTITY())")
        Invoke-NonQuery "INSERT dbo.Bar_Stock_Batches(LocationID,ItemID,ReceivedDate,ReceivedQuantity,RemainingQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit) VALUES($locationId,$itemId,DATEADD(day,-2,GETDATE()),50,50,400,500),($locationId,$itemId,DATEADD(day,-1,GETDATE()),100,100,450,550)"
        Invoke-NonQuery "INSERT dbo.Bar_Stock_Ledger(LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID) VALUES($locationId,$itemId,GETDATE(),'STOCK_ADJUSTMENT',50,50,'TEST','Rollback test','TEST'),($locationId,$itemId,GETDATE(),'STOCK_ADJUSTMENT',100,150,'TEST','Rollback test','TEST')"
        $receipt = 'FIFO-ROLLBACK-' + [guid]::NewGuid().ToString('N').Substring(0,12)
        $saleId = [long](Invoke-Scalar "INSERT dbo.Bar_Sales_Headers(ReceiptNo,LocationID,CustomerType,CustomerNIC,CustomerName,OperatorLoginID) VALUES('$receipt',$locationId,'MonthlyAccount','FIFO-TEST','Rollback test','TEST'); SELECT CONVERT(bigint,SCOPE_IDENTITY())")
        $total = [CG_Dashboard.BarInventoryService]::AllocateSale($connection,$transaction,$saleId,$locationId,$itemId,'Bottle',[decimal]60,[DateTime]::Now,$receipt,'TEST')
        $details = Invoke-Scalar "SELECT COUNT(*) FROM dbo.Bar_Sale_Details WHERE SaleID=$saleId"
        $oldRemaining = Invoke-Scalar "SELECT RemainingQuantity FROM dbo.Bar_Stock_Batches WHERE LocationID=$locationId AND ItemID=$itemId ORDER BY ReceivedDate,BatchID OFFSET 0 ROWS FETCH NEXT 1 ROW ONLY"
        $newRemaining = Invoke-Scalar "SELECT RemainingQuantity FROM dbo.Bar_Stock_Batches WHERE LocationID=$locationId AND ItemID=$itemId ORDER BY ReceivedDate,BatchID OFFSET 1 ROWS FETCH NEXT 1 ROW ONLY"
        if ($total -ne 30500 -or $details -ne 2 -or $oldRemaining -ne 0 -or $newRemaining -ne 90) {
            throw "FIFO failed: total=$total details=$details old=$oldRemaining new=$newRemaining"
        }
        [CG_Dashboard.BarInventoryService]::ReverseSale($connection,$transaction,$saleId,$locationId,'TEST','Rollback smoke test')
        $restored = Invoke-Scalar "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE LocationID=$locationId AND ItemID=$itemId"
        $cancelled = Invoke-Scalar "SELECT IsCancelled FROM dbo.Bar_Sales_Headers WHERE SaleID=$saleId"
        if ($restored -ne 150 -or -not $cancelled) { throw "Reversal failed: restored=$restored cancelled=$cancelled" }
        Write-Output "$name FIFO and reversal passed (rolled back)."
    }
    finally {
        if ($transaction -ne $null) { try { $transaction.Rollback() } catch {} ; $transaction.Dispose() }
        $connection.Dispose()
    }
}
