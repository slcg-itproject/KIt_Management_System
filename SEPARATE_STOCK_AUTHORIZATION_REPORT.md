# Separate bar stock authorization and reports verification

Date: 19 November 2026 (Asia/Colombo)

## Implementation

`Bar_Purchase_Management.aspx` now saves validated invoice lines as pending without
selecting an officer, creating an Inbox message, cashbook entry, stock ledger
receipt, or available stock batch. It shows the resulting reference and any
decision reason to the submitting user. Purchase cost and selling price remain
on each invoice line. The two new stock authorization pages list pending,
authorized, and rejected purchases from their own bar database, with search,
date, status, pending count, and detail links. The shared purchase review page
shows all invoice lines and handles Authorize Stock and Reject Stock (reason
required). An officer with Allow Access may view; Allow Actions is additionally
required to decide. The officer must have an active application account and
active HRMS officer record and cannot decide their own submission.

The decision service locks the pending purchase under a serializable SQL
transaction. Approval records the officer's NIC, HRMS name and official number,
decision time, audit row, purchase receipt ledger movement, cash movement when
applicable, and one batch for each invoice line in the same transaction.
Rejection records its reason and no stock. Existing approved batches continue
to be issued by the FIFO service, using batch selling prices. Reversed sales
restore their original batches. Historical nomination and Inbox records are
retained; new submissions do not use either workflow.

The navigation includes each page under its respective bar, with a pending
count visible only to a permitted user. `Permission_Management.aspx` registers
the two URLs independently. The prior shared management/dashboard URLs now
redirect to Permission Management or an authorized new page.

## Files

Created:

- `CG_Dashboard/Officer_Bar_Stock_Authorization.aspx` and `.aspx.cs`
- `CG_Dashboard/Senior_Sailors_Bar_Stock_Authorization.aspx` and `.aspx.cs`
- `CG_Dashboard/App_Code/BarStockAuthorizationPageBase.cs`
- `CG_Dashboard_SQL/07_Separate_Bar_Stock_Authorization_Pages.sql`
- `CG_Dashboard_SQL/08_Bar_Adjustment_Batch_Allocations.sql`
- `tests/PrepareSeparateAuthorizationLocalDb.ps1`
- `tests/ApplySeparateAuthorizationLive.ps1`
- `tests/TestSeparateBarPages.ps1`, `tests/TestAuthorizationReviewUi.ps1`, `tests/TestBarReportsUi.ps1`

Modified:

- `CG_Dashboard/Bar_Purchase_Management.aspx`, `.aspx.cs`, `.aspx.designer.cs`
- `CG_Dashboard/Bar_Purchase_Approval.aspx`, `.aspx.cs`
- `CG_Dashboard/Stock_Authorization_Management.aspx`, `.aspx.cs`
- `CG_Dashboard/Stock_Authorization_Dashboard.aspx`, `.aspx.cs`
- `CG_Dashboard/Bar_Reports.aspx`, `.aspx.cs`, `.aspx.designer.cs`
- `CG_Dashboard/App_Code/BarPurchaseWorkflow.cs`, `BarInventoryService.cs`,
  `StockAuthorizationService.cs`, `PermissionManager.cs`
- `CG_Dashboard/Site1.Master`, `.cs`, `.designer.cs`, `Global.asax.cs`,
  `Permission_Management.aspx.cs`, `CG_Dashboard.csproj`
- `tests/SetupBarLocalDb.ps1`, `StageBarSite.ps1`, `BarIntegrationHarness.cs`
- `STOCK_AUTHORIZATION_REPORT.md` (marked historical)

No JavaScript or CSS file changed. The report's existing print button remains
browser print. Its three Excel-labelled exports are CSV files suitable for Excel;
there is no PDF export in the existing page.

## Database migration and permission configuration

Migration 07 registers the two exact authorization URLs in
`CG_Dashboard.dbo.ApplicationPages` and deactivates the former shared page
registry entries. It retains all historical permissions, nominations, and
audit records. Migration 08 creates
`dbo.Bar_Stock_Adjustment_Batch_Allocations` in **each** bar database so future
negative adjustments retain batch cost traceability for P&L. The table has
batch and ledger foreign keys, positive quantity check, and unique ledger/batch
constraint. Both scripts are idempotent and preserve all existing rows.

Both migrations were validated in rolled-back transactions on the live schemas.
Fresh COPY_ONLY backups of `CG_Dashboard`, `OfficersBarDB`, and
`SeniorSailorsBarDB` were created and verified before applying the migrations
on 19 November 2026. Post-apply checks found both registry pages active and
the adjustment table in each bar database. No new authorizer permission was
granted automatically. The active system super administrator (NIC
`882403211v`, HRMS official number `NRT 3354`) inherits access and actions on
both pages through the existing super-admin account rule. An administrator
must grant each other intended officer
**Allow Access = Yes** and **Allow Actions = Yes** on the relevant page through
Permission Management. If an officer is to handle both bars, grant both URLs.
The super administrator still cannot approve their own stock submission; the
existing separation of duties and duplicate decision checks remain in force.

## Reports findings and corrections

`Bar_Reports.aspx` has five tabs: monthly stock cross account, daily sales,
cashbook, P&L, and member consumption statement. It calls direct parameterized
SQL, with no stored procedure dependency. The cross account now uses historical
ledger movements, sale batch allocations, batch purchase cost, and current
approved batch balance. It reports reversals and adjustments, excludes
pending/rejected stock, and filters out items with no activity or available
stock so the empty state can display. The old query valued historical sales at
current master prices and omitted some movement types. P&L revenue now counts
batch allocations once; damage/stock loss uses batch allocation cost when
available. Member statements now select the bound processed date and display a
total. The cashbook report no longer creates a station as a side effect of
viewing it. CSV quoting and filename handling were corrected. Invalid month
and date ranges now produce a visible validation message.

For legacy sales without batch allocations, cost still uses the configured
product cost because no historical batch cost is available for those rows.
The report labels those configured prices separately from batch valued COGS.

## Tests

All data changing tests ran only against isolated LocalDB databases. The
solution builds in Debug with Visual Studio 2022 MSBuild. Web Forms pages were
served by isolated IIS Express against LocalDB.

| Test | Officers | Senior Sailors |
| --- | --- | --- |
| Pending submission leaves stock unavailable and sends no Inbox | Pass | Pass |
| Either page-permitted officer approves; duplicate/concurrent decision adds one batch | Pass | Pass |
| Unauthorized and submitting users cannot decide; direct URL denied | Pass | Pass |
| Rejection reason recorded with no stock or Inbox message | Pass | Pass |
| FIFO 5+10, issue 5 then 3; zero/negative/oversell/concurrent issue protection | Pass | Pass |
| Review page authorize/reject button changes state and stock correctly | Pass | Pass |
| Pending dashboard records stay within the selected bar | Pass | Pass |
| Granted navigation links visible; unpermitted links hidden and direct URL denied | Pass | Pass |
| Super administrator with no page grants can view and authorize | Pass | Pass |
| Monthly stock cross account 15 received, 7 sold, 8 available | Pass | Pass |
| FIFO values Rs. 3,600 revenue, Rs. 2,900 COGS, Rs. 700 gross profit | Pass | Pass |
| Daily sale, approved cashbook entry, member statement total | Pass | Pass |
| P&L totals reconcile; all five tabs and filters post back without error | Pass | Pass |
| Three CSV exports return populated files; print control renders | Pass | Pass |

Browser printer output was not physically printed. Live financial purchases or
sales were not created. The production administrator still needs to assign the
two new page permissions to other intended officers. The super administrator
can use the live authorization pages without those grants.

The solution can build and run through MSBuild and IIS Express. The workspace
does not contain `.vscode` launch or task configuration, so a one-click VS Code
debug session is not yet configured or verified.
