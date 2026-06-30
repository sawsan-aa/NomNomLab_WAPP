<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Dashboard" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><asp:Image runat="server" ImageUrl="~/Icons/cook_Male.ico" CssClass="iimg" /> Chef Dashboard</h2>

    <div class="gallery-grid">
        <div class="card stat-card"><div><asp:Image runat="server" ImageUrl="~/Icons/Gallery.ico" CssClass="stat-ico" /></div><h3><asp:Label ID="litQueue" runat="server" /></h3><p class="muted">Dishes to give feedback</p></div>
        <div class="card stat-card"><div><asp:Image runat="server" ImageUrl="~/Icons/envelope.ico" CssClass="stat-ico" /></div><h3><asp:Label ID="litUnread" runat="server" /></h3><p class="muted">Unread messages</p></div>
        <div class="card stat-card"><div><asp:Image runat="server" ImageUrl="~/Icons/shallow-pan-of-food.ico" CssClass="stat-ico" /></div><h3><asp:Label ID="litRecipes" runat="server" /></h3><p class="muted">Recipes</p></div>
    </div>

    <h3 class="sect"><asp:Image runat="server" ImageUrl="~/Icons/Gallery.ico" CssClass="iimg" /> Dishes waiting for feedback</h3>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="muted">
        Nothing waiting. Great work! <asp:Image runat="server" ImageUrl="~/Icons/star.ico" CssClass="iimg" />
    </asp:Panel>

    <asp:Repeater ID="rptQueue" runat="server">
        <ItemTemplate>
            <div class="session-row">
                <span style="flex:1"><%# Server.HtmlEncode(Eval("Title").ToString()) %> - by <%# Server.HtmlEncode(Eval("KidName").ToString()) %></span>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:HyperLink ID="lnkReviews" runat="server" Visible="false" CssClass="btn" NavigateUrl="~/Chef/Review.aspx" Text="Go to reviews" />

</asp:Content>
