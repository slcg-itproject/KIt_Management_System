<%@ Page Title="Wardroom Bar - Financial & Accounting Reports" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_Reports.aspx.cs" Inherits="CG_Dashboard.Bar_Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- HEADER & SYSTEM SELECTOR -->
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
            <div>
                <h3 class="text-primary mb-0">
                    <i class="fas fa-chart-line me-2"></i>
                    <asp:Label ID="lblPageTitle" runat="server" Text="Wardroom Bar - Financial & Accounting Reports"></asp:Label>
                </h3>
                <small class="text-muted">Generate monthly stock cross-accounts (CROSACOUNT), daily sales, cashbook ledger & profit/loss statements</small>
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

        <!-- REPORT TABS -->
        <ul class="nav nav-pills mb-3" role="tablist">
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnCrossAccount" runat="server" CssClass="nav-link active fw-bold" OnClick="tabBtnCrossAccount_Click">
                    <i class="fas fa-boxes me-1"></i> 1. Monthly Stock Cross-Account (CROSS AC)
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnDailySales" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnDailySales_Click">
                    <i class="fas fa-calendar-day me-1"></i> 2. Daily Sales & POS Summary
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnCashBook" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnCashBook_Click">
                    <i class="fas fa-book me-1"></i> 3. Cash Book & Transactions (CSH SUMARY)
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnProfitLoss" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnProfitLoss_Click">
                    <i class="fas fa-balance-scale me-1"></i> 4. Profit & Loss Summary (PRO&LOST)
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnMemberStatement" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnMemberStatement_Click">
                    <i class="fas fa-user-tag me-1"></i> 5. Member Consumption Statement
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: MONTHLY STOCK CROSS-ACCOUNT (CROSS AC) -->
        <asp:Panel ID="pnlCrossAccount" runat="server" Visible="true">
            <div class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-filter me-1"></i> Stock Cross-Account Filter</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Billing Month</label>
                            <asp:TextBox ID="txtCrossMonth" runat="server" TextMode="Month" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Station / Location</label>
                            <asp:DropDownList ID="ddlCrossStation" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnGenerateCrossAccount" runat="server" CssClass="btn btn-primary fw-bold w-100" OnClick="btnGenerateCrossAccount_Click">
                                <i class="fas fa-sync-alt me-1"></i> Generate Cross-Account
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnExportCrossExcel" runat="server" CssClass="btn btn-outline-success fw-bold w-100" OnClick="btnExportCrossExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Export Excel (CROSACOUNT)
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- CROSS-ACCOUNT SUMMARY CARDS -->
            <div class="row g-3 mb-3">
                <div class="col-md-3">
                    <div class="card bg-light border-primary p-3 text-center">
                        <small class="text-secondary fw-bold">TOTAL SALES REVENUE</small>
                        <h4 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblCrossTotalRevenue" runat="server" Text="0.00"></asp:Label></h4>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card bg-light border-secondary p-3 text-center">
                        <small class="text-secondary fw-bold">COST OF GOODS SOLD (COGS)</small>
                        <h4 class="text-secondary mb-0 fw-bold">Rs. <asp:Label ID="lblCrossTotalCOGS" runat="server" Text="0.00"></asp:Label></h4>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card bg-light border-success p-3 text-center">
                        <small class="text-secondary fw-bold">GROSS PROFIT</small>
                        <h4 class="text-success mb-0 fw-bold">Rs. <asp:Label ID="lblCrossTotalProfit" runat="server" Text="0.00"></asp:Label></h4>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card bg-light border-info p-3 text-center">
                        <small class="text-secondary fw-bold">OVERALL MARGIN</small>
                        <h4 class="text-info mb-0 fw-bold"><asp:Label ID="lblCrossMarginPercent" runat="server" Text="0.00"></asp:Label>%</h4>
                    </div>
                </div>
            </div>

            <!-- CROSS ACCOUNT GRID -->
            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2">
                    <strong class="fs-6"><i class="fas fa-table me-1"></i> Beverage Stock Movement & Profitability Ledger</strong>
                </div>
                <div class="card-body p-0" style="overflow-x: auto;">
                    <asp:GridView ID="gvCrossAccount" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="ItemName" HeaderText="Item Name" HeaderStyle-CssClass="bg-light fw-bold" />
                            <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="UnitCostPrice" HeaderText="Configured Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end" />
                            <asp:BoundField DataField="SellingPrice" HeaderText="Configured Sell (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end" />
                            <asp:BoundField DataField="OpeningStockQty" HeaderText="Opening Stock" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="PurchasedQty" HeaderText="Purchases (+)" HeaderStyle-CssClass="bg-light text-center text-success" ItemStyle-CssClass="text-center text-success fw-bold" />
                            <asp:BoundField DataField="SoldQty" HeaderText="Sales (-)" HeaderStyle-CssClass="bg-light text-center text-primary" ItemStyle-CssClass="text-center text-primary fw-bold" />
                            <asp:BoundField DataField="ReversedQty" HeaderText="Reversed (+)" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="DamagedQty" HeaderText="Damaged (-)" HeaderStyle-CssClass="bg-light text-center text-danger" ItemStyle-CssClass="text-center text-danger" />
                            <asp:BoundField DataField="AdjustmentQty" HeaderText="Adjustments (+/-)" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="ClosingStockQty" HeaderText="Closing Stock" HeaderStyle-CssClass="bg-light text-center fw-bold" ItemStyle-CssClass="text-center fw-bold" />
                            <asp:BoundField DataField="AvailableStockQty" HeaderText="Available Now" HeaderStyle-CssClass="bg-light text-center fw-bold" ItemStyle-CssClass="text-center fw-bold" />
                            <asp:BoundField DataField="COGS" HeaderText="COGS (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-muted" />
                            <asp:BoundField DataField="SalesRevenue" HeaderText="Revenue (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                            <asp:BoundField DataField="GrossProfit" HeaderText="Gross Profit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold text-success" ItemStyle-CssClass="text-end fw-bold text-success" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No stock activity found for the selected month and station.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: DAILY SALES & POS SUMMARY -->
        <asp:Panel ID="pnlDailySales" runat="server" Visible="false">
            <div class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2">
                    <strong class="fs-6"><i class="fas fa-filter me-1"></i> Filter Daily Sales Transactions</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">From Date</label>
                            <asp:TextBox ID="txtSalesFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">To Date</label>
                            <asp:TextBox ID="txtSalesToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Sale Type</label>
                            <asp:DropDownList ID="ddlSalesTypeFilter" runat="server" CssClass="form-select">
                                <asp:ListItem Value="ALL">All Types (Account & Cash)</asp:ListItem>
                                <asp:ListItem Value="MonthlyAccount">Monthly Account Only</asp:ListItem>
                                <asp:ListItem Value="DirectCash">Direct Cash Only</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnFilterDailySales" runat="server" CssClass="btn btn-primary fw-bold w-100" OnClick="btnFilterDailySales_Click">
                                <i class="fas fa-search me-1"></i> Filter Sales
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- SALES SUMMARY BADGES -->
            <div class="row g-3 mb-3">
                <div class="col-md-4">
                    <div class="card bg-light border-primary p-2 text-center">
                        <small class="text-secondary fw-bold">TOTAL POS REVENUE</small>
                        <h4 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblDailyTotalSales" runat="server" Text="0.00"></asp:Label></h4>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card bg-light border-success p-2 text-center">
                        <small class="text-secondary fw-bold">MONTHLY ACCOUNT SALES</small>
                        <h4 class="text-success mb-0 fw-bold">Rs. <asp:Label ID="lblDailyAccountSales" runat="server" Text="0.00"></asp:Label></h4>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card bg-light border-warning p-2 text-center">
                        <small class="text-secondary fw-bold">DIRECT CASH SALES</small>
                        <h4 class="text-dark mb-0 fw-bold">Rs. <asp:Label ID="lblDailyCashSales" runat="server" Text="0.00"></asp:Label></h4>
                    </div>
                </div>
            </div>

            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-receipt me-1"></i> Daily POS Sales Log</strong>
                    <asp:LinkButton ID="btnExportDailySalesExcel" runat="server" CssClass="btn btn-outline-light btn-sm py-0" OnClick="btnExportDailySalesExcel_Click">
                        <i class="fas fa-file-excel me-1"></i> Export Excel
                    </asp:LinkButton>
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvDailySales" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                            <asp:BoundField DataField="SaleDate" HeaderText="Bill Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="CreatedDate" HeaderText="Processed Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="CustomerType" HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="CustomerName" HeaderText="Customer / Member" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold" />
                            <asp:BoundField DataField="OperatorLoginID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No sales records found for the selected period.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 3: CASH BOOK & TRANSACTIONS (CSH SUMARY) -->
        <asp:Panel ID="pnlCashBook" runat="server" Visible="false">
            <div class="card shadow-sm border-secondary mb-3">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-money-check-alt me-1"></i> Cash Book Ledger (CSH SUMARY)</strong>
                    <asp:LinkButton ID="btnExportCashExcel" runat="server" CssClass="btn btn-outline-light btn-sm py-0" OnClick="btnExportCashExcel_Click">
                        <i class="fas fa-file-excel me-1"></i> Export Excel
                    </asp:LinkButton>
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvCashBook" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="TransactionDate" HeaderText="Date & Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="TransType" HeaderText="Type" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="ReferenceNo" HeaderText="Ref No" HeaderStyle-CssClass="bg-light fw-bold" />
                            <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="CashIn" HeaderText="Cash In (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end text-success" ItemStyle-CssClass="text-end text-success fw-bold" />
                            <asp:BoundField DataField="CashOut" HeaderText="Cash Out (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end text-danger" ItemStyle-CssClass="text-end text-danger fw-bold" />
                            <asp:BoundField DataField="Balance" HeaderText="Running Balance (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-primary" />
                            <asp:BoundField DataField="OperatorLoginID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No cash transactions logged yet for this location.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 4: PROFIT & LOSS SUMMARY (PRO&LOST) -->
        <asp:Panel ID="pnlProfitLoss" runat="server" Visible="false">
            <div class="card shadow-sm border-dark mb-4">
                <div class="card-header bg-dark text-white py-2">
                    <strong class="fs-6"><i class="fas fa-file-invoice-dollar me-1"></i> Monthly Profit & Loss Statement (PRO&LOST)</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end mb-4">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Select Month</label>
                            <asp:TextBox ID="txtPLMonth" runat="server" TextMode="Month" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnGeneratePL" runat="server" CssClass="btn btn-dark fw-bold w-100" OnClick="btnGeneratePL_Click">
                                <i class="fas fa-calculator me-1"></i> Calculate P&L
                            </asp:LinkButton>
                        </div>
                    </div>

                    <div class="row justify-content-center">
                        <div class="col-lg-8">
                            <table class="table table-bordered bg-white shadow-sm">
                                <thead class="table-dark">
                                    <tr>
                                        <th>Financial Item</th>
                                        <th class="text-end" style="width: 200px;">Amount (Rs.)</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td class="fw-bold text-primary"><i class="fas fa-arrow-circle-right me-1"></i> Gross Beverage Sales Revenue</td>
                                        <td class="text-end fw-bold text-primary fs-6"><asp:Label ID="lblPLGrossRevenue" runat="server" Text="0.00"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td class="text-secondary"><i class="fas fa-minus-circle text-danger me-1"></i> Less: Cost of Goods Sold (COGS)</td>
                                        <td class="text-end text-danger"><asp:Label ID="lblPLCostOfSales" runat="server" Text="0.00"></asp:Label></td>
                                    </tr>
                                    <tr class="table-light">
                                        <td class="fw-bold fs-6">GROSS PROFIT / MARGIN</td>
                                        <td class="text-end fw-bold fs-6 text-success"><asp:Label ID="lblPLGrossProfit" runat="server" Text="0.00"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td class="text-secondary"><i class="fas fa-minus-circle text-danger me-1"></i> Less: Damage / Stock Losses</td>
                                        <td class="text-end text-danger"><asp:Label ID="lblPLDamageLoss" runat="server" Text="0.00"></asp:Label></td>
                                    </tr>
                                    <tr class="table-success">
                                        <td class="fw-bold fs-5 text-dark">NET WARDROOM BAR SURPLUS</td>
                                        <td class="text-end fw-bold fs-5 text-success"><asp:Label ID="lblPLNetSurplus" runat="server" Text="0.00"></asp:Label></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 5: MEMBER CONSUMPTION STATEMENT -->
        <asp:Panel ID="pnlMemberStatement" runat="server" Visible="false">
            <div class="card shadow-sm border-info mb-3">
                <div class="card-header bg-info text-white py-2">
                    <strong class="fs-6"><i class="fas fa-user-search me-1"></i> Individual Member Consumption Statement</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-5">
                            <label class="form-label fw-bold">Search Member (Official No / NIC / Name)</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtMemberStatementSearch" runat="server" CssClass="form-control" placeholder="e.g. OCGN 1012"></asp:TextBox>
                                <asp:LinkButton ID="btnSearchMemberStatement" runat="server" CssClass="btn btn-info text-white" OnClick="btnSearchMemberStatement_Click">
                                    <i class="fas fa-search me-1"></i> Search
                                </asp:LinkButton>
                            </div>
                        </div>
                        <div class="col-md-5">
                            <asp:DropDownList ID="ddlMemberStatementResults" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMemberStatementResults_SelectedIndexChanged" Visible="false"></asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <!-- MEMBER STATEMENT CARD -->
            <div id="divMemberStatementDetails" runat="server" visible="false" class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><asp:Label ID="lblStatementMemberTitle" runat="server"></asp:Label></strong>
                    <span class="ms-auto me-3">Total Rs. <asp:Label ID="lblStatementTotal" runat="server" Text="0.00" /></span>
                    <button type="button" class="btn btn-outline-light btn-sm py-0" onclick="window.print();"><i class="fas fa-print me-1"></i> Print Statement</button>
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvMemberStatement" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                            <asp:BoundField DataField="SaleDate" HeaderText="Bill Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="CreatedDate" HeaderText="Processed Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                            <asp:BoundField DataField="OperatorLoginID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No consumption records found for this member.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>

