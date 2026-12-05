<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Whale_Watching_monitoring.aspx.cs" Inherits="CG_Dashboard.Whale_Watching_monitoring" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
                    <div class="container-fluid">
      <div class="row">
         <div class="col-md-4">
            <div class="card">
               <div class="card-body">
                  <div class="row">
                     <div class="col">
                        <center>
                           <img width="100px" src="imgs/generaluser.png"/>
                        </center>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col">
                        <center>
                           <h4>Whale Watching - Monitoring </h4>
                           <span>Account Status - </span>
                           <asp:Label class="badge badge-pill badge-info" ID="Label1" runat="server" Text="Your status"></asp:Label>
                        </center>

                     </div>

                  </div>

                  <div class="row">
                     <div class="col">
                        <hr>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col-md-6">


                           Select Date<div class="input-group">
                               <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="White" BorderWidth="1px" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px" NextPrevFormat="FullMonth" Width="350px">
                                   <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
                                   <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="#333333" VerticalAlign="Bottom" />
                                   <OtherMonthDayStyle ForeColor="#999999" />
                                   <SelectedDayStyle BackColor="#333399" ForeColor="White" />
                                   <TitleStyle BackColor="White" BorderColor="Black" BorderWidth="4px" Font-Bold="True" Font-Size="12pt" ForeColor="#333399" />
                                   <TodayDayStyle BackColor="#CCCCCC" />
                               </asp:Calendar>      
                              
                                
 <div class="form-group">
   <%--<asp:TextBox CssClass="form-control" ID="TextBox3" runat="server"  Width="384px" ></asp:TextBox>--%>
</div>

 

</div>

                            <div class="row">
                            <div class="col">
                            <hr>
                            </div>
                            </div>
                         <br />

                          




   <label>Duty Personnel </label>
   <div class="form-group">
       <label>Duty Location </label>
       <asp:TextBox ID="TextBox4" runat="server" placeholder="Duty Location"></asp:TextBox>
   </div>

<div class="form-group">
     Senoro Sailors 
    <asp:TextBox ID="TextBox5" runat="server" placeholder="Local">0</asp:TextBox>
 </div>
                         <div class="form-group">
                             Junior Sailors 
    <asp:TextBox ID="TextBox6" runat="server" placeholder="Foreign">0</asp:TextBox>
 </div>
                                                 <div class="form-group">
    <label>Women Sailors</label> 
   <asp:TextBox ID="TextBox7" runat="server" placeholder="Crew">0</asp:TextBox>
</div>
                                                                          <div class="form-group">
    <label>Police</label> 
   <asp:TextBox ID="TextBox2" runat="server" placeholder="Poloce">0</asp:TextBox>
</div>
                                                                          <div class="form-group">
    <label>Department of Wildlife</label> 
   <asp:TextBox ID="TextBox3" runat="server" placeholder="DWL">0</asp:TextBox>
</div>
                                                 <div class="form-group">
    <label>Total Passengers</label> 
   <asp:TextBox ID="TextBox8" runat="server" placeholder="Total Passengers">0</asp:TextBox> 
                                                     <br />
                                                     <br />
    <asp:Button class="btn btn-primary " ID="Button2" runat="server" Text="Calculate" OnClick="Button2_Click"   />
</div>
 <label>Selected Date  :</label> <asp:Label ID="Label3" runat="server" Text="Selected date"></asp:Label>

                                                                          

</div>
                     <div class="col-md-6">
                         <br />
                         <br />
                         <br />
                         <br />
                         <br />
                         <br />
                         &nbsp;</div>
                  </div>
                  <div class="row">
<div class="col-md-6">
   &nbsp;</div>
                  </div>
                  <div class="row">
                     <div class="col-md-4">
                                                 

                     </div>
                     
                  </div>
                  <div class="row">
                  </div>
                  <div class="row">
                     <div class="col-8 mx-auto">
                        <center>
                           <div class="form-group">
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Recordes" OnClick="Button1_Click"  />
                           </div>
                            <div class="form-group">
</div>
                        </center>
                         &nbsp;<div class="form-group">
                        </div>
                     </div>
                  </div>
               </div>
            </div>

            <a href="Home.aspx"><< Back to Home</a><br><br>
         </div>
         <div class="col-md-8">
            <div class="card">
               <div class="card-body">
                  <div class="row">
                     <div class="col">
                        <center>
                           <img width="100px" src="imgs/logo-no-background.png"/>
                        </center>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col">
                        <center>
                           <h4>Whale Watching - Monitoring Daily </h4>
                           <asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
                        </center>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col">
                        <hr>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col">
                         <br />

                        <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
                
</asp:Content>
