<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Chef Dashboard</h2>

    <div class="gallery-grid">
        <div class="card"><h3><asp:Literal ID="litQueue" runat="server" /></h3><p class="muted">Dishes to give feedback</p></div>
        <div class="card"><h3><asp:Literal ID="litUnread" runat="server" /></h3><p class="muted">Unread messages</p></div>
        <div class="card"><h3><asp:Literal ID="litRecipes" runat="server" /></h3><p class="muted">Recipes</p></div>
    </div>

    <h3>Dishes waiting for feedback</h3>
    <asp:Literal ID="litList" runat="server" />

</asp:Content>
