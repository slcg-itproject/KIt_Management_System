<%@ Page Title="Stock Entry" Language="C#" MasterPageFile="~/Site1.master" 
    AutoEventWireup="true" CodeBehind="Uniform_Stock_Entry.aspx.cs" 
    Inherits="CG_Dashboard.Uniform_Stock_Entry" 
    MaintainScrollPositionOnPostback="true" 
    EnableEventValidation="true" 
    ViewStateEncryptionMode="Never" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            --success-gradient: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            --danger-gradient: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            --warning-gradient: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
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

        .entry-section {
            background: #f8faff;
            border-radius: 20px;
            padding: 25px 30px;
            margin-bottom: 30px;
            border: 1px solid #e8edf5;
            box-shadow: 0 5px 20px rgba(0,0,0,0.05);
            position: relative;
            overflow: hidden;
        }
        .entry-section::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: var(--primary-gradient);
        }

        .form-title-section {
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 20px;
        }
        .form-title-icon {
            width: 45px;
            height: 45px;
            background: var(--primary-gradient);
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-size: 20px;
        }
        .form-title {
            font-size: 22px;
            font-weight: 700;
            color: #2d3748;
            margin: 0;
        }
        .form-title small {
            font-weight: 400;
            font-size: 14px;
            color: #718096;
            display: block;
        }

        .form-label {
            font-weight: 600;
            color: #2d3748;
            margin-bottom: 5px;
            font-size: 14px;
        }
        .form-label .required { color: #e53e3e; }

        .form-control-custom {
            border: 2px solid #e2e8f0;
            border-radius: 10px;
            padding: 10px 15px;
            transition: all 0.3s;
        }
        .form-control-custom:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.15);
        }

        .item-row {
            background: white;
            padding: 15px;
            margin-bottom: 10px;
            border-radius: 10px;
            border: 1px solid #e2e8f0;
            transition: all 0.2s;
        }
        .item-row:hover {
            border-color: #667eea;
            box-shadow: 0 2px 10px rgba(102, 126, 234, 0.1);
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

        .btn-success-custom {
            background: var(--success-gradient);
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

        .btn-remove-item {
            background: #fed7d7;
            color: #9b2c2c;
            border: none;
            padding: 5px 12px;
            border-radius: 6px;
            transition: all 0.2s;
        }
        .btn-remove-item:hover {
            background: #feb2b2;
            color: #742a2a;
        }

        .total-amount {
            font-size: 28px;
            font-weight: 700;
            color: #38a169;
        }

        .item-counter {
            display: inline-block;
            width: 30px;
            height: 30px;
            line-height: 30px;
            text-align: center;
            background: var(--primary-gradient);
            color: white;
            border-radius: 50%;
            font-weight: 600;
            font-size: 14px;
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

        .toast-container { z-index: 9999; }

        @media (max-width: 768px) {
            .page-header { padding: 15px 20px; }
            .page-header h1 { font-size: 20px; }
            .entry-section { padding: 15px 20px; }
            .item-row { padding: 10px; }
            .total-amount { font-size: 18px; }
        }

        .empty-state {
            padding: 30px 20px;
            text-align: center;
        }
        .empty-state i { font-size: 48px; color: #a0aec0; }
        .empty-state h5 { color: #4a5568; margin-top: 15px; }
        .empty-state p { color: #718096; }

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

        .status-pending {
            background: #fefcbf;
            color: #975a16;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }
        .status-approved {
            background: #c6f6d5;
            color: #22543d;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }
        .status-rejected {
            background: #fed7d7;
            color: #9b2c2c;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }

        .summary-section {
            background: #f7fafc;
            padding: 15px 20px;
            border-radius: 10px;
            margin-top: 15px;
        }

        /* Radio Button List Styling */
        #rblAuthPersonnel {
            list-style: none;
            padding: 0;
            margin: 0;
        }
        #rblAuthPersonnel li {
            padding: 12px 15px;
            border: 2px solid #e2e8f0;
            border-radius: 10px;
            margin-bottom: 8px;
            transition: all 0.2s;
            cursor: pointer;
        }
        #rblAuthPersonnel li:hover {
            border-color: #667eea;
            background: #f7fafc;
        }
        #rblAuthPersonnel li.selected {
            border-color: #667eea;
            background: #ebf4ff;
        }
        #rblAuthPersonnel input[type="radio"] {
            margin-right: 12px;
            accent-color: #667eea;
            transform: scale(1.1);
        }

        .modal-header-primary {
            background: var(--primary-gradient);
            color: white;
            border-radius: 15px 15px 0 0;
        }
        .modal-header-custom .close {
            color: white;
            opacity: 0.8;
            text-shadow: none;
        }
        .modal-header-custom .close:hover { opacity: 1; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3">

        <!-- PAGE HEADER -->
        <div class="page-header d-flex justify-content-between align-items-center flex-wrap">
            <div>
                <h1><i class="fas fa-plus-circle me-2"></i> Uniform Stock Entry</h1>
                <small>Add new uniform stock items and send for authorization</small>
            </div>
            <div>
                <span class="badge bg-light text-dark px-4 py-2">
                    <i class="fas fa-clock me-1"></i>
                    <asp:Label ID="lblDateTime" runat="server" Text=""></asp:Label>
                </span>
            </div>
        </div>

        <!-- MESSAGE PANEL -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- ENTRY FORM SECTION -->
        <div class="entry-section">
            <div class="form-title-section">
                <div class="form-title-icon"><i class="fas fa-pen"></i></div>
                <div>
                    <div class="form-title">Stock Entry Form</div>
                    <small>Fill in the order details and add items</small>
                </div>
            </div>

            <div class="row g-3">
                <div class="col-md-3">
                    <label class="form-label"><i class="fas fa-hashtag me-1"></i> Order No <span class="required">*</span></label>
                    <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form-control form-control-custom" 
                        placeholder="Enter Order Number" />
                </div>
                <div class="col-md-3">
                    <label class="form-label"><i class="fas fa-receipt me-1"></i> Bill Number</label>
                    <asp:TextBox ID="txtBillNo" runat="server" CssClass="form-control form-control-custom" 
                        placeholder="Enter Bill Number" />
                </div>
                <div class="col-md-3">
                    <label class="form-label"><i class="fas fa-truck me-1"></i> Supplier Name</label>
                    <asp:TextBox ID="txtSupplier" runat="server" CssClass="form-control form-control-custom" 
                        placeholder="Enter Supplier Name" />
                </div>
                <div class="col-md-3">
                    <label class="form-label"><i class="fas fa-calendar-alt me-1"></i> Date</label>
                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control form-control-custom" 
                        TextMode="Date" />
                </div>
            </div>
        </div>

        <!-- ITEMS SECTION -->
        <div class="card shadow-sm border-0 mb-4">
            <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                <h5 class="mb-0"><i class="fas fa-list me-2"></i> Items</h5>
                <div>
                    <span class="badge bg-secondary me-2" id="itemCount">0 Items</span>
                    <asp:Button ID="btnAddItem" runat="server" Text="Add Item" CssClass="btn btn-success-custom btn-sm" 
                        OnClick="btnAddItem_Click" />
                </div>
            </div>
            <div class="card-body">
                <div id="itemContainer">
                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                        <ItemTemplate>
                            <div class="item-row" id="itemRow_<%# Container.ItemIndex %>">
                                <div class="row g-2">
                                    <div class="col-md-1">
                                        <label class="form-label small text-muted">#</label>
                                        <div class="item-counter"><%# Container.ItemIndex + 1 %></div>
                                    </div>
                                    <div class="col-md-3">
                                        <label class="form-label small text-muted"><i class="fas fa-tag"></i> Item Name</label>
                                        <asp:DropDownList ID="ddlItemName" runat="server" CssClass="form-control form-control-custom" 
                                            DataTextField="DisplayName" DataValueField="SizeID" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlItemName_SelectedIndexChanged" />
                                    </div>
                                    <div class="col-md-2">
                                        <label class="form-label small text-muted"><i class="fas fa-barcode"></i> Item Code</label>
                                        <asp:TextBox ID="txtItemCode" runat="server" CssClass="form-control form-control-custom" ReadOnly="true" />
                                    </div>
                                    <div class="col-md-2">
                                        <label class="form-label small text-muted"><i class="fas fa-cubes"></i> Qty <span class="required">*</span></label>
                                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control form-control-custom qty-input" 
                                            TextMode="Number" Text="1" min="1" />
                                    </div>
                                    <div class="col-md-2">
                                        <label class="form-label small text-muted"><i class="fas fa-dollar-sign"></i> Price <span class="required">*</span></label>
                                        <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control form-control-custom price-input" 
                                            TextMode="Number" Text="0.00" step="0.01" min="0" />
                                    </div>
                                    <div class="col-md-1">
                                        <label class="form-label small text-muted">Total</label>
                                        <asp:TextBox ID="txtTotal" runat="server" CssClass="form-control form-control-custom total-input" 
                                            ReadOnly="true" Text="0.00" />
                                    </div>
                                    <div class="col-md-1 d-flex align-items-end">
                                        <asp:LinkButton ID="btnRemoveItem" runat="server" CssClass="btn-remove-item" 
                                            CommandName="RemoveItem" CommandArgument='<%# Container.ItemIndex %>'>
                                            <i class="fas fa-times"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <!-- Summary -->
                <div class="summary-section">
                    <div class="row">
                        <div class="col-md-6">
                            <strong>Total Items: <span id="spanTotalItems">0</span></strong>
                        </div>
                        <div class="col-md-6 text-end">
                            <strong>Total Amount: </strong>
                            <span class="total-amount" id="spanTotalAmount">0.00</span>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card-footer bg-white">
                <div class="d-flex justify-content-end gap-2">
                    <asp:Button ID="btnClear" runat="server" Text="Clear All" CssClass="btn btn-secondary" 
                        OnClick="btnClear_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="Save &amp; Send for Authorization" CssClass="btn btn-primary-custom" 
                        OnClick="btnSave_Click" />
                </div>
            </div>
        </div>

        <!-- RECENT STOCK ENTRIES -->
        <div class="card shadow-sm border-0">
            <div class="card-header bg-white py-3">
                <h5 class="mb-0"><i class="fas fa-history me-2"></i> Recent Stock Entries</h5>
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvRecentStock" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom table-hover mb-0" AllowPaging="True" PageSize="5"
                    OnPageIndexChanging="gvRecentStock_PageIndexChanging"
                    OnRowDataBound="gvRecentStock_RowDataBound"
                    OnRowCommand="gvRecentStock_RowCommand"
                    EnableEventValidation="true">
                    <Columns>
                        <asp:TemplateField HeaderText="Reference" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkReference" runat="server" 
                                    CommandName="ViewRecord" 
                                    CommandArgument='<%# Eval("ReferenceNo") %>'
                                    CssClass="text-primary fw-bold text-decoration-none"
                                    OnClientClick="event.stopPropagation();">
                                    <%# Eval("ReferenceNo") %>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderNo" HeaderText="Order No" ItemStyle-Width="120px" />
                        <asp:BoundField DataField="SupplierName" HeaderText="Supplier" />
                        <asp:BoundField DataField="EntryDate" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-Width="100px" />
                        <asp:BoundField DataField="TotalItems" HeaderText="Items" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-Width="100px" />
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <span class='status-<%# Eval("Status").ToString().ToLower() %>'>
                                    <i class='fas <%# GetStatusIcon(Eval("Status").ToString()) %>'></i>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-info" 
                                    CommandName="ViewRecord" CommandArgument='<%# Eval("ReferenceNo") %>'
                                    OnClientClick="event.stopPropagation();">
                                    <i class="fas fa-eye"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="bg-dark text-white" />
                    <PagerStyle CssClass="pagination-ys" />
                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="fas fa-inbox"></i>
                            <h5>No Stock Entries</h5>
                            <p>Add your first stock entry using the form above.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- ============================================================ -->
    <!-- SELECT AUTHORIZATION PERSONNEL MODAL -->
    <!-- ============================================================ -->
    <div class="modal fade" id="selectAuthModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-md" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-primary modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-user-shield me-2"></i> Select Authorization Personnel</h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body" style="padding: 25px;">
                    <p class="text-muted mb-3">Select the authorized person to review and approve this stock entry:</p>
                    
                    <asp:RadioButtonList ID="rblAuthPersonnel" runat="server" 
                        CssClass="list-group" 
                        DataTextField="DisplayName" 
                        DataValueField="NationalID">
                    </asp:RadioButtonList>
                    
                    <div id="divNoAuthPersonnel" runat="server" visible="false" class="alert alert-warning mt-3">
                        <i class="fas fa-exclamation-triangle me-2"></i>
                        <strong>No active authorization personnel found.</strong> Please add authorized personnel first.
                    </div>
                </div>
                <div class="modal-footer" style="padding: 15px 25px; border-top: 1px solid #edf2f7;">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        <i class="fas fa-times"></i> Cancel
                    </button>
                    <asp:Button ID="btnConfirmSend" runat="server" Text="Send for Authorization" 
                        CssClass="btn btn-primary-custom" OnClick="btnConfirmSend_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- VIEW MODAL -->
    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-info modal-header-custom" style="background: var(--info-gradient); color: white; border-radius: 15px 15px 0 0;">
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
        // CALCULATE ROW TOTAL
        // ============================================================
        function calculateRowTotal(input) {
            var row = $(input).closest('.item-row');
            var qty = parseFloat(row.find('.qty-input').val()) || 0;
            var price = parseFloat(row.find('.price-input').val()) || 0;
            var total = qty * price;
            row.find('.total-input').val(total.toFixed(2));
            calculateBillTotal();
        }

        // ============================================================
        // CALCULATE BILL TOTAL
        // ============================================================
        function calculateBillTotal() {
            var totalAmount = 0;
            var totalItems = 0;

            $('.item-row').each(function () {
                var total = parseFloat($(this).find('.total-input').val()) || 0;
                totalAmount += total;
                totalItems++;
            });

            $('#spanTotalItems').text(totalItems);
            $('#spanTotalAmount').text(totalAmount.toFixed(2));
            $('#itemCount').text(totalItems + ' Items');
        }

        // ============================================================
        // BIND EVENTS
        // ============================================================
        $(document).ready(function () {
            $(document).on('input change', '.qty-input, .price-input', function () {
                calculateRowTotal(this);
            });

            var today = new Date().toISOString().split('T')[0];
            $('#<%= txtDate.ClientID %>').val(today);

            setTimeout(function () {
                calculateBillTotal();
            }, 500);

            // Radio button styling
            $('#rblAuthPersonnel li').click(function () {
                $(this).find('input[type="radio"]').prop('checked', true);
                $('#rblAuthPersonnel li').removeClass('selected');
                $(this).addClass('selected');
            });
        });

        // ============================================================
        // SHOW MODALS
        // ============================================================
        function showViewModal() {
            $('#viewModal').modal('show');
        }

        // ============================================================
        // SHOW AUTH MODAL
        // ============================================================
        function showAuthModal() {
            $('#selectAuthModal').modal('show');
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

        function showToast(message, type) {
            var bg = type === 'success' ? 'bg-success' : type === 'error' ? 'bg-danger' : 'bg-info';
            var icon = type === 'success' ? 'fa-check-circle' : type === 'error' ? 'fa-exclamation-circle' : 'fa-info-circle';
            var toast = '<div class="toast align-items-center text-white ' + bg + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
                '<div class="d-flex"><div class="toast-body"><i class="fas ' + icon + ' me-2"></i> ' + message + '</div>' +
                '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div></div>';
            $('.toast-container').append(toast);
            var toastEl = $('.toast:last');
            var bsToast = new bootstrap.Toast(toastEl, { delay: 3000 });
            bsToast.show();
        }

        // ============================================================
        // HANDLE GRIDVIEW ROW CLICK
        // ============================================================
        function handleGridViewRowClick(sender, refNo) {
            var btnView = $(sender).find('.btn-info');
            if (btnView.length > 0) {
                btnView.click();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>