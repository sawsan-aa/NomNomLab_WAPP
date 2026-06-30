<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Path.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Path" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>My Learning Path <asp:Image runat="server" ImageUrl="~/Icons/map.ico" CssClass="iimg" /></h2>

    <!-- certificate banner when every lab is finished -->
    <asp:Panel ID="pnlCert" runat="server" Visible="false" CssClass="card center" style="background:var(--lab4-soft)">
        <asp:Image runat="server" ImageUrl="~/Icons/trophy.ico" CssClass="iimg" />
        You finished every lab!
        <asp:HyperLink runat="server" CssClass="btn" NavigateUrl="~/Kid/Certificate.aspx" Text="Get my certificate" />
    </asp:Panel>

    <!-- sessions an admin unlocked just for this kid -->
    <asp:Panel ID="pnlUnlocked" runat="server" Visible="false" CssClass="card" style="background:var(--green-soft)">
        <h3><asp:Image runat="server" ImageUrl="~/Icons/lock.ico" CssClass="iimg" /> Unlocked just for you</h3>
        <asp:Repeater ID="rptUnlocked" runat="server">
            <ItemTemplate>
                <div class="session-row">
                    <span style="flex:1"><%# Server.HtmlEncode(Eval("Title").ToString()) %></span>
                    <asp:HyperLink runat="server" CssClass="btn" Text="Start"
                        NavigateUrl='<%# "~/Kid/Session.aspx?id=" + Eval("SessionId") %>' />
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </asp:Panel>

    <!-- the four labs -->
    <asp:Repeater ID="rptLabs" runat="server">
        <ItemTemplate>
            <div class='<%# Eval("CardClass") %>'>
                <div class="ico">
                    <asp:Image runat="server" CssClass="lab-ico"
                        ImageUrl='<%# "~/Icons/" + Eval("IconName") + ".ico" %>' />
                </div>
                <h3>
                    <%# Server.HtmlEncode(Eval("Title").ToString()) %>
                    <asp:Image runat="server" ImageUrl="~/Icons/star.ico" CssClass="iimg"
                        Visible='<%# (bool)Eval("Passed") %>' />
                </h3>
                <asp:Panel runat="server" Visible='<%# (bool)Eval("Unlocked") %>'>
                    <p><%# Server.HtmlEncode(Eval("Description").ToString()) %></p>
                    <p>Sessions done: <%# Eval("Progress") %></p>
                    <asp:HyperLink runat="server" CssClass="btn" Text="Open lab"
                        NavigateUrl='<%# Eval("LabUrl") %>' />
                </asp:Panel>
                <asp:Panel runat="server" Visible='<%# !(bool)Eval("Unlocked") %>'>
                    <p>Finish the lab before this one to unlock it.</p>
                </asp:Panel>
            </div>
        </ItemTemplate>
    </asp:Repeater>

</asp:Content>
