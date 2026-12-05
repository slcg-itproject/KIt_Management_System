<%@ Page Title="Master Telecommunication Bill Circulation" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Master_Telecommunication_Bill_Circulation.aspx.cs" Inherits="CG_Dashboard.Master_Telecommunication_Bill_Circulation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .telecom-header-box {
            background: linear-gradient(135deg, #283593 0%, #4527a0 100%);
            color: #ffffff;
            padding: 12px 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .telecom-card {
            background-color: #ffffff;
            border-radius: 10px;
            padding: 25px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.08);
            border: 1px solid #ede7f6;
            margin-bottom: 20px;
        }
        .info-pill {
            background-color: #ede7f6;
            border-left: 4px solid #4527a0;
            padding: 8px 12px;
            border-radius: 4px;
            margin-bottom: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid" style="background-color: #f3f0f9; padding: 20px; min-height: 100vh;">
        <div class="telecom-header-box">
            <h3 class="mb-0"><i class="fas fa-file-invoice-dollar me-2"></i>Electrical Department — Master Telecommunication Bill Circulation</h3>
        </div>

        <!-- TOP ROW: UPLOAD & MASTER BILL LIST -->
        <div class="row">
            <!-- LEFT CONTENT: UPLOAD MASTER BILL -->
            <div class="col-md-6 mb-4">
                <div class="telecom-card">
                    <center>
                        <h4 style="color: #283593;"><i class="fas fa-upload me-2"></i>Add Master Telecommunication Bill</h4>
                        <div class="info-pill d-inline-block mt-2">
                            <asp:Label ID="Label8" runat="server" Text="Type: " Font-Bold="true"></asp:Label>
                            <asp:Label ID="Label7" runat="server" Text="TELB" ForeColor="#4527a0" Font-Bold="true"></asp:Label>
                            <span class="mx-2">|</span>
                            <asp:Label ID="Label9" runat="server" Text="Reference ID: " Font-Bold="true"></asp:Label>
                            <asp:Label ID="Label10" runat="server" Text="TELB" ForeColor="#4527a0" Font-Bold="true"></asp:Label>
                        </div>
                    </center>

                    <label class="fw-bold mt-3"><i class="fas fa-barcode text-primary me-1"></i>Invoice Number (e.g. SLCGTEL24122412)</label>
                    <div class="form-group mb-3">
                        <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Enter Invoice Number" Width="100%"></asp:TextBox>
                    </div>

                    <label class="fw-bold"><i class="fas fa-paperclip text-primary me-1"></i>Upload Master Bill Document (PDF / Image)</label>
                    <div class="form-group mb-3">
                        <asp:FileUpload runat="server" ID="FileUpload1" CssClass="form-control" />
                        <asp:Label runat="server" ID="lblMessage" ForeColor="Green" CssClass="d-block mt-1 font-weight-bold" />
                    </div>

                    <div class="d-flex gap-2 mt-4">
                        <asp:Button class="btn btn-success btn-lg flex-fill" ID="Button1" runat="server" Text="Add Master Bill" OnClick="Button1_Click" />
                        <asp:Button class="btn btn-danger btn-lg" ID="Button3" runat="server" Text="Delete Master Bill" OnClick="Button3_Click" OnClientClick="return confirm('Are you sure you want to delete this master bill?');" />
                    </div>
                </div>
            </div>

            <!-- RIGHT CONTENT: MASTER BILL GRID -->
            <div class="col-md-6 mb-4">
                <div class="telecom-card">
                    <center>
                        <h4 style="color: #283593;"><i class="fas fa-folder-open me-2"></i>Uploaded Master Telecommunication Bills</h4>
                        <hr />
                    </center>

                    <div class="table-responsive">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" BackColor="White" BorderColor="#4527a0" BorderStyle="None" BorderWidth="1px" Width="100%" CssClass="table table-bordered table-striped">
                            <Columns>
                                <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-Width="50px" />
                                <asp:BoundField DataField="Invoice_Number" HeaderText="Invoice Number" />
                                <asp:BoundField DataField="Document_Name" HeaderText="Document Name" />
                                <asp:TemplateField HeaderText="Document" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="DownloadFile"
                                            CssClass="btn btn-sm btn-outline-primary"
                                            CommandArgument='<%# Eval("ID") %>'>
                                            <i class="fas fa-download me-1"></i>Download
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#ede7f6" ForeColor="#003399" />
                            <HeaderStyle BackColor="#283593" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#ede7f6" ForeColor="#003399" HorizontalAlign="Left" />
                            <RowStyle BackColor="White" ForeColor="#333333" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="White" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- LOWER SECTION: CIRCULATION & ACCOUNT FORWARDING -->
        <div class="row">
            <div class="col-12">
                <div class="telecom-card">
                    <center>
                        <h4 style="color: #283593;"><i class="fas fa-share-square me-2"></i>Circulate & Forward Master Bill to Accounts</h4>
                        <p class="text-muted">Select an invoice to circulate, assign relevant telecommunication accounts, and forward to certified officers for review.</p>
                        <hr />
                    </center>

                    <div class="row align-items-end mb-4">
                        <div class="col-md-6 col-lg-5">
                            <label class="fw-bold"><i class="fas fa-search text-primary me-1"></i>Select / Search Master Bill Invoice Number</label>
                            <div class="input-group">
                                <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Enter Invoice Number to Circulate"></asp:TextBox>
                                <asp:Button class="btn btn-primary" ID="Button4" runat="server" Text="Find Invoice" OnClick="Button4_Click" />
                            </div>
                        </div>

                        <div class="col-md-6 col-lg-7 mt-3 mt-md-0">
                            <label class="fw-bold"><i class="fas fa-list text-primary me-1"></i>Select Registered Telecommunication Account</label>
                            <asp:DropDownList ID="Dropdownlist2" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="Dropdownlist2_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <!-- SELECTED ACCOUNT DETAILS -->
                    <div class="row mb-4">
                        <div class="col-md-4 mb-2">
                            <div class="info-pill">
                                <strong>Account Number: </strong>
                                <asp:Label ID="Label1" runat="server" Text="Not Selected" ForeColor="#283593"></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-4 mb-2">
                            <div class="info-pill">
                                <strong>Location: </strong>
                                <asp:Label ID="Label2" runat="server" Text="Not Selected" ForeColor="#283593"></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-4 mb-2">
                            <div class="info-pill">
                                <strong>Account Type: </strong>
                                <asp:Label ID="Label3" runat="server" Text="Not Selected" ForeColor="#283593"></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-6 mb-2">
                            <div class="info-pill">
                                <strong>Certified Officer: </strong>
                                <asp:Label ID="Label4" runat="server" Text="Not Selected" ForeColor="#283593"></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-6 mb-2">
                            <div class="info-pill">
                                <strong>Officer NIC / ID: </strong>
                                <asp:Label ID="Label5" runat="server" Text="Not Selected" ForeColor="#283593"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <!-- REMARKS & FORWARD BUTTON -->
                    <label class="fw-bold"><i class="fas fa-comment-alt text-primary me-1"></i>Remarks / Forwarding Instructions</label>
                    <div class="form-group mb-3">
                        <asp:TextBox CssClass="form-control" ID="TextBox4" runat="server" TextMode="MultiLine" Rows="2" placeholder="Enter remarks or instructions for the certifying officer..."></asp:TextBox>
                    </div>

                    <div class="mb-4">
                        <asp:Button class="btn btn-success btn-lg px-4" ID="Accountadd" runat="server" Text="Forward Master Bill to Account" OnClick="Accountadd_Click" />
                    </div>

                    <hr />

                    <!-- FORWARDED BILLS LIST & DELETE SECTION -->
                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <h5 class="mb-0 text-dark"><i class="fas fa-tasks me-2"></i>Forwarded Accounts for Current Invoice</h5>
                        <div class="d-flex align-items-center gap-2">
                            <asp:TextBox CssClass="form-control form-control-sm" ID="TextBox5" runat="server" placeholder="Enter Record ID to delete" Width="200px"></asp:TextBox>
                            <asp:Button class="btn btn-outline-danger btn-sm" ID="Button5" runat="server" Text="Delete Record" OnClick="Button5_Click" OnClientClick="return confirm('Delete this forwarded bill record?');" />
                        </div>
                    </div>

                    <div class="table-responsive">
                        <asp:GridView ID="GridView4" runat="server" BackColor="White" BorderColor="#4527a0" BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="100%" CssClass="table table-bordered table-hover">
                            <FooterStyle BackColor="#ede7f6" ForeColor="#003399" />
                            <HeaderStyle BackColor="#283593" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#ede7f6" ForeColor="#003399" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#333333" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="White" />
                        </asp:GridView>
                    </div>

                    <!-- Hidden status label for state tracking -->
                    <asp:Label ID="Label6" runat="server" Visible="false"></asp:Label>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

