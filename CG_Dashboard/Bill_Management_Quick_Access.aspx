<%@ Page Title="Bill Management System" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Bill_Management_Quick_Access.aspx.cs" Inherits="CG_Dashboard.Bill_Management_Quick_Access" %>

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
        .speed-icon-officers { background: linear-gradient(135deg, #4f46e5, #6366f1); color: #ffffff !important; }
        .speed-icon-bills { background: linear-gradient(135deg, #135a7c, #1d7ca8); color: #ffffff !important; }
        .speed-icon-payment { background: linear-gradient(135deg, #0d9488, #14b8a6); color: #ffffff !important; }
        .speed-icon-approval { background: linear-gradient(135deg, #b45309, #f59e0b); color: #ffffff !important; }
        .speed-icon-dashboard { background: linear-gradient(135deg, #0369a1, #0ea5e9); color: #ffffff !important; }
        .speed-icon-reports { background: linear-gradient(135deg, #1e293b, #334155); color: #ffffff !important; }
        .speed-icon-search { background: linear-gradient(135deg, #0f766e, #0ea5e9); color: #ffffff !important; }
        .speed-icon-location { background: linear-gradient(135deg, #059669, #10b981); color: #ffffff !important; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid mt-3 px-4">
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4 border-bottom pb-3">
            <div class="mb-2 mb-md-0">
                <h3 class="text-primary mb-1">
                    <i class="fas fa-file-invoice-dollar mr-2 text-warning"></i>Bill Management System
                </h3>
                <small class="text-muted">Manage utility, station, and organisational bills</small>
            </div>
            <div class="d-flex flex-wrap align-items-center">
                <a id="lnkBackToHome" href="Home.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2" title="Back to Home Page">
                    <i class="fas fa-home mr-1"></i> Back to Home Page
                </a>
                <span class="badge px-3 py-2 fs-6" style="background-color: #e3f2fd; color: #0d47a1; border: 1px solid #90caf9;">
                    <i class="fas fa-map-marker-alt text-danger mr-1"></i> Current Station: <asp:Label ID="lblCurrentStation" runat="server"></asp:Label>
                </span>
            </div>
        </div>

        <asp:Panel ID="pnlNoLinks" runat="server" Visible="false" CssClass="alert alert-warning">
            <i class="fas fa-exclamation-circle mr-1"></i> You do not have access permissions assigned for any Bill Management modules.
        </asp:Panel>

        <div class="row">
            <asp:Panel ID="pnlRegisterBill" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Register.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-bills">
                                <i class="fas fa-file-medical"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Register Bill</h5>
                                <p class="card-text text-muted small mb-0">Register new utility, station, or organisational bills and track bill details.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-primary btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Register Bill
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlBillPayment" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Payment.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-payment">
                                <i class="fas fa-money-check-alt"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Bill Payment</h5>
                                <p class="card-text text-muted small mb-0">Record and track bill payments, receipts, and settlement details.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #0d9488; border-color: #0d9488;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Bill Payment
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlGrantBillApproval" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Approval.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-approval">
                                <i class="fas fa-check-double"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Grant Bill Approval</h5>
                                <p class="card-text text-muted small mb-0">Review submitted bill payments, verify attachments, and grant or reject approval.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #b45309; border-color: #b45309;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Grant Bill Approval
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlAnalysisDashboard" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Analysis_Dashboard.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-dashboard">
                                <i class="fas fa-chart-pie"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Analysis / Dashboard</h5>
                                <p class="card-text text-muted small mb-0">Analyze utility spend trends, category breakdowns, approval status, and limit exceptions.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #0284c7; border-color: #0284c7;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Analysis / Dashboard
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlBillReports" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Reports.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-reports">
                                <i class="fas fa-chart-line"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Reports</h5>
                                <p class="card-text text-muted small mb-0">Generate, preview, print, and export Excel &amp; PDF reports for bill payments and usage.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-dark btn-block font-weight-bold w-100">
                                <i class="fas fa-arrow-right mr-1"></i> Open Reports
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlSearchBill" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Search.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-search">
                                <i class="fas fa-search"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Search Bill</h5>
                                <p class="card-text text-muted small mb-0">Search bills by location or bill number and inspect full payment and approval status.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #0e7490; border-color: #0e7490;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Search Bill
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlBillOfficers" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Officer_Setup.aspx" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-officers">
                                <i class="fas fa-user-shield"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Set Bill Approval Authority</h5>
                                <p class="card-text text-muted small mb-0">Designate officers authorized to certify bills and grant bill approvals.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #4f46e5; border-color: #4f46e5;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Set Bill Approval Authority
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>

            <asp:Panel ID="pnlManageLocation" runat="server" Visible="false" CssClass="col-md-6 col-lg-4 mb-4">
                <a href="Bill_Register.aspx?tab=locations" class="card speed-access-card shadow-sm h-100 text-decoration-none text-dark">
                    <div class="card-body d-flex flex-column justify-content-between p-4">
                        <div class="speed-access-header">
                            <span class="speed-access-icon speed-icon-location">
                                <i class="fas fa-map-marked-alt"></i>
                            </span>
                            <div>
                                <h5 class="card-title font-weight-bold mb-1">Manage Location</h5>
                                <p class="card-text text-muted small mb-0">Manage bill locations, bill types, and sub categories.</p>
                            </div>
                        </div>
                        <div>
                            <span class="btn btn-block text-white font-weight-bold w-100" style="background-color: #059669; border-color: #059669;">
                                <i class="fas fa-arrow-right mr-1"></i> Open Manage Location
                            </span>
                        </div>
                    </div>
                </a>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
