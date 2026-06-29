<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Session.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Session" %>
<%@ Register Src="~/Controls/MiniGame.ascx" TagPrefix="uc" TagName="MiniGame" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <p><a id="backLink" runat="server" href="#">&larr; Back to lab</a></p>
    <h2><asp:Literal ID="litTitle" runat="server" /></h2>
    <p class="muted"><asp:Literal ID="litSummary" runat="server" /></p>

    <!-- instruction session: play a mini-game -->
    <asp:Panel ID="pnlInstruction" runat="server" Visible="false">
        <uc:MiniGame ID="ucGame" runat="server" />
        <asp:Button ID="btnDone" runat="server" CssClass="btn big" Text="I finished! Continue"
            OnClick="btnDone_Click" style="display:none" />
        <script type="text/javascript">
            // the mini-game calls this when the kid wins
            function miniGameDone() {
                document.getElementById('<%= btnDone.ClientID %>').style.display = 'inline-block';
            }
        </script>
    </asp:Panel>

    <!-- cooking session: recipe, steps, helper, photo -->
    <asp:Panel ID="pnlCooking" runat="server" Visible="false">

        <div class="card">
            <h3>Recipe: <asp:Literal ID="litRecipe" runat="server" /></h3>
            <p>Serves: <asp:Literal ID="litServings" runat="server" /></p>
            <h4>Ingredients</h4>
            <asp:Repeater ID="rptIngredients" runat="server">
                <HeaderTemplate><ul></HeaderTemplate>
                <ItemTemplate><li><%# Eval("Amount") %> <%# Eval("Unit") %> - <%# Server.HtmlEncode(Eval("Name").ToString()) %></li></ItemTemplate>
                <FooterTemplate></ul></FooterTemplate>
            </asp:Repeater>
            <h4>Steps</h4>
            <asp:Repeater ID="rptSteps" runat="server">
                <ItemTemplate>
                    <div class="session-row">
                        <span style="font-size:22px"><%# NomNomLab_WAPP.Ico.Tag(Eval("IllustrationRef").ToString()) %></span>
                        <span style="flex:1"><%# Server.HtmlEncode(Eval("StepText").ToString()) %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <div class="card">
            <h4><%= NomNomLab_WAPP.Ico.Tag("👩‍🍳") %> Kitchen Helper</h4>
            <input type="text" id="helperQ" placeholder="Ask me a cooking question..." style="width:70%;padding:8px;border-radius:8px;border:2px solid #e4d5c6" />
            <button type="button" class="btn" onclick="askHelper()">Ask</button>
            <p id="helperA" class="notice" style="display:none"></p>
            <script type="text/javascript">
                function askHelper() {
                    var a = document.getElementById('helperA');
                    a.style.display = 'block';
                    a.textContent = "Good question! Take your time, keep your hands clean, and always ask an adult when you use a knife, the stove or the oven.";
                }
            </script>
        </div>

        <asp:Panel ID="pnlPhoto" runat="server" Visible="false" CssClass="card">
            <h4><%= NomNomLab_WAPP.Ico.Tag("📸") %> Show your dish!</h4>
            <p class="muted">Take a photo of what you made. A grown up will check it.</p>
            <asp:FileUpload ID="fileDish" runat="server" />
            <br /><br />
            <asp:Label ID="lblPhotoErr" runat="server" CssClass="error" />
        </asp:Panel>

        <asp:Button ID="btnFinish" runat="server" CssClass="btn big" Text="Finish session" OnClick="btnFinish_Click" />
    </asp:Panel>

</asp:Content>
