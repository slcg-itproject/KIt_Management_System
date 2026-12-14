-- Additive migration; run only in BillManagementDB.
-- Allows BillManagementRuntime to delete unused master catalog items
-- (Bill_Locations, Bill_Types, Bill_SubCategories) while keeping DELETE denied
-- on transactional, registration, officer, and audit tables.
IF DB_NAME() <> N'BillManagementDB'
    THROW 51011, 'Master delete permission migration requires BillManagementDB.', 1;

REVOKE DELETE ON SCHEMA::dbo FROM BillManagementRuntime;
GRANT SELECT, INSERT, UPDATE ON SCHEMA::dbo TO BillManagementRuntime;

GRANT DELETE ON dbo.Bill_Types TO BillManagementRuntime;
GRANT DELETE ON dbo.Bill_SubCategories TO BillManagementRuntime;
GRANT DELETE ON dbo.Bill_Locations TO BillManagementRuntime;

DENY DELETE ON dbo.Bill_Registrations TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Custom_Users TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Designated_Officers TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Payment_Headers TO BillManagementRuntime;
DENY DELETE ON dbo.Bill_Payment_Items TO BillManagementRuntime;
DENY INSERT, UPDATE, DELETE ON dbo.Bill_Audit_Log TO BillManagementRuntime;
