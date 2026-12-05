<%@ Page Title="AMC Meeting MOD - Internal Audit" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IA_Meeting_MOD.aspx.cs" Inherits="CG_Dashboard.IA_Meeting_MOD" %>
<%@ Register Src="~/IA_DocumentManager.ascx" TagPrefix="ia" TagName="DocumentManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <ia:DocumentManager ID="docManager" runat="server" CategoryCode="PUB_AMC_MOD" />
</asp:Content>