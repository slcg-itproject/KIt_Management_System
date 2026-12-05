-- Grant_SystemAdmin_To_882403211v.sql
-- Safely assign SystemAdministrator role and broad permissions to user with NIC '882403211v'
-- Run this script against the CG_Dashboard database in SSMS.
SET NOCOUNT ON;

DECLARE @NIC NVARCHAR(50) = '882403211v';
DECLARE @login NVARCHAR(200);
DECLARE @roleID INT;

-- Try to find Login_ID in Member_Sign_Up
SELECT TOP 1 @login = Login_ID FROM Member_Sign_Up WHERE NIC_Number = @NIC;

-- Fallback: try Admin_Table
IF @login IS NULL
BEGIN
    SELECT TOP 1 @login = Login_ID FROM Admin_Table WHERE NIC_Number = @NIC;
END

IF @login IS NULL
BEGIN
    PRINT 'No Login_ID found for NIC ' + @NIC + '. Please ensure the user exists in Member_Sign_Up or Admin_Table.';
    RETURN;
END

-- Ensure SystemAdministrator role exists
SELECT TOP 1 @roleID = RoleID FROM dbo.Roles WHERE RoleName = 'SystemAdministrator';
IF @roleID IS NULL
BEGIN
    INSERT INTO dbo.Roles (RoleName) VALUES ('SystemAdministrator');
    SELECT @roleID = SCOPE_IDENTITY();
END

-- Assign the role to the user (non-destructive)
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoles WHERE LoginID = @login AND RoleID = @roleID AND IsActive = 1)
BEGIN
    INSERT INTO dbo.UserRoles (LoginID, RoleID, IsActive, CreatedBy, CreatedDate)
    VALUES (@login, @roleID, 1, 'system', GETDATE());
    PRINT 'Assigned SystemAdministrator role to ' + @login;
END
ELSE
BEGIN
    PRINT 'User already has active SystemAdministrator role.';
END

-- Ensure PERM_MANAGE exists for the role
IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE RoleID = @roleID AND PermissionKey = 'PERM_MANAGE')
BEGIN
    INSERT INTO dbo.RolePermissions (RoleID, PermissionKey, IsActive, CreatedDate)
    VALUES (@roleID, 'PERM_MANAGE', 1, GETDATE());
    PRINT 'Granted PERM_MANAGE to SystemAdministrator role.';
END

-- Grant explicit broad permissions to the user for common actions on registered pages
-- This inserts PermissionKey entries of form PageUrl:ACTION (e.g. /Member_Management.aspx:VIEW)
DECLARE @action NVARCHAR(50);
DECLARE @pageUrl NVARCHAR(300);
DECLARE page_cursor CURSOR LOCAL FAST_FORWARD FOR
SELECT PageUrl FROM dbo.ApplicationPages WHERE IsActive = 1;

OPEN page_cursor;
FETCH NEXT FROM page_cursor INTO @pageUrl;
WHILE @@FETCH_STATUS = 0
BEGIN
    -- Common actions
    DECLARE @actions TABLE (a NVARCHAR(50));
    INSERT INTO @actions (a) VALUES ('VIEW'),('CREATE'),('EDIT'),('DELETE'),('APPROVE'),('EXPORT');

    DECLARE action_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT a FROM @actions;
    OPEN action_cursor;
    FETCH NEXT FROM action_cursor INTO @action;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @pkey NVARCHAR(400) = UPPER(@pageUrl + ':' + @action);
        IF NOT EXISTS (SELECT 1 FROM dbo.UserPermissions WHERE LoginID = @login AND PermissionKey = @pkey)
        BEGIN
            INSERT INTO dbo.UserPermissions (LoginID, PermissionKey, IsGranted, GrantedBy, GrantedDate)
            VALUES (@login, @pkey, 1, 'system', GETDATE());
        END
        FETCH NEXT FROM action_cursor INTO @action;
    END
    CLOSE action_cursor;
    DEALLOCATE action_cursor;

    FETCH NEXT FROM page_cursor INTO @pageUrl;
END
CLOSE page_cursor;
DEALLOCATE page_cursor;

PRINT 'Inserted explicit page:action permissions for user ' + @login + '.';

-- Insert a catch-all audit record
INSERT INTO dbo.PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, OldValue, NewValue, PerformedBy)
VALUES (@login, 'GrantAll', 'Assigned SystemAdministrator and page:action grants', NULL, 'SystemAdministrator+ALL_PAGE_ACTIONS', 'system');

PRINT 'Completed granting SystemAdministrator and broad permissions to user with NIC ' + @NIC + '.';
