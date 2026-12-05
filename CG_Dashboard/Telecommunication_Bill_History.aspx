<%@ Page Title="Telecommunication Bill Payment History" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Telecommunication_Bill_History.aspx.cs" Inherits="CG_Dashboard.Telecommunication_Bill_History" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .history-header-box {
            background: linear-gradient(135deg, #283593 0%, #4527a0 100%);
            color: #ffffff;
            padding: 16px 24px;
            border-radius: 8px;
            margin-bottom: 24px;
            box-shadow: 0 4px 12px rgba(40, 53, 147, 0.15);
        }

        .stat-card {
            background: #ffffff;
            border-radius: 8px;
            padding: 18px 20px;
            margin-bottom: 20px;
            border: 1px solid #ede7f6;
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
            display: flex;
            align-items: center;
            justify-content: space-between;
        }

        .stat-card .stat-icon {
            width: 50px;
            height: 50px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 22px;
            color: #ffffff;
        }

        .stat-card.blue .stat-icon { background: linear-gradient(135deg, #283593, #3f51b5); }
        .stat-card.green .stat-icon { background: linear-gradient(135deg, #2e7d32, #4caf50); }
        .stat-card.orange .stat-icon { background: linear-gradient(135deg, #e65100, #ff9800); }
        .stat-card.teal .stat-icon { background: linear-gradient(135deg, #4527a0, #7b1fa2); }

        .stat-card .stat-value {
            font-size: 26px;
            font-weight: 700;
            color: #212529;
            line-height: 1.2;
        }

        .stat-card .stat-label {
            font-size: 13px;
            color: #6c757d;
            font-weight: 500;
        }

        .filter-card {
            background: #ffffff;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 24px;
            border: 1px solid #ede7f6;
            box-shadow: 0 2px 6px rgba(0,0,0,0.04);
        }

        .history-grid-card {
            background: #ffffff;
            border-radius: 8px;
            padding: 20px;
            border: 1px solid #ede7f6;
            box-shadow: 0 2px 8px rgba(0,0,0,0.06);
        }

        .table-history th {
            background-color: #283593 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 13px;
            border-color: #3949ab !important;
            vertical-align: middle;
        }

        .table-history td {
            font-size: 13px;
            vertical-align: middle;
        }

        .badge-authorized {
            background-color: #d4edda;
            color: #155724;
            padding: 4px 10px;
            border-radius: 12px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }

        .badge-pending {
            background-color: #fff3cd;
            color: #856404;
            padding: 4px 10px;
            border-radius: 12px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }

        .badge-not-assigned {
            background-color: #e9ecef;
            color: #6c757d;
            padding: 4px 10px;
            border-radius: 12px;
            font-size: 12px;
            font-weight: 500;
            display: inline-block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-4 py-3" style="background-color: #f3f0f9; min-height: 100vh;">
        <!-- Header Banner -->
        <div class="history-header-box d-flex justify-content-between align-items-center">
            <div>
                <h3 class="mb-1"><i class="fas fa-history me-2"></i>Electrical Department — Telecommunication Bill Payment History & Reports</h3>
                <p class="mb-0 text-light opacity-75 small">Comprehensive circulation, recommendation, and payment records for all telecommunication accounts.</p>
            </div>
            <div>
                <a href="Master_Telecommunication_Bill_Circulation.aspx" class="btn btn-light btn-sm fw-bold me-2"><i class="fas fa-plus me-1"></i>New Circulation</a>
                <a href="AddTelecommunication_Confirmation.aspx" class="btn btn-outline-light btn-sm"><i class="fas fa-check-circle me-1"></i>Confirmations</a>
            </div>
        </div>

        <!-- Summary Metric Cards -->
        <div class="row">
            <div class="col-xl-3 col-md-6">
                <div class="stat-card blue">
                    <div>
                        <div class="stat-label">Total Master Bills</div>
                        <div class="stat-value"><asp:Label ID="lblTotalMasterBills" runat="server" Text="0"></asp:Label></div>
                    </div>
                    <div class="stat-icon"><i class="fas fa-file-invoice"></i></div>
                </div>
            </div>
            <div class="col-xl-3 col-md-6">
                <div class="stat-card teal">
                    <div>
                        <div class="stat-label">Forwarded Accounts</div>
                        <div class="stat-value"><asp:Label ID="lblTotalForwarded" runat="server" Text="0"></asp:Label></div>
                    </div>
                    <div class="stat-icon"><i class="fas fa-share-square"></i></div>
                </div>
            </div>
            <div class="col-xl-3 col-md-6">
                <div class="stat-card orange">
                    <div>
                        <div class="stat-label">Pending Authorizations</div>
                        <div class="stat-value"><asp:Label ID="lblPendingApprovals" runat="server" Text="0"></asp:Label></div>
                    </div>
                    <div class="stat-icon"><i class="fas fa-clock"></i></div>
                </div>
            </div>
            <div class="col-xl-3 col-md-6">
                <div class="stat-card green">
                    <div>
                        <div class="stat-label">Completed Payments</div>
                        <div class="stat-value"><asp:Label ID="lblCompletedPayments" runat="server" Text="0"></asp:Label></div>
                    </div>
                    <div class="stat-icon"><i class="fas fa-check-double"></i></div>
                </div>
            </div>
        </div>

        <!-- Filter Card -->
        <div class="filter-card">
            <h5 class="mb-3 text-secondary"><i class="fas fa-filter me-2"></i>Search & Filter Records</h5>
            <div class="row g-3 align-items-end">
                <div class="col-md-3">
                    <label class="form-label fw-bold small text-muted">Invoice Number</label>
                    <asp:TextBox ID="txtInvoiceSearch" runat="server" CssClass="form-control" placeholder="Search by Invoice No..."></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label fw-bold small text-muted">Account / Connection Number</label>
                    <asp:TextBox ID="txtAccountSearch" runat="server" CssClass="form-control" placeholder="Search by Account No..."></asp:TextBox>
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold small text-muted">Payment Status</label>
                    <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Value="All">All Statuses</asp:ListItem>
                        <asp:ListItem Value="Pending">Pending Officer Certification</asp:ListItem>
                        <asp:ListItem Value="Authorized">Officer Authorized</asp:ListItem>
                        <asp:ListItem Value="Paid">Completed Payment (Accounts)</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold small text-muted">From Date</label>
                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold small text-muted">To Date</label>
                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-12 text-end">
                    <asp:Button ID="btnSearch" runat="server" Text="Apply Filter" OnClick="btnSearch_Click" CssClass="btn btn-primary px-4 fw-bold" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CssClass="btn btn-outline-secondary px-3 ms-2" />
                </div>
            </div>
        </div>

        <!-- History Data Table Card -->
        <div class="history-grid-card">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h5 class="mb-0 text-dark"><i class="fas fa-list-alt me-2 text-primary"></i>Telecommunication Circulation & Payment Audit Trail</h5>
                <asp:Label ID="lblRecordCount" runat="server" CssClass="badge bg-primary fs-6 px-3 py-2"></asp:Label>
            </div>

            <div class="table-responsive">
                <asp:GridView 
                    ID="gvTelecomHistory" 
                    runat="server" 
                    AutoGenerateColumns="False" 
                    CssClass="table table-bordered table-striped table-hover table-history" 
                    Width="100%"
                    EmptyDataText="No telecommunication bill records found matching the specified search criteria."
                    OnRowDataBound="gvTelecomHistory_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="Invoice_Number" HeaderText="Invoice Number" ItemStyle-Font-Bold="True" />
                        <asp:BoundField DataField="Account_Number" HeaderText="Account / Line No" />
                        <asp:BoundField DataField="Location" HeaderText="Location" />
                        <asp:BoundField DataField="Certified_Officer" HeaderText="Certified Officer" />
                        <asp:TemplateField HeaderText="Officer Status">
                            <ItemTemplate>
                                <asp:Label ID="lblOfficerStatus" runat="server" Text='<%# Eval("Bill_Status") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Officer_Date" HeaderText="Officer Verified Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:TemplateField HeaderText="Stage 1 (HOD)">
                            <ItemTemplate>
                                <asp:Label ID="lblHODStatus" runat="server" Text='<%# Eval("HOD_Status") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stage 2 (DLOG)">
                            <ItemTemplate>
                                <asp:Label ID="lblDLOGStatus" runat="server" Text='<%# Eval("DLOG_Status") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stage 3 (Accounts)">
                            <ItemTemplate>
                                <asp:Label ID="lblAccountStatus" runat="server" Text='<%# Eval("Account_Status") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Payment_Date" HeaderText="Payment Authorized Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    </Columns>
                    <EmptyDataRowStyle CssClass="text-center p-4 text-muted fst-italic" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

