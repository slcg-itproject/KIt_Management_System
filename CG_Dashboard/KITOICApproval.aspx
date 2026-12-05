<%@ Page Title="KIT Officer Approval" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="KITOICApproval.aspx.cs" Inherits="CG_Dashboard.KITOICApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .issue-container { background: #f4f6f9; padding: 15px; min-height: 100vh; }
        .panel-card { background:#fff; border-radius:10px; box-shadow:0 3px 12px rgba(0,0,0,0.08); overflow:hidden; margin-bottom:15px; }
        .panel-header { background:linear-gradient(135deg,#0a4b6e 0%,#0d5c85 100%); color:#fff; padding:10px 15px; font-weight:600; }
        .panel-header i { margin-right:8px; }
        .panel-body { padding:12px; }

        .request-row { cursor:pointer; }
        .request-row:hover { background-color:#eef5ff !important; }
        .selected-row { background-color:#cfe2ff !important; font-weight:600; }
        .stock-ok { background-color:#d4edda !important; }
        .stock-partial { background-color:#fff3cd !important; }
        .stock-none { background-color:#f8d7da !important; }
        .print-pending { background-color:#e2d4f7 !important; }

        .item-short { background-color:#f8d7da !important; }
        .item-ok { background-color:#f0fff4 !important; }

        .qty-input { width:80px; text-align:center; }
        .detail-label { font-weight:600; color:#495057; display:inline-block; min-width:130px; }
        .detail-row { padding:4px 0; border-bottom:1px dashed #e9ecef; font-size:14px; }
        .status-badge { padding:4px 10px; border-radius:12px; font-size:12px; font-weight:bold; }
        .badge-WaitforKitOfficerApproval { background:#fd7e14; color:#fff; }
        .badge-KIT_Approved { background:#17a2b8; color:#fff; }
        .badge-Issued { background:#28a745; color:#fff; }
        .badge-KIT_Rejected { background:#dc3545; color:#fff; }

        .legend span { display:inline-block; padding:3px 10px; margin-right:8px; border-radius:4px; font-size:12px; }
        .legend-ok { background:#d4edda; }
        .legend-partial { background:#fff3cd; }
        .legend-none { background:#f8d7da; }
        .legend-print { background:#e2d4f7; }

        .empty-state { text-align:center; padding:40px; color:#999; }
        .filter-bar { margin-bottom:10px; }

        /* Print area — hidden on screen, visible only when printing */
        @media print {
            body * { visibility: hidden; }
            #printArea, #printArea * { visibility: visible; }
            #printArea { position: absolute; left: 0; top: 0; width: 100%; }
            .no-print { display: none !important; }
        }
        .print-shell { background:#fff; padding:30px; border:1px solid #dee2e6; border-radius:8px; margin-top:15px; }
        .print-header { text-align:center; border-bottom:2px solid #0a4b6e; padding-bottom:10px; margin-bottom:20px; }
        .print-header h2 { color:#0a4b6e; margin:0; }
        .print-header small { color:#666; }
        .print-detail-table { width:100%; margin-bottom:20px; }
        .print-detail-table td { padding:4px 10px; font-size:14px; vertical-align:top; }
        .print-detail-table td.label { font-weight:bold; width:180px; color:#495057; }
        .print-items-table { width:100%; border-collapse:collapse; margin-bottom:20px; }
        .print-items-table th { background:#0a4b6e; color:#fff; padding:10px; text-align:left; font-size:13px; }
        .print-items-table td { padding:8px 10px; border-bottom:1px solid #eee; font-size:14px; }
        .sig-block { margin-top:60px; display:flex; justify-content:space-between; }
        .sig-line { width:220px; border-top:1px solid #333; margin-top:60px; text-align:center; padding-top:5px; font-size:13px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="issue-container">
    <div class="container-fluid">
        <div class="row mb-3 no-print">
            <div class="col-12">
                <h3 style="color:#0a4b6e; font-weight:700;"><i class="fas fa-check-double me-2"></i>KIT Officer Approval</h3>
                <hr />
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show no-print">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <div class="row no-print">
            <!-- LEFT: Pending Requests list -->
            <div class="col-md-5">
                <div class="panel-card">
                    <div class="panel-header">
                        <i class="fas fa-list"></i>Pending for Kit Officer Approval
                        <span class="badge bg-light text-dark float-end" id="reqCount" runat="server">0</span>
                    </div>
                    <div class="panel-body">
                        <div class="filter-bar">
                            <input type="text" id="txtSearch" class="form-control form-control-sm"
                                   placeholder="Search by Request ID, NIC, or Name..." onkeyup="filterRequests()" />
                        </div>

                        <div class="legend mb-2">
                            <span class="legend-ok"><i class="fas fa-check"></i> All in stock</span>
                            <span class="legend-partial"><i class="fas fa-exclamation-triangle"></i> Partial</span>
                            <span class="legend-none"><i class="fas fa-times"></i> Not available</span>
                            <span class="legend-print"><i class="fas fa-print"></i> Awaiting print confirmation</span>
                        </div>

                        <div style="max-height:560px; overflow-y:auto;">
                            <asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-sm table-bordered table-hover"
                                DataKeyNames="RequestID"
                                OnRowCommand="gvRequests_RowCommand"
                                OnRowDataBound="gvRequests_RowDataBound"
                                ShowHeaderWhenEmpty="true"
                                EmptyDataText="No pending requests found.">
                                <Columns>
                                    <asp:TemplateField HeaderText="Request ID">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkSelect" runat="server"
                                                Text='<%# Eval("RequestID") %>'
                                                CommandName="SelectRequest"
                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                ForeColor="#0a4b6e" Font-Bold="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FullName" HeaderText="Name" />
                                    <asp:BoundField DataField="RequestDate" HeaderText="Date"
                                        DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="RequestStatus" HeaderText="Status" />
                                    <asp:BoundField DataField="AvailabilitySummary" HeaderText="Stock" />
                                </Columns>
                                <HeaderStyle BackColor="#0a4b6e" ForeColor="White" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RIGHT: Request Details + Approve -->
            <div class="col-md-7">
                <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                    <div class="panel-card">
                        <div class="panel-header"><i class="fas fa-info-circle"></i>Request Information</div>
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="detail-row"><span class="detail-label">Request ID:</span>
                                        <asp:Label ID="lblRequestID" runat="server" Font-Bold="true"></asp:Label></div>
                                    <div class="detail-row"><span class="detail-label">NIC:</span>
                                        <asp:Label ID="lblNIC" runat="server"></asp:Label></div>
                                    <div class="detail-row"><span class="detail-label">Name:</span>
                                        <asp:Label ID="lblFullName" runat="server"></asp:Label></div>
                                    <div class="detail-row"><span class="detail-label">Rank:</span>
                                        <asp:Label ID="lblRank" runat="server"></asp:Label></div>
                                </div>
                                <div class="col-md-6">
                                    <div class="detail-row"><span class="detail-label">Base/Station:</span>
                                        <asp:Label ID="lblBase" runat="server"></asp:Label> /
                                        <asp:Label ID="lblStation" runat="server"></asp:Label></div>
                                    <div class="detail-row"><span class="detail-label">DO:</span>
                                        <asp:Label ID="lblDO" runat="server"></asp:Label></div>
                                    <div class="detail-row"><span class="detail-label">Request Date:</span>
                                        <asp:Label ID="lblRequestDate" runat="server"></asp:Label></div>
                                    <div class="detail-row"><span class="detail-label">Status:</span>
                                        <asp:Label ID="lblStatus" runat="server" CssClass="status-badge"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="panel-card">
                        <div class="panel-header"><i class="fas fa-tshirt"></i>Items — Adjust Approve Qty</div>
                        <div class="panel-body">
                            <div class="alert alert-info mb-3">
                                <i class="fas fa-info-circle"></i>
                                You may <strong>reduce</strong> the approve qty (0 up to the Subject Clerk's proposed qty).
                                Stock is deducted based on the qty you enter.
                            </div>

                            <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered table-sm" EmptyDataText="No items."
                                OnRowDataBound="gvItems_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Code">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hfSizeID" runat="server" Value='<%# Eval("SizeID") %>' />
                                            <asp:Label ID="lblItemCode" runat="server" Text='<%# Eval("ItemCode") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ItemName" HeaderText="Item" />
                                    <asp:BoundField DataField="RequestedQuantity" HeaderText="Req" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="DO_RecommendedQuantity" HeaderText="DO Rec" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="KIT_ApprovedQuantity" HeaderText="Clerk Proposed" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="AvailableStock" HeaderText="Current Stock" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ReusableStock" HeaderText="Reused stock" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ProposedReusedQuantity" HeaderText="Clerk reused" ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Approve Qty" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtApproveQty" runat="server" CssClass="form-control form-control-sm qty-input"
                                                Text='<%# Eval("SuggestedApproveQty") %>' TextMode="Number" min="0" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve reused" ItemStyle-HorizontalAlign="Center"><ItemTemplate>
                                        <asp:TextBox ID="txtApproveReusedQty" runat="server" CssClass="form-control form-control-sm qty-input"
                                            Text='<%# Eval("SuggestedReusedQty") %>' TextMode="Number" min="0" />
                                    </ItemTemplate></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Note">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemStatus" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle BackColor="#0a4b6e" ForeColor="White" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="panel-card">
                        <div class="panel-header"><i class="fas fa-comment"></i>Remarks</div>
                        <div class="panel-body">
                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control"
                                TextMode="MultiLine" Rows="2" placeholder="Optional remarks..."></asp:TextBox>
                        </div>
                    </div>

                    <div class="text-end mb-3">
                        <asp:Button ID="btnApprove" runat="server" CssClass="btn btn-success btn-lg"
                            Text="Approve &amp; Print" OnClick="btnApprove_Click" />
                        <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-lg"
                            Text="Reject" OnClick="btnReject_Click" />
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlNoSelection" runat="server">
                    <div class="panel-card">
                        <div class="empty-state">
                            <i class="fas fa-hand-pointer fa-3x mb-3" style="color:#0a4b6e;"></i>
                            <h5>Select a request from the list to approve and print</h5>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <!-- ============================================================ -->
        <!-- PRINT AREA — hidden by default, shown after approval -->
        <!-- ============================================================ -->
        <asp:Panel ID="pnlPrint" runat="server" Visible="false">
            <div id="printArea">
                <div class="print-shell">
                    <div class="print-header">
                        <h2><i class="fas fa-tshirt"></i> Uniform Issue Note</h2>
                        <small>Sri Lanka Coast Guard — CG Dashboard</small>
                    </div>

                    <table class="print-detail-table">
                        <tr>
                            <td class="label">Issue Reference:</td>
                            <td><asp:Label ID="lblPrintIssueRef" runat="server"></asp:Label></td>
                            <td class="label">Request ID:</td>
                            <td><asp:Label ID="lblPrintRequestID" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="label">Issue Date:</td>
                            <td><asp:Label ID="lblPrintIssueDate" runat="server"></asp:Label></td>
                            <td class="label">Approved Date:</td>
                            <td><asp:Label ID="lblPrintApprovedDate" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="label">Personnel Name:</td>
                            <td><asp:Label ID="lblPrintFullName" runat="server"></asp:Label></td>
                            <td class="label">NIC:</td>
                            <td><asp:Label ID="lblPrintNIC" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="label">Rank:</td>
                            <td><asp:Label ID="lblPrintRank" runat="server"></asp:Label></td>
                            <td class="label">Base / Station:</td>
                            <td><asp:Label ID="lblPrintBase" runat="server"></asp:Label> /
                                <asp:Label ID="lblPrintStation" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="label">Divisional Officer:</td>
                            <td><asp:Label ID="lblPrintDO" runat="server"></asp:Label></td>
                            <td class="label">Subject Clerk:</td>
                            <td><asp:Label ID="lblPrintClerk" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="label">Kit Officer:</td>
                            <td colspan="3"><asp:Label ID="lblPrintKIT" runat="server"></asp:Label></td>
                        </tr>
                    </table>

                    <asp:GridView ID="gvPrintItems" runat="server" AutoGenerateColumns="false"
                        CssClass="print-items-table" GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                            <asp:BoundField DataField="ItemName" HeaderText="Item" />
                            <asp:BoundField DataField="IssuedQuantity" HeaderText="Qty" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="TotalPrice" HeaderText="Total" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                    </asp:GridView>

                    <div class="sig-block">
                        <div><div class="sig-line">Issued By (Subject Clerk)</div></div>
                        <div><div class="sig-line">Received By</div></div>
                        <div><div class="sig-line">Kit Officer (Approved)</div></div>
                    </div>
                </div>
            </div>

            <div class="text-center mt-3 no-print">
                <asp:Button ID="btnDoPrint" runat="server" CssClass="btn btn-primary btn-lg"
                    Text="Print" OnClientClick="triggerPrint(); return false;" />
                <asp:Button ID="btnConfirmPrinted" runat="server" CssClass="btn btn-success btn-lg"
                    Text="Confirm Print Completed" OnClick="btnConfirmPrinted_Click" />
                <asp:Button ID="btnCancelPrint" runat="server" CssClass="btn btn-secondary btn-lg"
                    Text="Cancel" OnClick="btnCancelPrint_Click" />
            </div>
        </asp:Panel>
    </div>
</div>

<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
<script type="text/javascript">
    function filterRequests() {
        var filter = document.getElementById('txtSearch').value.toUpperCase();
        var grid = document.getElementById('<%= gvRequests.ClientID %>');
        if (!grid) return;
        var rows = grid.getElementsByTagName('tr');
        for (var i = 1; i < rows.length; i++) {
            var txt = rows[i].textContent || rows[i].innerText;
            rows[i].style.display = txt.toUpperCase().indexOf(filter) > -1 ? '' : 'none';
        }
    }

    function triggerPrint() {
        window.print();
    }

    function showSuccessMessage(msg) {
        Swal.fire({ icon: 'success', title: 'Success!', text: msg, timer: 2500,
            showConfirmButton: false, position: 'top-end', toast: true });
    }
    function showErrorMessage(msg) {
        Swal.fire({ icon: 'error', title: 'Error!', text: msg, showConfirmButton: true });
    }
</script>
</asp:Content>
