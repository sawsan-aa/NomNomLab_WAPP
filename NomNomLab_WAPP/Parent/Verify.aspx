<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Parent.master" AutoEventWireup="true" CodeBehind="Verify.aspx.cs" Inherits="NomNomLab_WAPP.Parent.Verify" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Verify Dishes</h2>

    <asp:Label ID="lblDone" runat="server" CssClass="ok" Visible="false" Text="Dish verified - thank you!" />

    <asp:GridView ID="gvPending" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="SubmissionId" OnSelectedIndexChanged="gvPending_SelectedIndexChanged"
        EmptyDataText="No dishes are waiting to be checked. 🎉">
        <Columns>
            <asp:CommandField ShowSelectButton="true" SelectText="Open" />
            <asp:BoundField DataField="KidName" HeaderText="Kid" />
            <asp:BoundField DataField="SessionTitle" HeaderText="Dish" />
            <asp:BoundField DataField="SubmittedAt" HeaderText="When" DataFormatString="{0:d}" />
        </Columns>
    </asp:GridView>

    <asp:Panel ID="pnlVerify" runat="server" Visible="false" CssClass="card">
        <h3>Check this dish</h3>
        <asp:HiddenField ID="hidSub" runat="server" />
        <asp:Image ID="imgDish" runat="server" Width="220" />

        <div class="field">
            <label>Stars</label>
            <asp:DropDownList ID="ddlRating" runat="server">
                <asp:ListItem>1</asp:ListItem>
                <asp:ListItem>2</asp:ListItem>
                <asp:ListItem>3</asp:ListItem>
                <asp:ListItem Selected="True">4</asp:ListItem>
                <asp:ListItem>5</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="field">
            <label>Comment (optional)</label>
            <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtComment"
                ValidationExpression="^[\s\S]{0,300}$"
                ErrorMessage="Comment is too long (max 300 letters)." CssClass="error" Display="Dynamic" ValidationGroup="v" />
        </div>

        <asp:Button ID="btnApprove" runat="server" CssClass="btn big" Text="Approve dish"
            OnClick="btnApprove_Click" ValidationGroup="v" />
        <asp:Label ID="lblErr" runat="server" CssClass="error" />
    </asp:Panel>

</asp:Content>
