<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="KidDetail.aspx.cs" Inherits="NomNomLab_WAPP.Parent.KidDetail" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href='<%= ResolveUrl("~/Parent/Dashboard.aspx") %>'>&larr; Back to dashboard</a></p>
    <h2><asp:Literal ID="litName" runat="server" /></h2>

    <div class="card">
        <p><%= NomNomLab_WAPP.Ico.File("star") %> <asp:Literal ID="litPoints" runat="server" /> points &nbsp; | &nbsp; <%= NomNomLab_WAPP.Ico.File("fire") %> <asp:Literal ID="litStreak" runat="server" /> day streak</p>
    </div>

    <div class="card">
        <h3>Badges</h3>
        <div class="badge-grid"><asp:Literal ID="litBadges" runat="server" /></div>
    </div>

    <div class="card">
        <h3>Dish submissions</h3>
        <asp:Literal ID="litDishes" runat="server" />
    </div>

    <div class="helper">
        <div class="helper-head"><%= NomNomLab_WAPP.Ico.File("envelope") %> Chat with <asp:Literal ID="litChatWho" runat="server" /></div>
        <div class="helper-body">
            <div class="chat-thread" id="chatThread"><asp:Literal ID="litChat" runat="server" /></div>
            <div class="helper-input">
                <asp:TextBox ID="txtChat" runat="server" placeholder="Write a reply..." />
                <asp:Button ID="btnSend" runat="server" CssClass="btn" Text="Send" OnClick="btnSend_Click" />
                <button type="button" class="btn grey" id="micBtn" onclick="toggleVoice()" title="Record a voice message">
                    <%= NomNomLab_WAPP.Ico.FilePx("mic", 18) %></button>
            </div>
            <span id="voiceNote" class="muted"></span>
            <asp:FileUpload ID="fileVoice" runat="server" Style="display:none" />
            <asp:Button ID="btnVoice" runat="server" Text="voice" OnClick="btnVoice_Click" Style="display:none" />
        </div>
    </div>
    <script type="text/javascript">
        (function () { var c = document.getElementById('chatThread'); if (c) c.scrollTop = c.scrollHeight; })();

        function speakMsg(btn) {
            if (!('speechSynthesis' in window)) return;
            var t = btn.parentNode.querySelector('.msg-text');
            if (!t) return;
            window.speechSynthesis.cancel();
            window.speechSynthesis.speak(new SpeechSynthesisUtterance(t.innerText));
        }

        var vRec = null, vChunks = [], vStream = null;
        function toggleVoice() {
            var note = document.getElementById('voiceNote');
            if (vRec && vRec.state !== 'inactive') { vRec.stop(); return; }
            if (!navigator.mediaDevices) { alert('Recording is not supported on this browser.'); return; }
            navigator.mediaDevices.getUserMedia({ audio: true }).then(function (stream) {
                vStream = stream; vChunks = [];
                vRec = new MediaRecorder(stream);
                vRec.ondataavailable = function (e) { if (e.data && e.data.size > 0) vChunks.push(e.data); };
                vRec.onstop = function () {
                    if (vStream) vStream.getTracks().forEach(function (t) { t.stop(); });
                    var blob = new Blob(vChunks, { type: 'audio/webm' });
                    try {
                        var dt = new DataTransfer();
                        dt.items.add(new File([blob], 'voice.webm', { type: 'audio/webm' }));
                        document.getElementById('<%= fileVoice.ClientID %>').files = dt.files;
                    } catch (e) { }
                    note.textContent = 'Sending voice message...';
                    document.getElementById('<%= btnVoice.ClientID %>').click();
                };
                vRec.start();
                document.getElementById('micBtn').textContent = 'Stop';
                note.textContent = 'Recording... tap Stop to send';
            }).catch(function () { alert('Could not use the microphone.'); });
        }
    </script>
</asp:Content>
