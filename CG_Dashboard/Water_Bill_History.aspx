<%@ Page Title="Water Bill Payment History & Reports" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Water_Bill_History.aspx.cs" Inherits="CG_Dashboard.Water_Bill_History" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .history-container {
            background: #f0f8ff;
            min-height: 100vh;
            padding: 20px;
        }
        .water-header-box {
            background: linear-gradient(135deg, #0277bd 0%, #0097a7 100%);
            color: #ffffff;
            padding: 15px 25px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .kpi-card {
            background: #ffffff;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.06);
            border-left: 5px solid #0288d1;
            margin-bottom: 20px;
            transition: transform 0.2s;
        }
        .kpi-card:hover {
            transform: translateY(-2px);
        }
        .kpi-card.success { border-left-color: #2e7d32; }
        .kpi-card.warning { border-left-color: #f57c00; }
        .kpi-card.info { border-left-color: #0097a7; }
        .kpi-title { font-size: 13px; color: #666; font-weight: 600; text-transform: uppercase; margin-bottom: 5px; }
        .kpi-value { font-size: 26px; font-weight: 700; color: #1a3c6e; }

        .filter-card {
            background: #ffffff;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.06);
            margin-bottom: 20px;
            border: 1px solid #e1f5fe;
        }

        .badge-status {
            padding: 5px 12px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 700;
            display: inline-block;
        }
        .badge-completed { background: #e8f5e9; color: #2e7d32; border: 1px solid #a5d6a7; }
        .badge-pending { background: #fff8e1; color: #f57c00; border: 1px solid #ffe082; }
        .badge-progress { background: #e1f5fe; color: #0288d1; border: 1px solid #81d4fa; }

        .grid-card {
            background: #ffffff;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.06);
            border: 1px solid #e1f5fe;
        }

        @media print {
            body * { visibility: hidden; }
            #printableReport, #printableReport * { visibility: visible; }
            #printableReport { position: absolute; left: 0; top: 0; width: 100%; }
            .no-print { display: none !important; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="history-container">
    <div class="water-header-box no-print">
        <div class="d-flex justify-content-between align-items-center">
            <div>
                <h3 class="mb-1"><i class="fas fa-history me-2"></i>Civil Engineering — Water Bill Payment History & Audit Log</h3>
                <small class="text-white-50">Complete monthly water bill records, certification logs, multi-stage approvals, and payment statuses.</small>
            </div>
            <div>
                <button type="button" class="btn btn-light shadow-sm" onclick="window.print();">
                    <i class="fas fa-print me-1 text-primary"></i>Print Report
                </button>
            </div>
        </div>
    </div>

    <!-- KPI STATS CARDS -->
    <div class="row no-print">
        <div class="col-md-3 col-sm-6">
            <div class="kpi-card info">
                <div class="kpi-title"><i class="fas fa-file-invoice me-1"></i>Master Invoices</div>
                <div class="kpi-value"><asp:Label ID="lblTotalMasterBills" runat="server" Text="0"></asp:Label></div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="kpi-card">
                <div class="kpi-title"><i class="fas fa-list-alt me-1"></i>Accounts Forwarded</div>
                <div class="kpi-value"><asp:Label ID="lblTotalForwarded" runat="server" Text="0"></asp:Label></div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="kpi-card warning">
                <div class="kpi-title"><i class="fas fa-clock me-1"></i>Pending Approvals</div>
                <div class="kpi-value"><asp:Label ID="lblPendingApprovals" runat="server" Text="0"></asp:Label></div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="kpi-card success">
                <div class="kpi-title"><i class="fas fa-check-circle me-1"></i>Completed Payments</div>
                <div class="kpi-value"><asp:Label ID="lblCompletedPayments" runat="server" Text="0"></asp:Label></div>
            </div>
        </div>
    </div>

    <!-- FILTER BAR -->
    <div class="filter-card no-print">
        <h5 style="color: #0277bd;"><i class="fas fa-filter me-2"></i>Search & Filter Records</h5>
        <div class="row g-3 align-items-end mt-1">
            <div class="col-md-3">
                <label class="form-label fw-bold small text-muted">Invoice Number</label>
                <asp:TextBox ID="txtInvoiceSearch" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. SLCGWAT..."></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label class="form-label fw-bold small text-muted">Account Number</label>
                <asp:TextBox ID="txtAccountSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Account Number..."></asp:TextBox>
            </div>
            <div class="col-md-2">
                <label class="form-label fw-bold small text-muted">Status</label>
                <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select form-select-sm">
                    <asp:ListItem Value="ALL">All Statuses</asp:ListItem>
                    <asp:ListItem Value="Authorized">Officer Authorized</asp:ListItem>
                    <asp:ListItem Value="Pending">Officer Pending</asp:ListItem>
                    <asp:ListItem Value="Paid">Fully Paid</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label class="form-label fw-bold small text-muted">From Date</label>
                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <label class="form-label fw-bold small text-muted">To Date</label>
                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-12 text-end mt-3">
                <asp:Button ID="btnSearch" runat="server" Text="Apply Filter" OnClick="btnSearch_Click" CssClass="btn btn-primary btn-sm px-4" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CssClass="btn btn-outline-secondary btn-sm px-3" />
            </div>
        </div>
    </div>

    <!-- RECORDS GRID -->
    <div class="grid-card" id="printableReport">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 style="color: #0277bd;" class="mb-0"><i class="fas fa-table me-2"></i>Water Bill Circulation & Payment Records</h5>
            <small class="text-muted"><asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></small>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvWaterHistory" runat="server" AutoGenerateColumns="False" 
                CssClass="table table-striped table-bordered table-hover align-middle"
                Width="100%" CellPadding="4">
                <Columns>
                    <asp:BoundField DataField="Invoice_Number" HeaderText="Invoice #" ItemStyle-Font-Bold="True" />
                    <asp:BoundField DataField="Account_Number" HeaderText="Account #" />
                    <asp:BoundField DataField="Location" HeaderText="Location" />
                    <asp:BoundField DataField="Certified_Officer" HeaderText="Certified Officer" />
                    <asp:TemplateField HeaderText="Officer Status">
                        <ItemTemplate>
                            <span class='badge-status <%# Eval("Bill_Status").ToString() == "Authorized" ? "badge-completed" : "badge-pending" %>'>
                                <%# Eval("Bill_Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Officer_Date" HeaderText="Officer Verified Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="Stage 1 (HOD)">
                        <ItemTemplate>
                            <span class='badge-status <%# Eval("HOD_Status").ToString() == "Authorized" ? "badge-completed" : "badge-pending" %>'>
                                <%# Eval("HOD_Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Stage 2 (DLOG)">
                        <ItemTemplate>
                            <span class='badge-status <%# Eval("DLOG_Status").ToString() == "Authorized" ? "badge-completed" : "badge-pending" %>'>
                                <%# Eval("DLOG_Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Stage 3 (Payment)">
                        <ItemTemplate>
                            <span class='badge-status <%# Eval("Account_Status").ToString() == "Authorized" ? "badge-completed" : "badge-pending" %>'>
                                <%# Eval("Account_Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Payment_Date" HeaderText="Payment Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                </Columns>
                <HeaderStyle BackColor="#01579b" ForeColor="White" Font-Bold="True" />
                <EmptyDataTemplate>
                    <div class="text-center p-4 text-muted">
                        <i class="fas fa-search fa-3x mb-3 text-secondary"></i>
                        <h5>No Water Bill records found</h5>
                        <p class="mb-0">No records match your selected search criteria.</p>
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</div>
</asp:Content>

