<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Ship_Craft.aspx.cs" Inherits="CG_Dashboard.Ship_Craft" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <%--<script type="text/javascript">
         $(document).ready(function () {

             //$(document).ready(function () {
             //$('.table').DataTable();
             // });

             $(".table").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable();
             //$('.table1').DataTable();
         });
     </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
       


        <br />
    <div class="container-fluid">
      <div class="row">
         <div class="col-md-5">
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
                           <h4>Register&nbsp; Ship &amp; Craft</h4>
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
                     <div class="col-md-9 mx-auto">
   <label>Ship / Craft Name ( Eg: CG 407 )</label>
   <div class="form-group">
       
      <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Ship / Craft Name"></asp:TextBox>
        
   </div>
     <label>Location</label>
    <div class="form-group">
        <div class="input-group">
            <asp:DropDownList ID="DropDownList1" runat="server" Width="321px"></asp:DropDownList>
   </div>
   </div>
                         <div class="row">
   <div class="col">
      <label>OP N/OP Status</label>
      <div class="form-group">
          <asp:DropDownList ID="DropDownList2" runat="server" Width="206px">
              <asp:ListItem Text="OP" Value="OP" />
<asp:ListItem Text="N/OP" Value="N/OP" />
          </asp:DropDownList>
          
      </div>
       <label>N/OP Date </label>
<div class="form-group">
    <asp:Calendar ID="Calendar1" runat="server" AutoPostBack="true" BackColor="White" BorderColor="White" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px" NextPrevFormat="FullMonth" Width="350px" BorderWidth="1px">
        <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
        <NextPrevStyle Font-Size="8pt" ForeColor="#333333" Font-Bold="True" VerticalAlign="Bottom" />
        <OtherMonthDayStyle ForeColor="#999999" />
        <SelectedDayStyle BackColor="#333399" ForeColor="White" />
        <TitleStyle BackColor="White" Font-Bold="True" Font-Size="12pt" ForeColor="#333399" BorderColor="Black" BorderWidth="4px" />
        <TodayDayStyle BackColor="#CCCCCC" />
    </asp:Calendar>
    <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
</div>
       <div class="form-group">
</div>
       <label>Description </label>
<div class="form-group">
   <asp:TextBox CssClass="form-control" ID="TextBox5" runat="server" placeholder="Full Address" TextMode="MultiLine" Rows="4" ></asp:TextBox>
</div>
       
   </div>



</div>
</div>
                    
                  </div>
                 
                  
                  <div class="row">
                            <div class="col-4">
                                <asp:Button ID="Button2" class="btn btn-lg btn-block btn-success" runat="server" Text="Add" OnClick="Button2_Click" />
                            </div>
                            <div class="col-4">
                                <asp:Button ID="Button3" class="btn btn-lg btn-block btn-warning" runat="server" Text="Update" OnClick="Button3_Click" />
                            </div>
                            <div class="col-4">
                                <asp:Button ID="Button4" class="btn btn-lg btn-block btn-danger" runat="server" Text="Delete" OnClick="Button4_Click" />
                            </div>
                        </div>


               </div>
            </div>





            <a href="Home.aspx"><< Back to Home</a><br><br>
         </div>
         <div class="col-md-7">
            <div class="card">
               <div class="card-body">
                  <div class="row">
                     <div class="col">
                        <center>
                           <img width="200px" src="imgs/logo-no-background.png"/>
                        </center>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col">
                        <center>
                           <h4>Ship &amp; Craft Details</h4>
                           <asp:Label class="badge badge-pill badge-info" ID="Label2" runat="server" Text="Your Records"></asp:Label>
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
                         <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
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
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

<ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</asp:Content>
