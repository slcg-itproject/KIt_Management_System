-- Apply to CG_Dashboard after reviewing against the deployed UniformSizes schema.
-- No existing table or record is modified. Run once in a maintenance window.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.Uniform_Handover_Master','U') IS NULL
CREATE TABLE dbo.Uniform_Handover_Master (
    HandoverID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HandoverReference varchar(40) NOT NULL UNIQUE,
    PersonnelNIC varchar(30) NOT NULL,
    OfficialNo varchar(30) NULL,
    FullName nvarchar(200) NULL,
    RankRate nvarchar(50) NULL,
    Station nvarchar(100) NULL,
    Division nvarchar(100) NULL,
    OfficerCategory bit NOT NULL,
    DivisionalOfficerNIC varchar(30) NULL,
    CorrectionOfHandoverID bigint NULL,
    Status varchar(40) NOT NULL,
    SubmittedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CreatedBy varchar(30) NOT NULL,
    UpdatedBy varchar(30) NULL,
    UpdatedDate datetime2(0) NULL,
    CONSTRAINT CK_UniformHandover_Status CHECK (Status IN
        ('Submitted','Pending Divisional Officer Approval','Approved','Rejected',
         'Returned for Correction','Superseded','Forwarded to Kit Stores','Inspection Pending','Completed'))
);

IF COL_LENGTH('dbo.Uniform_Handover_Master','CorrectionOfHandoverID') IS NULL
    ALTER TABLE dbo.Uniform_Handover_Master ADD CorrectionOfHandoverID bigint NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_UniformHandover_Correction')
    ALTER TABLE dbo.Uniform_Handover_Master ADD CONSTRAINT FK_UniformHandover_Correction
    FOREIGN KEY (CorrectionOfHandoverID) REFERENCES dbo.Uniform_Handover_Master(HandoverID);
IF EXISTS (SELECT 1 FROM sys.check_constraints
           WHERE name='CK_UniformHandover_Status' AND definition NOT LIKE '%Superseded%')
BEGIN
    ALTER TABLE dbo.Uniform_Handover_Master DROP CONSTRAINT CK_UniformHandover_Status;
    ALTER TABLE dbo.Uniform_Handover_Master ADD CONSTRAINT CK_UniformHandover_Status CHECK (Status IN
        ('Submitted','Pending Divisional Officer Approval','Approved','Rejected',
         'Returned for Correction','Superseded','Forwarded to Kit Stores','Inspection Pending','Completed'));
END;

IF OBJECT_ID('dbo.Uniform_Handover_Details','U') IS NULL
CREATE TABLE dbo.Uniform_Handover_Details (
    HandoverDetailID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HandoverID bigint NOT NULL REFERENCES dbo.Uniform_Handover_Master(HandoverID),
    SizeID int NOT NULL REFERENCES dbo.UniformSizes(SizeID),
    RequestedQuantity int NOT NULL CHECK (RequestedQuantity > 0),
    AcceptedQuantity int NULL CHECK (AcceptedQuantity >= 0),
    ReusableQuantity int NULL CHECK (ReusableQuantity >= 0),
    DestroyedQuantity int NULL CHECK (DestroyedQuantity >= 0),
    Remarks nvarchar(500) NULL,
    CONSTRAINT UQ_UniformHandover_Item UNIQUE (HandoverID,SizeID)
);

IF OBJECT_ID('dbo.Uniform_Handover_Approval','U') IS NULL
CREATE TABLE dbo.Uniform_Handover_Approval (
    ApprovalID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HandoverID bigint NOT NULL REFERENCES dbo.Uniform_Handover_Master(HandoverID),
    Decision varchar(30) NOT NULL CHECK (Decision IN ('Approved','Rejected','Returned for Correction')),
    Remarks nvarchar(500) NULL,
    DecidedBy varchar(30) NOT NULL,
    DecidedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID('dbo.Uniform_Handover_Inspection','U') IS NULL
CREATE TABLE dbo.Uniform_Handover_Inspection (
    InspectionID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HandoverDetailID bigint NOT NULL UNIQUE REFERENCES dbo.Uniform_Handover_Details(HandoverDetailID),
    AcceptedQuantity int NOT NULL CHECK (AcceptedQuantity >= 0),
    ReusableQuantity int NOT NULL CHECK (ReusableQuantity >= 0),
    DestroyedQuantity int NOT NULL CHECK (DestroyedQuantity >= 0),
    Remarks nvarchar(500) NULL,
    InspectedBy varchar(30) NOT NULL,
    InspectionDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_UniformHandover_InspectionBalance CHECK (AcceptedQuantity=ReusableQuantity+DestroyedQuantity)
);

IF OBJECT_ID('dbo.Uniform_Reusable_Stock','U') IS NULL
CREATE TABLE dbo.Uniform_Reusable_Stock (
    ReusableStockID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SizeID int NOT NULL REFERENCES dbo.UniformSizes(SizeID),
    SourceHandoverDetailID bigint NOT NULL UNIQUE REFERENCES dbo.Uniform_Handover_Details(HandoverDetailID),
    ReceivedQuantity int NOT NULL CHECK (ReceivedQuantity > 0),
    AvailableQuantity int NOT NULL CHECK (AvailableQuantity >= 0),
    ReceivedBy varchar(30) NOT NULL,
    ReceivedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    Remarks nvarchar(500) NULL,
    CONSTRAINT CK_UniformReusable_Quantity CHECK (AvailableQuantity <= ReceivedQuantity)
);

-- Only exact, unambiguous workbook-to-master matches are enabled here.
-- Review the companion mapping file before enabling any spelling variants.
IF OBJECT_ID('dbo.Uniform_Reusable_Eligibility','U') IS NULL
CREATE TABLE dbo.Uniform_Reusable_Eligibility (
    SizeID int NOT NULL PRIMARY KEY REFERENCES dbo.UniformSizes(SizeID),
    WorkbookItemName nvarchar(200) NOT NULL,
    ApprovedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);

INSERT dbo.Uniform_Reusable_Eligibility (SizeID,WorkbookItemName)
SELECT v.SizeID,v.ItemName FROM (VALUES
    (111,N'CAP HEAD FOR LIFE SAVING'),
    (39,N'SHOULDER LOOPS (PO)'),(38,N'SHOULDER LOOPS (CPO)'),
    (37,N'SHOULDER LOOPS (FCPO)'),(36,N'SHOULDER LOOPS (MCPO)'),
    (34,N'SHOULDER LOOPS (LT)'),(33,N'SHOULDER LOOPS (LCDR)'),
    (32,N'SHOULDER LOOPS (CDR)'),(31,N'SHOULDER LOOPS (CAPT)'),
    (29,N'SHOULDER LOOPS (RADM)'),
    (28,N'EPAULETTE (PO)'),(27,N'EPAULETTE (CPO)'),
    (26,N'EPAULETTE (FCPO)'),(25,N'EPAULETTE (MCPO)'),
    (23,N'EPAULETTE (LT)'),(22,N'EPAULETTE (LCDR)'),
    (21,N'EPAULETTE (CDR)'),(20,N'EPAULETTE (CAPT)'),
    (18,N'EPAULETTE (RADM)'),
    (40,N'SHOES RUBBER BROWN 7'''''),(41,N'SHOES RUBBER BROWN 8'''''),
    (42,N'SHOES RUBBER BROWN 9'''''),(43,N'SHOES RUBBER BROWN 10'''''),
    (72,N'BUCKLE STEEL CG EMBOSSED')
) v(SizeID,ItemName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Uniform_Reusable_Eligibility e WHERE e.SizeID=v.SizeID);

IF OBJECT_ID('dbo.Uniform_Reusable_Stock_Transactions','U') IS NULL
CREATE TABLE dbo.Uniform_Reusable_Stock_Transactions (
    TransactionID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ReusableStockID bigint NOT NULL REFERENCES dbo.Uniform_Reusable_Stock(ReusableStockID),
    QuantityDelta int NOT NULL CHECK (QuantityDelta <> 0),
    TransactionType varchar(30) NOT NULL CHECK (TransactionType IN ('Handover','Issue','Adjustment')),
    SourceReference varchar(60) NOT NULL,
    PerformedBy varchar(30) NOT NULL,
    PerformedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_UniformReusable_Source UNIQUE (ReusableStockID,TransactionType,SourceReference)
);

IF OBJECT_ID('dbo.Uniform_Destroyed_Items','U') IS NULL
CREATE TABLE dbo.Uniform_Destroyed_Items (
    DestroyedItemID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HandoverDetailID bigint NOT NULL UNIQUE REFERENCES dbo.Uniform_Handover_Details(HandoverDetailID),
    SizeID int NOT NULL REFERENCES dbo.UniformSizes(SizeID),
    DestroyedQuantity int NOT NULL CHECK (DestroyedQuantity > 0),
    InspectionRemarks nvarchar(500) NULL,
    InspectedBy varchar(30) NOT NULL,
    InspectionDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    DisposalReference nvarchar(100) NULL,
    DisposalDate datetime2(0) NULL,
    DisposalAuthorizedBy varchar(30) NULL
);

IF OBJECT_ID('dbo.Uniform_Handover_Audit_Log','U') IS NULL
CREATE TABLE dbo.Uniform_Handover_Audit_Log (
    AuditID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HandoverID bigint NOT NULL REFERENCES dbo.Uniform_Handover_Master(HandoverID),
    ActionType varchar(40) NOT NULL,
    PreviousStatus varchar(40) NULL,
    NewStatus varchar(40) NOT NULL,
    Remarks nvarchar(500) NULL,
    PerformedBy varchar(30) NOT NULL,
    PerformedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID('dbo.Uniform_Stock_Source_Issue_Details','U') IS NULL
CREATE TABLE dbo.Uniform_Stock_Source_Issue_Details (
    SourceIssueID bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RequestID nvarchar(50) NOT NULL,
    IssueReferenceID nvarchar(50) NULL,
    SizeID int NOT NULL REFERENCES dbo.UniformSizes(SizeID),
    NewQuantity int NOT NULL CHECK (NewQuantity >= 0),
    ReusableQuantity int NOT NULL CHECK (ReusableQuantity >= 0),
    Fulfilled bit NOT NULL DEFAULT 0,
    SelectedBy varchar(30) NOT NULL,
    SelectedDate datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    FulfilledBy varchar(30) NULL,
    FulfilledDate datetime2(0) NULL,
    CONSTRAINT UQ_UniformSourceIssue_RequestItem UNIQUE (RequestID,SizeID),
    CONSTRAINT CK_UniformSourceIssue_Positive CHECK (NewQuantity+ReusableQuantity > 0)
);

-- Upgrade installations that ran the first version of this additive script.
IF EXISTS (SELECT 1 FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
           WHERE c.object_id=OBJECT_ID('dbo.Uniform_Stock_Source_Issue_Details')
           AND c.name='RequestID' AND t.name='varchar')
BEGIN
    ALTER TABLE dbo.Uniform_Stock_Source_Issue_Details DROP CONSTRAINT UQ_UniformSourceIssue_RequestItem;
    ALTER TABLE dbo.Uniform_Stock_Source_Issue_Details ALTER COLUMN RequestID nvarchar(50) NOT NULL;
    ALTER TABLE dbo.Uniform_Stock_Source_Issue_Details ADD CONSTRAINT UQ_UniformSourceIssue_RequestItem UNIQUE (RequestID,SizeID);
END;
IF EXISTS (SELECT 1 FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
           WHERE c.object_id=OBJECT_ID('dbo.Uniform_Stock_Source_Issue_Details')
           AND c.name='IssueReferenceID' AND t.name='varchar')
    ALTER TABLE dbo.Uniform_Stock_Source_Issue_Details ALTER COLUMN IssueReferenceID nvarchar(50) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_UniformSourceIssue_Request')
    ALTER TABLE dbo.Uniform_Stock_Source_Issue_Details ADD CONSTRAINT FK_UniformSourceIssue_Request
    FOREIGN KEY (RequestID) REFERENCES dbo.Uniform_Request(RequestID);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_UniformSourceIssue_Issue')
    ALTER TABLE dbo.Uniform_Stock_Source_Issue_Details ADD CONSTRAINT FK_UniformSourceIssue_Issue
    FOREIGN KEY (IssueReferenceID) REFERENCES dbo.Uniform_Issue(IssueReferenceID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Uniform_Handover_Master') AND name='IX_UniformHandover_Person')
    CREATE INDEX IX_UniformHandover_Person ON dbo.Uniform_Handover_Master(PersonnelNIC,Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Uniform_Handover_Master') AND name='IX_UniformHandover_Status')
    CREATE INDEX IX_UniformHandover_Status ON dbo.Uniform_Handover_Master(Status,SubmittedDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Uniform_Handover_Details') AND name='IX_UniformHandover_Details_Size')
    CREATE INDEX IX_UniformHandover_Details_Size ON dbo.Uniform_Handover_Details(SizeID);

-- Use the existing ApplicationPages registry. The permission page also discovers
-- future ASPX files automatically and preserves every existing user grant.
INSERT dbo.ApplicationPages (PageName,PageUrl,ModuleName,IsActive)
SELECT v.PageName,v.PageUrl,N'Logistics Department',1
FROM (VALUES
    (N'Uniform Handover',N'/Uniform_Handover.aspx'),
    (N'Uniform Return',N'/Uniform_Return.aspx'),
    (N'Uniform Handover Approval',N'/Uniform_Handover_Approval.aspx'),
    (N'Uniform Handover Inspection',N'/Uniform_Handover_Inspection.aspx'),
    (N'Reusable Uniform Stock',N'/Uniform_Reusable_Stock.aspx'),
    (N'Destroyed Uniform Items',N'/Uniform_Destroyed_Items.aspx'),
    (N'Uniform Issue History',N'/Uniform_Issue_History.aspx')
    ,(N'Uniform Handover Report',N'/Uniform_Handover_Report.aspx')
) v(PageName,PageUrl)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages p WITH (UPDLOCK,HOLDLOCK)
                  WHERE p.PageUrl=v.PageUrl);

-- Carry forward only equivalent existing responsibilities. No existing grant
-- is updated or deleted, and self-service pages use the authenticated baseline.
INSERT dbo.UserPagePermissions
(NIC_Number,PageUrl,AllowAccess,AllowActions,CreatedBy,CreatedDate)
SELECT DISTINCT p.NIC_Number,v.NewPage,1,v.NewActions,N'Uniform migration',GETDATE()
FROM dbo.UserPagePermissions p
JOIN (VALUES
    (N'/DivisionalOfficerApproval.aspx',N'/Uniform_Handover_Approval.aspx',1),
    (N'/Uniform_Issue.aspx',N'/Uniform_Handover_Inspection.aspx',1),
    (N'/Uniform_Stock_View.aspx',N'/Uniform_Reusable_Stock.aspx',0),
    (N'/Uniform_Stock_View.aspx',N'/Uniform_Destroyed_Items.aspx',0),
    (N'/Uniform_Stock_View.aspx',N'/Uniform_Issue_History.aspx',0),
    (N'/Uniform_Stock_View.aspx',N'/Uniform_Handover_Report.aspx',0)
) v(ExistingPage,NewPage,NewActions) ON v.ExistingPage=p.PageUrl
WHERE p.AllowAccess=1 AND (v.NewActions=0 OR p.AllowActions=1)
AND NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions existing WITH (UPDLOCK,HOLDLOCK)
                WHERE existing.NIC_Number=p.NIC_Number AND existing.PageUrl=v.NewPage);
COMMIT TRANSACTION;
