<%@ Page Title="Manage Uniform Mappings" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ManageUniformMappings.aspx.cs" Inherits="CG_Dashboard.ManageUniformMappings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .mapping-card {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }
        .grid-container {
            margin-top: 20px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid">
        <div class="row mb-4">
            <div class="col-12">
                <h2><i class="fas fa-link me-2"></i>Manage Uniform Size to Stock Mappings</h2>
                <hr />
            </div>
        </div>

        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header bg-primary text-white">
                        <i class="fas fa-plus-circle me-2"></i> Add New Mapping
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-4">
                                <label>Select Uniform Size</label>
                                <asp:DropDownList ID="ddlSize" runat="server" CssClass="form-select" DataTextField="DisplayText" DataValueField="SizeID"></asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label>Select Stock Item</label>
                                <asp:DropDownList ID="ddlStock" runat="server" CssClass="form-select" DataTextField="ItemName" DataValueField="ItemCode"></asp:DropDownList>
                            </div>
                            <div class="col-md-4" style="padding-top: 25px;">
                                <asp:Button ID="btnAddMapping" runat="server" CssClass="btn btn-success" Text="Add Mapping" OnClick="btnAddMapping_Click" />
                                <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-secondary" Text="Refresh" OnClick="btnRefresh_Click" />
                            </div>
                        </div>
                        <div class="row mt-2">
                            <div class="col-12">
                                <asp:Label ID="lblMessage" runat="server" CssClass="text-success"></asp:Label>
                                <asp:Label ID="lblError" runat="server" CssClass="text-danger"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row mt-4">
            <div class="col-12">
                <div class="card">
                    <div class="card-header bg-info text-white">
                        <i class="fas fa-list me-2"></i> Current Mappings
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="gvMappings" runat="server" CssClass="table table-bordered table-hover table-striped"
                            AutoGenerateColumns="false" OnRowCommand="gvMappings_RowCommand" DataKeyNames="MappingID">
                            <Columns>
                                <asp:BoundField DataField="MappingID" HeaderText="ID" />
                                <asp:BoundField DataField="SizeID" HeaderText="Size ID" />
                                <asp:BoundField DataField="KitGroup" HeaderText="Kit Group" />
                                <asp:BoundField DataField="KitSize" HeaderText="Kit Size" />
                                <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm" 
                                            CommandName="DeleteMapping" CommandArgument='<%# Eval("MappingID") %>'
                                            OnClientClick="return confirm('Are you sure you want to delete this mapping?');">
                                            <i class="fas fa-trash"></i> Delete
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center text-muted py-3">
                                    <i class="fas fa-link fa-2x mb-2"></i>
                                    <p>No mappings found. Add mappings above.</p>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>