<%@ Page Title="Bill Management Reports - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Reports.aspx.cs" Inherits="CG_Dashboard.Bill_Reports" %>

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
        .bill-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.82rem;
            white-space: nowrap;
        }
        .bill-table td {
            vertical-align: middle !important;
            font-size: 0.85rem;
        }
        @media print {
            .no-print, nav.slcg-navbar, #sidebar-wrapper {
                display: none !important;
            }
            .card {
                border: 0 !important;
                box-shadow: none !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3 no-print">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-file-invoice mr-2 text-warning"></i>Bill Management Reports
                </h3>
                <small class="text-muted">Generate, preview, print, and export Excel &amp; PDF reports for utility bills and approvals</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <asp:HyperLink ID="lnkOpenDashboard" runat="server" NavigateUrl="~/Bill_Analysis_Dashboard.aspx" CssClass="btn btn-sm font-weight-bold text-white mr-2" Style="background-color: #0284c7; border-color: #0284c7;" Visible="false">
                    <i class="fas fa-chart-pie mr-1"></i> Analysis / Dashboard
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

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3 no-print">
            <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </asp:Panel>

        <!-- REPORT CRITERIA -->
        <div class="card bill-card shadow-sm mb-3 no-print">
            <div class="card-header py-3">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-sliders-h mr-2 text-primary"></i>Report Criteria &amp; Export Options
                </h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="font-weight-bold small text-uppercase">Report Type</label>
                        <asp:DropDownList ID="ddlReportType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlReportType_SelectedIndexChanged">
                            <asp:ListItem Text="1. Bill Payment Summary Report" Value="PaymentSummary" Selected="True" />
                            <asp:ListItem Text="2. Detailed Itemized Bill Ledger" Value="DetailedLedger" />
                            <asp:ListItem Text="3. Location & Category Spend Summary" Value="LocationCategory" />
                            <asp:ListItem Text="4. Telephone Usage vs Max Limit Report" Value="TelUsage" />
                            <asp:ListItem Text="5. Registered Bills & Authority Directory" Value="RegisteredDirectory" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="font-weight-bold small text-uppercase">From Date</label>
                        <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="font-weight-bold small text-uppercase">To Date</label>
                        <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="font-weight-bold small text-uppercase">Bill Type</label>
                        <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterType_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="font-weight-bold small text-uppercase">Sub Category</label>
                        <asp:DropDownList ID="ddlFilterSubCategory" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                    </div>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-3 mb-2 mb-md-0">
                        <label class="font-weight-bold small text-uppercase">Location</label>
                        <asp:DropDownList ID="ddlFilterLocation" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-2 mb-md-0">
                        <label class="font-weight-bold small text-uppercase">Approval Status</label>
                        <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control form-control-sm">
                            <asp:ListItem Text="All Statuses" Value="All" Selected="True" />
                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Approved" Value="Approved" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-7 d-flex flex-wrap justify-content-md-end">
                        <asp:Button ID="btnGenerateReport" runat="server" Text="Generate Preview" CssClass="btn btn-sm btn-primary font-weight-bold mr-2 mb-1" OnClick="btnGenerateReport_Click" />
                        <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel (.xlsx)" CssClass="btn btn-sm btn-success font-weight-bold mr-2 mb-1" OnClick="btnExportExcel_Click" />
                        <asp:Button ID="btnExportPdf" runat="server" Text="Export PDF" CssClass="btn btn-sm btn-danger font-weight-bold mr-2 mb-1" OnClick="btnExportPdf_Click" />
                        <button type="button" class="btn btn-sm btn-outline-dark font-weight-bold mb-1" onclick="window.print();">
                            <i class="fas fa-print mr-1"></i> Print
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- REPORT OUTPUT -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <div>
                    <h5 class="mb-0 bill-section-title">
                        <asp:Label ID="lblReportHeading" runat="server" Text="Bill Payment Summary Report"></asp:Label>
                    </h5>
                    <small class="text-muted"><asp:Label ID="lblReportMeta" runat="server"></asp:Label></small>
                </div>
                <div class="d-flex align-items-center flex-wrap no-print mt-2 mt-md-0">
                    <input type="text" id="txtReportLiveSearch" class="form-control form-control-sm mr-2" style="width:220px;"
                        placeholder="Quick search in report..." onkeyup="filterReportRows();" />
                    <span class="badge badge-primary px-3 py-2">
                        <asp:Label ID="lblRowCount" runat="server" Text="0 rows"></asp:Label>
                    </span>
                </div>
            </div>
            <div class="card-body">
                <div class="table-responsive">
                    <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="true"
                        CssClass="table table-bordered table-hover table-sm bill-table mb-0"
                        OnRowDataBound="gvReport_RowDataBound"
                        EmptyDataText="No records found matching the selected report criteria.">
                    </asp:GridView>
                </div>
                <asp:Panel ID="pnlTotalsBar" runat="server" Visible="false" CssClass="mt-3 p-2 bg-light border rounded d-flex flex-wrap justify-content-end small font-weight-bold">
                    <asp:Label ID="lblTotalsSummary" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function filterReportRows() {
            var input = document.getElementById('txtReportLiveSearch');
            var gv = document.getElementById('<%= gvReport.ClientID %>');
            if (!input || !gv) return;
            var q = input.value.trim().toLowerCase();
            var rows = gv.querySelectorAll('tbody tr[data-rep-row="1"]');
            for (var i = 0; i < rows.length; i++) {
                var txt = (rows[i].innerText || rows[i].textContent || '').toLowerCase();
                rows[i].style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            }
        }
    </script>
</asp:Content>
