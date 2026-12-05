<%@ Page Title="Uniform Issue History" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="UniformHistory.aspx.cs" Inherits="CG_Dashboard.UniformHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .history-container { background:#f4f6f9; padding:15px; min-height:100vh; }
        .panel-card { background:#fff; border-radius:10px; box-shadow:0 3px 12px rgba(0,0,0,0.08); overflow:hidden; margin-bottom:20px; }
        .panel-header { background:linear-gradient(135deg,#0a4b6e 0%,#0d5c85 100%); color:#fff; padding:10px 15px; font-weight:600; }
        .panel-header i { margin-right:8px; }
        .panel-body { padding:15px; }

        .filter-row .form-label { font-size:13px; font-weight:600; color:#495057; margin-bottom:4px; }
        .filter-row .form-control { border:2px solid #e2e8f0; border-radius:8px; }
        .filter-row .form-control:focus { border-color:#0a4b6e; box-shadow:0 0 0 3px rgba(10,75,110,0.15); }

        .status-badge { padding:3px 10px; border-radius:12px; font-size:11px; font-weight:bold; display:inline-block; }
        .badge-Pending { background:#ffc107; color:#000; }
        .badge-DO_Recommended { background:#17a2b8; color:#fff; }
        .badge-WaitforKitOfficerApproval { background:#fd7e14; color:#fff; }
        .badge-KIT_Approved { background:#17a2b8; color:#fff; }
        .badge-Issued { background:#28a745; color:#fff; }
        .badge-Rejected { background:#dc3545; color:#fff; }
        .badge-KIT_Rejected { background:#dc3545; color:#fff; }

        .history-row { cursor:pointer; }
        .history-row:hover { background-color:#eef5ff !important; }
        .history-row.selected-row { background-color:#cfe2ff !important; font-weight:600; }

        .detail-label { font-weight:600; color:#495057; display:inline-block; min-width:150px; }
        .detail-row { padding:5px 0; border-bottom:1px dashed #e9ecef; font-size:14px; }

        .items-table { width:100%; border-collapse:collapse; }
        .items-table th { background:#0a4b6e; color:#fff; padding:10px; text-align:left; font-size:13px; }
        .items-table td { padding:8px 10px; border-bottom:1px solid #eee; font-size:14px; }
        .items-table tfoot td { font-weight:bold; background:#f8f9fa; }

        .empty-state { text-align:center; padding:40px; color:#999; }

        /* Print */
        @media print {
            body * { visibility:hidden; }
            #printArea, #printArea * { visibility:visible; }
            #printArea { position:absolute; left:0; top:0; width:100%; }
            .no-print { display:none !important; }
        }
        .print-shell { background:#fff; padding:30px; border:1px solid #dee2e6; border-radius:8px; }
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
<div class="history-container">
    <div class="container-fluid">
        <div class="row mb-3 no-print">
            <div class="col-12">
                <h3 style="color:#0a4b6e; font-weight:700;"><i class="fas fa-history me-2"></i>Uniform Issue History</h3>
                <hr />
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show no-print">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- FILTERS -->
        <div class="panel-card no-print">
            <div class="panel-header"><i class="fas fa-filter"></i>Search Filters</div>
            <div class="panel-body">
                <div class="row filter-row g-3">
                    <div class="col-md-3">
                        <label class="form-label">Official No / NIC / SLCG ID</label>
                        <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control form-control-sm"
                            placeholder="e.g. NRT 3354, 199012345678, OCGN0206" />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label">Personnel Name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm"
                            placeholder="Partial name match" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">From Date</label>
                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm"
                            TextMode="Date" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">To Date</label>
                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm"
                            TextMode="Date" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm">
                            <asp:ListItem Text="All Statuses" Value="" />
                            <asp:ListItem Text="Issued" Value="Issued" />
                            <asp:ListItem Text="KIT Approved (awaiting print)" Value="KIT_Approved" />
                            <asp:ListItem Text="Wait for Kit Officer Approval" Value="Wait for Kit Officer Approval" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />
                            <asp:ListItem Text="KIT Rejected" Value="KIT_Rejected" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mt-3">
                    <div class="col-12">
                        <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary"
                            Text="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" CssClass="btn btn-secondary"
                            Text="Clear Filters" OnClick="btnClear_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- RESULTS -->
        <asp:Panel ID="pnlResults" runat="server" Visible="false">
            <div class="panel-card no-print">
                <div class="panel-header">
                    <i class="fas fa-list"></i>Results
                    <span class="badge bg-light text-dark float-end" id="resultCount" runat="server">0</span>
                </div>
                <div class="panel-body">
                    <asp:GridView ID="gvHistory" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-sm table-bordered table-hover"
                        DataKeyNames="IssueReferenceID"
                        OnRowCommand="gvHistory_RowCommand"
                        OnRowDataBound="gvHistory_RowDataBound"
                        ShowHeaderWhenEmpty="true"
                        EmptyDataText="No records match your search."
                        AllowPaging="true" PageSize="20"
                        OnPageIndexChanging="gvHistory_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Issue Ref">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkSelect" runat="server"
                                        Text='<%# Eval("IssueReferenceID") %>'
                                        CommandName="SelectRecord"
                                        CommandArgument='<%# Container.DataItemIndex %>'
                                        ForeColor="#0a4b6e" Font-Bold="true" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                            <asp:BoundField DataField="OfficialNo" HeaderText="Official No" />
                            <asp:BoundField DataField="NICNumber" HeaderText="NIC" />
                            <asp:BoundField DataField="FullName" HeaderText="Name" />
                            <asp:BoundField DataField="RankRate" HeaderText="Rank" />
                            <asp:BoundField DataField="IssueDate" HeaderText="Issue Date"
                                DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class='status-badge badge-<%# Eval("IssueStatus").ToString().Replace(" ", "").Replace("_","") %>'>
                                        <%# Eval("IssueStatus") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="TotalItems" HeaderText="Items" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="TotalAmount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                        </Columns>
                        <HeaderStyle BackColor="#0a4b6e" ForeColor="White" />
                        <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                    </asp:GridView>
                </div>
            </div>

            <!-- DETAILS -->
            <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                <div class="panel-card no-print">
                    <div class="panel-header"><i class="fas fa-file-alt"></i>Issue Details</div>
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="detail-row"><span class="detail-label">Issue Ref:</span>
                                    <asp:Label ID="lblIssueRef" runat="server" Font-Bold="true"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Request ID:</span>
                                    <asp:Label ID="lblRequestID" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Issue Date:</span>
                                    <asp:Label ID="lblIssueDate" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Confirmed Date:</span>
                                    <asp:Label ID="lblConfirmedDate" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Status:</span>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="status-badge"></asp:Label></div>
                            </div>
                            <div class="col-md-6">
                                <div class="detail-row"><span class="detail-label">Official No:</span>
                                    <asp:Label ID="lblOfficialNo" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">NIC:</span>
                                    <asp:Label ID="lblNIC" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Name:</span>
                                    <asp:Label ID="lblFullName" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Rank:</span>
                                    <asp:Label ID="lblRank" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Base / Station:</span>
                                    <asp:Label ID="lblBase" runat="server"></asp:Label> /
                                    <asp:Label ID="lblStation" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-12">
                                <div class="detail-row"><span class="detail-label">Divisional Officer:</span>
                                    <asp:Label ID="lblDO" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Subject Clerk:</span>
                                    <asp:Label ID="lblClerk" runat="server"></asp:Label></div>
                                <div class="detail-row"><span class="detail-label">Kit Officer:</span>
                                    <asp:Label ID="lblKIT" runat="server"></asp:Label></div>
                            </div>
                        </div>

                        <div class="mt-4">
                            <asp:GridView ID="gvDetailItems" runat="server" AutoGenerateColumns="false"
                                CssClass="items-table" GridLines="None" ShowHeaderWhenEmpty="true">
                                <Columns>
                                    <asp:BoundField DataField="ItemCode" HeaderText="Code" />
                                    <asp:BoundField DataField="ItemName" HeaderText="Item" />
                                    <asp:BoundField DataField="RequestedQuantity" HeaderText="Req" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="DO_RecommendedQuantity" HeaderText="DO Rec" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="KIT_ApprovedQuantity" HeaderText="KIT Approved" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="FinalIssuedQuantity" HeaderText="Issued" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField DataField="LineTotal" HeaderText="Total" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                </Columns>
                                <HeaderStyle BackColor="#0a4b6e" ForeColor="White" />
                            </asp:GridView>
                        </div>

                        <div class="mt-3 text-end">
                            <asp:Button ID="btnPrint" runat="server" CssClass="btn btn-primary"
                                Text="Print" OnClientClick="triggerPrint(); return false;" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>

        <!-- PRINT AREA -->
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
        </asp:Panel>
    </div>
</div>

<script type="text/javascript">
    function triggerPrint() { window.print(); }
</script>
</asp:Content>