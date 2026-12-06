<%@ Page Title="Password Management" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Password_Management.aspx.cs" Inherits="CG_Dashboard.Password_Management" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .pwd-card {
            background: #ffffff;
            border: 1px solid #dce5ee;
            border-radius: 16px;
            box-shadow: 0 10px 30px rgba(15, 41, 61, 0.06);
            overflow: hidden;
            margin-bottom: 24px;
        }
        .pwd-header {
            background: linear-gradient(135deg, #0f5478 0%, #1b7fa8 100%);
            color: #ffffff;
            padding: 18px 24px;
        }
    </style>
    <script type="text/javascript">
        function verifyAdminPasswordForPwdQueue(btn, actionLabel) {
            var pwdField = document.getElementById('<%= hdnPwdQueueAdminPassword.ClientID %>');
            if (!pwdField || !btn) return false;
            pwdField.value = '';

            var isReject = actionLabel === 'Reject';
            if (typeof Swal === 'undefined') {
                var fallbackPwd = window.prompt('Enter your logged-in password to ' + actionLabel.toLowerCase() + ' this password request:');
                if (!fallbackPwd || !fallbackPwd.trim()) return false;
                pwdField.value = fallbackPwd;
                return true;
            }

            Swal.fire({
                title: isReject ? 'Reject Password Request?' : 'Reset User Password?',
                text: isReject
                    ? 'Enter your logged-in administrator password to reject this password change request.'
                    : 'Enter your logged-in administrator password to proceed with resetting this user\'s password.',
                icon: isReject ? 'warning' : 'question',
                input: 'password',
                inputPlaceholder: 'Enter your current login password',
                inputAttributes: {
                    autocapitalize: 'off',
                    autocorrect: 'off',
                    autocomplete: 'current-password'
                },
                showCancelButton: true,
                confirmButtonColor: isReject ? '#d33' : '#0f5478',
                confirmButtonText: 'Verify & ' + actionLabel,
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

        function filterPwdUsersLive(query) {
            var q = (query || '').trim().toLowerCase();
            var grid = document.getElementById('<%= gvPwdUsers.ClientID %>');
            if (!grid) return;
            var rows = grid.querySelectorAll('tbody tr');
            rows.forEach(function (row) {
                if (row.querySelector('th')) return;
                var txt = (row.textContent || row.innerText || '').toLowerCase();
                row.style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid py-4">
        <asp:Label ID="lblPwdMessage" runat="server" CssClass="d-block font-weight-bold mb-3" />
        <asp:HiddenField ID="hdnPwdQueueAdminPassword" runat="server" EnableViewState="false" />

        <!-- Pending Password Change Request Queue -->
        <asp:Panel ID="pnlPendingPwdQueue" runat="server" CssClass="pwd-card">
            <div class="pwd-header d-flex flex-wrap justify-content-between align-items-center" style="gap:12px;">
                <div class="d-flex align-items-center">
                    <div class="d-inline-flex align-items-center justify-content-center rounded-circle mr-3" style="width:42px;height:42px;background:rgba(255,255,255,0.18);">
                        <i class="fas fa-unlock-alt"></i>
                    </div>
                    <div>
                        <h4 class="mb-0 font-weight-bold text-white">Pending Password Change Requests</h4>
                        <small style="color:rgba(255,255,255,0.88);">Forgot-password requests submitted from User Sign In awaiting administrator action</small>
                    </div>
                </div>
                <div class="d-flex align-items-center" style="gap:8px;">
                    <asp:Label ID="lblPendingPwdCount" runat="server" CssClass="badge badge-warning bg-warning text-dark px-3 py-2 rounded-pill font-weight-bold">0 Pending</asp:Label>
                    <asp:Button ID="btnRefreshPwdQueue" runat="server" Text="Refresh" CssClass="btn btn-sm btn-light font-weight-bold" OnClick="btnRefreshPwdQueue_Click" CausesValidation="false" />
                </div>
            </div>
            <div class="p-4">
                <asp:Panel ID="pnlNoPendingPwd" runat="server" Visible="false" CssClass="alert alert-light border text-center py-3 mb-0">
                    No pending password change requests.
                </asp:Panel>
                <div class="table-responsive">
                    <asp:GridView ID="gvPendingPwdQueue" runat="server"
                        CssClass="table table-hover table-bordered table-sm mb-0"
                        AutoGenerateColumns="False" GridLines="None" Width="100%"
                        UseAccessibleHeader="true" DataKeyNames="RequestID"
                        OnRowCommand="gvPendingPwdQueue_RowCommand">
                        <HeaderStyle BackColor="#0f5478" ForeColor="#ffffff" Font-Bold="true" />
                        <AlternatingRowStyle BackColor="#F8FAFC" />
                        <Columns>
                            <asp:BoundField DataField="RequestedDate" HeaderText="Requested On" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                            <asp:BoundField DataField="FullName" HeaderText="Name" />
                            <asp:BoundField DataField="NIC_Number" HeaderText="NIC Number" />
                            <asp:BoundField DataField="Login_ID" HeaderText="Login ID" />
                            <asp:BoundField DataField="OfficialNumber" HeaderText="Official No." />
                            <asp:BoundField DataField="PhoneNumber" HeaderText="Phone No." />
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class="badge badge-warning bg-warning text-dark px-2 py-1">Pending</span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="195px">
                                <ItemTemplate>
                                    <div class="d-flex flex-nowrap" style="gap:6px;">
                                        <asp:Button ID="btnHandlePwdReq" runat="server" Text="Reset Password" CommandName="HandlePwdRequest" CommandArgument='<%# Eval("RequestID") %>' CssClass="btn btn-sm btn-primary" CausesValidation="false" OnClientClick="return verifyAdminPasswordForPwdQueue(this, 'Reset Password');" />
                                        <asp:Button ID="btnRejectPwdReq" runat="server" Text="Reject" CommandName="RejectPwdRequest" CommandArgument='<%# Eval("RequestID") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return verifyAdminPasswordForPwdQueue(this, 'Reject');" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlResetUserPwd" runat="server" Visible="false" CssClass="pwd-card border-primary">
            <div class="pwd-header d-flex justify-content-between align-items-center">
                <div>
                    <h4 class="mb-0 font-weight-bold text-white"><i class="fas fa-key mr-2"></i> Reset User Password</h4>
                    <small style="color:rgba(255,255,255,0.88);">Verify your administrator password before updating user credentials</small>
                </div>
                <asp:Button ID="btnClosePwdPanel" runat="server" Text="Close" CssClass="btn btn-sm btn-light font-weight-bold" OnClick="btnClosePwdPanel_Click" CausesValidation="false" />
            </div>
            <div class="p-4">
                <asp:HiddenField ID="hfTargetNic" runat="server" />
                <asp:HiddenField ID="hfTargetLoginId" runat="server" />
                <asp:HiddenField ID="hfPendingRequestId" runat="server" />
                <div class="alert alert-light border mb-3">
                    <asp:Label ID="lblTargetUserInfo" runat="server" />
                </div>

                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="small font-weight-bold text-muted text-uppercase d-block">New Password *</label>
                        <asp:TextBox ID="txtNewUserPwd" runat="server" TextMode="Password" CssClass="form-control w-100" placeholder="Enter new password" autocomplete="new-password" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="small font-weight-bold text-muted text-uppercase d-block">Confirm New Password *</label>
                        <asp:TextBox ID="txtConfirmNewUserPwd" runat="server" TextMode="Password" CssClass="form-control w-100" placeholder="Re-enter new password" autocomplete="new-password" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="small font-weight-bold text-muted text-uppercase d-block">Logged-in Administrator Password *</label>
                        <asp:TextBox ID="txtAdminVerifyPwd" runat="server" TextMode="Password" CssClass="form-control w-100" placeholder="Enter your login password" autocomplete="current-password" />
                    </div>
                </div>

                <div class="d-flex flex-wrap justify-content-end" style="gap:10px;">
                    <asp:Button ID="btnSetDefaultPwd" runat="server" Text="Reset to Default (Test@123)" CssClass="btn btn-outline-primary font-weight-bold" OnClick="btnSetDefaultPwd_Click" CausesValidation="false" />
                    <asp:Button ID="btnSaveNewPwd" runat="server" Text="Verify &amp; Save New Password" CssClass="btn btn-success font-weight-bold px-4" OnClick="btnSaveNewPwd_Click" CausesValidation="false" />
                </div>
            </div>
        </asp:Panel>

        <div class="pwd-card">
            <div class="pwd-header d-flex flex-wrap justify-content-between align-items-center" style="gap:12px;">
                <div class="d-flex align-items-center">
                    <div class="d-inline-flex align-items-center justify-content-center rounded-circle mr-3" style="width:42px;height:42px;background:rgba(255,255,255,0.18);">
                        <i class="fas fa-user-lock"></i>
                    </div>
                    <div>
                        <h3 class="mb-0 font-weight-bold text-white">Password Management</h3>
                        <small style="color:rgba(255,255,255,0.88);">Search registered system users and securely reset or update passwords</small>
                    </div>
                </div>
                <a href="Home.aspx" class="btn btn-light btn-sm font-weight-bold btn-back-dashboard">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
                </a>
            </div>

            <div class="p-4">
                <div class="p-3 rounded border bg-light mb-3">
                    <div class="row align-items-end">
                        <div class="col-md-9 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-muted text-uppercase d-block">Quick Search (Name, NIC, Login ID, Official No., Email)</label>
                            <asp:TextBox ID="txtPwdUserSearch" runat="server" CssClass="form-control w-100" placeholder="Type name, NIC, Login ID, or official number..." oninput="filterPwdUsersLive(this.value);" />
                        </div>
                        <div class="col-md-3 d-flex" style="gap:8px;">
                            <asp:Button ID="btnSearchPwdUsers" runat="server" Text="Search" CssClass="btn btn-primary w-100 font-weight-bold" OnClick="btnSearchPwdUsers_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearPwdUsers" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClearPwdUsers_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <div class="table-responsive">
                    <asp:GridView ID="gvPwdUsers" runat="server"
                        CssClass="table table-hover table-bordered table-sm mb-0"
                        AutoGenerateColumns="False" GridLines="None" Width="100%"
                        UseAccessibleHeader="true" DataKeyNames="NIC_Number"
                        OnRowCommand="gvPwdUsers_RowCommand">
                        <HeaderStyle BackColor="#0f5478" ForeColor="#ffffff" Font-Bold="true" />
                        <AlternatingRowStyle BackColor="#F8FAFC" />
                        <Columns>
                            <asp:BoundField DataField="NIC_Number" HeaderText="NIC Number" />
                            <asp:BoundField DataField="DisplayName" HeaderText="Name" />
                            <asp:BoundField DataField="Login_ID" HeaderText="Login ID" />
                            <asp:BoundField DataField="NAVY_Official_Number" HeaderText="Official No." />
                            <asp:BoundField DataField="User_type" HeaderText="User Type" />
                            <asp:BoundField DataField="U_Status" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="160px">
                                <ItemTemplate>
                                    <asp:Button ID="btnSelectForPwd" runat="server"
                                        Text="Manage Password" CommandName="SelectUserPwd"
                                        CommandArgument='<%# Eval("NIC_Number") %>'
                                        CssClass="btn btn-sm btn-primary" CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
