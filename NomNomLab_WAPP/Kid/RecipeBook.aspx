<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Kid.master" AutoEventWireup="true" CodeBehind="RecipeBook.aspx.cs" Inherits="NomNomLab_WAPP.Kid.RecipeBook" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("open-book") %> My Recipe Book</h2>
    <p class="muted">Recipe <span id="pageNum">1</span> of <%= RecipeCount %></p>

    <div class="book">
        <asp:Literal ID="litPages" runat="server" />
    </div>

    <div class="book-nav">
        <button type="button" id="btnPrev" class="btn grey" onclick="flip(-1)">&larr; Prev</button>
        <span class="book-actions">
            <a id="lnkPrint" class="btn grey" target="_blank" href="#"><%= NomNomLab_WAPP.Ico.File("printer") %> Print</a>
            <a id="lnkMake" class="btn" href="#"><%= NomNomLab_WAPP.Ico.File("shallow-pan-of-food") %> Make it</a>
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

            // page flip sound
            var snd = document.getElementById('flipSound');
            if (snd) { try { snd.currentTime = 0; snd.play(); } catch (e) { } }

            // hide old page, show new with a flip animation
            bookPages[cur].classList.remove('show', 'flip-next', 'flip-prev');
            cur = next;
            var pg = bookPages[cur];
            pg.classList.add('show', dir > 0 ? 'flip-next' : 'flip-prev');
            setLinks(pg);
        }

        // set up the first page
        if (bookPages.length) { setLinks(bookPages[0]); }
    </script>

</asp:Content>
