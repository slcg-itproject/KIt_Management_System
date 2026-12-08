<%@ Page Title="Wardroom Bar - Settlement & Salary Recovery" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_Settlement_Recovery.aspx.cs" Inherits="CG_Dashboard.Bar_Settlement_Recovery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <style>
        .pos-receipt-paper {
            background: #ffffff;
            color: #111111;
            margin: 0 auto;
            padding: 12px 10px;
            border: 1px dashed #adb5bd;
            font-family: Arial, Helvetica, sans-serif;
            font-size: 11.5px;
            line-height: 1.35;
        }
        .pos-receipt-paper.roll-80 { width: 310px; max-width: 100%; }
        .pos-receipt-paper.roll-58 { width: 225px; max-width: 100%; font-size: 10.5px; }
        .pos-receipt-dashed { border-top: 1px dashed #333333; margin: 6px 0; }
        .pos-receipt-meta-row {
            display: flex;
            justify-content: space-between;
            gap: 6px;
            font-size: 11px;
            margin-bottom: 2px;
        }
        .pos-receipt-meta-row strong { text-align: right; word-break: break-word; }
        .btn-enter-focus:focus {
            box-shadow: 0 0 0 0.25rem rgba(25, 135, 84, 0.5) !important;
            outline: 2px solid #0f5132 !important;
        }
        .cash-entry-form .form-control {
            width: 100% !important;
            max-width: 100% !important;
            box-sizing: border-box;
        }
        .cash-direction-switch {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
            width: 100%;
        }
        .cash-direction-switch > input[type="radio"] {
            position: absolute;
            opacity: 0;
            pointer-events: none;
        }
        .cash-direction-switch label {
            display: block;
            width: 100%;
            margin: 0;
            padding: 9px 12px;
            border: 1.5px solid #cbd5e1;
            border-radius: 8px;
            background: #ffffff;
            color: #334155;
            font-weight: 700;
            font-size: 13px;
            text-align: center;
            cursor: pointer;
            transition: all 0.15s ease;
        }
        .cash-direction-switch input[value="Receive"]:checked + label {
            background: #198754;
            border-color: #198754;
            color: #ffffff;
            box-shadow: 0 2px 6px rgba(25, 135, 84, 0.28);
        }
        .cash-direction-switch input[value="Payment"]:checked + label {
            background: #dc3545;
            border-color: #dc3545;
            color: #ffffff;
            box-shadow: 0 2px 6px rgba(220, 53, 69, 0.28);
        }
    </style>
    <div class="container-fluid mt-3 px-4">
        <!-- HEADER & SYSTEM SELECTOR -->
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
            <div>
                <h3 class="text-primary mb-0">
                    <i class="fas fa-file-invoice-dollar me-2"></i>
                    <asp:Label ID="lblPageTitle" runat="server" Text="Wardroom Bar - Monthly Bills & Salary Recovery"></asp:Label>
                </h3>
                <small id="lblPageSubtitle" runat="server" class="text-muted">Consolidate cross-station monthly consumption, process direct settlements &amp; generate salary deduction schedules</small>
            </div>
            <div class="d-flex align-items-center flex-wrap gap-2">
                <asp:HyperLink ID="hlBackToQuickAccess" runat="server" Visible="false" NavigateUrl="~/Officers_Bar_Quick_Access.aspx" CssClass="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" ToolTip="Back to Bar Management System">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
                </asp:HyperLink>
                <asp:HyperLink ID="hlBackToCashHub" runat="server" Visible="false" CssClass="btn btn-outline-primary btn-sm font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Cash Payment Options
                </asp:HyperLink>
                <asp:HyperLink ID="hlBackToAdminHub" runat="server" Visible="false" CssClass="btn btn-outline-warning text-dark btn-sm font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Admin User
                </asp:HyperLink>
                <span class="badge px-3 py-2 fs-6 mr-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger me-1"></i> Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
                <div id="divSystemSwitcher" runat="server" visible="false" class="d-flex align-items-center gap-1">
                    <label class="fw-bold mb-0 text-secondary">System:</label>
                    <asp:DropDownList ID="ddlSystemSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSystemSelector_SelectedIndexChanged" CssClass="form-select form-select-sm fw-bold border-primary">
                        <asp:ListItem Value="Officers">Officers' Bar</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="fw-bold d-block mb-3"></asp:Label>

        <!-- TABS FOR BILLING PROCESSES -->
        <ul id="ulRecoveryTabs" runat="server" class="nav nav-pills mb-3" role="tablist">
            <li class="nav-item mr-1">
                <asp:LinkButton ID="tabBtnConsolidate" runat="server" CssClass="nav-link active font-weight-bold" OnClick="tabBtnConsolidate_Click">
                    <i class="fas fa-calculator mr-1"></i> 1. Monthly Bill Consolidation
                </asp:LinkButton>
            </li>
            <li class="nav-item mr-1">
                <asp:LinkButton ID="tabBtnDirectPay" runat="server" CssClass="nav-link font-weight-bold" OnClick="tabBtnDirectPay_Click">
                    <i class="fas fa-hand-holding-usd mr-1"></i> 2. Direct Payment Receipt
                </asp:LinkButton>
            </li>
            <li class="nav-item mr-1">
                <asp:LinkButton ID="tabBtnSalaryRecovery" runat="server" CssClass="nav-link font-weight-bold" OnClick="tabBtnSalaryRecovery_Click">
                    <i class="fas fa-file-export mr-1"></i> 3. Salary Recovery Schedule &amp; Confirmation
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnMemberHistory" runat="server" CssClass="nav-link font-weight-bold" OnClick="tabBtnMemberHistory_Click">
                    <i class="fas fa-receipt mr-1"></i> 4. Member Consumption &amp; Transaction History
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: MONTHLY BILL CONSOLIDATION -->
        <asp:Panel ID="pnlConsolidation" runat="server" Visible="true">
            <div class="card shadow-sm border-primary mb-4">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-sync-alt me-1"></i> Run Cross-Station Monthly Bill Consolidation</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Select Billing Month <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtBillingMonth" runat="server" TextMode="Month" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <asp:LinkButton ID="btnRunConsolidation" runat="server" CssClass="btn btn-primary fw-bold" OnClick="btnRunConsolidation_Click" OnClientClick="return confirm('Consolidate consumption across all stations for the selected month?');">
                                <i class="fas fa-cogs me-1"></i> Consolidate & Generate Bills
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-5 text-end">
                            <small class="text-muted d-block">Consolidation gathers POS account charges from all Coast Guard stations without duplicating transactions.</small>
                        </div>
                    </div>
                </div>
            </div>

            <!-- CONSOLIDATED BILLS SUMMARY TABLE -->
            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-list me-1"></i> Consolidated Monthly Bills Summary</strong>
                    <asp:LinkButton ID="btnExportBillsExcel" runat="server" CssClass="btn btn-outline-light btn-sm py-0" OnClick="btnExportBillsExcel_Click">
                        <i class="fas fa-file-excel me-1"></i> Export to Excel
                    </asp:LinkButton>
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvMonthlyBills" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                        OnRowCommand="gvMonthlyBills_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="BillingMonthYear" HeaderText="Month" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold" />
                            <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                            <asp:BoundField DataField="CustomerName" HeaderText="Member Name" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="PreviousOutstanding" HeaderText="Prev Bal (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-muted" />
                            <asp:BoundField DataField="CurrentConsumption" HeaderText="Bar Cons (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold" />
                            <asp:BoundField DataField="MessSubAmount" HeaderText="Mess Sub (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-info fw-bold" />
                            <asp:BoundField DataField="ConsolidatedTotal" HeaderText="Total Due (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-primary" />
                            <asp:BoundField DataField="DirectPaidAmount" HeaderText="Direct Paid (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success" />
                            <asp:BoundField DataField="ConfirmedSalaryDeduction" HeaderText="Salary Deduct (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-info" />
                            <asp:BoundField DataField="PendingRecoveryBalance" HeaderText="Pending Balance (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-danger" />
                            <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <span class='<%# GetStatusBadgeClass(Eval("BillStatus").ToString()) %>'>
                                        <%# Eval("BillStatus") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Details" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnViewBreakdown" runat="server" CommandName="ViewBreakdown" CommandArgument='<%# Eval("BillID") %>' CssClass="btn btn-outline-info btn-sm py-0 mr-1">
                                        <i class="fas fa-search-location mr-1"></i> Stations
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnViewMemberHistory" runat="server" CommandName="ViewHistory" CommandArgument='<%# Eval("BillID") %>' CssClass="btn btn-outline-primary btn-sm py-0">
                                        <i class="fas fa-list-alt mr-1"></i> Items &amp; Txns
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No monthly bills generated yet for this period. Click "Consolidate & Generate Bills" above.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: DIRECT PAYMENT RECEIPT -->
        <asp:Panel ID="pnlDirectPayment" runat="server" Visible="false">
            <div class="row g-3">
                <div class="col-lg-5">
                    <div class="card shadow-sm border-success">
                        <div class="card-header bg-success text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                            <strong class="fs-6"><i class="fas fa-cash-register mr-1"></i> Record Member Direct Payment</strong>
                            <div class="d-flex align-items-center mt-1 mt-sm-0">
                                <small class="mr-1 font-weight-bold">Bill Printer:</small>
                                <asp:DropDownList ID="ddlRecoveryPrinters" runat="server" CssClass="form-control form-control-sm mr-1" style="width: 165px; height: 26px; font-size: 11px;" AutoPostBack="true" OnSelectedIndexChanged="ddlRecoveryPrinters_SelectedIndexChanged"></asp:DropDownList>
                                <asp:DropDownList ID="ddlRecoveryPaperSize" runat="server" CssClass="form-control form-control-sm" style="width: 72px; height: 26px; font-size: 11px;" AutoPostBack="true" OnSelectedIndexChanged="ddlRecoveryPaperSize_SelectedIndexChanged">
                                    <asp:ListItem Value="80mm" Selected="True">80mm</asp:ListItem>
                                    <asp:ListItem Value="58mm">58mm</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="card-body bg-light">
                            <!-- SEARCH MEMBER -->
                            <asp:Panel ID="pnlDirectPaySearchWrap" runat="server" DefaultButton="btnSearchMember" CssClass="mb-3">
                                <label class="form-label fw-bold mb-1">Search Member (Official No / NIC / Name)</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtMemberSearch" runat="server" CssClass="form-control" placeholder="e.g. OCGN 1012"></asp:TextBox>
                                    <asp:LinkButton ID="btnSearchMember" runat="server" CssClass="btn btn-success" OnClick="btnSearchMember_Click">
                                        <i class="fas fa-search me-1"></i> Search
                                    </asp:LinkButton>
                                </div>
                            </asp:Panel>

                            <div class="mb-3">
                                <asp:DropDownList ID="ddlMemberResults" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMemberResults_SelectedIndexChanged" onkeydown="return handleMemberSelectKey(event);" Visible="false"></asp:DropDownList>
                            </div>

                            <!-- MEMBER DETAILS & OUTSTANDING -->
                            <div id="pnlPayMemberDetails" runat="server" visible="false" class="p-2 mb-3 bg-white rounded border border-success">
                                <div class="fw-bold text-dark"><asp:Label ID="lblPayMemberName" runat="server"></asp:Label></div>
                                <small class="text-muted">
                                    Official No: <strong class="text-success"><asp:Label ID="lblPayMemberOffNo" runat="server"></asp:Label></strong> | 
                                    NIC: <asp:Label ID="lblPayMemberNIC" runat="server"></asp:Label>
                                </small>
                                <div class="mt-2 p-2 bg-light rounded text-center">
                                    <span class="text-secondary fw-bold">Total Pending Bill:</span>
                                    <strong class="text-danger fs-5 ms-2">Rs. <asp:Label ID="lblPayTotalPending" runat="server" Text="0.00"></asp:Label></strong>
                                </div>
                            </div>

                            <div class="row g-2 mb-3">
                                <div class="col-6">
                                    <label class="form-label fw-bold mb-1">Amount Paid (Rs.) <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtPayAmount" runat="server" CssClass="form-control fw-bold text-end text-success fs-6" placeholder="0.00" onkeydown="return handlePayAmountKey(event);"></asp:TextBox>
                                </div>
                                <div class="col-6">
                                    <label class="form-label fw-bold mb-1">Payment Method</label>
                                    <asp:DropDownList ID="ddlPayMethod" runat="server" CssClass="form-control" onkeydown="return handlePayAmountKey(event);">
                                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                        <asp:ListItem Value="BankTransfer">Bank Transfer</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label fw-bold mb-1">Receipt Remarks / Ref</label>
                                <asp:TextBox ID="txtPayRemarks" runat="server" CssClass="form-control" placeholder="e.g. Wardroom settlement at Rohana" onkeydown="return handlePayAmountKey(event);"></asp:TextBox>
                            </div>

                            <asp:LinkButton ID="btnConfirmDirectPayment" runat="server" CssClass="btn btn-success btn-lg btn-block w-100 fw-bold shadow-sm btn-enter-focus" OnClick="btnConfirmDirectPayment_Click"
                                onkeydown="if(event && event.key === 'Enter'){ event.preventDefault(); this.click(); return false; }">
                                <i class="fas fa-check-circle me-1"></i> Issue Payment Receipt
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7">
                    <div class="card shadow-sm border-secondary h-100">
                        <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                            <strong class="fs-6"><i class="fas fa-history mr-1"></i> Recent Direct Settlements</strong>
                            <asp:LinkButton ID="btnShowPreviousRecoveries" runat="server" CssClass="btn btn-outline-light btn-sm py-0 font-weight-bold" OnClick="btnShowPreviousRecoveries_Click" CausesValidation="false">
                                <i class="fas fa-search-dollar mr-1"></i> Previous Transactions
                            </asp:LinkButton>
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvRecentRecoveries" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                                OnRowCommand="gvRecoveries_RowCommand" OnRowDataBound="gvRecoveries_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="RecoveryReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-success" />
                                    <asp:BoundField DataField="CreatedDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                    <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light" />
                                    <asp:BoundField DataField="PaymentType" HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="AmountReceived" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-success text-nowrap" />
                                    <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate><%# GetRecoveryStatusBadge(Convert.ToString(Eval("RecoveryStatus"))) %></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="OperatorLoginID" HeaderText="Collected By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                    <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnPrintRecentRecovery" runat="server" CommandName="PrintReceipt" CommandArgument='<%# Eval("RecoveryID") %>' CssClass="btn btn-outline-primary btn-sm py-0 font-weight-bold mr-1" CausesValidation="false">
                                                <i class="fas fa-print mr-1"></i> Print
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnVoidRecentRecovery" runat="server" CommandName="VoidRecovery" CommandArgument='<%# Eval("RecoveryID") %>' CssClass="btn btn-outline-danger btn-sm py-0 font-weight-bold" CausesValidation="false">
                                                <i class="fas fa-ban mr-1"></i> Void
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No direct payment receipts recorded recently.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 3: SALARY RECOVERY SCHEDULE & CONFIRMATION -->
        <asp:Panel ID="pnlSalaryRecovery" runat="server" Visible="false">
            <div class="card shadow-sm border-info mb-4">
                <div class="card-header bg-info text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-file-invoice me-1"></i> Monthly Salary Deduction Schedule Generation</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Select Billing Month</label>
                            <asp:TextBox ID="txtSalaryMonth" runat="server" TextMode="Month" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnLoadSalarySchedule" runat="server" CssClass="btn btn-info text-white fw-bold w-100" OnClick="btnLoadSalarySchedule_Click">
                                <i class="fas fa-filter me-1"></i> Filter Schedule
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnExportSalaryExcel" runat="server" CssClass="btn btn-outline-success fw-bold w-100" OnClick="btnExportSalaryExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Export Pay Sheet (Excel)
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnConfirmAllDeductions" runat="server" CssClass="btn btn-primary fw-bold w-100" OnClick="btnConfirmAllDeductions_Click" OnClientClick="return confirm('Confirm that salary deductions have been recovered from payslips? This will mark the bills as fully settled.');">
                                <i class="fas fa-check-double me-1"></i> Confirm Recoveries
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2">
                    <strong class="fs-6"><i class="fas fa-table me-1"></i> Pending Salary Recovery List</strong>
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvSalarySchedule" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                            <asp:BoundField DataField="CustomerName" HeaderText="Name" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="CustomerNIC" HeaderText="NIC No" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="BillingMonthYear" HeaderText="Month" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="PendingRecoveryBalance" HeaderText="Deduction Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-danger" />
                            <asp:BoundField DataField="BillStatus" HeaderText="Current Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No pending salary recovery records found for the selected month.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 4: MEMBER CONSUMPTION & TRANSACTION HISTORY -->
        <asp:Panel ID="pnlMemberHistory" runat="server" Visible="false">
            <div class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-user-check mr-1"></i> Customer Search &amp; Period Selection</strong>
                </div>
                <div class="card-body bg-light">
                    <asp:Panel ID="pnlHistSearchWrap" runat="server" DefaultButton="btnHistSearchCustomer">
                        <div class="row align-items-end">
                            <div class="col-lg-3 mb-2 mb-lg-0">
                                <label class="font-weight-bold small text-secondary mb-1">Search Person (Official No, Name, NIC) <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtHistCustomerSearch" runat="server" CssClass="form-control" placeholder="Official No, Name, or NIC..."></asp:TextBox>
                                    <div class="input-group-append">
                                        <asp:LinkButton ID="btnHistSearchCustomer" runat="server" CssClass="btn btn-primary font-weight-bold" OnClick="btnHistSearchCustomer_Click">
                                            <i class="fas fa-search mr-1"></i> Search
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2 mb-2 mb-lg-0">
                                <label class="font-weight-bold small text-secondary mb-1">Transaction Type</label>
                                <asp:DropDownList ID="ddlHistPaymentType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistPaymentType_SelectedIndexChanged">
                                    <asp:ListItem Value="All" Selected="True">All (Credit + Cash)</asp:ListItem>
                                    <asp:ListItem Value="MonthlyAccount">Credit (Monthly Account)</asp:ListItem>
                                    <asp:ListItem Value="Cash">Cash (Direct Cash)</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-2 mb-2 mb-lg-0">
                                <label class="font-weight-bold small text-secondary mb-1">Period Mode</label>
                                <asp:DropDownList ID="ddlHistFilterMode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistFilterMode_SelectedIndexChanged">
                                    <asp:ListItem Value="Month" Selected="True">Considering Month</asp:ListItem>
                                    <asp:ListItem Value="Period">Custom Date Period</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-3 mb-2 mb-lg-0" id="divHistMonthBox" runat="server">
                                <label class="font-weight-bold small text-secondary mb-1">Considering Month (Current / Prev)</label>
                                <div class="input-group">
                                    <div class="input-group-prepend">
                                        <asp:LinkButton ID="btnHistPrevMonth" runat="server" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnHistPrevMonth_Click" ToolTip="Previous Month">
                                            <i class="fas fa-chevron-left"></i>
                                        </asp:LinkButton>
                                    </div>
                                    <asp:TextBox ID="txtHistMonth" runat="server" TextMode="Month" CssClass="form-control font-weight-bold" AutoPostBack="true" OnTextChanged="txtHistMonth_TextChanged"></asp:TextBox>
                                    <div class="input-group-append">
                                        <asp:LinkButton ID="btnHistNextMonth" runat="server" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnHistNextMonth_Click" ToolTip="Next Month">
                                            <i class="fas fa-chevron-right"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4 mb-2 mb-lg-0" id="divHistPeriodBox" runat="server" visible="false">
                                <div class="row no-gutters">
                                    <div class="col-6 pr-1">
                                        <label class="font-weight-bold small text-secondary mb-1">From Date</label>
                                        <asp:TextBox ID="txtHistFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-6 pl-1">
                                        <label class="font-weight-bold small text-secondary mb-1">To Date</label>
                                        <asp:TextBox ID="txtHistToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2 mt-2 mt-lg-0" id="divHistLoadBtnCol" runat="server">
                                <asp:LinkButton ID="btnLoadMemberHistory" runat="server" CssClass="btn btn-info btn-block font-weight-bold text-white" OnClick="btnLoadMemberHistory_Click">
                                    <i class="fas fa-sync-alt mr-1"></i> View History
                                </asp:LinkButton>
                            </div>
                        </div>
                    </asp:Panel>

                    <div id="divHistCustomerSelectRow" runat="server" visible="false" class="mt-3">
                        <label class="font-weight-bold small text-secondary mb-1">Select Matching Customer</label>
                        <asp:DropDownList ID="ddlHistCustomerResults" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistCustomerResults_SelectedIndexChanged"></asp:DropDownList>
                    </div>

                    <div id="pnlHistSelectedCustomer" runat="server" visible="false" class="mt-3 p-3 bg-white border border-primary rounded">
                        <div class="d-flex flex-wrap justify-content-between align-items-center">
                            <div>
                                <span class="badge badge-primary mr-2">SELECTED MEMBER</span>
                                <strong class="text-dark"><asp:Label ID="lblHistCustName" runat="server"></asp:Label></strong>
                                <div class="small text-muted mt-1">
                                    Official No: <strong class="text-primary"><asp:Label ID="lblHistCustOffNo" runat="server"></asp:Label></strong> &bull;
                                    Rank: <asp:Label ID="lblHistCustRank" runat="server"></asp:Label> &bull;
                                    Station: <asp:Label ID="lblHistCustStation" runat="server"></asp:Label> &bull;
                                    NIC: <asp:Label ID="lblHistCustNIC" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="mt-2 mt-md-0">
                                <button type="button" class="btn btn-outline-secondary btn-sm font-weight-bold mr-1" onclick="printMemberHistory();">
                                    <i class="fas fa-print mr-1"></i> Print Statement
                                </button>
                                <asp:LinkButton ID="btnExportHistExcel" runat="server" CssClass="btn btn-outline-success btn-sm font-weight-bold" OnClick="btnExportHistExcel_Click">
                                    <i class="fas fa-file-excel mr-1"></i> Export Excel
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- PRINTABLE HISTORY REPORT CONTENT -->
            <div id="pnlHistReportResults" runat="server" visible="false">
                <div id="memberHistoryPrintArea">
                    <div class="d-none d-print-block text-center border-bottom pb-2 mb-3">
                        <h5 class="font-weight-bold mb-1">SRI LANKA COAST GUARD - MEMBER CONSUMPTION STATEMENT</h5>
                        <div><asp:Label ID="lblHistPrintSub" runat="server"></asp:Label></div>
                    </div>

                    <!-- KPI SUMMARY CARDS -->
                    <div class="row mb-3">
                        <div class="col-lg col-md-4 col-6 mb-2">
                            <div class="card border-left-primary shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-muted text-uppercase">Considering Period</div>
                                    <div class="font-weight-bold text-dark"><asp:Label ID="lblHistPeriodLabel" runat="server"></asp:Label></div>
                                    <div class="small text-muted"><asp:Label ID="lblHistReceiptCount" runat="server" Text="0"></asp:Label> total receipt(s)</div>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg col-md-4 col-6 mb-2">
                            <div class="card border-left-primary shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-primary text-uppercase">Credit (Monthly Acc)</div>
                                    <div class="h5 font-weight-bold text-primary mb-0">Rs. <asp:Label ID="lblHistCreditCost" runat="server" Text="0.00"></asp:Label></div>
                                    <div class="small text-muted"><asp:Label ID="lblHistCreditCount" runat="server" Text="0"></asp:Label> bill(s)</div>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg col-md-4 col-6 mb-2">
                            <div class="card border-left-success shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-success text-uppercase">Cash (Direct Cash)</div>
                                    <div class="h5 font-weight-bold text-success mb-0">Rs. <asp:Label ID="lblHistCashCost" runat="server" Text="0.00"></asp:Label></div>
                                    <div class="small text-muted"><asp:Label ID="lblHistCashCount" runat="server" Text="0"></asp:Label> bill(s)</div>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg col-md-6 col-6 mb-2">
                            <div class="card border-left-info shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-info text-uppercase">Items / Liquor Qty</div>
                                    <div class="h5 font-weight-bold text-info mb-0"><asp:Label ID="lblHistTotalQty" runat="server" Text="0"></asp:Label></div>
                                    <div class="small text-muted">Units / tots consumed</div>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg col-md-6 col-12 mb-2">
                            <div class="card border-left-danger shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-danger text-uppercase">Combined Total Cost</div>
                                    <div class="h5 font-weight-bold text-danger mb-0">Rs. <asp:Label ID="lblHistTotalCost" runat="server" Text="0.00"></asp:Label></div>
                                    <div class="small text-muted">Credit + Cash combined</div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- ITEMIZED CONSUMPTION SUMMARY -->
                    <div class="card shadow-sm border-info mb-3">
                        <div class="card-header bg-info text-white py-2">
                            <strong><i class="fas fa-wine-bottle mr-1"></i> Liquor &amp; Items Consumed Summary</strong>
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvHistItemSummary" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                <Columns>
                                    <asp:BoundField DataField="ItemName" HeaderText="Liquor / Beverage / Item" HeaderStyle-CssClass="bg-light font-weight-bold" HtmlEncode="true" />
                                    <asp:BoundField DataField="CategoryName" HeaderText="Category" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-muted" HtmlEncode="true" />
                                    <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                    <asp:BoundField DataField="CreditQty" HeaderText="Credit Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center text-primary" ItemStyle-CssClass="text-center text-primary" />
                                    <asp:BoundField DataField="CashQty" HeaderText="Cash Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center text-success" ItemStyle-CssClass="text-center text-success" />
                                    <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center font-weight-bold" ItemStyle-CssClass="text-center font-weight-bold" />
                                    <asp:BoundField DataField="AvgRate" HeaderText="Rate (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="CreditCost" HeaderText="Credit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right text-primary" ItemStyle-CssClass="text-right text-primary" />
                                    <asp:BoundField DataField="CashCost" HeaderText="Cash (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right text-success" ItemStyle-CssClass="text-right text-success" />
                                    <asp:BoundField DataField="TotalCost" HeaderText="Total Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-dark" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-3 text-muted">No consumption items found for this person in the selected period.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>

                    <!-- INDIVIDUAL TRANSACTION HISTORY DETAILS -->
                    <div class="card shadow-sm border-secondary">
                        <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                            <strong><i class="fas fa-history mr-1"></i> Individual Transaction Details (Credit &amp; Cash Receipts)</strong>
                            <span class="small">Stations: <asp:Label ID="lblHistStationsVisited" runat="server" Text="-"></asp:Label></span>
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvHistTransactions" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                <Columns>
                                    <asp:BoundField DataField="SaleDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                    <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" ItemStyle-CssClass="font-weight-bold text-primary text-nowrap" HtmlEncode="true" />
                                    <asp:TemplateField HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate><%# GetPaymentTypeBadge(Eval("CustomerType").ToString()) %></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                    <asp:BoundField DataField="ItemName" HeaderText="Liquor / Item" HeaderStyle-CssClass="bg-light font-weight-bold" HtmlEncode="true" />
                                    <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                    <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold" />
                                    <asp:BoundField DataField="UnitPrice" HeaderText="Rate (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right text-nowrap" />
                                    <asp:BoundField DataField="SubTotal" HeaderText="Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary text-nowrap" />
                                    <asp:BoundField DataField="OperatorLoginID" HeaderText="Cashier" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No individual Credit or Cash transactions recorded for this person in the selected period.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>

                <!-- PREVIOUS & ACTIVE MONTHS OVERVIEW -->
                <div class="card shadow-sm border-dark mt-3 d-print-none">
                    <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                        <strong><i class="fas fa-calendar-alt mr-1"></i> Previous &amp; Active Months Summary (Click any month to view individual transactions)</strong>
                        <span class="small text-light">Covers all Credit (Monthly Account) &amp; Cash history</span>
                    </div>
                    <div class="card-body p-0 table-responsive">
                        <asp:GridView ID="gvHistMonthHistory" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                            OnRowCommand="gvHistMonthHistory_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Month" HeaderStyle-CssClass="bg-light font-weight-bold" ItemStyle-CssClass="font-weight-bold text-nowrap">
                                    <ItemTemplate>
                                        <%# Eval("MonthDisplay") %>
                                        <%# string.Equals(Eval("MonthKey").ToString(), txtHistMonth.Text.Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(ddlHistFilterMode.SelectedValue, "Month", StringComparison.OrdinalIgnoreCase) ? "<span class='badge badge-primary ml-1'>Considering</span>" : "" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CreditBills" HeaderText="Credit Bills" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-primary" />
                                <asp:BoundField DataField="CreditTotal" HeaderText="Credit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary" />
                                <asp:BoundField DataField="CashBills" HeaderText="Cash Bills" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-success" />
                                <asp:BoundField DataField="CashTotal" HeaderText="Cash (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-success" />
                                <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                <asp:BoundField DataField="CombinedTotal" HeaderText="Total (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-dark" />
                                <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnSelectHistMonth" runat="server" CommandName="SelectMonth" CommandArgument='<%# Eval("MonthKey") %>'
                                            CssClass='<%# (string.Equals(Eval("MonthKey").ToString(), txtHistMonth.Text.Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(ddlHistFilterMode.SelectedValue, "Month", StringComparison.OrdinalIgnoreCase)) ? "btn btn-primary btn-sm py-0 font-weight-bold" : "btn btn-outline-primary btn-sm py-0 font-weight-bold" %>'>
                                            <i class="fas fa-eye mr-1"></i> View Month Details
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center py-3 text-muted">No historical transactions found for this person in any month.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- CASH PAYMENT HUB (TWO BUTTONS: INDIVIDUAL RECOVERY & CASH PAYMENT / RECEIVE) -->
        <asp:Panel ID="pnlCashHub" runat="server" Visible="false">
            <div class="row justify-content-center mt-4">
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoIndividualRecovery" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-success" style="border-radius: 12px; border-width: 2px; transition: transform 0.18s ease, box-shadow 0.18s ease;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center mr-3" style="width: 60px; height: 60px; min-width: 60px; border-radius: 12px; background: linear-gradient(135deg, #198754, #25a56a); color: #ffffff; font-size: 1.6rem;">
                                    <i class="fas fa-hand-holding-usd"></i>
                                </span>
                                <div>
                                    <h4 class="card-title font-weight-bold mb-1 text-success">Individual Recovery</h4>
                                    <p class="card-text text-muted small mb-0">Search a member, inspect pending monthly bills, record direct cash/bank settlements, and issue recovery receipts.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-success btn-lg btn-block font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Individual Recovery
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>

                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoCashPaymentReceive" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-info" style="border-radius: 12px; border-width: 2px; transition: transform 0.18s ease, box-shadow 0.18s ease;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center mr-3" style="width: 60px; height: 60px; min-width: 60px; border-radius: 12px; background: linear-gradient(135deg, #0d9488, #0891b2); color: #ffffff; font-size: 1.6rem;">
                                    <i class="fas fa-exchange-alt"></i>
                                </span>
                                <div>
                                    <h4 class="card-title font-weight-bold mb-1 text-info">Cash Payment / Receive</h4>
                                    <p class="card-text text-muted small mb-0">Record bar cash payouts (expenses, treasurer handovers, payments) or cash receipts (opening balance, cash advances, misc receipts).</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-info btn-lg btn-block text-white font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Cash Payment / Receive
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
            </div>
        </asp:Panel>

        <!-- CASH PAYMENT / RECEIVE MODULE -->
        <asp:Panel ID="pnlCashPaymentReceive" runat="server" Visible="false">
            <div class="row mb-3">
                <div class="col-md-4 mb-2">
                    <div class="card border-left-primary shadow-sm h-100">
                        <div class="card-body py-2 px-3">
                            <div class="small font-weight-bold text-primary text-uppercase">Current Station Cash Balance</div>
                            <div class="h4 font-weight-bold text-dark mb-0">Rs. <asp:Label ID="lblCashBookCurrentBalance" runat="server" Text="0.00"></asp:Label></div>
                        </div>
                    </div>
                </div>
                <div class="col-md-4 mb-2">
                    <div class="card border-left-success shadow-sm h-100">
                        <div class="card-body py-2 px-3">
                            <div class="small font-weight-bold text-success text-uppercase">Filtered Cash Receive (In +)</div>
                            <div class="h4 font-weight-bold text-success mb-0">Rs. <asp:Label ID="lblCashBookPeriodIn" runat="server" Text="0.00"></asp:Label></div>
                        </div>
                    </div>
                </div>
                <div class="col-md-4 mb-2">
                    <div class="card border-left-danger shadow-sm h-100">
                        <div class="card-body py-2 px-3">
                            <div class="small font-weight-bold text-danger text-uppercase">Filtered Cash Payment (Out -)</div>
                            <div class="h4 font-weight-bold text-danger mb-0">Rs. <asp:Label ID="lblCashBookPeriodOut" runat="server" Text="0.00"></asp:Label></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-lg-5 mb-3">
                    <div class="card shadow-sm border-primary">
                        <div id="divCashEntryHeader" runat="server" class="card-header bg-success text-white py-2">
                            <strong><i class="fas fa-money-check-alt mr-1"></i> <asp:Label ID="lblCashFormTitle" runat="server" Text="Record Cash Receive (Cash In)"></asp:Label></strong>
                        </div>
                        <div class="card-body bg-light cash-entry-form">
                            <div class="form-group mb-3">
                                <label class="font-weight-bold small text-secondary mb-2 d-block">Transaction Type <span class="text-danger">*</span></label>
                                <asp:RadioButtonList ID="rblCashDirection" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblCashDirection_SelectedIndexChanged" CssClass="cash-direction-switch">
                                    <asp:ListItem Value="Receive" Selected="True">Cash Receive (In +)</asp:ListItem>
                                    <asp:ListItem Value="Payment">Cash Payment (Out -)</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                            <div class="form-row">
                                <div class="col-sm-6 mb-3">
                                    <label class="font-weight-bold small text-secondary mb-1 d-block">Amount (Rs.) <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtCashEntryAmount" runat="server" TextMode="Number" step="0.01" min="0.01" CssClass="form-control font-weight-bold text-right" placeholder="0.00" onkeydown="if(event&&event.key==='Enter'){event.preventDefault();var el=document.getElementById('<%= txtCashDescription.ClientID %>');if(el)el.focus();return false;}"></asp:TextBox>
                                </div>
                                <div class="col-sm-6 mb-3">
                                    <label class="font-weight-bold small text-secondary mb-1 d-block">Date <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtCashEntryDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group mb-3">
                                <label class="font-weight-bold small text-secondary mb-1 d-block">Reference / Voucher No</label>
                                <asp:TextBox ID="txtCashRefNo" runat="server" MaxLength="50" CssClass="form-control" placeholder="Optional (auto-generated if left blank)" onkeydown="if(event&&event.key==='Enter'){event.preventDefault();var el=document.getElementById('<%= txtCashDescription.ClientID %>');if(el)el.focus();return false;}"></asp:TextBox>
                            </div>

                            <div class="form-group mb-3">
                                <label class="font-weight-bold small text-secondary mb-1 d-block">Reason / Remarks <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtCashDescription" runat="server" TextMode="MultiLine" Rows="3" MaxLength="300" CssClass="form-control" placeholder="Enter reason / remarks (e.g. Received cash float / Paid for bar supplies)..."></asp:TextBox>
                            </div>

                            <asp:LinkButton ID="btnSubmitCashEntry" runat="server" CssClass="btn btn-success btn-lg btn-block w-100 font-weight-bold shadow-sm" OnClick="btnSubmitCashEntry_Click">
                                <i class="fas fa-plus-circle mr-1"></i> Record Cash Receive
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7 mb-3">
                    <div class="card shadow-sm border-secondary h-100">
                        <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                            <strong><i class="fas fa-book mr-1"></i> Cash Book Transactions (Payments &amp; Receipts)</strong>
                            <div class="d-flex align-items-center mt-1 mt-sm-0">
                                <asp:LinkButton ID="btnShowPreviousCashEntries" runat="server" CssClass="btn btn-outline-light btn-sm py-0 font-weight-bold mr-1" OnClick="btnShowPreviousCashEntries_Click" CausesValidation="false">
                                    <i class="fas fa-history mr-1"></i> Previous Transactions
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnExportCashEntriesCsv" runat="server" CssClass="btn btn-outline-light btn-sm py-0" OnClick="btnExportCashEntriesCsv_Click">
                                    <i class="fas fa-file-excel mr-1"></i> Export Excel
                                </asp:LinkButton>
                            </div>
                        </div>
                        <div class="p-2 bg-light border-bottom cash-entry-form">
                            <div class="form-row align-items-end">
                                <div class="col-md-4 mb-1 mb-md-0">
                                    <label class="small font-weight-bold text-secondary mb-0 d-block">Filter</label>
                                    <asp:DropDownList ID="ddlCashListFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="btnFilterCashEntries_Click">
                                        <asp:ListItem Value="All" Selected="True">All Cash Ledger</asp:ListItem>
                                        <asp:ListItem Value="ManualOnly">Manual Payment / Receive Only</asp:ListItem>
                                        <asp:ListItem Value="CashIn">Cash In (+) Only</asp:ListItem>
                                        <asp:ListItem Value="CashOut">Cash Out (-) Only</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3 mb-1 mb-md-0">
                                    <label class="small font-weight-bold text-secondary mb-0 d-block">From</label>
                                    <asp:TextBox ID="txtCashFilterFrom" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                                <div class="col-md-3 mb-1 mb-md-0">
                                    <label class="small font-weight-bold text-secondary mb-0 d-block">To</label>
                                    <asp:TextBox ID="txtCashFilterTo" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:LinkButton ID="btnFilterCashEntries" runat="server" CssClass="btn btn-primary btn-sm btn-block font-weight-bold" OnClick="btnFilterCashEntries_Click">
                                        <i class="fas fa-filter mr-1"></i> Filter
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                        <div class="card-body p-0 table-responsive" style="max-height: 520px; overflow-y: auto;">
                            <asp:GridView ID="gvCashEntries" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0 small"
                                OnRowCommand="gvCashEntries_RowCommand" OnRowDataBound="gvCashEntries_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Date / By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <div><%# Convert.ToDateTime(Eval("TransactionDate")).ToString("yyyy-MM-dd HH:mm") %></div>
                                            <div class="text-muted" style="font-size: 10px;"><%# Server.HtmlEncode(Convert.ToString(Eval("OperatorLoginID"))) %></div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center">
                                        <ItemTemplate><%# GetCashTransTypeBadge(Eval("TransType").ToString()) %></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ReferenceNo" HeaderText="Ref No" HeaderStyle-CssClass="bg-light font-weight-bold" ItemStyle-CssClass="font-weight-bold" HtmlEncode="true" />
                                    <asp:BoundField DataField="Description" HeaderText="Reason / Description" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                    <asp:BoundField DataField="CashIn" HeaderText="In (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right text-success" ItemStyle-CssClass="text-right font-weight-bold text-success text-nowrap" />
                                    <asp:BoundField DataField="CashOut" HeaderText="Out (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right text-danger" ItemStyle-CssClass="text-right font-weight-bold text-danger text-nowrap" />
                                    <asp:BoundField DataField="Balance" HeaderText="Bal (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-dark text-nowrap" />
                                    <asp:TemplateField HeaderText="Void" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnVoidCashEntry" runat="server" CommandName="VoidCashEntry" CommandArgument='<%# Eval("CashTransID") %>' CssClass="btn btn-outline-danger btn-sm py-0 font-weight-bold" CausesValidation="false">
                                                <i class="fas fa-ban mr-1"></i> Void
                                            </asp:LinkButton>
                                            <asp:Label ID="lblCashVoidedTag" runat="server" Visible="false" CssClass="badge badge-secondary" Text="Voided"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No cash transactions found for the selected filter.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- ADMIN USER HUB (MESS SUB AMOUNT & MONTHLY RECOVERY SALE) -->
        <asp:Panel ID="pnlAdminHub" runat="server" Visible="false">
            <div class="row justify-content-center mt-4">
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoMessSubAmount" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-warning" style="border-radius: 12px; border-width: 2px; transition: transform 0.18s ease, box-shadow 0.18s ease;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center mr-3" style="width: 60px; height: 60px; min-width: 60px; border-radius: 12px; background: linear-gradient(135deg, #b45309, #f59e0b); color: #ffffff; font-size: 1.6rem;">
                                    <i class="fas fa-users-cog"></i>
                                </span>
                                <div>
                                    <h4 class="card-title font-weight-bold mb-1" style="color: #b45309;">Mess Sub Amount</h4>
                                    <p class="card-text text-muted small mb-0">Enter monthly Mess Sub amount, select all or specific personnel, and deduct from their monthly bills for the considering month.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-warning btn-lg btn-block text-dark font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Mess Sub Amount
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoMonthlyRecoverySale" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-primary" style="border-radius: 12px; border-width: 2px; transition: transform 0.18s ease, box-shadow 0.18s ease;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center mr-3" style="width: 60px; height: 60px; min-width: 60px; border-radius: 12px; background: linear-gradient(135deg, #1a5276, #0d6efd); color: #ffffff; font-size: 1.6rem;">
                                    <i class="fas fa-file-invoice-dollar"></i>
                                </span>
                                <div>
                                    <h4 class="card-title font-weight-bold mb-1 text-primary">Generate Monthly Recovery Sale</h4>
                                    <p class="card-text text-muted small mb-0">Generate monthly POS recovery &amp; deduction report, view previous months, print, export Excel, or void a generated month.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-lg btn-block text-white font-weight-bold w-100">
                                    <i class="fas fa-arrow-right mr-1"></i> Open Monthly Recovery Sale
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
            </div>
        </asp:Panel>

        <!-- ADMIN: MESS SUB AMOUNT & MEMBER DEDUCTION -->
        <asp:Panel ID="pnlMessSubManager" runat="server" Visible="false">
            <div class="card shadow-sm border-warning mb-3">
                <div class="card-header text-dark py-2 d-flex justify-content-between align-items-center flex-wrap" style="background-color: #fef3c7;">
                    <strong><i class="fas fa-coins mr-1 text-warning"></i> Set Mess Sub Amount &amp; Considering Month</strong>
                    <small class="text-muted">Selected members will be charged the set Mess Sub Amount on their monthly bill for the selected month.</small>
                </div>
                <div class="card-body bg-light cash-entry-form">
                    <div class="form-row align-items-end">
                        <div class="col-md-3 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-secondary mb-1 d-block">Considering Month <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <div class="input-group-prepend">
                                    <asp:LinkButton ID="btnMessSubPrevMonth" runat="server" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnMessSubPrevMonth_Click" CausesValidation="false" ToolTip="Previous Month">
                                        <i class="fas fa-chevron-left"></i>
                                    </asp:LinkButton>
                                </div>
                                <asp:TextBox ID="txtMessSubMonth" runat="server" TextMode="Month" CssClass="form-control font-weight-bold" AutoPostBack="true" OnTextChanged="txtMessSubMonth_TextChanged"></asp:TextBox>
                                <div class="input-group-append">
                                    <asp:LinkButton ID="btnMessSubNextMonth" runat="server" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnMessSubNextMonth_Click" CausesValidation="false" ToolTip="Next Month">
                                        <i class="fas fa-chevron-right"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-secondary mb-1 d-block">Mess Sub Amount (Rs.) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtMessSubAmount" runat="server" TextMode="Number" step="0.01" min="0.01" CssClass="form-control font-weight-bold text-right text-primary" placeholder="0.00" oninput="updateMessSubPreviewTotal();"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="small font-weight-bold text-secondary mb-1 d-block">Remarks / Subscription Note</label>
                            <asp:TextBox ID="txtMessSubRemarks" runat="server" MaxLength="220" CssClass="form-control" Text="Monthly Mess Subscription" placeholder="Optional remarks..."></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                    <strong><i class="fas fa-user-friends mr-1"></i> Select Personnel / Members for Mess Sub Deduction</strong>
                    <small>Move individual or all members from Left (All Members) to Right (Selected Members)</small>
                </div>
                <div class="card-body bg-light">
                    <div class="row align-items-stretch">
                        <!-- LEFT PANEL: ALL MEMBERS -->
                        <div class="col-lg-5 mb-3 mb-lg-0">
                            <div class="card h-100 border-secondary">
                                <div class="card-header bg-secondary text-white py-1 d-flex justify-content-between align-items-center">
                                    <strong class="small"><i class="fas fa-users mr-1"></i> All Members</strong>
                                    <span class="badge badge-light text-dark"><asp:Label ID="lblAvailableMembersCount" runat="server" Text="0"></asp:Label> available</span>
                                </div>
                                <div class="p-2 bg-white border-bottom cash-entry-form">
                                    <div class="form-row align-items-end">
                                        <div class="col-5 mb-1">
                                            <asp:DropDownList ID="ddlMessSubStationFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="btnFilterMessSubLeft_Click"></asp:DropDownList>
                                        </div>
                                        <div class="col-5 mb-1">
                                            <asp:TextBox ID="txtMessSubSearchLeft" runat="server" CssClass="form-control form-control-sm" placeholder="Filter Off No / Name / NIC..."></asp:TextBox>
                                        </div>
                                        <div class="col-2 mb-1">
                                            <asp:LinkButton ID="btnFilterMessSubLeft" runat="server" CssClass="btn btn-outline-primary btn-sm btn-block font-weight-bold" OnClick="btnFilterMessSubLeft_Click" CausesValidation="false" ToolTip="Filter Left List">
                                                <i class="fas fa-filter"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body p-2">
                                    <asp:ListBox ID="lbAvailableMembers" runat="server" SelectionMode="Multiple" Rows="14" CssClass="form-control form-control-sm w-100" style="width: 100%; max-width: 100%; min-height: 315px; font-size: 12px;"></asp:ListBox>
                                </div>
                            </div>
                        </div>

                        <!-- CENTER MOVE BUTTONS -->
                        <div class="col-lg-2 d-flex flex-column justify-content-center align-items-stretch mb-3 mb-lg-0 px-lg-2">
                            <asp:LinkButton ID="btnMoveSelectedToRight" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold mb-2" OnClick="btnMoveSelectedToRight_Click" CausesValidation="false">
                                Add Selected <i class="fas fa-angle-right ml-1"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnMoveAllToRight" runat="server" CssClass="btn btn-outline-primary btn-sm font-weight-bold mb-3" OnClick="btnMoveAllToRight_Click" CausesValidation="false">
                                Select All <i class="fas fa-angle-double-right ml-1"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnMoveSelectedToLeft" runat="server" CssClass="btn btn-outline-danger btn-sm font-weight-bold mb-2" OnClick="btnMoveSelectedToLeft_Click" CausesValidation="false">
                                <i class="fas fa-angle-left mr-1"></i> Remove Selected
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnMoveAllToLeft" runat="server" CssClass="btn btn-outline-secondary btn-sm font-weight-bold" OnClick="btnMoveAllToLeft_Click" CausesValidation="false">
                                <i class="fas fa-angle-double-left mr-1"></i> Remove All
                            </asp:LinkButton>
                        </div>

                        <!-- RIGHT PANEL: SELECTED MEMBERS -->
                        <div class="col-lg-5">
                            <div class="card h-100 border-success">
                                <div class="card-header bg-success text-white py-1 d-flex justify-content-between align-items-center">
                                    <strong class="small"><i class="fas fa-user-check mr-1"></i> Selected Members (To Deduct)</strong>
                                    <span class="badge badge-light text-dark"><asp:Label ID="lblSelectedMembersCount" runat="server" Text="0"></asp:Label> selected</span>
                                </div>
                                <div class="p-2 bg-white border-bottom small text-muted">
                                    Personnel listed below will have the Mess Sub Amount deducted for <strong class="text-dark"><asp:Label ID="lblMessSubTargetMonth" runat="server"></asp:Label></strong>.
                                </div>
                                <div class="card-body p-2">
                                    <asp:ListBox ID="lbSelectedMembers" runat="server" SelectionMode="Multiple" Rows="15" CssClass="form-control form-control-sm w-100" style="width: 100%; max-width: 100%; min-height: 300px; font-size: 12px;"></asp:ListBox>
                                </div>
                                <div class="p-2 bg-light border-top">
                                    <div class="small font-weight-bold text-secondary mb-1"><i class="fas fa-user-plus mr-1"></i>Add Unregistered Member</div>
                                    <div class="form-row align-items-center">
                                        <div class="col-4 mb-1 mb-sm-0">
                                            <asp:TextBox ID="txtMessSubUnregOffNo" runat="server" CssClass="form-control form-control-sm" MaxLength="50" placeholder="Official No *"></asp:TextBox>
                                        </div>
                                        <div class="col-5 mb-1 mb-sm-0">
                                            <asp:TextBox ID="txtMessSubUnregName" runat="server" CssClass="form-control form-control-sm" MaxLength="150" placeholder="Full Name *"></asp:TextBox>
                                        </div>
                                        <div class="col-3">
                                            <asp:LinkButton ID="btnAddMessSubUnregMember" runat="server" CssClass="btn btn-warning btn-sm btn-block font-weight-bold" OnClick="btnAddMessSubUnregMember_Click" CausesValidation="false">
                                                <i class="fas fa-plus"></i> Add
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:Label ID="lblMessSubStatusAlert" runat="server" CssClass="d-block mt-3"></asp:Label>

                    <div class="mt-2 p-3 bg-white border border-primary rounded d-flex flex-wrap justify-content-between align-items-center">
                        <div class="mb-2 mb-md-0">
                            <span class="text-secondary font-weight-bold">Estimated Deduction Total:</span>
                            <span class="ml-2 font-weight-bold text-dark"><asp:Label ID="lblSelectedSummaryCount" runat="server" Text="0"></asp:Label> member(s)</span>
                            <span class="mx-1">&times;</span>
                            <span class="font-weight-bold text-primary">Rs. <asp:Label ID="lblMessSubPreviewRate" runat="server" Text="0.00"></asp:Label></span>
                            <span class="mx-1">=</span>
                            <strong class="text-danger fs-5">Rs. <asp:Label ID="lblMessSubPreviewTotal" runat="server" Text="0.00"></asp:Label></strong>
                        </div>
                        <asp:LinkButton ID="btnApplyMessSubAmount" runat="server" CssClass="btn btn-success btn-lg font-weight-bold shadow-sm" OnClick="btnApplyMessSubAmount_Click"
                            OnClientClick="return confirmMessSubDeduction();">
                            <i class="fas fa-check-circle mr-1"></i> Deduct Mess Sub Amount
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <!-- APPLIED MESS SUB DEDUCTIONS FOR CONSIDERING MONTH -->
            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center flex-wrap">
                    <strong><i class="fas fa-list-alt mr-1"></i> Applied Mess Sub Deductions for <asp:Label ID="lblMessSubGridMonth" runat="server"></asp:Label></strong>
                    <div class="d-flex align-items-center flex-wrap mt-1 mt-sm-0">
                        <span class="small mr-3">Total Month Mess Sub: <strong>Rs. <asp:Label ID="lblMessSubGridTotal" runat="server" Text="0.00"></asp:Label></strong></span>
                        <asp:LinkButton ID="btnShowMessSubHistory" runat="server" CssClass="btn btn-outline-light btn-sm py-0 font-weight-bold mr-2" OnClick="btnShowMessSubHistory_Click" CausesValidation="false">
                            <i class="fas fa-history mr-1"></i> Transaction History
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnVoidWholeMessSubMonth" runat="server" Visible="false" CssClass="btn btn-danger btn-sm py-0 font-weight-bold" OnClick="btnVoidWholeMessSubMonth_Click" CausesValidation="false">
                            <i class="fas fa-ban mr-1"></i> Void Whole Month
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvMonthMessSubs" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                        OnRowCommand="gvMonthMessSubs_RowCommand" OnRowDataBound="gvMonthMessSubs_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="BillingMonthYear" HeaderText="Month" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold text-nowrap" />
                            <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" ItemStyle-CssClass="font-weight-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="CustomerName" HeaderText="Member Name" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                            <asp:BoundField DataField="RankRate" HeaderText="Rank" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                            <asp:BoundField DataField="Station" HeaderText="Station" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                            <asp:BoundField DataField="MessSubAmount" HeaderText="Mess Sub (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-danger text-nowrap" />
                            <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                <ItemTemplate><%# GetMessSubStatusBadge(Convert.ToString(Eval("SubStatus"))) %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Remarks" HeaderText="Remarks" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                            <asp:BoundField DataField="AppliedByNIC" HeaderText="Applied By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="AppliedDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:TemplateField HeaderText="Void" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnVoidMessSubMember" runat="server" CommandName="VoidMessSub" CommandArgument='<%# Eval("MessSubID") %>'
                                        CssClass="btn btn-outline-danger btn-sm py-0 font-weight-bold" CausesValidation="false">
                                        <i class="fas fa-ban mr-1"></i> Void
                                    </asp:LinkButton>
                                    <asp:Label ID="lblMessSubVoidedTag" runat="server" Visible="false" CssClass="badge badge-secondary" Text="Voided"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No Mess Sub deductions applied yet for the considering month.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- STATION BREAKDOWN MODAL -->
        <div id="pnlBreakdownModal" runat="server" visible="false">
            <div class="modal fade show d-block" tabindex="-1" style="background: rgba(0,0,0,0.6);">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content shadow-lg">
                        <div class="modal-header bg-dark text-white py-2">
                            <h5 class="modal-title fs-6 mb-0"><i class="fas fa-map-marked-alt mr-1"></i> Cross-Station Consumption Breakdown</h5>
                            <asp:LinkButton ID="btnCloseBreakdownModal" runat="server" CssClass="close text-white" OnClick="btnCloseBreakdownModal_Click" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                        <div class="modal-body p-0">
                            <div class="p-3 bg-light border-bottom">
                                <div class="font-weight-bold"><asp:Label ID="lblModalMemberName" runat="server"></asp:Label></div>
                                <small class="text-muted">Month: <asp:Label ID="lblModalMonth" runat="server"></asp:Label></small>
                            </div>
                            <asp:GridView ID="gvModalBreakdown" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped mb-0">
                                <Columns>
                                    <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" />
                                    <asp:BoundField DataField="BaseName" HeaderText="Base" HeaderStyle-CssClass="bg-light" />
                                    <asp:BoundField DataField="LocationSubTotal" HeaderText="Consumption (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="modal-footer py-1">
                            <asp:LinkButton ID="btnCloseModalBtn" runat="server" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseBreakdownModal_Click">Close</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- DIRECT RECOVERY PAYMENT RECEIPT PRINT MODAL -->
        <div id="pnlRecoveryBillModal" runat="server" visible="false">
            <div class="modal fade show d-block" tabindex="-1" style="background: rgba(0,0,0,0.65); overflow-y: auto;">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content shadow-lg border-primary">
                        <div class="modal-header bg-primary text-white py-2">
                            <h5 class="modal-title mb-0"><i class="fas fa-receipt mr-1"></i> Recovery Payment Receipt (<asp:Label ID="lblRecBillPaperBadge" runat="server" Text="80mm"></asp:Label>)</h5>
                            <asp:LinkButton ID="btnCloseRecoveryBillX" runat="server" CssClass="close text-white" OnClick="btnCloseRecoveryBillModal_Click" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                        <div class="modal-body bg-light">
                            <asp:HiddenField ID="hfActiveRecoveryId" runat="server" />
                            <asp:HiddenField ID="hfActiveRecoveryIsReprint" runat="server" />
                            <asp:Label ID="lblRecBillModalNotice" runat="server" Visible="false" CssClass="d-block mb-2"></asp:Label>

                            <div id="recoveryBillPrintArea" runat="server" class="pos-receipt-paper roll-80 shadow-sm">
                                <div class="text-center">
                                    <div class="font-weight-bold" style="font-size: 13px; letter-spacing: 0.3px;">SRI LANKA COAST GUARD</div>
                                    <div class="font-weight-bold text-uppercase" style="font-size: 11.5px;"><asp:Label ID="lblRecBillBarTitle" runat="server"></asp:Label></div>
                                    <div style="font-size: 10.5px;">STATION: <asp:Label ID="lblRecBillStation" runat="server"></asp:Label></div>
                                    <div class="font-weight-bold mt-1" style="font-size: 10.5px;">DIRECT RECOVERY / PAYMENT RECEIPT</div>
                                    <div id="divRecBillReprintWatermark" runat="server" visible="false" class="font-weight-bold mt-1" style="font-size: 10px;">
                                        *** REPRINT / DUPLICATE ***
                                    </div>
                                </div>

                                <div class="pos-receipt-dashed"></div>

                                <div>
                                    <div class="pos-receipt-meta-row">
                                        <span>Receipt No:</span>
                                        <strong><asp:Label ID="lblRecBillReceiptNo" runat="server"></asp:Label></strong>
                                    </div>
                                    <div class="pos-receipt-meta-row">
                                        <span>Date &amp; Time:</span>
                                        <strong><asp:Label ID="lblRecBillDateTime" runat="server"></asp:Label></strong>
                                    </div>
                                    <div class="pos-receipt-meta-row">
                                        <span>Payment Method:</span>
                                        <strong><asp:Label ID="lblRecBillPayType" runat="server"></asp:Label></strong>
                                    </div>
                                    <div class="pos-receipt-meta-row" id="divRecBillOffNoRow" runat="server">
                                        <span>Official No:</span>
                                        <strong><asp:Label ID="lblRecBillOffNo" runat="server"></asp:Label></strong>
                                    </div>
                                    <div class="pos-receipt-meta-row">
                                        <span>Member Name:</span>
                                        <strong><asp:Label ID="lblRecBillMemberName" runat="server"></asp:Label></strong>
                                    </div>
                                </div>

                                <div class="pos-receipt-dashed"></div>

                                <div class="d-flex justify-content-between align-items-center font-weight-bold" style="font-size: 13px; margin: 4px 0;">
                                    <span>AMOUNT PAID:</span>
                                    <span style="font-size: 14px;">Rs. <asp:Label ID="lblRecBillAmountPaid" runat="server"></asp:Label></span>
                                </div>
                                <div class="d-flex justify-content-between" style="font-size: 11px;">
                                    <span>Remaining Pending Bal:</span>
                                    <strong>Rs. <asp:Label ID="lblRecBillPendingBalance" runat="server"></asp:Label></strong>
                                </div>
                                <div id="divRecBillRemarksRow" runat="server" visible="false" class="mt-1" style="font-size: 10.5px;">
                                    <strong>Remarks:</strong> <asp:Label ID="lblRecBillRemarks" runat="server"></asp:Label>
                                </div>

                                <div class="pos-receipt-dashed"></div>

                                <div style="font-size: 10px; margin-top: 18px;">
                                    <div style="border-top: 1px dashed #111111; width: 145px; margin-bottom: 2px;"></div>
                                    <div>Member Signature</div>
                                    <div style="margin-top: 6px;">Issued By: <asp:Label ID="lblRecBillOperator" runat="server"></asp:Label></div>
                                    <div class="text-center font-weight-bold" style="margin-top: 8px; font-size: 11px;">*** THANK YOU ***</div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer bg-light d-flex justify-content-between align-items-center py-2">
                            <button type="button" class="btn btn-outline-secondary btn-sm font-weight-bold" onclick="printRecoveryBillArea();">
                                <i class="fas fa-desktop mr-1"></i> Browser Print
                            </button>
                            <div>
                                <asp:LinkButton ID="btnPrintRecoveryThermal" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold mr-1" OnClick="btnPrintRecoveryThermal_Click" CausesValidation="false"
                                    onkeydown="if(event && event.key === 'Enter'){ event.preventDefault(); this.click(); return false; }">
                                    <i class="fas fa-print mr-1"></i> Print Bill
                                </asp:LinkButton>
                                <asp:Button ID="btnCloseRecoveryBillModal" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseRecoveryBillModal_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- PREVIOUS DIRECT RECOVERY TRANSACTIONS MODAL -->
        <div id="pnlPreviousRecoveriesModal" runat="server" visible="false">
            <div class="modal fade show d-block" tabindex="-1" style="background: rgba(0,0,0,0.65); overflow-y: auto;">
                <div class="modal-dialog modal-xl modal-dialog-centered">
                    <div class="modal-content shadow-lg">
                        <div class="modal-header bg-dark text-white py-2">
                            <h5 class="modal-title mb-0"><i class="fas fa-history mr-1"></i> Previous Direct Recovery Transactions</h5>
                            <asp:LinkButton ID="btnClosePrevRecoveriesX" runat="server" CssClass="close text-white" OnClick="btnClosePreviousRecoveries_Click" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                        <div class="modal-body bg-light">
                            <asp:Label ID="lblPrevRecModalAlert" runat="server" CssClass="d-block mb-2"></asp:Label>
                            <asp:Panel ID="pnlPrevRecFilterWrap" runat="server" DefaultButton="btnSearchPreviousRecoveries" CssClass="card card-body p-2 mb-3 bg-white border">
                                <div class="row align-items-end no-gutters">
                                    <div class="col-md-3 pr-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1">From Date</label>
                                        <asp:TextBox ID="txtPrevRecFromDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3 px-md-1 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1">To Date</label>
                                        <asp:TextBox ID="txtPrevRecToDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4 px-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1">Member / Official No / Receipt No</label>
                                        <asp:TextBox ID="txtPrevRecSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Search Receipt No, Official No, Name, NIC..."></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 pl-md-1">
                                        <asp:LinkButton ID="btnSearchPreviousRecoveries" runat="server" CssClass="btn btn-primary btn-sm btn-block font-weight-bold" OnClick="btnSearchPreviousRecoveries_Click" CausesValidation="false">
                                            <i class="fas fa-search mr-1"></i> Search
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="table-responsive bg-white border rounded" style="max-height: 430px; overflow-y: auto;">
                                <asp:GridView ID="gvPreviousRecoveries" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                                    OnRowCommand="gvRecoveries_RowCommand" OnRowDataBound="gvRecoveries_RowDataBound">
                                    <Columns>
                                        <asp:BoundField DataField="RecoveryReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light font-weight-bold text-success" ItemStyle-CssClass="font-weight-bold text-success text-nowrap" />
                                        <asp:BoundField DataField="CreatedDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="text-nowrap" />
                                        <asp:BoundField DataField="CustomerName" HeaderText="Member Name" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                        <asp:BoundField DataField="PaymentType" HeaderText="Method" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="AmountReceived" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-success text-nowrap" />
                                        <asp:BoundField DataField="OperatorLoginID" HeaderText="Collected By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                            <ItemTemplate><%# GetRecoveryStatusBadge(Convert.ToString(Eval("RecoveryStatus"))) %></ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnPrevPrintRecovery" runat="server" CommandName="PrintReceipt" CommandArgument='<%# Eval("RecoveryID") %>' CssClass="btn btn-outline-primary btn-sm py-0 font-weight-bold mr-1" CausesValidation="false">
                                                    <i class="fas fa-print mr-1"></i> Print
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnPrevVoidRecovery" runat="server" CommandName="VoidRecovery" CommandArgument='<%# Eval("RecoveryID") %>' CssClass="btn btn-outline-danger btn-sm py-0 font-weight-bold" CausesValidation="false">
                                                    <i class="fas fa-ban mr-1"></i> Void
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-4 text-muted">No recovery transactions found for the selected filter.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="modal-footer py-2">
                            <asp:Button ID="btnClosePrevRecoveriesModal" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnClosePreviousRecoveries_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- PREVIOUS CASH PAYMENT / RECEIVE TRANSACTIONS MODAL -->
        <div id="pnlPreviousCashModal" runat="server" visible="false">
            <div class="modal fade show d-block" tabindex="-1" style="background: rgba(0,0,0,0.65); overflow-y: auto;">
                <div class="modal-dialog modal-xl modal-dialog-centered">
                    <div class="modal-content shadow-lg">
                        <div class="modal-header bg-dark text-white py-2">
                            <h5 class="modal-title mb-0"><i class="fas fa-history mr-1"></i> Previous Cash Payment / Receive Transactions</h5>
                            <asp:LinkButton ID="btnClosePrevCashX" runat="server" CssClass="close text-white" OnClick="btnClosePreviousCashEntries_Click" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                        <div class="modal-body bg-light">
                            <asp:Label ID="lblPrevCashModalAlert" runat="server" CssClass="d-block mb-2"></asp:Label>
                            <asp:Panel ID="pnlPrevCashFilterWrap" runat="server" DefaultButton="btnSearchPreviousCashEntries" CssClass="card card-body p-2 mb-3 bg-white border cash-entry-form">
                                <div class="form-row align-items-end">
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">From Date</label>
                                        <asp:TextBox ID="txtPrevCashFromDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">To Date</label>
                                        <asp:TextBox ID="txtPrevCashToDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">Transaction Filter</label>
                                        <asp:DropDownList ID="ddlPrevCashFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="btnSearchPreviousCashEntries_Click">
                                            <asp:ListItem Value="ManualOnly" Selected="True">Cash Payment &amp; Receive Only</asp:ListItem>
                                            <asp:ListItem Value="All">All Cash Ledger</asp:ListItem>
                                            <asp:ListItem Value="CashIn">Cash In (+) Only</asp:ListItem>
                                            <asp:ListItem Value="CashOut">Cash Out (-) Only</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-3 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">Search Ref / Reason / By</label>
                                        <asp:TextBox ID="txtPrevCashSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Ref No, Reason, Remarks..."></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:LinkButton ID="btnSearchPreviousCashEntries" runat="server" CssClass="btn btn-primary btn-sm btn-block font-weight-bold" OnClick="btnSearchPreviousCashEntries_Click" CausesValidation="false">
                                            <i class="fas fa-search mr-1"></i> Search
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="table-responsive bg-white border rounded" style="max-height: 430px; overflow-y: auto;">
                                <asp:GridView ID="gvPreviousCashEntries" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                                    OnRowCommand="gvCashEntries_RowCommand" OnRowDataBound="gvCashEntries_RowDataBound">
                                    <Columns>
                                        <asp:BoundField DataField="TransactionDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:TemplateField HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                            <ItemTemplate><%# GetCashTransTypeBadge(Eval("TransType").ToString()) %></ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ReferenceNo" HeaderText="Ref No" HeaderStyle-CssClass="bg-light font-weight-bold" ItemStyle-CssClass="font-weight-bold text-nowrap" HtmlEncode="true" />
                                        <asp:BoundField DataField="Description" HeaderText="Reason / Description" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                        <asp:BoundField DataField="CashIn" HeaderText="Cash In (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right text-success" ItemStyle-CssClass="text-right font-weight-bold text-success text-nowrap" />
                                        <asp:BoundField DataField="CashOut" HeaderText="Cash Out (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right text-danger" ItemStyle-CssClass="text-right font-weight-bold text-danger text-nowrap" />
                                        <asp:BoundField DataField="Balance" HeaderText="Balance (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-dark text-nowrap" />
                                        <asp:BoundField DataField="OperatorLoginID" HeaderText="By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                        <asp:TemplateField HeaderText="Void" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnPrevVoidCashEntry" runat="server" CommandName="VoidCashEntry" CommandArgument='<%# Eval("CashTransID") %>' CssClass="btn btn-outline-danger btn-sm py-0 font-weight-bold" CausesValidation="false">
                                                    <i class="fas fa-ban mr-1"></i> Void
                                                </asp:LinkButton>
                                                <asp:Label ID="lblPrevCashVoidedTag" runat="server" Visible="false" CssClass="badge badge-secondary" Text="Voided"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-4 text-muted">No previous cash transactions found for the selected filter.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="modal-footer py-2">
                            <asp:Button ID="btnClosePrevCashModal" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnClosePreviousCashEntries_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- MESS SUB TRANSACTION HISTORY MODAL -->
        <div id="pnlMessSubHistoryModal" runat="server" visible="false">
            <div class="modal fade show d-block" tabindex="-1" style="background: rgba(0,0,0,0.65); overflow-y: auto;">
                <div class="modal-dialog modal-xl modal-dialog-centered">
                    <div class="modal-content shadow-lg">
                        <div class="modal-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                            <h5 class="modal-title mb-0"><i class="fas fa-history mr-1"></i> Mess Sub Transaction History</h5>
                            <asp:LinkButton ID="btnCloseMessSubHistoryX" runat="server" CssClass="close text-white" OnClick="btnCloseMessSubHistory_Click" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                        <div class="modal-body bg-light">
                            <asp:Label ID="lblHistMessAlert" runat="server" CssClass="d-block mb-2"></asp:Label>
                            <asp:Panel ID="pnlHistMessFilterWrap" runat="server" DefaultButton="btnSearchMessSubHistory" CssClass="card card-body p-2 mb-2 bg-white border cash-entry-form">
                                <div class="form-row align-items-end">
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">From Month</label>
                                        <asp:TextBox ID="txtHistMessFromMonth" runat="server" TextMode="Month" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">To Month</label>
                                        <asp:TextBox ID="txtHistMessToMonth" runat="server" TextMode="Month" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">Status</label>
                                        <asp:DropDownList ID="ddlHistMessStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="btnSearchMessSubHistory_Click">
                                            <asp:ListItem Value="All" Selected="True">All (Active + Voided)</asp:ListItem>
                                            <asp:ListItem Value="Active">Active Only</asp:ListItem>
                                            <asp:ListItem Value="Voided">Voided Only</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4 mb-2 mb-md-0">
                                        <label class="small font-weight-bold text-secondary mb-1 d-block">Search Member / Official No / Station / Remarks</label>
                                        <asp:TextBox ID="txtHistMessSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Official No, Name, NIC, Station, Remarks..."></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:LinkButton ID="btnSearchMessSubHistory" runat="server" CssClass="btn btn-primary btn-sm btn-block font-weight-bold" OnClick="btnSearchMessSubHistory_Click" CausesValidation="false">
                                            <i class="fas fa-search mr-1"></i> Search
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="d-flex flex-wrap justify-content-between align-items-center mb-2 px-1 small">
                                <div>
                                    <strong>Records:</strong> <asp:Label ID="lblHistMessCount" runat="server" Text="0"></asp:Label> &bull;
                                    <strong class="text-success">Active Total: Rs. <asp:Label ID="lblHistMessActiveTotal" runat="server" Text="0.00"></asp:Label></strong> &bull;
                                    <strong class="text-danger">Voided Total: Rs. <asp:Label ID="lblHistMessVoidedTotal" runat="server" Text="0.00"></asp:Label></strong>
                                </div>
                                <asp:LinkButton ID="btnExportMessSubHistoryCsv" runat="server" CssClass="btn btn-outline-success btn-sm py-0 font-weight-bold" OnClick="btnExportMessSubHistoryCsv_Click" CausesValidation="false">
                                    <i class="fas fa-file-excel mr-1"></i> Export Excel
                                </asp:LinkButton>
                            </div>

                            <div class="table-responsive bg-white border rounded" style="max-height: 420px; overflow-y: auto;">
                                <asp:GridView ID="gvMessSubHistory" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                                    OnRowCommand="gvMonthMessSubs_RowCommand" OnRowDataBound="gvMonthMessSubs_RowDataBound">
                                    <Columns>
                                        <asp:BoundField DataField="BillingMonthYear" HeaderText="Month" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold text-nowrap" />
                                        <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" ItemStyle-CssClass="font-weight-bold text-primary text-nowrap" />
                                        <asp:BoundField DataField="CustomerName" HeaderText="Member Name" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                        <asp:BoundField DataField="RankRate" HeaderText="Rank" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                        <asp:BoundField DataField="Station" HeaderText="Station" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                        <asp:BoundField DataField="MessSubAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-danger text-nowrap" />
                                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                            <ItemTemplate><%# GetMessSubStatusBadge(Convert.ToString(Eval("SubStatus"))) %></ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                        <asp:BoundField DataField="AppliedByNIC" HeaderText="Applied By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="AppliedDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:TemplateField HeaderText="Void" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnHistVoidMessSubMember" runat="server" CommandName="VoidMessSub" CommandArgument='<%# Eval("MessSubID") %>'
                                                    CssClass="btn btn-outline-danger btn-sm py-0 font-weight-bold" CausesValidation="false">
                                                    <i class="fas fa-ban mr-1"></i> Void
                                                </asp:LinkButton>
                                                <asp:Label ID="lblHistMessSubVoidedTag" runat="server" Visible="false" CssClass="badge badge-secondary" Text="Voided"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-4 text-muted">No Mess Sub transaction history found for the selected filter.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="modal-footer py-2">
                            <asp:Button ID="btnCloseMessSubHistoryModal" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseMessSubHistory_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- PASSWORD-VERIFIED VOID CONFIRMATION MODAL -->
        <div id="pnlVoidRecoveryModal" runat="server" visible="false">
            <div class="modal fade show d-block" tabindex="-1" style="background: rgba(0,0,0,0.65); overflow-y: auto;">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content shadow-lg border-danger">
                        <div class="modal-header bg-danger text-white py-2">
                            <h5 class="modal-title mb-0"><i class="fas fa-shield-alt mr-1"></i> <asp:Label ID="lblVoidSummaryTitle" runat="server" Text="Confirm Void Transaction"></asp:Label></h5>
                            <asp:LinkButton ID="btnCloseVoidModalX" runat="server" CssClass="close text-white" OnClick="btnCancelVoidModal_Click" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                        <asp:Panel ID="pnlVoidConfirmWrap" runat="server" DefaultButton="btnConfirmVoidEntry">
                            <div class="modal-body bg-light">
                                <asp:HiddenField ID="hfVoidTargetKind" runat="server" />
                                <asp:HiddenField ID="hfVoidTargetId" runat="server" />
                                <asp:HiddenField ID="hfVoidSourceModal" runat="server" />
                                <asp:Label ID="lblVoidModalAlert" runat="server" CssClass="d-block mb-2"></asp:Label>

                                <div class="p-2 mb-3 bg-white border border-danger rounded small">
                                    <div><strong>Reference:</strong> <asp:Label ID="lblVoidRefNo" runat="server" CssClass="text-danger font-weight-bold"></asp:Label></div>
                                    <div><strong>Amount:</strong> Rs. <asp:Label ID="lblVoidTargetAmount" runat="server" CssClass="font-weight-bold"></asp:Label></div>
                                    <div class="text-muted"><asp:Label ID="lblVoidDetails" runat="server"></asp:Label></div>
                                </div>

                                <div class="mb-2">
                                    <label class="font-weight-bold small text-secondary mb-1">Void Reason <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtRecoveryVoidReason" runat="server" MaxLength="200" CssClass="form-control form-control-sm" placeholder="e.g. Duplicate entry / Wrong amount"></asp:TextBox>
                                </div>
                                <div class="mb-2">
                                    <label class="font-weight-bold small text-secondary mb-1">Verify Logged User Password <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtRecoveryVoidPassword" runat="server" TextMode="Password" CssClass="form-control form-control-sm" placeholder="Enter your account password"></asp:TextBox>
                                </div>
                            </div>
                            <div class="modal-footer py-2">
                                <asp:LinkButton ID="btnConfirmVoidEntry" runat="server" CssClass="btn btn-danger btn-sm font-weight-bold" OnClick="btnConfirmVoidEntry_Click" CausesValidation="false">
                                    <i class="fas fa-ban mr-1"></i> Verify Password &amp; Enact Void
                                </asp:LinkButton>
                                <asp:Button ID="btnCancelVoidModal" runat="server" Text="Cancel" CssClass="btn btn-secondary btn-sm" OnClick="btnCancelVoidModal_Click" CausesValidation="false" />
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function handleMemberSelectKey(e) {
            if (e && e.key === 'Enter') {
                e.preventDefault();
                var amt = document.getElementById('<%= txtPayAmount.ClientID %>');
                if (amt && !amt.disabled) {
                    amt.focus();
                    if (typeof amt.select === 'function') amt.select();
                }
                return false;
            }
            return true;
        }

        function handlePayAmountKey(e) {
            if (e && e.key === 'Enter') {
                e.preventDefault();
                var btn = document.getElementById('<%= btnConfirmDirectPayment.ClientID %>');
                if (btn && !btn.classList.contains('disabled')) {
                    btn.focus();
                }
                return false;
            }
            return true;
        }

        function printRecoveryBillArea() {
            var area = document.getElementById('<%= recoveryBillPrintArea.ClientID %>');
            if (!area) return;

            var paperEl = document.getElementById('<%= ddlRecoveryPaperSize.ClientID %>');
            var paperWidth = paperEl ? paperEl.value : '80mm';
            var is58 = (paperWidth === '58mm');
            var pageWidth = is58 ? '58mm' : '80mm';
            var bodyWidth = is58 ? '52mm' : '74mm';
            var fontSize = is58 ? '10px' : '11.5px';

            var iframe = document.getElementById('recoveryBillPrintFrame');
            if (!iframe) {
                iframe = document.createElement('iframe');
                iframe.id = 'recoveryBillPrintFrame';
                iframe.style.position = 'fixed';
                iframe.style.right = '0';
                iframe.style.bottom = '0';
                iframe.style.width = '0';
                iframe.style.height = '0';
                iframe.style.border = '0';
                document.body.appendChild(iframe);
            }

            var doc = iframe.contentWindow.document;
            doc.open();
            doc.write('<!DOCTYPE html><html><head><title>Recovery Payment Receipt</title>');
            doc.write('<style>');
            doc.write('@page { size: ' + pageWidth + ' auto; margin: 2mm; }');
            doc.write('html, body { margin: 0 auto; padding: 0; width: ' + bodyWidth + '; font-family: Arial, Helvetica, sans-serif; color: #000; font-size: ' + fontSize + '; line-height: 1.3; }');
            doc.write('.text-center { text-align: center; } .text-right { text-align: right; } .text-uppercase { text-transform: uppercase; }');
            doc.write('.font-weight-bold, strong { font-weight: 700; } .mt-1 { margin-top: 4px; }');
            doc.write('.pos-receipt-dashed { border-top: 1px dashed #000; margin: 5px 0; }');
            doc.write('.pos-receipt-meta-row { display: flex; justify-content: space-between; gap: 4px; font-size: 10.5px; margin-bottom: 1.5px; }');
            doc.write('.pos-receipt-meta-row strong { text-align: right; }');
            doc.write('.d-flex { display: flex; justify-content: space-between; align-items: center; }');
            doc.write('</style></head><body>');
            doc.write(area.innerHTML);
            doc.write('</body></html>');
            doc.close();

            setTimeout(function () {
                iframe.contentWindow.focus();
                iframe.contentWindow.print();
            }, 150);
        }

        function updateMessSubPreviewTotal() {
            var amtEl = document.getElementById('<%= txtMessSubAmount.ClientID %>');
            var countEl = document.getElementById('<%= lblSelectedSummaryCount.ClientID %>');
            var rateEl = document.getElementById('<%= lblMessSubPreviewRate.ClientID %>');
            var totalEl = document.getElementById('<%= lblMessSubPreviewTotal.ClientID %>');
            if (!amtEl || !countEl || !rateEl || !totalEl) return;

            var rate = parseFloat(amtEl.value);
            if (isNaN(rate) || rate < 0) rate = 0;
            var cnt = parseInt(countEl.innerText || countEl.textContent || '0', 10);
            if (isNaN(cnt) || cnt < 0) cnt = 0;

            rateEl.innerText = rate.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            totalEl.innerText = (rate * cnt).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        }

        function confirmMessSubDeduction() {
            var amtEl = document.getElementById('<%= txtMessSubAmount.ClientID %>');
            var countEl = document.getElementById('<%= lblSelectedSummaryCount.ClientID %>');
            var monthEl = document.getElementById('<%= txtMessSubMonth.ClientID %>');
            var rate = amtEl ? parseFloat(amtEl.value) : 0;
            var cnt = countEl ? parseInt(countEl.innerText || countEl.textContent || '0', 10) : 0;
            var monthText = monthEl ? monthEl.value : '';

            if (isNaN(rate) || rate <= 0) {
                if (window.Swal) {
                    Swal.fire({ icon: 'warning', title: 'Enter Mess Sub Amount', text: 'Please enter a valid positive Mess Sub Amount before deducting.' });
                } else {
                    alert('Please enter a valid positive Mess Sub Amount before deducting.');
                }
                if (amtEl) amtEl.focus();
                return false;
            }
            if (isNaN(cnt) || cnt <= 0) {
                if (window.Swal) {
                    Swal.fire({ icon: 'warning', title: 'No Members Selected', text: 'Please move at least one member from the Left list to the Selected Members (Right) list.' });
                } else {
                    alert('Please move at least one member from the Left list to the Selected Members (Right) list.');
                }
                return false;
            }

            var totalStr = (rate * cnt).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            var rateStr = rate.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
            return confirm('Confirm Mess Sub Deduction?\n\n' +
                'Considering Month : ' + monthText + '\n' +
                'Members Selected  : ' + cnt + '\n' +
                'Mess Sub Amount   : Rs. ' + rateStr + ' per member\n' +
                'Total Deduction   : Rs. ' + totalStr);
        }

        function printMemberHistory() {
            var area = document.getElementById('memberHistoryPrintArea');
            if (!area) return;

            var iframe = document.getElementById('memberHistoryPrintFrame');
            if (!iframe) {
                iframe = document.createElement('iframe');
                iframe.id = 'memberHistoryPrintFrame';
                iframe.style.position = 'fixed';
                iframe.style.right = '0';
                iframe.style.bottom = '0';
                iframe.style.width = '0';
                iframe.style.height = '0';
                iframe.style.border = '0';
                document.body.appendChild(iframe);
            }

            var doc = iframe.contentWindow.document;
            doc.open();
            doc.write('<!DOCTYPE html><html><head><title>Member Consumption Statement</title>');
            doc.write('<style>');
            doc.write('body { font-family: Arial, Helvetica, sans-serif; color: #111; margin: 18px; font-size: 11.5px; }');
            doc.write('.d-none { display: block !important; } .text-center { text-align: center; } .text-right { text-align: right; }');
            doc.write('.font-weight-bold, strong { font-weight: 700; } .small { font-size: 10.5px; } .text-muted { color: #555; }');
            doc.write('.text-primary { color: #0d47a1; } .text-danger { color: #b91c1c; } .text-success { color: #15803d; } .text-info { color: #0369a1; }');
            doc.write('.border-bottom { border-bottom: 2px solid #222; padding-bottom: 8px; margin-bottom: 12px; }');
            doc.write('.row { display: flex; flex-wrap: wrap; margin-bottom: 10px; gap: 8px; }');
            doc.write('.col-md-3, .col-lg, .col-md-4, .col-md-6 { flex: 1 1 18%; border: 1px solid #ccc; padding: 6px 8px; }');
            doc.write('.badge { display: inline-block; padding: 2px 5px; border: 1px solid #888; border-radius: 3px; font-size: 10px; }');
            doc.write('.card-header { background: #e2e8f0 !important; color: #111 !important; padding: 6px 8px; font-weight: 700; border: 1px solid #999; border-bottom: 0; }');
            doc.write('table { width: 100%; border-collapse: collapse; margin-bottom: 14px; }');
            doc.write('th, td { border: 1px solid #999; padding: 5px 6px; font-size: 11px; }');
            doc.write('th { background: #f1f5f9; }');
            doc.write('.h5 { font-size: 13px; margin: 2px 0 0 0; }');
            doc.write('@page { size: A4 portrait; margin: 12mm; }');
            doc.write('</style></head><body>');
            doc.write(area.innerHTML);
            doc.write('</body></html>');
            doc.close();

            setTimeout(function () {
                iframe.contentWindow.focus();
                iframe.contentWindow.print();
            }, 150);
        }
    </script>
</asp:Content>

