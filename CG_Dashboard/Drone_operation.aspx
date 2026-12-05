<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Drone_operation.aspx.cs" Inherits="CG_Dashboard.Drone_operation" %>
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
        <div class="col-md-6">
            <%--Left side content here--%>
            <center>
   <img width="100px" src="imgs/generaluser.png"/>
                <h4>Drone Operation - Monitoring </h4>
<span>Account Status - </span>
<asp:Label class="badge badge-pill badge-info" ID="Label1" runat="server" Text="Your status"></asp:Label>
</center>
            Select Date  
            <div class="input-group">
    <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="White" BorderWidth="1px" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px" NextPrevFormat="FullMonth" Width="350px" OnSelectionChanged="Calendar1_SelectionChanged">
        <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
        <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="#333333" VerticalAlign="Bottom" />
        <OtherMonthDayStyle ForeColor="#999999" />
        <SelectedDayStyle BackColor="#333399" ForeColor="White" />
        <TitleStyle BackColor="White" BorderColor="Black" BorderWidth="4px" Font-Bold="True" Font-Size="12pt" ForeColor="#333399" />
        <TodayDayStyle BackColor="#CCCCCC" />
    </asp:Calendar>
                 </div>
                  <div class="form-group">
                      <label>Drone Operation Details </label> <br />
       <label>Region  &nbsp; </label> <br />
                          
                <asp:DropDownList ID="DropDownList3" runat="server" Width="206px">
                 <asp:ListItem Text="RDSR" Value="RDSR" />
                 <asp:ListItem Text="RDWR" Value="RDWR" />
                 <asp:ListItem Text="RDER" Value="RDER" />
                 <asp:ListItem Text="RDNR" Value="RDNR" />
</asp:DropDownList>
                              </div>
              <br />   <div class="form-group"> 
     From 
    <asp:TextBox ID="TextBox5" runat="server" placeholder="From : 0500hrs"></asp:TextBox>
 </div>
                         <div class="form-group">
                             To&nbsp; <asp:TextBox ID="TextBox6" runat="server" placeholder="To : 0500hrs"></asp:TextBox>
 </div>
                                                 <div class="form-group">
    <label>Location</label> 
   <asp:TextBox ID="TextBox7" runat="server" placeholder="Location"></asp:TextBox>
</div>
                                                                          <div class="form-group">
    <label>Remarks </label> 
   &nbsp;<asp:TextBox ID="TextBox2" runat="server" placeholder="Remarks" TextMode="MultiLine" Rows="4" Width="318px"></asp:TextBox>
</div>
                                               
 <label>Selected Date  :</label> <asp:Label ID="Label3" runat="server" Text="Selected date"></asp:Label>

                                        <center>                         
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Recordes" OnClick="Button1_Click"   />                         
                            </center>
             <a href="Home.aspx"><< Back to Home</a><br><br>

            <%--left side content end here --%>
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
            <%--Right side content here--%>
        <center>
             <img width="100px" src="imgs/logo-no-background.png"/>
   <h4>Drone Operation- Monitoring Daily </h4>
   <asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
</center>
            <div class="card card-body mb-3">
                <h5>Search drone operations</h5>
                <div class="row g-2">
                    <div class="col-md-6"><label>Keyword</label><asp:TextBox ID="txtDroneKeyword" runat="server" CssClass="form-control" MaxLength="400" /></div>
                    <div class="col-md-6"><label>Region</label><asp:TextBox ID="txtDroneRegion" runat="server" CssClass="form-control" MaxLength="40" /></div>
                    <div class="col-md-6"><label>From date</label><asp:TextBox ID="txtDroneFrom" runat="server" TextMode="Date" CssClass="form-control" /></div>
                    <div class="col-md-6"><label>To date</label><asp:TextBox ID="txtDroneTo" runat="server" TextMode="Date" CssClass="form-control" /></div>
                </div>
                <div class="mt-2"><asp:Button ID="btnSearchDrone" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearchDrone_Click" CausesValidation="false" /> <asp:Button ID="btnClearDrone" runat="server" Text="Clear Filters" CssClass="btn btn-outline-secondary" OnClick="btnClearDrone_Click" CausesValidation="false" /></div>
                <asp:Label ID="lblDroneMessage" runat="server" CssClass="text-muted d-block mt-2" />
                <asp:Label ID="lblDroneCount" runat="server" CssClass="fw-bold d-block" />
            </div>
            <div class="col">
    <br />

   <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>
   <div class="d-flex align-items-center gap-2"><asp:Button ID="btnPreviousDrone" runat="server" Text="Previous" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnPreviousDrone_Click" CausesValidation="false" /><asp:Label ID="lblDronePage" runat="server" /><asp:Button ID="btnNextDrone" runat="server" Text="Next" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnNextDrone_Click" CausesValidation="false" /></div>
</div>
            <%--right side content end here --%>
        </div>

    </div>
</div>


<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>
