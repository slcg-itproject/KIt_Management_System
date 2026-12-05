<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Destroyed_Items.aspx.cs" Inherits="CG_Dashboard.Uniform_Destroyed_Items" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="DestroyedBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2"><div class="card shadow-sm"><div class="card-header bg-primary text-white"><h4 class="mb-0">Destroyed Uniform Items</h4></div><div class="card-body table-responsive">
        <asp:GridView ID="gvDestroyed" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" EmptyDataText="No destroyed items recorded.">
            <Columns><asp:BoundField DataField="HandoverReference" HeaderText="Handover" />
                <asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" /><asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                <asp:BoundField DataField="DestroyedQuantity" HeaderText="Quantity" /><asp:BoundField DataField="InspectionDate" HeaderText="Inspected" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:BoundField DataField="InspectedBy" HeaderText="Inspector" HtmlEncode="true" /><asp:BoundField DataField="InspectionRemarks" HeaderText="Remarks" HtmlEncode="true" /></Columns>
        </asp:GridView>
    </div></div></div>
</asp:Content>
