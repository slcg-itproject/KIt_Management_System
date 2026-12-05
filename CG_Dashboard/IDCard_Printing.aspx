<%@ Page Title="ID Card Printing" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IDCard_Printing.aspx.cs" Inherits="CG_Dashboard.IDCard_Printing" %>
<asp:Content ID="Main" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid px-3 px-lg-4 mt-3">
  <h2 class="mb-1">ID Card Printing &amp; Issuance</h2><p class="text-muted">Director approval → Media photograph → Front and back printing → Issue confirmation</p>
  <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
  <div class="row g-2 mb-3"><div class="col-md-4"><div class="card card-body"><strong>Ready to Print</strong><asp:Label ID="lblReadyCount" runat="server" CssClass="fs-3 text-primary" /></div></div>
    <div class="col-md-4"><div class="card card-body"><strong>Awaiting Approval / Photo</strong><asp:Label ID="lblPendingCount" runat="server" CssClass="fs-3 text-warning" /></div></div>
    <div class="col-md-4"><div class="card card-body"><strong>Total Issued</strong><asp:Label ID="lblIssuedCount" runat="server" CssClass="fs-3 text-success" /></div></div></div>
  <div class="card shadow-sm mb-3"><div class="card-body row g-2 align-items-end">
    <div class="col-md-5"><label class="form-label">Reference, official number, name or NIC</label><asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" /></div>
    <div class="col-md-2"><label class="form-label">From</label><asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" /></div>
    <div class="col-md-2"><label class="form-label">To</label><asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" /></div>
    <div class="col-md-3"><asp:Button ID="btnFilter" runat="server" Text="Search & Filter" CssClass="btn btn-primary w-100" OnClick="btnFilter_Click" /></div>
  </div></div>
  <asp:Panel ID="pnlPreview" runat="server" Visible="false" CssClass="card shadow-sm mb-4"><div class="card-body">
    <h4>Print request <asp:Label ID="lblReference" runat="server" /></h4><p><asp:Label ID="lblPerson" runat="server" /></p>
    <div class="alert alert-info">Print the front and back PDFs at actual size (100%) on A4. Previewing or downloading does not issue the card.</div>
    <div class="d-flex flex-wrap gap-2 mb-3"><asp:HyperLink ID="lnkFront" runat="server" Text="Open Front PDF" Target="_blank" CssClass="btn btn-outline-primary" />
      <asp:HyperLink ID="lnkBack" runat="server" Text="Open Back PDF" Target="_blank" CssClass="btn btn-outline-primary" /></div>
    <div class="row g-3"><div class="col-lg-6"><h5>Front</h5><iframe id="frameFront" runat="server" title="ID card front preview" style="width:100%;height:500px;border:1px solid #ced4da"></iframe></div>
      <div class="col-lg-6"><h5>Back</h5><iframe id="frameBack" runat="server" title="ID card back preview" style="width:100%;height:500px;border:1px solid #ced4da"></iframe></div></div>
    <asp:Panel ID="pnlConfirm" runat="server" CssClass="border-top mt-3 pt-3">
      <asp:CheckBox ID="chkPrinted" runat="server" Text=" I confirm both sides were printed successfully and the card was handed over." CssClass="d-block mb-2" />
      <asp:Button ID="btnConfirmIssue" runat="server" Text="Confirm Printed & Issued" CssClass="btn btn-success" OnClick="btnConfirmIssue_Click" OnClientClick="return confirm('Record this identity card as printed and issued?');" />
    </asp:Panel>
  </div></asp:Panel>
  <div class="card shadow-sm mb-3"><div class="card-header fw-bold">Ready to Print</div><div class="table-responsive">
    <asp:GridView ID="gvReady" runat="server" AutoGenerateColumns="false" CssClass="table table-striped mb-0"><Columns>
      <asp:TemplateField HeaderText="Action"><ItemTemplate><asp:HyperLink ID="lnkPrint" runat="server" Text="Print ID Card" CssClass="btn btn-sm btn-success" NavigateUrl='<%# "IDCard_Printing.aspx?ref=" + Server.UrlEncode(Convert.ToString(Eval("MSG_RefID"))) %>' /></ItemTemplate></asp:TemplateField>
      <asp:BoundField DataField="MSG_RefID" HeaderText="Reference" HtmlEncode="true" /><asp:BoundField DataField="OfficialNumber" HeaderText="Official no." HtmlEncode="true" />
      <asp:BoundField DataField="PersonName" HeaderText="Personnel" HtmlEncode="true" /><asp:BoundField DataField="NationalIdentityCardNo" HeaderText="NIC" HtmlEncode="true" />
      <asp:BoundField DataField="DirectorStatus" HeaderText="Director" HtmlEncode="true" /><asp:BoundField DataField="MediaStatus" HeaderText="Media" HtmlEncode="true" />
      <asp:BoundField DataField="PrintingStatus" HeaderText="Printing" HtmlEncode="true" />
    </Columns><EmptyDataTemplate><div class="p-3 text-muted">No requests are ready to print.</div></EmptyDataTemplate></asp:GridView>
  </div></div>
  <div class="card shadow-sm mb-3"><div class="card-header fw-bold">Pending ID Card Requests</div><div class="table-responsive">
    <asp:GridView ID="gvPending" runat="server" AutoGenerateColumns="false" CssClass="table table-striped mb-0"><Columns>
      <asp:BoundField DataField="MSG_RefID" HeaderText="Reference" HtmlEncode="true" /><asp:BoundField DataField="OfficialNumber" HeaderText="Official no." HtmlEncode="true" />
      <asp:BoundField DataField="PersonName" HeaderText="Personnel" HtmlEncode="true" /><asp:BoundField DataField="NationalIdentityCardNo" HeaderText="NIC" HtmlEncode="true" />
      <asp:BoundField DataField="DirectorStatus" HeaderText="Director" HtmlEncode="true" /><asp:BoundField DataField="MediaStatus" HeaderText="Media" HtmlEncode="true" />
      <asp:BoundField DataField="PrintingStatus" HeaderText="Printing" HtmlEncode="true" />
    </Columns><EmptyDataTemplate><div class="p-3 text-muted">No pending requests match the filters.</div></EmptyDataTemplate></asp:GridView>
  </div></div>
  <div class="card shadow-sm mb-4"><div class="card-header fw-bold">Issued ID Card History</div><div class="table-responsive">
    <asp:GridView ID="gvIssued" runat="server" AutoGenerateColumns="false" CssClass="table table-striped mb-0"><Columns>
      <asp:BoundField DataField="MSG_RefID" HeaderText="Reference" HtmlEncode="true" /><asp:BoundField DataField="OfficialNumber" HeaderText="Official no." HtmlEncode="true" />
      <asp:BoundField DataField="PersonName" HeaderText="Personnel" HtmlEncode="true" /><asp:BoundField DataField="NationalIdentityCardNo" HeaderText="NIC" HtmlEncode="true" />
      <asp:BoundField DataField="DirectorStatus" HeaderText="Director" HtmlEncode="true" /><asp:BoundField DataField="MediaStatus" HeaderText="Media" HtmlEncode="true" />
      <asp:BoundField DataField="IssuedAt" HeaderText="Issued at (UTC)" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
      <asp:BoundField DataField="IssuedByNIC" HeaderText="Issued by" HtmlEncode="true" /><asp:BoundField DataField="PrintingStatus" HeaderText="Status" HtmlEncode="true" />
    </Columns><EmptyDataTemplate><div class="p-3 text-muted">No issued cards match the filters.</div></EmptyDataTemplate></asp:GridView>
  </div></div>
</div>
</asp:Content>
