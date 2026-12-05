<%@ Page Title="Personal Profile" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="PersonalProfile.aspx.cs" Inherits="CG_Dashboard.PersonalProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .password-section {
            background-color: #f8f9fa;
            border-radius: 10px;
            padding: 20px;
            margin-top: 20px;
        }
        .password-section h5 {
            color: #1a3a5c;
            border-bottom: 2px solid #1a3a5c;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }
        
        /* Uniform Tab Styles */
        .uniform-header {
            background: linear-gradient(135deg, #1a3a5c, #2c5f8a);
            color: white;
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
        }
        .uniform-header h5 {
            margin: 0;
        }
        .add-uniform-section {
            background: #e9ecef;
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            display: none;
        }
        .add-uniform-section h6 {
            color: #1a3a5c;
            font-weight: 600;
        }
        .btn-add-uniform {
            background: #28a745;
            color: white;
            padding: 8px 25px;
            border-radius: 25px;
            font-weight: 600;
            border: none;
        }
        .btn-add-uniform:hover {
            background: #218838;
            color: white;
        }
        .uniform-item {
            background: white;
            border-radius: 8px;
            padding: 12px 15px;
            margin-bottom: 10px;
            border-left: 4px solid #1a3a5c;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
            transition: all 0.3s ease;
        }
        .uniform-item:hover {
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            transform: translateY(-2px);
        }
        .uniform-item .kit-group {
            font-weight: 600;
            color: #1a3a5c;
            font-size: 16px;
        }
        .empty-uniform {
            text-align: center;
            padding: 50px 20px;
            background: #f8f9fa;
            border-radius: 10px;
        }
        .empty-uniform i {
            font-size: 60px;
            color: #6c757d;
            margin-bottom: 20px;
        }
        .size-badge {
            display: inline-block;
            padding: 5px 15px;
            border-radius: 20px;
            font-weight: bold;
        }
        .size-sm { background-color: #28a745; color: white; }
        .size-md { background-color: #ffc107; color: black; }
        .size-lg { background-color: #fd7e14; color: white; }
        .size-xl { background-color: #dc3545; color: white; }
        .size-xxl { background-color: #6c757d; color: white; }
        .status-active { color: #28a745; font-weight: 600; }
        .status-inactive { color: #dc3545; font-weight: 600; }
        .kit-group-badge {
            background: #1a3a5c;
            color: white;
            padding: 2px 12px;
            border-radius: 12px;
            font-size: 12px;
            margin-left: 5px;
        }
        .uniform-actions .btn {
            margin: 0 2px;
        }
        .section-title {
            background-color: #1a3a5c;
            color: white;
            padding: 10px 15px;
            border-radius: 5px;
            margin-top: 20px;
            margin-bottom: 20px;
            font-size: 18px;
            font-weight: bold;
        }
        .sub-section-title {
            background-color: #e9ecef;
            color: #1a3a5c;
            padding: 8px 15px;
            border-radius: 5px;
            margin-top: 15px;
            margin-bottom: 15px;
            font-size: 16px;
            font-weight: bold;
            border-left: 4px solid #1a3a5c;
        }
        .form-label {
            font-weight: 500;
            font-size: 13px;
            margin-bottom: 5px;
            color: #495057;
        }
        .form-control, .form-select {
            font-size: 14px;
        }
        .required:after {
            content: " *";
            color: red;
        }
        .action-buttons {
            position: sticky;
            top: 0;
            background: white;
            z-index: 100;
            padding: 10px 0;
            border-bottom: 1px solid #dee2e6;
            margin-bottom: 20px;
        }
        .bg-light-disabled {
            background-color: #e9ecef !important;
        }
        .nav-tabs .nav-link {
            font-weight: 600;
            color: #495057;
            font-size: 15px;
            padding: 12px 20px;
        }
        .nav-tabs .nav-link.active {
            border-bottom: 3px solid #0d6efd;
            color: #0d6efd;
        }
        .text-danger {
            color: #dc3545 !important;
        }
        .course-verified {
            background-color: #d4edda;
            border: 1px solid #c3e6cb;
            border-radius: 5px;
            padding: 8px 12px;
            color: #155724;
        }
        .course-not-verified {
            background-color: #f8d7da;
            border: 1px solid #f5c6cb;
            border-radius: 5px;
            padding: 8px 12px;
            color: #721c24;
        }
        .priority-badge {
            display: inline-block;
            padding: 2px 10px;
            border-radius: 12px;
            font-size: 12px;
            font-weight: bold;
        }
        .priority-high { background-color: #dc3545; color: white; }
        .priority-medium { background-color: #ffc107; color: black; }
        .priority-low { background-color: #28a745; color: white; }
    </style>
    
    <script type="text/javascript">
        // Function to set the active tab in hidden field before postback
        function setActiveTab(tabId) {
            document.getElementById('<%= hfActiveTab.ClientID %>').value = tabId;
        }

        // Function to show the active tab after postback
        function showActiveTab() {
            var activeTab = document.getElementById('<%= hfActiveTab.ClientID %>').value;
            if (activeTab) {
                var tabElement = document.getElementById(activeTab + '-tab');
                if (tabElement) {
                    var tab = new bootstrap.Tab(tabElement);
                    tab.show();
                }
            }
        }

        // Run on page load
        document.addEventListener('DOMContentLoaded', function () {
            showActiveTab();
        });
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    
    <div class="card shadow-sm">
        <div class="card-header bg-primary text-white">
            <h4 class="mb-0"><i class="fas fa-user-edit me-2"></i>Personal Profile - Sri Lanka Coast Guard</h4>
        </div>
        <div class="card-body">
            
            <!-- Action Buttons -->
            <div class="action-buttons">
                <div class="d-flex justify-content-between align-items-center">
                    <div>
                        <asp:Label ID="lblStatus" runat="server" CssClass="badge bg-secondary" Text="View Mode"></asp:Label>
                    </div>
                    <div>
                        <asp:Button ID="btnEdit" runat="server" Text="Edit Profile" CssClass="btn btn-warning" OnClick="btnEdit_Click" />
                        <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn btn-primary ms-2" OnClick="btnSave_Click" Enabled="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary ms-2" OnClick="btnCancel_Click" Enabled="false" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-info ms-2" OnClick="btnRefresh_Click" />
                    </div>
                </div>
            </div>

            <!-- Tabs Navigation -->
            <ul class="nav nav-tabs mb-4" id="profileTabs" role="tablist">
                <li class="nav-item" role="presentation">
                    <button class="nav-link active" id="personalDetails-tab" data-bs-toggle="tab" data-bs-target="#personalDetails" type="button" role="tab" onclick="setActiveTab('personalDetails')">
                        <i class="fas fa-user me-2"></i>Personal Details
                    </button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="serviceDetails-tab" data-bs-toggle="tab" data-bs-target="#serviceDetails" type="button" role="tab" onclick="setActiveTab('serviceDetails')">
                        <i class="fas fa-anchor me-2"></i>Service Details
                    </button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="uniformDetails-tab" data-bs-toggle="tab" data-bs-target="#uniformDetails" type="button" role="tab" onclick="setActiveTab('uniformDetails')">
                        <i class="fas fa-tshirt me-2"></i>Personal Uniform
                    </button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="loginCredentials-tab" data-bs-toggle="tab" data-bs-target="#loginCredentials" type="button" role="tab" onclick="setActiveTab('loginCredentials')">
                        <i class="fas fa-key me-2"></i>Login Credentials
                    </button>
                </li>
                <li class="nav-item" role="presentation" id="liBarAccountTab" runat="server">
                    <button class="nav-link" id="barAccount-tab" data-bs-toggle="tab" data-bs-target="#barAccount" type="button" role="tab" onclick="setActiveTab('barAccount')">
                        <i class="fas fa-cocktail me-2"></i>Wardroom Bar Account
                    </button>
                </li>
            </ul>

            <!-- Tabs Content -->
            <div class="tab-content" id="profileTabsContent">
                
                <!-- ==================== TAB 1: PERSONAL DETAILS ==================== -->
                <div class="tab-pane fade show active" id="personalDetails" role="tabpanel">
                    
                    <div class="section-title">
                        <i class="fas fa-user me-2"></i>PERSONAL DETAILS
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-3">
                            <label class="form-label required">Date of Birth</label>
                            <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label required">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Religion</label>
                            <asp:DropDownList ID="ddlReligion" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Buddhist</asp:ListItem>
                                <asp:ListItem>Hindu</asp:ListItem>
                                <asp:ListItem>Islam</asp:ListItem>
                                <asp:ListItem>Christian</asp:ListItem>
                                <asp:ListItem>Roman Catholic</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label required">National ID No</label>
                            <asp:TextBox ID="txtNIC" runat="server" CssClass="form-control" placeholder="NIC Number" ReadOnly="true" BackColor="#E9ECEF" />
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">Height (cm)</label>
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control" placeholder="Height in cm" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Blood Group</label>
                            <asp:DropDownList ID="ddlBloodGroup" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>A+</asp:ListItem>
                                <asp:ListItem>A-</asp:ListItem>
                                <asp:ListItem>B+</asp:ListItem>
                                <asp:ListItem>B-</asp:ListItem>
                                <asp:ListItem>O+</asp:ListItem>
                                <asp:ListItem>O-</asp:ListItem>
                                <asp:ListItem>AB+</asp:ListItem>
                                <asp:ListItem>AB-</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Race</label>
                            <asp:DropDownList ID="ddlRace" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Sinhala</asp:ListItem>
                                <asp:ListItem>Tamil</asp:ListItem>
                                <asp:ListItem>Muslim</asp:ListItem>
                                <asp:ListItem>Burgher</asp:ListItem>
                                <asp:ListItem>Malay</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <!-- Address Information -->
                    <div class="sub-section-title mt-3">
                        <i class="fas fa-home me-2"></i>Address Information
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label required">Permanent Address</label>
                            <asp:TextBox ID="txtPermanentAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter permanent address" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Present Address</label>
                            <asp:TextBox ID="txtPresentAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter present address" />
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">Province</label>
                            <asp:DropDownList ID="ddlProvince" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddlProvince_SelectedIndexChanged">
                                <asp:ListItem Value="">Select Province</asp:ListItem>
                                <asp:ListItem>Western</asp:ListItem>
                                <asp:ListItem>Central</asp:ListItem>
                                <asp:ListItem>Southern</asp:ListItem>
                                <asp:ListItem>Northern</asp:ListItem>
                                <asp:ListItem>Eastern</asp:ListItem>
                                <asp:ListItem>North Western</asp:ListItem>
                                <asp:ListItem>North Central</asp:ListItem>
                                <asp:ListItem>Uva</asp:ListItem>
                                <asp:ListItem>Sabaragamuwa</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">District</label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select District</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Electorate</label>
                            <asp:TextBox ID="txtElectorate" runat="server" CssClass="form-control" placeholder="Electorate" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">GA Division</label>
                            <asp:TextBox ID="txtGADivision" runat="server" CssClass="form-control" placeholder="GA Division" />
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">GS Division</label>
                            <asp:TextBox ID="txtGSDivision" runat="server" CssClass="form-control" placeholder="GS Division" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Nearest Police Station</label>
                            <asp:TextBox ID="txtNearestPolice" runat="server" CssClass="form-control" placeholder="Nearest Police Station" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label required">Mobile Number</label>
                            <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" placeholder="Mobile Number" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Permanent Telephone</label>
                            <asp:TextBox ID="txtPermanentTelephone" runat="server" CssClass="form-control" placeholder="Telephone Number" />
                        </div>
                    </div>

                    <!-- COVID Vaccination Details -->
                    <div class="sub-section-title mt-3">
                        <i class="fas fa-syringe me-2"></i>COVID Vaccination Details
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Type of Vaccine</label>
                            <asp:DropDownList ID="ddlVaccineType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select Vaccine</asp:ListItem>
                                <asp:ListItem>AstraZeneca (Covishield)</asp:ListItem>
                                <asp:ListItem>Sinopharm</asp:ListItem>
                                <asp:ListItem>Pfizer</asp:ListItem>
                                <asp:ListItem>Moderna</asp:ListItem>
                                <asp:ListItem>Sputnik V</asp:ListItem>
                                <asp:ListItem>Johnson & Johnson</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label">First Dose Date</label>
                            <asp:TextBox ID="txtFirstDose" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-2">
                            <label class="form-label">Second Dose Date</label>
                            <asp:TextBox ID="txtSecondDose" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-2">
                            <label class="form-label">Booster Dose Date</label>
                            <asp:TextBox ID="txtBoosterDose" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-2">
                            <label class="form-label">COVID 19 Positive</label>
                            <asp:DropDownList ID="ddlCovidPositive" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem>No</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <!-- Details of NOK -->
                    <div class="sub-section-title mt-3">
                        <i class="fas fa-users me-2"></i>Details of Next of Kin (NOK)
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-3">
                            <label class="form-label">Marital Status</label>
                            <asp:DropDownList ID="ddlMaritalStatus" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddlMaritalStatus_SelectedIndexChanged">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Single</asp:ListItem>
                                <asp:ListItem>Married</asp:ListItem>
                                <asp:ListItem>Divorced</asp:ListItem>
                                <asp:ListItem>Widowed</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Date of Marriage</label>
                            <asp:TextBox ID="txtMarriageDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">NOK Name</label>
                            <asp:TextBox ID="txtNOKName" runat="server" CssClass="form-control" placeholder="Next of Kin Full Name" />
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label">Relationship</label>
                            <asp:DropDownList ID="ddlRelationship" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select Relationship</asp:ListItem>
                                <asp:ListItem>Spouse</asp:ListItem>
                                <asp:ListItem>Father</asp:ListItem>
                                <asp:ListItem>Mother</asp:ListItem>
                                <asp:ListItem>Son</asp:ListItem>
                                <asp:ListItem>Daughter</asp:ListItem>
                                <asp:ListItem>Brother</asp:ListItem>
                                <asp:ListItem>Sister</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-9">
                            <label class="form-label">NOK Address</label>
                            <asp:TextBox ID="txtNOKAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Next of Kin Address" />
                        </div>
                    </div>
                </div>

                <!-- ==================== TAB 2: SERVICE DETAILS ==================== -->
                <div class="tab-pane fade" id="serviceDetails" role="tabpanel">
                    
                    <div class="section-title">
                        <i class="fas fa-id-card me-2"></i>SERVICE DETAILS
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label required">Official No</label>
                            <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control" placeholder="Official Number" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">SLCG Official Number</label>
                            <asp:TextBox ID="txtSLCGOfficialNo" runat="server" CssClass="form-control" placeholder="SLCG Official Number" />
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label required">Surname with Initials</label>
                            <asp:TextBox ID="txtNameInitials" runat="server" CssClass="form-control" placeholder="E.g., J.M.R. Perera" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label required">Full Name</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Full Name as per NIC" />
                        </div>
                        
                        <div class="col-md-3">
                            <label class="form-label required">Rank / Rate</label>
                            <asp:DropDownList ID="ddlRank" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select Rank</asp:ListItem>
                                <asp:ListItem>Admiral</asp:ListItem>
                                <asp:ListItem>Vice Admiral</asp:ListItem>
                                <asp:ListItem>Rear Admiral</asp:ListItem>
                                <asp:ListItem>Commodore</asp:ListItem>
                                <asp:ListItem>Captain</asp:ListItem>
                                <asp:ListItem>Commander</asp:ListItem>
                                <asp:ListItem>Lieutenant Commander</asp:ListItem>
                                <asp:ListItem>Lieutenant</asp:ListItem>
                                <asp:ListItem>Sub Lieutenant</asp:ListItem>
                                <asp:ListItem>Acting Sub Lieutenant</asp:ListItem>
                                <asp:ListItem>Midshipman</asp:ListItem>
                                <asp:ListItem>Warrant Officer</asp:ListItem>
                                <asp:ListItem>Chief Petty Officer</asp:ListItem>
                                <asp:ListItem>Petty Officer</asp:ListItem>
                                <asp:ListItem>Leading Rate</asp:ListItem>
                                <asp:ListItem>Able Rate</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Force (RNF/VNF)</label>
                            <asp:DropDownList ID="ddlForce" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>RNF - Regular Navy Force</asp:ListItem>
                                <asp:ListItem>VNF - Volunteer Naval Force</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Intake</label>
                            <asp:TextBox ID="txtIntake" runat="server" CssClass="form-control" placeholder="E.g., 01/2020" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Branch</label>
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">Select Branch</asp:ListItem>
                                <asp:ListItem>Executive</asp:ListItem>
                                <asp:ListItem>Engineering</asp:ListItem>
                                <asp:ListItem>Electrical</asp:ListItem>
                                <asp:ListItem>Logistics</asp:ListItem>
                                <asp:ListItem>Medical</asp:ListItem>
                                <asp:ListItem>Dental</asp:ListItem>
                                <asp:ListItem>Legal</asp:ListItem>
                                <asp:ListItem>Naval Police</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label">Specialization</label>
                            <asp:TextBox ID="txtSpecialization" runat="server" CssClass="form-control" placeholder="Specialization" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label required">Date of Enlistment</label>
                            <asp:TextBox ID="txtDateOfEnlistment" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label required">Date of Joining SLCG</label>
                            <asp:TextBox ID="txtDateOfJoining" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Ship / Establishment</label>
                            <asp:TextBox ID="txtShipEstablishment" runat="server" CssClass="form-control" placeholder="Ship or Establishment name" />
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label">Sub Station (If applicable)</label>
                            <asp:TextBox ID="txtSubStation" runat="server" CssClass="form-control" placeholder="Sub Station" />
                        </div>
                    </div>
                </div>

                <!-- ==================== TAB 3: PERSONAL UNIFORM ==================== -->
                <div class="tab-pane fade" id="uniformDetails" role="tabpanel">
                    
                    <div class="uniform-header">
                        <div class="d-flex justify-content-between align-items-center">
                            <h5><i class="fas fa-tshirt me-2"></i>My Uniform Sizes</h5>
                            <div>
                                <a href="Uniform_Handover.aspx" class="btn btn-light">Uniform Handover / Return</a>
                                <asp:Button ID="btnAddUniform" runat="server" Text="+ Add Uniform" CssClass="btn btn-light" OnClick="btnAddUniform_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Add Uniform Section -->
                    <div class="add-uniform-section" id="addUniformPanel" runat="server">
                        <div class="row">
                            <div class="col-md-12 mb-3">
                                <h6><i class="fas fa-plus-circle me-2"></i>Add New Uniform Size</h6>
                                <small class="text-muted">Note: You can only have one size per Kit Group.</small>
                            </div>
                            <div class="col-md-5">
                                <label class="form-label">Kit Group <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlKitGroup" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddlKitGroup_SelectedIndexChanged">
                                    <asp:ListItem Value="">Select Kit Group</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-5">
                                <label class="form-label">Kit Size <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlKitSize" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">Select Size</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-2 d-flex align-items-end">
                                <asp:Button ID="btnSaveUniform" runat="server" Text="Save" CssClass="btn btn-success btn-add-uniform w-100" OnClick="btnSaveUniform_Click" />
                            </div>
                            
                            <!-- Course Selection Section (Shows when Priority < 5) -->
                            <div class="col-md-12 mt-3" id="courseSelectionPanel" runat="server" style="display:none;">
                                <div class="alert alert-warning">
                                    <i class="fas fa-exclamation-triangle me-2"></i>
                                    <strong>Priority Alert:</strong> This Kit Group requires course verification. Please select your completed course.
                                </div>
                                <div class="row">
                                    <div class="col-md-8">
                                        <label class="form-label">Select Course <span class="text-danger">*</span></label>
                                        <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select">
                                            <asp:ListItem Value="">Select Course</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4 d-flex align-items-end">
                                        <asp:Button ID="btnVerifyCourse" runat="server" Text="Verify Course" CssClass="btn btn-info w-100" OnClick="btnVerifyCourse_Click" />
                                    </div>
                                </div>
                                <div class="mt-2">
                                    <asp:Label ID="lblCourseStatus" runat="server" CssClass="text-muted"></asp:Label>
                                </div>
                            </div>
                            
                            <div class="col-md-12 mt-2">
                                <asp:Button ID="btnCancelUniform" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelUniform_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Personal Uniform List -->
                    <div class="row mt-3">
                        <div class="col-md-12">
                            <asp:Repeater ID="rptUniforms" runat="server" OnItemCommand="rptUniforms_ItemCommand">
                                <HeaderTemplate>
                                    <div class="row">
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div class="col-md-6 col-lg-4">
                                        <div class="uniform-item">
                                            <div class="d-flex justify-content-between align-items-start">
                                                <div>
                                                    <div class="kit-group">
                                                        <i class="fas fa-tshirt me-2"></i>
                                                        <%# Eval("KitGroup") %>
                                                        <span class="kit-group-badge"><%# Eval("Gender") %></span>
                                                        <span class="priority-badge priority-<%# GetPriorityClass(Eval("Priority")) %>">
                                                            Priority: <%# Eval("Priority") %>
                                                        </span>
                                                    </div>
                                                    <div class="mt-2">
                                                        <span class="size-badge size-<%# GetSizeClass(Eval("KitSize").ToString()) %>">
                                                            <strong>Size:</strong> <%# Eval("KitSize") %>
                                                        </span>
                                                    </div>
                                                    <div class="mt-1 text-muted small">
                                                        <span class="status-<%# Eval("Status").ToString().ToLower() %>">
                                                            <i class="fas fa-circle me-1" style="font-size: 8px;"></i>
                                                            <%# Eval("Status") %>
                                                        </span>
                                                        <%# !string.IsNullOrEmpty(Eval("CourseVerified").ToString()) && Eval("CourseVerified").ToString() == "True" ? " | <span class='text-success'><i class='fas fa-check-circle'></i> Course Verified</span>" : "" %>
                                                    </div>
                                                    <div class="mt-1 small text-muted">
                                                        <i class="far fa-calendar-alt me-1"></i>
                                                        Added: <%# Convert.ToDateTime(Eval("Created_Date")).ToString("dd MMM yyyy") %>
                                                    </div>
                                                </div>
                                                <div class="uniform-actions">
                                                    <asp:LinkButton ID="btnDeleteUniform" runat="server" 
                                                        CommandName="DeleteUniform" 
                                                        CommandArgument='<%# Eval("ID") %>' 
                                                        CssClass="btn btn-sm btn-outline-danger"
                                                        OnClientClick="return confirm('Are you sure you want to remove this uniform size?');"
                                                        ToolTip="Delete">
                                                        <i class="fas fa-trash-alt"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                                <AlternatingItemTemplate>
                                    <div class="col-md-6 col-lg-4">
                                        <div class="uniform-item" style="background: #f5f8fa;">
                                            <div class="d-flex justify-content-between align-items-start">
                                                <div>
                                                    <div class="kit-group">
                                                        <i class="fas fa-tshirt me-2"></i>
                                                        <%# Eval("KitGroup") %>
                                                        <span class="kit-group-badge"><%# Eval("Gender") %></span>
                                                        <span class="priority-badge priority-<%# GetPriorityClass(Eval("Priority")) %>">
                                                            Priority: <%# Eval("Priority") %>
                                                        </span>
                                                    </div>
                                                    <div class="mt-2">
                                                        <span class="size-badge size-<%# GetSizeClass(Eval("KitSize").ToString()) %>">
                                                            <strong>Size:</strong> <%# Eval("KitSize") %>
                                                        </span>
                                                    </div>
                                                    <div class="mt-1 text-muted small">
                                                        <span class="status-<%# Eval("Status").ToString().ToLower() %>">
                                                            <i class="fas fa-circle me-1" style="font-size: 8px;"></i>
                                                            <%# Eval("Status") %>
                                                        </span>
                                                        <%# !string.IsNullOrEmpty(Eval("CourseVerified").ToString()) && Eval("CourseVerified").ToString() == "True" ? " | <span class='text-success'><i class='fas fa-check-circle'></i> Course Verified</span>" : "" %>
                                                    </div>
                                                    <div class="mt-1 small text-muted">
                                                        <i class="far fa-calendar-alt me-1"></i>
                                                        Added: <%# Convert.ToDateTime(Eval("Created_Date")).ToString("dd MMM yyyy") %>
                                                    </div>
                                                </div>
                                                <div class="uniform-actions">
                                                    <asp:LinkButton ID="LinkButton1" runat="server" 
                                                        CommandName="DeleteUniform" 
                                                        CommandArgument='<%# Eval("ID") %>' 
                                                        CssClass="btn btn-sm btn-outline-danger"
                                                        OnClientClick="return confirm('Are you sure you want to remove this uniform size?');"
                                                        ToolTip="Delete">
                                                        <i class="fas fa-trash-alt"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </AlternatingItemTemplate>
                                <FooterTemplate>
                                    </div>
                                </FooterTemplate>
                            </asp:Repeater>

                            <!-- Empty State -->
                            <asp:Panel ID="pnlEmptyUniform" runat="server" Visible="false" CssClass="empty-uniform">
                                <i class="fas fa-tshirt"></i>
                                <h5 class="text-muted">No Uniform Sizes Added</h5>
                                <p class="text-muted">Click the "Add Uniform" button to add your uniform sizes.</p>
                            </asp:Panel>
                        </div>
                    </div>

                    <!-- Hidden Fields -->
                    <asp:HiddenField ID="hfEditUniformID" runat="server" Value="0" />
                    <asp:HiddenField ID="hfActiveTab" runat="server" Value="personalDetails" />
                    <asp:HiddenField ID="hfSelectedPriority" runat="server" Value="0" />
                    <asp:HiddenField ID="hfCourseVerified" runat="server" Value="false" />
                </div>

                <!-- ==================== TAB 4: LOGIN CREDENTIALS ==================== -->
                <div class="tab-pane fade" id="loginCredentials" role="tabpanel">
                    
                    <div class="section-title">
                        <i class="fas fa-lock me-2"></i>LOGIN CREDENTIALS
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-12">
                            <div class="alert alert-info">
                                <i class="fas fa-info-circle me-2"></i>
                                Use this form to change your username and password.
                            </div>
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label">Current Username</label>
                            <asp:TextBox ID="txtCurrentUsername" runat="server" CssClass="form-control bg-light" ReadOnly="true" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">New Username</label>
                            <asp:TextBox ID="txtNewUsername" runat="server" CssClass="form-control" placeholder="Enter new username" />
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label">Current Password</label>
                            <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter current password" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">New Password</label>
                            <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter new password" />
                        </div>
                        
                        <div class="col-md-6">
                            <label class="form-label">Confirm New Password</label>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm new password" />
                        </div>
                        
                        <div class="col-md-12 mt-3">
                            <asp:Button ID="btnUpdateCredentials" runat="server" Text="Update Credentials" CssClass="btn btn-primary" OnClick="btnUpdateCredentials_Click" />
                            <asp:Button ID="btnClearCredentials" runat="server" Text="Clear" CssClass="btn btn-secondary ms-2" OnClick="btnClearCredentials_Click" />
                        </div>
                    </div>
                </div>

                <!-- ==================== TAB 5: WARDROOM BAR ACCOUNT ==================== -->
                <div class="tab-pane fade" id="barAccount" role="tabpanel">
                    <div class="section-title">
                        <i class="fas fa-cocktail me-2"></i>WARDROOM BAR ACCOUNT STATEMENT
                    </div>

                    <div id="pnlBarAccountNotEligible" runat="server" visible="false" class="alert alert-info">
                        <i class="fas fa-info-circle me-2"></i>
                        Wardroom Bar individual accounts are maintained exclusively for Officers and Senior Sailors of Sri Lanka Coast Guard.
                    </div>

                    <div id="pnlBarAccountEligible" runat="server">
                        <div class="d-flex justify-content-between align-items-center mb-3 p-2 bg-light rounded border">
                            <div>
                                <span class="badge bg-primary px-3 py-2 fs-6">
                                    <i class="fas fa-wine-glass-alt me-1"></i>
                                    <asp:Label ID="lblBarSystemType" runat="server" Text="Officers' Wardroom Bar"></asp:Label>
                                </span>
                            </div>
                            <small class="text-muted">Account transactions consolidated across all Coast Guard stations</small>
                        </div>

                        <!-- 5 SUMMARY KPI CARDS -->
                        <div class="row g-3 mb-4">
                            <div class="col-md-2">
                                <div class="card bg-light border-primary p-2 text-center h-100">
                                    <small class="text-secondary fw-bold" style="font-size:10px;">CURRENT MONTH CONSUMPTION</small>
                                    <h5 class="text-primary mb-0 fw-bold mt-1">Rs. <asp:Label ID="lblBarCurrMonthCons" runat="server" Text="0.00"></asp:Label></h5>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="card bg-light border-secondary p-2 text-center h-100">
                                    <small class="text-secondary fw-bold" style="font-size:10px;">PREVIOUS OUTSTANDING</small>
                                    <h5 class="text-secondary mb-0 fw-bold mt-1">Rs. <asp:Label ID="lblBarPrevOutstanding" runat="server" Text="0.00"></asp:Label></h5>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="card bg-light border-success p-2 text-center h-100">
                                    <small class="text-secondary fw-bold" style="font-size:10px;">DIRECT PAYMENTS PAID</small>
                                    <h5 class="text-success mb-0 fw-bold mt-1">Rs. <asp:Label ID="lblBarDirectPaid" runat="server" Text="0.00"></asp:Label></h5>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card bg-light border-info p-2 text-center h-100">
                                    <small class="text-secondary fw-bold" style="font-size:10px;">CONFIRMED SALARY DEDUCTION</small>
                                    <h5 class="text-info mb-0 fw-bold mt-1">Rs. <asp:Label ID="lblBarSalaryDeduct" runat="server" Text="0.00"></asp:Label></h5>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card bg-light border-danger p-2 text-center h-100">
                                    <small class="text-secondary fw-bold" style="font-size:10px;">PENDING RECOVERY BALANCE</small>
                                    <h5 class="text-danger mb-0 fw-bold mt-1">Rs. <asp:Label ID="lblBarPendingBalance" runat="server" Text="0.00"></asp:Label></h5>
                                </div>
                            </div>
                        </div>

                        <!-- 6. ACCOUNT STATEMENT PERIOD FILTERING (MONTH / YEAR / ALL) -->
                        <div class="card shadow-sm border-primary mb-3">
                            <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                                <strong class="fs-6"><i class="fas fa-filter me-1"></i> Account Statement Period Filter</strong>
                                <span class="badge bg-light text-primary">Cross-Station Individual Consumption</span>
                            </div>
                            <div class="card-body bg-light py-3">
                                <div class="row g-2 align-items-end">
                                    <div class="col-md-3">
                                        <label class="form-label fw-bold small text-secondary mb-1">Select Year:</label>
                                        <asp:DropDownList ID="ddlStatementYear" runat="server" CssClass="form-select form-select-sm fw-bold">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-3">
                                        <label class="form-label fw-bold small text-secondary mb-1">Select Month:</label>
                                        <asp:DropDownList ID="ddlStatementMonth" runat="server" CssClass="form-select form-select-sm fw-bold">
                                            <asp:ListItem Value="0">All Months (Entire Year)</asp:ListItem>
                                            <asp:ListItem Value="1">January</asp:ListItem>
                                            <asp:ListItem Value="2">February</asp:ListItem>
                                            <asp:ListItem Value="3">March</asp:ListItem>
                                            <asp:ListItem Value="4">April</asp:ListItem>
                                            <asp:ListItem Value="5">May</asp:ListItem>
                                            <asp:ListItem Value="6">June</asp:ListItem>
                                            <asp:ListItem Value="7">July</asp:ListItem>
                                            <asp:ListItem Value="8">August</asp:ListItem>
                                            <asp:ListItem Value="9">September</asp:ListItem>
                                            <asp:ListItem Value="10">October</asp:ListItem>
                                            <asp:ListItem Value="11">November</asp:ListItem>
                                            <asp:ListItem Value="12">December</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-6 d-flex flex-wrap gap-2">
                                        <asp:Button ID="btnFilterStatement" runat="server" Text="Filter Statement" CssClass="btn btn-primary btn-sm fw-bold px-3" OnClick="btnFilterStatement_Click" />
                                        <asp:Button ID="btnResetStatementFilter" runat="server" Text="Current Month" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnResetStatementFilter_Click" />
                                        <asp:Button ID="btnViewAllStatements" runat="server" Text="View All History" CssClass="btn btn-outline-dark btn-sm" OnClick="btnViewAllStatements_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- 7. STATEMENT PERIOD & MONTHLY TOTAL SUMMARY BANNER -->
                        <div class="card shadow-sm border-info mb-3">
                            <div class="card-body py-2 px-3 bg-white d-flex flex-wrap justify-content-between align-items-center">
                                <div>
                                    <small class="text-muted text-uppercase fw-bold" style="font-size:11px;">Active Statement Period:</small>
                                    <h6 class="mb-0 text-dark fw-bold mt-1">
                                        <i class="fas fa-calendar-alt text-primary me-1"></i>
                                        <asp:Label ID="lblActiveStatementPeriod" runat="server" Text="Current Month"></asp:Label>
                                    </h6>
                                </div>
                                <div class="d-flex align-items-center gap-4">
                                    <div>
                                        <small class="text-muted text-uppercase fw-bold" style="font-size:11px;">Total Transactions:</small>
                                        <div class="fw-bold text-dark fs-6 text-end">
                                            <asp:Label ID="lblStatementTxCount" runat="server" Text="0"></asp:Label> Bills
                                        </div>
                                    </div>
                                    <div class="border-start ps-3">
                                        <small class="text-muted text-uppercase fw-bold" style="font-size:11px;">Period Total Consumption:</small>
                                        <div class="fw-bold text-primary fs-5 text-end">
                                            Rs. <asp:Label ID="lblStatementMonthlyTotal" runat="server" Text="0.00"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="border-start ps-3" id="divStatementPeriodStatus" runat="server">
                                        <small class="text-muted text-uppercase fw-bold" style="font-size:11px;">Settlement Status:</small>
                                        <div class="text-end">
                                            <asp:Label ID="lblStatementBillStatus" runat="server" CssClass="badge bg-secondary" Text="In Progress"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- NO TRANSACTIONS AVAILABLE ALERT -->
                        <asp:Panel ID="pnlNoStatementTransactions" runat="server" Visible="false" CssClass="alert alert-warning text-center py-4 my-3 border border-warning shadow-sm">
                            <i class="fas fa-info-circle fa-2x text-warning mb-2 d-block"></i>
                            <h6 class="fw-bold text-dark mb-1">No Transactions Available for This Period</h6>
                            <p class="text-muted mb-0">No bar consumption items or bills were recorded for your account in the selected statement period.</p>
                        </asp:Panel>

                        <!-- 8. ITEMIZED CONSUMPTION STATEMENT DETAILS TABLE -->
                        <div class="card shadow-sm border-dark mb-4" id="pnlItemizedStatementTable" runat="server">
                            <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                                <strong class="fs-6"><i class="fas fa-receipt me-1"></i> Itemized Consumption Statement Details</strong>
                                <small class="text-white-50">Detailed breakdown of individual items purchased</small>
                            </div>
                            <div class="card-body p-0">
                                <div class="table-responsive">
                                    <asp:GridView ID="gvProfileItemizedStatement" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0" GridLines="None">
                                        <Columns>
                                            <asp:BoundField DataField="SaleDate" HeaderText="Date & Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                            <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-primary" ItemStyle-CssClass="fw-bold text-primary" />
                                            <asp:BoundField DataField="StationName" HeaderText="Station" HeaderStyle-CssClass="bg-light" />
                                            <asp:BoundField DataField="ItemName" HeaderText="Description / Item Purchased" HeaderStyle-CssClass="bg-light" ItemStyle-CssClass="fw-bold text-dark" />
                                            <asp:TemplateField HeaderText="Quantity" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <%# Eval("Quantity") %> <span class="badge bg-light text-dark border"><%# Eval("ServingUnit") %></span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end" />
                                            <asp:BoundField DataField="SubTotal" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold text-success" />
                                            <asp:BoundField DataField="BillTotal" HeaderText="Bill Total (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end text-muted" ItemStyle-CssClass="text-end text-muted" />
                                            <asp:TemplateField HeaderText="Payment Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <span class='<%# GetPaymentStatusBadge(Eval("PaymentStatus").ToString()) %>'>
                                                        <%# Eval("PaymentStatus") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="text-center py-3 text-muted">No itemized consumption records found for this period.</div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <!-- MONTHLY BILLS TABLE -->
                        <div class="card shadow-sm border-secondary mb-4">
                            <div class="card-header bg-secondary text-white py-2">
                                <strong class="fs-6"><i class="fas fa-file-invoice-dollar me-1"></i> Monthly Bills & Settlement Schedule</strong>
                            </div>
                            <div class="card-body p-0">
                                <asp:GridView ID="gvProfileBarBills" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="BillingMonthYear" HeaderText="Billing Month" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center fw-bold" />
                                        <asp:BoundField DataField="PreviousOutstanding" HeaderText="Prev Outstanding (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-muted" />
                                        <asp:BoundField DataField="CurrentConsumption" HeaderText="Consumption (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold" />
                                        <asp:BoundField DataField="ConsolidatedTotal" HeaderText="Consolidated Total (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-primary" />
                                        <asp:BoundField DataField="DirectPaidAmount" HeaderText="Direct Paid (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-success" />
                                        <asp:BoundField DataField="ConfirmedSalaryDeduction" HeaderText="Salary Deducted (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end text-info" />
                                        <asp:BoundField DataField="PendingRecoveryBalance" HeaderText="Pending Balance (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end" ItemStyle-CssClass="text-end fw-bold text-danger" />
                                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <span class='<%# GetBillBadge(Eval("BillStatus").ToString()) %>'>
                                                    <%# Eval("BillStatus") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-3 text-muted">No monthly billing records found.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>

                        <!-- RECENT CONSUMPTION TICKETS TABLE -->
                        <div class="card shadow-sm border-dark">
                            <div class="card-header bg-dark text-white py-2">
                                <strong class="fs-6"><i class="fas fa-receipt me-1"></i> Recent Consumption Tickets (Cross-Station)</strong>
                            </div>
                            <div class="card-body p-0">
                                <asp:GridView ID="gvProfileRecentConsumption" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light fw-bold text-primary" />
                                        <asp:BoundField DataField="SaleDate" HeaderText="Date & Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                        <asp:BoundField DataField="StationName" HeaderText="Consumption Station" HeaderStyle-CssClass="bg-light" />
                                        <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-end fw-bold" ItemStyle-CssClass="text-end fw-bold" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-3 text-muted">No recent bar consumption tickets found.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>
