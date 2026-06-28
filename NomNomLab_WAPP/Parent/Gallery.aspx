<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="NomNomLab_WAPP.Parent.Gallery" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Kids' Gallery</h2>
    <p class="muted">All the dishes your kids have made.</p>
    <div class="gallery-grid">
        <asp:Literal ID="litDishes" runat="server" />
    </div>
</asp:Content>
