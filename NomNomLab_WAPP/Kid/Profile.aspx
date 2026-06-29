<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Profile" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>My Profile <%= NomNomLab_WAPP.Ico.File("child") %></h2>

    <div class="card center">
        <div><asp:Literal ID="litAvatar" runat="server" /></div>
        <p style="font-size:20px"><%= NomNomLab_WAPP.Ico.File("star") %> <asp:Literal ID="litPoints" runat="server" /> points</p>
        <p style="font-size:20px"><%= NomNomLab_WAPP.Ico.File("fire") %> <asp:Literal ID="litStreak" runat="server" /> day streak</p>
    </div>

    <div class="card">
        <h3>Change my avatar</h3>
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
            <asp:ListItem Value="child">Kid</asp:ListItem>
            <asp:ListItem Value="man">Boy</asp:ListItem>
            <asp:ListItem Value="woman">Girl</asp:ListItem>
        </asp:DropDownList>
        <img id="avatarPreview" alt="" style="height:40px;vertical-align:middle;margin-left:8px" />
        <script type="text/javascript">
            (function () {
                var dd = document.getElementById('<%= ddlAvatar.ClientID %>');
                var pv = document.getElementById('avatarPreview');
                function show() { pv.src = '<%= ResolveUrl("~/Icons/") %>' + dd.value + '.ico'; }
                dd.onchange = show; show();
            })();
        </script>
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
