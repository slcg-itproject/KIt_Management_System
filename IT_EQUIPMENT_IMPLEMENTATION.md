# IT Equipment Management integration

## Source examination

The original `IT Equipment Management System For Many Users.accdb` was examined read only through 64-bit ACE OLEDB. The source has 13 user tables, 9 saved views, 16 saved query definitions, 18 forms, 10 reports, no standalone VBA modules or macros, and no declared user-table foreign keys. Form-embedded macros and a few VBA button handlers provide form navigation, print and record actions. The principal business key is `Department_Serial_No`; repair jobs use `Job_Number`. The source is 512,765,952 bytes. The post-inspection SHA-256 of the original is `DC14D55382F33F2B7CEDB7B8D2504A49B8154ABAA74E51EE8496496669B4F809`.

| Access table | Rows | SQL destination / treatment |
|---|---:|---|
| Desktop_Register | 221 | ITEquipmentAsset (Desktop); complete source XML in ITEquipmentLegacyRow |
| Laptop_Register | 26 | ITEquipmentAsset (Laptop); source XML |
| M_Media_Projector_Register | 14 | ITEquipmentAsset (Multimedia Projector); source XML |
| Monitor_Register | 50 | ITEquipmentAsset (Monitor); source XML |
| Printer_Register | 151 | ITEquipmentAsset (Printer); source XML |
| Scaner_Register | 10 | ITEquipmentAsset (Scanner); source XML |
| Tab_Register | 31 | ITEquipmentAsset (Tablet); source XML |
| UPS_Register | 85 | ITEquipmentAsset (UPS); source XML |
| Ladger_Page | 587 | Current location/person/status in ITEquipmentAsset, initial `Legacy assignment` snapshot in ITEquipmentMovement; source XML |
| Repair_Job_Master | 467 | ITEquipmentRepair keyed by `Job_Number`; source XML |
| Repair_Invoice_Page | 469 | Invoice XML associated with repair where a job matches; all source rows archived |
| Repair_Out_Side | 89 | Outside repair reference, supplier and estimate associated with repair; source XML |
| Replaced_Item | 115 | Replaced item XML associated with repair; source XML |

All 2,315 source rows were archived, including six with missing or duplicate source keys, under deterministic `__invalid_row_N` archive keys. Three invalid category keys could not become equipment assets. There are 585 normalized production assets and 467 repair jobs. The source has no separate allocation, return, transfer, disposal or personnel tables; `Ladger_Page` holds the current end user and base. Its `Present_Status` values map `G47 Action`, `G 47 Action`, `Job Pending`, and handover for outside/radio-workshop repair to **Under Repair**; `Working` and `Job Compleed` follow whether an end user is assigned. Current production totals are 200 under repair, 345 allocated, and 40 available. Earlier movement dates cannot be reconstructed. Its warranty field is free text and cannot reliably yield an expiry date.

Inspection artifacts: `tests/equipment-access-schema.json`, `tests/equipment-access-objects.json`, and the saved form/report definitions in `tests/equipment-access-exports`. These describe field types, lengths, indexes, saved queries, forms and report controls. Source query definitions join category registers to the ledger and repair jobs to outside repair, invoice and replaced item data. The category-specific register print forms and G47, NAV190, 176 and technical reports are present in the source.

## Feature mapping

| Existing Access function | ASP.NET interface | SQL implementation |
|---|---|---|
| Eight category register forms, general register, category print forms | Equipment Register; Equipment Reports | ITEquipmentAsset; ITEquipmentLegacyRow retains all category-specific fields |
| Ledger location, end user and condition | Equipment Register, Movement, Reports | ITEquipmentAsset current fields; ITEquipmentMovement legacy snapshot and subsequent events |
| Job registration and repair forms | Repair and Maintenance | ITEquipmentRepair, ITEquipmentAudit |
| Outside repair transfer form | Repair and Maintenance, Reports | ITEquipmentRepair outside reference/supplier/cost; full original row in ITEquipmentLegacyRow |
| Invoice and replacement item forms | Repair and Maintenance (nine editable item slots), Reports | ITEquipmentRepair invoice/replaced-item XML; source archive |
| Saved register and technical queries | Register search; Equipment Reports | Parameterized SQL filters and joins |
| G47, NAV190, 176, technical reports | Job-specific print views and browser Save PDF | ITEquipmentRepair, linked asset, and archived outside/invoice/item fields; original page geometry and signatures are not reproduced exactly |
| Embedded navigation/print macros and VBA handlers | Sidebar navigation, page links, report print | Web Forms server handlers and browser print |
| Current end user and base only | Allocation, transfer, return and disposal | Transactional ITEquipmentMovement and current asset state |

`Department_Serial_No` is matched to `DepartmentSerialNo` across category and ledger records. `Job_Number` maps to `JobNumber`; the repair child tables join by that key. Empty Access fields do not overwrite nonempty imported SQL fields, and any asset or repair changed through the web application is protected from subsequent Access imports. Every original row, including unmatched child rows, remains in `ITEquipmentLegacyRow` with field names and typed values represented in XML. The import preview compares SHA-256 payload hashes by source table and verified key. Import uses 100-row `SqlBulkCopy` batches into `ITEquipmentLegacyStage`, then a serializable SQL transaction, application lock, and audit/issue records. No import path truncates or deletes operational records.

## Interfaces and permissions

The `IT Technology Department` sidebar contains one nested `IT Equipment Management` section: Dashboard, Register, Allocation/Transfer/Return/Disposal, Repair and Maintenance, Reports, Database Import and Synchronization, and Import History. All seven pages use `Site1.Master` and its existing session header and logout. `Permission_Management.aspx` lists all seven under IT Technology Department with an `IT Equipment Management /` page label. `Allow Access` gates page access; `Allow Actions` gates server-side writes. Import also requires Admin or superadmin status; disposal requires Admin or superadmin plus approval reference and authority. HRMS personnel lookup reads `SLCG_Person` by NIC or official number and does not modify HRMS.

New SQL tables: `ITEquipmentAsset`, `ITEquipmentMovement`, `ITEquipmentRepair`, `ITEquipmentAudit`, `ITEquipmentImportBatch`, `ITEquipmentImportIssue`, `ITEquipmentLegacyStage`, and `ITEquipmentLegacyRow`. Definitions, constraints and indexes are in `database/IT_Equipment_Management.sql`. A nullable `WarrantyExpiryDate` was added to the equipment asset table after a second verified copy-only backup (`CG_Dashboard_pre_EquipmentWarranty_20261120.bak`). The existing `CGDash` connection string and `PermissionManager` are reused. Existing business tables, stored procedures, authentication and session keys were not changed.

The dashboard shows inventory totals by status and category, location counts, recorded values, and warranty expiries within 60 days. Reports provide register, category, station, department, personnel, movement, repair, warranty text and expiry, disposal, purchase/value and audit views with applicable filters, CSV export for Excel, and browser print / Save PDF. The repair page links to job-specific Technical, G47, NAV190, 176 and Repair Requisition print views. Its nine replacement-item slots can be loaded and edited independently; updates preserve other slots and the archived Access row. G47 action, recommendation and NAV190 reference are editable on the repair form. New and reviewed equipment can record purchase supplier, document and a structured warranty expiry date. The source has no structured warranty expiry or reliable purchase cost in the imported rows; historical expiry dates are therefore not inferred.

## Import and deployment

Only authorized administrators can upload `.accdb` files. Uploads are capped at 750 MB, checked for ACE file header, required tables and readability, stored in the server temporary directory outside the website, previewed before apply, and removed after apply or when replaced. Stale preview files older than one day are cleaned on the next upload. The original development file path is never used as an application upload source. IIS and ASP.NET request limits are 768 MB.

Deploy with a **64-bit IIS application pool** and **64-bit Microsoft Access Database Engine / ACE OLEDB 16.0**. The deployment account needs write access to the system temporary directory and sufficient free space for an uploaded database. The import runs synchronously; for much larger files or slow remote SQL, a durable background worker and job status polling should replace the HTTP request. If ACE cannot be installed, export the 13 Access tables to validated CSV/XML on a trusted 64-bit workstation and use a separately reviewed staging importer; the current upload page does not support that fallback.

## Verification and limits

Before schema deployment, a copy-only SQL backup was created and `RESTORE VERIFYONLY` passed at `C:\Program Files\Microsoft SQL Server\MSSQL11.MSSQLSERVER\MSSQL\Backup\CG_Dashboard_pre_ITEquipment_20261120.bak`. A separate `CG_Dashboard_EquipmentQA` database was restored from it for workflow and rollback tests; it remains available for repeatable testing. The solution builds with Visual Studio 2022 MSBuild for .NET Framework 4.7.2. All seven pages rendered in IIS Express with the session user header and equipment sidebar; the repair report exported a CSV and all five job-specific print variants rendered. QA tests exercised register insert/update, warranty expiry and procurement fields, allocation, transfer, return, repair/open/completion, nine-slot replacement-item writes and adjacent-slot preservation, disposal, and unauthorized asset and replacement-item write denial. A real 512 MB HTTP upload, preview and synchronization succeeded. Three subsequent production imports were unchanged/idempotent at the source-row level: 2,315 rows examined, zero inserted or updated per run. The fourth run corrected the derived asset statuses after inspection of the Access ledger values. Production currently has 585 assets, 467 repair jobs, 553 legacy assignment snapshots and 2,315 archived Access rows. A forced SQL error at completion rolled back the import transaction: QA asset, legacy and stage counts were unchanged and the batch recorded `Failed=1`. The original Access file SHA-256 still matches the post-inspection value above.

The job-specific print views include the mapped source fields but do not reproduce the exact Access G47/NAV190/176/technical page geometry, bilingual text or signature blocks. The Access ledger and invoice photo fields contain filenames such as `IMG_20260401_0003.jpg`, not embedded image bytes; sampled filenames were not present in the project tree. Rendering those historical images requires the original external image folder. Formal two-person disposal approval and automatic extraction of expiry dates from unstructured warranty text are not implemented. The full imported values remain archived for future screens. Existing Access records do not include historical allocation events, so those cannot be recovered. Reports use CSV for Excel and browser print for PDF; no server-generated Excel/PDF format was added. The current import reports only the first 30 preview key issues and retains all issue rows in SQL history. A QA repeat import verified that manually entered replacement-item slots retained their values.
