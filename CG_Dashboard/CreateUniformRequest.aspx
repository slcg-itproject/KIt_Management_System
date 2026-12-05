<%@ Page Title="Create Uniform Request" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CreateUniformRequest.aspx.cs" Inherits="CG_Dashboard.CreateUniformRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .kit-item-card {
            border: 1px solid #dee2e6;
            border-radius: 8px;
            padding: 12px;
            margin-bottom: 10px;
            cursor: pointer;
            transition: all 0.3s;
        }
        .kit-item-card:hover {
            background-color: #f8f9fa;
            border-color: #0d6efd;
        }
        .kit-item-card.selected {
            background-color: #cfe2ff;
            border-color: #0d6efd;
        }
        .quantity-input {
            width: 70px;
            text-align: center;
        }
        .search-box {
            margin-bottom: 15px;
        }
        .personnel-card {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 15px;
            margin-bottom: 15px;
        }
        .section-title {
            background-color: #e9ecef;
            padding: 10px 15px;
            border-radius: 5px;
            margin-bottom: 15px;
            font-weight: bold;
        }
        .action-buttons {
            margin-top: 20px;
            padding-top: 20px;
            border-top: 2px solid #dee2e6;
        }
        .selected-count {
            font-size: 14px;
            color: #6c757d;
        }
        .btn-select-officer {
            padding: 2px 10px;
            font-size: 12px;
        }
        .uniform-item-info {
            font-size: 13px;
        }
        .badge-status {
            font-size: 12px;
            padding: 4px 10px;
        }
        .officer-selected {
            background-color: #d4edda;
            border: 2px solid #28a745;
            padding: 10px 15px;
            border-radius: 8px;
            margin-top: 10px;
        }
        .officer-selected .label {
            font-weight: bold;
            color: #155724;
        }
        .search-hint {
            font-size: 13px;
            color: #6c757d;
            margin-top: 5px;
        }
        .selected-officer-info {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
        }
        .selected-officer-info .badge {
            font-size: 14px;
            padding: 8px 15px;
        }
        .qty-error {
            color: #dc3545;
            font-size: 12px;
            display: block;
        }
    </style>
</asp:Content>

<asp:Content ID="Conten3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid">
        <div class="row mb-4">
            <div class="col-12">
                <h2><i class="fas fa-tshirt me-2"></i>Create Uniform Issue Request</h2>
                <hr />
            </div>
        </div>

        <!-- User Information -->
        <div class="row mb-3">
            <div class="col-12">
                <div class="personnel-card">
                    <div class="row">
                        <div class="col-md-3">
                            <strong>Name:</strong> 
                            <asp:Label ID="lblFullName" runat="server" CssClass="ms-2">--</asp:Label>
                        </div>
                        <div class="col-md-3">
                            <strong>NIC:</strong> 
                            <asp:Label ID="lblNIC" runat="server" CssClass="ms-2">--</asp:Label>
                        </div>
                        <div class="col-md-3">
                            <strong>Rank:</strong> 
                            <asp:Label ID="lblRank" runat="server" CssClass="ms-2">--</asp:Label>
                        </div>
                        <div class="col-md-3">
                            <strong>SLCG ID Type:</strong> 
                            <asp:Label ID="lblSLCGType" runat="server" CssClass="ms-2">--</asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Divisional Officer Selection (Hidden for OCGN) -->
        <div class="row mb-3" id="divOfficerSelection" runat="server">
            <div class="col-12">
                <div class="section-title">
                    <i class="fas fa-user-tie me-2"></i>Select Divisional Officer
                    <span class="badge bg-warning text-dark ms-2">Required for Non-OCGN Personnel</span>
                </div>
                
                <!-- Search Section -->
                <div class="row">
                    <div class="col-md-12">
                        <div class="input-group search-box">
                            <span class="input-group-text"><i class="fas fa-search"></i></span>
                            <asp:TextBox ID="txtOfficerSearch" runat="server" CssClass="form-control" 
                                placeholder="Search by NIC, Official No, or SLCG ID (e.g., OCGN0206)..." 
                                OnTextChanged="txtOfficerSearch_TextChanged" AutoPostBack="true" />
                            <asp:Button ID="btnSearchOfficer" runat="server" CssClass="btn btn-primary" Text="Search" OnClick="btnSearchOfficer_Click" />
                            <asp:Button ID="btnClearSearch" runat="server" CssClass="btn btn-secondary" Text="Clear" OnClick="btnClearSearch_Click" />
                        </div>
                        <div class="search-hint">
                            <i class="fas fa-info-circle"></i> 
                            Search by: <strong>NIC</strong> (e.g., 199012345678), 
                            <strong>Official No</strong> (e.g., NRT 3354), or 
                            <strong>SLCG ID</strong> (e.g., OCGN0206)
                        </div>
                    </div>
                </div>

                <!-- Search Results -->
                <div class="row mt-3">
                    <div class="col-12">
                        <asp:Label ID="lblOfficerInfo" runat="server" CssClass="text-info"></asp:Label>
                        <asp:GridView ID="gvOfficerSearch" runat="server" CssClass="table table-bordered table-hover table-striped"
                            AutoGenerateColumns="false" OnRowCommand="gvOfficerSearch_RowCommand" Visible="false">
                            <Columns>
                                <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" />
                                <asp:BoundField DataField="NATIONAL_ID" HeaderText="NIC" />
                                <asp:BoundField DataField="SLCG_ID" HeaderText="SLCG ID" />
                                <asp:BoundField DataField="FULL_NAME" HeaderText="Full Name" />
                                <asp:BoundField DataField="RANK_RATE" HeaderText="Rank" />
                                <asp:BoundField DataField="BASE" HeaderText="Base" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSelectOfficer" runat="server" CssClass="btn btn-success btn-sm btn-select-officer" 
                                            CommandName="SelectOfficer" CommandArgument='<%# Container.DataItemIndex %>'>
                                            <i class="fas fa-check"></i> Select
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center text-muted py-3">
                                    <i class="fas fa-user-slash"></i> No personnel found matching your search.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Selected Officer Display -->
                <div class="row mt-3" id="divSelectedOfficer" runat="server" visible="false">
                    <div class="col-12">
                        <div class="officer-selected">
                            <div class="selected-officer-info">
                                <div>
                                    <span class="label"><i class="fas fa-check-circle text-success"></i> Selected Divisional Officer:</span>
                                    <span class="badge bg-success text-white ms-2">
                                        <asp:Label ID="lblSelectedOfficerName" runat="server" CssClass="fw-bold"></asp:Label>
                                    </span>
                                    <span class="badge bg-secondary ms-1">
                                        <asp:Label ID="lblSelectedOfficerRank" runat="server"></asp:Label>
                                    </span>
                                    <span class="badge bg-info ms-1">
                                        <i class="fas fa-id-card"></i> <asp:Label ID="lblSelectedOfficerNIC" runat="server"></asp:Label>
                                    </span>
                                </div>
                                <asp:LinkButton ID="lnkChangeOfficer" runat="server" CssClass="btn btn-outline-danger btn-sm" OnClick="lnkChangeOfficer_Click">
                                    <i class="fas fa-times"></i> Change
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Hidden Fields -->
                <asp:HiddenField ID="hfSelectedOfficerNIC" runat="server" Value="" />
                <asp:HiddenField ID="hfSelectedOfficerName" runat="server" Value="" />
                <asp:HiddenField ID="hfSelectedOfficerRank" runat="server" Value="" />
                <asp:HiddenField ID="hfSelectedOfficerOfficialNo" runat="server" Value="" />
            </div>
        </div>

        <!-- Main Content -->
        <div class="row">
            <!-- Left: Personal Kit List -->
            <div class="col-md-5">
                <div class="section-title">
                    <i class="fas fa-boxes me-2"></i>My Personal Kit List
                    <span class="badge bg-secondary float-end" id="kitCount" runat="server">0 Items</span>
                </div>
                <div class="mb-2">
                    <input type="text" id="kitSearch" class="form-control form-control-sm" placeholder="Search items..." onkeyup="filterKitItems()" />
                </div>
                <div id="kitItemsContainer" style="max-height: 500px; overflow-y: auto;">
                    <asp:Repeater ID="rptKitItems" runat="server">
                        <HeaderTemplate>
                            <div class="list-group">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="kit-item-card list-group-item" data-itemcode='<%# Eval("ItemCode") %>' onclick="toggleSelect(this)">
                                <div class="row">
                                    <div class="col-8">
                                        <strong><%# Eval("ItemName") %></strong>
                                        <br />
                                        <small class="text-muted uniform-item-info">
                                            Code: <%# Eval("ItemCode") %> | Size: <%# Eval("KitSize") %> 
                                            (<%# Eval("KitGroup") %>)
                                        </small>
                                    </div>
                                    <div class="col-4 text-end">
                                        <span class="badge bg-info">Assigned: <%# Eval("AssignedQuantity") %></span>
                                        <br />
                                        <span class="badge bg-warning text-dark">Stock: <%# Eval("StockQuantity") %></span>
                                        <br />
                                        <span class="badge bg-secondary">Date: <%# Eval("Date_Assigned", "{0:dd/MM/yyyy}") %></span>
                                        <br />
                                        <asp:HiddenField ID="hfSelected" runat="server" Value="false" />
                                        <asp:HiddenField ID="hfItemCode" runat="server" Value='<%# Eval("ItemCode") %>' />
                                        <asp:HiddenField ID="hfItemName" runat="server" Value='<%# Eval("ItemName") %>' />
                                        <asp:HiddenField ID="hfSizeID" runat="server" Value='<%# Eval("SizeID") %>' />
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Label ID="lblNoKitItems" runat="server" Text="No kit items found." CssClass="text-muted" Visible="false"></asp:Label>
                </div>
            </div>

            <!-- Right: Request Items List -->
            <div class="col-md-7">
                <div class="section-title">
                    <i class="fas fa-list me-2"></i>Request Items
                    <span class="selected-count float-end" id="selectedCount">0 items</span>
                </div>

                <div class="mb-3">
                    <asp:Button ID="btnAddSelected" runat="server" CssClass="btn btn-success" Text="Add Selected to Request" OnClick="btnAddSelected_Click" />
                    <asp:Button ID="btnClearAll" runat="server" CssClass="btn btn-danger" Text="Clear All" OnClick="btnClearAll_Click" />
                </div>

                <div style="max-height: 500px; overflow-y: auto;">
                    <asp:GridView ID="gvRequestItems" runat="server" CssClass="table table-bordered table-hover"
                        AutoGenerateColumns="false" OnRowCommand="gvRequestItems_RowCommand" ShowHeaderWhenEmpty="true" EmptyDataText="No items added to request yet.">
                        <Columns>
                            <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                            <asp:TemplateField HeaderText="Quantity (Max 2)">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control quantity-input" 
                                        Text='<%# Eval("RequestedQuantity") %>' TextMode="Number" min="1" max="2"
                                        OnTextChanged="txtQuantity_TextChanged" AutoPostBack="true" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkRemove" runat="server" CssClass="btn btn-danger btn-sm" 
                                        CommandName="RemoveItem" CommandArgument='<%# Eval("ItemCode") %>'>
                                        <i class="fas fa-trash"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="action-buttons">
                    <div class="row">
                        <div class="col-12 text-end">
                            <asp:Button ID="btnCreateRequest" runat="server" CssClass="btn btn-primary btn-lg" 
                                Text="Create Request" OnClick="btnCreateRequest_Click" />
                            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-secondary btn-lg" 
                                Text="Cancel" OnClick="btnCancel_Click" />
                        </div>
                    </div>
                    <div class="row mt-2">
                        <div class="col-12">
                            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label>
                            <asp:Label ID="lblSuccess" runat="server" CssClass="text-success"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function toggleSelect(element) {
            $(element).toggleClass('selected');
        }

        function filterKitItems() {
            var input = document.getElementById('kitSearch');
            var filter = input.value.toUpperCase();
            var container = document.getElementById('kitItemsContainer');
            var items = container.getElementsByClassName('kit-item-card');

            for (var i = 0; i < items.length; i++) {
                var itemName = items[i].textContent || items[i].innerText;
                if (itemName.toUpperCase().indexOf(filter) > -1) {
                    items[i].style.display = '';
                } else {
                    items[i].style.display = 'none';
                }
            }
        }

        function updateSelectedCount() {
            var grid = document.getElementById('<%= gvRequestItems.ClientID %>');
            if (grid) {
                var rows = grid.getElementsByTagName('tr');
                var count = rows.length - 1;
                var countSpan = document.getElementById('selectedCount');
                if (countSpan) {
                    countSpan.innerText = count + ' items';
                }
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            updateSelectedCount();
        });
    </script>
</asp:Content>