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
                <small id="lblPageSubtitle" runat="server" class="text-muted">Generate monthly stock cross-accounts (CROSACOUNT), cashbook ledger &amp; profit/loss statements</small>
            </div>
            <div class="d-flex align-items-center gap-2">
                <asp:HyperLink ID="hlBackToAdminFromRecovery" runat="server" Visible="false" CssClass="btn btn-outline-secondary btn-sm fw-bold">
                    <i class="fas fa-arrow-left me-1"></i> Admin User Options
                </asp:HyperLink>
                <asp:HyperLink ID="hlBackFromReportsHub" runat="server" NavigateUrl="~/Officers_Bar_Quick_Access.aspx" Visible="false" CssClass="btn btn-outline-secondary btn-sm fw-bold">
                    <i class="fas fa-arrow-left me-1"></i> Quick Access
                </asp:HyperLink>
                <asp:HyperLink ID="hlBackToReportsHub" runat="server" Visible="false" CssClass="btn btn-outline-secondary btn-sm fw-bold">
                    <i class="fas fa-arrow-left me-1"></i> Report &amp; Analysis Options
                </asp:HyperLink>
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

        <!-- REPORT & ANALYSIS HUB (DAILY TRANSACTION REPORT / ACCOUNT REPORTS) -->
        <asp:Panel ID="pnlReportsHub" runat="server" Visible="false">
            <div class="row justify-content-center mt-4">
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoDailyTransactionReport" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-primary" style="border-radius: 12px; border-width: 2px;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center me-3" style="width: 56px; height: 56px; min-width: 56px; border-radius: 12px; background: linear-gradient(135deg, #1d4ed8, #0ea5e9); color: #ffffff; font-size: 1.5rem;">
                                    <i class="fas fa-calendar-check"></i>
                                </span>
                                <div>
                                    <h5 class="card-title fw-bold mb-1 text-primary">Daily Transaction Report</h5>
                                    <p class="card-text text-muted small mb-0">View item sales, cost, profit, available stock, plus recoveries, cash in/out &amp; lost/damage.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-primary btn-lg w-100 fw-bold">
                                    <i class="fas fa-arrow-right me-1"></i> Open Daily Report
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoAccountReports" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-dark" style="border-radius: 12px; border-width: 2px;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center me-3" style="width: 56px; height: 56px; min-width: 56px; border-radius: 12px; background: linear-gradient(135deg, #1e293b, #475569); color: #ffffff; font-size: 1.5rem;">
                                    <i class="fas fa-chart-line"></i>
                                </span>
                                <div>
                                    <h5 class="card-title fw-bold mb-1 text-dark">Account Reports</h5>
                                    <p class="card-text text-muted small mb-0">Inspect Monthly Stock Cross-Account (CROSS AC), Cash Book (CSH SUMARY), and Profit &amp; Loss.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-dark btn-lg w-100 fw-bold">
                                    <i class="fas fa-arrow-right me-1"></i> Open Account Reports
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoIndConsumptionRanking" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark" style="border-radius: 12px; border-width: 2px; border-color: #6f42c1;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center me-3" style="width: 56px; height: 56px; min-width: 56px; border-radius: 12px; background: linear-gradient(135deg, #5b21b6, #8b5cf6); color: #ffffff; font-size: 1.5rem;">
                                    <i class="fas fa-glass-cheers"></i>
                                </span>
                                <div>
                                    <h5 class="card-title fw-bold mb-1" style="color: #5b21b6;">Individual Consumption</h5>
                                    <p class="card-text text-muted small mb-0">Analyze highest to lowest consumption by member with itemized consumption details for any date or range.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-lg w-100 text-white fw-bold" style="background-color: #6f42c1; border-color: #6f42c1;">
                                    <i class="fas fa-arrow-right me-1"></i> Open Individual Consumption
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoCommonAnalysis" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark border-success" style="border-radius: 12px; border-width: 2px;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center me-3" style="width: 56px; height: 56px; min-width: 56px; border-radius: 12px; background: linear-gradient(135deg, #15803d, #22c55e); color: #ffffff; font-size: 1.5rem;">
                                    <i class="fas fa-chart-pie"></i>
                                </span>
                                <div>
                                    <h5 class="card-title fw-bold mb-1 text-success">Common Bar Analysis</h5>
                                    <p class="card-text text-muted small mb-0">Overall bar decision-making charts: item type mix, top moving items, daily sales trend &amp; low-stock alerts.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-success btn-lg w-100 fw-bold">
                                    <i class="fas fa-arrow-right me-1"></i> Open Common Analysis
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoStockReport" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark" style="border-radius: 12px; border-width: 2px; border-color: #0d9488;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center me-3" style="width: 56px; height: 56px; min-width: 56px; border-radius: 12px; background: linear-gradient(135deg, #0f766e, #14b8a6); color: #ffffff; font-size: 1.5rem;">
                                    <i class="fas fa-boxes"></i>
                                </span>
                                <div>
                                    <h5 class="card-title fw-bold mb-1" style="color: #0f766e;">Stock Report</h5>
                                    <p class="card-text text-muted small mb-0">View current live stock quantities, bottle equivalents, batch-wise FIFO cost &amp; selling values, and stock alerts.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-lg w-100 text-white fw-bold" style="background-color: #0d9488; border-color: #0d9488;">
                                    <i class="fas fa-arrow-right me-1"></i> Open Stock Report
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
                <div class="col-md-5 mb-4">
                    <asp:HyperLink ID="hlGoUserTransactions" runat="server" CssClass="card shadow-sm h-100 text-decoration-none text-dark" style="border-radius: 12px; border-width: 2px; border-color: #b45309;">
                        <div class="card-body d-flex flex-column justify-content-between p-4">
                            <div class="d-flex align-items-start mb-4">
                                <span class="d-inline-flex align-items-center justify-content-center me-3" style="width: 56px; height: 56px; min-width: 56px; border-radius: 12px; background: linear-gradient(135deg, #b45309, #f59e0b); color: #ffffff; font-size: 1.5rem;">
                                    <i class="fas fa-user-shield"></i>
                                </span>
                                <div>
                                    <h5 class="card-title fw-bold mb-1" style="color: #b45309;">User Transactions</h5>
                                    <p class="card-text text-muted small mb-0">Audit system user logs &amp; activities: POS sales, purchases/approvals, recoveries, cash entries, stock ops &amp; config logs.</p>
                                </div>
                            </div>
                            <div>
                                <span class="btn btn-lg w-100 text-white fw-bold" style="background-color: #b45309; border-color: #b45309;">
                                    <i class="fas fa-arrow-right me-1"></i> Open User Transactions
                                </span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
            </div>
        </asp:Panel>

        <!-- DAILY TRANSACTION REPORT -->
        <asp:Panel ID="pnlDailyTransactionReport" runat="server" Visible="false">
            <div class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-calendar-day me-1"></i> Daily Transaction Report Filter</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-2">
                            <label class="form-label fw-bold">From Date</label>
                            <asp:TextBox ID="txtDailyFromDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">To Date</label>
                            <asp:TextBox ID="txtDailyToDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlDailyStation" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Report Scope / Filter</label>
                            <asp:DropDownList ID="ddlDailyTransType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="ALL">All (Item Sales &amp; Other Transactions)</asp:ListItem>
                                <asp:ListItem Value="POS_ALL">Item Sales Only (All POS)</asp:ListItem>
                                <asp:ListItem Value="MonthlyAccount">Item Sales - Monthly Account (Credit)</asp:ListItem>
                                <asp:ListItem Value="DirectCash">Item Sales - Direct Cash / Visitor</asp:ListItem>
                                <asp:ListItem Value="OTHER_ALL">Other Transactions Only</asp:ListItem>
                                <asp:ListItem Value="Recovery">Other - Individual Recovery (Cash / Bank)</asp:ListItem>
                                <asp:ListItem Value="CashBook">Other - Cash In / Cash Out</asp:ListItem>
                                <asp:ListItem Value="DamageLoss">Other - Lost, Damage &amp; Stock Adjustments</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Search</label>
                            <asp:TextBox ID="txtDailySearch" runat="server" CssClass="form-control" placeholder="Item, Receipt No, Member, Remarks..."></asp:TextBox>
                        </div>
                    </div>
                    <div class="row g-2 mt-2 justify-content-end">
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnLoadDailyTransactionReport" runat="server" CssClass="btn btn-primary fw-bold w-100" OnClick="btnLoadDailyTransactionReport_Click">
                                <i class="fas fa-search me-1"></i> View Report
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-2 col-6">
                            <button type="button" class="btn btn-dark fw-bold w-100" onclick="printDailyTransactionReport();">
                                <i class="fas fa-print me-1"></i> Print
                            </button>
                        </div>
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnExportDailyTransactionsExcel" runat="server" CssClass="btn btn-outline-success fw-bold w-100" OnClick="btnExportDailyTransactionsExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Export Excel
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- DAILY TRANSACTION SUMMARY CARDS -->
            <div class="row g-3 mb-3">
                <div class="col-md">
                    <div class="card bg-light border-primary p-2 text-center">
                        <small class="text-secondary fw-bold">AMOUNT SELL (TOTAL)</small>
                        <h5 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblDailyPosCredit" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-secondary p-2 text-center">
                        <small class="text-secondary fw-bold">TOTAL COST (COGS)</small>
                        <h5 class="text-secondary mb-0 fw-bold">Rs. <asp:Label ID="lblDailyPosCash" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-success p-2 text-center">
                        <small class="text-secondary fw-bold">TOTAL PROFIT</small>
                        <h5 class="text-success mb-0 fw-bold">Rs. <asp:Label ID="lblDailyTransCount" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-info p-2 text-center">
                        <small class="text-secondary fw-bold">INDIVIDUAL RECOVERY</small>
                        <h5 class="text-info mb-0 fw-bold">Rs. <asp:Label ID="lblDailyRecoveryTotal" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-warning p-2 text-center">
                        <small class="text-secondary fw-bold">OTHER CASH (IN - OUT)</small>
                        <h5 class="text-dark mb-0 fw-bold">Rs. <asp:Label ID="lblDailyCashBookNet" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
            </div>

            <!-- SECTION 1: DAILY ITEM SALES & PROFIT DETAILS -->
            <div id="divDailySalesSection" runat="server" class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-shopping-bag me-1"></i> Sales Details &amp; Item Profit Summary</strong>
                    <span class="badge bg-light text-dark">Items: <asp:Label ID="lblDailySalesItemCount" runat="server" Text="0"></asp:Label></span>
                </div>
                <div class="card-body p-0" style="overflow-x: auto;">
                    <asp:GridView ID="gvDailyTransactionReport" runat="server" AutoGenerateColumns="false" ShowFooter="true" CssClass="table table-sm table-bordered table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="SellItem" HeaderText="Sell Item" HeaderStyle-CssClass="bg-light fw-bold" ItemStyle-CssClass="fw-bold" />
                            <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light text-nowrap" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="QtySold" HeaderText="Qty Sold" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="AmountSell" HeaderText="Amount Sell (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-nowrap" />
                            <asp:BoundField DataField="AvailableStock" HeaderText="Available Stock" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-info text-nowrap" />
                            <asp:BoundField DataField="UnitCost" HeaderText="Unit Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-muted text-nowrap" />
                            <asp:BoundField DataField="TotalCost" HeaderText="Total Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-danger fw-bold text-nowrap" />
                            <asp:BoundField DataField="Profit" HeaderText="Profit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success fw-bold text-nowrap" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No item sales found for the selected period and station.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- SECTION 2: OTHER TRANSACTIONS (CASH OUT / IN, RECOVERY, LOST / DAMAGE, ADJUSTMENTS) -->
            <div id="divDailyOtherSection" runat="server" class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-exchange-alt me-1"></i> Other Transactions (Recoveries, Cash In/Out, Lost / Damage &amp; Stock Adjustments)</strong>
                    <span class="badge bg-light text-dark">Records: <asp:Label ID="lblDailyOtherCount" runat="server" Text="0"></asp:Label></span>
                </div>
                <div class="card-body p-0" style="overflow-x: auto;">
                    <asp:GridView ID="gvDailyOtherTransactions" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-striped table-hover mb-0">
                        <Columns>
                            <asp:BoundField DataField="TransDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light text-nowrap" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="TransCategory" HeaderText="Transaction Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold text-nowrap" />
                            <asp:BoundField DataField="ReferenceNo" HeaderText="Receipt / Ref No" HeaderStyle-CssClass="bg-light fw-bold text-primary" ItemStyle-CssClass="fw-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="PartyOrItem" HeaderText="Member / Party / Item" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="Details" HeaderText="Remarks / Details" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="QtyDisplay" HeaderText="Qty / Units" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount / Value (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-nowrap" />
                            <asp:BoundField DataField="OperatorID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No other transactions (recoveries, cash in/out, or lost/damage) found for the selected criteria.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <script type="text/javascript">
                function printDailyTransactionReport() {
                    var salesGrid = document.getElementById('<%= gvDailyTransactionReport.ClientID %>');
                    var otherGrid = document.getElementById('<%= gvDailyOtherTransactions.ClientID %>');
                    var fromEl = document.getElementById('<%= txtDailyFromDate.ClientID %>');
                    var toEl = document.getElementById('<%= txtDailyToDate.ClientID %>');
                    var stEl = document.getElementById('<%= ddlDailyStation.ClientID %>');
                    var titleEl = document.getElementById('<%= lblPageTitle.ClientID %>');
                    var fromTxt = fromEl ? fromEl.value : '';
                    var toTxt = toEl ? toEl.value : '';
                    var stTxt = (stEl && stEl.selectedIndex >= 0) ? stEl.options[stEl.selectedIndex].text : 'All Stations';
                    var barTitle = titleEl ? titleEl.innerText.replace(' - Daily Transaction Report', '') : 'Wardroom Bar';

                    var amtSell = document.getElementById('<%= lblDailyPosCredit.ClientID %>')?.innerText || '0.00';
                    var totCost = document.getElementById('<%= lblDailyPosCash.ClientID %>')?.innerText || '0.00';
                    var totProfit = document.getElementById('<%= lblDailyTransCount.ClientID %>')?.innerText || '0.00';
                    var recTotal = document.getElementById('<%= lblDailyRecoveryTotal.ClientID %>')?.innerText || '0.00';
                    var cbNet = document.getElementById('<%= lblDailyCashBookNet.ClientID %>')?.innerText || '0.00';

                    var salesHtml = salesGrid ? salesGrid.outerHTML : '<p>No item sales found.</p>';
                    var otherHtml = otherGrid ? otherGrid.outerHTML : '<p>No other transactions found.</p>';

                    var w = window.open('', '_blank', 'width=1120,height=780');
                    w.document.write('<!DOCTYPE html><html><head><title>Daily Transaction Report</title>');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;color:#111;margin:18px;} h2,h4{margin:0;text-align:center;} h3.sec{margin:16px 0 6px 0;font-size:14px;border-bottom:2px solid #1a5276;padding-bottom:3px;color:#1a5276;} .meta,.sums{display:flex;justify-content:space-between;flex-wrap:wrap;gap:8px;margin:10px 0;padding:6px 10px;background:#f4f6f9;border:1px solid #ccc;} table{width:100%;border-collapse:collapse;margin-top:6px;margin-bottom:10px;} th,td{border:1px solid #999;padding:5px 7px;} th{background:#1a5276;color:#fff;} .sigs{display:flex;justify-content:space-between;margin-top:42px;} .sig{width:30%;text-align:center;border-top:1px solid #333;padding-top:5px;font-weight:600;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h2>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h2>');
                    w.document.write('<h4 style="margin-top:4px;">DAILY TRANSACTION REPORT</h4>');
                    w.document.write('<div class="meta"><span><strong>Period:</strong> ' + fromTxt + ' to ' + toTxt + '</span><span><strong>Station:</strong> ' + stTxt + '</span><span><strong>Printed On:</strong> ' + new Date().toLocaleString() + '</span></div>');
                    w.document.write('<div class="sums"><span><strong>Amount Sell:</strong> Rs. ' + amtSell + '</span><span><strong>Total Cost:</strong> Rs. ' + totCost + '</span><span><strong>Profit:</strong> Rs. ' + totProfit + '</span><span><strong>Recovery:</strong> Rs. ' + recTotal + '</span><span><strong>Other Cash Net:</strong> Rs. ' + cbNet + '</span></div>');
                    w.document.write('<h3 class="sec">1. Sales Details &amp; Item Profit Summary</h3>');
                    w.document.write(salesHtml);
                    w.document.write('<h3 class="sec">2. Other Transactions (Recoveries, Cash In/Out, Lost / Damage &amp; Adjustments)</h3>');
                    w.document.write(otherHtml);
                    w.document.write('<div class="sigs"><div class="sig">Prepared By (Bar Clerk)</div><div class="sig">Checked By (Mess Secretary)</div><div class="sig">Approved By (OIC / Treasurer)</div></div>');
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }
            </script>
        </asp:Panel>

        <!-- INDIVIDUAL CONSUMPTION ANALYSIS (HIGHEST TO LOWEST) -->
        <asp:Panel ID="pnlIndConsumptionAnalysis" runat="server" Visible="false">
            <div class="card shadow-sm mb-3" style="border-color: #6f42c1;">
                <div class="card-header text-white py-2 d-flex justify-content-between align-items-center" style="background-color: #6f42c1;">
                    <strong class="fs-6"><i class="fas fa-glass-cheers me-1"></i> Individual Consumption Ranking Filter (Highest to Lowest)</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-2">
                            <label class="form-label fw-bold">From Date</label>
                            <asp:TextBox ID="txtIndFromDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">To Date</label>
                            <asp:TextBox ID="txtIndToDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlIndStation" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Sale Type</label>
                            <asp:DropDownList ID="ddlIndPayType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="ALL">All Types (Credit &amp; Cash)</asp:ListItem>
                                <asp:ListItem Value="MonthlyAccount">Monthly Account (Credit)</asp:ListItem>
                                <asp:ListItem Value="DirectCash">Direct Cash / Visitor</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Search Member</label>
                            <asp:TextBox ID="txtIndSearch" runat="server" CssClass="form-control" placeholder="Name, Rank, Official No..."></asp:TextBox>
                        </div>
                    </div>
                    <div class="row g-2 mt-2 justify-content-end">
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnLoadIndConsumption" runat="server" CssClass="btn text-white fw-bold w-100" Style="background-color: #6f42c1; border-color: #6f42c1;" OnClick="btnLoadIndConsumption_Click">
                                <i class="fas fa-search me-1"></i> View Ranking
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-2 col-6">
                            <button type="button" class="btn btn-dark fw-bold w-100" onclick="printIndConsumptionReport();">
                                <i class="fas fa-print me-1"></i> Print
                            </button>
                        </div>
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnExportIndConsumptionExcel" runat="server" CssClass="btn btn-outline-success fw-bold w-100" OnClick="btnExportIndConsumptionExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Export Excel
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- INDIVIDUAL CONSUMPTION SUMMARY CARDS -->
            <div class="row g-3 mb-3">
                <div class="col-md">
                    <div class="card bg-light p-2 text-center" style="border-color: #6f42c1;">
                        <small class="text-secondary fw-bold">TOTAL CONSUMPTION</small>
                        <h5 class="mb-0 fw-bold" style="color: #5b21b6;">Rs. <asp:Label ID="lblIndTotalConsumption" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-primary p-2 text-center">
                        <small class="text-secondary fw-bold">MONTHLY ACCOUNT (CREDIT)</small>
                        <h5 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblIndCreditTotal" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-success p-2 text-center">
                        <small class="text-secondary fw-bold">CASH / VISITOR</small>
                        <h5 class="text-success mb-0 fw-bold">Rs. <asp:Label ID="lblIndCashTotal" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-secondary p-2 text-center">
                        <small class="text-secondary fw-bold">CONSUMERS COUNT</small>
                        <h5 class="text-dark mb-0 fw-bold"><asp:Label ID="lblIndMemberCount" runat="server" Text="0"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-warning p-2 text-center">
                        <small class="text-secondary fw-bold">HIGHEST CONSUMER</small>
                        <div class="fw-bold text-dark text-truncate"><asp:Label ID="lblIndTopConsumer" runat="server" Text="-"></asp:Label></div>
                    </div>
                </div>
            </div>

            <!-- DECISION-MAKING GRAPHICAL CHARTS -->
            <div class="row g-3 mb-3">
                <div class="col-lg-6">
                    <div class="card shadow-sm h-100 border-secondary">
                        <div class="card-header bg-light py-2 d-flex justify-content-between align-items-center">
                            <strong class="small text-dark"><i class="fas fa-chart-pie me-1 text-primary"></i> Consumption by Item Type</strong>
                            <span class="badge bg-primary bg-opacity-10 text-primary">Share %</span>
                        </div>
                        <div class="card-body py-2 px-3">
                            <asp:Literal ID="litChartItemTypes" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="card shadow-sm h-100 border-secondary">
                        <div class="card-header bg-light py-2 d-flex justify-content-between align-items-center">
                            <strong class="small text-dark"><i class="fas fa-chart-bar me-1 text-success"></i> Top Consumed Items</strong>
                            <span class="badge bg-success bg-opacity-10 text-success">Top 8</span>
                        </div>
                        <div class="card-body py-2 px-3">
                            <asp:Literal ID="litChartTopItems" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>
            </div>

            <!-- INDIVIDUAL CONSUMPTION RANKING TABLE -->
            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-sort-amount-down me-1"></i> Individual Consumption Ranking (Highest to Lowest)</strong>
                </div>
                <div class="card-body p-0" style="overflow-x: auto;">
                    <asp:GridView ID="gvIndConsumptionRanking" runat="server" AutoGenerateColumns="false" DataKeyNames="PersonKey"
                        CssClass="table table-sm table-bordered table-striped table-hover mb-0" OnRowCommand="gvIndConsumptionRanking_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="RankOrder" HeaderText="Rank #" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold text-nowrap" />
                            <asp:BoundField DataField="OfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light fw-bold text-primary" ItemStyle-CssClass="fw-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="RankRate" HeaderText="Rank / Rate" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="PersonName" HeaderText="Person Name" HeaderStyle-CssClass="bg-light fw-bold" />
                            <asp:BoundField DataField="PostedStation" HeaderText="Station" HeaderStyle-CssClass="bg-light text-nowrap" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="TotalBills" HeaderText="Bills" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="CreditTotal" HeaderText="Monthly Account (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-primary fw-bold text-nowrap" />
                            <asp:BoundField DataField="CashTotal" HeaderText="Cash / Visitor (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success fw-bold text-nowrap" />
                            <asp:BoundField DataField="TotalConsumed" HeaderText="Total Consumption (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-danger text-nowrap" />
                            <asp:TemplateField HeaderText="Details" HeaderStyle-CssClass="bg-light text-center no-print" ItemStyle-CssClass="text-center text-nowrap no-print">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnViewIndPersonDetails" runat="server" CommandName="ViewPersonItems" CommandArgument='<%# Eval("PersonKey") %>'
                                        CssClass="btn btn-outline-primary btn-sm py-0 fw-bold" CausesValidation="false">
                                        <i class="fas fa-eye me-1"></i> View Details
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No individual consumption records found for the selected date / range.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- INDIVIDUAL PERSON ITEM CONSUMPTION DETAIL MODAL -->
            <asp:Panel ID="pnlIndConsumptionDetailModal" runat="server" Visible="false">
                <div style="position: fixed; inset: 0; background: rgba(15, 23, 42, 0.58); z-index: 1055; display: flex; align-items: center; justify-content: center; padding: 16px;">
                    <div class="card shadow-lg w-100" style="max-width: 900px; max-height: 92vh; overflow-y: auto; border-color: #6f42c1;">
                        <div class="card-header text-white py-2 d-flex justify-content-between align-items-center" style="background-color: #6f42c1;">
                            <strong class="fs-6"><i class="fas fa-user-tag me-2"></i>Individual Item Consumption Details</strong>
                            <div class="d-flex gap-2">
                                <button type="button" class="btn btn-light btn-sm fw-bold" onclick="printIndPersonDetailModal();">
                                    <i class="fas fa-print me-1"></i> Print
                                </button>
                                <asp:LinkButton ID="btnCloseIndDetailModal" runat="server" CssClass="btn btn-outline-light btn-sm" OnClick="btnCloseIndDetailModal_Click" CausesValidation="false">
                                    <i class="fas fa-times"></i> Close
                                </asp:LinkButton>
                            </div>
                        </div>
                        <div class="card-body bg-light" id="divPrintableIndPersonDetail">
                            <div class="card border-secondary mb-3">
                                <div class="card-body py-2 px-3 bg-white">
                                    <div class="row g-2 small">
                                        <div class="col-md-4"><strong>Name:</strong> <asp:Label ID="lblIndDetName" runat="server" CssClass="fw-bold text-dark"></asp:Label></div>
                                        <div class="col-md-2"><strong>Rank:</strong> <asp:Label ID="lblIndDetRank" runat="server" CssClass="fw-bold"></asp:Label></div>
                                        <div class="col-md-3"><strong>Official No:</strong> <asp:Label ID="lblIndDetOffNo" runat="server" CssClass="fw-bold text-primary"></asp:Label></div>
                                        <div class="col-md-3"><strong>Station:</strong> <asp:Label ID="lblIndDetStation" runat="server"></asp:Label></div>
                                        <div class="col-md-4"><strong>Period:</strong> <asp:Label ID="lblIndDetPeriod" runat="server" CssClass="fw-bold"></asp:Label></div>
                                        <div class="col-md-3"><strong>Credit:</strong> Rs. <asp:Label ID="lblIndDetCredit" runat="server" CssClass="fw-bold text-primary"></asp:Label></div>
                                        <div class="col-md-2"><strong>Cash:</strong> Rs. <asp:Label ID="lblIndDetCash" runat="server" CssClass="fw-bold text-success"></asp:Label></div>
                                        <div class="col-md-3"><strong>Total:</strong> <span class="fw-bold text-danger">Rs. <asp:Label ID="lblIndDetTotal" runat="server"></asp:Label></span></div>
                                    </div>
                                </div>
                            </div>

                            <h6 class="fw-bold text-secondary mb-2"><i class="fas fa-wine-bottle me-1"></i>Items Consumed Breakdown</h6>
                            <div class="table-responsive bg-white border rounded mb-3">
                                <asp:GridView ID="gvIndPersonItems" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-striped mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" HeaderStyle-CssClass="bg-light fw-bold" ItemStyle-CssClass="fw-bold" />
                                        <asp:BoundField DataField="ServingUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="CreditQty" HeaderText="Credit Qty" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-primary" />
                                        <asp:BoundField DataField="CashQty" HeaderText="Cash Qty" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success" />
                                        <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-danger" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-2 text-muted small">No itemized consumption records found.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>

                            <h6 class="fw-bold text-secondary mb-2"><i class="fas fa-receipt me-1"></i>POS Bills / Receipts</h6>
                            <div class="table-responsive bg-white border rounded">
                                <asp:GridView ID="gvIndPersonBills" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                                        <asp:BoundField DataField="SaleDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" />
                                        <asp:BoundField DataField="PayTypeLabel" HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold" />
                                        <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <script type="text/javascript">
                function printIndConsumptionReport() {
                    var grid = document.getElementById('<%= gvIndConsumptionRanking.ClientID %>');
                    var fromEl = document.getElementById('<%= txtIndFromDate.ClientID %>');
                    var toEl = document.getElementById('<%= txtIndToDate.ClientID %>');
                    var stEl = document.getElementById('<%= ddlIndStation.ClientID %>');
                    var titleEl = document.getElementById('<%= lblPageTitle.ClientID %>');
                    var fromTxt = fromEl ? fromEl.value : '';
                    var toTxt = toEl ? toEl.value : '';
                    var stTxt = (stEl && stEl.selectedIndex >= 0) ? stEl.options[stEl.selectedIndex].text : 'All Stations';
                    var barTitle = titleEl ? titleEl.innerText.replace(' - Individual Consumption', '') : 'Wardroom Bar';

                    var headersHtml = '<tr>';
                    var rowsHtml = '';
                    if (grid) {
                        var trs = grid.querySelectorAll('tr');
                        if (trs.length > 0) {
                            var ths = trs[0].querySelectorAll('th');
                            for (var c = 0; c < ths.length; c++) {
                                if (ths[c].classList && ths[c].classList.contains('no-print')) continue;
                                var align = (c >= 6) ? 'right' : ((c === 0 || c === 2 || c === 5) ? 'center' : 'left');
                                headersHtml += '<th style="text-align:' + align + ';">' + ths[c].innerText + '</th>';
                            }
                            headersHtml += '</tr>';

                            for (var r = 1; r < trs.length; r++) {
                                var tds = trs[r].querySelectorAll('td');
                                if (tds.length <= 1) continue;
                                rowsHtml += '<tr>';
                                for (var c2 = 0; c2 < tds.length; c2++) {
                                    if (tds[c2].classList && tds[c2].classList.contains('no-print')) continue;
                                    var align2 = (c2 >= 6) ? 'right' : ((c2 === 0 || c2 === 2 || c2 === 5) ? 'center' : 'left');
                                    rowsHtml += '<td style="text-align:' + align2 + ';">' + tds[c2].innerText + '</td>';
                                }
                                rowsHtml += '</tr>';
                            }
                        }
                    }
                    if (!rowsHtml) rowsHtml = '<tr><td colspan="9" style="text-align:center; padding:14px;">No consumption records found.</td></tr>';

                    var totCons = document.getElementById('<%= lblIndTotalConsumption.ClientID %>')?.innerText || '0.00';
                    var totCred = document.getElementById('<%= lblIndCreditTotal.ClientID %>')?.innerText || '0.00';
                    var totCash = document.getElementById('<%= lblIndCashTotal.ClientID %>')?.innerText || '0.00';

                    var w = window.open('', '_blank', 'width=1100,height=760');
                    w.document.write('<!DOCTYPE html><html><head><title>Individual Consumption Report</title>');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;color:#111;margin:18px;} h2,h4{margin:0;text-align:center;} .meta,.sums{display:flex;justify-content:space-between;flex-wrap:wrap;gap:8px;margin:10px 0;padding:6px 10px;background:#f4f6f9;border:1px solid #ccc;} table{width:100%;border-collapse:collapse;margin-top:8px;} th,td{border:1px solid #999;padding:5px 7px;} th{background:#4c1d95;color:#fff;} .sigs{display:flex;justify-content:space-between;margin-top:42px;} .sig{width:30%;text-align:center;border-top:1px solid #333;padding-top:5px;font-weight:600;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h2>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h2>');
                    w.document.write('<h4 style="margin-top:4px;">INDIVIDUAL CONSUMPTION RANKING REPORT</h4>');
                    w.document.write('<div class="meta"><span><strong>Period:</strong> ' + fromTxt + ' to ' + toTxt + '</span><span><strong>Station:</strong> ' + stTxt + '</span><span><strong>Printed On:</strong> ' + new Date().toLocaleString() + '</span></div>');
                    w.document.write('<div class="sums"><span><strong>Credit:</strong> Rs. ' + totCred + '</span><span><strong>Cash:</strong> Rs. ' + totCash + '</span><span><strong>Total Consumption:</strong> Rs. ' + totCons + '</span></div>');
                    w.document.write('<table><thead>' + headersHtml + '</thead><tbody>' + rowsHtml + '</tbody></table>');
                    w.document.write('<div class="sigs"><div class="sig">Prepared By (Bar Clerk)</div><div class="sig">Checked By (Mess Secretary)</div><div class="sig">Approved By (OIC / Treasurer)</div></div>');
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }

                function printIndPersonDetailModal() {
                    var box = document.getElementById('divPrintableIndPersonDetail');
                    var titleEl = document.getElementById('<%= lblPageTitle.ClientID %>');
                    var barTitle = titleEl ? titleEl.innerText.replace(' - Individual Consumption', '') : 'Wardroom Bar';
                    if (!box) return;

                    var w = window.open('', '_blank', 'width=920,height=720');
                    w.document.write('<!DOCTYPE html><html><head><title>Individual Item Consumption</title>');
                    w.document.write('<link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;padding:18px;color:#111;} h3,h5{margin:0;text-align:center;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h3>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h3>');
                    w.document.write('<h5 style="margin:4px 0 14px 0;">INDIVIDUAL ITEM CONSUMPTION STATEMENT</h5>');
                    w.document.write(box.innerHTML);
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }
            </script>
        </asp:Panel>

        <!-- COMMON BAR & CONSUMPTION ANALYSIS (BEYOND INDIVIDUALS) -->
        <asp:Panel ID="pnlCommonAnalysis" runat="server" Visible="false">
            <div class="card shadow-sm border-success mb-3">
                <div class="card-header bg-success text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-chart-pie me-1"></i> Common Bar &amp; Consumption Analysis Filter</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">From Date</label>
                            <asp:TextBox ID="txtAnaFromDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">To Date</label>
                            <asp:TextBox ID="txtAnaToDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlAnaStation" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 d-flex gap-2">
                            <asp:LinkButton ID="btnLoadCommonAnalysis" runat="server" CssClass="btn btn-success fw-bold flex-fill" OnClick="btnLoadCommonAnalysis_Click">
                                <i class="fas fa-chart-bar me-1"></i> Analyze
                            </asp:LinkButton>
                            <button type="button" class="btn btn-dark fw-bold" onclick="printCommonAnalysis();">
                                <i class="fas fa-print me-1"></i> Print
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <div id="divPrintableCommonAnalysis">
                <!-- KPI CARDS -->
                <div class="row g-3 mb-3">
                    <div class="col-md">
                        <div class="card bg-light border-primary p-2 text-center">
                            <small class="text-secondary fw-bold">TOTAL BAR REVENUE</small>
                            <h5 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblAnaTotalRevenue" runat="server" Text="0.00"></asp:Label></h5>
                        </div>
                    </div>
                    <div class="col-md">
                        <div class="card bg-light border-secondary p-2 text-center">
                            <small class="text-secondary fw-bold">TOTAL COST (COGS)</small>
                            <h5 class="text-secondary mb-0 fw-bold">Rs. <asp:Label ID="lblAnaTotalCost" runat="server" Text="0.00"></asp:Label></h5>
                        </div>
                    </div>
                    <div class="col-md">
                        <div class="card bg-light border-success p-2 text-center">
                            <small class="text-secondary fw-bold">GROSS PROFIT &amp; MARGIN</small>
                            <h5 class="text-success mb-0 fw-bold"><asp:Label ID="lblAnaProfitMargin" runat="server" Text="Rs. 0.00 (0%)"></asp:Label></h5>
                        </div>
                    </div>
                    <div class="col-md">
                        <div class="card bg-light border-info p-2 text-center">
                            <small class="text-secondary fw-bold">CREDIT vs CASH MIX</small>
                            <div class="fw-bold text-dark mt-1"><asp:Label ID="lblAnaPaySplit" runat="server" Text="0% / 0%"></asp:Label></div>
                        </div>
                    </div>
                    <div class="col-md">
                        <div class="card bg-light border-danger p-2 text-center">
                            <small class="text-secondary fw-bold">LOW STOCK ALERTS</small>
                            <h5 class="text-danger mb-0 fw-bold"><asp:Label ID="lblAnaLowStockCount" runat="server" Text="0"></asp:Label> Items</h5>
                        </div>
                    </div>
                </div>

                <!-- 2x2 EXECUTIVE DECISION CHARTS -->
                <div class="row g-3 mb-3">
                    <div class="col-lg-6">
                        <div class="card shadow-sm h-100 border-secondary">
                            <div class="card-header bg-light py-2 d-flex justify-content-between align-items-center">
                                <strong class="text-dark"><i class="fas fa-chart-pie me-1 text-primary"></i> Consumption Level by Item Type</strong>
                                <span class="badge bg-primary bg-opacity-10 text-primary">Category Share</span>
                            </div>
                            <div class="card-body">
                                <asp:Literal ID="litAnaItemTypes" runat="server"></asp:Literal>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6">
                        <div class="card shadow-sm h-100 border-secondary">
                            <div class="card-header bg-light py-2 d-flex justify-content-between align-items-center">
                                <strong class="text-dark"><i class="fas fa-trophy me-1 text-success"></i> Fast-Moving Items &amp; Profit Contribution</strong>
                                <span class="badge bg-success bg-opacity-10 text-success">Top 8 Items</span>
                            </div>
                            <div class="card-body">
                                <asp:Literal ID="litAnaTopItems" runat="server"></asp:Literal>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6">
                        <div class="card shadow-sm h-100 border-secondary">
                            <div class="card-header bg-light py-2 d-flex justify-content-between align-items-center">
                                <strong class="text-dark"><i class="fas fa-calendar-alt me-1 text-info"></i> Daily Sales Trend (Credit vs Cash)</strong>
                                <span class="badge bg-info bg-opacity-10 text-dark">By Date</span>
                            </div>
                            <div class="card-body">
                                <asp:Literal ID="litAnaDailyTrend" runat="server"></asp:Literal>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6">
                        <div class="card shadow-sm h-100 border-secondary">
                            <div class="card-header bg-light py-2 d-flex justify-content-between align-items-center">
                                <strong class="text-dark"><i class="fas fa-exclamation-triangle me-1 text-danger"></i> Stock Reorder &amp; Low-Level Monitor</strong>
                                <span class="badge bg-danger bg-opacity-10 text-danger">Restock Priority</span>
                            </div>
                            <div class="card-body">
                                <asp:Literal ID="litAnaStockAlerts" runat="server"></asp:Literal>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <script type="text/javascript">
                function printCommonAnalysis() {
                    var box = document.getElementById('divPrintableCommonAnalysis');
                    var fromEl = document.getElementById('<%= txtAnaFromDate.ClientID %>');
                    var toEl = document.getElementById('<%= txtAnaToDate.ClientID %>');
                    var stEl = document.getElementById('<%= ddlAnaStation.ClientID %>');
                    var titleEl = document.getElementById('<%= lblPageTitle.ClientID %>');
                    if (!box) return;

                    var barTitle = titleEl ? titleEl.innerText.replace(' - Common Bar Analysis', '') : 'Wardroom Bar';
                    var stTxt = (stEl && stEl.selectedIndex >= 0) ? stEl.options[stEl.selectedIndex].text : 'All Stations';
                    var periodTxt = (fromEl ? fromEl.value : '') + ' to ' + (toEl ? toEl.value : '');

                    var w = window.open('', '_blank', 'width=1120,height=780');
                    w.document.write('<!DOCTYPE html><html><head><title>Common Bar Analysis</title>');
                    w.document.write('<link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;padding:16px;color:#111;} h3,h5{margin:0;text-align:center;} .meta{display:flex;justify-content:space-between;margin:10px 0;padding:6px 10px;background:#f4f6f9;border:1px solid #ccc;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h3>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h3>');
                    w.document.write('<h5 style="margin-top:4px;">BAR SALES &amp; CONSUMPTION ANALYSIS</h5>');
                    w.document.write('<div class="meta"><span><strong>Period:</strong> ' + periodTxt + '</span><span><strong>Station:</strong> ' + stTxt + '</span><span><strong>Printed On:</strong> ' + new Date().toLocaleString() + '</span></div>');
                    w.document.write(box.innerHTML);
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }
            </script>
        </asp:Panel>

        <!-- CURRENT STOCK REPORT -->
        <asp:Panel ID="pnlStockReport" runat="server" Visible="false">
            <div class="card shadow-sm mb-3" style="border-color: #0d9488;">
                <div class="card-header text-white py-2 d-flex justify-content-between align-items-center" style="background-color: #0d9488;">
                    <strong class="fs-6"><i class="fas fa-boxes me-1"></i> Current Stock Details &amp; Valuation Filter</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Instant Search (Code / Name / Category)</label>
                            <div class="input-group">
                                <span class="input-group-text bg-white"><i class="fas fa-search text-muted"></i></span>
                                <asp:TextBox ID="txtStockSearch" runat="server" CssClass="form-control fw-bold"
                                    placeholder="Type item name or code..." onkeyup="filterStockReportTable();"></asp:TextBox>
                                <button type="button" class="btn btn-outline-secondary" onclick="clearStockReportSearch();" title="Clear">
                                    <i class="fas fa-times"></i>
                                </button>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlStockStation" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStockFilter_SelectedIndexChanged" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Category</label>
                            <asp:DropDownList ID="ddlStockCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStockFilter_SelectedIndexChanged" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Stock Status</label>
                            <asp:DropDownList ID="ddlStockStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStockFilter_SelectedIndexChanged" CssClass="form-select fw-bold">
                                <asp:ListItem Value="ALL" Selected="True">All Items (Incl. Zero Stock)</asp:ListItem>
                                <asp:ListItem Value="INSTOCK">Available In Stock (&gt; 0)</asp:ListItem>
                                <asp:ListItem Value="HEALTHY">In Stock (Healthy Only)</asp:ListItem>
                                <asp:ListItem Value="LOW">Low Stock Alerts Only</asp:ListItem>
                                <asp:ListItem Value="OUT">Out of Stock Only</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 d-flex gap-2 flex-wrap">
                            <asp:LinkButton ID="btnLoadStockReport" runat="server" CssClass="btn text-white fw-bold flex-fill" style="background-color: #0d9488; border-color: #0d9488;" OnClick="btnLoadStockReport_Click">
                                <i class="fas fa-sync-alt me-1"></i> Refresh
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnExportStockExcel" runat="server" CssClass="btn btn-success fw-bold" OnClick="btnExportStockExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Excel
                            </asp:LinkButton>
                            <button type="button" class="btn btn-dark fw-bold" onclick="printStockReport();">
                                <i class="fas fa-print me-1"></i> Print
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <!-- STOCK KPI CARDS -->
            <div style="display:none;">
                <asp:LinkButton ID="btnStockKpiAll" runat="server" CommandArgument="ALL" OnClick="btnStockKpiFilter_Click" CausesValidation="false" Text="All" />
                <asp:LinkButton ID="btnStockKpiHealthy" runat="server" CommandArgument="HEALTHY" OnClick="btnStockKpiFilter_Click" CausesValidation="false" Text="Healthy" />
                <asp:LinkButton ID="btnStockKpiLow" runat="server" CommandArgument="LOW" OnClick="btnStockKpiFilter_Click" CausesValidation="false" Text="Low" />
                <asp:LinkButton ID="btnStockKpiOut" runat="server" CommandArgument="OUT" OnClick="btnStockKpiFilter_Click" CausesValidation="false" Text="Out" />
            </div>
            <div class="row g-3 mb-3">
                <div class="col-6 col-md">
                    <asp:Panel ID="pnlStockKpiAll" runat="server" CssClass="card bg-light p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="border-color: #0d9488; cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show all items &amp; batches">
                        <small class="text-secondary fw-bold">STOCK ENTRIES</small>
                        <h5 class="mb-0 fw-bold" style="color: #0f766e;"><asp:Label ID="lblStockListedCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
                <div class="col-6 col-md">
                    <asp:Panel ID="pnlStockKpiHealthy" runat="server" CssClass="card bg-light border-success p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show healthy in-stock items">
                        <small class="text-secondary fw-bold">IN STOCK</small>
                        <h5 class="text-success mb-0 fw-bold"><asp:Label ID="lblStockInStockCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
                <div class="col-6 col-md">
                    <asp:Panel ID="pnlStockKpiLow" runat="server" CssClass="card bg-light border-warning p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show low stock alerts">
                        <small class="text-secondary fw-bold">LOW STOCK</small>
                        <h5 class="text-warning mb-0 fw-bold"><asp:Label ID="lblStockLowCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
                <div class="col-6 col-md">
                    <asp:Panel ID="pnlStockKpiOut" runat="server" CssClass="card bg-light border-danger p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show out-of-stock items">
                        <small class="text-secondary fw-bold">OUT OF STOCK</small>
                        <h5 class="text-danger mb-0 fw-bold"><asp:Label ID="lblStockOutCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
                <div class="col-6 col-md">
                    <div class="card bg-light border-secondary p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">STOCK COST VALUE</small>
                        <h5 class="text-dark mb-0 fw-bold">Rs. <asp:Label ID="lblStockTotalCostValue" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-6 col-md">
                    <div class="card bg-light border-primary p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">STOCK SELL VALUE</small>
                        <h5 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblStockTotalSellValue" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-12 col-md">
                    <div class="card bg-light border-success p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">EXPECTED PROFIT</small>
                        <h5 class="text-success mb-0 fw-bold">Rs. <asp:Label ID="lblStockExpectedProfit" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
            </div>

            <!-- CURRENT STOCK TABLE -->
            <div class="card shadow-sm" style="border-color: #0d9488;">
                <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                    <strong><i class="fas fa-warehouse me-1"></i> Current Stock Balance &amp; Batch-Wise Pricing Breakdown</strong>
                    <span class="badge bg-info text-dark">Per-Batch Purchase &amp; Selling Prices</span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvStockReport" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                        CssClass="table table-hover table-bordered table-striped mb-0 align-middle"
                        OnRowDataBound="gvStockReport_RowDataBound" OnRowCommand="gvStockReport_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="fw-bold text-nowrap" />
                            <asp:BoundField DataField="ItemName" HeaderText="Item Name" HeaderStyle-CssClass="bg-light fw-bold" ItemStyle-CssClass="fw-bold" />
                            <asp:BoundField DataField="CategoryName" HeaderText="Category" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="BatchDisplay" HeaderText="Batch #" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold text-nowrap" />
                            <asp:BoundField DataField="ReceivedDateDisplay" HeaderText="Received Date" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap small" />
                            <asp:BoundField DataField="SourceReference" HeaderText="Purchase / Ref" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="small" />
                            <asp:BoundField DataField="UnitDisplay" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="StockQtyDisplay" HeaderText="Batch Stock" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="MinStockAlert" HeaderText="Min Alert" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="UnitPurchasePrice" HeaderText="Purchase Price (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end" />
                            <asp:BoundField DataField="UnitSellingPrice" HeaderText="Selling Price (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success fw-bold" />
                            <asp:BoundField DataField="TotalCostValue" HeaderText="Cost Value (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                            <asp:BoundField DataField="TotalSellValue" HeaderText="Sell Value (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-primary" />
                            <asp:BoundField DataField="ExpectedProfit" HeaderText="Profit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-success" />
                            <asp:BoundField DataField="StockStatusText" HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold text-nowrap" />
                            <asp:TemplateField HeaderText="Item Batches" HeaderStyle-CssClass="bg-light text-center no-print" ItemStyle-CssClass="text-center no-print">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnViewStockBatches" runat="server" CommandName="ViewItemBatches" CommandArgument='<%# Eval("ItemID") %>'
                                        CssClass="btn btn-outline-primary btn-sm py-0 fw-bold" CausesValidation="false">
                                        <i class="fas fa-layer-group me-1"></i> View All
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No stock items match the selected filter. Switch Stock Status to "All Items" to inspect out-of-stock items.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- BATCH-WISE STOCK DETAILS MODAL -->
            <asp:Panel ID="pnlStockBatchModal" runat="server" Visible="false">
                <div style="position: fixed; inset: 0; background: rgba(15, 23, 42, 0.58); z-index: 1055; display: flex; align-items: center; justify-content: center; padding: 16px;">
                    <div class="card shadow-lg w-100" style="max-width: 980px; max-height: 92vh; overflow-y: auto; border-color: #0d9488;">
                        <div class="card-header text-white py-2 d-flex justify-content-between align-items-center" style="background-color: #0d9488;">
                            <strong class="fs-6"><i class="fas fa-layer-group me-2"></i>Active FIFO Stock Batches Detail</strong>
                            <div class="d-flex gap-2">
                                <asp:LinkButton ID="btnCloseStockBatchModal" runat="server" CssClass="btn btn-outline-light btn-sm" OnClick="btnCloseStockBatchModal_Click" CausesValidation="false">
                                    <i class="fas fa-times"></i> Close
                                </asp:LinkButton>
                            </div>
                        </div>
                        <div class="card-body bg-light">
                            <div class="card border-secondary mb-3">
                                <div class="card-body py-2 px-3 bg-white">
                                    <div class="row g-2 small">
                                        <div class="col-md-4"><strong>Item:</strong> <asp:Label ID="lblBatchModalItemName" runat="server" CssClass="fw-bold text-dark"></asp:Label></div>
                                        <div class="col-md-2"><strong>Code:</strong> <asp:Label ID="lblBatchModalItemCode" runat="server" CssClass="fw-bold text-primary"></asp:Label></div>
                                        <div class="col-md-3"><strong>Category:</strong> <asp:Label ID="lblBatchModalCategory" runat="server" CssClass="fw-bold"></asp:Label></div>
                                        <div class="col-md-3"><strong>Station:</strong> <asp:Label ID="lblBatchModalStation" runat="server"></asp:Label></div>
                                        <div class="col-md-4"><strong>Total Available:</strong> <asp:Label ID="lblBatchModalTotalQty" runat="server" CssClass="fw-bold text-primary"></asp:Label></div>
                                        <div class="col-md-4"><strong>Total Cost Value:</strong> Rs. <asp:Label ID="lblBatchModalCostValue" runat="server" CssClass="fw-bold text-dark"></asp:Label></div>
                                        <div class="col-md-4"><strong>Total Selling Value:</strong> Rs. <asp:Label ID="lblBatchModalSellValue" runat="server" CssClass="fw-bold text-success"></asp:Label></div>
                                    </div>
                                </div>
                            </div>

                            <div class="table-responsive bg-white border rounded">
                                <asp:GridView ID="gvStockItemBatches" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-striped mb-0 align-middle">
                                    <Columns>
                                        <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light fw-bold" />
                                        <asp:BoundField DataField="BatchID" HeaderText="Batch #" DataFormatString="#{0}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold" />
                                        <asp:BoundField DataField="ReceivedDate" HeaderText="Received Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="SourceReference" HeaderText="Source / Purchase Ref" HeaderStyle-CssClass="bg-light" />
                                        <asp:BoundField DataField="ReceivedQuantity" HeaderText="Initial Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end" />
                                        <asp:BoundField DataField="RemainingQuantity" HeaderText="Remaining Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-primary" />
                                        <asp:BoundField DataField="UnitCostPerSalesUnit" HeaderText="Unit Cost (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end" />
                                        <asp:BoundField DataField="SellingPricePerSalesUnit" HeaderText="Sell Price (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success fw-bold" />
                                        <asp:BoundField DataField="BatchCostValue" HeaderText="Cost Value (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                                        <asp:BoundField DataField="BatchSellValue" HeaderText="Sell Value (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-primary" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-3 text-muted">No active stock batches remaining for this item in the selected station.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <script type="text/javascript">
                function filterStockReportTable() {
                    var input = document.getElementById('<%= txtStockSearch.ClientID %>');
                    var grid = document.getElementById('<%= gvStockReport.ClientID %>');
                    if (!input || !grid) return;

                    var q = (input.value || '').trim().toLowerCase();
                    var rows = grid.getElementsByTagName('tr');
                    for (var i = 1; i < rows.length; i++) {
                        var row = rows[i];
                        if (row.getElementsByTagName('td').length <= 1) continue;
                        if (row.classList && row.classList.contains('grand-total-row')) continue;
                        var text = (row.innerText || row.textContent || '').toLowerCase();
                        row.style.display = (!q || text.indexOf(q) !== -1) ? '' : 'none';
                    }
                }

                function clearStockReportSearch() {
                    var input = document.getElementById('<%= txtStockSearch.ClientID %>');
                    if (input) {
                        input.value = '';
                        filterStockReportTable();
                        input.focus();
                    }
                }

                function printStockReport() {
                    var grid = document.getElementById('<%= gvStockReport.ClientID %>');
                    var stEl = document.getElementById('<%= ddlStockStation.ClientID %>');
                    var catEl = document.getElementById('<%= ddlStockCategory.ClientID %>');
                    var statEl = document.getElementById('<%= ddlStockStatus.ClientID %>');
                    var titleEl = document.getElementById('<%= lblPageTitle.ClientID %>');

                    var barTitle = titleEl ? titleEl.innerText.replace(' - Stock Report', '') : 'Wardroom Bar';
                    var stTxt = (stEl && stEl.selectedIndex >= 0) ? stEl.options[stEl.selectedIndex].text : 'All Stations';
                    var catTxt = (catEl && catEl.selectedIndex >= 0) ? catEl.options[catEl.selectedIndex].text : 'All Categories';
                    var statTxt = (statEl && statEl.selectedIndex >= 0) ? statEl.options[statEl.selectedIndex].text : '';

                    var headersHtml = '<tr>';
                    var rowsHtml = '';
                    if (grid) {
                        var trs = grid.querySelectorAll('tr');
                        if (trs.length > 0) {
                            var ths = trs[0].querySelectorAll('th');
                            for (var c = 0; c < ths.length; c++) {
                                if (ths[c].classList && ths[c].classList.contains('no-print')) continue;
                                var align = (c === 8 || (c >= 10 && c <= 14)) ? 'right' : ((c === 4 || c === 5 || c === 7 || c === 9 || c === 15) ? 'center' : 'left');
                                headersHtml += '<th style="text-align:' + align + ';">' + ths[c].innerText + '</th>';
                            }
                            headersHtml += '</tr>';

                            for (var r = 1; r < trs.length; r++) {
                                if (trs[r].style.display === 'none') continue;
                                var tds = trs[r].querySelectorAll('td');
                                if (tds.length <= 1) continue;
                                var isFooter = trs[r].classList && trs[r].classList.contains('grand-total-row');
                                rowsHtml += isFooter ? '<tr style="font-weight:bold;background:#e2e8f0;">' : '<tr>';
                                for (var c2 = 0; c2 < tds.length; c2++) {
                                    if (tds[c2].classList && tds[c2].classList.contains('no-print')) continue;
                                    var align2 = (c2 === 8 || (c2 >= 10 && c2 <= 14)) ? 'right' : ((c2 === 4 || c2 === 5 || c2 === 7 || c2 === 9 || c2 === 15) ? 'center' : 'left');
                                    rowsHtml += '<td style="text-align:' + align2 + ';">' + tds[c2].innerText + '</td>';
                                }
                                rowsHtml += '</tr>';
                            }
                        }
                    }
                    if (!rowsHtml) rowsHtml = '<tr><td colspan="16" style="text-align:center; padding:14px;">No stock records to print.</td></tr>';

                    var totCost = document.getElementById('<%= lblStockTotalCostValue.ClientID %>')?.innerText || '0.00';
                    var totSell = document.getElementById('<%= lblStockTotalSellValue.ClientID %>')?.innerText || '0.00';
                    var totProfit = document.getElementById('<%= lblStockExpectedProfit.ClientID %>')?.innerText || '0.00';

                    var w = window.open('', '_blank', 'width=1120,height=780');
                    w.document.write('<!DOCTYPE html><html><head><title>Stock Report</title>');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:11px;padding:18px;color:#111;} h3,h5{margin:0;text-align:center;} .meta{display:flex;justify-content:space-between;flex-wrap:wrap;gap:8px;margin:12px 0;padding:8px 12px;background:#f4f6f9;border:1px solid #ccc;} .kpis{display:flex;gap:12px;margin-bottom:12px;} .kpi{flex:1;border:1px solid #ccc;padding:6px 10px;text-align:center;background:#fafafa;} table{width:100%;border-collapse:collapse;} th,td{border:1px solid #ccc;padding:5px 7px;} th{background:#0f766e;color:#fff;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h3>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h3>');
                    w.document.write('<h5 style="margin-top:4px;">CURRENT BAR STOCK &amp; VALUATION REPORT</h5>');
                    w.document.write('<div class="meta"><span><strong>Station:</strong> ' + stTxt + '</span><span><strong>Category:</strong> ' + catTxt + '</span><span><strong>Filter:</strong> ' + statTxt + '</span><span><strong>Printed On:</strong> ' + new Date().toLocaleString() + '</span></div>');
                    w.document.write('<div class="kpis"><div class="kpi"><strong>Stock Cost Value</strong><div>Rs. ' + totCost + '</div></div><div class="kpi"><strong>Stock Selling Value</strong><div>Rs. ' + totSell + '</div></div><div class="kpi"><strong>Expected Profit</strong><div>Rs. ' + totProfit + '</div></div></div>');
                    w.document.write('<table><thead>' + headersHtml + '</thead><tbody>' + rowsHtml + '</tbody></table>');
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }
            </script>
        </asp:Panel>

        <!-- USER TRANSACTIONS & SYSTEM ACTIVITY LOGS -->
        <asp:Panel ID="pnlUserTransactions" runat="server" Visible="false">
            <div class="card shadow-sm mb-3" style="border-color: #b45309;">
                <div class="card-header text-white py-2 d-flex justify-content-between align-items-center" style="background-color: #b45309;">
                    <strong class="fs-6"><i class="fas fa-user-shield me-1"></i> System User Logs &amp; Activity Report Filter</strong>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-2">
                            <label class="form-label fw-bold">From Date</label>
                            <asp:TextBox ID="txtUserLogFromDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">To Date</label>
                            <asp:TextBox ID="txtUserLogToDate" runat="server" TextMode="Date" CssClass="form-control fw-bold"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlUserLogStation" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Module / Activity</label>
                            <asp:DropDownList ID="ddlUserLogModule" runat="server" CssClass="form-select fw-bold">
                                <asp:ListItem Value="ALL" Selected="True">All Activities</asp:ListItem>
                                <asp:ListItem Value="POS">POS Sales &amp; Voids</asp:ListItem>
                                <asp:ListItem Value="PURCHASE">Purchases &amp; Approvals</asp:ListItem>
                                <asp:ListItem Value="RECOVERY">Recoveries &amp; Settlements</asp:ListItem>
                                <asp:ListItem Value="CASHBOOK">Cash Book Entries</asp:ListItem>
                                <asp:ListItem Value="STOCK">Stock Adjustments / Damage</asp:ListItem>
                                <asp:ListItem Value="AUDIT">System / Config Audit Logs</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">System User</label>
                            <asp:DropDownList ID="ddlUserLogOperator" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Search Details</label>
                            <asp:TextBox ID="txtUserLogSearch" runat="server" CssClass="form-control" placeholder="User, Ref, Action..."></asp:TextBox>
                        </div>
                        <div class="col-md-12 d-flex gap-2 justify-content-end flex-wrap">
                            <asp:LinkButton ID="btnLoadUserTransactions" runat="server" CssClass="btn text-white fw-bold" style="background-color: #b45309; border-color: #b45309;" OnClick="btnLoadUserTransactions_Click">
                                <i class="fas fa-search me-1"></i> Load User Logs
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnExportUserLogsExcel" runat="server" CssClass="btn btn-success fw-bold" OnClick="btnExportUserLogsExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Export Excel
                            </asp:LinkButton>
                            <button type="button" class="btn btn-dark fw-bold" onclick="printUserTransactionsReport();">
                                <i class="fas fa-print me-1"></i> Print
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <!-- KPI SUMMARY -->
            <div class="row g-3 mb-3">
                <div class="col-6 col-md">
                    <div class="card bg-light p-2 text-center h-100 d-flex flex-column justify-content-center" style="border-color: #b45309;">
                        <small class="text-secondary fw-bold">TOTAL ACTIVITIES</small>
                        <h5 class="mb-0 fw-bold" style="color: #b45309;"><asp:Label ID="lblUserLogTotalCount" runat="server" Text="0"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-6 col-md">
                    <div class="card bg-light border-primary p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">ACTIVE SYSTEM USERS</small>
                        <h5 class="text-primary mb-0 fw-bold"><asp:Label ID="lblUserLogUserCount" runat="server" Text="0"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-6 col-md">
                    <div class="card bg-light border-success p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">POS &amp; RECOVERIES</small>
                        <h5 class="text-success mb-0 fw-bold"><asp:Label ID="lblUserLogSalesRecCount" runat="server" Text="0"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-6 col-md">
                    <div class="card bg-light border-info p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">PURCHASES &amp; STOCK</small>
                        <h5 class="text-info mb-0 fw-bold"><asp:Label ID="lblUserLogStockPurCount" runat="server" Text="0"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-12 col-md">
                    <div class="card bg-light border-secondary p-2 text-center h-100 d-flex flex-column justify-content-center">
                        <small class="text-secondary fw-bold">SYSTEM AUDIT LOGS</small>
                        <h5 class="text-dark mb-0 fw-bold"><asp:Label ID="lblUserLogAuditCount" runat="server" Text="0"></asp:Label></h5>
                    </div>
                </div>
            </div>

            <!-- SECTION 1: OPERATOR SUMMARY -->
            <div class="card shadow-sm border-secondary mb-3">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-users-cog me-1"></i> Operator / User Activity Summary</strong>
                    <span class="badge bg-light text-dark">Per-User Breakdown</span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvUserLogSummary" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-striped table-hover mb-0 align-middle">
                        <Columns>
                            <asp:BoundField DataField="OperatorDisplay" HeaderText="System User (Rank &amp; Name)" HeaderStyle-CssClass="bg-light fw-bold" ItemStyle-CssClass="fw-bold" />
                            <asp:BoundField DataField="OperatorLoginID" HeaderText="Login / NIC" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="PosCount" HeaderText="POS Sales" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-primary fw-bold" />
                            <asp:BoundField DataField="PurchaseCount" HeaderText="Purchases / Appr." HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="RecoveryCount" HeaderText="Recoveries" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-success fw-bold" />
                            <asp:BoundField DataField="CashBookCount" HeaderText="Cash Book" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="StockOpCount" HeaderText="Stock Ops" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="AuditCount" HeaderText="Audit Logs" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="TotalCount" HeaderText="Total Activities" HeaderStyle-CssClass="bg-light text-center fw-bold" ItemStyle-CssClass="text-center fw-bold text-dark" />
                            <asp:BoundField DataField="LastActivity" HeaderText="Last Activity" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-3 text-muted">No system user activities recorded for the selected date range and filters.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- SECTION 2: DETAILED LOGS & TRANSACTIONS -->
            <div class="card shadow-sm" style="border-color: #b45309;">
                <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-history me-1"></i> Detailed System User Logs &amp; Activities</strong>
                    <span class="badge bg-warning text-dark">Chronological Audit Trail</span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvUserTransactions" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-striped table-hover mb-0 align-middle">
                        <Columns>
                            <asp:BoundField DataField="EventDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap small" />
                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="OperatorDisplay" HeaderText="System User" HeaderStyle-CssClass="bg-light fw-bold" ItemStyle-CssClass="fw-bold" />
                            <asp:BoundField DataField="OperatorLoginID" HeaderText="Login / NIC" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap small" />
                            <asp:BoundField DataField="ModuleName" HeaderText="Module" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold text-nowrap" />
                            <asp:BoundField DataField="ActionType" HeaderText="Action / Event" HeaderStyle-CssClass="bg-light fw-bold" ItemStyle-CssClass="fw-bold text-primary" />
                            <asp:BoundField DataField="ReferenceNo" HeaderText="Ref / Receipt No" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="Details" HeaderText="Activity Details / Remarks" HeaderStyle-CssClass="bg-light" />
                            <asp:BoundField DataField="AmountDisplay" HeaderText="Amount / Value (Rs.)" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-nowrap" />
                            <asp:BoundField DataField="SourceIP" HeaderText="IP / Source" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center small text-muted text-nowrap" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No user activity logs found matching the selected filters.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <script type="text/javascript">
                function printUserTransactionsReport() {
                    var sumGrid = document.getElementById('<%= gvUserLogSummary.ClientID %>');
                    var detGrid = document.getElementById('<%= gvUserTransactions.ClientID %>');
                    var fromEl = document.getElementById('<%= txtUserLogFromDate.ClientID %>');
                    var toEl = document.getElementById('<%= txtUserLogToDate.ClientID %>');
                    var stEl = document.getElementById('<%= ddlUserLogStation.ClientID %>');
                    var modEl = document.getElementById('<%= ddlUserLogModule.ClientID %>');
                    var usrEl = document.getElementById('<%= ddlUserLogOperator.ClientID %>');
                    var titleEl = document.getElementById('<%= lblPageTitle.ClientID %>');

                    var barTitle = titleEl ? titleEl.innerText.replace(' - User Transactions', '') : 'Wardroom Bar';
                    var fromTxt = fromEl ? fromEl.value : '';
                    var toTxt = toEl ? toEl.value : '';
                    var stTxt = (stEl && stEl.selectedIndex >= 0) ? stEl.options[stEl.selectedIndex].text : 'All Stations';
                    var modTxt = (modEl && modEl.selectedIndex >= 0) ? modEl.options[modEl.selectedIndex].text : 'All Activities';
                    var usrTxt = (usrEl && usrEl.selectedIndex >= 0) ? usrEl.options[usrEl.selectedIndex].text : 'All Users';

                    var w = window.open('', '_blank', 'width=1160,height=780');
                    w.document.write('<!DOCTYPE html><html><head><title>User Transactions &amp; System Logs</title>');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:11px;padding:18px;color:#111;} h3,h4,h5{margin:0;text-align:center;} h4{text-align:left;margin:14px 0 6px 0;color:#b45309;} .meta{display:flex;justify-content:space-between;flex-wrap:wrap;gap:8px;margin:12px 0;padding:8px 12px;background:#f4f6f9;border:1px solid #ccc;} table{width:100%;border-collapse:collapse;margin-bottom:14px;} th,td{border:1px solid #ccc;padding:5px 7px;} th{background:#b45309;color:#fff;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h3>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h3>');
                    w.document.write('<h5 style="margin-top:4px;">SYSTEM USER TRANSACTIONS &amp; ACTIVITY AUDIT REPORT</h5>');
                    w.document.write('<div class="meta"><span><strong>Period:</strong> ' + fromTxt + ' to ' + toTxt + '</span><span><strong>Station:</strong> ' + stTxt + '</span><span><strong>Module:</strong> ' + modTxt + '</span><span><strong>User:</strong> ' + usrTxt + '</span><span><strong>Printed:</strong> ' + new Date().toLocaleString() + '</span></div>');
                    w.document.write('<h4>1. Operator / User Activity Summary</h4>');
                    w.document.write(sumGrid ? sumGrid.outerHTML : '<p>No summary data.</p>');
                    w.document.write('<h4>2. Detailed System User Logs &amp; Activities</h4>');
                    w.document.write(detGrid ? detGrid.outerHTML : '<p>No detailed activity logs.</p>');
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }
            </script>
        </asp:Panel>

        <!-- REPORT TABS -->
        <ul id="ulReportTabs" runat="server" class="nav nav-pills mb-3" role="tablist">
            <li class="nav-item" id="liTabMonthlyRecovery" runat="server" visible="false">
                <asp:LinkButton ID="tabBtnMonthlyRecovery" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnMonthlyRecovery_Click">
                    <i class="fas fa-file-invoice-dollar me-1"></i> Monthly Recovery Report
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnCrossAccount" runat="server" CssClass="nav-link active fw-bold" OnClick="tabBtnCrossAccount_Click">
                    <i class="fas fa-boxes me-1"></i> 1. Monthly Stock Cross-Account (CROSS AC)
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnCashBook" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnCashBook_Click">
                    <i class="fas fa-book me-1"></i> 2. Cash Book & Transactions (CSH SUMARY)
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="tabBtnProfitLoss" runat="server" CssClass="nav-link fw-bold" OnClick="tabBtnProfitLoss_Click">
                    <i class="fas fa-balance-scale me-1"></i> 3. Profit & Loss Summary (PRO&LOST)
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: MONTHLY RECOVERY REPORT -->
        <asp:Panel ID="pnlMonthlyRecovery" runat="server" Visible="true">
            <div class="card shadow-sm border-primary mb-3">
                <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <strong class="fs-6"><i class="fas fa-filter me-1"></i> Monthly Recovery Report Filter</strong>
                    <asp:Label ID="lblRecoveryBatchStatus" runat="server"></asp:Label>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Month</label>
                            <asp:TextBox ID="txtRecoveryMonth" runat="server" TextMode="Month" CssClass="form-control fw-bold" AutoPostBack="true" OnTextChanged="txtRecoveryMonth_TextChanged"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Previous / Available Months</label>
                            <asp:DropDownList ID="ddlPreviousRecoveryMonth" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlPreviousRecoveryMonth_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlRecoveryStation" runat="server" CssClass="form-select fw-bold" AutoPostBack="true" OnSelectedIndexChanged="ddlRecoveryStation_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label fw-bold">Search Member</label>
                            <asp:TextBox ID="txtRecoverySearch" runat="server" CssClass="form-control" placeholder="Name, Rank or Official No..."></asp:TextBox>
                        </div>
                    </div>
                    <div class="row g-2 mt-2 justify-content-end">
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnViewMonthlyRecovery" runat="server" CssClass="btn btn-info text-white fw-bold w-100" OnClick="btnViewMonthlyRecovery_Click">
                                <i class="fas fa-eye me-1"></i> View
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnGenerateMonthlyRecovery" runat="server" CssClass="btn btn-primary fw-bold w-100" OnClick="btnGenerateMonthlyRecovery_Click">
                                <i class="fas fa-sync-alt me-1"></i> Generate
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-2 col-6" runat="server" id="divVoidRecoveryBtnCol" visible="true">
                            <asp:LinkButton ID="btnOpenVoidRecoveryBatch" runat="server" CssClass="btn btn-danger fw-bold w-100" OnClick="btnOpenVoidRecoveryBatch_Click" Visible="false" CausesValidation="false">
                                <i class="fas fa-ban me-1"></i> Void Generate
                            </asp:LinkButton>
                        </div>
                        <div class="col-md-2 col-6">
                            <button type="button" class="btn btn-dark fw-bold w-100" onclick="printMonthlyRecoveryReport();">
                                <i class="fas fa-print me-1"></i> Print
                            </button>
                        </div>
                        <div class="col-md-2 col-6">
                            <asp:LinkButton ID="btnExportMonthlyRecoveryExcel" runat="server" CssClass="btn btn-outline-success fw-bold w-100" OnClick="btnExportMonthlyRecoveryExcel_Click">
                                <i class="fas fa-file-excel me-1"></i> Export Excel
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RECOVERY SUMMARY CARDS -->
            <div class="row g-3 mb-3">
                <div class="col-md">
                    <div class="card bg-light border-primary p-2 text-center">
                        <small class="text-secondary fw-bold">MONTHLY RECOVERY (POS)</small>
                        <h5 class="text-primary mb-0 fw-bold">Rs. <asp:Label ID="lblRecTotalMonthlyRecovery" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-success p-2 text-center">
                        <small class="text-secondary fw-bold">CASH PAYMENT</small>
                        <h5 class="text-success mb-0 fw-bold">Rs. <asp:Label ID="lblRecTotalCashPayment" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-info p-2 text-center">
                        <small class="text-secondary fw-bold">MESS SUB AMOUNT</small>
                        <h5 class="text-info mb-0 fw-bold">Rs. <asp:Label ID="lblRecTotalMessSub" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-warning p-2 text-center">
                        <small class="text-secondary fw-bold">PREV MONTHS PENDING</small>
                        <h5 class="text-warning mb-0 fw-bold">Rs. <asp:Label ID="lblRecTotalPrevPending" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
                <div class="col-md">
                    <div class="card bg-light border-danger p-2 text-center">
                        <small class="text-secondary fw-bold">TOTAL DEDUCTION</small>
                        <h5 class="text-danger mb-0 fw-bold">Rs. <asp:Label ID="lblRecGrandTotalDeduction" runat="server" Text="0.00"></asp:Label></h5>
                    </div>
                </div>
            </div>

            <!-- MONTHLY RECOVERY GRID -->
            <div class="card shadow-sm border-secondary">
                <div class="card-header bg-secondary text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-table me-1"></i> Monthly Recovery &amp; Salary Deduction Statement</strong>
                    <span class="badge bg-light text-dark">Members: <asp:Label ID="lblRecMemberCount" runat="server" Text="0"></asp:Label></span>
                </div>
                <div class="card-body p-0" style="overflow-x: auto;">
                    <asp:GridView ID="gvMonthlyRecovery" runat="server" AutoGenerateColumns="false" DataKeyNames="CustomerNIC"
                        CssClass="table table-sm table-bordered table-striped table-hover mb-0" OnRowCommand="gvMonthlyRecovery_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="CustomerName" HeaderText="Name" HeaderStyle-CssClass="bg-light fw-bold" />
                            <asp:BoundField DataField="RankRate" HeaderText="Rank" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light fw-bold text-primary" ItemStyle-CssClass="fw-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="MonthlyRecoveryAmount" HeaderText="Monthly Recovery (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold" />
                            <asp:BoundField DataField="CashPaymentAmount" HeaderText="Cash Payment (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end text-success" ItemStyle-CssClass="text-end text-success fw-bold" />
                            <asp:BoundField DataField="MessSubAmount" HeaderText="Mess Sub Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end text-info" ItemStyle-CssClass="text-end text-info fw-bold" />
                            <asp:BoundField DataField="PrevPendingAmount" HeaderText="Prev Months Pending (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end text-warning" ItemStyle-CssClass="text-end text-muted" />
                            <asp:BoundField DataField="TotalDeductionAmount" HeaderText="Total Deduction (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold text-danger" ItemStyle-CssClass="text-end fw-bold text-danger" />
                            <asp:TemplateField HeaderText="View / Print" HeaderStyle-CssClass="bg-light text-center no-print" ItemStyle-CssClass="text-center text-nowrap no-print">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnViewRecMember" runat="server" CommandName="ViewMemberDetail" CommandArgument='<%# Eval("CustomerNIC") %>'
                                        CssClass="btn btn-outline-primary btn-sm py-0 fw-bold" CausesValidation="false">
                                        <i class="fas fa-eye me-1"></i> View / Print
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center py-4 text-muted">No recovery, subscription, or pending balances found for the selected month.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- MEMBER RECOVERY DETAIL & PRINT MODAL -->
            <asp:Panel ID="pnlRecoveryMemberModal" runat="server" Visible="false">
                <div style="position: fixed; inset: 0; background: rgba(15, 23, 42, 0.55); z-index: 1055; display: flex; align-items: center; justify-content: center; padding: 16px;">
                    <div class="card shadow-lg border-primary w-100" style="max-width: 860px; max-height: 92vh; overflow-y: auto;">
                        <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                            <strong class="fs-6"><i class="fas fa-user-check me-2"></i>Member Monthly Recovery Details (<asp:Label ID="lblModalRecMonth" runat="server"></asp:Label>)</strong>
                            <div class="d-flex gap-2">
                                <button type="button" class="btn btn-light btn-sm fw-bold" onclick="printMemberRecoveryModal();">
                                    <i class="fas fa-print me-1"></i> Print Statement
                                </button>
                                <asp:LinkButton ID="btnCloseRecoveryMemberModal" runat="server" CssClass="btn btn-outline-light btn-sm" OnClick="btnCloseRecoveryMemberModal_Click" CausesValidation="false">
                                    <i class="fas fa-times"></i> Close
                                </asp:LinkButton>
                            </div>
                        </div>
                        <div class="card-body bg-light" id="divPrintableMemberRecovery">
                            <div class="card border-secondary mb-3">
                                <div class="card-body py-2 px-3 bg-white">
                                    <div class="row g-2 small">
                                        <div class="col-md-4"><strong>Name:</strong> <asp:Label ID="lblModalRecName" runat="server" CssClass="fw-bold text-dark"></asp:Label></div>
                                        <div class="col-md-3"><strong>Rank:</strong> <asp:Label ID="lblModalRecRank" runat="server" CssClass="fw-bold"></asp:Label></div>
                                        <div class="col-md-3"><strong>Official No:</strong> <asp:Label ID="lblModalRecOffNo" runat="server" CssClass="fw-bold text-primary"></asp:Label></div>
                                        <div class="col-md-2"><strong>Station:</strong> <asp:Label ID="lblModalRecStation" runat="server"></asp:Label></div>
                                    </div>
                                </div>
                            </div>

                            <div class="row g-2 mb-3 text-center">
                                <div class="col">
                                    <div class="card p-2 border-primary">
                                        <small class="text-muted fw-bold">MONTHLY RECOVERY</small>
                                        <div class="fw-bold text-primary">Rs. <asp:Label ID="lblModalRecMonthly" runat="server" Text="0.00"></asp:Label></div>
                                    </div>
                                </div>
                                <div class="col">
                                    <div class="card p-2 border-success">
                                        <small class="text-muted fw-bold">CASH PAYMENT</small>
                                        <div class="fw-bold text-success">- Rs. <asp:Label ID="lblModalRecCash" runat="server" Text="0.00"></asp:Label></div>
                                    </div>
                                </div>
                                <div class="col">
                                    <div class="card p-2 border-info">
                                        <small class="text-muted fw-bold">MESS SUB AMOUNT</small>
                                        <div class="fw-bold text-info">Rs. <asp:Label ID="lblModalRecMessSub" runat="server" Text="0.00"></asp:Label></div>
                                    </div>
                                </div>
                                <div class="col">
                                    <div class="card p-2 border-warning">
                                        <small class="text-muted fw-bold">PREV PENDING</small>
                                        <div class="fw-bold text-warning">Rs. <asp:Label ID="lblModalRecPrev" runat="server" Text="0.00"></asp:Label></div>
                                    </div>
                                </div>
                                <div class="col">
                                    <div class="card p-2 border-danger bg-danger bg-opacity-10">
                                        <small class="text-danger fw-bold">TOTAL DEDUCTION</small>
                                        <div class="fw-bold text-danger fs-6">Rs. <asp:Label ID="lblModalRecTotalDeduct" runat="server" Text="0.00"></asp:Label></div>
                                    </div>
                                </div>
                            </div>

                            <h6 class="fw-bold text-secondary mb-2"><i class="fas fa-receipt me-1"></i>POS Monthly Recovery / Credit Bills</h6>
                            <div class="table-responsive bg-white border rounded mb-3">
                                <asp:GridView ID="gvRecMemberPosBills" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                                        <asp:BoundField DataField="SaleDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                        <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" />
                                        <asp:BoundField DataField="ItemsSummary" HeaderText="Items" HeaderStyle-CssClass="bg-light" />
                                        <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-2 text-muted small">No POS monthly recovery bills in this month.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>

                            <h6 class="fw-bold text-secondary mb-2"><i class="fas fa-money-bill-wave me-1"></i>Cash / Direct Bill Payments in Selected Month</h6>
                            <div class="table-responsive bg-white border rounded">
                                <asp:GridView ID="gvRecMemberCashReceipts" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="RecoveryReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-success" />
                                        <asp:BoundField DataField="ConfirmationDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                        <asp:BoundField DataField="PaymentType" HeaderText="Method" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" HeaderStyle-CssClass="bg-light" />
                                        <asp:BoundField DataField="AmountReceived" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-success" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-2 text-muted small">No cash recovery payments recorded in this month.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- VOID GENERATED MONTH CONFIRMATION MODAL -->
            <asp:Panel ID="pnlVoidRecoveryBatchModal" runat="server" Visible="false">
                <div style="position: fixed; inset: 0; background: rgba(15, 23, 42, 0.58); z-index: 1060; display: flex; align-items: center; justify-content: center; padding: 16px;">
                    <div class="card shadow-lg border-danger w-100" style="max-width: 500px;">
                        <div class="card-header bg-danger text-white py-2 d-flex justify-content-between align-items-center">
                            <strong class="fs-6"><i class="fas fa-exclamation-triangle me-2"></i>Void Monthly Recovery Generation</strong>
                            <asp:LinkButton ID="btnCancelVoidRecoveryBatchTop" runat="server" CssClass="btn btn-outline-light btn-sm py-0" OnClick="btnCancelVoidRecoveryBatch_Click" CausesValidation="false">
                                <i class="fas fa-times"></i>
                            </asp:LinkButton>
                        </div>
                        <div class="card-body">
                            <div class="alert alert-warning py-2 px-3 small mb-3">
                                <i class="fas fa-info-circle me-1"></i>
                                You are about to <strong>VOID</strong> the generated Monthly Recovery batch for <strong><asp:Label ID="lblVoidBatchMonth" runat="server"></asp:Label></strong>
                                (<strong class="text-primary"><asp:Label ID="lblVoidBatchStation" runat="server"></asp:Label></strong>).
                                <asp:HiddenField ID="hdnVoidBatchLocId" runat="server" />
                                This reverses generated monthly bill records for this station (where salary deduction is not yet finalized) and unlocks the <strong>Generate</strong> button so corrections can be made and re-generated.
                            </div>
                            <asp:Label ID="lblVoidBatchError" runat="server"></asp:Label>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Void Reason / Remarks <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtVoidBatchReason" runat="server" CssClass="form-control" placeholder="e.g. Human error - bill correction needed before re-generating..."></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Verify Your Login Password <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtVoidBatchPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter your password to confirm void..."></asp:TextBox>
                            </div>
                            <div class="d-flex justify-content-end gap-2">
                                <asp:LinkButton ID="btnCancelVoidRecoveryBatch" runat="server" CssClass="btn btn-outline-secondary fw-bold" OnClick="btnCancelVoidRecoveryBatch_Click" CausesValidation="false">
                                    Cancel
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnConfirmVoidRecoveryBatch" runat="server" CssClass="btn btn-danger fw-bold" OnClick="btnConfirmVoidRecoveryBatch_Click" CausesValidation="false">
                                    <i class="fas fa-ban me-1"></i> Confirm Void Generate
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <script type="text/javascript">
                function printMonthlyRecoveryReport() {
                    var grid = document.getElementById('<%= gvMonthlyRecovery.ClientID %>');
                    var monthEl = document.getElementById('<%= txtRecoveryMonth.ClientID %>');
                    var stationEl = document.getElementById('<%= ddlRecoveryStation.ClientID %>');
                    var pageTitleEl = document.getElementById('<%= lblPageTitle.ClientID %>');
                    var monthText = monthEl ? monthEl.value : '';
                    var stationText = (stationEl && stationEl.selectedIndex >= 0) ? stationEl.options[stationEl.selectedIndex].text : 'All Stations';
                    var barTitle = pageTitleEl ? pageTitleEl.innerText.replace(' - Financial & Accounting Reports', '') : 'Wardroom Bar';

                    var headersHtml = '<tr><th style="text-align:center;">#</th>';
                    var rowsHtml = '';
                    if (grid) {
                        var trs = grid.querySelectorAll('tr');
                        if (trs.length > 0) {
                            var ths = trs[0].querySelectorAll('th');
                            for (var c = 0; c < ths.length; c++) {
                                if (ths[c].classList && ths[c].classList.contains('no-print')) continue;
                                var align = (c >= 3) ? 'right' : (c === 1 ? 'center' : 'left');
                                headersHtml += '<th style="text-align:' + align + ';">' + ths[c].innerText + '</th>';
                            }
                            headersHtml += '</tr>';

                            var rowNo = 0;
                            for (var r = 1; r < trs.length; r++) {
                                var tds = trs[r].querySelectorAll('td');
                                if (tds.length <= 1) continue;
                                rowNo++;
                                rowsHtml += '<tr><td style="text-align:center;">' + rowNo + '</td>';
                                for (var c2 = 0; c2 < tds.length; c2++) {
                                    if (tds[c2].classList && tds[c2].classList.contains('no-print')) continue;
                                    var align2 = (c2 >= 3) ? 'right' : (c2 === 1 ? 'center' : 'left');
                                    rowsHtml += '<td style="text-align:' + align2 + ';">' + tds[c2].innerText + '</td>';
                                }
                                rowsHtml += '</tr>';
                            }
                        }
                    }
                    if (!rowsHtml) {
                        rowsHtml = '<tr><td colspan="9" style="text-align:center; padding:16px; color:#666;">No recovery records found for the selected month.</td></tr>';
                    }

                    var totMonthly = document.getElementById('<%= lblRecTotalMonthlyRecovery.ClientID %>')?.innerText || '0.00';
                    var totCash = document.getElementById('<%= lblRecTotalCashPayment.ClientID %>')?.innerText || '0.00';
                    var totMess = document.getElementById('<%= lblRecTotalMessSub.ClientID %>')?.innerText || '0.00';
                    var totPrev = document.getElementById('<%= lblRecTotalPrevPending.ClientID %>')?.innerText || '0.00';
                    var totDed = document.getElementById('<%= lblRecGrandTotalDeduction.ClientID %>')?.innerText || '0.00';

                    var w = window.open('', '_blank', 'width=1100,height=750');
                    w.document.write('<!DOCTYPE html><html><head><title>Monthly Recovery Report - ' + monthText + '</title>');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;color:#111;margin:20px;} h2,h4{margin:0;text-align:center;} .meta{display:flex;justify-content:space-between;margin:12px 0;padding:6px 10px;background:#f4f6f9;border:1px solid #ccc;font-size:12px;} table{width:100%;border-collapse:collapse;margin-top:8px;} th,td{border:1px solid #999;padding:5px 7px;} th{background:#1a5276;color:#fff;font-weight:bold;} tfoot td{background:#eef2f7;font-weight:bold;border-top:2px solid #333;} .sigs{display:flex;justify-content:space-between;margin-top:48px;} .sig-box{width:28%;text-align:center;border-top:1px solid #333;padding-top:6px;font-weight:600;} @media print{body{margin:10px;}}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h2>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h2>');
                    w.document.write('<h4 style="margin-top:4px;">MONTHLY RECOVERY &amp; SALARY DEDUCTION REPORT</h4>');
                    w.document.write('<div class="meta"><span><strong>Billing Month:</strong> ' + monthText + '</span><span><strong>Station:</strong> ' + stationText + '</span><span><strong>Printed On:</strong> ' + new Date().toLocaleString() + '</span></div>');
                    w.document.write('<table><thead>' + headersHtml + '</thead><tbody>' + rowsHtml + '</tbody>');
                    w.document.write('<tfoot><tr><td colspan="4" style="text-align:right;">GRAND TOTAL (Rs.)</td><td style="text-align:right;">' + totMonthly + '</td><td style="text-align:right;">' + totCash + '</td><td style="text-align:right;">' + totMess + '</td><td style="text-align:right;">' + totPrev + '</td><td style="text-align:right;">' + totDed + '</td></tr></tfoot></table>');
                    w.document.write('<div class="sigs"><div class="sig-box">Prepared By (Bar Clerk)</div><div class="sig-box">Checked By (Mess Secretary)</div><div class="sig-box">Approved By (OIC / Treasurer)</div></div>');
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 250);
                }

                function printMemberRecoveryModal() {
                    var box = document.getElementById('divPrintableMemberRecovery');
                    var monthEl = document.getElementById('<%= lblModalRecMonth.ClientID %>');
                    var pageTitleEl = document.getElementById('<%= lblPageTitle.ClientID %>');
                    var barTitle = pageTitleEl ? pageTitleEl.innerText.replace(' - Financial & Accounting Reports', '') : 'Wardroom Bar';
                    if (!box) return;

                    var w = window.open('', '_blank', 'width=920,height=700');
                    w.document.write('<!DOCTYPE html><html><head><title>Member Recovery Statement</title>');
                    w.document.write('<link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />');
                    w.document.write('<style>body{font-family:Segoe UI,Arial,sans-serif;font-size:12px;padding:18px;color:#111;} h3,h5{margin:0;text-align:center;} .sig-row{display:flex;justify-content:space-between;margin-top:42px;} .sig{width:35%;text-align:center;border-top:1px solid #333;padding-top:5px;font-weight:600;}</style>');
                    w.document.write('</head><body>');
                    w.document.write('<h3>SRI LANKA COAST GUARD - ' + barTitle.toUpperCase() + '</h3>');
                    w.document.write('<h5 style="margin:4px 0 14px 0;">MEMBER MONTHLY RECOVERY STATEMENT (' + (monthEl ? monthEl.innerText : '') + ')</h5>');
                    w.document.write(box.innerHTML);
                    w.document.write('<div class="sig-row"><div class="sig">Bar Clerk / Secretary</div><div class="sig">Member Signature</div></div>');
                    w.document.write('</body></html>');
                    w.document.close();
                    w.focus();
                    setTimeout(function () { w.print(); }, 300);
                }
            </script>
        </asp:Panel>

        <!-- TAB 2: MONTHLY STOCK CROSS-ACCOUNT (CROSS AC) -->
        <asp:Panel ID="pnlCrossAccount" runat="server" Visible="false">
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
                    <asp:GridView ID="gvCrossAccount" runat="server" AutoGenerateColumns="false" ShowFooter="true" CssClass="table table-sm table-bordered table-striped table-hover mb-0">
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

        <!-- TAB 2: CASH BOOK & TRANSACTIONS (CSH SUMARY) -->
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

        <!-- TAB 3: PROFIT & LOSS SUMMARY (PRO&LOST) -->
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
    </div>
</asp:Content>

