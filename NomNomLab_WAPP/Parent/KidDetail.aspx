<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="KidDetail.aspx.cs" Inherits="NomNomLab_WAPP.Parent.KidDetail" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href='<%= ResolveUrl("~/Parent/Dashboard.aspx") %>'>&larr; Back to dashboard</a></p>
    <h2><asp:Literal ID="litName" runat="server" /></h2>

    <div class="card">
        <p><%= NomNomLab_WAPP.Ico.File("star") %> <asp:Literal ID="litPoints" runat="server" /> points &nbsp; | &nbsp; <%= NomNomLab_WAPP.Ico.File("fire") %> <asp:Literal ID="litStreak" runat="server" /> day streak</p>
    </div>

    <div class="card">
        <h3>Badges</h3>
        <div class="badge-grid"><asp:Literal ID="litBadges" runat="server" /></div>
    </div>

    <div class="card">
        <h3>Dish submissions</h3>
        <asp:Literal ID="litDishes" runat="server" />
    </div>
</asp:Content>
