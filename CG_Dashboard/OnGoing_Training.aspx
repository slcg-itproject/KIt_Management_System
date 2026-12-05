<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="OnGoing_Training.aspx.cs" Inherits="CG_Dashboard.OnGoing_Training" %>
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
                 <h4>OnGoing Local Training Programme </h4>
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
        <label>Selected Date  :</label> <asp:Label ID="Label3" runat="server" Text="Selected date"></asp:Label> <br />

            
   <label>Local Course Details : &nbsp;&nbsp; </label>


<div class="form-group">
    Course Type &nbsp; &nbsp;
    <br />
    <asp:DropDownList ID="DropDownList1" runat="server" Width="324px" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
    <br />
     Course Name &nbsp; &nbsp; 
    <br />
    <asp:DropDownList ID="DropDownList2" runat="server" Width="435px"></asp:DropDownList>
 </div>
      <div class="form-group">
    <label>Venue&nbsp; </label> 
   &nbsp;<asp:TextBox ID="TextBox7" runat="server" placeholder="Venue"  Rows="4" Width="404px"></asp:TextBox>
</div>
                               <div class="form-group">
    <label>Remarks &nbsp; </label> 
   &nbsp;<asp:TextBox ID="TextBox1" runat="server" placeholder="Remarks" textmode="MultiLine" Rows="4" Width="404px"></asp:TextBox>
</div>
                                                                          <div class="form-group">
    <label>Commence Date &nbsp; </label> 
                                                                              <asp:Calendar ID="Calendar2" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66" BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#663399" Height="200px" ShowGridLines="True" Width="220px">
                                                                                  <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                                                                                  <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                                                                                  <OtherMonthDayStyle ForeColor="#CC9966" />
                                                                                  <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                                                                                  <SelectorStyle BackColor="#FFCC66" />
                                                                                  <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                                                                                  <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                                                                              </asp:Calendar>
   &nbsp;</div>

                                                                                                   <div class="form-group">
    <label>Terminate Date &nbsp; </label> 
                                                                                                       <asp:Calendar ID="Calendar3" runat="server" BackColor="White" BorderColor="#3366CC" BorderWidth="1px" CellPadding="1" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#003399" Height="200px" Width="220px">
                                                                                                           <DayHeaderStyle BackColor="#99CCCC" ForeColor="#336666" Height="1px" />
                                                                                                           <NextPrevStyle Font-Size="8pt" ForeColor="#CCCCFF" />
                                                                                                           <OtherMonthDayStyle ForeColor="#999999" />
                                                                                                           <SelectedDayStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                                                                                                           <SelectorStyle BackColor="#99CCCC" ForeColor="#336666" />
                                                                                                           <TitleStyle BackColor="#003399" BorderColor="#3366CC" BorderWidth="1px" Font-Bold="True" Font-Size="10pt" ForeColor="#CCCCFF" Height="25px" />
                                                                                                           <TodayDayStyle BackColor="#99CCCC" ForeColor="White" />
                                                                                                           <WeekendDayStyle BackColor="#CCCCFF" />
                                                                                                       </asp:Calendar>
   &nbsp;</div>
                                               

      <div class="form-group">
         <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Recordes" OnClick="Button1_Click"  />
      </div>
       

             <a href="Home.aspx"><< Back to Home</a><br><br>

            <br />
                         <center>
    <img width="100px" src="imgs/logo-no-background.png"/>
                 <h4>OnGoing Local Training Programme&nbsp; - Monitoring Daily </h4>
<asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
 </center>
              
         <br />

        <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>

            <%--left side content end here --%>
        </div>

        <!-- RIGHT CONTENT -->
       

    </div>
</div>

</asp:Content>
