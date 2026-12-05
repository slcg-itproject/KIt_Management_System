-- ==============================================================================
-- REVIEWABLE DATABASE CLEANUP SCRIPT (NOT EXECUTED AUTOMATICALLY)
-- Purpose: Remove Senior Sailors' Bar & all non-Bar / non-Login / non-Signup
--          tables, views, and stored procedures while preserving:
--            * [OfficersBarDB] (Bar Management System)
--            * [SLCG_HRMS].[dbo].[SLCG_Person] (read-only member lookup)
--            * [CG_Dashboard] User Login, User Registration & RBAC tables:
--                Member_Sign_Up, Admin_Table, ApplicationPages,
--                ApplicationActions, UserPagePermissions, UserPermissions,
--                UserRoles, Roles, RolePermissions, Permissions,
--                PermissionAuditLog, Stock_Authorizing_Officers,
--                Stock_Authorizing_Officer_Audit, usp_UpsertUserPagePermission
--
-- IMPORTANT:
--   1. TAKE A FULL DATABASE BACKUP of [CG_Dashboard] and [SeniorSailorsBarDB]
--      before running this script.
--   2. Review every section carefully in SSMS before executing.
-- ==============================================================================

USE [CG_Dashboard];
GO

SET XACT_ABORT ON;
GO

-- ==============================================================================
-- 1. CLEAN RBAC METADATA (Remove Senior Sailors' Bar & non-Bar page entries)
-- ==============================================================================
BEGIN TRANSACTION;

DELETE FROM dbo.UserPagePermissions
WHERE PageUrl LIKE '%bar=SeniorSailors%'
   OR PageUrl LIKE '%Senior_Sailors_Bar_Stock_Authorization%'
   OR PageUrl NOT IN (
       '/Home.aspx',
       '/PersonalProfile.aspx',
       '/Member_Management.aspx',
       '/Permission_Management.aspx',
       '/Officers_Bar_Quick_Access.aspx',
       '/Officer_Bar_Stock_Authorization.aspx',
       '/Stock_Authorization_Management.aspx',
       '/Stock_Authorization_Dashboard.aspx',
       '/Bar_POS_Sales.aspx?bar=Officers',
       '/Bar_Item_Management.aspx?bar=Officers',
       '/Bar_Purchase_Management.aspx?bar=Officers',
       '/Bar_Purchase_Approval.aspx?bar=Officers',
       '/Bar_Settlement_Recovery.aspx?bar=Officers',
       '/Bar_Reports.aspx?bar=Officers'
   );

DELETE FROM dbo.ApplicationActions
WHERE PageUrl LIKE '%bar=SeniorSailors%'
   OR PageUrl LIKE '%Senior_Sailors_Bar_Stock_Authorization%'
   OR PageUrl NOT IN (
       '/Home.aspx',
       '/PersonalProfile.aspx',
       '/Member_Management.aspx',
       '/Permission_Management.aspx',
       '/Officers_Bar_Quick_Access.aspx',
       '/Officer_Bar_Stock_Authorization.aspx',
       '/Stock_Authorization_Management.aspx',
       '/Stock_Authorization_Dashboard.aspx',
       '/Bar_POS_Sales.aspx?bar=Officers',
       '/Bar_Item_Management.aspx?bar=Officers',
       '/Bar_Purchase_Management.aspx?bar=Officers',
       '/Bar_Purchase_Approval.aspx?bar=Officers',
       '/Bar_Settlement_Recovery.aspx?bar=Officers',
       '/Bar_Reports.aspx?bar=Officers'
   );

DELETE FROM dbo.ApplicationPages
WHERE PageUrl LIKE '%bar=SeniorSailors%'
   OR PageUrl LIKE '%Senior_Sailors_Bar_Stock_Authorization%'
   OR PageUrl NOT IN (
       '/Home.aspx',
       '/PersonalProfile.aspx',
       '/Member_Management.aspx',
       '/Permission_Management.aspx',
       '/Officers_Bar_Quick_Access.aspx',
       '/Officer_Bar_Stock_Authorization.aspx',
       '/Stock_Authorization_Management.aspx',
       '/Stock_Authorization_Dashboard.aspx',
       '/Bar_POS_Sales.aspx?bar=Officers',
       '/Bar_Item_Management.aspx?bar=Officers',
       '/Bar_Purchase_Management.aspx?bar=Officers',
       '/Bar_Purchase_Approval.aspx?bar=Officers',
       '/Bar_Settlement_Recovery.aspx?bar=Officers',
       '/Bar_Reports.aspx?bar=Officers'
   );

COMMIT TRANSACTION;
GO

-- ==============================================================================
-- 2. DROP UNUSED STORED PROCEDURES (SPs) IN [CG_Dashboard]
--    (Preserves dbo.usp_UpsertUserPagePermission used by RBAC / Permissions)
-- ==============================================================================
IF OBJECT_ID('dbo.sp_UpdateIdentityCardApproval', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_UpdateIdentityCardApproval;
IF OBJECT_ID('dbo.sp_AuthorizeStockEntry', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AuthorizeStockEntry;
IF OBJECT_ID('dbo.sp_DeductStockFIFO', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_DeductStockFIFO;
IF OBJECT_ID('dbo.sp_GenerateReferenceNumber', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GenerateReferenceNumber;
IF OBJECT_ID('dbo.sp_GetStockSummary', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetStockSummary;
GO

-- ==============================================================================
-- 3. DROP UNUSED VIEWS IN [CG_Dashboard]
-- ==============================================================================
IF OBJECT_ID('dbo.VW_Last_IN_OUT_Record', 'V') IS NOT NULL DROP VIEW dbo.VW_Last_IN_OUT_Record;
GO

-- ==============================================================================
-- 4. DROP UNUSED MODULE TABLES IN [CG_Dashboard] (Child-to-parent order)
--    DOES NOT TOUCH: Member_Sign_Up, Admin_Table, RBAC tables, or Bar Auth tables.
-- ==============================================================================
-- Uniform & Handover tables
IF OBJECT_ID('dbo.Uniform_Handover_Details', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Handover_Details;
IF OBJECT_ID('dbo.Uniform_Handover_Inspection', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Handover_Inspection;
IF OBJECT_ID('dbo.Uniform_Handover_Approval', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Handover_Approval;
IF OBJECT_ID('dbo.Uniform_Handover_Audit_Log', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Handover_Audit_Log;
IF OBJECT_ID('dbo.Uniform_Handover_Master', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Handover_Master;
IF OBJECT_ID('dbo.Uniform_Reusable_Stock_Transactions', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Reusable_Stock_Transactions;
IF OBJECT_ID('dbo.Uniform_Reusable_Eligibility', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Reusable_Eligibility;
IF OBJECT_ID('dbo.Uniform_Reusable_Stock', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Reusable_Stock;
IF OBJECT_ID('dbo.Uniform_Stock_Source_Issue_Details', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Stock_Source_Issue_Details;
IF OBJECT_ID('dbo.Uniform_Destroyed_Items', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Destroyed_Items;
IF OBJECT_ID('dbo.Uniform_Issue_Items', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Issue_Items;
IF OBJECT_ID('dbo.Uniform_Issue', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Issue;
IF OBJECT_ID('dbo.Uniform_Request_Items', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Request_Items;
IF OBJECT_ID('dbo.Uniform_Request', 'U') IS NOT NULL DROP TABLE dbo.Uniform_Request;
IF OBJECT_ID('dbo.UniformSizeStockMapping', 'U') IS NOT NULL DROP TABLE dbo.UniformSizeStockMapping;
IF OBJECT_ID('dbo.Personal_Uniform_Size', 'U') IS NOT NULL DROP TABLE dbo.Personal_Uniform_Size;
IF OBJECT_ID('dbo.Staging_Stock_Items', 'U') IS NOT NULL DROP TABLE dbo.Staging_Stock_Items;
IF OBJECT_ID('dbo.Staging_Stock_Entry', 'U') IS NOT NULL DROP TABLE dbo.Staging_Stock_Entry;
IF OBJECT_ID('dbo.UniformSizes', 'U') IS NOT NULL DROP TABLE dbo.UniformSizes;
IF OBJECT_ID('dbo.UniformKitGroups', 'U') IS NOT NULL DROP TABLE dbo.UniformKitGroups;
IF OBJECT_ID('dbo.AuthorizationPersonnel', 'U') IS NOT NULL DROP TABLE dbo.AuthorizationPersonnel;
IF OBJECT_ID('dbo.Stock', 'U') IS NOT NULL DROP TABLE dbo.Stock;

-- IT Equipment tables
IF OBJECT_ID('dbo.ITEquipmentMovement', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentMovement;
IF OBJECT_ID('dbo.ITEquipmentRepair', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentRepair;
IF OBJECT_ID('dbo.ITEquipmentAudit', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentAudit;
IF OBJECT_ID('dbo.ITEquipmentImportIssue', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentImportIssue;
IF OBJECT_ID('dbo.ITEquipmentLegacyRow', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentLegacyRow;
IF OBJECT_ID('dbo.ITEquipmentLegacyStage', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentLegacyStage;
IF OBJECT_ID('dbo.ITEquipmentAsset', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentAsset;
IF OBJECT_ID('dbo.ITEquipmentImportBatch', 'U') IS NOT NULL DROP TABLE dbo.ITEquipmentImportBatch;

-- Internal Audit & Document tables
IF OBJECT_ID('dbo.IA_DocumentAuditLog', 'U') IS NOT NULL DROP TABLE dbo.IA_DocumentAuditLog;
IF OBJECT_ID('dbo.IA_Documents', 'U') IS NOT NULL DROP TABLE dbo.IA_Documents;
IF OBJECT_ID('dbo.IA_DocumentCategories', 'U') IS NOT NULL DROP TABLE dbo.IA_DocumentCategories;
IF OBJECT_ID('dbo.BookReferences', 'U') IS NOT NULL DROP TABLE dbo.BookReferences;

-- Operations / Patrol / Fleet / Courts / Training / Weather / Whale Watching tables
IF OBJECT_ID('dbo.OperationsPatrolAudit', 'U') IS NOT NULL DROP TABLE dbo.OperationsPatrolAudit;
IF OBJECT_ID('dbo.OperationsPatrolPersonnel', 'U') IS NOT NULL DROP TABLE dbo.OperationsPatrolPersonnel;
IF OBJECT_ID('dbo.OperationsPatrol', 'U') IS NOT NULL DROP TABLE dbo.OperationsPatrol;
IF OBJECT_ID('dbo.OperationsAssetMaintenance', 'U') IS NOT NULL DROP TABLE dbo.OperationsAssetMaintenance;
IF OBJECT_ID('dbo.OperationsAssetAudit', 'U') IS NOT NULL DROP TABLE dbo.OperationsAssetAudit;
IF OBJECT_ID('dbo.OperationsDrone', 'U') IS NOT NULL DROP TABLE dbo.OperationsDrone;
IF OBJECT_ID('dbo.OperationsVehicle', 'U') IS NOT NULL DROP TABLE dbo.OperationsVehicle;
IF OBJECT_ID('dbo.CG_Deployment', 'U') IS NOT NULL DROP TABLE dbo.CG_Deployment;
IF OBJECT_ID('dbo.Ship_Craft', 'U') IS NOT NULL DROP TABLE dbo.Ship_Craft;
IF OBJECT_ID('dbo.Leisure_Yacht_movement', 'U') IS NOT NULL DROP TABLE dbo.Leisure_Yacht_movement;
IF OBJECT_ID('dbo.Whele_Watching_Duty', 'U') IS NOT NULL DROP TABLE dbo.Whele_Watching_Duty;
IF OBJECT_ID('dbo.Whele_Watching_Kalpitiya', 'U') IS NOT NULL DROP TABLE dbo.Whele_Watching_Kalpitiya;
IF OBJECT_ID('dbo.Whele_Watching_Mirissa', 'U') IS NOT NULL DROP TABLE dbo.Whele_Watching_Mirissa;
IF OBJECT_ID('dbo.Drone_Operation', 'U') IS NOT NULL DROP TABLE dbo.Drone_Operation;
IF OBJECT_ID('dbo.Distress_SAR', 'U') IS NOT NULL DROP TABLE dbo.Distress_SAR;
IF OBJECT_ID('dbo.Suspicious_Arrested_Boat', 'U') IS NOT NULL DROP TABLE dbo.Suspicious_Arrested_Boat;
IF OBJECT_ID('dbo.Fishing_Vessels_IN_Custody', 'U') IS NOT NULL DROP TABLE dbo.Fishing_Vessels_IN_Custody;
IF OBJECT_ID('dbo.Arrested_Location', 'U') IS NOT NULL DROP TABLE dbo.Arrested_Location;
IF OBJECT_ID('dbo.Long_Distance_Vehicle_Movement', 'U') IS NOT NULL DROP TABLE dbo.Long_Distance_Vehicle_Movement;
IF OBJECT_ID('dbo.Weather_forecast', 'U') IS NOT NULL DROP TABLE dbo.Weather_forecast;
IF OBJECT_ID('dbo.Court_Details', 'U') IS NOT NULL DROP TABLE dbo.Court_Details;
IF OBJECT_ID('dbo.IN_OUT', 'U') IS NOT NULL DROP TABLE dbo.IN_OUT;
IF OBJECT_ID('dbo.Course_Enrollment', 'U') IS NOT NULL DROP TABLE dbo.Course_Enrollment;
IF OBJECT_ID('dbo.Course_Register', 'U') IS NOT NULL DROP TABLE dbo.Course_Register;
IF OBJECT_ID('dbo.Conference_Enrollment', 'U') IS NOT NULL DROP TABLE dbo.Conference_Enrollment;
IF OBJECT_ID('dbo.Conference', 'U') IS NOT NULL DROP TABLE dbo.Conference;
IF OBJECT_ID('dbo.Ongoing_Training', 'U') IS NOT NULL DROP TABLE dbo.Ongoing_Training;
IF OBJECT_ID('dbo.Local_Traning_Course', 'U') IS NOT NULL DROP TABLE dbo.Local_Traning_Course;

-- Utility Bills (Electricity, Water, Telecom)
IF OBJECT_ID('dbo.Electricity_Conformation', 'U') IS NOT NULL DROP TABLE dbo.Electricity_Conformation;
IF OBJECT_ID('dbo.Electricity_Forward', 'U') IS NOT NULL DROP TABLE dbo.Electricity_Forward;
IF OBJECT_ID('dbo.SLCG_Electricity_Masterbill', 'U') IS NOT NULL DROP TABLE dbo.SLCG_Electricity_Masterbill;
IF OBJECT_ID('dbo.SLCG_Electricity_Accounts', 'U') IS NOT NULL DROP TABLE dbo.SLCG_Electricity_Accounts;
IF OBJECT_ID('dbo.Water_Conformation', 'U') IS NOT NULL DROP TABLE dbo.Water_Conformation;
IF OBJECT_ID('dbo.Water_Forward', 'U') IS NOT NULL DROP TABLE dbo.Water_Forward;
IF OBJECT_ID('dbo.SLCG_Water_Masterbill', 'U') IS NOT NULL DROP TABLE dbo.SLCG_Water_Masterbill;
IF OBJECT_ID('dbo.SLCG_Water_Accounts', 'U') IS NOT NULL DROP TABLE dbo.SLCG_Water_Accounts;
IF OBJECT_ID('dbo.Telecommunication_Conformation', 'U') IS NOT NULL DROP TABLE dbo.Telecommunication_Conformation;
IF OBJECT_ID('dbo.Telecommunication_Forward', 'U') IS NOT NULL DROP TABLE dbo.Telecommunication_Forward;
IF OBJECT_ID('dbo.SLCG_Telecommunication_Masterbill', 'U') IS NOT NULL DROP TABLE dbo.SLCG_Telecommunication_Masterbill;
IF OBJECT_ID('dbo.SLCG_Telecommunication_Accounts', 'U') IS NOT NULL DROP TABLE dbo.SLCG_Telecommunication_Accounts;

-- ID Card, General Admin & Legacy Inbox tables
IF OBJECT_ID('dbo.IDCard_Issuance', 'U') IS NOT NULL DROP TABLE dbo.IDCard_Issuance;
IF OBJECT_ID('dbo.IDCard_Media_Audit', 'U') IS NOT NULL DROP TABLE dbo.IDCard_Media_Audit;
IF OBJECT_ID('dbo.IDCard_Media_Upload', 'U') IS NOT NULL DROP TABLE dbo.IDCard_Media_Upload;
IF OBJECT_ID('dbo.CG_IdentityCard', 'U') IS NOT NULL DROP TABLE dbo.CG_IdentityCard;
IF OBJECT_ID('dbo.CG_AuthorizationWorkflow', 'U') IS NOT NULL DROP TABLE dbo.CG_AuthorizationWorkflow;
IF OBJECT_ID('dbo.AdminMeeting', 'U') IS NOT NULL DROP TABLE dbo.AdminMeeting;
IF OBJECT_ID('dbo.DG_Memo', 'U') IS NOT NULL DROP TABLE dbo.DG_Memo;
IF OBJECT_ID('dbo.CG', 'U') IS NOT NULL DROP TABLE dbo.CG;
IF OBJECT_ID('dbo.PersonnelDetails', 'U') IS NOT NULL DROP TABLE dbo.PersonnelDetails;
IF OBJECT_ID('dbo.AuditLog', 'U') IS NOT NULL DROP TABLE dbo.AuditLog;
IF OBJECT_ID('dbo.INBOX', 'U') IS NOT NULL DROP TABLE dbo.INBOX;
GO

-- ==============================================================================
-- 5. OPTIONAL: DROP [SeniorSailorsBarDB] DATABASE
--    Uncomment ONLY after verifying you have a full backup and no longer need
--    any historical Senior Sailors' Bar records.
-- ==============================================================================
/*
USE master;
GO
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'SeniorSailorsBarDB')
BEGIN
    ALTER DATABASE [SeniorSailorsBarDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [SeniorSailorsBarDB];
    PRINT 'Dropped [SeniorSailorsBarDB].';
END
GO
*/
