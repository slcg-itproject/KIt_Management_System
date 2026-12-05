<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Handover_Report.aspx.cs" Inherits="CG_Dashboard.Uniform_Handover_Report" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="HandoverReportBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2"><div class="card shadow-sm"><div class="card-header bg-primary text-white"><h4 class="mb-0">Uniform Handover Report</h4></div><div class="card-body">
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
        <div class="row g-2 mb-3">
            <div class="col-md-3"><label>Personnel ID / name</label><asp:TextBox ID="txtPerson" runat="server" CssClass="form-control" /></div>
            <div class="col-md-2"><label>Start date</label><asp:TextBox ID="txtStart" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-2"><label>End date</label><asp:TextBox ID="txtEnd" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-3"><label>Status</label><asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                <asp:ListItem Value="">All statuses</asp:ListItem><asp:ListItem>Pending Divisional Officer Approval</asp:ListItem>
                <asp:ListItem>Forwarded to Kit Stores</asp:ListItem><asp:ListItem>Inspection Pending</asp:ListItem>
                <asp:ListItem>Completed</asp:ListItem><asp:ListItem>Rejected</asp:ListItem><asp:ListItem>Returned for Correction</asp:ListItem>
                <asp:ListItem>Superseded</asp:ListItem>
            </asp:DropDownList></div>
            <div class="col-md-2"><label>Item</label><asp:DropDownList ID="ddlItem" runat="server" CssClass="form-select" /></div>
        </div>
        <div class="mb-3"><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear filters" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
            <asp:Button ID="btnExport" runat="server" Text="Export to Excel" CssClass="btn btn-success" OnClick="btnExport_Click" />
            <button type="button" class="btn btn-outline-secondary" onclick="window.print()">Print</button></div>
        <div class="d-none d-print-block text-center mb-3"><strong>SRI LANKA COAST GUARD<br />LOGISTICS DEPARTMENT<br />UNIFORM HANDOVER REPORT</strong></div>
        <asp:Label ID="lblSummary" runat="server" CssClass="d-block mb-3" />
        <div class="table-responsive"><asp:GridView ID="gvHandovers" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" EmptyDataText="No matching handovers.">
            <Columns><asp:BoundField DataField="HandoverReference" HeaderText="Reference" /><asp:BoundField DataField="SubmittedDate" HeaderText="Submitted" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:BoundField DataField="PersonnelNIC" HeaderText="NIC" /><asp:BoundField DataField="OfficialNo" HeaderText="Official No" />
                <asp:BoundField DataField="FullName" HeaderText="Personnel" HtmlEncode="true" /><asp:BoundField DataField="RankRate" HeaderText="Rank" HtmlEncode="true" />
                <asp:BoundField DataField="Division" HeaderText="Division" HtmlEncode="true" /><asp:BoundField DataField="Station" HeaderText="Station" HtmlEncode="true" />
                <asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" /><asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                <asp:BoundField DataField="RequestedQuantity" HeaderText="Returned" /><asp:BoundField DataField="ReusableQuantity" HeaderText="Reusable" />
                <asp:BoundField DataField="DestroyedQuantity" HeaderText="Destroyed" /><asp:BoundField DataField="Status" HeaderText="Status" HtmlEncode="true" /></Columns>
        </asp:GridView></div>
    </div></div></div>
</asp:Content>
