<%@ Page Title="Gate IN/OUT Report" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="CGP_InOUT_Report.aspx.cs" Inherits="CG_Dashboard.CGP_InOUT_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .report-container {
            background: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 0 15px rgba(0,0,0,0.1);
        }
        .filter-section {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .summary-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 10px;
            padding: 15px;
            margin-bottom: 15px;
            text-align: center;
        }
        .summary-number {
            font-size: 32px;
            font-weight: bold;
        }
        .status-badge {
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: bold;
        }
        .status-in {
            background-color: #d4edda;
            color: #155724;
        }
        .status-out {
            background-color: #f8d7da;
            color: #721c24;
        }
        .btn-print {
            background-color: #17a2b8;
            color: white;
        }
        .btn-excel {
            background-color: #28a745;
            color: white;
        }
        .station-group {
            font-weight: bold;
            background-color: #e9ecef;
        }
        .table thead th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            padding: 12px;
            white-space: nowrap;
        }
        .table tbody td {
            padding: 10px;
            vertical-align: middle;
        }
        @media (max-width: 768px) {
            .report-container {
                padding: 15px;
            }
            .summary-number {
                font-size: 24px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="report-container">
        <h2 class="mb-4">
            <i class="fas fa-chart-line"></i> Gate IN/OUT Report
        </h2>

        <!-- Filter Section -->
        <div class="filter-section">
            <div class="row">
                <div class="col-md-3">
                    <label class="fw-bold">From Date:</label>
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="fw-bold">To Date:</label>
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="fw-bold">Navy Official No:</label>
                    <asp:TextBox ID="txtNavyOfficialNumber" runat="server" CssClass="form-control" placeholder="Enter Navy Official Number"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="fw-bold">NIC Number:</label>
                    <asp:TextBox ID="txtNICNumber" runat="server" CssClass="form-control" placeholder="Enter NIC Number"></asp:TextBox>
                </div>
            </div>
            <div class="row mt-3">
                <div class="col-md-3">
                    <label class="fw-bold">Rank/Rate:</label>
                    <asp:TextBox ID="txtRankRate" runat="server" CssClass="form-control" placeholder="Enter Rank/Rate"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="fw-bold">Station:</label>
                    <asp:DropDownList ID="ddlStation" runat="server" CssClass="form-select">
                        <asp:ListItem Text="-- All Stations --" Value=""></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="fw-bold">IN/OUT Type:</label>
                    <asp:DropDownList ID="ddlInOut" runat="server" CssClass="form-select">
                        <asp:ListItem Text="All" Value=""></asp:ListItem>
                        <asp:ListItem Text="IN" Value="IN"></asp:ListItem>
                        <asp:ListItem Text="OUT" Value="OUT"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="fw-bold">Recorded By:</label>
                    <asp:TextBox ID="txtCreatedBy" runat="server" CssClass="form-control" placeholder="Enter NIC of recorder"></asp:TextBox>
                </div>
            </div>
            <div class="row mt-3">
                <div class="col-md-12">
                    <label class="fw-bold">&nbsp;</label>
                    <div>
                        <asp:Button ID="btnLoadReport" runat="server" Text="Load Report" CssClass="btn btn-primary me-2" OnClick="btnLoadReport_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Summary Cards -->
        <div class="row mb-4">
            <div class="col-md-3">
                <div class="summary-card">
                    <i class="fas fa-sign-in-alt fa-2x mb-2"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblTotalIN" runat="server" Text="0"></asp:Label>
                    </div>
                    <div>Total IN</div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="summary-card" style="background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);">
                    <i class="fas fa-sign-out-alt fa-2x mb-2"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblTotalOUT" runat="server" Text="0"></asp:Label>
                    </div>
                    <div>Total OUT</div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="summary-card" style="background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);">
                    <i class="fas fa-chart-line fa-2x mb-2"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblTotalTransactions" runat="server" Text="0"></asp:Label>
                    </div>
                    <div>Total Transactions</div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="summary-card" style="background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);">
                    <i class="fas fa-users fa-2x mb-2"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblUniquePersonnel" runat="server" Text="0"></asp:Label>
                    </div>
                    <div>Unique Personnel</div>
                </div>
            </div>
        </div>

        <!-- Report Table -->
        <div class="table-responsive">
            <div class="d-flex justify-content-between mb-3">
                <h5><i class="fas fa-table"></i> Gate IN/OUT Details</h5>
                <div>
                    <asp:Button ID="btnPrint" runat="server" Text="Print Report" CssClass="btn btn-print me-2" OnClientClick="window.print();return false;" />
                    <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" CssClass="btn btn-excel" OnClick="btnExportExcel_Click" />
                </div>
            </div>
            <asp:GridView ID="gvInOutData" runat="server" CssClass="table table-striped table-bordered table-hover" 
                AutoGenerateColumns="False" AllowPaging="True" PageSize="20" OnPageIndexChanging="gvInOutData_PageIndexChanging"
                OnRowDataBound="gvInOutData_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="IN_Out_Date" HeaderText="Date" />
                    <asp:BoundField DataField="IN_OUT_TIME" HeaderText="Time" />
                    <asp:BoundField DataField="IN_OUT" HeaderText="IN/OUT" />
                    <asp:BoundField DataField="Navy_Official_Number" HeaderText="Navy Official No" />
                    <asp:BoundField DataField="SLCG_ID_Type" HeaderText="SLCG ID Type" />
                    <asp:BoundField DataField="SLCG_Number" HeaderText="SLCG Number" />
                    <asp:BoundField DataField="NIC_Number" HeaderText="NIC Number" />
                    <asp:BoundField DataField="NAME_initial" HeaderText="Initial" />
                    <asp:BoundField DataField="SurName" HeaderText="Surname" />
                    <asp:BoundField DataField="Other_Name" HeaderText="Other Name" />
                    <asp:BoundField DataField="Rank_Rate" HeaderText="Rank/Rate" />
                    <asp:BoundField DataField="STATION" HeaderText="Station" />
                    <asp:BoundField DataField="BASE" HeaderText="Base" />
                    <asp:BoundField DataField="REASON" HeaderText="Reason" />
                    <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
                    <asp:BoundField DataField="CreatedBy" HeaderText="Recorded By" />
                    <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" />
                </Columns>
                <PagerStyle CssClass="pagination-ys" />
            </asp:GridView>
        </div>

        <!-- Personnel Summary -->
        <div class="mt-4">
            <div class="card">
                <div class="card-header bg-info text-white">
                    <h5 class="mb-0"><i class="fas fa-chart-bar"></i> Personnel Summary</h5>
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvPersonnelSummary" runat="server" CssClass="table table-sm table-bordered" 
                        AutoGenerateColumns="False" AllowPaging="True" PageSize="10" OnPageIndexChanging="gvPersonnelSummary_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="NavyOfficialNumber" HeaderText="Navy Official No" />
                            <asp:BoundField DataField="SLCGNumber" HeaderText="SLCG Number" />
                            <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                            <asp:BoundField DataField="NIC_Number" HeaderText="NIC Number" />
                            <asp:BoundField DataField="Rank_Rate" HeaderText="Rank/Rate" />
                            <asp:BoundField DataField="Station" HeaderText="Station" />
                            <asp:BoundField DataField="TotalIN" HeaderText="Total IN" />
                            <asp:BoundField DataField="TotalOUT" HeaderText="Total OUT" />
                            <asp:BoundField DataField="TotalTransactions" HeaderText="Total Transactions" />
                            <asp:BoundField DataField="LastINDate" HeaderText="Last IN Date" />
                            <asp:BoundField DataField="LastOUTDate" HeaderText="Last OUT Date" />
                        </Columns>
                        <PagerStyle CssClass="pagination-ys" />
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Daily Summary -->
        <div class="mt-4">
            <div class="card">
                <div class="card-header bg-success text-white">
                    <h5 class="mb-0"><i class="fas fa-calendar-day"></i> Daily Summary</h5>
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvDailySummary" runat="server" CssClass="table table-sm table-bordered" 
                        AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="Date" HeaderText="Date" />
                            <asp:BoundField DataField="TotalIN" HeaderText="Total IN" />
                            <asp:BoundField DataField="TotalOUT" HeaderText="Total OUT" />
                            <asp:BoundField DataField="TotalTransactions" HeaderText="Total Transactions" />
                            <asp:BoundField DataField="UniquePersonnel" HeaderText="Unique Personnel" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <style media="print">
        .filter-section, .btn-print, .btn-excel, .btn-primary, .btn-secondary, .summary-card, .card-header .btn {
            display: none !important;
        }
        .report-container {
            padding: 0;
            margin: 0;
        }
        body {
            padding: 20px;
            font-size: 10pt;
        }
        .table {
            font-size: 9pt;
        }
    </style>
</asp:Content>