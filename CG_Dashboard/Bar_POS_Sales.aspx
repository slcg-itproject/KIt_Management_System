<%@ Page Title="Wardroom Bar - Daily POS Sales" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_POS_Sales.aspx.cs" Inherits="CG_Dashboard.Bar_POS_Sales" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <style>
        @media screen {
            #printableReceiptSection { display: none; }
        }
        @media print {
            body * { visibility: hidden; }
            #printableReceiptSection, #printableReceiptSection * { visibility: visible; }
            #printableReceiptSection {
                position: absolute; left: 0; top: 0; width: 100%;
                margin: 0; padding: 0; display: block !important;
                background: #fff; color: #000;
                font-family: 'Courier New', Courier, monospace;
            }
            .no-print { display: none !important; }
        }

        .pos-clean-wrap { max-width: 1520px; margin: 0 auto; }
        .pos-surface {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(15, 23, 42, 0.04);
        }
        .pos-kpi-label {
            font-size: 0.68rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            color: #64748b;
            line-height: 1.1;
        }
        .pos-kpi-val {
            font-size: 1.35rem;
            font-weight: 800;
            color: #0f172a;
            line-height: 1.2;
        }
        .pos-kpi-val-accent { color: #e11d48; }
        .pos-divider-v {
            width: 1px;
            align-self: stretch;
            background: #e2e8f0;
            margin: 0 14px;
        }
        .pos-clean-wrap .form-control {
            display: block;
            width: 100%;
            height: 38px;
            border-radius: 8px;
            border-color: #cbd5e1;
            font-size: 0.9rem;
        }
        .pos-clean-wrap .form-control-sm { height: 34px; font-size: 0.84rem; }
        .pos-clean-wrap .input-group { width: 100%; display: flex; flex-wrap: nowrap; }
        .pos-clean-wrap .input-group > .form-control { width: 1%; flex: 1 1 auto; }

        .pos-mode-switch {
            background: #f1f5f9;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            padding: 3px;
            display: inline-flex;
            align-items: center;
        }
        .pos-mode-switch td { padding: 0; }
        .pos-mode-switch input[type="radio"] { display: none; }
        .pos-mode-switch label {
            display: inline-block;
            margin: 0;
            padding: 5px 12px;
            border-radius: 6px;
            font-size: 0.82rem;
            font-weight: 600;
            color: #475569;
            cursor: pointer;
            white-space: nowrap;
            transition: all 0.15s ease;
        }
        .pos-mode-switch input[type="radio"]:checked + label {
            background: #2563eb;
            color: #ffffff;
            box-shadow: 0 1px 4px rgba(37, 99, 235, 0.25);
        }

        .pos-search-input {
            height: 44px !important;
            font-size: 0.96rem !important;
            border-radius: 8px !important;
            padding-left: 14px;
            border-color: #cbd5e1 !important;
        }
        .pos-search-empty {
            min-height: 220px;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            color: #94a3b8;
            text-align: center;
        }
        .pos-product-row {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 10px 12px;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            margin-bottom: 8px;
            background: #fff;
            transition: border-color 0.15s ease, background-color 0.15s ease;
        }
        .pos-product-row:hover {
            border-color: #3b82f6;
            background: #f8fafc;
        }
        .pos-product-row.active-row {
            border-color: #2563eb;
            background: #eff6ff;
            box-shadow: 0 0 0 2px rgba(37, 99, 235, 0.16);
        }
        .pos-qty-presets .btn { padding: 0.2rem 0.5rem; font-size: 0.78rem; font-weight: 600; }

        .pos-receipt-paper {
            background: #ffffff;
            color: #000000;
            font-family: Arial, Helvetica, sans-serif;
            font-size: 11.5px;
            line-height: 1.35;
            margin: 0 auto;
            padding: 14px 12px;
            border: 1px solid #cbd5e1;
            box-shadow: 0 4px 14px rgba(15, 23, 42, 0.12);
            font-variant-numeric: tabular-nums;
        }
        .pos-receipt-paper.roll-80 { width: 302px; max-width: 100%; }
        .pos-receipt-paper.roll-58 { width: 220px; max-width: 100%; font-size: 10.5px; padding: 10px 8px; }
        .pos-receipt-dashed { border-top: 1px dashed #111111; margin: 7px 0; }
        .pos-receipt-meta-row { display: flex; justify-content: space-between; gap: 8px; font-size: 11px; margin-bottom: 2px; }
        .pos-receipt-meta-row span:first-child { color: #334155; white-space: nowrap; flex-shrink: 0; }
        .pos-receipt-meta-row strong { text-align: right; min-width: 0; word-break: break-word; overflow-wrap: anywhere; }
        .pos-receipt-table { width: 100%; border-collapse: collapse; margin: 4px 0; font-size: 11px; }
        .pos-receipt-table th {
            border-bottom: 1px dashed #111111;
            padding: 3px 2px 4px 2px;
            font-weight: 700;
            font-size: 10.5px;
            background: transparent !important;
            color: #000000;
        }
        .pos-receipt-table td {
            padding: 4px 2px;
            vertical-align: top;
            border: none !important;
            color: #000000;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-3 px-lg-4 no-print pos-clean-wrap">
        <!-- SLIM SUBHEADER (SYSTEM + STATION + TOOLS) -->
        <div class="d-flex flex-wrap justify-content-between align-items-center mb-2">
            <div class="d-flex align-items-center mb-1 mb-sm-0">
                <h5 class="text-dark font-weight-bold mb-0 mr-2">
                    <i class="fas fa-cash-register text-primary mr-1"></i>
                    <asp:Label ID="lblPageTitle" runat="server" Text="Wardroom Bar - POS"></asp:Label>
                </h5>
                <span class="badge badge-light border text-primary px-2 py-1">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i><asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a id="lnkBackToDashboard" href="Officers_Bar_Quick_Access.aspx"
                    class="btn btn-sm font-weight-bold text-white shadow-sm mr-2"
                    style="background: linear-gradient(135deg, #0f5478, #19729d); border: 1px solid #0b3f5b;"
                    title="Back to Bar Management System">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
                </a>
                <a id="lnkPosQuickItemSearch" href="Bar_Item_Management.aspx?bar=Officers&amp;mode=quicksearch" target="_blank" rel="noopener"
                    class="btn btn-sm font-weight-bold text-white shadow-sm mr-2"
                    style="background: linear-gradient(135deg, #0ea5e9, #0284c7); border: 1px solid #0369a1;"
                    title="Quickly search available bar items, live stock &amp; selling prices">
                    <i class="fas fa-search mr-1"></i> Quick Item Search
                </a>
                <div id="divSystemSwitcher" runat="server" visible="false" class="d-flex align-items-center mr-2">
                    <asp:DropDownList ID="ddlSystemSelector" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSystemSelector_SelectedIndexChanged" CssClass="form-control form-control-sm font-weight-bold border-primary" style="width: auto;">
                        <asp:ListItem Value="Officers">Officers' Bar</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:LinkButton ID="btnShowTodaySales" runat="server" CssClass="btn btn-sm btn-outline-secondary mr-2" OnClick="btnShowTodaySales_Click" CausesValidation="false">
                    <i class="fas fa-history mr-1"></i> Today's Sales
                </asp:LinkButton>
                <asp:LinkButton ID="btnShowPreviousSales" runat="server" CssClass="btn btn-sm btn-outline-primary mr-2" OnClick="btnShowPreviousSales_Click" CausesValidation="false">
                    <i class="fas fa-calendar-alt mr-1"></i> Previous Sales
                </asp:LinkButton>
                <asp:LinkButton ID="btnShowPrinterSettings" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnShowPrinterSettings_Click" CausesValidation="false" ToolTip="Printer &amp; Bill Date Settings">
                    <i class="fas fa-ellipsis-h"></i>
                </asp:LinkButton>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="font-weight-bold d-block mb-2"></asp:Label>

        <!-- TOP CLEAN POS BAR: TOTALS + CUSTOMER TYPE + CUSTOMER SEARCH -->
        <div class="pos-surface p-3 mb-3">
            <div class="d-flex flex-wrap align-items-center">
                <!-- TOTALS -->
                <div class="d-flex align-items-center mb-2 mb-xl-0">
                    <div>
                        <div class="pos-kpi-label">Total Bill</div>
                        <div class="pos-kpi-val">Rs. <asp:Label ID="lblCartGrandTotal" runat="server" Text="0.00"></asp:Label></div>
                    </div>
                    <div class="pos-divider-v" style="height: 36px;"></div>
                    <div>
                        <div class="pos-kpi-label"><asp:Label ID="lblSecondKpiTitle" runat="server" Text="Month Bill"></asp:Label></div>
                        <div class="pos-kpi-val pos-kpi-val-accent">Rs. <asp:Label ID="lblCustOutstanding" runat="server" Text="0.00"></asp:Label></div>
                    </div>
                </div>

                <div class="pos-divider-v d-none d-xl-block" style="height: 36px;"></div>

                <!-- CUSTOMER TYPE TOGGLE -->
                <div class="mr-3 mb-2 mb-xl-0">
                    <asp:RadioButtonList ID="rblCustomerType" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true" OnSelectedIndexChanged="rblCustomerType_SelectedIndexChanged" CssClass="pos-mode-switch">
                        <asp:ListItem Value="MonthlyAccount" Selected="True">Monthly Account</asp:ListItem>
                        <asp:ListItem Value="DirectCash">Direct Cash</asp:ListItem>
                        <asp:ListItem Value="SharedBill">Shared Bill</asp:ListItem>
                    </asp:RadioButtonList>
                </div>

                <!-- CUSTOMER LOOKUP (NO NEW CUSTOMER BUTTON) -->
                <div id="pnlCustomerSearch" runat="server" class="flex-grow-1 mb-2 mb-xl-0" style="min-width: 280px;">
                    <asp:Panel ID="pnlCustomerSearchInput" runat="server" DefaultButton="btnSearchCustomer">
                        <div class="row no-gutters align-items-center">
                            <div class="col-md-7 pr-md-2 mb-2 mb-md-0">
                                <div class="input-group">
                                    <asp:TextBox ID="txtCustomerSearch" runat="server" CssClass="form-control" placeholder="Customer Name, Official No, or NIC *"></asp:TextBox>
                                    <div class="input-group-append">
                                        <asp:LinkButton ID="btnSearchCustomer" runat="server" CssClass="btn btn-primary font-weight-bold" OnClick="btnSearchCustomer_Click">
                                            <i class="fas fa-search"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="input-group">
                                    <asp:DropDownList ID="ddlCustomerResults" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCustomerResults_SelectedIndexChanged" onchange="return handleCustomerSelectChange(this);" onkeydown="return handleCustomerSelectKey(event);" Visible="false">
                                    </asp:DropDownList>
                                    <div class="input-group-append" id="divAddFromDropdownAppend" runat="server" visible="false">
                                        <asp:LinkButton ID="btnAddFromDropdown" runat="server" CssClass="btn btn-success font-weight-bold" OnClick="btnAddFromDropdown_Click" CausesValidation="false" ToolTip="Add selected personnel to Shared Bill">
                                            <i class="fas fa-user-plus mr-1"></i>Add
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div id="divCustomerPrompt" runat="server" class="form-control bg-light text-muted d-flex align-items-center small text-truncate">
                                    Enter name / official no / NIC &amp; press Enter
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>

                <!-- DIRECT CASH WALK-IN / MANUAL PERSONAL DETAILS INPUT (VISIBLE WHEN NO EXISTING CUSTOMER IS SELECTED) -->
                <div id="pnlCashCustomer" runat="server" visible="false" class="w-100 mt-2 pt-2 border-top">
                    <div class="row no-gutters align-items-center">
                        <div class="col-md-4 pr-md-2 mb-2 mb-md-0">
                            <div class="input-group input-group-sm">
                                <div class="input-group-prepend">
                                    <span class="input-group-text font-weight-bold text-success"><i class="fas fa-walking mr-1"></i>Walk-In</span>
                                </div>
                                <asp:TextBox ID="txtCashCustomerName" runat="server" CssClass="form-control" Text="CASH GUEST / WALK-IN" placeholder="Name" onkeydown="if(event.key==='Enter'){event.preventDefault();jumpToProductSearch();return false;}"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-2 pr-md-2 mb-2 mb-md-0">
                            <asp:TextBox ID="txtCashOfficialNo" runat="server" CssClass="form-control form-control-sm" MaxLength="50" placeholder="Official No (Optional)" onkeydown="if(event.key==='Enter'){event.preventDefault();jumpToProductSearch();return false;}"></asp:TextBox>
                        </div>
                        <div class="col-md-3 pr-md-2 mb-2 mb-md-0">
                            <asp:TextBox ID="txtCashNIC" runat="server" CssClass="form-control form-control-sm" MaxLength="50" placeholder="NIC No (Optional)" onkeydown="if(event.key==='Enter'){event.preventDefault();jumpToProductSearch();return false;}"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtCashRemarks" runat="server" CssClass="form-control form-control-sm" placeholder="Remarks (Optional)" onkeydown="if(event.key==='Enter'){event.preventDefault();jumpToProductSearch();return false;}"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <!-- UNREGISTERED MEMBER MANUAL ENTRY (FOR MONTHLY ACCOUNT WHEN NOT IN HRMS) -->
                <div id="pnlUnregisteredMonthlyCustomer" runat="server" visible="false" class="w-100 mt-2 pt-2 border-top">
                    <div class="row no-gutters align-items-center">
                        <div class="col-md-4 pr-md-2 mb-2 mb-md-0">
                            <div class="input-group input-group-sm">
                                <div class="input-group-prepend">
                                    <span class="input-group-text font-weight-bold text-warning bg-dark"><i class="fas fa-user-edit mr-1"></i>Unregistered</span>
                                </div>
                                <asp:TextBox ID="txtUnregOfficialNo" runat="server" CssClass="form-control" MaxLength="50" placeholder="Official Number *"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-5 pr-md-2 mb-2 mb-md-0">
                            <asp:TextBox ID="txtUnregName" runat="server" CssClass="form-control form-control-sm" MaxLength="150" placeholder="Full Name *"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:LinkButton ID="btnUseUnregMember" runat="server" CssClass="btn btn-sm btn-warning font-weight-bold btn-block" OnClick="btnUseUnregMember_Click" CausesValidation="false">
                                <i class="fas fa-check mr-1"></i>Use &amp; Continue
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RETRIEVED CUSTOMER DETAILS STRIP -->
            <div id="pnlCustomerDetails" runat="server" visible="false" class="mt-2 pt-2 border-top d-flex flex-wrap justify-content-between align-items-center">
                <div class="small">
                    <asp:Label ID="lblCustTypeBadge" runat="server" CssClass="badge badge-primary mr-2" Text="MEMBER"></asp:Label>
                    <strong class="text-dark mr-2"><asp:Label ID="lblCustName" runat="server"></asp:Label></strong>
                    <span class="text-muted">
                        Official No: <strong class="text-primary"><asp:Label ID="lblCustOfficialNo" runat="server"></asp:Label></strong> &bull;
                        Rank: <asp:Label ID="lblCustRank" runat="server"></asp:Label> &bull;
                        Station: <asp:Label ID="lblCustStation" runat="server"></asp:Label> &bull;
                        NIC: <asp:Label ID="lblCustNIC" runat="server"></asp:Label>
                    </span>
                </div>
                <div class="d-flex align-items-center">
                    <asp:LinkButton ID="btnAddSharedMember" runat="server" Visible="false" CssClass="btn btn-sm btn-success font-weight-bold py-0 px-2 mr-2" OnClick="btnAddSharedMember_Click" CausesValidation="false">
                        <i class="fas fa-user-plus mr-1"></i>Add to Shared Bill
                    </asp:LinkButton>
                    <asp:LinkButton ID="btnClearCustomer" runat="server" CssClass="btn btn-sm btn-link text-muted py-0" OnClick="btnClearCustomer_Click" CausesValidation="false">
                        <i class="fas fa-times mr-1"></i>Clear
                    </asp:LinkButton>
                </div>
            </div>

            <!-- SHARED BILL PERSONNEL LIST -->
            <div id="pnlSharedBillMembers" runat="server" visible="false" class="mt-2 pt-2 border-top">
                <div class="d-flex flex-wrap justify-content-between align-items-center mb-2">
                    <div class="small font-weight-bold text-dark">
                        <i class="fas fa-users text-primary mr-1"></i> Shared Bill Personnel
                        <span class="badge badge-primary ml-1"><asp:Label ID="lblSharedMemberCount" runat="server" Text="0"></asp:Label></span>
                        <span class="text-muted font-weight-normal ml-2">Final bill is divided equally among all selected members (Monthly A/C).</span>
                    </div>
                    <div class="d-flex align-items-center mt-1 mt-md-0">
                        <span class="badge badge-light border border-primary text-primary px-2 py-1 mr-2" style="font-size: 0.82rem;">
                            Each Share: Rs. <asp:Label ID="lblSharedPerPerson" runat="server" Text="0.00"></asp:Label>
                        </span>
                        <asp:LinkButton ID="btnClearSharedMembers" runat="server" CssClass="btn btn-xs btn-sm btn-outline-danger py-0 px-2" OnClick="btnClearSharedMembers_Click" CausesValidation="false">
                            <i class="fas fa-trash-alt mr-1"></i>Clear List
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="table-responsive" style="max-height: 185px; overflow-y: auto;">
                    <asp:GridView ID="gvSharedMembers" runat="server" AutoGenerateColumns="false" OnRowCommand="gvSharedMembers_RowCommand"
                        CssClass="table table-sm table-bordered table-hover mb-0 bg-white" GridLines="Horizontal" ShowHeaderWhenEmpty="true">
                        <HeaderStyle CssClass="bg-light text-muted small font-weight-bold" />
                        <Columns>
                            <asp:TemplateField HeaderText="#" ItemStyle-CssClass="text-center align-middle small" HeaderStyle-CssClass="text-center" HeaderStyle-Width="40px">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" ItemStyle-CssClass="font-weight-bold text-primary align-middle small text-nowrap" />
                            <asp:BoundField DataField="CustomerName" HeaderText="Member Name" ItemStyle-CssClass="font-weight-bold text-dark align-middle small" />
                            <asp:BoundField DataField="Station" HeaderText="Station" ItemStyle-CssClass="text-muted align-middle small" />
                            <asp:BoundField DataField="ShareAmount" HeaderText="Equal Share (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold text-success align-middle small text-nowrap" />
                            <asp:TemplateField HeaderText="Remove" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center align-middle" HeaderStyle-Width="65px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnRemoveSharedMember" runat="server" CommandName="RemoveSharedMember" CommandArgument='<%# Eval("CustomerNIC") %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-danger py-0 px-2" CausesValidation="false" ToolTip="Remove from shared bill">
                                        <i class="fas fa-times"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-center text-muted small py-2">
                                Search by Name, Official No, or NIC above and select personnel to add to this shared bill (minimum 2).
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- MAIN 2-COLUMN WORKSPACE: PRODUCT SEARCH (LEFT) + CART (RIGHT) -->
        <div class="row">
            <!-- LEFT: PRODUCT SEARCH -->
            <div class="col-lg-8 mb-3">
                <div class="pos-surface p-3 h-100">
                    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3">
                        <h6 class="font-weight-bold text-dark mb-0">Product Search</h6>
                        <div class="d-flex align-items-center">
                            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control form-control-sm mr-2" style="width: auto; min-width: 170px;" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:Label ID="lblBillDateBadge" runat="server" CssClass="badge badge-success px-2 py-1" Text="Today's Date"></asp:Label>
                        </div>
                    </div>

                    <!-- SEARCH BAR -->
                    <div class="mb-3">
                        <div class="input-group">
                            <asp:TextBox ID="txtPosItemSearch" runat="server" CssClass="form-control pos-search-input" placeholder="Search beverage or snack by name or code..." onkeyup="filterPosItems(event);" onkeydown="return handleProductSearchKey(event);" autocomplete="off"></asp:TextBox>
                            <div class="input-group-append">
                                <button type="button" class="btn btn-outline-secondary" onclick="clearPosSearch();" title="Clear search">&times;</button>
                            </div>
                        </div>
                    </div>

                    <!-- LIVE SEARCH RESULTS -->
                    <div id="posSearchEmpty" class="pos-search-empty">
                        <i class="fas fa-barcode fa-3x mb-2" style="opacity: 0.35;"></i>
                        <div class="small">Type a product name or code to search, or choose a category above</div>
                    </div>

                    <div id="posSearchResults" style="display: none; max-height: 360px; overflow-y: auto;">
                        <asp:Repeater ID="rptSearchProducts" runat="server" OnItemCommand="rptSearchProducts_ItemCommand">
                            <ItemTemplate>
                                <div class="pos-product-row"
                                     onclick="setActivePosRowElement(this);"
                                     data-search='<%# (Convert.ToString(Eval("ItemName")) + " " + Convert.ToString(Eval("ItemCode"))).ToLowerInvariant() %>'>
                                    <div class="mr-2 flex-grow-1">
                                        <div class="font-weight-bold text-dark">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %>
                                            <small class="text-muted ml-1">(<%# Server.HtmlEncode(Convert.ToString(Eval("ItemCode"))) %>)</small>
                                        </div>
                                        <div class="small text-muted">
                                            Unit: <strong><%# Server.HtmlEncode(Convert.ToString(Eval("SalesUnit"))) %></strong> &bull;
                                            Available: <strong class='<%# Convert.ToDecimal(Eval("AvailableStock")) > 0 ? "text-success" : "text-danger" %>'><%# string.Format("{0:0.##}", Eval("AvailableStock")) %></strong> &bull;
                                            Rate: <strong class="text-primary">Rs. <%# string.Format("{0:N2}", Eval("SellingPrice")) %></strong><%# Convert.ToInt32(Eval("ActiveBatchCount")) > 1 ? " <span class='text-muted'>(FIFO)</span>" : "" %>
                                        </div>
                                    </div>
                                    <div class="d-flex align-items-center flex-shrink-0">
                                        <asp:LinkButton ID="btnChooseLot" runat="server" CommandName="ChooseLot" CommandArgument='<%# Eval("ItemID") %>'
                                            Visible='<%# Convert.ToInt32(Eval("ActiveBatchCount")) > 1 %>'
                                            CssClass='<%# Convert.ToInt32(Eval("DistinctPriceCount")) > 1 ? "btn btn-sm btn-outline-warning font-weight-bold text-nowrap mr-2" : "btn btn-sm btn-outline-info font-weight-bold text-nowrap mr-2" %>'
                                            CausesValidation="false" ToolTip="Default is FIFO. Click to choose a specific lot or price.">
                                            <i class="fas fa-layer-group mr-1"></i>Lots (<%# Eval("ActiveBatchCount") %>)
                                        </asp:LinkButton>
                                        <asp:TextBox ID="txtRowQty" runat="server" Text="1"
                                            Enabled='<%# Convert.ToDecimal(Eval("AvailableStock")) > 0 %>'
                                            CssClass="form-control form-control-sm text-center font-weight-bold text-primary mr-2 pos-row-qty"
                                            onfocus="setActivePosRowElement(this.closest('.pos-product-row'));"
                                            onkeydown="return handleRowQtyKey(event, this);"
                                            style="width: 72px;" ToolTip="Selling Quantity" />
                                        <asp:LinkButton ID="btnQuickAdd" runat="server" CommandName="QuickAdd" CommandArgument='<%# Eval("ItemID") %>'
                                            Enabled='<%# Convert.ToDecimal(Eval("AvailableStock")) > 0 %>'
                                            CssClass='<%# Convert.ToDecimal(Eval("AvailableStock")) > 0 ? "btn btn-sm btn-success font-weight-bold text-nowrap px-3 pos-row-add-btn" : "btn btn-sm btn-outline-secondary disabled text-nowrap" %>'
                                            CausesValidation="false">
                                            <i class="fas fa-plus mr-1"></i> <%# Convert.ToDecimal(Eval("AvailableStock")) > 0 ? "Add" : "Out of Stock" %>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <!-- HIDDEN COMPATIBILITY CONTROLS -->
                    <div class="d-none">
                        <asp:DropDownList ID="ddlItem" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged"></asp:DropDownList>
                        <asp:Label ID="lblUnitAvailMini" runat="server" Text="-"></asp:Label>
                        <asp:TextBox ID="txtServingUnit" runat="server" ReadOnly="true"></asp:TextBox>
                        <asp:TextBox ID="txtUnitPrice" runat="server" ReadOnly="true"></asp:TextBox>
                        <asp:TextBox ID="txtAvailableStock" runat="server" ReadOnly="true" Text="0"></asp:TextBox>
                        <asp:TextBox ID="txtQuantity" runat="server" Text="1"></asp:TextBox>
                        <asp:LinkButton ID="btnAddToCart" runat="server" OnClick="btnAddToCart_Click">Add</asp:LinkButton>
                    </div>
                </div>
            </div>

            <!-- RIGHT: CART -->
            <div class="col-lg-4 mb-3">
                <div class="pos-surface p-3 h-100 d-flex flex-column justify-content-between">
                    <div>
                        <div class="d-flex justify-content-between align-items-center mb-2 pb-2 border-bottom">
                            <h6 class="font-weight-bold text-dark mb-0">Cart</h6>
                            <asp:LinkButton ID="btnClearCart" runat="server" CssClass="btn btn-sm btn-link text-danger py-0" OnClick="btnClearCart_Click" OnClientClick="return confirm('Clear all items from cart?');">
                                <i class="fas fa-trash-alt mr-1"></i>Clear
                            </asp:LinkButton>
                        </div>

                        <div class="table-responsive" style="max-height: 330px; overflow-y: auto;">
                            <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-hover mb-0" GridLines="None"
                                DataKeyNames="ItemID" OnRowCommand="gvCart_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                            <div class="font-weight-bold small text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %></div>
                                            <small class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ServingUnit"))) %> @ Rs. <%# string.Format("{0:N2}", Eval("UnitPrice")) %></small>
                                            <%# string.IsNullOrEmpty(Convert.ToString(Eval("LotLabel"))) ? "" : "<div><span class='badge " + (Convert.ToInt64(Eval("BatchID")) > 0 ? "badge-warning text-dark" : "badge-light border text-secondary") + "' style='font-size:0.68rem;'>" + Server.HtmlEncode(Convert.ToString(Eval("LotLabel"))) + "</span></div>" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qty" ItemStyle-CssClass="text-center text-nowrap align-middle">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDecCartQty" runat="server" CommandName="DecQty" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-xs btn-sm btn-outline-secondary py-0 px-1 action-control">-</asp:LinkButton>
                                            <span class="font-weight-bold mx-1 small"><%# string.Format("{0:0.##}", Eval("Quantity")) %></span>
                                            <asp:LinkButton ID="btnIncCartQty" runat="server" CommandName="IncQty" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-xs btn-sm btn-outline-secondary py-0 px-1 action-control">+</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SubTotal" HeaderText="Total" DataFormatString="{0:N2}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary align-middle small" />
                                    <asp:TemplateField ItemStyle-CssClass="text-center align-middle">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnRemoveItem" runat="server" CommandName="RemoveItem" CommandArgument='<%# Container.DataItemIndex %>' CssClass="text-danger small" ToolTip="Remove">
                                                <i class="fas fa-times"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="pos-search-empty" style="min-height: 180px;">
                                        <i class="fas fa-shopping-cart fa-2x mb-2" style="opacity: 0.35;"></i>
                                        <div class="small">Cart is empty</div>
                                    </div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>

                    <!-- CHECKOUT FOOTER -->
                    <div class="border-top pt-3 mt-2">
                        <div class="d-flex justify-content-between align-items-center small text-muted mb-2">
                            <span>Bill Date:</span>
                            <strong class="text-dark"><asp:Label ID="lblSummaryBillDate" runat="server"></asp:Label></strong>
                        </div>

                        <div id="pnlCashCalculation" runat="server" visible="false" class="row mb-2 p-2 bg-light rounded border mx-0">
                            <div class="col-6 pl-0">
                                <label class="pos-kpi-label mb-1">Cash Received</label>
                                <asp:TextBox ID="txtCashReceived" runat="server" CssClass="form-control form-control-sm text-right font-weight-bold" placeholder="0.00" onkeyup="calcChange();"></asp:TextBox>
                            </div>
                            <div class="col-6 pr-0">
                                <label class="pos-kpi-label mb-1">Change Due</label>
                                <asp:TextBox ID="txtChangeReturned" runat="server" CssClass="form-control form-control-sm text-right font-weight-bold bg-white text-danger" ReadOnly="true" Text="0.00"></asp:TextBox>
                            </div>
                        </div>

                        <div id="pnlSharedCheckoutSummary" runat="server" visible="false" class="alert alert-info py-2 px-3 small mb-2">
                            <i class="fas fa-users mr-1"></i> <asp:Label ID="lblSharedCheckoutNote" runat="server"></asp:Label>
                        </div>

                        <asp:LinkButton ID="btnProcessSale" runat="server" CssClass="btn btn-primary btn-block w-100 font-weight-bold py-2 shadow-sm" OnClick="btnProcessSale_Click">
                            <i class="fas fa-check-circle mr-1"></i> Complete Sale &amp; View Bill
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL: TODAY'S SALES & REPRINT / REVERSE -->
    <div id="pnlTodaySalesModal" runat="server" visible="false" class="no-print pos-clean-wrap">
        <div class="modal-backdrop fade show" style="background-color: rgba(0,0,0,0.5);"></div>
        <div class="modal d-block" tabindex="-1" style="overflow-y: auto;">
            <div class="modal-dialog modal-xl modal-dialog-centered">
                <div class="modal-content shadow border-0">
                    <div class="modal-header bg-dark text-white py-2">
                        <h6 class="modal-title font-weight-bold mb-0"><i class="fas fa-history mr-2"></i>Today's Sales at this Station</h6>
                        <div>
                            <asp:LinkButton ID="btnRefreshTodaySales" runat="server" CssClass="btn btn-outline-light btn-sm py-0 mr-2" OnClick="btnRefreshTodaySales_Click" CausesValidation="false">
                                <i class="fas fa-sync-alt mr-1"></i>Refresh
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnCloseTodaySalesX" runat="server" CssClass="close text-white" OnClick="btnCloseTodaySales_Click" CausesValidation="false"><span aria-hidden="true">&times;</span></asp:LinkButton>
                        </div>
                    </div>
                    <div class="modal-body p-0 table-responsive" style="max-height: 65vh; overflow-y: auto;">
                        <asp:Label ID="lblTodaySalesModalAlert" runat="server" CssClass="d-block px-3 pt-2"></asp:Label>
                        <asp:GridView ID="gvTodaySales" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0" style="font-size: 0.84rem;"
                            DataKeyNames="SaleID" OnRowCommand="gvTodaySales_RowCommand" OnRowDataBound="gvTodaySales_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" ItemStyle-CssClass="text-nowrap" />
                                <asp:BoundField DataField="SaleDate" HeaderText="Bill Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                <asp:TemplateField HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate><%# GetCustomerTypeBadge(Eval("CustomerType").ToString()) %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-nowrap" />
                                <asp:BoundField DataField="OperatorLoginID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate><%# Convert.ToBoolean(Eval("IsCancelled")) ? "<span class='badge badge-danger'>Voided</span>" : "<span class='badge badge-success'>Active</span>" %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bill" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnViewBillSale" runat="server" CommandName="ViewBill" CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-outline-secondary btn-sm py-0 px-2 mr-1" CausesValidation="false">
                                            <i class="fas fa-receipt mr-1"></i>View
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnReprintSale" runat="server" CommandName="ReprintSale" CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-outline-primary btn-sm py-0 px-2" CausesValidation="false">
                                            <i class="fas fa-print mr-1"></i>Print
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Void" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnCancelSale" runat="server" CommandName="VoidSale" CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-outline-danger btn-sm py-0 px-2 font-weight-bold" CausesValidation="false">
                                            <i class="fas fa-ban mr-1"></i>Void
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="text-center py-4 text-muted">No sales recorded yet today at this station.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                    <div class="modal-footer bg-light d-flex justify-content-end align-items-center py-2">
                        <asp:Button ID="btnCloseTodaySales" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseTodaySales_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL: PREVIOUS SALES HISTORY & SEARCH -->
    <div id="pnlPreviousSalesModal" runat="server" visible="false" class="no-print pos-clean-wrap">
        <div class="modal-backdrop fade show" style="background-color: rgba(0,0,0,0.5);"></div>
        <div class="modal d-block" tabindex="-1" style="overflow-y: auto;">
            <div class="modal-dialog modal-xl modal-dialog-centered">
                <div class="modal-content shadow border-0">
                    <div class="modal-header bg-primary text-white py-2">
                        <h6 class="modal-title font-weight-bold mb-0"><i class="fas fa-calendar-alt mr-2"></i>Previous Sales History at this Station</h6>
                        <asp:LinkButton ID="btnClosePreviousSalesX" runat="server" CssClass="close text-white" OnClick="btnClosePreviousSales_Click" CausesValidation="false" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                    </div>
                    <div class="modal-body p-0">
                        <asp:Panel ID="pnlPreviousSalesFilter" runat="server" DefaultButton="btnSearchPreviousSales" CssClass="bg-light border-bottom p-3">
                            <asp:Label ID="lblPrevSalesModalAlert" runat="server" CssClass="d-block"></asp:Label>
                            <div class="row no-gutters align-items-end">
                                <div class="col-md-2 pr-md-2 mb-2 mb-md-0">
                                    <label class="pos-kpi-label mb-1" for="<%= txtPrevFromDate.ClientID %>">From Date</label>
                                    <asp:TextBox ID="txtPrevFromDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
                                </div>
                                <div class="col-md-2 pr-md-2 mb-2 mb-md-0">
                                    <label class="pos-kpi-label mb-1" for="<%= txtPrevToDate.ClientID %>">To Date</label>
                                    <asp:TextBox ID="txtPrevToDate" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
                                </div>
                                <div class="col-md-5 pr-md-2 mb-2 mb-md-0">
                                    <label class="pos-kpi-label mb-1" for="<%= txtPrevPersonSearch.ClientID %>">Person (Optional: Official No, Name, or NIC)</label>
                                    <div class="input-group input-group-sm">
                                        <asp:TextBox ID="txtPrevPersonSearch" runat="server" CssClass="form-control" placeholder="Leave blank for all, or type Official No / Name / NIC..." />
                                        <div class="input-group-append">
                                            <asp:LinkButton ID="btnFindPrevPerson" runat="server" CssClass="btn btn-outline-primary font-weight-bold" OnClick="btnFindPrevPerson_Click" CausesValidation="false" ToolTip="Lookup & select matching person">
                                                <i class="fas fa-user-check mr-1"></i>Select
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3 d-flex">
                                    <asp:LinkButton ID="btnSearchPreviousSales" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold flex-grow-1 mr-1" OnClick="btnSearchPreviousSales_Click" CausesValidation="false">
                                        <i class="fas fa-search mr-1"></i>Search
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnResetPreviousSales" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnResetPreviousSales_Click" CausesValidation="false" ToolTip="Clear filters & show latest">
                                        Reset
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div id="divPrevPersonSelectRow" runat="server" visible="false" class="mt-2 pt-2 border-top d-flex flex-wrap align-items-center">
                                <span class="small font-weight-bold text-secondary mr-2">Select Person:</span>
                                <asp:DropDownList ID="ddlPrevPersonResults" runat="server" CssClass="form-control form-control-sm mr-2" style="max-width: 420px;" AutoPostBack="true" OnSelectedIndexChanged="ddlPrevPersonResults_SelectedIndexChanged" />
                                <asp:LinkButton ID="btnClearPrevPerson" runat="server" CssClass="btn btn-sm btn-link text-danger py-0" OnClick="btnClearPrevPerson_Click" CausesValidation="false">
                                    <i class="fas fa-times mr-1"></i>Clear Person
                                </asp:LinkButton>
                            </div>

                            <div class="d-flex flex-wrap justify-content-between align-items-center mt-2 small text-muted">
                                <span><asp:Label ID="lblPrevSalesSummary" runat="server" Text="Showing latest transactions"></asp:Label></span>
                                <strong>Active Total: <span class="text-primary">Rs. <asp:Label ID="lblPrevSalesTotal" runat="server" Text="0.00"></asp:Label></span></strong>
                            </div>
                        </asp:Panel>

                        <div class="table-responsive" style="max-height: 55vh; overflow-y: auto;">
                            <asp:GridView ID="gvPreviousSales" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped table-hover mb-0" style="font-size: 0.84rem;"
                                DataKeyNames="SaleID" OnRowCommand="gvPreviousSales_RowCommand" OnRowDataBound="gvTodaySales_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="ReceiptNo" HeaderText="Receipt No" HeaderStyle-CssClass="bg-light font-weight-bold text-primary" ItemStyle-CssClass="text-nowrap" />
                                    <asp:BoundField DataField="SaleDate" HeaderText="Bill Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                    <asp:TemplateField HeaderText="Type" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate><%# GetCustomerTypeBadge(Eval("CustomerType").ToString()) %></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Official No" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" HeaderStyle-CssClass="bg-light" HtmlEncode="true" />
                                    <asp:BoundField DataField="TotalAmount" HeaderText="Amount (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-nowrap" />
                                    <asp:BoundField DataField="OperatorLoginID" HeaderText="Operator" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap" HtmlEncode="true" />
                                    <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate><%# Convert.ToBoolean(Eval("IsCancelled")) ? "<span class='badge badge-danger'>Voided</span>" : "<span class='badge badge-success'>Active</span>" %></ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Bill" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnPrevViewBillSale" runat="server" CommandName="ViewBill" CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-outline-secondary btn-sm py-0 px-2 mr-1" CausesValidation="false">
                                                <i class="fas fa-receipt mr-1"></i>View
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnPrevReprintSale" runat="server" CommandName="ReprintSale" CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-outline-primary btn-sm py-0 px-2" CausesValidation="false">
                                                <i class="fas fa-print mr-1"></i>Print
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Void" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnPrevCancelSale" runat="server" CommandName="VoidSale" CommandArgument='<%# Eval("SaleID") %>' CssClass="btn btn-outline-danger btn-sm py-0 px-2 font-weight-bold" CausesValidation="false">
                                                <i class="fas fa-ban mr-1"></i>Void
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-4 text-muted">No sales transactions found matching your criteria.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="modal-footer bg-light d-flex justify-content-end align-items-center py-2">
                        <asp:Button ID="btnClosePreviousSales" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnClosePreviousSales_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL: VOID TRANSACTION PASSWORD VERIFICATION -->
    <div id="pnlVoidConfirmModal" runat="server" visible="false" class="no-print pos-clean-wrap">
        <asp:HiddenField ID="hfVoidSaleId" runat="server" Value="0" />
        <asp:HiddenField ID="hfVoidSourceModal" runat="server" Value="Today" />
        <div class="modal-backdrop fade show" style="background-color: rgba(0,0,0,0.65); z-index: 1060;"></div>
        <div class="modal d-block" tabindex="-1" style="overflow-y: auto; z-index: 1065;">
            <div class="modal-dialog modal-dialog-centered">
                <asp:Panel ID="pnlVoidConfirmForm" runat="server" DefaultButton="btnConfirmVoidSale" CssClass="modal-content shadow border-danger">
                    <div class="modal-header bg-danger text-white py-2">
                        <h6 class="modal-title font-weight-bold mb-0"><i class="fas fa-ban mr-2"></i>Void Transaction &mdash; Verify Password</h6>
                        <asp:LinkButton ID="btnCloseVoidModalX" runat="server" CssClass="close text-white" OnClick="btnCloseVoidModal_Click" CausesValidation="false" aria-label="Close"><span aria-hidden="true">&times;</span></asp:LinkButton>
                    </div>
                    <div class="modal-body p-3">
                        <asp:Label ID="lblVoidModalAlert" runat="server" CssClass="d-block"></asp:Label>

                        <div class="bg-light border rounded p-2 mb-3 small">
                            <div class="d-flex justify-content-between mb-1">
                                <span class="text-muted">Receipt No:</span>
                                <strong class="text-primary"><asp:Label ID="lblVoidReceiptNo" runat="server"></asp:Label></strong>
                            </div>
                            <div class="d-flex justify-content-between mb-1">
                                <span class="text-muted">Bill Date:</span>
                                <strong><asp:Label ID="lblVoidBillDate" runat="server"></asp:Label></strong>
                            </div>
                            <div class="d-flex justify-content-between mb-1">
                                <span class="text-muted">Customer:</span>
                                <strong><asp:Label ID="lblVoidCustomer" runat="server"></asp:Label></strong>
                            </div>
                            <div class="d-flex justify-content-between">
                                <span class="text-muted">Total Amount:</span>
                                <strong class="text-danger">Rs. <asp:Label ID="lblVoidAmount" runat="server"></asp:Label></strong>
                            </div>
                        </div>

                        <div class="mb-3">
                            <label class="pos-kpi-label mb-1" for="<%= txtVoidReason.ClientID %>">Void Reason <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtVoidReason" runat="server" CssClass="form-control form-control-sm" MaxLength="300" placeholder="e.g. Wrong item / duplicate bill / customer cancelled" />
                        </div>

                        <div class="mb-1">
                            <label class="pos-kpi-label mb-1" for="<%= txtVoidPassword.ClientID %>">
                                Logged-in User Password <span class="text-danger">*</span>
                                <span class="text-muted font-weight-normal text-lowercase ml-1">(<asp:Label ID="lblVoidUserLogin" runat="server"></asp:Label>)</span>
                            </label>
                            <asp:TextBox ID="txtVoidPassword" runat="server" TextMode="Password" CssClass="form-control form-control-sm" placeholder="Enter your account password to confirm void" autocomplete="current-password" />
                        </div>
                    </div>
                    <div class="modal-footer bg-light py-2">
                        <asp:LinkButton ID="btnConfirmVoidSale" runat="server" CssClass="btn btn-danger btn-sm font-weight-bold" OnClick="btnConfirmVoidSale_Click" CausesValidation="false">
                            <i class="fas fa-ban mr-1"></i>Confirm Void Transaction
                        </asp:LinkButton>
                        <asp:Button ID="btnCloseVoidModal" runat="server" Text="Cancel" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseVoidModal_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>

    <!-- MODAL: PRINTER & BILL DATE SETTINGS -->
    <div id="pnlPosSettingsModal" runat="server" visible="false" class="no-print pos-clean-wrap">
        <div class="modal-backdrop fade show" style="background-color: rgba(0,0,0,0.5);"></div>
        <div class="modal d-block" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content shadow border-0">
                    <div class="modal-header bg-light py-2">
                        <h6 class="modal-title font-weight-bold mb-0"><i class="fas fa-sliders-h mr-2 text-primary"></i>POS Printer &amp; Bill Date Settings</h6>
                        <asp:LinkButton ID="btnClosePosSettingsX" runat="server" CssClass="close" OnClick="btnClosePosSettings_Click" CausesValidation="false"><span aria-hidden="true">&times;</span></asp:LinkButton>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="pos-kpi-label mb-1">Bill / Transaction Date</label>
                            <asp:TextBox ID="txtBillDate" runat="server" TextMode="Date" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtBillDate_TextChanged"></asp:TextBox>
                            <small class="text-muted">Default is today; change only for delayed/backdated billing.</small>
                        </div>
                        <div class="mb-3">
                            <label class="pos-kpi-label mb-1">Thermal Receipt Printer</label>
                            <asp:DropDownList ID="ddlPosPrinters" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPosPrinters_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <div class="mb-1">
                            <label class="pos-kpi-label mb-1">Thermal Paper Roll Size</label>
                            <asp:DropDownList ID="ddlThermalPaperSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlThermalPaperSize_SelectedIndexChanged" CssClass="form-control">
                                <asp:ListItem Value="80mm" Selected="True">80mm Roll</asp:ListItem>
                                <asp:ListItem Value="58mm">58mm Roll</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="modal-footer bg-light py-2">
                        <asp:Button ID="btnClosePosSettings" runat="server" Text="Done" CssClass="btn btn-primary btn-sm" OnClick="btnClosePosSettings_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL: SELECT SPECIFIC STOCK LOT / FIFO -->
    <div id="pnlSelectLotModal" runat="server" visible="false" class="no-print pos-clean-wrap">
        <asp:HiddenField ID="hfLotModalItemId" runat="server" Value="0" />
        <div class="modal-backdrop fade show" style="background-color: rgba(0,0,0,0.5);"></div>
        <div class="modal d-block" tabindex="-1" style="overflow-y: auto;">
            <div class="modal-dialog modal-lg modal-dialog-centered">
                <div class="modal-content shadow border-primary">
                    <div class="modal-header bg-primary text-white py-2">
                        <h6 class="modal-title font-weight-bold mb-0">
                            <i class="fas fa-layer-group mr-2"></i>Select Stock Lot &mdash; <asp:Label ID="lblLotModalItemName" runat="server"></asp:Label>
                        </h6>
                        <asp:LinkButton ID="btnCloseSelectLotModalX" runat="server" CssClass="close text-white" OnClick="btnCloseSelectLotModal_Click" CausesValidation="false" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </asp:LinkButton>
                    </div>
                    <div class="modal-body p-3" style="max-height: 75vh; overflow-y: auto;">
                        <asp:Label ID="lblLotModalNotice" runat="server" CssClass="d-block"></asp:Label>

                        <div class="d-flex flex-wrap justify-content-between align-items-center bg-light border rounded p-2 mb-3">
                            <div class="d-flex align-items-center mb-1 mb-sm-0">
                                <label class="small font-weight-bold text-secondary mb-0 mr-2" for="<%= txtLotModalQty.ClientID %>">Quantity (<asp:Label ID="lblLotModalServingUnit" runat="server"></asp:Label>):</label>
                                <asp:TextBox ID="txtLotModalQty" runat="server" Text="1" CssClass="form-control form-control-sm text-center font-weight-bold text-primary" style="width: 85px;" />
                            </div>
                            <asp:LinkButton ID="btnAddAutoFifoFromModal" runat="server" CssClass="btn btn-sm btn-primary font-weight-bold" OnClick="btnAddAutoFifoFromModal_Click" CausesValidation="false">
                                <i class="fas fa-sort-amount-down mr-1"></i>Sell by Auto FIFO
                            </asp:LinkButton>
                        </div>

                        <div class="small text-muted mb-2">
                            Active lots are ordered oldest first (<strong>FIFO</strong>). Click <strong>Sell from Lot</strong> on any row to use that lot's price instead of FIFO.
                        </div>

                        <div class="table-responsive border rounded">
                            <asp:GridView ID="gvItemLots" runat="server" AutoGenerateColumns="false" DataKeyNames="BatchID"
                                CssClass="table table-sm table-striped table-hover mb-0" OnRowCommand="gvItemLots_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Lot / Oncharge Ref" HeaderStyle-CssClass="bg-light font-weight-bold">
                                        <ItemTemplate>
                                            <div class="font-weight-bold text-dark">
                                                Lot #<%# Eval("BatchID") %>
                                                <%# Container.DataItemIndex == 0 ? "<span class='badge badge-success ml-1'>FIFO 1st</span>" : "" %>
                                            </div>
                                            <small class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("SourceReference"))) %></small>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ReceivedDate" HeaderText="Received" DataFormatString="{0:yyyy-MM-dd HH:mm}" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap small align-middle" />
                                    <asp:TemplateField HeaderText="Available" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap align-middle">
                                        <ItemTemplate>
                                            <strong class='<%# Convert.ToDecimal(Eval("AvailableForCart")) > 0 ? "text-success" : "text-danger" %>'>
                                                <%# string.Format("{0:0.##}", Eval("AvailableForCart")) %>
                                            </strong>
                                            <%# Convert.ToDecimal(Eval("InCartQty")) > 0 ? "<div class='small text-muted'>In cart: " + string.Format("{0:0.##}", Eval("InCartQty")) + "</div>" : "" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SellingPricePerSalesUnit" HeaderText="Selling Price (Rs.)" DataFormatString="{0:N2}" HeaderStyle-CssClass="bg-light text-right" ItemStyle-CssClass="text-right font-weight-bold text-primary text-nowrap align-middle" />
                                    <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="bg-light text-center" ItemStyle-CssClass="text-center text-nowrap align-middle">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnPickThisLot" runat="server" CommandName="SelectLot" CommandArgument='<%# Eval("BatchID") %>'
                                                Enabled='<%# Convert.ToDecimal(Eval("AvailableForCart")) > 0 %>'
                                                CssClass='<%# Convert.ToDecimal(Eval("AvailableForCart")) > 0 ? "btn btn-sm btn-success font-weight-bold py-1 px-2" : "btn btn-sm btn-outline-secondary disabled py-1 px-2" %>'
                                                CausesValidation="false">
                                                <i class="fas fa-check mr-1"></i>Sell from Lot
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="text-center py-3 text-muted">No active stock lots available for this item.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="modal-footer bg-light py-2">
                        <asp:Button ID="btnCloseSelectLotModal" runat="server" Text="Cancel" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseSelectLotModal_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL: CUSTOMER BILL PREVIEW & PRINT -->
    <div id="pnlPosBillModal" runat="server" visible="false" class="no-print pos-clean-wrap">
        <asp:HiddenField ID="hfActiveBillSaleId" runat="server" Value="0" />
        <asp:HiddenField ID="hfActiveBillIsReprint" runat="server" Value="0" />
        <div class="modal-backdrop fade show" style="background-color: rgba(0,0,0,0.55);"></div>
        <div class="modal d-block" tabindex="-1" style="overflow-y: auto;">
            <div class="modal-dialog modal-dialog-centered" style="max-width: 390px;">
                <div class="modal-content shadow border-primary">
                    <div class="modal-header bg-primary text-white py-2">
                        <h6 class="modal-title font-weight-bold mb-0">
                            <i class="fas fa-receipt mr-2"></i> Bill Preview (<asp:Label ID="lblBillPaperBadge" runat="server" Text="80mm"></asp:Label>)
                        </h6>
                        <asp:LinkButton ID="btnCloseBillModalX" runat="server" CssClass="close text-white" OnClick="btnCloseBillModal_Click" CausesValidation="false" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </asp:LinkButton>
                    </div>
                    <div class="modal-body p-3" style="max-height: 76vh; overflow-y: auto; background: #e2e8f0;">
                        <asp:Label ID="lblBillModalNotice" runat="server" Visible="false" CssClass="d-block mb-2"></asp:Label>
                        <div id="posBillPrintArea" runat="server" clientidmode="Static" class="pos-receipt-paper roll-80">
                            <div class="text-center">
                                <div class="font-weight-bold" style="font-size: 13px; letter-spacing: 0.3px;">SRI LANKA COAST GUARD</div>
                                <div class="font-weight-bold text-uppercase" style="font-size: 11.5px;"><asp:Label ID="lblBillBarTitle" runat="server"></asp:Label></div>
                                <div style="font-size: 10.5px;">STATION: <asp:Label ID="lblBillStation" runat="server"></asp:Label></div>
                                <div id="divBillReprintWatermark" runat="server" visible="false" class="font-weight-bold mt-1" style="font-size: 10px;">
                                    *** REPRINT / DUPLICATE ***
                                </div>
                            </div>

                            <div class="pos-receipt-dashed"></div>

                            <div>
                                <div class="pos-receipt-meta-row">
                                    <span>Receipt No:</span>
                                    <strong><asp:Label ID="lblBillReceiptNo" runat="server"></asp:Label></strong>
                                </div>
                                <div class="pos-receipt-meta-row">
                                    <span>Bill Date:</span>
                                    <strong><asp:Label ID="lblBillDateTime" runat="server"></asp:Label></strong>
                                </div>
                                <div class="pos-receipt-meta-row">
                                    <span>Sale Type:</span>
                                    <strong><asp:Label ID="lblBillCustomerType" runat="server"></asp:Label></strong>
                                </div>
                                <div class="pos-receipt-meta-row" id="divBillOfficialRow" runat="server" visible="false">
                                    <span>Official No:</span>
                                    <strong><asp:Label ID="lblBillCustomerOfficialNo" runat="server"></asp:Label></strong>
                                </div>
                                <div class="pos-receipt-meta-row">
                                    <span>Customer:</span>
                                    <strong><asp:Label ID="lblBillCustomerName" runat="server"></asp:Label></strong>
                                </div>
                            </div>

                            <div class="pos-receipt-dashed"></div>

                            <asp:GridView ID="gvBillItems" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="pos-receipt-table">
                                <Columns>
                                    <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                        <ItemTemplate>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %><%# string.IsNullOrEmpty(Convert.ToString(Eval("ServingUnit"))) ? "" : " (" + Server.HtmlEncode(Convert.ToString(Eval("ServingUnit"))) + ")" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Quantity" HeaderText="Qty" DataFormatString="{0:0.##}" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center text-nowrap" />
                                    <asp:BoundField DataField="UnitPrice" HeaderText="Rate" DataFormatString="{0:N2}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right text-nowrap" />
                                    <asp:BoundField DataField="SubTotal" HeaderText="Amount" DataFormatString="{0:N2}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold text-nowrap" />
                                </Columns>
                            </asp:GridView>

                            <div class="pos-receipt-dashed"></div>

                            <div class="d-flex justify-content-between align-items-center font-weight-bold" style="font-size: 13px; margin: 4px 0;">
                                <span>TOTAL AMOUNT:</span>
                                <span style="font-size: 14px;">Rs. <asp:Label ID="lblBillTotal" runat="server"></asp:Label></span>
                            </div>
                            <div id="pnlBillCashRow" runat="server" visible="false" style="font-size: 11px;">
                                <div class="d-flex justify-content-between">
                                    <span>Cash Tendered:</span>
                                    <span>Rs. <asp:Label ID="lblBillCashReceived" runat="server"></asp:Label></span>
                                </div>
                                <div class="d-flex justify-content-between">
                                    <span>Change Returned:</span>
                                    <span>Rs. <asp:Label ID="lblBillChangeReturned" runat="server"></asp:Label></span>
                                </div>
                            </div>

                            <div id="pnlBillSharedSplit" runat="server" visible="false" style="font-size: 10.5px; margin-top: 6px;">
                                <div class="pos-receipt-dashed"></div>
                                <div class="font-weight-bold mb-1">
                                    <asp:Label ID="lblBillSharedHeader" runat="server"></asp:Label>
                                </div>
                                <asp:GridView ID="gvBillSharedMembers" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="pos-receipt-table">
                                    <Columns>
                                        <asp:BoundField DataField="MemberOrder" HeaderText="#" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                        <asp:BoundField DataField="CustomerOfficialNo" HeaderText="Off No" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left text-nowrap" />
                                        <asp:BoundField DataField="CustomerName" HeaderText="Member" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                        <asp:BoundField DataField="ShareAmount" HeaderText="Share" DataFormatString="{0:N2}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right font-weight-bold text-nowrap" />
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="pos-receipt-dashed"></div>

                            <div style="font-size: 10px; margin-top: 18px;">
                                <div style="border-top: 1px dashed #111111; width: 145px; margin-bottom: 2px;"></div>
                                <div>Member / Customer Signature</div>
                                <div style="margin-top: 6px;">Issued By: <asp:Label ID="lblBillOperator" runat="server"></asp:Label></div>
                                <div class="text-center font-weight-bold" style="margin-top: 8px; font-size: 11px;">*** THANK YOU ***</div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer bg-light d-flex justify-content-between align-items-center py-2">
                        <button type="button" class="btn btn-outline-secondary btn-sm font-weight-bold" onclick="printPosBillArea();">
                            <i class="fas fa-desktop mr-1"></i> Browser Print
                        </button>
                        <div>
                            <asp:LinkButton ID="btnPrintBillThermal" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold mr-1" OnClick="btnPrintBillThermal_Click" CausesValidation="false">
                                <i class="fas fa-print mr-1"></i> Print Bill
                            </asp:LinkButton>
                            <asp:Button ID="btnCloseBillModal" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="btnCloseBillModal_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        var posActiveIndex = 0;

        function getVisiblePosRows() {
            var list = document.getElementById('posSearchResults');
            if (!list || list.style.display === 'none') return [];
            var all = list.querySelectorAll('.pos-product-row');
            var visible = [];
            for (var i = 0; i < all.length; i++) {
                if (all[i].style.display !== 'none') visible.push(all[i]);
            }
            return visible;
        }

        function setActivePosRowIndex(idx, scrollIntoView) {
            var list = document.getElementById('posSearchResults');
            if (!list) return null;
            var all = list.querySelectorAll('.pos-product-row');
            for (var i = 0; i < all.length; i++) {
                all[i].classList.remove('active-row');
            }

            var visible = getVisiblePosRows();
            if (visible.length === 0) {
                posActiveIndex = -1;
                return null;
            }

            if (idx < 0) idx = 0;
            if (idx >= visible.length) idx = visible.length - 1;
            posActiveIndex = idx;

            var row = visible[idx];
            row.classList.add('active-row');
            if (scrollIntoView && typeof row.scrollIntoView === 'function') {
                row.scrollIntoView({ block: 'nearest' });
            }
            return row;
        }

        function setActivePosRowElement(rowEl) {
            if (!rowEl) return;
            var visible = getVisiblePosRows();
            for (var i = 0; i < visible.length; i++) {
                if (visible[i] === rowEl) {
                    setActivePosRowIndex(i, false);
                    return;
                }
            }
        }

        function moveActivePosRow(delta, focusQty) {
            var visible = getVisiblePosRows();
            if (visible.length === 0) return;

            var nextIdx = posActiveIndex + delta;
            if (focusQty) {
                while (nextIdx >= 0 && nextIdx < visible.length) {
                    var candQty = visible[nextIdx].querySelector('.pos-row-qty');
                    if (candQty && !candQty.disabled) break;
                    nextIdx += delta;
                }
                if (nextIdx < 0) {
                    jumpToProductSearch();
                    return;
                }
                if (nextIdx >= visible.length) return;
            } else {
                if (nextIdx < 0) nextIdx = 0;
                if (nextIdx >= visible.length) nextIdx = visible.length - 1;
            }

            var row = setActivePosRowIndex(nextIdx, true);
            if (focusQty && row) {
                var qtyInput = row.querySelector('.pos-row-qty');
                if (qtyInput && !qtyInput.disabled) {
                    qtyInput.focus();
                    if (typeof qtyInput.select === 'function') qtyInput.select();
                }
            }
        }

        function filterPosItems(e) {
            if (e && (e.key === 'ArrowDown' || e.key === 'ArrowUp' || e.key === 'Enter' || e.key === 'Escape')) {
                return;
            }

            var input = document.getElementById('<%= txtPosItemSearch.ClientID %>');
            var empty = document.getElementById('posSearchEmpty');
            var list = document.getElementById('posSearchResults');
            if (!input || !empty || !list) return;

            var q = (input.value || '').trim().toLowerCase();
            var ddl = document.getElementById('<%= ddlCategory.ClientID %>');
            var catSelected = ddl && ddl.value !== '0';

            if (q.length === 0 && !catSelected) {
                list.style.display = 'none';
                empty.style.display = 'flex';
                posActiveIndex = -1;
                return;
            }

            var rows = list.querySelectorAll('.pos-product-row');
            var shown = 0;
            for (var i = 0; i < rows.length; i++) {
                var hay = rows[i].getAttribute('data-search') || '';
                var match = q.length === 0 || hay.indexOf(q) >= 0;
                rows[i].style.display = match ? 'flex' : 'none';
                if (match) shown++;
            }

            empty.style.display = shown === 0 ? 'flex' : 'none';
            list.style.display = shown > 0 ? 'block' : 'none';
            if (shown > 0) {
                setActivePosRowIndex(0, false);
            } else {
                posActiveIndex = -1;
            }
        }

        function clearPosSearch() {
            var input = document.getElementById('<%= txtPosItemSearch.ClientID %>');
            if (input) { input.value = ''; input.focus(); }
            filterPosItems();
        }

        function calcChange() {
            var grandEl = document.getElementById('<%= lblCartGrandTotal.ClientID %>');
            var cashEl = document.getElementById('<%= txtCashReceived.ClientID %>');
            var chgEl = document.getElementById('<%= txtChangeReturned.ClientID %>');
            if (!grandEl || !cashEl || !chgEl) return;
            var grandTotal = parseFloat(grandEl.innerText.replace(/,/g, '')) || 0;
            var cashReceived = parseFloat(cashEl.value) || 0;
            var change = cashReceived - grandTotal;
            if (change < 0) change = 0;
            chgEl.value = change.toFixed(2);
        }

        function printPosBillArea() {
            var area = document.getElementById('posBillPrintArea');
            if (!area) return;

            var rollDdl = document.getElementById('<%= ddlThermalPaperSize.ClientID %>');
            var is58 = rollDdl && rollDdl.value === '58mm';
            var pageWidth = is58 ? '58mm' : '80mm';
            var bodyWidth = is58 ? '48mm' : '72mm';
            var fontSize = is58 ? '10px' : '11px';

            var iframe = document.getElementById('posBillPrintFrame');
            if (!iframe) {
                iframe = document.createElement('iframe');
                iframe.id = 'posBillPrintFrame';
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
            doc.write('<!DOCTYPE html><html><head><title>POS Bill Receipt</title>');
            doc.write('<style>');
            doc.write('@page { size: ' + pageWidth + ' auto; margin: 2mm; }');
            doc.write('html, body { margin: 0 auto; padding: 0; width: ' + bodyWidth + '; font-family: Arial, Helvetica, sans-serif; color: #000; font-size: ' + fontSize + '; line-height: 1.3; }');
            doc.write('.text-center { text-align: center; } .text-right { text-align: right; } .text-left { text-align: left; } .text-uppercase { text-transform: uppercase; }');
            doc.write('.font-weight-bold, strong { font-weight: 700; } .text-nowrap { white-space: nowrap; }');
            doc.write('.pos-receipt-dashed { border-top: 1px dashed #000; margin: 5px 0; }');
            doc.write('.pos-receipt-meta-row { display: flex; justify-content: space-between; gap: 4px; font-size: 10.5px; margin-bottom: 1.5px; }');
            doc.write('.pos-receipt-meta-row strong { text-align: right; }');
            doc.write('.d-flex { display: flex; justify-content: space-between; align-items: center; }');
            doc.write('table.pos-receipt-table { width: 100%; border-collapse: collapse; margin: 3px 0; font-size: 10.5px; }');
            doc.write('table.pos-receipt-table th { border-bottom: 1px dashed #000; padding: 2px 1px 3px 1px; font-weight: 700; }');
            doc.write('table.pos-receipt-table td { padding: 3px 1px; vertical-align: top; }');
            doc.write('</style></head><body>');
            doc.write(area.innerHTML);
            doc.write('</body></html>');
            doc.close();

            setTimeout(function () {
                iframe.contentWindow.focus();
                iframe.contentWindow.print();
            }, 150);
        }

        function jumpToProductSearch() {
            var el = document.getElementById('<%= txtPosItemSearch.ClientID %>');
            if (el && !el.disabled) {
                el.focus();
                if (typeof el.select === 'function') el.select();
            }
        }

        var _sharedSelectKeyNav = false;

        function isSharedBillModeActive() {
            var rbl = document.getElementById('<%= rblCustomerType.ClientID %>');
            if (!rbl) return false;
            var checked = rbl.querySelector('input[type="radio"]:checked');
            return !!(checked && checked.value === 'SharedBill');
        }

        function handleCustomerSelectChange(ddl) {
            if (!isSharedBillModeActive()) {
                return true;
            }
            if (_sharedSelectKeyNav) {
                _sharedSelectKeyNav = false;
                return false;
            }
            if (ddl && ddl.value) {
                var addBtn = document.getElementById('<%= btnAddFromDropdown.ClientID %>');
                if (addBtn) {
                    addBtn.click();
                }
            }
            return false;
        }

        function handleCustomerSelectKey(e) {
            if (!e) return true;
            if (isSharedBillModeActive()) {
                if (e.key === 'ArrowDown' || e.key === 'ArrowUp' || e.key === 'ArrowLeft' || e.key === 'ArrowRight') {
                    _sharedSelectKeyNav = true;
                    return true;
                }
                if (e.key === 'Enter') {
                    e.preventDefault();
                    _sharedSelectKeyNav = false;
                    var ddl = document.getElementById('<%= ddlCustomerResults.ClientID %>');
                    if (ddl && ddl.value) {
                        var addBtn = document.getElementById('<%= btnAddFromDropdown.ClientID %>');
                        if (addBtn) addBtn.click();
                    }
                    return false;
                }
                _sharedSelectKeyNav = false;
                return true;
            }

            if (e.key === 'Enter') {
                e.preventDefault();
                jumpToProductSearch();
                return false;
            }
            return true;
        }

        function handleProductSearchKey(e) {
            if (!e) return true;
            if (e.key === 'Tab' && !e.shiftKey) {
                var completeBtn = document.getElementById('<%= btnProcessSale.ClientID %>');
                if (completeBtn && !completeBtn.classList.contains('disabled')) {
                    e.preventDefault();
                    completeBtn.focus();
                    return false;
                }
            }
            if (e.key === 'ArrowDown') {
                e.preventDefault();
                moveActivePosRow(1, false);
                return false;
            }
            if (e.key === 'ArrowUp') {
                e.preventDefault();
                moveActivePosRow(-1, false);
                return false;
            }
            if (e.key === 'Enter') {
                e.preventDefault();
                var visible = getVisiblePosRows();
                if (visible.length === 0) {
                    filterPosItems();
                    visible = getVisiblePosRows();
                }
                if (visible.length > 0) {
                    var targetIdx = (posActiveIndex >= 0 && posActiveIndex < visible.length) ? posActiveIndex : 0;
                    var row = setActivePosRowIndex(targetIdx, true);
                    var qtyInput = row ? row.querySelector('.pos-row-qty') : null;
                    if (qtyInput && !qtyInput.disabled) {
                        qtyInput.focus();
                        if (typeof qtyInput.select === 'function') qtyInput.select();
                    }
                }
                return false;
            }
            return true;
        }

        function handleRowQtyKey(e, inputEl) {
            if (!e) return true;
            if (e.key === 'ArrowDown') {
                e.preventDefault();
                setActivePosRowElement(inputEl ? inputEl.closest('.pos-product-row') : null);
                moveActivePosRow(1, true);
                return false;
            }
            if (e.key === 'ArrowUp') {
                e.preventDefault();
                setActivePosRowElement(inputEl ? inputEl.closest('.pos-product-row') : null);
                moveActivePosRow(-1, true);
                return false;
            }
            if (e.key === 'Escape') {
                e.preventDefault();
                jumpToProductSearch();
                return false;
            }
            if (e.key === 'Enter') {
                e.preventDefault();
                var row = inputEl ? inputEl.closest('.pos-product-row') : null;
                var btn = row ? row.querySelector('.pos-row-add-btn') : null;
                if (btn) btn.click();
                return false;
            }
            return true;
        }

        document.addEventListener('keydown', function (e) {
            if (!e) return;
            var voidModal = document.getElementById('<%= pnlVoidConfirmModal.ClientID %>');
            if (voidModal) {
                if (e.key === 'Escape') {
                    var voidCloseBtn = document.getElementById('<%= btnCloseVoidModal.ClientID %>');
                    if (voidCloseBtn) {
                        e.preventDefault();
                        voidCloseBtn.click();
                    }
                }
                return;
            }

            var prevModal = document.getElementById('<%= pnlPreviousSalesModal.ClientID %>');
            if (prevModal) {
                if (e.key === 'Escape') {
                    var prevCloseBtn = document.getElementById('<%= btnClosePreviousSales.ClientID %>');
                    if (prevCloseBtn) {
                        e.preventDefault();
                        prevCloseBtn.click();
                    }
                }
                return;
            }

            var lotModal = document.getElementById('<%= pnlSelectLotModal.ClientID %>');
            if (lotModal) {
                if (e.key === 'Escape') {
                    var lotCloseBtn = document.getElementById('<%= btnCloseSelectLotModal.ClientID %>');
                    if (lotCloseBtn) {
                        e.preventDefault();
                        lotCloseBtn.click();
                    }
                }
                return;
            }

            var modal = document.getElementById('<%= pnlPosBillModal.ClientID %>');
            if (!modal) return;

            if (e.key === 'Escape') {
                var closeBtn = document.getElementById('<%= btnCloseBillModal.ClientID %>');
                if (closeBtn) {
                    e.preventDefault();
                    closeBtn.click();
                }
                return;
            }

            if (e.key === 'Enter') {
                var active = document.activeElement;
                var closeBtn = document.getElementById('<%= btnCloseBillModal.ClientID %>');
                var closeX = document.getElementById('<%= btnCloseBillModalX.ClientID %>');
                if (active && (active === closeBtn || active === closeX || (active.tagName === 'BUTTON' && active.getAttribute('onclick') && active.getAttribute('onclick').indexOf('printPosBillArea') >= 0))) {
                    return;
                }
                var printBtn = document.getElementById('<%= btnPrintBillThermal.ClientID %>');
                if (printBtn) {
                    e.preventDefault();
                    printBtn.click();
                }
            }
        });

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', filterPosItems);
        } else {
            filterPosItems();
        }
    </script>
</asp:Content>
