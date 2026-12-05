<%@ Control Language="C#" AutoEventWireup="false" CodeBehind="IA_DocumentManager.ascx.cs" Inherits="CG_Dashboard.IA_DocumentManager" %>
<style>
.ia-wrap { padding: 20px; background: #f3f6f9; min-height: 80vh; }
.ia-card { background: #fff; border-radius: 10px; box-shadow: 0 3px 14px #dce4ea; margin-bottom: 20px; padding: 22px; border: 1px solid #e2e8f0; }
.ia-title { color: #0f3d64; font-weight: 700; margin-bottom: 6px; }
.ia-subtitle { color: #64748b; font-size: 0.95rem; margin-bottom: 15px; }
.ia-grid { display: grid; grid-template-columns: repeat(4, minmax(0, 1fr)); gap: 14px; }
.ia-grid label { display: block; font-weight: 600; font-size: 0.85rem; color: #334155; margin-bottom: 4px; }
.ia-grid input, .ia-grid select, .ia-grid textarea { width: 100%; box-sizing: border-box; }
.ia-actions { margin-top: 15px; display: flex; gap: 8px; flex-wrap: wrap; align-items: center; }
.ia-badge-public { background-color: #e0f2fe; color: #0369a1; padding: 3px 8px; border-radius: 4px; font-weight: 600; font-size: 0.78rem; }
.ia-badge-restricted { background-color: #fef2f2; color: #b91c1c; padding: 3px 8px; border-radius: 4px; font-weight: 600; font-size: 0.78rem; }
.ia-badge-ext { background-color: #f1f5f9; color: #475569; padding: 2px 6px; border-radius: 4px; font-weight: 600; font-size: 0.75rem; text-transform: uppercase; border: 1px solid #cbd5e1; }
.ia-subnav { display: flex; gap: 10px; flex-wrap: wrap; margin-bottom: 18px; font-size: 0.9rem; }
.ia-subnav a { text-decoration: none; color: #0284c7; font-weight: 500; }
.ia-subnav a:hover { text-decoration: underline; }
@media(max-width: 992px) { .ia-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }
@media(max-width: 576px) { .ia-grid { grid-template-columns: 1fr; } }
</style>

<div class="ia-wrap container-fluid">
    <div class="d-flex justify-content-between align-items-center flex-wrap mb-2">
        <div>
            <h2 class="ia-title"><i class="fas fa-file-shield text-primary me-2"></i><asp:Literal ID="litHeading" runat="server" Text="Internal Audit Unit" /></h2>
            <div class="ia-subtitle"><asp:Literal ID="litSubheading" runat="server" Text="Sri Lanka Coast Guard — Document Management" /></div>
        </div>
        <div>
            <asp:HyperLink ID="lnkDashboard" runat="server" NavigateUrl="~/IA_Dashboard.aspx" CssClass="btn btn-outline-primary btn-sm me-1"><i class="fas fa-chart-pie me-1"></i> Dashboard</asp:HyperLink>
            <asp:HyperLink ID="lnkMasterList" runat="server" NavigateUrl="~/IA_DocumentList.aspx" CssClass="btn btn-outline-secondary btn-sm me-1"><i class="fas fa-list me-1"></i> All Documents</asp:HyperLink>
            <asp:HyperLink ID="lnkUploadNav" runat="server" NavigateUrl="~/IA_DocumentUpload.aspx" CssClass="btn btn-primary btn-sm"><i class="fas fa-upload me-1"></i> Upload Document</asp:HyperLink>
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" CssClass="d-block mb-3 fw-bold" />

    <!-- UPLOAD / EDIT PANEL (Shown only if user has Action/Edit permission) -->
    <asp:Panel ID="pnlEntry" runat="server" CssClass="ia-card">
        <h4 class="text-primary border-bottom pb-2 mb-3"><i class="fas fa-pen-to-square me-2"></i><asp:Literal ID="litEntryHeading" runat="server" Text="Upload New Document" /></h4>
        <asp:HiddenField ID="hfEditId" runat="server" />
        <div class="ia-grid">
            <asp:Panel ID="pnlCategoryPicker" runat="server">
                <label>Document Category *</label>
                <asp:DropDownList ID="ddlEntryCategory" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="EntryCategory_Changed" />
            </asp:Panel>
            <asp:Panel ID="pnlSubCategoryPicker" runat="server" Visible="false">
                <label>Subcategory</label>
                <asp:DropDownList ID="ddlEntrySubCategory" runat="server" CssClass="form-select" />
            </asp:Panel>
            <div>
                <label>Document Title *</label>
                <asp:TextBox ID="txtEntryTitle" runat="server" MaxLength="300" CssClass="form-control" placeholder="Enter concise document title" />
            </div>
            <div>
                <label>Reference Number</label>
                <asp:TextBox ID="txtEntryReference" runat="server" MaxLength="150" CssClass="form-control" placeholder="e.g. SLCG/IA/2026/01" />
            </div>
            <div>
                <label>Document Year *</label>
                <asp:TextBox ID="txtEntryYear" runat="server" TextMode="Number" CssClass="form-control" />
            </div>
            <div>
                <label>Document Date *</label>
                <asp:TextBox ID="txtEntryDate" runat="server" TextMode="Date" CssClass="form-control" />
            </div>
            <div style="grid-column: span 2;">
                <label>File Attachment <asp:Literal ID="litFileRequirement" runat="server" Text="*" /></label>
                <asp:FileUpload ID="fuDocument" runat="server" CssClass="form-control" />
                <small class="text-muted">Allowed formats: PDF, DOC, DOCX, XLS, XLSX, PPT, PPTX, JPG, PNG (Max: 25 MB)</small>
            </div>
            <div style="grid-column: 1 / -1;">
                <label>Description / Remarks</label>
                <asp:TextBox ID="txtEntryDescription" runat="server" TextMode="MultiLine" Rows="2" MaxLength="1500" CssClass="form-control" placeholder="Optional background, executive summary, or notes" />
            </div>
        </div>
        <div class="ia-actions">
            <asp:Button ID="btnSave" runat="server" Text="Save Document" CssClass="btn btn-primary" OnClick="Save_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="Cancel_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <!-- SEARCH & FILTER PANEL -->
    <div class="ia-card">
        <h4 class="text-secondary border-bottom pb-2 mb-3"><i class="fas fa-filter me-2"></i>Search and Filter Documents</h4>
        <div class="ia-grid">
            <div>
                <label>Keyword</label>
                <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" placeholder="Title, ref no, description, filename" />
            </div>
            <asp:Panel ID="pnlFilterCategory" runat="server" Visible="false">
                <label>Category</label>
                <asp:DropDownList ID="ddlFilterCategory" runat="server" CssClass="form-select" />
            </asp:Panel>
            <div>
                <label>Reference Number</label>
                <asp:TextBox ID="txtFilterReference" runat="server" CssClass="form-control" placeholder="Reference no" />
            </div>
            <div>
                <label>Document Year</label>
                <asp:TextBox ID="txtFilterYear" runat="server" TextMode="Number" CssClass="form-control" placeholder="e.g. 2026" />
            </div>
            <div>
                <label>File Type</label>
                <asp:DropDownList ID="ddlFilterFileType" runat="server" CssClass="form-select">
                    <asp:ListItem Value="">All File Types</asp:ListItem>
                    <asp:ListItem Value="PDF">PDF (.pdf)</asp:ListItem>
                    <asp:ListItem Value="WORD">Word (.doc, .docx)</asp:ListItem>
                    <asp:ListItem Value="EXCEL">Excel (.xls, .xlsx)</asp:ListItem>
                    <asp:ListItem Value="OTHER">Other Formats</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div>
                <label>Document Date From</label>
                <asp:TextBox ID="txtDocDateFrom" runat="server" TextMode="Date" CssClass="form-control" />
            </div>
            <div>
                <label>Document Date To</label>
                <asp:TextBox ID="txtDocDateTo" runat="server" TextMode="Date" CssClass="form-control" />
            </div>
            <div>
                <label>Uploaded Date From</label>
                <asp:TextBox ID="txtUploadDateFrom" runat="server" TextMode="Date" CssClass="form-control" />
            </div>
            <div>
                <label>Uploaded Date To</label>
                <asp:TextBox ID="txtUploadDateTo" runat="server" TextMode="Date" CssClass="form-control" />
            </div>
        </div>
        <div class="ia-actions">
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="Search_Click" CausesValidation="false" />
            <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" CssClass="btn btn-outline-secondary" OnClick="Reset_Click" CausesValidation="false" />
            <asp:Button ID="btnExportCsv" runat="server" Text="Export to CSV" CssClass="btn btn-outline-success" OnClick="ExportCsv_Click" CausesValidation="false" />
            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-primary" OnClick="Refresh_Click" CausesValidation="false" />
        </div>
    </div>

    <!-- DOCUMENT LISTING TABLE -->
    <div class="ia-card">
        <div class="d-flex justify-content-between align-items-center mb-2">
            <h5 class="mb-0 text-dark"><i class="fas fa-folder-open me-2 text-primary"></i>Documents</h5>
            <strong><asp:Label ID="lblCount" runat="server" CssClass="text-muted" /></strong>
        </div>
        <div class="table-responsive">
            <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" DataKeyNames="DocumentID"
                CssClass="table table-striped table-hover align-middle" OnRowCommand="RowCommand" OnRowDataBound="RowDataBound"
                EmptyDataText="No matching internal audit documents found.">
                <Columns>
                    <asp:TemplateField HeaderText="Document Title">
                        <ItemTemplate>
                            <div class="fw-bold text-dark"><%# Eval("DocumentTitle") %></div>
                            <small class="text-muted"><%# Eval("DocumentDescription") %></small>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DocumentReferenceNo" HeaderText="Reference No" NullDisplayText="—" />
                    <asp:TemplateField HeaderText="Category">
                        <ItemTemplate>
                            <div><%# Eval("CategoryName") %></div>
                            <span class='<%# Convert.ToString(Eval("VisibilityType")) == "PUBLIC" ? "ia-badge-public" : "ia-badge-restricted" %>'>
                                <%# Eval("VisibilityType") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DocumentYear" HeaderText="Year" />
                    <asp:BoundField DataField="DocumentDate" HeaderText="Document Date" DataFormatString="{0:dd MMM yyyy}" />
                    <asp:BoundField DataField="UploadedDate" HeaderText="Uploaded Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                    <asp:BoundField DataField="UploadedBy" HeaderText="Uploaded By" />
                    <asp:TemplateField HeaderText="File Details">
                        <ItemTemplate>
                            <span class="ia-badge-ext"><%# Eval("FileExtension") %></span>
                            <div class="small text-muted mt-1"><%# FormatFileSize(Eval("FileSize")) %></div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <div class="btn-group btn-group-sm">
                                <a href='<%# ViewUrl(Eval("DocumentID")) %>' target="_blank" class="btn btn-outline-info" title="View in browser">
                                    <i class="fas fa-eye"></i> View
                                </a>
                                <a href='<%# DownloadUrl(Eval("DocumentID")) %>' class="btn btn-outline-secondary" title="Download original file">
                                    <i class="fas fa-download"></i> Download
                                </a>
                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditRecord" CommandArgument='<%# Eval("DocumentID") %>' CssClass="btn btn-outline-primary" ToolTip="Edit metadata or replace file" />
                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteRecord" CommandArgument='<%# Eval("DocumentID") %>' CssClass="btn btn-outline-danger" ToolTip="Delete document record" OnClientClick="return confirm('Are you sure you want to delete this document record?');" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <div class="ia-actions mt-3">
            <asp:Button ID="btnPrevious" runat="server" Text="◀ Previous" CssClass="btn btn-outline-secondary btn-sm" OnClick="Previous_Click" CausesValidation="false" />
            <asp:Label ID="lblPage" runat="server" CssClass="align-self-center px-2 fw-semibold" />
            <asp:Button ID="btnNext" runat="server" Text="Next ▶" CssClass="btn btn-outline-secondary btn-sm" OnClick="Next_Click" CausesValidation="false" />
        </div>
    </div>
</div>

