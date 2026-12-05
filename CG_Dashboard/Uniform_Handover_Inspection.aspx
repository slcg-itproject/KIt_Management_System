<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Handover_Inspection.aspx.cs" Inherits="CG_Dashboard.Uniform_Handover_Inspection" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="InspectionBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2"><div class="card shadow-sm"><div class="card-header bg-primary text-white"><h4 class="mb-0">Uniform Handover Inspection</h4></div><div class="card-body">
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
        <div class="mb-3"><label>Pending handover</label>
            <asp:DropDownList ID="ddlHandover" runat="server" AutoPostBack="true" CssClass="form-select" OnSelectedIndexChanged="ddlHandover_SelectedIndexChanged" /></div>
        <asp:Label ID="lblPerson" runat="server" CssClass="d-block mb-3" />
        <div class="table-responsive"><asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="False" DataKeyNames="HandoverDetailID" CssClass="table table-bordered table-striped" EmptyDataText="Select a pending handover.">
            <Columns>
                <asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" />
                <asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                <asp:BoundField DataField="RequestedQuantity" HeaderText="Returned quantity" />
                <asp:TemplateField HeaderText="Reusable"><ItemTemplate><asp:TextBox ID="txtReusable" runat="server" Text="0" TextMode="Number" CssClass="form-control" min="0" /></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Destroyed"><ItemTemplate><asp:TextBox ID="txtDestroyed" runat="server" Text="0" TextMode="Number" CssClass="form-control" min="0" /></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Remarks"><ItemTemplate><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500" /></ItemTemplate></asp:TemplateField>
            </Columns>
        </asp:GridView></div>
        <asp:Button ID="btnComplete" runat="server" Text="Complete inspection" CssClass="btn btn-primary" OnClick="btnComplete_Click" />
    </div></div></div>
</asp:Content>
