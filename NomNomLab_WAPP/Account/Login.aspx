<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Public.master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NomNomLab_WAPP.Account.Login" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="center"><%= NomNomLab_WAPP.Ico.FilePx("bust_in_silhouette", 28) %> Log in</h2>

    <asp:Label ID="lblMsg" runat="server" CssClass="ok" Visible="false" />
    <asp:Label ID="lblError" runat="server" CssClass="error" />

    <div class="field">
        <label>Email</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
            ErrorMessage="Please type your email." CssClass="error" Display="Dynamic" ValidationGroup="login" />
    </div>

    <div class="field">
        <label>Password</label>
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
            ErrorMessage="Please type your password." CssClass="error" Display="Dynamic" ValidationGroup="login" />
    </div>

    <div class="field">
        <label><asp:CheckBox ID="chkRemember" runat="server" /> Remember me</label>
    </div>

    <asp:Button ID="btnLogin" runat="server" CssClass="btn big" Text="Log in"
        OnClick="btnLogin_Click" ValidationGroup="login" />

    <p class="center" style="margin-top:14px;">
        New here? <a href='<%= ResolveUrl("~/Account/Register.aspx") %>'>Make an account</a>
    </p>

</asp:Content>
