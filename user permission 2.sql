-- Must return Login_ID and NIC_Number
SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Member_Sign_Up')
  AND name IN ('Login_ID','NIC_Number');

-- Optional fallback table
SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Admin_Table')
  AND name IN ('Login_ID','NIC_Number');

  /* ============================================================
   CG_Dashboard — Full permission system reset & re-seed
   Keeps: dbo.Member_Sign_Up (and dbo.Admin_Table if present)
   Drops & recreates: all permission-related tables
   Grants SystemAdministrator to NIC: 882403211v
   ============================================================ */

USE CG_Dashboard;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/* ------------------------------------------------------------
   STEP 0 (optional): BACKUP
   Uncomment the two lines below to take a backup first.
   Adjust the path to a folder SQL Server can write to.
------------------------------------------------------------ */
-- BACKUP DATABASE CG_Dashboard
-- TO DISK = 'C:\Backups\CG_Dashboard_before_permreset.bak'
-- WITH INIT, COMPRESSION;
-- GO

/* ------------------------------------------------------------
   STEP 1: Show current tables (informational only)
------------------------------------------------------------ */
PRINT '--- Existing tables before reset ---';
SELECT s.name AS SchemaName, t.name AS TableName
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
ORDER BY s.name, t.name;
GO

/* ------------------------------------------------------------
   STEP 2: Drop permission tables (children first, then parents)
------------------------------------------------------------ */
PRINT '--- Dropping permission tables ---';

IF OBJECT_ID('dbo.PermissionAuditLog', 'U') IS NOT NULL DROP TABLE dbo.PermissionAuditLog;
IF OBJECT_ID('dbo.UserPermissions',    'U') IS NOT NULL DROP TABLE dbo.UserPermissions;
IF OBJECT_ID('dbo.UserRoles',          'U') IS NOT NULL DROP TABLE dbo.UserRoles;
IF OBJECT_ID('dbo.RolePermissions',    'U') IS NOT NULL DROP TABLE dbo.RolePermissions;
IF OBJECT_ID('dbo.ApplicationActions', 'U') IS NOT NULL DROP TABLE dbo.ApplicationActions;
IF OBJECT_ID('dbo.ApplicationPages',   'U') IS NOT NULL DROP TABLE dbo.ApplicationPages;
IF OBJECT_ID('dbo.Roles',              'U') IS NOT NULL DROP TABLE dbo.Roles;

-- Legacy / backup copies, if any exist
IF OBJECT_ID('dbo.UserPermissions_OLD', 'U') IS NOT NULL DROP TABLE dbo.UserPermissions_OLD;
IF OBJECT_ID('dbo.UserRoles_OLD',       'U') IS NOT NULL DROP TABLE dbo.UserRoles_OLD;
IF OBJECT_ID('dbo.RolePermissions_OLD', 'U') IS NOT NULL DROP TABLE dbo.RolePermissions_OLD;
IF OBJECT_ID('dbo.ApplicationActions_OLD', 'U') IS NOT NULL DROP TABLE dbo.ApplicationActions_OLD;
IF OBJECT_ID('dbo.ApplicationPages_OLD',   'U') IS NOT NULL DROP TABLE dbo.ApplicationPages_OLD;
IF OBJECT_ID('dbo.Roles_OLD',              'U') IS NOT NULL DROP TABLE dbo.Roles_OLD;
IF OBJECT_ID('dbo.PermissionAuditLog_OLD', 'U') IS NOT NULL DROP TABLE dbo.PermissionAuditLog_OLD;

PRINT 'Permission tables dropped.';
GO

/* ------------------------------------------------------------
   STEP 3: Create fresh schema
------------------------------------------------------------ */

/* ApplicationPages */
CREATE TABLE dbo.ApplicationPages (
    PageID       INT IDENTITY(1,1) PRIMARY KEY,
    PageName     NVARCHAR(200)  NOT NULL,
    PageUrl      NVARCHAR(300)  NOT NULL UNIQUE,
    ModuleName   NVARCHAR(200)  NULL,
    Description  NVARCHAR(1000) NULL,
    IsActive     BIT            NOT NULL DEFAULT 1,
    CreatedDate  DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

/* ApplicationActions */
CREATE TABLE dbo.ApplicationActions (
    ActionID    INT IDENTITY(1,1) PRIMARY KEY,
    PageID      INT            NOT NULL,
    ActionKey   NVARCHAR(100)  NOT NULL,
    ActionName  NVARCHAR(200)  NULL,
    IsActive    BIT            NOT NULL DEFAULT 1,
    CONSTRAINT FK_AppActions_Pages FOREIGN KEY (PageID) REFERENCES dbo.ApplicationPages(PageID),
    CONSTRAINT UQ_PageAction UNIQUE (PageID, ActionKey)
);
GO

/* Roles */
CREATE TABLE dbo.Roles (
    RoleID       INT IDENTITY(1,1) PRIMARY KEY,
    RoleName     NVARCHAR(100) NOT NULL UNIQUE,
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedDate  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

/* RolePermissions */
CREATE TABLE dbo.RolePermissions (
    RolePermissionID INT IDENTITY(1,1) PRIMARY KEY,
    RoleID           INT            NOT NULL,
    PermissionKey    NVARCHAR(200)  NOT NULL,
    IsActive         BIT            NOT NULL DEFAULT 1,
    CreatedDate      DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_RolePerms_Roles FOREIGN KEY (RoleID) REFERENCES dbo.Roles(RoleID),
    CONSTRAINT UQ_Role_Permission UNIQUE (RoleID, PermissionKey)
);
GO

/* UserRoles */
CREATE TABLE dbo.UserRoles (
    UserRoleID    INT IDENTITY(1,1) PRIMARY KEY,
    LoginID       NVARCHAR(200) NOT NULL,
    RoleID        INT           NOT NULL,
    IsActive      BIT           NOT NULL DEFAULT 1,
    CreatedBy     NVARCHAR(200) NULL,
    CreatedDate   DATETIME      NOT NULL DEFAULT GETDATE(),
    ModifiedBy    NVARCHAR(200) NULL,
    ModifiedDate  DATETIME      NULL,
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleID) REFERENCES dbo.Roles(RoleID),
    CONSTRAINT UQ_UserRole UNIQUE (LoginID, RoleID)
);
GO

/* UserPermissions */
CREATE TABLE dbo.UserPermissions (
    UserPermissionID INT IDENTITY(1,1) PRIMARY KEY,
    LoginID          NVARCHAR(200) NOT NULL,
    PermissionKey    NVARCHAR(200) NOT NULL,
    IsGranted        BIT           NOT NULL DEFAULT 0,
    GrantedBy        NVARCHAR(200) NULL,
    GrantedDate      DATETIME      NULL,
    ModifiedBy       NVARCHAR(200) NULL,
    ModifiedDate     DATETIME      NULL,
    CONSTRAINT UQ_User_Permission UNIQUE (LoginID, PermissionKey)
);
GO

/* PermissionAuditLog */
CREATE TABLE dbo.PermissionAuditLog (
    AuditID           INT IDENTITY(1,1) PRIMARY KEY,
    TargetLoginID     NVARCHAR(200)  NULL,
    ActionType        NVARCHAR(50)   NULL,
    PageUrl           NVARCHAR(300)  NULL,
    PermissionDetails NVARCHAR(MAX)  NULL,
    OldValue          NVARCHAR(MAX)  NULL,
    NewValue          NVARCHAR(MAX)  NULL,
    PerformedBy       NVARCHAR(200)  NULL,
    PerformedDate     DATETIME       NOT NULL DEFAULT GETDATE(),
    Remarks           NVARCHAR(1000) NULL
);
GO

PRINT 'Permission schema created.';
GO

/* ------------------------------------------------------------
   STEP 4: Seed roles, permission key, and example pages
------------------------------------------------------------ */

/* Roles */
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'SystemAdministrator')
    INSERT INTO dbo.Roles (RoleName) VALUES ('SystemAdministrator');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'DelegatedAdministrator')
    INSERT INTO dbo.Roles (RoleName) VALUES ('DelegatedAdministrator');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Viewer')
    INSERT INTO dbo.Roles (RoleName) VALUES ('Viewer');

/* PERM_MANAGE for SystemAdministrator */
DECLARE @sysAdminID INT = (SELECT TOP 1 RoleID FROM dbo.Roles WHERE RoleName = 'SystemAdministrator');
IF @sysAdminID IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions
                   WHERE RoleID = @sysAdminID AND PermissionKey = 'PERM_MANAGE')
BEGIN
    INSERT INTO dbo.RolePermissions (RoleID, PermissionKey)
    VALUES (@sysAdminID, 'PERM_MANAGE');
END

/* Example pages */
IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Member_Management.aspx')
    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName)
    VALUES ('Member Management', '/Member_Management.aspx', 'Personnel');

IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Permission_Management.aspx')
    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName)
    VALUES ('Permission Management', '/Permission_Management.aspx', 'IT');

PRINT 'Seed data inserted.';
GO

/* ------------------------------------------------------------
   STEP 5: Grant SystemAdministrator to NIC 882403211v
------------------------------------------------------------ */
DECLARE @NIC   NVARCHAR(50)  = '882403211v';
DECLARE @login NVARCHAR(200);
DECLARE @roleID INT;

/* Find the login from Member_Sign_Up */
SELECT TOP 1 @login = Login_ID FROM dbo.Member_Sign_Up WHERE NIC_Number = @NIC;

/* Fallback: Admin_Table (only if it exists and has the same columns) */
IF @login IS NULL AND OBJECT_ID('dbo.Admin_Table','U') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.Admin_Table') AND name = 'Login_ID')
       AND EXISTS (SELECT 1 FROM sys.columns
                   WHERE object_id = OBJECT_ID('dbo.Admin_Table') AND name = 'NIC_Number')
    BEGIN
        SELECT TOP 1 @login = Login_ID FROM dbo.Admin_Table WHERE NIC_Number = @NIC;
    END
END

IF @login IS NULL
BEGIN
    PRINT 'No Login_ID found for NIC ' + @NIC +
          '. Please ensure the user exists in Member_Sign_Up (or Admin_Table).';
    RETURN;
END

PRINT 'Resolved Login_ID = ' + @login + ' for NIC ' + @NIC;

/* Ensure SystemAdministrator role exists */
SELECT TOP 1 @roleID = RoleID FROM dbo.Roles WHERE RoleName = 'SystemAdministrator';
IF @roleID IS NULL
BEGIN
    INSERT INTO dbo.Roles (RoleName) VALUES ('SystemAdministrator');
    SELECT @roleID = SCOPE_IDENTITY();
END

/* Assign role */
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoles
               WHERE LoginID = @login AND RoleID = @roleID AND IsActive = 1)
BEGIN
    INSERT INTO dbo.UserRoles (LoginID, RoleID, IsActive, CreatedBy, CreatedDate)
    VALUES (@login, @roleID, 1, 'system', GETDATE());
    PRINT 'Assigned SystemAdministrator role to ' + @login;
END
ELSE
BEGIN
    PRINT 'User already has active SystemAdministrator role.';
END

/* Ensure PERM_MANAGE on the role */
IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions
               WHERE RoleID = @roleID AND PermissionKey = 'PERM_MANAGE')
BEGIN
    INSERT INTO dbo.RolePermissions (RoleID, PermissionKey, IsActive, CreatedDate)
    VALUES (@roleID, 'PERM_MANAGE', 1, GETDATE());
    PRINT 'Granted PERM_MANAGE to SystemAdministrator role.';
END

/* Grant explicit page:action permissions */
DECLARE @action  NVARCHAR(50);
DECLARE @pageUrl NVARCHAR(300);

DECLARE page_cursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT PageUrl FROM dbo.ApplicationPages WHERE IsActive = 1;

OPEN page_cursor;
FETCH NEXT FROM page_cursor INTO @pageUrl;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @actions TABLE (a NVARCHAR(50));
    INSERT INTO @actions (a) VALUES ('VIEW'),('CREATE'),('EDIT'),('DELETE'),('APPROVE'),('EXPORT');

    DECLARE action_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT a FROM @actions;
    OPEN action_cursor;
    FETCH NEXT FROM action_cursor INTO @action;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @pkey NVARCHAR(400) = UPPER(@pageUrl + ':' + @action);
        IF NOT EXISTS (SELECT 1 FROM dbo.UserPermissions
                       WHERE LoginID = @login AND PermissionKey = @pkey)
        BEGIN
            INSERT INTO dbo.UserPermissions
                (LoginID, PermissionKey, IsGranted, GrantedBy, GrantedDate)
            VALUES
                (@login, @pkey, 1, 'system', GETDATE());
        END
        FETCH NEXT FROM action_cursor INTO @action;
    END
    CLOSE action_cursor;
    DEALLOCATE action_cursor;

    FETCH NEXT FROM page_cursor INTO @pageUrl;
END
CLOSE page_cursor;
DEALLOCATE page_cursor;

PRINT 'Inserted explicit page:action permissions for ' + @login + '.';

/* Audit record */
INSERT INTO dbo.PermissionAuditLog
    (TargetLoginID, ActionType, PermissionDetails, OldValue, NewValue, PerformedBy)
VALUES
    (@login, 'GrantAll',
     'Assigned SystemAdministrator and page:action grants',
     NULL, 'SystemAdministrator+ALL_PAGE_ACTIONS', 'system');

PRINT 'Completed granting SystemAdministrator and broad permissions to NIC ' + @NIC + '.';
GO

/* ------------------------------------------------------------
   STEP 6: Verify
------------------------------------------------------------ */
PRINT '--- Verification ---';

SELECT ur.LoginID, r.RoleName, ur.IsActive, ur.CreatedBy, ur.CreatedDate
FROM dbo.UserRoles ur
JOIN dbo.Roles r ON r.RoleID = ur.RoleID
WHERE ur.LoginID = (SELECT TOP 1 Login_ID FROM dbo.Member_Sign_Up WHERE NIC_Number = '882403211v');

SELECT COUNT(*) AS UserPermCount
FROM dbo.UserPermissions
WHERE LoginID = (SELECT TOP 1 Login_ID FROM dbo.Member_Sign_Up WHERE NIC_Number = '882403211v');

SELECT TOP 5 * FROM dbo.PermissionAuditLog ORDER BY AuditID DESC;
GO


-- Create_UserPagePermissions.sql
SET NOCOUNT ON;
GO

-- 1) Create table to store per-NIC page permissions
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserPagePermissions]') AND type = 'U')
BEGIN
    CREATE TABLE dbo.UserPagePermissions
    (
        UserPagePermissionID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number           NVARCHAR(50)  NOT NULL,
        PageUrl              NVARCHAR(260) NOT NULL,
        AllowAccess          BIT           NOT NULL CONSTRAINT DF_UPP_AllowAccess DEFAULT (0),
        AllowActions         BIT           NOT NULL CONSTRAINT DF_UPP_AllowActions DEFAULT (0),
        CreatedBy            NVARCHAR(100) NULL,
        CreatedDate          DATETIME      NOT NULL CONSTRAINT DF_UPP_CreatedDate DEFAULT (GETDATE()),
        ModifiedBy           NVARCHAR(100) NULL,
        ModifiedDate         DATETIME      NULL
    );

    ALTER TABLE dbo.UserPagePermissions
    ADD CONSTRAINT UQ_UserPagePermissions_NIC_PageUrl UNIQUE (NIC_Number, PageUrl);
END
GO

-- 2) Helpful indexes
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserPagePermissions_NIC' AND object_id = OBJECT_ID('dbo.UserPagePermissions'))
    CREATE NONCLUSTERED INDEX IX_UserPagePermissions_NIC ON dbo.UserPagePermissions(NIC_Number, PageUrl);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserPagePermissions_PageUrl' AND object_id = OBJECT_ID('dbo.UserPagePermissions'))
    CREATE NONCLUSTERED INDEX IX_UserPagePermissions_PageUrl ON dbo.UserPagePermissions(PageUrl, NIC_Number);
GO

-- 3) Upsert stored procedure (useful from other code)
IF OBJECT_ID('dbo.usp_UpsertUserPagePermission', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_UpsertUserPagePermission;
GO

CREATE PROCEDURE dbo.usp_UpsertUserPagePermission
    @NIC_Number NVARCHAR(50),
    @PageUrl NVARCHAR(260),
    @AllowAccess BIT,
    @AllowActions BIT,
    @PerformedBy NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @NIC_Number AND PageUrl = @PageUrl)
    BEGIN
        UPDATE dbo.UserPagePermissions
        SET AllowAccess = @AllowAccess,
            AllowActions = @AllowActions,
            ModifiedBy = @PerformedBy,
            ModifiedDate = GETDATE()
        WHERE NIC_Number = @NIC_Number AND PageUrl = @PageUrl;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
        VALUES (@NIC_Number, @PageUrl, @AllowAccess, @AllowActions, @PerformedBy, GETDATE());
    END
END;
GO

-- 4) Function to check page access (AllowAccess = 1)
IF OBJECT_ID('dbo.HasPageAccess', 'FN') IS NOT NULL
    DROP FUNCTION dbo.HasPageAccess;
GO

CREATE FUNCTION dbo.HasPageAccess(@NIC_Number NVARCHAR(50), @PageUrl NVARCHAR(260))
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT = 0;

    IF EXISTS (
        SELECT 1 FROM dbo.UserPagePermissions
        WHERE NIC_Number = @NIC_Number AND PageUrl = @PageUrl AND AllowAccess = 1
    )
        SET @result = 1;

    RETURN @result;
END;
GO

-- 5) Function to check action permission (requires both AllowAccess = 1 AND AllowActions = 1)
IF OBJECT_ID('dbo.HasPageActionPermission', 'FN') IS NOT NULL
    DROP FUNCTION dbo.HasPageActionPermission;
GO

CREATE FUNCTION dbo.HasPageActionPermission(@NIC_Number NVARCHAR(50), @PageUrl NVARCHAR(260))
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT = 0;

    IF EXISTS (
        SELECT 1 FROM dbo.UserPagePermissions
        WHERE NIC_Number = @NIC_Number AND PageUrl = @PageUrl AND AllowAccess = 1 AND AllowActions = 1
    )
        SET @result = 1;

    RETURN @result;
END;
GO

-- 6) Optional: example default entries (uncomment and edit if you want to seed)
-- INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy)
-- VALUES ('882403211V','/Member.aspx',1,1,'system');

-- End of script