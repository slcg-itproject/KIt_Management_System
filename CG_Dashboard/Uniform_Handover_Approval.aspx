<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uniform_Handover_Approval.aspx.cs" Inherits="CG_Dashboard.Uniform_Handover_Approval" MasterPageFile="~/Site1.Master" %>
<asp:Content ID="ApprovalBody" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid px-0 py-2"><div class="card shadow-sm"><div class="card-header bg-primary text-white"><h4 class="mb-0">Uniform Handover Approval</h4></div><div class="card-body">
        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
        <div class="table-responsive"><asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="False" DataKeyNames="HandoverID"
            CssClass="table table-striped table-bordered" EmptyDataText="No handovers await your approval." OnRowCommand="gvRequests_RowCommand">
            <Columns>
                <asp:BoundField DataField="HandoverReference" HeaderText="Reference" />
                <asp:BoundField DataField="FullName" HeaderText="Personnel" HtmlEncode="true" />
                <asp:BoundField DataField="Station" HeaderText="Station" HtmlEncode="true" />
                <asp:BoundField DataField="SubmittedDate" HeaderText="Submitted" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:TemplateField HeaderText="Remarks"><ItemTemplate><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500" /></ItemTemplate></asp:TemplateField>
                <asp:TemplateField HeaderText="Decision"><ItemTemplate>
                    <asp:Button runat="server" Text="Approve" CommandName="ApproveHandover" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-success btn-sm" />
                    <asp:Button runat="server" Text="Reject" CommandName="RejectHandover" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-danger btn-sm" />
                    <asp:Button runat="server" Text="Return for correction" CommandName="CorrectHandover" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-warning btn-sm" />
                </ItemTemplate></asp:TemplateField>
            </Columns>
        </asp:GridView></div>
    </div></div></div>
</asp:Content>
