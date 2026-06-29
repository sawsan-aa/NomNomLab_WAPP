<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Author.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Author" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("cook_Male") %> Author a Cooking Session</h2>

    <asp:Label ID="lblDone" runat="server" CssClass="ok" Visible="false" Text="New session created!" />
    <asp:ValidationSummary runat="server" CssClass="error" ValidationGroup="a" HeaderText="Please fix these:" />
    <asp:Label ID="lblError" runat="server" CssClass="error" />

    <div class="card">
        <div class="field">
            <label>Lab</label>
            <asp:DropDownList ID="ddlLab" runat="server" />
        </div>
        <div class="field">
            <label>Session title</label>
            <asp:TextBox ID="txtTitle" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle"
                ErrorMessage="Session title is required." CssClass="error" Display="Dynamic" ValidationGroup="a" />
        </div>
        <div class="field">
            <label>Short summary</label>
            <asp:TextBox ID="txtSummary" runat="server" />
        </div>
        <div class="field">
            <label>Recipe title</label>
            <asp:TextBox ID="txtRecipe" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRecipe"
                ErrorMessage="Recipe title is required." CssClass="error" Display="Dynamic" ValidationGroup="a" />
        </div>
        <div class="field">
            <label>Servings</label>
            <asp:TextBox ID="txtServings" runat="server" TextMode="Number" Text="1" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtServings"
                ErrorMessage="Servings is required." CssClass="error" Display="Dynamic" ValidationGroup="a" />
            <asp:RangeValidator runat="server" ControlToValidate="txtServings" Type="Integer" MinimumValue="1" MaximumValue="20"
                ErrorMessage="Servings must be a number 1-20." CssClass="error" Display="Dynamic" ValidationGroup="a" />
        </div>
        <div class="field">
            <label>Recipe icon</label>
            <asp:DropDownList ID="ddlIcon" runat="server">
                <asp:ListItem Value="shallow-pan-of-food">Cooked dish</asp:ListItem>
                <asp:ListItem Value="green-salad">Salad</asp:ListItem>
                <asp:ListItem Value="sandwich">Sandwich</asp:ListItem>
                <asp:ListItem Value="pizza">Pizza</asp:ListItem>
                <asp:ListItem Value="burger">Burger</asp:ListItem>
                <asp:ListItem Value="pasta">Pasta</asp:ListItem>
                <asp:ListItem Value="curry-rice">Rice</asp:ListItem>
                <asp:ListItem Value="pot-of-food">Pot of food</asp:ListItem>
                <asp:ListItem Value="yogurt">Yogurt</asp:ListItem>
                <asp:ListItem Value="pancakes">Pancakes</asp:ListItem>
                <asp:ListItem Value="cookie">Cookie</asp:ListItem>
                <asp:ListItem Value="cupcake">Cupcake</asp:ListItem>
                <asp:ListItem Value="chocolate-bar">Chocolate</asp:ListItem>
                <asp:ListItem Value="cup-with-straw">Drink</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="field">
            <label><asp:CheckBox ID="chkPhoto" runat="server" Checked="true" /> Kids upload a dish photo</label><br />
            <label><asp:CheckBox ID="chkVerify" runat="server" Checked="true" /> Parent must verify the dish</label>
        </div>
    </div>

    <div class="card">
        <h3>Ingredients</h3>
        <div id="ingList">
            <div class="row-ing">
                <input type="text" name="ingName" placeholder="Name (e.g. Banana)" />
                <input type="text" name="ingAmount" placeholder="Amount" />
                <input type="text" name="ingUnit" placeholder="Unit" />
            </div>
        </div>
        <button type="button" class="btn grey" onclick="addRow('ingList','ingTpl')">+ Add ingredient</button>
        <template id="ingTpl"><div class="row-ing"><input type="text" name="ingName" placeholder="Name (e.g. Banana)" /><input type="text" name="ingAmount" placeholder="Amount" /><input type="text" name="ingUnit" placeholder="Unit" /></div></template>
    </div>

    <div class="card">
        <h3>Steps</h3>
        <p class="muted">Write each step, then upload or record a short video for it.</p>
        <div id="stepList">
            <div class="row-step">
                <input type="text" name="stepText" placeholder="Step instruction" />
                <input type="file" name="stepVid" accept="video/*" capture="environment" />
                <button type="button" class="btn grey" onclick="toggleRec(this)">Record</button>
                <span class="rec-note"></span>
            </div>
        </div>
        <button type="button" class="btn grey" onclick="addRow('stepList','stepTpl')">+ Add step</button>
        <template id="stepTpl"><div class="row-step"><input type="text" name="stepText" placeholder="Step instruction" /><input type="file" name="stepVid" accept="video/*" capture="environment" /><button type="button" class="btn grey" onclick="toggleRec(this)">Record</button><span class="rec-note"></span></div></template>
    </div>

    <asp:Button ID="btnCreate" runat="server" CssClass="btn big" Text="Create session"
        OnClick="btnCreate_Click" ValidationGroup="a" />

    <h3 class="sect">Existing sessions</h3>
    <asp:Literal ID="litExisting" runat="server" />

    <script type="text/javascript">
        // add another ingredient/step row by cloning a template
        function addRow(listId, tplId) {
            var tpl = document.getElementById(tplId);
            document.getElementById(listId).appendChild(tpl.content.cloneNode(true));
        }

        // record a step video from the webcam and attach it to that row's file box
        var mediaRec = null, recChunks = [], recInput = null, recStream = null, recBtn = null, recNote = null;
        function toggleRec(btn) {
            if (btn.getAttribute('data-on') === '1') { if (mediaRec) mediaRec.stop(); return; }
            var row = btn.closest('.row-step');
            recInput = row.querySelector('input[type=file]');
            recNote = row.querySelector('.rec-note');
            recBtn = btn;
            if (!navigator.mediaDevices) { alert('Recording is not supported on this browser.'); return; }
            navigator.mediaDevices.getUserMedia({ video: true, audio: true }).then(function (stream) {
                recStream = stream; recChunks = [];
                mediaRec = new MediaRecorder(stream);
                mediaRec.ondataavailable = function (e) { if (e.data && e.data.size > 0) recChunks.push(e.data); };
                mediaRec.onstop = function () {
                    var blob = new Blob(recChunks, { type: 'video/webm' });
                    try {
                        var dt = new DataTransfer();
                        dt.items.add(new File([blob], 'recorded.webm', { type: 'video/webm' }));
                        recInput.files = dt.files;
                    } catch (e) { }
                    recNote.textContent = 'Recorded!';
                    recStream.getTracks().forEach(function (t) { t.stop(); });
                    recBtn.textContent = 'Record';
                    recBtn.setAttribute('data-on', '');
                };
                mediaRec.start();
                btn.textContent = 'Stop';
                btn.setAttribute('data-on', '1');
                recNote.textContent = 'Recording... press Stop when done';
            }).catch(function () { alert('Could not use the camera.'); });
        }
    </script>

</asp:Content>
