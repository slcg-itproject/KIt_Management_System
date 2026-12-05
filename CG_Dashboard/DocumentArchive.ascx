<%@ Control Language="C#" AutoEventWireup="false" CodeBehind="DocumentArchive.ascx.cs" Inherits="CG_Dashboard.DocumentArchive" %>
<style>
.archive-wrap{padding:20px;background:#f3f6f9;min-height:75vh}.archive-card{background:#fff;border-radius:10px;box-shadow:0 3px 16px #dce4ea;margin-bottom:20px;padding:20px}.archive-title{color:#0a4b6e}.archive-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:12px}.archive-grid label{display:block;font-weight:600;margin-bottom:4px}.archive-grid input,.archive-grid select,.archive-grid textarea{width:100%;box-sizing:border-box}.archive-actions{margin-top:14px;display:flex;gap:8px;flex-wrap:wrap}.archive-table{overflow-x:auto}.archive-table table{width:100%}@media(max-width:900px){.archive-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}@media(max-width:560px){.archive-grid{grid-template-columns:1fr}}
</style>
<div class="archive-wrap container-fluid">
  <h2 class="archive-title"><asp:Literal ID="litHeading" runat="server" /></h2>
  <p>Manage PDF records and find documents by date, title, name, reference, or description.</p>
  <p><a href="CG_Generals.aspx">CG Generals</a> · <a href="DG_Memorandum.aspx">DG Memorandums</a> · <a href="Admin_Meeting.aspx">Admin Meetings</a> · <a href="Book_References.aspx">Book References</a></p>
  <asp:Label ID="lblMessage" runat="server" EnableViewState="false" CssClass="d-block mb-3 fw-bold" />
  <asp:Panel ID="pnlEntry" runat="server" CssClass="archive-card">
    <h4><asp:Literal ID="litEntryHeading" runat="server" /></h4>
    <asp:HiddenField ID="hfEditId" runat="server" />
    <div class="archive-grid">
      <div><label>Date *</label><asp:TextBox ID="txtEntryDate" runat="server" TextMode="Date" CssClass="form-control" /></div>
      <div><label>Subject / title</label><asp:TextBox ID="txtEntryTitle" runat="server" MaxLength="250" CssClass="form-control" /></div>
      <div><label>Name</label><asp:TextBox ID="txtEntryName" runat="server" MaxLength="200" CssClass="form-control" /></div>
      <div><label>Reference number</label><asp:TextBox ID="txtEntryReference" runat="server" MaxLength="100" CssClass="form-control" /></div>
      <asp:Panel ID="pnlParticipants" runat="server"><label>Participants</label><asp:TextBox ID="txtEntryParticipants" runat="server" MaxLength="500" CssClass="form-control" /></asp:Panel>
      <div><label>Description</label><asp:TextBox ID="txtEntryDescription" runat="server" MaxLength="800" CssClass="form-control" /></div>
      <div><label>PDF file(s) <asp:Literal ID="litFileRequirement" runat="server" /></label><asp:FileUpload ID="fuPdf" runat="server" CssClass="form-control" AllowMultiple="true" /></div>
    </div>
    <div class="archive-actions"><asp:Button ID="btnSave" runat="server" Text="Save document" CssClass="btn btn-primary" OnClick="Save_Click" /><asp:Button ID="btnCancel" runat="server" Text="Cancel edit" CssClass="btn btn-outline-secondary" OnClick="Cancel_Click" /></div>
  </asp:Panel>
  <div class="archive-card">
    <h4>Search and filter</h4>
    <div class="archive-grid">
      <div><label>Keyword</label><asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" placeholder="Description or file name" /></div>
      <div><label>Title / subject</label><asp:TextBox ID="txtFilterTitle" runat="server" CssClass="form-control" /></div>
      <div><label>Name / participants</label><asp:TextBox ID="txtFilterName" runat="server" CssClass="form-control" /></div>
      <div><label>Reference number</label><asp:TextBox ID="txtFilterReference" runat="server" CssClass="form-control" /></div>
      <div><label>Exact date</label><asp:TextBox ID="txtFilterDate" runat="server" TextMode="Date" CssClass="form-control" /></div>
      <div><label>From date</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="form-control" /></div>
      <div><label>To date</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="form-control" /></div>
      <div><label>Month</label><asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-select"><asp:ListItem Value="">Any month</asp:ListItem><asp:ListItem Value="1">January</asp:ListItem><asp:ListItem Value="2">February</asp:ListItem><asp:ListItem Value="3">March</asp:ListItem><asp:ListItem Value="4">April</asp:ListItem><asp:ListItem Value="5">May</asp:ListItem><asp:ListItem Value="6">June</asp:ListItem><asp:ListItem Value="7">July</asp:ListItem><asp:ListItem Value="8">August</asp:ListItem><asp:ListItem Value="9">September</asp:ListItem><asp:ListItem Value="10">October</asp:ListItem><asp:ListItem Value="11">November</asp:ListItem><asp:ListItem Value="12">December</asp:ListItem></asp:DropDownList></div>
      <div><label>Year</label><asp:TextBox ID="txtYear" runat="server" TextMode="Number" CssClass="form-control" /></div>
    </div>
    <div class="archive-actions"><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="Search_Click" /><asp:Button ID="btnClearFilters" runat="server" Text="Clear filters" CssClass="btn btn-outline-secondary" OnClick="Reset_Click" /><asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-primary" OnClick="Refresh_Click" /></div>
  </div>
  <div class="archive-card archive-table">
    <strong><asp:Label ID="lblCount" runat="server" /></strong>
    <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="table table-striped table-hover mt-2" OnRowCommand="RowCommand" OnRowDataBound="RowDataBound" EmptyDataText="No matching records found.">
      <Columns>
        <asp:BoundField DataField="DocumentDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
        <asp:BoundField DataField="SubjectTitle" HeaderText="Subject / title" />
        <asp:BoundField DataField="ReferenceNo" HeaderText="Reference" />
        <asp:BoundField DataField="PersonName" HeaderText="Name" />
        <asp:BoundField DataField="Description" HeaderText="Description" />
        <asp:TemplateField HeaderText="File"><ItemTemplate><a href='<%# FileUrl(Eval("ID"), "view") %>' target="_blank" rel="noopener">View PDF</a> · <a href='<%# FileUrl(Eval("ID"), "download") %>'>Download</a></ItemTemplate></asp:TemplateField>
        <asp:TemplateField HeaderText="Manage"><ItemTemplate><asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditRecord" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-sm btn-outline-primary me-1" /><asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteRecord" CommandArgument='<%# Eval("ID") %>' CssClass="btn btn-sm btn-outline-danger" OnClientClick="return confirm('Delete this record?');" /></ItemTemplate></asp:TemplateField>
      </Columns>
    </asp:GridView>
    <div class="archive-actions"><asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="btn btn-outline-secondary" OnClick="Previous_Click" /><asp:Label ID="lblPage" runat="server" CssClass="align-self-center" /><asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-outline-secondary" OnClick="Next_Click" /></div>
  </div>
</div>
