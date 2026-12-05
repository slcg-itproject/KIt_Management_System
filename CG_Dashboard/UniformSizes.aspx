<%@ Page Title="Uniform Kit Items Management" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="UniformSizes.aspx.cs" Inherits="CG_Dashboard.UniformSizes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            --success-gradient: linear-gradient(135deg, #84fab0 0%, #8fd3f4 100%);
            --danger-gradient: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            --warning-gradient: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
        }

        .card-header {
            background: var(--primary-gradient);
            color: white;
            border-radius: 15px 15px 0 0 !important;
        }

        .btn-custom {
            background: var(--primary-gradient);
            color: white;
            border: none;
            transition: all 0.3s ease;
            padding: 10px 25px;
            border-radius: 25px;
        }

        .btn-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
            color: white;
        }

        .btn-primary-custom {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            padding: 12px 30px;
            border-radius: 25px;
            font-weight: bold;
            color: white;
            transition: all 0.3s ease;
        }

        .btn-primary-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
            color: white;
        }

        .btn-update-custom {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border: none;
            padding: 12px 30px;
            border-radius: 25px;
            font-weight: bold;
            color: white;
            transition: all 0.3s ease;
        }

        .btn-update-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(240, 147, 251, 0.4);
            color: white;
        }

        .modal-header {
            background: var(--primary-gradient);
            color: white;
            border-radius: 10px 10px 0 0;
        }

        .status-badge {
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
            display: inline-block;
        }

        .status-active {
            background: #28a745;
            color: white;
        }

        .status-inactive {
            background: #dc3545;
            color: white;
        }

        .group-badge {
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
            background: var(--primary-gradient);
            color: white;
            display: inline-block;
        }

        .gender-male {
            background: #17a2b8;
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
        }

        .gender-female {
            background: #e83e8c;
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
        }

        .gender-unisex {
            background: #6c757d;
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: bold;
        }

        .table-hover tbody tr:hover {
            background-color: rgba(102, 126, 234, 0.1);
            cursor: pointer;
        }

        .search-box {
            border-radius: 25px;
            border: 2px solid #667eea;
            padding: 10px 20px;
        }

        .priority-number {
            display: inline-block;
            width: 35px;
            height: 35px;
            line-height: 35px;
            text-align: center;
            background: var(--primary-gradient);
            color: white;
            border-radius: 50%;
            font-weight: bold;
        }

        .filter-group {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 10px;
            margin-bottom: 20px;
        }
        
        .pagination-ys {
            margin-top: 15px;
            padding: 10px;
            text-align: center;
        }
        
        .pagination-ys a, .pagination-ys span {
            padding: 8px 12px;
            margin: 0 3px;
            border: 1px solid #ddd;
            border-radius: 5px;
            text-decoration: none;
            display: inline-block;
        }
        
        .pagination-ys span.current {
            background: var(--primary-gradient);
            color: white;
            border-color: #667eea;
        }
        
        .pagination-ys a:hover {
            background: #667eea;
            color: white;
        }
        
        .stats-card {
            transition: transform 0.3s;
            cursor: pointer;
            border-radius: 10px;
        }
        
        .stats-card:hover {
            transform: translateY(-5px);
        }
        
        .required-field::after {
            content: " *";
            color: red;
            font-weight: bold;
        }
        
        /* Attractive Form Entry Section */
        .form-entry-section {
            background: linear-gradient(135deg, #667eea15 0%, #764ba215 100%);
            border-radius: 20px;
            padding: 30px;
            margin-bottom: 30px;
            border: none;
            position: relative;
            overflow: hidden;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
        }
        
        .form-entry-section::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 5px;
            background: var(--primary-gradient);
        }
        
        .form-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 25px;
            flex-wrap: wrap;
        }
        
        .form-title-section {
            display: flex;
            align-items: center;
            gap: 15px;
        }
        
        .form-icon {
            width: 50px;
            height: 50px;
            background: var(--primary-gradient);
            border-radius: 15px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
            color: white;
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3);
        }
        
        .form-title {
            font-size: 24px;
            font-weight: 700;
            background: var(--primary-gradient);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
            margin: 0;
        }
        
        .edit-mode-badge {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            padding: 8px 20px;
            border-radius: 30px;
            font-size: 14px;
            font-weight: 600;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            animation: pulse 1.5s infinite;
        }
        
        @keyframes pulse {
            0% { transform: scale(1); opacity: 1; }
            50% { transform: scale(1.05); opacity: 0.9; }
            100% { transform: scale(1); opacity: 1; }
        }
        
        .form-group-modern {
            margin-bottom: 20px;
        }
        
        .form-group-modern label {
            font-weight: 600;
            margin-bottom: 8px;
            color: #4a5568;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        
        .form-group-modern label i {
            color: #667eea;
        }
        
        .form-control-modern {
            border: 2px solid #e2e8f0;
            border-radius: 12px;
            padding: 12px 15px;
            transition: all 0.3s ease;
            font-size: 14px;
        }
        
        .form-control-modern:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
            outline: none;
        }
        
        select.form-control-modern {
            cursor: pointer;
            background-color: white;
        }
        
        .action-buttons-section {
            display: flex;
            gap: 15px;
            justify-content: flex-end;
            margin-top: 25px;
            padding-top: 15px;
            border-top: 1px solid #e2e8f0;
        }
        
        .cancel-edit-btn {
            background: #f8f9fa;
            color: #6c757d;
            border: 2px solid #dee2e6;
            padding: 10px 25px;
            border-radius: 25px;
            transition: all 0.3s ease;
        }
        
        .cancel-edit-btn:hover {
            background: #e2e8f0;
            transform: translateY(-2px);
        }
        
        .floating-shape {
            position: absolute;
            bottom: -30px;
            right: -30px;
            width: 200px;
            height: 200px;
            background: var(--primary-gradient);
            opacity: 0.05;
            border-radius: 50%;
            pointer-events: none;
        }
        
        .floating-shape-2 {
            position: absolute;
            top: -50px;
            left: -50px;
            width: 150px;
            height: 150px;
            background: var(--danger-gradient);
            opacity: 0.05;
            border-radius: 50%;
            pointer-events: none;
        }
        
        .input-group-icon {
            position: relative;
        }
        
        .input-group-icon i {
            position: absolute;
            left: 15px;
            top: 50%;
            transform: translateY(-50%);
            color: #a0aec0;
            z-index: 1;
        }
        
        .input-group-icon input,
        .input-group-icon select {
            padding-left: 40px;
        }
        
        .tooltip-custom {
            position: relative;
            display: inline-block;
            cursor: help;
        }
        
        .tooltip-custom .tooltip-text {
            visibility: hidden;
            width: 200px;
            background-color: #4a5568;
            color: white;
            text-align: center;
            border-radius: 6px;
            padding: 5px 10px;
            position: absolute;
            z-index: 1;
            bottom: 125%;
            left: 50%;
            margin-left: -100px;
            opacity: 0;
            transition: opacity 0.3s;
            font-size: 12px;
        }
        
        .tooltip-custom:hover .tooltip-text {
            visibility: visible;
            opacity: 1;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-4">
        <!-- Attractive Data Entry Form Section - TOP -->
        <div class="form-entry-section">
            <div class="floating-shape"></div>
            <div class="floating-shape-2"></div>
            
            <div class="form-header">
                <div class="form-title-section">
                    <div class="form-icon">
                        <i class="fas fa-plus-circle"></i>
                    </div>
                    <div>
                        <h3 class="form-title" id="formTitle">Add New Uniform Size</h3>
                        <p class="text-muted mb-0 small">Enter the details below to add a new uniform size to the inventory</p>
                    </div>
                </div>
                <div id="editModeIndicator" style="display: none;">
                    <span class="edit-mode-badge">
                        <i class="fas fa-edit"></i> Edit Mode Active
                    </span>
                </div>
            </div>
            
            <asp:HiddenField ID="hfEditingSizeID" runat="server" Value="0" />
            
            <div class="row">
                <div class="col-md-3">
                    <div class="form-group-modern">
                        <label>
                            <i class="fas fa-folder-tree"></i> Kit Group 
                            <span class="tooltip-custom">
                                <i class="fas fa-question-circle text-muted"></i>
                                <span class="tooltip-text">Select the uniform category group</span>
                            </span>
                        </label>
                        <div class="input-group-icon">
                            <i class="fas fa-layer-group"></i>
                            <asp:DropDownList ID="ddlKitGroup" runat="server" CssClass="form-control form-control-modern">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="col-md-2">
                    <div class="form-group-modern">
                        <label>
                            <i class="fas fa-ruler"></i> Kit Size
                        </label>
                        <div class="input-group-icon">
                            <i class="fas fa-tag"></i>
                            <asp:TextBox ID="txtKitSize" runat="server" CssClass="form-control form-control-modern" placeholder="e.g., 95/M, 33"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-md-2">
                    <div class="form-group-modern">
                        <label>
                            <i class="fas fa-venus-mars"></i> Gender
                        </label>
                        <div class="input-group-icon">
                            <i class="fas fa-user"></i>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control form-control-modern">
                                <asp:ListItem Value="Male">👨 Male</asp:ListItem>
                                <asp:ListItem Value="Female">👩 Female</asp:ListItem>
                                <asp:ListItem Value="Unisex">👥 Unisex</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="col-md-2">
                    <div class="form-group-modern">
                        <label>
                            <i class="fas fa-sort-numeric-down"></i> Priority
                            <span class="tooltip-custom">
                                <i class="fas fa-question-circle text-muted"></i>
                                <span class="tooltip-text">Lower number = Higher priority. Leave empty for auto</span>
                            </span>
                        </label>
                        <div class="input-group-icon">
                            <i class="fas fa-chart-line"></i>
                            <asp:TextBox ID="txtPriority" runat="server" CssClass="form-control form-control-modern" TextMode="Number" placeholder="Auto"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-md-2">
                    <div class="form-group-modern">
                        <label>
                            <i class="fas fa-toggle-on"></i> Status
                        </label>
                        <div class="input-group-icon">
                            <i class="fas fa-circle"></i>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-modern">
                                <asp:ListItem Value="1">🟢 Active</asp:ListItem>
                                <asp:ListItem Value="0">🔴 Inactive</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="action-buttons-section">
                <asp:LinkButton ID="btnCancelEdit" runat="server" CssClass="cancel-edit-btn" Style="display: none;" OnClick="btnCancelEdit_Click">
                    <i class="fas fa-times-circle"></i> Cancel Edit
                </asp:LinkButton>
                <asp:Button ID="btnSaveRecord" runat="server" Text="Save" CssClass="btn btn-primary-custom" OnClick="btnSaveRecord_Click" />
            </div>
        </div>

        <!-- Search and Filter Section -->
        <div class="row mb-4">
            <div class="col-12">
                <div class="card shadow-lg border-0">
                    <div class="card-header">
                        <h3 class="mb-0">
                            <i class="fas fa-tshirt mr-2"></i>Uniform Kit Items Management
                        </h3>
                        <p class="mb-0 mt-2">Manage sizes, priorities, and configurations for all uniform items</p>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-5">
                                <div class="input-group">
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control search-box" placeholder="🔍 Search by Kit Group, Size, or Gender..."></asp:TextBox>
                                    <div class="input-group-append ml-2">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-custom" OnClick="btnSearch_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="filter-group p-0 m-0 bg-transparent">
                                    <label class="font-weight-bold">Gender Filter:</label>
                                    <asp:DropDownList ID="ddlGenderFilter" runat="server" CssClass="form-control d-inline-block w-50 ml-2" AutoPostBack="True" OnSelectedIndexChanged="ddlGenderFilter_SelectedIndexChanged">
                                        <asp:ListItem Text="All Genders" Value=""></asp:ListItem>
                                        <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                        <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                        <asp:ListItem Text="Unisex" Value="Unisex"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3 text-right">
                                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-secondary" OnClick="btnRefresh_Click" />
                                <asp:Button ID="btnViewAudit" runat="server" Text="📋 Audit Log" CssClass="btn btn-info ml-2" OnClick="btnViewAudit_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Stats Cards -->
        <div class="row mb-4">
            <div class="col-md-2">
                <div class="card bg-primary text-white shadow stats-card">
                    <div class="card-body text-center">
                        <i class="fas fa-database fa-2x mb-2 opacity-50"></i>
                        <h5>Total Items</h5>
                        <h2 class="mb-0"><asp:Label ID="lblTotalItems" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card bg-success text-white shadow stats-card">
                    <div class="card-body text-center">
                        <i class="fas fa-check-circle fa-2x mb-2 opacity-50"></i>
                        <h5>Active</h5>
                        <h2 class="mb-0"><asp:Label ID="lblActiveItems" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card bg-info text-white shadow stats-card">
                    <div class="card-body text-center">
                        <i class="fas fa-layer-group fa-2x mb-2 opacity-50"></i>
                        <h5>Kit Groups</h5>
                        <h2 class="mb-0"><asp:Label ID="lblKitGroups" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card bg-warning text-dark shadow stats-card">
                    <div class="card-body text-center">
                        <i class="fas fa-mars fa-2x mb-2 opacity-50"></i>
                        <h5>Male</h5>
                        <h2 class="mb-0"><asp:Label ID="lblMaleItems" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card bg-danger text-white shadow stats-card">
                    <div class="card-body text-center">
                        <i class="fas fa-venus fa-2x mb-2 opacity-50"></i>
                        <h5>Female</h5>
                        <h2 class="mb-0"><asp:Label ID="lblFemaleItems" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card bg-secondary text-white shadow stats-card">
                    <div class="card-body text-center">
                        <i class="fas fa-neuter fa-2x mb-2 opacity-50"></i>
                        <h5>Unisex</h5>
                        <h2 class="mb-0"><asp:Label ID="lblUnisexItems" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>
            </div>
        </div>

        <!-- Grid View -->
        <div class="card shadow-lg border-0">
            <div class="card-body p-0">
                <asp:GridView ID="gvUniformSizes" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover mb-0"
                    DataKeyNames="SizeID" OnRowCommand="gvUniformSizes_RowCommand" AllowPaging="True" PageSize="10"
                    OnPageIndexChanging="gvUniformSizes_PageIndexChanging" OnRowDataBound="gvUniformSizes_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="SizeID" HeaderText="ID" ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="Kit Group" ItemStyle-Width="180px">
                            <ItemTemplate>
                                <span class='group-badge'>
                                    <i class="fas fa-folder"></i> <%# Eval("KitGroup") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="KitSize" HeaderText="Size" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center" />
                        <asp:TemplateField HeaderText="Gender" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <span class='gender-<%# Eval("Gender").ToString().ToLower() %>'>
                                    <%# Eval("Gender") == "Male" ? "👨 " : (Eval("Gender").ToString() == "Female" ? "👩 " : "👥 ") %><%# Eval("Gender") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Priority" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <span class='priority-number'><%# Eval("Priority") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <span class='status-badge <%# Convert.ToBoolean(Eval("IsActive")) ? "status-active" : "status-inactive" %>'>
                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Created By" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <i class="fas fa-user-circle"></i> <%# Eval("CreatedBy") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <div class="action-buttons">
                                    <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-primary" CommandName="EditRecord"
                                        CommandArgument='<%# Eval("SizeID") %>'>
                                        <i class="fas fa-edit"></i> Edit
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger" CommandName="DeleteRecord"
                                        CommandArgument='<%# Eval("SizeID") %>' OnClientClick="return confirmDeleteRequest(this);">
                                        <i class="fas fa-trash"></i> Delete
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-info" CommandName="ViewRecord"
                                        CommandArgument='<%# Eval("SizeID") %>'>
                                        <i class="fas fa-eye"></i> View
                                    </asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="bg-dark text-white text-center" />
                    <PagerStyle CssClass="pagination-ys" />
                    <EmptyDataTemplate>
                        <div class="text-center p-5">
                            <i class="fas fa-inbox fa-4x text-muted mb-3"></i>
                            <h5>No uniform items found</h5>
                            <p>Use the form above to add new uniform sizes.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- View Modal -->
    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header bg-info text-white">
                    <h5 class="modal-title"><i class="fas fa-info-circle"></i> Size Details</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body" id="viewContent"></div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Audit Modal -->
    <div class="modal fade" id="auditModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header bg-dark text-white">
                    <h5 class="modal-title"><i class="fas fa-history"></i> Audit Log - Recent Activities</h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body" id="auditContent" style="max-height: 500px; overflow-y: auto;">
                    <div class="text-center p-5">
                        <i class="fas fa-spinner fa-spin fa-2x"></i>
                        <p>Loading audit logs...</p>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        function confirmDeleteRequest(button) {
            event.preventDefault();
            var sizeID = button.getAttribute('commandargument');

            Swal.fire({
                title: 'Are you sure?',
                text: "You won't be able to revert this!",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'Yes, delete it!',
                cancelButtonText: 'Cancel'
            }).then((result) => {
                if (result.isConfirmed) {
                    __doPostBack('DeleteRecord', sizeID);
                }
            });
            return false;
        }

        function showSuccessMessage(message) {
            Swal.fire({
                icon: 'success',
                title: 'Success!',
                text: message,
                timer: 2000,
                showConfirmButton: false,
                position: 'top-end'
            });
        }

        function showErrorMessage(message) {
            Swal.fire({
                icon: 'error',
                title: 'Error!',
                text: message,
                timer: 3000
            });
        }

        function showEditMode() {
            document.getElementById('formTitle').innerHTML = '<i class="fas fa-edit"></i> Edit Uniform Size';
            document.getElementById('editModeIndicator').style.display = 'block';
            document.getElementById('btnCancelEdit').style.display = 'inline-block';
            var saveBtn = document.getElementById('<%= btnSaveRecord.ClientID %>');
            saveBtn.innerHTML = '<i class="fas fa-save"></i> Update Changes';
            saveBtn.className = 'btn btn-update-custom';

            // Animate the edit mode badge
            var badge = document.querySelector('.edit-mode-badge');
            badge.style.animation = 'pulse 0.5s ease';
            setTimeout(function () {
                badge.style.animation = 'pulse 1.5s infinite';
            }, 500);
        }

        function hideEditMode() {
            document.getElementById('formTitle').innerHTML = '<i class="fas fa-plus-circle"></i> Add New Uniform Size';
            document.getElementById('editModeIndicator').style.display = 'none';
            document.getElementById('btnCancelEdit').style.display = 'none';
            var saveBtn = document.getElementById('<%= btnSaveRecord.ClientID %>');
            saveBtn.innerHTML = '<i class="fas fa-save"></i> Save';
            saveBtn.className = 'btn btn-primary-custom';
        }
    </script>
</asp:Content>