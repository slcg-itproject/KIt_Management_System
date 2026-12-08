<%@ Page Title="Wardroom Bar Master Configuration" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_Item_Management.aspx.cs" Inherits="CG_Dashboard.Bar_Item_Management" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <style>
        .bar-reg-form .bar-field-label {
            display: block;
            font-size: 0.85rem;
            font-weight: 600;
            color: #26475c;
            margin-bottom: 0.35rem;
        }
        .bar-reg-form .form-control {
            display: block;
            width: 100%;
            height: 40px;
        }
        .bar-reg-form .input-group {
            width: 100%;
            display: flex;
            flex-wrap: nowrap;
        }
        .bar-reg-form .input-group > .form-control {
            width: 1%;
            flex: 1 1 auto;
        }
        .bar-reg-form .input-group-text {
            background-color: #e9f2f7;
            border-color: #c6d8e3;
            color: #26475c;
            font-size: 0.85rem;
            font-weight: 600;
        }
        .bar-unit-summary {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            background: #e9f5f9;
            border: 1px solid #b7dce9;
            border-left: 4px solid #165b7b;
            border-radius: 8px;
            padding: 0.65rem 0.95rem;
            color: #17364b;
            font-size: 0.9rem;
        }
        .bar-unit-summary .bar-tots-pill {
            display: inline-block;
            background: #165b7b;
            color: #ffffff;
            font-weight: 700;
            padding: 0.25rem 0.75rem;
            border-radius: 999px;
            font-size: 0.82rem;
        }
        .bar-action-group {
            display: flex;
            justify-content: flex-end;
            align-items: center;
            height: 40px;
        }
        .bar-action-group .btn + .btn {
            margin-left: 0.5rem;
        }
        @media (max-width: 767.98px) {
            .bar-action-group {
                justify-content: flex-start;
                height: auto;
                margin-top: 0.25rem;
            }
        }
        .bar-edit-status-bar {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            background: #fff8e6;
            border: 1px solid #f5d487;
            border-left: 4px solid #e0a800;
            border-radius: 8px;
            padding: 0.6rem 0.95rem;
        }
        .bar-edit-status-bar .btn-group .btn + .btn {
            margin-left: 0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- SYSTEM TITLE & SELECTOR -->
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
            <div>
                <h3 class="text-primary mb-0">
                    <i class="fas fa-cocktail me-2"></i>
                    <asp:Label ID="lblPageTitle" runat="server" Text="Wardroom Bar - Product & Stock Configuration"></asp:Label>
                </h3>
                <small id="lblPageSubtitle" runat="server" class="text-muted">Register beverage items, bottle-to-tot conversions &amp; minimum stock levels</small>
            </div>
            <div class="d-flex align-items-center gap-2">
                <asp:HyperLink ID="hlBackToBarSystem" runat="server" NavigateUrl="~/Officers_Bar_Quick_Access.aspx" Visible="false" CssClass="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" ToolTip="Back to Bar Management System">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
                </asp:HyperLink>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger me-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
                <div id="divSystemSwitcher" runat="server" visible="false" class="d-flex align-items-center gap-1">
                    <label class="fw-bold mb-0 text-secondary">System:</label>
                    <asp:DropDownList ID="ddlSystemSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSystemSelector_SelectedIndexChanged" CssClass="form-select form-select-sm fw-bold border-primary">
                        <asp:ListItem Value="Officers">Officers' Bar</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="fw-bold d-block mb-3"></asp:Label>

        <!-- QUICK ITEM SEARCH VIEW (?mode=quicksearch) -->
        <asp:Panel ID="pnlQuickItemSearchView" runat="server" Visible="false">
            <div class="card shadow-sm border-info mb-3">
                <div class="card-header bg-info text-white py-2 d-flex justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-search me-1"></i> Instant Item Availability &amp; Price Lookup</strong>
                    <small>Type item name, code, or category to filter instantaneously</small>
                </div>
                <div class="card-body bg-light">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-5">
                            <label class="form-label fw-bold text-dark">Quick Search (Item Name / Code / Category / Price)</label>
                            <div class="input-group">
                                <span class="input-group-text bg-white"><i class="fas fa-search text-info"></i></span>
                                <asp:TextBox ID="txtQuickSearchQuery" runat="server" CssClass="form-control form-control-lg fw-bold"
                                    placeholder="Type e.g. Beer, Arrack, VAT, 1001..."
                                    oninput="filterQuickSearchTable();" onkeyup="filterQuickSearchTable();"
                                    onkeydown="if (event.key === 'Enter') { event.preventDefault(); filterQuickSearchTable(); return false; }"></asp:TextBox>
                                <button type="button" class="btn btn-outline-secondary" onclick="clearQuickSearchQuery();" title="Clear Search">
                                    <i class="fas fa-times"></i>
                                </button>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Station</label>
                            <asp:DropDownList ID="ddlQsStation" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlQsFilter_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Category</label>
                            <asp:DropDownList ID="ddlQsCategory" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlQsFilter_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label fw-bold">Availability</label>
                            <asp:DropDownList ID="ddlQsStockFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlQsFilter_SelectedIndexChanged">
                                <asp:ListItem Value="INSTOCK" Selected="True">Available Only (In Stock)</asp:ListItem>
                                <asp:ListItem Value="ALL">All Active Items</asp:ListItem>
                                <asp:ListItem Value="HEALTHY">In Stock (Healthy Only)</asp:ListItem>
                                <asp:ListItem Value="LOW">Low Stock Warning</asp:ListItem>
                                <asp:ListItem Value="OUT">Out of Stock (0)</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-1">
                            <asp:LinkButton ID="btnQsRefresh" runat="server" CssClass="btn btn-info text-white fw-bold w-100" OnClick="btnQsRefresh_Click" ToolTip="Refresh Live Stock">
                                <i class="fas fa-sync-alt"></i>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- QUICK SEARCH KPI COUNTERS -->
            <div style="display:none;">
                <asp:LinkButton ID="btnQsKpiAll" runat="server" CommandArgument="ALL" OnClick="btnQsKpiFilter_Click" CausesValidation="false" Text="All" />
                <asp:LinkButton ID="btnQsKpiHealthy" runat="server" CommandArgument="HEALTHY" OnClick="btnQsKpiFilter_Click" CausesValidation="false" Text="Healthy" />
                <asp:LinkButton ID="btnQsKpiLow" runat="server" CommandArgument="LOW" OnClick="btnQsKpiFilter_Click" CausesValidation="false" Text="Low" />
                <asp:LinkButton ID="btnQsKpiOut" runat="server" CommandArgument="OUT" OnClick="btnQsKpiFilter_Click" CausesValidation="false" Text="Out" />
            </div>
            <div class="row g-3 mb-3">
                <div class="col-lg col-md-4 col-6 mb-2 mb-lg-0">
                    <asp:Panel ID="pnlQsKpiAll" runat="server" CssClass="card bg-light border-info p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show all active items">
                        <small class="text-secondary fw-bold">SHOWING ITEMS</small>
                        <h5 class="text-info mb-0 fw-bold"><span id="spnQsVisibleCount"><asp:Label ID="lblQsTotalItems" runat="server" Text="0"></asp:Label></span></h5>
                    </asp:Panel>
                </div>
                <div class="col-lg col-md-4 col-6 mb-2 mb-lg-0">
                    <div class="card bg-light border-primary p-2 text-center h-100 d-flex flex-column justify-content-center"
                        title="Total available stock quantity across matching items">
                        <small class="text-secondary fw-bold">AVAILABLE STOCK (ITEMS)</small>
                        <h5 class="text-primary mb-0 fw-bold"><span id="spnQsTotalStockQty"><asp:Label ID="lblQsTotalStockQty" runat="server" Text="0"></asp:Label></span></h5>
                        <small id="spnQsStockUnitSummary" class="text-muted fw-bold" style="font-size: 0.75rem;"><asp:Label ID="lblQsStockUnitSummary" runat="server" Text=""></asp:Label></small>
                    </div>
                </div>
                <div class="col-lg col-md-4 col-6 mb-2 mb-lg-0">
                    <asp:Panel ID="pnlQsKpiHealthy" runat="server" CssClass="card bg-light border-success p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show healthy in-stock items">
                        <small class="text-secondary fw-bold">IN STOCK (HEALTHY)</small>
                        <h5 class="text-success mb-0 fw-bold"><asp:Label ID="lblQsInStockCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
                <div class="col-lg col-md-6 col-6 mb-2 mb-lg-0">
                    <asp:Panel ID="pnlQsKpiLow" runat="server" CssClass="card bg-light border-warning p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show low stock items">
                        <small class="text-secondary fw-bold">LOW STOCK</small>
                        <h5 class="text-warning mb-0 fw-bold"><asp:Label ID="lblQsLowStockCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
                <div class="col-lg col-md-6 col-6 mb-2 mb-lg-0">
                    <asp:Panel ID="pnlQsKpiOut" runat="server" CssClass="card bg-light border-danger p-2 text-center h-100 d-flex flex-column justify-content-center"
                        style="cursor: pointer;" onclick="document.getElementById(this.getAttribute('data-btn')).click();" title="Click to show out-of-stock items">
                        <small class="text-secondary fw-bold">OUT OF STOCK</small>
                        <h5 class="text-danger mb-0 fw-bold"><asp:Label ID="lblQsOutOfStockCount" runat="server" Text="0"></asp:Label></h5>
                    </asp:Panel>
                </div>
            </div>

            <!-- QUICK SEARCH RESULTS TABLE -->
            <div class="card shadow-sm border-secondary mb-4">
                <div class="card-header bg-dark text-white py-2 d-flex flex-wrap justify-content-between align-items-center">
                    <strong class="fs-6"><i class="fas fa-boxes me-1 mr-1"></i> Available Bar Items &amp; Live Stock</strong>
                    <span class="badge badge-light text-dark px-2 py-1" id="spnQsFilterBadge" style="background-color: #f8fafc !important; color: #0f172a !important; font-size: 0.82rem;">Live Instant Search Ready</span>
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvQuickSearchResults" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover table-striped table-bordered mb-0">
                        <HeaderStyle CssClass="table-secondary text-nowrap" />
                        <Columns>
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-CssClass="fw-bold text-primary text-nowrap" />
                            <asp:BoundField DataField="ItemName" HeaderText="Item Name" ItemStyle-CssClass="fw-bold" />
                            <asp:BoundField DataField="CategoryName" HeaderText="Category" ItemStyle-CssClass="text-nowrap" />
                            <asp:BoundField DataField="UnitDisplay" HeaderText="Unit (Buy -> Sell)" ItemStyle-CssClass="text-center text-nowrap" />
                            <asp:TemplateField HeaderText="Available Stock" HeaderStyle-CssClass="text-right text-end" ItemStyle-CssClass="text-right text-end font-weight-bold fw-bold text-nowrap">
                                <ItemTemplate>
                                    <span class="qs-stock-val text-primary"
                                          data-stock='<%# Convert.ToDecimal(Eval("AvailableStock")).ToString(System.Globalization.CultureInfo.InvariantCulture) %>'
                                          data-unit='<%# Server.HtmlEncode(Convert.ToString(Eval("SalesUnit"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("AvailableStockDisplay"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="MinStockAlert" HeaderText="Min Alert" ItemStyle-CssClass="text-center text-muted text-nowrap" />
                            <asp:BoundField DataField="SellingPrice" HeaderText="Selling Price (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="text-right text-end" ItemStyle-CssClass="text-right text-end font-weight-bold fw-bold text-primary text-nowrap" />
                            <asp:TemplateField HeaderText="Availability" ItemStyle-CssClass="text-center text-nowrap">
                                <ItemTemplate>
                                    <%# GetQuickSearchStatusBadge(Convert.ToDecimal(Eval("AvailableStock")), Convert.ToInt32(Eval("MinStockAlert"))) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center p-4 text-muted">No matching items found for the selected station and stock filter.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                    <div id="divQsNoClientMatch" class="text-center p-4 text-muted" style="display:none;">
                        No items match your typed search query. Click <strong>Clear (X)</strong> or adjust the Availability filter.
                    </div>
                </div>
                <div class="card-footer bg-light py-2 d-flex flex-wrap justify-content-between align-items-center small">
                    <span class="text-muted">Matching Items Shown: <strong id="spnQsFooterItemCount" class="text-dark">0</strong></span>
                    <span class="font-weight-bold fw-bold text-dark">
                        Total Available Stock: <strong id="spnQsFooterTotalStock" class="text-primary">0</strong>
                    </span>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlMasterItemManagement" runat="server" Visible="true">
        <!-- ITEM REGISTRATION / EDIT FORM -->
        <div id="productRegistrationCard" class="card shadow-sm mb-4 border-primary">
            <div class="card-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                <strong class="fs-6"><i class="fas fa-edit mr-1"></i> Product Registration Details</strong>
                <asp:Label ID="lblFormMode" runat="server" CssClass="badge badge-light text-primary px-2 py-1" Text="Add New Item"></asp:Label>
            </div>
            <div class="card-body bg-light bar-reg-form">
                <asp:HiddenField ID="hfSelectedItemID" runat="server" Value="" />
                <asp:HiddenField ID="hfEditIsActive" runat="server" Value="1" />
                <asp:HiddenField ID="hfCategoryTypes" runat="server" Value="{}" />

                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="bar-field-label" for="<%= txtItemCode.ClientID %>">Item Code <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtItemCode" runat="server" CssClass="form-control" placeholder="e.g. ITM-OA"></asp:TextBox>
                    </div>
                    <div class="col-md-5 mb-3">
                        <label class="bar-field-label" for="<%= txtItemName.ClientID %>">Item Name / Description <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control" placeholder="e.g. OLD ARRACK"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="bar-field-label" for="<%= ddlCategory.ClientID %>">Category <span class="text-danger">*</span></label>
                        <div class="input-group">
                            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" onchange="onCategoryChange();"></asp:DropDownList>
                            <div class="input-group-append">
                                <asp:LinkButton ID="btnManageCategories" runat="server" CssClass="btn btn-outline-primary font-weight-bold"
                                    ToolTip="Add or Delete Categories" CausesValidation="false" OnClick="btnManageCategories_Click"
                                    style="height: 40px; display: inline-flex; align-items: center;">
                                    <i class="fas fa-folder-plus mr-1"></i> Manage
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="bar-field-label" for="<%= txtBottleVolume.ClientID %>">Bottle Volume (ml) <span class="text-danger">*</span></label>
                        <div class="input-group">
                            <asp:TextBox ID="txtBottleVolume" runat="server" CssClass="form-control text-right" Text="750.00" oninput="calculateTots();" onkeyup="calculateTots();" onchange="calculateTots();"></asp:TextBox>
                            <div class="input-group-append">
                                <span class="input-group-text">ml</span>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="bar-field-label" for="<%= txtMinStock.ClientID %>">Min Stock Warning</label>
                        <asp:TextBox ID="txtMinStock" runat="server" CssClass="form-control text-right" Text="5"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3 d-flex flex-column justify-content-end">
                        <div class="bar-action-group">
                            <asp:Button ID="btnSaveItem" runat="server" Text="Save Product" CssClass="btn btn-success px-4 font-weight-bold" OnClick="btnSaveItem_Click" />
                            <asp:Button ID="btnClearForm" runat="server" Text="Clear / Reset" CssClass="btn btn-secondary px-3" OnClick="btnClearForm_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlEditStatus" runat="server" Visible="false" CssClass="bar-edit-status-bar mb-3">
                    <span class="font-weight-bold text-dark mr-3">
                        <i class="fas fa-power-off mr-1 text-primary"></i> Item Status:
                    </span>
                    <div class="btn-group mr-3" role="group" aria-label="Item Active Status">
                        <button type="button" id="btnStatusActive" class="btn btn-sm btn-success font-weight-bold" onclick="setEditStatus(true);">
                            <i class="fas fa-check-circle mr-1"></i> Active
                        </button>
                        <button type="button" id="btnStatusInactive" class="btn btn-sm btn-outline-danger" onclick="setEditStatus(false);">
                            <i class="fas fa-ban mr-1"></i> Inactive
                        </button>
                    </div>
                    <small class="text-muted">Click <strong>Update Product</strong> to apply status change.</small>
                </asp:Panel>

                <div class="bar-unit-summary mt-1">
                    <div>
                        <i class="fas fa-calculator mr-2 text-primary"></i>
                        <span id="lblUnitHint">Units (from Category): Purchase in <strong>Bottle</strong>, Sold in <strong>Tot</strong></span>
                    </div>
                    <span id="lblCalculatedTotsBadge" class="bar-tots-pill mt-1 mt-sm-0">30 tots per bottle</span>
                </div>
            </div>
        </div>

        <!-- PRODUCT LIST TABLE -->
        <div class="card shadow-sm mb-5">
            <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                <span class="fs-6 fw-bold"><i class="fas fa-list me-1"></i> Configured Products & Pricing Master</span>
                <div class="col-md-3">
                    <asp:TextBox ID="txtFilterSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Filter items..." oninput="filterItemsTable(this.value);" onkeydown="if (event.key === 'Enter') { event.preventDefault(); return false; }"></asp:TextBox>
                </div>
            </div>
            <div class="card-body p-0 table-responsive">
                <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-striped table-bordered mb-0" DataKeyNames="ItemID" OnRowCommand="gvItems_RowCommand" OnRowDataBound="gvItems_RowDataBound">
                    <HeaderStyle CssClass="table-secondary text-nowrap" />
                    <Columns>
                        <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-Width="100px" ItemStyle-Font-Bold="true" />
                        <asp:BoundField DataField="ItemName" HeaderText="Item Description" />
                        <asp:BoundField DataField="CategoryName" HeaderText="Category" ItemStyle-Width="150px" />
                        <asp:BoundField DataField="SalesUnit" HeaderText="Serving Unit" ItemStyle-Width="100px" ItemStyle-CssClass="text-center" />
                        <asp:TemplateField HeaderText="Bottle / Tot Size" ItemStyle-Width="140px" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%# Eval("BottleVolumeML") %> ml / <%# Eval("TotVolumeML") %> ml (<%# Eval("TotsPerBottle") %> tots)
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="CurrentPurchasePrice" HeaderText="Cost Price (Rs.)" DataFormatString="{0:N2}" ItemStyle-Width="130px" ItemStyle-CssClass="text-end" />
                        <asp:BoundField DataField="CurrentSalesPrice" HeaderText="Sale Price (Rs.)" DataFormatString="{0:N2}" ItemStyle-Width="130px" ItemStyle-CssClass="text-end fw-bold text-primary" />
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="80px" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class='badge <%# Convert.ToBoolean(Eval("IsActive")) ? "bg-success" : "bg-danger" %>'>
                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="140px" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="EditItem" CommandArgument='<%# Eval("ItemID") %>' CausesValidation="false" CssClass="btn btn-sm btn-outline-primary py-0" />
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="DeleteItem" CommandArgument='<%# Eval("ItemID") %>' CausesValidation="false" CssClass="btn btn-sm btn-outline-danger py-0 ms-1" OnClientClick="return confirm('Are you sure you want to delete this item?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center p-4 text-muted">No beverage items found. Use the form above to add products.</div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
        <!-- CATEGORY MANAGEMENT MODAL -->
        <div id="pnlCategoryModal" runat="server" visible="false">
            <div class="modal-backdrop fade show" style="background-color: rgba(0, 0, 0, 0.5);"></div>
            <div class="modal d-block" tabindex="-1" role="dialog" style="overflow-y: auto;">
                <div class="modal-dialog modal-lg modal-dialog-centered" role="document">
                    <div class="modal-content shadow-lg border-primary">
                        <div class="modal-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                            <h5 class="modal-title mb-0 font-weight-bold">
                                <i class="fas fa-tags mr-2"></i>Manage Beverage Categories
                            </h5>
                            <asp:LinkButton ID="btnCloseCategoryModal" runat="server" CssClass="close text-white" OnClick="btnCloseCategoryModal_Click" CausesValidation="false" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </asp:LinkButton>
                        </div>
                        <div class="modal-body bg-light bar-reg-form">
                            <asp:Label ID="lblCategoryModalMsg" runat="server" CssClass="d-block mb-3"></asp:Label>

                            <div class="card border-success mb-3">
                                <div class="card-header bg-success text-white py-2 font-weight-bold">
                                    <i class="fas fa-plus-circle mr-1"></i> Add New Category
                                </div>
                                <div class="card-body bg-white">
                                    <div class="row">
                                        <div class="col-md-5 mb-2 mb-md-0">
                                            <label class="bar-field-label" for="<%= txtNewCategoryName.ClientID %>">Category Name <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtNewCategoryName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Whisky &amp; Scotch"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4 mb-2 mb-md-0">
                                            <label class="bar-field-label" for="<%= ddlNewCategoryType.ClientID %>">Category Type <span class="text-danger">*</span></label>
                                            <div class="input-group">
                                                <asp:DropDownList ID="ddlNewCategoryType" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <div class="input-group-append">
                                                    <asp:LinkButton ID="btnManageCategoryTypes" runat="server" CssClass="btn btn-outline-primary font-weight-bold"
                                                        ToolTip="Add, Delete, Activate/Deactivate, or Configure Category Types" CausesValidation="false" OnClick="btnManageCategoryTypes_Click"
                                                        style="height: 40px; display: inline-flex; align-items: center;">
                                                        <i class="fas fa-cog mr-1"></i> Types
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-3 d-flex align-items-end">
                                            <asp:Button ID="btnAddCategory" runat="server" Text="Add Category" CssClass="btn btn-success btn-block w-100 font-weight-bold" style="height: 40px;" OnClick="btnAddCategory_Click" CausesValidation="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="card border-secondary">
                                <div class="card-header bg-secondary text-white py-2 font-weight-bold">
                                    <i class="fas fa-list mr-1"></i> Existing Categories
                                </div>
                                <div class="card-body p-0 table-responsive" style="max-height: 280px; overflow-y: auto;">
                                    <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-hover table-striped mb-0"
                                        DataKeyNames="CategoryID" OnRowCommand="gvCategories_RowCommand" OnRowDataBound="gvCategories_RowDataBound">
                                        <HeaderStyle CssClass="table-secondary" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Order" ItemStyle-Width="105px" ItemStyle-CssClass="text-center text-nowrap">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnMoveCatUp" runat="server" CommandName="MoveCategoryUp"
                                                        CommandArgument='<%# Eval("CategoryID") %>' CausesValidation="false"
                                                        CssClass="btn btn-sm btn-outline-secondary py-0 px-2 mr-1" ToolTip="Move Up">
                                                        <i class="fas fa-arrow-up"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="btnMoveCatDown" runat="server" CommandName="MoveCategoryDown"
                                                        CommandArgument='<%# Eval("CategoryID") %>' CausesValidation="false"
                                                        CssClass="btn btn-sm btn-outline-secondary py-0 px-2" ToolTip="Move Down">
                                                        <i class="fas fa-arrow-down"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CategoryName" HeaderText="Category Name" ItemStyle-Font-Bold="true" />
                                            <asp:BoundField DataField="CategoryType" HeaderText="Unit Type" ItemStyle-Width="120px" ItemStyle-CssClass="text-center" />
                                            <asp:BoundField DataField="ItemCount" HeaderText="Products" ItemStyle-Width="80px" ItemStyle-CssClass="text-center" />
                                            <asp:TemplateField HeaderText="Status" ItemStyle-Width="90px" ItemStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <span class='badge <%# Convert.ToBoolean(Eval("IsActive")) ? "badge-success" : "badge-danger" %>'>
                                                        <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="190px" ItemStyle-CssClass="text-center text-nowrap">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnToggleCategory" runat="server"
                                                        Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                                                        CommandName="ToggleCategory"
                                                        CommandArgument='<%# Eval("CategoryID") %>'
                                                        CausesValidation="false"
                                                        CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-outline-warning text-dark py-0 mr-1" : "btn btn-sm btn-outline-success py-0 mr-1" %>' />
                                                    <asp:Button ID="btnDeleteCategory" runat="server"
                                                        Text="Delete"
                                                        CommandName="DeleteCategory"
                                                        CommandArgument='<%# Eval("CategoryID") %>'
                                                        CausesValidation="false"
                                                        OnClientClick="return confirm('Delete this category permanently?');"
                                                        CssClass="btn btn-sm btn-outline-danger py-0" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="text-center p-3 text-muted">No categories found.</div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer bg-white py-2">
                            <asp:Button ID="btnCancelCategoryModal" runat="server" Text="Close" CssClass="btn btn-secondary" OnClick="btnCloseCategoryModal_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- CATEGORY TYPE MANAGEMENT MODAL -->
        <div id="pnlCategoryTypeModal" runat="server" visible="false">
            <div class="modal-backdrop fade show" style="background-color: rgba(0, 0, 0, 0.5);"></div>
            <div class="modal d-block" tabindex="-1" role="dialog" style="overflow-y: auto;">
                <div class="modal-dialog modal-lg modal-dialog-centered" role="document">
                    <div class="modal-content shadow-lg border-primary">
                        <div class="modal-header bg-primary text-white py-2 d-flex justify-content-between align-items-center">
                            <h5 class="modal-title mb-0 font-weight-bold">
                                <i class="fas fa-sliders-h mr-2"></i>Manage Category Types
                            </h5>
                            <asp:LinkButton ID="btnCloseCategoryTypeModal" runat="server" CssClass="close text-white" OnClick="btnCloseCategoryTypeModal_Click" CausesValidation="false" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </asp:LinkButton>
                        </div>
                        <div class="modal-body bg-light bar-reg-form">
                            <asp:HiddenField ID="hfSelectedCategoryTypeID" runat="server" Value="" />
                            <asp:Label ID="lblCategoryTypeModalMsg" runat="server" CssClass="d-block mb-3"></asp:Label>

                            <div class="card border-success mb-3">
                                <div class="card-header bg-success text-white py-2 font-weight-bold d-flex justify-content-between align-items-center">
                                    <span><i class="fas fa-plus-circle mr-1"></i> <asp:Label ID="lblCategoryTypeFormTitle" runat="server" Text="Add New Category Type"></asp:Label></span>
                                </div>
                                <div class="card-body bg-white">
                                    <div class="row">
                                        <div class="col-md-5 mb-2">
                                            <label class="bar-field-label" for="<%= txtTypeCode.ClientID %>">Type Code / Key <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtTypeCode" runat="server" CssClass="form-control" MaxLength="30" placeholder="e.g. CannedBeer"></asp:TextBox>
                                        </div>
                                        <div class="col-md-7 mb-2">
                                            <label class="bar-field-label" for="<%= txtTypeLabel.ClientID %>">Display Label <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtTypeLabel" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Canned Beer (Can &rarr; Can)"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mt-1">
                                        <div class="col-md-4 mb-2 mb-md-0">
                                            <label class="bar-field-label" for="<%= ddlTypePurchaseUnit.ClientID %>">Purchase Unit <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddlTypePurchaseUnit" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="Bottle">Bottle</asp:ListItem>
                                                <asp:ListItem Value="Can">Can</asp:ListItem>
                                                <asp:ListItem Value="Packet">Packet</asp:ListItem>
                                                <asp:ListItem Value="Box">Box</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-4 mb-2 mb-md-0">
                                            <label class="bar-field-label" for="<%= ddlTypeSalesUnit.ClientID %>">Sales Unit <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddlTypeSalesUnit" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="Tot">Tot</asp:ListItem>
                                                <asp:ListItem Value="Bottle">Bottle</asp:ListItem>
                                                <asp:ListItem Value="Can">Can</asp:ListItem>
                                                <asp:ListItem Value="Packet">Packet</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-4 d-flex align-items-end">
                                            <asp:Button ID="btnSaveCategoryType" runat="server" Text="Add Type" CssClass="btn btn-success font-weight-bold mr-2 flex-fill" style="height: 40px;" OnClick="btnSaveCategoryType_Click" CausesValidation="false" />
                                            <asp:Button ID="btnClearCategoryType" runat="server" Text="Clear" CssClass="btn btn-secondary" style="height: 40px;" OnClick="btnClearCategoryType_Click" CausesValidation="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="card border-secondary">
                                <div class="card-header bg-secondary text-white py-2 font-weight-bold">
                                    <i class="fas fa-list mr-1"></i> Configured Category Types
                                </div>
                                <div class="card-body p-0 table-responsive" style="max-height: 260px; overflow-y: auto;">
                                    <asp:GridView ID="gvCategoryTypes" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-hover table-striped mb-0"
                                        DataKeyNames="CategoryTypeID" OnRowCommand="gvCategoryTypes_RowCommand">
                                        <HeaderStyle CssClass="table-secondary" />
                                        <Columns>
                                            <asp:BoundField DataField="TypeCode" HeaderText="Code" ItemStyle-Font-Bold="true" ItemStyle-Width="110px" />
                                            <asp:BoundField DataField="DisplayLabel" HeaderText="Display Label" />
                                            <asp:TemplateField HeaderText="Units (Buy &rarr; Sell)" ItemStyle-Width="140px" ItemStyle-CssClass="text-center text-nowrap">
                                                <ItemTemplate>
                                                    <%# Eval("PurchaseUnit") %> &rarr; <strong><%# Eval("SalesUnit") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CategoryCount" HeaderText="Categories" ItemStyle-Width="90px" ItemStyle-CssClass="text-center" />
                                            <asp:TemplateField HeaderText="Status" ItemStyle-Width="80px" ItemStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <span class='badge <%# Convert.ToBoolean(Eval("IsActive")) ? "badge-success" : "badge-danger" %>'>
                                                        <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="230px" ItemStyle-CssClass="text-center text-nowrap">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnConfigureType" runat="server" Text="Configure" CommandName="ConfigureType"
                                                        CommandArgument='<%# Eval("CategoryTypeID") %>' CausesValidation="false"
                                                        CssClass="btn btn-sm btn-outline-primary py-0 mr-1" />
                                                    <asp:Button ID="btnToggleType" runat="server"
                                                        Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                                                        CommandName="ToggleType"
                                                        CommandArgument='<%# Eval("CategoryTypeID") %>'
                                                        CausesValidation="false"
                                                        CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-outline-warning text-dark py-0 mr-1" : "btn btn-sm btn-outline-success py-0 mr-1" %>' />
                                                    <asp:Button ID="btnDeleteType" runat="server" Text="Delete" CommandName="DeleteType"
                                                        CommandArgument='<%# Eval("CategoryTypeID") %>' CausesValidation="false"
                                                        OnClientClick="return confirm('Delete this category type permanently?');"
                                                        CssClass="btn btn-sm btn-outline-danger py-0" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="text-center p-3 text-muted">No category types configured.</div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer bg-white py-2">
                            <asp:Button ID="btnCancelCategoryTypeModal" runat="server" Text="Back to Categories" CssClass="btn btn-secondary" OnClick="btnCloseCategoryTypeModal_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        var STANDARD_TOT_VOLUME_ML = 25.0;

        function getSelectedCategoryInfo() {
            var ddl = document.getElementById('<%= ddlCategory.ClientID %>');
            var hf = document.getElementById('<%= hfCategoryTypes.ClientID %>');
            var catMap = {};
            try {
                if (hf && hf.value) {
                    catMap = JSON.parse(hf.value);
                }
            } catch (e) {
                catMap = {};
            }
            var catId = ddl ? ddl.value : "";
            var catName = (ddl && ddl.selectedIndex >= 0) ? ddl.options[ddl.selectedIndex].text : "";
            var entry = catMap[catId];
            if (typeof entry === "string") {
                return { id: catId, name: catName, type: entry, purchaseUnit: "", salesUnit: "" };
            }
            entry = entry || {};
            return {
                id: catId,
                name: catName,
                type: entry.type || "",
                purchaseUnit: entry.purchaseUnit || "",
                salesUnit: entry.salesUnit || ""
            };
        }

        function isTotCategory(catInfo) {
            if (catInfo.salesUnit) {
                return catInfo.salesUnit.toLowerCase() === "tot";
            }
            var t = (catInfo.type || "").toLowerCase();
            if (t) {
                return t === "spirits";
            }
            var n = (catInfo.name || "").toLowerCase();
            return n.indexOf("spirit") !== -1 || n.indexOf("arrack") !== -1;
        }

        function getConfiguredUnits(catInfo) {
            if (catInfo.purchaseUnit && catInfo.salesUnit) {
                return { purchaseUnit: catInfo.purchaseUnit, salesUnit: catInfo.salesUnit };
            }
            var t = (catInfo.type || "").toLowerCase();
            var n = (catInfo.name || "").toLowerCase();
            if (t === "snack" || t === "tobacco" || (!t && (n.indexOf("snack") !== -1 || n.indexOf("bite") !== -1 || n.indexOf("tobacco") !== -1))) {
                return { purchaseUnit: "Packet", salesUnit: "Packet" };
            }
            return { purchaseUnit: "Bottle", salesUnit: "Bottle" };
        }

        function onCategoryChange() {
            calculateTots();
        }

        function calculateTots() {
            var bottleInput = document.getElementById('<%= txtBottleVolume.ClientID %>');
            var hintEl = document.getElementById('lblUnitHint');
            var badgeEl = document.getElementById('lblCalculatedTotsBadge');
            if (!bottleInput) return;

            var catInfo = getSelectedCategoryInfo();
            var units = getConfiguredUnits(catInfo);
            var bVal = parseFloat(bottleInput.value) || 0;

            if (isTotCategory(catInfo)) {
                var tots = bVal > 0 ? Math.floor(bVal / STANDARD_TOT_VOLUME_ML) : 0;
                if (hintEl) {
                    hintEl.innerHTML = "Units (from Category): Purchase in <strong>" + units.purchaseUnit + "</strong>, Sold in <strong>" + units.salesUnit + "</strong> (25 ml/tot)";
                }
                if (badgeEl) {
                    badgeEl.textContent = tots + " tots per " + units.purchaseUnit.toLowerCase();
                }
            } else {
                if (hintEl) {
                    hintEl.innerHTML = "Units (from Category): Purchase in <strong>" + units.purchaseUnit + "</strong>, Sold in <strong>" + units.salesUnit + "</strong>";
                }
                if (badgeEl) {
                    badgeEl.textContent = "1 " + units.salesUnit.toLowerCase() + " per " + units.purchaseUnit.toLowerCase();
                }
            }
        }

        function syncEditStatusUI() {
            var hf = document.getElementById('<%= hfEditIsActive.ClientID %>');
            var btnActive = document.getElementById('btnStatusActive');
            var btnInactive = document.getElementById('btnStatusInactive');
            if (!hf || !btnActive || !btnInactive) return;

            var isActive = hf.value !== "0";
            if (isActive) {
                btnActive.className = "btn btn-sm btn-success font-weight-bold";
                btnInactive.className = "btn btn-sm btn-outline-danger";
            } else {
                btnActive.className = "btn btn-sm btn-outline-success";
                btnInactive.className = "btn btn-sm btn-danger font-weight-bold";
            }
        }

        function setEditStatus(isActive) {
            var hf = document.getElementById('<%= hfEditIsActive.ClientID %>');
            if (!hf) return;
            hf.value = isActive ? "1" : "0";
            syncEditStatusUI();
        }

        function filterItemsTable(query) {
            var grid = document.getElementById('<%= gvItems.ClientID %>');
            if (!grid) return;
            var q = (query || "").trim().toLowerCase();
            var rows = grid.querySelectorAll('tbody tr');
            rows.forEach(function (row) {
                if (row.querySelector('th')) return;
                var text = (row.textContent || row.innerText || "").toLowerCase();
                row.style.display = (!q || text.indexOf(q) !== -1) ? '' : 'none';
            });
        }

        document.addEventListener("DOMContentLoaded", function () {
            calculateTots();
            syncEditStatusUI();
            var filterBox = document.getElementById('<%= txtFilterSearch.ClientID %>');
            if (filterBox && filterBox.value) {
                filterItemsTable(filterBox.value);
            }
            var qsBox = document.getElementById('<%= txtQuickSearchQuery.ClientID %>');
            if (qsBox) {
                qsBox.focus();
                filterQuickSearchTable();
            }
        });

        function clearQuickSearchQuery() {
            var qsBox = document.getElementById('<%= txtQuickSearchQuery.ClientID %>');
            if (qsBox) {
                qsBox.value = "";
                qsBox.focus();
                filterQuickSearchTable();
            }
        }

        function formatQsNumber(val) {
            var rounded = Math.round((val + Number.EPSILON) * 100) / 100;
            return rounded.toLocaleString(undefined, { minimumFractionDigits: 0, maximumFractionDigits: 2 });
        }

        function filterQuickSearchTable() {
            var qsBox = document.getElementById('<%= txtQuickSearchQuery.ClientID %>');
            var grid = document.getElementById('<%= gvQuickSearchResults.ClientID %>');
            var noMatchEl = document.getElementById('divQsNoClientMatch');
            var cntEl = document.getElementById('spnQsVisibleCount');
            var totalStockEl = document.getElementById('spnQsTotalStockQty');
            var unitSummaryEl = document.getElementById('spnQsStockUnitSummary');
            var badgeEl = document.getElementById('spnQsFilterBadge');
            var footerCntEl = document.getElementById('spnQsFooterItemCount');
            var footerStockEl = document.getElementById('spnQsFooterTotalStock');
            if (!grid) return;

            var q = (qsBox ? qsBox.value : "").trim().toLowerCase();
            var terms = q ? q.split(/\s+/) : [];
            var rows = grid.querySelectorAll('tbody tr');
            var dataRows = 0;
            var visibleRows = 0;
            var totalStock = 0;
            var byUnit = {};

            rows.forEach(function (row) {
                if (row.querySelector('th')) return;
                if (row.cells && row.cells.length <= 1) return;
                dataRows++;
                var text = (row.textContent || row.innerText || "").toLowerCase();
                var matched = true;
                for (var i = 0; i < terms.length; i++) {
                    if (text.indexOf(terms[i]) === -1) { matched = false; break; }
                }
                row.style.display = matched ? '' : 'none';
                if (matched) {
                    visibleRows++;
                    var stockSpan = row.querySelector('.qs-stock-val');
                    if (stockSpan) {
                        var qty = parseFloat(stockSpan.getAttribute('data-stock') || '0') || 0;
                        var unit = (stockSpan.getAttribute('data-unit') || '').trim();
                        totalStock += qty;
                        if (unit) {
                            byUnit[unit] = (byUnit[unit] || 0) + qty;
                        }
                    }
                }
            });

            var unitParts = [];
            Object.keys(byUnit).forEach(function (u) {
                unitParts.push(formatQsNumber(byUnit[u]) + ' ' + u + (byUnit[u] === 1 ? '' : 's'));
            });
            var unitText = unitParts.length > 0 ? unitParts.join(' • ') : 'No available stock';
            var formattedTotal = formatQsNumber(totalStock);

            if (cntEl && dataRows > 0) cntEl.textContent = visibleRows;
            if (totalStockEl) totalStockEl.textContent = formattedTotal;
            if (unitSummaryEl) unitSummaryEl.textContent = dataRows > 0 ? unitText : '';
            if (footerCntEl) footerCntEl.textContent = visibleRows;
            if (footerStockEl) footerStockEl.textContent = formattedTotal + (unitParts.length > 0 ? ' (' + unitText + ')' : '');
            if (noMatchEl) noMatchEl.style.display = (dataRows > 0 && visibleRows === 0) ? 'block' : 'none';
            if (badgeEl) {
                badgeEl.textContent = q
                    ? ('Matched ' + visibleRows + ' of ' + dataRows + ' items | Available Stock: ' + formattedTotal)
                    : ('Showing ' + dataRows + ' items | Available Stock: ' + formattedTotal);
            }
        }
    </script>
</asp:Content>

