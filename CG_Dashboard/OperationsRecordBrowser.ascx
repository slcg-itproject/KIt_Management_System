<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OperationsRecordBrowser.ascx.cs" Inherits="CG_Dashboard.OperationsRecordBrowser" %>
<asp:Panel ID="pnlBrowser" runat="server" CssClass="card shadow-sm my-4">
    <div class="card-header"><strong>Search all records</strong></div>
    <div class="card-body">
        <div class="row g-2">
            <div class="col-md-3"><label class="form-label">Field</label><asp:DropDownList ID="ddlField" runat="server" CssClass="form-select" /></div>
            <div class="col-md-3"><label class="form-label">Contains</label><asp:TextBox ID="txtValue" runat="server" CssClass="form-control" MaxLength="200" /></div>
            <div class="col-md-3"><label class="form-label">From date</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="form-control" /></div>
            <div class="col-md-3"><label class="form-label">To date</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="form-control" /></div>
        </div>
        <div class="mt-3">
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
            <asp:Button ID="btnClear" runat="server" Text="Clear Filters" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" CausesValidation="false" />
            <asp:Button ID="btnExport" runat="server" Text="Export CSV" CssClass="btn btn-outline-success" OnClick="btnExport_Click" CausesValidation="false" />
            <asp:Label ID="lblCount" runat="server" CssClass="ms-2 fw-bold" />
        </div>
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-muted my-2" />
        <div class="table-responsive"><asp:GridView ID="gvRecords" runat="server" AutoGenerateColumns="true" CssClass="table table-striped table-bordered table-sm" AllowSorting="true" OnSorting="gvRecords_Sorting" EmptyDataText="No matching records." /></div>
        <div class="d-flex align-items-center gap-2">
            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnPrevious_Click" CausesValidation="false" />
            <asp:Label ID="lblPage" runat="server" />
            <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnNext_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Panel>
