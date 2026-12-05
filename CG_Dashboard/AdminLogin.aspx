<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="CG_Dashboard.AdminLogin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
        <br />
     <%--<h2>login container start here</h2>--%>
  <div class="container">
   <div class="row">
      <div class="col-md-6 mx-auto">
          <%--<h2>out line card start here</h2>--%>
         <div class="card">
            <div class="card-body">
                <%--<h2>member image</h2>--%>
               <div class="row">
                  <div class="col">
                     <center>
                        <img width="150px" src="imgs/AdminUser.png"/>  
                     </center>
                  </div>
               </div>
                <%--<h2>member image end here</h2>--%>

                 <%--<h2>hedding tag </h2>--%>
               <div class="row">
                  <div class="col">
                     <center>
                        <h3>Admin Login</h3>
                     </center>
                  </div>
               </div>
                <%--<h2>hedding tag end </h2>--%>
               <div class="row">
                  <div class="col">
                     <hr>
                  </div>
               </div>
               <div class="row">
                  <div class="col">
                     <label>Admin ID</label>
                     <div class="form-group">
                        <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Member ID"></asp:TextBox>
                     </div>
                     <label>Password</label>
                     <div class="form-group">
                        <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Password" TextMode="Password">master</asp:TextBox>
                     </div>
                     <div class="form-group">
                        <asp:Button class="btn btn-success btn-block btn-lg" ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" />
                     </div>
                     
                  </div>
               </div>
            </div>
         </div>


         <a href="Home.aspx"><< Back to Home</a><br><br>
      </div>
   </div>
</div>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

 

</asp:Content>
