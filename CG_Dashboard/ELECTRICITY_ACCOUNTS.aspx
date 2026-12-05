<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ELECTRICITY_ACCOUNTS.aspx.cs" Inherits="CG_Dashboard.ELECTRICITY_ACCOUNTS" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


        <section>
       
           
        </section>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid" style="background-color:aliceblue">
    <div class="row">

        <!-- LEFT CONTENT -->
        <div class="col-md-6">
          <%--  Left side content here--%>
              <div class="col"> 
                     <center>
                  <h4>Create New Account</h4>
                         </center>
<label>Location ( SLCG Rohana )</label>
<div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Location" Width="383px"></asp:TextBox>
</div>
      <label>Account Number ( 0607076208 )</label>
<div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Account Number" Width="262px"></asp:TextBox>
</div>
      <label>Account Type ( EDL )</label>
<div class="form-group">
    <asp:dropdownlist ID="list1" runat="server" AutoPostBack="True" Font-Size="Large" Width="248px">
        <asp:ListItem>EDL</asp:ListItem>
        <asp:ListItem>LECO</asp:ListItem>
        <asp:ListItem>HARBOUR</asp:ListItem>
    </asp:dropdownlist>
</div>
      <br />
      <label>Certified Officer (Eg: NRT 3354)</label>
      <div class="form-group">
          <asp:TextBox ID="TextBox4" runat="server" placeholder="Navy Official Number or NIC"></asp:TextBox> <asp:Button class="btn btn-primary " ID="Button5" runat="server" Text="Go" OnClick="Button5_Click"   /> <br />
          <asp:DropDownList
    ID="Dropdownlist2"
    runat="server"
    AutoPostBack="true"
    OnSelectedIndexChanged="Dropdownlist2_SelectedIndexChanged" Width="393px" Visible="False">
</asp:DropDownList>

          <br />
          <asp:Label ID="Label1" runat="server" Text="Name : "></asp:Label>
          <asp:Label ID="Label2" runat="server" Text="Name"></asp:Label>
          <br />
          <asp:Label ID="Label3" runat="server" Text="ID :"></asp:Label>
          <asp:Label ID="Label4" runat="server" Text="ID"></asp:Label>
</div>

      <div class="form-group">
   <asp:Button class="btn btn-success btn-block btn-lg" ID="Button1" runat="server" Text="Add Electricity Account" OnClick="Button1_Click" />
          <br />
          <br />
           <div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Account Number" Width="384px" ></asp:TextBox>
               <asp:Button class="btn btn-primary " ID="Button4" runat="server" Text="Go" OnClick="Button4_Click"  />
</div>
           <br />
  
         
          <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button2" runat="server" Text="update Account" OnClick="Button2_Click" />
          <asp:Label ID="UpdateMessage" runat="server" role="status" />
          <asp:Button class="btn btn-danger btn-block btn-lg" ID="Button3" runat="server" Text="Delete Account" OnClick="Button3_Click" />
</div>         
      </div>
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
           <%-- Right side content here--%>
                            <div class="col" style="background-color:aliceblue">
<div class="row">




  <div class="col">               
      <center>
                 <%-- <img width="100px" src="imgs/logo-no-background.png"/>--%>
                  <h4>Electricity Account's </h4>
                                    <asp:GridView class="table table-striped table-bordered" ID="GridView4" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
    <FooterStyle BackColor="White" ForeColor="#000066" />
    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
    <RowStyle ForeColor="#000066" />
    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
    <SortedAscendingCellStyle BackColor="#F1F1F1" />
    <SortedAscendingHeaderStyle BackColor="#007DBB" />
    <SortedDescendingCellStyle BackColor="#CAC9C9" />
    <SortedDescendingHeaderStyle BackColor="#00547E" />
</asp:GridView>
               </center> </div>  
</div>
  </div>    
        </div>

    </div>
</div>
  </asp:Content>
