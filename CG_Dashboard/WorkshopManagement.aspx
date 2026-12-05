<%@ Page Title="Conference Management" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ConferenceManagement.aspx.cs" Inherits="CG_Dashboard.ConferenceManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Modern Gradient Background */
        .page-wrapper {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }
        
        /* Glassmorphism Card Effect */
        .form-card, .table-wrapper {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(10px);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.2);
            padding: 30px;
            margin-bottom: 30px;
            transition: all 0.3s ease;
        }
        
        .form-card:hover, .table-wrapper:hover {
            transform: translateY(-5px);
            box-shadow: 0 25px 70px rgba(0,0,0,0.25);
        }
        
        /* Form Controls */
        .form-control, .form-select, textarea {
            border: 2px solid #e0e0e0;
            border-radius: 12px;
            padding: 10px 15px;
            transition: all 0.3s ease;
            font-size: 14px;
        }
        
        .form-control:focus, .form-select:focus, textarea:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 0.2rem rgba(102, 126, 234, 0.25);
            outline: none;
        }
        
        .form-label {
            font-weight: 600;
            color: #4a5568;
            margin-bottom: 8px;
            font-size: 13px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        /* Page Title */
        .page-title {
            text-align: center;
            margin-bottom: 30px;
            padding: 30px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 20px;
            color: white;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
        }
        
        .page-title h2 {
            font-size: 2rem;
            font-weight: 700;
            margin: 0;
            text-shadow: 2px 2px 4px rgba(0,0,0,0.2);
        }
        
        .page-title p {
            margin: 10px 0 0 0;
            opacity: 0.95;
        }
        
        /* Modern Buttons */
        .btn-custom {
            border-radius: 12px;
            padding: 10px 25px;
            font-weight: 600;
            transition: all 0.3s ease;
            border: none;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            font-size: 13px;
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }
        
        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        
        .btn-warning {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
        }
        
        .btn-warning:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(245, 87, 108, 0.4);
            color: white;
        }
        
        .btn-secondary {
            background: linear-gradient(135deg, #868f96 0%, #596164 100%);
            color: white;
        }
        
        .btn-secondary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(89, 97, 100, 0.4);
            color: white;
        }
        
        .btn-info {
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            color: white;
        }
        
        .btn-info:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(79, 172, 254, 0.4);
            color: white;
        }
        
        /* Table Styling */
        .table {
            border-radius: 12px;
            overflow: hidden;
        }
        
        .table thead th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            font-weight: 600;
            text-transform: uppercase;
            font-size: 12px;
            letter-spacing: 0.5px;
            border: none;
            padding: 15px;
        }
        
        .table tbody tr {
            transition: all 0.3s ease;
        }
        
        .table tbody tr:hover {
            background-color: #f8f9ff;
            transform: scale(1.01);
        }
        
        .table tbody td {
            padding: 12px;
            vertical-align: middle;
            font-size: 13px;
        }
        
        /* Type Badges */
        .badge-local {
            background: linear-gradient(135deg, #a8edea 0%, #fed6e3 100%);
            color: #2d3748;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        .badge-foreign {
            background: linear-gradient(135deg, #ff9a9e 0%, #fecfef 100%);
            color: #2d3748;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        /* Action Buttons */
        .btn-sm {
            border-radius: 8px;
            padding: 5px 12px;
            margin: 0 3px;
            transition: all 0.3s ease;
            font-size: 12px;
        }
        
        .btn-outline-primary {
            border: 2px solid #667eea;
            color: #667eea;
            background: transparent;
        }
        
        .btn-outline-primary:hover {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-color: transparent;
            transform: translateY(-2px);
            color: white;
        }
        
        .btn-outline-danger {
            border: 2px solid #f5576c;
            color: #f5576c;
            background: transparent;
        }
        
        .btn-outline-danger:hover {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border-color: transparent;
            transform: translateY(-2px);
            color: white;
        }
        
        .btn-outline-info {
            border: 2px solid #4facfe;
            color: #4facfe;
            background: transparent;
        }
        
        .btn-outline-info:hover {
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            border-color: transparent;
            transform: translateY(-2px);
            color: white;
        }
        
        /* Validation */
        .validation-error {
            color: #f5576c;
            font-size: 11px;
            margin-top: 5px;
            font-weight: 500;
        }
        
        .required:after {
            content: "*";
            color: #f5576c;
            margin-left: 4px;
            font-weight: bold;
        }
        
        /* Animations */
        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
        
        .status-message {
            animation: slideDown 0.5s ease;
            padding: 12px 20px;
            border-radius: 12px;
            font-weight: 500;
            margin-bottom: 20px;
        }
        
        /* Detail Section */
        .detail-section {
            background: #f8f9ff;
            border-radius: 12px;
            padding: 15px;
            margin-top: 10px;
            border-left: 4px solid #667eea;
        }
        
        .detail-label {
            font-weight: 600;
            color: #667eea;
            font-size: 12px;
            text-transform: uppercase;
            margin-bottom: 5px;
        }
        
        .detail-value {
            color: #2d3748;
            font-size: 14px;
            line-height: 1.6;
        }
        
        /* Responsive */
        @media (max-width: 768px) {
            .form-card, .table-wrapper {
                padding: 15px;
            }
            
            .page-title h2 {
                font-size: 1.5rem;
            }
            
            .btn-custom {
                width: 100%;
                margin-bottom: 10px;
            }
            
            .table-wrapper {
                overflow-x: auto;
            }
        }
        
        /* Loading Spinner */
        .spinner-border-sm {
            width: 1rem;
            height: 1rem;
            border-width: 0.2em;
        }
    </style>
    
    <script type="text/javascript">
        function validateForm() {
            var isValid = true;

            // Clear previous errors
            document.querySelectorAll('.validation-error').forEach(function (el) {
                el.innerHTML = '';
            });

            // Validate Conference Name
            var conferenceName = document.getElementById('<%= txtConferenceName.ClientID %>').value.trim();
            if (conferenceName === '') {
                document.getElementById('errConferenceName').innerHTML = '<i class="fas fa-exclamation-circle"></i> Conference name is required';
                isValid = false;
            }

            // Validate Conference Type
            var conferenceType = document.getElementById('<%= ddlConferenceType.ClientID %>').value;
            if (conferenceType === '') {
                document.getElementById('errConferenceType').innerHTML = '<i class="fas fa-exclamation-circle"></i> Conference type is required';
                isValid = false;
            }

            // Validate Location
            var location = document.getElementById('<%= txtLocation.ClientID %>').value.trim();
            if (location === '') {
                document.getElementById('errLocation').innerHTML = '<i class="fas fa-exclamation-circle"></i> Conference location is required';
                isValid = false;
            }
            
            // Validate Start Date
            var startDate = document.getElementById('<%= txtStartDate.ClientID %>').value;
            if (startDate === '') {
                document.getElementById('errStartDate').innerHTML = '<i class="fas fa-exclamation-circle"></i> Start date is required';
                isValid = false;
            }
            
            // Validate End Date
            var endDate = document.getElementById('<%= txtEndDate.ClientID %>').value;
            if (endDate === '') {
                document.getElementById('errEndDate').innerHTML = '<i class="fas fa-exclamation-circle"></i> End date is required';
                isValid = false;
            }

            // Validate date range
            if (startDate !== '' && endDate !== '' && startDate > endDate) {
                document.getElementById('errEndDate').innerHTML = '<i class="fas fa-exclamation-circle"></i> End date must be on or after start date';
                isValid = false;
            }

            if (isValid) {
                var btn = event.target;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span> Processing...';
                btn.disabled = true;
                return true;
            }

            return false;
        }

        function confirmDelete(conferenceName) {
            return confirm('⚠️ Are you sure you want to delete this conference?\n\nConference: ' + conferenceName + '\n\nThis action cannot be undone!');
        }

        function showDetails(id, name, type, fromDate, toDate, location, details) {
            document.getElementById('detailConferenceId').innerHTML = id;
            document.getElementById('detailConferenceName').innerHTML = name;
            document.getElementById('detailConferenceType').innerHTML = type;
            document.getElementById('detailStartDate').innerHTML = fromDate;
            document.getElementById('detailEndDate').innerHTML = toDate;
            document.getElementById('detailLocation').innerHTML = location;
            var detailsText = details && details.trim() !== '' ? details : 'No additional details available for this conference.';
            document.getElementById('detailDescription').innerHTML = detailsText;

            // Show modal
            var modal = new bootstrap.Modal(document.getElementById('detailsModal'));
            modal.show();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="page-wrapper">
        <div class="container-fluid px-4 py-3">
            <!-- Page Title -->
            <div class="page-title">
                <h2>
                    <i class="fas fa-calendar-alt"></i> 
                    Conference Management
                </h2>
                <p>
                    <i class="fas fa-microphone-alt"></i> Manage international and local conferences | 
                    <i class="fas fa-globe"></i> Track events worldwide | 
                    <i class="fas fa-users"></i> Plan your calendar
                </p>
            </div>
            
            <!-- Form Card -->
            <div class="form-card">
                <div class="d-flex align-items-center mb-4">
                    <div class="rounded-circle bg-primary bg-opacity-10 p-3 me-3">
                        <i class="fa-solid fa-book"></i>
                    </div>
                    <div>
                        <h4 class="mb-0 fw-bold">Conference Information</h4>
                        <p class="text-muted mb-0">Register new conferences or update existing ones</p>
                    </div>
                </div>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="status-message" EnableViewState="false"></asp:Label>
                
                <div class="row g-4">
                    <div class="col-md-12">
                        <label class="form-label required">
                            <i class="fas fa-calendar-week"></i> Conference Name
                        </label>
                        <asp:TextBox ID="txtConferenceName" runat="server" CssClass="form-control" placeholder="Enter full conference name" Width="459px"></asp:TextBox>
                        <div id="errConferenceName" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label required">
                            <i class="fas fa-tag"></i> Conference Type
                        </label>
                        <asp:DropDownList ID="ddlConferenceType" runat="server" CssClass="form-select" Width="157px">
                            <asp:ListItem Text="-- Select Type --" Value=""></asp:ListItem>
                            <asp:ListItem Text="🏠 Local" Value="Local"></asp:ListItem>
                            <asp:ListItem Text="🌍 Foreign" Value="Foreign"></asp:ListItem>
                        </asp:DropDownList>
                        <div id="errConferenceType" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-4">
                        <label class="form-label required">
                            <i class="fas fa-map-marker-alt"></i> Conference Location
                        </label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" placeholder="e.g., Australia, Singapore, Japan" Width="304px"></asp:TextBox>
                        <div id="errLocation" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-2">
                        <label class="form-label required">
                            <i class="fas fa-calendar-day"></i> Start Date
                        </label>
                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" Width="220px"></asp:TextBox>
                        <div id="errStartDate" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label required">
                            <i class="fas fa-calendar-week"></i> End Date
                        </label>
                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date" Width="222px"></asp:TextBox>
                        <div id="errEndDate" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-12">
                        <label class="form-label">
                            <i class="fas fa-align-left"></i> Additional Details
                        </label>
                        <asp:TextBox ID="txtDetails" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" 
                            placeholder="Enter additional information about the conference (organizers, speakers, agenda, special notes, etc.)" Width="889px"></asp:TextBox>
                        <small class="text-muted"><i class="fas fa-info-circle"></i> Optional: Add any relevant details about the conference</small>
                    </div>
                    
                    <div class="col-md-12 mt-4">
                        <asp:HiddenField ID="hfConferenceId" runat="server" Value="0" />
                        <asp:Button ID="btnRegister" runat="server" Text="📝 Register Conference" CssClass="btn btn-primary btn-custom me-2" OnClick="btnRegister_Click" />
                        <asp:Button ID="btnUpdate" runat="server" Text="🔄 Update Conference" CssClass="btn btn-warning btn-custom me-2" OnClick="btnUpdate_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="🗑️ Clear Form" CssClass="btn btn-secondary btn-custom" OnClick="btnClear_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Data Table -->
            <div class="table-wrapper">
                <div class="d-flex align-items-center justify-content-between mb-4 flex-wrap">
                    <div>
                        <i class="fas fa-table-list fa-2x" style="color: #667eea;"></i>
                        <h4 class="d-inline-block ms-2 fw-bold">Conference Directory</h4>
                    </div>
                    <div class="mt-2 mt-sm-0">
                        <span class="badge bg-primary rounded-pill px-3 py-2 me-2">
                            <i class="fas fa-calendar"></i> Total: 
                            <asp:Literal ID="litTotalConferences" runat="server">0</asp:Literal>
                        </span>
                        <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-select d-inline-block w-auto" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterType_SelectedIndexChanged">
                            <asp:ListItem Text="All Conferences" Value=""></asp:ListItem>
                            <asp:ListItem Text="🏠 Local" Value="Local"></asp:ListItem>
                            <asp:ListItem Text="🌍 Foreign" Value="Foreign"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                
                <asp:GridView ID="gvConferences" runat="server" AutoGenerateColumns="False" DataKeyNames="Conference"
                    CssClass="table table-hover" OnRowCommand="gvConferences_RowCommand"
                    OnRowDataBound="gvConferences_RowDataBound" EmptyDataText="📭 No conferences found. Click 'Register Conference' to add one!">
                    <Columns>
                        <asp:BoundField DataField="Conference" HeaderText="#" ItemStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="Conference_NAME" HeaderText="📖 Conference Name" />
                        <asp:TemplateField HeaderText="🏷️ Type" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblTypeBadge" runat="server" Text='<%# Eval("Conference_Type") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Duration_From" HeaderText="📅 Start Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="110px" />
                        <asp:BoundField DataField="Duration_To" HeaderText="📅 End Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="110px" />
                        <asp:BoundField DataField="Conference_Location" HeaderText="📍 Location" />
                        <asp:TemplateField HeaderText="ℹ️ Info" ItemStyle-Width="70px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDetails" runat="server" CommandName="ViewDetails" CommandArgument='<%# Eval("Conference") %>'
                                    CssClass="btn btn-sm btn-outline-info" ToolTip="View Details">
                                    <i class="fas fa-info-circle"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="⚙️ Actions" ItemStyle-Width="130px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditConference" CommandArgument='<%# Eval("Conference") %>'
                                    CssClass="btn btn-sm btn-outline-primary me-1" ToolTip="Edit Conference">
                                    <i class="fas fa-pen"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteConference" CommandArgument='<%# Eval("Conference") %>'
                                    CssClass="btn btn-sm btn-outline-danger" ToolTip="Delete Conference" 
                                    OnClientClick='<%# "return confirmDelete(\"" + Eval("Conference_NAME").ToString().Replace("\\", "\\\\").Replace("\"", "\\\"") + "\");" %>'>
                                    <i class="fas fa-trash"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Details Modal -->
    <div class="modal fade" id="detailsModal" tabindex="-1" aria-labelledby="detailsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content" style="border-radius: 20px;">
                <div class="modal-header" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; border-radius: 20px 20px 0 0;">
                    <h5 class="modal-title" id="detailsModalLabel">
                        <i class="fas fa-info-circle"></i> Conference Details
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-hashtag"></i> Conference ID
                                </div>
                                <div class="detail-value" id="detailConferenceId"></div>
                            </div>
                        </div>
                        <div class="col-md-12 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-calendar-week"></i> Conference Name
                                </div>
                                <div class="detail-value" id="detailConferenceName"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-tag"></i> Conference Type
                                </div>
                                <div class="detail-value" id="detailConferenceType"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-map-marker-alt"></i> Location
                                </div>
                                <div class="detail-value" id="detailLocation"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-calendar-day"></i> Start Date
                                </div>
                                <div class="detail-value" id="detailStartDate"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-calendar-check"></i> End Date
                                </div>
                                <div class="detail-value" id="detailEndDate"></div>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="detail-section">
                                <div class="detail-label">
                                    <i class="fas fa-align-left"></i> Additional Details
                                </div>
                                <div class="detail-value" id="detailDescription"></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        <i class="fas fa-times"></i> Close
                    </button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>