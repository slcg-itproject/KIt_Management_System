# Operations Department implementation report

Date: 2026-11-21. Status: **COMPLETED AND VERIFIED**.

## 1. Inspection and assessment

The active web project is `CG_Dashboard/CG_Dashboard.csproj`. `Global.asax.cs`, `AccessControlService`, `PermissionManager`, `Site1.Master`, and `Permission_Management.aspx` provide the centralized permission architecture. All Operations code-behind files use the configured `CGDash` connection for operations data, with `CGHRMS` used for personnel validation. The weather page is `Wether Forecast.aspx`; its filename was preserved to avoid breaking references.

The live `CG_Dashboard` database initially had 12 Operations tables with zero rows: `Ship_Craft`, `CG_Deployment`, `Leisure_Yacht_movement`, `Whele_Watching_Mirissa`, `Whele_Watching_Kalpitiya`, `Whele_Watching_Duty`, `Drone_Operation`, `Distress_SAR`, `Suspicious_Arrested_Boat`, `Long_Distance_Vehicle_Movement`, `Weather_forecast`, and `Fishing_Vessels_IN_Custody`.

## 2. Completed Architecture & Modules

All requested operational areas are fully supported across 16 registered pages:

1. **Patrol Operations (`Operations_Patrol.aspx`)**:
   - Manages sea, foot, bike, APC, ATV, and other operational patrols.
   - Start/end timestamps, patrol types, operational regions, areas, remarks, and active/completed/cancelled lifecycle.
   - Personnel assignments by Official Number, validated against `SLCG_HRMS.dbo.SLCG_Person`.
   - Comprehensive audit logging (`OperationsPatrolAudit`).
   - Integrated search, filter, and streaming CSV export via `OperationsRecordBrowser.ascx`.

2. **Assets & Maintenance Register (`Operations_Assets.aspx`)**:
   - Master registers for Ships/Craft, Vehicles, and Drones.
   - Defect and repair maintenance tracking with cost, reported/completed dates, work performed, and open/in-progress/completed/cancelled status.
   - Full audit logging (`OperationsAssetAudit`) on all creation, updates, and maintenance status transitions.
   - Integrated dedicated search browsers for Ships, Vehicles, Drones, and Maintenance History.

3. **Operations Dashboard (`Operations_Dashboard.aspx`)**:
   - Consolidated live operational metrics across all 16 modules.
   - Live query of record counts and latest dates from database tables (no hardcoded statistics).
   - Date range filters and region filtering.
   - Dynamic permission-aware module links ("View records") leading to filtered listings.

4. **13 Improved Legacy Modules**:
   - `Add_Diployment.aspx`
   - `Drone_operation.aspx`
   - `Fishing_vessels_in_Custody.aspx`
   - `Leisure_Boats_yacht_Movement.aspx`
   - `Long_Distance_Vehicle_Movement.aspx`
   - `Ship_Craft.aspx`
   - `SLCG_Ships_Craft.aspx`
   - `Suspicious_Arrested_Boat.aspx`
   - `Vessels_On_Distress_SAR.aspx`
   - `Wether Forecast.aspx`
   - `Whale_Watching_Kalpitiya.aspx`
   - `Whale_Watching_Mirissa.aspx`
   - `Whale_Watching_monitoring.aspx`
   - Every page is equipped with `OperationsRecordBrowser.ascx` for universal field searching, keyword lookup, date filtering, 25-row server-side paging, and streaming CSV export.
   - Explicit server-side action authorization checks (`AccessControlService.HasActions()`) added to save and update handlers.
   - Parameterized SQL queries preventing SQL injection.

## 3. Database Schema & Migration Details

All migrations were executed on `CG_Dashboard` (`10.30.38.205`) and verified for strict idempotency (repeat-safe):

1. **Patrol Schema (`Database/2026-11-21-operations-patrol.sql`)**:
   - `dbo.OperationsPatrol`: Primary patrol master table with identity PK, region, status, start/end dates.
   - `dbo.OperationsPatrolPersonnel`: Personnel assignments foreign-keyed to `OperationsPatrol`, with unique constraint on `(PatrolID, OfficialNumber)`.
   - `dbo.OperationsPatrolAudit`: Audit log table.

2. **Assets & Maintenance Schema (`Database/2026-11-21-operations-assets.sql`)**:
   - `dbo.Ship_Craft`: Added `ShipCraftID` INT IDENTITY PK, `Classification`, `OfficialNumber`, `AssignedRegion`, and unique filtered index on `OfficialNumber`.
   - `dbo.OperationsVehicle`: Vehicle register with `RegistrationNumber` unique constraint, type, region, station, status.
   - `dbo.OperationsDrone`: Drone register with `SerialNumber` unique constraint, name, model, region, station, status.
   - `dbo.OperationsAssetMaintenance`: Defect and maintenance history table with polymorphic FKs to Ship, Vehicle, or Drone, status check constraint, dates, and cost validation.
   - `dbo.OperationsAssetAudit`: Audit log table for asset changes.
   - Added foreign keys and operational fields on `CG_Deployment` (`ShipCraftID`), `Long_Distance_Vehicle_Movement` (`VehicleID`, `Destination`, `Purpose`), and `Drone_Operation` (`DroneID`, `OperatorOfficialNumber`, `MissionPurpose`, `Observations`).

3. **Page Registration (`Database/2026-11-21-operations-pages.sql`)**:
   - Registered all 16 Operations pages in `dbo.ApplicationPages` classified under `ModuleName = 'Operation Department'`.

## 4. Permission Management & Access Control

1. **`Permission_Management.aspx` Updates**:
   - Added Department dropdown filter, Page Name search, URL search, and dynamic matching counter.
   - Enforced administrator authentication and action checks on viewing, saving, and classification handlers.
   - Prevented administrators from accidentally altering their own permissions.
   - Clear visual status display: No Access, Read Only, Full Access.
   - Centralized model (`Allow Access` for page viewing / navigation, `Allow Actions` for insert/update/delete/actions).
   - Super Admin and Admin role overrides preserved.

2. **Navigation Integration (`Site1.Master`)**:
   - All 16 Operations pages integrated under `OPSSubMenu` ("➤ DSO Action").
   - Anchors automatically filter based on `AccessControlService.HasAccess()`.

## 5. Verification Results

1. **MSBuild Compilation**:
   - Project: `CG_Dashboard/CG_Dashboard.csproj`
   - Result: `Build succeeded. 0 Warning(s), 0 Error(s)`.
2. **Database Idempotency**:
   - `2026-11-21-operations-assets.sql` executed twice successfully with 0 errors.
   - `2026-11-21-operations-pages.sql` executed successfully with 0 errors.
   - `2026-11-21-operations-patrol.sql` executed twice successfully with 0 errors.
3. **Database Relational Lifecycle Test**:
   - Executed live transactional verification script inserting test Ship, Vehicle, Drone, Maintenance defect record, and Asset Audit log.
   - Verified relational join `OperationsAssetMaintenance -> Ship_Craft`.
   - Rolled back transaction with zero leftover test rows.
4. **Registry Verification**:
   - Verified all 16 Operations pages active in `dbo.ApplicationPages` under `Operation Department`.
