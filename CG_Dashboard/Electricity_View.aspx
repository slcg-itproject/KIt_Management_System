<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Electricity_View.aspx.cs" Inherits="CG_Dashboard.Electricity_View" %>

<%@ Register Src="~/StandaloneSessionHeader.ascx" TagPrefix="slcg" TagName="SessionHeader" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Electricity Bill Review | SLCG</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/slcg-theme.css" rel="stylesheet" />
</head>
<body class="slcg-review">
    <form id="form1" runat="server">
        <slcg:SessionHeader runat="server" ID="SessionHeader" />
        <div>
                        <div class="row">
                <div class="col col-lg-3" style="background-color:#e3f2fd">
                    <div class="container">
                        <center>
                     <h4>Pending Actions</h4>
                        </center>

                              


                   </div>                     
                </div>


                <div class="col" style="background-color:aliceblue">
 

<div class="row">
  <div class="col"> 
                     <center>
                  <h2>Account Information 
                      <br />
                      <asp:Label ID="Label1" runat="server" Text=" Invoice Number :"></asp:Label> <asp:Label ID="Label2" runat="server" Text=" Invoice Number"></asp:Label> <br />
                      <asp:Label ID="Label8" runat="server" Text=" Account Number :"></asp:Label> 
                      <asp:Label ID="Label7" runat="server" Text="Account Number"></asp:Label> 
                      <br />

                                                    <center>
                

             <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False"
    CellPadding="3" BackColor="White" BorderColor="#999999"
    BorderStyle="Solid" BorderWidth="1px" ForeColor="Black"
    GridLines="Vertical">

    <AlternatingRowStyle BackColor="#CCCCCC" />

    <Columns>

        <asp:TemplateField HeaderText="Invoice Number">
            <ItemTemplate>
                <asp:LinkButton ID="lnkInvoice" runat="server"
                    Text='<%# Eval("Invoice_Number") %>'
                    CommandArgument='<%# Eval("Invoice_Number") %>'
                    OnClick="DownloadFile" />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Invoice" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="lnkDownload" runat="server"
                    Text="View Invoice"
                    CommandArgument='<%# Eval("Invoice_Number") %>'
                    OnClick="DownloadFile" />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>

    <FooterStyle BackColor="#CCCCCC" />
    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
    <SortedAscendingCellStyle BackColor="#F1F1F1" />
    <SortedAscendingHeaderStyle BackColor="#808080" />
    <SortedDescendingCellStyle BackColor="#CAC9C9" />
    <SortedDescendingHeaderStyle BackColor="#383838" />

</asp:GridView>


               </center> 
<asp:Label ID="Label9" runat="server" Text=" Remarks :"></asp:Label> <br />
            <asp:TextBox ID="TextBox1" runat="server" Height="195px" TextMode="MultiLine" Width="793px" Font-Size="Larger"></asp:TextBox>          
</h2> 
                         <asp:Button class="btn btn-success btn-block btn-lg" ID="Button1" runat="server" Text="Authorized And Update" OnClick="Button1_Click"  /> <br />
                         <br />
                         <asp:Label ID="Label3" runat="server" Text=" Authorized By :"></asp:Label> 

<asp:Label ID="Label4" runat="server" Text="Name"></asp:Label> 

        
                         </center>



</div>
</div> 
</div>
  </div>
        </div> 
    </form>
</body>
</html>
