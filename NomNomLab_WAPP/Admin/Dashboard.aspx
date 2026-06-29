<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Admin.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("bar-chart") %> Admin Dashboard</h2>

    <h3 class="sect"><%= NomNomLab_WAPP.Ico.File("open-book") %> Overview</h3>
    <div class="gallery-grid">
        <asp:Literal ID="litOverview" runat="server" />
    </div>

    <h3 class="sect"><%= NomNomLab_WAPP.Ico.File("child") %> Children &amp; Parents</h3>
    <div class="gallery-grid">
        <asp:Literal ID="litFamily" runat="server" />
    </div>

</asp:Content>
