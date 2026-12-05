<%@ Page Title="Conference Enrollment Report" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ConferenceEnrollmentReport.aspx.cs" Inherits="CG_Dashboard.ConferenceEnrollmentReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-wrapper {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            min-height: 100vh;
            padding: 20px;
        }
        
        .filter-card, .report-card {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(10px);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.2);
            padding: 25px;
            margin-bottom: 30px;
            transition: all 0.3s ease;
        }
        
        .filter-card:hover, .report-card:hover {
            transform: translateY(-3px);
        }
        
        .form-control, .form-select {
            border: 2px solid #e0e0e0;
            border-radius: 12px;
            padding: 10px 15px;
            transition: all 0.3s ease;
            font-size: 14px;
        }
        
        .form-control:focus, .form-select:focus {
            border-color: #f5576c;
            box-shadow: 0 0 0 0.2rem rgba(245, 87, 108, 0.25);
        }
        
        .form-label {
            font-weight: 600;
            color: #4a5568;
            margin-bottom: 8px;
            font-size: 13px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        .page-title {
            text-align: center;
            margin-bottom: 30px;
            padding: 30px;
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border-radius: 20px;
            color: white;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
        }
        
        .page-title h2 {
            font-size: 2rem;
            font-weight: 700;
            margin: 0;
        }
        
        .page-title p {
            margin: 10px 0 0 0;
            opacity: 0.95;
        }
        
        .btn-custom {
            border-radius: 12px;
            padding: 10px 25px;
            font-weight: 600;
            transition: all 0.3s ease;
            text-transform: uppercase;
            font-size: 13px;
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            border: none;
        }
        
        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(245, 87, 108, 0.4);
        }
        
        .btn-success {
            background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            color: white;
            border: none;
        }
        
        .btn-success:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(56, 239, 125, 0.4);
        }
        
        .btn-info {
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            color: white;
            border: none;
        }
        
        .btn-danger {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            border: none;
        }
        
        .btn-secondary {
            background: linear-gradient(135deg, #868f96 0%, #596164 100%);
            color: white;
            border: none;
        }
        
        .table thead th {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            font-weight: 600;
            font-size: 12px;
            border: none;
            padding: 12px;
            white-space: nowrap;
        }
        
        .table tbody tr:hover {
            background-color: #fff5f7;
        }
        
        .table tbody td {
            padding: 10px;
            vertical-align: middle;
            font-size: 13px;
        }
        
        .badge-enrolled {
            background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        .badge-cancelled {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        .summary-card {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border-radius: 15px;
            padding: 20px;
            color: white;
            text-align: center;
            transition: transform 0.3s ease;
        }
        
        .summary-card:hover {
            transform: translateY(-5px);
        }
        
        .summary-number {
            font-size: 32px;
            font-weight: 700;
        }
        
        .summary-label {
            font-size: 13px;
            opacity: 0.9;
            margin-top: 5px;
        }
        
        .status-message {
            animation: slideDown 0.5s ease;
            padding: 12px 20px;
            border-radius: 12px;
            font-weight: 500;
            margin-bottom: 20px;
        }
        
        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
        
        @media print {
            .no-print {
                display: none;
            }
            .page-wrapper {
                background: white;
                padding: 0;
            }
            .filter-card, .report-card {
                box-shadow: none;
                padding: 10px;
            }
            .table thead th {
                background: #f5576c;
                color: white;
            }
        }
        
        .filter-section {
            background: #f8f9ff;
            border-radius: 15px;
            padding: 20px;
            margin-bottom: 20px;
        }
        
        .table-wrapper {
            overflow-x: auto;
        }
        
        .pagination-ys {
            display: inline-block;
            padding-left: 0;
            margin: 20px 0;
            border-radius: 4px;
        }
        
        .pagination-ys > li {
            display: inline;
        }
        
        .pagination-ys > li > a,
        .pagination-ys > li > span {
            position: relative;
            float: left;
            padding: 8px 12px;
            margin-left: -1px;
            line-height: 1.42857143;
            color: #f5576c;
            text-decoration: none;
            background-color: #fff;
            border: 1px solid #ddd;
        }
        
        .pagination-ys > .active > a,
        .pagination-ys > .active > span,
        .pagination-ys > .active > a:hover,
        .pagination-ys > .active > span:hover,
        .pagination-ys > .active > a:focus,
        .pagination-ys > .active > span:focus {
            z-index: 2;
            color: #fff;
            cursor: default;
            background-color: #f5576c;
            border-color: #f5576c;
        }
        
        @media (max-width: 768px) {
            .filter-card, .report-card {
                padding: 15px;
            }
            .btn-custom {
                width: 100%;
                margin-bottom: 10px;
            }
            .summary-card {
                margin-bottom: 15px;
            }
            .table-wrapper {
                overflow-x: auto;
            }
            .filter-section {
                padding: 15px;
            }
        }
    </style>
    <script src="bootstrap/js/sweetalert2@11.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="page-wrapper">
        <div class="container-fluid px-4 py-3">
            <!-- Page Title -->
            <div class="page-title">
                <h2><i class="fas fa-microphone-alt"></i> Conference Enrollment Report</h2>
                <p>View, filter, and export conference enrollment records</p>
            </div>
            
            <!-- Filter Section -->
            <div class="filter-card no-print">
                <div class="d-flex align-items-center mb-4">
                    <div class="rounded-circle bg-primary bg-opacity-10 p-3 me-3">
                        <i class="fas fa-filter fa-2x" style="color: #f5576c;"></i>
                    </div>
                    <div>
                        <h4 class="mb-0 fw-bold">Filter Options</h4>
                        <p class="text-muted mb-0">Narrow down your search with the following criteria</p>
                    </div>
                </div>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="status-message" EnableViewState="false"></asp:Label>
                
                <div class="filter-section">
                    <div class="row g-4">
                        <!-- Row 1 -->
                        <div class="col-md-4">
                            <label class="form-label">
                                <i class="fas fa-calendar-week"></i> Conference Name
                            </label>
                            <asp:DropDownList ID="ddlConferenceFilter" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- All Conferences --" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">
                                <i class="fas fa-flag-checkered"></i> Status
                            </label>
                            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- All Status --" Value=""></asp:ListItem>
                                <asp:ListItem Text="✅ Enrolled" Value="Enrolled"></asp:ListItem>
                                <asp:ListItem Text="❌ Cancelled" Value="Cancelled"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">
                                <i class="fas fa-user-tag"></i> Rank / Rate
                            </label>
                            <asp:DropDownList ID="ddlRankFilter" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- All Ranks --" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <div class="col-md-2">
                            <label class="form-label">
                                <i class="fas fa-building"></i> Base
                            </label>
                            <asp:DropDownList ID="ddlBaseFilter" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- All Bases --" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    
                    <div class="row g-4 mt-2">
                        <!-- Row 2 -->
                        <div class="col-md-3">
                            <label class="form-label">
                                <i class="fas fa-calendar-alt"></i> Enrollment From Date
                            </label>
                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" placeholder="dd/mm/yyyy"></asp:TextBox>
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">
                                <i class="fas fa-calendar-alt"></i> Enrollment To Date
                            </label>
                            <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" placeholder="dd/mm/yyyy"></asp:TextBox>
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">
                                <i class="fas fa-calendar-week"></i> Conference Start From
                            </label>
                            <asp:TextBox ID="txtConferenceStartFrom" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">
                                <i class="fas fa-calendar-week"></i> Conference Start To
                            </label>
                            <asp:TextBox ID="txtConferenceStartTo" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="row g-4 mt-3">
                        <!-- Row 3 - Search and Action Buttons -->
                        <div class="col-md-12">
                            <div class="d-flex flex-wrap gap-2 justify-content-end">
                                <asp:Button ID="btnSearch" runat="server" Text="🔍 Search Report" CssClass="btn btn-primary btn-custom" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnReset" runat="server" Text="🔄 Reset Filters" CssClass="btn btn-secondary btn-custom" OnClick="btnReset_Click" />
                                <asp:Button ID="btnExportExcel" runat="server" Text="📊 Export to Excel" CssClass="btn btn-success btn-custom" OnClick="btnExportExcel_Click" />
                                <asp:Button ID="btnPrint" runat="server" Text="🖨️ Print Report" CssClass="btn btn-info btn-custom" OnClientClick="window.print(); return false;" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            
            <!-- Summary Statistics -->
            <div class="row g-4 mb-4">
                <div class="col-md-3 col-sm-6">
                    <div class="summary-card">
                        <div class="summary-number"><asp:Literal ID="litTotalEnrollments" runat="server">0</asp:Literal></div>
                        <div class="summary-label">Total Enrollments</div>
                    </div>
                </div>
                <div class="col-md-3 col-sm-6">
                    <div class="summary-card" style="background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);">
                        <div class="summary-number"><asp:Literal ID="litActiveEnrollments" runat="server">0</asp:Literal></div>
                        <div class="summary-label">Active Enrollments</div>
                    </div>
                </div>
                <div class="col-md-3 col-sm-6">
                    <div class="summary-card" style="background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);">
                        <div class="summary-number"><asp:Literal ID="litCancelledEnrollments" runat="server">0</asp:Literal></div>
                        <div class="summary-label">Cancelled Enrollments</div>
                    </div>
                </div>
                <div class="col-md-3 col-sm-6">
                    <div class="summary-card" style="background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);">
                        <div class="summary-number"><asp:Literal ID="litUniquePersonnel" runat="server">0</asp:Literal></div>
                        <div class="summary-label">Unique Personnel</div>
                    </div>
                </div>
            </div>
            
            <!-- Report Table -->
            <div class="report-card">
                <div class="d-flex justify-content-between align-items-center mb-4 flex-wrap">
                    <div>
                        <i class="fas fa-table-list fa-2x" style="color: #f5576c;"></i>
                        <h4 class="d-inline-block ms-2 fw-bold">Enrollment Records</h4>
                    </div>
                    <div class="mt-2 mt-md-0">
                        <span class="badge bg-primary rounded-pill px-3 py-2">
                            <i class="fas fa-calendar"></i> Generated: <asp:Literal ID="litReportDate" runat="server"></asp:Literal>
                        </span>
                    </div>
                </div>
                
                <div class="table-wrapper">
                    <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-bordered table-hover"
                        EmptyDataText="📭 No enrollment records found matching the criteria."
                        AllowPaging="True" PageSize="25" OnPageIndexChanging="gvEnrollments_PageIndexChanging"
                        OnRowDataBound="gvEnrollments_RowDataBound"
                        PagerStyle-CssClass="pagination-ys">
                        <Columns>
                            <asp:BoundField DataField="Enrollment_ID" HeaderText="ID" ItemStyle-Width="60px" />
                            <asp:BoundField DataField="Conference_NAME" HeaderText="Conference Name" />
                            <asp:BoundField DataField="Conference_Type" HeaderText="Type" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" />
                            <asp:BoundField DataField="FULL_NAME" HeaderText="Person Name" />
                            <asp:BoundField DataField="RANK_RATE" HeaderText="Rank" />
                            <asp:BoundField DataField="BASE" HeaderText="Base" />
                            <asp:BoundField DataField="Station" HeaderText="Station" />
                            <asp:BoundField DataField="Duration_From" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="Duration_To" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="Conference_Duration_Days" HeaderText="Days" ItemStyle-Width="70px" />
                            <asp:BoundField DataField="Enrollment_Date" HeaderText="Enrolled Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:TemplateField HeaderText="Status" ItemStyle-Width="110px">
                                <ItemTemplate>
                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Created_By_Name" HeaderText="Enrolled By" />
                        </Columns>
                        <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                    </asp:GridView>
                </div>
                
                <!-- Footer with record count -->
                <div class="row mt-3">
                    <div class="col-md-12 text-muted text-center">
                        <small><i class="fas fa-info-circle"></i> Showing conference enrollment records from the database</small>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>