-- Run against the EXISTING shared user database (CGDash). Additive only:
-- does not assign roles, replace grants, copy accounts, or modify existing roles.
SET XACT_ABORT ON;
SET NOCOUNT ON;
IF OBJECT_ID('dbo.Member_Sign_Up','U') IS NULL OR OBJECT_ID('dbo.Roles','U') IS NULL
    THROW 51020, 'Run this script in the existing shared user database.', 1;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.ModuleRoleFunctionalities','U') IS NULL
    CREATE TABLE dbo.ModuleRoleFunctionalities (
        RoleFuncID int IDENTITY(1,1) PRIMARY KEY,
        RoleID int NOT NULL,
        PageUrl nvarchar(300) NOT NULL,
        PageName nvarchar(200) NOT NULL,
        AllowAccess bit NOT NULL DEFAULT 1,
        AllowActions bit NOT NULL DEFAULT 0
    );

DECLARE @Roles TABLE (RoleName nvarchar(100), Description nvarchar(300));
INSERT @Roles VALUES
    ('Bill Admin','Manage bill accounts, entries, approvals, reports and officer authority'),
    ('Bill Operator','Register accounts, enter bills and view reports'),
    ('Bill Approver','Approve or reject bill entries and view reports'),
    ('Bill Viewer','View bill dashboards and reports');
INSERT dbo.Roles(RoleName,ModuleName,Description,IsAdminRole,IsActive,CreatedDate)
SELECT r.RoleName,'Bill Management System',r.Description,0,1,GETDATE() FROM @Roles r
WHERE NOT EXISTS(SELECT 1 FROM dbo.Roles d WITH(UPDLOCK,HOLDLOCK) WHERE d.RoleName=r.RoleName);

DECLARE @Pages TABLE (PageUrl nvarchar(300), PageName nvarchar(200));
INSERT @Pages VALUES
('/Bill_Management_Quick_Access.aspx','Bill Speed Access Hub'),
('/Bill_Register.aspx','Register Bill'),('/Bill_Payment.aspx','Bill Payment'),
('/Bill_Approval.aspx','Grant Bill Approval'),
('/Bill_Analysis_Dashboard.aspx','Analysis / Dashboard'),('/Bill_Reports.aspx','Reports'),
('/Bill_Search.aspx','Search Bill'),('/Bill_Officer_Setup.aspx','Set Bill Approval Authority');

INSERT dbo.ModuleRoleFunctionalities(RoleID,PageUrl,PageName,AllowAccess,AllowActions)
SELECT r.RoleID,p.PageUrl,p.PageName,1,
    CASE WHEN r.RoleName='Bill Admin' OR
         (r.RoleName='Bill Operator' AND p.PageUrl IN('/Bill_Register.aspx','/Bill_Payment.aspx')) OR
         (r.RoleName='Bill Approver' AND p.PageUrl='/Bill_Approval.aspx') THEN 1 ELSE 0 END
FROM dbo.Roles r JOIN @Roles names ON names.RoleName=r.RoleName CROSS JOIN @Pages p
WHERE (r.RoleName='Bill Admin' OR
       p.PageUrl IN('/Bill_Management_Quick_Access.aspx','/Bill_Analysis_Dashboard.aspx','/Bill_Reports.aspx','/Bill_Search.aspx') OR
       (r.RoleName='Bill Operator' AND p.PageUrl IN('/Bill_Register.aspx','/Bill_Payment.aspx')) OR
       (r.RoleName='Bill Approver' AND p.PageUrl='/Bill_Approval.aspx'))
AND NOT EXISTS(SELECT 1 FROM dbo.ModuleRoleFunctionalities f WITH(UPDLOCK,HOLDLOCK) WHERE f.RoleID=r.RoleID AND f.PageUrl=p.PageUrl);
COMMIT;
SELECT RoleName FROM dbo.Roles WHERE RoleName IN (SELECT RoleName FROM @Roles) ORDER BY RoleName;
