<%@ Page Title="Admin Meeting Minutes" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Admin_Meeting.aspx.cs" Inherits="CG_Dashboard.Admin_Meeting" %>
<%@ Register Src="~/DocumentArchive.ascx" TagPrefix="slcg" TagName="DocumentArchive" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server"><slcg:DocumentArchive ID="archive" runat="server" Kind="Meeting" /></asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server"></asp:Content>
