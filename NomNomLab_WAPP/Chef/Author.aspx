<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Author.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Author" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Author a Cooking Session</h2>

    <asp:Label ID="lblDone" runat="server" CssClass="ok" Visible="false" Text="New session created!" />
    <asp:ValidationSummary runat="server" CssClass="error" ValidationGroup="a" HeaderText="Please fix these:" />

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
            <label><asp:CheckBox ID="chkPhoto" runat="server" Checked="true" /> Kids upload a dish photo</label><br />
            <label><asp:CheckBox ID="chkVerify" runat="server" Checked="true" /> Parent must verify the dish</label>
        </div>
    </div>

    <div class="card">
        <h3>Ingredients (fill at least one)</h3>
        <asp:CustomValidator ID="cvIngredients" runat="server" OnServerValidate="cvIngredients_ServerValidate"
            ErrorMessage="Please add at least one ingredient." CssClass="error" Display="Dynamic" ValidationGroup="a" />
        <table class="grid">
            <tr><th>Name</th><th>Amount</th><th>Unit</th></tr>
            <tr><td><asp:TextBox ID="txtIng1" runat="server" /></td><td><asp:TextBox ID="txtAmt1" runat="server" /></td><td><asp:TextBox ID="txtUnit1" runat="server" /></td></tr>
            <tr><td><asp:TextBox ID="txtIng2" runat="server" /></td><td><asp:TextBox ID="txtAmt2" runat="server" /></td><td><asp:TextBox ID="txtUnit2" runat="server" /></td></tr>
            <tr><td><asp:TextBox ID="txtIng3" runat="server" /></td><td><asp:TextBox ID="txtAmt3" runat="server" /></td><td><asp:TextBox ID="txtUnit3" runat="server" /></td></tr>
            <tr><td><asp:TextBox ID="txtIng4" runat="server" /></td><td><asp:TextBox ID="txtAmt4" runat="server" /></td><td><asp:TextBox ID="txtUnit4" runat="server" /></td></tr>
        </table>
    </div>

    <div class="card">
        <h3>Steps (fill at least one)</h3>
        <asp:CustomValidator ID="cvSteps" runat="server" OnServerValidate="cvSteps_ServerValidate"
            ErrorMessage="Please add at least one step." CssClass="error" Display="Dynamic" ValidationGroup="a" />
        <div class="field"><asp:TextBox ID="txtStep1" runat="server" /></div>
        <div class="field"><asp:TextBox ID="txtStep2" runat="server" /></div>
        <div class="field"><asp:TextBox ID="txtStep3" runat="server" /></div>
        <div class="field"><asp:TextBox ID="txtStep4" runat="server" /></div>
    </div>

    <asp:Button ID="btnCreate" runat="server" CssClass="btn big" Text="Create session"
        OnClick="btnCreate_Click" ValidationGroup="a" />

    <h3 style="margin-top:24px">Existing sessions</h3>
    <asp:Literal ID="litExisting" runat="server" />

</asp:Content>
