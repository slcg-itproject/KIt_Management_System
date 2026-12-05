-- UserPermissionManagement.sql
-- Safe, non-destructive migration for CG_Dashboard permission system.
-- Run this script in the CG_Dashboard database (SSMS) as a privileged user.
SET NOCOUNT ON;

IF OBJECT_ID('dbo.ApplicationPages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApplicationPages (
        PageID INT IDENTITY(1,1) PRIMARY KEY,
        PageName NVARCHAR(200) NOT NULL,
        PageUrl NVARCHAR(300) NOT NULL UNIQUE,
        ModuleName NVARCHAR(200) NULL,
        Description NVARCHAR(1000) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.ApplicationActions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApplicationActions (
        ActionID INT IDENTITY(1,1) PRIMARY KEY,
        PageID INT NOT NULL FOREIGN KEY REFERENCES dbo.ApplicationPages(PageID),
        ActionKey NVARCHAR(100) NOT NULL,
        ActionName NVARCHAR(200) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CONSTRAINT UQ_PageAction UNIQUE(PageID, ActionKey)
    );
END

IF OBJECT_ID('dbo.Roles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles (
        RoleID INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(100) NOT NULL UNIQUE,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.RolePermissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RolePermissions (
        RolePermissionID INT IDENTITY(1,1) PRIMARY KEY,
        RoleID INT NOT NULL FOREIGN KEY REFERENCES dbo.Roles(RoleID),
        PermissionKey NVARCHAR(200) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Role_Permission UNIQUE(RoleID, PermissionKey)
    );
END

IF OBJECT_ID('dbo.UserRoles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserRoles (
        UserRoleID INT IDENTITY(1,1) PRIMARY KEY,
        LoginID NVARCHAR(200) NOT NULL,
        RoleID INT NOT NULL FOREIGN KEY REFERENCES dbo.Roles(RoleID),
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedBy NVARCHAR(200),
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        ModifiedBy NVARCHAR(200),
        ModifiedDate DATETIME NULL,
        CONSTRAINT UQ_UserRole UNIQUE(LoginID, RoleID)
    );
END

IF OBJECT_ID('dbo.UserPermissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserPermissions (
        UserPermissionID INT IDENTITY(1,1) PRIMARY KEY,
        LoginID NVARCHAR(200) NOT NULL,
        PermissionKey NVARCHAR(200) NOT NULL,
        IsGranted BIT NOT NULL DEFAULT 0,
        GrantedBy NVARCHAR(200) NULL,
        GrantedDate DATETIME NULL,
        ModifiedBy NVARCHAR(200) NULL,
        ModifiedDate DATETIME NULL,
        CONSTRAINT UQ_User_Permission UNIQUE(LoginID, PermissionKey)
    );
END

IF OBJECT_ID('dbo.PermissionAuditLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PermissionAuditLog (
        AuditID INT IDENTITY(1,1) PRIMARY KEY,
        TargetLoginID NVARCHAR(200) NULL,
        ActionType NVARCHAR(50) NULL,
        PageUrl NVARCHAR(300) NULL,
        PermissionDetails NVARCHAR(MAX) NULL,
        OldValue NVARCHAR(MAX) NULL,
        NewValue NVARCHAR(MAX) NULL,
        PerformedBy NVARCHAR(200) NULL,
        PerformedDate DATETIME NOT NULL DEFAULT GETDATE(),
        Remarks NVARCHAR(1000) NULL
    );
END

-- Seed minimal roles (non-destructive)
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'SystemAdministrator')
    INSERT INTO dbo.Roles (RoleName) VALUES ('SystemAdministrator');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'DelegatedAdministrator')
    INSERT INTO dbo.Roles (RoleName) VALUES ('DelegatedAdministrator');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Viewer')
    INSERT INTO dbo.Roles (RoleName) VALUES ('Viewer');

-- Seed management permission key for SystemAdministrator role
IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE PermissionKey = 'PERM_MANAGE')
BEGIN
    DECLARE @sysAdminID INT = (SELECT TOP 1 RoleID FROM dbo.Roles WHERE RoleName = 'SystemAdministrator');
    IF @sysAdminID IS NOT NULL
        INSERT INTO dbo.RolePermissions (RoleID, PermissionKey) VALUES (@sysAdminID, 'PERM_MANAGE');
END

-- Register a few example pages (adjust paths to your app)
IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Member_Management.aspx')
    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Member Management', '/Member_Management.aspx', 'Personnel');
IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Permission_Management.aspx')
    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Permission Management', '/Permission_Management.aspx', 'IT');

PRINT 'UserPermissionManagement: schema ensured (non-destructive).';
+    );
+END
+
+-- Seed minimal roles (non-destructive)
+IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'SystemAdministrator')
+    INSERT INTO dbo.Roles (RoleName) VALUES ('SystemAdministrator');
+IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'DelegatedAdministrator')
+    INSERT INTO dbo.Roles (RoleName) VALUES ('DelegatedAdministrator');
+IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Viewer')
+    INSERT INTO dbo.Roles (RoleName) VALUES ('Viewer');
+
+-- Seed management permission key for SystemAdministrator role
+IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE PermissionKey = 'PERM_MANAGE')
+BEGIN
+    DECLARE @sysAdminID INT = (SELECT TOP 1 RoleID FROM dbo.Roles WHERE RoleName = 'SystemAdministrator');
+    IF @sysAdminID IS NOT NULL
+        INSERT INTO dbo.RolePermissions (RoleID, PermissionKey) VALUES (@sysAdminID, 'PERM_MANAGE');
+END
+
+-- Register a few example pages (adjust paths to your app)
+IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Member_Management.aspx')
+    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Member Management', '/Member_Management.aspx', 'Personnel');
+IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Permission_Management.aspx')
+    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName) VALUES ('Permission Management', '/Permission_Management.aspx', 'IT');
+
+PRINT 'UserPermissionManagement: schema ensured (non-destructive).';
