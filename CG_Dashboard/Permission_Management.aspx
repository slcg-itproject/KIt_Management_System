<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Permission_Management.aspx.cs" Inherits="CG_Dashboard.Permission_Management" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 border-bottom pb-2" style="gap:10px;">
            <h3 class="text-primary mb-0"><i class="fas fa-user-shield mr-2"></i> User Approval, Role &amp; Permission Management</h3>
            <div class="btn-group" role="group" aria-label="Permission Management Views">
                <asp:Button ID="btnTabUserAccess" runat="server" Text="User Approval &amp; Role Assignment" CssClass="btn btn-primary font-weight-bold" OnClick="btnTabUserAccess_Click" CausesValidation="false" />
                <asp:Button ID="btnTabRoleBuilder" runat="server" Text="Create &amp; Manage User Roles" CssClass="btn btn-outline-primary font-weight-bold" OnClick="btnTabRoleBuilder_Click" CausesValidation="false" />
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="font-weight-bold d-block mb-3"></asp:Label>

        <asp:Panel ID="pnlUserAccessTab" runat="server">

        <!-- SEARCH USER SECTION -->
        <div class="card shadow-sm mb-4">
            <div class="card-header bg-light py-2">
                <strong class="text-dark"><i class="fas fa-search me-1"></i> Search and Select User</strong>
            </div>
            <div class="card-body">
                <div class="row g-2 align-items-center">
                    <div class="col-md-5">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by NIC, Login ID, Email or Name..."></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Search User" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" />
                    </div>
                </div>

                <div class="table-responsive mt-3">
                    <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-bordered table-sm" OnRowCommand="gvResults_RowCommand" DataKeyNames="Login_ID">
                        <HeaderStyle CssClass="table-dark" />
                        <Columns>
                            <asp:BoundField DataField="Login_ID" HeaderText="Login ID" />
                            <asp:BoundField DataField="NIC_Number" HeaderText="NIC" />
                            <asp:BoundField DataField="Name_with_Initials" HeaderText="Full Name" />
                            <asp:BoundField DataField="email" HeaderText="Email" />
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <asp:Button ID="btnSelect" runat="server" Text="Manage" CommandName="SelectUser" CssClass="btn btn-sm btn-outline-primary" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <div class="card shadow-sm mb-4 d-none" style="display:none;"><div class="card-body">
            <h5>Interface department classification</h5>
            <p>Assign a department to a discovered interface. Existing user permissions are preserved.</p>
            <asp:DropDownList ID="ddlClassifyPage" runat="server" CssClass="form-select mb-2" />
            <asp:TextBox ID="txtClassifyDepartment" runat="server" CssClass="form-control mb-2" MaxLength="200" placeholder="Department or module name" />
            <asp:Button ID="btnClassify" runat="server" Text="Save department" CssClass="btn btn-outline-primary" OnClick="btnClassify_Click" />
        </div></div>

        <!-- SELECTED USER & PERMISSION CONFIGURATION -->
        <asp:Panel ID="pnlSelectedUser" runat="server" Visible="false">
            <div class="card shadow-sm border-primary mb-4">
                <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center py-2">
                    <span class="h5 mb-0"><i class="fas fa-id-badge mr-2"></i> Selected User Details</span>
                    <div>
                        <asp:Button ID="btnSaveTop" runat="server" Text="Save Fine-Tuned Permissions" CssClass="btn btn-success btn-sm mr-2 font-weight-bold" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancelTop" runat="server" Text="Close" CssClass="btn btn-light btn-sm" OnClick="btnCancel_Click" />
                    </div>
                </div>
                <div class="card-body bg-light">
                    <div class="alert alert-info py-2 mb-0">
                        <asp:Label ID="lblSelectedInfo" runat="server"></asp:Label>
                    </div>
                </div>
            </div>

            <!-- MODULE & ROLE ASSIGNMENT + PENDING APPROVAL CARD -->
            <asp:Panel ID="pnlRoleAssignment" runat="server" CssClass="card shadow-sm border-info mb-4">
                <div class="card-header text-white d-flex justify-content-between align-items-center py-2" style="background:linear-gradient(135deg,#0f5478 0%,#1b7fa8 100%);">
                    <span class="h5 mb-0"><i class="fas fa-user-tag mr-2"></i> Assign Module &amp; User Role</span>
                    <asp:Label ID="lblAssignedRolesBadge" runat="server" CssClass="badge badge-light bg-light text-dark px-3 py-1" />
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="font-weight-bold small text-uppercase text-muted d-block mb-2">1. Select Available Module(s) for This User</label>
                        <div class="row">
                            <div class="col-md-4 mb-2">
                                <label class="d-flex align-items-center p-3 border rounded bg-light mb-0 h-100" style="cursor:pointer;">
                                    <asp:CheckBox ID="chkModBar" runat="server" Checked="true" AutoPostBack="true" OnCheckedChanged="ModuleSelection_CheckedChanged" CssClass="mr-3" />
                                    <div>
                                        <div class="font-weight-bold text-dark"><i class="fas fa-wine-glass-alt text-primary mr-1"></i> Bar Management System</div>
                                        <small class="text-muted">POS Sales, Stock, Purchases, Recovery &amp; Reports</small>
                                    </div>
                                </label>
                            </div>
                            <div class="col-md-4 mb-2">
                                <label class="d-flex align-items-center p-3 border rounded bg-light mb-0 h-100" style="cursor:pointer;">
                                    <asp:CheckBox ID="chkModBill" runat="server" AutoPostBack="true" OnCheckedChanged="ModuleSelection_CheckedChanged" CssClass="mr-3" />
                                    <div>
                                        <div class="font-weight-bold text-dark"><i class="fas fa-file-invoice-dollar text-primary mr-1"></i> Bill Management System</div>
                                        <small class="text-muted">Register Bill, Bill Payment, Approval, Analysis &amp; Reports</small>
                                    </div>
                                </label>
                            </div>
                            <div class="col-md-4 mb-2">
                                <label class="d-flex align-items-center p-3 border rounded bg-light mb-0 h-100" style="cursor:pointer;">
                                    <asp:CheckBox ID="chkModUserMgmt" runat="server" AutoPostBack="true" OnCheckedChanged="ModuleSelection_CheckedChanged" CssClass="mr-3" />
                                    <div>
                                        <div class="font-weight-bold text-dark"><i class="fas fa-users-cog text-primary mr-1"></i> Total System Administration</div>
                                        <small class="text-muted">Full system-wide access across User Management, Bar, Bill &amp; future modules</small>
                                    </div>
                                </label>
                            </div>
                        </div>
                    </div>
                    <asp:Panel ID="pnlBarLocations" runat="server" CssClass="p-3 rounded border bg-light mb-3">
                        <label class="font-weight-bold small text-uppercase text-muted d-block mb-2">
                            <i class="fas fa-map-marker-alt text-primary mr-1"></i> Select Bar Location(s) to Grant Access
                        </label>
                        <asp:CheckBoxList ID="cblBarLocations" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex flex-wrap" style="gap:16px;" />
                    </asp:Panel>
                    <div class="row">
                        <div class="col-md-9 mb-3">
                            <label class="font-weight-bold small text-uppercase text-muted d-block">2. Select Predefined User Role</label>
                            <asp:DropDownList ID="ddlAssignRole" runat="server" CssClass="form-control w-100" AutoPostBack="true" OnSelectedIndexChanged="ddlAssignRole_SelectedIndexChanged" />
                            <small class="text-muted d-block mt-1"><asp:Label ID="lblAssignRoleDesc" runat="server" /></small>
                        </div>
                        <div class="col-md-3 mb-3 d-flex align-items-end">
                            <asp:Button ID="btnApplyRoleOnly" runat="server" Text="Apply Role" CssClass="btn btn-primary btn-block w-100 font-weight-bold" OnClick="btnApplyRoleOnly_Click" CausesValidation="false" />
                        </div>
                    </div>

                    <asp:Panel ID="pnlRolePreview" runat="server" Visible="false" CssClass="mt-2 mb-3">
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <span class="small font-weight-bold text-muted text-uppercase">Module Functionalities &amp; Privileges (Tick / Untick)</span>
                            <span class="small text-muted">Pre-filled from selected role; adjust as needed</span>
                        </div>
                        <div class="table-responsive">
                            <asp:GridView ID="gvRolePreview" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered mb-0" DataKeyNames="PageUrl">
                                <HeaderStyle CssClass="thead-light" />
                                <Columns>
                                    <asp:BoundField DataField="PageName" HeaderText="Functionality" />
                                    <asp:BoundField DataField="PageUrl" HeaderText="Page URL" />
                                    <asp:TemplateField HeaderText="Allow Access (View)" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkPreviewAccess" runat="server" Checked='<%# Convert.ToBoolean(Eval("AllowAccess")) %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Allow Actions (Edit / Submit)" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkPreviewActions" runat="server" Checked='<%# Convert.ToBoolean(Eval("AllowActions")) %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlPendingApprovalBox" runat="server" Visible="false" CssClass="p-3 rounded border border-success bg-light mt-3">
                        <div class="font-weight-bold text-success mb-2"><i class="fas fa-check-circle mr-1"></i> Pending Account Approval — Verify Administrator Password to Activate</div>
                        <div class="row align-items-end">
                            <div class="col-md-5 mb-2 mb-md-0">
                                <label class="small font-weight-bold text-muted mb-1 d-block">Logged-in Administrator Password</label>
                                <asp:TextBox ID="txtApproveAdminPwd" runat="server" TextMode="Password" CssClass="form-control w-100" placeholder="Enter your current password" autocomplete="current-password" />
                            </div>
                            <div class="col-md-7">
                                <asp:Button ID="btnApproveAndAssignRole" runat="server"
                                    Text="Approve, Activate Account &amp; Assign Role"
                                    CssClass="btn btn-success btn-lg font-weight-bold shadow-sm px-4"
                                    OnClick="btnApproveAndAssignRole_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </asp:Panel>

            <!-- DEPARTMENT-WISE PERMISSION ACCORDION / PANELS (Hidden by default to keep workflow simple) -->
            <div class="mb-3 text-right">
                <button type="button" class="btn btn-sm btn-outline-secondary" onclick="var el=document.getElementById('advancedPagePermsWrap'); if(el){ el.style.display = el.style.display === 'none' ? 'block' : 'none'; }">
                    <i class="fas fa-sliders-h mr-1"></i> Advanced: Fine-Tune Individual Pages
                </button>
            </div>
            <div id="advancedPagePermsWrap" style="display:none;">
            <asp:Panel ID="pnlPermissionsGrid" runat="server" Visible="false">
                <div class="card card-body mb-3">
                    <div class="row g-2">
                        <div class="col-md-4"><label for="permissionDepartmentFilter" class="form-label">Department</label><select id="permissionDepartmentFilter" class="form-select"><option value="">All departments</option></select></div>
                        <div class="col-md-4"><label for="permissionPageFilter" class="form-label">Page name</label><input id="permissionPageFilter" class="form-control" type="search" placeholder="Search page name" /></div>
                        <div class="col-md-4"><label for="permissionUrlFilter" class="form-label">Page URL</label><input id="permissionUrlFilter" class="form-control" type="search" placeholder="Search URL" /></div>
                    </div>
                    <div class="mt-2"><button type="button" class="btn btn-outline-secondary btn-sm" onclick="clearPermissionFilters()">Clear Filters</button> <span id="permissionMatchCount" class="ms-2 text-muted" aria-live="polite"></span></div>
                </div>
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h5 class="mb-0 text-dark"><i class="fas fa-sitemap me-2"></i> Department-Wise Web Form Classification</h5>
                    <div>
                        <button type="button" class="btn btn-sm btn-outline-secondary me-2" onclick="toggleAllAccordions(true)">Expand All</button>
                        <button type="button" class="btn btn-sm btn-outline-secondary" onclick="toggleAllAccordions(false)">Collapse All</button>
                    </div>
                </div>

                <div class="accordion mb-4" id="deptAccordion">
                    <asp:Repeater ID="rptDepartments" runat="server" OnItemDataBound="rptDepartments_ItemDataBound">
                        <ItemTemplate>
                            <div class="accordion-item mb-2 shadow-sm border">
                                <h2 class="accordion-header" id='heading_<%# Container.ItemIndex %>'>
                                    <button class="accordion-button collapsed fw-bold bg-light text-dark" type="button" data-bs-toggle="collapse" data-bs-target='#collapse_<%# Container.ItemIndex %>' aria-expanded="false" aria-controls='collapse_<%# Container.ItemIndex %>'>
                                        <i class="fas fa-folder me-2 text-warning"></i>
                                        <span><%# Eval("DepartmentName") %></span>
                                        <span class="badge bg-secondary ms-3"><%# Eval("PageCount") %> Pages</span>
                                    </button>
                                </h2>
                                <div id='collapse_<%# Container.ItemIndex %>' class="accordion-collapse collapse" aria-labelledby='heading_<%# Container.ItemIndex %>' data-bs-parent="#deptAccordion">
                                    <div class="accordion-body p-0">
                                        <asp:GridView ID="gvDeptPages" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-striped mb-0 table-bordered" OnRowDataBound="gvDeptPages_RowDataBound" DataKeyNames="PageUrl">
                                            <HeaderStyle CssClass="table-secondary" />
                                            <Columns>
                                                <asp:BoundField DataField="PageName" HeaderText="Page Name" ItemStyle-Width="30%" />
                                                <asp:BoundField DataField="PageUrl" HeaderText="Page URL" ItemStyle-Width="40%" />
                                                <asp:TemplateField HeaderText="Current grant"><ItemTemplate><asp:Label ID="lblGrantState" runat="server" /></ItemTemplate></asp:TemplateField>
                                                <asp:TemplateField HeaderText="Allow Access" ItemStyle-Width="15%" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <div class="form-check form-switch d-inline-block">
                                                            <asp:CheckBox ID="chkAllowAccess" runat="server" CssClass="form-check-input" ToolTip="Allow Access (View only)" />
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Allow Actions" ItemStyle-Width="15%" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <div class="form-check form-switch d-inline-block">
                                                            <asp:CheckBox ID="chkAllowActions" runat="server" CssClass="form-check-input" ToolTip="Allow Actions (Insert / Update / Delete)" />
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <!-- SAVE / CANCEL BUTTONS AT BOTTOM -->
                <div class="card p-3 shadow-sm bg-light text-end mb-5">
                    <div>
                        <asp:Button ID="btnSave" runat="server" Text="Save Permissions" CssClass="btn btn-success px-4 fw-bold" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary px-4 ms-2" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </asp:Panel>
            </div>
        </asp:Panel>
        </asp:Panel>

        <!-- SEPARATE TAB: CREATE USER ROLES & ASSIGN FUNCTIONALITIES -->
        <asp:Panel ID="pnlRoleBuilderTab" runat="server" Visible="false">
            <asp:HiddenField ID="hdnRoleDeletePassword" runat="server" EnableViewState="false" />
            <div class="row">
                <div class="col-lg-5 mb-4">
                    <div class="card shadow-sm h-100">
                        <div class="card-header text-white d-flex justify-content-between align-items-center" style="background:linear-gradient(135deg,#0f5478 0%,#1b7fa8 100%);">
                            <span class="font-weight-bold"><i class="fas fa-layer-group mr-2"></i> Existing User Roles</span>
                            <asp:Button ID="btnNewRoleBuilder" runat="server" Text="+ New Role" CssClass="btn btn-sm btn-light font-weight-bold" OnClick="btnNewRoleBuilder_Click" CausesValidation="false" />
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvModuleRoles" runat="server" AutoGenerateColumns="false"
                                    CssClass="table table-hover table-sm mb-0" DataKeyNames="RoleID"
                                    OnRowCommand="gvModuleRoles_RowCommand">
                                    <HeaderStyle CssClass="thead-light" />
                                    <Columns>
                                        <asp:BoundField DataField="RoleName" HeaderText="Role" />
                                        <asp:BoundField DataField="ModuleName" HeaderText="Module" />
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-Width="130px">
                                            <ItemTemplate>
                                                <asp:Button ID="btnEditRole" runat="server" Text="Edit" CommandName="EditRole" CommandArgument='<%# Eval("RoleID") %>' CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                                <asp:Button ID="btnDeleteRole" runat="server" Text="Delete" CommandName="DeleteRole" CommandArgument='<%# Eval("RoleID") %>' CssClass="btn btn-sm btn-outline-danger ml-1" CausesValidation="false" OnClientClick="return verifyAdminPasswordBeforeRoleDelete(this);" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7 mb-4">
                    <div class="card shadow-sm">
                        <div class="card-header bg-light font-weight-bold">
                            <i class="fas fa-user-cog mr-2 text-primary"></i>
                            <asp:Label ID="lblRoleBuilderHeading" runat="server" Text="Create / Edit User Role" />
                        </div>
                        <div class="card-body">
                            <asp:HiddenField ID="hfEditingRoleId" runat="server" />
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small text-uppercase text-muted d-block">Module / System *</label>
                                    <asp:DropDownList ID="ddlBuilderModule" runat="server" CssClass="form-control w-100" AutoPostBack="true" OnSelectedIndexChanged="ddlBuilderModule_SelectedIndexChanged" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="font-weight-bold small text-uppercase text-muted d-block">Role Name * (e.g. Manager, Cashier)</label>
                                    <asp:TextBox ID="txtRoleName" runat="server" CssClass="form-control w-100" MaxLength="80" placeholder="e.g. Manager, Cashier, Viewer" />
                                </div>
                            </div>
                            <div class="row align-items-center mb-3">
                                <div class="col-md-8 mb-2 mb-md-0">
                                    <label class="font-weight-bold small text-uppercase text-muted d-block">Description</label>
                                    <asp:TextBox ID="txtRoleDescription" runat="server" CssClass="form-control w-100" MaxLength="250" placeholder="Short summary of role responsibilities" />
                                </div>
                                <div class="col-md-4 pt-md-4">
                                    <div class="form-check">
                                        <asp:CheckBox ID="chkRoleIsAdmin" runat="server" CssClass="form-check-input" />
                                        <label class="form-check-label font-weight-bold" for="<%= chkRoleIsAdmin.ClientID %>">Grants Admin Access</label>
                                    </div>
                                </div>
                            </div>

                            <div class="d-none">
                                <asp:GridView ID="gvBuilderFunctionalities" runat="server" AutoGenerateColumns="false" DataKeyNames="PageUrl"></asp:GridView>
                            </div>

                            <div class="text-right">
                                <asp:Button ID="btnSaveRoleBuilder" runat="server" Text="Save Role" CssClass="btn btn-success font-weight-bold px-4" OnClick="btnSaveRoleBuilder_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        function verifyAdminPasswordBeforeRoleDelete(btn) {
            var pwdField = document.getElementById('<%= hdnRoleDeletePassword.ClientID %>');
            if (!pwdField || !btn) return false;
            pwdField.value = '';

            if (typeof Swal === 'undefined') {
                var fallbackPwd = window.prompt('Enter your logged-in password to delete this user role:');
                if (!fallbackPwd || !fallbackPwd.trim()) return false;
                pwdField.value = fallbackPwd;
                return true;
            }

            Swal.fire({
                title: 'Delete User Role?',
                text: 'Enter your logged-in administrator password to confirm deleting this role.',
                icon: 'warning',
                input: 'password',
                inputPlaceholder: 'Enter your current login password',
                inputAttributes: {
                    autocapitalize: 'off',
                    autocorrect: 'off',
                    autocomplete: 'current-password'
                },
                showCancelButton: true,
                confirmButtonColor: '#d33',
                confirmButtonText: 'Verify & Delete',
                cancelButtonText: 'Cancel',
                preConfirm: function (value) {
                    if (!value || !value.trim()) {
                        Swal.showValidationMessage('Please enter your login password.');
                        return false;
                    }
                    return value;
                }
            }).then(function (result) {
                if (result.isConfirmed && result.value) {
                    pwdField.value = result.value;
                    __doPostBack(btn.name, '');
                }
            });
            return false;
        }

        function toggleAllAccordions(expand) {
            var items = document.querySelectorAll('#deptAccordion .accordion-collapse');
            items.forEach(function (el) {
                if (expand) {
                    el.classList.add('show');
                } else {
                    el.classList.remove('show');
                }
            });
        }
        (function () {
            function sync(row) {
                var access = row.querySelector('input[id*="chkAllowAccess"]');
                var actions = row.querySelector('input[id*="chkAllowActions"]');
                if (!access || !actions) return;
                if (!access.checked) actions.checked = false;
                actions.disabled = !access.checked;
            }
            document.querySelectorAll('#deptAccordion tr').forEach(sync);
            document.addEventListener('change', function (event) {
                if (event.target.matches('input[id*="chkAllowAccess"]')) sync(event.target.closest('tr'));
            });
            var department = document.getElementById('permissionDepartmentFilter');
            var page = document.getElementById('permissionPageFilter');
            var url = document.getElementById('permissionUrlFilter');
            var groups = Array.prototype.slice.call(document.querySelectorAll('#deptAccordion .accordion-item'));
            if (!department || !page || !url) return;
            groups.forEach(function (group) {
                var label = group.querySelector('.accordion-button span');
                if (!label) return;
                var option = document.createElement('option');
                option.value = label.textContent.trim();
                option.textContent = option.value;
                department.appendChild(option);
            });
            function filterPermissions() {
                var count = 0;
                groups.forEach(function (group) {
                    var label = group.querySelector('.accordion-button span');
                    var matchDepartment = !department.value || (label && label.textContent.trim() === department.value);
                    var rows = group.querySelectorAll('tbody tr');
                    var visible = 0;
                    rows.forEach(function (row) {
                        var cells = row.querySelectorAll('td');
                        var matches = matchDepartment && cells.length >= 2 &&
                            cells[0].textContent.toLowerCase().indexOf(page.value.trim().toLowerCase()) >= 0 &&
                            cells[1].textContent.toLowerCase().indexOf(url.value.trim().toLowerCase()) >= 0;
                        row.style.display = matches ? '' : 'none';
                        if (matches) { visible++; count++; }
                    });
                    group.style.display = visible ? '' : 'none';
                });
                document.getElementById('permissionMatchCount').textContent = count + ' matching pages';
            }
            [department, page, url].forEach(function (control) {
                control.addEventListener(control === department ? 'change' : 'input', filterPermissions);
            });
            window.clearPermissionFilters = function () {
                department.value = ''; page.value = ''; url.value = ''; filterPermissions();
            };
            filterPermissions();
        })();
    </script>
</asp:Content>
