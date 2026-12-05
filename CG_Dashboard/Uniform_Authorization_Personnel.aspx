<%@ Page Title="Authorization Personnel" Language="C#" MasterPageFile="~/Site1.master" 
    AutoEventWireup="true" CodeBehind="Uniform_Authorization_Personnel.aspx.cs" 
    Inherits="CG_Dashboard.Uniform_Authorization_Personnel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            --success-gradient: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            --danger-gradient: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            --warning-gradient: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
            --info-gradient: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
        }

        .page-header {
            background: var(--primary-gradient);
            color: white;
            padding: 25px 30px;
            border-radius: 15px;
            margin-bottom: 25px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.3);
        }
        .page-header h1 { margin: 0; font-weight: 700; font-size: 28px; }
        .page-header small { opacity: 0.85; font-weight: 300; }
        .page-header .badge-count {
            background: rgba(255,255,255,0.2);
            color: white;
            padding: 8px 20px;
            border-radius: 30px;
            font-size: 18px;
        }

        .form-entry-section {
            background: #f8faff;
            border-radius: 20px;
            padding: 25px 30px;
            margin-bottom: 30px;
            border: 1px solid #e8edf5;
            box-shadow: 0 5px 20px rgba(0,0,0,0.05);
            position: relative;
            overflow: hidden;
        }
        .form-entry-section::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: var(--primary-gradient);
        }
        .form-title-section {
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 20px;
        }
        .form-title-icon {
            width: 45px;
            height: 45px;
            background: var(--primary-gradient);
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-size: 20px;
        }
        .form-title {
            font-size: 22px;
            font-weight: 700;
            color: #2d3748;
            margin: 0;
        }
        .form-title small {
            font-weight: 400;
            font-size: 14px;
            color: #718096;
            display: block;
        }

        .search-result-item {
            cursor: pointer;
            padding: 12px 18px;
            border-bottom: 1px solid #edf2f7;
            transition: all 0.2s;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .search-result-item:hover {
            background: #ebf4ff;
            transform: translateX(5px);
        }
        .search-result-item:last-child { border-bottom: none; }
        .search-result-item .badge-select {
            background: var(--primary-gradient);
            color: white;
            padding: 4px 15px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
        }

        .status-badge {
            padding: 5px 14px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }
        .status-active { background: #c6f6d5; color: #22543d; }
        .status-inactive { background: #fed7d7; color: #9b2c2c; }

        .role-badge {
            padding: 4px 12px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        .role-authorizer { background: #bee3f8; color: #2a4365; }
        .role-admin { background: #e9d8fd; color: #44337a; }
        .role-viewer { background: #e2e8f0; color: #2d3748; }

        .stats-card {
            border: none;
            border-radius: 12px;
            transition: all 0.3s;
            cursor: default;
        }
        .stats-card:hover { transform: translateY(-5px); box-shadow: 0 10px 30px rgba(0,0,0,0.1); }
        .stats-card .card-body { padding: 20px; }
        .stats-card .stat-icon { font-size: 28px; opacity: 0.5; }
        .stats-card .stat-number { font-size: 28px; font-weight: 700; margin: 0; }
        .stats-card .stat-label { font-size: 13px; opacity: 0.8; margin: 0; }

        .btn-primary-custom {
            background: var(--primary-gradient);
            border: none;
            padding: 8px 22px;
            border-radius: 25px;
            font-weight: 600;
            color: white;
            transition: all 0.3s;
        }
        .btn-primary-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
            color: white;
        }

        .btn-success-custom {
            background: var(--success-gradient);
            border: none;
            padding: 8px 22px;
            border-radius: 25px;
            font-weight: 600;
            color: white;
            transition: all 0.3s;
        }
        .btn-success-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(17, 153, 142, 0.4);
            color: white;
        }

        /* Action Buttons */
        .btn-action {
            margin: 0 2px;
            padding: 5px 10px;
            font-size: 12px;
            border-radius: 6px;
            transition: all 0.2s;
        }
        .btn-action:hover {
            transform: scale(1.05);
        }
        .btn-active {
            background: #38a169;
            color: white;
            border: none;
        }
        .btn-active:hover {
            background: #2f855a;
            color: white;
        }
        .btn-disable {
            background: #e53e3e;
            color: white;
            border: none;
        }
        .btn-disable:hover {
            background: #c53030;
            color: white;
        }
        .btn-view {
            background: #3182ce;
            color: white;
            border: none;
        }
        .btn-view:hover {
            background: #2b6cb0;
            color: white;
        }
        .btn-edit {
            background: #805ad5;
            color: white;
            border: none;
        }
        .btn-edit:hover {
            background: #6b46c1;
            color: white;
        }
        .btn-delete {
            background: #e53e3e;
            color: white;
            border: none;
        }
        .btn-delete:hover {
            background: #c53030;
            color: white;
        }

        .table-custom {
            border-collapse: separate;
            border-spacing: 0;
        }
        .table-custom thead th {
            background: #2d3748;
            color: white;
            font-weight: 600;
            font-size: 13px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            padding: 12px 15px;
            border: none;
        }
        .table-custom tbody td {
            padding: 10px 15px;
            vertical-align: middle;
            border-color: #edf2f7;
        }
        .table-custom tbody tr:hover {
            background: #f7fafc;
        }

        .modal-header-custom {
            padding: 15px 25px;
            border-radius: 15px 15px 0 0;
            color: white;
        }
        .modal-header-custom .close {
            color: white;
            opacity: 0.8;
            text-shadow: none;
        }
        .modal-header-custom .close:hover { opacity: 1; }
        .modal-header-primary { background: var(--primary-gradient); }
        .modal-header-success { background: var(--success-gradient); }
        .modal-header-danger { background: var(--danger-gradient); }
        .modal-header-info { background: var(--info-gradient); }

        .modal-body-custom { padding: 25px; }
        .modal-footer-custom { padding: 15px 25px; border-top: 1px solid #edf2f7; }

        .form-control-custom {
            border: 2px solid #e2e8f0;
            border-radius: 10px;
            padding: 10px 15px;
            transition: all 0.3s;
        }
        .form-control-custom:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.15);
        }
        .form-control-custom[readonly] {
            background: #f7fafc;
            cursor: not-allowed;
        }
        .form-label {
            font-weight: 600;
            color: #2d3748;
            margin-bottom: 5px;
            font-size: 14px;
        }
        .form-label .required { color: #e53e3e; }

        .personnel-photo {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            object-fit: cover;
            border: 2px solid #e2e8f0;
        }
        .personnel-photo-lg {
            width: 100px;
            height: 100px;
            border-radius: 50%;
            object-fit: cover;
            border: 4px solid #667eea;
            box-shadow: 0 5px 20px rgba(102, 126, 234, 0.3);
        }
        .photo-placeholder {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            background: var(--primary-gradient);
            color: white;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
            font-size: 16px;
        }
        .photo-placeholder-lg {
            width: 100px;
            height: 100px;
            border-radius: 50%;
            background: var(--primary-gradient);
            color: white;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
            font-size: 36px;
            margin: 0 auto;
            box-shadow: 0 5px 20px rgba(102, 126, 234, 0.3);
        }

        .pagination-ys {
            padding: 15px;
            text-align: center;
        }
        .pagination-ys a, .pagination-ys span {
            padding: 8px 14px;
            margin: 0 3px;
            border: 1px solid #e2e8f0;
            border-radius: 6px;
            text-decoration: none;
            display: inline-block;
            font-size: 14px;
        }
        .pagination-ys span.current {
            background: var(--primary-gradient);
            color: white;
            border-color: #667eea;
        }
        .pagination-ys a:hover {
            background: #667eea;
            color: white;
            border-color: #667eea;
        }

        .toast-container { z-index: 9999; }

        @media (max-width: 768px) {
            .page-header { padding: 15px 20px; }
            .page-header h1 { font-size: 20px; }
            .form-entry-section { padding: 15px 20px; }
            .stats-card .stat-number { font-size: 20px; }
            .table-custom thead th { font-size: 11px; padding: 8px 10px; }
            .table-custom tbody td { padding: 8px 10px; font-size: 13px; }
            .btn-action { font-size: 11px; padding: 3px 8px; }
            .action-buttons { display: flex; flex-wrap: wrap; gap: 4px; justify-content: center; }
        }

        .empty-state {
            padding: 50px 20px;
            text-align: center;
        }
        .empty-state i { font-size: 48px; color: #a0aec0; }
        .empty-state h5 { color: #4a5568; margin-top: 15px; }
        .empty-state p { color: #718096; }

        .input-group-text-custom {
            background: #f7fafc;
            border: 2px solid #e2e8f0;
            border-right: none;
            border-radius: 10px 0 0 10px;
            padding: 10px 15px;
        }
        .input-group .form-control-custom {
            border-radius: 0 10px 10px 0;
        }
        .input-group .btn {
            border-radius: 0 10px 10px 0;
        }

        .status-dot {
            display: inline-block;
            width: 10px;
            height: 10px;
            border-radius: 50%;
            margin-right: 5px;
        }
        .status-dot-active { background: #38a169; }
        .status-dot-inactive { background: #e53e3e; }
        
        .action-buttons {
            display: flex;
            flex-wrap: wrap;
            gap: 4px;
            justify-content: center;
            align-items: center;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3">

        <!-- PAGE HEADER -->
        <div class="page-header d-flex justify-content-between align-items-center flex-wrap">
            <div>
                <h1><i class="fas fa-user-shield me-2"></i> Authorization Personnel</h1>
                <small>Manage personnel authorized to approve uniform stock entries</small>
            </div>
            <div>
                <span class="badge-count">
                    <i class="fas fa-users me-2"></i>
                    <asp:Label ID="lblTotalCount" runat="server" Text="0"></asp:Label>
                </span>
            </div>
        </div>

        <!-- ADD PERSONNEL SECTION -->
        <div class="form-entry-section">
            <div class="form-title-section">
                <div class="form-title-icon"><i class="fas fa-user-plus"></i></div>
                <div>
                    <div class="form-title">Add Authorization Personnel</div>
                    <small>Search and add personnel from the SLCG database</small>
                </div>
            </div>

            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearchPersonnel">
                <div class="row g-3">
                    <div class="col-md-7">
                        <label class="form-label"><i class="fas fa-search me-1"></i> Search Personnel</label>
                        <div class="input-group">
                            <span class="input-group-text input-group-text-custom"><i class="fas fa-user"></i></span>
                            <asp:TextBox ID="txtSearchPerson" runat="server" CssClass="form-control form-control-custom" 
                                placeholder="Search by NIC, Official No, or Name..." />
                            <asp:Button ID="btnSearchPersonnel" runat="server" Text="Search" CssClass="btn btn-primary-custom" 
                                OnClick="btnSearchPersonnel_Click" />
                            <asp:Button ID="btnClearSearch" runat="server" Text="Clear" CssClass="btn btn-secondary" 
                                OnClick="btnClearSearch_Click" />
                        </div>
                        <small class="text-muted">Search by Official No (EC 931869), NIC (800102227V), or Full Name</small>
                    </div>
                    <div class="col-md-5">
                        <label class="form-label"><i class="fas fa-user-check me-1"></i> Selected Personnel</label>
                        <div class="input-group">
                            <span class="input-group-text input-group-text-custom"><i class="fas fa-check-circle"></i></span>
                            <asp:TextBox ID="txtSelectedPerson" runat="server" CssClass="form-control form-control-custom" 
                                placeholder="Select a person from results" ReadOnly="true" />
                            <asp:HiddenField ID="hdnSelectedNIC" runat="server" Value="" />
                            <asp:HiddenField ID="hdnSelectedOfficialNo" runat="server" Value="" />
                            <asp:HiddenField ID="hdnSelectedName" runat="server" Value="" />
                            <asp:Button ID="btnAddPersonnel" runat="server" Text="Add" CssClass="btn btn-success-custom" 
                                OnClick="btnAddPersonnel_Click" />
                        </div>
                        <asp:Label ID="lblSelectedInfo" runat="server" CssClass="text-success mt-1" Visible="false">
                            <i class="fas fa-check-circle"></i> Selected: <span id="selectedNameDisplay"></span>
                        </asp:Label>
                    </div>
                </div>
            </asp:Panel>

            <!-- Search Results -->
            <asp:Panel ID="pnlSearchResults" runat="server" Visible="false" CssClass="mt-3 border rounded" style="max-height: 300px; overflow-y: auto;">
                <asp:GridView ID="gvSearchResults" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-striped table-hover mb-0" 
                    OnSelectedIndexChanged="gvSearchResults_SelectedIndexChanged" 
                    DataKeyNames="NATIONAL_ID">
                    <Columns>
                        <asp:TemplateField HeaderText="Photo" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Image ID="imgPhoto" runat="server" CssClass="personnel-photo" 
                                    ImageUrl='<%# GetPhotoUrl(Eval("NATIONAL_ID").ToString()) %>' 
                                    AlternateText="Photo" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" />
                        <asp:BoundField DataField="NATIONAL_ID" HeaderText="NIC" />
                        <asp:BoundField DataField="FULL_NAME" HeaderText="Full Name" />
                        <asp:BoundField DataField="RANK_RATE" HeaderText="Rank" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Select" 
                            ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-primary" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="fas fa-search"></i>
                            <h5>No Personnel Found</h5>
                            <p>Try a different search term or check the NIC number.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </asp:Panel>
        </div>

        <!-- SEARCH & FILTER SECTION -->
        <div class="card shadow-sm mb-4 border-0">
            <div class="card-body">
                <div class="row g-3 align-items-center">
                    <div class="col-md-7">
                        <div class="input-group">
                            <span class="input-group-text"><i class="fas fa-search"></i></span>
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                                placeholder="Search authorized personnel by Name, NIC, or Official No..." />
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary-custom" 
                                OnClick="btnSearch_Click" />
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-secondary" 
                                OnClick="btnRefresh_Click" />
                        </div>
                    </div>
                    <div class="col-md-5 text-md-end">
                        <asp:Button ID="btnViewAudit" runat="server" Text="Audit Log" CssClass="btn btn-info" 
                            OnClick="btnViewAudit_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- STATISTICS CARDS -->
        <div class="row g-3 mb-4">
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-primary text-white">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Total Personnel</p>
                            <p class="stat-number"><asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-users"></i></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-success text-white">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Active</p>
                            <p class="stat-number"><asp:Label ID="lblActive" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-check-circle"></i></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-warning text-dark">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Inactive</p>
                            <p class="stat-number"><asp:Label ID="lblInactive" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-user-clock"></i></div>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card stats-card bg-info text-white">
                    <div class="card-body d-flex justify-content-between align-items-center">
                        <div>
                            <p class="stat-label">Pending Auth</p>
                            <p class="stat-number"><asp:Label ID="lblPendingAuth" runat="server" Text="0"></asp:Label></p>
                        </div>
                        <div class="stat-icon"><i class="fas fa-inbox"></i></div>
                    </div>
                </div>
            </div>
        </div>

        <!-- PERSONNEL GRID -->
        <div class="card shadow-sm border-0">
            <div class="card-header bg-white py-3">
                <div class="d-flex justify-content-between align-items-center">
                    <h5 class="mb-0"><i class="fas fa-list me-2"></i> Authorized Personnel List</h5>
                    <span class="badge bg-secondary"><asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label> Records</span>
                </div>
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvPersonnel" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-custom table-hover mb-0" DataKeyNames="AuthID"
                    OnRowCommand="gvPersonnel_RowCommand" AllowPaging="True" PageSize="10"
                    OnPageIndexChanging="gvPersonnel_PageIndexChanging" 
                    OnRowDataBound="gvPersonnel_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="AuthID" HeaderText="#" ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" />
                        
                        <asp:BoundField DataField="OfficialNo" HeaderText="Official No" ItemStyle-Width="110px" />
                        
                        <asp:BoundField DataField="NationalID" HeaderText="NIC" ItemStyle-Width="110px" />
                        
                        <asp:TemplateField HeaderText="Photo" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Image ID="imgPersonnel" runat="server" CssClass="personnel-photo" 
                                    ImageUrl='<%# GetPhotoUrl(Eval("NationalID").ToString()) %>' 
                                    AlternateText="Photo" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                        
                        <asp:BoundField DataField="RankRate" HeaderText="Rank" ItemStyle-Width="100px" />
                        
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <span class='status-badge <%# Eval("Status").ToString() == "Active" ? "status-active" : "status-inactive" %>'>
                                    <span class='status-dot <%# Eval("Status").ToString() == "Active" ? "status-dot-active" : "status-dot-inactive" %>'></span>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Role" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <span class='role-badge role-<%# Eval("Role").ToString().ToLower() %>'>
                                    <i class="fas fa-<%# GetRoleIcon(Eval("Role").ToString()) %>"></i>
                                    <%# Eval("Role") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        
                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="280px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <div class="action-buttons">
                                    <!-- View Button -->
                                    <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-view btn-action" 
                                        CommandName="ViewRecord" CommandArgument='<%# Eval("AuthID") %>' title="View Details">
                                        <i class="fas fa-eye"></i>
                                    </asp:LinkButton>
                                    
                                    <!-- Edit Button -->
                                    <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-edit btn-action" 
                                        CommandName="EditRecord" CommandArgument='<%# Eval("AuthID") %>' title="Edit Personnel">
                                        <i class="fas fa-edit"></i>
                                    </asp:LinkButton>
                                    
                                    <!-- Active/Disable Button - Toggle Status -->
                                    <asp:LinkButton ID="btnToggleStatus" runat="server" 
                                        CssClass='<%# Eval("Status").ToString() == "Active" ? "btn btn-sm btn-disable btn-action" : "btn btn-sm btn-active btn-action" %>'
                                        CommandName="ToggleStatus" CommandArgument='<%# Eval("AuthID") %>' 
                                        OnClientClick='<%# "return confirmToggleStatus(this, \"" + Eval("FullName") + "\", \"" + Eval("Status") + "\", \"" + Eval("AuthID") + "\");" %>'
                                        title='<%# Eval("Status").ToString() == "Active" ? "Disable Personnel" : "Activate Personnel" %>'>
                                        <i class='fas <%# Eval("Status").ToString() == "Active" ? "fa-ban" : "fa-check-circle" %>'></i>
                                        <%# Eval("Status").ToString() == "Active" ? "Disable" : "Activate" %>
                                    </asp:LinkButton>
                                    
                                    <!-- Delete Button -->
                                    <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-delete btn-action" 
                                        CommandName="DeleteRecord" CommandArgument='<%# Eval("AuthID") %>' 
                                        OnClientClick='<%# "return confirmDelete(this, \"" + Eval("FullName") + "\", \"" + Eval("AuthID") + "\");" %>'
                                        title="Remove Personnel">
                                        <i class="fas fa-trash-alt"></i>
                                    </asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="bg-dark text-white" />
                    <PagerStyle CssClass="pagination-ys" />
                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="fas fa-users"></i>
                            <h5>No Authorized Personnel</h5>
                            <p>Search and add personnel using the form above.</p>
                            <button class="btn btn-success-custom btn-sm" onclick="document.getElementById('<%= txtSearchPerson.ClientID %>').focus();">
                                <i class="fas fa-user-plus"></i> Add Personnel
                            </button>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- VIEW MODAL -->
    <div class="modal fade" id="viewModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-info modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-id-card me-2"></i> Personnel Details</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body modal-body-custom" id="viewContent">
                    <div class="text-center p-5">
                        <i class="fas fa-spinner fa-spin fa-2x text-muted"></i>
                        <p class="mt-2">Loading details...</p>
                    </div>
                </div>
                <div class="modal-footer modal-footer-custom">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        <i class="fas fa-times"></i> Close
                    </button>
                </div>
            </div>
        </div>
    </div>

    <!-- EDIT MODAL -->
    <div class="modal fade" id="editModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header modal-header-primary modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-edit me-2"></i> Edit Personnel</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body modal-body-custom">
                    <asp:HiddenField ID="hdnEditID" runat="server" Value="0" />
                    
                    <div class="text-center mb-4">
                        <asp:Image ID="imgEditPhoto" runat="server" CssClass="personnel-photo-lg" style="display:none;" />
                        <asp:Label ID="lblEditPlaceholder" runat="server" CssClass="photo-placeholder-lg" Text="?" style="display:none;"></asp:Label>
                    </div>

                    <div class="row g-3">
                        <div class="col-12">
                            <label class="form-label"><i class="fas fa-user me-1"></i> Full Name</label>
                            <asp:TextBox ID="txtEditName" runat="server" CssClass="form-control form-control-custom" ReadOnly="true" />
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label"><i class="fas fa-id-card me-1"></i> NIC</label>
                            <asp:TextBox ID="txtEditNIC" runat="server" CssClass="form-control form-control-custom" ReadOnly="true" />
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label"><i class="fas fa-briefcase me-1"></i> Rank</label>
                            <asp:TextBox ID="txtEditRank" runat="server" CssClass="form-control form-control-custom" ReadOnly="true" />
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label"><i class="fas fa-toggle-on me-1"></i> Status <span class="required">*</span></label>
                            <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-control form-control-custom">
                                <asp:ListItem Value="Active">Active</asp:ListItem>
                                <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 col-md-6">
                            <label class="form-label"><i class="fas fa-user-tag me-1"></i> Role <span class="required">*</span></label>
                            <asp:DropDownList ID="ddlEditRole" runat="server" CssClass="form-control form-control-custom">
                                <asp:ListItem Value="Authorizer">Authorizer</asp:ListItem>
                                <asp:ListItem Value="Admin">Admin</asp:ListItem>
                                <asp:ListItem Value="Viewer">Viewer</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer modal-footer-custom">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        <i class="fas fa-times"></i> Cancel
                    </button>
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Personnel" CssClass="btn btn-primary-custom" 
                        OnClick="btnUpdate_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- AUDIT MODAL -->
    <div class="modal fade" id="auditModal" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header bg-dark text-white modal-header-custom">
                    <h5 class="modal-title"><i class="fas fa-history me-2"></i> Audit Log</h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body modal-body-custom" id="auditContent" style="max-height: 500px; overflow-y: auto;">
                    <div class="text-center p-5">
                        <i class="fas fa-spinner fa-spin fa-2x text-muted"></i>
                        <p class="mt-2">Loading audit logs...</p>
                    </div>
                </div>
                <div class="modal-footer modal-footer-custom">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        <i class="fas fa-times"></i> Close
                    </button>
                </div>
            </div>
        </div>
    </div>

    <!-- TOAST CONTAINER -->
    <div class="toast-container position-fixed bottom-0 end-0 p-3"></div>

    <!-- SCRIPTS -->
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        // ============================================================
        // CONFIRM DELETE
        // ============================================================
        function confirmDelete(button, name, authID) {
            event.preventDefault();
            
            Swal.fire({
                title: 'Remove Personnel',
                html: 'Are you sure you want to remove <strong>' + name + '</strong> from authorization personnel?',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Yes, Remove',
                cancelButtonText: 'Cancel',
                reverseButtons: true
            }).then((result) => {
                if (result.isConfirmed) {
                    __doPostBack('DeleteRecord', authID);
                }
            });
            return false;
        }

        // ============================================================
        // CONFIRM TOGGLE STATUS (Active/Disable)
        // ============================================================
        function confirmToggleStatus(button, name, currentStatus, authID) {
            event.preventDefault();
            
            var newStatus = currentStatus === 'Active' ? 'Disable' : 'Activate';
            var color = currentStatus === 'Active' ? '#e53e3e' : '#38a169';
            var title = currentStatus === 'Active' ? 'Disable Personnel' : 'Activate Personnel';
            var message = currentStatus === 'Active' ? 
                'Are you sure you want to <strong>disable</strong> ' + name + '? They will no longer be able to authorize stock entries.' :
                'Are you sure you want to <strong>activate</strong> ' + name + '? They will be able to authorize stock entries.';

            Swal.fire({
                title: title,
                html: message,
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: color,
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Yes, ' + newStatus,
                cancelButtonText: 'Cancel',
                reverseButtons: true
            }).then((result) => {
                if (result.isConfirmed) {
                    __doPostBack('ToggleStatus', authID);
                }
            });
            return false;
        }

        // ============================================================
        // SHOW MODALS
        // ============================================================
        function showEditModal() {
            $('#editModal').modal('show');
        }

        function showViewModal() {
            $('#viewModal').modal('show');
        }

        function showAuditModal() {
            $('#auditModal').modal('show');
        }

        // ============================================================
        // NOTIFICATIONS
        // ============================================================
        function showSuccessMessage(message) {
            Swal.fire({
                icon: 'success',
                title: 'Success!',
                text: message,
                timer: 2500,
                showConfirmButton: false,
                position: 'top-end',
                toast: true
            });
        }

        function showErrorMessage(message) {
            Swal.fire({
                icon: 'error',
                title: 'Error!',
                text: message,
                timer: 3000,
                showConfirmButton: true
            });
        }

        // ============================================================
        // KEYBOARD SHORTCUTS
        // ============================================================
        $(document).ready(function() {
            $('#<%= txtSearchPerson.ClientID %>').keypress(function(e) {
                if (e.which === 13) {
                    e.preventDefault();
                    $('#<%= btnSearchPersonnel.ClientID %>').click();
                }
            });
            
            $('#<%= txtSearch.ClientID %>').keypress(function(e) {
                if (e.which === 13) {
                    e.preventDefault();
                    $('#<%= btnSearch.ClientID %>').click();
                }
            });

            $('#<%= txtSearchPerson.ClientID %>').focus();
        });
    </script>
</asp:Content>