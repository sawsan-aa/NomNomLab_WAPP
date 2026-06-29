<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Print.master" AutoEventWireup="true" CodeBehind="PrintRecipe.aspx.cs" Inherits="NomNomLab_WAPP.Kid.PrintRecipe" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card">
        <h1><%= NomNomLab_WAPP.Ico.File("shallow-pan-of-food") %> <asp:Literal ID="litTitle" runat="server" /></h1>
        <p class="muted">Serves <asp:Literal ID="litServings" runat="server" /></p>

        <h3>Ingredients</h3>
        <asp:Repeater ID="rptIngredients" runat="server">
            <HeaderTemplate><ul></HeaderTemplate>
            <ItemTemplate><li><%# Eval("Amount") %> <%# Eval("Unit") %> - <%# Server.HtmlEncode(Eval("Name").ToString()) %></li></ItemTemplate>
            <FooterTemplate></ul></FooterTemplate>
        </asp:Repeater>

        <h3>Steps</h3>
        <asp:Repeater ID="rptSteps" runat="server">
            <ItemTemplate><p><%# Server.HtmlEncode(Eval("StepText").ToString()) %></p></ItemTemplate>
        </asp:Repeater>
    </div>

    <p class="center no-print">
        <button type="button" class="btn big" onclick="window.print()"><%= NomNomLab_WAPP.Ico.File("printer") %> Print</button>
    </p>

</asp:Content>
