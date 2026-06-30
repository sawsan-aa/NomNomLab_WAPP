<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Profile" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- hero -->
    <div class="card profile-hero">
        <div class="avatar-big"><asp:Image ID="imgAvatar" runat="server" /></div>
        <h2><asp:Label ID="lblName" runat="server" /></h2>
        <p class="muted">Lab Chef<asp:Label ID="lblAge" runat="server" /></p>
        <button type="button" class="btn grey" onclick="openAvatar()">
            <asp:Image runat="server" ImageUrl="~/Icons/woman-cook.ico" CssClass="iimg" /> Change avatar</button>
        <div class="hero-stats">
            <div class="stat"><asp:Image runat="server" ImageUrl="~/Icons/star.ico" CssClass="stat-mini" /><b><asp:Label ID="lblXp" runat="server" /></b><span>XP</span></div>
            <div class="stat"><asp:Image runat="server" ImageUrl="~/Icons/fire.ico" CssClass="stat-mini" /><b><asp:Label ID="lblStreak" runat="server" /></b><span>streak</span></div>
            <div class="stat"><asp:Image runat="server" ImageUrl="~/Icons/medal.ico" CssClass="stat-mini" /><b><asp:Label ID="lblBadges" runat="server" /></b><span>badges</span></div>
        </div>
    </div>

    <!-- progress -->
    <div class="card">
        <div style="display:flex;justify-content:space-between;align-items:center">
            <b>Progress</b><span class="muted"><asp:Label ID="lblSessCount" runat="server" /></span>
        </div>
        <div class="pbar"><div id="progFill" runat="server" class="pbar-fill"></div></div>
        <div class="lab-chips">
            <asp:Repeater ID="rptLabChips" runat="server">
                <ItemTemplate>
                    <span class='<%# (bool)Eval("Done") ? "lab-chip done" : "lab-chip" %>'>
                        <asp:Image runat="server" ImageUrl="~/Icons/tick.ico" CssClass="iimg" Visible='<%# (bool)Eval("Done") %>' />
                        <%# Server.HtmlEncode(Eval("Title").ToString()) %>
                    </span>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <!-- certificate banner -->
    <asp:HyperLink ID="lnkCert" runat="server" Visible="false" CssClass="cert-banner" NavigateUrl="~/Kid/Certificate.aspx">
        <asp:Image runat="server" ImageUrl="~/Icons/graduation-cap.ico" style="height:30px;vertical-align:-0.2em" />
        <b>Junior Chef Certificate</b>
        <div>Tap to claim &amp; celebrate!</div>
    </asp:HyperLink>

    <h3 class="sect"><asp:Image runat="server" ImageUrl="~/Icons/medal.ico" CssClass="iimg" /> Badge shelf</h3>
    <div class="badge-grid">
        <asp:Repeater ID="rptBadges" runat="server">
            <ItemTemplate>
                <div class='<%# (bool)Eval("Has") ? "badge-item" : "badge-item locked" %>'>
                    <div class="ico"><asp:Image runat="server" CssClass="badge-ico"
                        ImageUrl='<%# "~/Icons/" + Eval("IconName") + ".ico" %>' /></div>
                    <div><b><%# Server.HtmlEncode(Eval("Title").ToString()) %></b></div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- ===== avatar picker modal ===== -->
    <div id="avatarModal" class="modal-overlay" style="display:none" onclick="if(event.target===this)closeAvatar()">
        <div class="modal-card">
            <h2>Pick your avatar</h2>
            <div class="avatar-grid">
                <asp:Repeater ID="rptAvatars" runat="server">
                    <ItemTemplate>
                        <div class='<%# (bool)Eval("Sel") ? "avatar-opt sel" : "avatar-opt" %>'
                            data-name='<%# Eval("Name") %>' onclick="pickAvatar(this)">
                            <asp:Image runat="server" CssClass="avatar-ico"
                                ImageUrl='<%# "~/Icons/" + Eval("Name") + ".ico" %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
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
