# Software Requirements Specification (SRS)
## Bill Management System (`CG_Dashboard`)

**Version:** 1.1

Deployment update: bill records use the dedicated BillManagementDB connection; existing users and permissions remain in User_DB through CGDash. Saved payment batches are retained, registration/officer removal deactivates records, and bill changes are audited. Local sample bills remain test data.
**Date:** 09 December 2026
**System:** Sri Lanka Coast Guard Organisational Management System (`CG_Dashboard`)

---

## 1. Introduction

### 1.1 Purpose
This Software Requirements Specification (SRS) defines the functional, data, workflow, and security requirements for the **Bill Management System** module integrated into `CG_Dashboard`. The module centralizes utility account registration, bill payment entry (single and master/bulk utility formats), officer certification and approval authority governance, analytical dashboards, and exportable reporting.

### 1.2 Scope
The Bill Management System supports:
- Utility types such as **Electricity** (`LECO`, `EDL`, `HARBOUR`), **Telephone** (`Dialog TV`, `Pure TV`, `LSLT`), **Water** (`NWSDB`), and administrator-defined bill types, sub-categories, and locations.
- Role-Based Access Control (RBAC) across the module hub (`Bill_Management_Quick_Access.aspx`), sidebar navigation (`Site1.Master`), and functional screens (`Bill_Register.aspx`, `Bill_Payment.aspx`, `Bill_Approval.aspx`, `Bill_Analysis_Dashboard.aspx`, `Bill_Reports.aspx`, `Bill_Officer_Setup.aspx`).
- Separation between **Certifying Officers** (assigned during bill registration) and **Approving Officers** (authorized to grant or reject submitted payment batches).

### 1.3 System Workflow Overview

```mermaid
flowchart LR
    A["Set Bill Approval Authority<br/>(Bill_Officer_Setup.aspx)"] --> B["Register Bill & Assign Certifying Officer<br/>(Bill_Register.aspx)"]
    B --> C["Record Single / Master / Bulk Bill Payment<br/>(Bill_Payment.aspx)"]
    C --> D["Review & Grant / Reject Approval<br/>(Bill_Approval.aspx)"]
    D --> E["Analysis / Dashboard<br/>(Bill_Analysis_Dashboard.aspx)"]
    D --> F["Generate & Export Reports<br/>(Bill_Reports.aspx)"]
```

---

## 2. User Roles & Authorization Model

### 2.1 Module RBAC Roles
Predefined roles seeded in `dbo.Roles` under module **`Bill Management System`**:

| Role Name | Description | Accessible Screens | Actions Permitted |
| :--- | :--- | :--- | :--- |
| **Bill Admin** | Full operational privileges within Bill Management System | Hub, Register Bill, Bill Payment, Grant Bill Approval, Analysis / Dashboard, Reports, Set Bill Approval Authority | View + Insert/Update/Delete/Approve |
| **Bill Operator** | Day-to-day registration and payment entry | Hub, Register Bill, Bill Payment, Analysis / Dashboard, Reports | View + Actions on Register & Payment; View-only on Analysis & Reports |
| **Bill Approver** | Payment verification and approval authority | Hub, Grant Bill Approval, Analysis / Dashboard, Reports | View + Grant/Reject on Approval; View-only on Analysis & Reports |
| **Bill Viewer** | Read-only monitoring and reporting | Hub, Analysis / Dashboard, Reports | View-only |
| **System Administrator** | Built-in platform admin (`Admin` / `Super Admin`) | All pages and administrative functions | Full control across all modules |

### 2.2 Designated Officers (`dbo.Bill_Designated_Officers`)
In addition to page permissions:
- **Certifying Officers (`OfficerRole = 'Certifying'`)**: Active personnel designated in `Bill_Officer_Setup.aspx` appear in the **Designated Certifying Officer** selector in `Bill_Register.aspx`.
- **Approving Officers (`OfficerRole = 'Approving'`)**: Only active personnel designated as `Approving` in `dbo.Bill_Designated_Officers` (matching `Session["NIC_Number"]`) or **System Administrators** (`AccessControlService.IsAdministratorForCurrentUser()`) are permitted to **Grant Approval** or **Reject** pending batches in `Bill_Approval.aspx`.

---

## 3. Functional Requirements

### FR-1: Bill Management Speed Access Hub (`Bill_Management_Quick_Access.aspx`)
1. Accessible from `Home.aspx` (**Bill Management System** Speed Access tile) and the left sidebar (**Bill Management System**).
2. Displays speed buttons gated by `PermissionManager.CanAccessUrlForCurrentUser(...)`:
   1. **Register Bill** (`Bill_Register.aspx`)
   2. **Bill Payment** (`Bill_Payment.aspx`)
   3. **Grant Bill Approval** (`Bill_Approval.aspx`)
   4. **Analysis / Dashboard** (`Bill_Analysis_Dashboard.aspx`)
   5. **Reports** (`Bill_Reports.aspx`)
   6. **Set Bill Approval Authority** (`Bill_Officer_Setup.aspx` â€” last card)
3. Displays an informative warning (`pnlNoLinks`) if the signed-in user has no permitted Bill Management pages.

### FR-2: Set Bill Approval Authority (`Bill_Officer_Setup.aspx`)
1. Searches active accounts in `dbo.Member_Sign_Up` (`U_Status = 'Active'`) by name, surname, Login ID, NIC, or Navy/SLCG official number.
2. Assigns selected officers as **Certifying**, **Approving**, or **Both** (writing/updating records in `dbo.Bill_Designated_Officers`).
3. Displays live KPI counts of active Certifying Officers and active Approving Officers.
4. Supports filtering by role (`All`, `Certifying`, `Approving`), toggling active/inactive status, and removing officer assignments (requiring `HasActions("Bill_Officer_Setup.aspx")`).

### FR-3: Register Bill & Master Classification (`Bill_Register.aspx`)
1. **Master Data Tab (`Manage Locations, Types & Sub Categories`)**:
   - Create, edit, and activate/deactivate **Locations** (`dbo.Bill_Locations`, seeded with `SLCG HQ`, `Rohana`).
   - Create, edit, and activate/deactivate **Bill Types** (`dbo.Bill_Types`, seeded with `Electricity`, `Telephone`, `Water`).
   - Create, edit, and activate/deactivate **Sub Categories** (`dbo.Bill_SubCategories`, seeded with `LECO`, `EDL`, `HARBOUR`, `Dialog TV`, `Pure TV`, `LSLT`, `NWSDB`).
2. **Bill Registration Tab (`Register Bill`)**:
   - Captures Location, Bill Type, Sub Category, Account Number, Certifying Officer (selectable from designated Certifying Officers or searchable via autocomplete/HRMS lookup), Billing Cycle (`Monthly`, `Quarterly`, `Annual`), End User, and Remarks.
   - When Bill Type is **Telephone**, reveals **Phone Number** and **Max Usage Limit (Rs.)** (`MaxUsageAmount`).
   - Supports HRMS lookup against `SLCG_HRMS.dbo.SLCG_Person` to auto-fill End User or Certifying Officer.
   - Provides real-time client-side filtering by Location, Bill Type, Sub Category, and free-text search.

### FR-4: Bill Payment (`Bill_Payment.aspx`)
1. **Entry Modes**:
   - **Pay as One Bill (`Single`)**: Standard single-bill entry (`FormatType = 'STANDARD'`).
   - **Multiple / Master Invoice (`Multiple`)**: Enabled for multi-account utility categories (`Electricity` -> `EDL`, `LECO`, and `Telephone` sub-categories).
2. **Supported Line Formats & Calculations**:
   - **Standard (`STANDARD`)**:
     - $\text{Total Due} = \text{Opening Balance} + \text{Charges for Bill Period}$
     - $\text{Total to Pay for Bill Period} = \text{Payment for Bill Period} + \text{Tax}$
     - $\text{Outstanding} = \text{Total Due} - \text{Payment for Bill Period}$
     - When saving Telephone bills with a configured `MaxUsageAmount`, excess usage is tracked and flagged when charges exceed the limit.
   - **EDL (`EDL`)**:
     - Captures `From Date`, `To Date`, `Units`, `Opening Balance`, `Electricity Charge`, `FAC`, `TAX`, `DR Adjustment`, `CR Adjustment`, `Payments`, and `Paid Amount`.
     - $\text{Payment Due} = \text{Opening Balance} + \text{Electricity Charge} + \text{FAC} + \text{TAX} + \text{DR Adjustment} - \text{CR Adjustment} - \text{Payments}$
     - $\text{Net Monthly Charge} = \text{Electricity Charge} + \text{TAX} + \text{DR Adjustment} - \text{CR Adjustment}$
     - $\text{Outstanding} = \text{Payment Due} - \text{Paid Amount}$
   - **LECO (`LECO`)**:
     - Captures `Month`, `Meter Reading`, `Units`, `Payment Due`, `Monthly Charges`, and `Paid Amount`.
     - $\text{Outstanding} = \text{Payment Due} - \text{Paid Amount}$
   - **Telephone Bulk Grid (`TEL_BULK`)**:
     - Loads all active registered Telephone bills for the selected Sub Category into an editable bulk grid showing `Phone Number`, `Account / Location`, `Max Usage Limit (Rs.)`, `Charges for Bill Period`, `Tax`, `Total Charges for Bill Period` ($\text{Charges} + \text{Tax}$), and editable `Total Payment` (defaulted to `Total Charges` client/server-side).
3. **Attachments & Document Rotation**:
   - Supports uploading `.jpg`, `.jpeg`, `.png`, `.bmp`, `.gif`, `.webp`, and `.pdf` files saved to `~/Uploads/BillImages`.
   - Supports `90Â°`, `180Â°`, and `270Â°` image rotation prior to or after saving (excluding `.webp` and `.pdf`).
4. **Saved Batch Detail & Exports**:
   - View saved line items and attachment preview (`<img>` or PDF `<iframe>`), rotate saved images, export batch to **Excel (`.xlsx`)** via EPPlus, or export batch to **PDF** via iTextSharp.

### FR-5: Grant Bill Approval (`Bill_Approval.aspx`)
1. Displays the **Designated Approving Officers** banner and current user authorization status (`System Administrator`, `Designated Approving Officer`, or `View Only`).
2. Filters payment batches by `ApprovalStatus` (`Pending`, `Approved`, `Rejected`, `All`) with live search.
3. Review panel adapts columns automatically to the batch's `FormatType` (`STANDARD`, `EDL`, `LECO`, `TEL_BULK`) and renders uploaded image/PDF attachments.
4. Allows **Grant Approval** (`Approved`) or **Reject** (`Rejected`) with optional `ApprovalRemarks`, strictly enforced server-side on `Pending` batches for authorized Approving Officers or Administrators with `HasActions("Bill_Approval.aspx")`.

### FR-6: Analysis / Dashboard (`Bill_Analysis_Dashboard.aspx`)
1. Filters analytics by Date From, Date To, Bill Type, Location, and Approval Status.
2. Displays 5 KPI cards: **Active Bill Accounts**, **Payment Batches**, **Total Bill Charges (Rs.)**, **Total Payments (Rs.)**, and **Limit / Balance Alerts**.
3. Renders offline-safe SVG **Monthly Expenditure vs Payment Trend**, horizontal breakdown bars by **Bill Type**, **Top Locations by Expenditure**, and **Approval Status Distribution**, plus grids for **Telephone Max Usage Limit Exceptions** and **Recent Bill Payment Batches**.

### FR-7: Reports (`Bill_Reports.aspx`)
1. Supports 5 report views:
   1. `Bill Payment Summary Report` (`PaymentSummary`)
   2. `Detailed Itemized Bill Ledger` (`DetailedLedger`)
   3. `Location & Category Spend Summary` (`LocationCategory`)
   4. `Telephone Usage vs Max Limit Report` (`TelUsage`)
   5. `Registered Bills & Authority Directory` (`RegisteredDirectory`)
2. Supports filtering by Date Range, Bill Type, Sub Category, Location, and Approval Status, plus live client-side row filtering and numeric column totals.
3. Exports any generated report to **Excel (`.xlsx`)**, **PDF (Landscape A4)**, or **Print**.

---

## 4. Non-Functional & Security Requirements
- **Session & Account Verification**: Every page verifies `Session["NIC_Number"]`, active account status (`PermissionManager.IsAccountActive`), and page-level access (`AccessControlService.HasAccess`).
- **Action Enforcement**: Mutating operations require `AccessControlService.HasActions(...)`.
- **XSS / SQL Injection Protection**: All SQL statements use parameterized `SqlCommand` queries; dynamic text output is HTML-encoded with `Server.HtmlEncode`.
- **Offline Compatibility**: All UI charts, icons, and styling use bundled Bootstrap, Font Awesome, DataTables, and server-generated SVG/HTML with no external CDN dependency.
