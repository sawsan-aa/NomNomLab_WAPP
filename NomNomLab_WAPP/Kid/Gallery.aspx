<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Gallery" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>My Gallery <%= NomNomLab_WAPP.Ico.File("Gallery") %></h2>
    <p class="muted">Photos of dishes you made.</p>

    <asp:Label ID="lblEmpty" runat="server" Visible="false" />

    <div class="gallery-grid">
        <asp:Repeater ID="rptDishes" runat="server">
            <ItemTemplate>
                <div class="dish">
                    <img src='<%# Eval("PhotoUrl") %>' alt="dish" />
                    <h4><%# Server.HtmlEncode(Eval("Title").ToString()) %></h4>
                    <asp:Panel runat="server" Visible='<%# (bool)Eval("Verified") %>'>
                        <p class="stars"><%# Eval("Stars") %></p>
                        <asp:Label runat="server" Visible='<%# Eval("Comment").ToString() != "" %>'
                            Text='<%# Server.HtmlEncode(Eval("Comment").ToString()) %>' />
                        <asp:Label runat="server" CssClass="muted" Visible='<%# Eval("Chef").ToString() != "" %>'
                            Text='<%# NomNomLab_WAPP.Ico.File("cook_Male") + " " + Server.HtmlEncode(Eval("Chef").ToString()) %>' />
                    </asp:Panel>
                    <asp:Label runat="server" CssClass="muted" Visible='<%# !(bool)Eval("Verified") %>'
                        Text='<%# NomNomLab_WAPP.Ico.File("timer-clock") + " Waiting for a grown up to check it." %>' />
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
