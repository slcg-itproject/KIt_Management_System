<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Operations_Dashboard.aspx.cs" Inherits="CG_Dashboard.Operations_Dashboard" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="OperationsDashboardContent" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid py-3">
    <h2>Operations dashboard</h2>
    <p>Live record counts from the Operations database. Date and region filters apply where the source table stores those fields.</p>
    <div class="card card-body mb-3">
        <div class="row g-2">
            <div class="col-md-3"><label>From date</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-3"><label>To date</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-3"><label>Region</label><asp:TextBox ID="txtRegion" runat="server" CssClass="form-control" MaxLength="20" /></div>
            <div class="col-md-3 d-flex align-items-end"><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary me-2" OnClick="btnSearch_Click" /><asp:Button ID="btnClear" runat="server" Text="Clear Filters" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" /></div>
        </div>
    </div>
    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-2 text-muted" />
    <div class="table-responsive"><asp:GridView ID="gvSummary" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" EmptyDataText="No Operations modules are available to this user.">
        <Columns>
            <asp:BoundField DataField="Module" HeaderText="Module" />
            <asp:BoundField DataField="Records" HeaderText="Matching records" />
            <asp:BoundField DataField="Latest" HeaderText="Latest date" DataFormatString="{0:yyyy-MM-dd}" HtmlEncode="false" />
            <asp:HyperLinkField HeaderText="Open" Text="View records" DataNavigateUrlFields="Url" />
        </Columns>
    </asp:GridView></div>
</div>
</asp:Content>
