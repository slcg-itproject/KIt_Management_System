<%@ Page Title="Inbox - Pending Actions" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Inbox.aspx.cs" Inherits="CG_Dashboard.Inbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .action-link {
            color: #0a4b6e;
            text-decoration: none;
            font-weight: bold;
            padding: 5px 10px;
            background: #e8f0fe;
            border-radius: 4px;
            display: inline-block;
        }
        .action-link:hover {
            text-decoration: none;
            background: #0a4b6e;
            color: white;
        }
        .inbox-container {
            background: #f4f6f9;
            min-height: 100vh;
            padding: 20px;
        }
        .inbox-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.08);
            margin-bottom: 25px;
            overflow: hidden;
        }
        .card-header-custom {
            background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%);
            color: white;
            padding: 12px 20px;
            font-size: 1.1rem;
            font-weight: 600;
        }
        .card-header-custom i {
            margin-right: 10px;
        }
        .card-body-custom {
            padding: 25px;
        }
        .table-custom {
            width: 100%;
            border-collapse: collapse;
        }
        .table-custom th {
            background: #0a4b6e;
            color: white;
            padding: 12px;
            text-align: left;
        }
        .table-custom td {
            padding: 10px;
            border-bottom: 1px solid #e0e0e0;
        }
        .table-custom tr:hover {
            background-color: #f5f5f5;
        }
        .badge-pending {
            background: #ffc107;
            color: #000;
            padding: 3px 8px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: bold;
        }
        .empty-state {
            text-align: center;
            padding: 50px;
            color: #999;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="inbox-container">
    <div class="container-fluid">
        <div class="row mb-4">
            <div class="col-12">
                <h2 style="color: #0a4b6e; font-weight: 700;">
                    <i class="fas fa-inbox me-2"></i>PENDING ACTIONS
                </h2>
                <hr />
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <div class="inbox-card">
            <div class="card-header-custom">
                <i class="fas fa-tasks"></i> Records Awaiting Your Review
            </div>
            <div class="card-body-custom">
                <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CellPadding="3" 
    BackColor="White" BorderColor="#dddddd" BorderStyle="Solid" BorderWidth="1px" 
    ForeColor="#333333" GridLines="Vertical" Width="100%" CssClass="table-custom">
    <AlternatingRowStyle BackColor="#F8F9FA" />
    <Columns>
        <asp:BoundField DataField="Record_ID" HeaderText="ID" ItemStyle-Width="50px" />
        <asp:BoundField DataField="MSG_RefID" HeaderText="Reference ID" ItemStyle-Width="120px" />
        <asp:BoundField DataField="MSG_Type" HeaderText="Message Type" ItemStyle-Width="120px" />
        <asp:BoundField DataField="FullName" HeaderText="Person Name" ItemStyle-Width="200px" />
        <asp:BoundField DataField="SubmissionDate" HeaderText="Submission Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-Width="150px" />
        <asp:TemplateField HeaderText="Action" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="lnkTakeAction" runat="server" Text="Take Action" 
                    CssClass="action-link" OnClick="TakeAction_Click"
                    CommandArgument='<%# Eval("Record_ID") + "|" + Eval("MSG_RefID") + "|" + Eval("MSG_Type") %>'></asp:LinkButton>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" />
        </asp:TemplateField>
    </Columns>
    <FooterStyle BackColor="#CCCCCC" />
    <HeaderStyle BackColor="#0a4b6e" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
    <SortedAscendingCellStyle BackColor="#F1F1F1" />
    <SortedAscendingHeaderStyle BackColor="#808080" />
    <SortedDescendingCellStyle BackColor="#CAC9C9" />
    <SortedDescendingHeaderStyle BackColor="#383838" />
    <EmptyDataTemplate>
        <div class="empty-state">
            <i class="fas fa-check-circle fa-3x mb-3" style="color: #28a745;"></i>
            <h4>No pending actions</h4>
            <p>All records have been reviewed. Check back later for new submissions.</p>
        </div>
    </EmptyDataTemplate>
</asp:GridView>
            </div>
        </div>
    </div>
</div>
</asp:Content>