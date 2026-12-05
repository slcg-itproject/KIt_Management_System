<%@ Page Title="CG Identity Card Form" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IdentityCardForm.aspx.cs" Inherits="CG_Dashboard.IdentityCardForm" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-section {
            background: #f8f9fa;
            padding: 20px;
            margin-bottom: 20px;
            border-radius: 5px;
            border: 1px solid #dee2e6;
        }
        .section-header {
            background: #0a4b6e;
            color: white;
            padding: 10px 15px;
            margin-bottom: 15px;
            border-radius: 3px;
            font-weight: bold;
        }
        .section-header i {
            margin-right: 10px;
        }
        .search-section {
            background: #e8f0fe;
            padding: 15px;
            border-radius: 5px;
            border: 1px solid #b8d4f0;
            margin-bottom: 20px;
        }
        .search-section h5 {
            color: #0a4b6e;
            margin-bottom: 15px;
        }
        .search-result-container {
            max-height: 300px;
            overflow-y: auto;
            border: 1px solid #dee2e6;
            border-radius: 3px;
            background: white;
            margin-top: 10px;
        }
        .search-result-container table {
            margin-bottom: 0;
        }
        .search-result-container table tr:hover {
            background-color: #f0f8ff;
            cursor: pointer;
        }
        .status-badge {
            padding: 5px 10px;
            border-radius: 20px;
            font-weight: bold;
            font-size: 12px;
        }
        .status-draft { background: #6c757d; color: white; }
        .status-divisional { background: #0a4b6e; color: white; }
        .status-commanding { background: #ffc107; color: black; }
        .status-director { background: #17a2b8; color: white; }
        .status-approved { background: #28a745; color: white; }
        .status-rejected { background: #dc3545; color: white; }
        .page-header {
            color: #0a4b6e;
            font-weight: 700;
        }
        .form-label {
            font-weight: 600;
            font-size: 14px;
        }
        .required-field::after {
            content: " *";
            color: red;
        }
        .photo-container {
            border: 2px solid #dee2e6;
            border-radius: 5px;
            padding: 10px;
            text-align: center;
            background: white;
            min-height: 200px;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .photo-container img {
            max-width: 100%;
            max-height: 200px;
            border-radius: 3px;
        }
        .photo-placeholder {
            color: #999;
            font-size: 14px;
        }
        .photo-placeholder i {
            font-size: 48px;
            display: block;
            margin-bottom: 10px;
        }
        .co-photo-container {
            width: 60px;
            height: 60px;
            border: 2px solid #28a745;
            border-radius: 5px;
            overflow: hidden;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #f8f9fa;
        }
        .co-photo-container img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        .co-photo-placeholder {
            font-size: 30px;
            color: #999;
        }
        .highlight-row {
            background-color: #fff3cd !important;
        }
        .selected-co-box {
            background: #d4edda;
            border: 2px solid #28a745;
            border-radius: 8px;
            padding: 15px;
            margin-top: 10px;
        }
        .modal-dialog {
            max-width: 900px;
        }
        .modal-body {
            max-height: 500px;
            overflow-y: auto;
        }
        .modal-header {
            background: #0a4b6e;
            color: white;
        }
        .modal-header .btn-close {
            color: white;
            opacity: 1;
        }
        .disabled-section {
            opacity: 0.6;
            pointer-events: none;
        }
        .authorized-section {
            opacity: 1;
            pointer-events: all;
        }
        .warning-box {
            background: #fff3cd;
            border: 1px solid #ffc107;
            border-radius: 5px;
            padding: 10px 15px;
            margin: 10px 0;
        }
        .btn-select-co {
            cursor: pointer;
        }
        .btn-select-co:hover {
            background-color: #28a745;
            color: white;
        }
        .modal.fade {
            opacity: 1;
        }
        .modal.in {
            display: block;
        }
        .modal-backdrop {
            position: fixed;
            top: 0;
            right: 0;
            bottom: 0;
            left: 0;
            z-index: 1040;
            background-color: #000;
            opacity: 0.5;
        }
        .success-message {
            animation: fadeInOut 3s ease-in-out;
        }
        @keyframes fadeInOut {
            0% { opacity: 0; transform: translateY(-20px); }
            20% { opacity: 1; transform: translateY(0); }
            80% { opacity: 1; transform: translateY(0); }
            100% { opacity: 0; transform: translateY(-20px); }
        }

        /* Progress Tracker Styles */
        .progress-tracker {
            padding: 10px 0;
        }
        .progress-steps {
            display: flex;
            justify-content: space-between;
            align-items: center;
            list-style: none;
            padding: 0;
            margin: 0;
            position: relative;
        }
        .progress-steps::before {
            content: '';
            position: absolute;
            top: 30px;
            left: 0;
            right: 0;
            height: 3px;
            background: #dee2e6;
            z-index: 0;
        }
        .progress-steps .step {
            display: flex;
            flex-direction: column;
            align-items: center;
            position: relative;
            z-index: 1;
            flex: 1;
        }
        .progress-steps .step .step-icon {
            width: 50px;
            height: 50px;
            border-radius: 50%;
            background: #dee2e6;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #6c757d;
            font-size: 20px;
            border: 3px solid #dee2e6;
            transition: all 0.3s ease;
            margin-bottom: 8px;
        }
        .progress-steps .step.active .step-icon {
            background: #0a4b6e;
            color: white;
            border-color: #0a4b6e;
            box-shadow: 0 0 0 5px rgba(10, 75, 110, 0.2);
        }
        .progress-steps .step.completed .step-icon {
            background: #28a745;
            color: white;
            border-color: #28a745;
        }
        .progress-steps .step.rejected .step-icon {
            background: #dc3545;
            color: white;
            border-color: #dc3545;
        }
        .progress-steps .step .step-label {
            font-size: 12px;
            font-weight: 600;
            color: #6c757d;
            text-align: center;
        }
        .progress-steps .step.active .step-label {
            color: #0a4b6e;
        }
        .progress-steps .step.completed .step-label {
            color: #28a745;
        }
        .progress-steps .step.rejected .step-label {
            color: #dc3545;
        }
        .progress-steps .step .step-status {
            font-size: 10px;
            padding: 2px 8px;
            border-radius: 10px;
            margin-top: 4px;
        }
        .progress-steps .step .step-status.pending {
            background: #ffc107;
            color: #000;
        }
        .progress-steps .step .step-status.completed {
            background: #28a745;
            color: white;
        }
        .progress-steps .step .step-status.rejected {
            background: #dc3545;
            color: white;
        }
        .progress-steps .step .step-status.in-progress {
            background: #0a4b6e;
            color: white;
        }
        .progress-steps .step .step-status.waiting {
            background: #17a2b8;
            color: white;
        }
        .progress-line {
            position: absolute;
            top: 30px;
            left: 0;
            height: 3px;
            background: #28a745;
            z-index: 0;
            transition: width 0.5s ease;
        }
        .progress-steps .step .step-date {
            font-size: 10px;
            color: #999;
            margin-top: 2px;
        }
        @media (max-width: 768px) {
            .progress-steps {
                flex-wrap: wrap;
                gap: 10px;
            }
            .progress-steps .step {
                flex: 0 0 33%;
            }
            .progress-steps::before {
                display: none;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <h3 class="page-header">
                    <i class="fas fa-id-card"></i> CG Identity Card Form
                    <asp:Label ID="lblStatus" runat="server" CssClass="status-badge float-end mt-1"></asp:Label>
                </h3>
                <hr />
            </div>
        </div>

        <asp:HiddenField ID="hdnFormID" runat="server" Value="0" />
        <asp:HiddenField ID="hdnMSG_RefID" runat="server" />
        <asp:HiddenField ID="hdnCurrentStage" runat="server" />
        <asp:HiddenField ID="hdnCOSelected" runat="server" />
        <asp:HiddenField ID="hdnInboxRecordID" runat="server" />
        <asp:HiddenField ID="hdnPersonNIC" runat="server" />
        <asp:HiddenField ID="hdnModalOpen" runat="server" Value="false" />
        <asp:HiddenField ID="hdnCurrentUserNIC" runat="server" />
        <asp:HiddenField ID="hdnSelectedPersonNIC" runat="server" />

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- SEARCH SECTION - Search Personnel with Progress Tracker -->
        <div class="search-section" id="divSearchPerson" runat="server">
            <div class="row">
                <div class="col-12">
                    <h5><i class="fas fa-search"></i> Search Personnel</h5>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <div class="input-group">
                        <asp:TextBox ID="txtSearchPerson" runat="server" CssClass="form-control" 
                            placeholder="Search by Official No, National ID or SLCG ID (e.g. OCGN0771)..." />
                        <asp:Button ID="btnSearchPerson" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearchPerson_Click" />
                    </div>
                </div>
                <div class="col-md-8">
                    <asp:Label ID="lblSearchStatus" runat="server" CssClass="text-muted" />
                </div>
            </div>
            
            <!-- Progress Tracker -->
            <div class="row mt-3" id="divProgressTracker" runat="server" style="display:none;">
                <div class="col-12">
                    <div class="card">
                        <div class="card-header bg-primary text-white">
                            <i class="fas fa-tasks"></i> Application Progress
                            <span class="float-end">
                                <asp:Label ID="lblProgressRef" runat="server" CssClass="badge bg-light text-dark" />
                            </span>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="progress-tracker">
                                        <ul class="progress-steps">
                                            <li class="step" id="stepDraft" runat="server">
                                                <div class="step-icon"><i class="fas fa-file-alt"></i></div>
                                                <div class="step-label">Draft</div>
                                                <div class="step-status" id="stepDraftStatus" runat="server">Pending</div>
                                            </li>
                                            <li class="step" id="stepDivisional" runat="server">
                                                <div class="step-icon"><i class="fas fa-user-edit"></i></div>
                                                <div class="step-label">Divisional Officer</div>
                                                <div class="step-status" id="stepDivisionalStatus" runat="server">Pending</div>
                                            </li>
                                            <li class="step" id="stepCommanding" runat="server">
                                                <div class="step-icon"><i class="fas fa-user-check"></i></div>
                                                <div class="step-label">Commanding Officer</div>
                                                <div class="step-status" id="stepCommandingStatus" runat="server">Pending</div>
                                            </li>
                                            <li class="step" id="stepDirector" runat="server">
                                                <div class="step-icon"><i class="fas fa-check-circle"></i></div>
                                                <div class="step-label">Director</div>
                                                <div class="step-status" id="stepDirectorStatus" runat="server">Pending</div>
                                            </li>
                                            <li class="step" id="stepCompleted" runat="server">
                                                <div class="step-icon"><i class="fas fa-flag-checkered"></i></div>
                                                <div class="step-label">Completed</div>
                                                <div class="step-status" id="stepCompletedStatus" runat="server">Pending</div>
                                            </li>
                                        </ul>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="col-md-6">
                                    <div class="alert alert-info" id="divProgressInfo" runat="server">
                                        <i class="fas fa-info-circle"></i> 
                                        <asp:Label ID="lblProgressInfo" runat="server" Text="No active application found for this personnel." />
                                    </div>
                                </div>
                                <div class="col-md-6 text-end">
                                    <asp:HyperLink ID="lnkViewExisting" runat="server" CssClass="btn btn-primary btn-sm" Visible="false">
                                        <i class="fas fa-eye"></i> View Existing Application
                                    </asp:HyperLink>
                                    <asp:Button ID="btnNewApplication" runat="server" Text="New Application" CssClass="btn btn-success btn-sm" OnClick="btnNewApplication_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="row mt-2" id="divPersonResults" runat="server" style="display:none;">
                <div class="col-12">
                    <div class="search-result-container">
                        <asp:GridView ID="gvPersonSearch" runat="server" CssClass="table table-bordered table-hover" 
                            AutoGenerateColumns="false" OnRowCommand="gvPersonSearch_RowCommand" DataKeyNames="NATIONAL_ID">
                            <Columns>
                                <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" />
                                <asp:BoundField DataField="NATIONAL_ID" HeaderText="National ID" />
                                <asp:BoundField DataField="SLCG_ID_TYPE" HeaderText="ID Type" />
                                <asp:BoundField DataField="OCGN_SLCG_number" HeaderText="SLCG ID" />
                                <asp:BoundField DataField="FULL_NAME" HeaderText="Full Name" />
                                <asp:BoundField DataField="RANK_RATE" HeaderText="Rank/Rate" />
                                <asp:BoundField DataField="BASE" HeaderText="Base" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectPerson" 
                                            CommandArgument='<%# Container.DataItemIndex %>' 
                                            CssClass="btn btn-sm btn-success" Text="Load Data" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center p-3">No personnel found matching your search</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- SECTION A - Divisional Officer -->
        <div class="form-section">
            <div class="section-header">
                <i class="fas fa-user-edit"></i> SECTION A - Divisional Officer
            </div>
            
            <div class="row">
                <div class="col-md-8">
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">1. Surname Full:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">2. Other Names:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtOtherNames" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">3. Rank / Rate:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtRankRate" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">4. Official Number:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtOfficialNumber" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">5. Height:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">6. Colour of eyes:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:DropDownList ID="ddlColorEyes" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Select" Value="" />
                                <asp:ListItem Text="Brown" Value="Brown" />
                                <asp:ListItem Text="Blue" Value="Blue" />
                                <asp:ListItem Text="Hazel" Value="Hazel" />
                                <asp:ListItem Text="Amber" Value="Amber" />
                                <asp:ListItem Text="Gray" Value="Gray" />
                                <asp:ListItem Text="Green" Value="Green" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">7. Colour of hair:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:DropDownList ID="ddlColorHair" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Select" Value="" />
                                <asp:ListItem Text="Black" Value="Black" />
                                <asp:ListItem Text="Brown" Value="Brown" />
                                <asp:ListItem Text="White" Value="White" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">8. Date of Birth:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtDateOfBirth" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">9. Naval Identity Card No:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtNavalID" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">10. Blood Group:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:DropDownList ID="ddlBloodGroup" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Select" Value="" />
                                <asp:ListItem Text="A+" Value="A+" />
                                <asp:ListItem Text="A-" Value="A-" />
                                <asp:ListItem Text="B+" Value="B+" />
                                <asp:ListItem Text="B-" Value="B-" />
                                <asp:ListItem Text="AB+" Value="AB+" />
                                <asp:ListItem Text="AB-" Value="AB-" />
                                <asp:ListItem Text="O+" Value="O+" />
                                <asp:ListItem Text="O-" Value="O-" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">11. Identification Mark:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtIdentificationMark" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">12. National ID Card No:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">13. Old ID Card No:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtOldID" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="photo-container">
                        <asp:Image ID="imgPersonPhoto" runat="server" CssClass="img-fluid" Visible="false" />
                        <div id="divPhotoPlaceholder" runat="server" class="photo-placeholder">
                            <i class="fas fa-user-circle"></i>
                            <span>No Photo Available</span>
                        </div>
                    </div>
                    <div class="mt-2 text-center">
                        <small class="text-muted">Personnel Photo</small>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-6">
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">14. Reason for Applying:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlReason_SelectedIndexChanged">
                                <asp:ListItem Text="Select Reason" Value="" />
                                <asp:ListItem Text="First Issue" Value="First Issue" />
                                <asp:ListItem Text="Renewal" Value="Renewal" />
                                <asp:ListItem Text="Lost" Value="Lost" />
                                <asp:ListItem Text="Damaged" Value="Damaged" />
                                <asp:ListItem Text="Change of Appearance" Value="Change of Appearance" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-3" id="divReasonPayment" runat="server" style="display:none;">
                        <div class="col-md-4">
                            <label class="form-label required-field">15. Reason for Payment:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtReasonPayment" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                        </div>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">16. Recommendations on issue:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:DropDownList ID="ddlRecommendationIssue" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Select" Value="" />
                                <asp:ListItem Text="Free of charge" Value="Free of charge" />
                                <asp:ListItem Text="Payment" Value="Payment" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">Ship / Establishment:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtShipEstablishment" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <label class="form-label">Date:</label>
                        </div>
                        <div class="col-md-8">
                            <asp:TextBox ID="txtDivisionalDate" runat="server" CssClass="form-control" 
                                TextMode="Date" Enabled="false" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12 text-center">
                    <asp:Button ID="btnSaveDraft" runat="server" Text="Save Draft" CssClass="btn btn-info" OnClick="btnSaveDraft_Click" />
                    <asp:Button ID="btnSelectCO" runat="server" Text="Select Commanding Officer" CssClass="btn btn-warning" OnClientClick="openCOModal(); return false;" />
                    <asp:Button ID="btnSendToCO" runat="server" Text="Send to Commanding Officer" CssClass="btn btn-primary" OnClick="btnSendToCO_Click" />
                </div>
            </div>
        </div>

        <!-- SECTION B - Commanding Officer -->
        <div class="form-section" id="sectionB" runat="server" visible="false">
            <div class="section-header">
                <i class="fas fa-user-check"></i> SECTION B - Commanding Officer / Officer in Command
            </div>

            <!-- Authorization Status Message -->
            <div class="row" id="divAuthStatus" runat="server">
                <div class="col-12">
                    <asp:Label ID="lblAuthStatus" runat="server" CssClass="alert alert-info d-block" Visible="false" />
                </div>
            </div>

            <!-- Selected Commanding Officer Display -->
            <div class="row" id="divSelectedCO" runat="server">
                <div class="col-md-12">
                    <div class="selected-co-box" id="divSelectedCOBox" runat="server">
                        <div class="row">
                            <div class="col-md-1 text-center">
                                <div class="co-photo-container">
                                    <asp:Image ID="imgCOPhoto" runat="server" CssClass="img-fluid" Visible="false" />
                                    <div id="divCOPhotoPlaceholder" runat="server" class="co-photo-placeholder">
                                        <i class="fas fa-user-circle"></i>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-11">
                                <h5 class="mb-1 text-success">
                                    <i class="fas fa-check-circle"></i> Selected Commanding Officer
                                    <asp:Button ID="btnChangeCO" runat="server" Text="Change" CssClass="btn btn-sm btn-outline-warning float-end" OnClientClick="openCOModal(); return false;" Visible="false" />
                                </h5>
                                <asp:Label ID="lblSelectedCO" runat="server" CssClass="fw-bold" />
                                <br />
                                <small class="text-muted">
                                    <asp:Label ID="lblCODetails" runat="server" />
                                </small>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Recommendation Section -->
            <div class="row mt-3" id="divRecommendationSection" runat="server">
                <div class="col-12">
                    <div class="form-group">
                        <label class="form-label">Recommendation:</label>
                        <asp:DropDownList ID="ddlCORecommendation" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Select Recommendation" Value="" />
                            <asp:ListItem Text="Recommended" Value="Recommended" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                        </asp:DropDownList>
                    </div>
                </div>
            </div>

            <div class="row mt-3" id="divCommentsSection" runat="server">
                <div class="col-md-6">
                    <div class="form-group">
                        <label class="form-label">Comments / Remarks:</label>
                        <asp:TextBox ID="txtCOComments" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="form-group">
                        <label class="form-label">Date:</label>
                        <asp:TextBox ID="txtCODate" runat="server" CssClass="form-control" 
                            TextMode="Date" Enabled="false" />
                    </div>
                </div>
            </div>

            <div class="row mt-3">
                <div class="col-12 text-center">
                    <asp:Button ID="btnCORecommend" runat="server" Text="Submit Recommendation" CssClass="btn btn-warning btn-lg" OnClick="btnCORecommend_Click" />
                </div>
            </div>
        </div>

        <!-- Form Actions -->
        <div class="row mt-4">
            <div class="col-12 text-center">
                <asp:Button ID="btnBack" runat="server" Text="Back to Inbox" CssClass="btn btn-secondary" OnClick="btnBack_Click" />
                <asp:Button ID="btnPrint" runat="server" Text="Print Form" CssClass="btn btn-outline-info" OnClientClick="window.print(); return false;" Visible="false" />
            </div>
        </div>
    </div>

    <!-- Modal Popup for Commanding Officer Selection -->
    <div class="modal fade" id="coModal" tabindex="-1" role="dialog" aria-labelledby="coModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="coModalLabel">
                        <i class="fas fa-user-check"></i> Select Commanding Officer
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeCOModal();"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-3">
                        <div class="col-md-12">
                            <div class="input-group">
                                <asp:TextBox ID="txtModalSearchCO" runat="server" CssClass="form-control" 
                                    placeholder="Search by Official No, National ID or SLCG ID (e.g. OCGN0771)..." />
                                <asp:Button ID="btnModalSearchCO" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnModalSearchCO_Click" />
                            </div>
                            <asp:Label ID="lblModalSearchStatus" runat="server" CssClass="text-muted mt-2" />
                        </div>
                    </div>
                    <div class="row" id="divModalCOResults" runat="server" style="display:none;">
                        <div class="col-12">
                            <div class="search-result-container">
                                <asp:GridView ID="gvModalCOSearch" runat="server" CssClass="table table-bordered table-hover" 
                                    AutoGenerateColumns="false" OnRowCommand="gvModalCOSearch_RowCommand" DataKeyNames="NATIONAL_ID">
                                    <Columns>
                                        <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" />
                                        <asp:BoundField DataField="NATIONAL_ID" HeaderText="National ID" />
                                        <asp:BoundField DataField="SLCG_ID_TYPE" HeaderText="ID Type" />
                                        <asp:BoundField DataField="OCGN_SLCG_number" HeaderText="SLCG ID" />
                                        <asp:BoundField DataField="FULL_NAME" HeaderText="Full Name" />
                                        <asp:BoundField DataField="RANK_RATE" HeaderText="Rank/Rate" />
                                        <asp:BoundField DataField="Station" HeaderText="Station" />
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkSelectCO" runat="server" CommandName="SelectCOModal" 
                                                    CommandArgument='<%# Container.DataItemIndex %>' 
                                                    CssClass="btn btn-sm btn-success" Text="Select" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center p-3">No officers found matching your search</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal" onclick="closeCOModal();">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- JavaScript to handle modal -->
    <script type="text/javascript">
        function openCOModal() {
            $('#coModal').modal('show');
            return false;
        }

        function closeCOModal() {
            $('#coModal').modal('hide');
            return false;
        }

        $(document).ready(function() {
            var modalOpen = document.getElementById('<%= hdnModalOpen.ClientID %>').value;
            if (modalOpen === 'true') {
                $('#coModal').modal('show');
            }
        });

        $(document).on('click', '.modal-content', function (e) {
            e.stopPropagation();
        });
    </script>
</asp:Content>