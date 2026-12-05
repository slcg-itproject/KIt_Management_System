<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Permission_Management.aspx.cs" Inherits="CG_Dashboard.Permission_Management" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
            <h3 class="text-primary mb-0"><i class="fas fa-user-shield me-2"></i> Department-Wise User Permission Management</h3>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="fw-bold d-block mb-3"></asp:Label>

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

        <div class="card shadow-sm mb-4"><div class="card-body">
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
                    <span class="fs-5"><i class="fas fa-id-badge me-2"></i> Selected User Details</span>
                    <div>
                        <asp:Button ID="btnSaveTop" runat="server" Text="Save Permissions" CssClass="btn btn-success btn-sm me-2 fw-bold" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancelTop" runat="server" Text="Close" CssClass="btn btn-light btn-sm" OnClick="btnCancel_Click" />
                    </div>
                </div>
                <div class="card-body bg-light">
                    <div class="alert alert-info py-2 mb-0">
                        <asp:Label ID="lblSelectedInfo" runat="server" CssClass="fs-6"></asp:Label>
                    </div>
                </div>
            </div>

            <!-- DEPARTMENT-WISE PERMISSION ACCORDION / PANELS -->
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
        </asp:Panel>
    </div>

    <script type="text/javascript">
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
