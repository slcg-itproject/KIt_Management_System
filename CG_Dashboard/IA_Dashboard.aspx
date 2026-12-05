<%@ Page Title="Internal Audit Dashboard" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IA_Dashboard.aspx.cs" Inherits="CG_Dashboard.IA_Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .ia-dash-card { border-radius: 10px; border: none; box-shadow: 0 4px 15px rgba(0,0,0,0.06); transition: transform 0.2s; }
        .ia-dash-card:hover { transform: translateY(-3px); }
        .ia-stat-num { font-size: 2.2rem; font-weight: 700; }
        .ia-stat-label { font-size: 0.85rem; text-transform: uppercase; letter-spacing: 0.5px; font-weight: 600; opacity: 0.85; }
        .ia-cat-badge-pub { background-color: #e0f2fe; color: #0284c7; padding: 4px 8px; border-radius: 4px; font-weight: 600; font-size: 0.78rem; }
        .ia-cat-badge-res { background-color: #fee2e2; color: #dc2626; padding: 4px 8px; border-radius: 4px; font-weight: 600; font-size: 0.78rem; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid py-4" style="background:#f8fafc; min-height:85vh;">
    <!-- HEADER -->
    <div class="d-flex justify-content-between align-items-center flex-wrap mb-4">
        <div>
            <h2 class="text-primary fw-bold mb-1"><i class="fas fa-file-shield me-2"></i>Internal Audit Unit</h2>
            <p class="text-muted mb-0">Sri Lanka Coast Guard — Comprehensive Document Management Platform</p>
        </div>
        <div class="mt-2 mt-md-0">
            <asp:HyperLink ID="lnkAllDocs" runat="server" NavigateUrl="~/IA_DocumentList.aspx" CssClass="btn btn-outline-primary me-2"><i class="fas fa-search me-1"></i> Search All Documents</asp:HyperLink>
            <asp:HyperLink ID="lnkUpload" runat="server" NavigateUrl="~/IA_DocumentUpload.aspx" CssClass="btn btn-primary"><i class="fas fa-cloud-arrow-up me-1"></i> Upload Document</asp:HyperLink>
        </div>
    </div>

    <!-- STAT METRICS -->
    <div class="row g-3 mb-4">
        <div class="col-md-3 col-sm-6">
            <div class="card ia-dash-card bg-primary text-white p-3">
                <div class="d-flex justify-content-between align-items-center">
                    <div>
                        <div class="ia-stat-num"><asp:Literal ID="litTotalDocs" runat="server" Text="0" /></div>
                        <div class="ia-stat-label">Accessible Documents</div>
                    </div>
                    <i class="fas fa-folder-open fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="card ia-dash-card bg-success text-white p-3">
                <div class="d-flex justify-content-between align-items-center">
                    <div>
                        <div class="ia-stat-num"><asp:Literal ID="litCurrentYearDocs" runat="server" Text="0" /></div>
                        <div class="ia-stat-label"><asp:Literal ID="litCurrentYearLabel" runat="server" Text="2026 Uploads" /></div>
                    </div>
                    <i class="fas fa-calendar-check fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="card ia-dash-card bg-info text-white p-3">
                <div class="d-flex justify-content-between align-items-center">
                    <div>
                        <div class="ia-stat-num"><asp:Literal ID="litPublicDocs" runat="server" Text="0" /></div>
                        <div class="ia-stat-label">Public Category Docs</div>
                    </div>
                    <i class="fas fa-users fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
        <div class="col-md-3 col-sm-6">
            <div class="card ia-dash-card bg-dark text-white p-3">
                <div class="d-flex justify-content-between align-items-center">
                    <div>
                        <div class="ia-stat-num"><asp:Literal ID="litRestrictedDocs" runat="server" Text="0" /></div>
                        <div class="ia-stat-label">Restricted Docs</div>
                    </div>
                    <i class="fas fa-lock fa-2x opacity-50"></i>
                </div>
            </div>
        </div>
    </div>

    <!-- QUICK SEARCH BAR -->
    <div class="card shadow-sm border-0 mb-4 p-3 bg-white">
        <div class="row g-2 align-items-center">
            <div class="col-md-9 col-sm-8">
                <div class="input-group">
                    <span class="input-group-text bg-light"><i class="fas fa-search text-muted"></i></span>
                    <asp:TextBox ID="txtQuickSearch" runat="server" CssClass="form-control form-control-lg" placeholder="Search by title, reference number, description, or keyword..." />
                </div>
            </div>
            <div class="col-md-3 col-sm-4 d-grid">
                <asp:Button ID="btnQuickSearch" runat="server" Text="Find Documents" CssClass="btn btn-primary btn-lg" OnClick="QuickSearch_Click" />
            </div>
        </div>
    </div>

    <div class="row g-4">
        <!-- CATEGORY BREAKDOWN TABLE -->
        <div class="col-lg-7">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-header bg-white py-3 border-bottom d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-bold text-dark"><i class="fas fa-layer-group text-primary me-2"></i>Authorized Category Status</h5>
                    <span class="badge bg-light text-muted fw-normal"><asp:Literal ID="litAuthorizedCatCount" runat="server" /> topics</span>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle mb-0" EmptyDataText="No authorized categories found.">
                        <Columns>
                            <asp:TemplateField HeaderText="Topic / Category">
                                <ItemTemplate>
                                    <div class="fw-bold"><%# Eval("CategoryName") %></div>
                                    <small class="text-muted"><%# Eval("Description") %></small>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Visibility" HeaderStyle-Width="110px">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToString(Eval("VisibilityType")) == "PUBLIC" ? "ia-cat-badge-pub" : "ia-cat-badge-res" %>'>
                                        <%# Eval("VisibilityType") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="DocCount" HeaderText="Docs" HeaderStyle-Width="70px" ItemStyle-CssClass="fw-bold text-center" HeaderStyle-CssClass="text-center" />
                            <asp:BoundField DataField="LatestDate" HeaderText="Latest Record" DataFormatString="{0:yyyy-MM-dd}" NullDisplayText="—" HeaderStyle-Width="120px" />
                            <asp:TemplateField HeaderText="Action" HeaderStyle-Width="110px" ItemStyle-CssClass="text-end">
                                <ItemTemplate>
                                    <asp:HyperLink ID="lnkOpenCat" runat="server" NavigateUrl='<%# Eval("PageUrl") %>' CssClass="btn btn-sm btn-outline-primary" Visible='<%# Eval("PageUrl") != DBNull.Value && !string.IsNullOrEmpty(Convert.ToString(Eval("PageUrl"))) %>'>
                                        Open <i class="fas fa-arrow-right ms-1"></i>
                                    </asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- RECENT UPLOADS -->
        <div class="col-lg-5">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-header bg-white py-3 border-bottom d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-bold text-dark"><i class="fas fa-clock text-info me-2"></i>Recently Uploaded Documents</h5>
                    <asp:HyperLink ID="lnkViewAllRecent" runat="server" NavigateUrl="~/IA_DocumentList.aspx" CssClass="small text-decoration-none">View all</asp:HyperLink>
                </div>
                <div class="list-group list-group-flush">
                    <asp:Repeater ID="rptRecentDocs" runat="server">
                        <ItemTemplate>
                            <div class="list-group-item p-3">
                                <div class="d-flex justify-content-between align-items-start">
                                    <div class="me-2">
                                        <div class="fw-bold text-dark text-truncate" style="max-width: 260px;" title='<%# Eval("DocumentTitle") %>'><%# Eval("DocumentTitle") %></div>
                                        <div class="small text-muted"><%# Eval("CategoryName") %> · <span class="badge bg-light text-dark"><%# Eval("FileExtension") %></span> · <%# Eval("UploadedDate", "{0:dd MMM yyyy}") %></div>
                                    </div>
                                    <div class="btn-group btn-group-sm">
                                        <a href='<%# ResolveUrl("~/IA_DownloadHandler.ashx?docId=" + Eval("DocumentID") + "&mode=view") %>' target="_blank" class="btn btn-outline-primary" title="View"><i class="fas fa-eye"></i></a>
                                        <a href='<%# ResolveUrl("~/IA_DownloadHandler.ashx?docId=" + Eval("DocumentID") + "&mode=download") %>' class="btn btn-outline-secondary" title="Download"><i class="fas fa-download"></i></a>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoRecent" runat="server" Visible="false" CssClass="p-4 text-center text-muted">
                        No recent document uploads found.
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>

