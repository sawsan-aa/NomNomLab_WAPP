<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.master" AutoEventWireup="true" CodeBehind="Roles.aspx.cs" Inherits="NomNomLab_WAPP.Admin.Roles" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Roles &amp; Permissions</h2>

    <asp:GridView ID="gvRoles" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="RoleId" OnSelectedIndexChanged="gvRoles_SelectedIndexChanged">
        <Columns>
            <asp:CommandField ShowSelectButton="true" SelectText="Edit" />
            <asp:BoundField DataField="Name" HeaderText="Role" />
            <asp:BoundField DataField="PermissionsJson" HeaderText="Permissions" />
        </Columns>
    </asp:GridView>

    <div class="card">
        <h3>Add / edit a role</h3>
        <asp:HiddenField ID="hidRoleId" runat="server" />

        <div class="field">
            <label>Role name</label>
            <asp:TextBox ID="txtRoleName" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRoleName"
                ErrorMessage="Role name is required." CssClass="error" Display="Dynamic" ValidationGroup="r" />
        </div>

        <div class="field">
            <label>Permissions (comma separated, at least one)</label>
            <asp:TextBox ID="txtPerms" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPerms"
                ErrorMessage="Please add at least one permission." CssClass="error" Display="Dynamic" ValidationGroup="r" />
        </div>

        <asp:Button ID="btnSaveRole" runat="server" CssClass="btn" Text="Save role"
            OnClick="btnSaveRole_Click" ValidationGroup="r" />
        <asp:Button ID="btnNewRole" runat="server" CssClass="btn grey" Text="Clear / new"
            OnClick="btnNewRole_Click" CausesValidation="false" />
        <asp:Label ID="lblSaved" runat="server" CssClass="ok" Visible="false" Text="Saved." />
    </div>

</asp:Content>
