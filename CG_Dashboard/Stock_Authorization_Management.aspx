<%@ Page Title="Bar Authorization Officers" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Stock_Authorization_Management.aspx.cs" Inherits="CG_Dashboard.Stock_Authorization_Management" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .bar-auth-mgmt-wrap { max-width: 1380px; margin: 0 auto; }
        .bar-auth-mgmt-header {
            background: linear-gradient(135deg, #0d2a45 0%, #165b7b 100%);
            color: #fff;
            border-radius: 12px;
            padding: 1.25rem 1.5rem;
            box-shadow: 0 8px 20px rgba(13, 42, 69, 0.14);
        }
        .bar-auth-kpi {
            border-radius: 10px;
            border: 1px solid #d9e2ec;
            background: #fff;
            padding: 1rem 1.15rem;
            box-shadow: 0 4px 12px rgba(15, 23, 42, 0.04);
            height: 100%;
        }
        .bar-auth-kpi-title { font-size: 0.78rem; font-weight: 700; text-transform: uppercase; letter-spacing: 0.4px; color: #627d98; }
        .bar-auth-kpi-val { font-size: 1.65rem; font-weight: 700; color: #102a43; line-height: 1.2; margin: 0.25rem 0; }
        .bar-auth-label { display: block; font-size: 0.85rem; font-weight: 600; color: #334e68; margin-bottom: 6px; }
        .bar-auth-form .form-control { width: 100%; height: 38px; display: block; border-radius: 6px; }
        .bar-auth-form .input-group { width: 100%; display: flex; flex-wrap: nowrap; }
        .bar-auth-form .input-group > .form-control { width: 1%; flex: 1 1 auto; }
    </style>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-3 px-lg-4 mt-3 bar-auth-mgmt-wrap">
        <!-- HEADER -->
        <div class="bar-auth-mgmt-header d-flex flex-wrap justify-content-between align-items-center mb-4">
            <div class="mb-2 mb-md-0">
                <h3 class="mb-1 font-weight-bold"><i class="fas fa-user-shield mr-2"></i>Bar Stock Authorization Officers</h3>
                <div class="small" style="opacity: 0.9;">Assign, review, and manage officers authorized to approve or reject Bar Stock On-Charge invoices.</div>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Officer_Bar_Stock_Authorization.aspx" class="btn btn-light btn-sm font-weight-bold mr-2 mb-1">
                    <i class="fas fa-clipboard-check mr-1 text-primary"></i> Officers' Bar Queue
                </a>
                <a href="Senior_Sailors_Bar_Stock_Authorization.aspx" class="btn btn-light btn-sm font-weight-bold mr-2 mb-1">
                    <i class="fas fa-clipboard-check mr-1 text-info"></i> Senior Sailors' Bar Queue
                </a>
                <a href="Permission_Management.aspx" class="btn btn-outline-light btn-sm mb-1">
                    <i class="fas fa-sliders-h mr-1"></i> Full Permission Matrix
                </a>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="d-block mb-3" />

        <!-- KPI STRIP -->
        <div class="row mb-4">
            <div class="col-sm-6 col-lg-3 mb-3 mb-lg-0">
                <div class="bar-auth-kpi border-left border-primary" style="border-left-width: 4px !important;">
                    <div class="bar-auth-kpi-title">Officers' Bar Authorizers</div>
                    <div class="bar-auth-kpi-val"><asp:Label ID="lblOfficersAuthCount" runat="server" Text="0" /></div>
                    <div class="small text-muted">Active eligible officers with Approve/Reject rights</div>
                </div>
            </div>
            <div class="col-sm-6 col-lg-3 mb-3 mb-lg-0">
                <div class="bar-auth-kpi border-left border-warning" style="border-left-width: 4px !important;">
                    <div class="bar-auth-kpi-title">Officers' Bar Pending</div>
                    <div class="bar-auth-kpi-val"><asp:Label ID="lblOfficersPendingCount" runat="server" Text="0" /></div>
                    <div class="small text-muted">On-charge invoices awaiting authorization</div>
                </div>
            </div>
            <div class="col-sm-6 col-lg-3 mb-3 mb-sm-0">
                <div class="bar-auth-kpi border-left border-info" style="border-left-width: 4px !important;">
                    <div class="bar-auth-kpi-title">Senior Sailors' Bar Authorizers</div>
                    <div class="bar-auth-kpi-val"><asp:Label ID="lblSailorsAuthCount" runat="server" Text="0" /></div>
                    <div class="small text-muted">Active eligible officers with Approve/Reject rights</div>
                </div>
            </div>
            <div class="col-sm-6 col-lg-3">
                <div class="bar-auth-kpi border-left border-warning" style="border-left-width: 4px !important;">
                    <div class="bar-auth-kpi-title">Senior Sailors' Bar Pending</div>
                    <div class="bar-auth-kpi-val"><asp:Label ID="lblSailorsPendingCount" runat="server" Text="0" /></div>
                    <div class="small text-muted">On-charge invoices awaiting authorization</div>
                </div>
            </div>
        </div>

        <div class="row">
            <!-- LEFT: ASSIGN AUTHORIZING OFFICER -->
            <div class="col-md-5 mb-4">
                <div class="card shadow-sm h-100 bar-auth-form">
                    <div class="card-header bg-primary text-white font-weight-bold py-2">
                        <i class="fas fa-user-plus mr-1"></i> Assign Bar Authorization Officer
                    </div>
                    <div class="card-body">
                        <div class="alert alert-light border small text-muted mb-3">
                            <strong>Eligibility Policy:</strong> Only active <strong>Officer (OCGN)</strong> personnel in HRMS with an active CG Dashboard login can be assigned. Separation of duties still prevents an officer from approving an invoice they submitted themselves.
                        </div>

                        <asp:Panel ID="pnlOfficerSearch" runat="server" DefaultButton="btnSearchOfficer" CssClass="mb-3">
                            <label class="bar-auth-label" for="<%= txtSearchOfficer.ClientID %>">1. Find Active Officer (Name, Official No, Login ID, or NIC)</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtSearchOfficer" runat="server" CssClass="form-control" MaxLength="80" placeholder="Type name, Official No (e.g. 2860), or NIC..." />
                                <div class="input-group-append">
                                    <asp:Button ID="btnSearchOfficer" runat="server" Text="Search" CssClass="btn btn-outline-primary font-weight-bold" OnClick="btnSearchOfficer_Click" />
                                    <asp:Button ID="btnClearSearch" runat="server" Text="All" CssClass="btn btn-outline-secondary" OnClick="btnClearSearch_Click" CausesValidation="false" ToolTip="Show all eligible active officers" />
                                </div>
                            </div>
                            <asp:Label ID="lblSearchHint" runat="server" Visible="false" CssClass="small d-block mt-2" />
                        </asp:Panel>

                        <div class="mb-3">
                            <label class="bar-auth-label" for="<%= ddlCandidateOfficer.ClientID %>">2. Select Officer <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlCandidateOfficer" runat="server" CssClass="form-control" />
                        </div>

                        <div class="row">
                            <div class="col-sm-6 mb-3">
                                <label class="bar-auth-label" for="<%= ddlAssignBar.ClientID %>">3. Bar System <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlAssignBar" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Officers">Officers' Bar</asp:ListItem>
                                    <asp:ListItem Value="SeniorSailors">Senior Sailors' Bar</asp:ListItem>
                                    <asp:ListItem Value="Both">Both Bars</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-6 mb-3">
                                <label class="bar-auth-label" for="<%= ddlAssignLevel.ClientID %>">4. Role Level <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlAssignLevel" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Authorizer">Full Authorizer (Approve &amp; Reject)</asp:ListItem>
                                    <asp:ListItem Value="Viewer">Reviewer Only (View Queue)</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="mb-3">
                            <label class="bar-auth-label" for="<%= txtAssignReason.ClientID %>">5. Assignment Reference / Remarks (optional)</label>
                            <asp:TextBox ID="txtAssignReason" runat="server" CssClass="form-control" MaxLength="250" placeholder="e.g. Appointed Bar President / Mess Committee Order" />
                        </div>

                        <asp:Button ID="btnAssignOfficer" runat="server" Text="Assign Authorization Officer" CssClass="btn btn-success btn-block w-100 font-weight-bold" OnClick="btnAssignOfficer_Click" />
                    </div>
                </div>
            </div>

            <!-- RIGHT: ASSIGNED OFFICERS LIST -->
            <div class="col-md-7 mb-4">
                <div class="card shadow-sm h-100 bar-auth-form">
                    <div class="card-header bg-light d-flex flex-wrap justify-content-between align-items-center py-2">
                        <strong class="text-dark"><i class="fas fa-users-cog mr-1 text-primary"></i> Assigned Bar Authorization Officers</strong>
                        <div style="min-width: 190px;">
                            <asp:DropDownList ID="ddlFilterBar" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterBar_SelectedIndexChanged">
                                <asp:ListItem Value="All">All Bar Systems</asp:ListItem>
                                <asp:ListItem Value="Officers">Officers' Bar Only</asp:ListItem>
                                <asp:ListItem Value="SeniorSailors">Senior Sailors' Bar Only</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="card-body p-0 table-responsive">
                        <asp:GridView ID="gvAssignedOfficers" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0" OnRowCommand="gvAssignedOfficers_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Officer">
                                    <ItemTemplate>
                                        <div class="font-weight-bold"><%# Server.HtmlEncode(Convert.ToString(Eval("OfficerName"))) %></div>
                                        <small class="text-muted">
                                            <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("OfficialNumber"))) ? "" : Server.HtmlEncode(Convert.ToString(Eval("OfficialNumber"))) + " &bull; " %>
                                            NIC: <%# Server.HtmlEncode(Convert.ToString(Eval("NIC_Number"))) %>
                                        </small>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bar">
                                    <ItemTemplate>
                                        <span class='badge <%# Convert.ToString(Eval("BarSystem")) == "Officers" ? "badge-primary" : "badge-info" %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("BarLabel"))) %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Role">
                                    <ItemTemplate>
                                        <span class='badge <%# Convert.ToBoolean(Eval("AllowActions")) ? "badge-success" : "badge-secondary" %>'>
                                            <%# Convert.ToBoolean(Eval("AllowActions")) ? "Authorizer (Approve/Reject)" : "View Only" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Eligibility">
                                    <ItemTemplate>
                                        <span class='badge <%# Convert.ToInt32(Eval("IsEligible")) == 1 ? "badge-light border border-success text-success" : "badge-danger" %>'>
                                            <%# Convert.ToInt32(Eval("IsEligible")) == 1 ? "Active Officer" : Server.HtmlEncode(Convert.ToString(Eval("AccountStatus")) + " / " + Convert.ToString(Eval("Availability"))) %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnMakeAuthorizer" runat="server" CommandName="SetAuthorizer"
                                            CommandArgument='<%# Eval("BarSystem") + "|" + Eval("NIC_Number") %>'
                                            Visible='<%# !Convert.ToBoolean(Eval("AllowActions")) %>'
                                            CssClass="btn btn-xs btn-sm btn-outline-success py-0 mr-1" Text="Grant Approve" />
                                        <asp:LinkButton ID="btnMakeViewer" runat="server" CommandName="SetViewer"
                                            CommandArgument='<%# Eval("BarSystem") + "|" + Eval("NIC_Number") %>'
                                            Visible='<%# Convert.ToBoolean(Eval("AllowActions")) %>'
                                            CssClass="btn btn-xs btn-sm btn-outline-secondary py-0 mr-1" Text="View Only" />
                                        <asp:LinkButton ID="btnRevoke" runat="server" CommandName="Revoke"
                                            CommandArgument='<%# Eval("BarSystem") + "|" + Eval("NIC_Number") %>'
                                            OnClientClick="return confirm('Revoke stock authorization permission for this officer?');"
                                            CssClass="btn btn-xs btn-sm btn-outline-danger py-0" Text="Revoke" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">
                                    <i class="fas fa-user-slash fa-2x mb-2 d-block"></i>
                                    No Bar Authorization Officers assigned yet. Use the form on the left to assign an active officer.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- AUDIT TRAIL -->
        <div class="card shadow-sm mb-4">
            <div class="card-header bg-light font-weight-bold py-2">
                <i class="fas fa-history mr-1 text-secondary"></i> Recent Authorization Assignment History
            </div>
            <div class="table-responsive">
                <asp:GridView ID="gvAuditHistory" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped mb-0">
                    <Columns>
                        <asp:BoundField DataField="PerformedDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:BoundField DataField="TargetLoginID" HeaderText="Officer Login / NIC" HtmlEncode="true" />
                        <asp:BoundField DataField="PermissionDetails" HeaderText="Change Details" HtmlEncode="true" />
                        <asp:BoundField DataField="PerformedBy" HeaderText="Assigned By" HtmlEncode="true" />
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" HtmlEncode="true" />
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="p-3 text-center text-muted">No bar authorization permission changes recorded yet.</div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
