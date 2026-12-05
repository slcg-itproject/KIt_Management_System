<%@ Page Title="ID Card Photo Upload" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IDCard_Media_Upload.aspx.cs" Inherits="CG_Dashboard.IDCard_Media_Upload" %>
<asp:Content ID="Main" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid px-3 px-lg-4 mt-3">
  <h2 class="mb-1">ID Card Photo Upload</h2><p class="text-muted">Media Unit · approved Director requests</p>
  <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3" />
  <div class="card shadow-sm mb-3"><div class="card-body">
    <label class="form-label fw-bold">Search personnel by official number, name or NIC</label>
    <div class="input-group mb-3"><asp:TextBox ID="txtPersonSearch" runat="server" CssClass="form-control" MaxLength="100" />
      <asp:Button ID="btnPersonSearch" runat="server" Text="Search Personnel" CssClass="btn btn-primary" OnClick="btnPersonSearch_Click" /></div>
    <div class="table-responsive"><asp:GridView ID="gvPeople" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-striped" OnRowCommand="gvPeople_RowCommand"><Columns>
      <asp:TemplateField HeaderText="Select"><ItemTemplate><asp:LinkButton ID="btnSelect" runat="server" Text="Select" CssClass="btn btn-sm btn-outline-primary" CommandName="SelectPerson" CommandArgument='<%# Eval("NATIONAL_ID") %>' Visible='<%# CanAct %>' /></ItemTemplate></asp:TemplateField>
      <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Navy No." HtmlEncode="true" />
      <asp:BoundField DataField="OCGN_SLCG_number" HeaderText="SLCG No." HtmlEncode="true" />
      <asp:BoundField DataField="NAME_initial" HeaderText="Name with initials" HtmlEncode="true" />
      <asp:BoundField DataField="FULL_NAME" HeaderText="Full name" HtmlEncode="true" />
      <asp:BoundField DataField="NATIONAL_ID" HeaderText="NIC" HtmlEncode="true" />
      <asp:BoundField DataField="RANK_RATE" HeaderText="Rank" HtmlEncode="true" />
      <asp:BoundField DataField="Station" HeaderText="Station" HtmlEncode="true" />
    </Columns><EmptyDataTemplate>No matching personnel found.</EmptyDataTemplate></asp:GridView></div>
  </div></div>
  <div class="card shadow-sm mb-3"><div class="card-header fw-bold">Director approved ID card requests</div><div class="table-responsive">
    <asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-hover mb-0"><Columns>
      <asp:TemplateField HeaderText="Open"><ItemTemplate><asp:HyperLink ID="lnkRequest" runat="server" CssClass="btn btn-sm btn-outline-primary" Text="View" NavigateUrl='<%# "IDCard_Media_Upload.aspx?ref=" + Server.UrlEncode(Convert.ToString(Eval("MSG_RefID"))) %>' /></ItemTemplate></asp:TemplateField>
      <asp:BoundField DataField="MSG_RefID" HeaderText="Request reference" HtmlEncode="true" />
      <asp:BoundField DataField="OfficialNumber" HeaderText="Official no." HtmlEncode="true" />
      <asp:BoundField DataField="PersonName" HeaderText="Personnel" HtmlEncode="true" />
      <asp:BoundField DataField="NationalIdentityCardNo" HeaderText="NIC" HtmlEncode="true" />
      <asp:BoundField DataField="DirectorStatus" HeaderText="Director" HtmlEncode="true" />
      <asp:BoundField DataField="MediaStatus" HeaderText="Photo upload" HtmlEncode="true" />
    </Columns><EmptyDataTemplate><div class="p-3 text-muted">No approved requests match the search.</div></EmptyDataTemplate></asp:GridView>
  </div></div>
  <asp:Panel ID="pnlUpload" runat="server" Visible="false" CssClass="card shadow-sm mb-4"><div class="card-body">
    <h4>Request <asp:Label ID="lblReference" runat="server" /></h4>
    <p><asp:Label ID="lblPerson" runat="server" /> · <asp:Label ID="lblUploadStatus" runat="server" /></p>
    <asp:Image ID="imgCurrent" runat="server" Visible="false" Width="120" CssClass="rounded border mb-2" />
    <asp:Panel ID="pnlAction" runat="server" Visible="false">
      <asp:HiddenField ID="hfSelectedNIC" runat="server" />
      <p>Selected HRMS person: <strong><asp:Label ID="lblSelected" runat="server" Text="Select a person from the search results." /></strong></p>
      <label class="form-label">Official photograph (JPG or PNG, up to 5 MB; at least 250×300 px)</label>
      <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control mb-2" accept=".jpg,.jpeg,.png,image/jpeg,image/png" />
      <img id="photoPreview" alt="Photograph preview" style="display:none;max-width:160px;max-height:220px" class="rounded border mb-2" />
      <div><asp:Button ID="btnUpload" runat="server" Text="Submit Photograph" CssClass="btn btn-success" OnClick="btnUpload_Click" /></div>
    </asp:Panel>
  </div></asp:Panel>
</div>
<script>
(function(){var input=document.getElementById('<%= fuPhoto.ClientID %>'), preview=document.getElementById('photoPreview');
 if(input&&preview)input.addEventListener('change',function(){var file=input.files&&input.files[0];if(!file){preview.style.display='none';return;}
 var reader=new FileReader();reader.onload=function(){preview.src=reader.result;preview.style.display='block';};reader.readAsDataURL(file);});})();
</script>
</asp:Content>
