<%@ Page Title="Set Bill Approval Authority - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Officer_Setup.aspx.cs" Inherits="CG_Dashboard.Bill_Officer_Setup" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .bill-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            overflow: hidden;
            background: #ffffff;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header {
            background: #f3f7fb !important;
            color: #0d3b66 !important;
            border-bottom: 1px solid #d5e2ec !important;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .bill-section-title,
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .text-primary {
            font-weight: 700;
            color: #0d3b66 !important;
            font-size: 1.05rem;
        }
        .bill-form .form-control {
            width: 100% !important;
            min-height: 38px;
            border-radius: 7px;
            border: 1px solid #c5d4e2;
        }
        .bill-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.82rem;
            white-space: nowrap;
            border-color: #144d82 !important;
        }
        .bill-table td {
            vertical-align: middle !important;
            font-size: 0.86rem;
        }
        .bill-kpi {
            border-radius: 10px;
            border: 1px solid #d5e2ec;
            background: #fff;
            padding: 0.9rem 1.15rem;
        }
        .assign-step-box {
            border: 1px solid #e1ebf4;
            border-radius: 10px;
            background: #f9fbfd;
            padding: 0.9rem 1rem;
            margin-bottom: 1rem;
        }
        .assign-step-badge {
            display: inline-block;
            background: #0d3b66;
            color: #ffffff;
            font-size: 0.72rem;
            font-weight: 700;
            padding: 2px 8px;
            border-radius: 999px;
            margin-right: 6px;
            vertical-align: middle;
        }
        .role-choice-card {
            display: block;
            width: 100%;
            text-align: left;
            border: 2px solid #cfdbe6;
            border-radius: 10px;
            padding: 0.75rem 0.9rem;
            background: #ffffff;
            color: #1e293b;
            transition: all 0.15s ease;
            text-decoration: none !important;
        }
        .role-choice-card:hover {
            border-color: #0d3b66;
            background: #f3f8fd;
            color: #0d3b66;
        }
        .role-choice-card.active {
            border-color: #0d3b66;
            background: #e8f2fc;
            color: #0d3b66;
            box-shadow: 0 0 0 2px rgba(13, 59, 102, 0.12);
        }
        .level-choice-btn {
            display: flex;
            justify-content: space-between;
            align-items: center;
            width: 100%;
            text-align: left;
            border: 2px solid #cfdbe6;
            border-radius: 8px;
            padding: 0.55rem 0.85rem;
            margin-bottom: 0.5rem;
            background: #ffffff;
            color: #1e293b;
            font-weight: 600;
            font-size: 0.9rem;
            text-decoration: none !important;
            transition: all 0.15s ease;
        }
        .level-choice-btn:last-child {
            margin-bottom: 0;
        }
        .level-choice-btn:hover {
            border-color: #0d3b66;
            background: #f3f8fd;
            color: #0d3b66;
        }
        .level-choice-btn.active {
            border-color: #0d3b66;
            background: #0d3b66;
            color: #ffffff;
        }
        .level-choice-btn.active .badge {
            background: #ffffff !important;
            color: #0d3b66 !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-user-shield mr-2 text-warning"></i>Set Bill Approval Authority
                </h3>
                <small class="text-muted">Designate officers authorized to certify bills and grant bill payment approvals</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Bill_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Bill Management
                </a>
                <a href="Bill_Register.aspx" class="btn btn-sm btn-outline-secondary font-weight-bold mr-2">
                    <i class="fas fa-file-medical mr-1"></i> Register Bill
                </a>
                <a href="Bill_Approval.aspx" class="btn btn-sm btn-outline-warning font-weight-bold mr-2">
                    <i class="fas fa-check-double mr-1"></i> Grant Bill Approval
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </asp:Panel>

        <!-- KPI STRIP -->
        <div class="row mb-4">
            <div class="col-md-6 mb-2 mb-md-0">
                <div class="bill-kpi border-left border-primary" style="border-left-width: 4px !important;">
                    <div class="small font-weight-bold text-uppercase text-muted">Active Certifying Officers</div>
                    <div class="h3 font-weight-bold text-primary mb-0"><asp:Label ID="lblCertifyingCount" runat="server" Text="0" /></div>
                    <small class="text-muted">Designated to certify registered bills</small>
                </div>
            </div>
            <div class="col-md-6">
                <div class="bill-kpi border-left border-warning" style="border-left-width: 4px !important;">
                    <div class="small font-weight-bold text-uppercase text-muted">Active Approving Officers</div>
                    <div class="h3 font-weight-bold text-warning mb-0"><asp:Label ID="lblApprovingCount" runat="server" Text="0" /></div>
                    <small class="text-muted"><asp:Label ID="lblApprovalLevelBreakdown" runat="server" Text="Designated to grant or reject bill payment approvals" /></small>
                </div>
            </div>
        </div>

        <div class="row">
            <!-- LEFT: ASSIGN OFFICER -->
            <div class="col-lg-5 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3">
                        <h5 class="mb-0 bill-section-title">
                            <i class="fas fa-user-plus mr-2 text-primary"></i>Assign Bill Officer
                        </h5>
                    </div>
                    <div class="card-body bill-form">
                        <!-- STEP 1: CHOOSE ROLE (CERTIFY OR APPROVE) -->
                        <div class="assign-step-box">
                            <div class="mb-2">
                                <span class="assign-step-badge">STEP 1</span>
                                <span class="font-weight-bold small text-uppercase text-dark">Select Officer Role <span class="text-danger">*</span></span>
                            </div>
                            <div class="row">
                                <div class="col-sm-6 mb-2 mb-sm-0">
                                    <asp:LinkButton ID="lnkSelectCertifying" runat="server" CausesValidation="false"
                                        CssClass="role-choice-card" OnClick="lnkSelectCertifying_Click">
                                        <div class="d-flex align-items-center">
                                            <i class="fas fa-stamp fa-lg text-primary mr-2"></i>
                                            <div>
                                                <div class="font-weight-bold">Certify Bill</div>
                                                <small class="text-muted">Certifying Officer</small>
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </div>
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="lnkSelectApproving" runat="server" CausesValidation="false"
                                        CssClass="role-choice-card" OnClick="lnkSelectApproving_Click">
                                        <div class="d-flex align-items-center">
                                            <i class="fas fa-check-double fa-lg text-warning mr-2"></i>
                                            <div>
                                                <div class="font-weight-bold">Grant Approval</div>
                                                <small class="text-muted">Approving Officer</small>
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>

                        <asp:Panel ID="pnlRolePrompt" runat="server" CssClass="alert alert-light border text-muted small mb-0">
                            <i class="fas fa-hand-pointer mr-1 text-primary"></i>
                            Select <strong>Certify Bill</strong> or <strong>Grant Approval</strong> above to proceed.
                        </asp:Panel>

                        <!-- STEP 2 (APPROVING ONLY): SELECT APPROVAL LEVEL -->
                        <asp:Panel ID="pnlApprovalLevelSelect" runat="server" Visible="false" CssClass="assign-step-box">
                            <div class="mb-2">
                                <span class="assign-step-badge">STEP 2</span>
                                <span class="font-weight-bold small text-uppercase text-dark">Select Approval Level <span class="text-danger">*</span></span>
                            </div>
                            <asp:Repeater ID="rptApprovalLevels" runat="server" OnItemCommand="rptApprovalLevels_ItemCommand">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkLevelChoice" runat="server" CausesValidation="false"
                                        CommandName="SelectLevel" CommandArgument='<%# Eval("Level") %>'
                                        CssClass='<%# Convert.ToBoolean(Eval("IsSelected")) ? "level-choice-btn active" : "level-choice-btn" %>'>
                                        <span>
                                            <i class='<%# Convert.ToBoolean(Eval("IsSelected")) ? "fas fa-check-circle mr-2" : "far fa-circle mr-2" %>'></i>
                                            <%# Eval("DisplayText") %>
                                        </span>
                                        <span class="badge badge-light border"><%# Eval("ActiveCount") %> active</span>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Panel ID="pnlLevelPrompt" runat="server" CssClass="small text-muted mt-2 mb-0">
                                <i class="fas fa-arrow-up mr-1 text-primary"></i>Choose an approval level above to allocate officers.
                            </asp:Panel>
                        </asp:Panel>

                        <!-- STEP 2 / 3: ALLOCATE OFFICER -->
                        <asp:Panel ID="pnlOfficerAllocate" runat="server" Visible="false" CssClass="assign-step-box mb-0">
                            <div class="mb-2">
                                <span class="assign-step-badge"><asp:Literal ID="litAllocateStepNo" runat="server" Text="STEP 2" /></span>
                                <span class="font-weight-bold small text-uppercase text-dark">
                                    <asp:Literal ID="litAllocateStepTitle" runat="server" Text="Allocate Officer" />
                                    <span class="text-danger">*</span>
                                </span>
                            </div>

                            <asp:Panel ID="pnlOfficerSearch" runat="server" DefaultButton="btnSearchOfficer" CssClass="mb-3">
                                <label class="small font-weight-bold text-muted mb-1">Search Active Officer (Name, Official No, Login ID, or NIC)</label>
                                <div class="d-flex">
                                    <asp:TextBox ID="txtSearchOfficer" runat="server" CssClass="form-control mr-2" MaxLength="80" placeholder="Type name, Official No (e.g. 2860), or NIC..."></asp:TextBox>
                                    <asp:Button ID="btnSearchOfficer" runat="server" Text="Search" CssClass="btn btn-outline-primary font-weight-bold mr-1" OnClick="btnSearchOfficer_Click" CausesValidation="false" />
                                    <asp:Button ID="btnShowAllOfficers" runat="server" Text="All" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnShowAllOfficers_Click" CausesValidation="false" />
                                </div>
                            </asp:Panel>

                            <div class="mb-3">
                                <label class="small font-weight-bold text-muted mb-1">Select Officer <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlCandidateOfficers" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>

                            <asp:Button ID="btnAssignOfficer" runat="server" Text="Assign Officer" CssClass="btn btn-primary font-weight-bold btn-block w-100" OnClick="btnAssignOfficer_Click" />
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <!-- RIGHT: ASSIGNED OFFICERS TABLE -->
            <div class="col-lg-7 mb-4">
                <div class="card bill-card shadow-sm h-100">
                    <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                        <h5 class="mb-2 mb-md-0 bill-section-title">
                            <i class="fas fa-users-cog mr-2 text-primary"></i>Assigned Bill Officers
                        </h5>
                        <asp:DropDownList ID="ddlRoleFilter" runat="server" CssClass="form-control form-control-sm" Style="width:180px;"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlRoleFilter_SelectedIndexChanged">
                            <asp:ListItem Text="All Roles" Value="All" />
                            <asp:ListItem Text="Certifying Officers" Value="Certifying" />
                            <asp:ListItem Text="Approving Officers" Value="Approving" />
                        </asp:DropDownList>
                    </div>
                    <div class="card-body p-0">
                        <div class="table-responsive">
                            <asp:GridView ID="gvDesignatedOfficers" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm table-bordered table-hover bill-table mb-0"
                                DataKeyNames="OfficerAssignID" OnRowCommand="gvDesignatedOfficers_RowCommand"
                                EmptyDataText="No officers assigned yet. Use the form on the left to assign Certifying or Approving officers.">
                                <Columns>
                                    <asp:BoundField DataField="OfficerAssignID" HeaderText="ID" />
                                    <asp:TemplateField HeaderText="Role">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToString(Eval("OfficerRole")) == "Approving" ? "badge badge-warning bg-warning text-dark" : "badge badge-primary bg-primary text-white" %>'>
                                                <%# Convert.ToString(Eval("OfficerRole")) == "Approving" ? "Grant Approval" : "Certify Bill" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Level">
                                        <ItemTemplate>
                                            <%# Convert.ToString(Eval("OfficerRole")) == "Approving"
                                                ? ("<span class=\"badge badge-info bg-info text-white\">Level " + Eval("ApprovalLevel") + "</span>")
                                                : "<span class=\"text-muted\">-</span>" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="OfficialNo" HeaderText="Official No" />
                                    <asp:BoundField DataField="OfficerName" HeaderText="Officer Name" />
                                    <asp:BoundField DataField="LoginID" HeaderText="Login ID" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success bg-success text-white" : "badge badge-secondary bg-secondary text-white" %>'>
                                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleOfficer" CommandArgument='<%# Eval("OfficerAssignID") %>'
                                                CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false" ToolTip="Activate / Deactivate">
                                                <i class="fas fa-power-off"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lnkRemove" runat="server" CommandName="RemoveOfficer" CommandArgument='<%# Eval("OfficerAssignID") %>'
                                                CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                                OnClientClick="return confirm('Remove this officer assignment?');">
                                                <i class="fas fa-trash"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
