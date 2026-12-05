<%@ Page Title="Identity Card Report" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IdentityCardReport.aspx.cs" Inherits="CG_Dashboard.IdentityCardReport" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-header {
            color: #0a4b6e;
            font-weight: 700;
            padding: 15px 0;
        }
        .report-controls {
            background: white;
            padding: 15px;
            border-radius: 5px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
        .report-controls .btn {
            margin: 0 5px;
        }
        .report-container {
            background: white;
            padding: 10px;
            border-radius: 5px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .status-badge {
            padding: 5px 10px;
            border-radius: 20px;
            font-weight: bold;
            font-size: 12px;
            display: inline-block;
        }
        .status-approved { background: #28a745; color: white; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Controls - Visible only on screen -->
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <h3 class="page-header">
                    <i class="fas fa-file-pdf"></i> Identity Card Report
                    <asp:Label ID="lblStatus" runat="server" CssClass="status-badge status-approved float-end mt-1"></asp:Label>
                </h3>
                <hr />
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- Report Controls -->
        <div class="report-controls">
            <div class="row">
                <div class="col-md-12">
                    <div class="btn-group" role="group">
                        <asp:Button ID="btnPrint" runat="server" Text="Print Report" CssClass="btn btn-primary" OnClientClick="printReport(); return false;" />
                        <asp:Button ID="btnExportPDF" runat="server" Text="Export PDF" CssClass="btn btn-success" OnClick="btnExportPDF_Click" />
                        <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel" CssClass="btn btn-info" OnClick="btnExportExcel_Click" />
                        <asp:Button ID="btnBack" runat="server" Text="Back to List" CssClass="btn btn-secondary" OnClick="btnBack_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <asp:HiddenField ID="hdnFormID" runat="server" />
    <asp:HiddenField ID="hdnMSG_RefID" runat="server" />

    <!-- Report Viewer -->
    <div class="report-container">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <rsweb:ReportViewer ID="ReportViewer1" runat="server" 
            ProcessingMode="Local" 
            Width="100%" 
            Height="800px"
            ShowPrintButton="true"
            ShowExportControls="true"
            ShowZoomControl="true"
            ShowToolBar="true"
            ShowRefreshButton="true"
            ShowFindControls="true"
            ShowBackButton="false"
            ShowPageNavigationControls="true"
            SizeToReportContent="false"
            ZoomMode="Percent"
            ZoomPercent="100">
        </rsweb:ReportViewer>
    </div>

    <script type="text/javascript">
        function printReport() {
            var reportFrame = document.getElementById('<%= ReportViewer1.ClientID %>');
            if (reportFrame) {
                // Trigger print from report viewer
                reportFrame.focus();
                reportFrame.contentWindow.print();
            }
        }
    </script>
</asp:Content>
