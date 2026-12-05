<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="UserSignup.aspx.cs" Inherits="CG_Dashboard.UserSignup" MaintainScrollPositionOnPostback="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Modern Card Design */
        .modern-card {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.08);
            padding: 25px;
            margin-bottom: 25px;
            transition: all 0.3s ease;
        }
        
        .modern-card:hover {
            box-shadow: 0 8px 25px rgba(0,0,0,0.12);
        }
        
        /* Gradient Header */
        .gradient-header {
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
            padding: 20px;
            border-radius: 10px;
            color: white;
            margin-bottom: 25px;
            text-align: center;
        }
        
        /* Form Fields */
        .form-group {
            margin-bottom: 20px;
        }
        
        .form-control-modern {
            border: 2px solid #e1e5eb;
            border-radius: 8px;
            padding: 10px 15px;
            transition: all 0.3s ease;
        }
        
        .form-control-modern:focus {
            border-color: #1e3c72;
            box-shadow: 0 0 0 0.2rem rgba(30, 60, 114, 0.25);
        }
        
        .disabled-field {
            background-color: #f4f6f9;
            border: 2px solid #e1e5eb;
            color: #6c757d;
            cursor: not-allowed;
        }
        
        .enabled-field {
            background-color: #ffffff;
            border: 2px solid #28a745;
        }
        
        .enabled-field:focus {
            border-color: #28a745;
            box-shadow: 0 0 0 0.2rem rgba(40, 167, 69, 0.25);
        }
        
        /* Button Styles */
        .btn-search {
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
            border: none;
            color: white;
            padding: 10px 25px;
            border-radius: 8px;
            font-weight: 600;
            margin-left: 10px;
            transition: all 0.3s ease;
        }
        
        .btn-search:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(30, 60, 114, 0.3);
        }
        
        .btn-signup {
            background: linear-gradient(135deg, #28a745 0%, #20c997 100%);
            border: none;
            padding: 12px 30px;
            font-weight: 600;
            font-size: 16px;
            border-radius: 50px;
            transition: all 0.3s ease;
        }
        
        .btn-signup:hover:not(:disabled) {
            transform: translateY(-2px);
            box-shadow: 0 5px 20px rgba(40, 167, 69, 0.3);
        }
        
        .btn-signup:disabled {
            background: linear-gradient(135deg, #6c757d 0%, #5a6268 100%);
            cursor: not-allowed;
            opacity: 0.6;
        }
        
        /* Badge Styles */
        .badge-appointment {
            background: linear-gradient(135deg, #ff6b6b 0%, #ee5a24 100%);
            padding: 8px 15px;
            font-size: 14px;
            border-radius: 20px;
        }
        
        .badge-status {
            background: linear-gradient(135deg, #4ecdc4 0%, #44bdaf 100%);
            padding: 8px 15px;
            font-size: 14px;
            border-radius: 20px;
        }
        
        /* Section Divider */
        .section-divider {
            background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
            height: 3px;
            width: 50px;
            margin: 20px auto;
            border-radius: 5px;
        }
        
        /* Required Field */
        .required-field:after {
            content: " *";
            color: red;
            font-weight: bold;
        }
        
        /* Info Text */
        .info-text {
            font-size: 12px;
            color: #6c757d;
            margin-top: 5px;
        }
        
        /* Panel Header */
        .panel-header {
            background: #f8f9fa;
            padding: 12px 20px;
            border-left: 4px solid #1e3c72;
            margin-bottom: 20px;
            font-weight: bold;
            color: #1e3c72;
        }
        
        /* Animation */
        .fade-in {
            animation: fadeIn 0.5s ease-in;
        }
        
        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: translateY(20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
        
        /* Responsive */
        @media (max-width: 768px) {
            .modern-card {
                padding: 15px;
            }
            
            .btn-search {
                margin-top: 10px;
                width: 100%;
            }
        }
        
        /* Flex container for search */
        .search-container {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .search-container .form-control {
            flex: 1;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="fade-in">
        <center>
            <img width="100px" src="imgs/generaluser.png" />
        </center>                                       
        <center>
            <h4>Member Sign Up</h4>
            <span>Appoinment - </span>
            <asp:Label class="badge badge-appointment" ID="Label3" runat="server" Text="Appoinment"></asp:Label>
            <br />
            <span>Account Status - </span>
            <asp:Label class="badge badge-status" ID="Label4" runat="server" Text="Your status"></asp:Label>
            
            <div class="row">
                <div class="col">
                    <hr>
                    <div class="col-md-6 offset-md-3">
                        <label class="required-field">NIC Number (Eg: 19882400000 or 88240000v)</label>
                        <div class="search-container">
                            <asp:TextBox CssClass="form-control form-control-modern" ID="TextBox5" runat="server" 
                                placeholder="NIC Number"></asp:TextBox>
                            <asp:Button ID="Button2" runat="server" Text="Search" CssClass="btn btn-search" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </center>
        
        <div class="container-fluid">
            <div class="row">
                <!-- LEFT CONTENT -->
                <div class="col-md-6">
                    <div class="modern-card">
                        <div class="panel-header">
                            <i class="fas fa-user"></i> Personal Information
                        </div>
                        
                        <div class="form-group">
                            <label>Initials (Eg: JHS)</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="TextBox1" runat="server" 
                                placeholder="Initials"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <label>Name with Initials (Eg: JHS Nilanga)</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="TextBox11" runat="server" 
                                placeholder="Name with Initials" Width="472px"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <label>SLCG ID Type (e.g. OCGN, SCGN, etc.)</label>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-modern">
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
                        
                        <div class="form-group">
                            <label class="required-field">Email (Eg: Someone@gmail.com / Someone@navy.lk)</label>
                            <asp:TextBox CssClass="form-control form-control-modern enabled-field" ID="TextBox6" runat="server" 
                                placeholder="Email"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <label>SLCG Appoinment * For Officers *</label>
                            <asp:TextBox CssClass="form-control form-control-modern enabled-field" ID="TextBox12" runat="server" 
                                placeholder="Appoinment"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <!-- RIGHT CONTENT -->
                <div class="col-md-6">
                    <div class="modern-card">
                        <div class="panel-header">
                            <i class="fas fa-address-card"></i> Service Information
                        </div>
                        
                        <div class="form-group">
                            <label>Surname (Eg: Nilanga)</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="TextBox2" runat="server" 
                                placeholder="Surname"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <label>Official Number - Navy (Eg: NRT 3354)</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="TextBox3" runat="server" 
                                placeholder="Official - Navy"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <label>SLCG Official Number (Eg: 277)</label>
                            <asp:TextBox CssClass="form-control form-control-modern" ID="TextBox4" runat="server" 
                                placeholder="SLCG Number"></asp:TextBox>
                        </div>
                        
                        <div class="form-group">
                            <label class="required-field">Contact No (Eg: 0710000000)</label>
                            <asp:TextBox CssClass="form-control form-control-modern enabled-field" ID="TextBox7" runat="server" 
                                placeholder="Contact No 01"></asp:TextBox>
                            <label class="info-text">Enter your updated contact</label>
                            <br /><br />
                            <asp:TextBox CssClass="form-control form-control-modern enabled-field" ID="TextBox9" runat="server" 
                                placeholder="Contact No 02"></asp:TextBox>
                            <label class="info-text">Enter your updated contact</label>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Login Credentials Section -->
        <div class="container-fluid">
            <div class="row">
                <div class="col-12">
                    <div class="modern-card">
                        <div class="panel-header text-center">
                            <i class="fas fa-lock"></i> Login Credentials
                        </div>
                        
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label class="required-field">Login ID</label>
                                    <asp:TextBox class="form-control form-control-modern enabled-field" ID="TextBox10" runat="server" 
                                        placeholder="Login ID / Email ID"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label class="required-field">Password</label>
                                    <asp:TextBox class="form-control form-control-modern enabled-field" ID="TextBox8" runat="server" 
                                        placeholder="Password" TextMode="Password"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label class="required-field">Confirm Password</label>
                                    <asp:TextBox class="form-control form-control-modern enabled-field" ID="TextBox13" runat="server" 
                                        placeholder="Confirm Password" TextMode="Password"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- Sign Up Button -->
        <div class="text-center mb-4">
            <asp:Button ID="Button1" runat="server" Text="Sign Up" CssClass="btn btn-signup btn-lg" 
                OnClick="Button1_Click" CausesValidation="false" UseSubmitBehavior="false" />
        </div>

        <!-- Back Link -->
        <div class="text-center">
            <a href="Home.aspx">
                <i class="fas fa-arrow-left"></i> << Back to Home
            </a>
        </div>
        <br /><br />
    </div>

    <script type="text/javascript">
        // Add loading effect on search button click
        function showLoading(btn) {
            btn.disabled = true;
            btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Searching...';
        }

        // Add input validation for contact numbers (only numbers)
        function validateContactNumber(input) {
            input.value = input.value.replace(/[^0-9]/g, '');
        }

        // Attach validation to contact number fields
        document.addEventListener('DOMContentLoaded', function () {
            var contact1 = document.getElementById('<%= TextBox7.ClientID %>');
            var contact2 = document.getElementById('<%= TextBox9.ClientID %>');

            if (contact1) {
                contact1.addEventListener('input', function () { validateContactNumber(this); });
            }
            if (contact2) {
                contact2.addEventListener('input', function () { validateContactNumber(this); });
            }
        });
    </script>
</asp:Content>