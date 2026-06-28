<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Admin.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Admin Dashboard</h2>
    <div class="gallery-grid">
        <div class="card"><h3><asp:Literal ID="litUsers" runat="server" /></h3><p class="muted">Users</p></div>
        <div class="card"><h3><asp:Literal ID="litKids" runat="server" /></h3><p class="muted">Kids</p></div>
        <div class="card"><h3><asp:Literal ID="litSessions" runat="server" /></h3><p class="muted">Sessions</p></div>
        <div class="card"><h3><asp:Literal ID="litSubs" runat="server" /></h3><p class="muted">Dish submissions</p></div>
        <div class="card"><h3><asp:Literal ID="litPending" runat="server" /></h3><p class="muted">Pending dishes</p></div>
    </div>
</asp:Content>
