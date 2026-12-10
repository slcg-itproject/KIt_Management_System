param([string]$WebConfig = (Join-Path $PSScriptRoot '../CG_Dashboard/Web.config'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../scripts/ConnectionConfiguration.ps1')
$connectionConfig = Read-ConnectionConfiguration -WebConfig $WebConfig
$entry = $connectionConfig.Node.add | Where-Object {$_.name -eq 'BillManagement'}
if ($null -eq $entry) { throw 'BillManagement connection not configured.' }
$connection = New-Object System.Data.SqlClient.SqlConnection($entry.connectionString)
$passed = 0
function Assert-Bill([bool]$condition, [string]$message) {
    if (-not $condition) { throw $message }
    $script:passed++
    Write-Output "PASS: $message"
}
try {
    $connection.Open()
    $command = $connection.CreateCommand()
    $command.CommandText = "SELECT CASE WHEN DB_NAME()='BillManagementDB' AND IS_SRVROLEMEMBER('sysadmin')=0 AND IS_MEMBER('BillManagementRuntime')=1 THEN 1 ELSE 0 END;"
    Assert-Bill ([int]$command.ExecuteScalar() -eq 1) 'Dedicated bill account has no server administrator role'
    foreach ($database in @('User_DB','CG_Dashboard','OfficersBarDB','SLCG_HRMS')) {
        $command.CommandText = "SELECT ISNULL(HAS_DBACCESS('$database'),0)"
        Assert-Bill ([int]$command.ExecuteScalar() -eq 0) "Bill account cannot access $database"
    }
    foreach ($statement in @('DELETE FROM dbo.Bill_Payment_Headers WHERE 1=0',
                              'UPDATE dbo.Bill_Audit_Log SET Operation=Operation WHERE 1=0',
                              'CREATE TABLE dbo.__BillPermissionProbe(ID int)')) {
        $command.CommandText = $statement
        $denied = $false
        try { [void]$command.ExecuteNonQuery() } catch [System.Data.SqlClient.SqlException] {
            if ($_.Exception.Number -in @(229,262,2760)) { $denied = $true } else { throw }
        }
        Assert-Bill $denied 'Destructive/schema/audit-tampering permission is denied'
    }
    $command.CommandText = 'SELECT COUNT(*) FROM dbo.Bill_Audit_Log'
    $before = [int]$command.ExecuteScalar()
    $transaction = $connection.BeginTransaction()
    $command.Transaction = $transaction
    try {
        $command.CommandText = @'
DECLARE @context varbinary(128)=CONVERT(varbinary(128),N'bill-integration-test');
SET CONTEXT_INFO @context;
DECLARE @name nvarchar(100)=N'Integration-'+CONVERT(nvarchar(36),NEWID());
INSERT dbo.Bill_Types(TypeName,CreatedBy) VALUES(@name,N'integration');
DECLARE @type int=SCOPE_IDENTITY();
INSERT dbo.Bill_SubCategories(BillTypeID,SubCategoryName,CreatedBy) VALUES(@type,@name,N'integration');
DECLARE @sub int=SCOPE_IDENTITY();
INSERT dbo.Bill_Registrations(StationName,BillTypeID,SubCategoryID,AccountNumber,CreatedBy)
VALUES(N'Test station',@type,@sub,@name,N'integration');
DECLARE @reg int=SCOPE_IDENTITY();
DECLARE @token uniqueidentifier=NEWID();
INSERT dbo.Bill_Payment_Headers(PaymentMode,BillTypeID,SubCategoryID,EntryToken,CreatedBy)
VALUES('Single',@type,@sub,@token,'integration');
DECLARE @batch int=SCOPE_IDENTITY();
INSERT dbo.Bill_Payment_Items(PaymentBatchID,BillRegID,SerialNo,LocationName,AccountNumber,MonthlyCharges,TaxAmount,NetMonthlyCharge,PaymentsAmount,PaymentDue)
VALUES(@batch,@reg,1,N'Test station',@name,100,10,110,110,110);
UPDATE dbo.Bill_Payment_Headers SET ApprovalStatus='Approved',ApprovedBy='integration',ApprovedDate=GETDATE()
WHERE PaymentBatchID=@batch AND ApprovalStatus='Pending';
IF @@ROWCOUNT<>1 THROW 51100,'Pending batch could not be approved.',1;
UPDATE dbo.Bill_Payment_Headers SET ApprovalStatus='Rejected' WHERE PaymentBatchID=@batch AND ApprovalStatus='Pending';
IF @@ROWCOUNT<>0 THROW 51101,'Finalized approval was changed.',1;
UPDATE dbo.Bill_Registrations SET IsActive=0 WHERE BillRegID=@reg;
IF NOT EXISTS(SELECT 1 FROM dbo.Bill_Payment_Items WHERE BillRegID=@reg) THROW 51102,'Deactivation lost history.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.Bill_Audit_Log WHERE Actor=N'bill-integration-test' AND TableName=N'Bill_Registrations')
    THROW 51103,'Audit actor or ownership-chain insert failed.',1;
SELECT @token;
'@
        $token = $command.ExecuteScalar()
        Assert-Bill ($null -ne $token) 'Bill entry, item, approval, deactivation and actor audit work together'
        $command.CommandText = "DECLARE @t int=(SELECT TOP 1 BillTypeID FROM dbo.Bill_Types); DECLARE @s int=(SELECT TOP 1 SubCategoryID FROM dbo.Bill_SubCategories); INSERT dbo.Bill_Payment_Headers(PaymentMode,BillTypeID,SubCategoryID,EntryToken) VALUES('Single',@t,@s,@token)"
        [void]$command.Parameters.Add('@token',[System.Data.SqlDbType]::UniqueIdentifier)
        $command.Parameters['@token'].Value = $token
        $duplicateBlocked = $false
        try { [void]$command.ExecuteNonQuery() } catch [System.Data.SqlClient.SqlException] {
            if ($_.Exception.Number -in @(2601,2627)) { $duplicateBlocked = $true } else { throw }
        }
        Assert-Bill $duplicateBlocked 'Repeated submission token cannot create a second batch'
    } finally { $transaction.Rollback(); $transaction.Dispose(); $command.Transaction=$null; $command.Parameters.Clear() }
    $command.CommandText = 'SELECT COUNT(*) FROM dbo.Bill_Audit_Log'
    Assert-Bill ([int]$command.ExecuteScalar() -eq $before) 'Test transaction and audit rows were completely rolled back'
    Write-Output "$passed database integration checks passed; no test business records committed."
} finally { $connection.Dispose() }
