<%@ Page Title="Bar Purchase Approval" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bar_Purchase_Approval.aspx.cs" Inherits="CG_Dashboard.Bar_Purchase_Approval" %>
<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .bar-approval-wrap { max-width: 1200px; margin: 0 auto; }
        .bar-approval-label { display: block; font-size: .9rem; font-weight: 600; color: #334e68; margin-bottom: 6px; }
        .bar-approval-wrap .form-control { width: 100%; border-radius: 6px; }
        .bar-approval-dl dt { color: #486581; font-weight: 600; }
        .bar-approval-dl dd { color: #102a43; margin-bottom: .5rem; }
    </style>
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-3 px-lg-4 bar-approval-wrap">
        <div class="d-flex flex-wrap justify-content-between align-items-center mb-3">
            <h2 class="mb-2 mb-md-0">Stock On-Charge Review</h2>
            <div class="d-flex flex-wrap align-items-center">
                <a id="lnkBackToDashboard" href="Officers_Bar_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Bar Management System">
                    <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
                </a>
                <asp:HyperLink ID="lnkBackToQueue" runat="server" CssClass="btn btn-outline-secondary btn-sm mr-2" Text="Back to Authorization Queue" Visible="false" />
                <asp:HyperLink ID="lnkBackToOncharge" runat="server" CssClass="btn btn-outline-secondary btn-sm" Text="Back to Oncharge" />
            </div>
        </div>
        <asp:Label ID="lblStatus" runat="server" CssClass="d-block alert alert-info mb-3" />
        <asp:Label ID="lblActionError" runat="server" Visible="false" CssClass="alert alert-danger d-block mb-3" />
        <div class="card shadow-sm mb-3">
            <div class="card-header font-weight-bold bg-light">Invoice Summary</div>
            <div class="card-body">
                <asp:Literal ID="litPurchase" runat="server" />
            </div>
        </div>
        <div class="card shadow-sm mb-3">
            <div class="card-header font-weight-bold bg-light">Line Items</div>
            <div class="table-responsive">
                <asp:GridView ID="gvPurchaseLines" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered mb-0">
                    <Columns>
                        <asp:BoundField DataField="ItemCode" HeaderText="Item Code" HtmlEncode="true" />
                        <asp:BoundField DataField="ItemName" HeaderText="Product" HtmlEncode="true" />
                        <asp:BoundField DataField="ReceivedQuantity" HeaderText="Received Qty" />
                        <asp:BoundField DataField="PurchaseUnit" HeaderText="Purchase Unit" HtmlEncode="true" />
                        <asp:BoundField DataField="StockUnitsReceived" HeaderText="Stock to Add" />
                        <asp:BoundField DataField="SalesUnit" HeaderText="Sales Unit" HtmlEncode="true" />
                        <asp:BoundField DataField="UnitCostPrice" HeaderText="Cost / Unit (Rs.)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="SellingPricePerSalesUnit" HeaderText="Selling Price / Sales Unit (Rs.)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="SubTotal" HeaderText="Line Total (Rs.)" DataFormatString="{0:N2}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <asp:Panel ID="pnlSelfSubmitNotice" runat="server" Visible="false" CssClass="alert alert-info mb-3">
            <div class="font-weight-bold mb-1">
                <i class="fas fa-lock mr-1"></i> Authorize / Reject Locked for Submitter (Awaiting Authorizing Officer Review)
            </div>
            <div>You submitted this stock on-charge entry. Under separation-of-duties rules, the submitter cannot authorize or reject their own submission — a different assigned bar officer must sign in and review it.</div>
            <div class="mt-2 pt-2 border-top border-info">
                <asp:Literal ID="litDesignatedOfficersNotice" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlNoActionPermissionNotice" runat="server" Visible="false" CssClass="alert alert-secondary mb-3">
            <div class="font-weight-bold mb-1">
                <i class="fas fa-eye mr-1"></i> View-Only Access (Authorization Decision Locked)
            </div>
            <div>Your account does not have <strong>Authorize / Reject</strong> permission for this bar's Stock Authorization page. Contact an Administrator to assign you as a Full Authorizer if you need to decide pending stock entries.</div>
            <div class="mt-2 pt-2 border-top">
                <asp:Literal ID="litReadOnlyOfficersNotice" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlDecision" runat="server" Visible="false" CssClass="card shadow-sm mb-4">
            <div class="card-header font-weight-bold bg-light">Authorization Decision</div>
            <div class="card-body">
                <label for="<%= txtReason.ClientID %>" class="bar-approval-label">Remarks / Rejection reason (required when rejecting)</label>
                <asp:TextBox ID="txtReason" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="3" MaxLength="500" placeholder="Enter rejection reason or optional remarks..." />
                <div class="d-flex flex-wrap">
                    <asp:Button ID="btnApprove" runat="server" Text="Authorize Stock" CssClass="btn btn-success mr-2 mb-2" OnClick="btnApprove_Click" OnClientClick="return confirm('Authorize this stock on-charge and update available stock?');" />
                    <asp:Button ID="btnReject" runat="server" Text="Reject Stock" CssClass="btn btn-danger mb-2" OnClick="btnReject_Click" OnClientClick="return validateRejectReason();" />
                </div>
            </div>
        </asp:Panel>
    </div>
    <script type="text/javascript">
        function validateRejectReason() {
            var box = document.getElementById('<%= txtReason.ClientID %>');
            if (box && box.value.trim().length === 0) {
                alert('Please enter a rejection reason before rejecting this stock on-charge.');
                box.focus();
                return false;
            }
            return confirm('Reject this stock on-charge?');
        }
    </script>
</asp:Content>
