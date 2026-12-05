<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Telecommunication_View.aspx.cs" Inherits="CG_Dashboard.Telecommunication_View" %>

<%@ Register Src="~/StandaloneSessionHeader.ascx" TagPrefix="slcg" TagName="SessionHeader" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Telecommunication Bill Review & Authorization</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="fontawesome/css/all.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f3f0f9;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            padding: 30px;
        }
        .review-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 5px 25px rgba(0,0,0,0.1);
            overflow: hidden;
            border: 1px solid #ede7f6;
        }
        .review-header {
            background: linear-gradient(135deg, #283593 0%, #4527a0 100%);
            color: white;
            padding: 20px;
            text-align: center;
        }
        .info-pill {
            background-color: #ede7f6;
            border-left: 4px solid #4527a0;
            padding: 10px 15px;
            border-radius: 6px;
            margin-bottom: 15px;
        }
    </style>
    <link href="css/slcg-theme.css" rel="stylesheet" />
</head>
<body class="slcg-review">
    <form id="form1" runat="server">
        <slcg:SessionHeader runat="server" ID="SessionHeader" />
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-9 col-md-11">
                    <div class="review-card">
                        <div class="review-header">
                            <h3 class="mb-1"><i class="fas fa-broadcast-tower me-2"></i>Telecommunication Bill Verification & Certification</h3>
                            <p class="mb-0 small text-light">Electrical Department — Telecommunication Management System</p>
                        </div>

                        <div class="p-4">
                            <div class="row mb-3">
                                <div class="col-md-6">
                                    <div class="info-pill">
                                        <asp:Label ID="Label1" runat="server" Text="Master Bill Invoice:" Font-Bold="True" CssClass="me-2"></asp:Label>
                                        <asp:Label ID="Label2" runat="server" Text="" Font-Bold="True" ForeColor="#283593"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="info-pill">
                                        <asp:Label ID="Label8" runat="server" Text="Account / Line No:" Font-Bold="True" CssClass="me-2"></asp:Label>
                                        <asp:Label ID="Label7" runat="server" Text="" Font-Bold="True" ForeColor="#4527a0"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="mb-4">
                                <h5 class="text-secondary mb-2"><i class="fas fa-file-pdf me-2"></i>Attached Master Bill Document</h5>
                                <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Invoice Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInv" runat="server" Text='<%# Eval("Invoice_Number") %>' Font-Bold="True" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Document_Name" HeaderText="Document Name" />
                                        <asp:TemplateField HeaderText="Document Download" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDownload" runat="server" Text="Download Document" OnClick="DownloadFile"
                                                    CssClass="btn btn-sm btn-outline-primary"
                                                    CommandArgument='<%# Eval("Invoice_Number") %>'>
                                                    <i class="fas fa-download me-1"></i>Download Master Bill
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#283593" Font-Bold="True" ForeColor="White" />
                                </asp:GridView>
                            </div>

                            <div class="form-group mb-4">
                                <label class="fw-bold mb-1"><i class="fas fa-comment-alt me-1 text-primary"></i><asp:Label ID="Label9" runat="server" Text="Remarks / Verification Notes:"></asp:Label></label>
                                <asp:TextBox ID="TextBox1" runat="server" Height="120px" TextMode="MultiLine" CssClass="form-control" Font-Size="Medium"></asp:TextBox>
                            </div>

                            <div class="d-flex justify-content-between align-items-center p-3 bg-light rounded border mb-4">
                                <div>
                                    <asp:Label ID="Label3" runat="server" Text="Certified Officer:" Font-Bold="True" CssClass="me-2"></asp:Label>
                                    <asp:Label ID="Label4" runat="server" Text="Name" Font-Bold="True" ForeColor="#283593"></asp:Label>
                                </div>
                            </div>

                            <center>
                                <asp:Button class="btn btn-success btn-lg px-5 py-2 shadow" ID="Button1" runat="server" Text="Authorize and Certify Bill" OnClick="Button1_Click" />
                            </center>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>

