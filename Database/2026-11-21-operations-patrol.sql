SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.OperationsPatrol', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsPatrol (
            PatrolID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsPatrol PRIMARY KEY,
            PatrolType nvarchar(40) NOT NULL,
            Region nvarchar(20) NOT NULL,
            Station nvarchar(100) NULL,
            StartDateTime datetime2(0) NOT NULL,
            EndDateTime datetime2(0) NULL,
            LocationFrom nvarchar(200) NOT NULL,
            LocationTo nvarchar(200) NULL,
            Officers int NOT NULL CONSTRAINT DF_OperationsPatrol_Officers DEFAULT (0),
            SeniorSailors int NOT NULL CONSTRAINT DF_OperationsPatrol_Senior DEFAULT (0),
            JuniorSailors int NOT NULL CONSTRAINT DF_OperationsPatrol_Junior DEFAULT (0),
            Remarks nvarchar(1000) NULL,
            Status nvarchar(20) NOT NULL CONSTRAINT DF_OperationsPatrol_Status DEFAULT (N'Active'),
            CreatedBy nvarchar(50) NOT NULL,
            CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_OperationsPatrol_CreatedAt DEFAULT (SYSUTCDATETIME()),
            UpdatedBy nvarchar(50) NULL,
            UpdatedAt datetime2(0) NULL,
            CONSTRAINT CK_OperationsPatrol_Time CHECK (EndDateTime IS NULL OR EndDateTime >= StartDateTime),
            CONSTRAINT CK_OperationsPatrol_Count CHECK (Officers >= 0 AND SeniorSailors >= 0 AND JuniorSailors >= 0),
            CONSTRAINT CK_OperationsPatrol_Status CHECK (Status IN (N'Active',N'Closed',N'Cancelled'))
        );
    END;

    IF OBJECT_ID(N'dbo.OperationsPatrolPersonnel', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsPatrolPersonnel (
            AssignmentID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsPatrolPersonnel PRIMARY KEY,
            PatrolID int NOT NULL,
            OfficialNumber nvarchar(30) NOT NULL,
            DutyRole nvarchar(100) NULL,
            CONSTRAINT FK_OperationsPatrolPersonnel_Patrol FOREIGN KEY (PatrolID)
                REFERENCES dbo.OperationsPatrol(PatrolID),
            CONSTRAINT UQ_OperationsPatrolPersonnel_PatrolOfficer UNIQUE (PatrolID, OfficialNumber)
        );
    END;

    IF OBJECT_ID(N'dbo.OperationsPatrolAudit', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsPatrolAudit (
            AuditID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsPatrolAudit PRIMARY KEY,
            PatrolID int NOT NULL,
            ActionName nvarchar(20) NOT NULL,
            ActionBy nvarchar(50) NOT NULL,
            ActionAt datetime2(0) NOT NULL CONSTRAINT DF_OperationsPatrolAudit_At DEFAULT (SYSUTCDATETIME()),
            Details nvarchar(1000) NULL,
            CONSTRAINT FK_OperationsPatrolAudit_Patrol FOREIGN KEY (PatrolID)
                REFERENCES dbo.OperationsPatrol(PatrolID)
        );
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.OperationsPatrol') AND name = N'IX_OperationsPatrol_StartRegion')
        CREATE INDEX IX_OperationsPatrol_StartRegion ON dbo.OperationsPatrol (StartDateTime DESC, Region) INCLUDE (PatrolType, Status);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.OperationsPatrol') AND name = N'IX_OperationsPatrol_Status')
        CREATE INDEX IX_OperationsPatrol_Status ON dbo.OperationsPatrol (Status, StartDateTime DESC);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.OperationsPatrolAudit') AND name = N'IX_OperationsPatrolAudit_Patrol')
        CREATE INDEX IX_OperationsPatrolAudit_Patrol ON dbo.OperationsPatrolAudit (PatrolID, ActionAt DESC);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
