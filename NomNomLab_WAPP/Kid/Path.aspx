<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Path.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Path" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>My Learning Path <%= NomNomLab_WAPP.Ico.File("map") %></h2>
    <asp:Literal ID="litCert" runat="server" />
    <asp:Literal ID="litUnlocked" runat="server" />
    <asp:Literal ID="litLabs" runat="server" />
</asp:Content>
