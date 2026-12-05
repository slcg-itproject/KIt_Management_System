<%@ Page Title="Wardroom Bar - Purchase & Inventory Management" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_Purchase_Management.aspx.cs" Inherits="CG_Dashboard.Bar_Purchase_Management" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <style>
        .bar-purchase-form .bar-field-label {
            display: block;
            font-size: 0.85rem;
            font-weight: 600;
            color: #26475c;
            margin-bottom: 0.35rem;
        }
        .bar-purchase-form .form-control {
            display: block;
            width: 100%;
            height: 40px;
        }
        .bar-purchase-form textarea.form-control {
            height: auto;
            min-height: 68px;
        }
        .bar-purchase-form .input-group {
            width: 100%;
            display: flex;
            flex-wrap: nowrap;
        }
        .bar-purchase-form .input-group > .form-control {
            width: 1%;
            flex: 1 1 auto;
        }
        .bar-purchase-form .input-group-text {
            background-color: #e9f2f7;
            border-color: #c6d8e3;
            color: #26475c;
            font-size: 0.82rem;
            font-weight: 600;
        }
        .bar-step-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 22px;
            height: 22px;
            border-radius: 50%;
            background: rgba(255, 255, 255, 0.22);
            color: #fff;
            font-size: 0.78rem;
            font-weight: 700;
            margin-right: 0.45rem;
        }
        .bar-conversion-strip {
            background: #e9f5f9;
            border: 1px solid #b7dce9;
            border-left: 4px solid #165b7b;
            border-radius: 8px;
            padding: 0.55rem 0.85rem;
            color: #17364b;
            font-size: 0.85rem;
        }
        .bar-invoice-lines-body {
            min-height: 260px;
            max-height: 440px;
            overflow-y: auto;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- SYSTEM TITLE & SELECTOR -->
        <div class="d-flex justify-content-between align-items-center mb-3 border-bottom pb-2">
            <div>
                <h3 class="text-primary mb-0">
                    <i class="fas fa-truck-loading me-2"></i>
                    <asp:Label ID="lblPageTitle" runat="server" Text="Wardroom Bar - Purchases & Stock Management"></asp:Label>
                </h3>
                <small class="text-muted"><asp:Label ID="lblPageSubtitle" runat="server" Text="Receive beverage shipments, supplier invoices, and inventory conversions" /></small>
            </div>
            <div class="d-flex align-items-center">
                <asp:LinkButton ID="btnViewOnchargeHistory" runat="server" CssClass="btn btn-sm btn-outline-primary font-weight-bold mr-2" OnClick="btnViewOnchargeHistory_Click" CausesValidation="false">
                    <i class="fas fa-history mr-1"></i> Oncharge History
                </asp:LinkButton>
                <span class="badge px-3 py-2 fs-6 mr-2" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
                <div id="divSystemSwitcher" runat="server" visible="false" class="d-flex align-items-center">
                    <label class="font-weight-bold mb-0 mr-2 text-secondary">System:</label>
                    <asp:DropDownList ID="ddlSystemSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSystemSelector_SelectedIndexChanged" CssClass="form-control form-control-sm font-weight-bold border-primary" style="width: auto;">
                        <asp:ListItem Value="Officers">Officers' Bar</asp:ListItem>
                        <asp:ListItem Value="SeniorSailors">Senior Sailors' Bar</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="fw-bold d-block mb-3"></asp:Label>

        <!-- TAB 1: PURCHASE INVOICE RECEIVING -->
        <asp:Panel ID="pnlReceiveInvoice" runat="server" Visible="true">
            <div class="row bar-purchase-form">
                <div class="col-lg-5 mb-4">
                    <!-- STEP 1: INVOICE & SUPPLIER HEADER CARD -->
                    <div class="card shadow-sm mb-3 border-primary">
                        <div class="card-header bg-primary text-white py-2 d-flex align-items-center">
                            <span class="bar-step-badge">1</span>
                            <strong class="fs-6"><i class="fas fa-file-invoice-dollar mr-1"></i> Supplier &amp; Invoice Details</strong>
                        </div>
                        <div class="card-body bg-light">
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="bar-field-label" for="<%= txtInvoiceNo.ClientID %>">Invoice Number <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control" placeholder="e.g. INV-2026-9081"></asp:TextBox>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="bar-field-label" for="<%= txtInvoiceDate.ClientID %>">Invoice Date <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtInvoiceDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-8 mb-3">
                                    <label class="bar-field-label" for="<%= ddlSupplier.ClientID %>">Supplier <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                <div class="col-md-4 mb-3">
                                    <label class="bar-field-label" for="<%= ddlPaymentMethod.ClientID %>">Payment</label>
                                    <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-control">
                                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                        <asp:ListItem Value="Credit">Credit</asp:ListItem>
                                        <asp:ListItem Value="Cheque">Cheque</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="mb-0">
                                <label class="bar-field-label" for="<%= txtInvoiceRemarks.ClientID %>">Remarks / Note</label>
                                <asp:TextBox ID="txtInvoiceRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="e.g. Monthly stock replenishment delivered to Wardroom"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <!-- STEP 2: ADD ITEM TO INVOICE CARD -->
                    <div class="card shadow-sm border-success">
                        <div class="card-header bg-success text-white py-2 d-flex align-items-center">
                            <span class="bar-step-badge">2</span>
                            <strong class="fs-6"><i class="fas fa-plus-circle mr-1"></i> Select Item &amp; Pricing</strong>
                        </div>
                        <div class="card-body bg-light">
                            <asp:HiddenField ID="hfSalesUnitsPerPurchaseUnit" runat="server" Value="1" />
                            <div class="mb-3">
                                <label class="bar-field-label" for="<%= ddlPurchaseItem.ClientID %>">Beverage Item <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlPurchaseItem" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPurchaseItem_SelectedIndexChanged"></asp:DropDownList>
                            </div>

                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="bar-field-label" for="<%= txtReceivedQty.ClientID %>">Received Qty <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtReceivedQty" runat="server" CssClass="form-control text-center font-weight-bold" placeholder="0"></asp:TextBox>
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="bar-field-label" for="<%= txtUnitCost.ClientID %>">Cost / Unit <span class="text-danger">*</span></label>
                                    <div class="input-group">
                                        <div class="input-group-prepend"><span class="input-group-text">Rs.</span></div>
                                        <asp:TextBox ID="txtUnitCost" runat="server" CssClass="form-control text-right font-weight-bold" placeholder="0.00" oninput="calculateSuggestedSellingPrice();" onkeyup="calculateSuggestedSellingPrice();" onchange="calculateSuggestedSellingPrice();"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="row align-items-start">
                                <div class="col-md-7 mb-3">
                                    <label class="bar-field-label" for="<%= txtBatchSellingPrice.ClientID %>">Selling Price / Sales Unit <span class="text-danger">*</span></label>
                                    <div class="input-group">
                                        <div class="input-group-prepend"><span class="input-group-text">Rs.</span></div>
                                        <asp:TextBox ID="txtBatchSellingPrice" runat="server" CssClass="form-control text-right font-weight-bold" TextMode="Number" step="0.01" min="0.01" placeholder="0.00"></asp:TextBox>
                                    </div>
                                    <small id="lblMarkupNote" class="text-muted d-block mt-1">Auto-calculated: Purchase Price + 5% (editable)</small>
                                </div>
                                <div class="col-md-5 mb-3" style="padding-top: 1.65rem;">
                                    <asp:LinkButton ID="btnAddInvoiceItem" runat="server" CssClass="btn btn-success btn-block w-100 font-weight-bold" style="height: 40px; display: inline-flex; align-items: center; justify-content: center;" OnClick="btnAddInvoiceItem_Click">
                                        <i class="fas fa-plus mr-1"></i> Add to Invoice
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="bar-conversion-strip">
                                <i class="fas fa-info-circle mr-1 text-primary"></i>
                                <asp:Label ID="lblConversionHint" runat="server" Text="Select a beverage item to view unit-to-stock conversion."></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- STEP 3: RIGHT COLUMN: INVOICE ITEMS GRID & TOTAL -->
                <div class="col-lg-7 mb-4">
                    <div class="card shadow-sm border-dark h-100 d-flex flex-column">
                        <div class="card-header bg-dark text-white py-2 d-flex justify-content-between align-items-center">
                            <div class="d-flex align-items-center">
                                <span class="bar-step-badge">3</span>
                                <strong class="fs-6"><i class="fas fa-list-alt mr-1"></i> Invoice Itemized Lines</strong>
                            </div>
                            <asp:LinkButton ID="btnClearInvoice" runat="server" CssClass="btn btn-outline-light btn-sm py-0" OnClick="btnClearInvoice_Click">
                                <i class="fas fa-trash-alt mr-1"></i> Clear All
                            </asp:LinkButton>
                        </div>
                        <div class="card-body p-0 flex-grow-1 table-responsive bar-invoice-lines-body">
                            <asp:GridView ID="gvInvoiceItems" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0"
                                OnRowCommand="gvInvoiceItems_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="ItemName" HeaderText="Item" HeaderStyle-CssClass="bg-light" />
                                    <asp:BoundField DataField="PurchaseUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="ReceivedQty" HeaderText="Qty" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold" />
                                    <asp:BoundField DataField="StockTotsToAdd" HeaderText="Stock Increase" HeaderStyle-CssClass="bg-light text-center text-success" ItemStyle-CssClass="text-center text-success font-weight-bold" />
                                    <asp:BoundField DataField="UnitCost" HeaderText="Unit Cost" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="SellingPrice" HeaderText="Selling / Sales Unit" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                    <asp:BoundField DataField="SubTotal" HeaderText="SubTotal" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary" />
                                    <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnRemoveInvItem" runat="server" CommandName="RemoveItem" CommandArgument='<%# Container.DataItemIndex %>' CssClass="text-danger">
                                                <i class="fas fa-times-circle"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-5 text-muted">
                                        <i class="fas fa-boxes fa-3x mb-2 text-secondary"></i>
                                        <div class="font-weight-bold">No items added to this invoice yet.</div>
                                        <small>Fill Steps 1 &amp; 2 on the left and click <strong>Add to Invoice</strong>.</small>
                                    </div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                        <div class="card-footer bg-light border-top">
                            <div class="d-flex justify-content-between align-items-center mb-3">
                                <span class="h5 font-weight-bold text-secondary mb-0">Total Invoice Amount:</span>
                                <span class="badge badge-primary px-3 py-2" style="font-size: 1.1rem;">
                                    Rs. <asp:Label ID="lblInvoiceGrandTotal" runat="server" Text="0.00"></asp:Label>
                                </span>
                            </div>
                            <asp:LinkButton ID="btnSavePurchaseInvoice" runat="server" CssClass="btn btn-success btn-lg btn-block w-100 font-weight-bold shadow-sm" OnClick="btnSavePurchaseInvoice_Click">
                                <i class="fas fa-check-circle mr-1"></i> Oncharge Stock
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- ONCHARGE HISTORY MODAL -->
            <div id="pnlOnchargeHistoryModal" runat="server" visible="false">
                <div class="modal-backdrop fade show" style="background-color: rgba(0, 0, 0, 0.5);"></div>
                <div class="modal d-block" tabindex="-1" role="dialog" style="overflow-y: auto;">
                    <div class="modal-dialog modal-xl modal-dialog-centered" role="document">
                        <div class="modal-content shadow border-primary">
                            <div class="modal-header bg-primary text-white py-2">
                                <h5 class="modal-title font-weight-bold mb-0">
                                    <i class="fas fa-history mr-2"></i> Oncharge History
                                </h5>
                                <asp:LinkButton ID="btnCloseOnchargeHistoryX" runat="server" CssClass="close text-white" OnClick="btnCloseOnchargeHistory_Click" CausesValidation="false" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </asp:LinkButton>
                            </div>
                            <div class="modal-body p-0" style="max-height: 75vh; overflow-y: auto;">
                                <div class="table-responsive">
                                    <asp:GridView ID="gvRecentPurchases" runat="server" AutoGenerateColumns="false" DataKeyNames="PurchaseID"
                                        CssClass="table table-sm table-striped table-hover mb-0" OnRowCommand="gvRecentPurchases_RowCommand">
                                        <Columns>
                                            <asp:BoundField DataField="InvoiceNumber" HeaderText="Invoice No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" HtmlEncode="true" />
                                            <asp:BoundField DataField="PurchaseReference" HeaderText="Reference" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                            <asp:BoundField DataField="PurchaseDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                            <asp:BoundField DataField="SupplierName" HeaderText="Supplier" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                            <asp:BoundField DataField="PaymentMethod" HeaderText="Payment" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                            <asp:BoundField DataField="TotalAmount" HeaderText="Total (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-nowrap" />
                                            <asp:BoundField DataField="OperatorLoginID" HeaderText="Received By" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                            <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnViewPurchaseItems" runat="server" CommandName="ViewItems" CommandArgument='<%# Eval("PurchaseID") %>'
                                                        CssClass="btn btn-xs btn-outline-primary py-0 px-2 font-weight-bold mr-1" CausesValidation="false">
                                                        <i class="fas fa-list mr-1"></i> Details
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="btnOpenVoucherFromHistory" runat="server" CommandName="OpenVoucher" CommandArgument='<%# Eval("PurchaseID") %>'
                                                        CssClass="btn btn-xs btn-outline-success py-0 px-2 font-weight-bold" CausesValidation="false">
                                                        <i class="fas fa-print mr-1"></i> Print
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="text-center py-4 text-muted">No oncharge history found for this station.</div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>

                                <asp:Panel ID="pnlSelectedPurchaseItems" runat="server" Visible="false" CssClass="border-top bg-light p-3">
                                    <div class="d-flex justify-content-between align-items-center mb-2">
                                        <strong class="text-primary">
                                            <i class="fas fa-boxes mr-1"></i>
                                            <asp:Label ID="lblSelectedPurchaseHeader" runat="server"></asp:Label>
                                        </strong>
                                    </div>
                                    <div class="table-responsive bg-white border rounded">
                                        <asp:GridView ID="gvSelectedPurchaseItems" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered mb-0">
                                            <Columns>
                                                <asp:BoundField DataField="ItemName" HeaderText="Item" HeaderStyle-CssClass="bg-light font-weight-bold" HtmlEncode="true" />
                                                <asp:BoundField DataField="PurchaseUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                                <asp:BoundField DataField="ReceivedQuantity" HeaderText="Received Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold" />
                                                <asp:BoundField DataField="StockUnitsReceived" HeaderText="Stock Added" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center text-success" ItemStyle-CssClass="text-center text-success font-weight-bold" />
                                                <asp:BoundField DataField="UnitCostPrice" HeaderText="Cost / Unit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                                <asp:BoundField DataField="SellingPricePerSalesUnit" HeaderText="Sell / Sales Unit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                                <asp:BoundField DataField="SubTotal" HeaderText="SubTotal (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary" />
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <div class="text-center py-3 text-muted">No line items recorded for this purchase.</div>
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                    </div>
                                </asp:Panel>
                            </div>
                            <div class="modal-footer bg-light py-2">
                                <asp:Button ID="btnCloseOnchargeHistory" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseOnchargeHistory_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- ONCHARGE DETAILS & PRINT VOUCHER MODAL -->
            <div id="pnlOnchargeVoucherModal" runat="server" visible="false">
                <div class="modal-backdrop fade show" style="background-color: rgba(0, 0, 0, 0.55);"></div>
                <div class="modal d-block" tabindex="-1" role="dialog" style="overflow-y: auto;">
                    <div class="modal-dialog modal-lg modal-dialog-centered" role="document">
                        <div class="modal-content shadow border-success">
                            <div class="modal-header bg-success text-white py-2">
                                <h5 class="modal-title font-weight-bold mb-0">
                                    <i class="fas fa-check-circle mr-2"></i> Stock Oncharge Details
                                </h5>
                                <asp:LinkButton ID="btnCloseVoucherModalX" runat="server" CssClass="close text-white" OnClick="btnCloseVoucherModal_Click" CausesValidation="false" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </asp:LinkButton>
                            </div>
                            <div class="modal-body p-4" id="onchargeVoucherPrintArea" style="max-height: 75vh; overflow-y: auto; background: #fff;">
                                <div class="text-center border-bottom pb-3 mb-3">
                                    <h5 class="font-weight-bold mb-1 text-uppercase">Sri Lanka Coast Guard - <asp:Label ID="lblVoucherBarTitle" runat="server"></asp:Label></h5>
                                    <div class="text-muted small">Station: <strong><asp:Label ID="lblVoucherStation" runat="server"></asp:Label></strong></div>
                                    <div class="font-weight-bold text-primary mt-1" style="letter-spacing: 0.04em;">STOCK ONCHARGE VOUCHER</div>
                                </div>

                                <div class="row mb-3 small">
                                    <div class="col-sm-6 mb-2">
                                        <div><span class="text-muted">Oncharge Reference:</span> <strong class="text-primary"><asp:Label ID="lblVoucherRef" runat="server"></asp:Label></strong></div>
                                        <div><span class="text-muted">Invoice Number:</span> <strong><asp:Label ID="lblVoucherInvoiceNo" runat="server"></asp:Label></strong></div>
                                        <div><span class="text-muted">Invoice Date:</span> <strong><asp:Label ID="lblVoucherDate" runat="server"></asp:Label></strong></div>
                                    </div>
                                    <div class="col-sm-6 mb-2">
                                        <div><span class="text-muted">Supplier:</span> <strong><asp:Label ID="lblVoucherSupplier" runat="server"></asp:Label></strong></div>
                                        <div><span class="text-muted">Payment Method:</span> <strong><asp:Label ID="lblVoucherPayment" runat="server"></asp:Label></strong></div>
                                        <div><span class="text-muted">Oncharged By:</span> <strong><asp:Label ID="lblVoucherOperator" runat="server"></asp:Label></strong> (<asp:Label ID="lblVoucherTimestamp" runat="server"></asp:Label>)</div>
                                    </div>
                                    <div class="col-12" id="divVoucherRemarks" runat="server" visible="false">
                                        <span class="text-muted">Remarks:</span> <asp:Label ID="lblVoucherRemarks" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="table-responsive">
                                    <asp:GridView ID="gvVoucherItems" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered mb-3">
                                        <Columns>
                                            <asp:BoundField DataField="ItemName" HeaderText="Item" HeaderStyle-CssClass="bg-light font-weight-bold" HtmlEncode="true" />
                                            <asp:BoundField DataField="PurchaseUnit" HeaderText="Unit" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                            <asp:BoundField DataField="ReceivedQuantity" HeaderText="Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold" />
                                            <asp:BoundField DataField="StockUnitsReceived" HeaderText="Stock Added" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center text-success" ItemStyle-CssClass="text-center text-success font-weight-bold" />
                                            <asp:BoundField DataField="UnitCostPrice" HeaderText="Cost / Unit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                            <asp:BoundField DataField="SellingPricePerSalesUnit" HeaderText="Sell / Sales Unit (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right" />
                                            <asp:BoundField DataField="SubTotal" HeaderText="SubTotal (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold" />
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="d-flex justify-content-between align-items-center border-top pt-2 mb-4">
                                    <span class="text-muted small">Status: <span class="badge badge-success">ONCHARGED TO INVENTORY</span></span>
                                    <div class="h6 font-weight-bold mb-0">
                                        Total Invoice Amount: <span class="text-primary">Rs. <asp:Label ID="lblVoucherTotal" runat="server"></asp:Label></span>
                                    </div>
                                </div>

                                <div class="row pt-4 mt-2 small text-center d-none d-print-flex">
                                    <div class="col-6">
                                        <div class="border-top d-inline-block px-4 pt-1">Oncharged By</div>
                                    </div>
                                    <div class="col-6">
                                        <div class="border-top d-inline-block px-4 pt-1">Bar Officer / Checked By</div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer bg-light py-2">
                                <button type="button" class="btn btn-primary btn-sm font-weight-bold" onclick="printOnchargeVoucher();">
                                    <i class="fas fa-print mr-1"></i> Print
                                </button>
                                <asp:Button ID="btnCloseVoucherModal" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseVoucherModal_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: BREAKAGE, DAMAGE & STOCK ADJUSTMENT -->
        <asp:Panel ID="pnlStockAdjustment" runat="server" Visible="false">
            <div class="row bar-purchase-form justify-content-center">
                <div class="col-lg-7 col-xl-6 mb-4">
                    <div class="card shadow-sm border-warning">
                        <div class="card-header bg-warning text-dark py-2 d-flex justify-content-between align-items-center">
                            <strong class="fs-6"><i class="fas fa-sliders-h mr-1"></i> Adjust Stock Quantity</strong>
                            <asp:LinkButton ID="btnViewAdjustmentHistory" runat="server" CssClass="btn btn-sm btn-light border font-weight-bold" OnClick="btnViewAdjustmentHistory_Click" CausesValidation="false">
                                <i class="fas fa-history mr-1 text-primary"></i> View History
                            </asp:LinkButton>
                        </div>
                        <div class="card-body bg-light">
                            <div class="mb-3">
                                <label class="bar-field-label" for="<%= ddlAdjustItem.ClientID %>">1. Select Item <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlAdjustItem" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlAdjustItem_SelectedIndexChanged"></asp:DropDownList>
                            </div>

                            <div class="row">
                                <div class="col-7 mb-3">
                                    <label class="bar-field-label" for="<%= txtCurrentStockOnHand.ClientID %>">Available Quantity</label>
                                    <asp:TextBox ID="txtCurrentStockOnHand" runat="server" CssClass="form-control bg-white text-center font-weight-bold text-primary" ReadOnly="true" Text="0.00"></asp:TextBox>
                                </div>
                                <div class="col-5 mb-3">
                                    <label class="bar-field-label" for="<%= txtAdjustServingUnit.ClientID %>">Unit</label>
                                    <asp:TextBox ID="txtAdjustServingUnit" runat="server" CssClass="form-control bg-white text-center" ReadOnly="true" placeholder="-"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-6 mb-3">
                                    <label class="bar-field-label" for="<%= ddlAdjustAction.ClientID %>">2. Adjustment <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlAdjustAction" runat="server" CssClass="form-control" onchange="updateAdjustmentPreview()">
                                        <asp:ListItem Value="MINUS">Minus (- Deduct)</asp:ListItem>
                                        <asp:ListItem Value="ADD">Add (+ Increase)</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-6 mb-3">
                                    <label class="bar-field-label" for="<%= txtAdjustQuantity.ClientID %>">3. Enter Quantity <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtAdjustQuantity" runat="server" CssClass="form-control text-center font-weight-bold" placeholder="e.g. 2" onkeyup="updateAdjustmentPreview()" onchange="updateAdjustmentPreview()"></asp:TextBox>
                                </div>
                            </div>

                            <div id="divAdjustPreview" class="bar-conversion-strip mb-3" style="display: none;">
                                <span id="lblAdjustPreview"></span>
                            </div>

                            <div class="mb-3">
                                <label class="bar-field-label" for="<%= ddlAdjustReason.ClientID %>">4. Select Reason <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlAdjustReason" runat="server" CssClass="form-control" onchange="toggleOtherReasonBox()">
                                    <asp:ListItem Value="">-- Select Reason --</asp:ListItem>
                                    <asp:ListItem Value="Breakage / Dropped Bottle">Breakage / Dropped Bottle</asp:ListItem>
                                    <asp:ListItem Value="Damaged / Unusable Stock">Damaged / Unusable Stock</asp:ListItem>
                                    <asp:ListItem Value="Expired Stock">Expired Stock</asp:ListItem>
                                    <asp:ListItem Value="Spillage / Cleaning Loss">Spillage / Cleaning Loss</asp:ListItem>
                                    <asp:ListItem Value="Physical Audit Count Variance">Physical Audit Count Variance</asp:ListItem>
                                    <asp:ListItem Value="Surplus / Uncounted Stock Found">Surplus / Uncounted Stock Found</asp:ListItem>
                                    <asp:ListItem Value="OTHER">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div id="divOtherReasonBox" runat="server" clientidmode="Static" class="mb-3" style="display: none;">
                                <label class="bar-field-label" for="<%= txtAdjustReason.ClientID %>">Enter Details (Category: Other) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAdjustReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="300" placeholder="Enter specific details for Other reason..."></asp:TextBox>
                            </div>

                            <asp:LinkButton ID="btnSubmitAdjustment" runat="server" CssClass="btn btn-warning btn-block w-100 font-weight-bold shadow-sm" OnClick="btnSubmitAdjustment_Click">
                                <i class="fas fa-save mr-1"></i> Save Stock Adjustment
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- ADJUSTMENT HISTORY DETAILS MODAL -->
            <div id="pnlAdjustmentHistoryModal" runat="server" visible="false">
                <div class="modal-backdrop fade show" style="background-color: rgba(0, 0, 0, 0.5);"></div>
                <div class="modal d-block" tabindex="-1" role="dialog" style="overflow-y: auto;">
                    <div class="modal-dialog modal-xl modal-dialog-centered" role="document">
                        <div class="modal-content shadow border-info">
                            <div class="modal-header bg-info text-white py-2">
                                <h5 class="modal-title font-weight-bold mb-0">
                                    <i class="fas fa-history mr-2"></i> Stock Adjustment History Details
                                </h5>
                                <asp:LinkButton ID="btnCloseAdjustmentHistoryX" runat="server" CssClass="close text-white" OnClick="btnCloseAdjustmentHistory_Click" CausesValidation="false" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </asp:LinkButton>
                            </div>
                            <div class="modal-body p-0 table-responsive" style="max-height: 70vh; overflow-y: auto;">
                                <asp:GridView ID="gvRecentAdjustments" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                        <asp:BoundField DataField="ItemName" HeaderText="Item" HeaderStyle-CssClass="bg-light font-weight-bold" ItemStyle-CssClass="font-weight-bold" HtmlEncode="true" />
                                        <asp:BoundField DataField="MovementType" HeaderText="Category" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center small" HtmlEncode="true" />
                                        <asp:TemplateField HeaderText="Adjusted Qty" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center font-weight-bold text-nowrap">
                                            <ItemTemplate>
                                                <span class='badge <%# Convert.ToDecimal(Eval("QtyTotsOrUnits")) > 0 ? "badge-success" : "badge-danger" %>'>
                                                    <%# Convert.ToDecimal(Eval("QtyTotsOrUnits")) > 0 ? "+" + string.Format("{0:0.##}", Eval("QtyTotsOrUnits")) : string.Format("{0:0.##}", Eval("QtyTotsOrUnits")) %>
                                                    <%# Server.HtmlEncode(Convert.ToString(Eval("SalesUnit"))) %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BalanceStockTotsOrUnits" HeaderText="Balance After" DataFormatString="{0:0.##}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" />
                                        <asp:BoundField DataField="Remarks" HeaderText="Reason / Details" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                        <asp:BoundField DataField="OperatorLoginID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center" HtmlEncode="true" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="text-center py-4 text-muted">No stock adjustments recorded at this station.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                            <div class="modal-footer bg-light py-2">
                                <asp:Button ID="btnCloseAdjustmentHistory" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseAdjustmentHistory_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        function calculateSuggestedSellingPrice() {
            var costInput = document.getElementById('<%= txtUnitCost.ClientID %>');
            var sellInput = document.getElementById('<%= txtBatchSellingPrice.ClientID %>');
            var divField = document.getElementById('<%= hfSalesUnitsPerPurchaseUnit.ClientID %>');
            var noteEl = document.getElementById('lblMarkupNote');
            if (!costInput || !sellInput) return;

            var cost = parseFloat(costInput.value);
            var divisor = divField ? (parseFloat(divField.value) || 1) : 1;

            if (!isNaN(cost) && cost > 0) {
                var baseUnitCost = divisor > 1 ? (cost / divisor) : cost;
                var suggested = (baseUnitCost * 1.05).toFixed(2);
                sellInput.value = suggested;
                if (noteEl) {
                    noteEl.textContent = divisor > 1
                        ? "Auto: (Rs. " + cost.toFixed(2) + " \u00F7 " + divisor + " tots) + 5% = Rs. " + suggested + " (editable)"
                        : "Auto: Rs. " + cost.toFixed(2) + " + 5% = Rs. " + suggested + " (editable)";
                }
            } else {
                if (noteEl) {
                    noteEl.textContent = "Auto-calculated: Purchase Price + 5% (editable)";
                }
            }
        }

        function toggleOtherReasonBox() {
            var ddl = document.getElementById('<%= ddlAdjustReason.ClientID %>');
            var box = document.getElementById('divOtherReasonBox');
            if (!ddl || !box) return;
            box.style.display = (ddl.value === 'OTHER') ? 'block' : 'none';
        }

        function updateAdjustmentPreview() {
            var curEl = document.getElementById('<%= txtCurrentStockOnHand.ClientID %>');
            var unitEl = document.getElementById('<%= txtAdjustServingUnit.ClientID %>');
            var actEl = document.getElementById('<%= ddlAdjustAction.ClientID %>');
            var qtyEl = document.getElementById('<%= txtAdjustQuantity.ClientID %>');
            var wrap = document.getElementById('divAdjustPreview');
            var lbl = document.getElementById('lblAdjustPreview');
            if (!curEl || !actEl || !qtyEl || !wrap || !lbl) return;

            var qty = parseFloat(qtyEl.value);
            if (isNaN(qty) || qty <= 0) {
                wrap.style.display = 'none';
                return;
            }
            var cur = parseFloat(curEl.value) || 0;
            var unit = (unitEl && unitEl.value) ? (' ' + unitEl.value) : '';
            var isAdd = (actEl.value === 'ADD');
            var next = isAdd ? (cur + qty) : (cur - qty);
            wrap.style.display = 'block';
            if (next < 0) {
                wrap.style.borderLeftColor = '#dc2626';
                lbl.innerHTML = '<strong class="text-danger">Exceeds available stock:</strong> Available ' + cur.toFixed(2) + unit + ', cannot deduct ' + qty.toFixed(2) + unit + '.';
            } else {
                wrap.style.borderLeftColor = isAdd ? '#16a34a' : '#d97706';
                lbl.innerHTML = 'Available: <strong>' + cur.toFixed(2) + unit + '</strong> &rarr; After Adjustment: <strong>' + next.toFixed(2) + unit + '</strong>';
            }
        }

        function printOnchargeVoucher() {
            var area = document.getElementById('onchargeVoucherPrintArea');
            if (!area) return;

            var iframe = document.getElementById('onchargePrintFrame');
            if (!iframe) {
                iframe = document.createElement('iframe');
                iframe.id = 'onchargePrintFrame';
                iframe.style.position = 'fixed';
                iframe.style.right = '0';
                iframe.style.bottom = '0';
                iframe.style.width = '0';
                iframe.style.height = '0';
                iframe.style.border = '0';
                document.body.appendChild(iframe);
            }

            var doc = iframe.contentWindow.document;
            doc.open();
            doc.write('<!DOCTYPE html><html><head><title>Stock Oncharge Voucher</title>');
            doc.write('<style>');
            doc.write('body { font-family: Arial, Helvetica, sans-serif; color: #111; margin: 20px; font-size: 12px; }');
            doc.write('.text-center { text-align: center; } .text-right { text-align: right; } .text-uppercase { text-transform: uppercase; }');
            doc.write('.font-weight-bold, strong { font-weight: 700; } .small { font-size: 11px; } .text-muted { color: #555; }');
            doc.write('.text-primary { color: #0d47a1; } .text-success { color: #155724; }');
            doc.write('.border-bottom { border-bottom: 2px solid #222; padding-bottom: 10px; margin-bottom: 14px; }');
            doc.write('.border-top { border-top: 1px solid #444; padding-top: 6px; }');
            doc.write('.row { display: flex; flex-wrap: wrap; margin-bottom: 10px; }');
            doc.write('.col-sm-6, .col-6 { width: 50%; box-sizing: border-box; padding-right: 12px; } .col-12 { width: 100%; margin-top: 4px; }');
            doc.write('.mb-1 { margin-bottom: 4px; } .mb-2 { margin-bottom: 8px; } .mb-3 { margin-bottom: 12px; } .mb-4 { margin-bottom: 24px; } .pt-2 { padding-top: 8px; } .pt-4 { padding-top: 24px; }');
            doc.write('table { width: 100%; border-collapse: collapse; margin-bottom: 12px; }');
            doc.write('th, td { border: 1px solid #999; padding: 6px 8px; font-size: 11.5px; }');
            doc.write('th { background-color: #f1f5f9; text-align: left; }');
            doc.write('.d-flex { display: flex; justify-content: space-between; align-items: center; }');
            doc.write('.badge-success { border: 1px solid #155724; color: #155724; padding: 2px 6px; font-size: 10.5px; font-weight: 700; }');
            doc.write('.d-none { display: flex !important; }');
            doc.write('.h6 { font-size: 14px; }');
            doc.write('@page { size: auto; margin: 12mm; }');
            doc.write('</style></head><body>');
            doc.write(area.innerHTML);
            doc.write('</body></html>');
            doc.close();

            setTimeout(function () {
                iframe.contentWindow.focus();
                iframe.contentWindow.print();
            }, 150);
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', function () { toggleOtherReasonBox(); updateAdjustmentPreview(); });
        } else {
            toggleOtherReasonBox();
            updateAdjustmentPreview();
        }
    </script>
</asp:Content>

