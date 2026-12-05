<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Operations_Assets.aspx.cs" Inherits="CG_Dashboard.Operations_Assets" MasterPageFile="~/Site1.Master" %>
<%@ Register Src="~/OperationsRecordBrowser.ascx" TagPrefix="ops" TagName="OperationsRecordBrowser" %>
<asp:Content ID="AssetsContent" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="container-fluid py-3">
    <h2>Operations assets and maintenance</h2>
    <p>Maintain the existing ship and craft register, vehicle and drone registers, and their defect and repair history.</p>
    <asp:Label ID="lblStatus" runat="server" CssClass="d-block mb-2 fw-bold" />
    <div class="card card-body mb-3">
        <h4>Asset register</h4>
        <div class="row g-2">
            <div class="col-md-3"><label>Asset type</label><asp:DropDownList ID="ddlAssetKind" runat="server" CssClass="form-select"><asp:ListItem Value="Ship">Ship or craft</asp:ListItem><asp:ListItem Value="Vehicle">Vehicle</asp:ListItem><asp:ListItem Value="Drone">Drone</asp:ListItem></asp:DropDownList></div>
            <div class="col-md-3"><label>Asset ID</label><asp:TextBox ID="txtAssetID" runat="server" CssClass="form-control" TextMode="Number" /></div>
            <div class="col-md-3 d-flex align-items-end"><asp:Button ID="btnLoadAsset" runat="server" Text="Load asset" CssClass="btn btn-outline-primary" OnClick="btnLoadAsset_Click" CausesValidation="false" /></div>
            <div class="col-md-3"><label>Status</label><asp:DropDownList ID="ddlAssetStatus" runat="server" CssClass="form-select"><asp:ListItem>Operational</asp:ListItem><asp:ListItem>Non-operational</asp:ListItem><asp:ListItem>Inactive</asp:ListItem></asp:DropDownList></div>
            <div class="col-md-4"><label>Official number, registration or serial</label><asp:TextBox ID="txtIdentifier" runat="server" CssClass="form-control" MaxLength="60" /></div>
            <div class="col-md-4"><label>Name (ship or drone)</label><asp:TextBox ID="txtAssetName" runat="server" CssClass="form-control" MaxLength="100" /></div>
            <div class="col-md-4"><label>Class, vehicle type or model</label><asp:TextBox ID="txtAssetClass" runat="server" CssClass="form-control" MaxLength="100" /></div>
            <div class="col-md-4"><label>Region</label><asp:TextBox ID="txtRegion" runat="server" CssClass="form-control" MaxLength="20" /></div>
            <div class="col-md-4"><label>Station or location</label><asp:TextBox ID="txtStation" runat="server" CssClass="form-control" MaxLength="100" /></div>
            <div class="col-md-12"><label>Notes</label><asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="1000" /></div>
        </div>
        <div class="mt-3"><asp:Button ID="btnSaveAsset" runat="server" Text="Save asset" CssClass="btn btn-primary" OnClick="btnSaveAsset_Click" /> <asp:Button ID="btnNewAsset" runat="server" Text="New asset" CssClass="btn btn-outline-secondary" OnClick="btnNewAsset_Click" CausesValidation="false" /></div>
    </div>
    <div class="card card-body mb-3">
        <h4>Defect and maintenance history</h4>
        <p>Select and load an asset above, then record or update its maintenance entry. Completed entries remain in the history.</p>
        <div class="row g-2">
            <div class="col-md-3"><label>Maintenance ID</label><asp:TextBox ID="txtMaintenanceID" runat="server" CssClass="form-control" TextMode="Number" /></div>
            <div class="col-md-3 d-flex align-items-end"><asp:Button ID="btnLoadMaintenance" runat="server" Text="Load maintenance" CssClass="btn btn-outline-primary" OnClick="btnLoadMaintenance_Click" CausesValidation="false" /></div>
            <div class="col-md-3"><label>Reported at</label><asp:TextBox ID="txtReportedAt" runat="server" CssClass="form-control" TextMode="DateTimeLocal" /></div>
            <div class="col-md-3"><label>Completed at</label><asp:TextBox ID="txtCompletedAt" runat="server" CssClass="form-control" TextMode="DateTimeLocal" /></div>
            <div class="col-md-4"><label>Status</label><asp:DropDownList ID="ddlMaintenanceStatus" runat="server" CssClass="form-select"><asp:ListItem>Open</asp:ListItem><asp:ListItem>In progress</asp:ListItem><asp:ListItem>Completed</asp:ListItem><asp:ListItem>Cancelled</asp:ListItem></asp:DropDownList></div>
            <div class="col-md-4"><label>Cost</label><asp:TextBox ID="txtCost" runat="server" CssClass="form-control" TextMode="Number" /></div>
            <div class="col-12"><label>Defect</label><asp:TextBox ID="txtDefect" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" /></div>
            <div class="col-12"><label>Work performed</label><asp:TextBox ID="txtWork" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="2000" /></div>
        </div>
        <div class="mt-3"><asp:Button ID="btnSaveMaintenance" runat="server" Text="Save maintenance" CssClass="btn btn-primary" OnClick="btnSaveMaintenance_Click" /> <asp:Button ID="btnNewMaintenance" runat="server" Text="New maintenance" CssClass="btn btn-outline-secondary" OnClick="btnNewMaintenance_Click" CausesValidation="false" /></div>
    </div>
    <details class="mb-3"><summary class="h5">Search ships and craft</summary><ops:OperationsRecordBrowser ID="ShipBrowser" runat="server" TableKey="Ship_Craft" /></details>
    <details class="mb-3"><summary class="h5">Search vehicles</summary><ops:OperationsRecordBrowser ID="VehicleBrowser" runat="server" TableKey="OperationsVehicle" /></details>
    <details class="mb-3"><summary class="h5">Search drones</summary><ops:OperationsRecordBrowser ID="DroneBrowser" runat="server" TableKey="OperationsDrone" /></details>
    <details class="mb-3"><summary class="h5">Search maintenance history</summary><ops:OperationsRecordBrowser ID="MaintenanceBrowser" runat="server" TableKey="OperationsAssetMaintenance" /></details>
</div>
</asp:Content>
