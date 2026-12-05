<%@ Page Title="Personnel Details" Language="C#" MasterPageFile="~/Site1.Master" CodeBehind="PersonnelDetails.aspx.cs" Inherits="CG_Dashboard.PersonnelDetails" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .cg-container {
            background: #f4f6f9;
            min-height: 100vh;
            padding: 20px;
        }
        .form-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.08);
            margin-bottom: 25px;
            overflow: hidden;
        }
        .card-header-custom {
            background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%);
            color: white;
            padding: 12px 20px;
            font-size: 1.1rem;
            font-weight: 600;
            border-bottom: 3px solid #ffc107;
        }
        .card-header-custom i {
            margin-right: 10px;
        }
        .card-body-custom {
            padding: 25px;
        }
        .form-label-custom {
            font-weight: 600;
            font-size: 0.8rem;
            margin-bottom: 5px;
            color: #2c3e50;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        .required:after {
            content: " *";
            color: #dc3545;
        }
        .form-control-custom, .form-select-custom {
            border: 1px solid #d1d5db;
            border-radius: 6px;
            padding: 10px 12px;
            font-size: 14px;
            width: 100%;
        }
        .form-control-custom:focus, .form-select-custom:focus {
            border-color: #0a4b6e;
            box-shadow: 0 0 0 0.2rem rgba(10,75,110,0.15);
            outline: none;
        }
        textarea.form-control-custom {
            resize: vertical;
            min-height: 80px;
        }
        .btn-custom-primary {
            background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%);
            border: none;
            padding: 10px 25px;
            border-radius: 6px;
            font-weight: 500;
            color: white;
            cursor: pointer;
        }
        .btn-custom-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(10,75,110,0.3);
            color: white;
        }
        .btn-custom-secondary {
            background: #6c757d;
            border: none;
            padding: 10px 25px;
            border-radius: 6px;
            font-weight: 500;
            color: white;
            cursor: pointer;
        }
        .btn-custom-secondary:hover {
            background: #5a6268;
            color: white;
        }
        .alert-custom {
            border-radius: 8px;
            margin-bottom: 20px;
        }
        hr {
            margin: 20px 0;
        }
        .mb-4 {
            margin-bottom: 20px;
        }
        .search-result-card {
            background: #e8f0fe;
            border-left: 4px solid #28a745;
            padding: 15px;
            border-radius: 8px;
            margin-top: 15px;
        }
        .warning-box {
            background: #fff3cd;
            border-left: 4px solid #ffc107;
            padding: 15px;
            border-radius: 8px;
            margin-top: 15px;
        }
        .review-mode-badge {
            background: #17a2b8;
            color: white;
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 12px;
            display: inline-block;
            margin-bottom: 15px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="cg-container">
        <div class="container-fluid">
            <div class="row mb-4">
                <div class="col-12">
                    <h2 style="color: #0a4b6e; font-weight: 700;">
                        <i class="fas fa-id-card me-2"></i>PERSONAL DETAILS - SRI LANKA COAST GUARD
                    </h2>
                    <hr />
                </div>
            </div>

            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show alert-custom" role="alert">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </asp:Panel>

            <!-- Review Mode Indicator -->
            <asp:Panel ID="pnlReviewModeIndicator" runat="server" Visible="false" CssClass="text-center mb-3">
                <div class="review-mode-badge">
                    <i class="fas fa-eye"></i> REVIEW MODE - You are reviewing a submitted record
                </div>
            </asp:Panel>

            <!-- Certified Officer Search Section (Hidden in Review Mode) -->
            <asp:Panel ID="pnlOfficerSearch" runat="server">
                <div class="form-card">
                    <div class="card-header-custom">
                        <i class="fas fa-user-shield"></i> Certified Officer Selection
                    </div>
                    <div class="card-body-custom">
                        <div class="row">
                            <div class="col-md-12 mb-3">
                                <div class="alert alert-info">
                                    <i class="fas fa-info-circle"></i> Please search and select the certified officer.
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3 mb-3">
                                <label class="form-label-custom required">Search By</label>
                                <asp:DropDownList ID="ddlReviewerSearchType" runat="server" CssClass="form-select-custom">
                                    <asp:ListItem Value="OFFICIAL_NO_Navy">Official Navy No</asp:ListItem>
                                    <asp:ListItem Value="NATIONAL_ID">National ID (NIC)</asp:ListItem>
                                    <asp:ListItem Value="OCGN_SLCG_number">SLCG ID / OCGN Number</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4 mb-3">
                                <label class="form-label-custom required">Enter Search Value</label>
                                <asp:TextBox ID="txtReviewerSearch" runat="server" CssClass="form-control-custom" placeholder="Enter Official No / NIC / SLCG ID"></asp:TextBox>
                            </div>
                            <div class="col-md-2 mb-3">
                                <label class="form-label-custom">&nbsp;</label>
                                <asp:Button ID="btnSearchReviewer" runat="server" Text="Search Officer" CssClass="btn btn-primary w-100" OnClick="btnSearchReviewer_Click" />
                            </div>
                            <div class="col-md-3 mb-3">
                                <label class="form-label-custom">&nbsp;</label>
                                <asp:Button ID="btnClearReviewer" runat="server" Text="Clear Selection" CssClass="btn btn-secondary w-100" OnClick="btnClearReviewer_Click" />
                            </div>
                        </div>
                        
                        <asp:Panel ID="pnlSelectedReviewer" runat="server" Visible="false" CssClass="search-result-card">
                            <div class="row">
                                <div class="col-md-12">
                                    <i class="fas fa-check-circle" style="color: #28a745;"></i> <strong>Certified Officer Selected:</strong>
                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="col-md-4">
                                    <label class="form-label-custom">Full Name:</label>
                                    <asp:Label ID="lblReviewerName" runat="server" CssClass="form-control-custom bg-white d-block p-2" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label-custom">Official No:</label>
                                    <asp:Label ID="lblReviewerOfficialNo" runat="server" CssClass="form-control-custom bg-white d-block p-2"></asp:Label>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label-custom">NIC:</label>
                                    <asp:Label ID="lblReviewerNIC" runat="server" CssClass="form-control-custom bg-white d-block p-2"></asp:Label>
                                </div>
                                <div class="col-md-2">
                                    <label class="form-label-custom">Rank:</label>
                                    <asp:Label ID="lblReviewerRank" runat="server" CssClass="form-control-custom bg-white d-block p-2"></asp:Label>
                                </div>
                            </div>
                            <asp:HiddenField ID="hfReviewerID" runat="server" />
                            <asp:HiddenField ID="hfReviewerNIC" runat="server" />
                            <asp:HiddenField ID="hfReviewerSelected" runat="server" Value="false" />
                        </asp:Panel>
                        
                        <asp:Panel ID="pnlNoReviewer" runat="server" Visible="true" CssClass="warning-box">
                            <i class="fas fa-exclamation-triangle"></i> No certified officer selected. Please search and select a reviewer.
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>

            <!-- Service Details -->
            <div class="form-card">
                <div class="card-header-custom">
                    <i class="fas fa-anchor"></i> Service Details
                </div>
                <div class="card-body-custom">
                    <div class="row">
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom required">Person Type</label>
                            <asp:DropDownList ID="ddlPersonType" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlPersonType_SelectedIndexChanged">
                                <asp:ListItem Value="">-- Select Person Type --</asp:ListItem>
                                <asp:ListItem Value="Officer">Officer</asp:ListItem>
                                <asp:ListItem Value="Sailor">Sailor</asp:ListItem>
                                <asp:ListItem Value="Civil Staff">Civil Staff</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom required">Official No</label>
                            <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control-custom" placeholder="Enter Official Number"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-4">
                            <label class="form-label-custom required">Surname with Initials</label>
                            <asp:TextBox ID="txtSurnameInitials" runat="server" CssClass="form-control-custom" placeholder="e.g., PERERA K.M."></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 mb-4">
                            <label class="form-label-custom required">Full Name</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control-custom" placeholder="Enter Full Name"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom required">Rank / Rate</label>
                            <asp:DropDownList ID="ddlRankRate" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Rank/Rate --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom">Force (RNF/VNF)</label>
                            <asp:DropDownList ID="ddlForce" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Force --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Intake</label>
                            <asp:TextBox ID="txtIntake" runat="server" CssClass="form-control-custom" placeholder="e.g., 2020/01"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-4">
                            <label class="form-label-custom">Branch</label>
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Branch --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom">Specialization</label>
                            <asp:TextBox ID="txtSpecialization" runat="server" CssClass="form-control-custom" placeholder="Enter Specialization"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom required">Date of Enlistment</label>
                            <asp:TextBox ID="txtDateEnlistment" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom required">Date of Joining SLCG</label>
                            <asp:TextBox ID="txtDateJoining" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom">Ship/Establishment</label>
                            <asp:DropDownList ID="ddlShipEstablishment" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlShipEstablishment_SelectedIndexChanged">
                                <asp:ListItem Value="">-- Select Ship/Establishment --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom">Sub Station</label>
                            <asp:DropDownList ID="ddlSubStation" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Sub Station --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Personal Details -->
            <div class="form-card">
                <div class="card-header-custom">
                    <i class="fas fa-user"></i> Personal Details
                </div>
                <div class="card-body-custom">
                    <div class="row">
                        <div class="col-md-3 mb-4">
                            <label class="form-label-custom required">Date of Birth</label>
                            <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom required">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select --</asp:ListItem>
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Religion</label>
                            <asp:DropDownList ID="ddlReligion" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Religion --</asp:ListItem>
                                <asp:ListItem Value="Buddhist">Buddhist</asp:ListItem>
                                <asp:ListItem Value="Hindu">Hindu</asp:ListItem>
                                <asp:ListItem Value="Islam">Islam</asp:ListItem>
                                <asp:ListItem Value="Christian">Christian</asp:ListItem>
                                <asp:ListItem Value="Catholic">Catholic</asp:ListItem>
                                <asp:ListItem Value="Other">Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Race</label>
                            <asp:DropDownList ID="ddlRace" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Race --</asp:ListItem>
                                <asp:ListItem Value="Sinhalese">Sinhalese</asp:ListItem>
                                <asp:ListItem Value="Tamil">Tamil</asp:ListItem>
                                <asp:ListItem Value="Muslim">Muslim</asp:ListItem>
                                <asp:ListItem Value="Burger">Burger</asp:ListItem>
                                <asp:ListItem Value="Malay">Malay</asp:ListItem>
                                <asp:ListItem Value="Other">Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom required">National ID No</label>
                            <asp:TextBox ID="txtNIC" runat="server" CssClass="form-control-custom" placeholder="e.g., 123456789V"></asp:TextBox>
                        </div>
                        <div class="col-md-1 mb-4">
                            <label class="form-label-custom">Height (Feet)</label>
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control-custom" placeholder="e.g., 5.8"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Blood Group</label>
                            <asp:DropDownList ID="ddlBloodGroup" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">--</asp:ListItem>
                                <asp:ListItem>A+</asp:ListItem><asp:ListItem>A-</asp:ListItem>
                                <asp:ListItem>B+</asp:ListItem><asp:ListItem>B-</asp:ListItem>
                                <asp:ListItem>O+</asp:ListItem><asp:ListItem>O-</asp:ListItem>
                                <asp:ListItem>AB+</asp:ListItem><asp:ListItem>AB-</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 mb-4">
                            <label class="form-label-custom">Permanent Address</label>
                            <asp:TextBox ID="txtPermAddress" runat="server" CssClass="form-control-custom" TextMode="MultiLine" Rows="3" placeholder="Enter Permanent Address"></asp:TextBox>
                        </div>
                        <div class="col-12 mb-4">
                            <label class="form-label-custom">Present Address</label>
                            <asp:TextBox ID="txtPresAddress" runat="server" CssClass="form-control-custom" TextMode="MultiLine" Rows="3" placeholder="Enter Present Address"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Province</label>
                            <asp:DropDownList ID="ddlProvince" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlProvince_SelectedIndexChanged">
                                <asp:ListItem Value="">-- Select Province --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">District</label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select District --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Electorate</label>
                            <asp:TextBox ID="txtElectorate" runat="server" CssClass="form-control-custom"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">GA Division</label>
                            <asp:TextBox ID="txtGADivision" runat="server" CssClass="form-control-custom"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">GS Division</label>
                            <asp:TextBox ID="txtGSDivision" runat="server" CssClass="form-control-custom"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-4">
                            <label class="form-label-custom">Nearest Police Station</label>
                            <asp:TextBox ID="txtPoliceStation" runat="server" CssClass="form-control-custom"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Mobile Number</label><asp:TextBox ID="txtMobile" runat="server" CssClass="form-control-custom"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Permanent Phone</label><asp:TextBox ID="txtPermPhone" runat="server" CssClass="form-control-custom"></asp:TextBox></div>
                    </div>
                </div>
            </div>

            <!-- COVID Vaccination -->
            <div class="form-card">
                <div class="card-header-custom">
                    <i class="fas fa-syringe"></i> COVID Vaccination Details
                </div>
                <div class="card-body-custom">
                    <div class="row">
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Vaccine Type</label><asp:TextBox ID="txtVaccineType" runat="server" CssClass="form-control-custom"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom">First Dose Date</label><asp:TextBox ID="txtFirstDose" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Second Dose Date</label><asp:TextBox ID="txtSecondDose" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom">COVID 19 Positive</label><asp:DropDownList ID="ddlCovidPositive" runat="server" CssClass="form-select-custom"><asp:ListItem Value="">-- Select --</asp:ListItem><asp:ListItem>Yes</asp:ListItem><asp:ListItem>No</asp:ListItem></asp:DropDownList></div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Booster Dose 01</label><asp:TextBox ID="txtBooster1" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Booster Dose 02</label><asp:TextBox ID="txtBooster2" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox></div>
                    </div>
                </div>
            </div>

            <!-- NOK Details -->
            <div class="form-card">
                <div class="card-header-custom">
                    <i class="fas fa-users"></i> Details of Next of Kin (NOK)
                </div>
                <div class="card-body-custom">
                    <div class="row">
                        <div class="col-md-3 mb-4"><label class="form-label-custom required">Marital Status</label><asp:DropDownList ID="ddlMaritalStatus" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlMaritalStatus_SelectedIndexChanged"><asp:ListItem Value="">-- Select --</asp:ListItem><asp:ListItem>Single</asp:ListItem><asp:ListItem>Married</asp:ListItem><asp:ListItem>Divorced</asp:ListItem><asp:ListItem>Widowed</asp:ListItem></asp:DropDownList></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom">Date of Marriage</label><asp:TextBox ID="txtMarriageDate" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom required">NOK Name</label><asp:TextBox ID="txtNOKName" runat="server" CssClass="form-control-custom"></asp:TextBox></div>
                        <div class="col-md-3 mb-4"><label class="form-label-custom required">Relationship</label><asp:TextBox ID="txtNOKRelationship" runat="server" CssClass="form-control-custom"></asp:TextBox></div>
                    </div>
                    <div class="row">
                        <div class="col-12 mb-4"><label class="form-label-custom">NOK Address</label><asp:TextBox ID="txtNOKAddress" runat="server" CssClass="form-control-custom" TextMode="MultiLine" Rows="3"></asp:TextBox></div>
                    </div>
                </div>
            </div>

            <!-- Buttons -->
            <div class="form-card">
                <div class="card-body-custom">
                    <div class="row">
                        <div class="col-md-6"><asp:HiddenField ID="hfRecordID" runat="server" /></div>
                        <div class="col-md-6 text-end">
                            <asp:Button ID="btnSave" runat="server" Text="Save Draft" CssClass="btn btn-custom-secondary me-2" OnClick="btnSave_Click" />
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit for Review" CssClass="btn btn-custom-primary me-2" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Review Panel (For Certified Officer) -->
            <asp:Panel ID="pnlReview" runat="server" Visible="false">
                <div class="form-card">
                    <div class="card-header-custom"><i class="fas fa-clipboard-list"></i> Review & Recommendations</div>
                    <div class="card-body-custom">
                        <div class="row">
                            <div class="col-md-12 mb-4">
                                <label class="form-label-custom required">Recommendations / Remarks</label>
                                <asp:TextBox ID="txtRecommendations" runat="server" CssClass="form-control-custom" TextMode="MultiLine" Rows="5" placeholder="Enter your recommendations for this personnel record..."></asp:TextBox>
                            </div>
                        </div>
                        <div class="text-end">
                            <asp:Button ID="btnSubmitReview" runat="server" Text="Submit Review" CssClass="btn btn-success" OnClick="btnSubmitReview_Click" />
                            <asp:Button ID="btnCancelReview" runat="server" Text="Cancel" CssClass="btn btn-secondary ms-2" OnClick="btnClear_Click" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>