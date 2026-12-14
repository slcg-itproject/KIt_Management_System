<%@ Page Title="Oncharge Kit Item - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Oncharge.aspx.cs" Inherits="CG_Dashboard.Kit_Oncharge" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .kit-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            overflow: hidden;
            background: #ffffff;
        }
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header {
            background: #f3f7fb !important;
            color: #0d3b66 !important;
            border-bottom: 1px solid #d5e2ec !important;
        }
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header .kit-section-title,
        body.slcg-app:not(.home-dashboard) .kit-card > .card-header .text-primary {
            font-weight: 700;
            color: #0d3b66 !important;
            font-size: 1.05rem;
        }
        .kit-tabs .nav-link {
            font-weight: 600;
            color: #3a4f66;
            background: #eef3f8;
            border: 1px solid #d5e2ec;
            border-radius: 8px 8px 0 0;
            padding: 0.65rem 1.25rem;
            margin-right: 6px;
        }
        .kit-tabs .nav-link.active {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            border-color: #0d3b66 !important;
        }
        .kit-form .form-control {
            width: 100% !important;
            min-height: 38px;
            border-radius: 8px;
            border: 1px solid #c5d4e2;
            font-size: 0.92rem;
        }
        .kit-form .form-control:focus {
            border-color: #135a7c;
            box-shadow: 0 0 0 0.15rem rgba(19, 90, 124, 0.18);
        }
        .kit-form label {
            color: #1f3b57;
            margin-bottom: 0.35rem;
            display: block;
        }
        .kit-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.85rem;
            white-space: nowrap;
            border-color: #144d82 !important;
        }
        .kit-table td {
            vertical-align: middle !important;
            font-size: 0.88rem;
        }
        .kit-step-pill {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 24px;
            height: 24px;
            border-radius: 50%;
            background: #0d3b66;
            color: #ffffff;
            font-size: 0.78rem;
            font-weight: 700;
            margin-right: 8px;
        }
        .kit-stock-hint {
            background: #edf6fb;
            border: 1px solid #bfdced;
            border-left: 4px solid #135a7c;
            border-radius: 8px;
            padding: 0.6rem 0.85rem;
            font-size: 0.86rem;
            color: #17364b;
        }
        .kit-summary-bar {
            background: #f8fbfe;
            border-top: 1px solid #d5e2ec;
            padding: 0.85rem 1.25rem;
        }
        .kit-count-pill {
            background: #e3f2fd;
            color: #0d47a1;
            border: 1px solid #90caf9;
            border-radius: 999px;
            padding: 0.2rem 0.7rem;
            font-size: 0.8rem;
            font-weight: 700;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- HEADER -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-truck-loading mr-2 text-warning"></i>Oncharge Kit Item
                </h3>
                <small class="text-muted">Receive uniform &amp; kit items into store stock with voucher tracking and New / Used Serviceable condition separation</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a href="Kit_Register.aspx" class="btn btn-sm btn-outline-secondary font-weight-bold mr-2">
                    <i class="fas fa-boxes mr-1"></i> Register Kit Item
                </a>
                <a href="Kit_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Kit Management
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Station: <asp:Label ID="lblCurrentStation" runat="server" />
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server" />
        </asp:Panel>

        <!-- TABS -->
        <ul class="nav nav-tabs kit-tabs mb-3">
            <li class="nav-item">
                <asp:LinkButton ID="lnkViewTabOncharge" runat="server" CssClass="nav-link active" OnClick="lnkViewTabOncharge_Click" CausesValidation="false">
                    <i class="fas fa-plus-square mr-1"></i> Oncharge Kit Items
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkViewTabStock" runat="server" CssClass="nav-link" OnClick="lnkViewTabStock_Click" CausesValidation="false">
                    <i class="fas fa-warehouse mr-1"></i> Current Stock Position
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkViewTabHistory" runat="server" CssClass="nav-link" OnClick="lnkViewTabHistory_Click" CausesValidation="false">
                    <i class="fas fa-history mr-1"></i> Oncharge History
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: ONCHARGE WORKFLOW -->
        <asp:Panel ID="pnlTabOncharge" runat="server" Visible="true">
            <asp:HiddenField ID="hdnEntryToken" runat="server" />
            <div class="row">
                <!-- LEFT COLUMN: VOUCHER HEADER + ADD ITEM -->
                <div class="col-lg-5 mb-4">
                    <!-- STEP 1: VOUCHER / RECEIPT DETAILS -->
                    <div class="card kit-card shadow-sm mb-3">
                        <div class="card-header py-2 px-3 d-flex align-items-center">
                            <span class="kit-step-pill">1</span>
                            <span class="kit-section-title">Receipt / Voucher Details</span>
                        </div>
                        <div class="card-body kit-form p-3">
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label for="<%= txtVoucherNo.ClientID %>" class="font-weight-bold">Voucher / GRN No <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtVoucherNo" runat="server" CssClass="form-control" MaxLength="60" placeholder="e.g. KIT-OC-2026-0001" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label for="<%= txtOnchargeDate.ClientID %>" class="font-weight-bold">Oncharge Date <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtOnchargeDate" runat="server" TextMode="Date" CssClass="form-control" />
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label for="<%= ddlReceiptType.ClientID %>" class="font-weight-bold">Receipt Type <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlReceiptType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlReceiptType_SelectedIndexChanged">
                                        <asp:ListItem Value="Procurement">New Procurement / Supplier Delivery</asp:ListItem>
                                        <asp:ListItem Value="SLN_Receipt">SL Navy (SLN) Stores Receipt</asp:ListItem>
                                        <asp:ListItem Value="UsedReturn_KHTF">Used &amp; Serviceable Return (KHTF)</asp:ListItem>
                                        <asp:ListItem Value="Opening_Adjustment">Opening Stock / Stock-Take</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label for="<%= txtStoreLocation.ClientID %>" class="font-weight-bold">Receiving Store / Station <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtStoreLocation" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. CGKS - SLCG ROHANA" />
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label for="<%= txtAuthorityRef.ClientID %>" class="font-weight-bold">D(LOG) Approval / Invoice Ref</label>
                                    <asp:TextBox ID="txtAuthorityRef" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. D(LOG)/2026/014 or INV-102" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label for="<%= txtSupplierOrUnit.ClientID %>" class="font-weight-bold">Supplier / Delivering Unit</label>
                                    <asp:TextBox ID="txtSupplierOrUnit" runat="server" CssClass="form-control" MaxLength="200" placeholder="e.g. SLN Stores / Contractor" />
                                </div>
                            </div>

                            <div class="mb-0">
                                <label for="<%= txtHeaderRemarks.ClientID %>" class="font-weight-bold">Remarks / Note</label>
                                <asp:TextBox ID="txtHeaderRemarks" runat="server" CssClass="form-control" MaxLength="500" TextMode="MultiLine" Rows="2" placeholder="Optional delivery or board approval notes" />
                            </div>
                        </div>
                    </div>

                    <!-- STEP 2: SELECT KIT ITEM & QUANTITY -->
                    <div class="card kit-card shadow-sm">
                        <div class="card-header py-2 px-3 d-flex align-items-center">
                            <span class="kit-step-pill">2</span>
                            <span class="kit-section-title">Select Kit Item &amp; Quantity</span>
                        </div>
                        <div class="card-body kit-form p-3">
                            <div class="mb-3">
                                <label for="<%= ddlKitItem.ClientID %>" class="font-weight-bold">Kit Item <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlKitItem" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlKitItem_SelectedIndexChanged" />
                            </div>

                            <div class="kit-stock-hint mb-3" id="divItemHint" runat="server">
                                <i class="fas fa-info-circle mr-1 text-primary"></i>
                                <asp:Label ID="lblItemStockHint" runat="server" Text="Select a kit item to check sizes, counting unit, and current stock balance." />
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label for="<%= ddlItemSize.ClientID %>" class="font-weight-bold">Size <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlItemSize" runat="server" CssClass="form-control" />
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label for="<%= ddlStockCondition.ClientID %>" class="font-weight-bold">Stock Condition <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlStockCondition" runat="server" CssClass="form-control">
                                        <asp:ListItem Value="New">New Stock (Main Store)</asp:ListItem>
                                        <asp:ListItem Value="UsedServiceable">Used &amp; Serviceable (Para 22a)</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-4 mb-3">
                                    <label for="<%= txtQuantity.ClientID %>" class="font-weight-bold">Quantity <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control font-weight-bold" TextMode="Number" step="0.01" min="0.01" placeholder="e.g. 50" />
                                </div>
                                <div class="col-md-4 mb-3">
                                    <label for="<%= txtUnitCost.ClientID %>" class="font-weight-bold">Unit Cost (Rs.)</label>
                                    <asp:TextBox ID="txtUnitCost" runat="server" CssClass="form-control" TextMode="Number" step="0.01" min="0" Text="0.00" />
                                </div>
                                <div class="col-md-4 mb-3">
                                    <label for="<%= txtLineRemarks.ClientID %>" class="font-weight-bold">Line Note</label>
                                    <asp:TextBox ID="txtLineRemarks" runat="server" CssClass="form-control" MaxLength="300" placeholder="Optional" />
                                </div>
                            </div>

                            <asp:Button ID="btnAddLine" runat="server" Text="+ Add Item to Voucher" CssClass="btn btn-primary btn-block w-100 font-weight-bold" OnClick="btnAddLine_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <!-- RIGHT COLUMN: STEP 3 PENDING ONCHARGE LIST -->
                <div class="col-lg-7 mb-4">
                    <div class="card kit-card shadow-sm h-100 d-flex flex-column">
                        <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                            <div class="d-flex align-items-center">
                                <span class="kit-step-pill">3</span>
                                <span class="kit-section-title">Items Ready to Oncharge</span>
                            </div>
                            <asp:Button ID="btnClearLines" runat="server" Text="Clear List" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnClearLines_Click" CausesValidation="false" />
                        </div>
                        <div class="card-body p-0 flex-fill table-responsive">
                            <asp:GridView ID="gvPendingLines" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover kit-table mb-0" OnRowCommand="gvPendingLines_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-Font-Bold="true" ItemStyle-CssClass="text-nowrap" />
                                    <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                                    <asp:BoundField DataField="ItemSize" HeaderText="Size" ItemStyle-CssClass="text-nowrap" />
                                    <asp:TemplateField HeaderText="Condition" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <span class='badge <%# Convert.ToString(Eval("StockCondition")) == "New" ? "badge-success" : "badge-warning text-dark" %>'>
                                                <%# Convert.ToString(Eval("StockCondition")) == "New" ? "New Stock" : "Used Serviceable" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qty / Unit" ItemStyle-CssClass="text-right font-weight-bold text-nowrap">
                                        <ItemTemplate>
                                            <%# Convert.ToDecimal(Eval("Quantity")).ToString("0.##") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="UnitCost" HeaderText="Unit Cost" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right text-nowrap" />
                                    <asp:BoundField DataField="LineRemarks" HeaderText="Note" />
                                    <asp:TemplateField HeaderText="Remove" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnRemoveLine" runat="server" CommandName="RemoveLine" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-xs btn-sm btn-outline-danger py-0" CausesValidation="false">
                                                <i class="fas fa-times"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="p-5 text-center text-muted">
                                        <i class="fas fa-boxes fa-2x mb-2 d-block"></i>
                                        No items added yet. Select an item on the left and click <strong>+ Add Item to Voucher</strong>.
                                    </div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                        <div class="kit-summary-bar">
                            <div class="d-flex flex-wrap justify-content-between align-items-center mb-3">
                                <span class="text-muted">Total Lines: <strong class="text-dark"><asp:Label ID="lblSummaryLines" runat="server" Text="0" /></strong></span>
                                <span class="text-muted">Total Quantity: <strong class="text-primary"><asp:Label ID="lblSummaryQty" runat="server" Text="0" /></strong></span>
                                <span class="text-muted">Total Cost: <strong class="text-dark">Rs. <asp:Label ID="lblSummaryValue" runat="server" Text="0.00" /></strong></span>
                            </div>
                            <asp:Button ID="btnConfirmOncharge" runat="server" Text="Confirm &amp; Oncharge to Stock" CssClass="btn btn-success btn-lg btn-block w-100 font-weight-bold" OnClick="btnConfirmOncharge_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: CURRENT STOCK POSITION -->
        <asp:Panel ID="pnlTabStock" runat="server" Visible="false">
            <div class="card kit-card shadow-sm mb-4">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="kit-section-title"><i class="fas fa-warehouse mr-1"></i> Current Kit Stock Position</span>
                    <asp:Label ID="lblStockCountPill" runat="server" CssClass="kit-count-pill" Text="0 balances" />
                </div>
                <div class="card-body p-3">
                    <asp:Panel ID="pnlStockFilter" runat="server" DefaultButton="btnFilterStock" CssClass="row mb-3 align-items-end">
                        <div class="col-md-4 mb-2">
                            <label for="<%= txtStockSearch.ClientID %>" class="small font-weight-bold mb-1">Search Code / Item / Store</label>
                            <asp:TextBox ID="txtStockSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Type code, item name, or store..." />
                        </div>
                        <div class="col-md-3 mb-2">
                            <label for="<%= ddlStockCategory.ClientID %>" class="small font-weight-bold mb-1">Category</label>
                            <asp:DropDownList ID="ddlStockCategory" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2 mb-2">
                            <label for="<%= ddlStockCondFilter.ClientID %>" class="small font-weight-bold mb-1">Condition</label>
                            <asp:DropDownList ID="ddlStockCondFilter" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Value="">All Conditions</asp:ListItem>
                                <asp:ListItem Value="New">New Stock</asp:ListItem>
                                <asp:ListItem Value="UsedServiceable">Used &amp; Serviceable</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-1 mb-2">
                            <div class="form-check">
                                <asp:CheckBox ID="chkLowStockOnly" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label small font-weight-bold" for="<%= chkLowStockOnly.ClientID %>">Low</label>
                            </div>
                        </div>
                        <div class="col-md-2 mb-2 d-flex">
                            <asp:Button ID="btnFilterStock" runat="server" Text="Search" CssClass="btn btn-sm btn-primary font-weight-bold mr-1 flex-fill" OnClick="btnFilterStock_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearStockFilter" runat="server" Text="Clear" CssClass="btn btn-sm btn-outline-secondary flex-fill" OnClick="btnClearStockFilter_Click" CausesValidation="false" />
                        </div>
                    </asp:Panel>

                    <div class="table-responsive">
                        <asp:GridView ID="gvStockPosition" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover kit-table mb-0">
                            <Columns>
                                <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-Font-Bold="true" ItemStyle-CssClass="text-nowrap" />
                                <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                                <asp:BoundField DataField="StoreLocation" HeaderText="Store / Station" />
                                <asp:BoundField DataField="ItemSize" HeaderText="Size" ItemStyle-CssClass="text-nowrap" />
                                <asp:TemplateField HeaderText="Condition" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='badge <%# Convert.ToString(Eval("StockCondition")) == "New" ? "badge-success" : "badge-warning text-dark" %>'>
                                            <%# Convert.ToString(Eval("StockCondition")) == "New" ? "New Stock" : "Used Serviceable" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Qty On Hand" ItemStyle-CssClass="text-right font-weight-bold text-nowrap">
                                    <ItemTemplate>
                                        <%# Convert.ToDecimal(Eval("QuantityOnHand")).ToString("0.##") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ReOrderLevel" HeaderText="Re-Order" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right" />
                                <asp:TemplateField HeaderText="Alert" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <%# Convert.ToDecimal(Eval("QuantityOnHand")) <= 0
                                            ? "<span class='badge badge-danger'>Out of Stock</span>"
                                            : (Convert.ToDecimal(Eval("ReOrderLevel")) > 0 && Convert.ToDecimal(Eval("QuantityOnHand")) <= Convert.ToDecimal(Eval("ReOrderLevel"))
                                                ? "<span class='badge badge-warning text-dark'>Below Re-Order</span>"
                                                : "<span class='badge badge-light border text-success'>OK</span>") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="LastOnchargedDate" HeaderText="Last Oncharged" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-CssClass="text-nowrap" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">No stock balances recorded yet.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 3: ONCHARGE HISTORY -->
        <asp:Panel ID="pnlTabHistory" runat="server" Visible="false">
            <asp:Panel ID="pnlVoucherDetail" runat="server" Visible="false" CssClass="card kit-card shadow-sm mb-3 border-primary">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="kit-section-title">
                        <i class="fas fa-file-alt mr-1"></i>
                        Voucher Details: <asp:Label ID="lblDetailVoucherNo" runat="server" />
                    </span>
                    <asp:Button ID="btnCloseDetail" runat="server" Text="Close" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnCloseDetail_Click" CausesValidation="false" />
                </div>
                <div class="card-body p-0 table-responsive">
                    <asp:GridView ID="gvVoucherDetailLines" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered kit-table mb-0">
                        <Columns>
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" ItemStyle-Font-Bold="true" />
                            <asp:BoundField DataField="ItemName" HeaderText="Kit Item" />
                            <asp:BoundField DataField="ItemSize" HeaderText="Size" />
                            <asp:BoundField DataField="StockCondition" HeaderText="Condition" />
                            <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="text-right font-weight-bold">
                                <ItemTemplate>
                                    <%# Convert.ToDecimal(Eval("Quantity")).ToString("0.##") %> <%# Server.HtmlEncode(Convert.ToString(Eval("UnitOfMeasure"))) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="UnitCost" HeaderText="Unit Cost (Rs.)" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                            <asp:BoundField DataField="LineRemarks" HeaderText="Note" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>

            <div class="card kit-card shadow-sm mb-4">
                <div class="card-header py-2 px-3 d-flex justify-content-between align-items-center">
                    <span class="kit-section-title"><i class="fas fa-history mr-1"></i> Oncharge Voucher History</span>
                    <asp:Label ID="lblHistoryCountPill" runat="server" CssClass="kit-count-pill" Text="0 vouchers" />
                </div>
                <div class="card-body p-3">
                    <asp:Panel ID="pnlHistoryFilter" runat="server" DefaultButton="btnFilterHistory" CssClass="row mb-3 align-items-end">
                        <div class="col-md-5 mb-2">
                            <label for="<%= txtHistorySearch.ClientID %>" class="small font-weight-bold mb-1">Search Voucher / Authority Ref / Supplier</label>
                            <asp:TextBox ID="txtHistorySearch" runat="server" CssClass="form-control form-control-sm" placeholder="Type voucher no, D(LOG) ref, or supplier..." />
                        </div>
                        <div class="col-md-2 mb-2 d-flex">
                            <asp:Button ID="btnFilterHistory" runat="server" Text="Search" CssClass="btn btn-sm btn-primary font-weight-bold mr-1 flex-fill" OnClick="btnFilterHistory_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearHistory" runat="server" Text="Clear" CssClass="btn btn-sm btn-outline-secondary flex-fill" OnClick="btnClearHistory_Click" CausesValidation="false" />
                        </div>
                    </asp:Panel>

                    <div class="table-responsive">
                        <asp:GridView ID="gvOnchargeHistory" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover kit-table mb-0" DataKeyNames="OnchargeID" OnRowCommand="gvOnchargeHistory_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="VoucherNo" HeaderText="Voucher No" ItemStyle-Font-Bold="true" ItemStyle-CssClass="text-nowrap" />
                                <asp:BoundField DataField="OnchargeDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-CssClass="text-nowrap" />
                                <asp:BoundField DataField="ReceiptType" HeaderText="Receipt Type" />
                                <asp:BoundField DataField="StoreLocation" HeaderText="Store / Station" />
                                <asp:BoundField DataField="AuthorityRef" HeaderText="Authority / Invoice Ref" />
                                <asp:BoundField DataField="SupplierOrUnit" HeaderText="Supplier / Unit" />
                                <asp:BoundField DataField="TotalLines" HeaderText="Lines" ItemStyle-CssClass="text-center" />
                                <asp:BoundField DataField="TotalQuantity" HeaderText="Total Qty" DataFormatString="{0:0.##}" ItemStyle-CssClass="text-right font-weight-bold" />
                                <asp:BoundField DataField="CreatedBy" HeaderText="Oncharged By" />
                                <asp:TemplateField HeaderText="Details" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnViewVoucher" runat="server" CommandName="ViewVoucher" CommandArgument='<%# Eval("OnchargeID") %>' CssClass="btn btn-xs btn-sm btn-outline-primary" CausesValidation="false">
                                            <i class="fas fa-eye"></i> View Items
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">No oncharge vouchers recorded yet.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
