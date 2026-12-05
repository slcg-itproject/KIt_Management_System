<%@ Page Title="Gate In/Out Personnel" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="GateInOutPersonal.aspx.cs" Inherits="CG_Dashboard.GateInOutPersonal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Custom styling for the gate in/out interface */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        /* Override MasterPage padding/margin */
        .container-fluid {
            padding: 0 !important;
            margin: 0 !important;
            width: 100% !important;
            max-width: 100% !important;
        }
        
        .row {
            margin: 0 !important;
            width: 100% !important;
        }
        
        [class*="col-"] {
            padding: 0 8px !important;
        }
        
        .form-section {
            background: #ffffff;
            border-radius: 8px;
            padding: 1rem;
            margin-bottom: 1rem;
            box-shadow: 0 1px 3px rgba(0,0,0,0.08);
            border: 1px solid #dee2e6;
        }
        
        .section-title {
            font-size: 0.95rem;
            font-weight: 600;
            color: #0a58ca;
            border-left: 3px solid #0a58ca;
            padding-left: 10px;
            margin-bottom: 0.8rem;
            background: #f8f9fa;
            padding: 0.4rem 0 0.4rem 10px;
            border-radius: 4px;
        }
        
        .form-label {
            font-weight: 500;
            font-size: 0.75rem;
            margin-bottom: 0.2rem;
            color: #495057;
            text-transform: uppercase;
            letter-spacing: 0.3px;
        }
        
        .form-control, .form-select {
            border-radius: 4px;
            border: 1px solid #ced4da;
            font-size: 0.85rem;
        }
        
        .form-control:focus, .form-select:focus {
            border-color: #0a58ca;
            box-shadow: 0 0 0 0.1rem rgba(13,110,253,0.15);
        }
        
        .required:after {
            content: "*";
            color: #dc3545;
            margin-left: 3px;
            font-weight: bold;
        }
        
        .action-buttons {
            margin-top: 1.5rem;
            text-align: center;
            display: flex;
            flex-direction: column;
            gap: 10px;
            justify-content: center;
            height: 100%;
        }
        
        .btn-action {
            border-radius: 4px;
            padding: 0.5rem 1rem;
            font-weight: 500;
            font-size: 0.85rem;
            width: 100%;
        }
        
        /* Fix for MasterPage content area */
        #ContentPlaceHolder1 {
            padding: 0 !important;
            margin: 0 !important;
        }
        
        .main-content-wrapper {
            width: 100%;
            padding: 10px;
            background: #f0f2f5;
            min-height: 100vh;
        }
        
        /* Ensure proper spacing */
        .g-2 {
            --bs-gutter-x: 0.5rem;
            --bs-gutter-y: 0;
            margin-top: calc(-1 * var(--bs-gutter-y));
            margin-right: calc(-0.5 * var(--bs-gutter-x));
            margin-left: calc(-0.5 * var(--bs-gutter-x));
        }
        
        .g-2 > [class*="col-"] {
            padding-right: calc(var(--bs-gutter-x) * 0.5);
            padding-left: calc(var(--bs-gutter-x) * 0.5);
            margin-top: var(--bs-gutter-y);
        }
        
        textarea.form-control {
            min-height: 60px;
        }
        
        /* Make both columns equal height */
        .row.g-2 {
            display: flex;
            flex-wrap: wrap;
        }
        
        .col-md-6 {
            display: flex;
            flex-direction: column;
        }
        
        /* Search section styling */
        .search-section {
            background: #ffffff;
            border-radius: 8px;
            padding: 1rem;
            margin-bottom: 1rem;
            box-shadow: 0 1px 3px rgba(0,0,0,0.08);
            border: 1px solid #dee2e6;
        }
        
        .search-box {
            display: flex;
            gap: 10px;
            align-items: flex-end;
        }
        
        .search-box .form-group {
            flex: 1;
        }
        
        .search-box button {
            height: 38px;
            padding: 0 20px;
        }
        
        /* Compact dropdown styling */
        .reason-dropdown {
            font-size: 0.9rem;
            padding: 0.4rem;
        }
        
        /* Inner row for Reason section */
        .reason-inner-row {
            display: flex;
            flex-wrap: wrap;
            margin: 0 -0.5rem;
        }
        
        .reason-left-col {
            flex: 2;
            padding: 0 0.5rem;
        }
        
        .reason-right-col {
            flex: 1;
            padding: 0 0.5rem;
        }
        
        /* Barcode scanning highlight effect */
        .barcode-highlight {
            background-color: #ffff99 !important;
            transition: background-color 0.5s ease;
        }
        
        /* Photo styling */
        .person-photo {
            text-align: center;
            padding: 10px;
            background: #f8f9fa;
            border-radius: 8px;
            margin-bottom: 15px;
        }
        
        .person-photo img {
            max-width: 180px;
            max-height: 180px;
            border: 2px solid #0a58ca;
            border-radius: 8px;
            padding: 5px;
            object-fit: cover;
            background: white;
        }
        
        /* Readonly field styling */
        .readonly-field {
            background-color: #e9ecef;
        }
        
        @media (max-width: 768px) {
            .reason-inner-row {
                flex-direction: column;
            }
            .action-buttons {
                margin-top: 1rem;
                flex-direction: row;
                flex-wrap: wrap;
            }
            .btn-action {
                width: auto;
                flex: 1;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="main-content-wrapper">
        <div class="row g-2">
            
            <!-- LEFT CONTENT -->
            <div class="col-md-6">
                <!-- Personal Information Section -->
                <div class="form-section">
                    <div class="section-title">
                        <i class="fas fa-id-card me-2"></i>PERSONAL INFORMATION
                    </div>
                    
                    <!-- Personnel Photo Section -->
                    <div class="row g-2 mb-3">
                        <div class="col-12">
                            <div class="person-photo">
                                <asp:Image ID="imgPersonPhoto" runat="server" AlternateText="Personnel Photo" ImageUrl="~/Images/default-user.png" />
                            </div>
                        </div>
                    </div>
                    
                    <!-- Navy Official Number, SLCG ID Type, SLCG Number - Top section -->
                    <div class="row g-2">
                        <div class="col-md-4">
                            <label class="form-label">NAVY OFFICIAL NUMBER</label>
                            <asp:TextBox ID="txtOfficialNumber" runat="server" CssClass="form-control readonly-field" placeholder="Navy Official Number" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">SLCG ID TYPE</label>
                            <asp:TextBox ID="txtSLCGIDType" runat="server" CssClass="form-control readonly-field" placeholder="SLCG ID Type" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">SLCG NUMBER</label>
                            <asp:TextBox ID="txtSLCGNumber" runat="server" CssClass="form-control readonly-field" placeholder="SLCG Number" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- NIC and Rank -->
                    <div class="row g-2 mt-2">
                        <div class="col-md-6">
                            <label class="form-label required">NIC NUMBER</label>
                            <asp:TextBox ID="txtNIC" runat="server" CssClass="form-control readonly-field" placeholder="National ID Number" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">RANK / RATE</label>
                            <asp:TextBox ID="txtRankRate" runat="server" CssClass="form-control readonly-field" placeholder="Rank or Rate" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- Name fields -->
                    <div class="row g-2 mt-2">
                        <div class="col-md-3">
                            <label class="form-label">INITIAL</label>
                            <asp:TextBox ID="txtInitial" runat="server" CssClass="form-control readonly-field" placeholder="Name Initials" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">SURNAME</label>
                            <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control readonly-field" placeholder="Surname" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-5">
                            <label class="form-label required">FULL NAME</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control readonly-field" placeholder="Full Name" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- Location fields -->
                    <div class="row g-2 mt-2">
                        <div class="col-md-6">
                            <label class="form-label">BASE</label>
                            <asp:TextBox ID="txtBase" runat="server" CssClass="form-control readonly-field" placeholder="Home Base" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">PRESENT STATION</label>
                            <asp:TextBox ID="txtPresentStation" runat="server" CssClass="form-control readonly-field" placeholder="Current Station" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- Additional info -->
                    <div class="row g-2 mt-2">
                        <div class="col-md-6">
                            <label class="form-label">BRANCH</label>
                            <asp:TextBox ID="txtBranch" runat="server" CssClass="form-control readonly-field" placeholder="Branch/Department" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">GENDER</label>
                            <asp:TextBox ID="txtGender" runat="server" CssClass="form-control readonly-field" placeholder="Gender" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- Contact fields -->
                    <div class="row g-2 mt-2">
                        <div class="col-md-6">
                            <label class="form-label">CONTACT NUMBER</label>
                            <asp:TextBox ID="txtContactNumber" runat="server" CssClass="form-control readonly-field" placeholder="Mobile Number" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">TELEPHONE NUMBER</label>
                            <asp:TextBox ID="txtTNumber" runat="server" CssClass="form-control readonly-field" placeholder="Telephone Number" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- Address fields -->
                    <div class="row g-2 mt-2">
                        <div class="col-12">
                            <label class="form-label">PRESENT ADDRESS</label>
                            <asp:TextBox ID="txtPresentAddress" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="2" placeholder="Current Residential Address" ReadOnly="true" Width="299px"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="row g-2 mt-2">
                        <div class="col-12">
                            <label class="form-label">PERMANENT ADDRESS</label>
                            <asp:TextBox ID="txtPermanentAddress" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="2" placeholder="Permanent Address" ReadOnly="true" Width="298px"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            
            <!-- RIGHT CONTENT -->
            <div class="col-md-6">
                <!-- Search Section -->
                <div class="search-section">
                    <div class="section-title">
                        <i class="fas fa-search me-2"></i>SEARCH PERSONNEL
                    </div>
                    <div class="search-box">
                        <div class="form-group" style="flex: 1;">
                            <asp:TextBox ID="txtSearchNIC" runat="server" CssClass="form-control" placeholder="Scan QR Code or Enter NIC Number"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnSearch" runat="server" Text="SEARCH" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                    </div>
                    <small class="text-muted" style="display: block; margin-top: 5px;">
                        <i class="fas fa-qrcode"></i> Scan QR code or enter NIC number manually
                    </small>
                    <br />
                    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info w-100" Visible="false" role="alert" style="font-size: 0.75rem; padding: 0.4rem;"></asp:Label>
                    <asp:Label ID="lblBaseInfo" runat="server" CssClass="alert alert-info w-100" Visible="true" role="alert" style="font-size: 0.75rem; padding: 0.4rem;"></asp:Label>
                </div>
                
                <!-- Gate Movement Section -->
                <div class="form-section">
                    <div class="section-title">
                        <i class="fas fa-exchange-alt me-2"></i>LAST MOVEMENT HISTORY
                    </div>
                    
                    <div class="row g-2">
                        <div class="col-md-6">
                            <label class="form-label">LAST STATION</label>
                            <asp:TextBox ID="txtStation" runat="server" CssClass="form-control readonly-field" placeholder="Last Station" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">LAST DATE</label>
                            <asp:TextBox ID="txtLastDate" runat="server" CssClass="form-control readonly-field" placeholder="Last IN/OUT Date" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="row g-2 mt-2">
                        <div class="col-md-6">
                            <label class="form-label">LAST STATUS</label>
                            <asp:TextBox ID="txtLastStatus" runat="server" CssClass="form-control readonly-field" placeholder="Last Status" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">LAST TIME</label>
                            <asp:TextBox ID="txtLastTime" runat="server" CssClass="form-control readonly-field" placeholder="Last Time" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                </div>
                
                <!-- Reason & Remarks Section -->
                <div class="form-section">
                    <div class="section-title">
                        <i class="fas fa-list me-2"></i>CURRENT MOVEMENT DETAILS
                    </div>
                    
                    <div class="reason-inner-row">
                        <!-- Left Side: SELECT REASON and REMARKS -->
                        <div class="reason-left-col">
                            <div class="row g-2">
                                <div class="col-12">
                                    <label class="form-label required">SELECT REASON</label>
                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-select reason-dropdown">
                                        <asp:ListItem Text="-- Select Reason --" Value=""></asp:ListItem>
                                        <asp:ListItem Text="NAHA 8" Value="NAHA 8"></asp:ListItem>
                                        <asp:ListItem Text="GANGWAY FREE" Value="GANGWAY FREE"></asp:ListItem>
                                        <asp:ListItem Text="DUTY CHIT" Value="DUTY CHIT"></asp:ListItem>
                                        <asp:ListItem Text="LIBERTY" Value="LIBERTY"></asp:ListItem>
                                        <asp:ListItem Text="PERSONAL STAFF" Value="PERSONAL STAFF"></asp:ListItem>
                                        <asp:ListItem Text="MINUTE SHEET" Value="MINUTE SHEET"></asp:ListItem>
                                        <asp:ListItem Text="DRAFT NOTE" Value="DRAFT NOTE"></asp:ListItem>
                                        <asp:ListItem Text="PROJECT" Value="PROJECT"></asp:ListItem>
                                        <asp:ListItem Text="SHIP AND CRAFT" Value="SHIP AND CRAFT"></asp:ListItem>
                                        <asp:ListItem Text="OTHER BASE" Value="OTHER BASE"></asp:ListItem>
                                        <asp:ListItem Text="OTHER" Value="OTHER"></asp:ListItem>
                                    </asp:DropDownList>

                                    <br /> 
                                    <label class="form-label required">IN / OUT STATUS</label>
                                    <asp:DropDownList ID="ddlInOut" runat="server" CssClass="form-select reason-dropdown">
                                        <asp:ListItem Text="-- Select IN/OUT --" Value=""></asp:ListItem>
                                        <asp:ListItem Text="IN" Value="IN"></asp:ListItem>
                                        <asp:ListItem Text="OUT" Value="OUT"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            
                            <div class="row g-2 mt-2">
                                <div class="col-12">
                                    <label class="form-label">REMARKS</label>
                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter additional remarks here..." Width="306px"></asp:TextBox>
                                </div>
                            </div>
                            
                            <!-- Display who is recording this entry -->
                            <div class="alert alert-secondary mt-2" style="padding: 8px; font-size: 0.75rem;">
                                <i class="fas fa-user-check"></i> <strong>Recording Officer:</strong> 
                                <asp:Label ID="lblRecordedBy" runat="server" Text="Not logged in"></asp:Label>
                            </div>
                        </div>
                        
                        <!-- Right Side: Action Buttons -->
                        <div class="reason-right-col">
                            <div class="action-buttons">
                                <asp:Button ID="btnSubmit" runat="server" Text="SUBMIT" CssClass="btn btn-success btn-action" OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnReset" runat="server" Text="RESET" CssClass="btn btn-secondary btn-action" OnClick="btnReset_Click" CausesValidation="false" />
                                <asp:Button ID="btnClear" runat="server" Text="CLEAR" CssClass="btn btn-danger btn-action" OnClick="btnClear_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            
        </div>
        
        <!-- Back to Home Link -->
        <div class="row mt-2">
            <div class="col-12">
                <hr style="margin: 0.5rem 0;" />
                <a href="Home.aspx" class="text-decoration-none" style="font-size: 0.85rem;">
                    <i class="fas fa-arrow-left me-1"></i> << Back to Home
                </a>
            </div>
        </div>
    </div>
    
    <!-- Font Awesome for icons -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    
    <script>
        // Function to extract NIC number from URL or raw input
        function extractNICNumber(input) {
            if (!input) return "";

            input = input.trim();

            if (input.includes('http://') || input.includes('https://')) {
                var urlParts = input.split(/[\/?]/);
                var lastPart = urlParts[urlParts.length - 1];

                if (lastPart.includes('=')) {
                    var paramParts = lastPart.split('=');
                    lastPart = paramParts[paramParts.length - 1];
                }

                var nicMatch = lastPart.match(/(\d{9}[Vv]|\d{12}|\d{9,12})/);
                if (nicMatch) {
                    return nicMatch[1].toUpperCase();
                }
                return lastPart;
            }

            var directMatch = input.match(/(\d{9}[Vv]|\d{12}|\d{9,12})/);
            if (directMatch) {
                return directMatch[1].toUpperCase();
            }
            return input;
        }

        function highlightSearchBox() {
            var searchBox = document.getElementById('<%= txtSearchNIC.ClientID %>');
            if (searchBox) {
                searchBox.classList.add('barcode-highlight');
                setTimeout(function () {
                    searchBox.classList.remove('barcode-highlight');
                }, 500);
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            var searchBox = document.getElementById('<%= txtSearchNIC.ClientID %>');
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            
            if (searchBox) {
                searchBox.addEventListener('keypress', function(e) {
                    if (e.key === 'Enter') {
                        e.preventDefault();
                        if (btnSearch) btnSearch.click();
                    }
                });
            }
        });
        
        window.addEventListener('load', function() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            if (btnSearch) {
                btnSearch.addEventListener('click', function (e) {
                    var searchBox = document.getElementById('<%= txtSearchNIC.ClientID %>');
                    if (searchBox) {
                        var rawValue = searchBox.value;
                        var nicNumber = extractNICNumber(rawValue);
                        if (nicNumber !== rawValue) {
                            searchBox.value = nicNumber;
                        }
                        highlightSearchBox();
                    }
                });
            }
        });
    </script>
</asp:Content>