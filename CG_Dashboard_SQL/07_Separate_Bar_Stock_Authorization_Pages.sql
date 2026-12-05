-- Run in CG_Dashboard after publishing the two new ASPX pages.
-- Existing user permissions and historical nomination/audit rows are retained.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl='/Officer_Bar_Stock_Authorization.aspx')
    INSERT dbo.ApplicationPages(PageName,PageUrl,ModuleName,IsActive)
    VALUES('Stock Authorization (Officers)','/Officer_Bar_Stock_Authorization.aspx','Officers'' Bar',1);
ELSE
    UPDATE dbo.ApplicationPages SET PageName='Stock Authorization (Officers)',
        ModuleName='Officers'' Bar',IsActive=1
    WHERE PageUrl='/Officer_Bar_Stock_Authorization.aspx';

IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl='/Senior_Sailors_Bar_Stock_Authorization.aspx')
    INSERT dbo.ApplicationPages(PageName,PageUrl,ModuleName,IsActive)
    VALUES('Stock Authorization (Senior Sailors)','/Senior_Sailors_Bar_Stock_Authorization.aspx','Senior Sailors'' Bar',1);
ELSE
    UPDATE dbo.ApplicationPages SET PageName='Stock Authorization (Senior Sailors)',
        ModuleName='Senior Sailors'' Bar',IsActive=1
    WHERE PageUrl='/Senior_Sailors_Bar_Stock_Authorization.aspx';

UPDATE dbo.ApplicationPages SET IsActive=0
WHERE PageUrl IN ('/Stock_Authorization_Management.aspx',
                  '/Stock_Authorization_Dashboard.aspx');

COMMIT TRANSACTION;
