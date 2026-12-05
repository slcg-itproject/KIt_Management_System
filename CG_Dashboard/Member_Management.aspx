<%@ Page Title="Member Management" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Member_Management.aspx.cs" Inherits="CG_Dashboard.Member_Management" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Custom Styles */
        :root {
            --primary: #667eea;
            --primary-dark: #5a67d8;
            --secondary: #764ba2;
            --success: #48bb78;
            --danger: #f56565;
            --warning: #ed8936;
        }

        body {
            background: #f0f2f5;
            font-family: 'Segoe UI', Roboto, system-ui;
        }

        /* Modern Card Styles */
        .card-modern {
            background: white;
            border-radius: 20px;
            border: none;
            box-shadow: 0 10px 40px rgba(0, 0, 0, 0.08);
            overflow: hidden;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            margin-bottom: 25px;
        }

        .card-modern:hover {
            box-shadow: 0 20px 50px rgba(0, 0, 0, 0.12);
        }

        /* Gradient Header */
        .card-header-gradient {
            background: linear-gradient(135deg, var(--primary) 0%, var(--secondary) 100%);
            padding: 20px 25px;
            border: none;
        }

        /* Form Controls */
        .form-control-modern, .form-select-modern {
            border: 2px solid #e2e8f0;
            border-radius: 12px;
            padding: 10px 15px;
            transition: all 0.3s ease;
            font-size: 14px;
        }

        .form-control-modern:focus, .form-select-modern:focus {
            border-color: var(--primary);
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        .form-control-modern[readonly] {
            background-color: #f7fafc;
            cursor: default;
        }

        /* Labels */
        .form-label-modern {
            font-weight: 600;
            font-size: 13px;
            margin-bottom: 6px;
            color: #4a5568;
            display: block;
        }

        /* Buttons */
        .btn-modern {
            border-radius: 12px;
            padding: 10px 20px;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-modern:hover {
            transform: translateY(-2px);
        }

        .btn-gradient {
            background: linear-gradient(135deg, var(--primary) 0%, var(--secondary) 100%);
            border: none;
            color: white;
        }

        .btn-gradient:hover {
            background: linear-gradient(135deg, var(--secondary) 0%, var(--primary) 100%);
            color: white;
        }

        /* Status Badges */
        .badge-status {
            padding: 6px 14px;
            border-radius: 30px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }

        .badge-active { background: #c6f6d5; color: #22543d; border-left: 3px solid #38a169; }
        .badge-pending { background: #fefcbf; color: #744210; border-left: 3px solid #ecc94b; }
        .badge-deactive { background: #fed7d7; color: #742a2a; border-left: 3px solid #e53e3e; }

        /* Quick Action Buttons */
        .action-btn {
            width: 38px;
            height: 38px;
            border-radius: 10px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            transition: all 0.2s ease;
        }

        .action-btn:hover {
            transform: scale(1.05);
        }

        /* Info Box */
        .info-box {
            background: linear-gradient(135deg, rgba(102, 126, 234, 0.05) 0%, rgba(118, 75, 162, 0.05) 100%);
            border-radius: 16px;
            padding: 15px;
            margin-bottom: 20px;
        }

        /* Table Styles */
        .table-custom {
            border-radius: 16px;
            overflow: hidden;
        }

        .table-custom thead {
            background: linear-gradient(135deg, var(--primary) 0%, var(--secondary) 100%);
            color: white;
        }

        .table-custom thead th {
            border: none;
            padding: 14px;
            font-weight: 600;
            font-size: 13px;
        }

        .table-custom tbody tr {
            transition: all 0.2s ease;
        }

        .table-custom tbody tr:hover {
            background: rgba(102, 126, 234, 0.04);
        }

        .table-custom tbody td {
            padding: 12px;
            vertical-align: middle;
            border-bottom: 1px solid #e2e8f0;
        }

        /* Section Divider */
        .section-divider {
            display: flex;
            align-items: center;
            margin: 20px 0 15px;
        }

        .section-divider::before,
        .section-divider::after {
            content: '';
            flex: 1;
            border-bottom: 2px solid #e2e8f0;
        }

        .section-divider span {
            padding: 0 15px;
            color: var(--primary);
            font-weight: 700;
            font-size: 13px;
            text-transform: uppercase;
            letter-spacing: 1px;
        }

        /* Avatar */
        .user-avatar-sm {
            width: 50px;
            height: 50px;
            background: linear-gradient(135deg, var(--primary) 0%, var(--secondary) 100%);
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
        }

        /* Password Strength */
        .password-strength {
            height: 4px;
            border-radius: 2px;
            margin-top: 8px;
            transition: all 0.3s;
        }

        .strength-weak { background: #f56565; width: 25%; }
        .strength-medium { background: #ed8936; width: 50%; }
        .strength-strong { background: #48bb78; width: 75%; }
        .strength-very-strong { background: #38a169; width: 100%; }

        /* Animations */
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(15px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .animate-fade {
            animation: fadeIn 0.5s ease-out;
        }

        /* Search Box */
        .search-box-modern {
            display: flex;
            gap: 10px;
            margin-bottom: 15px;
        }

        .search-box-modern .form-control {
            flex: 1;
        }

        .search-type-select {
            width: auto;
            min-width: 150px;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            // Initialize DataTable only if table exists and has proper structure
            initializeDataTable();

            // NIC Validation
            $("[id*=txtMemberSearchValue]").on('change', function () {
                var searchType = $("[id*=ddlMemberSearchType]").val();
                var searchValue = $(this).val();

                if (searchType === 'NIC_Number') {
                    var nicPattern = /^[0-9]{9,12}[vVxX]?$/;
                    if (searchValue && !nicPattern.test(searchValue)) {
                        $(this).addClass('is-invalid');
                    } else {
                        $(this).removeClass('is-invalid').addClass('is-valid');
                    }
                }
            });

            // Password Strength Checker
            $("[id*=txtNewPassword]").on('keyup', function () {
                var pwd = $(this).val();
                var strength = 0;
                if (pwd.length >= 8) strength++;
                if (/[a-z]/.test(pwd)) strength++;
                if (/[A-Z]/.test(pwd)) strength++;
                if (/[0-9]/.test(pwd)) strength++;
                if (/[$@#&!]/.test(pwd)) strength++;

                var strengthClass = '';
                var strengthText = '';

                switch (strength) {
                    case 0: case 1: strengthClass = 'strength-weak'; strengthText = 'Weak'; break;
                    case 2: case 3: strengthClass = 'strength-medium'; strengthText = 'Medium'; break;
                    case 4: strengthClass = 'strength-strong'; strengthText = 'Strong'; break;
                    case 5: strengthClass = 'strength-very-strong'; strengthText = 'Very Strong'; break;
                }

                if ($('#pwdStrength').length === 0) {
                    $(this).after('<div id="pwdStrength" class="password-strength"></div><small id="pwdText" class="text-muted"></small>');
                }
                $('#pwdStrength').removeClass().addClass('password-strength ' + strengthClass);
                $('#pwdText').html('<i class="fas fa-shield-alt me-1"></i>' + strengthText);
            });

            // SweetAlert Confirmations for Delete
            $("[id*=btnDeleteUser]").on('click', function (e) {
                e.preventDefault();
                Swal.fire({
                    title: '⚠️ Permanently Delete User?',
                    html: 'This action will permanently delete the user account.<br><strong>This cannot be undone!</strong>',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#d33',
                    cancelButtonColor: '#3085d6',
                    confirmButtonText: 'Yes, delete permanently',
                    cancelButtonText: 'Cancel'
                }).then((result) => {
                    if (result.isConfirmed) {
                        __doPostBack('<%= btnDeleteUser.UniqueID %>', '');
                    }
                });
            });

            // SweetAlert for Status Changes
            $("[id*=btnActivate]").on('click', function (e) {
                e.preventDefault();
                Swal.fire({
                    title: 'Activate Account?',
                    text: 'User will be able to login and access the system.',
                    icon: 'question',
                    showCancelButton: true,
                    confirmButtonColor: '#48bb78',
                    confirmButtonText: 'Yes, activate'
                }).then((result) => {
                    if (result.isConfirmed) {
                        __doPostBack('<%= btnActivate.UniqueID %>', '');
                    }
                });
            });

            $("[id*=btnSuspend]").on('click', function (e) {
                e.preventDefault();
                Swal.fire({
                    title: 'Suspend Account?',
                    text: 'User will be temporarily blocked from accessing the system.',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#ed8936',
                    confirmButtonText: 'Yes, suspend'
                }).then((result) => {
                    if (result.isConfirmed) {
                        __doPostBack('<%= btnSuspend.UniqueID %>', '');
                    }
                });
            });

            $("[id*=btnDeactivate]").on('click', function (e) {
                e.preventDefault();
                Swal.fire({
                    title: 'Deactivate Account?',
                    text: 'User will be permanently deactivated from the system.',
                    icon: 'error',
                    showCancelButton: true,
                    confirmButtonColor: '#f56565',
                    confirmButtonText: 'Yes, deactivate'
                }).then((result) => {
                    if (result.isConfirmed) {
                        __doPostBack('<%= btnDeactivate.UniqueID %>', '');
                    }
                });
            });

            // SweetAlert for Password Reset
            $("[id*=btnResetPassword]").on('click', function (e) {
                e.preventDefault();
                Swal.fire({
                    title: 'Reset Password?',
                    text: 'Password will be reset to: Test@123. Are you sure?',
                    icon: 'info',
                    showCancelButton: true,
                    confirmButtonColor: '#667eea',
                    confirmButtonText: 'Yes, reset password'
                }).then((result) => {
                    if (result.isConfirmed) {
                        __doPostBack('<%= btnResetPassword.UniqueID %>', '');
                    }
                });
            });

            // SweetAlert for Update Additional Info
            $("[id*=btnUpdateAdditional]").on('click', function (e) {
                e.preventDefault();
                Swal.fire({
                    title: 'Update User Settings?',
                    text: 'Are you sure you want to update User Type and Clearance Level?',
                    icon: 'question',
                    showCancelButton: true,
                    confirmButtonColor: '#667eea',
                    confirmButtonText: 'Yes, update'
                }).then((result) => {
                    if (result.isConfirmed) {
                        __doPostBack('<%= btnUpdateAdditional.UniqueID %>', '');
                    }
                });
            });
        });

        // Function to initialize DataTable safely (only for the System Users table)
        function initializeDataTable() {
            var table = $('#<%= GridView1.ClientID %>');

            if (table.length > 0 && table.find('thead').length > 0 && table.find('tbody').length > 0) {
                var headerColCount = table.find('thead th').length;
                var bodyColCount = table.find('tbody tr:first td').length;

                if (headerColCount > 0 && headerColCount === bodyColCount) {
                    if ($.fn.DataTable.isDataTable(table)) {
                        table.DataTable().destroy();
                    }

                    table.DataTable({
                        pageLength: 10,
                        responsive: true,
                        language: {
                            search: "<i class='fas fa-search me-1'></i> Search:",
                            lengthMenu: "Show _MENU_ entries",
                            info: "Showing _START_ to _END_ of _TOTAL_ users",
                            infoEmpty: "No users found",
                            zeroRecords: "No matching records found"
                        },
                        dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>rt<"row"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>'
                    });
                }
            }
        }

        function refreshDataTable() {
            setTimeout(function () {
                initializeDataTable();
            }, 100);
        }
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid py-4 animate-fade">
        <asp:Panel ID="adminPanel" runat="server">

        <!-- Pending User Registration Request Queue (System Administrator) -->
        <asp:Panel ID="pnlPendingRequests" runat="server" CssClass="card-modern">
            <div class="card-header-gradient text-white" style="background: linear-gradient(135deg, #0f5478 0%, #1b7fa8 100%);">
                <div class="d-flex align-items-center justify-content-between flex-wrap">
                    <div class="d-flex align-items-center">
                        <div class="user-avatar-sm d-inline-flex align-items-center justify-content-center rounded-circle mr-3" style="width:42px;height:42px;background:rgba(255,255,255,0.18);color:#ffffff;font-size:1.15rem;">
                            <i class="fas fa-user-clock"></i>
                        </div>
                        <div>
                            <h3 class="mb-0 font-weight-bold" style="color:#ffffff;">User Registration Request Queue</h3>
                            <p class="mb-0" style="color:rgba(255,255,255,0.86);font-size:0.9rem;">New member registration requests awaiting System Administrator approval</p>
                        </div>
                    </div>
                    <div class="d-flex align-items-center mt-2 mt-sm-0">
                        <asp:Label ID="lblPendingRequestCount" runat="server" CssClass="badge badge-warning bg-warning text-dark px-3 py-2 rounded-pill mr-2 font-weight-bold">0 Pending</asp:Label>
                        <asp:Button ID="btnRefreshPending" runat="server" Text="Refresh" CssClass="btn btn-sm btn-light font-weight-bold" OnClick="btnRefreshPending_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <div class="p-4">
                <asp:Panel ID="pnlNoPendingRequests" runat="server" Visible="false" CssClass="alert alert-light border text-center mb-0 py-4">
                    <i class="fas fa-check-circle text-success mr-2"></i>
                    No pending user registration requests in queue.
                </asp:Panel>

                <div class="table-responsive">
                    <asp:GridView ID="gvPendingRequests" runat="server"
                        CssClass="table table-custom table-hover mb-0"
                        AutoGenerateColumns="False" GridLines="None" Width="100%"
                        UseAccessibleHeader="true"
                        DataKeyNames="NIC_Number"
                        OnRowCommand="gvPendingRequests_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="NIC_Number" HeaderText="NIC Number" />
                            <asp:BoundField DataField="DisplayName" HeaderText="Name" />
                            <asp:BoundField DataField="Login_ID" HeaderText="Login ID" />
                            <asp:TemplateField HeaderText="Official No.">
                                <ItemTemplate>
                                    <div><%# Server.HtmlEncode(Convert.ToString(Eval("NAVY_Official_Number"))) %></div>
                                    <small class="text-muted">SLCG: <%# Server.HtmlEncode(Convert.ToString(Eval("SLCG_Official_Number"))) %></small>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SLCG_Appoinment" HeaderText="Appointment" />
                            <asp:TemplateField HeaderText="Contact &amp; Email">
                                <ItemTemplate>
                                    <div><%# Server.HtmlEncode(Convert.ToString(Eval("Contact_No"))) %></div>
                                    <small class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("email"))) %></small>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class="badge-status badge-pending"><i class="fas fa-clock mr-1"></i> Pending</span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <div class="d-flex flex-wrap" style="gap:6px;">
                                        <asp:Button ID="btnApproveRequest" runat="server"
                                            Text="Approve" CommandName="ApproveRequest"
                                            CommandArgument='<%# Eval("NIC_Number") %>'
                                            CssClass="btn btn-sm btn-success" CausesValidation="false" />
                                        <asp:Button ID="btnReviewRequest" runat="server"
                                            Text="Review" CommandName="ReviewRequest"
                                            CommandArgument='<%# Eval("NIC_Number") %>'
                                            CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                        <asp:Button ID="btnRejectRequest" runat="server"
                                            Text="Reject" CommandName="RejectRequest"
                                            CommandArgument='<%# Eval("NIC_Number") %>'
                                            CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                            OnClientClick="return confirm('Reject this registration request and set account status to Deactive?');" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle BackColor="#F8FAFC" />
                        <HeaderStyle CssClass="text-white" />
                        <RowStyle CssClass="border-bottom" />
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>

        <!-- Member Management Panel (Top) -->
        <div class="card-modern">
            <div class="card-header-gradient text-white">
                <div class="d-flex align-items-center justify-content-between flex-wrap">
                    <div class="d-flex align-items-center gap-3">
                        <div class="user-avatar-sm d-inline-flex align-items-center justify-content-center rounded-circle" style="width:42px;height:42px;background:rgba(255,255,255,0.18);color:#ffffff;font-size:1.15rem;">
                            <i class="fas fa-users-cog"></i>
                        </div>
                        <div>
                            <h3 class="mb-0 fw-bold">Member Management</h3>
                            <p class="mb-0 opacity-75">Administrator Control Panel</p>
                        </div>
                    </div>
                    <asp:Label class="badge bg-white text-dark px-3 py-2 rounded-pill mt-2 mt-sm-0" ID="lblSessionStatus" runat="server">
                        <i class="fas fa-circle text-success me-1" style="font-size: 8px;"></i> Admin Session
                    </asp:Label>
                </div>
            </div>

            <div class="p-4">
                <!-- Advanced Search Section -->
                <div class="info-box">
                    <label class="form-label-modern">
                        <i class="fas fa-search me-2 text-primary"></i>Search Member
                    </label>
                    <div class="search-box-modern">
                        <asp:DropDownList ID="ddlMemberSearchType" runat="server" CssClass="form-select form-select-modern search-type-select">
                            <asp:ListItem Text="NIC Number" Value="NIC_Number"></asp:ListItem>
                            <asp:ListItem Text="Email" Value="email"></asp:ListItem>
                            <asp:ListItem Text="NAVY Official Number" Value="NAVY_Official_Number"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:TextBox CssClass="form-control form-control-modern" ID="txtMemberSearchValue" runat="server" placeholder="Enter search value..."></asp:TextBox>
                        <asp:Button class="btn btn-gradient btn-modern px-4" ID="btnSearchMember" runat="server" Text="Search" OnClick="btnSearchMember_Click" />
                    </div>
                    <small class="text-muted mt-2 d-block">
                        <i class="fas fa-info-circle"></i> Search by NIC Number, Email, or NAVY Official Number
                    </small>
                </div>

                <!-- Two Column Layout -->
                <div class="row">
                    <div class="col-md-6">
                        <!-- Personal Information -->
                        <div class="section-divider">
                            <span><i class="fas fa-user-circle me-2"></i>Personal Information</span>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">Name with Initials</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtNameWithInitials" runat="server" placeholder="e.g., J.H.S. Nilanga" readonly></asp:TextBox>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">Initials</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtInitials" runat="server" placeholder="Initials" readonly></asp:TextBox>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">Surname</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtSurname" runat="server" placeholder="Surname" readonly></asp:TextBox>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">NIC Number</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtNICNumber" runat="server" placeholder="NIC Number" readonly></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-md-6">
                        <!-- Contact Information -->
                        <div class="section-divider">
                            <span><i class="fas fa-address-card me-2"></i>Contact Information</span>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">Primary Contact</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtPrimaryContact" runat="server" placeholder="+94 XX XXX XXXX" TextMode="Phone" readonly></asp:TextBox>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">Secondary Contact</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtSecondaryContact" runat="server" placeholder="+94 XX XXX XXXX" TextMode="Phone" readonly></asp:TextBox>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">Email Address</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtEmail" runat="server" placeholder="user@example.com" TextMode="Email" readonly></asp:TextBox>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label-modern">NAVY Official Number</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="txtNavyNumber" runat="server" placeholder="NAVY Official Number" readonly></asp:TextBox>
                        </div>
                    </div>
                </div>

                <!-- Additional Information with Update Button -->
                <div class="section-divider">
                    <span><i class="fas fa-cog me-2"></i>Additional Information</span>
                </div>
                
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label class="form-label-modern">SLCG ID Type</label>
                        <asp:TextBox class="form-control form-control-modern" ID="txtSLCGIDType" runat="server" placeholder="SLCG ID Type" readonly></asp:TextBox>
                    </div>
                    <div class="col-md-6 mb-3">
                        <label class="form-label-modern">SLCG Official Number</label>
                        <asp:TextBox class="form-control form-control-modern" ID="txtSLCGOfficialNumber" runat="server" placeholder="SLCG Official Number" readonly></asp:TextBox>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-md-5 mb-3">
                        <label class="form-label-modern">User Type</label>
                        <asp:DropDownList ID="ddlUserType" runat="server" CssClass="form-select form-select-modern">
                            <asp:ListItem Text="Select User Type" Value=""></asp:ListItem>
                            <asp:ListItem Text="User" Value="User"></asp:ListItem>
                            <asp:ListItem Text="HOD" Value="HOD"></asp:ListItem>
                            <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
                            <asp:ListItem Text="Super Admin" Value="Super Admin"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-5 mb-3">
                        <label class="form-label-modern">Clearance Level</label>
                        <asp:DropDownList ID="ddlClearanceLevel" runat="server" CssClass="form-select form-select-modern">
                            <asp:ListItem Text="Select Clearance Level" Value=""></asp:ListItem>
                            <asp:ListItem Text="Level 01" Value="Level 01"></asp:ListItem>
                            <asp:ListItem Text="Level 02" Value="Level 02"></asp:ListItem>
                            <asp:ListItem Text="Level 03" Value="Level 03"></asp:ListItem>
                            <asp:ListItem Text="Level 04" Value="Level 04"></asp:ListItem>
                            <asp:ListItem Text="Level 05" Value="Level 05"></asp:ListItem>
                            <asp:ListItem Text="Level 06" Value="Level 06"></asp:ListItem>
                            <asp:ListItem Text="Level 07" Value="Level 07"></asp:ListItem>
                            <asp:ListItem Text="Level 08" Value="Level 08"></asp:ListItem>
                            <asp:ListItem Text="Level 09" Value="Level 09"></asp:ListItem>
                            <asp:ListItem Text="Level 10" Value="Level 10"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 mb-3 d-flex align-items-end">
                        <asp:Button ID="btnUpdateAdditional" runat="server" CssClass="btn btn-gradient btn-modern w-100" Text="Update" OnClick="btnUpdateAdditional_Click" />
                    </div>
                </div>

                <!-- Login Credentials -->
                <div class="section-divider">
                    <span><i class="fas fa-lock me-2"></i>Login Credentials</span>
                </div>
                
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label-modern">Login ID</label>
                        <asp:TextBox class="form-control form-control-modern bg-light" ID="txtLoginID" runat="server" ReadOnly="True"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label-modern">Current Password</label>
                        <asp:TextBox class="form-control form-control-modern" ID="txtCurrentPassword" runat="server" TextMode="Password" ReadOnly="True"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label-modern">New Password</label>
                        <asp:TextBox class="form-control form-control-modern" ID="txtNewPassword" runat="server" TextMode="Password" placeholder="Enter new password"></asp:TextBox>
                    </div>
                </div>

                <!-- Account Status Management -->
                <div class="section-divider">
                    <span><i class="fas fa-chart-line me-2"></i>Account Management</span>
                </div>
                
                <div class="row align-items-end">
                    <div class="col-md-4 mb-3">
                        <label class="form-label-modern">Current Status</label>
                        <asp:TextBox CssClass="form-control form-control-modern" ID="txtAccountStatus" runat="server" ReadOnly="True"></asp:TextBox>
                    </div>
                    <div class="col-md-8 mb-3">
                        <label class="form-label-modern">Quick Actions</label>
                        <div class="d-flex gap-2">
                            <asp:LinkButton class="btn btn-success action-btn" ID="btnActivate" runat="server" OnClick="btnActivate_Click" ToolTip="Activate Account">
                                <i class="fas fa-check-circle fa-lg"></i>
                            </asp:LinkButton>
                            <asp:LinkButton class="btn btn-warning action-btn text-dark" ID="btnSuspend" runat="server" OnClick="btnSuspend_Click" ToolTip="Suspend Account">
                                <i class="fas fa-pause-circle fa-lg"></i>
                            </asp:LinkButton>
                            <asp:LinkButton class="btn btn-danger action-btn" ID="btnDeactivate" runat="server" OnClick="btnDeactivate_Click" ToolTip="Deactivate Account">
                                <i class="fas fa-times-circle fa-lg"></i>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <!-- Action Buttons -->
                <div class="row g-3 mt-2">
                    <div class="col-md-6">
                        <asp:Button class="btn btn-gradient btn-modern w-100" ID="btnResetPassword" runat="server" Text="Reset Password to Default (Test@123)" OnClick="btnResetPassword_Click" />
                    </div>
                    <div class="col-md-6">
                        <asp:Button class="btn btn-outline-danger btn-modern w-100" ID="btnDeleteUser" runat="server" Text="Delete User Permanently" OnClick="btnDeleteUser_Click" />
                    </div>
                </div>
                
                <div class="text-center mt-4 pt-2">
                    <a href="Home.aspx" class="text-decoration-none text-muted">
                        <i class="fas fa-arrow-left me-2"></i>Back to Dashboard
                    </a>
                </div>
            </div>
        </div>

        <!-- System Users Panel (Below Member Management) -->
        <div class="card-modern">
            <div class="card-header-gradient text-white">
                <div class="d-flex align-items-center justify-content-between flex-wrap">
                    <div class="d-flex align-items-center gap-3">
                        <div class="user-avatar-sm">
                            <i class="fas fa-users fa-2x"></i>
                        </div>
                        <div>
                            <h3 class="mb-0 fw-bold">System Users</h3>
                            <p class="mb-0 opacity-75">Registered members and administrators</p>
                        </div>
                    </div>
                    <asp:Label class="badge bg-white text-dark px-3 py-2 rounded-pill mt-2 mt-sm-0" ID="lblUserRecords" runat="server">
                        <i class="fas fa-database me-1"></i> User Records
                    </asp:Label>
                </div>
            </div>
            
            <div class="p-4">
                <!-- System Users Search Filter -->
                <div class="info-box mb-3">
                    <div class="row">
                        <div class="col-md-4">
                            <label class="form-label-modern">Search By</label>
                            <asp:DropDownList ID="ddlSystemUserSearchType" runat="server" CssClass="form-select form-select-modern">
                                <asp:ListItem Text="Name with Initials" Value="Name_with_Initials"></asp:ListItem>
                                <asp:ListItem Text="NIC Number" Value="NIC_Number"></asp:ListItem>
                                <asp:ListItem Text="Email" Value="email"></asp:ListItem>
                                <asp:ListItem Text="NAVY Official Number" Value="NAVY_Official_Number"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label-modern">Search Value</label>
                            <asp:TextBox ID="txtSystemUserSearch" runat="server" CssClass="form-control form-control-modern" placeholder="Enter search value..."></asp:TextBox>
                        </div>
                        <div class="col-md-2 d-flex align-items-end">
                            <asp:Button ID="btnFilterUsers" runat="server" CssClass="btn btn-gradient btn-modern w-100" Text="Filter" OnClick="btnFilterUsers_Click" />
                        </div>
                    </div>
                </div>

                <div class="table-responsive">
                    <asp:GridView class="table table-custom table-hover" ID="GridView1" runat="server" 
                        AutoGenerateColumns="False" GridLines="None" Width="100%"
                        OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
                        DataKeyNames="NIC_Number">
                        <Columns>
                            <asp:CommandField ShowSelectButton="True" SelectText="Load" HeaderText="Load" ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-outline-primary" />
                            <asp:BoundField DataField="NIC_Number" HeaderText="NIC Number" SortExpression="NIC_Number" />
                            <asp:BoundField DataField="Name_with_Initials" HeaderText="Name with Initials" SortExpression="Name_with_Initials" />
                            <asp:BoundField DataField="email" HeaderText="Email" SortExpression="email" />
                            <asp:BoundField DataField="Contact_No" HeaderText="Contact No" SortExpression="Contact_No" />
                            <asp:BoundField DataField="NAVY_Official_Number" HeaderText="NAVY Official No" SortExpression="NAVY_Official_Number" />
                            <asp:BoundField DataField="Login_ID" HeaderText="Login ID" SortExpression="Login_ID" />
                            <asp:BoundField DataField="User_type" HeaderText="User Type" SortExpression="User_type" />
                            <asp:BoundField DataField="U_Status" HeaderText="Status" SortExpression="U_Status" />
                            <asp:BoundField DataField="Clearance_level" HeaderText="Clearance Level" SortExpression="Clearance_level" />
                        </Columns>
                        <AlternatingRowStyle BackColor="#F8FAFC" />
                        <HeaderStyle CssClass="text-white" />
                        <RowStyle CssClass="border-bottom" />
                    </asp:GridView>
                </div>
            </div>
        </div>
        </asp:Panel>
        <asp:Panel ID="quickActivatePanel" runat="server" Visible="false">
            <div class="card-modern">
                <div class="card-header-gradient text-white"><h3 class="mb-0">Quick Actions / Activate Account</h3></div>
                <div class="p-4">
                    <p>Enter the member NIC to check whether account activation is available.</p>
                    <div class="row g-3 align-items-end">
                        <div class="col-md-6"><label for="quickNic" class="form-label-modern">Member NIC</label><asp:TextBox ID="quickNic" runat="server" CssClass="form-control form-control-modern" MaxLength="30" /></div>
                        <div class="col-md-6"><asp:Button ID="btnLookupActivation" runat="server" CssClass="btn btn-outline-primary me-2" Text="Check member" OnClick="btnLookupActivation_Click" /><asp:Button ID="btnActivateQuick" runat="server" CssClass="btn btn-success" Text="Activate Account" OnClick="btnActivateQuick_Click" /></div>
                    </div>
                    <asp:Label ID="quickStatus" runat="server" CssClass="d-block mt-3" />
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
