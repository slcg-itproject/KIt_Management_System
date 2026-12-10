<%@ Page Title="Register Bill - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Register.aspx.cs" Inherits="CG_Dashboard.Bill_Register" %>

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
                    <i class="fas fa-file-medical mr-2 text-warning"></i>Register Bill
                </h3>
                <small class="text-muted">Register utility &amp; service bills and search registered bills in real time</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <asp:HyperLink ID="lnkOfficerSetup" runat="server" NavigateUrl="~/Bill_Officer_Setup.aspx" CssClass="btn btn-sm font-weight-bold text-white mr-2" Style="background-color: #4f46e5; border-color: #4f46e5;" Visible="false">
                    <i class="fas fa-user-shield mr-1"></i> Set Bill Approval Authority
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

        <ul class="nav nav-tabs bill-tabs mb-3">
            <li class="nav-item">
                <asp:LinkButton ID="btnTabRegister" runat="server" CssClass="nav-link active" OnClick="btnTabRegister_Click" CausesValidation="false">
                    <i class="fas fa-file-invoice mr-1"></i> Register Bill
                </asp:LinkButton>
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="btnTabCategories" runat="server" CssClass="nav-link" OnClick="btnTabCategories_Click" CausesValidation="false">
                    <i class="fas fa-sliders-h mr-1"></i> Manage Locations, Types &amp; Sub Categories
                </asp:LinkButton>
            </li>
        </ul>

        <!-- TAB 1: REGISTER BILL -->
        <asp:Panel ID="pnlTabRegister" runat="server" Visible="true">
            <div class="card bill-card shadow-sm mb-4">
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
                            <label class="font-weight-bold small text-uppercase">Location <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <div class="col-md-3 mb-3">
                            <label class="font-weight-bold small text-uppercase">Bill Type <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlBillType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlBillType_SelectedIndexChanged"></asp:DropDownList>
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
                    <!-- HR DB PERSONNEL LOOKUP -->
                    <div class="border rounded p-3 mb-3" style="background:#f8fbfe; border-color:#d5e2ec !important;">
                        <label class="font-weight-bold small text-uppercase text-primary mb-2">Find Personnel from HR DB (SLCG_HRMS)</label>
                        <div class="row align-items-center">
                            <div class="col-md-5 mb-2 mb-md-0 d-flex">
                                <asp:TextBox ID="txtHrSearch" runat="server" CssClass="form-control form-control-sm mr-2" MaxLength="100" placeholder="Search by Official No, Name, or NIC..."></asp:TextBox>
                                <asp:Button ID="btnFindHrUser" runat="server" Text="Find in HR" CssClass="btn btn-sm btn-outline-primary font-weight-bold" OnClick="btnFindHrUser_Click" CausesValidation="false" />
                            </div>
                            <div class="col-md-7 d-flex">
                                <asp:DropDownList ID="ddlHrMatches" runat="server" CssClass="form-control form-control-sm mr-2"></asp:DropDownList>
                                <asp:Button ID="btnUseHrEndUser" runat="server" Text="Set End User" CssClass="btn btn-sm btn-primary font-weight-bold mr-1" OnClick="btnUseHrEndUser_Click" CausesValidation="false" />
                                <asp:Button ID="btnUseHrOfficer" runat="server" Text="Set Officer" CssClass="btn btn-sm btn-outline-secondary font-weight-bold" OnClick="btnUseHrOfficer_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-5 mb-3">
                            <label class="font-weight-bold small text-uppercase">End User (User or Location)</label>
                            <asp:TextBox ID="txtEndUser" runat="server" CssClass="form-control" MaxLength="200" placeholder="Type End User / Location or pick from HR DB above"></asp:TextBox>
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
                                    EmptyDataText="No locations found.">
                                    <Columns>
                                        <asp:BoundField DataField="LocationID" HeaderText="ID" ReadOnly="true" />
                                        <asp:TemplateField HeaderText="Location Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLocationName" runat="server" Text='<%# Eval("LocationName") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtEditLocationName" runat="server" Text='<%# Bind("LocationName") %>' CssClass="form-control form-control-sm" MaxLength="150"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" DeleteText="Deactivate" ButtonType="Button"
                                            ControlStyle-CssClass="btn btn-xs btn-sm btn-outline-secondary mr-1" />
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
                                    EmptyDataText="No bill types found.">
                                    <Columns>
                                        <asp:BoundField DataField="BillTypeID" HeaderText="ID" ReadOnly="true" />
                                        <asp:TemplateField HeaderText="Bill Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTypeName" runat="server" Text='<%# Eval("TypeName") %>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtEditTypeName" runat="server" Text='<%# Bind("TypeName") %>' CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" DeleteText="Deactivate" ButtonType="Button"
                                            ControlStyle-CssClass="btn btn-xs btn-sm btn-outline-secondary mr-1" />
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
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtEditSubCatName" runat="server" Text='<%# Bind("SubCategoryName") %>' CssClass="form-control form-control-sm" MaxLength="150"></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" DeleteText="Deactivate" ButtonType="Button"
                                            ControlStyle-CssClass="btn btn-xs btn-sm btn-outline-secondary mr-1" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script type="text/javascript">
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

        document.addEventListener('DOMContentLoaded', function () {
            onFilterTypeChanged();
        });
    </script>
</asp:Content>
