<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="NomNomLab_WAPP.Parent.Gallery" %>
<%@ Register Src="~/Controls/Stars.ascx" TagPrefix="uc" TagName="Stars" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Kids' Gallery</h2>
    <p class="muted">All the dishes your kids have made.</p>

    <asp:Label ID="lblEmpty" runat="server" Visible="false" CssClass="muted" Text="No dishes yet." />

    <div class="gallery-grid">
        <asp:Repeater ID="rptDishes" runat="server">
            <ItemTemplate>
                <div class="dish">
                    <asp:Image runat="server" ImageUrl='<%# Eval("PhotoUrl") %>' AlternateText="dish" />
                    <h4><%# Server.HtmlEncode(Eval("Title").ToString()) %></h4>
                    <p class="muted">by <%# Server.HtmlEncode(Eval("KidName").ToString()) %></p>
                    <asp:Panel runat="server" Visible='<%# (bool)Eval("Verified") %>'>
                        <p><uc:Stars runat="server" Rating='<%# Convert.ToInt32(Eval("Rating")) %>' /></p>
                    </asp:Panel>
                    <asp:Panel runat="server" Visible='<%# !(bool)Eval("Verified") %>' CssClass="muted">
                        <asp:Image runat="server" ImageUrl="~/Icons/timer-clock.ico" CssClass="iimg" /> pending
                    </asp:Panel>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
