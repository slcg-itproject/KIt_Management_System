<%@ Page Title="Water Bill Payment Confirmation" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddWater_Confirmation.aspx.cs" Inherits="CG_Dashboard.AddWater_Confirmation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .search-section {
            background: #ffffff;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
            border: 1px solid #b3e5fc;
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
            border-left: 4px solid #0288d1;
            box-shadow: 0 2px 4px rgba(0,0,0,0.08);
        }

        .officer-section.dlog {
            border-left-color: #28a745;
        }

        .officer-section.account {
            border-left-color: #ff9800;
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

        .info-value {
            color: #212529;
            font-weight: 500;
        }

        .panel-container {
            background: #ffffff;
            border-radius: 8px;
            padding: 25px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
            margin-top: 20px;
            border: 1px solid #e1f5fe;
        }

        .panel-container .header-title {
            color: #01579b;
            font-weight: 700;
            font-size: 18px;
            border-bottom: 2px solid #01579b;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }

        .recommend-section {
            background: #f8fbfd;
            border-radius: 6px;
            padding: 15px;
            margin-top: 15px;
            border: 1px solid #e1f5fe;
        }

        .recommend-section .recommend-row {
            display: flex;
            align-items: center;
            gap: 10px;
            flex-wrap: wrap;
            margin-bottom: 12px;
        }

        .recommend-section .date-badge {
            background: #0288d1;
            color: white;
            padding: 2px 12px;
            border-radius: 12px;
            font-size: 12px;
            font-weight: 600;
        }

        .btn-action {
            border-radius: 20px;
            padding: 6px 20px;
            font-weight: 600;
            font-size: 13px;
        }

        .grid-container {
            overflow-x: auto;
            margin-top: 15px;
        }

        .grid-container .table th {
            background: #01579b !important;
            color: white !important;
            font-weight: 600;
            border: none;
        }

        .print-btn {
            background: #01579b;
            color: white;
            border: none;
            border-radius: 25px;
            padding: 12px 40px;
            font-weight: 700;
            font-size: 16px;
            transition: all 0.3s ease;
        }

        .print-btn:hover {
            background: #003c6c;
            transform: scale(1.02);
            box-shadow: 0 4px 12px rgba(1, 87, 155, 0.3);
        }

        .master-bill-info {
            background: #e1f5fe;
            border-radius: 6px;
            padding: 12px 15px;
            margin-bottom: 15px;
        }

        .master-bill-info .bill-label {
            font-weight: 600;
            color: #495057;
        }

        .master-bill-info .bill-value {
            color: #01579b;
            font-weight: 700;
        }

        .btn-group-action {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-top: 10px;
        }

        .form-control-sm-custom {
            height: 38px;
            font-size: 14px;
            border-radius: 6px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-4 py-3" style="background-color: #f0f8ff; min-height: 100vh;">
        
        <div class="d-flex align-items-center mb-3">
            <h4 class="mb-0 text-primary fw-bold">
                <i class="fas fa-file-invoice-dollar me-2"></i>Civil Engineering — Water Bill Payment Confirmation Workflow
            </h4>
        </div>

        <!-- Invoice Search Section -->
        <div class="search-section">
            <div class="row align-items-end">
                <div class="col-md-6 col-lg-5">
                    <div class="form-group mb-0">
                        <label class="fw-bold mb-1">
                            <i class="fas fa-file-invoice me-1 text-primary"></i>Water Master Bill Invoice Number
                        </label>
                        <div class="input-group">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter Invoice Number (e.g. SLCGWAT24122412)"></asp:TextBox>
                            <asp:Button ID="Button1" runat="server" Text="Search Invoice" OnClick="Button1_Click" CssClass="btn btn-primary btn-search" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Officer Authorization Assignment Sections -->
        <asp:Panel ID="Panel2" runat="server">
            
            <!-- Stage 1: HOD Section -->
            <div class="officer-section">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0 fw-bold text-primary">
                        <i class="fas fa-user-tie me-2"></i>Stage 1: HOD / Civil Engineering Section Head
                    </h6>
                    <span class="badge bg-primary badge-status">Stage 1</span>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-5 col-lg-4">
                        <div class="form-group">
                            <label class="small text-muted mb-1">HOD NIC / ID Number</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter HOD NIC"></asp:TextBox>
                                <asp:Button ID="Button2" runat="server" Text="Search" OnClick="Button2_Click" CssClass="btn btn-outline-primary btn-sm" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-7 col-lg-8">
                        <div class="row">
                            <div class="col-sm-6">
                                <span class="info-label">Name :</span>
                                <asp:Label ID="Label8" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                            <div class="col-sm-6">
                                <span class="info-label">ID :</span>
                                <asp:Label ID="Label9" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                            <div class="col-12 mt-1">
                                <span class="info-label">Appointment :</span>
                                <asp:Label ID="Label19" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="btn-group-action mt-2">
                    <asp:Button ID="Button5" runat="server" Text="Send to Authorization" OnClick="Button5_Click" CssClass="btn btn-success btn-action btn-sm" />
                    <asp:Button ID="Button6" runat="server" Text="Update HOD" OnClick="Button6_Click" CssClass="btn btn-warning btn-action btn-sm" />
                </div>
            </div>

            <!-- Stage 2: DLOG / Supply HOD Section -->
            <div class="officer-section dlog">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0 fw-bold text-success">
                        <i class="fas fa-user-cog me-2"></i>Stage 2: DLOG / Supply HOD
                    </h6>
                    <span class="badge bg-success badge-status">Stage 2</span>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-5 col-lg-4">
                        <div class="form-group">
                            <label class="small text-muted mb-1">DLOG NIC / ID Number</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter DLOG NIC"></asp:TextBox>
                                <asp:Button ID="Button3" runat="server" Text="Search" OnClick="Button3_Click" CssClass="btn btn-outline-success btn-sm" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-7 col-lg-8">
                        <div class="row">
                            <div class="col-sm-6">
                                <span class="info-label">Name :</span>
                                <asp:Label ID="Label11" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                            <div class="col-sm-6">
                                <span class="info-label">ID :</span>
                                <asp:Label ID="Label13" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                            <div class="col-12 mt-1">
                                <span class="info-label">Appointment :</span>
                                <asp:Label ID="Label20" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="btn-group-action mt-2">
                    <asp:Button ID="Button7" runat="server" Text="Send to Authorization" OnClick="Button7_Click" CssClass="btn btn-success btn-action btn-sm" />
                    <asp:Button ID="Button8" runat="server" Text="Update Supply HOD" OnClick="Button8_Click" CssClass="btn btn-warning btn-action btn-sm" />
                </div>
            </div>

            <!-- Stage 3: Account Branch Section -->
            <div class="officer-section account">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0 fw-bold text-warning">
                        <i class="fas fa-user-check me-2"></i>Stage 3: Account Branch
                    </h6>
                    <span class="badge bg-warning text-dark badge-status">Stage 3</span>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-5 col-lg-4">
                        <div class="form-group">
                            <label class="small text-muted mb-1">Account Branch NIC / ID</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter Account Officer NIC"></asp:TextBox>
                                <asp:Button ID="Button4" runat="server" Text="Search" OnClick="Button4_Click" CssClass="btn btn-outline-warning btn-sm" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-7 col-lg-8">
                        <div class="row">
                            <div class="col-sm-6">
                                <span class="info-label">Name :</span>
                                <asp:Label ID="Label15" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                            <div class="col-sm-6">
                                <span class="info-label">ID :</span>
                                <asp:Label ID="Label17" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                            <div class="col-12 mt-1">
                                <span class="info-label">Appointment :</span>
                                <asp:Label ID="Label21" runat="server" Text="*" CssClass="info-value"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="btn-group-action mt-2">
                    <asp:Button ID="Button9" runat="server" Text="Send to Authorization" OnClick="Button9_Click" CssClass="btn btn-success btn-action btn-sm" />
                    <asp:Button ID="Button10" runat="server" Text="Update Account Branch Person" OnClick="Button10_Click" CssClass="btn btn-warning btn-action btn-sm" />
                </div>
            </div>
        </asp:Panel>

        <!-- MAIN PANEL - For Display & Printing -->
        <asp:Panel ID="Panel1" runat="server">
            <div class="panel-container">
                <div class="header-title">
                    <i class="fas fa-water me-2"></i>Water Master Bill Payment Authorization & Certification
                </div>

                <!-- Master Bill Info -->
                <div class="master-bill-info">
                    <div class="row">
                        <div class="col-sm-6">
                            <span class="bill-label">Master Bill Invoice Number :</span>
                            <asp:Label ID="Label3" runat="server" Text="*" CssClass="bill-value"></asp:Label>
                        </div>
                        <div class="col-sm-6">
                            <span class="bill-label">MSG Reference ID :</span>
                            <asp:Label ID="Label18" runat="server" Text="*" CssClass="bill-value"></asp:Label>
                        </div>
                    </div>
                    <div class="mt-2">
                        <span class="bill-label fw-bold"><i class="fas fa-list me-1"></i>Water Bill Certified Officers & Verification Status</span>
                    </div>
                </div>

                <!-- Grid -->
                <div class="grid-container">
                    <asp:GridView ID="GridView1" runat="server" 
                        CssClass="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="False"
                        GridLines="None" Width="100%">
                        <Columns>
                            <asp:BoundField DataField="MSG_RefID" HeaderText="Ref ID" />
                            <asp:BoundField DataField="Account_Number" HeaderText="Account #" />
                            <asp:BoundField DataField="Certified_Officer" HeaderText="Certified Officer" />
                            <asp:BoundField DataField="Certified_Officer_ID" HeaderText="Officer ID" />
                            <asp:BoundField DataField="Bill_Status" HeaderText="Status" />
                            <asp:BoundField DataField="Authorise_Date" HeaderText="Verified Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        </Columns>
                        <HeaderStyle CssClass="bg-dark text-white" />
                        <RowStyle CssClass="align-middle" />
                        <AlternatingRowStyle CssClass="table-secondary" />
                    </asp:GridView>
                </div>

                <!-- Recommendations & Workflow Actions -->
                <div class="recommend-section">
                    <!-- Stage 1 Recommendation -->
                    <div class="recommend-row">
                        <span class="info-label">Stage 1 (HOD):</span>
                        <asp:Label ID="Label22" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Label ID="Label23" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Button ID="Button11" runat="server" Text="Recommended" OnClick="Button11_Click" Visible="False" CssClass="btn btn-primary btn-action btn-sm" />
                        <asp:Label ID="Label24" runat="server" Text="Date" CssClass="date-badge"></asp:Label>
                    </div>

                    <!-- Stage 2 Recommendation -->
                    <div class="recommend-row">
                        <span class="info-label">Stage 2 (DLOG):</span>
                        <asp:Label ID="Label26" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Label ID="Label27" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Button ID="Button12" runat="server" Text="Recommended" OnClick="Button12_Click" Visible="False" CssClass="btn btn-primary btn-action btn-sm" />
                        <asp:Label ID="Label28" runat="server" Text="Date" CssClass="date-badge"></asp:Label>
                    </div>

                    <!-- Stage 3 Payment -->
                    <div class="recommend-row">
                        <span class="info-label">Stage 3 (Payment):</span>
                        <asp:Label ID="Label30" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Label ID="Label31" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Button ID="Button13" runat="server" Text="Make Payment" OnClick="Button13_Click" Visible="False" CssClass="btn btn-success btn-action btn-sm" />
                        <asp:Label ID="Label32" runat="server" Text="Date" CssClass="date-badge"></asp:Label>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Print Button -->
        <div class="text-center mt-4">
            <asp:Button ID="btnPrint" runat="server"
                Text="Print Water Bill Voucher"
                OnClientClick="return PrintPanel();" 
                CssClass="print-btn shadow" />
        </div>

        <!-- Hidden Labels for Compatibility -->
        <asp:Label ID="Label1" runat="server" Text="Water Master Bill : " Visible="false"></asp:Label>
        <asp:Label ID="Label2" runat="server" Text="Master Bill Invoice Number :" Visible="false"></asp:Label>
        <asp:Label ID="Label4" runat="server" Text="Water Bill Certified Officers " Visible="false"></asp:Label>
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
            printWindow.document.write('<html><head><title>Water Bill Payment Voucher</title>');

            printWindow.document.write('<link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />');
            printWindow.document.write('<style>');
            printWindow.document.write('body { padding: 30px; font-family: Arial, sans-serif; }');
            printWindow.document.write('.panel-container { border: 1px solid #ddd; padding: 20px; border-radius: 8px; }');
            printWindow.document.write('.header-title { color: #01579b; font-weight: 700; font-size: 18px; border-bottom: 2px solid #01579b; padding-bottom: 10px; margin-bottom: 20px; }');
            printWindow.document.write('.master-bill-info { background: #f8f9fa; padding: 12px 15px; border-radius: 6px; margin-bottom: 15px; }');
            printWindow.document.write('.recommend-section { margin-top: 25px; border-top: 1px solid #eee; padding-top: 15px; }');
            printWindow.document.write('.recommend-row { margin-bottom: 15px; display: flex; align-items: center; gap: 10px; }');
            printWindow.document.write('.date-badge { background: #0288d1; color: white; padding: 2px 12px; border-radius: 12px; font-size: 12px; font-weight: 600; }');
            printWindow.document.write('.info-label { font-weight: 600; color: #495057; min-width: 140px; display: inline-block; }');
            printWindow.document.write('.table { width: 100%; border-collapse: collapse; margin-top: 15px; }');
            printWindow.document.write('.table th { background: #01579b !important; color: white !important; padding: 8px; border: 1px solid #dee2e6; }');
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

