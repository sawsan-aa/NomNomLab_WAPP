<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Gallery" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>My Gallery <%= NomNomLab_WAPP.Ico.File("Gallery") %></h2>
    <p class="muted">Photos of dishes you made.</p>
    <div class="gallery-grid">
        <asp:Literal ID="litDishes" runat="server" />
    </div>
</asp:Content>
