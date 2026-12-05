<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Water_View.aspx.cs" Inherits="CG_Dashboard.Water_View" %>

<%@ Register Src="~/StandaloneSessionHeader.ascx" TagPrefix="slcg" TagName="SessionHeader" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Water Bill Review & Authorization</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="fontawesome/css/all.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f0f8ff;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            padding: 30px;
        }
        .review-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 5px 25px rgba(0,0,0,0.1);
            overflow: hidden;
            border: 1px solid #b3e5fc;
        }
        .review-header {
            background: linear-gradient(135deg, #0277bd 0%, #0097a7 100%);
            color: white;
            padding: 20px;
            text-align: center;
        }
        .info-pill {
            background-color: #e1f5fe;
            border-left: 4px solid #0277bd;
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
                            <h3 class="mb-1"><i class="fas fa-tint me-2"></i>Water Bill Verification & Certification</h3>
                            <p class="mb-0 small text-light">Civil Engineering Department Water Management System</p>
                        </div>

                        <div class="p-4">
                            <div class="row mb-3">
                                <div class="col-md-6">
                                    <div class="info-pill">
                                        <asp:Label ID="Label1" runat="server" Text="Invoice Number:" Font-Bold="True"></asp:Label>
                                        <h5 class="mb-0 text-primary">
                                            <asp:Label ID="Label2" runat="server" Text="Invoice Number"></asp:Label>
                                        </h5>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="info-pill">
                                        <asp:Label ID="Label8" runat="server" Text="Account Number:" Font-Bold="True"></asp:Label>
                                        <h5 class="mb-0 text-primary">
                                            <asp:Label ID="Label7" runat="server" Text="Account Number"></asp:Label>
                                        </h5>
                                    </div>
                                </div>
                            </div>

                            <h5 class="fw-bold text-secondary mb-2"><i class="fas fa-file-invoice me-2"></i>Master Bill Document</h5>
                            <div class="table-responsive mb-4">
                                <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False"
                                    CellPadding="3" BackColor="White" BorderColor="#b3e5fc"
                                    BorderStyle="Solid" BorderWidth="1px" Width="100%" CssClass="table table-bordered">
                                    <AlternatingRowStyle BackColor="#f1f8fe" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Invoice Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInv" runat="server" Text='<%# Eval("Invoice_Number") %>' Font-Bold="true"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice Document" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDownload" runat="server"
                                                    Text="Download / View Master Bill"
                                                    CssClass="btn btn-outline-primary btn-sm"
                                                    CommandArgument='<%# Eval("Invoice_Number") %>'
                                                    OnClick="DownloadFile">
                                                    <i class="fas fa-file-pdf me-1"></i>View Master Bill
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#0277bd" Font-Bold="True" ForeColor="White" />
                                </asp:GridView>
                            </div>

                            <div class="form-group mb-4">
                                <label class="fw-bold mb-1"><i class="fas fa-comment-alt me-1 text-primary"></i><asp:Label ID="Label9" runat="server" Text="Remarks / Verification Notes:"></asp:Label></label>
                                <asp:TextBox ID="TextBox1" runat="server" Height="120px" TextMode="MultiLine" CssClass="form-control" Font-Size="Medium"></asp:TextBox>
                            </div>

                            <div class="d-flex justify-content-between align-items-center p-3 bg-light rounded border mb-4">
                                <div>
                                    <asp:Label ID="Label3" runat="server" Text="Certified Officer:" Font-Bold="True" CssClass="me-2"></asp:Label>
                                    <asp:Label ID="Label4" runat="server" Text="Name" Font-Bold="True" ForeColor="#0277bd"></asp:Label>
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

