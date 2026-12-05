<%@ Page Title="Member Sign Up - Organisational Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="UserSignup.aspx.cs" Inherits="CG_Dashboard.UserSignup" MaintainScrollPositionOnPostback="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .signup-wrap {
            max-width: 1080px;
            margin: 0 auto;
        }

        .signup-hero {
            background: #ffffff;
            border: 1px solid #dce5ee;
            border-top: 4px solid #0f5478;
            border-radius: 14px;
            padding: 24px 28px;
            margin-bottom: 20px;
            box-shadow: 0 4px 16px rgba(15, 41, 61, 0.05);
        }

        .signup-avatar {
            width: 58px;
            height: 58px;
            border-radius: 14px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background: linear-gradient(135deg, #0f5478, #19729d);
            color: #ffffff;
            font-size: 1.5rem;
            box-shadow: 0 4px 12px rgba(15, 84, 120, 0.22);
        }

        .signup-status-bar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 10px 14px;
        }

        .signup-status-pill {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 5px 12px;
            border-radius: 99px;
            background: #f8fafc;
            border: 1px solid #dce5ee;
            font-size: 12px;
            color: #475569;
        }

        .badge-appointment {
            background: #e8f3f8;
            color: #0f5478;
            border: 1px solid #c6dfec;
            padding: 3px 10px;
            font-size: 12px;
            font-weight: 700;
            border-radius: 99px;
        }

        .badge-status {
            background: #ecfdf5;
            color: #166534;
            border: 1px solid #bbf7d0;
            padding: 3px 10px;
            font-size: 12px;
            font-weight: 700;
            border-radius: 99px;
        }

        .signup-card {
            background: #ffffff;
            border: 1px solid #dce5ee;
            border-radius: 14px;
            box-shadow: 0 4px 16px rgba(15, 41, 61, 0.05);
            overflow: hidden;
            height: 100%;
        }

        .signup-card-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 13px 20px;
            background: #f8fafc;
            border-bottom: 1px solid #dce5ee;
            color: #0f293d;
            font-weight: 700;
            font-size: 14.5px;
        }

        .signup-card-header i {
            color: #0f5478;
            margin-right: 8px;
        }

        .signup-card-body {
            padding: 20px;
        }

        .signup-step-badge {
            font-size: 11px;
            font-weight: 700;
            padding: 3px 10px;
            border-radius: 99px;
            background: #e8f3f8;
            color: #0f5478;
            text-transform: uppercase;
            letter-spacing: 0.04em;
        }

        .signup-wrap .form-group {
            margin-bottom: 16px;
        }

        .signup-wrap .form-label-clean {
            display: block;
            margin-bottom: 6px;
            font-size: 13px;
            font-weight: 600;
            color: #334155;
        }

        .signup-wrap .required-field::after {
            content: " *";
            color: #dc2626;
            font-weight: 700;
        }

        .signup-wrap .form-control,
        .signup-wrap .form-control-modern,
        .signup-wrap select.form-control {
            display: block;
            width: 100% !important;
            max-width: 100%;
            height: 42px;
            padding: 8px 12px;
            font-size: 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            transition: border-color 0.15s ease, box-shadow 0.15s ease;
        }

        .signup-wrap .form-control:focus,
        .signup-wrap .form-control-modern:focus {
            border-color: #0f5478;
            box-shadow: 0 0 0 3px rgba(15, 84, 120, 0.14);
        }

        .signup-wrap .disabled-field {
            background-color: #f1f5f9 !important;
            border: 1px solid #dbe4ec !important;
            color: #475569 !important;
            cursor: not-allowed;
        }

        .signup-wrap .readonly-auto-field {
            background-color: #f0f7fb !important;
            border: 1px solid #b9d7e8 !important;
            color: #0f3d58 !important;
            font-weight: 700;
            font-family: Consolas, "Courier New", monospace;
        }

        .signup-wrap .enabled-field {
            background-color: #ffffff !important;
            border: 1px solid #94a3b8 !important;
            color: #0f293d !important;
        }

        .signup-wrap .enabled-field:focus {
            border-color: #0f5478 !important;
            box-shadow: 0 0 0 3px rgba(15, 84, 120, 0.16) !important;
        }

        .signup-wrap .info-text {
            display: block;
            margin-top: 4px;
            font-size: 11.5px;
            color: #64748b;
        }

        .signup-wrap .input-group > .form-control {
            width: 1% !important;
            flex: 1 1 auto;
        }

        .signup-pw-toggle {
            border: 1px solid #94a3b8;
            border-left: 0;
            background: #f8fafc;
            color: #475569;
            padding: 0 12px;
            border-radius: 0 8px 8px 0;
        }

        .signup-pw-toggle:hover {
            background: #e2e8f0;
            color: #0f293d;
        }

        .btn-nic-search {
            height: 42px;
            padding: 0 22px;
            background: linear-gradient(135deg, #0f5478, #19729d);
            border: 1px solid #0b3f5b;
            color: #ffffff !important;
            font-weight: 700;
            border-radius: 8px;
        }

        .btn-nic-search:hover {
            background: linear-gradient(135deg, #0b3f5b, #0f5478);
        }

        .btn-signup {
            min-width: 240px;
            height: 48px;
            padding: 10px 32px;
            font-weight: 700;
            font-size: 15px;
            border-radius: 10px;
            transition: all 0.16s ease;
        }

        @media (max-width: 576px) {
            .signup-hero {
                padding: 18px;
            }
            .btn-nic-search,
            .btn-signup {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid py-3 signup-wrap">
        <!-- HEADER BANNER -->
        <div class="signup-hero">
            <div class="d-flex flex-wrap align-items-center justify-content-between">
                <div class="d-flex align-items-center mb-3 mb-md-0">
                    <span class="signup-avatar mr-3" aria-hidden="true">
                        <i class="fas fa-user-plus"></i>
                    </span>
                    <div>
                        <h4 class="font-weight-bold mb-1 text-dark">Member Sign Up</h4>
                        <p class="text-muted small mb-0">Verify your NIC in the Coast Guard database, confirm your details, and set a password.</p>
                    </div>
                </div>
                <div class="signup-status-bar">
                    <span class="signup-status-pill">
                        <span>Appointment:</span>
                        <asp:Label class="badge badge-appointment" ID="Label3" runat="server" Text="Appointment"></asp:Label>
                    </span>
                    <span class="signup-status-pill">
                        <span>Account Status:</span>
                        <asp:Label class="badge badge-status" ID="Label4" runat="server" Text="Your status"></asp:Label>
                    </span>
                    <a href="UserLogin.aspx" class="btn btn-sm btn-outline-primary font-weight-bold">
                        <i class="fas fa-sign-in-alt mr-1"></i> Back to Sign In
                    </a>
                </div>
            </div>
        </div>

        <!-- STEP 1: NIC SEARCH -->
        <div class="signup-card mb-4">
            <div class="signup-card-header">
                <span><i class="fas fa-id-card"></i> Step 1: Verify NIC Number</span>
                <span class="signup-step-badge">Required First</span>
            </div>
            <div class="signup-card-body">
                <asp:Panel ID="pnlNicSearch" runat="server" DefaultButton="Button2">
                    <div class="row align-items-end">
                        <div class="col-md-9 mb-2 mb-md-0">
                            <label class="form-label-clean required-field" for="<%= TextBox5.ClientID %>">NIC Number (e.g. 198824000000 or 882400000V)</label>
                            <asp:TextBox CssClass="form-control enabled-field" ID="TextBox5" runat="server"
                                placeholder="Enter your NIC number and click Search"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="Button2" runat="server" Text="Search NIC" CssClass="btn btn-nic-search btn-block w-100" OnClick="Button2_Click" CausesValidation="false" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <!-- STEP 2: PERSONAL & SERVICE INFORMATION -->
        <div class="row mb-4">
            <!-- LEFT CARD: PERSONAL INFORMATION -->
            <div class="col-lg-6 mb-4 mb-lg-0">
                <div class="signup-card">
                    <div class="signup-card-header">
                        <span><i class="fas fa-user"></i> Personal Information</span>
                        <span class="signup-step-badge">HRMS Verified</span>
                    </div>
                    <div class="signup-card-body">
                        <div class="row">
                            <div class="col-sm-5">
                                <div class="form-group">
                                    <label class="form-label-clean" for="<%= TextBox1.ClientID %>">Initials</label>
                                    <asp:TextBox CssClass="form-control disabled-field" ID="TextBox1" runat="server"
                                        placeholder="e.g. AMDE"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-7">
                                <div class="form-group">
                                    <label class="form-label-clean" for="<%= TextBox2.ClientID %>">Surname</label>
                                    <asp:TextBox CssClass="form-control disabled-field" ID="TextBox2" runat="server"
                                        placeholder="e.g. AMARAPATHI"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="form-label-clean" for="<%= TextBox11.ClientID %>">Name with Initials / Full Name</label>
                            <asp:TextBox CssClass="form-control disabled-field" ID="TextBox11" runat="server"
                                placeholder="Name with Initials"></asp:TextBox>
                        </div>

                        <div class="form-group">
                            <label class="form-label-clean required-field" for="<%= TextBox6.ClientID %>">Email Address</label>
                            <asp:TextBox CssClass="form-control enabled-field" ID="TextBox6" runat="server"
                                TextMode="Email" placeholder="e.g. someone@navy.lk or someone@gmail.com"></asp:TextBox>
                        </div>

                        <div class="form-group mb-0">
                            <label class="form-label-clean" for="<%= TextBox12.ClientID %>">SLCG Appointment (For Officers)</label>
                            <asp:TextBox CssClass="form-control enabled-field" ID="TextBox12" runat="server"
                                placeholder="Enter appointment if applicable"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RIGHT CARD: SERVICE & CONTACT INFORMATION -->
            <div class="col-lg-6">
                <div class="signup-card">
                    <div class="signup-card-header">
                        <span><i class="fas fa-address-card"></i> Service &amp; Contact Information</span>
                        <span class="signup-step-badge">Service Profile</span>
                    </div>
                    <div class="signup-card-body">
                        <div class="row">
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="form-label-clean" for="<%= DropDownList1.ClientID %>">SLCG ID Type</label>
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control disabled-field">
                                        <asp:ListItem>OCGN</asp:ListItem>
                                        <asp:ListItem>SCGN</asp:ListItem>
                                        <asp:ListItem>OCGNV</asp:ListItem>
                                        <asp:ListItem>SCGNV</asp:ListItem>
                                        <asp:ListItem>OCGNR</asp:ListItem>
                                        <asp:ListItem>SCGNR</asp:ListItem>
                                        <asp:ListItem>OCGNVR</asp:ListItem>
                                        <asp:ListItem>SCGNVR</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="form-label-clean" for="<%= TextBox4.ClientID %>">SLCG Official Number</label>
                                    <asp:TextBox CssClass="form-control disabled-field" ID="TextBox4" runat="server"
                                        placeholder="e.g. 0901"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="form-label-clean" for="<%= TextBox3.ClientID %>">Official Number (Navy)</label>
                            <asp:TextBox CssClass="form-control disabled-field" ID="TextBox3" runat="server"
                                placeholder="e.g. NRT 2860"></asp:TextBox>
                        </div>

                        <div class="row">
                            <div class="col-sm-6">
                                <div class="form-group mb-sm-0">
                                    <label class="form-label-clean required-field" for="<%= TextBox7.ClientID %>">Contact No 01</label>
                                    <asp:TextBox CssClass="form-control enabled-field" ID="TextBox7" runat="server"
                                        placeholder="e.g. 0710000000"></asp:TextBox>
                                    <small class="info-text">Primary updated contact number</small>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group mb-0">
                                    <label class="form-label-clean" for="<%= TextBox9.ClientID %>">Contact No 02</label>
                                    <asp:TextBox CssClass="form-control enabled-field" ID="TextBox9" runat="server"
                                        placeholder="Optional mobile number"></asp:TextBox>
                                    <small class="info-text">Secondary updated contact number</small>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- STEP 3: LOGIN CREDENTIALS -->
        <div class="signup-card mb-4">
            <div class="signup-card-header">
                <span><i class="fas fa-lock"></i> Step 2: Login Credentials</span>
                <span class="signup-step-badge">Credentials</span>
            </div>
            <div class="signup-card-body">
                <div class="row">
                    <div class="col-md-4">
                        <div class="form-group mb-md-0">
                            <label class="form-label-clean required-field" for="<%= TextBox10.ClientID %>">Login ID</label>
                            <asp:TextBox CssClass="form-control readonly-auto-field" ID="TextBox10" runat="server"
                                ReadOnly="true" autocomplete="off"
                                placeholder="Login ID"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group mb-md-0">
                            <label class="form-label-clean required-field" for="<%= TextBox8.ClientID %>">Password</label>
                            <div class="input-group">
                                <asp:TextBox CssClass="form-control enabled-field" ID="TextBox8" runat="server"
                                    placeholder="Create a password" TextMode="Password" autocomplete="new-password"></asp:TextBox>
                                <div class="input-group-append">
                                    <button type="button" class="btn signup-pw-toggle" onclick="toggleSignupPassword('<%= TextBox8.ClientID %>', this)" aria-label="Show password">
                                        <i class="fas fa-eye"></i>
                                    </button>
                                </div>
                            </div>
                            <small class="info-text">Choose a strong password for your account.</small>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group mb-0">
                            <label class="form-label-clean required-field" for="<%= TextBox13.ClientID %>">Confirm Password</label>
                            <div class="input-group">
                                <asp:TextBox CssClass="form-control enabled-field" ID="TextBox13" runat="server"
                                    placeholder="Re-enter password" TextMode="Password" autocomplete="new-password"></asp:TextBox>
                                <div class="input-group-append">
                                    <button type="button" class="btn signup-pw-toggle" onclick="toggleSignupPassword('<%= TextBox13.ClientID %>', this)" aria-label="Show confirm password">
                                        <i class="fas fa-eye"></i>
                                    </button>
                                </div>
                            </div>
                            <small id="lblPasswordMatchHint" class="info-text">Must match the password entered on the left.</small>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- ACTIONS -->
        <div class="d-flex flex-wrap align-items-center justify-content-between mb-4">
            <a href="UserLogin.aspx" class="btn btn-outline-secondary font-weight-bold mb-2 mb-sm-0">
                <i class="fas fa-arrow-left mr-1"></i> Back to Sign In
            </a>
            <asp:Button ID="Button1" runat="server" Text="Sign Up" CssClass="btn btn-success btn-signup shadow-sm"
                OnClick="Button1_Click" CausesValidation="false" UseSubmitBehavior="false" />
        </div>
    </div>

    <script type="text/javascript">
        function validateContactNumber(input) {
            input.value = input.value.replace(/[^0-9]/g, '');
        }

        function toggleSignupPassword(inputId, btn) {
            var input = document.getElementById(inputId);
            if (!input || !btn) return;
            var icon = btn.querySelector('i');
            var showing = input.type === 'password';
            input.type = showing ? 'text' : 'password';
            if (icon) {
                icon.className = showing ? 'fas fa-eye-slash' : 'fas fa-eye';
            }
        }

        function updatePasswordMatchHint() {
            var pw = document.getElementById('<%= TextBox8.ClientID %>');
            var cpw = document.getElementById('<%= TextBox13.ClientID %>');
            var hint = document.getElementById('lblPasswordMatchHint');
            if (!pw || !cpw || !hint) return;
            if (!cpw.value) {
                hint.className = 'info-text';
                hint.textContent = 'Must match the password entered on the left.';
                return;
            }
            if (pw.value === cpw.value) {
                hint.className = 'info-text text-success font-weight-bold';
                hint.textContent = 'Passwords match.';
            } else {
                hint.className = 'info-text text-danger font-weight-bold';
                hint.textContent = 'Passwords do not match yet.';
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            var contact1 = document.getElementById('<%= TextBox7.ClientID %>');
            var contact2 = document.getElementById('<%= TextBox9.ClientID %>');
            var pw = document.getElementById('<%= TextBox8.ClientID %>');
            var cpw = document.getElementById('<%= TextBox13.ClientID %>');

            if (contact1) {
                contact1.addEventListener('input', function () { validateContactNumber(this); });
            }
            if (contact2) {
                contact2.addEventListener('input', function () { validateContactNumber(this); });
            }
            if (pw) {
                pw.addEventListener('input', updatePasswordMatchHint);
            }
            if (cpw) {
                cpw.addEventListener('input', updatePasswordMatchHint);
            }
        });
    </script>
</asp:Content>
