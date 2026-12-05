<%@ Page Title="Audit Queries MOD (Restricted)" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IA_Queries_MOD_Res.aspx.cs" Inherits="CG_Dashboard.IA_Queries_MOD_Res" %>
<%@ Register Src="~/IA_DocumentManager.ascx" TagPrefix="ia" TagName="DocumentManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <ia:DocumentManager ID="docManager" runat="server" CategoryCode="RES_AUDIT_QUERIES_MOD" />
</asp:Content>