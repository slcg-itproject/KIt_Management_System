<%@ Page Title="Wardroom Bar - Settlement & Salary Recovery" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_Settlement_Recovery.aspx.cs" Inherits="CG_Dashboard.Bar_Settlement_Recovery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- HEADER & SYSTEM SELECTOR -->
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
            <div>
                <h3 class="text-primary mb-0">
                    <i class="fas fa-file-invoice-dollar me-2"></i>
                    <asp:Label ID="lblPageTitle" runat="server" Text="Wardroom Bar - Monthly Bills & Salary Recovery"></asp:Label>
                </h3>
                <small class="text-muted">Consolidate cross-station monthly consumption, process direct settlements & generate salary deduction schedules</small>
            </div>
            <div class="d-flex align-items-center gap-2">
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger me-1"></i> Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
                <div id="divSystemSwitcher" runat="server" visible="false" class="d-flex align-items-center gap-1">
                    <label class="fw-bold mb-0 text-secondary">System:</label>
                    <asp:DropDownList ID="ddlSystemSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSystemSelector_SelectedIndexChanged" CssClass="form-select form-select-sm fw-bold border-primary">
                        <asp:ListItem Value="Officers">Officers' Bar</asp:ListItem>
                        <asp:ListItem Value="SeniorSailors">Senior Sailors' Bar</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="fw-bold d-block mb-3"></asp:Label>

        <!-- TABS FOR BILLING PROCESSES -->
        <ul class="nav nav-pills mb-3" role="tablist">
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
                            <asp:BoundField DataField="CurrentConsumption" HeaderText="Current Cons (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold" />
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
                        <div class="card-header bg-success text-white py-2">
                            <strong class="fs-6"><i class="fas fa-cash-register me-1"></i> Record Member Direct Payment</strong>
                        </div>
                        <div class="card-body bg-light">
                            <!-- SEARCH MEMBER -->
                            <div class="mb-3">
                                <label class="form-label fw-bold mb-1">Search Member (Official No / NIC / Name)</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtMemberSearch" runat="server" CssClass="form-control" placeholder="e.g. OCGN 1012"></asp:TextBox>
                                    <asp:LinkButton ID="btnSearchMember" runat="server" CssClass="btn btn-success" OnClick="btnSearchMember_Click">
                                        <i class="fas fa-search me-1"></i> Search
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="mb-3">
                                <asp:DropDownList ID="ddlMemberResults" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMemberResults_SelectedIndexChanged" Visible="false"></asp:DropDownList>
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
                                    <asp:TextBox ID="txtPayAmount" runat="server" CssClass="form-control fw-bold text-end text-success fs-6" placeholder="0.00"></asp:TextBox>
                                </div>
                                <div class="col-6">
                                    <label class="form-label fw-bold mb-1">Payment Method</label>
                                    <asp:DropDownList ID="ddlPayMethod" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                        <asp:ListItem Value="BankTransfer">Bank Transfer</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="mb-3">
                                <label class="form-label fw-bold mb-1">Receipt Remarks / Ref</label>
                                <asp:TextBox ID="txtPayRemarks" runat="server" CssClass="form-control" placeholder="e.g. Wardroom settlement at Rohana"></asp:TextBox>
                            </div>

                            <asp:LinkButton ID="btnConfirmDirectPayment" runat="server" CssClass="btn btn-success btn-lg w-100 fw-bold shadow-sm" OnClick="btnConfirmDirectPayment_Click">
                                <i class="fas fa-check-circle me-1"></i> Issue Payment Receipt
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7">
                    <div class="card shadow-sm border-secondary h-100">
                        <div class="card-header bg-secondary text-white py-2">
                            <strong class="fs-6"><i class="fas fa-history me-1"></i> Recent Direct Settlements</strong>
                        </div>
                        <div class="card-body p-0">
                            <asp:GridView ID="gvRecentRecoveries" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                <Columns>
                                    <asp:BoundField DataField="RecoveryReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-success" />
                                    <asp:BoundField DataField="CreatedDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light" />
                                    <asp:BoundField DataField="PaymentType" HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="AmountReceived" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-success" />
                                    <asp:BoundField DataField="OperatorLoginID" HeaderText="Collected By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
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
                            <div class="col-lg-5 mb-2 mb-lg-0">
                                <label class="font-weight-bold small text-secondary mb-1">Search Customer (Official No, Name, or NIC) <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtHistCustomerSearch" runat="server" CssClass="form-control" placeholder="e.g. NRT 2860, Amarapathi, or NIC..."></asp:TextBox>
                                    <div class="input-group-append">
                                        <asp:LinkButton ID="btnHistSearchCustomer" runat="server" CssClass="btn btn-primary font-weight-bold" OnClick="btnHistSearchCustomer_Click">
                                            <i class="fas fa-search mr-1"></i> Search
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 mb-2 mb-lg-0">
                                <label class="font-weight-bold small text-secondary mb-1">Filter Type</label>
                                <asp:DropDownList ID="ddlHistFilterMode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHistFilterMode_SelectedIndexChanged">
                                    <asp:ListItem Value="Month" Selected="True">Selected Month</asp:ListItem>
                                    <asp:ListItem Value="Period">Custom Date Period</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-2 mb-2 mb-lg-0" id="divHistMonthBox" runat="server">
                                <label class="font-weight-bold small text-secondary mb-1">Billing Month</label>
                                <asp:TextBox ID="txtHistMonth" runat="server" TextMode="Month" CssClass="form-control font-weight-bold"></asp:TextBox>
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
                                    <i class="fas fa-file-excel mr-1"></i> Export CSV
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
                        <div class="col-md-3 col-6 mb-2">
                            <div class="card border-left-primary shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-muted text-uppercase">Period</div>
                                    <div class="font-weight-bold text-dark"><asp:Label ID="lblHistPeriodLabel" runat="server"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3 col-6 mb-2">
                            <div class="card border-left-info shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-muted text-uppercase">Receipts / Visits</div>
                                    <div class="h5 font-weight-bold text-info mb-0"><asp:Label ID="lblHistReceiptCount" runat="server" Text="0"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3 col-6 mb-2">
                            <div class="card border-left-success shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-muted text-uppercase">Total Qty Consumed</div>
                                    <div class="h5 font-weight-bold text-success mb-0"><asp:Label ID="lblHistTotalQty" runat="server" Text="0"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3 col-6 mb-2">
                            <div class="card border-left-danger shadow-sm h-100">
                                <div class="card-body py-2 px-3">
                                    <div class="small font-weight-bold text-muted text-uppercase">Total Consumption Cost</div>
                                    <div class="h5 font-weight-bold text-danger mb-0">Rs. <asp:Label ID="lblHistTotalCost" runat="server" Text="0.00"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- ITEMIZED CONSUMPTION SUMMARY -->
                    <div class="card shadow-sm border-info mb-3">
                        <div class="card-header bg-info text-white py-2">
                            <strong><i class="fas fa-boxes mr-1"></i> Consumption Summary by Item</strong>
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvHistItemSummary" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                <Columns>
                                    <asp:BoundField DataField="ItemName" HeaderText="Beverage / Snack Item" HeaderStyle-CssClass="bg-light font-weight-bold" HtmlEncode="true" />
                                    <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                    <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold" />
                                    <asp:BoundField DataField="AvgRate" HeaderText="Unit Cost / Rate (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="TotalCost" HeaderText="Total Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-3 text-muted">No consumption items found for this member in the selected period.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>

                    <!-- INDIVIDUAL TRANSACTION HISTORY DETAILS -->
                    <div class="card shadow-sm border-secondary">
                        <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                            <strong><i class="fas fa-history mr-1"></i> Individual Transaction History (Receipts &amp; Items)</strong>
                            <span class="small">Stations: <asp:Label ID="lblHistStationsVisited" runat="server" Text="-"></asp:Label></span>
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvHistTransactions" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                <Columns>
                                    <asp:BoundField DataField="SaleDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                    <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" ItemStyle-CssClass="font-weight-bold text-primary text-nowrap" HtmlEncode="true" />
                                    <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                    <asp:BoundField DataField="ItemName" HeaderText="Item" HeaderStyle-CssClass="bg-light font-weight-bold" HtmlEncode="true" />
                                    <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                    <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold" />
                                    <asp:BoundField DataField="UnitPrice" HeaderText="Rate (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right text-nowrap" />
                                    <asp:BoundField DataField="SubTotal" HeaderText="Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary text-nowrap" />
                                    <asp:BoundField DataField="OperatorLoginID" HeaderText="Cashier" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No individual POS transactions recorded for this member in the selected period.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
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
    </div>

    <script type="text/javascript">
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
            doc.write('.col-md-3 { flex: 1 1 22%; border: 1px solid #ccc; padding: 6px 8px; }');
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

