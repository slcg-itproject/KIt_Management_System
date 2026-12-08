<%@ Page Title="Bill Analysis &amp; Dashboard - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Analysis_Dashboard.aspx.cs" Inherits="CG_Dashboard.Bill_Analysis_Dashboard" %>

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
            font-size: 1.02rem;
        }
        .kpi-tile {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            background: #ffffff;
            padding: 1rem 1.15rem;
            height: 100%;
            border-left: 4px solid #135a7c;
        }
        .kpi-tile.kpi-teal { border-left-color: #0d9488; }
        .kpi-tile.kpi-amber { border-left-color: #d97706; }
        .kpi-tile.kpi-indigo { border-left-color: #4f46e5; }
        .kpi-tile.kpi-rose { border-left-color: #e11d48; }
        .kpi-label {
            font-size: 0.74rem;
            font-weight: 700;
            text-transform: uppercase;
            color: #5a7086;
            letter-spacing: 0.03em;
        }
        .kpi-value {
            font-size: 1.45rem;
            font-weight: 800;
            color: #0d3b66;
            margin-top: 0.15rem;
        }
        .kpi-sub {
            font-size: 0.78rem;
            color: #64748b;
            margin-top: 0.2rem;
        }
        .bar-track {
            width: 100%;
            height: 12px;
            background: #e9f0f7;
            border-radius: 999px;
            overflow: hidden;
        }
        .bar-fill {
            height: 100%;
            border-radius: 999px;
            transition: width 0.3s ease;
        }
        .bill-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.82rem;
            white-space: nowrap;
        }
        .bill-table td {
            vertical-align: middle !important;
            font-size: 0.86rem;
        }
        .trend-svg-wrap {
            width: 100%;
            overflow-x: auto;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-chart-pie mr-2 text-warning"></i>Bill Analysis &amp; Dashboard
                </h3>
                <small class="text-muted">Visual analytics on utility spending, monthly trends, approval status, and limit exceptions</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <asp:HyperLink ID="lnkOpenReports" runat="server" NavigateUrl="~/Bill_Reports.aspx" CssClass="btn btn-sm btn-dark font-weight-bold mr-2" Visible="false">
                    <i class="fas fa-file-alt mr-1"></i> Open Reports
                </asp:HyperLink>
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

        <!-- FILTERS -->
        <div class="card bill-card shadow-sm mb-3">
            <div class="card-body py-3">
                <div class="row align-items-end">
                    <div class="col-md-2 mb-2 mb-md-0">
                        <label class="small font-weight-bold text-uppercase mb-1">From Date</label>
                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-2 mb-md-0">
                        <label class="small font-weight-bold text-uppercase mb-1">To Date</label>
                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-2 mb-md-0">
                        <label class="small font-weight-bold text-uppercase mb-1">Bill Type</label>
                        <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-2 mb-md-0">
                        <label class="small font-weight-bold text-uppercase mb-1">Location</label>
                        <asp:DropDownList ID="ddlFilterLocation" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-2 mb-md-0">
                        <label class="small font-weight-bold text-uppercase mb-1">Approval Status</label>
                        <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control form-control-sm">
                            <asp:ListItem Text="All Statuses" Value="All" Selected="True" />
                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Approved" Value="Approved" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 d-flex">
                        <asp:Button ID="btnApplyFilters" runat="server" Text="Apply" CssClass="btn btn-sm btn-primary font-weight-bold mr-2 flex-fill" OnClick="btnApplyFilters_Click" />
                        <asp:Button ID="btnResetFilters" runat="server" Text="Reset" CssClass="btn btn-sm btn-outline-secondary font-weight-bold" OnClick="btnResetFilters_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- KPI CARDS -->
        <div class="row mb-3">
            <div class="col-md-6 col-lg mb-3">
                <div class="kpi-tile">
                    <div class="kpi-label">Active Bill Accounts</div>
                    <div class="kpi-value"><asp:Label ID="lblKpiRegistered" runat="server" Text="0"></asp:Label></div>
                    <div class="kpi-sub"><asp:Label ID="lblKpiRegisteredSub" runat="server" Text="Registered active utilities"></asp:Label></div>
                </div>
            </div>
            <div class="col-md-6 col-lg mb-3">
                <div class="kpi-tile kpi-indigo">
                    <div class="kpi-label">Payment Batches</div>
                    <div class="kpi-value"><asp:Label ID="lblKpiBatches" runat="server" Text="0"></asp:Label></div>
                    <div class="kpi-sub"><asp:Label ID="lblKpiBatchesSub" runat="server" Text="0 Pending | 0 Approved"></asp:Label></div>
                </div>
            </div>
            <div class="col-md-6 col-lg mb-3">
                <div class="kpi-tile kpi-amber">
                    <div class="kpi-label">Total Bill Charges (Rs.)</div>
                    <div class="kpi-value"><asp:Label ID="lblKpiTotalCharges" runat="server" Text="0.00"></asp:Label></div>
                    <div class="kpi-sub">Net charges in period</div>
                </div>
            </div>
            <div class="col-md-6 col-lg mb-3">
                <div class="kpi-tile kpi-teal">
                    <div class="kpi-label">Total Payments (Rs.)</div>
                    <div class="kpi-value"><asp:Label ID="lblKpiTotalPayments" runat="server" Text="0.00"></asp:Label></div>
                    <div class="kpi-sub">Recorded settlements</div>
                </div>
            </div>
            <div class="col-md-6 col-lg mb-3">
                <div class="kpi-tile kpi-rose">
                    <div class="kpi-label">Limit / Balance Alerts</div>
                    <div class="kpi-value"><asp:Label ID="lblKpiExceptions" runat="server" Text="0"></asp:Label></div>
                    <div class="kpi-sub"><asp:Label ID="lblKpiOutstandingSub" runat="server" Text="Over Max Usage lines"></asp:Label></div>
                </div>
            </div>
        </div>

        <!-- CHARTS ROW 1 -->
        <div class="row">
            <div class="col-lg-7 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-chart-bar mr-2 text-primary"></i>Monthly Expenditure vs Payment Trend
                        </h5>
                    </div>
                    <div class="card-body">
                        <div class="trend-svg-wrap">
                            <asp:Literal ID="litMonthlyTrendChart" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-5 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-layer-group mr-2 text-primary"></i>Spend Breakdown by Bill Type
                        </h5>
                    </div>
                    <div class="card-body">
                        <asp:Literal ID="litTypeBreakdown" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>
        </div>

        <!-- CHARTS ROW 2 -->
        <div class="row">
            <div class="col-lg-6 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-map-marked-alt mr-2 text-primary"></i>Top Locations by Expenditure
                        </h5>
                    </div>
                    <div class="card-body">
                        <asp:Literal ID="litLocationBreakdown" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>

            <div class="col-lg-6 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-tasks mr-2 text-primary"></i>Approval Status Distribution
                        </h5>
                    </div>
                    <div class="card-body">
                        <asp:Literal ID="litApprovalBreakdown" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>
        </div>

        <!-- OVER LIMIT / RECENT TABLE -->
        <div class="row">
            <div class="col-lg-6 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-exclamation-triangle mr-2 text-danger"></i>Telephone Max Usage Limit Exceptions
                        </h5>
                    </div>
                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvOverLimit" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover table-sm bill-table mb-0"
                                EmptyDataText="No telephone usage over-limit exceptions found for selected filters.">
                                <Columns>
                                    <asp:BoundField DataField="PaymentDateStr" HeaderText="Date" />
                                    <asp:BoundField DataField="LocationName" HeaderText="Location" />
                                    <asp:BoundField DataField="AccountOrPhone" HeaderText="Phone / Account" />
                                    <asp:BoundField DataField="MaxLimitStr" HeaderText="Max Limit (Rs.)" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="ChargeStr" HeaderText="Charges (Rs.)" ItemStyle-CssClass="text-right font-weight-bold" />
                                    <asp:BoundField DataField="ExcessStr" HeaderText="Excess (Rs.)" ItemStyle-CssClass="text-right text-danger font-weight-bold" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-6 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-history mr-2 text-primary"></i>Recent Bill Payment Batches
                        </h5>
                    </div>
                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvRecentBatches" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover table-sm bill-table mb-0"
                                EmptyDataText="No payment batches found for selected filters.">
                                <Columns>
                                    <asp:BoundField DataField="PaymentBatchID" HeaderText="Batch #" />
                                    <asp:BoundField DataField="PaymentDateStr" HeaderText="Date" />
                                    <asp:BoundField DataField="MasterInvoiceNo" HeaderText="Invoice" />
                                    <asp:BoundField DataField="CategoryDisplay" HeaderText="Category" />
                                    <asp:BoundField DataField="TotalChargesStr" HeaderText="Charges (Rs.)" ItemStyle-CssClass="text-right font-weight-bold" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span class='<%# GetStatusBadgeClass(Convert.ToString(Eval("ApprovalStatus"))) %>'>
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStatus"))) %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
