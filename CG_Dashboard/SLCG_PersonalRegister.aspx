<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_PersonalRegister.aspx.cs" Inherits="CG_Dashboard.SLCG_PersonalRegister" MaintainScrollPositionOnPostBack="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .readonly-field {
            background-color: #f8f9fa;
        }
        .search-card {
            position: sticky;
            top: 20px;
        }
        .person-details-card {
            margin-bottom: 20px;
        }
        .info-label {
            font-weight: bold;
            color: #495057;
        }
        .status-active {
            color: #28a745;
            font-weight: bold;
        }
        .status-inactive {
            color: #dc3545;
            font-weight: bold;
        }
        .status-other {
            color: #ffc107;
            font-weight: bold;
        }
        .service-record-table {
            font-size: 14px;
        }
        .service-record-table th {
            background-color: #343a40;
            color: white;
            position: sticky;
            top: 0;
        }
        .service-card {
            max-height: 400px;
            overflow-y: auto;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
   
<div class="container-fluid mt-3">
    <div class="card shadow-sm">
        <div class="card-header bg-dark text-white text-center">
            <h5 class="mb-0">SLCG Personnel Information Viewer</h5>
        </div>

        <div class="card-body">
            <div class="row">

                <!-- LEFT MAIN FORM - Display Only -->
                <div class="col-lg-8">

                    <!-- BASIC INFO -->
                    <div class="card mb-3 person-details-card">
                        <div class="card-header bg-secondary text-white">
                            Basic Information
                        </div>
                        <div class="card-body row g-3">

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">National ID Number</label>
                                <asp:TextBox ID="txtNIC" runat="server" CssClass="form-control readonly-field" placeholder="Eg: 880000000V / 198800000000" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Official Number</label>
                                <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control readonly-field" placeholder="Eg: NRT 3354" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">SLCG Number</label>
                                <div class="d-flex gap-2">
                                    <asp:TextBox ID="txtSLCGType" runat="server" CssClass="form-control readonly-field" placeholder="Type (OCGN/SCGN)" Width="100px" ReadOnly="true" />
                                    <asp:TextBox ID="txtSLCGNo" runat="server" CssClass="form-control readonly-field" placeholder="Eg: 12345" ReadOnly="true" />
                                </div>
                            </div>

                            <div class="col-md-2 d-flex flex-column">
                                <label class="form-label info-label">Initial</label>
                                <asp:TextBox ID="txtInitial" runat="server" CssClass="form-control readonly-field" placeholder="Eg: J.H.S" ReadOnly="true" />
                            </div>

                            <div class="col-md-5 d-flex flex-column">
                                <label class="form-label info-label">Surname</label>
                                <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control readonly-field" placeholder="Eg: Nilanga" ReadOnly="true" />
                            </div>

                            <div class="col-md-5 d-flex flex-column">
                                <label class="form-label info-label">Full Name</label>
                                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="3" placeholder="Eg: Jxxx Hxxx Sxxx Nilanga" ReadOnly="true" />
                            </div>

                        </div>
                    </div>

                    <!-- SERVICE DETAILS -->
                    <div class="card mb-3 person-details-card">
                        <div class="card-header bg-secondary text-white">
                            Service Details
                        </div>
                        <div class="card-body row g-3">

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Rank / Rate</label>
                                <asp:TextBox ID="txtRank" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Branch</label>
                                <asp:TextBox ID="txtBranch" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Batch</label>
                                <asp:TextBox ID="txtBatch" runat="server" CssClass="form-control readonly-field" placeholder="Eg: 45" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Base</label>
                                <asp:TextBox ID="txtBase" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Present Station</label>
                                <asp:TextBox ID="txtStation" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Service Type</label>
                                <asp:TextBox ID="txtServiceType" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>
                            
                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Date of Enlistment</label>
                                <asp:TextBox ID="txtDateOfEnlistment" runat="server" CssClass="form-control readonly-field" TextMode="Date" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Date of Join SLCG</label>
                                <asp:TextBox ID="txtDateOfJoinSLCG" runat="server" CssClass="form-control readonly-field" TextMode="Date" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Availability Status</label>
                                <asp:Label ID="lblAvailabilityStatus" runat="server" CssClass="form-control readonly-field text-center" style="line-height: 38px;" />
                            </div>

                        </div>
                    </div>

                    <!-- PERSONAL INFO -->
                    <div class="card mb-3 person-details-card">
                        <div class="card-header bg-secondary text-white">
                            Personal Information
                        </div>
                        <div class="card-body row g-3">

                            <div class="col-md-3 d-flex flex-column">
                                <label class="form-label info-label">Gender</label>
                                <asp:TextBox ID="txtGender" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-3 d-flex flex-column">
                                <label class="form-label info-label">Height (Feet)</label>
                                <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control readonly-field" placeholder="Eg: 5.5" ReadOnly="true" />
                            </div>

                            <div class="col-md-3 d-flex flex-column">
                                <label class="form-label info-label">Blood Group</label>
                                <asp:TextBox ID="txtBloodGroup" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-3 d-flex flex-column">
                                <label class="form-label info-label">Date of Birth</label>
                                <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control readonly-field" TextMode="Date" ReadOnly="true" />
                            </div>

                            <div class="col-md-6 d-flex flex-column">
                                <label class="form-label info-label">Telephone Number</label>
                                <asp:TextBox ID="txtTelephone" runat="server" CssClass="form-control readonly-field" placeholder="0112345678" ReadOnly="true" />
                            </div>

                            <div class="col-md-6 d-flex flex-column">
                                <label class="form-label info-label">Mobile Number</label>
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control readonly-field" placeholder="0771234567" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Marital Status</label>
                                <asp:TextBox ID="txtMaritalStatus" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">NOK Name</label>
                                <asp:TextBox ID="txtNOKName" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="2" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">NOK Address</label>
                                <asp:TextBox ID="txtNOKAddress" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="4" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Race</label>
                                <asp:TextBox ID="txtRace" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Religion</label>
                                <asp:TextBox ID="txtReligion" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">Province</label>
                                <asp:TextBox ID="txtProvince" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-4 d-flex flex-column">
                                <label class="form-label info-label">District</label>
                                <asp:TextBox ID="txtDistrict" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-6 d-flex flex-column">
                                <label class="form-label info-label">GA Division</label>
                                <asp:TextBox ID="txtGADivision" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-6 d-flex flex-column">
                                <label class="form-label info-label">GS Division</label>
                                <asp:TextBox ID="txtGSDivision" runat="server" CssClass="form-control readonly-field" ReadOnly="true" />
                            </div>

                            <div class="col-md-6 d-flex flex-column">
                                <label class="form-label info-label">Permanent Address</label>
                                <asp:TextBox ID="txtPermanentAddress" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="2" ReadOnly="true" />
                            </div>

                            <div class="col-md-12 d-flex flex-column">
                                <label class="form-label info-label">Present Address</label>
                                <asp:TextBox ID="txtPresentAddress" runat="server" CssClass="form-control readonly-field" TextMode="MultiLine" Rows="2" ReadOnly="true" />
                            </div>

                        </div>
                    </div>

                    <!-- SERVICE RECORDS SECTION -->
                    <div class="card mb-3 service-card">
                        <div class="card-header bg-secondary text-white">
                            <h6 class="mb-0">Service Records</h6>
                        </div>
                        <div class="card-body p-0">
                            <asp:GridView ID="gvServiceRecords" runat="server" AutoGenerateColumns="False" 
                                CssClass="table table-bordered table-striped service-record-table mb-0"
                                EmptyDataText="No service records found">
                                <Columns>
                                    <asp:BoundField DataField="From_IN_Date" HeaderText="From Date" />
                                    <asp:BoundField DataField="ToDate" HeaderText="To Date" />
                                    <asp:BoundField DataField="DTG" HeaderText="DTG" />
                                    <asp:BoundField DataField="REF_Date" HeaderText="Ref Date" />
                                    <asp:BoundField DataField="BASE" HeaderText="Base" />
                                    <asp:BoundField DataField="Station" HeaderText="Station" />
                                    <asp:BoundField DataField="Appoinment" HeaderText="Appointment" />
                                    <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                </Columns>
                                <HeaderStyle CssClass="bg-dark text-white" />
                                <RowStyle CssClass="small" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="card mb-3 service-card">
                        <div class="card-header bg-secondary text-white">Course Enrollment Findings</div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvCourseFindings" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-bordered table-striped service-record-table mb-0" EmptyDataText="No course enrollment findings found">
                                <Columns>
                                    <asp:BoundField DataField="Course_NAME" HeaderText="Course" HtmlEncode="true" />
                                    <asp:BoundField DataField="Course_Type" HeaderText="Type" HtmlEncode="true" />
                                    <asp:BoundField DataField="Course_Location" HeaderText="Location" HtmlEncode="true" />
                                    <asp:BoundField DataField="Duration_From" HeaderText="From" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:BoundField DataField="Duration_To" HeaderText="To" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:BoundField DataField="Course_Duration_Days" HeaderText="Days" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" HtmlEncode="true" />
                                    <asp:BoundField DataField="Remarks" HeaderText="Findings" HtmlEncode="true" />
                                    <asp:BoundField DataField="Cancel_Reason" HeaderText="Remarks" HtmlEncode="true" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="card mb-3 service-card">
                        <div class="card-header bg-secondary text-white">Conference Enrollment Findings</div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvConferenceFindings" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-bordered table-striped service-record-table mb-0" EmptyDataText="No conference enrollment findings found">
                                <Columns>
                                    <asp:BoundField DataField="Conference_NAME" HeaderText="Conference" HtmlEncode="true" />
                                    <asp:BoundField DataField="Conference_Type" HeaderText="Type" HtmlEncode="true" />
                                    <asp:BoundField DataField="Conference_Location" HeaderText="Location" HtmlEncode="true" />
                                    <asp:BoundField DataField="Duration_From" HeaderText="From" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:BoundField DataField="Duration_To" HeaderText="To" DataFormatString="{0:yyyy-MM-dd}" />
                                    <asp:BoundField DataField="Conference_Duration_Days" HeaderText="Days" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" HtmlEncode="true" />
                                    <asp:BoundField DataField="Remarks" HeaderText="Findings" HtmlEncode="true" />
                                    <asp:BoundField DataField="Cancel_Reason" HeaderText="Remarks" HtmlEncode="true" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                </div>

                <!-- RIGHT PANEL - Search Only -->
                <div class="col-lg-4">

                    <div class="card mb-3 search-card">
                        <div class="card-header bg-info text-white">
                            <h6 class="mb-0">Search Personnel</h6>
                        </div>
                        <div class="card-body">

                            <div class="mb-3">
                                <label class="form-label fw-bold">Search By</label>
                                <asp:DropDownList ID="ddlSearchType" runat="server" AutoPostBack="True" CssClass="form-select" OnSelectedIndexChanged="ddlSearchType_SelectedIndexChanged">
                                    <asp:ListItem Value="">Select Search Type</asp:ListItem>
                                    <asp:ListItem Value="SLCG">By SLCG ID</asp:ListItem>
                                    <asp:ListItem Value="Navy">By Navy ID</asp:ListItem>
                                    <asp:ListItem Value="NIC">By NIC</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            
                            <div class="mb-3" id="divSLCGType" runat="server" visible="false">
                                <label class="form-label fw-bold">SLCG Type</label>
                                <asp:DropDownList ID="ddlSLCGTypeSearch" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">Select SLCG Type</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            
                            <div class="mb-3">
                                <label class="form-label fw-bold">Search Value</label>
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Enter search value" />
                            </div>
                            
                            <div class="d-grid gap-2">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" CssClass="btn btn-secondary" OnClick="btnClearSearch_Click" />
                            </div>
                            
                            <div class="mt-3">
                                <asp:Label ID="lblSearchStatus" runat="server" CssClass="text-muted small" />
                            </div>
                        </div>
                    </div>

                    <div class="card mb-3 text-center">
                        <div class="card-header bg-info text-white">
                            <h6 class="mb-0">Personnel Photo</h6>
                        </div>
                        <div class="card-body">
                            <div class="form-group mb-3">
                                <asp:Image ID="imgPhoto" runat="server" Width="180" Height="220" 
                                    CssClass="img-thumbnail border-primary" ImageUrl="~/Images/default-person.png" 
                                    AlternateText="No Photo Available" />
                            </div>
                            <asp:Label ID="lblPhotoStatus" runat="server" CssClass="text-muted small" Text="No photo available" />
                        </div>
                    </div>

                    <!-- Status Card -->
                    <div class="card">
                        <div class="card-header bg-secondary text-white">
                            <h6 class="mb-0">Record Status</h6>
                        </div>
                        <div class="card-body">
                            <div class="alert alert-info mb-0">
                                <i class="fas fa-info-circle"></i> This is a read-only view. 
                                All fields are for display purposes only.
                            </div>
                        </div>
                    </div>

                </div>

            </div>
        </div>
    </div>
</div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
