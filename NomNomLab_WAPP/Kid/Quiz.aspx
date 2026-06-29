<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Quiz.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Quiz" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><asp:Label ID="litTitle" runat="server" /></h2>

    <asp:Panel ID="pnlQuiz" runat="server">
        <asp:Label ID="litQuestions" runat="server" />
        <asp:Label ID="lblErr" runat="server" CssClass="error" />
        <br /><br />
        <asp:Button ID="btnSubmit" runat="server" CssClass="btn big" Text="Submit answers" OnClick="btnSubmit_Click" />
    </asp:Panel>

    <asp:Panel ID="pnlResult" runat="server" Visible="false">
        <asp:Label ID="litResult" runat="server" />
    </asp:Panel>

</asp:Content>
