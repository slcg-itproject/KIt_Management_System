<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Fishing_vessels_in_Custody.aspx.cs" Inherits="CG_Dashboard.Fishing_vessels_in_Custody" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<!-- CONTENT AREA (right of sidebar) -->
<div class="container-fluid">
    <div class="row">

        <!-- LEFT CONTENT -->
        <div class="col-md-12">
            <%--Left side content here--%>
            <center>
   <img width="100px" src="imgs/generaluser.png"/>
                 <h4>Fishing Vessels in Custody - Monitoring </h4>
 <span>Account Status - </span>
 <asp:Label class="badge badge-pill badge-info" ID="Label1" runat="server" Text="Your status"></asp:Label>
</center>
            <br />
             <label>Arrested Boat Details </label>
 <div class="form-group">
    <label>Region&nbsp; </label>
    <asp:DropDownList ID="DropDownList3" runat="server" Width="206px" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged">
       <asp:ListItem Text="RDSR" Value="RDSR" />
       <asp:ListItem Text="RDWR" Value="RDWR" />
       <asp:ListItem Text="RDER" Value="RDER" />
       <asp:ListItem Text="RDNR" Value="RDNR" />
    </asp:DropDownList>
 </div>
             <div class="form-group">
    <label>Location &nbsp; </label>
    <asp:DropDownList ID="DropDownList1" runat="server" Width="206px">
    </asp:DropDownList>
 </div>
 <div class="form-group">
    Boat Number &nbsp; 
    <asp:TextBox ID="TextBox6" runat="server" placeholder="Boat Number " Width="257px"></asp:TextBox>
      &nbsp; <asp:Button class="btn btn-primary " ID="Button2" runat="server" Text="Go" OnClick="Button2_Click"   />
 </div>
 <div class="form-group">
    Boat Name 
    <asp:TextBox ID="TextBox5" runat="server" placeholder="Boat Name" Width="288px"></asp:TextBox>
 </div>
 <div class="form-group">
    <label>Vessel_Type &nbsp;  </label> 
    <asp:DropDownList ID="DropDownList2" runat="server" Width="206px">
       <asp:ListItem>FGD</asp:ListItem>
       <asp:ListItem>Small Boat</asp:ListItem>
       <asp:ListItem>M/D FV</asp:ListItem>
       <asp:ListItem>Foreign FV</asp:ListItem>
       <asp:ListItem>Foreign FV Under FI Custody </asp:ListItem>
    </asp:DropDownList>
 </div>
 <div class="form-group">
    <label>Arrested Date </label> 
    &nbsp;
    <asp:TextBox ID="TextBox7" runat="server" placeholder="MM/DD/YYYY" Width="262px"></asp:TextBox>
 </div>
 <div class="form-group">
    <label>Remarks </label> 
    &nbsp;
    <asp:TextBox ID="TextBox2" runat="server" placeholder="Remarks" TextMode="MultiLine" Rows="4" Width="318px"></asp:TextBox>
 </div>
 <div class="form-group">
    <label>Released Date </label> 
    &nbsp;
    <asp:TextBox ID="TextBox1" runat="server" placeholder="MM/DD/YYYY" Width="262px"></asp:TextBox>
 </div>
                           <div class="row">
                  <div class="col-6 mx-auto">
                     <center>
                        <div class="form-group">
                           <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Recordes" OnClick="Button1_Click"    />
                        </div>
                         <div class="form-group">
   <asp:Button class="btn btn-warning btn-block btn-lg" ID="Button3" runat="server" Text="Update" OnClick="Button3_Click"     />
</div>
                     </center>
                  </div>
               </div>
            <br />
            <a href="Home.aspx"><< Back to Home</a><br><br>

                        <center>
   <img width="100px" src="imgs/logo-no-background.png"/>
                 <h4>Fishing Vessels in Custody </h4>
<asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
</center>
            <div class="row">
   <div class="col">
      <br />
      <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>
   </div>
</div>
            <%--left side content end here --%>
        </div>

        <!-- RIGHT CONTENT -->
        

    </div>
</div>


<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>
