<%@ Page Title="SLCG Personnel Registration" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Registration.aspx.cs" Inherits="CG_Dashboard.SLCG_Registration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .container-custom {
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
        }
        .card-header-custom i {
            margin-right: 10px;
        }
        .card-body-custom {
            padding: 25px;
        }
        .form-label-custom {
            font-weight: 600;
            font-size: 0.75rem;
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
            padding: 8px 12px;
            font-size: 13px;
            width: 100%;
        }
        /* Increased height for textarea */
        textarea.form-control-custom {
            resize: vertical;
            min-height: 80px;
            font-family: inherit;
        }
        /* Even larger for address fields */
        .address-textarea {
            min-height: 100px;
            resize: vertical;
        }
        .btn-primary-custom {
            background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%);
            border: none;
            padding: 8px 20px;
            border-radius: 6px;
            color: white;
            cursor: pointer;
        }
        .btn-success-custom {
            background: #28a745;
            border: none;
            padding: 8px 20px;
            border-radius: 6px;
            color: white;
            cursor: pointer;
        }
        .btn-warning-custom {
            background: #ffc107;
            border: none;
            padding: 8px 20px;
            border-radius: 6px;
            color: #000;
            cursor: pointer;
        }
        .btn-danger-custom {
            background: #dc3545;
            border: none;
            padding: 8px 20px;
            border-radius: 6px;
            color: white;
            cursor: pointer;
        }
        .btn-secondary-custom {
            background: #6c757d;
            border: none;
            padding: 8px 20px;
            border-radius: 6px;
            color: white;
            cursor: pointer;
        }
        .search-box {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .table-custom {
            width: 100%;
            border-collapse: collapse;
        }
        .table-custom th {
            background: #0a4b6e;
            color: white;
            padding: 10px;
            text-align: left;
            font-size: 13px;
        }
        .table-custom td {
            padding: 8px;
            border-bottom: 1px solid #e0e0e0;
            font-size: 12px;
        }
        .table-custom tr:hover {
            background-color: #f5f5f5;
        }
        .pagination-ys {
            display: inline-block;
            padding-left: 0;
            margin: 20px 0;
            border-radius: 4px;
        }
        .pagination-ys > li {
            display: inline;
        }
        .pagination-ys > li > a,
        .pagination-ys > li > span {
            position: relative;
            float: left;
            padding: 6px 12px;
            margin-left: -1px;
            line-height: 1.42857143;
            color: #0a4b6e;
            text-decoration: none;
            background-color: #fff;
            border: 1px solid #ddd;
        }
        .pagination-ys > li:first-child > a,
        .pagination-ys > li:first-child > span {
            margin-left: 0;
            border-top-left-radius: 4px;
            border-bottom-left-radius: 4px;
        }
        .pagination-ys > li:last-child > a,
        .pagination-ys > li:last-child > span {
            border-top-right-radius: 4px;
            border-bottom-right-radius: 4px;
        }
        .pagination-ys > .active > a,
        .pagination-ys > .active > span {
            z-index: 3;
            color: #fff;
            background-color: #0a4b6e;
            border-color: #0a4b6e;
        }
        hr {
            margin: 15px 0;
        }
        h5 {
            font-size: 14px;
            font-weight: 600;
            color: #0a4b6e;
        }
        /* Better spacing for rows */
        .row {
            margin-bottom: 5px;
        }
        .mb-2 {
            margin-bottom: 12px !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-custom">
        <div class="container-fluid">
            <div class="row mb-3">
                <div class="col-12">
                    <h2 style="color: #0a4b6e; font-weight: 700; font-size: 20px;">
                        <i class="fas fa-user-plus me-2"></i>SLCG PERSONNEL REGISTRATION
                    </h2>
                    <hr />
                </div>
            </div>

            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </asp:Panel>

            <!-- Search Section -->
            <div class="form-card">
                <div class="card-header-custom">
                    <i class="fas fa-search"></i> Search Personnel
                </div>
                <div class="card-body-custom">
                    <div class="row">
                        <div class="col-md-3">
                            <label class="form-label-custom">Search By</label>
                            <asp:DropDownList ID="ddlSearchType" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="OFFICIAL_NO_Navy">Official Navy No</asp:ListItem>
                                <asp:ListItem Value="NATIONAL_ID">NIC Number</asp:ListItem>
                                <asp:ListItem Value="FULL_NAME">Full Name</asp:ListItem>
                                <asp:ListItem Value="SLCG_ID_TYPE">SLCG Type</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label-custom">Search Value</label>
                            <asp:TextBox ID="txtSearchValue" runat="server" CssClass="form-control-custom" placeholder="Enter search value..."></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label-custom">&nbsp;</label>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn-primary-custom w-100" OnClick="btnSearch_Click" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label-custom">&nbsp;</label>
                            <asp:Button ID="btnRefresh" runat="server" Text="Show All" CssClass="btn-secondary-custom w-100" OnClick="btnRefresh_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Data Grid Section -->
            <div class="form-card">
                <div class="card-header-custom">
                    <i class="fas fa-table"></i> Personnel Records
                </div>
                <div class="card-body-custom">
                    <asp:GridView ID="gvPersonnel" runat="server" AutoGenerateColumns="False" 
                        CssClass="table-custom w-100" DataKeyNames="RowNumber"
                        AllowPaging="True" PageSize="10" OnPageIndexChanging="gvPersonnel_PageIndexChanging"
                        OnSelectedIndexChanged="gvPersonnel_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ID" ItemStyle-Width="40px" />
                            <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="NATIONAL_ID" HeaderText="NIC" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="FULL_NAME" HeaderText="Full Name" ItemStyle-Width="180px" />
                            <asp:BoundField DataField="RANK_RATE" HeaderText="Rank/Rate" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="SLCG_ID_TYPE" HeaderText="SLCG Type" ItemStyle-Width="70px" />
                            <asp:BoundField DataField="OCGN_SLCG_number" HeaderText="SLCG No" ItemStyle-Width="90px" />
                            <asp:BoundField DataField="AVAILABILITY" HeaderText="Status" ItemStyle-Width="70px" />
                            <asp:CommandField ShowSelectButton="True" SelectText="Edit" ButtonType="Link" HeaderText="Action" ItemStyle-Width="60px" />
                        </Columns>
                        <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                        <EmptyDataTemplate>
                            <div class="text-center p-4">No records found.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- Registration Form Section -->
            <div class="form-card" id="formSection" runat="server">
                <div class="card-header-custom">
                    <i class="fas fa-edit"></i> <asp:Label ID="lblFormTitle" runat="server" Text="Register New Personnel" />
                </div>
                <div class="card-body-custom">
                    <asp:HiddenField ID="hfRecordId" runat="server" />
                    
                    <!-- Basic Information -->
                    <div class="row">
                        <div class="col-md-12 mb-2">
                            <h5><i class="fas fa-info-circle"></i> Basic Information</h5>
                            <hr />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-4 mb-2">
                            <label class="form-label-custom required">Official Navy No</label>
                            <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control-custom" placeholder="Enter Official Navy Number"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="form-label-custom required">NIC Number</label>
                            <asp:TextBox ID="txtNIC" runat="server" CssClass="form-control-custom" placeholder="Enter NIC Number"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="form-label-custom required">Full Name</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control-custom" placeholder="Enter Full Name"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Initials</label>
                            <asp:TextBox ID="txtInitials" runat="server" CssClass="form-control-custom" placeholder="e.g., K.M."></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Surname</label>
                            <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control-custom" placeholder="Surname"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom required">SLCG Type</label>
                            <asp:DropDownList ID="ddlSLCGType" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlSLCGType_SelectedIndexChanged">
                                <asp:ListItem Value="">-- Select Type --</asp:ListItem>
                                <asp:ListItem Value="OCGN">OCGN (Officer)</asp:ListItem>
                                <asp:ListItem Value="SCGN">SCGN (Sailor)</asp:ListItem>
                                <asp:ListItem Value="OCGNV">OCGNV (Officer Volunteer)</asp:ListItem>
                                <asp:ListItem Value="SCGNV">SCGNV (Sailor Volunteer)</asp:ListItem>
                                <asp:ListItem Value="OCGNR">OCGNR (Officer Regular)</asp:ListItem>
                                <asp:ListItem Value="SCGNR">SCGNR (Sailor Regular)</asp:ListItem>
                                <asp:ListItem Value="OCGNVR">OCGNVR (Officer Volunteer Reserve)</asp:ListItem>
                                <asp:ListItem Value="SCGNVR">SCGNVR (Sailor Volunteer Reserve)</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom required">SLCG Number</label>
                            <asp:TextBox ID="txtSLCGNo" runat="server" CssClass="form-control-custom" placeholder="SLCG Number"></asp:TextBox>
                        </div>
                    </div>

                    <!-- Service Details -->
                    <div class="row mt-2">
                        <div class="col-md-12 mb-2">
                            <h5><i class="fas fa-anchor"></i> Service Details</h5>
                            <hr />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom required">Rank / Rate</label>
                            <asp:DropDownList ID="ddlRankRate" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Rank/Rate --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Branch</label>
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Branch --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-2">
                            <label class="form-label-custom">Batch</label>
                            <asp:TextBox ID="txtBatch" runat="server" CssClass="form-control-custom" placeholder="Batch"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-2">
                            <label class="form-label-custom">Service Type</label>
                            <asp:DropDownList ID="ddlServiceType" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select --</asp:ListItem>
                                <asp:ListItem Value="RNF">RNF</asp:ListItem>
                                <asp:ListItem Value="VNF">VNF</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-2">
                            <label class="form-label-custom">Availability</label>
                            <asp:DropDownList ID="ddlAvailability" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="ON STATION">ON STATION</asp:ListItem>
                                <asp:ListItem Value="OUT OF STATION">OUT OF STATION</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Base</label>
                            <asp:DropDownList ID="ddlBase" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlBase_SelectedIndexChanged">
                                <asp:ListItem Value="">-- Select Base --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Station</label>
                            <asp:DropDownList ID="ddlStation" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Station --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Date of Enlistment</label>
                            <asp:TextBox ID="txtDateEnlistment" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Date of Join SLCG</label>
                            <asp:TextBox ID="txtDateJoinSLCG" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                    </div>

                    <!-- Personal Information -->
                    <div class="row mt-2">
                        <div class="col-md-12 mb-2">
                            <h5><i class="fas fa-user"></i> Personal Information</h5>
                            <hr />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Gender --</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Date of Birth</label>
                            <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-2">
                            <label class="form-label-custom">Height (Feet)</label>
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control-custom" placeholder="e.g. 5.5"></asp:TextBox>
                        </div>
                        <div class="col-md-2 mb-2">
                            <label class="form-label-custom">Blood Group</label>
                            <asp:DropDownList ID="ddlBloodGroup" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select --</asp:ListItem>
                                <asp:ListItem>A+</asp:ListItem><asp:ListItem>A-</asp:ListItem>
                                <asp:ListItem>B+</asp:ListItem><asp:ListItem>B-</asp:ListItem>
                                <asp:ListItem>O+</asp:ListItem><asp:ListItem>O-</asp:ListItem>
                                <asp:ListItem>AB+</asp:ListItem><asp:ListItem>AB-</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-2">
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
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Race</label>
                            <asp:DropDownList ID="ddlRace" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Race --</asp:ListItem>
                                <asp:ListItem>Sinhalese</asp:ListItem>
                                <asp:ListItem>Tamil</asp:ListItem>
                                <asp:ListItem>Muslim</asp:ListItem>
                                <asp:ListItem>Burger</asp:ListItem>
                                <asp:ListItem>Malay</asp:ListItem>
                                <asp:ListItem>Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Mobile Number</label>
                            <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control-custom" placeholder="Mobile Number"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Telephone</label>
                            <asp:TextBox ID="txtTelephone" runat="server" CssClass="form-control-custom" placeholder="Telephone"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Marital Status</label>
                            <asp:DropDownList ID="ddlMaritalStatus" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select Marital Status --</asp:ListItem>
                                <asp:ListItem>Single</asp:ListItem>
                                <asp:ListItem>Married</asp:ListItem>
                                <asp:ListItem>Divorced</asp:ListItem>
                                <asp:ListItem>Widowed</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Marriage Date</label>
                            <asp:TextBox ID="txtMarriageDate" runat="server" CssClass="form-control-custom" TextMode="Date"></asp:TextBox>
                        </div>
                    </div>

                    <!-- Address Information -->
                    <div class="row mt-2">
                        <div class="col-md-12 mb-2">
                            <h5><i class="fas fa-map-marker-alt"></i> Address Information</h5>
                            <hr />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">Province</label>
                            <asp:DropDownList ID="ddlProvince" runat="server" CssClass="form-select-custom" AutoPostBack="true" OnSelectedIndexChanged="ddlProvince_SelectedIndexChanged">
                                <asp:ListItem Value="">-- Select Province --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">District</label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select-custom">
                                <asp:ListItem Value="">-- Select District --</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">GA Division</label>
                            <asp:TextBox ID="txtGADivision" runat="server" CssClass="form-control-custom" placeholder="GA Division"></asp:TextBox>
                        </div>
                        <div class="col-md-3 mb-2">
                            <label class="form-label-custom">GS Division</label>
                            <asp:TextBox ID="txtGSDivision" runat="server" CssClass="form-control-custom" placeholder="GS Division"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-6 mb-2">
                            <label class="form-label-custom">Permanent Address</label>
                            <asp:TextBox ID="txtPermanentAddress" runat="server" CssClass="form-control-custom address-textarea" TextMode="MultiLine" Rows="4" placeholder="Enter Permanent Address"></asp:TextBox>
                        </div>
                        <div class="col-md-6 mb-2">
                            <label class="form-label-custom">Present Address</label>
                            <asp:TextBox ID="txtPresentAddress" runat="server" CssClass="form-control-custom address-textarea" TextMode="MultiLine" Rows="4" placeholder="Enter Present Address"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-6 mb-2">
                            <label class="form-label-custom">Nearest Police Station</label>
                            <asp:TextBox ID="txtPoliceStation" runat="server" CssClass="form-control-custom" placeholder="Nearest Police Station"></asp:TextBox>
                        </div>
                    </div>

                    <!-- NOK Information -->
                    <div class="row mt-2">
                        <div class="col-md-12 mb-2">
                            <h5><i class="fas fa-users"></i> Next of Kin (NOK) Information</h5>
                            <hr />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-4 mb-2">
                            <label class="form-label-custom">NOK Name</label>
                            <asp:TextBox ID="txtNOKName" runat="server" CssClass="form-control-custom" placeholder="NOK Name"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="form-label-custom">Relationship</label>
                            <asp:TextBox ID="txtNOKRelationship" runat="server" CssClass="form-control-custom" placeholder="Relationship"></asp:TextBox>
                        </div>
                        <div class="col-md-4 mb-2">
                            <label class="form-label-custom">NOK Address</label>
                            <asp:TextBox ID="txtNOKAddress" runat="server" CssClass="form-control-custom address-textarea" TextMode="MultiLine" Rows="3" placeholder="NOK Address"></asp:TextBox>
                        </div>
                    </div>

                    <!-- Action Buttons -->
                    <div class="row mt-3">
                        <div class="col-md-12 text-end">
                            <asp:Button ID="btnInsert" runat="server" Text="Insert Record" CssClass="btn-success-custom" OnClick="btnInsert_Click" />
                            <asp:Button ID="btnUpdate" runat="server" Text="Update Record" CssClass="btn-warning-custom" OnClick="btnUpdate_Click" Visible="false" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete Record" CssClass="btn-danger-custom" OnClick="btnDelete_Click" Visible="false" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear Form" CssClass="btn-secondary-custom" OnClick="btnClear_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>