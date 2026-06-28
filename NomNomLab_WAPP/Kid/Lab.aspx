<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Lab.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Lab" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href='<%= ResolveUrl("~/Kid/Path.aspx") %>'>&larr; Back to path</a></p>
    <h2><asp:Literal ID="litTitle" runat="server" /></h2>
    <asp:Literal ID="litSessions" runat="server" />
</asp:Content>
