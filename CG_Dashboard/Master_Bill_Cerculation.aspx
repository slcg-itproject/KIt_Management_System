<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Master_Bill_Cerculation.aspx.cs" Inherits="CG_Dashboard.Master_Bill_Cerculation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
           <div class="container-fluid" style="background-color:aliceblue">
    <div class="row">

        <!-- LEFT CONTENT -->
        <div class="col-md-6">
            
                                 <center>
                  <h4>Add Master Bill 
                      <br />
                      <asp:Label ID="Label8" runat="server" Text=" Type :"></asp:Label> 
                      <asp:Label ID="Label7" runat="server" Text="ELB"></asp:Label> 
                      <br />
<asp:Label ID="Label9" runat="server" Text=" ELB ID :"></asp:Label> 
<asp:Label ID="Label10" runat="server" Text="ELB"></asp:Label> </h4> 
                         </center>
<label>Invoice Number (Eg : SLCGFOR24122412) </label>
<div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Invoice Number" Width="284px"></asp:TextBox>
</div>
      <label>Upload Master bill </label>
<div class="form-group">
   <asp:FileUpload runat="server" ID="FileUpload1" />

<hr/>
<asp:Label runat="server" ID="lblMessage" ForeColor="Green" />
</div>

      <div class="form-group">
   <asp:Button class="btn btn-success btn-block btn-lg" ID="Button1" runat="server" Text="Add Master Bill" OnClick="Button1_Click" />
          
          <br />
           
           
          <asp:Button class="btn btn-danger btn-block btn-lg" ID="Button3" runat="server" Text="Delete Master Bill" OnClick="Button3_Click"  />

</div> 
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
            
                    <div class="col">               
      <center>
                 <%-- <img width="100px" src="imgs/logo-no-background.png"/>--%>
                  <h4>Master Bill's </h4>                               

               <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px">
    <Columns>
        
         <asp:BoundField DataField="ID" HeaderText="ID" />
        <asp:BoundField DataField="Invoice_Number" HeaderText="Invoice_Number" />
         <asp:BoundField DataField="Document_Name" HeaderText="Document_Name" />
        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="DownloadFile"
                    CommandArgument='<%# Eval("ID") %>'></asp:LinkButton>
            </ItemTemplate>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
        </asp:TemplateField>
    </Columns>
         <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
         <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
         <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
         <RowStyle BackColor="White" ForeColor="#003399" />
         <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
         <SortedAscendingCellStyle BackColor="#EDF6F6" />
         <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
         <SortedDescendingCellStyle BackColor="#D6DFDF" />
         <SortedDescendingHeaderStyle BackColor="#002876" />
</asp:GridView>

               </center>   
 </div>  
        </div>

    </div>
</div>

    <div class="container-fluid" style="background-color:aliceblue">
    <div class="row">

        <!-- LEFT CONTENT -->
        <div class="col-md-6">
            Left side content here
                 <br />
                 <div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Invoice Number" Width="384px" ></asp:TextBox>
               <asp:Button class="btn btn-primary " ID="Button4" runat="server" Text="Go" OnClick="Button4_Click"   />
</div>
      <center>
       <h4>Add Accounts to Invoice </h4>
            <div class="form-group">
<asp:dropdownlist ID="Dropdownlist2" runat="server" AutoPostBack="True" Font-Size="Large" Width="248px" OnSelectedIndexChanged="Dropdownlist2_SelectedIndexChanged">
    
</asp:dropdownlist>
                <br />
<asp:Label ID="Label1" runat="server" Text="Account Number : "></asp:Label>
<asp:Label ID="Label2" runat="server" Text="Account Number"></asp:Label>
<br />
<asp:Label ID="Label3" runat="server" Text="Certified_officer :"></asp:Label>
<asp:Label ID="Label4" runat="server" Text="Certified_officer"></asp:Label>
<br />
<asp:Label ID="Label5" runat="server" Text="ID :"></asp:Label>
<asp:Label ID="Label6" runat="server" Text="ID"></asp:Label>
                 <asp:TextBox CssClass="form-control" ID="TextBox4" runat="server" placeholder="Remarks" Width="503px" Height="122px" TextMode="MultiLine" ></asp:TextBox>
                <br />
                <asp:Button class="btn btn-success btn-block btn-lg" ID="Accountadd" runat="server" Text="Add Account to list" OnClick="Accountadd_Click"  />
                            <br />               
                                                  <div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox5" runat="server" placeholder="Record ID" Width="260px" ></asp:TextBox>
                          <br />
               <asp:Button class="btn btn-danger " ID="Button5" runat="server" Text="Remove From The List" OnClick="Button5_Click"  />
</div>
                </center>

              <%--<div class="col">               
      <center>--%>
                 <%-- <img width="100px" src="imgs/logo-no-background.png"/>--%>
                  
              <%-- </center> </div> --%> 
                      
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
            Right side content here

                                 
        </div>

    </div>
</div>

    <div class="col-md-16" style="background-color:aliceblue">
    Right side content here
                                  <h4>Electricity Bill Authorized Personnel List</h4>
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
                         
</div>

</asp:Content>