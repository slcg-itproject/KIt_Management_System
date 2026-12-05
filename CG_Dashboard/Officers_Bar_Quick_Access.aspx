<%@ Page Title="Officers' Bar - Speed Access" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Officers_Bar_Quick_Access.aspx.cs" Inherits="CG_Dashboard.Officers_Bar_Quick_Access" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .speed-access-card {
            border-radius: 12px;
            border: 1px solid #d9e4eb;
            transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
        }
        .speed-access-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 0.75rem 1.5rem rgba(16, 44, 69, 0.14) !important;
            border-color: #135a7c;
        }
        .speed-access-header {
            display: flex;
            align-items: flex-start;
            margin-bottom: 1.15rem;
        }
        .speed-access-icon {
            width: 56px;
            height: 56px;
            min-width: 56px;
            margin-right: 16px;
            border-radius: 12px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 1.55rem;
            box-shadow: 0 4px 10px rgba(15, 49, 73, 0.12);
        }
        .speed-icon-pos { background: linear-gradient(135deg, #135a7c, #1d7ca8); color: #ffffff !important; }
        .speed-icon-stock { background: linear-gradient(135deg, #198754, #25a56a); color: #ffffff !important; }
        .speed-icon-purchases { background: linear-gradient(135deg, #0e8aa1, #17b0cb); color: #ffffff !important; }
        .speed-icon-adjust { background: linear-gradient(135deg, #dc2626, #f97316); color: #ffffff !important; }
        .speed-icon-bills { background: linear-gradient(135deg, #f59e0b, #fbbf24); color: #152f43 !important; }
        .speed-icon-reports { background: linear-gradient(135deg, #1e293b, #334155); color: #ffffff !important; }
        .speed-icon-auth { background: linear-gradient(135deg, #4b5563, #6b7280); color: #ffffff !important; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-wine-glass-alt mr-2 text-warning"></i>Officers' Bar - Speed Access
                </h3>
                <small class="text-muted">Select an Officers' Bar module below to open it directly</small>
            </div>
            <div>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlNoLinks" runat="server" Visible="false" CssClass="alert alert-warning">
            <i class="fas fa-exclamation-circle mr-1"></i> You do not have access permissions assigned for any Officers' Bar modules.
        </asp:Panel>

        <div class="row">
            <asp:Panel ID="pnlPOS" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bar_POS_Sales.aspx?bar=Officers" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-pos">
                                <i class="fas fa-cash-register"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Daily POS Sale</h5>
                                <p class="card-text text-muted small mb-0">Process daily beverage sales, issue receipts, and bill member accounts.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Daily POS Sale
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlProductStock" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bar_Item_Management.aspx?bar=Officers" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-stock">
                                <i class="fas fa-boxes"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Product &amp; Stock</h5>
                                <p class="card-text text-muted small mb-0">Register beverage items, bottle/tot volumes, and minimum stock alerts.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-success btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Product &amp; Stock
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlPurchases" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bar_Purchase_Management.aspx?bar=Officers" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-purchases">
                                <i class="fas fa-truck-loading"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Oncharge</h5>
                                <p class="card-text text-muted small mb-0">On-charge supplier invoices directly into bar inventory with batch pricing.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-info btn-block text-white font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Oncharge
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlStockAdjustment" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bar_Purchase_Management.aspx?bar=Officers&mode=adjust" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-adjust">
                                <i class="fas fa-sliders-h"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Breakage, Damage &amp; Stock Adjustment</h5>
                                <p class="card-text text-muted small mb-0">Record broken bottles, expired items, and audit count stock reductions.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-danger btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Stock Adjustment
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlSettlement" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bar_Settlement_Recovery.aspx?bar=Officers" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-bills">
                                <i class="fas fa-file-invoice-dollar"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Monthly Bills &amp; Recovery</h5>
                                <p class="card-text text-muted small mb-0">Review monthly member consumption bills, settlements, and recoveries.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-warning btn-block text-dark font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Monthly Bills &amp; Recovery
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlReports" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bar_Reports.aspx?bar=Officers" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-reports">
                                <i class="fas fa-chart-line"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Accounting Reports</h5>
                                <p class="card-text text-muted small mb-0">Inspect inventory ledger balances, sales revenue, COGS, and profit reports.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-dark btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Accounting Reports
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

        </div>
    </div>
</asp:Content>
