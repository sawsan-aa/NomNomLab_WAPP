<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Public.master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="NomNomLab_WAPP.ErrorPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Oops!</h2>
    <p>Something went wrong. Please try again.</p>
    <p><a class="btn" href='<%= ResolveUrl("~/Default.aspx") %>'>Go home</a></p>
</asp:Content>
