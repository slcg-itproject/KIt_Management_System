<%@ Page Title="Bill Payment - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Payment.aspx.cs" Inherits="CG_Dashboard.Bill_Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .bill-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            overflow: hidden;
            background: #ffffff;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header {
            background: #f3f7fb !important;
            color: #0d3b66 !important;
            border-bottom: 1px solid #d5e2ec !important;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .bill-section-title,
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .text-primary {
            font-weight: 700;
            color: #0d3b66 !important;
            font-size: 1.05rem;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .mode-btn.btn-outline-primary {
            background-color: #ffffff !important;
            color: #0d3b66 !important;
            border: 1.5px solid #0d3b66 !important;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .mode-btn.btn-outline-primary:hover {
            background-color: #e3f2fd !important;
            color: #0d3b66 !important;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .mode-btn.btn-primary {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            border: 1.5px solid #0d3b66 !important;
        }
        .bill-form .form-control {
            width: 100% !important;
            min-height: 36px;
            border-radius: 7px;
            border: 1px solid #c5d4e2;
            font-size: 0.9rem;
        }
        .bill-form .form-control:focus {
            border-color: #135a7c;
            box-shadow: 0 0 0 0.15rem rgba(19, 90, 124, 0.18);
        }
        .bill-form label {
            color: #1f3b57;
            margin-bottom: 0.3rem;
            display: block;
            font-weight: 700;
            font-size: 0.78rem;
            text-transform: uppercase;
        }
        .bill-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.82rem;
            white-space: nowrap;
            border-color: #144d82 !important;
        }
        .bill-table td {
            vertical-align: middle !important;
            font-size: 0.86rem;
            white-space: nowrap;
        }
        .mode-btn {
            border-radius: 8px;
            font-weight: 700;
            padding: 0.55rem 1.2rem;
        }
        .format-badge {
            font-size: 0.78rem;
            font-weight: 700;
            padding: 0.3rem 0.75rem;
            border-radius: 999px;
            background: #e3f2fd;
            color: #0d47a1;
            border: 1px solid #90caf9;
        }
        .highlight-col {
            background-color: #fbd5b5 !important;
            font-weight: 700;
        }
        .auto-filled-field {
            background-color: #e8f1f8 !important;
            border: 1px solid #8cb8dc !important;
            color: #0d3b66 !important;
            font-weight: 600;
        }
        .manual-input-field {
            background-color: #ffffff !important;
            border: 1px solid #b8c9d9 !important;
        }
        .badge-auto {
            background-color: #dbeafe;
            color: #1e40af;
            border: 1px solid #93c5fd;
            font-size: 0.65rem;
            padding: 0.1rem 0.4rem;
            border-radius: 4px;
            margin-left: 4px;
            vertical-align: middle;
        }
        .badge-editable {
            background-color: #d1fae5;
            color: #065f46;
            border: 1px solid #6ee7b7;
            font-size: 0.65rem;
            padding: 0.1rem 0.45rem;
            border-radius: 4px;
            margin-left: 4px;
            vertical-align: middle;
        }
        .payment-highlight-field {
            background-color: #ecfdf5 !important;
            border: 2px solid #10b981 !important;
            color: #064e3b !important;
            font-weight: 700 !important;
            box-shadow: 0 0 0 0.12rem rgba(16, 185, 129, 0.14);
        }
        .payment-highlight-field:focus {
            background-color: #ffffff !important;
            border-color: #059669 !important;
            box-shadow: 0 0 0 0.2rem rgba(16, 185, 129, 0.28) !important;
        }
        .img-preview-box {
            border: 1px dashed #9fb6ca;
            border-radius: 10px;
            background: #f8fbfe;
            min-height: 180px;
            display: flex;
            align-items: center;
            justify-content: center;
            overflow: hidden;
            padding: 12px;
        }
        .img-preview-box img {
            max-width: 100%;
            max-height: 260px;
            transition: transform 0.2s ease;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-money-check-alt mr-2 text-warning"></i>Bill Payment
                </h3>
                <small class="text-muted">Pay single or multiple registered bills under Master Invoice, upload &amp; rotate bill photos, and export Excel / PDF</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Bill_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Bill Management
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </asp:Panel>

        <!-- STEP 1: PAYMENT MODE & MASTER INVOICE HEADER -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <div class="d-flex align-items-center mb-2 mb-md-0">
                    <h5 class="mb-0 bill-section-title mr-3">
                        <i class="fas fa-file-invoice-dollar mr-2 text-primary"></i>Payment Mode &amp; Master Invoice Details
                    </h5>
                    <asp:Label ID="lblActiveFormatBadge" runat="server" CssClass="format-badge" Text="Format: STANDARD"></asp:Label>
                </div>
                <div class="d-flex flex-wrap">
                    <asp:Button ID="btnModeSingle" runat="server" Text="Pay as One Bill" CssClass="btn btn-primary mode-btn mr-2" OnClick="btnModeSingle_Click" CausesValidation="false" />
                    <asp:Button ID="btnModeMultiple" runat="server" Text="Pay as Multiple Bills (Master Invoice)" CssClass="btn btn-outline-primary mode-btn" OnClick="btnModeMultiple_Click" CausesValidation="false" />
                </div>
            </div>
            <div class="card-body bill-form">
                <div class="row">
                    <div class="col-md-2 mb-3">
                        <label>Bill Type <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlPayBillType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPayBillType_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Sub Category <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlPaySubCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPaySubCategory_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label>Invoice Number <asp:Label ID="lblMasterInvReq" runat="server" CssClass="text-danger" Text="*"></asp:Label></label>
                        <asp:TextBox ID="txtMasterInvoiceNo" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. INV-2026-11-01"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Bill Period From <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtBillPeriodFrom" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label>Bill Period To <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtBillPeriodTo" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>

        <!-- STEP 2: SELECT REGISTERED BILL & INPUT LINE DETAILS -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-plus-circle mr-2 text-primary"></i>
                    <asp:Label ID="lblEntryTitle" runat="server" Text="Select Registered Bill &amp; Enter Payment Details"></asp:Label>
                </h5>
                <div class="d-flex align-items-center small flex-wrap">
                    <span class="mr-3"><span style="display:inline-block;width:14px;height:14px;background:#e8f1f8;border:1px solid #8cb8dc;border-radius:3px;vertical-align:middle;margin-right:4px;"></span><strong>Auto-Generated / Filled</strong></span>
                    <span class="mr-3"><span style="display:inline-block;width:14px;height:14px;background:#ffffff;border:1px solid #b8c9d9;border-radius:3px;vertical-align:middle;margin-right:4px;"></span><strong>Manual Input</strong></span>
                    <span><span style="display:inline-block;width:14px;height:14px;background:#ecfdf5;border:2px solid #10b981;border-radius:3px;vertical-align:middle;margin-right:4px;"></span><strong>Editable Payment</strong></span>
                </div>
            </div>
            <div class="card-body bill-form">
                <asp:Panel ID="pnlSingleBillPicker" runat="server" Visible="true">
                <!-- Registered Bill Picker -->
                <div class="row mb-3 pb-2 border-bottom">
                    <div class="col-md-5 mb-2">
                        <label>Select Registered Bill <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlRegisteredBill" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRegisteredBill_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-2">
                        <label>Selected Account / Location <span class="badge-auto">AUTO</span></label>
                        <asp:TextBox ID="txtSelectedBillInfo" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" placeholder="Auto-filled on selection"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-2">
                        <label>Authorised / Certifying Officer <span class="badge-auto">AUTO</span></label>
                        <asp:TextBox ID="txtSelectedCertifyingOfficer" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" placeholder="Auto-filled on selection"></asp:TextBox>
                    </div>
                </div>
                <asp:Panel ID="pnlSelectedPhoneEndUser" runat="server" Visible="false" CssClass="row mb-3 pb-2 border-bottom">
                    <div class="col-md-4 mb-2">
                        <label>Phone Number <span class="badge-auto">AUTO</span></label>
                        <asp:TextBox ID="txtSelectedPhoneNo" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" placeholder="Auto-filled on selection"></asp:TextBox>
                    </div>
                    <div class="col-md-8 mb-2">
                        <label>End User <span class="badge-auto">AUTO</span></label>
                        <asp:TextBox ID="txtSelectedEndUser" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" placeholder="Auto-filled on selection"></asp:TextBox>
                    </div>
                </asp:Panel>
                </asp:Panel>

                <!-- FORMAT A: EDL (IMAGE 1) -->
                <asp:Panel ID="pnlFormatEDL" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label>From Date</label>
                            <asp:TextBox ID="txtEdlFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-3">
                            <label>To Date</label>
                            <asp:TextBox ID="txtEdlToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-3">
                            <label>Units</label>
                            <asp:TextBox ID="txtEdlUnits" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="0"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row align-items-end">
                        <div class="col-md-2 mb-3">
                            <label>Opening Balance</label>
                            <asp:TextBox ID="txtEdlOpeningBal" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Electricity Charge</label>
                            <asp:TextBox ID="txtEdlElecCharge" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-1 mb-3">
                            <label>FAC</label>
                            <asp:TextBox ID="txtEdlFAC" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-1 mb-3">
                            <label>TAX</label>
                            <asp:TextBox ID="txtEdlTax" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>DR Adjustment</label>
                            <asp:TextBox ID="txtEdlDrAdj" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>CR Adjustment</label>
                            <asp:TextBox ID="txtEdlCrAdj" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Payments</label>
                            <asp:TextBox ID="txtEdlPayments" runat="server" CssClass="form-control edl-calc" step="0.01" Text="0.00" oninput="calcEdlTotals(true);"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-3">
                            <label>Payment Due <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtEdlPaymentDue" runat="server" CssClass="form-control auto-filled-field" Text="0.00"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Elec. Charge + Tax + Dr - Cr <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtEdlNetCharge" runat="server" CssClass="form-control auto-filled-field" Text="0.00"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Amount to Pay <span class="text-danger">*</span> <span class="badge-editable">MIN / EDITABLE</span></label>
                            <asp:TextBox ID="txtEdlPaidAmount" runat="server" CssClass="form-control font-weight-bold payment-highlight-field" step="0.01" Text="0.00" oninput="markManualPaid(this); calcEdlTotals(false);"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Remaining Balance <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtEdlOutstanding" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                </asp:Panel>

                <!-- FORMAT B: LECO (IMAGE 2) -->
                <asp:Panel ID="pnlFormatLECO" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-3 mb-3">
                            <label>Month <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtLecoMonth" runat="server" CssClass="form-control" MaxLength="60" placeholder="e.g. October 2026"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Reading</label>
                            <asp:TextBox ID="txtLecoReading" runat="server" CssClass="form-control" MaxLength="80" placeholder="Meter Reading"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Unit</label>
                            <asp:TextBox ID="txtLecoUnit" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="0"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Payment Due <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtLecoPaymentDue" runat="server" CssClass="form-control font-weight-bold highlight-col" step="0.01" Text="0.00" oninput="calcLecoOutstanding(true);"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <label>Monthly Charges <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtLecoMonthlyCharges" runat="server" CssClass="form-control font-weight-bold" step="0.01" Text="0.00" oninput="calcLecoOutstanding(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-3">
                            <label>Amount to Pay <span class="text-danger">*</span> <span class="badge-editable">MIN / EDITABLE</span></label>
                            <asp:TextBox ID="txtLecoPaidAmount" runat="server" CssClass="form-control font-weight-bold payment-highlight-field" step="0.01" Text="0.00" oninput="markManualPaid(this); calcLecoOutstanding(false);"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-3">
                            <label>Remaining Balance <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtLecoOutstanding" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                </asp:Panel>

                <!-- FORMAT C: STANDARD (SINGLE BILL OR OTHER CATEGORIES) -->
                <asp:Panel ID="pnlFormatStandard" runat="server" Visible="true">
                    <div class="row align-items-end">
                        <div class="col-md-2 mb-3">
                            <label>Opening Balance</label>
                            <asp:TextBox ID="txtStdOpeningBal" runat="server" CssClass="form-control font-weight-bold" step="0.01" Text="0.00" oninput="calcStdOutstanding(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Charges for Bill Period with Tax <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtStdAmount" runat="server" CssClass="form-control font-weight-bold" step="0.01" Text="0.00" oninput="calcStdOutstanding(true);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Payment for Bill Period <span class="text-danger">*</span> <span class="badge-editable">EDITABLE</span></label>
                            <asp:TextBox ID="txtStdPaidAmount" runat="server" CssClass="form-control font-weight-bold payment-highlight-field" step="0.01" Text="0.00" oninput="markManualPaid(this); calcStdOutstanding(false);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Charged for Bill Period without TAX</label>
                            <asp:TextBox ID="txtStdTax" runat="server" CssClass="form-control font-weight-bold" step="0.01" Text="0.00" oninput="calcStdOutstanding(false);"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Total to Pay for Bill Period <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtStdTotalToPay" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" Text="0.00"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label>Outstanding <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtStdOutstanding" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" Text="0.00"></asp:TextBox>
                        </div>
                    </div>
                    <asp:Panel ID="pnlStdMaxUsage" runat="server" Visible="false" CssClass="row align-items-end">
                        <div class="col-md-3 mb-3">
                            <label>Max Usage Limit (Rs.) <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtStdMaxUsage" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" Text="-"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label>Excess Over Limit (Rs.) <span class="badge-auto">AUTO</span></label>
                            <asp:TextBox ID="txtStdExcessUsage" runat="server" CssClass="form-control auto-filled-field" ReadOnly="true" Text="0.00"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div id="divStdExcessAlert" class="alert alert-danger font-weight-bold mb-0 py-2" style="display:none; border-left: 5px solid #dc3545;">
                                <i class="fas fa-exclamation-triangle mr-1"></i>
                                <span id="lblStdExcessAlertText">Exceeds Maximum Usage Limit!</span>
                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>

                <!-- FORMAT D: TELEPHONE BULK GRID ENTRY -->
                <asp:Panel ID="pnlFormatTelBulk" runat="server" Visible="false">
                    <div class="d-flex justify-content-between align-items-center flex-wrap mb-3">
                        <div class="d-flex align-items-center mb-2 mb-md-0">
                            <input type="text" id="txtTelGridSearch" class="form-control form-control-sm mr-2" style="width:260px;"
                                   placeholder="Filter phone no, account, location..." oninput="filterTelBulkGrid();" />
                            <button type="button" class="btn btn-sm btn-outline-primary mr-1" onclick="toggleAllTelRows(true);">Select All</button>
                            <button type="button" class="btn btn-sm btn-outline-secondary" onclick="toggleAllTelRows(false);">Clear All</button>
                        </div>
                        <div class="d-flex flex-wrap align-items-center">
                            <span class="badge badge-info px-3 py-2 mr-2" style="background:#e8f1f8; color:#0d3b66; border:1px solid #8cb8dc;">
                                Selected: <strong id="lblTelBulkCount">0</strong>
                            </span>
                            <span class="badge badge-info px-3 py-2 mr-2" style="background:#e8f1f8; color:#0d3b66; border:1px solid #8cb8dc;">
                                Total Charges for Bill Period: <strong id="lblTelBulkTotalCharges">0.00</strong>
                            </span>
                            <span class="badge badge-success px-3 py-2" style="background:#d1e7dd; color:#0f5132; border:1px solid #75b798;">
                                Total Payment: <strong id="lblTelBulkTotalPayment">0.00</strong>
                            </span>
                        </div>
                    </div>

                    <div class="table-responsive mb-3">
                        <asp:GridView ID="gvTelephoneBulk" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-sm table-bordered table-hover bill-table mb-0"
                            DataKeyNames="BillRegID,AccountNumber,LocationDisplay,PhoneNumber,MaxUsageAmount"
                            OnRowDataBound="gvTelephoneBulk_RowDataBound"
                            EmptyDataText="No active registered Telephone bills found for the selected Sub Category.">
                            <Columns>
                                <asp:TemplateField HeaderText="Pay">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkTelInclude" runat="server" CssClass="tel-chk" onchange="updateTelBulkTotals();" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Phone Number">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTelPhone" runat="server" Text='<%# Eval("PhoneNumber") %>' CssClass="form-control form-control-sm" style="min-width:120px;" MaxLength="50"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account / Location">
                                    <ItemTemplate>
                                        <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("LocationDisplay"))) %></div>
                                        <small class="text-muted">Acc: <%# Server.HtmlEncode(Convert.ToString(Eval("AccountNumber"))) %>
                                            <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("EndUser"))) ? "" : " | " + Server.HtmlEncode(Convert.ToString(Eval("EndUser"))) %></small>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Max Usage Limit (Rs.)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTelMaxLimit" runat="server"
                                            Text='<%# Eval("MaxUsageAmount") == DBNull.Value ? "-" : Convert.ToDecimal(Eval("MaxUsageAmount")).ToString("N2") %>'
                                            CssClass="form-control form-control-sm auto-filled-field text-right tel-max" ReadOnly="true" style="min-width:110px;"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Charges for Bill Period">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTelCharges" runat="server" Text="0.00" CssClass="form-control form-control-sm text-right tel-chg"
                                            step="0.01" style="min-width:120px;" oninput="calcTelBulkRow(this, true);"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tax">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTelTax" runat="server" Text="0.00" CssClass="form-control form-control-sm text-right tel-tax"
                                            step="0.01" style="min-width:100px;" oninput="calcTelBulkRow(this, true);"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Charges for Bill Period (AUTO)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTelTotalCharges" runat="server" Text="0.00" CssClass="form-control form-control-sm auto-filled-field text-right tel-totchg"
                                            ReadOnly="true" style="min-width:130px;"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Payment (EDITABLE)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTelPayment" runat="server" Text="0.00" CssClass="form-control form-control-sm font-weight-bold text-right tel-pay payment-highlight-field"
                                            step="0.01" style="min-width:130px;" oninput="markManualPaid(this); calcTelBulkRow(this, false);"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>

                <!-- ACTION BUTTON FOR ADDING LINE (MULTIPLE MODE) OR SAVING SINGLE -->
                <asp:Panel ID="pnlAddLineBtn" runat="server" Visible="false" CssClass="mb-3">
                    <asp:Button ID="btnAddLineItem" runat="server" Text="+ Add Bill to Master Invoice List" CssClass="btn btn-success font-weight-bold px-4" OnClick="btnAddLineItem_Click" />
                </asp:Panel>

                <!-- STAGED MULTIPLE BILLS TABLE -->
                <asp:Panel ID="pnlStagedItems" runat="server" Visible="false" CssClass="mb-4">
                    <h6 class="font-weight-bold text-primary mb-2">
                        <i class="fas fa-table mr-1"></i> Master Invoice Bill Lines (<asp:Label ID="lblStagedCount" runat="server" Text="0"></asp:Label>)
                    </h6>
                    <div class="table-responsive">
                        <asp:GridView ID="gvStagedItems" runat="server" AutoGenerateColumns="true" CssClass="table table-sm table-bordered bill-table mb-0"
                            OnRowDeleting="gvStagedItems_RowDeleting" EmptyDataText="No bills added to this Master Invoice yet.">
                            <Columns>
                                <asp:CommandField ShowDeleteButton="true" DeleteText="Remove" ButtonType="Button" ControlStyle-CssClass="btn btn-xs btn-sm btn-outline-danger" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>

                <!-- BILL PHOTO / PDF UPLOAD & ROTATE -->
                <div class="row border-top pt-3 mt-2">
                    <div class="col-md-5 mb-3">
                        <label>Upload Bill File (Image or PDF)</label>
                        <asp:FileUpload ID="fuBillImage" runat="server" CssClass="form-control" accept="image/*,.pdf,application/pdf" onchange="previewBillUpload(this);" />
                        <asp:HiddenField ID="hfImageRotation" runat="server" Value="0" />
                        <div id="divImageRotateControls" class="mt-2 d-flex flex-wrap">
                            <button type="button" class="btn btn-sm btn-outline-primary mr-2 mb-1" onclick="rotatePreview(-90);">
                                <i class="fas fa-undo mr-1"></i> Rotate Left 90&deg;
                            </button>
                            <button type="button" class="btn btn-sm btn-outline-primary mr-2 mb-1" onclick="rotatePreview(90);">
                                <i class="fas fa-redo mr-1"></i> Rotate Right 90&deg;
                            </button>
                            <button type="button" class="btn btn-sm btn-outline-secondary mb-1" onclick="resetPreviewRotation();">
                                <i class="fas fa-sync mr-1"></i> Reset (<span id="lblRotAngle">0</span>&deg;)
                            </button>
                        </div>
                    </div>
                    <div class="col-md-7 mb-3">
                        <label>Bill File Preview</label>
                        <div class="img-preview-box">
                            <span id="lblNoPreview" class="text-muted small">No image or PDF selected</span>
                            <img id="imgBillPreview" src="" alt="Bill Preview" style="display:none;" />
                            <iframe id="pdfBillPreview" src="" style="display:none; width:100%; height:260px; border:0;"></iframe>
                        </div>
                    </div>
                </div>

                <div class="d-flex flex-wrap pt-2 border-top">
                    <asp:Button ID="btnSavePayment" runat="server" Text="Save Bill Payment" CssClass="btn btn-primary font-weight-bold px-4 mr-2" OnClick="btnSavePayment_Click" />
                    <asp:Button ID="btnResetPayment" runat="server" Text="Clear All" CssClass="btn btn-outline-secondary font-weight-bold px-3" OnClick="btnResetPayment_Click" CausesValidation="false" />
                </div>
            </div>
        </div>

        <!-- STEP 3: SAVED BILL PAYMENTS + EXCEL / PDF / IMAGE VIEWER -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-2 mb-md-0 bill-section-title">
                    <i class="fas fa-history mr-2 text-primary"></i>Entered Bill Payments
                </h5>
                <div style="width: 280px;">
                    <input type="text" id="txtSearchPayments" class="form-control form-control-sm" placeholder="Search invoice no, type, sub-category..." oninput="filterPaymentsTable();" />
                </div>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvPaymentBatches" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-bordered bill-table mb-0"
                        DataKeyNames="PaymentBatchID" OnRowCommand="gvPaymentBatches_RowCommand" OnRowDataBound="gvPaymentBatches_RowDataBound"
                        EmptyDataText="No bill payments recorded yet.">
                        <Columns>
                            <asp:BoundField DataField="PaymentBatchID" HeaderText="ID" />
                            <asp:BoundField DataField="PaymentMode" HeaderText="Mode" />
                            <asp:BoundField DataField="MasterInvoiceNo" HeaderText="Invoice Number" />
                            <asp:BoundField DataField="TypeName" HeaderText="Bill Type" />
                            <asp:BoundField DataField="SubCategoryName" HeaderText="Sub Category" />
                            <asp:BoundField DataField="FormatType" HeaderText="Format" />
                            <asp:BoundField DataField="BillPeriodDisplay" HeaderText="Bill Period" />
                            <asp:BoundField DataField="ItemCount" HeaderText="Bills" />
                            <asp:BoundField DataField="TotalPaymentDue" HeaderText="Total Payment Due" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="TotalNetCharge" HeaderText="Total Net Charge" DataFormatString="{0:N2}" />
                            <asp:TemplateField HeaderText="Attachment">
                                <ItemTemplate>
                                    <%# string.IsNullOrEmpty(Convert.ToString(Eval("BillImagePath")))
                                        ? "<span class='text-muted small'>None</span>"
                                        : (Convert.ToString(Eval("BillImagePath")).EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
                                            ? "<span class='badge badge-danger bg-danger text-white'>PDF</span>"
                                            : "<span class='badge badge-info bg-info text-white'>Image</span>") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkViewBatch" runat="server" CommandName="ViewBatch" CommandArgument='<%# Eval("PaymentBatchID") %>'
                                        CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false" ToolTip="View Details &amp; Image">
                                        <i class="fas fa-eye"></i> View
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lnkExportExcel" runat="server" CommandName="ExportExcel" CommandArgument='<%# Eval("PaymentBatchID") %>'
                                        CssClass="btn btn-sm btn-outline-success mr-1" CausesValidation="false" ToolTip="Download Excel">
                                        <i class="fas fa-file-excel"></i> Excel
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lnkExportPdf" runat="server" CommandName="ExportPdf" CommandArgument='<%# Eval("PaymentBatchID") %>'
                                        CssClass="btn btn-sm btn-outline-danger mr-1" CausesValidation="false" ToolTip="Download PDF">
                                        <i class="fas fa-file-pdf"></i> PDF
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- BATCH DETAIL & SAVED IMAGE ROTATOR PANEL -->
        <asp:Panel ID="pnlBatchDetail" runat="server" Visible="false" CssClass="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-search-plus mr-2 text-primary"></i>
                    <asp:Label ID="lblDetailTitle" runat="server"></asp:Label>
                </h5>
                <div class="d-flex flex-wrap">
                    <asp:HiddenField ID="hfDetailBatchId" runat="server" />
                    <asp:Button ID="btnDetailExcel" runat="server" Text="Download Excel" CssClass="btn btn-sm btn-success font-weight-bold mr-2" OnClick="btnDetailExcel_Click" CausesValidation="false" />
                    <asp:Button ID="btnDetailPdf" runat="server" Text="Download PDF" CssClass="btn btn-sm btn-danger font-weight-bold mr-2" OnClick="btnDetailPdf_Click" CausesValidation="false" />
                    <asp:Button ID="btnCloseDetail" runat="server" Text="Close" CssClass="btn btn-sm btn-outline-secondary font-weight-bold" OnClick="btnCloseDetail_Click" CausesValidation="false" />
                </div>
            </div>
            <div class="card-body">
                <div class="table-responsive mb-3">
                    <asp:GridView ID="gvBatchDetailItems" runat="server" AutoGenerateColumns="true" CssClass="table table-sm table-bordered bill-table mb-0"></asp:GridView>
                </div>

                <asp:Panel ID="pnlDetailImage" runat="server" Visible="false" CssClass="border-top pt-3">
                    <div class="d-flex justify-content-between align-items-center flex-wrap mb-2">
                        <h6 class="font-weight-bold text-primary mb-0">
                            <i class="fas fa-paperclip mr-1"></i> Attached Bill File
                        </h6>
                        <div class="d-flex flex-wrap">
                            <asp:HyperLink ID="lnkOpenSavedFile" runat="server" Target="_blank" CssClass="btn btn-sm btn-outline-info mr-2" Text="Open in New Tab" Visible="false" />
                            <asp:Button ID="btnRotateSavedLeft" runat="server" Text="Rotate Left 90° & Save" CssClass="btn btn-sm btn-outline-primary mr-2" OnClick="btnRotateSavedLeft_Click" CausesValidation="false" />
                            <asp:Button ID="btnRotateSavedRight" runat="server" Text="Rotate Right 90° & Save" CssClass="btn btn-sm btn-outline-primary" OnClick="btnRotateSavedRight_Click" CausesValidation="false" />
                        </div>
                    </div>
                    <div class="img-preview-box">
                        <asp:Image ID="imgSavedBill" runat="server" AlternateText="Saved Bill Photo" />
                        <iframe id="frmSavedPdf" runat="server" visible="false" style="width:100%; height:480px; border:0;"></iframe>
                    </div>
                </asp:Panel>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        function parseNum(id) {
            var el = document.getElementById(id);
            if (!el) return 0;
            var v = parseFloat((el.value || '').replace(/,/g, ''));
            return isNaN(v) ? 0 : v;
        }

        function markManualPaid(el) {
            if (!el) return;
            el.setAttribute('data-manual', (el.value || '').trim() === '' ? '0' : '1');
        }

        function calcEdlTotals(autoFillPaid) {
            var openBal = parseNum('<%= txtEdlOpeningBal.ClientID %>');
            var elec = parseNum('<%= txtEdlElecCharge.ClientID %>');
            var fac = parseNum('<%= txtEdlFAC.ClientID %>');
            var tax = parseNum('<%= txtEdlTax.ClientID %>');
            var dr = parseNum('<%= txtEdlDrAdj.ClientID %>');
            var cr = parseNum('<%= txtEdlCrAdj.ClientID %>');
            var pay = parseNum('<%= txtEdlPayments.ClientID %>');

            var due = openBal + elec + fac + tax + dr - cr - pay;
            var net = elec + tax + dr - cr;

            var dueEl = document.getElementById('<%= txtEdlPaymentDue.ClientID %>');
            var netEl = document.getElementById('<%= txtEdlNetCharge.ClientID %>');
            var paidEl = document.getElementById('<%= txtEdlPaidAmount.ClientID %>');
            if (dueEl) dueEl.value = due.toFixed(2);
            if (netEl) netEl.value = net.toFixed(2);

            if (autoFillPaid && paidEl && paidEl.getAttribute('data-manual') !== '1') {
                var suggested = Math.max(0, Math.min(due, net));
                paidEl.value = suggested.toFixed(2);
            }

            var paidEdl = parseNum('<%= txtEdlPaidAmount.ClientID %>');
            updateOutstandingBox('<%= txtEdlOutstanding.ClientID %>', due - paidEdl);
        }

        function calcLecoOutstanding(autoFillPaid) {
            var due = parseNum('<%= txtLecoPaymentDue.ClientID %>');
            var monthly = parseNum('<%= txtLecoMonthlyCharges.ClientID %>');
            var paidEl = document.getElementById('<%= txtLecoPaidAmount.ClientID %>');

            if (autoFillPaid && paidEl && paidEl.getAttribute('data-manual') !== '1') {
                var suggested = (monthly > 0) ? Math.max(0, Math.min(due, monthly)) : Math.max(0, due);
                paidEl.value = suggested.toFixed(2);
            }

            var paid = parseNum('<%= txtLecoPaidAmount.ClientID %>');
            updateOutstandingBox('<%= txtLecoOutstanding.ClientID %>', due - paid);
        }

        function calcStdOutstanding(autoFillPaid) {
            var openBal = parseNum('<%= txtStdOpeningBal.ClientID %>');
            var charges = parseNum('<%= txtStdAmount.ClientID %>');
            var totalDue = openBal + charges;
            var paidEl = document.getElementById('<%= txtStdPaidAmount.ClientID %>');

            if (autoFillPaid && paidEl && paidEl.getAttribute('data-manual') !== '1') {
                paidEl.value = Math.max(0, charges).toFixed(2);
            }

            var paid = parseNum('<%= txtStdPaidAmount.ClientID %>');
            var tax = parseNum('<%= txtStdTax.ClientID %>');
            var totalToPay = charges;

            var totEl = document.getElementById('<%= txtStdTotalToPay.ClientID %>');
            if (totEl) totEl.value = totalToPay.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

            updateOutstandingBox('<%= txtStdOutstanding.ClientID %>', totalDue - paid);

            var maxEl = document.getElementById('<%= txtStdMaxUsage.ClientID %>');
            var excessEl = document.getElementById('<%= txtStdExcessUsage.ClientID %>');
            var alertDiv = document.getElementById('divStdExcessAlert');
            var alertTxt = document.getElementById('lblStdExcessAlertText');
            if (maxEl && excessEl) {
                var maxVal = parseFloat((maxEl.value || '').replace(/,/g, ''));
                if (!isNaN(maxVal) && maxVal >= 0) {
                    var compareVal = tax;
                    var excess = Math.max(0, compareVal - maxVal);
                    excessEl.value = excess.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    if (excess > 0.005) {
                        excessEl.style.setProperty('background-color', '#f8d7da', 'important');
                        excessEl.style.setProperty('border-color', '#dc3545', 'important');
                        excessEl.style.setProperty('color', '#842029', 'important');
                        if (alertDiv && alertTxt) {
                            alertTxt.textContent = 'Exceeds Maximum Usage Limit (Rs. ' + maxVal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + ') by Rs. ' + excess.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + '!';
                            alertDiv.style.display = 'block';
                        }
                    } else {
                        excessEl.style.setProperty('background-color', '#d1e7dd', 'important');
                        excessEl.style.setProperty('border-color', '#75b798', 'important');
                        excessEl.style.setProperty('color', '#0f5132', 'important');
                        if (alertDiv) alertDiv.style.display = 'none';
                    }
                }
            }
        }

        function updateOutstandingBox(elId, val) {
            var el = document.getElementById(elId);
            if (!el) return;
            var formatted = val.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            el.value = formatted;
            if (val > 0.005) {
                el.style.setProperty('background-color', '#fff3cd', 'important');
                el.style.setProperty('border-color', '#f0ad4e', 'important');
                el.style.setProperty('color', '#856404', 'important');
            } else {
                el.style.setProperty('background-color', '#d1e7dd', 'important');
                el.style.setProperty('border-color', '#75b798', 'important');
                el.style.setProperty('color', '#0f5132', 'important');
            }
        }

        function previewBillUpload(input) {
            var img = document.getElementById('imgBillPreview');
            var pdfFrm = document.getElementById('pdfBillPreview');
            var lbl = document.getElementById('lblNoPreview');
            var rotCtrl = document.getElementById('divImageRotateControls');
            var hf = document.getElementById('<%= hfImageRotation.ClientID %>');
            if (hf) hf.value = '0';
            updateRotationVisual(0);

            if (input && input.files && input.files[0]) {
                var file = input.files[0];
                var isPdf = (file.type === 'application/pdf') || /\.pdf$/i.test(file.name || '');
                if (isPdf) {
                    if (img) { img.style.display = 'none'; img.src = ''; }
                    if (pdfFrm) {
                        pdfFrm.src = URL.createObjectURL(file);
                        pdfFrm.style.display = 'block';
                    }
                    if (rotCtrl) rotCtrl.style.setProperty('display', 'none', 'important');
                    if (lbl) lbl.style.display = 'none';
                } else {
                    if (pdfFrm) { pdfFrm.style.display = 'none'; pdfFrm.src = ''; }
                    if (rotCtrl) rotCtrl.style.removeProperty('display');
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        if (img) {
                            img.src = e.target.result;
                            img.style.display = 'block';
                        }
                        if (lbl) lbl.style.display = 'none';
                    };
                    reader.readAsDataURL(file);
                }
            }
        }

        function rotatePreview(delta) {
            var hf = document.getElementById('<%= hfImageRotation.ClientID %>');
            var current = hf ? parseInt(hf.value || '0', 10) : 0;
            if (isNaN(current)) current = 0;
            var next = (current + delta + 360) % 360;
            if (hf) hf.value = String(next);
            updateRotationVisual(next);
        }

        function resetPreviewRotation() {
            var hf = document.getElementById('<%= hfImageRotation.ClientID %>');
            if (hf) hf.value = '0';
            updateRotationVisual(0);
        }

        function updateRotationVisual(angle) {
            var img = document.getElementById('imgBillPreview');
            var lbl = document.getElementById('lblRotAngle');
            if (img) img.style.transform = 'rotate(' + angle + 'deg)';
            if (lbl) lbl.textContent = String(angle);
        }

        document.addEventListener('DOMContentLoaded', function () {
            if (typeof updateTelBulkTotals === 'function') updateTelBulkTotals();
        });

        function calcTelBulkRow(inputEl, autoFillPay) {
            if (!inputEl) return;
            var tr = inputEl.closest('tr');
            if (!tr) return;

            var chgEl = tr.querySelector('.tel-chg');
            var taxEl = tr.querySelector('.tel-tax');
            var totEl = tr.querySelector('.tel-totchg');
            var payEl = tr.querySelector('.tel-pay');
            var maxEl = tr.querySelector('.tel-max');
            var chkEl = tr.querySelector('.tel-chk input[type="checkbox"]') || tr.querySelector('input[type="checkbox"]');

            var chg = parseFloat(((chgEl && chgEl.value) || '').replace(/,/g, '')) || 0;
            var tax = parseFloat(((taxEl && taxEl.value) || '').replace(/,/g, '')) || 0;
            var tot = chg + tax;

            if (totEl) {
                totEl.value = tot.toFixed(2);
                var maxVal = maxEl ? parseFloat((maxEl.value || '').replace(/,/g, '')) : NaN;
                if (!isNaN(maxVal) && maxVal >= 0 && tot > maxVal + 0.005) {
                    totEl.style.setProperty('background-color', '#f8d7da', 'important');
                    totEl.style.setProperty('border-color', '#dc3545', 'important');
                    totEl.style.setProperty('color', '#842029', 'important');
                } else {
                    totEl.style.setProperty('background-color', '#e8f1f8', 'important');
                    totEl.style.setProperty('border-color', '#8cb8dc', 'important');
                    totEl.style.setProperty('color', '#0d3b66', 'important');
                }
            }

            if (autoFillPay && payEl && payEl.getAttribute('data-manual') !== '1') {
                payEl.value = Math.max(0, tot).toFixed(2);
            }

            if (chkEl && (chg > 0 || tax > 0 || (payEl && (parseFloat((payEl.value || '').replace(/,/g, '')) || 0) > 0))) {
                chkEl.checked = true;
            }

            updateTelBulkTotals();
        }

        function updateTelBulkTotals() {
            var gv = document.getElementById('<%= gvTelephoneBulk.ClientID %>');
            if (!gv) return;
            var rows = gv.querySelectorAll('tbody tr[data-tel-row="1"]');
            var count = 0;
            var sumTotChg = 0;
            var sumPay = 0;

            for (var i = 0; i < rows.length; i++) {
                var r = rows[i];
                var chk = r.querySelector('input[type="checkbox"]');
                if (!chk || !chk.checked) continue;
                count++;
                var totEl = r.querySelector('.tel-totchg');
                var payEl = r.querySelector('.tel-pay');
                sumTotChg += parseFloat(((totEl && totEl.value) || '').replace(/,/g, '')) || 0;
                sumPay += parseFloat(((payEl && payEl.value) || '').replace(/,/g, '')) || 0;
            }

            var cEl = document.getElementById('lblTelBulkCount');
            var tcEl = document.getElementById('lblTelBulkTotalCharges');
            var pEl = document.getElementById('lblTelBulkTotalPayment');
            if (cEl) cEl.textContent = String(count);
            if (tcEl) tcEl.textContent = sumTotChg.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            if (pEl) pEl.textContent = sumPay.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        }

        function toggleAllTelRows(checked) {
            var gv = document.getElementById('<%= gvTelephoneBulk.ClientID %>');
            if (!gv) return;
            var rows = gv.querySelectorAll('tbody tr[data-tel-row="1"]');
            for (var i = 0; i < rows.length; i++) {
                if (rows[i].style.display === 'none') continue;
                var chk = rows[i].querySelector('input[type="checkbox"]');
                if (chk) chk.checked = checked;
            }
            updateTelBulkTotals();
        }

        function filterTelBulkGrid() {
            var input = document.getElementById('txtTelGridSearch');
            var gv = document.getElementById('<%= gvTelephoneBulk.ClientID %>');
            if (!input || !gv) return;
            var q = input.value.trim().toLowerCase();
            var rows = gv.querySelectorAll('tbody tr[data-tel-row="1"]');
            for (var i = 0; i < rows.length; i++) {
                var txt = (rows[i].getAttribute('data-search') || '').toLowerCase();
                rows[i].style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            }
        }

        function filterPaymentsTable() {
            var input = document.getElementById('txtSearchPayments');
            var gv = document.getElementById('<%= gvPaymentBatches.ClientID %>');
            if (!input || !gv) return;
            var q = input.value.trim().toLowerCase();
            var rows = gv.querySelectorAll('tbody tr[data-pay-row="1"]');
            for (var i = 0; i < rows.length; i++) {
                var txt = (rows[i].getAttribute('data-search') || '').toLowerCase();
                rows[i].style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            }
        }
    </script>
</asp:Content>
