<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Profile" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Literal ID="litHero" runat="server" />
    <asp:Literal ID="litProgress" runat="server" />
    <asp:Literal ID="litCert" runat="server" />

    <h3 class="sect"><%= NomNomLab_WAPP.Ico.File("medal") %> Badge shelf</h3>
    <div class="badge-grid">
        <asp:Literal ID="litBadges" runat="server" />
    </div>

    <!-- ===== avatar picker modal ===== -->
    <div id="avatarModal" class="modal-overlay" style="display:none" onclick="if(event.target===this)closeAvatar()">
        <div class="modal-card">
            <h2>Pick your avatar</h2>
            <div class="avatar-grid">
                <asp:Literal ID="litAvatars" runat="server" />
            </div>
            <hr class="dashed" />
            <p><b>...or upload a photo</b></p>
            <asp:FileUpload ID="fileAvatar" runat="server" />
            <asp:HiddenField ID="hidAvatar" runat="server" />
            <p><asp:Label ID="lblAvatarErr" runat="server" CssClass="error" /></p>
            <asp:Button ID="btnDone" runat="server" CssClass="btn-submit" Text="Done" OnClick="btnDone_Click" />
        </div>
    </div>

    <script type="text/javascript">
        function openAvatar() { document.getElementById('avatarModal').style.display = 'flex'; }
        function closeAvatar() { document.getElementById('avatarModal').style.display = 'none'; }
        function pickAvatar(el) {
            var all = document.querySelectorAll('.avatar-opt');
            for (var i = 0; i < all.length; i++) all[i].classList.remove('sel');
            el.classList.add('sel');
            document.getElementById('<%= hidAvatar.ClientID %>').value = el.getAttribute('data-name');
        }
    </script>
    <% if (!string.IsNullOrEmpty(lblAvatarErr.Text)) { %>
    <script type="text/javascript">openAvatar();</script>
    <% } %>

</asp:Content>
