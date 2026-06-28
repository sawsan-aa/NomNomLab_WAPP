<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Parent.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Parent Dashboard</h2>
    <asp:Literal ID="litPending" runat="server" />
    <h3>My Kids</h3>
    <div class="gallery-grid">
        <asp:Literal ID="litKids" runat="server" />
    </div>
</asp:Content>
