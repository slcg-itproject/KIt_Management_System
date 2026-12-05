<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Reusable_Stock.aspx.cs" Inherits="CG_Dashboard.Uniform_Reusable_Stock" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="ReusableBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2"><div class="card shadow-sm"><div class="card-header bg-primary text-white"><h4 class="mb-0">Reusable Uniform Stock</h4></div><div class="card-body table-responsive">
        <asp:GridView ID="gvStock" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" EmptyDataText="No reusable stock recorded.">
            <Columns><asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" /><asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                <asp:BoundField DataField="ReceivedQuantity" HeaderText="Received" /><asp:BoundField DataField="AvailableQuantity" HeaderText="Available" /></Columns>
        </asp:GridView>
        <h5 class="mt-4">Stock transactions</h5>
        <asp:GridView ID="gvTransactions" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" EmptyDataText="No reusable stock transactions recorded.">
            <Columns><asp:BoundField DataField="PerformedDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" /><asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                <asp:BoundField DataField="TransactionType" HeaderText="Type" HtmlEncode="true" /><asp:BoundField DataField="QuantityDelta" HeaderText="Quantity change" />
                <asp:BoundField DataField="SourceReference" HeaderText="Source reference" HtmlEncode="true" /><asp:BoundField DataField="PerformedBy" HeaderText="Performed by" HtmlEncode="true" /></Columns>
        </asp:GridView>
    </div></div></div>
</asp:Content>
