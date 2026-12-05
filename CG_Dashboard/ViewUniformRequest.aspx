<%@ Page Title="View Uniform Request" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true" CodeBehind="ViewUniformRequest.aspx.cs"
    Inherits="CG_Dashboard.ViewUniformRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .req-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px 25px;
            border-radius: 12px;
            margin-bottom: 20px;
        }
        .req-header h3 { margin: 0; font-weight: 700; }
        .req-header small { opacity: 0.85; }

        .info-card {
            background: #f8f9fa;
            border-radius: 10px;
            padding: 15px 20px;
            margin-bottom: 20px;
            border: 1px solid #e9ecef;
        }
        .info-card .label { font-weight: 600; color: #495057; font-size: 13px; }
        .info-card .value { color: #212529; font-size: 14px; }

        .section-title {
            background: #e9ecef;
            padding: 10px 15px;
            border-radius: 6px;
            margin: 20px 0 12px 0;
            font-weight: 700;
            font-size: 15px;
        }

        .status-badge {
            padding: 6px 14px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 600;
            display: inline-block;
        }
        .status-pending { background-color: #ffc107; color: #000; }
        .status-do-recommended { background-color: #17a2b8; color: #fff; }
        .status-kit-approved { background-color: #28a745; color: #fff; }
        .status-issued { background-color: #007bff; color: #fff; }
        .status-rejected { background-color: #dc3545; color: #fff; }

        .timeline { list-style: none; padding-left: 0; margin: 0; }
        .timeline li {
            padding: 10px 15px;
            border-left: 3px solid #667eea;
            margin-bottom: 8px;
            background: #f8f9fa;
            border-radius: 0 8px 8px 0;
        }
        .timeline li .step { font-weight: 600; color: #2d3748; }
        .timeline li .meta { font-size: 12px; color: #718096; }
        .timeline li.done { border-left-color: #28a745; }
        .timeline li.rejected { border-left-color: #dc3545; }

        .items-table th { background: #2d3748; color: #fff; font-size: 13px; }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid">

        <!-- ============= PAGE HEADER ============= -->
        <div class="req-header d-flex justify-content-between align-items-center flex-wrap">
            <div>
                <h3><i class="fas fa-file-alt me-2"></i> Uniform Request Details</h3>
                <small>Request ID: <asp:Label ID="lblRequestID" runat="server" /></small>
            </div>
            <div>
                <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/MyUniformRequests.aspx"
                    CssClass="btn btn-light btn-sm">
                    <i class="fas fa-arrow-left"></i> Back to My Requests
                </asp:HyperLink>
            </div>
        </div>

        <!-- ============= ERROR PANEL ============= -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-danger">
            <asp:Label ID="lblMessage" runat="server" />
        </asp:Panel>

        <!-- ============= REQUEST INFO ============= -->
        <div class="info-card" runat="server" id="divRequestInfo" visible="false">
            <div class="row g-3">
                <div class="col-md-3">
                    <div class="label">Request Date</div>
                    <div class="value"><asp:Label ID="lblRequestDate" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">Status</div>
                    <div class="value">
                        <span id="spanStatus" runat="server"></span>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="label">Full Name</div>
                    <div class="value"><asp:Label ID="lblFullName" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">NIC</div>
                    <div class="value"><asp:Label ID="lblNIC" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">Official No</div>
                    <div class="value"><asp:Label ID="lblOfficialNo" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">Rank</div>
                    <div class="value"><asp:Label ID="lblRank" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">Base</div>
                    <div class="value"><asp:Label ID="lblBase" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">Station</div>
                    <div class="value"><asp:Label ID="lblStation" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">SLCG ID Type</div>
                    <div class="value"><asp:Label ID="lblSLCGType" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">OCGN / SLCG No</div>
                    <div class="value"><asp:Label ID="lblOCGNNumber" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">Divisional Officer</div>
                    <div class="value"><asp:Label ID="lblDivOfficerName" runat="server" /></div>
                </div>
                <div class="col-md-3">
                    <div class="label">DO NIC</div>
                    <div class="value"><asp:Label ID="lblDivOfficerNIC" runat="server" /></div>
                </div>
            </div>

            <asp:Panel ID="pnlRejectReason" runat="server" Visible="false" 
                CssClass="alert alert-danger mt-3 mb-0">
                <strong><i class="fas fa-times-circle me-2"></i>Rejection Reason:</strong>
                <asp:Label ID="lblRejectReason" runat="server" />
            </asp:Panel>
        </div>

        <!-- ============= ITEMS ============= -->
        <div class="section-title"><i class="fas fa-boxes me-2"></i> Requested Items</div>

        <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false"
            CssClass="table table-bordered table-hover table-striped items-table"
            ShowHeaderWhenEmpty="true">
            <Columns>
                <asp:BoundField DataField="RequestItemID" HeaderText="#" ItemStyle-Width="50px" />
                <asp:BoundField DataField="ItemCode" HeaderText="Item Code" ItemStyle-Width="100px" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="RequestedQuantity" HeaderText="Requested" 
                    ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="DO_RecommendedQuantity" HeaderText="DO Rec." 
                    ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="KIT_ApprovedQuantity" HeaderText="KIT Appr." 
                    ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="FinalIssuedQuantity" HeaderText="Issued" 
                    ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center" />
                <asp:TemplateField HeaderText="Status" ItemStyle-Width="120px">
                    <ItemTemplate>
                        <span class='status-badge status-<%# GetStatusClass(Eval("Status") == null ? "" : Eval("Status").ToString()) %>'>
                            <%# Eval("Status") == null || string.IsNullOrEmpty(Eval("Status").ToString()) ? "Requested" : Eval("Status") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
            </Columns>
            <EmptyDataTemplate>
                <div class="text-center text-muted py-4">
                    <i class="fas fa-inbox fa-2x mb-2"></i>
                    <p>No items found for this request.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>

        <!-- ============= TIMELINE ============= -->
        <div class="section-title"><i class="fas fa-stream me-2"></i> Approval Timeline</div>
        <ul class="timeline">
            <li class="done">
                <div class="step"><i class="fas fa-paper-plane me-1"></i> Request Submitted</div>
                <div class="meta">
                    By <asp:Label ID="lblSubmittedBy" runat="server" /> on
                    <asp:Label ID="lblSubmittedOn" runat="server" />
                </div>
            </li>
            <asp:Repeater ID="rptTimeline" runat="server">
                <ItemTemplate>
                    <li class='<%# GetTimelineClass(Eval("MSG_Status") == null ? "" : Eval("MSG_Status").ToString()) %>'>
                        <div class="step">
                            <i class='fas <%# GetTimelineIcon(Eval("MSG_Type") == null ? "" : Eval("MSG_Type").ToString()) %> me-1'></i>
                            <%# GetTimelineTitle(Eval("MSG_Type") == null ? "" : Eval("MSG_Type").ToString()) %>
                        </div>
                        <div class="meta">
                            Status: <strong><%# Eval("MSG_Status") %></strong>
                            &nbsp;|&nbsp; Officer: <%# Eval("Certified_officer_ID") %>
                            &nbsp;|&nbsp; <%# Eval("CreatedDate", "{0:dd/MM/yyyy HH:mm}") %>
                        </div>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>

        <!-- ============= ACTIONS ============= -->
        <div class="mt-4 mb-5 text-end">
            <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-outline-secondary"
                Text="Refresh" OnClick="btnRefresh_Click" />
            <asp:HyperLink ID="lnkBackBottom" runat="server" NavigateUrl="~/MyUniformRequests.aspx"
                CssClass="btn btn-secondary ms-2">
                <i class="fas fa-arrow-left"></i> Back
            </asp:HyperLink>
        </div>
    </div>
</asp:Content>