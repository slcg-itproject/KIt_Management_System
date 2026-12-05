<%@ Page Title="CG Generals" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CG_Generals.aspx.cs" Inherits="CG_Dashboard.CG_Generals" %>
<%@ Register Src="~/DocumentArchive.ascx" TagPrefix="slcg" TagName="DocumentArchive" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><slcg:DocumentArchive ID="archive" runat="server" Kind="CG" /></asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server"></asp:Content>
