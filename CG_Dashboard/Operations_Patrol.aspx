<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Operations_Patrol.aspx.cs" Inherits="CG_Dashboard.Operations_Patrol" MasterPageFile="~/Site1.Master" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="PatrolContent" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid py-3">
    <h2>Patrol operations</h2>
    <p>Record sea, foot, bike, APC, ATV and other patrols. Close or cancel a patrol to retain its history.</p>
    <asp:Label ID="lblStatus" runat="server" CssClass="d-block mb-2 fw-bold" />
    <div class="card card-body mb-3">
        <h4>Patrol record</h4>
        <div class="row g-2">
            <div class="col-md-2"><label>Patrol ID</label><asp:TextBox ID="txtPatrolID" runat="server" CssClass="form-control" TextMode="Number" /></div>
            <div class="col-md-2 d-flex align-items-end"><asp:Button ID="btnLoad" runat="server" Text="Load" CssClass="btn btn-outline-primary" OnClick="btnLoad_Click" CausesValidation="false" /></div>
            <div class="col-md-4"><label>Category</label><asp:DropDownList ID="ddlPatrolType" runat="server" CssClass="form-select"><asp:ListItem>Sea</asp:ListItem><asp:ListItem>Foot</asp:ListItem><asp:ListItem>Bike</asp:ListItem><asp:ListItem>APC</asp:ListItem><asp:ListItem>ATV</asp:ListItem><asp:ListItem>Other</asp:ListItem></asp:DropDownList></div>
            <div class="col-md-4"><label>Status</label><asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select"><asp:ListItem>Active</asp:ListItem><asp:ListItem>Closed</asp:ListItem><asp:ListItem>Cancelled</asp:ListItem></asp:DropDownList></div>
            <div class="col-md-3"><label>Region</label><asp:TextBox ID="txtRegion" runat="server" CssClass="form-control" MaxLength="20" /></div>
            <div class="col-md-3"><label>Station</label><asp:TextBox ID="txtStation" runat="server" CssClass="form-control" MaxLength="100" /></div>
            <div class="col-md-3"><label>Start</label><asp:TextBox ID="txtStart" runat="server" CssClass="form-control" TextMode="DateTimeLocal" /></div>
            <div class="col-md-3"><label>End</label><asp:TextBox ID="txtEnd" runat="server" CssClass="form-control" TextMode="DateTimeLocal" /></div>
            <div class="col-md-6"><label>From location</label><asp:TextBox ID="txtLocationFrom" runat="server" CssClass="form-control" MaxLength="200" /></div>
            <div class="col-md-6"><label>To location</label><asp:TextBox ID="txtLocationTo" runat="server" CssClass="form-control" MaxLength="200" /></div>
            <div class="col-md-4"><label>Officers</label><asp:TextBox ID="txtOfficers" runat="server" CssClass="form-control" TextMode="Number" Text="0" /></div>
            <div class="col-md-4"><label>Senior sailors</label><asp:TextBox ID="txtSenior" runat="server" CssClass="form-control" TextMode="Number" Text="0" /></div>
            <div class="col-md-4"><label>Junior sailors</label><asp:TextBox ID="txtJunior" runat="server" CssClass="form-control" TextMode="Number" Text="0" /></div>
            <div class="col-12"><label>Remarks</label><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" MaxLength="1000" Rows="3" /></div>
        </div>
        <div class="mt-3"><asp:Button ID="btnSave" runat="server" Text="Save patrol" CssClass="btn btn-primary" OnClick="btnSave_Click" /> <asp:Button ID="btnNew" runat="server" Text="New record" CssClass="btn btn-outline-secondary" OnClick="btnNew_Click" CausesValidation="false" /></div>
    </div>
    <div class="card card-body mb-3">
        <h4>Assigned personnel</h4>
        <p>Add an official number to the loaded patrol. Personnel master data stays in HRMS.</p>
        <div class="row g-2">
            <div class="col-md-4"><label>Official number</label><asp:TextBox ID="txtOfficialNumber" runat="server" CssClass="form-control" MaxLength="30" /></div>
            <div class="col-md-4"><label>Duty role</label><asp:TextBox ID="txtDutyRole" runat="server" CssClass="form-control" MaxLength="100" /></div>
            <div class="col-md-4 d-flex align-items-end"><asp:Button ID="btnAssign" runat="server" Text="Assign personnel" CssClass="btn btn-outline-primary" OnClick="btnAssign_Click" /></div>
        </div>
        <asp:GridView ID="gvPersonnel" runat="server" AutoGenerateColumns="true" CssClass="table table-sm mt-3" EmptyDataText="No personnel assigned." />
    </div>
    <ops:OperationsRecordBrowser ID="OperationsRecordBrowser1" runat="server" />
</div>
</asp:Content>
