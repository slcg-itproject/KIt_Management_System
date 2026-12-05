<%@ Page Title="Divisional Officer Approval" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DivisionalOfficerApproval.aspx.cs" Inherits="CG_Dashboard.DivisionalOfficerApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .detail-label { font-weight: bold; width: 180px; display: inline-block; }
        .detail-row { margin-bottom: 8px; padding: 5px 0; border-bottom: 1px solid #eee; }
        .status-badge { padding: 5px 15px; border-radius: 20px; font-weight: bold; }
        .status-Pending { background-color: #ffc107; color: #000; }
        .status-DO_Recommended { background-color: #17a2b8; color: #fff; }
        .status-DO_Rejected { background-color: #dc3545; color: #fff; }
        .status-KIT_Approved { background-color: #28a745; color: #fff; }
        .status-KIT_Rejected { background-color: #dc3545; color: #fff; }
        .status-Approved { background-color: #28a745; color: #fff; }
        .status-Rejected { background-color: #dc3545; color: #fff; }
        .action-buttons { margin-top: 20px; padding-top: 20px; border-top: 2px solid #dee2e6; }
        .quantity-input { width: 70px; text-align: center; }
        .card-header-custom { background: linear-gradient(135deg, #0a4b6e 0%, #0d5c85 100%); color: white; padding: 12px 20px; font-size: 1.1rem; font-weight: 600; }
        .card-header-custom i { margin-right: 10px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid">
        <div class="row mb-4">
            <div class="col-12">
                <h2><i class="fas fa-user-tie me-2"></i>Divisional Officer Approval</h2>
                <hr />
            </div>
        </div>

        <!-- Status Message -->
        <div class="row mb-3">
            <div class="col-12">
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </asp:Panel>
            </div>
        </div>

        <!-- Request Information -->
        <div class="row mb-3">
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header-custom">
                        <i class="fas fa-info-circle me-2"></i>Request Information
                    </div>
                    <div class="card-body">
                        <div class="detail-row">
                            <span class="detail-label">Request ID:</span>
                            <asp:Label ID="lblRequestID" runat="server" CssClass="fw-bold"></asp:Label>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Request Date:</span>
                            <asp:Label ID="lblRequestDate" runat="server"></asp:Label>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Status:</span>
                            <asp:Label ID="lblStatus" runat="server" CssClass="status-badge"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header-custom">
                        <i class="fas fa-user me-2"></i>Personnel Information
                    </div>
                    <div class="card-body">
                        <div class="detail-row">
                            <span class="detail-label">NIC:</span>
                            <asp:Label ID="lblNIC" runat="server"></asp:Label>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Full Name:</span>
                            <asp:Label ID="lblFullName" runat="server"></asp:Label>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Rank:</span>
                            <asp:Label ID="lblRank" runat="server"></asp:Label>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Base/Station:</span>
                            <asp:Label ID="lblBase" runat="server"></asp:Label> / 
                            <asp:Label ID="lblStation" runat="server"></asp:Label>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">SLCG Type:</span>
                            <asp:Label ID="lblSLCGType" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Request Items -->
        <div class="row mb-3">
            <div class="col-12">
                <div class="card">
                    <div class="card-header-custom">
                        <i class="fas fa-list me-2"></i>Request Items
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="gvItems" runat="server" CssClass="table table-bordered table-hover"
                            AutoGenerateColumns="false" EmptyDataText="No items found.">
                            <Columns>
                                <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                                <asp:BoundField DataField="RequestedQuantity" HeaderText="Requested Qty" />
                                <asp:TemplateField HeaderText="DO Recommended Qty (Max 2)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRecommendedQty" runat="server" CssClass="form-control quantity-input" 
                                            Text='<%# Eval("RequestedQuantity") %>' TextMode="Number" min="0" max="2" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- Remarks -->
        <div class="row mb-3">
            <div class="col-12">
                <div class="card">
                    <div class="card-header-custom">
                        <i class="fas fa-comment me-2"></i>Remarks
                    </div>
                    <div class="card-body">
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" 
                            placeholder="Enter any remarks or comments..."></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>

        <!-- Action Buttons -->
        <div class="row">
            <div class="col-12">
                <div class="action-buttons">
                    <asp:Button ID="btnRecommend" runat="server" CssClass="btn btn-success btn-lg" Text="Recommend" OnClick="btnRecommend_Click" />
                    <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-lg" Text="Reject" OnClick="btnReject_Click" />
                    <asp:Button ID="btnBack" runat="server" CssClass="btn btn-secondary btn-lg" Text="Back to Inbox" OnClick="btnBack_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>