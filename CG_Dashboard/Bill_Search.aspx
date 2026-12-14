<%@ Page Title="Search Bill - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Search.aspx.cs" Inherits="CG_Dashboard.Bill_Search" %>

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
        .bill-form .form-control {
            width: 100% !important;
            min-height: 36px;
            border-radius: 7px;
            border: 1px solid #c5d4e2;
            font-size: 0.9rem;
        }
        .bill-table th {
            background-color: #0d3b66 !important;
            color: #ffffff !important;
            font-weight: 600;
            font-size: 0.82rem;
            white-space: nowrap;
            border-color: #144d82 !important;
        }
        .bill-table td {
            vertical-align: middle !important;
            font-size: 0.86rem;
        }
        .bill-detail-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
            gap: 0.75rem;
        }
        .bill-detail-box {
            background: #f8fbfe;
            border: 1px solid #dce7f1;
            border-radius: 8px;
            padding: 0.6rem 0.8rem;
        }
        .bill-detail-label {
            font-size: 0.72rem;
            text-transform: uppercase;
            font-weight: 700;
            color: #5b7288;
            margin-bottom: 0.15rem;
        }
        .bill-detail-value {
            font-size: 0.92rem;
            font-weight: 600;
            color: #102a43;
            word-break: break-word;
        }
        .bill-summary-strip {
            display: flex;
            flex-wrap: wrap;
            gap: 0.75rem;
        }
        .bill-summary-pill {
            background: #eef5fb;
            border: 1px solid #cde0ef;
            border-radius: 8px;
            padding: 0.45rem 0.85rem;
            font-size: 0.84rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-search mr-2 text-warning"></i>Search Bill
                </h3>
                <small class="text-muted">Search bills by account, invoice, or location and inspect full payment and approval status</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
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

        <!-- SEARCH & FILTER CARD -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-filter mr-2 text-primary"></i>Search Criteria
                </h5>
            </div>
            <asp:Panel ID="pnlSearchBox" runat="server" DefaultButton="btnSearchBill" CssClass="card-body bill-form">
                <div class="row align-items-end">
                    <div class="col-lg-4 col-md-6 mb-3">
                        <label class="font-weight-bold small text-uppercase">Keyword (Bill / Account No, Invoice, Location, Officer)</label>
                        <asp:TextBox ID="txtSearchQuery" runat="server" CssClass="form-control" MaxLength="150"
                            placeholder="Type account no, invoice no, location, phone, or officer..."></asp:TextBox>
                    </div>
                    <div class="col-lg-2 col-md-3 mb-3">
                        <label class="font-weight-bold small text-uppercase">Location</label>
                        <asp:DropDownList ID="ddlSearchLocation" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="col-lg-2 col-md-3 mb-3">
                        <label class="font-weight-bold small text-uppercase">Bill Type</label>
                        <asp:DropDownList ID="ddlSearchBillType" runat="server" CssClass="form-control" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlSearchBillType_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-lg-2 col-md-6 mb-3">
                        <label class="font-weight-bold small text-uppercase">Sub Category</label>
                        <asp:DropDownList ID="ddlSearchSubCategory" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="col-lg-2 col-md-6 mb-3">
                        <label class="font-weight-bold small text-uppercase">Status</label>
                        <asp:DropDownList ID="ddlSearchStatus" runat="server" CssClass="form-control">
                            <asp:ListItem Text="All Statuses" Value="" />
                            <asp:ListItem Text="Payment Complete" Value="Payment Complete" />
                            <asp:ListItem Text="Pending Approval" Value="Pending Approval" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                            <asp:ListItem Text="Pending Payment" Value="Pending Payment" />
                            <asp:ListItem Text="Pending to Certify" Value="Pending to Certify" />
                            <asp:ListItem Text="Inactive" Value="Inactive" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="d-flex flex-wrap">
                    <asp:Button ID="btnSearchBill" runat="server" Text="Search Bill" CssClass="btn btn-primary font-weight-bold px-4 mr-2"
                        OnClick="btnSearchBill_Click" CausesValidation="false" />
                    <asp:Button ID="btnClearSearch" runat="server" Text="Clear Filters" CssClass="btn btn-outline-secondary font-weight-bold px-3"
                        OnClick="btnClearSearch_Click" CausesValidation="false" />
                </div>
            </asp:Panel>
        </div>

        <!-- SEARCH RESULTS -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-file-invoice mr-2 text-primary"></i>Matching Bills
                </h5>
                <span class="badge badge-primary px-3 py-1">
                    <asp:Label ID="lblSearchResultCount" runat="server" Text="0 bills"></asp:Label>
                </span>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvSearchBills" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover table-bordered bill-table mb-0"
                        DataKeyNames="BillRegID" OnRowCommand="gvSearchBills_RowCommand"
                        EmptyDataText="No bills match your search criteria.">
                        <Columns>
                            <asp:BoundField DataField="BillRegID" HeaderText="ID" />
                            <asp:BoundField DataField="LocationDisplay" HeaderText="Location" />
                            <asp:BoundField DataField="TypeName" HeaderText="Bill Type" />
                            <asp:BoundField DataField="SubCategoryName" HeaderText="Sub Category" />
                            <asp:TemplateField HeaderText="Bill / Account Number">
                                <ItemTemplate>
                                    <div class="font-weight-bold"><%# Server.HtmlEncode(Convert.ToString(Eval("AccountNumber"))) %></div>
                                    <div class="small text-muted" runat="server" visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("PhoneNumber"))) %>'>
                                        Tel: <%# Server.HtmlEncode(Convert.ToString(Eval("PhoneNumber"))) %>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CertifyingOfficerDisplay" HeaderText="Certifying Officer" />
                            <asp:BoundField DataField="EndUserDisplay" HeaderText="End User" />
                            <asp:BoundField DataField="PaymentCount" HeaderText="Payments" />
                            <asp:BoundField DataField="TotalPaidAmount" HeaderText="Total Paid (Rs.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="LatestPaymentSummary" HeaderText="Latest Payment / Invoice" />
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class='<%# GetBillStatusBadgeClass(Convert.ToString(Eval("OverallStatus"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("OverallStatus"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkViewBillDetails" runat="server" CommandName="ViewDetails"
                                        CommandArgument='<%# Eval("BillRegID") %>'
                                        CssClass="btn btn-sm btn-outline-primary font-weight-bold" CausesValidation="false">
                                        <i class="fas fa-eye mr-1"></i> View Details
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- SELECTED BILL DETAILS & PAYMENT HISTORY -->
        <asp:Panel ID="pnlBillDetail" runat="server" Visible="false" CssClass="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-info-circle mr-2 text-primary"></i>
                    <asp:Label ID="lblDetailTitle" runat="server"></asp:Label>
                </h5>
                <asp:Button ID="btnCloseDetail" runat="server" Text="Close" CssClass="btn btn-sm btn-outline-secondary font-weight-bold"
                    OnClick="btnCloseDetail_Click" CausesValidation="false" />
            </div>
            <div class="card-body">
                <div class="bill-detail-grid mb-3">
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Bill Reg ID</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetRegId" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Location</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetLocation" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Bill Type &amp; Sub Category</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetCategory" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Bill / Account Number</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetAccount" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Phone Number</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetPhone" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">End User</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetEndUser" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Certifying Officer</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetCertifyingOfficer" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Billing Cycle / Max Limit</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetCycleLimit" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Registration Status</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetRegStatus" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Current Overall Status</div>
                        <div class="bill-detail-value">
                            <asp:Label ID="lblDetOverallStatus" runat="server" />
                        </div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Registered By &amp; Date</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetRegisteredInfo" runat="server" /></div>
                    </div>
                    <div class="bill-detail-box">
                        <div class="bill-detail-label">Remarks</div>
                        <div class="bill-detail-value"><asp:Label ID="lblDetRemarks" runat="server" /></div>
                    </div>
                </div>

                <div class="bill-summary-strip mb-3">
                    <div class="bill-summary-pill">
                        <span class="text-muted">Total Payment Entries:</span>
                        <strong class="ml-1"><asp:Label ID="lblDetPayCount" runat="server" Text="0" /></strong>
                    </div>
                    <div class="bill-summary-pill">
                        <span class="text-muted">Payment Complete:</span>
                        <strong class="ml-1 text-success"><asp:Label ID="lblDetApprovedCount" runat="server" Text="0" /></strong>
                    </div>
                    <div class="bill-summary-pill">
                        <span class="text-muted">Pending Approval:</span>
                        <strong class="ml-1 text-warning"><asp:Label ID="lblDetPendingCount" runat="server" Text="0" /></strong>
                    </div>
                    <div class="bill-summary-pill">
                        <span class="text-muted">Rejected:</span>
                        <strong class="ml-1 text-danger"><asp:Label ID="lblDetRejectedCount" runat="server" Text="0" /></strong>
                    </div>
                    <div class="bill-summary-pill">
                        <span class="text-muted">Total Paid:</span>
                        <strong class="ml-1 text-primary">Rs. <asp:Label ID="lblDetTotalPaid" runat="server" Text="0.00" /></strong>
                    </div>
                </div>

                <h6 class="font-weight-bold text-primary mb-2">
                    <i class="fas fa-receipt mr-1"></i>All Payment Details for This Bill
                </h6>
                <div class="table-responsive">
                    <asp:GridView ID="gvBillPaymentDetails" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover bill-table mb-0"
                        EmptyDataText="No payment entries have been recorded for this bill yet.">
                        <Columns>
                            <asp:BoundField DataField="PaymentBatchID" HeaderText="Batch #" />
                            <asp:BoundField DataField="MasterInvoiceNoDisplay" HeaderText="Invoice No" />
                            <asp:BoundField DataField="ModeFormatDisplay" HeaderText="Mode / Format" />
                            <asp:BoundField DataField="PeriodDisplay" HeaderText="Bill Period" />
                            <asp:BoundField DataField="PaymentDate" HeaderText="Payment Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="NetMonthlyCharge" HeaderText="Charges (Rs.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="TaxAmount" HeaderText="Tax (Rs.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="PaymentsAmount" HeaderText="Paid (Rs.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="PaymentDue" HeaderText="Due (Rs.)" DataFormatString="{0:N2}" />
                            <asp:TemplateField HeaderText="Payment Status">
                                <ItemTemplate>
                                    <span class='<%# GetBillStatusBadgeClass(Convert.ToString(Eval("PaymentStatusLabel"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("PaymentStatusLabel"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SubmittedByDisplay" HeaderText="Submitted By" />
                            <asp:BoundField DataField="DecisionByDisplay" HeaderText="Approved / Rejected By" />
                            <asp:BoundField DataField="ApprovedDate" HeaderText="Decision Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="ApprovalRemarksDisplay" HeaderText="Remarks" />
                            <asp:TemplateField HeaderText="Attachment">
                                <ItemTemplate>
                                    <asp:HyperLink ID="lnkAttachment" runat="server" Target="_blank"
                                        Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("BillImagePath"))) %>'
                                        NavigateUrl='<%# ResolveUrl("~/Bill_Document.ashx?id=" + Eval("PaymentBatchID")) %>'
                                        CssClass="btn btn-xs btn-sm btn-outline-info">
                                        <i class="fas fa-paperclip"></i> View
                                    </asp:HyperLink>
                                    <span runat="server" visible='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("BillImagePath"))) %>' class="text-muted">-</span>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
