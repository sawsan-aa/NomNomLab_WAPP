<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Profile" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>My Profile 😀</h2>

    <div class="card center">
        <div style="font-size:50px"><asp:Literal ID="litAvatar" runat="server" /></div>
        <p style="font-size:20px">⭐ <asp:Literal ID="litPoints" runat="server" /> points</p>
        <p style="font-size:20px">🔥 <asp:Literal ID="litStreak" runat="server" /> day streak</p>
    </div>

    <div class="card">
        <h3>Change my avatar</h3>
        <asp:DropDownList ID="ddlAvatar" runat="server">
            <asp:ListItem>🐰</asp:ListItem>
            <asp:ListItem>🐱</asp:ListItem>
            <asp:ListItem>🐶</asp:ListItem>
            <asp:ListItem>🦊</asp:ListItem>
            <asp:ListItem>🐼</asp:ListItem>
            <asp:ListItem>🐯</asp:ListItem>
        </asp:DropDownList>
        <asp:Button ID="btnAvatar" runat="server" CssClass="btn" Text="Save" OnClick="btnAvatar_Click" />
        <asp:Label ID="lblSaved" runat="server" CssClass="ok" Visible="false" Text="Saved!" />
    </div>

    <div class="card">
        <h3>My Badges</h3>
        <div class="badge-grid">
            <asp:Literal ID="litBadges" runat="server" />
        </div>
    </div>

</asp:Content>
