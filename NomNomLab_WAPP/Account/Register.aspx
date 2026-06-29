<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Public.master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="NomNomLab_WAPP.Account.Register" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="center">Make an account</h2>

    <asp:ValidationSummary runat="server" CssClass="error" ValidationGroup="reg" HeaderText="Please fix these:" />
    <asp:Label ID="lblError" runat="server" CssClass="error" />

    <div class="field">
        <label>I am a...</label>
        <asp:DropDownList ID="ddlRole" runat="server">
            <asp:ListItem Value="kid">Kid</asp:ListItem>
            <asp:ListItem Value="parent">Parent</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="field">
        <label>Name</label>
        <asp:TextBox ID="txtName" runat="server" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName"
            ErrorMessage="Name is required." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
    </div>

    <div class="field">
        <label>Email</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
            ErrorMessage="Email is required." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail"
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
            ErrorMessage="That email does not look right." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
        <asp:CustomValidator ID="cvEmail" runat="server" ControlToValidate="txtEmail"
            OnServerValidate="cvEmail_ServerValidate"
            ErrorMessage="That email is already used." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
    </div>

    <div class="field">
        <label>Password</label>
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
            ErrorMessage="Password is required." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword"
            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{6,}$"
            ErrorMessage="Password needs 6+ letters/numbers with at least one of each." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
    </div>

    <div class="field">
        <label>Confirm password</label>
        <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" />
        <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword"
            ErrorMessage="Passwords do not match." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
    </div>

    <div class="field">
        <label>Pick an avatar</label>
        <asp:DropDownList ID="ddlAvatar" runat="server">
            <asp:ListItem Value="fox">Fox</asp:ListItem>
            <asp:ListItem Value="cat">Cat</asp:ListItem>
            <asp:ListItem Value="dog">Dog</asp:ListItem>
            <asp:ListItem Value="panda">Panda</asp:ListItem>
            <asp:ListItem Value="tiger">Tiger</asp:ListItem>
            <asp:ListItem Value="lion">Lion</asp:ListItem>
            <asp:ListItem Value="frog">Frog</asp:ListItem>
            <asp:ListItem Value="penguin">Penguin</asp:ListItem>
            <asp:ListItem Value="unicorn">Unicorn</asp:ListItem>
            <asp:ListItem Value="dino">Dino</asp:ListItem>
            <asp:ListItem Value="alien">Alien</asp:ListItem>
            <asp:ListItem Value="robot">Robot</asp:ListItem>
            <asp:ListItem Value="butterfly">Butterfly</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="field">
        <label>Age (kids only)</label>
        <asp:TextBox ID="txtAge" runat="server" TextMode="Number" />
        <asp:RangeValidator runat="server" ControlToValidate="txtAge" Type="Integer" MinimumValue="5" MaximumValue="15"
            ErrorMessage="Age should be between 5 and 15." CssClass="error" Display="Dynamic" ValidationGroup="reg" />
    </div>

    <div class="field">
        <label>Parent's email (kids only, if you have one)</label>
        <asp:TextBox ID="txtParentEmail" runat="server" TextMode="Email" />
    </div>

    <asp:Button ID="btnRegister" runat="server" CssClass="btn big" Text="Create account"
        OnClick="btnRegister_Click" ValidationGroup="reg" />

    <p class="center" style="margin-top:14px;">
        Already have one? <a href='<%= ResolveUrl("~/Account/Login.aspx") %>'>Log in</a>
    </p>

</asp:Content>
