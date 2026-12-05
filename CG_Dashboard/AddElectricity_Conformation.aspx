<%@ Page Title="Electricity Conformation" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddElectricity_Conformation.aspx.cs" Inherits="CG_Dashboard.AddElectricity_Conformation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .search-section {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
            border: 1px solid #dee2e6;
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
            border-left: 4px solid #007bff;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .officer-section.dlog {
            border-left-color: #28a745;
        }

        .officer-section.account {
            border-left-color: #ffc107;
        }

        .officer-section .badge-status {
            font-size: 12px;
            padding: 4px 10px;
        }

        .info-label {
            font-weight: 600;
            color: #495057;
            min-width: 80px;
            display: inline-block;
        }

        .info-value {
            color: #212529;
            font-weight: 500;
        }

        .info-value.not-found {
            color: #dc3545;
        }

        .panel-container {
            background: #ffffff;
            border-radius: 8px;
            padding: 25px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
            margin-top: 20px;
            border: 1px solid #e9ecef;
        }

        .panel-container .header-title {
            color: #1a3c6e;
            font-weight: 700;
            font-size: 18px;
            border-bottom: 2px solid #1a3c6e;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }

        .recommend-section {
            background: #f8f9fa;
            border-radius: 6px;
            padding: 15px;
            margin-top: 10px;
            border: 1px solid #e9ecef;
        }

        .recommend-section .recommend-row {
            display: flex;
            align-items: center;
            gap: 10px;
            flex-wrap: wrap;
            margin-bottom: 8px;
        }

        .recommend-section .date-badge {
            background: #ff6600;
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

        .btn-action i {
            margin-right: 5px;
        }

        .grid-container {
            overflow-x: auto;
            margin-top: 15px;
        }

        .grid-container .table {
            margin-bottom: 0;
        }

        .grid-container .table th {
            background: #1a3c6e !important;
            color: white !important;
            font-weight: 600;
            border: none;
        }

        .print-btn {
            background: #1a3c6e;
            color: white;
            border: none;
            border-radius: 25px;
            padding: 12px 40px;
            font-weight: 700;
            font-size: 16px;
            transition: all 0.3s ease;
        }

        .print-btn:hover {
            background: #0d2a4a;
            transform: scale(1.02);
            box-shadow: 0 4px 12px rgba(26, 60, 110, 0.3);
        }

        .print-btn i {
            margin-right: 10px;
        }

        .master-bill-info {
            background: #e9ecef;
            border-radius: 6px;
            padding: 12px 15px;
            margin-bottom: 15px;
        }

        .master-bill-info .bill-label {
            font-weight: 600;
            color: #495057;
        }

        .master-bill-info .bill-value {
            color: #1a3c6e;
            font-weight: 700;
        }

        .section-divider {
            border-top: 2px dashed #dee2e6;
            margin: 20px 0;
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

        .status-pending {
            color: #ffc107;
        }

        .status-authorized {
            color: #28a745;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-4 py-3">
        
        <!-- Invoice Search Section -->
        <div class="search-section">
            <div class="row align-items-end">
                <div class="col-md-6 col-lg-4">
                    <div class="form-group">
                        <label class="fw-bold mb-1">
                            <i class="fas fa-file-invoice me-1"></i>Invoice Number
                        </label>
                        <div class="input-group">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter Invoice Number"></asp:TextBox>
                            <asp:Button ID="Button1" runat="server" Text="Search" OnClick="Button1_Click" CssClass="btn btn-primary btn-search" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Officer Sections -->
        <asp:Panel ID="Panel2" runat="server">
            
            <!-- HOD Section -->
            <div class="officer-section">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0 fw-bold text-primary">
                        <i class="fas fa-user-tie me-2"></i>HOD / Section Head
                    </h6>
                    <span class="badge bg-primary badge-status">Stage 1</span>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-5 col-lg-4">
                        <div class="form-group">
                            <label class="small text-muted mb-1">HOD ID Number</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter HOD ID"></asp:TextBox>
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
                                <span class="info-label">Appoinment :</span>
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

            <!-- DLOG Section -->
            <div class="officer-section dlog">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0 fw-bold text-success">
                        <i class="fas fa-user-cog me-2"></i>DLOG / Supply HOD
                    </h6>
                    <span class="badge bg-success badge-status">Stage 2</span>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-5 col-lg-4">
                        <div class="form-group">
                            <label class="small text-muted mb-1">DLOG ID Number</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter DLOG ID"></asp:TextBox>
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
                                <span class="info-label">Appoinment :</span>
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

            <!-- Account Branch Section -->
            <div class="officer-section account">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0 fw-bold text-warning">
                        <i class="fas fa-user-check me-2"></i>Account Branch
                    </h6>
                    <span class="badge bg-warning text-dark badge-status">Stage 3</span>
                </div>
                <div class="row align-items-end">
                    <div class="col-md-5 col-lg-4">
                        <div class="form-group">
                            <label class="small text-muted mb-1">Account Branch ID</label>
                            <div class="input-group">
                                <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control form-control-sm-custom" placeholder="Enter Account ID"></asp:TextBox>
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
                                <span class="info-label">Appoinment :</span>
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

        <!-- MAIN PANEL - For Printing -->
        <asp:Panel ID="Panel1" runat="server">
            <div class="panel-container">
                <div class="header-title">
                    <i class="fas fa-bolt me-2"></i>Electricity Master Bill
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
                    <div class="mt-1">
                        <span class="bill-label">Electricity Bill Certified Officers</span>
                    </div>
                </div>

                <!-- Grid -->
                <div class="grid-container">
                    <asp:GridView ID="GridView1" runat="server" 
                        CssClass="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="False"
                        GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="MSG_RefID" HeaderText="Ref ID" />
                            <asp:BoundField DataField="Account_Number" HeaderText="Account #" />
                            <asp:BoundField DataField="Certified_Officer" HeaderText="Officer" />
                            <asp:BoundField DataField="Certified_Officer_ID" HeaderText="Officer ID" />
                            <asp:BoundField DataField="Bill_Status" HeaderText="Status" />
                            <asp:BoundField DataField="Authorise_Date" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" />
                        </Columns>
                        <HeaderStyle CssClass="bg-dark text-white" />
                        <RowStyle CssClass="align-middle" />
                        <AlternatingRowStyle CssClass="table-secondary" />
                    </asp:GridView>
                </div>

                <!-- Recommendations -->
                <div class="recommend-section">
                    <!-- Recommendation 1 -->
                    <div class="recommend-row">
                        <span class="info-label">Recommended By :</span>
                        <asp:Label ID="Label22" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Label ID="Label23" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Button ID="Button11" runat="server" Text="Recommended" OnClick="Button11_Click" Visible="False" CssClass="btn btn-primary btn-action btn-sm" />
                        <asp:Label ID="Label24" runat="server" Text="Date" CssClass="date-badge"></asp:Label>
                    </div>

                    <!-- Recommendation 2 -->
                    <div class="recommend-row">
                        <span class="info-label">Recommended By :</span>
                        <asp:Label ID="Label26" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Label ID="Label27" runat="server" Text="*" CssClass="info-value"></asp:Label>
                        <asp:Button ID="Button12" runat="server" Text="Recommended" OnClick="Button12_Click" Visible="False" CssClass="btn btn-primary btn-action btn-sm" />
                        <asp:Label ID="Label28" runat="server" Text="Date" CssClass="date-badge"></asp:Label>
                    </div>

                    <!-- Recommendation 3 / Payment -->
                    <div class="recommend-row">
                        <span class="info-label">Recommended By :</span>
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
                Text="Print"
                OnClientClick="return PrintPanel();" 
                CssClass="print-btn" />
        </div>

        <!-- Hidden Labels for Data -->
        <asp:Label ID="Label1" runat="server" Text="Electricity Master Bill : " Visible="false"></asp:Label>
        <asp:Label ID="Label2" runat="server" Text="Master Bill Invoice Number :" Visible="false"></asp:Label>
        <asp:Label ID="Label4" runat="server" Text="Electricity Bill Certified Officers " Visible="false"></asp:Label>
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

            var printWindow = window.open('', '', 'height=600,width=800');
            printWindow.document.write('<html><head><title>Print</title>');

            // Include Bootstrap for print
            printWindow.document.write('<link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />');
            printWindow.document.write('<link href="css/CustomStyleSheet.css" rel="stylesheet" />');

            printWindow.document.write('<style>');
            printWindow.document.write('body { padding: 30px; font-family: Arial, sans-serif; }');
            printWindow.document.write('.panel-container { border: 1px solid #ddd; padding: 20px; border-radius: 8px; }');
            printWindow.document.write('.header-title { color: #1a3c6e; font-weight: 700; font-size: 18px; border-bottom: 2px solid #1a3c6e; padding-bottom: 10px; margin-bottom: 20px; }');
            printWindow.document.write('.master-bill-info { background: #f8f9fa; padding: 12px 15px; border-radius: 6px; margin-bottom: 15px; }');
            printWindow.document.write('.recommend-section { margin-top: 15px; }');
            printWindow.document.write('.recommend-row { margin-bottom: 8px; }');
            printWindow.document.write('.date-badge { background: #ff6600; color: white; padding: 2px 12px; border-radius: 12px; font-size: 12px; font-weight: 600; }');
            printWindow.document.write('.info-label { font-weight: 600; color: #495057; min-width: 120px; display: inline-block; }');
            printWindow.document.write('.table { width: 100%; border-collapse: collapse; }');
            printWindow.document.write('.table th { background: #1a3c6e !important; color: white !important; padding: 8px; border: 1px solid #dee2e6; }');
            printWindow.document.write('.table td { padding: 8px; border: 1px solid #dee2e6; }');
            printWindow.document.write('.table-striped tbody tr:nth-of-type(odd) { background: #f8f9fa; }');
            printWindow.document.write('.btn, .btn-action { display: none; }');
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