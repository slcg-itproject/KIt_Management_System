# Rollback-only check that legacy opening stock uses a reviewed historical price.
$ErrorActionPreference = 'Stop'
$migration = [System.IO.File]::ReadAllText((Resolve-Path 'CG_Dashboard_SQL\03_Bar_Purchase_Approval_FIFO.sql'))
foreach ($database in @('OfficersBarDB','SeniorSailorsBarDB')) {
    $connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False")
    $transaction = $null
    try {
        $connection.Open()
        $transaction = $connection.BeginTransaction()
        $command = $connection.CreateCommand()
        $command.Transaction = $transaction
        $command.CommandText = "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 ORDER BY ItemID"
        $item = [int]$command.ExecuteScalar()
        $station = 'OPENING-REVIEW-' + [guid]::NewGuid().ToString('N')
        $command.CommandText = 'INSERT dbo.Bar_Locations(StationName,BaseName,PrinterType,IsActive) VALUES(@station,''TEST'',''58mm'',1); SELECT CONVERT(int,SCOPE_IDENTITY())'
        $command.Parameters.AddWithValue('@station',$station) | Out-Null
        $location = [int]$command.ExecuteScalar()
        $command.Parameters.Clear()
        $command.CommandText = "INSERT dbo.Bar_Stock_Ledger(LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID) VALUES($location,$item,GETDATE(),'STOCK_ADJUSTMENT',5,5,'REVIEW-TEST','Legacy test stock','TEST')"
        $command.ExecuteNonQuery() | Out-Null
        $reviewed = $migration.Replace('-- Example: INSERT @OpeningReview VALUES (5, 6, 50, 400, 500, ''ACTIVE-REVIEWER-NIC'');',
            "INSERT @OpeningReview VALUES ($location, $item, 5, 100, 200, 'TEST-APP');")
        $command.CommandText = $reviewed
        $command.CommandTimeout = 60
        $command.ExecuteNonQuery() | Out-Null
        $command.CommandText = "SELECT SellingPricePerSalesUnit FROM dbo.Bar_Stock_Batches WHERE LocationID=$location AND ItemID=$item AND IsOpeningStock=1"
        if ([decimal]$command.ExecuteScalar() -ne 200) { throw "$database did not preserve reviewed historical price" }
        Write-Output "$database reviewed opening price preserved (rolled back)."
    }
    finally {
        if ($transaction -ne $null) { try { $transaction.Rollback() } catch {} ; $transaction.Dispose() }
        $connection.Dispose()
    }
}
