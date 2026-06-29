<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Recipes.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Recipes" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("open-book") %> Recipes</h2>

    <asp:Label ID="lblDone" runat="server" CssClass="ok" Visible="false" Text="Recipe saved!" />
    <asp:ValidationSummary runat="server" CssClass="error" ValidationGroup="a" HeaderText="Please fix these:" />
    <asp:Label ID="lblError" runat="server" CssClass="error" />
    <asp:HiddenField ID="hidEditId" runat="server" />

    <div class="card">
        <h3><asp:Literal ID="litMode" runat="server" /></h3>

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
            <label>Recipe icon</label><br />
            <button type="button" class="btn grey" onclick="openIcon()">
                <img id="iconPreview" src='<%= ResolveUrl("~/Icons/" + CurrentIcon + ".ico") %>' alt="" style="height:22px;vertical-align:-0.2em" />
                Choose icon
            </button>
            <asp:HiddenField ID="hidIcon" runat="server" />
        </div>
        <div class="field">
            <label><asp:CheckBox ID="chkPhoto" runat="server" Checked="true" /> Kids upload a dish photo</label><br />
            <label><asp:CheckBox ID="chkVerify" runat="server" Checked="true" /> Parent must verify the dish</label>
        </div>
    </div>

    <div class="card">
        <h3>Ingredients</h3>
        <div id="ingList"><asp:Literal ID="litIng" runat="server" /></div>
        <button type="button" class="btn grey" onclick="addRow('ingList','ingTpl')">+ Add ingredient</button>
        <template id="ingTpl"><div class="row-ing"><input type="text" name="ingName" placeholder="Name (e.g. Banana)" /><input type="text" name="ingAmount" placeholder="Amount" /><input type="text" name="ingUnit" placeholder="Unit" /><button type="button" class="btn grey" onclick="delRow(this)">Remove</button></div></template>
    </div>

    <div class="card">
        <h3>Steps</h3>
        <p class="muted">Write each step, then upload or record a short video for it.</p>
        <div id="stepList"><asp:Literal ID="litSteps" runat="server" /></div>
        <button type="button" class="btn grey" onclick="addRow('stepList','stepTpl')">+ Add step</button>
        <template id="stepTpl"><div class="row-step"><input type="text" name="stepText" placeholder="Step instruction" /><input type="file" name="stepVid" accept="video/*" capture="environment" /><input type="hidden" name="stepOldVid" value="" /><button type="button" class="btn grey" onclick="toggleRec(this)">Record</button><button type="button" class="btn grey" onclick="delRow(this)">Remove</button><span class="rec-note"></span></div></template>
    </div>

    <asp:Button ID="btnSave" runat="server" CssClass="btn big" Text="Save recipe" OnClick="btnSave_Click" ValidationGroup="a" />
    <asp:Button ID="btnNew" runat="server" CssClass="btn grey" Text="New / clear" OnClick="btnNew_Click" CausesValidation="false" />

    <h3 class="sect">All recipes</h3>
    <asp:GridView ID="gvRecipes" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="SessionId" OnRowCommand="gvRecipes_RowCommand" EmptyDataText="No recipes yet.">
        <Columns>
            <asp:BoundField DataField="Title" HeaderText="Recipe" />
            <asp:BoundField DataField="LabTitle" HeaderText="Lab" />
            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:HyperLink runat="server" CssClass="btn" NavigateUrl='<%# "Recipes.aspx?edit=" + Eval("SessionId") %>' Text="Edit" />
                    <asp:LinkButton runat="server" CssClass="btn grey" CommandName="Del" CommandArgument='<%# Eval("SessionId") %>'
                        Text="Delete" CausesValidation="false" OnClientClick="return confirm('Delete this recipe?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <!-- ===== recipe icon picker modal ===== -->
    <div id="iconModal" class="modal-overlay" style="display:none" onclick="if(event.target===this)closeIcon()">
        <div class="modal-card">
            <h2>Pick a recipe icon</h2>
            <div class="avatar-grid"><asp:Literal ID="litIcons" runat="server" /></div>
            <button type="button" class="btn-submit" onclick="closeIcon()">Done</button>
        </div>
    </div>

    <!-- ===== recording modal (live preview) ===== -->
    <div id="recModal" class="modal-overlay" style="display:none">
        <div class="modal-card center">
            <h2><%= NomNomLab_WAPP.Ico.File("speaker-on-volume") %> Recording...</h2>
            <video id="recPreview" autoplay muted playsinline style="width:100%;border-radius:12px;background:#000"></video>
            <div style="margin-top:14px">
                <button type="button" class="btn" onclick="stopRec()">Stop &amp; save</button>
                <button type="button" class="btn grey" onclick="cancelRec()">Cancel</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        var ICON_BASE = '<%= ResolveUrl("~/Icons/") %>';

        function addRow(listId, tplId) {
            var tpl = document.getElementById(tplId);
            document.getElementById(listId).appendChild(tpl.content.cloneNode(true));
        }
        function delRow(btn) {
            var row = btn.parentNode;
            row.parentNode.removeChild(row);
        }

        // ----- icon picker -----
        function openIcon() { document.getElementById('iconModal').style.display = 'flex'; }
        function closeIcon() { document.getElementById('iconModal').style.display = 'none'; }
        function pickIcon(el) {
            var all = document.querySelectorAll('#iconModal .avatar-opt');
            for (var i = 0; i < all.length; i++) all[i].classList.remove('sel');
            el.classList.add('sel');
            var name = el.getAttribute('data-name');
            document.getElementById('<%= hidIcon.ClientID %>').value = name;
            document.getElementById('iconPreview').src = ICON_BASE + name + '.ico';
        }

        // ----- record a step video (with a live preview popup) -----
        var mediaRec = null, recChunks = [], recStream = null, recInput = null, recNote = null, saveRec = false;
        function toggleRec(btn) {
            var row = btn.parentNode;
            recInput = row.querySelector('input[type=file]');
            recNote = row.querySelector('.rec-note');
            if (!navigator.mediaDevices) { alert('Recording is not supported on this browser.'); return; }
            navigator.mediaDevices.getUserMedia({ video: true, audio: true }).then(function (stream) {
                recStream = stream; recChunks = []; saveRec = false;
                document.getElementById('recPreview').srcObject = stream;
                mediaRec = new MediaRecorder(stream);
                mediaRec.ondataavailable = function (e) { if (e.data && e.data.size > 0) recChunks.push(e.data); };
                mediaRec.onstop = function () {
                    if (recStream) recStream.getTracks().forEach(function (t) { t.stop(); });
                    document.getElementById('recPreview').srcObject = null;
                    document.getElementById('recModal').style.display = 'none';
                    if (saveRec) {
                        var blob = new Blob(recChunks, { type: 'video/webm' });
                        try {
                            var dt = new DataTransfer();
                            dt.items.add(new File([blob], 'recorded.webm', { type: 'video/webm' }));
                            recInput.files = dt.files;
                        } catch (e) { }
                        if (recNote) recNote.textContent = 'Recorded!';
                    }
                };
                mediaRec.start();
                document.getElementById('recModal').style.display = 'flex';
            }).catch(function () { alert('Could not use the camera.'); });
        }
        function stopRec() { saveRec = true; if (mediaRec && mediaRec.state !== 'inactive') mediaRec.stop(); }
        function cancelRec() {
            saveRec = false;
            if (mediaRec && mediaRec.state !== 'inactive') { mediaRec.stop(); }
            else {
                if (recStream) recStream.getTracks().forEach(function (t) { t.stop(); });
                document.getElementById('recPreview').srcObject = null;
                document.getElementById('recModal').style.display = 'none';
            }
        }
    </script>

</asp:Content>
