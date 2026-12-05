<%@ Page Title="Stock View" Language="C#" MasterPageFile="~/Site1.master" 
    AutoEventWireup="true" CodeBehind="Uniform_Stock_View.aspx.cs" 
    Inherits="CG_Dashboard.Uniform_Stock_View" 
    MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            --success-gradient: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            --info-gradient: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
        }

        .page-header {
            background: var(--primary-gradient);
            color: white;
            padding: 25px 30px;
            border-radius: 15px;
            margin-bottom: 25px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.3);
        }
        .page-header h1 { margin: 0; font-weight: 700; font-size: 28px; }
        .page-header small { opacity: 0.85; font-weight: 300; }

        .stats-card {
            border: none;
            border-radius: 12px;
            transition: all 0.3s;
            cursor: default;
        }
        .stats-card:hover { transform: translateY(-5px); box-shadow: 0 10px 30px rgba(0,0,0,0.1); }
        .stats-card .card-body { padding: 20px; }
        .stats-card .stat-icon { font-size: 28px; opacity: 0.5; }
        .stats-card .stat-number { font-size: 28px; font-weight: 700; margin: 0; }
        .stats-card .stat-label { font-size: 13px; opacity: 0.8; margin: 0; }

        .table-custom {
            border-collapse: separate;
            border-spacing: 0;
        }
        .table-custom thead th {
            background: #2d3748;
            color: white;
            font-weight: 600;
            font-size: 13px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            padding: 12px 15px;
            border: none;
        }
        .table-custom tbody td {
            padding: 10px 15px;
            vertical-align: middle;
            border-color: #edf2f7;
        }
        .table-custom tbody tr:hover {
            background: #f7fafc;
        }

        .filter-section {
            background: #f8faff;
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            border: 1px solid #e8edf5;
        }

        .btn-primary-custom {
            background: var(--primary-gradient);
            border: none;
            padding: 8px 22px;
            border-radius: 25px;
            font-weight: 600;
            color: white;
            transition: all 0.3s;
        }
        .btn-primary-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
            color: white;
        }

        .btn-info-custom {
            background: var(--info-gradient);
            border: none;
            padding: 8px 22px;
            border-radius: 25px;
            font-weight: 600;
            color: white;
            transition: all 0.3s;
        }
        .btn-info-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(79, 172, 254, 0.4);
            color: white;
        }

        .pagination-ys {
            padding: 15px;
            text-align: center;
        }
        .pagination-ys a, .pagination-ys span {
            padding: 8px 14px;
            margin: 0 3px;
            border: 1px solid #e2e8f0;
            border-radius: 6px;
            text-decoration: none;
            display: inline-block;
            font-size: 14px;
        }
        .pagination-ys span.current {
            background: var(--primary-gradient);
            color: white;
            border-color: #667eea;
        }
        .pagination-ys a:hover {
            background: #667eea;
            color: white;
            border-color: #667eea;
        }

        .empty-state {
            padding: 50px 20px;
            text-align: center;
        }
        .empty-state i { font-size: 48px; color: #a0aec0; }
        .empty-state h5 { color: #4a5568; margin-top: 15px; }
        .empty-state p { color: #718096; }

        .toast-container { z-index: 9999; }

        .summary-box {
            background: #f7fafc;
            padding: 15px 20px;
            border-radius: 10px;
            border-left: 4px solid #667eea;
        }

        .reference-link {
            color: #667eea;
            font-weight: 600;
            text-decoration: none;
            cursor: pointer;
        }
        .reference-link:hover {
            text-decoration: underline;
            color: #4c51bf;
        }

        .modal-header-info {
            background: var(--info-gradient);
            color: white;
            border-radius: 15px 15px 0 0;
        }
        .modal-header-custom .close {
            color: white;
            opacity: 0.8;
            text-shadow: none;
        }
        .modal-header-custom .close:hover { opacity: 1; }

        @media (max-width: 768px) {
            .page-header { padding: 15px 20px; }
            .page-header h1 { font-size: 20px; }
            .stats-card .stat-number { font-size: 20px; }
            .table-custom thead th { font-size: 11px; padding: 8px 10px; }
            .table-custom tbody td { padding: 8px 10px; font-size: 13px; }
        }

        .badge-count {
            background: rgba(255,255,255,0.2);
            color: white;
            padding: 8px 20px;
            border-radius: 30px;
            font-size: 18px;
        }

        .section-title {
            font-size: 18px;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 15px;
        }
        .section-title i {
            color: #667eea;
            margin-right: 8px;
        }

        .export-dropdown .btn {
            border-radius: 25px;
            padding: 6px 18px;
        }
        .export-dropdown .dropdown-menu {
            min-width: 200px;
        }
        .export-dropdown .dropdown-item i {
            margin-right: 10px;
            width: 20px;
        }
        .export-dropdown .dropdown-item:hover {
            background: #e3f2fd;
        }

        .btn-success-custom {
            background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            border: none;
            padding: 8px 22px;
            border-radius: 25px;
            font-weight: 600;
            color: white;
            transition: all 0.3s;
        }
        .btn-success-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(17, 153, 142, 0.4);
            color: white;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3">

        <!-- PAGE HEADER -->
        <div class="page-header d-flex justify-content-between align-items-center flex-wrap">
            <div>
                <h1><i class="fas fa-eye me-2"></i> Stock View</h1>
                <small>View approved uniform stock inventory</small>
            </div>
            <div>
                <span class="badge-count">
                    <i class="fas fa-boxes me-2"></i>
                    <asp:Label ID="lblTotalRecords" runat="server" Text="0"></asp:Label> Records
                </span>
            </div>
        </div>

        <!-- MESSAGE PANEL -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- STATISTICS CARDS -->
        <div class="row g-3 mb-4">
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-primary text-white">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Total Items</p>
                            <p class="stat-number"><asp:Label ID="lblTotalItems" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-tshirt"></i></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-success text-white">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Total Quantity</p>
                            <p class="stat-number"><asp:Label ID="lblTotalQty" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-cubes"></i></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-info text-white">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Unique Items</p>
                            <p class="stat-number"><asp:Label ID="lblUniqueItems" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-list"></i></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-warning text-dark">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Total Orders</p>
                            <p class="stat-number"><asp:Label ID="lblTotalOrders" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-shopping-cart"></i></div>
                    </div>
                </div>
            </div>
        </div>

        <!-- FILTER SECTION -->
        <div class="filter-section">
            <div class="row g-3 align-items-center">
                <div class="col-md-4">
                    <div class="input-group">
                        <span class="input-group-text"><i class="fas fa-search"></i></span>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                            placeholder="Search by Item Name, Code, or Order No..." />
                    </div>
                </div>
                <div class="col-md-2">
                    <asp:DropDownList ID="ddlItemFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">All Items</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-2">
                    <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control" TextMode="Date" placeholder="From Date" />
                </div>
                <div class="col-md-2">
                    <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control" TextMode="Date" placeholder="To Date" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary-custom w-100" 
                        OnClick="btnFilter_Click" />
                </div>
            </div>
        </div>

        <!-- STOCK SUMMARY BY ITEM -->
        <div class="card shadow-sm border-0 mb-4">
            <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                <h5 class="mb-0"><i class="fas fa-chart-pie me-2"></i> Stock Summary by Item</h5>
                <div class="export-dropdown">
                    <div class="btn-group">
                        <button type="button" class="btn btn-success-custom btn-sm dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="fas fa-file-export"></i> Export Summary
                        </button>
                        <ul class="dropdown-menu dropdown-menu-end">
                            <li><asp:LinkButton ID="lnkSummaryExcel" runat="server" CssClass="dropdown-item" OnClick="lnkSummaryExcel_Click">
                                <i class="fas fa-file-excel text-success"></i> Excel</asp:LinkButton></li>
                            <li><asp:LinkButton ID="lnkSummaryPDF" runat="server" CssClass="dropdown-item" OnClick="lnkSummaryPDF_Click">
                                <i class="fas fa-file-pdf text-danger"></i> PDF</asp:LinkButton></li>
                            <li><asp:LinkButton ID="lnkSummaryWord" runat="server" CssClass="dropdown-item" OnClick="lnkSummaryWord_Click">
                                <i class="fas fa-file-word text-primary"></i> Word</asp:LinkButton></li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvSummary" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom table-hover mb-0"
                    OnRowDataBound="gvSummary_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="#" ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ItemCode" HeaderText="Item Code" ItemStyle-Width="150px" />
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                        <asp:BoundField DataField="TotalQuantity" HeaderText="Total Qty" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:N0}" />
                        <asp:BoundField DataField="AveragePrice" HeaderText="Avg Price" DataFormatString="{0:N2}" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField DataField="Entries" HeaderText="Entries" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                    <HeaderStyle CssClass="bg-dark text-white" />
                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="fas fa-chart-bar"></i>
                            <h5>No Summary Data Available</h5>
                            <p>Stock summary will appear once entries are approved.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>

        <!-- STOCK INVENTORY GRID -->
        <div class="card shadow-sm border-0">
            <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                <h5 class="mb-0"><i class="fas fa-list me-2"></i> Stock Inventory</h5>
                <div>
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-secondary btn-sm me-2" 
                        OnClick="btnRefresh_Click" />
                    <div class="btn-group">
                        <button type="button" class="btn btn-info-custom btn-sm dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="fas fa-file-export"></i> Export Inventory
                        </button>
                        <ul class="dropdown-menu dropdown-menu-end">
                            <li><asp:LinkButton ID="lnkInventoryExcel" runat="server" CssClass="dropdown-item" OnClick="lnkInventoryExcel_Click">
                                <i class="fas fa-file-excel text-success"></i> Excel</asp:LinkButton></li>
                            <li><asp:LinkButton ID="lnkInventoryPDF" runat="server" CssClass="dropdown-item" OnClick="lnkInventoryPDF_Click">
                                <i class="fas fa-file-pdf text-danger"></i> PDF</asp:LinkButton></li>
                            <li><asp:LinkButton ID="lnkInventoryWord" runat="server" CssClass="dropdown-item" OnClick="lnkInventoryWord_Click">
                                <i class="fas fa-file-word text-primary"></i> Word</asp:LinkButton></li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvStock" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom table-hover mb-0" DataKeyNames="StockID"
                    OnRowCommand="gvStock_RowCommand" AllowPaging="True" PageSize="15"
                    OnPageIndexChanging="gvStock_PageIndexChanging" 
                    OnRowDataBound="gvStock_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="StockID" HeaderText="ID" Visible="False" />
                        
                        <asp:TemplateField HeaderText="Reference" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkReference" runat="server" CssClass="reference-link" 
                                    CommandName="ViewDetails" CommandArgument='<%# Eval("ReferenceNo") %>'>
                                    <%# Eval("ReferenceNo") %>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="OrderNo" HeaderText="Order No" ItemStyle-Width="120px" />
                        
                        <asp:BoundField DataField="ItemCode" HeaderText="Item Code" ItemStyle-Width="100px" />
                        
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                        
                        <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:N0}" />
                        
                        <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:N2}" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right" />
                        
                        <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:N2}" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Right" />
                        
                        <asp:BoundField DataField="AuthorizationDate" HeaderText="Auth Date" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-Width="100px" />
                        
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-info" 
                                    CommandName="ViewDetails" CommandArgument='<%# Eval("ReferenceNo") %>'>
                                    <i class="fas fa-eye"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="bg-dark text-white" />
                    <PagerStyle CssClass="pagination-ys" />
                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="fas fa-box-open"></i>
                            <h5>No Stock Records Found</h5>
                            <p>Stock will appear here once entries are approved.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- VIEW DETAILS MODAL -->
    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-info modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-receipt me-2"></i> Stock Entry Details</h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body" id="viewContent" style="padding: 25px;">
                    <div class="text-center p-5">
                        <i class="fas fa-spinner fa-spin fa-2x text-muted"></i>
                        <p class="mt-2">Loading details...</p>
                    </div>
                </div>
                <div class="modal-footer" style="padding: 15px 25px; border-top: 1px solid #edf2f7;">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        <i class="fas fa-times"></i> Close
                    </button>
                </div>
            </div>
        </div>
    </div>

    <!-- TOAST CONTAINER -->
    <div class="toast-container position-fixed bottom-0 end-0 p-3"></div>

    <!-- SCRIPTS -->
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        // ============================================================
        // SHOW MODAL
        // ============================================================
        function showViewModal() {
            $('#viewModal').modal('show');
        }

        // ============================================================
        // NOTIFICATIONS
        // ============================================================
        function showSuccessMessage(message) {
            Swal.fire({
                icon: 'success',
                title: 'Success!',
                text: message,
                timer: 2500,
                showConfirmButton: false,
                position: 'top-end',
                toast: true
            });
        }

        function showErrorMessage(message) {
            Swal.fire({
                icon: 'error',
                title: 'Error!',
                text: message,
                timer: 3000,
                showConfirmButton: true
            });
        }

        function showInfoMessage(message) {
            Swal.fire({
                icon: 'info',
                title: 'Information',
                text: message,
                timer: 2000,
                showConfirmButton: false
            });
        }

        // ============================================================
        // KEYBOARD SHORTCUTS
        // ============================================================
        $(document).ready(function() {
            $('#<%= txtSearch.ClientID %>').keypress(function(e) {
                if (e.which === 13) {
                    e.preventDefault();
                    $('#<%= btnFilter.ClientID %>').click();
                }
            });
        });
    </script>
</asp:Content>