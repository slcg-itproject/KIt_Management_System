# SLCG Identity Card Management implementation

## Scope and source design

The existing `CG_IdentityCard.MSG_RefID` request and `DirectorApproval.aspx` approval flow remain the source of request identity and approval state. The Windows Forms `Form2` and `FormBack` applications use ReportViewer with the `IDPrint` dataset and separate front/back report views. Their `IDPRINT.rdlc` and `ReportBack.rdlc` were copied byte for byte into `CG_Dashboard/Reports`; SHA-256 hashes match the source files. The source Windows Forms application was not changed.

## New files

- `CG_Dashboard/IDCard_Media_Upload.aspx` and `.aspx.cs`: HRMS personnel search, approved requests, photo preview and upload.
- `CG_Dashboard/IDCard_Printing.aspx` and `.aspx.cs`: pending, ready and issued sections, filters, front/back PDF preview, explicit issue confirmation and counts.
- `CG_Dashboard/App_Code/IDCardWorkflow.cs`: server-side matching, validation, audit, transactional upload/issuance and RDLC binding.
- `CG_Dashboard/Reports/IDPRINT.rdlc` and `ReportBack.rdlc`: original report definitions.
- `CG_Dashboard_SQL/09_ID_Card_Media_Issuance.sql`: additive database migration.
- `tests/PrepareIDCardLocalDb.ps1`, `tests/IDCardIntegrationHarness.cs`, `tests/TestIDCardUi.ps1`, `tests/TestIDCardIssueUi.ps1`, `tests/ApplyIDCardLive.ps1`: isolated fixture, integration, UI and migration verification tools.

## Modified files

- `CG_Dashboard/CG_Dashboard.csproj`: registers pages, code and reports.
- `CG_Dashboard/Site1.Master`, `.Master.cs`, `.Master.designer.cs`: department navigation and permission-driven visibility.
- `CG_Dashboard/Permission_Management.aspx.cs`: page grouping and protected administrator permission guard.
- `CG_Dashboard/Member_Management.aspx.cs`: protected administrator account guard for management actions.
- `CG_Dashboard/App_Code/PermissionManager.cs`: immutable protected NIC recognition and exact page permission checks.

## Database and permissions

The migration adds `IDCard_Media_Upload` (one current media completion per card), `IDCard_Media_Audit` (append-only upload audit), and `IDCard_Issuance` (one issuance per card and unique reference). Each card ID has a foreign key to `CG_IdentityCard`. It registers both new pages in `ApplicationPages` and adds `TR_Member_SuperAdmin_Immutable` to prevent deletion, renumbering, deactivation or role downgrade of NIC `882403211V`. The configured HRMS official number `NRT 3354` maps to this authenticated account; page checks use its server-side NIC identity. Media and printing pages require their own Allow Access grant, and upload, PDF output and issue actions require Allow Actions. Super administrator access does not depend on ordinary page grants.

The migration was applied to the configured `CG_Dashboard` database after a copy-only, checksum backup and successful `RESTORE VERIFYONLY`: `C:\Program Files\Microsoft SQL Server\MSSQL11.MSSQLSERVER\MSSQL\Backup\CG_Dashboard_PreIDCard_20261119_213106.bak`. No live HRMS photograph or identity card request was changed by the migration.

## Workflow and printing

Director-approved requests appear in the Media Unit page. A photograph passes file type, image decode, dimension and size validation, and the selected HRMS NIC and official number must match the request. One serializable cross-database transaction updates `SLCG_HRMS.dbo.SLCG_Person.HRMS_PHOTO`, records completion and appends the audit row. A ready card requires Director approval, the matching media record and exactly one matching HRMS person with a photograph. Front/back PDF previews bind the original `DataSet1` fields to the copied RDLCs. Both rendered PDFs have a single A4 page (595.44 × 841.68 PDF points). Preview does not issue a card. Explicit confirmation inserts a unique issuance record transactionally; the original request remains.

## Verification

- Visual Studio Debug build: successful.
- LocalDB service tests: official number, name, NIC and partial search; missing approval; absent photograph; wrong person; invalid image; view-only action denial; actual HRMS photo update; media audit; ready status; both RDLC PDF renders; unique issuance; history status; original request preservation; protected administrator database guard: passed.
- IIS Express UI tests: allowed and denied page access, department menu visibility, view-only action hiding, both front/back PDF endpoints, issue-confirmation postback, ready-list removal and issued-history display: passed.
- Source RDLC SHA-256 equality: passed. Front and back PDF page geometry: A4, one page each.

## Manual verification remaining

An actual SLCG card printer was not available. This machine has an Epson receipt printer and Microsoft Print to PDF. Compare physical front/back placement, fonts and photograph on the intended card stock with the original Windows Forms ReportViewer output before issuing a live card. The new workflow has been exercised with isolated test requests; no live ID card was issued or live HRMS photograph replaced during testing.
