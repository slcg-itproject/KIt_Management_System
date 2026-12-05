-- Run in CG_Dashboard after publishing Bar Stock Authorization pages.
-- Existing user permissions and historical nomination/audit rows are retained.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl='/Officer_Bar_Stock_Authorization.aspx')
    INSERT dbo.ApplicationPages(PageName,PageUrl,ModuleName,IsActive)
    VALUES('Stock Authorization (Officers)','/Officer_Bar_Stock_Authorization.aspx','Bar Management System',1);
ELSE
    UPDATE dbo.ApplicationPages SET PageName='Stock Authorization (Officers)',
        ModuleName='Bar Management System',IsActive=1
    WHERE PageUrl='/Officer_Bar_Stock_Authorization.aspx';

UPDATE dbo.ApplicationPages SET IsActive=0
WHERE PageUrl IN ('/Senior_Sailors_Bar_Stock_Authorization.aspx',
                  '/Stock_Authorization_Dashboard.aspx');

COMMIT TRANSACTION;
