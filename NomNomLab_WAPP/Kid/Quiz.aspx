<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Quiz.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Quiz" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><asp:Label ID="litTitle" runat="server" /></h2>

    <asp:Panel ID="pnlQuiz" runat="server">
        <asp:Repeater ID="rptQuestions" runat="server" OnItemDataBound="rptQuestions_ItemDataBound">
            <ItemTemplate>
                <div class="question">
                    <p><b><%# Server.HtmlEncode(Eval("Text").ToString()) %></b></p>
                    <asp:RadioButtonList ID="rblOptions" runat="server" />
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Label ID="lblErr" runat="server" CssClass="error" />
        <br /><br />
        <asp:Button ID="btnSubmit" runat="server" CssClass="btn big" Text="Submit answers" OnClick="btnSubmit_Click" />
    </asp:Panel>

    <asp:Panel ID="pnlResult" runat="server" Visible="false">
        <div class="card center">
            <h2><asp:Label ID="lblResultHead" runat="server" />
                <asp:Image ID="imgPassStar" runat="server" Visible="false" ImageUrl="~/Icons/star.ico" CssClass="iimg" /></h2>
            <p style="font-size:24px">Score: <asp:Label ID="lblScore" runat="server" />%</p>
        </div>
        <asp:Repeater ID="rptReview" runat="server">
            <ItemTemplate>
                <div class="question">
                    <p><b><%# Server.HtmlEncode(Eval("QText").ToString()) %></b></p>
                    <asp:Panel runat="server" Visible='<%# (bool)Eval("Right") %>'>
                        <p><asp:Image runat="server" ImageUrl="~/Icons/tick.ico" CssClass="iimg" /> Correct!</p>
                    </asp:Panel>
                    <asp:Panel runat="server" Visible='<%# !(bool)Eval("Right") %>'>
                        <p>The answer was: <%# Server.HtmlEncode(Eval("Answer").ToString()) %></p>
                    </asp:Panel>
                    <p class="muted"><asp:Label runat="server" Visible='<%# Eval("Explanation").ToString() != "" %>'
                        Text='<%# Server.HtmlEncode(Eval("Explanation").ToString()) %>' /></p>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <p>
            <asp:HyperLink ID="lnkTryAgain" runat="server" Visible="false" CssClass="btn" Text="Try again" />
            <asp:HyperLink ID="lnkContinue" runat="server" CssClass="btn grey" Text="Continue" />
        </p>
    </asp:Panel>

</asp:Content>
