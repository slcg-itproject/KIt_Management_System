<%@ Page Title="Master Water Bill Circulation" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Master_Water_Bill_Circulation.aspx.cs" Inherits="CG_Dashboard.Master_Water_Bill_Circulation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .water-header-box {
            background: linear-gradient(135deg, #0277bd 0%, #0097a7 100%);
            color: #ffffff;
            padding: 12px 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .water-card {
            background-color: #ffffff;
            border-radius: 10px;
            padding: 25px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.08);
            border: 1px solid #e1f5fe;
            margin-bottom: 20px;
        }
        .info-pill {
            background-color: #e1f5fe;
            border-left: 4px solid #0277bd;
            padding: 8px 12px;
            border-radius: 4px;
            margin-bottom: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid" style="background-color: #f0f8ff; padding: 20px; min-height: 100vh;">
        <div class="water-header-box">
            <h3 class="mb-0"><i class="fas fa-file-invoice-dollar me-2"></i>Civil Engineering Department — Master Water Bill Circulation</h3>
        </div>

        <!-- TOP ROW: UPLOAD & MASTER BILL LIST -->
        <div class="row">
            <!-- LEFT CONTENT: UPLOAD MASTER BILL -->
            <div class="col-md-6 mb-4">
                <div class="water-card">
                    <center>
                        <h4 style="color: #0277bd;"><i class="fas fa-upload me-2"></i>Add Master Water Bill</h4>
                        <div class="info-pill d-inline-block mt-2">
                            <asp:Label ID="Label8" runat="server" Text="Type: " Font-Bold="true"></asp:Label>
                            <asp:Label ID="Label7" runat="server" Text="WTB" ForeColor="#0277bd" Font-Bold="true"></asp:Label>
                            <span class="mx-2">|</span>
                            <asp:Label ID="Label9" runat="server" Text="Reference ID: " Font-Bold="true"></asp:Label>
                            <asp:Label ID="Label10" runat="server" Text="WTB" ForeColor="#0277bd" Font-Bold="true"></asp:Label>
                        </div>
                    </center>

                    <label class="fw-bold mt-3"><i class="fas fa-barcode text-primary me-1"></i>Invoice Number (e.g. SLCGWAT24122412)</label>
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
                <div class="water-card">
                    <center>
                        <h4 style="color: #0277bd;"><i class="fas fa-folder-open me-2"></i>Uploaded Master Water Bills</h4>
                        <hr />
                    </center>

                    <div class="table-responsive">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" BackColor="White" BorderColor="#0277bd" BorderStyle="None" BorderWidth="1px" Width="100%" CssClass="table table-bordered table-striped">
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
                            <FooterStyle BackColor="#e1f5fe" ForeColor="#003399" />
                            <HeaderStyle BackColor="#0277bd" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#e1f5fe" ForeColor="#003399" HorizontalAlign="Left" />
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
                <div class="water-card">
                    <center>
                        <h4 style="color: #0277bd;"><i class="fas fa-share-square me-2"></i>Circulate & Forward Master Bill to Accounts</h4>
                        <p class="text-muted">Select an invoice to circulate, assign relevant water accounts, and forward to certified officers for review.</p>
                        <hr />
                    </center>

                    <div class="row align-items-end mb-4">
                        <div class="col-md-6 col-lg-5">
                            <label class="fw-bold"><i class="fas fa-search text-primary me-1"></i>Select / Search Master Bill Invoice Number</label>
                            <div class="input-group">
                                <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Enter Invoice Number"></asp:TextBox>
                                <asp:Button class="btn btn-primary" ID="Button4" runat="server" Text="Load Invoice" OnClick="Button4_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <!-- ADD ACCOUNTS TO INVOICE FORM -->
                        <div class="col-md-5 mb-4">
                            <div class="p-3 bg-light rounded border">
                                <h5 style="color: #0277bd;"><i class="fas fa-plus-circle me-1"></i>Assign Account to Invoice</h5>
                                <hr />

                                <label class="fw-bold mb-1">Select Water Account:</label>
                                <asp:DropDownList ID="Dropdownlist2" runat="server" AutoPostBack="True" CssClass="form-select mb-3" OnSelectedIndexChanged="Dropdownlist2_SelectedIndexChanged">
                                </asp:DropDownList>

                                <div class="info-pill mb-2">
                                    <asp:Label ID="Label1" runat="server" Text="Account Number: " Font-Bold="true"></asp:Label>
                                    <asp:Label ID="Label2" runat="server" Text="Not Selected" ForeColor="#0277bd"></asp:Label>
                                </div>

                                <div class="info-pill mb-2">
                                    <asp:Label ID="Label3" runat="server" Text="Certified Officer: " Font-Bold="true"></asp:Label>
                                    <asp:Label ID="Label4" runat="server" Text="Not Selected" ForeColor="#0277bd"></asp:Label>
                                </div>

                                <div class="info-pill mb-3">
                                    <asp:Label ID="Label5" runat="server" Text="Officer NIC / ID: " Font-Bold="true"></asp:Label>
                                    <asp:Label ID="Label6" runat="server" Text="Not Selected" ForeColor="#0277bd"></asp:Label>
                                </div>

                                <label class="fw-bold mb-1">Remarks / Instructions:</label>
                                <asp:TextBox CssClass="form-control mb-3" ID="TextBox4" runat="server" placeholder="Enter any circulation remarks..." Height="90px" TextMode="MultiLine"></asp:TextBox>

                                <asp:Button class="btn btn-success btn-lg w-100 mb-3" ID="Accountadd" runat="server" Text="Forward Account to Officer" OnClick="Accountadd_Click" />

                                <hr />
                                <label class="fw-bold text-danger mb-1"><i class="fas fa-trash-alt me-1"></i>Remove Forwarded Record:</label>
                                <div class="input-group">
                                    <asp:TextBox CssClass="form-control" ID="TextBox5" runat="server" placeholder="Enter Record ID to remove"></asp:TextBox>
                                    <asp:Button class="btn btn-danger" ID="Button5" runat="server" Text="Remove" OnClick="Button5_Click" OnClientClick="return confirm('Are you sure you want to remove this record?');" />
                                </div>
                            </div>
                        </div>

                        <!-- FORWARDED ACCOUNTS GRID -->
                        <div class="col-md-7 mb-4">
                            <h5 style="color: #0277bd;"><i class="fas fa-users-cog me-1"></i>Water Bill Authorized Personnel List</h5>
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
                                    <EmptyDataTemplate>
                                        <div class="text-center p-3 text-muted">
                                            <i class="fas fa-info-circle fa-2x mb-2 text-info"></i>
                                            <p class="mb-0">No accounts assigned or pending for this invoice yet.</p>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

