<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Path.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Path" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- daily goal -->
    <div class="daily-card">
        <div class="streak-box">
            <asp:Image runat="server" ImageUrl="~/Icons/fire.ico" CssClass="streak-ico" />
            <div class="streak-num"><asp:Label ID="lblStreak" runat="server" /></div>
            <div class="streak-lbl">day streak</div>
        </div>
        <div class="goal-main">
            <b>Daily goal: <asp:Label ID="lblGoal" runat="server" /> sessions</b>
            <div class="pbar"><div id="goalFill" runat="server" class="pbar-fill"></div></div>
            <span class="muted"><asp:Label ID="lblGoalMsg" runat="server" /></span>
        </div>
    </div>

    <!-- certificate ready banner -->
    <asp:HyperLink ID="lnkCert" runat="server" Visible="false" CssClass="cert-ready" NavigateUrl="~/Kid/Certificate.aspx">
        <asp:Image runat="server" ImageUrl="~/Icons/graduation-cap.ico" CssClass="cert-ico" />
        <span class="cert-text"><b>Certificate ready!</b><br />Tap to claim your Junior Chef award</span>
    </asp:HyperLink>

    <!-- labs, each with its sessions and a lab test -->
    <asp:Repeater ID="rptLabs" runat="server" OnItemDataBound="rptLabs_ItemDataBound">
        <ItemTemplate>
            <div class='lab-banner <%# Eval("ThemeClass") %><%# (bool)Eval("Unlocked") ? "" : " locked" %>'>
                <span class="lab-badge">
                    <asp:Image runat="server" CssClass="lab-badge-ico"
                        ImageUrl='<%# "~/Icons/" + Eval("IconName") + ".ico" %>' />
                </span>
                <span class="lab-info">
                    <span class="lab-tag">LAB <%# Eval("OrderNo") %></span>
                    <b class="lab-title"><%# Server.HtmlEncode(Eval("Title").ToString()) %></b>
                    <span class="lab-desc"><%# Server.HtmlEncode(Eval("Description").ToString()) %></span>
                </span>
                <asp:Image runat="server" CssClass="lab-check" ImageUrl="~/Icons/tick.ico"
                    Visible='<%# (bool)Eval("Completed") %>' />
            </div>

            <div class="sess-row">
                <asp:Repeater ID="rptSessions" runat="server">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" CssClass='<%# Eval("CardClass") %>' NavigateUrl='<%# Eval("Url") %>'>
                            <asp:Image runat="server" CssClass="sess-star" ImageUrl="~/Icons/star.ico"
                                Visible='<%# (bool)Eval("Done") %>' />
                            <asp:Image runat="server" CssClass="sess-ico"
                                ImageUrl='<%# "~/Icons/" + Eval("IconName") + ".ico" %>' />
                            <span class="sess-name"><%# Server.HtmlEncode(Eval("Title").ToString()) %></span>
                        </asp:HyperLink>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:HyperLink runat="server" Visible='<%# (bool)Eval("HasAssess") %>'
                    CssClass='<%# Eval("AssessClass") %>' NavigateUrl='<%# Eval("AssessUrl") %>'>
                    <asp:Image runat="server" CssClass="sess-ico" ImageUrl="~/Icons/trophy.ico" />
                    <span class="sess-name">Lab Test</span>
                    <span class="test-score">
                        <%# Eval("AssessLabel") %>
                        <asp:Image runat="server" CssClass="test-tick" ImageUrl="~/Icons/tick.ico"
                            Visible='<%# (bool)Eval("AssessPassed") %>' />
                    </span>
                </asp:HyperLink>
            </div>
        </ItemTemplate>
    </asp:Repeater>

</asp:Content>
