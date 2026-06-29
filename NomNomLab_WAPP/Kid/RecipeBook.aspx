<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="RecipeBook.aspx.cs" Inherits="NomNomLab_WAPP.Kid.RecipeBook" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Recipe Book <%= NomNomLab_WAPP.Ico.File("open-book") %></h2>
    <p class="muted">All the recipes you can make. Tap one to print it!</p>
    <div class="gallery-grid">
        <asp:Literal ID="litRecipes" runat="server" />
    </div>
</asp:Content>
