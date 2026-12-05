<%@ Page Title="Court Details | CG Dashboard" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Court_Details.aspx.cs" Inherits="CG_Dashboard.Court_Details" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- jQuery UI DatePicker CSS and JS (add these to your project or use CDN) -->
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" />
    <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>
    
    <style>
        /* Modern Dashboard Styling */
        :root {
            --primary: #4361ee;
            --primary-dark: #3a56d4;
            --success: #10b981;
            --warning: #f59e0b;
            --danger: #ef4444;
            --dark: #1e293b;
            --gray-light: #f8fafc;
        }

        /* Card Styles */
        .dashboard-card {
            background: white;
            border-radius: 20px;
            border: none;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.05);
            margin-bottom: 25px;
            overflow: hidden;
            transition: all 0.3s ease;
        }

        .dashboard-card:hover {
            box-shadow: 0 8px 30px rgba(0, 0, 0, 0.1);
        }

        .card-header-custom {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 15px 25px;
            color: white;
            border-bottom: none;
        }

        .card-header-custom h5 {
            margin: 0;
            font-weight: 600;
        }

        /* Profile Header */
        .profile-header {
            background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%);
            border-radius: 20px;
            padding: 25px 30px;
            margin-bottom: 25px;
            color: white;
        }

        .avatar-circle {
            width: 80px;
            height: 80px;
            background: rgba(255, 255, 255, 0.15);
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 35px;
            backdrop-filter: blur(5px);
        }

        /* Form Controls */
        .form-group {
            margin-bottom: 20px;
        }

        .control-label {
            font-weight: 600;
            font-size: 13px;
            margin-bottom: 8px;
            color: #334155;
            display: block;
        }

        .form-control-custom {
            width: 100%;
            padding: 10px 15px;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            font-size: 14px;
            transition: all 0.2s;
            background-color: white;
        }

        .form-control-custom:focus {
            outline: none;
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        textarea.form-control-custom {
            resize: vertical;
            min-height: 80px;
        }

        /* Date picker icon styling */
        .date-input-wrapper {
            position: relative;
        }

        .date-input-wrapper .form-control-custom {
            padding-right: 40px;
        }

        .date-icon {
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            color: #94a3b8;
            pointer-events: none;
            font-size: 16px;
        }

        /* Buttons */
        .btn-modern {
            border-radius: 12px;
            padding: 10px 24px;
            font-weight: 600;
            border: none;
            transition: all 0.2s;
        }

        .btn-primary-custom {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }

        .btn-primary-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.3);
        }

        .btn-warning-custom {
            background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
            color: white;
        }

        .btn-warning-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(245, 158, 11, 0.3);
        }

        .btn-outline-custom {
            background: white;
            border: 2px solid #e2e8f0;
            color: #475569;
        }

        .btn-outline-custom:hover {
            border-color: #667eea;
            color: #667eea;
        }

        /* Badge */
        .badge-status {
            padding: 6px 14px;
            border-radius: 20px;
            font-weight: 500;
            font-size: 12px;
        }

        /* GridView Styling */
        .table-custom {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
        }

        .table-custom thead th {
            background: #f8fafc;
            padding: 12px 15px;
            font-weight: 600;
            font-size: 13px;
            color: #1e293b;
            border-bottom: 2px solid #e2e8f0;
        }

        .table-custom tbody tr {
            transition: all 0.2s;
            cursor: pointer;
        }

        .table-custom tbody tr:hover {
            background: #f1f5f9 !important;
            transform: scale(1.01);
        }

        .table-custom tbody td {
            padding: 12px 15px;
            border-bottom: 1px solid #f0f0f0;
        }

        /* Search Section */
        .search-section {
            background: #f8fafc;
            border-radius: 16px;
            padding: 20px;
            margin-bottom: 25px;
        }

        /* Responsive */
        @media (max-width: 768px) {
            .profile-header {
                padding: 20px;
                text-align: center;
            }
            
            .btn-modern {
                width: 100%;
                margin-top: 10px;
            }
            
            .card-header-custom {
                padding: 12px 20px;
            }
        }

        /* jQuery UI DatePicker Custom Styling */
        .ui-datepicker {
            background: white;
            border: 1px solid #e2e8f0;
            border-radius: 16px;
            padding: 12px;
            box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.1);
            font-family: inherit;
        }

        .ui-datepicker-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 10px;
            color: white;
            border: none;
        }

        .ui-datepicker-title {
            color: white;
        }

        .ui-datepicker-calendar th {
            color: #64748b;
            font-weight: 600;
        }

        .ui-datepicker-calendar td a {
            border-radius: 8px;
            transition: all 0.2s;
        }

        .ui-datepicker-calendar td a:hover {
            background: #667eea;
            color: white;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid p-3 p-lg-4">
        
        <!-- Profile Header Section -->
        <div class="profile-header d-flex flex-wrap align-items-center justify-content-between">
            <div class="d-flex align-items-center gap-3 flex-wrap">
                <div class="avatar-circle">
                    <i class="fas fa-gavel"></i>
                </div>
                <div>
                    <h3 class="mb-0 fw-bold">Court Management </h3>
                    <p class="mb-0 opacity-75 mt-1">
                        <i class="fas fa-calendar-alt me-1"></i> Manage court cases, hearings & records
                    </p>
                </div>
            </div>
            <div class="mt-3 mt-md-0">
                <span class="badge-status bg-white text-dark">
                    <i class="fas fa-circle text-success me-1" style="font-size: 8px;"></i> 
                    Active Session
                </span>
                <asp:Label class="badge-status bg-primary text-white ms-2" ID="Label1" runat="server" Text="Active"></asp:Label>
            </div>
        </div>

        <!-- Search Section -->
        <div class="search-section">
            <div class="row align-items-end">
                <div class="col-md-5">
                    <label class="control-label">
                        <i class="fas fa-hashtag text-primary me-1"></i>Court Number
                    </label>
                    <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control-custom" placeholder="Enter Court Number to search" />
                </div>
                <div class="col-md-3">
                    <asp:Button class="btn btn-primary-custom btn-modern w-100" ID="Button2" runat="server" Text="🔍 Search Record" OnClick="Button2_Click" />
                </div>
                <div class="col-md-4">
                    <p class="text-muted mb-0 mt-2 mt-md-0">
                        <i class="fas fa-info-circle me-1"></i> 
                        <small>Search existing record to edit or update</small>
                    </p>
                </div>
            </div>
        </div>

        <!-- Main Form Card -->
        <div class="dashboard-card">
            <div class="card-header-custom">
                <h5 class="mb-0">
                    <i class="fas fa-edit me-2"></i>Court Details Form
                </h5>
            </div>
            <div class="p-4">
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="control-label">
                                <i class="fas fa-building me-1 text-primary"></i>Court Name
                            </label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control-custom" placeholder="e.g., District Court, High Court" />
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="control-label">
                                <i class="fas fa-calendar-alt me-1 text-primary"></i>Next Court Date
                            </label>
                            <div class="date-input-wrapper">
                                <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control-custom datepicker" TextMode="Date" />
                                
                            </div>
                            <small class="text-muted">Click to select date</small>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="control-label">
                                <i class="fas fa-check-circle me-1 text-primary"></i>Case Closed On
                            </label>
                            <div class="date-input-wrapper">
                                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control-custom datepicker" TextMode="Date" />
                                
                            </div>
                            <small class="text-muted">Optional - click to select date</small>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="form-group">
                            <label class="control-label">
                                <i class="fas fa-file-alt me-1 text-primary"></i>Court Details / Remarks
                            </label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control-custom" TextMode="MultiLine" Rows="3" placeholder="Enter detailed court remarks..." />
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="form-group">
                            <label class="control-label">
                                <i class="fas fa-users me-1 text-primary"></i>Person(s) Involved
                            </label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control-custom" TextMode="MultiLine" Rows="3" placeholder="List all persons involved in this case" />
                        </div>
                    </div>
                </div>

                <!-- Action Buttons -->
                <div class="row mt-4">
                    <div class="col-md-6 mb-2 mb-md-0">
                        <asp:Button class="btn btn-primary-custom btn-modern w-100" ID="Button1" runat="server" Text="➕ Add New Record" OnClick="Button1_Click" />
                    </div>
                    <div class="col-md-6">
                        <asp:Button class="btn btn-warning-custom btn-modern w-100" ID="Button3" runat="server" Text="✏️ Update Record" OnClick="Button3_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Records Grid Section -->
        <div class="dashboard-card">
            <div class="card-header-custom">
                <h5 class="mb-0">
                    <i class="fas fa-table me-2"></i>Court Records
                </h5>
            </div>
            <div class="p-4">
                <div class="table-responsive">
                    <asp:GridView ID="GridView1" runat="server" CssClass="table-custom" AutoGenerateColumns="True" 
                        GridLines="None" OnPreRender="GridView1_PreRender" 
                        EmptyDataText="<div class='text-center py-4'><i class='fas fa-database fa-2x text-muted mb-2 d-block'></i>No records found. Add your first court record above.</div>">
                        <AlternatingRowStyle BackColor="#F9FAFB" />
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Back Link -->
        <div class="mt-3">
            <a href="Home.aspx" class="text-decoration-none">
                <i class="fas fa-arrow-left me-1"></i> Back to Dashboard
            </a>
        </div>
    </div>

    <script type="text/javascript">
        // Initialize DatePickers
        $(document).ready(function () {
            // Configure datepicker for DD/MM/YYYY format
            $('.datepicker').datepicker({
                dateFormat: 'dd/mm/yy',
                changeMonth: true,
                changeYear: true,
                yearRange: '2000:2030',
                showButtonPanel: true,
                showAnim: 'fadeIn',
                onSelect: function (dateText, inst) {
                    // Validate the selected date
                    var parts = dateText.split('/');
                    var day = parseInt(parts[0], 10);
                    var month = parseInt(parts[1], 10);
                    var year = parseInt(parts[2], 10);

                    // Basic validation
                    if (day < 1 || day > 31 || month < 1 || month > 12 || year < 2000 || year > 2030) {
                        $(this).val('');
                        alert('Please select a valid date');
                    }
                }
            });

            // Optional: Add placeholder text to datepickers
            $('.datepicker').attr('placeholder', 'DD/MM/YYYY');

            // Initialize DataTable if needed
            initializeDataTable();
        });

        // Auto-initialize DataTables after GridView loads
        function initializeDataTable() {
            if (typeof $.fn.DataTable !== 'undefined' && $('#<%= GridView1.ClientID %>').length && $('#<%= GridView1.ClientID %>').find('tbody tr').length > 0) {
                setTimeout(function () {
                    if ($.fn.DataTable.isDataTable('#<%= GridView1.ClientID %>')) {
                        $('#<%= GridView1.ClientID %>').DataTable().destroy();
                    }
                    $('#<%= GridView1.ClientID %>').DataTable({
                        pageLength: 10,
                        responsive: true,
                        language: {
                            search: "<i class='fas fa-search'></i> Search:",
                            lengthMenu: "Show _MENU_ entries",
                            info: "Showing _START_ to _END_ of _TOTAL_ records",
                            paginate: {
                                first: "First",
                                last: "Last",
                                next: "→",
                                previous: "←"
                            }
                        },
                        dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>' +
                            '<"row"<"col-sm-12"tr>>' +
                            '<"row"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>'
                    });
                }, 100);
            }
        }

        // Re-initialize datepickers after partial postbacks (if using UpdatePanels)
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm) {
            prm.add_endRequest(function () {
                $('.datepicker').datepicker({
                    dateFormat: 'dd/mm/yy',
                    changeMonth: true,
                    changeYear: true,
                    yearRange: '2000:2030',
                    showButtonPanel: true,
                    showAnim: 'fadeIn'
                });
                initializeDataTable();
            });
        }
    </script>
</asp:Content>