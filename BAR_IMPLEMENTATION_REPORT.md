# Bar inventory and approval implementation report

Date: 19 November 2026 (Asia/Colombo)

## Modified application files

| Area | Files |
| --- | --- |
| ASPX pages | `CG_Dashboard/Bar_Item_Management.aspx`, `CG_Dashboard/Bar_Purchase_Management.aspx`, `CG_Dashboard/Bar_POS_Sales.aspx`, `CG_Dashboard/Bar_Purchase_Approval.aspx` (new) |
| Code behind and master | `CG_Dashboard/Bar_Item_Management.aspx.cs`, `CG_Dashboard/Bar_Purchase_Management.aspx.cs`, `CG_Dashboard/Bar_Purchase_Management.aspx.designer.cs`, `CG_Dashboard/Bar_POS_Sales.aspx.cs`, `CG_Dashboard/Bar_POS_Sales.aspx.designer.cs`, `CG_Dashboard/Bar_Purchase_Approval.aspx.cs` (new), `CG_Dashboard/Inbox.aspx.cs`, `CG_Dashboard/Site1.Master.cs`, `CG_Dashboard/Global.asax.cs`, `CG_Dashboard/Bar_Reports.aspx.cs`, `CG_Dashboard/Bar_Settlement_Recovery.aspx.cs` |
| Shared services | `CG_Dashboard/App_Code/BarPurchaseWorkflow.cs` (new), `CG_Dashboard/App_Code/BarInventoryService.cs` (new), `CG_Dashboard/App_Code/BarThermalPrinter.cs` |
| Project | `CG_Dashboard/CG_Dashboard.csproj` |
| JavaScript/CSS | None modified |

## SQL migrations and live data

`CG_Dashboard_SQL/03_Bar_Purchase_Approval_FIFO.sql` is the complete additive migration and was applied to `OfficersBarDB` and `SeniorSailorsBarDB`. It creates `Bar_Stock_Batches`, `Bar_Sale_Batch_Allocations`, `Bar_Purchase_Approval_Audit`, `Bar_Stock_Approval_Audit`, and `Bar_Opening_Stock_Review`; it adds approval fields to `Bar_Purchases` and batch price and unit fields to `Bar_Purchase_Items`. It preserves existing purchase, sale, and ledger rows. Positive legacy stock requires a reviewed historical cost and selling price before conversion into an opening batch. Neither live database had positive legacy stock.

`CG_Dashboard_SQL/04_Reviewed_Officers_Opening_Adjustment.sql` is the complete guarded correction script for three pre-existing Officers’ Bar negative balances. The user supplied reviewer `882403211v`, confirmed as an active application account. The script inserted three reviewed ledger adjustments (+2, +1, +1) and three audit records, bringing the affected balances to zero. It created no sellable stock batch and changed no historical sale or ledger row.

Verified COPY_ONLY backups were taken on the SQL Server before migration:

- `C:\Program Files\Microsoft SQL Server\MSSQL11.MSSQLSERVER\MSSQL\Backup\OfficersBarDB_PreFIFO_20261119_151918.bak`
- `C:\Program Files\Microsoft SQL Server\MSSQL11.MSSQLSERVER\MSSQL\Backup\SeniorSailorsBarDB_PreFIFO_20261119_151918.bak`

Post-migration live counts: Officers: 0 purchases, 1 historical sale, 0 stock batches, 3 reviewed adjustments. Senior Sailors: 0 purchases, 0 sales, 0 stock batches, 0 adjustments. The live databases were not populated with artificial financial purchases or sales.

## FIFO, prices, and reversal

Approved purchase lines create one location-specific batch each, with purchase cost, sales-unit selling price, received base-unit quantity, remaining quantity, invoice relationship, and approval audit. Pending and rejected purchases create no batch or stock ledger receipt. POS previews and consumes approved batches by received date and batch ID. A sale crossing prices produces separate sale detail and allocation rows, so billing and receipts carry the price of each consumed batch. Checkout locks stock inside a serializable SQL transaction, compares batch and ledger totals, rejects insufficient stock, and prevents negative stock. Sale cancellation restores the exact original batches and records reversal movements. Tot conversion uses the existing product bottle/tot configuration.

## Inbox approval and permissions

Bar Purchase Management lists active HRMS personnel with valid application accounts and the relevant purchase action permission. Submission stores a pending invoice, selected approver, submitter, timestamp, unique bar-specific reference, and an existing Inbox notification within one SQL transaction. The Inbox Take Action link issues the existing temporary page ticket and opens the dedicated approval page. The server rechecks the assigned officer, active eligibility, self-approval prohibition, and pending state. Approval creates batches, ledger entries, cash transaction when applicable, and audit entries atomically; rejection requires a reason, adds no stock, and notifies the submitter. A locked pending purchase and unique batch-per-line constraint prevent duplicate approval updates.

Product creation remains available to users with Allow Access. Existing product Edit is hidden and blocked server-side unless Allow Actions is granted for that bar page. Users without Allow Access cannot load or invoke the page. The master page and global request gate now preserve the bar query when checking the existing `UserPagePermissions` system; the Inbox temporary ticket is scoped to the linked approval request.

## Verification

| Test | Officers | Senior Sailors |
| --- | --- | --- |
| Debug MSBuild | Passed | Passed |
| HTTP purchase entry: selling price saved pending, stock unchanged | Passed in isolated IIS Express/LocalDB | Passed in isolated IIS Express/LocalDB |
| Assigned officer Inbox route and HTTP approval; one stock batch | Passed in isolated IIS Express/LocalDB | Passed in isolated IIS Express/LocalDB |
| Rejection reason, unchanged stock, submitter notification | Passed in isolated service integration | Passed in isolated service integration |
| FIFO 50 at Rs. 500 plus 10 at Rs. 550 through HTTP POS checkout | Passed in isolated IIS Express/LocalDB | Passed in isolated IIS Express/LocalDB |
| Sale reversal to original batches; no negative stock | Passed in isolated integration and live rollback-only smoke | Passed in isolated integration and live rollback-only smoke |
| No access / access only / actions permission roles | Passed in isolated rendered page and service tests | Passed for bar-specific permission logic in isolated service tests |
| Concurrent duplicate approval prevention | Passed in isolated integration | Passed in isolated integration |
| Live schema and historic record preservation | Verified | Verified |
| Reviewed historical opening price migration | Passed in rollback-only LocalDB test | Passed in rollback-only LocalDB test |

The specified FIFO example leaves **90** units in the new 100-unit batch after selling 10 from it; the requested figure of 40 is arithmetically inconsistent. Staged tests used the correct 90-unit expectation.

The isolated tests used synthetic accounts and databases, then the temporary staged site and generated test binaries were removed. Source test scripts remain under `tests/`. Physical receipt printing and a real monthly account statement were not exercised; the staged POS did save and price the sale through the printing path, and existing report/settlement code was adjusted to exclude cancelled sales.

## VS Code run and debug readiness

VS Code, the C# and C# Dev Kit extensions, Visual Studio 2022 MSBuild, IIS Express, .NET Framework 4.7.2 project support, and the restored packages are present. The solution builds successfully. `code` is absent from PATH and this workspace has no `.vscode/launch.json`; an interactive VS Code debugger attach/run session was not verified. The existing IIS Express and MSBuild tools can run the project, but the VS Code debug configuration remains to be set up and tested.
