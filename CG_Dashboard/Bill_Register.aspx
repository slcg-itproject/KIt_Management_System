<%@ Page Title="Register Bill - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Register.aspx.cs" Inherits="CG_Dashboard.Bill_Register" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .bill-card {
            border-radius: 12px;
            border: 1px solid #d5e2ec;
            overflow: hidden;
            background: #ffffff;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header {
            background: #f3f7fb !important;
            color: #0d3b66 !important;
            border-bottom: 1px solid #d5e2ec !important;
        }
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .bill-section-title,
        body.slcg-app:not(.home-dashboard) .bill-card > .card-header .text-primary {
            font-weight: 700;
            color: #0d3b66 !important;
            font-size: 1.05rem;
        }
        .bill-tabs .nav-link {
            font-weight: 600;
            color: #3a4f66;
            background: #eef3f8;
            border: 1px solid #d5e2ec;
            border-radius: 8px 8px 0 0;
            padding: 0.65rem 1.25rem;
            margin-right: 6px;
        }
        .bill-tabs .nav-link.active {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            border-color: #0d3b66 !important;
        }
        .bill-form .form-control {
            width: 100% !important;
            min-height: 38px;
            border-radius: 8px;
            border: 1px solid #c5d4e2;
            font-size: 0.92rem;
        }
        .bill-form .form-control:focus {
            border-color: #135a7c;
            box-shadow: 0 0 0 0.15rem rgba(19, 90, 124, 0.18);
        }
        .bill-form label {
            color: #1f3b57;
            margin-bottom: 0.35rem;
            display: block;
        }
        .bill-filter-bar .form-control-sm {
            min-height: 34px;
            border-radius: 6px;
            border: 1px solid #c5d4e2;
        }
        .bill-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.85rem;
            white-space: nowrap;
            border-color: #144d82 !important;
        }
        .bill-table td {
            vertical-align: middle !important;
            font-size: 0.9rem;
        }
        .bill-card-visible {
            overflow: visible !important;
        }
        .bill-card-visible > .card-header {
            border-radius: 12px 12px 0 0;
        }
        .bill-form .input-group .form-control {
            width: 1% !important;
            border-top-right-radius: 0 !important;
            border-bottom-right-radius: 0 !important;
        }
        .enduser-picker {
            position: relative;
        }
        .enduser-dropdown {
            position: absolute;
            top: 100%;
            left: 0;
            right: 0;
            z-index: 1060;
            margin-top: 4px;
            background: #ffffff;
            border: 1px solid #c5d4e2;
            border-radius: 8px;
            box-shadow: 0 8px 24px rgba(13, 59, 102, 0.14);
            max-height: 260px;
            overflow-y: auto;
            display: none;
        }
        .enduser-item {
            display: flex;
            align-items: center;
            justify-content: space-between;
            width: 100%;
            text-align: left;
            background: transparent;
            border: 0;
            border-bottom: 1px solid #eef3f8;
            padding: 0.55rem 0.75rem;
            font-size: 0.88rem;
            color: #1f3b57;
            cursor: pointer;
        }
        .enduser-item:last-child {
            border-bottom: 0;
        }
        .enduser-item:hover,
        .enduser-item.active {
            background: #eef6fc;
            color: #0d3b66;
        }
        .enduser-item-custom {
            background: #f8fbfe;
            font-weight: 600;
            color: #0d3b66;
        }
        .enduser-status {
            padding: 0.55rem 0.75rem;
            font-size: 0.84rem;
            color: #5c7084;
        }
        .bill-count-pill {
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
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <asp:Literal ID="litPageIcon" runat="server" Text="<i class='fas fa-file-medical mr-2 text-warning'></i>" /><asp:Literal ID="litPageTitle" runat="server" Text="Register Bill" />
                </h3>
                <small class="text-muted"><asp:Literal ID="litPageSubtitle" runat="server" Text="Register utility &amp; service bills and search registered bills in real time" /></small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <asp:HyperLink ID="lnkRegisterBillPage" runat="server" NavigateUrl="~/Bill_Register.aspx" CssClass="btn btn-sm btn-outline-secondary font-weight-bold mr-2" Visible="false">
                    <i class="fas fa-file-medical mr-1"></i> Register Bill
                </asp:HyperLink>
                <a href="Bill_Management_Quick_Access.aspx" class="btn btn-sm btn-outline-primary font-weight-bold mr-2">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Bill Management
                </a>
                <a href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2">
                    <i class="fas fa-home mr-1"></i> Home
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="alert shadow-sm mb-3">
            <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </asp:Panel>

        <!-- TAB 1: REGISTER BILL -->
        <asp:Panel ID="pnlTabRegister" runat="server" Visible="true">
            <div class="card bill-card bill-card-visible shadow-sm mb-4">
                <div class="card-header py-3 d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 bill-section-title">
                        <i class="fas fa-plus-circle mr-2 text-primary"></i>
                        <asp:Label ID="lblFormTitle" runat="server" Text="Register New Bill"></asp:Label>
                    </h5>
                    <asp:HiddenField ID="hfEditBillRegId" runat="server" Value="" />
                </div>
                <div class="card-body bill-form">
                    <div class="row">
                        <div class="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Bill Type <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlBillType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlBillType_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Location <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Sub Category <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlSubCategory" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Account Number <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtAccountNumber" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter Account / Meter / Phone No"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-4 mb-3">
                            <div class="d-flex justify-content-between align-items-center mb-1">
                                <label class="font-weight-bold small text-uppercase mb-0">Certifying Officer <span class="text-danger">*</span></label>
                                <asp:HyperLink ID="lnkInlineOfficerSetup" runat="server" NavigateUrl="~/Bill_Officer_Setup.aspx" CssClass="small font-weight-bold text-primary" Visible="false">
                                    <i class="fas fa-user-cog mr-1"></i>Setup Officers
                                </asp:HyperLink>
                            </div>
                            <asp:DropDownList ID="ddlDesignatedCertifying" runat="server" CssClass="form-control mb-1" onchange="onDesignatedCertifyingChanged(this);"></asp:DropDownList>
                            <asp:Label ID="lblNoDesignatedCertifying" runat="server" Visible="false" CssClass="small text-warning font-weight-bold d-block mb-1">
                                No designated Certifying Officers configured yet. Assign officers in Bill Officers Setup or type below.
                            </asp:Label>
                            <asp:TextBox ID="txtCertifyingOfficer" runat="server" CssClass="form-control" MaxLength="200" list="dlCertifyingOfficers" placeholder="Select designated officer above or type Name / Official No"></asp:TextBox>
                            <datalist id="dlCertifyingOfficers">
                                <asp:Literal ID="litCertifyingOfficers" runat="server"></asp:Literal>
                            </datalist>
                        </div>
                        <div class="col-md-2 mb-3">
                            <label class="font-weight-bold small text-uppercase">Billing Cycle</label>
                            <asp:DropDownList ID="ddlBillingCycle" runat="server" CssClass="form-control">
                                <asp:ListItem Text="Monthly" Value="Monthly" />
                                <asp:ListItem Text="Quarterly" Value="Quarterly" />
                                <asp:ListItem Text="Annual" Value="Annual" />
                            </asp:DropDownList>
                        </div>
                        <asp:Panel ID="pnlPhoneNumber" runat="server" Visible="false" CssClass="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Phone Number</label>
                            <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" MaxLength="50" placeholder="e.g. 0112345678 / 077..."></asp:TextBox>
                        </asp:Panel>
                        <asp:Panel ID="pnlMaxUsage" runat="server" Visible="false" CssClass="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Max Usage Limit (Rs.)</label>
                            <asp:TextBox ID="txtMaxUsageAmount" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="e.g. 5000.00"></asp:TextBox>
                        </asp:Panel>
                    </div>
                    <div class="row">
                        <div class="col-md-5 mb-3">
                            <label class="font-weight-bold small text-uppercase">End User (Person or Location)</label>
                            <div class="enduser-picker" id="endUserPicker">
                                <div class="input-group">
                                    <asp:TextBox ID="txtEndUser" runat="server" CssClass="form-control" MaxLength="200"
                                        autocomplete="off" placeholder="Search HR DB (Name / Official No / NIC) or type any person / location..."></asp:TextBox>
                                    <div class="input-group-append">
                                        <button type="button" id="btnSearchEndUser" class="btn btn-outline-primary" title="Search HR DB" onclick="triggerEndUserSearch();">
                                            <i class="fas fa-search"></i>
                                        </button>
                                        <button type="button" id="btnClearEndUser" class="btn btn-outline-secondary" title="Clear End User" onclick="clearEndUserPicker();" style="display:none;">
                                            <i class="fas fa-times"></i>
                                        </button>
                                    </div>
                                </div>
                                <div id="endUserDropdown" class="enduser-dropdown" role="listbox" aria-label="HR Personnel Suggestions"></div>
                            </div>
                            <small id="endUserHint" class="form-text text-muted">
                                Type to search HR DB, or type any person name / location directly if not in HR DB.
                            </small>
                        </div>
                        <div class="col-md-7 mb-3">
                            <label class="font-weight-bold small text-uppercase">Remarks / Description</label>
                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="Optional meter location or notes"></asp:TextBox>
                        </div>
                    </div>
                    <div class="d-flex flex-wrap pt-1">
                        <asp:Button ID="btnSaveBill" runat="server" Text="Register Bill" CssClass="btn btn-primary font-weight-bold px-4 mr-2" OnClick="btnSaveBill_Click" />
                        <asp:Button ID="btnClearBill" runat="server" Text="Clear Form" CssClass="btn btn-outline-secondary font-weight-bold px-3" OnClick="btnClearBill_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- AVAILABLE / REGISTERED BILLS WITH REAL-TIME SEARCH -->
            <div class="card bill-card shadow-sm mb-4">
                <div class="card-header py-3">
                    <div class="d-flex justify-content-between align-items-center flex-wrap mb-2">
                        <div class="d-flex align-items-center mb-2 mb-md-0">
                            <h5 class="mb-0 bill-section-title mr-2">
                                <i class="fas fa-list-alt mr-2 text-primary"></i>Available Registered Bills
                            </h5>
                            <span id="billMatchCount" class="bill-count-pill"></span>
                        </div>
                        <button type="button" id="btnResetBillFilters" class="btn btn-sm btn-outline-secondary font-weight-bold" onclick="resetBillFilters();">
                            <i class="fas fa-undo mr-1"></i> Reset Filters
                        </button>
                    </div>
                    <div class="row bill-filter-bar">
                        <div class="col-md-3 mb-2 mb-md-0">
                            <input type="text" id="txtLiveBillSearch" class="form-control form-control-sm" style="width:100%;"
                                   placeholder="Type to search account, officer, remarks..." oninput="filterBillsRealtime();" />
                        </div>
                        <div class="col-md-3 mb-2 mb-md-0">
                            <asp:DropDownList ID="ddlFilterLocation" runat="server" CssClass="form-control form-control-sm" Style="width:100%;" onchange="filterBillsRealtime();"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-2 mb-md-0">
                            <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-control form-control-sm" Style="width:100%;" onchange="onFilterTypeChanged();"></asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlFilterSubCategory" runat="server" CssClass="form-control form-control-sm" Style="width:100%;" onchange="filterBillsRealtime();"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="card-body p-0">
                    <div class="table-responsive">
                        <asp:GridView ID="gvBills" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-bordered bill-table mb-0"
                            DataKeyNames="BillRegID" OnRowCommand="gvBills_RowCommand" OnRowDataBound="gvBills_RowDataBound"
                            EmptyDataText="No registered bills yet. Use the form above to register a bill.">
                            <Columns>
                                <asp:BoundField DataField="BillRegID" HeaderText="ID" />
                                <asp:BoundField DataField="LocationDisplay" HeaderText="Location" />
                                <asp:BoundField DataField="TypeName" HeaderText="Bill Type" />
                                <asp:BoundField DataField="SubCategoryName" HeaderText="Sub Category" />
                                <asp:BoundField DataField="AccountNumber" HeaderText="Account Number" />
                                <asp:BoundField DataField="PhoneNumber" HeaderText="Phone Number" />
                                <asp:BoundField DataField="EndUser" HeaderText="End User" />
                                <asp:BoundField DataField="CertifyingOfficer" HeaderText="Certifying Officer" />
                                <asp:BoundField DataField="BillingCycle" HeaderText="Cycle" />
                                <asp:TemplateField HeaderText="Max Usage (Rs.)">
                                    <ItemTemplate>
                                        <%# Eval("MaxUsageAmount") == DBNull.Value ? "-" : Convert.ToDecimal(Eval("MaxUsageAmount")).ToString("N2") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-success bg-success text-white" : "badge badge-secondary bg-secondary text-white" %>'>
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEditBill" runat="server" CommandName="EditBill" CommandArgument='<%# Eval("BillRegID") %>'
                                            CssClass="btn btn-sm btn-outline-primary mr-1" CausesValidation="false" ToolTip="Edit Bill">
                                            <i class="fas fa-edit"></i> Edit
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkToggleBill" runat="server" CommandName="ToggleBill" CommandArgument='<%# Eval("BillRegID") %>'
                                            CssClass="btn btn-sm btn-outline-warning mr-1" CausesValidation="false" ToolTip="Activate / Deactivate">
                                            <i class="fas fa-power-off"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkDeleteBill" runat="server" CommandName="DeleteBill" CommandArgument='<%# Eval("BillRegID") %>'
                                            CssClass="btn btn-sm btn-outline-danger" CausesValidation="false"
                                            OnClientClick="return confirm('Deactivate this registered bill and retain its history?');">
                                            <i class="fas fa-trash"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <div id="noMatchingBillsMsg" class="text-center text-muted py-4" style="display:none;">
                            <i class="fas fa-search mr-1"></i> No registered bills match your current search or category filters.
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TAB 2: MANAGE LOCATIONS, BILL TYPES & SUB CATEGORIES -->
        <asp:Panel ID="pnlTabCategories" runat="server" Visible="false">
            <div class="row bill-form">
                <!-- Manage Locations -->
                <div class="col-lg-4 mb-4">
                    <div class="card bill-card shadow-sm h-100">
                        <div class="card-header py-3">
                            <h5 class="mb-0 bill-section-title">
                                <i class="fas fa-map-marker-alt mr-2 text-primary"></i>Locations
                            </h5>
                        </div>
                        <div class="card-body">
                            <div class="d-flex mb-3">
                                <asp:TextBox ID="txtNewLocation" runat="server" CssClass="form-control mr-2" MaxLength="150" placeholder="New Location (e.g. Rohana)"></asp:TextBox>
                                <asp:Button ID="btnAddLocation" runat="server" Text="Add" CssClass="btn btn-primary font-weight-bold px-3" OnClick="btnAddLocation_Click" />
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvLocations" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover bill-table mb-0"
                                    DataKeyNames="LocationID"
                                    OnRowEditing="gvLocations_RowEditing"
                                    OnRowCancelingEdit="gvLocations_RowCancelingEdit"
                                    OnRowUpdating="gvLocations_RowUpdating"
                                    OnRowDeleting="gvLocations_RowDeleting"
                                    OnRowCommand="gvLocations_RowCommand"
                                    EmptyDataText="No locations found.">
                                    <Columns>
                                        <asp:BoundField DataField="LocationID" HeaderText="ID" ReadOnly="true" />
                                        <asp:TemplateField HeaderText="Location Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLocationName" runat="server" Text='<%# Eval("LocationName") %>'></asp:Label>
                                                <span runat="server" visible='<%# !Convert.ToBoolean(Eval("IsActive")) %>' class="badge badge-secondary bg-secondary text-white ml-1">Inactive</span>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtEditLocationName" runat="server" Text='<%# Bind("LocationName") %>' CssClass="form-control form-control-sm" MaxLength="150"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <div class="d-flex flex-wrap align-items-center">
                                                    <asp:Button ID="btnEditLocation" runat="server" CommandName="Edit" Text="Edit"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-secondary mr-1 mb-1" />
                                                    <asp:Button ID="btnToggleLocation" runat="server" CommandName="ToggleActive"
                                                        CommandArgument='<%# Eval("LocationID") %>'
                                                        Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                                                        CausesValidation="false"
                                                        CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-xs btn-sm btn-outline-warning mr-1 mb-1" : "btn btn-xs btn-sm btn-outline-success mr-1 mb-1" %>'
                                                        OnClientClick='<%# Convert.ToBoolean(Eval("IsActive")) ? "return confirmDeactivateMaster(\"location\");" : "return true;" %>' />
                                                    <asp:Button ID="btnDeleteLocation" runat="server" CommandName="Delete" Text="Delete"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-danger mb-1"
                                                        OnClientClick="return confirm('Permanently delete this location? This cannot be undone.');" />
                                                </div>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <div class="d-flex flex-wrap align-items-center">
                                                    <asp:Button ID="btnUpdateLocation" runat="server" CommandName="Update" Text="Update"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-primary mr-1 mb-1" />
                                                    <asp:Button ID="btnCancelLocation" runat="server" CommandName="Cancel" Text="Cancel"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-secondary mb-1" />
                                                </div>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Manage Bill Types -->
                <div class="col-lg-3 mb-4">
                    <div class="card bill-card shadow-sm h-100">
                        <div class="card-header py-3">
                            <h5 class="mb-0 bill-section-title">
                                <i class="fas fa-layer-group mr-2 text-primary"></i>Bill Types
                            </h5>
                        </div>
                        <div class="card-body">
                            <div class="d-flex mb-3">
                                <asp:TextBox ID="txtNewBillType" runat="server" CssClass="form-control mr-2" MaxLength="100" placeholder="New Bill Type"></asp:TextBox>
                                <asp:Button ID="btnAddBillType" runat="server" Text="Add" CssClass="btn btn-primary font-weight-bold px-3" OnClick="btnAddBillType_Click" />
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvBillTypes" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover bill-table mb-0"
                                    DataKeyNames="BillTypeID"
                                    OnRowEditing="gvBillTypes_RowEditing"
                                    OnRowCancelingEdit="gvBillTypes_RowCancelingEdit"
                                    OnRowUpdating="gvBillTypes_RowUpdating"
                                    OnRowDeleting="gvBillTypes_RowDeleting"
                                    OnRowCommand="gvBillTypes_RowCommand"
                                    EmptyDataText="No bill types found.">
                                    <Columns>
                                        <asp:BoundField DataField="BillTypeID" HeaderText="ID" ReadOnly="true" />
                                        <asp:TemplateField HeaderText="Bill Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTypeName" runat="server" Text='<%# Eval("TypeName") %>'></asp:Label>
                                                <span runat="server" visible='<%# !Convert.ToBoolean(Eval("IsActive")) %>' class="badge badge-secondary bg-secondary text-white ml-1">Inactive</span>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtEditTypeName" runat="server" Text='<%# Bind("TypeName") %>' CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <div class="d-flex flex-wrap align-items-center">
                                                    <asp:Button ID="btnEditBillType" runat="server" CommandName="Edit" Text="Edit"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-secondary mr-1 mb-1" />
                                                    <asp:Button ID="btnToggleBillType" runat="server" CommandName="ToggleActive"
                                                        CommandArgument='<%# Eval("BillTypeID") %>'
                                                        Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                                                        CausesValidation="false"
                                                        CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-xs btn-sm btn-outline-warning mr-1 mb-1" : "btn btn-xs btn-sm btn-outline-success mr-1 mb-1" %>'
                                                        OnClientClick='<%# Convert.ToBoolean(Eval("IsActive")) ? "return confirmDeactivateMaster(\"bill type\");" : "return true;" %>' />
                                                    <asp:Button ID="btnDeleteBillType" runat="server" CommandName="Delete" Text="Delete"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-danger mb-1"
                                                        OnClientClick="return confirm('Permanently delete this bill type? This cannot be undone.');" />
                                                </div>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <div class="d-flex flex-wrap align-items-center">
                                                    <asp:Button ID="btnUpdateBillType" runat="server" CommandName="Update" Text="Update"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-primary mr-1 mb-1" />
                                                    <asp:Button ID="btnCancelBillType" runat="server" CommandName="Cancel" Text="Cancel"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-secondary mb-1" />
                                                </div>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Manage Sub Categories -->
                <div class="col-lg-5 mb-4">
                    <div class="card bill-card shadow-sm h-100">
                        <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                            <h5 class="mb-2 mb-md-0 bill-section-title">
                                <i class="fas fa-sitemap mr-2 text-primary"></i>Sub Categories
                            </h5>
                            <asp:DropDownList ID="ddlSubCatFilterType" runat="server" CssClass="form-control form-control-sm" Style="width: 170px;"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlSubCatFilterType_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="card-body">
                            <div class="row mb-3">
                                <div class="col-md-5 mb-2 mb-md-0">
                                    <asp:DropDownList ID="ddlSubCatParentType" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                <div class="col-md-7 d-flex">
                                    <asp:TextBox ID="txtNewSubCategory" runat="server" CssClass="form-control mr-2" MaxLength="150" placeholder="New Sub Category"></asp:TextBox>
                                    <asp:Button ID="btnAddSubCategory" runat="server" Text="Add" CssClass="btn btn-primary font-weight-bold px-3" OnClick="btnAddSubCategory_Click" />
                                </div>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvSubCategories" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover bill-table mb-0"
                                    DataKeyNames="SubCategoryID,BillTypeID"
                                    OnRowEditing="gvSubCategories_RowEditing"
                                    OnRowCancelingEdit="gvSubCategories_RowCancelingEdit"
                                    OnRowUpdating="gvSubCategories_RowUpdating"
                                    OnRowDeleting="gvSubCategories_RowDeleting"
                                    OnRowCommand="gvSubCategories_RowCommand"
                                    OnRowDataBound="gvSubCategories_RowDataBound"
                                    EmptyDataText="No sub categories found.">
                                    <Columns>
                                        <asp:BoundField DataField="SubCategoryID" HeaderText="ID" ReadOnly="true" />
                                        <asp:TemplateField HeaderText="Bill Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParentType" runat="server" Text='<%# Eval("TypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlEditSubCatType" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sub Category">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSubCatName" runat="server" Text='<%# Eval("SubCategoryName") %>'></asp:Label>
                                                <span runat="server" visible='<%# !Convert.ToBoolean(Eval("IsActive")) %>' class="badge badge-secondary bg-secondary text-white ml-1">Inactive</span>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtEditSubCatName" runat="server" Text='<%# Bind("SubCategoryName") %>' CssClass="form-control form-control-sm" MaxLength="150"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <div class="d-flex flex-wrap align-items-center">
                                                    <asp:Button ID="btnEditSubCat" runat="server" CommandName="Edit" Text="Edit"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-secondary mr-1 mb-1" />
                                                    <asp:Button ID="btnToggleSubCat" runat="server" CommandName="ToggleActive"
                                                        CommandArgument='<%# Eval("SubCategoryID") %>'
                                                        Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                                                        CausesValidation="false"
                                                        CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-xs btn-sm btn-outline-warning mr-1 mb-1" : "btn btn-xs btn-sm btn-outline-success mr-1 mb-1" %>'
                                                        OnClientClick='<%# Convert.ToBoolean(Eval("IsActive")) ? "return confirmDeactivateMaster(\"sub category\");" : "return true;" %>' />
                                                    <asp:Button ID="btnDeleteSubCat" runat="server" CommandName="Delete" Text="Delete"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-danger mb-1"
                                                        OnClientClick="return confirm('Permanently delete this sub category? This cannot be undone.');" />
                                                </div>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <div class="d-flex flex-wrap align-items-center">
                                                    <asp:Button ID="btnUpdateSubCat" runat="server" CommandName="Update" Text="Update"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-primary mr-1 mb-1" />
                                                    <asp:Button ID="btnCancelSubCat" runat="server" CommandName="Cancel" Text="Cancel"
                                                        CausesValidation="false" CssClass="btn btn-xs btn-sm btn-outline-secondary mb-1" />
                                                </div>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- ASSIGN LOCATIONS TO BILL TYPE (DUAL LISTBOX SHUTTLE) -->
            <div class="card shadow-sm border-primary mb-4">
                <div class="card-header py-2 d-flex justify-content-between align-items-center flex-wrap">
                    <strong><i class="fas fa-exchange-alt mr-1"></i> Select Locations Required for Selected Bill Type</strong>
                    <small>Move individual or all locations from Left (All Available Locations) to Right (Selected Locations for Bill Type)</small>
                </div>
                <div class="card-body bg-light">
                    <div class="row align-items-center mb-3">
                        <div class="col-md-4 col-lg-3">
                            <label class="font-weight-bold small text-uppercase mb-1">Select Bill Type</label>
                            <asp:DropDownList ID="ddlMapBillType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlMapBillType_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-md-8 col-lg-9 pt-2 pt-md-4">
                            <small class="text-muted">
                                Locations moved to the right list are saved automatically and will appear in the <strong>Location</strong> dropdown when registering a bill for the selected Bill Type.
                            </small>
                        </div>
                    </div>

                    <div class="row align-items-stretch">
                        <!-- LEFT PANEL: ALL AVAILABLE LOCATIONS -->
                        <div class="col-lg-5 mb-3 mb-lg-0">
                            <div class="card h-100 border-secondary">
                                <div class="card-header py-1 d-flex justify-content-between align-items-center">
                                    <strong class="small"><i class="fas fa-map-marker-alt mr-1"></i> All Available Locations</strong>
                                    <span class="badge" style="background:#ffffff; color:#0f4c6c;"><asp:Label ID="lblAvailableLocCount" runat="server" Text="0"></asp:Label> available</span>
                                </div>
                                <div class="p-2 bg-white border-bottom">
                                    <asp:Panel ID="pnlLocSearchLeft" runat="server" DefaultButton="btnFilterLocLeft" CssClass="d-flex">
                                        <asp:TextBox ID="txtLocSearchLeft" runat="server" CssClass="form-control form-control-sm mr-1" placeholder="Filter location name..."></asp:TextBox>
                                        <asp:LinkButton ID="btnFilterLocLeft" runat="server" CssClass="btn btn-outline-primary btn-sm font-weight-bold mr-1" OnClick="btnFilterLocLeft_Click" CausesValidation="false" ToolTip="Filter Available Locations">
                                            <i class="fas fa-filter"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnClearLocFilterLeft" runat="server" CssClass="btn btn-outline-secondary btn-sm font-weight-bold" OnClick="btnClearLocFilterLeft_Click" CausesValidation="false" ToolTip="Show All Available Locations">
                                            <i class="fas fa-times"></i>
                                        </asp:LinkButton>
                                    </asp:Panel>
                                </div>
                                <div class="card-body p-2">
                                    <asp:ListBox ID="lbAvailableLocations" runat="server" SelectionMode="Multiple" Rows="12" CssClass="form-control form-control-sm w-100" style="width: 100%; max-width: 100%; min-height: 280px; font-size: 12.5px;"></asp:ListBox>
                                </div>
                            </div>
                        </div>

                        <!-- CENTER MOVE BUTTONS -->
                        <div class="col-lg-2 d-flex flex-column justify-content-center align-items-stretch mb-3 mb-lg-0 px-lg-2">
                            <asp:LinkButton ID="btnMoveLocToRight" runat="server" CssClass="btn btn-primary btn-sm font-weight-bold mb-2" OnClick="btnMoveLocToRight_Click" CausesValidation="false">
                                Add Selected <i class="fas fa-angle-right ml-1"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnMoveAllLocToRight" runat="server" CssClass="btn btn-outline-primary btn-sm font-weight-bold mb-3" OnClick="btnMoveAllLocToRight_Click" CausesValidation="false">
                                Select All <i class="fas fa-angle-double-right ml-1"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnMoveLocToLeft" runat="server" CssClass="btn btn-outline-danger btn-sm font-weight-bold mb-2" OnClick="btnMoveLocToLeft_Click" CausesValidation="false">
                                <i class="fas fa-angle-left mr-1"></i> Remove Selected
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnMoveAllLocToLeft" runat="server" CssClass="btn btn-outline-secondary btn-sm font-weight-bold" OnClick="btnMoveAllLocToLeft_Click" CausesValidation="false">
                                <i class="fas fa-angle-double-left mr-1"></i> Remove All
                            </asp:LinkButton>
                        </div>

                        <!-- RIGHT PANEL: LOCATIONS FOR SELECTED BILL TYPE -->
                        <div class="col-lg-5">
                            <div class="card h-100 border-success">
                                <div class="card-header py-1 d-flex justify-content-between align-items-center">
                                    <strong class="small"><i class="fas fa-check-circle mr-1"></i> Selected Locations (<asp:Label ID="lblMapBillTypeName" runat="server" Text="-"></asp:Label>)</strong>
                                    <span class="badge" style="background:#ffffff; color:#0f4c6c;"><asp:Label ID="lblAssignedLocCount" runat="server" Text="0"></asp:Label> selected</span>
                                </div>
                                <div class="p-2 bg-white border-bottom small text-muted">
                                    Locations listed below will load in <strong>Register Bill</strong> under the selected Bill Type.
                                </div>
                                <div class="card-body p-2">
                                    <asp:ListBox ID="lbAssignedLocations" runat="server" SelectionMode="Multiple" Rows="13" CssClass="form-control form-control-sm w-100" style="width: 100%; max-width: 100%; min-height: 280px; font-size: 12.5px;"></asp:ListBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        function confirmDeactivateMaster(itemLabel) {
            return confirm('Deactivate this ' + itemLabel + ' and retain its history?');
        }

        function onFilterTypeChanged() {
            var ddlType = document.getElementById('<%= ddlFilterType.ClientID %>');
            var ddlSub = document.getElementById('<%= ddlFilterSubCategory.ClientID %>');
            if (ddlType && ddlSub) {
                var selectedTypeId = ddlType.value || '';
                var opts = ddlSub.options;
                for (var i = 0; i < opts.length; i++) {
                    var opt = opts[i];
                    var optType = opt.getAttribute('data-type-id') || '';
                    if (opt.value === '' || selectedTypeId === '' || optType === selectedTypeId) {
                        opt.style.display = '';
                        opt.disabled = false;
                    } else {
                        opt.style.display = 'none';
                        opt.disabled = true;
                    }
                }
                if (ddlSub.selectedIndex >= 0 && ddlSub.options[ddlSub.selectedIndex].disabled) {
                    ddlSub.value = '';
                }
            }
            filterBillsRealtime();
        }

        function filterBillsRealtime() {
            var gv = document.getElementById('<%= gvBills.ClientID %>');
            var countEl = document.getElementById('billMatchCount');
            var emptyMsg = document.getElementById('noMatchingBillsMsg');
            if (!gv) {
                if (countEl) countEl.textContent = '0 bills';
                return;
            }

            var searchInput = document.getElementById('txtLiveBillSearch');
            var ddlLoc = document.getElementById('<%= ddlFilterLocation.ClientID %>');
            var ddlType = document.getElementById('<%= ddlFilterType.ClientID %>');
            var ddlSub = document.getElementById('<%= ddlFilterSubCategory.ClientID %>');

            var q = searchInput ? searchInput.value.trim().toLowerCase() : '';
            var locVal = ddlLoc ? ddlLoc.value : '';
            var typeVal = ddlType ? ddlType.value : '';
            var subVal = ddlSub ? ddlSub.value : '';

            var rows = gv.querySelectorAll('tbody tr[data-bill-row="1"]');
            var total = rows.length;
            var visible = 0;

            for (var i = 0; i < rows.length; i++) {
                var r = rows[i];
                var rLoc = r.getAttribute('data-loc-id') || '';
                var rType = r.getAttribute('data-type-id') || '';
                var rSub = r.getAttribute('data-sub-id') || '';
                var rText = (r.getAttribute('data-search') || '').toLowerCase();

                var match = (!locVal || rLoc === locVal) &&
                            (!typeVal || rType === typeVal) &&
                            (!subVal || rSub === subVal) &&
                            (!q || rText.indexOf(q) !== -1);

                r.style.display = match ? '' : 'none';
                if (match) visible++;
            }

            if (countEl) {
                countEl.textContent = total === 0 ? '0 bills' : ('Showing ' + visible + ' of ' + total + ' bills');
            }
            if (emptyMsg) {
                emptyMsg.style.display = (total > 0 && visible === 0) ? 'block' : 'none';
            }
        }

        function onDesignatedCertifyingChanged(ddl) {
            if (!ddl || !ddl.value) return;
            var txt = document.getElementById('<%= txtCertifyingOfficer.ClientID %>');
            if (txt) {
                txt.value = ddl.value;
            }
        }

        function resetBillFilters() {
            var searchInput = document.getElementById('txtLiveBillSearch');
            var ddlLoc = document.getElementById('<%= ddlFilterLocation.ClientID %>');
            var ddlType = document.getElementById('<%= ddlFilterType.ClientID %>');
            var ddlSub = document.getElementById('<%= ddlFilterSubCategory.ClientID %>');
            if (searchInput) searchInput.value = '';
            if (ddlLoc) ddlLoc.value = '';
            if (ddlType) ddlType.value = '';
            if (ddlSub) ddlSub.value = '';
            onFilterTypeChanged();
        }

        var endUserSearchTimer = null;
        var endUserSearchSeq = 0;
        var endUserActiveIndex = -1;

        function getEndUserInput() {
            return document.getElementById('<%= txtEndUser.ClientID %>');
        }

        function updateEndUserClearButton() {
            var input = getEndUserInput();
            var clearBtn = document.getElementById('btnClearEndUser');
            if (!input || !clearBtn) return;
            clearBtn.style.display = input.value.trim().length > 0 ? 'inline-block' : 'none';
        }

        function setEndUserHint(text, isHr) {
            var hint = document.getElementById('endUserHint');
            if (!hint) return;
            hint.textContent = text;
            hint.className = isHr ? 'form-text text-success font-weight-bold' : 'form-text text-muted';
        }

        function closeEndUserDropdown() {
            var dd = document.getElementById('endUserDropdown');
            if (dd) {
                dd.style.display = 'none';
                dd.innerHTML = '';
            }
            endUserActiveIndex = -1;
        }

        function selectEndUserValue(value, fromHr) {
            var input = getEndUserInput();
            if (input) {
                input.value = value;
                updateEndUserClearButton();
            }
            closeEndUserDropdown();
            if (fromHr) {
                setEndUserHint('Selected from HR DB. You can still edit or replace it anytime.', true);
            } else {
                setEndUserHint('Using custom person / location.', false);
            }
        }

        function clearEndUserPicker() {
            var input = getEndUserInput();
            if (input) {
                input.value = '';
                input.focus();
            }
            updateEndUserClearButton();
            closeEndUserDropdown();
            setEndUserHint('Type to search HR DB, or type any person name / location directly if not in HR DB.', false);
        }

        function renderEndUserDropdown(term, items, errorMsg) {
            var dd = document.getElementById('endUserDropdown');
            if (!dd) return;
            dd.innerHTML = '';
            endUserActiveIndex = -1;

            if (errorMsg) {
                var errDiv = document.createElement('div');
                errDiv.className = 'enduser-status text-warning';
                errDiv.innerHTML = '<i class="fas fa-exclamation-triangle mr-1"></i>' + escapeHtml(errorMsg);
                dd.appendChild(errDiv);
            } else if (!items || items.length === 0) {
                var emptyDiv = document.createElement('div');
                emptyDiv.className = 'enduser-status';
                emptyDiv.innerHTML = '<i class="fas fa-info-circle mr-1"></i>No match in HR DB for "' + escapeHtml(term) + '".';
                dd.appendChild(emptyDiv);
            } else {
                for (var i = 0; i < items.length; i++) {
                    (function (name) {
                        var btn = document.createElement('button');
                        btn.type = 'button';
                        btn.className = 'enduser-item';
                        btn.innerHTML = '<span><i class="fas fa-user text-primary mr-2"></i>' + escapeHtml(name) + '</span>' +
                            '<span class="badge badge-light border">HR DB</span>';
                        btn.addEventListener('click', function () {
                            selectEndUserValue(name, true);
                        });
                        dd.appendChild(btn);
                    })(items[i]);
                }
            }

            if (term) {
                var customBtn = document.createElement('button');
                customBtn.type = 'button';
                customBtn.className = 'enduser-item enduser-item-custom';
                customBtn.innerHTML = '<span><i class="fas fa-plus-circle text-success mr-2"></i>Use "' + escapeHtml(term) + '" (custom person / location)</span>';
                customBtn.addEventListener('click', function () {
                    selectEndUserValue(term, false);
                });
                dd.appendChild(customBtn);
            }

            dd.style.display = 'block';
        }

        function escapeHtml(str) {
            return String(str)
                .replace(/&/g, '&amp;')
                .replace(/</g, '&lt;')
                .replace(/>/g, '&gt;')
                .replace(/"/g, '&quot;')
                .replace(/'/g, '&#39;');
        }

        function executeEndUserSearch(term) {
            var dd = document.getElementById('endUserDropdown');
            if (!dd) return;
            var seq = ++endUserSearchSeq;

            dd.innerHTML = '<div class="enduser-status"><i class="fas fa-spinner fa-spin mr-1 text-primary"></i>Searching HR DB...</div>';
            dd.style.display = 'block';

            fetch('<%= ResolveUrl("~/Bill_HrSearch.ashx") %>?q=' + encodeURIComponent(term), {
                method: 'GET',
                credentials: 'same-origin'
            })
            .then(function (resp) {
                if (!resp.ok) throw new Error('HTTP ' + resp.status);
                return resp.json();
            })
            .then(function (data) {
                if (seq !== endUserSearchSeq) return;
                renderEndUserDropdown(term, (data && data.items) || [], (data && !data.ok && data.error) ? data.error : null);
            })
            .catch(function () {
                if (seq !== endUserSearchSeq) return;
                renderEndUserDropdown(term, [], 'HR DB search unavailable — you can still use your typed text.');
            });
        }

        function triggerEndUserSearch() {
            var input = getEndUserInput();
            if (!input) return;
            var term = input.value.trim();
            if (!term) {
                input.focus();
                closeEndUserDropdown();
                return;
            }
            executeEndUserSearch(term);
        }

        function updateActiveEndUserItem(items) {
            for (var i = 0; i < items.length; i++) {
                if (i === endUserActiveIndex) {
                    items[i].classList.add('active');
                    if (items[i].scrollIntoView) items[i].scrollIntoView({ block: 'nearest' });
                } else {
                    items[i].classList.remove('active');
                }
            }
        }

        function initEndUserPicker() {
            var input = getEndUserInput();
            var picker = document.getElementById('endUserPicker');
            if (!input || !picker) return;

            updateEndUserClearButton();

            input.addEventListener('input', function () {
                updateEndUserClearButton();
                setEndUserHint('Type to search HR DB, or type any person name / location directly if not in HR DB.', false);
                var term = input.value.trim();
                if (endUserSearchTimer) clearTimeout(endUserSearchTimer);
                if (term.length < 2) {
                    endUserSearchSeq++;
                    closeEndUserDropdown();
                    return;
                }
                endUserSearchTimer = setTimeout(function () {
                    executeEndUserSearch(term);
                }, 250);
            });

            input.addEventListener('keydown', function (e) {
                var dd = document.getElementById('endUserDropdown');
                if (!dd || dd.style.display !== 'block') {
                    if (e.key === 'Enter') {
                        e.preventDefault();
                        triggerEndUserSearch();
                    }
                    return;
                }
                var items = dd.querySelectorAll('.enduser-item');
                if (e.key === 'ArrowDown' && items.length > 0) {
                    e.preventDefault();
                    endUserActiveIndex = (endUserActiveIndex + 1) % items.length;
                    updateActiveEndUserItem(items);
                } else if (e.key === 'ArrowUp' && items.length > 0) {
                    e.preventDefault();
                    endUserActiveIndex = (endUserActiveIndex <= 0 ? items.length - 1 : endUserActiveIndex - 1);
                    updateActiveEndUserItem(items);
                } else if (e.key === 'Enter') {
                    e.preventDefault();
                    if (endUserActiveIndex >= 0 && items[endUserActiveIndex]) {
                        items[endUserActiveIndex].click();
                    } else {
                        closeEndUserDropdown();
                    }
                } else if (e.key === 'Escape') {
                    closeEndUserDropdown();
                }
            });

            document.addEventListener('click', function (ev) {
                if (!picker.contains(ev.target)) {
                    closeEndUserDropdown();
                }
            });
        }

        document.addEventListener('DOMContentLoaded', function () {
            onFilterTypeChanged();
            initEndUserPicker();
        });
    </script>
</asp:Content>
