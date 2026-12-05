<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Handover.aspx.cs" Inherits="CG_Dashboard.Uniform_Handover" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="HandoverHead" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="HandoverBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2">
        <div class="card shadow-sm mb-3">
            <div class="card-header bg-primary text-white"><h4 class="mb-0">My Uniform Handover / Return</h4></div>
            <div class="card-body">
                <asp:Label ID="lblPerson" runat="server" CssClass="d-block mb-3" />
                <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
                <div class="mb-3"><label>Correct a returned request, if applicable</label>
                    <asp:DropDownList ID="ddlCorrection" runat="server" CssClass="form-select" /></div>
                <p>Select quantities from uniforms issued to you. A zero quantity leaves the item out of this handover.</p>
                <div class="table-responsive">
                    <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="False" DataKeyNames="SizeID"
                        CssClass="table table-bordered table-striped" EmptyDataText="No issued items are available for handover.">
                        <Columns>
                            <asp:BoundField DataField="KitGroup" HeaderText="Item" HtmlEncode="true" />
                            <asp:BoundField DataField="KitSize" HeaderText="Size" HtmlEncode="true" />
                            <asp:BoundField DataField="IssuedQuantity" HeaderText="Issued" />
                            <asp:BoundField DataField="ReturnedQuantity" HeaderText="Returned / Pending" />
                            <asp:BoundField DataField="AvailableQuantity" HeaderText="Available" />
                            <asp:TemplateField HeaderText="Handover quantity"><ItemTemplate>
                                <asp:TextBox ID="txtQuantity" runat="server" TextMode="Number" Text="0" CssClass="form-control" min="0" />
                            </ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks"><ItemTemplate>
                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500" />
                            </ItemTemplate></asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <asp:Button ID="btnSubmit" runat="server" Text="Submit Handover Request" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
            </div>
        </div>
        <div class="card shadow-sm"><div class="card-header">My handovers</div><div class="card-body table-responsive">
            <asp:GridView ID="gvHistory" runat="server" AutoGenerateColumns="False" CssClass="table table-striped" EmptyDataText="No handovers found.">
                <Columns><asp:BoundField DataField="HandoverReference" HeaderText="Reference" />
                    <asp:BoundField DataField="SubmittedDate" HeaderText="Submitted" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    <asp:BoundField DataField="Status" HeaderText="Status" HtmlEncode="true" /></Columns>
            </asp:GridView>
        </div></div>
    </div>
</asp:Content>
