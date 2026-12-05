<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Leisure_Boats_yacht_Movement.aspx.cs" Inherits="CG_Dashboard.Leisure_Boats_yacht_Movement" %>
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
                <h4>Leisure Boats &amp; Yacht Movement </h4>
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
                                              <label>Ship / Craft Name </label>
   <div class="form-group">
       <asp:TextBox ID="TextBox4" runat="server" placeholder="Boat Name"></asp:TextBox>
   </div>
     <label>Location</label>
    <div class="form-group">
      <asp:TextBox CssClass="form-control" ID="TextBox11" runat="server" placeholder="Location" Width="384px" ></asp:TextBox>
   </div>
<div class="form-group">
     <label>Local Eg: 01</label> 
    <asp:TextBox ID="TextBox5" runat="server" placeholder="Local">0</asp:TextBox>
 </div>
                         <div class="form-group">
     <label>Foreign Eg: 01</label> 
    <asp:TextBox ID="TextBox6" runat="server" placeholder="Foreign">0</asp:TextBox>
 </div>
                                                 <div class="form-group">
    <label>Crew Eg: 01</label> 
   <asp:TextBox ID="TextBox7" runat="server" placeholder="Crew">0</asp:TextBox>
</div>
                                                 <div class="form-group">
    <label>Total Passengers</label> 
   <asp:TextBox ID="TextBox8" runat="server" placeholder="Total Passengers">0</asp:TextBox> 
    <asp:Button class="btn btn-primary " ID="Button2" runat="server" Text="Calculate" OnClick="Button2_Click"  />
</div>
                                                             <div class="row">
                     <div class="col-md-4">
                         OUT Time <br />
                         ( 0000hrs )
                        <div class="form-group">
                            <asp:TextBox ID="TextBox1" runat="server" Width="216px" placeholder="OUT Time"></asp:TextBox>
                        </div>
                           <label>IN Time <br /> ( 0000hrs )</label>
 <div class="form-group">
     <asp:TextBox ID="TextBox2" runat="server" placeholder="In Time"></asp:TextBox>
     <br />
      <label>Selected Date  :</label> <asp:Label ID="Label3" runat="server" Text="Selected date"></asp:Label>
</div>
                     </div>
                     
                  </div>
                              <div class="row">
                     <div class="col-8 mx-auto">
                        <center>
                           <div class="form-group">
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Deployment" OnClick="Button1_Click"   />
                           </div>
                            
                        </center>
                         <a href="Home.aspx"><< Back to Home</a><br><br>
                         &nbsp;
                     </div>
                  </div>

                                    <center>
                           <img width="100px" src="imgs/logo-no-background.png"/>
                        </center>
             <center>
    <h4>Leisure Boats &amp; Yacht Deployment</h4>
    <asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
 </center>
            <div class="col">
    <br />

   <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>
</div>
            <%--left side content end here --%>
        </div>

        <!-- RIGHT CONTENT -->


    </div>
</div>


<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>
