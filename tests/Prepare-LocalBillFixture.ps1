param([Parameter(Mandatory=$true)][string]$StagedSite)
$ErrorActionPreference='Stop'
$repository=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$privateFile=Join-Path $StagedSite 'ConnectionStrings.config'
[xml]$connections=Get-Content -LiteralPath $privateFile
$shared=$connections.connectionStrings.add | Where-Object {$_.name -eq 'CGDash'}
$builder=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($shared.connectionString)
$builder['Data Source']='.\SQLSERVER'
$builder['Initial Catalog']='BillManagementDB'
$connection=New-Object System.Data.SqlClient.SqlConnection($builder.ConnectionString)
try{
    $connection.Open()
    $command=$connection.CreateCommand()
    $command.CommandText="SELECT CONVERT(nvarchar(128),SERVERPROPERTY('MachineName'))"
    if([string]$command.ExecuteScalar() -ne $env:COMPUTERNAME){throw 'Fixture writes are allowed only on this local machine.'}
    $command.CommandText=@'
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @context varbinary(128)=CONVERT(varbinary(128),N'local-release-fixture');
SET CONTEXT_INFO @context;
DECLARE @formats TABLE(FormatType nvarchar(20),TypeName nvarchar(100),Category nvarchar(150));
INSERT @formats VALUES('STANDARD','Water','NWSDB'),('EDL','Electricity','EDL'),('LECO','Electricity','LECO'),('TEL_BULK','Telephone','Dialog TV');
DECLARE @format nvarchar(20),@typeName nvarchar(100),@category nvarchar(150);
DECLARE fixtures CURSOR LOCAL FAST_FORWARD FOR SELECT * FROM @formats;
OPEN fixtures; FETCH NEXT FROM fixtures INTO @format,@typeName,@category;
WHILE @@FETCH_STATUS=0
BEGIN
    IF NOT EXISTS(SELECT 1 FROM dbo.Bill_Payment_Headers WHERE MasterInvoiceNo=N'LOCAL-RELEASE-TEST-'+@format)
    BEGIN
        DECLARE @type int=(SELECT BillTypeID FROM dbo.Bill_Types WHERE TypeName=@typeName);
        DECLARE @sub int=(SELECT SubCategoryID FROM dbo.Bill_SubCategories WHERE BillTypeID=@type AND SubCategoryName=@category);
        INSERT dbo.Bill_Registrations(LocationID,StationName,BillTypeID,SubCategoryID,AccountNumber,CertifyingOfficer,MaxUsageAmount,PhoneNumber,EndUser,CreatedBy)
        VALUES((SELECT TOP 1 LocationID FROM dbo.Bill_Locations),N'LOCAL TEST ONLY',@type,@sub,N'LOCAL-TEST-'+@format,N'Local fixture officer',100,N'0000000000',N'Local fixture user',N'local-test');
        DECLARE @reg int=SCOPE_IDENTITY();
        INSERT dbo.Bill_Payment_Headers(PaymentMode,MasterInvoiceNo,InvoiceTitle,BillTypeID,SubCategoryID,FormatType,BillPeriod,BillPeriodFrom,BillPeriodTo,BillImagePath,TotalPaymentDue,TotalNetCharge,CreatedBy,ApprovalStatus)
        VALUES(CASE WHEN @format='STANDARD' THEN 'Single' ELSE 'Multiple' END,N'LOCAL-RELEASE-TEST-'+@format,N'LOCAL RELEASE TEST - '+@format,@type,@sub,@format,N'December 2026',DATEADD(DAY,1-DAY(GETDATE()),CONVERT(date,GETDATE())),GETDATE(),N'~/Uploads/BillImages/release-test.pdf',110,110,N'local-test',CASE WHEN @format='STANDARD' THEN 'Approved' ELSE 'Pending' END);
        DECLARE @batch int=SCOPE_IDENTITY();
        INSERT dbo.Bill_Payment_Items(PaymentBatchID,BillRegID,SerialNo,LocationName,AccountNumber,FromDate,ToDate,Units,ElectricityCharge,TaxAmount,PaymentsAmount,PaymentDue,NetMonthlyCharge,BillMonth,MeterReading,MonthlyCharges,Remarks)
        VALUES(@batch,@reg,1,N'LOCAL TEST ONLY',N'LOCAL-TEST-'+@format,GETDATE(),GETDATE(),10,100,10,110,110,110,N'December 2026',N'0000000000',100,N'100.00');
    END;
    FETCH NEXT FROM fixtures INTO @format,@typeName,@category;
END;
CLOSE fixtures; DEALLOCATE fixtures;
COMMIT;
SELECT COUNT(*) FROM dbo.Bill_Payment_Headers WHERE MasterInvoiceNo LIKE N'LOCAL-RELEASE-TEST-%';
'@
    Write-Output ('Local export fixtures available: '+$command.ExecuteScalar())
}finally{$connection.Dispose()}
$bill=$connections.connectionStrings.add | Where-Object {$_.name -eq 'BillManagement'}
$bill.SetAttribute('connectionString',$builder.ConnectionString)
$connections.Save($privateFile)
$fixture=Get-ChildItem -LiteralPath (Join-Path $repository 'CG_Dashboard/Uploads/BillImages') -Filter '*.pdf' -File | Select-Object -First 1
if($null -ne $fixture){Copy-Item -LiteralPath $fixture.FullName -Destination (Join-Path $StagedSite 'Uploads/BillImages/release-test.pdf')}
Write-Output 'Only the private staged test site now uses the LOCAL fixture database. Production/source connections are unchanged.'
