<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MiniGame.ascx.cs" Inherits="NomNomLab_WAPP.Controls.MiniGame" %>

<div class="card">
    <p><b><%= System.Web.HttpUtility.HtmlEncode(Prompt) %></b></p>
    <div id="minigame" data-kind="<%= System.Web.HttpUtility.HtmlEncode(Kind) %>"></div>
    <p id="mgMsg" class="muted"></p>
</div>

<script type="text/javascript">
    // the game data for this session (comes from the Interactions table)
    window.MG_DATA = <%= string.IsNullOrEmpty(DataJson) ? "null" : DataJson %>;
    window.ICON_BASE = '<%= ResolveUrl("~/Icons/") %>';
</script>
<script src='<%= ResolveUrl("~/Scripts/minigames.js") %>'></script>
