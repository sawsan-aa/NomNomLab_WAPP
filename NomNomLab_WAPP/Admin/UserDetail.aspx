<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.master" AutoEventWireup="true" CodeBehind="UserDetail.aspx.cs" Inherits="NomNomLab_WAPP.Admin.UserDetail" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <p><a href='<%= ResolveUrl("~/Admin/Users.aspx") %>'>&larr; Back to users</a></p>
    <h2>Edit User</h2>

    <asp:Label ID="lblSaved" runat="server" CssClass="ok" Visible="false" Text="Changes saved." />

    <div class="field">
        <label>Name</label>
        <asp:TextBox ID="txtName" runat="server" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName"
            ErrorMessage="Name is required." CssClass="error" Display="Dynamic" ValidationGroup="u" />
    </div>

    <div class="field">
        <label>Email</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
            ErrorMessage="Email is required." CssClass="error" Display="Dynamic" ValidationGroup="u" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail"
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
            ErrorMessage="That email does not look right." CssClass="error" Display="Dynamic" ValidationGroup="u" />
    </div>

    <div class="field">
        <label>Role</label>
        <asp:DropDownList ID="ddlRole" runat="server">
            <asp:ListItem Value="kid">kid</asp:ListItem>
            <asp:ListItem Value="parent">parent</asp:ListItem>
            <asp:ListItem Value="chef">chef</asp:ListItem>
            <asp:ListItem Value="admin">admin</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="field">
        <label>Points</label>
        <asp:TextBox ID="txtPoints" runat="server" TextMode="Number" />
        <asp:RangeValidator runat="server" ControlToValidate="txtPoints" Type="Integer" MinimumValue="0" MaximumValue="100000"
            ErrorMessage="Points must be a number 0 or more." CssClass="error" Display="Dynamic" ValidationGroup="u" />
    </div>

    <div class="field">
        <label><asp:CheckBox ID="chkActive" runat="server" /> Account is active</label>
    </div>

    <asp:Button ID="btnSave" runat="server" CssClass="btn big" Text="Save" OnClick="btnSave_Click" ValidationGroup="u" />

</asp:Content>
