<%@ Page Title="Uniform Stock Authorization" Language="C#" MasterPageFile="~/Site1.Master" 
    AutoEventWireup="true" CodeBehind="Uniform_Authorization.aspx.cs" 
    Inherits="CG_Dashboard.Uniform_Authorization" 
    MaintainScrollPositionOnPostback="true" %>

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

        .detail-section {
            background: #f8faff;
            border-radius: 20px;
            padding: 25px 30px;
            margin-bottom: 30px;
            border: 1px solid #e8edf5;
            box-shadow: 0 5px 20px rgba(0,0,0,0.05);
            position: relative;
            overflow: hidden;
        }
        .detail-section::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: var(--primary-gradient);
        }
        .detail-label {
            font-weight: 600;
            color: #4a5568;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin-bottom: 3px;
        }
        .detail-value {
            font-weight: 600;
            color: #2d3748;
            font-size: 15px;
        }
        .detail-value .badge {
            font-size: 14px;
            padding: 5px 15px;
        }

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
        .table-custom tbody tr:last-child td {
            border-bottom: none;
        }

        .btn-approve {
            background: var(--success-gradient);
            border: none;
            padding: 12px 35px;
            border-radius: 30px;
            font-weight: 700;
            color: white;
            font-size: 16px;
            transition: all 0.3s;
        }
        .btn-approve:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 20px rgba(17, 153, 142, 0.4);
            color: white;
        }

        .btn-reject {
            background: var(--danger-gradient);
            border: none;
            padding: 12px 35px;
            border-radius: 30px;
            font-weight: 700;
            color: white;
            font-size: 16px;
            transition: all 0.3s;
        }
        .btn-reject:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 20px rgba(240, 147, 251, 0.4);
            color: white;
        }

        .btn-back {
            background: #e2e8f0;
            border: none;
            padding: 10px 25px;
            border-radius: 25px;
            font-weight: 600;
            color: #4a5568;
            transition: all 0.3s;
        }
        .btn-back:hover {
            background: #cbd5e0;
            color: #2d3748;
        }

        .summary-box {
            background: #f7fafc;
            padding: 15px 20px;
            border-radius: 10px;
            border-left: 4px solid #667eea;
        }
        .total-amount {
            font-size: 24px;
            font-weight: 700;
            color: #38a169;
        }

        .status-badge-pending {
            background: #fefcbf;
            color: #975a16;
            padding: 5px 15px;
            border-radius: 20px;
            font-weight: 600;
            font-size: 14px;
            display: inline-block;
        }
        .status-badge-approved {
            background: #c6f6d5;
            color: #22543d;
            padding: 5px 15px;
            border-radius: 20px;
            font-weight: 600;
            font-size: 14px;
            display: inline-block;
        }
        .status-badge-rejected {
            background: #fed7d7;
            color: #9b2c2c;
            padding: 5px 15px;
            border-radius: 20px;
            font-weight: 600;
            font-size: 14px;
            display: inline-block;
        }

        .empty-state {
            padding: 50px 20px;
            text-align: center;
        }
        .empty-state i { font-size: 48px; color: #a0aec0; }
        .empty-state h5 { color: #4a5568; margin-top: 15px; }
        .empty-state p { color: #718096; }

        .modal-header-danger {
            background: var(--danger-gradient);
            color: white;
            border-radius: 15px 15px 0 0;
        }
        .modal-header-success {
            background: var(--success-gradient);
            color: white;
            border-radius: 15px 15px 0 0;
        }
        .modal-header-custom .close {
            color: white;
            opacity: 0.8;
            text-shadow: none;
        }
        .modal-header-custom .close:hover { opacity: 1; }

        .toast-container { z-index: 9999; }

        .action-section {
            background: #f8faff;
            border-radius: 20px;
            padding: 20px 30px;
            border: 1px solid #e8edf5;
        }

        .reference-badge {
            font-family: monospace;
            font-size: 18px;
            font-weight: 700;
            background: #edf2f7;
            padding: 8px 20px;
            border-radius: 10px;
            display: inline-block;
            color: #2d3748;
        }

        .divider {
            border-top: 2px dashed #e2e8f0;
            margin: 20px 0;
        }

        @media (max-width: 768px) {
            .page-header { padding: 15px 20px; }
            .page-header h1 { font-size: 20px; }
            .detail-section { padding: 15px 20px; }
            .btn-approve, .btn-reject { width: 100%; margin-bottom: 10px; }
            .action-section { padding: 15px 20px; }
        }

        .form-label {
            font-weight: 600;
            color: #2d3748;
            margin-bottom: 5px;
            font-size: 14px;
        }
        .form-label .required { color: #e53e3e; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3">

        <!-- PAGE HEADER -->
        <div class="page-header d-flex justify-content-between align-items-center flex-wrap">
            <div>
                <h1><i class="fas fa-check-double me-2"></i> Uniform Stock Authorization</h1>
                <small>Review and authorize uniform stock entries</small>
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

        <!-- ============================================================ -->
        <!-- ENTRY DETAILS -->
        <!-- ============================================================ -->
        <asp:Panel ID="pnlDetails" runat="server" Visible="true">
            <div class="detail-section">
                <div class="row g-3">
                    <div class="col-md-12 mb-2">
                        <div class="detail-label">Reference Number</div>
                        <div class="detail-value">
                            <span class="reference-badge">
                                <i class="fas fa-hashtag text-primary me-2"></i>
                                <asp:Label ID="lblReference" runat="server" Text="-" />
                            </span>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-file-invoice"></i> Order No</div>
                        <div class="detail-value"><asp:Label ID="lblOrderNo" runat="server" Text="-" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-receipt"></i> Bill Number</div>
                        <div class="detail-value"><asp:Label ID="lblBillNo" runat="server" Text="-" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-truck"></i> Supplier</div>
                        <div class="detail-value"><asp:Label ID="lblSupplier" runat="server" Text="-" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-calendar-alt"></i> Entry Date</div>
                        <div class="detail-value"><asp:Label ID="lblEntryDate" runat="server" Text="-" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-user"></i> Submitted By</div>
                        <div class="detail-value"><asp:Label ID="lblSubmittedBy" runat="server" Text="-" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-clock"></i> Submission Date</div>
                        <div class="detail-value"><asp:Label ID="lblSubmissionDate" runat="server" Text="-" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="detail-label"><i class="fas fa-info-circle"></i> Status</div>
                        <div class="detail-value">
                            <asp:Label ID="lblStatus" runat="server" Text="Pending" CssClass="status-badge-pending" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- ============================================================ -->
            <!-- ITEMS GRID -->
            <!-- ============================================================ -->
            <div class="card shadow-sm border-0 mb-4">
                <div class="card-header bg-white py-3">
                    <h5 class="mb-0"><i class="fas fa-list me-2"></i> Items</h5>
                </div>
                <div class="card-body p-0">
                    <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-custom table-hover mb-0">
                        <Columns>
                            <asp:TemplateField HeaderText="#" ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="ItemCode" HeaderText="Item Code" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                            <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:N2}" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:N2}" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                        <HeaderStyle CssClass="bg-dark text-white" />
                        <EmptyDataTemplate>
                            <div class="empty-state">
                                <i class="fas fa-box-open"></i>
                                <h5>No Items Found</h5>
                                <p>This entry has no items.</p>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- ============================================================ -->
            <!-- SUMMARY -->
            <!-- ============================================================ -->
            <div class="row g-3 mb-4">
                <div class="col-md-6">
                    <div class="summary-box">
                        <div class="row align-items-center">
                            <div class="col-6">
                                <div class="detail-label">Total Items</div>
                                <div class="detail-value" style="font-size: 20px;">
                                    <asp:Label ID="lblTotalItems" runat="server" Text="0" />
                                </div>
                            </div>
                            <div class="col-6 text-end">
                                <div class="detail-label">Total Amount</div>
                                <div class="total-amount">
                                    LKR <asp:Label ID="lblTotalAmount" runat="server" Text="0.00" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- ============================================================ -->
            <!-- ACTION BUTTONS -->
            <!-- ============================================================ -->
            <div class="action-section">
                <div class="row g-3">
                    <div class="col-12 text-center">
                        <asp:Button ID="btnBack" runat="server" Text="Back to Inbox" CssClass="btn-back me-2" 
                            OnClick="btnBack_Click" />
                        <asp:Button ID="btnApprove" runat="server" Text="Approve Stock Entry" CssClass="btn-approve me-2" 
                            OnClick="btnApprove_Click" />
                        <asp:Button ID="btnReject" runat="server" Text="Reject Stock Entry" CssClass="btn-reject" 
                            OnClick="btnReject_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- ============================================================ -->
        <!-- ALREADY PROCESSED -->
        <!-- ============================================================ -->
        <asp:Panel ID="pnlProcessed" runat="server" Visible="false">
            <div class="card shadow-sm border-0">
                <div class="card-body text-center py-5">
                    <i class="fas fa-check-circle fa-4x text-success mb-3"></i>
                    <h3>This entry has already been processed</h3>
                    <p class="text-muted">
                        Status: 
                        <span class="status-badge-approved">
                            <asp:Label ID="lblProcessedStatus" runat="server" Text="" />
                        </span>
                    </p>
                    <asp:Button ID="btnBackProcessed" runat="server" Text="Back to Inbox" CssClass="btn-back mt-3" 
                        OnClick="btnBack_Click" />
                </div>
            </div>
        </asp:Panel>

    </div>

    <!-- ============================================================ -->
    <!-- REJECT MODAL -->
    <!-- ============================================================ -->
    <div class="modal fade" id="rejectModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-danger modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-times-circle me-2"></i> Reject Stock Entry</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <input type="hidden" id="hdnRejectRef" />
                    <div class="mb-3">
                        <label class="form-label"><i class="fas fa-comment me-1"></i> Rejection Reason <span class="required">*</span></label>
                        <asp:TextBox ID="txtRejectReason" runat="server" CssClass="form-control" 
                            TextMode="MultiLine" Rows="4" placeholder="Please provide a reason for rejection..." />
                    </div>
                    <div class="alert alert-warning">
                        <i class="fas fa-exclamation-triangle me-2"></i>
                        <strong>Warning:</strong> This action cannot be undone.
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        <i class="fas fa-times"></i> Cancel
                    </button>
                    <asp:Button ID="btnConfirmReject" runat="server" Text="Confirm Rejection" CssClass="btn btn-danger" 
                        OnClick="btnConfirmReject_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- ============================================================ -->
    <!-- SUCCESS MODAL -->
    <!-- ============================================================ -->
    <div class="modal fade" id="successModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-success modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-check-circle me-2"></i> Success</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body text-center py-4">
                    <i class="fas fa-check-circle fa-4x text-success mb-3"></i>
                    <h4 id="successMessage">Action completed successfully!</h4>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSuccessOk" runat="server" Text="OK" CssClass="btn btn-success" 
                        OnClick="btnSuccessOk_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- ============================================================ -->
    <!-- TOAST CONTAINER -->
    <!-- ============================================================ -->
    <div class="toast-container position-fixed bottom-0 end-0 p-3"></div>

    <!-- ============================================================ -->
    <!-- SCRIPTS -->
    <!-- ============================================================ -->
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        // ============================================================
        // SHOW REJECT MODAL
        // ============================================================
        function showRejectModal(reference) {
            $('#hdnRejectRef').val(reference);
            $('#rejectModal').modal('show');
        }

        // ============================================================
        // SHOW SUCCESS MODAL
        // ============================================================
        function showSuccessModal(message) {
            $('#successMessage').text(message || 'Action completed successfully!');
            $('#successModal').modal('show');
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
        // CONFIRM APPROVE
        // ============================================================
        function confirmApprove() {
            Swal.fire({
                title: 'Approve Stock Entry',
                text: 'Are you sure you want to approve this stock entry? It will be added to the main stock inventory.',
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: '#38a169',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Yes, Approve',
                cancelButtonText: 'Cancel',
                reverseButtons: true
            }).then((result) => {
                if (result.isConfirmed) {
                    __doPostBack('ApproveRecord', '');
                }
            });
            return false;
        }

        // ============================================================
        // TOAST NOTIFICATIONS
        // ============================================================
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
        // KEYBOARD SHORTCUTS
        // ============================================================
        $(document).ready(function() {
            // Enter key for reject reason
            $('#<%= txtRejectReason.ClientID %>').keypress(function(e) {
                if (e.which === 13 && !e.shiftKey) {
                    e.preventDefault();
                    $('#<%= btnConfirmReject.ClientID %>').click();
                }
            });
        });
    </script>
</asp:Content>