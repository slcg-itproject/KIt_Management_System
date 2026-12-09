# Programmer's & Developer's Guide
## Bill Management System (`CG_Dashboard`)

**Target Framework:** .NET Framework 4.7.2 (ASP.NET Web Forms)  
**Primary Database:** SQL Server (`User_DB` via `CGDash` connection string)  
**HRMS Lookup Database:** SQL Server (`SLCG_HRMS` via `CGHRMS` connection string)  

---

## 1. Repository & Project Structure

| File / Folder | Purpose |
| :--- | :--- |
| [CG_Dashboard.sln](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard.sln) | Visual Studio / MSBuild solution file |
| [CG_Dashboard.csproj](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/CG_Dashboard.csproj) | Web Application project registering all Bill pages and dependencies |
| [Bill_Management_Tables.sql](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard_SQL/Bill_Management_Tables.sql) | Idempotent DDL + seed script for all `dbo.Bill_*` tables |
| [Bill_Management_Quick_Access.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Management_Quick_Access.aspx) | Speed Access Hub with permission-gated module cards |
| [Bill_Officer_Setup.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Officer_Setup.aspx) | Assign/manage `Certifying` and `Approving` officers |
| [Bill_Register.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Register.aspx) | Locations, Bill Types, Sub Categories & Bill Registrations CRUD |
| [Bill_Payment.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Payment.aspx) | Single, `EDL`, `LECO`, and `TEL_BULK` payment entry, upload, Excel/PDF exports |
| [Bill_Approval.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Approval.aspx) | Payment approval queue, attachment review, approve/reject enforcement |
| [Bill_Analysis_Dashboard.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Analysis_Dashboard.aspx) | KPI tiles, SVG monthly trend chart, breakdown bars & exception grids |
| [Bill_Reports.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Bill_Reports.aspx) | 5 parameterized reports with live search, Excel, PDF & Print export |
| [Permission_Management.aspx.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Permission_Management.aspx.cs) | Registers `Bill Management System` module, pages & default roles |
| [AccessControlService.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/SharedServices/AccessControlService.cs) | Central RBAC enforcement and Hub access aggregation |
| [Site1.Master](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Site1.Master) / [Site1.Master.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Site1.Master.cs) | Sidebar navigation (`billManagementMainMenu`) and link filtering |
| [Home.aspx](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Home.aspx) / [Home.aspx.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Home.aspx.cs) | Top-level Speed Access card (`pnlHomeBillSpeedAccess`) |

---

## 2. Database Schema (`User_DB`)

Schema creation is both scripted in `CG_Dashboard_SQL/Bill_Management_Tables.sql` and guarded idempotently in page initialization helpers (`EnsureSchemaAndSeed`, `EnsurePaymentTables`, `EnsureApprovalColumns`, `EnsureDesignatedOfficersTable`).

### 2.1 Classification & Registration Tables
- **`dbo.Bill_Types`**: `BillTypeID` (PK), `TypeName` (UNIQUE), `IsActive`, `CreatedBy`, `CreatedDate`.  
  Default seed: `Electricity`, `Telephone`, `Water`.
- **`dbo.Bill_SubCategories`**: `SubCategoryID` (PK), `BillTypeID` (FK -> `Bill_Types`), `SubCategoryName`, `IsActive`, `CreatedBy`, `CreatedDate`, `UQ_Bill_SubCategories_Type_Name`.  
  Default seed: `LECO`, `EDL`, `HARBOUR`, `Dialog TV`, `Pure TV`, `LSLT`, `NWSDB`.
- **`dbo.Bill_Locations`**: `LocationID` (PK), `LocationName` (UNIQUE), `IsActive`, `CreatedBy`, `CreatedDate`.  
  Default seed: `SLCG HQ`, `Rohana`.
- **`dbo.Bill_Registrations`**: `BillRegID` (PK), `LocationID` (FK -> `Bill_Locations`), `StationName`, `BillTypeID` (FK), `SubCategoryID` (FK), `AccountNumber`, `CertifyingOfficer`, `ConnectionName`, `BillingCycle`, `MaxUsageAmount` (`DECIMAL(18,2)`), `PhoneNumber`, `EndUser`, `Remarks`, `IsActive`, `CreatedBy`, `CreatedDate`, `ModifiedBy`, `ModifiedDate`.
- **`dbo.Bill_Custom_Users`**: Stores custom external user/officer lookup entries (`CustomUserID`, `EntryType`, `FullName`, `DesignationOrRank`, `ReferenceNo`, `ContactNo`, `IsActive`).

### 2.2 Officer Authority Table
- **`dbo.Bill_Designated_Officers`**:
  - `OfficerAssignID INT IDENTITY(1,1) PRIMARY KEY`
  - `OfficerNIC NVARCHAR(50) NOT NULL`
  - `OfficerRole NVARCHAR(50) NOT NULL` (`'Certifying'` or `'Approving'`)
  - `OfficerName NVARCHAR(200) NOT NULL`
  - `OfficialNo NVARCHAR(60) NULL`
  - `RankRate NVARCHAR(80) NULL`
  - `LoginID NVARCHAR(100) NULL`
  - `IsActive BIT NOT NULL DEFAULT (1)`
  - `AssignedBy NVARCHAR(100) NULL`, `AssignedDate DATETIME NOT NULL DEFAULT (GETDATE())`
  - `CONSTRAINT UQ_Bill_DesigOff_NIC_Role UNIQUE (OfficerNIC, OfficerRole)`

### 2.3 Payment & Approval Tables
- **`dbo.Bill_Payment_Headers`**:
  - Batch metadata: `PaymentBatchID` (PK), `PaymentMode` (`'Single'` / `'Multiple'`), `MasterInvoiceNo`, `InvoiceTitle`, `CategorySubtitle`, `BillTypeID`, `SubCategoryID`, `FormatType` (`'STANDARD'`, `'EDL'`, `'LECO'`, `'TEL_BULK'`), `BillPeriod`, `BillPeriodFrom`, `BillPeriodTo`, `PaymentDate`.
  - Attachment metadata: `BillImagePath` (`~/Uploads/BillImages/...`), `ImageRotation` (`0`, `90`, `180`, `270`).
  - Totals & Approval: `TotalPaymentDue`, `TotalNetCharge`, `Remarks`, `ApprovalStatus` (`'Pending'`, `'Approved'`, `'Rejected'`), `ApprovedBy`, `ApprovedDate`, `ApprovalRemarks`, `CreatedBy`, `CreatedDate`.
- **`dbo.Bill_Payment_Items`**:
  - Line metadata: `PaymentItemID` (PK), `PaymentBatchID` (FK `ON DELETE CASCADE`), `BillRegID` (FK -> `Bill_Registrations`), `SerialNo`, `RegionCode`, `LocationName`, `ConnectionType`, `AccountNumber`.
  - Numeric & format-specific fields: `FromDate`, `ToDate`, `Units`, `OpeningBalance`, `ElectricityCharge`, `FAC`, `TaxAmount`, `DrAdjustment`, `CrAdjustment`, `PaymentsAmount`, `PaymentDue`, `NetMonthlyCharge`, `BillMonth`, `MeterReading` (stores Meter Reading for LECO and Phone Number for Telephone Bulk), `MonthlyCharges`, `Remarks` (stores Max Limit string for Telephone Bulk).

---

## 3. Page-by-Page Implementation Notes

### 3.1 `Bill_Payment.aspx.cs` — Format & Calculation Rules
Format selection is determined dynamically by `GetActiveFormatType()`:
- Single mode -> `STANDARD`
- Multiple mode + Telephone bill type -> `TEL_BULK`
- Multiple mode + sub-category contains `EDL` -> `EDL`
- Multiple mode + sub-category contains `LECO` -> `LECO`

When adding or saving lines in `TryBuildLineRow` and `btnSavePayment_Click`:
- `STANDARD` stores `PaymentDue = OpeningBalance + MonthlyCharges`, `PaymentsAmount = paid`, `TaxAmount = tax`, `NetMonthlyCharge = paid + tax`.
- `EDL` stores `PaymentDue = openBal + elec + fac + tax + dr - cr - pay`, `NetMonthlyCharge = elec + tax + dr - cr`.
- `LECO` stores `PaymentDue = due`, `MonthlyCharges = monthlyCharges`, `PaymentsAmount = paid`.
- `TEL_BULK` reads every checked or non-zero row from `gvTelephoneBulk`, computing `NetMonthlyCharge = Charges + Tax`, `PaymentDue = NetMonthlyCharge`, `PaymentsAmount = editable Total Payment`, `MeterReading = PhoneNumber`, and `Remarks = MaxLimit`.

### 3.2 `Bill_Approval.aspx.cs` — Authority Enforcement
- `IsCurrentUserAuthorizedApprover(out string reason)` returns `true` only if:
  1. `AccessControlService.IsAdministratorForCurrentUser()` is `true`, **OR**
  2. `dbo.Bill_Designated_Officers` contains an active row (`IsActive = 1`, `OfficerRole = N'Approving'`) for `Session["NIC_Number"]`.
- `UpdateBatchDecision(string decision)` re-verifies `AccessControlService.HasActions("Bill_Approval.aspx")` and `IsCurrentUserAuthorizedApprover`, and guards the SQL update with `WHERE PaymentBatchID = @id AND ISNULL(ApprovalStatus, N'Pending') = N'Pending'`.

### 3.3 `Bill_Analysis_Dashboard.aspx.cs` & `Bill_Reports.aspx.cs`
- Both query `Bill_Payment_Headers`, `Bill_Payment_Items`, `Bill_Registrations`, `Bill_Types`, and `Bill_SubCategories` using parameterized filters (`@fromDate`, `@toDate`, `@typeId`, `@subId`, `@locName`, `@status`) and guard missing tables with `TableExists(...)`.
- `Bill_Reports.aspx.cs` exports via:
  - **EPPlus (`OfficeOpenXml`)**: `ExcelPackage.License.SetNonCommercialOrganization("SLCG");` (EPPlus 8 non-commercial license call).
  - **iTextSharp (`iTextSharp.text`, `iTextSharp.text.pdf`)**: Generates Landscape A4 `PdfPTable` with right-aligned currency columns and a totals footer row.

---

## 4. Security, RBAC & UI Conventions

### 4.1 Adding or Modifying Bill Pages in RBAC
Whenever adding a new `.aspx` page to the Bill Management System:
1. Add the page URL to `PageDepartmentMap` and `GetModuleFunctionalities("Bill Management System")` in [Permission_Management.aspx.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Permission_Management.aspx.cs).
2. Add the URL to the default roles in `SeedDefaultModuleRoles()` inside `Permission_Management.aspx.cs` as appropriate.
3. Add a sidebar `<a runat="server" ...>` link inside `billManagementMainMenu` in [Site1.Master](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Site1.Master) and include it in `FilterSidebarLinks()` / `ConfigureBillMenuVisibility()` in [Site1.Master.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/Site1.Master.cs).
4. Include the URL in the `/Bill_Management_Quick_Access.aspx` aggregation block inside [AccessControlService.cs](file:///d:/Software_Development/External_Systems/CG_Dashboard/CG_Dashboard/SharedServices/AccessControlService.cs).

### 4.2 CSS Specificity Rule (`slcg-theme.css`)
`Site1.Master` loads `css/slcg-theme.css` **after** `<asp:ContentPlaceHolder ID="head">`. Because `slcg-theme.css` defines `body.slcg-app:not(.home-dashboard) .card-header`, all Bill page cards must use:
```css
body.slcg-app:not(.home-dashboard) .bill-card > .card-header {
    background: #f3f7fb !important;
    color: #0d3b66 !important;
}
```

### 4.3 Runtime Uploads Folder
Uploaded invoices/receipts are saved to `CG_Dashboard/Uploads/BillImages/`. This directory is excluded from version control via `.gitignore` (`CG_Dashboard/Uploads/`). Ensure IIS / IIS Express has write permissions on `~/Uploads/BillImages`.

---

## 5. Build & Local Environment Setup

### 5.1 Database Connections (`CG_Dashboard/Web.config`)
- `CGDash`: `User_DB` (authentication, roles, permissions, and all `dbo.Bill_*` tables).
- `CGHRMS`: `SLCG_HRMS` (read-only lookup of `dbo.SLCG_Person` for station/end-user/officer lookup).
- Apply `CG_Dashboard_SQL/Bill_Management_Tables.sql` to `User_DB` using `sqlcmd` or SSMS before first deployment (pages also auto-ensure schema if permissions allow DDL).

### 5.2 Building with MSBuild
```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" CG_Dashboard.sln /p:Configuration=Debug /t:Build /m /v:m
```
Output binary: `CG_Dashboard\bin\CG_Dashboard.dll`.
