-- Run from CG_Dashboard_SQL using:
-- sqlcmd -S ".\SQLSERVER" -E -C -b -i 00_Create_KitManagementDB.sql
-- Creates only the dedicated Kit Management database (KitManagementDB).
:On Error exit
USE [master];
GO
IF DB_ID(N'KitManagementDB') IS NULL
BEGIN
    CREATE DATABASE [KitManagementDB];
    PRINT N'Created KitManagementDB.';
END;
GO
USE [KitManagementDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'KitManagementDB'
    THROW 51000, 'Wrong target database; deployment stopped.', 1;

:r Kit_Management_Tables.sql

IF DATABASE_PRINCIPAL_ID(N'KitManagementRuntime') IS NULL
    CREATE ROLE [KitManagementRuntime] AUTHORIZATION [dbo];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[dbo] TO [KitManagementRuntime];

IF (SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name IN
    (N'Kit_Categories', N'Kit_Size_Groups', N'Kit_Sources', N'Kit_Units', N'Kit_Replacement_Rules',
     N'Kit_Personnel_Groups', N'Kit_Rank_Notes', N'Kit_Items', N'Kit_Item_Entitlements',
     N'Kit_Stock_Balances', N'Kit_Oncharge_Headers', N'Kit_Oncharge_Items', N'Kit_Stock_Ledger', N'Kit_Audit_Log')) <> 14
    THROW 51001, 'Expected fourteen kit tables; deployment stopped.', 1;

PRINT N'KitManagementDB schema and default SLCGO 202 data are ready.';
GO
:r 00_Verify_KitManagementDB.sql
