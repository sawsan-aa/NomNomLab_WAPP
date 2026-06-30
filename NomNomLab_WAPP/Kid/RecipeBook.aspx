<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="RecipeBook.aspx.cs" Inherits="NomNomLab_WAPP.Kid.RecipeBook" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><asp:Image runat="server" ImageUrl="~/Icons/open-book.ico" CssClass="iimg" /> My Recipe Book</h2>
    <p class="muted">Recipe <span id="pageNum">1</span> of <%= RecipeCount %></p>

    <div class="book">
        <asp:Repeater ID="rptPages" runat="server" OnItemDataBound="rptPages_ItemDataBound">
            <ItemTemplate>
                <div class='<%# Eval("PageClass") %>' data-print='<%# Eval("PrintUrl") %>' data-make='<%# Eval("MakeUrl") %>'>

                    <div class='sess-hero <%# Eval("ThemeClass") %>'>
                        <div><asp:Image runat="server" CssClass="hero-ico"
                            ImageUrl='<%# "~/Icons/" + Eval("IconName") + ".ico" %>' /></div>
                        <h2><%# Server.HtmlEncode(Eval("RTitle").ToString()) %></h2>
                        <p><%# Server.HtmlEncode(Eval("LabTitle").ToString()) %> &bull; Serves <%# Eval("Servings") %></p>
                        <span class="hero-big"><asp:Image runat="server" CssClass="hero-big-ico"
                            ImageUrl='<%# "~/Icons/" + Eval("IconName") + ".ico" %>' /></span>
                    </div>

                    <div class="card">
                        <span class="pill"><asp:Image runat="server" ImageUrl="~/Icons/knife.ico" CssClass="iimg" /> Serves <%# Eval("Servings") %></span>
                        <span class="pill"><asp:Image runat="server" ImageUrl="~/Icons/timer-clock.ico" CssClass="iimg" /> ~<%# Eval("TimeMin") %> min</span>

                        <h4 class="rc-h">INGREDIENTS</h4>
                        <asp:Repeater ID="rptIng" runat="server">
                            <ItemTemplate>
                                <div class="ing-row">
                                    <span><%# Server.HtmlEncode(Eval("Name").ToString()) %></span>
                                    <span class="amt"><%# Server.HtmlEncode(Eval("Amount").ToString()) %> <%# Server.HtmlEncode(Eval("Unit").ToString()) %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <h4 class="rc-h">STEPS</h4>
                        <asp:Repeater ID="rptSteps" runat="server">
                            <ItemTemplate>
                                <div class="rstep">
                                    <span class="num"><%# Container.ItemIndex + 1 %></span>
                                    <span><%# Server.HtmlEncode(Eval("StepText").ToString()) %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="book-nav">
        <button type="button" id="btnPrev" class="btn grey" onclick="flip(-1)">&larr; Prev</button>
        <span class="book-actions">
            <a id="lnkPrint" class="btn grey" target="_blank" href="#"><asp:Image runat="server" ImageUrl="~/Icons/printer.ico" CssClass="iimg" /> Print</a>
            <a id="lnkMake" class="btn" href="#"><asp:Image runat="server" ImageUrl="~/Icons/shallow-pan-of-food.ico" CssClass="iimg" /> Make it</a>
            <button type="button" id="btnNext" class="btn grey" onclick="flip(1)">Next &rarr;</button>
        </span>
    </div>

    <audio id="flipSound" src='<%= ResolveUrl("~/soundEffects/pageFlip_v2.mp3") %>' preload="auto"></audio>

    <script type="text/javascript">
        var bookPages = document.querySelectorAll('.book-page');
        var cur = 0;

        function setLinks(pg) {
            document.getElementById('lnkPrint').href = pg.getAttribute('data-print');
            document.getElementById('lnkMake').href = pg.getAttribute('data-make');
            document.getElementById('btnPrev').disabled = (cur === 0);
            document.getElementById('btnNext').disabled = (cur === bookPages.length - 1);
            document.getElementById('pageNum').textContent = (cur + 1);
        }

        function flip(dir) {
            var next = cur + dir;
            if (next < 0 || next >= bookPages.length) return;

            var snd = document.getElementById('flipSound');
            if (snd) { try { snd.currentTime = 0; snd.play(); } catch (e) { } }

            bookPages[cur].classList.remove('show', 'flip-next', 'flip-prev');
            cur = next;
            var pg = bookPages[cur];
            pg.classList.add('show', dir > 0 ? 'flip-next' : 'flip-prev');
            setLinks(pg);
        }

        if (bookPages.length) { setLinks(bookPages[0]); }
    </script>

</asp:Content>
