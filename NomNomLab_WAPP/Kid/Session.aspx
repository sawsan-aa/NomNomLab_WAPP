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

        <!-- kitchen helper -->
        <div class="helper">
            <div class="helper-head"><%= NomNomLab_WAPP.Ico.File("woman-cook") %> Kitchen Helper</div>
            <div class="helper-body">
                <div id="helperA" class="bubble">Hi chef! I'm your Kitchen Helper for <%= System.Web.HttpUtility.HtmlEncode(RecipeTitle) %>. Ask me anything!</div>
                <div class="chips">
                    <span class="chip" onclick="helperSay('It is burning!')">It's burning!</span>
                    <span class="chip" onclick="helperSay('Too salty')">Too salty</span>
                    <span class="chip" onclick="helperSay('It is not setting')">It's not setting</span>
                    <span class="chip" onclick="helperSay('Can I swap an ingredient?')">Can I swap an ingredient?</span>
                    <span class="chip" onclick="helperSay('How much is 250 ml?')">How much is 250 ml?</span>
                </div>
                <div class="helper-input">
                    <input type="text" id="helperQ" placeholder="Type a question..." />
                    <button type="button" class="btn" onclick="helperAsk()">Send</button>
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
            function helperSay(q) { document.getElementById('helperQ').value = q; helperAsk(); }
            function helperAsk() {
                var q = document.getElementById('helperQ').value.toLowerCase();
                var a = document.getElementById('helperA');
                var ans = "Take your time, keep clean, and ask an adult when you use heat or sharp tools.";
                if (q.indexOf('burn') >= 0) ans = "Turn the heat down and ask an adult to help right away.";
                else if (q.indexOf('salt') >= 0) ans = "Add a little water or more ingredients to balance it out.";
                else if (q.indexOf('set') >= 0) ans = "Pop it in the fridge a bit longer so it can set.";
                else if (q.indexOf('swap') >= 0) ans = "Sure! Swap it for something similar you have at home.";
                else if (q.indexOf('ml') >= 0 || q.indexOf('250') >= 0) ans = "250 ml is about one cup.";
                a.textContent = ans;
            }
        </script>
    </asp:Panel>

</asp:Content>
