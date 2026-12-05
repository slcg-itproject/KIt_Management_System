<%@ Page Title="Stock Authorization" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Officer_Bar_Stock_Authorization.aspx.cs" Inherits="CG_Dashboard.Officer_Bar_Stock_Authorization" %>
<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .bar-auth-wrap { max-width: 1440px; margin: 0 auto; }
        .bar-auth-label { display: block; font-size: .85rem; font-weight: 600; color: #334e68; margin-bottom: 6px; }
        .bar-auth-filter .form-control { width: 100%; height: 38px; display: block; border-radius: 6px; }
        .bar-auth-kpi { border-radius: 10px; border: 1px solid #d9e2ec; background: #fff; padding: .85rem 1.1rem; box-shadow: 0 3px 10px rgba(15,23,42,.04); }
        .bar-auth-kpi-label { font-size: .75rem; font-weight: 700; text-transform: uppercase; letter-spacing: .4px; color: #627d98; }
        .bar-auth-kpi-num { font-size: 1.5rem; font-weight: 700; color: #102a43; line-height: 1.25; }
    </style>
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid px-3 px-lg-4 mt-3 bar-auth-wrap">
  <div class="d-flex flex-wrap justify-content-between align-items-center mb-3">
    <div class="mb-2 mb-md-0">
      <h2 class="mb-1"><asp:Label ID="lblTitle" runat="server" /></h2>
      <div class="d-flex flex-wrap align-items-center">
        <span class="text-muted mr-2">Review received stock before it becomes available for FIFO sales.</span>
        <asp:Label ID="lblRoleNotice" runat="server" />
      </div>
    </div>
    <div class="d-flex flex-wrap align-items-center">
      <a id="lnkBackToDashboard" href="Officers_Bar_Quick_Access.aspx" class="btn btn-sm font-weight-bold text-white shadow-sm btn-back-dashboard mr-2 mb-1" title="Back to Bar Management System">
        <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
      </a>
      <asp:HyperLink ID="lnkManageOfficers" runat="server" Visible="false" CssClass="btn btn-outline-primary btn-sm mr-2 mb-1 font-weight-bold">
        <i class="fas fa-user-shield mr-1"></i> Manage Authorizing Officers
      </asp:HyperLink>
      <a href="Bar_Purchase_Management.aspx?bar=Officers" class="btn btn-outline-secondary btn-sm mb-1">Back to Oncharge</a>
    </div>
  </div>

  <!-- KPI & DESIGNATED OFFICERS -->
  <div class="row mb-3">
    <div class="col-md-3 col-sm-6 mb-2 mb-md-0">
      <div class="bar-auth-kpi border-left border-warning" style="border-left-width: 4px !important;">
        <div class="bar-auth-kpi-label">Pending Authorization</div>
        <div class="bar-auth-kpi-num text-warning"><asp:Label ID="lblPendingCount" runat="server" Text="0" /></div>
      </div>
    </div>
    <div class="col-md-3 col-sm-6 mb-2 mb-md-0">
      <div class="bar-auth-kpi border-left border-success" style="border-left-width: 4px !important;">
        <div class="bar-auth-kpi-label">Authorized</div>
        <div class="bar-auth-kpi-num text-success"><asp:Label ID="lblApprovedCount" runat="server" Text="0" /></div>
      </div>
    </div>
    <div class="col-md-3 col-sm-6 mb-2 mb-sm-0">
      <div class="bar-auth-kpi border-left border-danger" style="border-left-width: 4px !important;">
        <div class="bar-auth-kpi-label">Rejected</div>
        <div class="bar-auth-kpi-num text-danger"><asp:Label ID="lblRejectedCount" runat="server" Text="0" /></div>
      </div>
    </div>
    <div class="col-md-3 col-sm-6">
      <div class="bar-auth-kpi h-100">
        <div class="bar-auth-kpi-label mb-1">Assigned Authorizing Officers</div>
        <div><asp:Literal ID="litAuthorizingOfficers" runat="server" /></div>
      </div>
    </div>
  </div>

  <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
  <div class="card shadow-sm mb-3 bar-auth-filter"><div class="card-body"><div class="row align-items-end">
    <div class="col-6 col-lg-2 mb-2 mb-lg-0"><label class="bar-auth-label" for="<%= ddlStatus.ClientID %>">Status</label><asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control"><asp:ListItem Value="Pending">Pending Authorization</asp:ListItem><asp:ListItem Value="Approved">Authorized</asp:ListItem><asp:ListItem Value="Rejected">Rejected</asp:ListItem><asp:ListItem Value="All">All</asp:ListItem></asp:DropDownList></div>
    <div class="col-12 col-lg-4 mb-2 mb-lg-0"><label class="bar-auth-label" for="<%= txtSearch.ClientID %>">Reference, item, invoice, supplier or officer</label><asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" placeholder="Search reference, item, invoice, supplier, officer..." /></div>
    <div class="col-6 col-lg-2 mb-2 mb-lg-0"><label class="bar-auth-label" for="<%= txtFrom.ClientID %>">From</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="form-control" /></div>
    <div class="col-6 col-lg-2 mb-2 mb-lg-0"><label class="bar-auth-label" for="<%= txtTo.ClientID %>">To</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="form-control" /></div>
    <div class="col-12 col-lg-2"><asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary btn-block w-100" OnClick="btnFilter_Click" /></div>
  </div></div></div>
  <div class="card shadow-sm"><div class="card-header font-weight-bold d-flex justify-content-between align-items-center"><span>Stock on-charge transactions</span><small class="text-muted font-weight-normal">Separation of duties: You cannot approve invoices you submitted yourself.</small></div><div class="table-responsive"><asp:GridView ID="gvTransactions" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-hover mb-0"><Columns>
    <asp:TemplateField HeaderText="Review"><ItemTemplate>
      <asp:HyperLink ID="lnkReview" runat="server"
        CssClass='<%# Convert.ToString(Eval("ApprovalStatus")) == "Pending" ? (string.Equals(Convert.ToString(Eval("ReceivedByNIC")), CurrentUserNic, StringComparison.OrdinalIgnoreCase) ? "btn btn-sm btn-outline-secondary text-nowrap" : "btn btn-sm btn-primary text-nowrap") : "btn btn-sm btn-outline-primary text-nowrap" %>'
        Text='<%# Convert.ToString(Eval("ApprovalStatus")) == "Pending" ? (string.Equals(Convert.ToString(Eval("ReceivedByNIC")), CurrentUserNic, StringComparison.OrdinalIgnoreCase) ? "View (Self-Submitted)" : "Review / Decide") : "View Details" %>'
        NavigateUrl='<%# "Bar_Purchase_Approval.aspx?ref=" + Server.UrlEncode(Convert.ToString(Eval("PurchaseReference"))) %>' />
    </ItemTemplate></asp:TemplateField>
    <asp:BoundField DataField="PurchaseReference" HeaderText="Reference" HtmlEncode="true" />
    <asp:TemplateField HeaderText="Status"><ItemTemplate>
      <span class='<%# Convert.ToString(Eval("ApprovalStatus")) == "Approved" ? "badge badge-success" : Convert.ToString(Eval("ApprovalStatus")) == "Rejected" ? "badge badge-danger" : "badge badge-warning text-dark" %>'><%# Server.HtmlEncode(Convert.ToString(Eval("StatusLabel"))) %></span>
      <div class="small text-muted" style='<%# Convert.ToString(Eval("ApprovalStatus")) == "Pending" ? "display:none;" : "" %>'>
        <%# Server.HtmlEncode(Convert.ToString(Eval("DecisionOfficerName"))) %>
      </div>
    </ItemTemplate></asp:TemplateField>
    <asp:BoundField DataField="ItemCode" HeaderText="Item code" HtmlEncode="true" />
    <asp:BoundField DataField="ItemName" HeaderText="Item" HtmlEncode="true" />
    <asp:TemplateField HeaderText="Received / Stock"><ItemTemplate>
      <div><strong><%# Eval("ReceivedQuantity") %></strong> <%# Server.HtmlEncode(Convert.ToString(Eval("PurchaseUnit"))) %></div>
      <small class="text-muted">+<%# Eval("StockUnitsReceived") %> <%# Server.HtmlEncode(Convert.ToString(Eval("SalesUnit"))) %></small>
    </ItemTemplate></asp:TemplateField>
    <asp:BoundField DataField="UnitCostPrice" HeaderText="Cost / Unit (Rs.)" DataFormatString="{0:N2}" />
    <asp:BoundField DataField="SellingPricePerSalesUnit" HeaderText="Selling / Sales Unit (Rs.)" DataFormatString="{0:N2}" />
    <asp:BoundField DataField="TotalAmount" HeaderText="Invoice Total (Rs.)" DataFormatString="{0:N2}" />
    <asp:BoundField DataField="SupplierName" HeaderText="Supplier" HtmlEncode="true" />
    <asp:BoundField DataField="InvoiceNumber" HeaderText="Invoice" HtmlEncode="true" />
    <asp:BoundField DataField="PurchaseDate" HeaderText="Invoice Date" DataFormatString="{0:yyyy-MM-dd}" />
    <asp:TemplateField HeaderText="Submitted By"><ItemTemplate>
      <div><%# Server.HtmlEncode(Convert.ToString(Eval("SubmittedByName"))) %></div>
      <small class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ReceivedByNIC"))) %></small>
    </ItemTemplate></asp:TemplateField>
    <asp:BoundField DataField="SubmittedDate" HeaderText="Stock Entry" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
  </Columns><EmptyDataTemplate><div class="p-4 text-muted text-center">No stock on-charge records match these filters.</div></EmptyDataTemplate></asp:GridView></div></div>
</div>
</asp:Content>
