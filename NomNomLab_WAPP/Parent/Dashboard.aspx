<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Parent.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Parent Dashboard</h2>

    <asp:Panel ID="pnlPending" runat="server" Visible="false" CssClass="notice">
        <asp:Image runat="server" ImageUrl="~/Icons/Gallery.ico" CssClass="iimg" />
        You have <b><asp:Label ID="lblPending" runat="server" /></b> dish(es) waiting to be checked.
        <asp:HyperLink runat="server" CssClass="btn" NavigateUrl="~/Parent/Verify.aspx" Text="Verify now" />
    </asp:Panel>

    <h3>My Kids</h3>
    <asp:Label ID="lblNoKids" runat="server" Visible="false" CssClass="muted"
        Text="No kids are linked to your account yet." />

    <div class="gallery-grid">
        <asp:Repeater ID="rptKids" runat="server">
            <ItemTemplate>
                <div class="card" style="width:240px">
                    <div><asp:Image runat="server" CssClass="avatar-ico"
                        ImageUrl='<%# "~/Icons/" + Eval("AvatarValue") + ".ico" %>' /></div>
                    <h3><%# Server.HtmlEncode(Eval("Name").ToString()) %></h3>
                    <p><asp:Image runat="server" ImageUrl="~/Icons/star.ico" CssClass="iimg" /> <%# Eval("Points") %> points</p>
                    <p><asp:Image runat="server" ImageUrl="~/Icons/fire.ico" CssClass="iimg" /> <%# Eval("StreakDays") %> day streak</p>
                    <p><asp:Image runat="server" ImageUrl="~/Icons/medal.ico" CssClass="iimg" /> <%# Eval("LabsPassed") %> / 4 labs passed</p>
                    <asp:HyperLink runat="server" CssClass="btn" Text="See details"
                        NavigateUrl='<%# "~/Parent/KidDetail.aspx?id=" + Eval("UserId") %>' />
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
