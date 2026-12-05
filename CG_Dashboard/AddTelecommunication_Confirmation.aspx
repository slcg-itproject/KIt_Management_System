<%@ Page Title="Telecommunication Bill Payment Confirmation" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddTelecommunication_Confirmation.aspx.cs" Inherits="CG_Dashboard.AddTelecommunication_Confirmation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .search-section {
            background: #ffffff;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
            border: 1px solid #ede7f6;
            box-shadow: 0 2px 6px rgba(0,0,0,0.05);
        }

        .search-section .form-group {
            margin-bottom: 10px;
        }

        .search-section .btn-search {
            margin-top: 6px;
        }

        .officer-section {
            background: #ffffff;
            border-radius: 8px;
            padding: 15px;
            margin-bottom: 15px;
            border-left: 4px solid #283593;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
        }

        .officer-section.dlog {
            border-left-color: #4527a0;
        }

        .officer-section.account {
            border-left-color: #6a1b9a;
        }

        .officer-section .badge-status {
            font-size: 12px;
            padding: 4px 10px;
        }

        .info-label {
            font-weight: 600;
            color: #495057;
            min-width: 90px;
            display: inline-block;
        }

        .panel-container {
            background: #ffffff;
            border-radius: 8px;
            padding: 25px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
            margin-top: 20px;
            border: 1px solid #ede7f6;
        }

        .panel-container .header-title {
            color: #283593;
            font-weight: 700;
            font-size: 18px;
            border-bottom: 2px solid #283593;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }

        .recommend-section {
            background: #fdfcff;
            border-radius: 6px;
            padding: 15px;
            margin-top: 10px;
            border: 1px solid #ede7f6;
        }

        .recommend-section .recommend-row {
            display: flex;
            align-items: center;
            gap: 10px;
            flex-wrap: wrap;
            margin-bottom: 8px;
        }

        .recommend-section .recommend-row:last-child {
            margin-bottom: 0;
        }

        .date-badge {
            background: #e8eaf6;
            color: #283593;
            padding: 2px 8px;
            border-radius: 4px;
            font-size: 12px;
            font-weight: 600;
        }

        .status-badge {
            padding: 3px 8px;
            border-radius: 4px;
            font-size: 12px;
            font-weight: 600;
        }

        .status-badge.authorized {
            background: #d4edda;
            color: #155724;
        }

        .status-badge.pending {
            background: #fff3cd;
            color: #856404;
        }

        .btn-action {
            font-size: 12px;
            padding: 4px 12px;
            border-radius: 4px;
            cursor: pointer;
        }

        .print-btn {
            background: #283593;
            color: #fff;
            border: none;
            padding: 10px 30px;
            border-radius: 6px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.2s;
        }

        .print-btn:hover {
            background: #1a237e;
            color: #fff;
        }

        .master-bill-info {
            background: #ede7f6;
            border-radius: 6px;
            padding: 12px 16px;
            margin-bottom: 15px;
        }

        .master-bill-info .info-item {
            display: inline-block;
            margin-right: 30px;
        }

        .master-bill-info .info-item strong {
            color: #283593;
        }

        .table-custom th {
            background-color: #283593 !important;
            color: white !important;
            font-weight: 600;
            font-size: 13px;
        }

        .table-custom td {
            font-size: 13px;
            vertical-align: middle;
        }

        .table-custom tr:hover {
            background-color: #f3f0f9;
        }

        .step-indicator {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 24px;
            height: 24px;
            border-radius: 50%;
            background: #283593;
            color: white;
            font-size: 12px;
            font-weight: 700;
            margin-right: 6px;
        }

        .step-indicator.dlog {
            background: #4527a0;
        }

        .step-indicator.account {
            background: #6a1b9a;
        }

        .section-sub-title {
            font-size: 14px;
            font-weight: 700;
            color: #333;
            margin-bottom: 10px;
            display: flex;
            align-items: center;
        }

        .officer-details-card {
            background: #fdfcff;
            border: 1px solid #ede7f6;
            border-radius: 6px;
            padding: 10px 14px;
            margin-top: 8px;
        }

        .officer-details-card .detail-row {
            display: flex;
            align-items: center;
            padding: 2px 0;
            font-size: 13px;
        }

        .badge-authorized {
            background-color: #28a745;
            color: white;
            padding: 4px 8px;
            border-radius: 4px;
            font-size: 12px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-4 py-3" style="background-color: #f3f0f9; min-height: 100vh;">
        <!-- Page Title Box -->
        <div style="background: linear-gradient(135deg, #283593 0%, #4527a0 100%); color: white; padding: 12px 20px; border-radius: 8px; margin-bottom: 20px;">
            <h3 class="mb-0"><i class="fas fa-file-invoice-dollar me-2"></i>Electrical Department — Telecommunication Bill Payment Confirmation</h3>
        </div>

        <!-- Invoice Search Section -->
        <div class="search-section">
            <div class="row align-items-end">
                <div class="col-md-6 col-lg-4">
                    <div class="form-group">
                        <label class="fw-bold mb-1">
                            <i class="fas fa-file-invoice me-1"></i>Invoice Number
                        </label>
                        <asp:TextBox 
                            ID="TextBox1" 
                            runat="server" 
                            CssClass="form-control" 
                            placeholder="e.g. SLCGTEL24122412" />
                    </div>
                </div>
                <div class="col-md-6 col-lg-3">
                    <div class="form-group btn-search">
                        <asp:Button 
                            ID="Button1" 
                            runat="server" 
                            Text="Search Invoice" 
                            OnClick="Button1_Click" 
                            CssClass="btn btn-primary w-100 fw-bold" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Officer Assignment Panels (Hidden until invoice searched) -->
        <asp:Panel ID="Panel2" runat="server">
            <div class="row">
                <!-- Head of Department / HOD Officer -->
                <div class="col-lg-4 col-md-6">
                    <div class="officer-section">
                        <div class="section-sub-title">
                            <span class="step-indicator">1</span>
                            Stage 1: Recommended By (HOD)
                        </div>
                        <div class="form-group">
                            <label class="info-label">Official No:</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. NRT 1234" />
                                <asp:Button ID="Button2" runat="server" Text="Verify" OnClick="Button2_Click" CssClass="btn btn-outline-primary btn-sm" />
                            </div>
                        </div>
                        <div class="officer-details-card">
                            <div class="detail-row">
                                <span class="info-label">Name:</span>
                                <asp:Label ID="Label8" runat="server" Text="—" Font-Bold="true" />
                            </div>
                            <div class="detail-row">
                                <span class="info-label">ID / NIC:</span>
                                <asp:Label ID="Label9" runat="server" Text="—" />
                            </div>
                            <div class="detail-row">
                                <span class="info-label">Appointment:</span>
                                <asp:Label ID="Label19" runat="server" Text="—" />
                            </div>
                        </div>
                        <div class="mt-2 d-flex gap-2">
                            <asp:Button ID="Button5" runat="server" Text="Send for Recommendation" OnClick="Button5_Click" CssClass="btn btn-success btn-sm flex-fill" />
                            <asp:Button ID="Button6" runat="server" Text="Update Officer" OnClick="Button6_Click" CssClass="btn btn-warning btn-sm" />
                        </div>
                    </div>
                </div>

                <!-- Director Logistics / DLOG Officer -->
                <div class="col-lg-4 col-md-6">
                    <div class="officer-section dlog">
                        <div class="section-sub-title">
                            <span class="step-indicator dlog">2</span>
                            Stage 2: Recommended By (DLOG)
                        </div>
                        <div class="form-group">
                            <label class="info-label">Official No:</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. NRT 2345" />
                                <asp:Button ID="Button3" runat="server" Text="Verify" OnClick="Button3_Click" CssClass="btn btn-outline-primary btn-sm" />
                            </div>
                        </div>
                        <div class="officer-details-card">
                            <div class="detail-row">
                                <span class="info-label">Name:</span>
                                <asp:Label ID="Label11" runat="server" Text="—" Font-Bold="true" />
                            </div>
                            <div class="detail-row">
                                <span class="info-label">ID / NIC:</span>
                                <asp:Label ID="Label13" runat="server" Text="—" />
                            </div>
                            <div class="detail-row">
                                <span class="info-label">Appointment:</span>
                                <asp:Label ID="Label20" runat="server" Text="—" />
                            </div>
                        </div>
                        <div class="mt-2 d-flex gap-2">
                            <asp:Button ID="Button7" runat="server" Text="Send for Recommendation" OnClick="Button7_Click" CssClass="btn btn-success btn-sm flex-fill" />
                            <asp:Button ID="Button8" runat="server" Text="Update Officer" OnClick="Button8_Click" CssClass="btn btn-warning btn-sm" />
                        </div>
                    </div>
                </div>

                <!-- Accounts Officer -->
                <div class="col-lg-4 col-md-12">
                    <div class="officer-section account">
                        <div class="section-sub-title">
                            <span class="step-indicator account">3</span>
                            Stage 3: Payment Certified By (Accounts)
                        </div>
                        <div class="form-group">
                            <label class="info-label">Official No:</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. NRT 3456" />
                                <asp:Button ID="Button4" runat="server" Text="Verify" OnClick="Button4_Click" CssClass="btn btn-outline-primary btn-sm" />
                            </div>
                        </div>
                        <div class="officer-details-card">
                            <div class="detail-row">
                                <span class="info-label">Name:</span>
                                <asp:Label ID="Label15" runat="server" Text="—" Font-Bold="true" />
                            </div>
                            <div class="detail-row">
                                <span class="info-label">ID / NIC:</span>
                                <asp:Label ID="Label17" runat="server" Text="—" />
                            </div>
                            <div class="detail-row">
                                <span class="info-label">Appointment:</span>
                                <asp:Label ID="Label21" runat="server" Text="—" />
                            </div>
                        </div>
                        <div class="mt-2 d-flex gap-2">
                            <asp:Button ID="Button9" runat="server" Text="Send for Payment Certification" OnClick="Button9_Click" CssClass="btn btn-success btn-sm flex-fill" />
                            <asp:Button ID="Button10" runat="server" Text="Update Officer" OnClick="Button10_Click" CssClass="btn btn-warning btn-sm" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Printable Payment Voucher Panel -->
        <asp:Panel ID="Panel1" runat="server">
            <div class="panel-container">
                <div class="header-title">
                    <i class="fas fa-certificate me-2"></i>TELECOMMUNICATION BILL PAYMENT VOUCHER & CERTIFICATION
                </div>

                <!-- Master Bill Details Info Box -->
                <div class="master-bill-info">
                    <div class="info-item">
                        <strong>Invoice Number:</strong>
                        <asp:Label ID="Label3" runat="server" Text="—" Font-Bold="true" />
                    </div>
                    <div class="info-item">
                        <strong>Status:</strong>
                        <asp:Label ID="Label18" runat="server" Text="—" Font-Bold="true" />
                    </div>
                </div>

                <!-- Forwarded Accounts GridView -->
                <div class="table-responsive mb-3">
                    <asp:GridView 
                        ID="GridView1" 
                        runat="server" 
                        CssClass="table table-bordered table-striped table-hover table-custom" 
                        AutoGenerateColumns="False" 
                        Width="100%">
                        <Columns>
                            <asp:BoundField DataField="MSG_RefID" HeaderText="Reference ID" />
                            <asp:BoundField DataField="Account_Number" HeaderText="Account / Line No" />
                            <asp:BoundField DataField="Certified_Officer" HeaderText="Certified Officer" />
                            <asp:BoundField DataField="Certified_Officer_ID" HeaderText="Officer ID" />
                            <asp:BoundField DataField="Bill_Status" HeaderText="Certification Status" />
                            <asp:BoundField DataField="Authorise_Date" HeaderText="Authorized Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <!-- Recommendation & Certification History -->
                <div class="recommend-section">
                    <h6 class="fw-bold text-secondary mb-3">
                        <i class="fas fa-history me-1"></i>Recommendation & Payment Certification Log
                    </h6>

                    <!-- Stage 1 Details -->
                    <div class="recommend-row">
                        <span class="step-indicator">1</span>
                        <span class="info-label">Recommended By (HOD):</span>
                        <asp:Label ID="Label22" runat="server" Text="Pending" Font-Bold="true" />
                        <span class="text-muted">|</span>
                        <asp:Label ID="Label23" runat="server" Text="—" />
                        <span class="date-badge">
                            <asp:Label ID="Label24" runat="server" Text="—" />
                        </span>
                        <asp:Button 
                            ID="Button11" 
                            runat="server" 
                            Text="Authorize" 
                            OnClick="Button11_Click" 
                            CssClass="btn btn-outline-success btn-sm btn-action ms-auto" />
                    </div>

                    <!-- Stage 2 Details -->
                    <div class="recommend-row">
                        <span class="step-indicator dlog">2</span>
                        <span class="info-label">Recommended By (DLOG):</span>
                        <asp:Label ID="Label26" runat="server" Text="Pending" Font-Bold="true" />
                        <span class="text-muted">|</span>
                        <asp:Label ID="Label27" runat="server" Text="—" />
                        <span class="date-badge">
                            <asp:Label ID="Label28" runat="server" Text="—" />
                        </span>
                        <asp:Button 
                            ID="Button12" 
                            runat="server" 
                            Text="Authorize" 
                            OnClick="Button12_Click" 
                            CssClass="btn btn-outline-success btn-sm btn-action ms-auto" />
                    </div>

                    <!-- Stage 3 Details -->
                    <div class="recommend-row">
                        <span class="step-indicator account">3</span>
                        <span class="info-label">Payment Certified By (Accounts):</span>
                        <asp:Label ID="Label30" runat="server" Text="Pending" Font-Bold="true" />
                        <span class="text-muted">|</span>
                        <asp:Label ID="Label31" runat="server" Text="—" />
                        <span class="date-badge">
                            <asp:Label ID="Label32" runat="server" Text="—" />
                        </span>
                        <asp:Button 
                            ID="Button13" 
                            runat="server" 
                            Text="Authorize Payment" 
                            OnClick="Button13_Click" 
                            CssClass="btn btn-outline-success btn-sm btn-action ms-auto" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Print Action Button -->
        <div class="text-center mt-3 mb-4">
            <asp:Button 
                ID="btnPrint" 
                runat="server" 
                Text="Print Payment Voucher" 
                OnClientClick="return PrintPanel();" 
                CssClass="print-btn shadow" />
        </div>

        <!-- Hidden Labels for Compatibility -->
        <asp:Label ID="Label1" runat="server" Text="Telecommunication Master Bill : " Visible="false"></asp:Label>
        <asp:Label ID="Label2" runat="server" Text="Master Bill Invoice Number :" Visible="false"></asp:Label>
        <asp:Label ID="Label4" runat="server" Text="Telecommunication Bill Certified Officers " Visible="false"></asp:Label>
        <asp:Label ID="Label5" runat="server" Text="Recommended By  : " Visible="false"></asp:Label>
        <asp:Label ID="Label6" runat="server" Text="Name :" Visible="false"></asp:Label>
        <asp:Label ID="Label7" runat="server" Text="ID :" Visible="false"></asp:Label>
        <asp:Label ID="Label10" runat="server" Text="Name :" Visible="false"></asp:Label>
        <asp:Label ID="Label12" runat="server" Text="ID :" Visible="false"></asp:Label>
        <asp:Label ID="Label14" runat="server" Text="Name :" Visible="false"></asp:Label>
        <asp:Label ID="Label16" runat="server" Text="ID :" Visible="false"></asp:Label>
        <asp:Label ID="Label25" runat="server" Text="Recommended By : " Visible="false"></asp:Label>
        <asp:Label ID="Label29" runat="server" Text="Recommended By : " Visible="false"></asp:Label>
    </div>

    <!-- Print Script -->
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById('<%= Panel1.ClientID %>');
            var printWindow = window.open('', '', 'height=650,width=850');
            printWindow.document.write('<html><head><title>Telecommunication Bill Payment Voucher</title>');

            printWindow.document.write('<link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />');
            printWindow.document.write('<style>');
            printWindow.document.write('body { padding: 30px; font-family: Arial, sans-serif; }');
            printWindow.document.write('.panel-container { border: 1px solid #ddd; padding: 20px; border-radius: 8px; }');
            printWindow.document.write('.header-title { color: #283593; font-weight: 700; font-size: 18px; border-bottom: 2px solid #283593; padding-bottom: 10px; margin-bottom: 20px; }');
            printWindow.document.write('.master-bill-info { background: #f8f9fa; padding: 12px 15px; border-radius: 6px; margin-bottom: 15px; }');
            printWindow.document.write('.recommend-section { margin-top: 25px; border-top: 1px solid #eee; padding-top: 15px; }');
            printWindow.document.write('.recommend-row { margin-bottom: 15px; display: flex; align-items: center; gap: 10px; }');
            printWindow.document.write('.date-badge { background: #283593; color: white; padding: 2px 12px; border-radius: 12px; font-size: 12px; font-weight: 600; }');
            printWindow.document.write('.info-label { font-weight: 600; color: #495057; min-width: 140px; display: inline-block; }');
            printWindow.document.write('.table { width: 100%; border-collapse: collapse; margin-top: 15px; }');
            printWindow.document.write('.table th { background: #283593 !important; color: white !important; padding: 8px; border: 1px solid #dee2e6; }');
            printWindow.document.write('.table td { padding: 8px; border: 1px solid #dee2e6; }');
            printWindow.document.write('.table-striped tbody tr:nth-of-type(odd) { background: #f8f9fa; }');
            printWindow.document.write('.btn, .btn-action { display: none !important; }');
            printWindow.document.write('</style>');

            printWindow.document.write('</head><body>');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');

            printWindow.document.close();
            printWindow.focus();

            setTimeout(function () {
                printWindow.print();
                printWindow.close();
            }, 500);

            return false;
        }
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

