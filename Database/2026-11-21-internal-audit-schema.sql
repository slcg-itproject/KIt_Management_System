SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Document Categories Table
    IF OBJECT_ID(N'dbo.IA_DocumentCategories', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.IA_DocumentCategories (
            CategoryID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_IA_DocumentCategories PRIMARY KEY,
            CategoryCode nvarchar(50) NOT NULL CONSTRAINT UQ_IA_DocumentCategories_Code UNIQUE,
            CategoryName nvarchar(150) NOT NULL,
            ParentCategoryID int NULL,
            VisibilityType nvarchar(20) NOT NULL CONSTRAINT CK_IA_DocumentCategories_Vis CHECK (VisibilityType IN (N'PUBLIC', N'RESTRICTED')),
            PageUrl nvarchar(300) NULL,
            Description nvarchar(500) NULL,
            DisplayOrder int NOT NULL CONSTRAINT DF_IA_DocumentCategories_Order DEFAULT (1),
            IsActive bit NOT NULL CONSTRAINT DF_IA_DocumentCategories_Active DEFAULT (1),
            CreatedDate datetime2(0) NOT NULL CONSTRAINT DF_IA_DocumentCategories_Created DEFAULT (SYSUTCDATETIME()),
            CreatedBy nvarchar(50) NOT NULL CONSTRAINT DF_IA_DocumentCategories_CreatedBy DEFAULT (N'SYSTEM'),
            CONSTRAINT FK_IA_DocumentCategories_Parent FOREIGN KEY (ParentCategoryID) REFERENCES dbo.IA_DocumentCategories(CategoryID)
        );
    END;

    -- 2. Document Metadata Table
    IF OBJECT_ID(N'dbo.IA_Documents', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.IA_Documents (
            DocumentID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_IA_Documents PRIMARY KEY,
            CategoryID int NOT NULL CONSTRAINT FK_IA_Documents_Category FOREIGN KEY REFERENCES dbo.IA_DocumentCategories(CategoryID),
            DocumentTitle nvarchar(300) NOT NULL,
            DocumentReferenceNo nvarchar(150) NULL,
            DocumentDescription nvarchar(1500) NULL,
            DocumentYear int NOT NULL,
            DocumentDate date NOT NULL,
            UploadedFileName nvarchar(260) NOT NULL,
            StoredFileName nvarchar(260) NOT NULL,
            FilePath nvarchar(500) NOT NULL,
            FileExtension nvarchar(20) NOT NULL,
            FileSize bigint NOT NULL,
            UploadedDate datetime2(0) NOT NULL CONSTRAINT DF_IA_Documents_UploadedDate DEFAULT (SYSUTCDATETIME()),
            UploadedBy nvarchar(50) NOT NULL,
            LastUpdatedDate datetime2(0) NULL,
            LastUpdatedBy nvarchar(50) NULL,
            IsActive bit NOT NULL CONSTRAINT DF_IA_Documents_IsActive DEFAULT (1)
        );
    END;

    -- 3. Audit Log Table
    IF OBJECT_ID(N'dbo.IA_DocumentAuditLog', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.IA_DocumentAuditLog (
            LogID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_IA_DocumentAuditLog PRIMARY KEY,
            DocumentID bigint NOT NULL CONSTRAINT FK_IA_DocumentAuditLog_Doc FOREIGN KEY REFERENCES dbo.IA_Documents(DocumentID),
            ActionType nvarchar(30) NOT NULL CONSTRAINT CK_IA_Audit_Action CHECK (ActionType IN (N'UPLOAD', N'VIEW', N'DOWNLOAD', N'UPDATE', N'DELETE')),
            ActionBy nvarchar(50) NOT NULL,
            ActionDate datetime2(0) NOT NULL CONSTRAINT DF_IA_DocumentAuditLog_Date DEFAULT (SYSUTCDATETIME()),
            Remarks nvarchar(500) NULL
        );
    END;

    -- 4. Indexes
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IA_Documents') AND name=N'IX_IA_Documents_Category_Active')
        CREATE INDEX IX_IA_Documents_Category_Active ON dbo.IA_Documents (CategoryID, IsActive) INCLUDE (DocumentYear, DocumentDate, UploadedDate);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IA_Documents') AND name=N'IX_IA_Documents_Year')
        CREATE INDEX IX_IA_Documents_Year ON dbo.IA_Documents (DocumentYear, IsActive);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IA_Documents') AND name=N'IX_IA_Documents_Date')
        CREATE INDEX IX_IA_Documents_Date ON dbo.IA_Documents (DocumentDate, IsActive);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IA_Documents') AND name=N'IX_IA_Documents_UploadedDate')
        CREATE INDEX IX_IA_Documents_UploadedDate ON dbo.IA_Documents (UploadedDate DESC);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IA_DocumentAuditLog') AND name=N'IX_IA_DocumentAuditLog_Doc')
        CREATE INDEX IX_IA_DocumentAuditLog_Doc ON dbo.IA_DocumentAuditLog (DocumentID, ActionDate DESC);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.IA_DocumentAuditLog') AND name=N'IX_IA_DocumentAuditLog_User')
        CREATE INDEX IX_IA_DocumentAuditLog_User ON dbo.IA_DocumentAuditLog (ActionBy, ActionDate DESC);

    -- 5. Seed Parent and Standalone Categories
    MERGE dbo.IA_DocumentCategories AS target
    USING (VALUES
        (N'PUB_AUDIT_PLANS', N'Audit Plans', NULL, N'PUBLIC', N'/IA_AuditPlans.aspx', N'Annual and periodic Internal Audit Plans', 1),
        (N'PUB_CIRCULAR', N'Circular', NULL, N'PUBLIC', N'/IA_Circulars.aspx', N'Internal Audit circulars and guidelines', 2),
        (N'PUB_AUDIT_TASK', N'Audit Task', NULL, N'PUBLIC', N'/IA_AuditTasks.aspx', N'Audit task assignments and scopes', 3),
        (N'PUB_AUDIT_REPORT', N'Audit Report', NULL, N'PUBLIC', NULL, N'Parent group for public audit reports', 4),
        (N'PUB_SPECIAL_AUDIT', N'Special Audit', NULL, N'PUBLIC', N'/IA_SpecialAudit.aspx', N'Special audit notifications and general documents', 7),
        (N'PUB_AUDIT_MEETING', N'Audit Meeting', NULL, N'PUBLIC', NULL, N'Parent group for audit management committee meetings', 8),
        (N'PUB_FINDINGS', N'Findings', NULL, N'PUBLIC', N'/IA_Findings.aspx', N'General audit findings and observations', 11),
        (N'RES_SLCG_AUDIT_REPORTS', N'SLCG Audit Reports', NULL, N'RESTRICTED', N'/IA_Report_SLCG_Res.aspx', N'Restricted SLCG internal audit reports', 12),
        (N'RES_AUDIT_QUERIES_MOD', N'Audit Queries (MOD)', NULL, N'RESTRICTED', N'/IA_Queries_MOD_Res.aspx', N'Restricted Ministry of Defence audit queries and replies', 13),
        (N'RES_SPECIAL_AUDIT_REPORTS', N'Special Audit Reports', NULL, N'RESTRICTED', N'/IA_SpecialAuditReports.aspx', N'Confidential special audit reports', 14),
        (N'RES_PARLIAMENT_REPORT', N'Parliament Audit Report', NULL, N'RESTRICTED', N'/IA_ParliamentReports.aspx', N'Parliamentary committee and Auditor General audit reports', 15),
        (N'RES_QUARTERLY_RETURNS', N'Quarterly Returns', NULL, N'RESTRICTED', N'/IA_QuarterlyReturns.aspx', N'Quarterly returns submitted by Internal Audit Unit', 16),
        (N'RES_IMPORTED_LETTERS', N'Other Imported Letters', NULL, N'RESTRICTED', N'/IA_ImportedLetters.aspx', N'Restricted external and imported correspondence', 17),
        (N'RES_SPECIAL_FUNDS', N'Other Special Funds Report', NULL, N'RESTRICTED', N'/IA_SpecialFundsReports.aspx', N'Restricted reports on special funds and accounts', 18),
        (N'RES_OTHER_LETTERS', N'Other Letters', NULL, N'RESTRICTED', N'/IA_OtherLetters.aspx', N'Other restricted letters and internal communications', 19)
    ) AS source (CategoryCode, CategoryName, ParentCategoryID, VisibilityType, PageUrl, Description, DisplayOrder)
    ON target.CategoryCode = source.CategoryCode
    WHEN MATCHED THEN
        UPDATE SET 
            target.CategoryName = source.CategoryName,
            target.VisibilityType = source.VisibilityType,
            target.PageUrl = source.PageUrl,
            target.Description = source.Description,
            target.DisplayOrder = source.DisplayOrder
    WHEN NOT MATCHED THEN
        INSERT (CategoryCode, CategoryName, ParentCategoryID, VisibilityType, PageUrl, Description, DisplayOrder, CreatedBy)
        VALUES (source.CategoryCode, source.CategoryName, source.ParentCategoryID, source.VisibilityType, source.PageUrl, source.Description, source.DisplayOrder, N'SYSTEM');

    -- 6. Seed Subcategories with Parent Links
    DECLARE @pubReportId int = (SELECT CategoryID FROM dbo.IA_DocumentCategories WHERE CategoryCode = N'PUB_AUDIT_REPORT');
    DECLARE @pubMeetingId int = (SELECT CategoryID FROM dbo.IA_DocumentCategories WHERE CategoryCode = N'PUB_AUDIT_MEETING');

    MERGE dbo.IA_DocumentCategories AS target
    USING (VALUES
        (N'PUB_SLCG_AUDIT_REPORTS', N'SLCG Audit Reports', @pubReportId, N'PUBLIC', N'/IA_Report_SLCG_Pub.aspx', N'Public SLCG audit reports', 5),
        (N'PUB_AUDIT_QUERIES_MOD', N'Audit Queries (MOD)', @pubReportId, N'PUBLIC', N'/IA_Queries_MOD_Pub.aspx', N'Public MOD audit query notifications', 6),
        (N'PUB_AMC_SLCG', N'AMC Meeting (SLCG)', @pubMeetingId, N'PUBLIC', N'/IA_Meeting_SLCG.aspx', N'Audit Management Committee meeting minutes (SLCG)', 9),
        (N'PUB_AMC_MOD', N'AMC Meeting (MOD)', @pubMeetingId, N'PUBLIC', N'/IA_Meeting_MOD.aspx', N'Audit Management Committee meeting minutes (MOD)', 10)
    ) AS source (CategoryCode, CategoryName, ParentCategoryID, VisibilityType, PageUrl, Description, DisplayOrder)
    ON target.CategoryCode = source.CategoryCode
    WHEN MATCHED THEN
        UPDATE SET 
            target.CategoryName = source.CategoryName,
            target.ParentCategoryID = source.ParentCategoryID,
            target.VisibilityType = source.VisibilityType,
            target.PageUrl = source.PageUrl,
            target.Description = source.Description,
            target.DisplayOrder = source.DisplayOrder
    WHEN NOT MATCHED THEN
        INSERT (CategoryCode, CategoryName, ParentCategoryID, VisibilityType, PageUrl, Description, DisplayOrder, CreatedBy)
        VALUES (source.CategoryCode, source.CategoryName, source.ParentCategoryID, source.VisibilityType, source.PageUrl, source.Description, source.DisplayOrder, N'SYSTEM');

    -- 7. Register Application Pages for Internal Audit Unit
    DECLARE @Pages TABLE (PageUrl nvarchar(300) PRIMARY KEY, PageName nvarchar(200));
    INSERT @Pages (PageUrl, PageName) VALUES
        (N'/IA_Dashboard.aspx', N'Dashboard Access'),
        (N'/IA_DocumentList.aspx', N'Document List & Search'),
        (N'/IA_DocumentUpload.aspx', N'Document Upload & Management'),
        (N'/IA_AuditPlans.aspx', N'Audit Plans'),
        (N'/IA_Circulars.aspx', N'Circular'),
        (N'/IA_AuditTasks.aspx', N'Audit Task'),
        (N'/IA_Report_SLCG_Pub.aspx', N'SLCG Audit Reports (Public)'),
        (N'/IA_Queries_MOD_Pub.aspx', N'Audit Queries (MOD) (Public)'),
        (N'/IA_SpecialAudit.aspx', N'Special Audit'),
        (N'/IA_Meeting_SLCG.aspx', N'AMC Meeting (SLCG)'),
        (N'/IA_Meeting_MOD.aspx', N'AMC Meeting (MOD)'),
        (N'/IA_Findings.aspx', N'Findings'),
        (N'/IA_Report_SLCG_Res.aspx', N'SLCG Audit Reports (Restricted)'),
        (N'/IA_Queries_MOD_Res.aspx', N'Audit Queries (MOD) (Restricted)'),
        (N'/IA_SpecialAuditReports.aspx', N'Special Audit Reports'),
        (N'/IA_ParliamentReports.aspx', N'Parliament Audit Report'),
        (N'/IA_QuarterlyReturns.aspx', N'Quarterly Returns'),
        (N'/IA_ImportedLetters.aspx', N'Other Imported Letters'),
        (N'/IA_SpecialFundsReports.aspx', N'Other Special Funds Report'),
        (N'/IA_OtherLetters.aspx', N'Other Letters');

    UPDATE existing
       SET existing.ModuleName = N'Internal Audit Unit', existing.IsActive = 1
      FROM dbo.ApplicationPages AS existing
      JOIN @Pages AS source ON source.PageUrl = existing.PageUrl;

    INSERT dbo.ApplicationPages (PageName, PageUrl, ModuleName, IsActive)
    SELECT source.PageName, source.PageUrl, N'Internal Audit Unit', 1
      FROM @Pages AS source
     WHERE NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WITH (UPDLOCK, HOLDLOCK)
                       WHERE PageUrl = source.PageUrl);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

