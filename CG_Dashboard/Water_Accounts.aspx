<%@ Page Title="Water Accounts" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Water_Accounts.aspx.cs" Inherits="CG_Dashboard.Water_Accounts" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .water-header-box {
            background: linear-gradient(135deg, #0277bd 0%, #0097a7 100%);
            color: #ffffff;
            padding: 12px 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .account-card {
            background-color: #ffffff;
            border-radius: 10px;
            padding: 25px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.08);
            border: 1px solid #e1f5fe;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid" style="background-color: #f0f8ff; padding: 20px; min-height: 100vh;">
        <div class="water-header-box">
            <h3 class="mb-0"><i class="fas fa-tint me-2"></i>Civil Engineering Department — Water Account Management</h3>
        </div>

        <div class="row">
            <!-- LEFT CONTENT: FORM -->
            <div class="col-md-6 mb-4">
                <div class="account-card">
                    <center>
                        <h4 style="color: #0277bd;"><i class="fas fa-plus-circle me-1"></i>Create / Manage Water Account</h4>
                        <hr />
                    </center>

                    <label class="fw-bold"><i class="fas fa-map-marker-alt text-primary me-1"></i>Location (e.g. SLCG Rohana)</label>
                    <div class="form-group mb-3">
                        <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Location" Width="100%"></asp:TextBox>
                    </div>

                    <label class="fw-bold"><i class="fas fa-id-card text-primary me-1"></i>Account Number (e.g. 0607076208)</label>
                    <div class="form-group mb-3">
                        <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Account Number" Width="100%"></asp:TextBox>
                    </div>

                    <label class="fw-bold"><i class="fas fa-building text-primary me-1"></i>Account Type / Water Board</label>
                    <div class="form-group mb-3">
                        <asp:DropDownList ID="list1" runat="server" CssClass="form-select" Font-Size="Medium" Width="100%">
                            <asp:ListItem Value="NWSDB">NWSDB (National Water Supply & Drainage Board)</asp:ListItem>
                            <asp:ListItem Value="Municipal Council">Municipal Council</asp:ListItem>
                            <asp:ListItem Value="Urban Council">Urban Council</asp:ListItem>
                            <asp:ListItem Value="Community Water Supply">Community Water Supply</asp:ListItem>
                            <asp:ListItem Value="Harbour">Harbour</asp:ListItem>
                            <asp:ListItem Value="Other">Other</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <label class="fw-bold"><i class="fas fa-user-check text-primary me-1"></i>Certified Officer (Eg: NRT 3354)</label>
                    <div class="form-group mb-3">
                        <div class="input-group">
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control" placeholder="Navy Official Number or NIC"></asp:TextBox>
                            <asp:Button class="btn btn-primary" ID="Button5" runat="server" Text="Go" OnClick="Button5_Click" />
                        </div>
                        <asp:DropDownList
                            ID="Dropdownlist2"
                            runat="server"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="Dropdownlist2_SelectedIndexChanged"
                            CssClass="form-select mt-2"
                            Visible="False">
                        </asp:DropDownList>

                        <div class="p-2 mt-2 bg-light rounded border">
                            <asp:Label ID="Label1" runat="server" Text="Name : " Font-Bold="True"></asp:Label>
                            <asp:Label ID="Label2" runat="server" Text="Not Selected" ForeColor="#006699"></asp:Label>
                            <br />
                            <asp:Label ID="Label3" runat="server" Text="NIC / ID : " Font-Bold="True"></asp:Label>
                            <asp:Label ID="Label4" runat="server" Text="Not Selected" ForeColor="#006699"></asp:Label>
                        </div>
                    </div>

                    <div class="form-group mb-3">
                        <asp:Button class="btn btn-success btn-block btn-lg w-100" ID="Button1" runat="server" Text="Add Water Account" OnClick="Button1_Click" />
                    </div>

                    <hr />

                    <label class="fw-bold"><i class="fas fa-search text-primary me-1"></i>Search / Edit by Account Number</label>
                    <div class="form-group mb-3">
                        <div class="input-group">
                            <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Enter Account Number to Search"></asp:TextBox>
                            <asp:Button class="btn btn-primary" ID="Button4" runat="server" Text="Search" OnClick="Button4_Click" />
                        </div>
                    </div>

                    <div class="d-flex gap-2">
                        <asp:Button class="btn btn-primary btn-lg flex-fill" ID="Button2" runat="server" Text="Update Account" OnClick="Button2_Click" />
                        <asp:Button class="btn btn-danger btn-lg flex-fill" ID="Button3" runat="server" Text="Delete Account" OnClick="Button3_Click" OnClientClick="return confirm('Are you sure you want to delete this water account?');" />
                    </div>
                    <asp:Label ID="UpdateMessage" runat="server" role="status" />
                </div>
            </div>

            <!-- RIGHT CONTENT: GRIDVIEW -->
            <div class="col-md-6 mb-4">
                <div class="account-card">
                    <center>
                        <h4 style="color: #0277bd;"><i class="fas fa-list-alt me-1"></i>Registered Water Accounts</h4>
                        <hr />
                    </center>

                    <div class="table-responsive">
                        <asp:GridView class="table table-striped table-bordered table-hover" ID="GridView4" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="100%">
                            <FooterStyle BackColor="White" ForeColor="#000066" />
                            <HeaderStyle BackColor="#0277bd" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

