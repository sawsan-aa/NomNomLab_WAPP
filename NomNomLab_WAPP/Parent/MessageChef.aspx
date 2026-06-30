<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="MessageChef.aspx.cs" Inherits="NomNomLab_WAPP.Parent.MessageChef" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("envelope") %> Message the Chef</h2>

    <asp:Label ID="lblSent" runat="server" CssClass="ok" Visible="false" Text="Message sent to the chef!" />

    <div class="field">
        <label>Kind of message</label>
        <asp:DropDownList ID="ddlKind" runat="server">
            <asp:ListItem Value="question">Question</asp:ListItem>
            <asp:ListItem Value="feedback">Feedback</asp:ListItem>
            <asp:ListItem Value="request">Request</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="field">
        <label>Subject</label>
        <asp:TextBox ID="txtSubject" runat="server" MaxLength="150" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSubject"
            ErrorMessage="Subject is required." CssClass="error" Display="Dynamic" ValidationGroup="m" />
    </div>

    <div class="field">
        <label>Message</label>
        <asp:TextBox ID="txtBody" runat="server" TextMode="MultiLine" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtBody"
            ErrorMessage="Please write a message." CssClass="error" Display="Dynamic" ValidationGroup="m" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtBody"
            ValidationExpression="^[\s\S]{0,1000}$"
            ErrorMessage="Message is too long (max 1000 letters)." CssClass="error" Display="Dynamic" ValidationGroup="m" />
    </div>

    <asp:Button ID="btnSend" runat="server" CssClass="btn big" Text="Send" OnClick="btnSend_Click" ValidationGroup="m" />

    <h3 style="margin-top:24px">My past messages</h3>
    <asp:Label ID="lblNoMsgs" runat="server" Visible="false" CssClass="muted"
        Text="You have not sent any messages yet." />
    <asp:Repeater ID="rptHistory" runat="server">
        <ItemTemplate>
            <div class="card">
                <b><%# Server.HtmlEncode(Eval("Subject").ToString()) %></b>
                <p><%# Server.HtmlEncode(Eval("Body").ToString()) %></p>
                <asp:Panel runat="server" CssClass="ok" Visible='<%# Eval("Reply").ToString() != "" %>'>
                    <asp:Image runat="server" ImageUrl="~/Icons/cook_Male.ico" CssClass="iimg" />
                    Chef replied: <%# Server.HtmlEncode(Eval("Reply").ToString()) %>
                </asp:Panel>
                <asp:Panel runat="server" CssClass="muted" Visible='<%# Eval("Reply").ToString() == "" %>'>
                    No reply yet.
                </asp:Panel>
            </div>
        </ItemTemplate>
    </asp:Repeater>

</asp:Content>
