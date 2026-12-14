<%@ Page Title="Grant Bill Approval - Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Approval.aspx.cs" Inherits="CG_Dashboard.Bill_Approval" MaintainScrollPositionOnPostback="true" %>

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
        .img-preview-box {
            border: 1px dashed #9fb6ca;
            border-radius: 10px;
            background: #f8fbfe;
            min-height: 180px;
            display: flex;
            align-items: center;
            justify-content: center;
            overflow: hidden;
            padding: 12px;
        }
        .img-preview-box img {
            max-width: 100%;
            max-height: 360px;
        }
        .bill-notif-wrap {
            position: relative;
        }
        .bill-notif-btn {
            position: relative;
            background: #ffffff;
            border: 1px solid #c5d4e2;
            border-radius: 8px;
            color: #0d3b66;
            padding: 0.35rem 0.65rem;
            font-weight: 700;
            line-height: 1.2;
        }
        .bill-notif-btn:hover {
            background: #f3f7fb;
            color: #0d3b66;
        }
        .bill-notif-badge {
            font-size: 0.7rem;
            margin-left: 4px;
            vertical-align: middle;
        }
        .bill-notif-menu {
            display: none;
            position: absolute;
            right: 0;
            top: calc(100% + 6px);
            min-width: 340px;
            max-width: 400px;
            z-index: 2050;
            background: #ffffff;
            border: 1px solid #c5d4e2;
            border-radius: 12px;
            box-shadow: 0 10px 28px rgba(13, 59, 102, 0.18);
            overflow: hidden;
        }
        .bill-notif-header {
            background: linear-gradient(135deg, #0d3b66 0%, #1b7fa8 100%);
            color: #ffffff;
            padding: 0.6rem 0.85rem;
            font-size: 0.85rem;
            font-weight: 700;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .bill-notif-list {
            max-height: 320px;
            overflow-y: auto;
        }
        .bill-notif-item {
            display: block;
            padding: 0.6rem 0.85rem;
            border-bottom: 1px solid #eef3f8;
            text-decoration: none !important;
            color: #1f3b57;
            background: #ffffff;
        }
        .bill-notif-item:last-child {
            border-bottom: 0;
        }
        .bill-notif-item:hover {
            background: #f3f7fb;
            color: #0d3b66;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-3 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-check-double mr-2 text-warning"></i>Grant Bill Approval
                </h3>
                <small class="text-muted">Review, verify, approve, or reject submitted bill payments</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <div class="bill-notif-wrap mr-2" id="billNotifWrap">
                    <button type="button" id="btnBillNotifBell" class="btn btn-sm bill-notif-btn shadow-sm"
                        onclick="return toggleBillNotifMenu(event);" aria-haspopup="true" aria-expanded="false"
                        title="Pending Bills to Approve / Certify">
                        <i class="fas fa-bell text-warning"></i>
                        <asp:Label ID="lblBillNotifBadge" runat="server" CssClass="badge badge-secondary badge-pill bill-notif-badge" Text="0"></asp:Label>
                    </button>
                    <div id="billNotifMenu" class="bill-notif-menu">
                        <div class="bill-notif-header">
                            <span><i class="fas fa-bell mr-1"></i> Pending Bills to Approve / Certify</span>
                            <asp:Label ID="lblBillNotifSummary" runat="server" CssClass="badge badge-light text-dark"></asp:Label>
                        </div>
                        <div class="bill-notif-list">
                            <asp:Repeater ID="rptBillNotifItems" runat="server" OnItemCommand="rptBillNotifItems_ItemCommand">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkReviewNotifBatch" runat="server" CausesValidation="false"
                                        CommandName="ReviewBatch" CommandArgument='<%# Eval("PaymentBatchID") %>'
                                        CssClass="bill-notif-item">
                                        <div class="d-flex justify-content-between align-items-center mb-1">
                                            <span class="font-weight-bold small">
                                                #<%# Eval("PaymentBatchID") %> &middot; <%# Server.HtmlEncode(Convert.ToString(Eval("TypeName"))) %> (<%# Server.HtmlEncode(Convert.ToString(Eval("SubCategoryName"))) %>)
                                            </span>
                                            <span class="badge badge-warning text-dark"><%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStageDisplay"))) %></span>
                                        </div>
                                        <div class="d-flex justify-content-between align-items-center small text-muted">
                                            <span>Inv: <%# Server.HtmlEncode(Convert.ToString(Eval("MasterInvoiceNo"))) %> &middot; <%# Server.HtmlEncode(Convert.ToString(Eval("BillPeriodDisplay"))) %></span>
                                            <strong class="text-primary">Rs. <%# Convert.ToDecimal(Eval("TotalPaymentDue")).ToString("N2") %></strong>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Panel ID="pnlBillNotifEmpty" runat="server" Visible="false" CssClass="p-3 text-center text-muted small">
                                <i class="fas fa-check-circle text-success mr-1"></i> No pending bills awaiting approval or certification.
                            </asp:Panel>
                        </div>
                    </div>
                </div>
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

        <asp:Panel ID="pnlApprovingOfficersBanner" runat="server" CssClass="alert alert-info shadow-sm mb-3 d-flex justify-content-between align-items-center flex-wrap">
            <div class="mb-2 mb-md-0">
                <div class="font-weight-bold small text-uppercase mb-1">
                    <i class="fas fa-user-check mr-1"></i> Designated Approving Officers
                </div>
                <div class="small">
                    <asp:Label ID="lblDesignatedApprovers" runat="server"></asp:Label>
                </div>
            </div>
            <div class="d-flex align-items-center flex-wrap">
                <asp:Label ID="lblCurrentUserApproverStatus" runat="server" CssClass="badge badge-primary px-3 py-2 mr-2"></asp:Label>
                <asp:HyperLink ID="lnkBannerOfficerSetup" runat="server" NavigateUrl="~/Bill_Officer_Setup.aspx" CssClass="btn btn-sm btn-outline-primary font-weight-bold" Visible="false">
                    <i class="fas fa-user-cog mr-1"></i> Manage Officers
                </asp:HyperLink>
            </div>
        </asp:Panel>

        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-2 mb-md-0 bill-section-title">
                    <i class="fas fa-clipboard-check mr-2 text-primary"></i>Bill Payment Approval Queue
                </h5>
                <div class="d-flex flex-wrap align-items-center">
                    <asp:DropDownList ID="ddlApprovalFilter" runat="server" CssClass="form-control form-control-sm mr-2" Style="width:160px;"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlApprovalFilter_SelectedIndexChanged">
                        <asp:ListItem Text="Pending" Value="Pending" Selected="True" />
                        <asp:ListItem Text="Approved" Value="Approved" />
                        <asp:ListItem Text="Rejected" Value="Rejected" />
                        <asp:ListItem Text="All Statuses" Value="All" />
                    </asp:DropDownList>
                    <input type="text" id="txtApprovalSearch" class="form-control form-control-sm" style="width:240px;"
                           placeholder="Search invoice, type, sub-category..." oninput="filterApprovalGrid();" />
                </div>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvApprovalQueue" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-bordered bill-table mb-0"
                        DataKeyNames="PaymentBatchID" OnRowCommand="gvApprovalQueue_RowCommand" OnRowDataBound="gvApprovalQueue_RowDataBound"
                        EmptyDataText="No bill payments found for the selected status.">
                        <Columns>
                            <asp:BoundField DataField="PaymentBatchID" HeaderText="ID" />
                            <asp:BoundField DataField="PaymentMode" HeaderText="Mode" />
                            <asp:BoundField DataField="MasterInvoiceNo" HeaderText="Invoice Number" />
                            <asp:BoundField DataField="TypeName" HeaderText="Bill Type" />
                            <asp:BoundField DataField="SubCategoryName" HeaderText="Sub Category" />
                            <asp:BoundField DataField="BillPeriodDisplay" HeaderText="Bill Period" />
                            <asp:BoundField DataField="ItemCount" HeaderText="Bills" />
                            <asp:BoundField DataField="TotalPaymentDue" HeaderText="Total Due / Charges" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="TotalNetCharge" HeaderText="Total Payment" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="CreatedBy" HeaderText="Submitted By" />
                            <asp:TemplateField HeaderText="Approval">
                                <ItemTemplate>
                                    <span class='<%# GetStatusBadgeClass(Convert.ToString(Eval("ApprovalStatus"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStageDisplay"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkReview" runat="server" CommandName="ReviewBatch" CommandArgument='<%# Eval("PaymentBatchID") %>'
                                        CssClass="btn btn-sm btn-outline-primary font-weight-bold mr-1" CausesValidation="false">
                                        <i class="fas fa-eye"></i> Review
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- REVIEW & GRANT APPROVAL PANEL -->
        <asp:Panel ID="pnlReviewDetail" runat="server" Visible="false" CssClass="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <h5 class="mb-0 bill-section-title">
                    <i class="fas fa-file-signature mr-2 text-primary"></i>
                    <asp:Label ID="lblReviewTitle" runat="server"></asp:Label>
                </h5>
                <asp:Button ID="btnCloseReview" runat="server" Text="Close" CssClass="btn btn-sm btn-outline-secondary font-weight-bold" OnClick="btnCloseReview_Click" CausesValidation="false" />
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfReviewBatchId" runat="server" />
                <div class="table-responsive mb-3">
                    <asp:GridView ID="gvReviewItems" runat="server" AutoGenerateColumns="true" CssClass="table table-sm table-bordered bill-table mb-0"></asp:GridView>
                </div>

                <asp:Panel ID="pnlReviewAttachment" runat="server" Visible="false" CssClass="mb-3 border-top pt-3">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <h6 class="font-weight-bold text-primary mb-0"><i class="fas fa-paperclip mr-1"></i> Attached Bill File</h6>
                        <asp:HyperLink ID="lnkReviewOpenFile" runat="server" Target="_blank" CssClass="btn btn-sm btn-outline-info" Text="Open in New Tab" />
                    </div>
                    <div class="img-preview-box">
                        <asp:Image ID="imgReviewBill" runat="server" AlternateText="Bill Photo" Visible="false" />
                        <iframe id="frmReviewPdf" runat="server" visible="false" style="width:100%; height:440px; border:0;"></iframe>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlApprovalSteps" runat="server" CssClass="mb-3 border-top pt-3">
                    <h6 class="font-weight-bold text-primary mb-2">
                        <i class="fas fa-tasks mr-1"></i>Approval Level Progress
                    </h6>
                    <div class="table-responsive">
                        <asp:GridView ID="gvReviewApprovalSteps" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-sm table-bordered bill-table mb-0">
                            <Columns>
                                <asp:BoundField DataField="LevelLabel" HeaderText="Level" />
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <span class='<%# GetStatusBadgeClass(Convert.ToString(Eval("StepStatus"))) %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("StepStatus"))) %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="OfficerDisplay" HeaderText="Officer / Assigned" />
                                <asp:BoundField DataField="DecisionDateDisplay" HeaderText="Decision Date" />
                                <asp:BoundField DataField="RemarksDisplay" HeaderText="Remarks" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlDecisionControls" runat="server" CssClass="border-top pt-3">
                    <asp:Label ID="lblDecisionNotice" runat="server" Visible="false" CssClass="small font-weight-bold text-danger d-block mb-2"></asp:Label>
                    <div class="row align-items-end">
                        <div class="col-md-6 mb-2 mb-md-0">
                            <label class="font-weight-bold small text-uppercase">Approval Remarks</label>
                            <asp:TextBox ID="txtApprovalRemarks" runat="server" CssClass="form-control" MaxLength="500" placeholder="Optional approval or rejection remarks"></asp:TextBox>
                        </div>
                        <div class="col-md-6 d-flex flex-wrap">
                            <asp:Button ID="btnApproveBatch" runat="server" Text="Grant Approval" CssClass="btn btn-success font-weight-bold px-4 mr-2"
                                OnClick="btnApproveBatch_Click" OnClientClick="return confirm('Approve this bill payment?');" />
                            <asp:Button ID="btnRejectBatch" runat="server" Text="Reject" CssClass="btn btn-danger font-weight-bold px-4"
                                OnClick="btnRejectBatch_Click" OnClientClick="return confirm('Reject this bill payment?');" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </asp:Panel>

        <!-- BILL APPROVAL HISTORY -->
        <div class="card bill-card shadow-sm mb-4">
            <div class="card-header py-3 d-flex justify-content-between align-items-center flex-wrap">
                <div class="d-flex align-items-center mb-2 mb-md-0">
                    <h5 class="mb-0 bill-section-title mr-2">
                        <i class="fas fa-history mr-2 text-primary"></i>Bill Approval History
                    </h5>
                    <span class="badge badge-primary px-2 py-1"><asp:Label ID="lblHistoryCount" runat="server" Text="0"></asp:Label> record(s)</span>
                </div>
                <div class="d-flex flex-wrap align-items-center">
                    <asp:DropDownList ID="ddlHistoryFilter" runat="server" CssClass="form-control form-control-sm mr-2" Style="width:160px;"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlHistoryFilter_SelectedIndexChanged">
                        <asp:ListItem Text="All Decisions" Value="All" Selected="True" />
                        <asp:ListItem Text="Final Approved Only" Value="Approved" />
                        <asp:ListItem Text="In Progress (Partial Level)" Value="Pending" />
                        <asp:ListItem Text="Rejected Only" Value="Rejected" />
                    </asp:DropDownList>
                    <input type="text" id="txtHistorySearch" class="form-control form-control-sm" style="width:240px;"
                           placeholder="Search invoice, type, approver..." oninput="filterHistoryGrid();" />
                </div>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvApprovalHistory" runat="server" AutoGenerateColumns="false" CssClass="table table-hover table-bordered bill-table mb-0"
                        DataKeyNames="PaymentBatchID" OnRowCommand="gvApprovalHistory_RowCommand" OnRowDataBound="gvApprovalHistory_RowDataBound"
                        EmptyDataText="No approved or rejected bill payments recorded yet.">
                        <Columns>
                            <asp:BoundField DataField="PaymentBatchID" HeaderText="ID" />
                            <asp:BoundField DataField="PaymentMode" HeaderText="Mode" />
                            <asp:BoundField DataField="MasterInvoiceNo" HeaderText="Invoice Number" />
                            <asp:BoundField DataField="TypeName" HeaderText="Bill Type" />
                            <asp:BoundField DataField="SubCategoryName" HeaderText="Sub Category" />
                            <asp:BoundField DataField="BillPeriodDisplay" HeaderText="Bill Period" />
                            <asp:BoundField DataField="ItemCount" HeaderText="Bills" />
                            <asp:BoundField DataField="TotalNetCharge" HeaderText="Total Payment" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="CreatedBy" HeaderText="Submitted By" />
                            <asp:TemplateField HeaderText="Decision">
                                <ItemTemplate>
                                    <span class='<%# GetStatusBadgeClass(Convert.ToString(Eval("ApprovalStatus"))) %>'>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStageDisplay"))) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="ApprovedByDisplay" HeaderText="Approved / Rejected By" />
                            <asp:BoundField DataField="ApprovedDate" HeaderText="Decision Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="ApprovalRemarksDisplay" HeaderText="Remarks" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkViewHistory" runat="server" CommandName="ReviewBatch" CommandArgument='<%# Eval("PaymentBatchID") %>'
                                        CssClass="btn btn-sm btn-outline-primary font-weight-bold" CausesValidation="false">
                                        <i class="fas fa-eye"></i> View
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function toggleBillNotifMenu(e) {
            if (e) { e.preventDefault(); e.stopPropagation(); }
            var menu = document.getElementById('billNotifMenu');
            var btn = document.getElementById('btnBillNotifBell');
            if (!menu) return false;
            var isOpen = menu.style.display === 'block';
            menu.style.display = isOpen ? 'none' : 'block';
            if (btn) btn.setAttribute('aria-expanded', isOpen ? 'false' : 'true');
            return false;
        }

        document.addEventListener('click', function (ev) {
            var menu = document.getElementById('billNotifMenu');
            var wrap = document.getElementById('billNotifWrap');
            var btn = document.getElementById('btnBillNotifBell');
            if (!menu || menu.style.display !== 'block') return;
            if (wrap && !wrap.contains(ev.target)) {
                menu.style.display = 'none';
                if (btn) btn.setAttribute('aria-expanded', 'false');
            }
        });

        function filterApprovalGrid() {
            var input = document.getElementById('txtApprovalSearch');
            var gv = document.getElementById('<%= gvApprovalQueue.ClientID %>');
            if (!input || !gv) return;
            var q = input.value.trim().toLowerCase();
            var rows = gv.querySelectorAll('tbody tr[data-app-row="1"]');
            for (var i = 0; i < rows.length; i++) {
                var txt = (rows[i].getAttribute('data-search') || '').toLowerCase();
                rows[i].style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            }
        }

        function filterHistoryGrid() {
            var input = document.getElementById('txtHistorySearch');
            var gv = document.getElementById('<%= gvApprovalHistory.ClientID %>');
            if (!input || !gv) return;
            var q = input.value.trim().toLowerCase();
            var rows = gv.querySelectorAll('tbody tr[data-hist-row="1"]');
            for (var i = 0; i < rows.length; i++) {
                var txt = (rows[i].getAttribute('data-search') || '').toLowerCase();
                rows[i].style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            }
        }
    </script>
</asp:Content>
