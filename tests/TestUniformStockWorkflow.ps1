$ErrorActionPreference = 'Stop'
[xml]$config = Get-Content 'CG_Dashboard\Web.config'
$connectionString = ($config.configuration.connectionStrings.add | Where-Object name -eq 'CGDash').connectionString
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
$reference = 'UHO-QA-' + [guid]::NewGuid().ToString('N').Substring(0,20)
$transaction = $null
try {
    $connection.Open()
    $transaction = $connection.BeginTransaction()
    function Command([string]$sql) {
        $command = $connection.CreateCommand()
        $command.Transaction = $transaction
        $command.CommandText = $sql
        return $command
    }
    $command = Command @'
INSERT dbo.Uniform_Handover_Master
(HandoverReference,PersonnelNIC,OfficerCategory,Status,CreatedBy)
OUTPUT INSERTED.HandoverID VALUES (@reference,'UNIFORM_QA',1,'Forwarded to Kit Stores','UNIFORM_QA')
'@
    $null = $command.Parameters.AddWithValue('@reference',$reference)
    $handoverId = [long]$command.ExecuteScalar()
    $command = Command @'
INSERT dbo.Uniform_Handover_Details (HandoverID,SizeID,RequestedQuantity)
OUTPUT INSERTED.HandoverDetailID VALUES (@handover,39,3)
'@
    $null = $command.Parameters.AddWithValue('@handover',$handoverId)
    $detailId = [long]$command.ExecuteScalar()
    $command = Command @'
INSERT dbo.Uniform_Handover_Inspection
(HandoverDetailID,AcceptedQuantity,ReusableQuantity,DestroyedQuantity,InspectedBy)
VALUES (@detail,3,2,1,'UNIFORM_QA');
INSERT dbo.Uniform_Destroyed_Items
(HandoverDetailID,SizeID,DestroyedQuantity,InspectedBy)
VALUES (@detail,39,1,'UNIFORM_QA');
INSERT dbo.Uniform_Reusable_Stock
(SizeID,SourceHandoverDetailID,ReceivedQuantity,AvailableQuantity,ReceivedBy)
OUTPUT INSERTED.ReusableStockID VALUES (39,@detail,2,2,'UNIFORM_QA')
'@
    $null = $command.Parameters.AddWithValue('@detail',$detailId)
    $stockId = [long]$command.ExecuteScalar()
    $command = Command @'
INSERT dbo.Uniform_Reusable_Stock_Transactions
(ReusableStockID,QuantityDelta,TransactionType,SourceReference,PerformedBy)
VALUES (@stock,2,'Handover',@reference,'UNIFORM_QA');
UPDATE dbo.Uniform_Reusable_Stock SET AvailableQuantity=AvailableQuantity-1
WHERE ReusableStockID=@stock AND AvailableQuantity>=1;
INSERT dbo.Uniform_Reusable_Stock_Transactions
(ReusableStockID,QuantityDelta,TransactionType,SourceReference,PerformedBy)
VALUES (@stock,-1,'Issue','ISS-QA','UNIFORM_QA');
'@
    $null = $command.Parameters.AddWithValue('@stock',$stockId)
    $null = $command.Parameters.AddWithValue('@reference',$reference)
    $null = $command.ExecuteNonQuery()
    $command = Command @'
SELECT r.AvailableQuantity,
       (SELECT SUM(t.QuantityDelta) FROM dbo.Uniform_Reusable_Stock_Transactions t WHERE t.ReusableStockID=r.ReusableStockID)
FROM dbo.Uniform_Reusable_Stock r WHERE r.ReusableStockID=@stock
'@
    $null = $command.Parameters.AddWithValue('@stock',$stockId)
    $reader = $command.ExecuteReader()
    if (-not $reader.Read() -or $reader.GetInt32(0) -ne 1 -or $reader.GetInt32(1) -ne 1) {
        throw 'Reusable stock balance differs from its transaction ledger'
    }
    $reader.Close()
    $command = Command @'
UPDATE dbo.Uniform_Reusable_Stock SET AvailableQuantity=AvailableQuantity-2
WHERE ReusableStockID=@stock AND AvailableQuantity>=2
'@
    $null = $command.Parameters.AddWithValue('@stock',$stockId)
    if ($command.ExecuteNonQuery() -ne 0) { throw 'Negative stock guard failed' }
    Write-Output 'Rollback-only mixed reusable/destroyed inspection and reusable issue balance checks passed.'
} finally {
    if ($transaction) { $transaction.Rollback() }
    $connection.Dispose()
}
