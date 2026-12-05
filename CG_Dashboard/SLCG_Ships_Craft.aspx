<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCG_Ships_Craft.aspx.cs" Inherits="CG_Dashboard.SLCG_Ships_Craft" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                           <h4>Ships and craft information registrations </h4>
                            <br />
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


                           <asp:Label ID="Label3" runat="server" Text="Ship / Craft Name ( Eg: CG 407 )"></asp:Label>
                           <div class="input-group">
<asp:TextBox CssClass="form-control" ID="TextBox15" runat="server" placeholder="Ship / Craft Name ( Eg: CG 407 )"></asp:TextBox>
  <asp:Button class="btn btn-primary " ID="Button2" runat="server" Text="Go" OnClick="Button2_Click"  />

</div>

                            <div class="row">
                            <div class="col">
                            <hr>
                            </div>
                            </div>
                         <br />

                          




   <label>Location </label>
   <div class="form-group">
     <asp:DropDownList ID="DropDownList2" runat="server" Width="321px"></asp:DropDownList>
   </div>
     <label>OP N/OP Status</label>
    <div class="form-group">
                <asp:DropDownList ID="DropDownList3" runat="server" Width="206px">
              <asp:ListItem Text="OP" Value="OP" />
<asp:ListItem Text="N/OP" Value="N/OP" />
          </asp:DropDownList>
   </div>
</div>
                     
                  </div>
                  <div class="row">
                     <div class="col-md-6">
   <asp:Label ID="Label4" runat="server" Text="N/OP Date"></asp:Label>
   <div class="form-group">
       <asp:Calendar ID="Calendar1" runat="server" BackColor="White" BorderColor="White" BorderWidth="1px" Font-Names="Verdana" Font-Size="9pt" ForeColor="Black" Height="190px" NextPrevFormat="FullMonth" Width="350px" OnSelectionChanged="Calendar1_SelectionChanged" >
           <DayHeaderStyle Font-Bold="True" Font-Size="8pt" />
           <NextPrevStyle Font-Bold="True" Font-Size="8pt" ForeColor="#333333" VerticalAlign="Bottom" />
           <OtherMonthDayStyle ForeColor="#999999" />
           <SelectedDayStyle BackColor="#333399" ForeColor="White" />
           <TitleStyle BackColor="White" BorderColor="Black" BorderWidth="4px" Font-Bold="True" Font-Size="12pt" ForeColor="#333399" />
           <TodayDayStyle BackColor="#CCCCCC" />
       </asp:Calendar>
       <asp:Label ID="Label5" runat="server" Text="N/OP Date"></asp:Label>
       <br />
       <div class="form-group">

    
 </div>
   </div>
</div>

                  </div>
                  
                  <div class="row">
                     <div class="col">
                        <label>Description/ Remarks </label>
                        <div class="form-group">
                           <asp:TextBox CssClass="form-control" ID="TextBox5" runat="server" placeholder="Description  " TextMode="MultiLine" Rows="4" ></asp:TextBox>
                        </div>
                     </div>
                  </div>
                  
                  
                  <div class="row">
                     <div class="col-8 mx-auto">
                        <center>
                           <div class="form-group">
                               <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button4" runat="server" Text="Add" OnClick="Button4_Click"  />
                               <br />
                              <asp:Button class="btn btn-primary btn-block btn-lg" ID="Button1" runat="server" Text="Update" OnClick="Button1_Click"  />
                               <br />
                           </div>
                            <div class="form-group">
   <asp:Button class="btn btn-lg btn-block btn-danger" ID="Button3" runat="server" Text="Delete User Permanently"  />
</div>
                        </center>
                       
                        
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
                           <img width="100px" src="imgs/logo-no-background.png"/>
                        </center>
                     </div>
                  </div>
                  <div class="row">
                     <div class="col">
                        <center>
                            <h4 style="box-sizing: border-box; margin-top: 0px; margin-bottom: 0.5rem; font-weight: 500; line-height: 1.2; font-size: 1.5rem; color: rgb(33, 37, 41); font-family: -apple-system, BlinkMacSystemFont, &quot;Segoe UI&quot;, Roboto, &quot;Helvetica Neue&quot;, Arial, &quot;Noto Sans&quot;, &quot;Liberation Sans&quot;, sans-serif, &quot;Apple Color Emoji&quot;, &quot;Segoe UI Emoji&quot;, &quot;Segoe UI Symbol&quot;, &quot;Noto Color Emoji&quot;; font-style: normal; font-variant-ligatures: normal; font-variant-caps: normal; letter-spacing: normal; orphans: 2; text-align: -webkit-center; text-indent: 0px; text-transform: none; widows: 2; word-spacing: 0px; -webkit-text-stroke-width: 0px; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-thickness: initial; text-decoration-style: initial; text-decoration-color: initial;">Ships and craft<span>&nbsp;</span></h4>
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
                        <asp:GridView class="table table-striped table-bordered" ID="GridView1" runat="server"  >
                           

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
