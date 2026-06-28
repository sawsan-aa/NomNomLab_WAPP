<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Print.master" AutoEventWireup="true" CodeBehind="Certificate.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Certificate" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card center" style="border:6px solid #FF6F4E">
        <div style="font-size:60px">🏆</div>
        <h1 style="color:#D8492B">Junior Chef Certificate</h1>
        <p style="font-size:20px">This certifies that</p>
        <h2><asp:Literal ID="litName" runat="server" /></h2>
        <p style="font-size:20px">has finished all four Labs at Nom Nom Lab!</p>
        <p class="muted">Date: <asp:Literal ID="litDate" runat="server" /></p>
        <div style="font-size:40px">🦊 🧪 🍳</div>
    </div>

    <p class="center no-print">
        <button type="button" class="btn big" onclick="window.print()">🖨️ Print</button>
        <a class="btn grey" href='<%= ResolveUrl("~/Kid/Path.aspx") %>'>Back</a>
    </p>

</asp:Content>
