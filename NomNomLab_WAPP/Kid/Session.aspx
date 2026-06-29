<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="Session.aspx.cs" Inherits="NomNomLab_WAPP.Kid.Session" %>
<%@ Register Src="~/Controls/MiniGame.ascx" TagPrefix="uc" TagName="MiniGame" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ============ INSTRUCTION SESSION (mini-game) ============ -->
    <asp:Panel ID="pnlInstruction" runat="server" Visible="false">
        <p><a id="backLink" runat="server" href="#">&larr; Back to lab</a></p>
        <h2><asp:Literal ID="litTitle" runat="server" /></h2>
        <p class="muted"><asp:Literal ID="litSummary" runat="server" /></p>

        <uc:MiniGame ID="ucGame" runat="server" />
        <asp:Button ID="btnDone" runat="server" CssClass="btn big" Text="I finished! Continue"
            OnClick="btnDone_Click" style="display:none" />
        <script type="text/javascript">
            function miniGameDone() {
                document.getElementById('<%= btnDone.ClientID %>').style.display = 'inline-block';
            }
        </script>
    </asp:Panel>

    <!-- ============ COOKING SESSION ============ -->
    <asp:Panel ID="pnlCooking" runat="server" Visible="false">

        <div class="sess-top">
            <a id="backLink2" runat="server" href="#">&larr;</a>
            <b><%= System.Web.HttpUtility.HtmlEncode(SessionTitle) %></b>
            <span class="muted"><%= System.Web.HttpUtility.HtmlEncode(LabTitle) %></span>
            <span class="right"><%= NomNomLab_WAPP.Ico.FilePx(SessionIcon, 26) %></span>
        </div>

        <!-- hero banner (uses the lab colour) -->
        <div class="sess-hero" style="background:<%= HeroColor %>">
            <div><%= NomNomLab_WAPP.Ico.FilePx(SessionIcon, 30) %></div>
            <h2><%= System.Web.HttpUtility.HtmlEncode(RecipeTitle) %></h2>
            <p>Serves <%= ServingsText %> &bull; metric units</p>
            <span class="hero-big"><%= NomNomLab_WAPP.Ico.FilePx(SessionIcon, 96) %></span>
        </div>

        <!-- watch & cook steps -->
        <h3 class="sect"><%= NomNomLab_WAPP.Ico.File("shallow-pan-of-food") %> Watch &amp; cook</h3>
        <asp:Repeater ID="rptSteps" runat="server">
            <ItemTemplate>
                <div class="step-card">
                    <div class="step-vid">
                        <span class="step-badge">Step <%# Container.ItemIndex + 1 %>/<%# StepCount %></span>
                        <span class="play-stack">
                            <%# NomNomLab_WAPP.Ico.FilePx(Eval("IllustrationRef").ToString(), 64) %>
                            <span class="play-btn"></span>
                        </span>
                    </div>
                    <div class="step-strip">
                        <button type="button" class="spk" onclick="speakStep(this)"><%# NomNomLab_WAPP.Ico.FilePx("speaker-on-volume", 18) %></button>
                        <span class="stext"><%# Server.HtmlEncode(Eval("StepText").ToString()) %></span>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- recipe card -->
        <h3 class="sect">
            <%= NomNomLab_WAPP.Ico.File("open-book") %> Recipe card
            <a id="printLink" runat="server" href="#" target="_blank" class="btn grey" style="float:right">
                <%= NomNomLab_WAPP.Ico.File("printer") %> Print</a>
        </h3>
        <div class="card">
            <span class="pill"><%= NomNomLab_WAPP.Ico.File("knife") %> Serves <%= ServingsText %></span>
            <span class="pill"><%= NomNomLab_WAPP.Ico.File("timer-clock") %> <%= TimeText %></span>

            <h4 class="rc-h">INGREDIENTS</h4>
            <asp:Repeater ID="rptIngredients" runat="server">
                <ItemTemplate>
                    <div class="ing-row">
                        <span><%# Server.HtmlEncode(Eval("Name").ToString()) %></span>
                        <span class="amt"><%# Eval("Amount") %> <%# Eval("Unit") %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <h4 class="rc-h">STEPS</h4>
            <asp:Repeater ID="rptRecipeSteps" runat="server">
                <ItemTemplate>
                    <div class="rstep">
                        <span class="num"><%# Container.ItemIndex + 1 %></span>
                        <span><%# Server.HtmlEncode(Eval("StepText").ToString()) %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- chat with your parent -->
        <div class="helper">
            <div class="helper-head"><%= NomNomLab_WAPP.Ico.File("envelope") %> Chat with <%= System.Web.HttpUtility.HtmlEncode(ParentName) %></div>
            <div class="helper-body">
                <div class="chat-thread" id="chatThread"><asp:Literal ID="litChat" runat="server" /></div>
                <div class="chips">
                    <asp:LinkButton runat="server" CssClass="chip" Text="It's burning!" CommandArgument="burn" OnCommand="Chip_Command" CausesValidation="false" />
                    <asp:LinkButton runat="server" CssClass="chip" Text="Too salty" CommandArgument="salt" OnCommand="Chip_Command" CausesValidation="false" />
                    <asp:LinkButton runat="server" CssClass="chip" Text="It's not setting" CommandArgument="set" OnCommand="Chip_Command" CausesValidation="false" />
                    <asp:LinkButton runat="server" CssClass="chip" Text="Can I swap an ingredient?" CommandArgument="swap" OnCommand="Chip_Command" CausesValidation="false" />
                    <asp:LinkButton runat="server" CssClass="chip" Text="How much is 250 ml?" CommandArgument="ml" OnCommand="Chip_Command" CausesValidation="false" />
                </div>
                <div class="helper-input">
                    <asp:TextBox ID="txtChat" runat="server" placeholder="Type a message to your grown-up..." />
                    <asp:Button ID="btnSend" runat="server" CssClass="btn" Text="Send" OnClick="btnSend_Click" CausesValidation="false" />
                </div>
            </div>
        </div>

        <!-- show off your dish -->
        <asp:Panel ID="pnlPhoto" runat="server" Visible="false" CssClass="card">
            <h4><%= NomNomLab_WAPP.Ico.File("Gallery") %> Show off your dish!</h4>
            <p class="muted">Take a photo so your grown-up can verify it.</p>
            <div class="upload-row">
                <asp:FileUpload ID="fileDish" runat="server" CssClass="upload-box" />
                <asp:Button ID="btnSample" runat="server" CssClass="btn grey" Text="Use sample dish"
                    OnClick="btnSample_Click" CausesValidation="false" />
            </div>
            <asp:HiddenField ID="hidUseSample" runat="server" />
            <asp:Label ID="lblSample" runat="server" CssClass="ok" Visible="false" Text="Sample dish selected." />
            <asp:Label ID="lblPhotoErr" runat="server" CssClass="error" />
        </asp:Panel>

        <asp:Button ID="btnFinish" runat="server" CssClass="btn-submit" Text="I cooked it - submit for verify" OnClick="btnFinish_Click" />

        <script type="text/javascript">
            function speakStep(btn) {
                if (!('speechSynthesis' in window)) return;
                var t = btn.parentNode.querySelector('.stext');
                if (!t) return;
                window.speechSynthesis.cancel();
                window.speechSynthesis.speak(new SpeechSynthesisUtterance(t.innerText));
            }
            // always show the newest chat message
            (function () {
                var c = document.getElementById('chatThread');
                if (c) c.scrollTop = c.scrollHeight;
            })();
        </script>
    </asp:Panel>

</asp:Content>
