# Superseded stock authorization report

This report describes the earlier shared nominee and Inbox workflow. The current
implementation and test results are in `SEPARATE_STOCK_AUTHORIZATION_REPORT.md`.

## Earlier implementation (historical)

Date: 19 November 2026 (Asia/Colombo)

## Implementation

The same two numbered nomination slots in `CG_Dashboard.dbo.Stock_Authorizing_Officers` control both Officers' and Senior Sailors' Bars. An administrator can search active HRMS officers with application accounts, save or replace either slot, activate or deactivate it, and review the assignment audit on `Stock_Authorization_Management.aspx`. No separate per-bar assignments are created. A normal stock entry user searches the two nominated personnel records in Bar Purchase Management and selects one as the Inbox recipient. Both active nominees can see pending, approved, and rejected entries from both bars on `Stock_Authorization_Dashboard.aspx` and either can make the one required decision on the existing purchase review page.

Submission records a pending purchase with invoice, item, unit conversion, cost, selling price, selected recipient, submitter and time. It creates no stock batch or stock ledger receipt. Approval requires a currently active nominee who is not the submitter, locks the pending purchase, adds the approved batches and ledger quantities in the same serializable transaction, records the deciding NIC and HRMS name and official number, closes the Inbox request, and notifies the submitter. Rejection requires a reason and creates no stock. Duplicate and simultaneous approval attempts cannot add stock twice. A nomination replacement immediately removes the previous officer's decision authority; a new nominee can decide pending requests from the dashboard. Submission requires two active nominations.

The direct positive stock adjustment path is blocked. New stock must use the pending purchase/on-charge approval path. Negative stock adjustments still deduct from FIFO batches with server validation. POS and adjustment displays use approved batch remaining quantities. Zero remaining batches stay as history and are excluded from available stock. Zero stock and excess issue requests receive the exact requested messages. Batch and sale-detail database checks reject negative remaining stock, nonpositive received quantities and nonpositive sale issue quantities.

## Files

- New pages: `CG_Dashboard/Stock_Authorization_Management.aspx` and `.aspx.cs`; `CG_Dashboard/Stock_Authorization_Dashboard.aspx` and `.aspx.cs`.
- New shared service: `CG_Dashboard/App_Code/StockAuthorizationService.cs`.
- Updated workflow/UI: `CG_Dashboard/App_Code/BarPurchaseWorkflow.cs`, `CG_Dashboard/App_Code/BarInventoryService.cs`, `CG_Dashboard/Bar_Purchase_Management.aspx` and `.aspx.cs` and `.designer.cs`, `CG_Dashboard/Bar_Purchase_Approval.aspx` and `.aspx.cs`, `CG_Dashboard/App_Code/PermissionManager.cs`, `CG_Dashboard/Site1.Master` and `.cs`, `CG_Dashboard/CG_Dashboard.csproj`.
- SQL scripts: `CG_Dashboard_SQL/05_Stock_Authorizing_Officers.sql` (application database) and `CG_Dashboard_SQL/06_Stock_Authorization_Decision_Details.sql` (each bar database).
- Added or extended isolated tests: `tests/SetupBarLocalDb.ps1`, `tests/StageBarSite.ps1`, `tests/BarIntegrationHarness.cs`, `tests/TestStockAuthorizationUi.ps1`, `tests/TestStockManagementSave.ps1`, `tests/TestSecondNomineeDashboard.ps1`, `tests/TestStagedPurchase.ps1`.

## Database changes and live state

The application database now has `Stock_Authorizing_Officers` (two constrained slots, account foreign key, unique active NIC) and `Stock_Authorizing_Officer_Audit`. Both bar purchase tables now store deciding NIC, officer name and official number. Both bar databases have positive sale issue and purchase receipt checks. The existing purchase approval, batch, allocation and audit structures are reused. The new migrations were applied live after verified COPY_ONLY backups of `CG_Dashboard`, `OfficersBarDB` and `SeniorSailorsBarDB` on 19 November 2026. No live purchase, sale or batch rows were inserted. The live nomination table intentionally contains **zero assignments** because the user did not identify the two officers; an authorized administrator must nominate two officers on the new management page before live stock submission can proceed.

## Test results

| Scenario | Officers' Bar | Senior Sailors' Bar |
| --- | --- | --- |
| Debug MSBuild and staged page rendering | Pass | Pass |
| HTTP purchase saves pending with selected personnel officer; stock unchanged | Pass | Pass |
| First nominee receives Inbox and approves; one batch added | Pass | Pass |
| Second nominee approves request sent to first nominee from dashboard | Pass | Pass |
| Unauthorized and submitting users cannot decide | Pass | Pass |
| Simultaneous decisions by both nominees create one batch | Pass | Pass |
| Rejection reason, unchanged stock, submitter notification | Pass | Pass |
| Replacement/deactivation revokes old nominee; new nominee can decide | Pass, shared assignment | Pass, shared assignment |
| Admin management save and audit; normal user denied page | Pass, shared page | Pass, shared page |
| Old batch 5 to zero, next batch 10 to 7 after issue 3 | Pass | Pass |
| Zero/negative issue, all-zero stock, 8 requested with 7 available | Pass | Pass |
| Simultaneous issue of same five units: one succeeds, balance zero | Pass | Pass |

Tests used isolated LocalDB and IIS Express with synthetic users. The live databases were migrated and read-only verified, without creating test financial transactions. Physical printer output and an interactive VS Code debugger session were outside these tests.
