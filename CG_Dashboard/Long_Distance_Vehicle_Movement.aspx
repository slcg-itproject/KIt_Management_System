<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Long_Distance_Vehicle_Movement.aspx.cs" Inherits="CG_Dashboard.Long_Distance_Vehicle_Movement" %>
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
                      <h4>Long Distance Vehicle Movement - Monitoring </h4>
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
                                <label>Selected Date  :</label> <asp:Label ID="Label3" runat="server" Text="Selected date"></asp:Label>


                                 <br />
   <label>Vehicle Movement </label>


<div class="form-group">
     Vehicle Number 
    <asp:TextBox ID="TextBox5" runat="server" placeholder="Vehicle Number"></asp:TextBox>
 </div>
      <div class="form-group">
    <label>DTG </label> 
   &nbsp;<asp:TextBox ID="TextBox7" runat="server" placeholder="DTG"></asp:TextBox>
</div>
                                                                          <div class="form-group">
    <label>Description </label> 
   &nbsp;<asp:TextBox ID="TextBox2" runat="server" placeholder="Description" TextMode="MultiLine" Rows="4" Width="318px"></asp:TextBox>
</div>
                          <div class="row">
                     <div class="col-8 mx-auto">
                        <center>
                           <div class="form-group">
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Recordes" OnClick="Button1_Click"    />
                           </div>
                            
                        </center>
                         &nbsp;
                     </div>
                  </div>

         <a href="Home.aspx"><< Back to Home</a><br><br>
            <%--left side content end here --%>
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
            <%--Right side content here--%>
              <center>
     <img width="100px" src="imgs/logo-no-background.png"/>
                   <h4>Long Distance Vehicle Movement- Monitoring Daily </h4>
 <asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
  </center>
             <div class="col">
     <br />

    <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>
 </div>
            <%--right side content end here --%>
        </div>

    </div>
    </div>



<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>
