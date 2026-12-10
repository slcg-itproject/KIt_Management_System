-- Run from CG_Dashboard_SQL using:
-- sqlcmd -S ".\SQLSERVER" -E -C -b -i 00_Create_BillManagementDB.sql
-- Creates only the dedicated bill database. Does not migrate or delete data,
-- change application connections, or modify User_DB / OfficersBarDB / HRMS.
-- Reuses the application's existing schema and seed definitions.
:On Error exit
USE [master];
GO
IF DB_ID(N'BillManagementDB') IS NULL
BEGIN
    CREATE DATABASE [BillManagementDB];
    PRINT N'Created BillManagementDB.';
END;
GO
USE [BillManagementDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'BillManagementDB'
    THROW 51000, 'Wrong target database; deployment stopped.', 1;

BEGIN TRANSACTION;

:r Bill_Management_Tables.sql

-- Index foreign keys used by account, ledger and batch queries.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Registrations') AND name = N'IX_Bill_Registrations_Location')
    CREATE INDEX IX_Bill_Registrations_Location ON dbo.Bill_Registrations(LocationID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Registrations') AND name = N'IX_Bill_Registrations_Type_SubCategory')
    CREATE INDEX IX_Bill_Registrations_Type_SubCategory ON dbo.Bill_Registrations(BillTypeID, SubCategoryID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Payment_Headers') AND name = N'IX_Bill_Payment_Headers_Status_Date')
    CREATE INDEX IX_Bill_Payment_Headers_Status_Date ON dbo.Bill_Payment_Headers(ApprovalStatus, PaymentDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Payment_Items') AND name = N'IX_Bill_Payment_Items_Batch')
    CREATE INDEX IX_Bill_Payment_Items_Batch ON dbo.Bill_Payment_Items(PaymentBatchID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Bill_Payment_Items') AND name = N'IX_Bill_Payment_Items_Registration')
    CREATE INDEX IX_Bill_Payment_Items_Registration ON dbo.Bill_Payment_Items(BillRegID);

-- A scoped role for the eventual application account. No login/user is granted
-- access here, and runtime schema changes are deliberately not permitted.
IF DATABASE_PRINCIPAL_ID(N'BillManagementRuntime') IS NULL
    CREATE ROLE [BillManagementRuntime] AUTHORIZATION [dbo];
GRANT SELECT, INSERT, UPDATE ON SCHEMA::[dbo] TO [BillManagementRuntime];

:r 01_Bill_Isolation_And_Audit.sql

IF (SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name IN
    (N'Bill_Types', N'Bill_SubCategories', N'Bill_Locations', N'Bill_Registrations',
     N'Bill_Custom_Users', N'Bill_Designated_Officers', N'Bill_Payment_Headers', N'Bill_Payment_Items')) <> 8
    THROW 51001, 'Expected eight bill tables; deployment stopped.', 1;

COMMIT TRANSACTION;
PRINT N'BillManagementDB schema and default categories are ready.';
GO
:r 00_Verify_BillManagementDB.sql
