<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="NomNomLab_WAPP.Admin.Users" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Users</h2>

    <div class="field">
        <asp:TextBox ID="txtSearch" runat="server" placeholder="Search name or email..." />
        <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" OnClick="btnSearch_Click" />
    </div>

    <asp:GridView ID="gvUsers" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="UserId" OnRowCommand="gvUsers_RowCommand">
        <Columns>
            <asp:TemplateField>
                <ItemTemplate><%# NomNomLab_WAPP.Ico.FilePx("bust_in_silhouette", 22) %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Name" HeaderText="Name" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="Role" HeaderText="Role" />
            <asp:TemplateField HeaderText="Active">
                <ItemTemplate><%# Convert.ToBoolean(Eval("IsActive")) ? "Yes" : "No" %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:HyperLink runat="server" CssClass="btn"
                        NavigateUrl='<%# "UserDetail.aspx?id=" + Eval("UserId") %>' Text="Edit" />
                    <asp:LinkButton runat="server" CssClass="btn grey" CommandName="ToggleActive"
                        CommandArgument='<%# Eval("UserId") %>'
                        Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                        OnClientClick="return confirm('Are you sure?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>
