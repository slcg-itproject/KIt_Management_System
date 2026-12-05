/* SQL Server 2012 compatible. Apply only after a verified CG_Dashboard backup.
   The Access source remains untouched. All migration source rows are retained. */
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.ITEquipmentAsset', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentAsset (
  AssetID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
  DepartmentSerialNo nvarchar(100) NOT NULL,
  Category nvarchar(60) NOT NULL,
  EquipmentName nvarchar(150) NULL,
  Brand nvarchar(150) NULL,
  Model nvarchar(150) NULL,
  SerialNumber nvarchar(150) NULL,
  PurchaseDate date NULL,
  PurchasedFrom nvarchar(250) NULL,
  PurchaseDocument nvarchar(500) NULL,
  PurchaseCost decimal(18,2) NULL,
  WarrantyText nvarchar(250) NULL,
  WarrantyExpiryDate date NULL,
  Remarks nvarchar(max) NULL,
  SpecificationsXml xml NULL,
  LedgerNumber nvarchar(100) NULL,
  CurrentDepartment nvarchar(150) NULL,
  CurrentBase nvarchar(150) NULL,
  CurrentEndUser nvarchar(250) NULL,
  CurrentOfficialNumber nvarchar(100) NULL,
  CurrentNic nvarchar(30) NULL,
  CurrentCondition nvarchar(100) NULL,
  Status nvarchar(40) NOT NULL CONSTRAINT DF_ITEquipmentAsset_Status DEFAULT ('Available'),
  IsDisposed bit NOT NULL CONSTRAINT DF_ITEquipmentAsset_IsDisposed DEFAULT (0),
  SourceTable nvarchar(100) NULL,
  SourceKey nvarchar(150) NULL,
  LastImportBatchID bigint NULL,
  LastManualUpdateUtc datetime2 NULL,
  CreatedUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentAsset_CreatedUtc DEFAULT (SYSUTCDATETIME()),
  UpdatedUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentAsset_UpdatedUtc DEFAULT (SYSUTCDATETIME()),
  RowVersion rowversion NOT NULL,
  CONSTRAINT UQ_ITEquipmentAsset_DepartmentSerialNo UNIQUE (DepartmentSerialNo),
  CONSTRAINT CK_ITEquipmentAsset_Status CHECK (Status IN ('Available','Allocated','Under Repair','Condemned','Disposed'))
 );
 CREATE INDEX IX_ITEquipmentAsset_Search ON dbo.ITEquipmentAsset(Category, Brand, Model, SerialNumber);
 CREATE INDEX IX_ITEquipmentAsset_Assignment ON dbo.ITEquipmentAsset(CurrentBase, CurrentOfficialNumber, CurrentNic);
END;
IF COL_LENGTH('dbo.ITEquipmentAsset','CurrentDepartment') IS NULL
 ALTER TABLE dbo.ITEquipmentAsset ADD CurrentDepartment nvarchar(150) NULL;
IF COL_LENGTH('dbo.ITEquipmentAsset','WarrantyExpiryDate') IS NULL
 ALTER TABLE dbo.ITEquipmentAsset ADD WarrantyExpiryDate date NULL;

IF OBJECT_ID('dbo.ITEquipmentImportBatch', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentImportBatch (
  BatchID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  UploadedFileName nvarchar(260) NOT NULL,
  FileSizeBytes bigint NOT NULL,
  UploadedBy nvarchar(100) NOT NULL,
  UploadedUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_UploadedUtc DEFAULT (SYSUTCDATETIME()),
  StartedUtc datetime2 NULL,
  CompletedUtc datetime2 NULL,
  Status nvarchar(30) NOT NULL,
  Examined int NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_Examined DEFAULT (0),
  Inserted int NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_Inserted DEFAULT (0),
  Updated int NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_Updated DEFAULT (0),
  Unchanged int NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_Unchanged DEFAULT (0),
  Skipped int NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_Skipped DEFAULT (0),
  Failed int NOT NULL CONSTRAINT DF_ITEquipmentImportBatch_Failed DEFAULT (0),
  Summary nvarchar(max) NULL,
  CONSTRAINT CK_ITEquipmentImportBatch_Status CHECK (Status IN ('Preview','Running','Completed','Failed','Cancelled'))
 );
END;

IF OBJECT_ID('dbo.ITEquipmentLegacyRow', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentLegacyRow (
  LegacyRowID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  SourceTable nvarchar(100) NOT NULL,
  SourceKey nvarchar(150) NOT NULL,
  PayloadXml xml NOT NULL,
  PayloadHash binary(32) NOT NULL,
  LastImportBatchID bigint NOT NULL,
  ImportedUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentLegacyRow_ImportedUtc DEFAULT (SYSUTCDATETIME()),
  CONSTRAINT UQ_ITEquipmentLegacyRow_Source UNIQUE (SourceTable,SourceKey),
  CONSTRAINT FK_ITEquipmentLegacyRow_Batch FOREIGN KEY (LastImportBatchID) REFERENCES dbo.ITEquipmentImportBatch(BatchID)
 );
END;

IF OBJECT_ID('dbo.ITEquipmentLegacyStage', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentLegacyStage (
  BatchID bigint NOT NULL REFERENCES dbo.ITEquipmentImportBatch(BatchID),
  SourceTable nvarchar(100) NOT NULL,
  SourceKey nvarchar(150) NOT NULL,
  PayloadXml xml NOT NULL,
  PayloadHash binary(32) NOT NULL,
  CONSTRAINT PK_ITEquipmentLegacyStage PRIMARY KEY (BatchID,SourceTable,SourceKey)
 );
END;

IF OBJECT_ID('dbo.ITEquipmentMovement', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentMovement (
  MovementID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  AssetID int NOT NULL REFERENCES dbo.ITEquipmentAsset(AssetID),
  MovementType nvarchar(30) NOT NULL,
  MovementUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentMovement_Date DEFAULT (SYSUTCDATETIME()),
  FromDepartment nvarchar(150) NULL, ToDepartment nvarchar(150) NULL,
  FromBase nvarchar(150) NULL, ToBase nvarchar(150) NULL,
  FromEndUser nvarchar(250) NULL, ToEndUser nvarchar(250) NULL,
  FromOfficialNumber nvarchar(100) NULL, ToOfficialNumber nvarchar(100) NULL,
  ToNic nvarchar(30) NULL, ConditionOnMovement nvarchar(100) NULL,
  Reason nvarchar(1000) NULL, ReferenceNumber nvarchar(150) NULL,
  ReleasingAuthority nvarchar(250) NULL, ReceivingAuthority nvarchar(250) NULL,
  PerformedBy nvarchar(100) NOT NULL,
  CONSTRAINT CK_ITEquipmentMovement_Type CHECK (MovementType IN ('Legacy assignment','Allocation','Transfer','Return','Disposal'))
 );
 CREATE INDEX IX_ITEquipmentMovement_AssetDate ON dbo.ITEquipmentMovement(AssetID,MovementUtc DESC);
END;
IF COL_LENGTH('dbo.ITEquipmentMovement','FromDepartment') IS NULL
 ALTER TABLE dbo.ITEquipmentMovement ADD FromDepartment nvarchar(150) NULL, ToDepartment nvarchar(150) NULL;

IF OBJECT_ID('dbo.ITEquipmentRepair', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentRepair (
  RepairID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  AssetID int NULL REFERENCES dbo.ITEquipmentAsset(AssetID),
  JobNumber nvarchar(100) NOT NULL,
  ReportedUtc datetime2 NULL,
  Defect nvarchar(max) NULL,
  ActionTaken nvarchar(max) NULL,
  G47Action nvarchar(max) NULL,
  G47Recommendation nvarchar(max) NULL,
  OutsideReference nvarchar(100) NULL,
  Supplier nvarchar(250) NULL,
  EstimatedCost decimal(18,2) NULL,
  InvoiceDetails nvarchar(max) NULL,
  ReplacedItemsXml xml NULL,
  CompletedUtc datetime2 NULL,
  Status nvarchar(40) NOT NULL CONSTRAINT DF_ITEquipmentRepair_Status DEFAULT ('Open'),
  SourcePayloadXml xml NULL,
  LastImportBatchID bigint NULL,
  LastManualUpdateUtc datetime2 NULL,
  CreatedBy nvarchar(100) NULL,
  CONSTRAINT UQ_ITEquipmentRepair_JobNumber UNIQUE (JobNumber),
  CONSTRAINT CK_ITEquipmentRepair_Status CHECK (Status IN ('Open','In Progress','Outside Repair','Completed','Cancelled'))
 );
 CREATE INDEX IX_ITEquipmentRepair_Asset ON dbo.ITEquipmentRepair(AssetID,ReportedUtc DESC);
END;

IF OBJECT_ID('dbo.ITEquipmentAudit', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentAudit (
  AuditID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  AssetID int NULL REFERENCES dbo.ITEquipmentAsset(AssetID),
  BatchID bigint NULL REFERENCES dbo.ITEquipmentImportBatch(BatchID),
  EventUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentAudit_Date DEFAULT (SYSUTCDATETIME()),
  EventType nvarchar(80) NOT NULL,
  PerformedBy nvarchar(100) NOT NULL,
  Details nvarchar(max) NULL
 );
 CREATE INDEX IX_ITEquipmentAudit_AssetDate ON dbo.ITEquipmentAudit(AssetID,EventUtc DESC);
END;

IF OBJECT_ID('dbo.ITEquipmentImportIssue', 'U') IS NULL
BEGIN
 CREATE TABLE dbo.ITEquipmentImportIssue (
  IssueID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
  BatchID bigint NOT NULL REFERENCES dbo.ITEquipmentImportBatch(BatchID),
  SourceTable nvarchar(100) NULL, SourceKey nvarchar(150) NULL,
  Severity nvarchar(20) NOT NULL, Message nvarchar(2000) NOT NULL,
  RecordedUtc datetime2 NOT NULL CONSTRAINT DF_ITEquipmentImportIssue_Date DEFAULT (SYSUTCDATETIME())
 );
 CREATE INDEX IX_ITEquipmentImportIssue_Batch ON dbo.ITEquipmentImportIssue(BatchID,IssueID);
END;

COMMIT TRANSACTION;
