<%@ Page Title="Authorized Records - Ready for Registration" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AuthorizedRecords.aspx.cs" Inherits="CG_Dashboard.AuthorizedRecords" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .container-custom {
            background: #f4f6f9;
            min-height: 100vh;
            padding: 20px;
        }
        .card-custom {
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
        .badge-authorized {
            background: #28a745;
            color: white;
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
        .action-link {
            color: #0a4b6e;
            text-decoration: none;
            font-weight: bold;
            padding: 5px 10px;
            background: #e8f0fe;
            border-radius: 4px;
            display: inline-block;
            cursor: pointer;
        }
        .action-link:hover {
            text-decoration: none;
            background: #0a4b6e;
            color: white;
        }
        .search-box {
            margin-bottom: 20px;
            display: flex;
            gap: 10px;
            justify-content: flex-end;
            flex-wrap: wrap;
        }
        .search-box input {
            width: 250px;
            padding: 8px 12px;
            border: 1px solid #d1d5db;
            border-radius: 6px;
        }
        .search-box button {
            padding: 8px 20px;
        }
        .pagination-ys {
            display: inline-block;
            padding-left: 0;
            margin: 20px 0;
            border-radius: 4px;
        }
        .pagination-ys > li {
            display: inline;
        }
        .pagination-ys > li > a,
        .pagination-ys > li > span {
            position: relative;
            float: left;
            padding: 8px 12px;
            margin-left: -1px;
            line-height: 1.42857143;
            color: #0a4b6e;
            text-decoration: none;
            background-color: #fff;
            border: 1px solid #ddd;
        }
        .pagination-ys > li:first-child > a,
        .pagination-ys > li:first-child > span {
            margin-left: 0;
            border-top-left-radius: 4px;
            border-bottom-left-radius: 4px;
        }
        .pagination-ys > li:last-child > a,
        .pagination-ys > li:last-child > span {
            border-top-right-radius: 4px;
            border-bottom-right-radius: 4px;
        }
        .pagination-ys > .active > a,
        .pagination-ys > .active > span {
            z-index: 3;
            color: #fff;
            background-color: #0a4b6e;
            border-color: #0a4b6e;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-custom">
        <div class="container-fluid">
            <div class="row mb-4">
                <div class="col-12">
                    <h2 style="color: #0a4b6e; font-weight: 700;">
                        <i class="fas fa-check-circle me-2"></i>AUTHORIZED RECORDS - READY FOR REGISTRATION
                    </h2>
                    <hr />
                </div>
            </div>

            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </asp:Panel>

            <div class="card-custom">
                <div class="card-header-custom">
                    <i class="fas fa-list"></i> Records with Recommendations = 'Yes'
                </div>
                <div class="card-body-custom">
                    <div class="search-box">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by Name, Official No, or NIC..." Width="300px"></asp:TextBox>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-secondary" OnClick="btnRefresh_Click" />
                    </div>
                    
                    <asp:GridView ID="gvAuthorizedRecords" runat="server" AutoGenerateColumns="False" 
    CssClass="table-custom w-100" DataKeyNames="Record_ID" 
    AllowPaging="True" PageSize="15" 
    OnPageIndexChanging="gvAuthorizedRecords_PageIndexChanging">
    <Columns>
        <asp:BoundField DataField="Record_ID" HeaderText="ID" ItemStyle-Width="100px" />
        <asp:BoundField DataField="FullName" HeaderText="Full Name" ItemStyle-Width="250px" />
        <asp:BoundField DataField="OfficialNo" HeaderText="Official No" ItemStyle-Width="150px" />
        <asp:BoundField DataField="NIC" HeaderText="NIC" ItemStyle-Width="150px" />
        <asp:BoundField DataField="RankRate" HeaderText="Rank/Rate" ItemStyle-Width="150px" />
        <asp:BoundField DataField="ReviewDate" HeaderText="Review Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="120px" />
        <asp:BoundField DataField="Status" HeaderText="Status" HtmlEncode="false" ItemStyle-Width="100px" />
        <asp:TemplateField HeaderText="Action" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="lnkRegister" runat="server" Text="Register" 
                    CssClass="action-link" OnClick="lnkRegister_Click"
                    CommandArgument='<%# Eval("Record_ID") %>'></asp:LinkButton>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" />
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
    <EmptyDataTemplate>
        <div class="empty-state">
            <i class="fas fa-inbox fa-3x mb-3" style="color: #0a4b6e;"></i>
            <h4>No authorized records found</h4>
            <p>Records with Recommendations = 'Yes' will appear here for registration.</p>
        </div>
    </EmptyDataTemplate>
</asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>