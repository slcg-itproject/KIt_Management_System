<%@ Page Title="Issue Uniform Kit" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Uniform_Issue.aspx.cs" Inherits="CG_Dashboard.Uniform_Issue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .issue-container { background: #f4f6f9; padding: 0; min-width: 0; }
        .panel-card { background: #fff; border-radius: 10px; box-shadow: 0 3px 12px rgba(0,0,0,0.08); overflow: hidden; }
        .panel-header { background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%); color: #fff; padding: 10px 15px; font-weight: 600; }
        .panel-header i { margin-right: 8px; }
        .panel-body { padding: 12px; }

        .request-row { cursor: pointer; }
        .request-row:hover { background-color: #eef5ff !important; }
        .selected-row { background-color: #cfe2ff !important; font-weight: 600; }
        .stock-ok { background-color: #d4edda !important; }
        .stock-partial { background-color: #fff3cd !important; }
        .stock-none { background-color: #f8d7da !important; }

        .item-short { background-color: #f8d7da !important; }
        .item-ok { background-color: #f0fff4 !important; }
        .item-locked { background-color: #e2e3e5 !important; }

        .qty-input { width: 65px; text-align: center; }
        .detail-label { font-weight: 600; color: #495057; display: inline-block; min-width: 120px; }
        .detail-row { padding: 4px 0; border-bottom: 1px dashed #e9ecef; font-size: 14px; }
        .status-badge { padding: 4px 10px; border-radius: 12px; font-size: 12px; font-weight: bold; }
        .badge-Pending { background: #ffc107; color: #000; }
        .badge-DO_Recommended { background: #17a2b8; color: #fff; }
        .badge-Issued { background: #28a745; color: #fff; }
        .badge-Rejected { background: #dc3545; color: #fff; }
        .badge-WaitforKitOfficerApproval { background: #fd7e14; color: #fff; }
        .badge-KIT_Approved { background: #28a745; color: #fff; }

        .legend span { display: inline-block; padding: 3px 10px; margin-right: 8px; border-radius: 4px; font-size: 12px; }
        .legend-ok { background: #d4edda; }
        .legend-partial { background: #fff3cd; }
        .legend-none { background: #f8d7da; }

        .empty-state { text-align: center; padding: 40px; color: #999; }
        .filter-bar { margin-bottom: 10px; }

        .modal-header-primary {
            background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%);
            color: white;
            border-radius: 15px 15px 0 0;
        }
        #rblAuthPersonnel { list-style: none; padding: 0; margin: 0; }
        #rblAuthPersonnel li {
            padding: 12px 15px;
            border: 2px solid #e2e8f0;
            border-radius: 10px;
            margin-bottom: 8px;
            transition: all 0.2s;
            cursor: pointer;
        }
        #rblAuthPersonnel li:hover { border-color: #667eea; background: #f7fafc; }
        #rblAuthPersonnel li.selected { border-color: #667eea; background: #ebf4ff; }
        #rblAuthPersonnel input[type="radio"] { margin-right: 12px; accent-color: #667eea; transform: scale(1.1); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="issue-container">
    <div class="container-fluid">
        <div class="row mb-3">
            <div class="col-12">
                <h3 style="color:#0a4b6e; font-weight:700;"><i class="fas fa-box-open me-2"></i>Uniform Kit Issue</h3>
                <hr />
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <div class="row">
            <!-- LEFT: Request List -->
            <div class="col-md-5">
                <div class="panel-card">
                    <div class="panel-header">
                        <i class="fas fa-list"></i>Pending Uniform Requests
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

            <!-- RIGHT: Details + Issue -->
            <div class="col-md-7">
                <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                    <div class="panel-card mb-3">
                        <div class="panel-header"><i class="fas fa-info-circle"></i>Request Details</div>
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

                    <div class="panel-card mb-3">
                        <div class="panel-header"><i class="fas fa-tshirt"></i>Request Items &amp; Stock Availability</div>
                        <div class="panel-body">
                            <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered table-sm"
                                EmptyDataText="No items in this request."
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
                                    <asp:BoundField DataField="AvailableStock" HeaderText="Stock" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ReusableStock" HeaderText="Reused stock" ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Issue Qty" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtIssueQty" runat="server" CssClass="form-control form-control-sm qty-input"
                                                Text='<%# Eval("SuggestedIssueQty") %>' TextMode="Number" min="0" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Reused qty" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate><asp:TextBox ID="txtReusedQty" runat="server" CssClass="form-control form-control-sm qty-input"
                                            Text='<%# Eval("SuggestedReusedQty") %>' TextMode="Number" min="0" /></ItemTemplate>
                                    </asp:TemplateField>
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

                    <div class="panel-card mb-3">
                        <div class="panel-header"><i class="fas fa-comment"></i>Remarks</div>
                        <div class="panel-body">
                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control"
                                TextMode="MultiLine" Rows="2" placeholder="Optional remarks..."></asp:TextBox>
                        </div>
                    </div>

                    <div class="text-end mb-4">
                        <asp:Button ID="btnIssue" runat="server" CssClass="btn btn-success btn-lg"
                            Text="Issue Items" OnClick="btnIssue_Click" />
                        <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-lg"
                            Text="Reject Request" OnClick="btnReject_Click" />
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlNoSelection" runat="server">
                    <div class="panel-card">
                        <div class="empty-state">
                            <i class="fas fa-hand-pointer fa-3x mb-3" style="color:#0a4b6e;"></i>
                            <h5>Select a request from the list to begin issuing items</h5>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</div>

<!-- AUTHORIZATION PERSONNEL MODAL -->
<div class="modal fade" id="selectAuthModal" tabindex="-1" role="dialog">
    <div class="modal-dialog modal-md" role="document">
        <div class="modal-content">
            <div class="modal-header modal-header-primary">
                <h5 class="modal-title"><i class="fas fa-user-shield me-2"></i> Select Kit Officer</h5>
                <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body" style="padding: 25px;">
                <p class="text-muted mb-3">
                    Select the Kit Officer to approve this issue. Their NIC and name will be recorded as
                    <strong>KITOIC_NIC</strong> / <strong>KITOIC_Name</strong> on the request.
                    The request will then move to <em>Wait for Kit Officer Approval</em>.
                    <strong>Stock will only be deducted after the Kit Officer approves.</strong>
                </p>

                <asp:RadioButtonList ID="rblAuthPersonnel" runat="server"
                    CssClass="list-group"
                    DataTextField="DisplayName"
                    DataValueField="NationalID">
                </asp:RadioButtonList>

                <div id="divNoAuthPersonnel" runat="server" visible="false" class="alert alert-warning mt-3">
                    <i class="fas fa-exclamation-triangle me-2"></i>
                    <strong>No active authorization personnel found.</strong> Please add authorized personnel first.
                </div>
            </div>
            <div class="modal-footer" style="padding: 15px 25px; border-top: 1px solid #edf2f7;">
                <button type="button" class="btn btn-secondary" data-dismiss="modal">
                    <i class="fas fa-times"></i> Cancel
                </button>
                <asp:Button ID="btnConfirmIssue" runat="server" Text="Confirm Issue"
                    CssClass="btn btn-success" OnClick="btnConfirmIssue_Click" />
            </div>
        </div>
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

    $(document).on('click', '#rblAuthPersonnel li', function () {
        $(this).find('input[type="radio"]').prop('checked', true);
        $('#rblAuthPersonnel li').removeClass('selected');
        $(this).addClass('selected');
    });

    function showSuccessMessage(msg) {
        Swal.fire({
            icon: 'success',
            title: 'Success!',
            text: msg,
            timer: 2500,
            showConfirmButton: false,
            position: 'top-end',
            toast: true
        });
    }

    function showErrorMessage(msg) {
        Swal.fire({ icon: 'error', title: 'Error!', text: msg, showConfirmButton: true });
    }
</script>
</asp:Content>
