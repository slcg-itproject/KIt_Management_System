<%@ Page Title="Sri Lanka Coast Guard Bill Management System - Home" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="CG_Dashboard.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="css/home-dashboard.css?v=20261205b" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="home-shell">
    <div class="home-breadcrumb">
        <i class="fas fa-compass mr-1"></i> PLATFORM <span>/</span> BILL MANAGEMENT SYSTEM
    </div>

    <section class="dashboard-hero">
        <div class="hero-copy">
            <div class="hero-eyebrow">SRI LANKA COAST GUARD</div>
            <h1 class="mb-0">Bill Management System</h1>
        </div>
        <div class="hero-status">
            <span class="hero-user">
                <span class="hero-user-dot"></span>
                <span><%= WelcomeName %></span>
            </span>
        </div>
    </section>

    <div class="dashboard-section-heading">
        <h2 class="mb-0">Quick Launch</h2>
    </div>

    <div class="row">
        <asp:Panel ID="pnlHomeSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Officers_Bar_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-wine-glass-alt"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Bar Management System</h3>
                        <p>POS sales, quick item search, stock, purchases, monthly bills &amp; reports.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeBillSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Bill_Management_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-file-invoice-dollar"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Bill Management System</h3>
                        <p>Manage utility, station, and organisational bills, payments &amp; reports.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeKitSpeedAccess" runat="server" Visible="false" CssClass="col-12 col-md-6 col-lg-4 mb-4">
            <a href="Kit_Management_Quick_Access.aspx" class="bar-speed-card h-100">
                <div class="bar-speed-top">
                    <span class="bar-speed-icon">
                        <i class="fas fa-tshirt"></i>
                    </span>
                    <div class="bar-speed-meta">
                        <span class="bar-speed-tag">Speed Access Hub</span>
                        <h3>Kit Management System</h3>
                        <p>Uniform issues, Kit Issue Notes (KIN), vouchers, returns &amp; stock management.</p>
                    </div>
                </div>
                <span class="bar-speed-cta">
                    <span>Open Speed Access</span>
                    <i class="fas fa-arrow-right"></i>
                </span>
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlHomeNoAccess" runat="server" Visible="false" CssClass="col-12 col-lg-7">
            <div class="bar-empty-card">
                <span class="bar-empty-icon"><i class="fas fa-lock"></i></span>
                <div>
                    <h5>Speed Access Not Assigned</h5>
                    <p>Your account does not currently have permission for the Bill Management System. Please contact an administrator to assign the appropriate Bill role.</p>
                </div>
            </div>
        </asp:Panel>
    </div>

    <footer class="home-footer">
        <span>SRI LANKA COAST GUARD &middot; BILL MANAGEMENT SYSTEM</span>
        <span>v<%= typeof(CG_Dashboard.Home).Assembly.GetName().Version.ToString() %></span>
    </footer>
</div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
