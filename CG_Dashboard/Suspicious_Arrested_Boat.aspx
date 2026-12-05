<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Suspicious_Arrested_Boat.aspx.cs" Inherits="CG_Dashboard.Suspicious_Arrested_Boat" %>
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
                           <h4>Suspicious &amp; Arrested Boat Incidents - Monitoring </h4>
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
                               <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="White" BorderWidth="1px" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px" NextPrevFormat="FullMonth" Width="350px" OnSelectionChanged="Calendar1_SelectionChanged">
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

                          




   <label>Arrested Boat Incident Details </label>
   <div class="form-group">
       <label>Region&nbsp; </label>
                       <asp:DropDownList ID="DropDownList3" runat="server" Width="206px">
                           <asp:ListItem Text="RDSR" Value="RDSR" />
                           <asp:ListItem Text="RDWR" Value="RDWR" />
                           <asp:ListItem Text="RDER" Value="RDER" />
                           <asp:ListItem Text="RDNR" Value="RDNR" />
          </asp:DropDownList>
   </div>

<div class="form-group">
     Boat Name 
    <asp:TextBox ID="TextBox5" runat="server" placeholder="Boat Name"></asp:TextBox>
 </div>
                         <div class="form-group">
                             Boat Number &nbsp; <asp:TextBox ID="TextBox6" runat="server" placeholder="Boat Number "></asp:TextBox>
 </div>
                                                 <div class="form-group">
    <label>Arrested Date </label> 
   &nbsp;<asp:TextBox ID="TextBox7" runat="server" placeholder="MM/DD/YYYY"></asp:TextBox>
</div>
                                                                          <div class="form-group">
    <label>Remarks </label> 
   &nbsp;<asp:TextBox ID="TextBox2" runat="server" placeholder="Remarks" TextMode="MultiLine" Rows="4" Width="318px"></asp:TextBox>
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
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Recordes" OnClick="Button1_Click"    />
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
                           <h4>Suspicious &amp; Arrested Boat Incidents- Monitoring Daily </h4>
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
