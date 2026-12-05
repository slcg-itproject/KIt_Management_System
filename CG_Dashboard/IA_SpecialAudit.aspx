<%@ Page Title="Special Audit - Internal Audit" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IA_SpecialAudit.aspx.cs" Inherits="CG_Dashboard.IA_SpecialAudit" %>
<%@ Register Src="~/IA_DocumentManager.ascx" TagPrefix="ia" TagName="DocumentManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <ia:DocumentManager ID="docManager" runat="server" CategoryCode="PUB_SPECIAL_AUDIT" />
</asp:Content>