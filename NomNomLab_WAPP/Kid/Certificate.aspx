<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Print.master" AutoEventWireup="true" CodeBehind="Certificate.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Certificate" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card center" style="border:6px solid #FF6F4E">
        <div><%= NomNomLab_WAPP.Ico.FilePx("trophy", 60) %></div>
        <h1 style="color:#D8492B">Junior Chef Certificate</h1>
        <p style="font-size:20px">This certifies that</p>
        <h2><asp:Literal ID="litName" runat="server" /></h2>
        <p style="font-size:20px">has finished all four Labs at Nom Nom Lab!</p>
        <p class="muted">Date: <asp:Literal ID="litDate" runat="server" /></p>
        <div><%= NomNomLab_WAPP.Ico.FilePx("fox",40) %> <%= NomNomLab_WAPP.Ico.FilePx("star",40) %> <%= NomNomLab_WAPP.Ico.FilePx("shallow-pan-of-food",40) %></div>
    </div>

    <p class="center no-print">
        <button type="button" class="btn big" onclick="window.print()"><%= NomNomLab_WAPP.Ico.File("printer") %> Print</button>
        <a class="btn grey" href='<%= ResolveUrl("~/Kid/Path.aspx") %>'>Back</a>
    </p>

</asp:Content>
