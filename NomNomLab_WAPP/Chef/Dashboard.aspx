<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("cook_Male") %> Chef Dashboard</h2>

    <div class="gallery-grid">
        <div class="card stat-card"><div><%= NomNomLab_WAPP.Ico.FilePx("Gallery", 34) %></div><h3><asp:Literal ID="litQueue" runat="server" /></h3><p class="muted">Dishes to give feedback</p></div>
        <div class="card stat-card"><div><%= NomNomLab_WAPP.Ico.FilePx("envelope", 34) %></div><h3><asp:Literal ID="litUnread" runat="server" /></h3><p class="muted">Unread messages</p></div>
        <div class="card stat-card"><div><%= NomNomLab_WAPP.Ico.FilePx("shallow-pan-of-food", 34) %></div><h3><asp:Literal ID="litRecipes" runat="server" /></h3><p class="muted">Recipes</p></div>
    </div>

    <h3 class="sect"><%= NomNomLab_WAPP.Ico.File("Gallery") %> Dishes waiting for feedback</h3>
    <asp:Literal ID="litList" runat="server" />

</asp:Content>
