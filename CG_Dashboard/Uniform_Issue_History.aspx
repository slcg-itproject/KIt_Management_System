<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Issue_History.aspx.cs" Inherits="CG_Dashboard.Uniform_Issue_History" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="HistoryBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2"><div class="card shadow-sm"><div class="card-header bg-primary text-white"><h4 class="mb-0">Uniform Issue History Report</h4></div><div class="card-body">
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
        <div class="row g-2 mb-3">
            <div class="col-md-3"><label>Item category</label><asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" /></div>
            <div class="col-md-3"><label>Item</label><asp:DropDownList ID="ddlItem" runat="server" CssClass="form-select" /></div>
            <div class="col-md-2"><label>Start date</label><asp:TextBox ID="txtStart" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-2"><label>End date</label><asp:TextBox ID="txtEnd" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-3"><label>Personnel ID / name</label><asp:TextBox ID="txtPerson" runat="server" CssClass="form-control" /></div>
            <div class="col-md-2"><label>Station</label><asp:TextBox ID="txtStation" runat="server" CssClass="form-control" /></div>
        </div>
        <div class="mb-3"><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear filters" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
            <asp:Button ID="btnExcel" runat="server" Text="Export to Excel" CssClass="btn btn-success" OnClick="btnExcel_Click" />
            <button type="button" class="btn btn-outline-secondary" onclick="window.print()">Print</button></div>
        <div class="d-none d-print-block text-center mb-3"><strong>SRI LANKA COAST GUARD<br />LOGISTICS DEPARTMENT<br />UNIFORM ISSUE HISTORY REPORT</strong></div>
        <asp:Label ID="lblSummary" runat="server" CssClass="d-block mb-3" />
        <div class="table-responsive"><asp:GridView ID="gvIssues" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" EmptyDataText="No matching issues.">
            <Columns><asp:BoundField DataField="IssueReferenceID" HeaderText="Issue reference" /><asp:BoundField DataField="IssueDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="OfficialNo" HeaderText="Official No" /><asp:BoundField DataField="FullName" HeaderText="Personnel" HtmlEncode="true" />
                <asp:BoundField DataField="RankRate" HeaderText="Rank" HtmlEncode="true" /><asp:BoundField DataField="Station" HeaderText="Station" HtmlEncode="true" />
                <asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" /><asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                <asp:BoundField DataField="IssuedQuantity" HeaderText="Quantity" />
                <asp:BoundField DataField="NewQuantity" HeaderText="New" />
                <asp:BoundField DataField="ReusableQuantity" HeaderText="Reused" />
                <asp:BoundField DataField="IssuedByName" HeaderText="Issued by" HtmlEncode="true" />
                <asp:BoundField DataField="Remarks" HeaderText="Remarks" HtmlEncode="true" /></Columns>
        </asp:GridView></div>
    </div></div></div>
</asp:Content>
