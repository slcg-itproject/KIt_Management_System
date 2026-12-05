<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Add_Diployment.aspx.cs" Inherits="CG_Dashboard.Add_Diployment" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid">
    <div class="row">

        <!-- LEFT CONTENT -->
        <div class="col-md-6">
           <%-- Left side content here--%>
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
                           <h4>Daily Deployment Setup </h4>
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
                               <asp:Calendar ID="Calendar1" runat="server" AutoPostBack="true" BackColor="White" BorderColor="White" BorderWidth="1px" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px" NextPrevFormat="FullMonth" Width="350px" OnSelectionChanged="Calendar1_SelectionChanged">
                                   <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
                                   <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="#333333" VerticalAlign="Bottom" />
                                   <OtherMonthDayStyle ForeColor="#999999" />
                                   <SelectedDayStyle BackColor="#333399" ForeColor="White" />
                                   <TitleStyle BackColor="White" BorderColor="Black" BorderWidth="4px" Font-Bold="True" Font-Size="12pt" ForeColor="#333399" />
                                   <TodayDayStyle BackColor="#CCCCCC" />
                               </asp:Calendar>
                                 <label>Selected Date</label>
 <div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Selected Date" Width="384px" ></asp:TextBox>
</div>

  <asp:Button class="btn btn-primary " ID="Button2" runat="server" Text="Go"  />

</div>

                            <div class="row">
                            <div class="col">
                            <hr>
                            </div>
                            </div>
                         <br />

                          




   <label>Ship / Craft Name </label>
   <div class="form-group">
       <asp:DropDownList ID="DropDownList2" AutoPostBack="true" runat="server" Width="266px" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged"></asp:DropDownList>  
   </div>
     <label>Location</label>
    <div class="form-group">
      <asp:TextBox CssClass="form-control" ID="TextBox11" runat="server" placeholder="Location" Width="384px" ></asp:TextBox>
   </div>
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
                         Time
                         ( 0000hrs )
                        <div class="form-group">
                            <asp:TextBox ID="TextBox1" runat="server" Width="216px"></asp:TextBox>
                        </div>
                           <label>Sector / Task</label>
 <div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Sector/ Task" TextMode="MultiLine" Rows="5" Width="384px" ></asp:TextBox>
</div>
                     </div>
                     
                  </div>
                  <div class="row">
                  </div>
                  <div class="row">
                     <div class="col-8 mx-auto">
                        <center>
                           <div class="form-group">
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Add Deployment" OnClick="Button1_Click"  />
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
            <%--End of left side--%> 
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
           <%-- Right side content here--%>
            <center>
   <img width="100px" src="imgs/logo-no-background.png"/>
</center>
            <center>
   <h4>Daily Deployment</h4>
   <asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="User Records"></asp:Label>
</center>
            <div class="col">
    <br />

   <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"></asp:GridView>
</div>
            <%--End of right side --%>
        </div>

    </div>
</div>


<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>