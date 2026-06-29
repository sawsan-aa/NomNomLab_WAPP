<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Lab.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Lab" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href='<%= ResolveUrl("~/Kid/Path.aspx") %>'>&larr; Back to path</a></p>
    <h2><asp:Label ID="lblTitle" runat="server" /></h2>

    <asp:Repeater ID="rptSessions" runat="server">
        <ItemTemplate>
            <div class="session-row">
                <span><%# NomNomLab_WAPP.Ico.FilePx(Eval("IconName").ToString(), 26) %></span>
                <span style="flex:1"><%# Server.HtmlEncode(Eval("Title").ToString()) %></span>
                <asp:Label runat="server" CssClass="done" Visible='<%# (bool)Eval("Done") %>'
                    Text='<%# NomNomLab_WAPP.Ico.File("tick") + " done" %>' />
                <asp:HyperLink runat="server" CssClass="btn" Visible='<%# (bool)Eval("CanOpen") %>'
                    NavigateUrl='<%# "Session.aspx?id=" + Eval("SessionId") %>'
                    Text='<%# (bool)Eval("Done") ? "Play again" : "Start" %>' />
                <asp:Label runat="server" CssClass="lock" Visible='<%# !(bool)Eval("CanOpen") %>'
                    Text='<%# NomNomLab_WAPP.Ico.File("lock") + " locked" %>' />
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Panel ID="pnlAssess" runat="server" Visible="false" CssClass="session-row" style="background:#f3e8ff">
        <span><%= NomNomLab_WAPP.Ico.File("graduation-cap") %></span>
        <span style="flex:1">Lab Assessment Quiz <asp:Label ID="lblPassStar" runat="server" /></span>
        <asp:HyperLink ID="lnkQuiz" runat="server" CssClass="btn" Visible="false" />
        <asp:Label ID="lblAssessLock" runat="server" CssClass="lock" Visible="false" />
    </asp:Panel>
</asp:Content>
