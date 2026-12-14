<%@ Page Title="Register Kit Item - Kit Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Kit_Register.aspx.cs" Inherits="CG_Dashboard.Kit_Register" MaintainScrollPositionOnPostback="true" %>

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
        .kit-master-pills {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
        }
        .kit-master-pill {
            border-radius: 999px;
            font-size: 0.86rem;
            font-weight: 600;
            padding: 0.45rem 0.95rem;
            border: 1px solid #c5d4e2;
            background: #f8fbfe;
            color: #1f3b57;
            text-decoration: none !important;
        }
        .kit-master-pill:hover {
            background: #e3f0fa;
            color: #0d3b66;
        }
        .kit-master-pill.active {
            background: #0d3b66;
            border-color: #0d3b66;
            color: #ffffff !important;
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
        .kit-filter-bar .form-control-sm {
            min-height: 34px;
            border-radius: 6px;
            border: 1px solid #c5d4e2;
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
        .kit-kpi {
            border-radius: 10px;
            border: 1px solid #d9e4eb;
            background: #ffffff;
            padding: 0.9rem 1.1rem;
            box-shadow: 0 3px 10px rgba(15, 49, 73, 0.05);
            height: 100%;
        }
        .kit-kpi-label {
            font-size: 0.74rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.05em;
            color: #627d98;
        }
        .kit-kpi-val {
            font-size: 1.55rem;
            font-weight: 700;
            color: #0d3b66;
            line-height: 1.25;
            margin-top: 2px;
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
        .kit-entitlement-box {
            background: #f8fbfe;
            border: 1px solid #d5e2ec;
            border-radius: 10px;
            padding: 1rem;
        }
        .kit-check-inline {
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 8px 12px;
            border: 1px solid #d5e2ec;
            border-radius: 8px;
            background: #f8fbfe;
            height: 100%;
        }
        .kit-check-inline label {
            margin: 0 !important;
            font-weight: 600;
            font-size: 0.88rem;
            cursor: pointer;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <!-- HEADER -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <asp:Literal ID="litPageIcon" runat="server" Text="<i class='fas fa-boxes mr-2 text-warning'></i>" /><asp:Literal ID="litPageTitle" runat="server" Text="Register Kit Item" />
                </h3>
                <small class="text-muted"><asp:Literal ID="litPageSubtitle" runat="server" Text="Register uniform &amp; kit items, configure SLCGO 202 entitlement scales, size groups, and stock reorder levels" /></small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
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
                <asp:LinkButton ID="lnkTabRegister" runat="server" CssClass="nav-link active" OnClick="lnkTabRegister_Click" CausesValidation="false">
                    <i class="fas fa-tshirt mr-1"></i> Register &amp; Manage Kit Items
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="lnkTabCategories" runat="server" CssClass="nav-link" OnClick="lnkTabCategories_Click" CausesValidation="false">
                    <i class="fas fa-tags mr-1"></i> Manage Kit Categories &amp; Master Lists
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: REGISTER KIT ITEM -->
        <asp:Panel ID="pnlTabRegister" runat="server" Visible="true">
            <!-- KPI STRIP -->
            <div class="row mb-3">
                <div class="col-6 col-md-3 mb-2">
                    <div class="kit-kpi border-left border-primary" style="border-left-width: 4px !important;">
                        <div class="kit-kpi-label">Total Registered Items</div>
                        <div class="kit-kpi-val"><asp:Label ID="lblKpiTotalItems" runat="server" Text="0" /></div>
                    </div>
                </div>
                <div class="col-6 col-md-3 mb-2">
                    <div class="kit-kpi border-left border-success" style="border-left-width: 4px !important;">
                        <div class="kit-kpi-label">Active Items</div>
                        <div class="kit-kpi-val text-success"><asp:Label ID="lblKpiActiveItems" runat="server" Text="0" /></div>
                    </div>
                </div>
                <div class="col-6 col-md-3 mb-2">
                    <div class="kit-kpi border-left border-info" style="border-left-width: 4px !important;">
                        <div class="kit-kpi-label">Stitchable (Voucher Eligible)</div>
                        <div class="kit-kpi-val text-info"><asp:Label ID="lblKpiStitchableItems" runat="server" Text="0" /></div>
                    </div>
                </div>
                <div class="col-6 col-md-3 mb-2">
                    <div class="kit-kpi border-left border-warning" style="border-left-width: 4px !important;">
                        <div class="kit-kpi-label">Used Reissue Eligible</div>
                        <div class="kit-kpi-val text-warning"><asp:Label ID="lblKpiReissueItems" runat="server" Text="0" /></div>
                    </div>
                </div>
            </div>

            <!-- REGISTER / EDIT KIT ITEM CARD -->
            <div class="card kit-card shadow-sm mb-4">
                <div class="card-header d-flex justify-content-between align-items-center py-2 px-3">
                    <span class="kit-section-title">
                        <i class="fas fa-plus-circle mr-1"></i>
                        <asp:Label ID="lblFormModeTitle" runat="server" Text="Register New Kit Item" />
                    </span>
                    <asp:HiddenField ID="hdnEditKitItemId" runat="server" Value="0" />
                    <asp:Button ID="btnCancelEditTop" runat="server" Text="Reset / New Item" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnCancelEdit_Click" CausesValidation="false" Visible="false" />
                </div>
                <div class="card-body kit-form p-4">
                    <div class="row">
                        <div class="col-md-3 mb-3">
                            <label for="<%= txtItemCode.ClientID %>" class="font-weight-bold">Item Code <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtItemCode" runat="server" CssClass="form-control" MaxLength="50" placeholder="e.g. SLCG-018 or 101012" />
                        </div>
                        <div class="col-md-5 mb-3">
                            <label for="<%= txtItemName.ClientID %>" class="font-weight-bold">Item Name / Description <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control" MaxLength="200" placeholder="e.g. SHIRT S/S BEIGE" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label for="<%= ddlCategory.ClientID %>" class="font-weight-bold">Kit Category <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" />
                        </div>

                        <div class="col-md-3 mb-3">
                            <label for="<%= ddlSourceType.ClientID %>" class="font-weight-bold">Issued / Supplied By <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlSourceType" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label for="<%= ddlUnit.ClientID %>" class="font-weight-bold">Counting Unit <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlUnit" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label for="<%= ddlReplacementMode.ClientID %>" class="font-weight-bold">How Is It Replaced? <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlReplacementMode" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3 mb-3">
                            <label for="<%= ddlSizeGroup.ClientID %>" class="font-weight-bold">Size Type (if item has sizes)</label>
                            <asp:DropDownList ID="ddlSizeGroup" runat="server" CssClass="form-control" />
                        </div>

                        <div class="col-md-2 mb-3">
                            <label for="<%= txtMinimumStock.ClientID %>" class="font-weight-bold">Minimum Stock</label>
                            <asp:TextBox ID="txtMinimumStock" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
                        </div>
                        <div class="col-md-2 mb-3">
                            <label for="<%= txtReOrderLevel.ClientID %>" class="font-weight-bold">Re-Order Level</label>
                            <asp:TextBox ID="txtReOrderLevel" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
                        </div>
                        <div class="col-md-2 mb-3">
                            <label for="<%= txtMaximumStock.ClientID %>" class="font-weight-bold">Maximum Stock</label>
                            <asp:TextBox ID="txtMaximumStock" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
                        </div>
                        <div class="col-md-6 mb-3">
                            <label for="<%= txtRemarks.ClientID %>" class="font-weight-bold">Specification / Remarks</label>
                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="e.g. SLCGO 202 Annex K / Material spec / Stitching instructions" />
                        </div>
                    </div>

                    <!-- OPERATIONAL FLAGS -->
                    <div class="row mb-3">
                        <div class="col-md-3 mb-2">
                            <div class="kit-check-inline">
                                <asp:CheckBox ID="chkRequiresSize" runat="server" />
                                <label for="<%= chkRequiresSize.ClientID %>">Item Has Sizes (S/M/L, Waist, Shoe)</label>
                            </div>
                        </div>
                        <div class="col-md-3 mb-2">
                            <div class="kit-check-inline">
                                <asp:CheckBox ID="chkIsStitchable" runat="server" />
                                <label for="<%= chkIsStitchable.ClientID %>">Needs Tailoring / Kit Voucher</label>
                            </div>
                        </div>
                        <div class="col-md-3 mb-2">
                            <div class="kit-check-inline">
                                <asp:CheckBox ID="chkAllowUsedReissue" runat="server" />
                                <label for="<%= chkAllowUsedReissue.ClientID %>">Can Reissue Used Good Items</label>
                            </div>
                        </div>
                        <div class="col-md-3 mb-2">
                            <div class="kit-check-inline">
                                <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                <label for="<%= chkIsActive.ClientID %>">Active (Available for Issue)</label>
                            </div>
                        </div>
                    </div>

                    <!-- ENTITLEMENT SCALES (SLCGO 202) -->
                    <div class="kit-entitlement-box mb-3">
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <strong class="text-primary"><i class="fas fa-balance-scale mr-1"></i> Who Can Receive This Item &amp; Quantity Scale (Optional)</strong>
                            <small class="text-muted">Set how many items are issued at joining (Initial) and for replacement (Periodic or When Worn Out)</small>
                        </div>
                        <div class="row align-items-end">
                            <div class="col-md-3 mb-2">
                                <label for="<%= ddlEntPersonnelCategory.ClientID %>" class="small font-weight-bold">Staff / Personnel Group</label>
                                <asp:DropDownList ID="ddlEntPersonnelCategory" runat="server" CssClass="form-control form-control-sm" />
                            </div>
                            <div class="col-md-2 mb-2">
                                <label for="<%= ddlEntRankNote.ClientID %>" class="small font-weight-bold">Rank / Note</label>
                                <asp:DropDownList ID="ddlEntRankNote" runat="server" CssClass="form-control form-control-sm" />
                            </div>
                            <div class="col-md-1 mb-2">
                                <label for="<%= txtEntInitialQty.ClientID %>" class="small font-weight-bold">Initial</label>
                                <asp:TextBox ID="txtEntInitialQty" runat="server" CssClass="form-control form-control-sm" Text="1" />
                            </div>
                            <div class="col-md-1 mb-2">
                                <label for="<%= txtEntPeriodicQty.ClientID %>" class="small font-weight-bold">Periodic</label>
                                <asp:TextBox ID="txtEntPeriodicQty" runat="server" CssClass="form-control form-control-sm" Text="0" />
                            </div>
                            <div class="col-md-1 mb-2">
                                <label for="<%= txtEntPeriodicYears.ClientID %>" class="small font-weight-bold">Yrs</label>
                                <asp:TextBox ID="txtEntPeriodicYears" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. 1" />
                            </div>
                            <div class="col-md-2 mb-2">
                                <div class="kit-check-inline py-1 px-2">
                                    <asp:CheckBox ID="chkEntCondemnation" runat="server" />
                                    <label for="<%= chkEntCondemnation.ClientID %>" class="small">On Condemnation</label>
                                </div>
                            </div>
                            <div class="col-md-2 mb-2">
                                <asp:Button ID="btnAddEntitlement" runat="server" Text="+ Add Scale" CssClass="btn btn-sm btn-outline-primary font-weight-bold w-100" OnClick="btnAddEntitlement_Click" CausesValidation="false" />
                            </div>
                        </div>

                        <div class="table-responsive mt-2" id="divEntitlementGrid" runat="server">
                            <asp:GridView ID="gvEntitlements" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered bg-white mb-0" OnRowCommand="gvEntitlements_RowCommand" ShowHeaderWhenEmpty="false">
                                <HeaderStyle CssClass="thead-light" />
                                <Columns>
                                    <asp:BoundField DataField="PersonnelCategory" HeaderText="Staff / Personnel Group" />
                                    <asp:BoundField DataField="RankOrNote" HeaderText="Rank / Note" />
                                    <asp:BoundField DataField="InitialQty" HeaderText="Initial Qty" DataFormatString="{0:0.##}" />
                                    <asp:BoundField DataField="PeriodicQty" HeaderText="Periodic Qty" DataFormatString="{0:0.##}" />
                                    <asp:TemplateField HeaderText="Replacement Cycle">
                                        <ItemTemplate>
                                            <%# Convert.ToBoolean(Eval("IsOnCondemnation"))
                                                ? "On Condemnation"
                                                : (Eval("PeriodicYears") == null ? "-" : Eval("PeriodicYears") + " Year(s)") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="90px" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnRemoveEnt" runat="server" CommandName="RemoveEnt" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-xs btn-sm btn-outline-danger py-0" CausesValidation="false">
                                                Remove
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="d-flex flex-wrap align-items-center">
                        <asp:Button ID="btnSaveItem" runat="server" Text="Register Kit Item" CssClass="btn btn-success font-weight-bold px-4 mr-2" OnClick="btnSaveItem_Click" />
                        <asp:Button ID="btnCancelEdit" runat="server" Text="Clear Form" CssClass="btn btn-outline-secondary font-weight-bold" OnClick="btnCancelEdit_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- REGISTERED KIT ITEMS DIRECTORY -->
            <div class="card kit-card shadow-sm mb-4">
                <div class="card-header d-flex flex-wrap justify-content-between align-items-center py-2 px-3">
                    <span class="kit-section-title">
                        <i class="fas fa-list-alt mr-1"></i> Registered Kit Items Directory
                    </span>
                    <asp:Label ID="lblItemCountPill" runat="server" CssClass="kit-count-pill" Text="0 items" />
                </div>
                <div class="card-body p-3">
                    <asp:Panel ID="pnlFilterBar" runat="server" DefaultButton="btnFilterItems" CssClass="row kit-filter-bar mb-3 align-items-end">
                        <div class="col-md-4 mb-2">
                            <label for="<%= txtFilterSearch.ClientID %>" class="small font-weight-bold mb-1">Search Code / Name / Remarks</label>
                            <asp:TextBox ID="txtFilterSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Type code or item name..." />
                        </div>
                        <div class="col-md-3 mb-2">
                            <label for="<%= ddlFilterCategory.ClientID %>" class="small font-weight-bold mb-1">Category</label>
                            <asp:DropDownList ID="ddlFilterCategory" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2 mb-2">
                            <label for="<%= ddlFilterSource.ClientID %>" class="small font-weight-bold mb-1">Issued By</label>
                            <asp:DropDownList ID="ddlFilterSource" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-1 mb-2">
                            <label for="<%= ddlFilterStatus.ClientID %>" class="small font-weight-bold mb-1">Status</label>
                            <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Value="1">Active</asp:ListItem>
                                <asp:ListItem Value="0">Inactive</asp:ListItem>
                                <asp:ListItem Value="">All</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2 mb-2 d-flex">
                            <asp:Button ID="btnFilterItems" runat="server" Text="Search" CssClass="btn btn-sm btn-primary font-weight-bold mr-1 flex-fill" OnClick="btnFilterItems_Click" CausesValidation="false" />
                            <asp:Button ID="btnClearFilter" runat="server" Text="Clear" CssClass="btn btn-sm btn-outline-secondary flex-fill" OnClick="btnClearFilter_Click" CausesValidation="false" />
                        </div>
                    </asp:Panel>

                    <div class="table-responsive">
                        <asp:GridView ID="gvKitItems" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover kit-table mb-0" DataKeyNames="KitItemID" OnRowCommand="gvKitItems_RowCommand" AllowPaging="true" PageSize="20" OnPageIndexChanging="gvKitItems_PageIndexChanging">
                            <PagerStyle CssClass="pagination-ys" HorizontalAlign="Right" />
                            <Columns>
                                <asp:BoundField DataField="ItemCode" HeaderText="Item Code" ItemStyle-Font-Bold="true" ItemStyle-CssClass="text-nowrap" />
                                <asp:TemplateField HeaderText="Item Name &amp; Properties">
                                    <ItemTemplate>
                                        <div class="font-weight-bold text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %></div>
                                        <div class="mt-1">
                                            <%# Convert.ToBoolean(Eval("RequiresSize"))
                                                ? "<span class='badge badge-light border text-primary mr-1'>Size: " + Server.HtmlEncode(Convert.ToString(Eval("SizeGroupName"))) + "</span>"
                                                : "<span class='badge badge-light border text-muted mr-1'>Standard Size</span>" %>
                                            <%# Convert.ToBoolean(Eval("IsStitchable"))
                                                ? "<span class='badge badge-info mr-1'>Stitchable</span>"
                                                : "" %>
                                            <%# Convert.ToBoolean(Eval("AllowUsedReissue"))
                                                ? "<span class='badge badge-warning text-dark mr-1'>Used Reissue</span>"
                                                : "" %>
                                        </div>
                                        <%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("Remarks"))) ? "" : "<small class='text-muted d-block mt-1'>" + Server.HtmlEncode(Convert.ToString(Eval("Remarks"))) + "</small>" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                                <asp:TemplateField HeaderText="Source / Unit / Replacement">
                                    <ItemTemplate>
                                        <span class="badge badge-secondary"><%# Server.HtmlEncode(Convert.ToString(Eval("SourceDisplayName"))) %></span>
                                        <div class="small text-muted mt-1">Unit: <strong><%# Server.HtmlEncode(Convert.ToString(Eval("UnitDisplayName"))) %></strong></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ReplacementDisplayName"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SLCGO 202 Entitlements">
                                    <ItemTemplate>
                                        <small class="text-dark"><%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("EntitlementSummary"))) ? "<span class='text-muted'>Not configured</span>" : Server.HtmlEncode(Convert.ToString(Eval("EntitlementSummary"))) %></small>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Min / Re-Order / Max" ItemStyle-CssClass="text-nowrap">
                                    <ItemTemplate>
                                        <small>
                                            Min: <strong><%# Convert.ToDecimal(Eval("MinimumStock")).ToString("0.##") %></strong><br />
                                            Re-Order: <strong class="text-danger"><%# Convert.ToDecimal(Eval("ReOrderLevel")).ToString("0.##") %></strong><br />
                                            Max: <strong><%# Convert.ToDecimal(Eval("MaximumStock")).ToString("0.##") %></strong>
                                        </small>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <span class='badge <%# Convert.ToBoolean(Eval("IsActive")) ? "badge-success" : "badge-secondary" %>'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap text-center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditItem" runat="server" CommandName="EditItem" CommandArgument='<%# Eval("KitItemID") %>' CssClass="btn btn-xs btn-sm btn-outline-primary mr-1" CausesValidation="false" ToolTip="Edit Kit Item">
                                            <i class="fas fa-edit"></i> Edit
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnToggleItem" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("KitItemID") %>' CssClass="btn btn-xs btn-sm btn-outline-warning mr-1" CausesValidation="false" ToolTip="Activate / Deactivate">
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteItem" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("KitItemID") %>' CssClass="btn btn-xs btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this kit item and its entitlement scales permanently?');" ToolTip="Delete Kit Item">
                                            <i class="fas fa-trash"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">
                                    <i class="fas fa-inbox fa-2x mb-2 d-block"></i>
                                    No kit items match the current filter.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: MANAGE KIT CATEGORIES & MASTER LISTS -->
        <asp:Panel ID="pnlTabCategories" runat="server" Visible="false">
            <div class="card kit-card shadow-sm mb-3">
                <div class="card-body py-3 px-3">
                    <div class="small font-weight-bold text-uppercase text-muted mb-2">Select Dropdown / Master List to Manage</div>
                    <asp:HiddenField ID="hdnMasterKind" runat="server" Value="CATEGORIES" />
                    <div class="kit-master-pills">
                        <asp:LinkButton ID="lnkSelectMasterCategories" runat="server" CssClass="kit-master-pill active" OnClick="MasterKind_Click" CommandArgument="CATEGORIES" CausesValidation="false">
                            <i class="fas fa-tags mr-1"></i> Kit Categories
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterSources" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="SOURCES" CausesValidation="false">
                            <i class="fas fa-building mr-1"></i> Issued / Supplied By
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterUnits" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="UNITS" CausesValidation="false">
                            <i class="fas fa-balance-scale mr-1"></i> Counting Units
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterReplacement" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="REPLACEMENT" CausesValidation="false">
                            <i class="fas fa-sync-alt mr-1"></i> Replacement Rules
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterSizes" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="SIZES" CausesValidation="false">
                            <i class="fas fa-ruler mr-1"></i> Size Types
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterPersonnel" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="PERSONNEL" CausesValidation="false">
                            <i class="fas fa-users mr-1"></i> Staff / Personnel Groups
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkSelectMasterRankNotes" runat="server" CssClass="kit-master-pill" OnClick="MasterKind_Click" CommandArgument="RANKNOTES" CausesValidation="false">
                            <i class="fas fa-user-tag mr-1"></i> Rank / Notes
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-4 mb-4">
                    <div class="card kit-card shadow-sm h-100">
                        <div class="card-header py-2 px-3">
                            <span class="kit-section-title">
                                <i class="fas fa-edit mr-1"></i>
                                <asp:Label ID="lblMasterFormTitle" runat="server" Text="Add Kit Category" />
                            </span>
                            <asp:HiddenField ID="hdnMasterEditId" runat="server" Value="0" />
                        </div>
                        <div class="card-body kit-form">
                            <div class="mb-3" id="divMasterCode" runat="server">
                                <label for="<%= txtMasterCode.ClientID %>" class="font-weight-bold">
                                    <asp:Label ID="lblMasterCode" runat="server" Text="Code" />
                                    <asp:Label ID="lblMasterCodeReq" runat="server" CssClass="text-danger" Text="*" Visible="false" />
                                </label>
                                <asp:TextBox ID="txtMasterCode" runat="server" CssClass="form-control" MaxLength="80" />
                            </div>
                            <div class="mb-3">
                                <label for="<%= txtMasterName.ClientID %>" class="font-weight-bold">
                                    <asp:Label ID="lblMasterName" runat="server" Text="Name" /> <span class="text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtMasterName" runat="server" CssClass="form-control" MaxLength="180" />
                            </div>
                            <div class="mb-3" id="divMasterExtra" runat="server">
                                <label for="<%= txtMasterExtra.ClientID %>" class="font-weight-bold">
                                    <asp:Label ID="lblMasterExtra" runat="server" Text="Description" />
                                </label>
                                <asp:TextBox ID="txtMasterExtra" runat="server" CssClass="form-control" MaxLength="500" TextMode="MultiLine" Rows="2" />
                            </div>
                            <div class="mb-3" id="divMasterSort" runat="server" visible="false">
                                <label for="<%= txtMasterSortOrder.ClientID %>" class="font-weight-bold">Display Order</label>
                                <asp:TextBox ID="txtMasterSortOrder" runat="server" CssClass="form-control" TextMode="Number" Text="10" />
                            </div>
                            <div class="mb-3">
                                <div class="kit-check-inline">
                                    <asp:CheckBox ID="chkMasterActive" runat="server" Checked="true" />
                                    <label for="<%= chkMasterActive.ClientID %>">Active (Show in Dropdowns)</label>
                                </div>
                            </div>
                            <div class="d-flex">
                                <asp:Button ID="btnSaveMaster" runat="server" Text="Save Entry" CssClass="btn btn-success font-weight-bold mr-2 flex-fill" OnClick="btnSaveMaster_Click" />
                                <asp:Button ID="btnCancelMasterEdit" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnCancelMasterEdit_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-md-8 mb-4">
                    <div class="card kit-card shadow-sm h-100">
                        <div class="card-header d-flex justify-content-between align-items-center py-2 px-3">
                            <span class="kit-section-title">
                                <i class="fas fa-list mr-1"></i>
                                <asp:Label ID="lblMasterListTitle" runat="server" Text="Kit Categories" />
                            </span>
                            <asp:Label ID="lblMasterCountPill" runat="server" CssClass="kit-count-pill" Text="0 entries" />
                        </div>
                        <div class="card-body p-0 table-responsive">
                            <asp:GridView ID="gvMasterList" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover kit-table mb-0" DataKeyNames="RecordID" OnRowCommand="gvMasterList_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="CodeVal" HeaderText="Code / Key" ItemStyle-CssClass="text-nowrap" />
                                    <asp:BoundField DataField="NameVal" HeaderText="Display Label" ItemStyle-Font-Bold="true" />
                                    <asp:BoundField DataField="ExtraVal" HeaderText="Details / Sizes" />
                                    <asp:BoundField DataField="SortVal" HeaderText="Order" ItemStyle-CssClass="text-center" />
                                    <asp:BoundField DataField="UsageCount" HeaderText="In Use" ItemStyle-CssClass="text-center" />
                                    <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <span class='badge <%# Convert.ToBoolean(Eval("IsActive")) ? "badge-success" : "badge-secondary" %>'>
                                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-nowrap text-center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEditMaster" runat="server" CommandName="EditMaster" CommandArgument='<%# Eval("RecordID") %>' CssClass="btn btn-xs btn-sm btn-outline-primary mr-1" CausesValidation="false">
                                                Edit
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnToggleMaster" runat="server" CommandName="ToggleMaster" CommandArgument='<%# Eval("RecordID") %>' CssClass="btn btn-xs btn-sm btn-outline-warning mr-1" CausesValidation="false">
                                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnDeleteMaster" runat="server" CommandName="DeleteMaster" CommandArgument='<%# Eval("RecordID") %>' CssClass="btn btn-xs btn-sm btn-outline-danger" CausesValidation="false" OnClientClick="return confirm('Delete this entry?');">
                                                Delete
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="p-4 text-center text-muted">No entries configured yet.</div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
