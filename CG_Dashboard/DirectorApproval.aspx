<%@ Page Title="Director Approval - Pending Applications" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DirectorApproval.aspx.cs" Inherits="CG_Dashboard.DirectorApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-header {
            color: #0a4b6e;
            font-weight: 700;
            padding: 15px 0;
        }
        .inbox-container {
            background: #f4f6f9;
            min-height: 100vh;
            padding: 20px;
        }
        .inbox-card {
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
        .table-custom {
            width: 100%;
            border-collapse: collapse;
        }
        .table-custom th {
            background: #0a4b6e;
            color: white;
            padding: 12px;
            text-align: left;
        }
        .table-custom td {
            padding: 10px;
            border-bottom: 1px solid #e0e0e0;
        }
        .table-custom tr:hover {
            background-color: #f5f5f5;
        }
        .badge-pending {
            background: #ffc107;
            color: #000;
            padding: 3px 8px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: bold;
        }
        .badge-recommended {
            background: #17a2b8;
            color: white;
            padding: 3px 8px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: bold;
        }
        .empty-state {
            text-align: center;
            padding: 50px;
            color: #999;
        }
        .action-link {
            color: #0a4b6e;
            text-decoration: none;
            font-weight: bold;
            padding: 5px 10px;
            background: #e8f0fe;
            border-radius: 4px;
            display: inline-block;
        }
        .action-link:hover {
            text-decoration: none;
            background: #0a4b6e;
            color: white;
        }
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
        .form-label {
            font-weight: 600;
            font-size: 14px;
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
            flex-direction: column;
        }
        .photo-container img {
            max-width: 100%;
            max-height: 200px;
            border-radius: 3px;
        }
        .photo-container .photo-placeholder {
            color: #999;
            font-size: 14px;
        }
        .photo-container .photo-placeholder i {
            font-size: 48px;
            display: block;
            margin-bottom: 10px;
        }
        .photo-upload {
            margin-top: 5px;
        }
        .photo-upload .btn {
            font-size: 12px;
            padding: 3px 10px;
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
        .selected-co-box {
            background: #d4edda;
            border: 2px solid #28a745;
            border-radius: 8px;
            padding: 15px;
            margin-top: 10px;
        }
        .readonly-field {
            background-color: #e9ecef;
            cursor: not-allowed;
        }
        .disabled-section {
            opacity: 0.8;
            pointer-events: none;
        }
        .recommendation-box {
            background: #fff3cd;
            border-left: 4px solid #ffc107;
            padding: 10px 15px;
            margin: 10px 0;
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
        .qr-container {
            text-align: center;
            padding: 10px;
            background: white;
            border: 1px solid #dee2e6;
            border-radius: 5px;
        }
        .qr-container img {
            max-width: 150px;
        }
        .signature-container {
            border: 1px solid #dee2e6;
            border-radius: 5px;
            padding: 10px;
            min-height: 100px;
            max-height: 150px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: white;
        }
        .signature-container img {
            max-width: 100%;
            max-height: 130px;
        }
        .signature-placeholder {
            color: #999;
            font-size: 14px;
            text-align: center;
        }
        .signature-placeholder i {
            font-size: 36px;
            display: block;
            margin-bottom: 5px;
        }
        .signature-preview {
            margin-top: 5px;
        }
        .signature-preview img {
            max-width: 100%;
            max-height: 100px;
            border: 1px solid #ddd;
            border-radius: 3px;
            padding: 2px;
        }
        .file-input-wrapper {
            position: relative;
        }
        .file-input-wrapper input[type="file"] {
            display: block;
            width: 100%;
            padding: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="inbox-container">
        <div class="container-fluid">
            <!-- Pending Applications List -->
            <div class="row mb-4" id="divListView" runat="server">
                <div class="col-12">
                    <h2 class="page-header">
                        <i class="fas fa-clock"></i> Director Approval - Pending Applications
                    </h2>
                    <hr />
                </div>
            </div>

            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </asp:Panel>

            <!-- Pending Applications Grid -->
            <div class="inbox-card" id="divGrid" runat="server">
                <div class="card-header-custom">
                    <i class="fas fa-tasks"></i> Pending Director Approvals
                </div>
                <div class="card-body-custom">
                    <asp:GridView ID="gvPendingApprovals" runat="server" AutoGenerateColumns="False" 
                        CellPadding="3" BackColor="White" BorderColor="#dddddd" BorderStyle="Solid" 
                        BorderWidth="1px" ForeColor="#333333" GridLines="Vertical" Width="100%" 
                        CssClass="table-custom" OnRowCommand="gvPendingApprovals_RowCommand">
                        <AlternatingRowStyle BackColor="#F8F9FA" />
                        <Columns>
                            <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="MSG_RefID" HeaderText="Reference ID" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="NationalIdentityCardNo" HeaderText="National ID" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="Surname" HeaderText="Surname" ItemStyle-Width="150px" />
                            <asp:BoundField DataField="OtherNames" HeaderText="Other Names" ItemStyle-Width="150px" />
                            <asp:BoundField DataField="RankRate" HeaderText="Rank/Rate" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="OfficialNumber" HeaderText="Official No" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="CommandingOfficerStatus" HeaderText="CO Status" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="CommandingOfficerDate" HeaderText="CO Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="120px" />
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkReview" runat="server" Text="Review" 
                                        CssClass="action-link" CommandName="Review" 
                                        CommandArgument='<%# Eval("ID") + "|" + Eval("MSG_RefID") %>'></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <HeaderStyle BackColor="#0a4b6e" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#808080" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#383838" />
                        <EmptyDataTemplate>
                            <div class="empty-state">
                                <i class="fas fa-check-circle fa-3x mb-3" style="color: #28a745;"></i>
                                <h4>No pending approvals</h4>
                                <p>All applications have been reviewed. Check back later for new submissions.</p>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- Application Details View -->
            <div id="divApplicationView" runat="server" visible="false">
                <div class="row mb-3">
                    <div class="col-12">
                        <asp:Button ID="btnBackToList" runat="server" Text="← Back to List" CssClass="btn btn-secondary" OnClick="btnBackToList_Click" />
                        <span class="ms-3">
                            <asp:Label ID="lblApplicationStatus" runat="server" CssClass="status-badge" />
                        </span>
                    </div>
                </div>

                <asp:HiddenField ID="hdnFormID" runat="server" Value="0" />
                <asp:HiddenField ID="hdnMSG_RefID" runat="server" />
                <asp:HiddenField ID="hdnPersonNIC" runat="server" />

                <!-- SECTION A - Divisional Officer (Read Only) -->
                <div class="form-section">
                    <div class="section-header">
                        <i class="fas fa-user-edit"></i> SECTION A - Divisional Officer (Read Only)
                    </div>
                    
                    <div class="row">
                        <div class="col-md-8">
                            <!-- Existing fields -->
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">1. Surname Full:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">2. Other Names:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtOtherNames" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">3. Rank / Rate:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtRankRate" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">4. Official Number:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtOfficialNumber" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">5. Height:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">6. Colour of eyes:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtColorEyes" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">7. Colour of hair:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtColorHair" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">8. Date of Birth:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtDateOfBirth" runat="server" CssClass="form-control readonly-field" Enabled="false" TextMode="Date" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">9. Naval Identity Card No:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtNavalID" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">10. Blood Group:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtBloodGroup" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">11. Identification Mark:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtIdentificationMark" runat="server" CssClass="form-control readonly-field" Enabled="false" TextMode="MultiLine" Rows="2" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">12. National ID Card No:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">13. Old ID Card No:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtOldID" runat="server" CssClass="form-control readonly-field" Enabled="false" />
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
                                    <asp:TextBox ID="txtReason" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">15. Reason for Payment:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtReasonPayment" runat="server" CssClass="form-control readonly-field" Enabled="false" TextMode="MultiLine" Rows="2" />
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">16. Recommendations on issue:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtRecommendationIssue" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">Ship / Establishment:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtShipEstablishment" runat="server" CssClass="form-control readonly-field" Enabled="false" />
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">
                                    <label class="form-label">Date:</label>
                                </div>
                                <div class="col-md-8">
                                    <asp:TextBox ID="txtDivisionalDate" runat="server" CssClass="form-control readonly-field" Enabled="false" TextMode="Date" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- SECTION B - Commanding Officer (Read Only) -->
                <div class="form-section">
                    <div class="section-header">
                        <i class="fas fa-user-check"></i> SECTION B - Commanding Officer / Officer in Command (Read Only)
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="selected-co-box">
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
                                            <i class="fas fa-check-circle"></i> Commanding Officer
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

                    <div class="row mt-3">
                        <div class="col-12">
                            <div class="recommendation-box">
                                <strong><i class="fas fa-comment"></i> Commanding Officer's Recommendation:</strong><br />
                                <asp:Label ID="lblCORecommendation" runat="server" CssClass="fw-bold" />
                                <br />
                                <small class="text-muted">
                                    Date: <asp:Label ID="lblCODate" runat="server" />
                                </small>
                            </div>
                        </div>
                    </div>

                    <div class="row mt-2">
                        <div class="col-12">
                            <label class="form-label">Comments / Remarks:</label>
                            <asp:TextBox ID="txtCOComments" runat="server" CssClass="form-control readonly-field" Enabled="false" TextMode="MultiLine" Rows="3" />
                        </div>
                    </div>
                </div>

                <!-- SECTION C - Director (Editable) -->
                <div class="form-section">
                    <div class="section-header">
                        <i class="fas fa-check-circle"></i> SECTION C - Director (P&A) - Approval
                    </div>

                    <!-- QR Code Display -->
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">QR Code:</label>
                                <div class="qr-container" id="divQRCode" runat="server">
                                    <asp:Image ID="imgQRCode" runat="server" CssClass="img-fluid" Visible="false" />
                                    <div id="divQRPlaceholder" runat="server" class="photo-placeholder">
                                        <i class="fas fa-qrcode"></i>
                                        <span>QR Code will be generated on approval</span>
                                    </div>
                                    <br />
                                    <small class="text-muted">QR Code contains: <asp:Label ID="lblQRText" runat="server" /></small>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">Personnel Photo:</label>
                                <div class="photo-container" style="min-height: 150px;">
                                    <asp:Image ID="imgPersonPhotoApproval" runat="server" CssClass="img-fluid" Visible="false" />
                                    <div id="divPersonPhotoPlaceholder" runat="server" class="photo-placeholder">
                                        <i class="fas fa-user-circle"></i>
                                        <span>No Photo Available</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">17. New Identity Card Issue Date:</label>
                                <asp:TextBox ID="txtNewIssueDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">Valid Till:</label>
                                <asp:TextBox ID="txtValidTill" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">18. CG 204/A Card Number:</label>
                                <asp:TextBox ID="txtCG204ANumber" runat="server" CssClass="form-control" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">19. Any other information:</label>
                                <asp:TextBox ID="txtOtherInfo" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                            </div>
                        </div>
                    </div>

                    <!-- Signature Uploads with Preview -->
                    <div class="row mt-3">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">Person Signature:</label>
                                <div class="signature-container" id="divPersonSignatureContainer" runat="server">
                                    <asp:Image ID="imgPersonSignature" runat="server" CssClass="img-fluid" Visible="false" />
                                    <div id="divPersonSignaturePlaceholder" runat="server" class="signature-placeholder">
                                        <i class="fas fa-signature"></i>
                                        <span>No Signature</span>
                                    </div>
                                </div>
                                <div class="photo-upload">
                                    <asp:FileUpload ID="fuPersonSignature" runat="server" CssClass="form-control" onchange="previewSignature(this, 'personSignaturePreview')" />
                                    <div id="personSignaturePreview" class="signature-preview" style="display:none;">
                                        <img id="imgPersonSignaturePreview" src="#" alt="Signature Preview" />
                                    </div>
                                    <small class="text-muted">Upload signature image (PNG, JPG, JPEG)</small>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">Issuer Signature (Director):</label>
                                <div class="signature-container" id="divIssuerSignatureContainer" runat="server">
                                    <asp:Image ID="imgIssuerSignature" runat="server" CssClass="img-fluid" Visible="false" />
                                    <div id="divIssuerSignaturePlaceholder" runat="server" class="signature-placeholder">
                                        <i class="fas fa-signature"></i>
                                        <span>No Signature</span>
                                    </div>
                                </div>
                                <div class="photo-upload">
                                    <asp:FileUpload ID="fuIssuerSignature" runat="server" CssClass="form-control" onchange="previewSignature(this, 'issuerSignaturePreview')" />
                                    <div id="issuerSignaturePreview" class="signature-preview" style="display:none;">
                                        <img id="imgIssuerSignaturePreview" src="#" alt="Signature Preview" />
                                    </div>
                                    <small class="text-muted">Upload your signature (PNG, JPG, JPEG)</small>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row mt-3">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label required-field">Approval Status:</label>
                                <asp:DropDownList ID="ddlApproval" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="" />
                                    <asp:ListItem Text="Approved" Value="Approved" />
                                    <asp:ListItem Text="Not Approved" Value="Not Approved" />
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label">Date:</label>
                                <asp:TextBox ID="txtDirectorDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>
                    </div>

                    <div class="row mt-3">
                        <div class="col-12 text-center">
                            <asp:Button ID="btnApprove" runat="server" Text="Submit Approval" CssClass="btn btn-success btn-lg" OnClick="btnApprove_Click" />
                            <asp:Button ID="btnReject" runat="server" Text="Reject Application" CssClass="btn btn-danger btn-lg" OnClick="btnReject_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- JavaScript for Image Preview -->
    <script type="text/javascript">
        function previewSignature(input, previewId) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    var previewDiv = document.getElementById(previewId);
                    var img = previewDiv.querySelector('img');
                    if (img) {
                        img.src = e.target.result;
                    }
                    previewDiv.style.display = 'block';
                };
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</asp:Content>