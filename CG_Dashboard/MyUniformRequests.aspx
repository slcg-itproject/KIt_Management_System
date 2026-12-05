<%@ Page Title="My Uniform Requests" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MyUniformRequests.aspx.cs" Inherits="CG_Dashboard.MyUniformRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="datatables/css/dataTables.dataTables.min.css" rel="stylesheet" />
    <style>
        .status-badge {
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }
        .status-pending { background-color: #ffc107; color: #000; }
        .status-do-recommended { background-color: #17a2b8; color: #fff; }
        .status-kit-approved { background-color: #28a745; color: #fff; }
        .status-issued { background-color: #007bff; color: #fff; }
        .status-rejected { background-color: #dc3545; color: #fff; }

        .req-link {
            font-weight: 600;
            color: #0d6efd;
            text-decoration: none;
        }
        .req-link:hover { text-decoration: underline; }

        .page-title {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .page-title i { color: #0d6efd; }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid">
        <div class="row mb-4">
            <div class="col-12">
                <h2 class="page-title"><i class="fas fa-clipboard-list"></i> My Uniform Requests</h2>
                <hr />
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-12 d-flex flex-wrap gap-2 align-items-center">
                <asp:Button ID="btnNewRequest" runat="server" CssClass="btn btn-primary" 
                    Text="New Request" OnClick="btnNewRequest_Click" />

                <asp:DropDownList ID="ddlFilterStatus" runat="server" 
                    CssClass="form-select w-auto" AutoPostBack="true" 
                    OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                    <asp:ListItem Text="All Requests" Value=""></asp:ListItem>
                    <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                    <asp:ListItem Text="DO Recommended" Value="DO_Recommended"></asp:ListItem>
                    <asp:ListItem Text="KIT Approved" Value="KIT_OIC_Approved"></asp:ListItem>
                    <asp:ListItem Text="Issued" Value="Issued"></asp:ListItem>
                    <asp:ListItem Text="Rejected" Value="Rejected"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="row">
            <div class="col-12">
                <asp:GridView ID="gvRequests" runat="server" 
                    CssClass="table table-bordered table-hover table-striped"
                    AutoGenerateColumns="false" 
                    OnRowCommand="gvRequests_RowCommand" 
                    DataKeyNames="RequestID">
                    <Columns>
                        <asp:TemplateField HeaderText="Request ID">
                            <ItemTemplate>
                                <asp:HyperLink runat="server"
                                    NavigateUrl='<%# "~/ViewUniformRequest.aspx?RequestID=" + Server.UrlEncode(Eval("RequestID").ToString()) %>'
                                    Text='<%# Eval("RequestID") %>'
                                    CssClass="req-link" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="RequestDate" HeaderText="Date" 
                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                        <asp:BoundField DataField="ItemCount" HeaderText="Items" 
                            ItemStyle-HorizontalAlign="Center" ItemStyle-Width="70px" />

                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="140px">
                            <ItemTemplate>
                                <span class='status-badge status-<%# GetStatusClass(Eval("RequestStatus") == null ? "" : Eval("RequestStatus").ToString()) %>'>
                                    <%# GetStatusDisplay(Eval("RequestStatus") == null ? "" : Eval("RequestStatus").ToString()) %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="DivisionalOfficerName" HeaderText="Divisional Officer" />

                        <asp:TemplateField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server" CssClass="btn btn-sm btn-info" 
                                    CommandName="ViewRequest" 
                                    CommandArgument='<%# Eval("RequestID") %>'>
                                    <i class="fas fa-eye"></i> View
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <EmptyDataTemplate>
                        <div class="text-center text-muted py-5">
                            <i class="fas fa-inbox fa-3x mb-3"></i>
                            <p>No uniform requests found.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>