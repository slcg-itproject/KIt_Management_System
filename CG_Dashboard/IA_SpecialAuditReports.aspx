<%@ Page Title="Special Audit Reports (Restricted)" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IA_SpecialAuditReports.aspx.cs" Inherits="CG_Dashboard.IA_SpecialAuditReports" %>
<%@ Register Src="~/IA_DocumentManager.ascx" TagPrefix="ia" TagName="DocumentManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <ia:DocumentManager ID="docManager" runat="server" CategoryCode="RES_SPECIAL_AUDIT_REPORTS" />
</asp:Content>