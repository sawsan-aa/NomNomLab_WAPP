<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Inbox.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Inbox" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2><%= NomNomLab_WAPP.Ico.File("envelope") %> Inbox</h2>

    <asp:Label ID="lblDone" runat="server" CssClass="ok" Visible="false" Text="Reply sent!" />

    <asp:GridView ID="gvMsgs" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="MessageId" OnSelectedIndexChanged="gvMsgs_SelectedIndexChanged"
        EmptyDataText="No messages.">
        <Columns>
            <asp:CommandField ShowSelectButton="true" SelectText="Open" />
            <asp:BoundField DataField="FromName" HeaderText="From" />
            <asp:BoundField DataField="Kind" HeaderText="Kind" />
            <asp:BoundField DataField="Subject" HeaderText="Subject" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
        </Columns>
    </asp:GridView>

    <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="card">
        <h3><asp:Literal ID="litSubject" runat="server" /></h3>
        <p><asp:Literal ID="litBody" runat="server" /></p>
        <asp:HiddenField ID="hidMsg" runat="server" />
        <div class="field">
            <label>Your reply</label>
            <asp:TextBox ID="txtReply" runat="server" TextMode="MultiLine" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtReply"
                ErrorMessage="Please write a reply." CssClass="error" Display="Dynamic" ValidationGroup="rep" />
        </div>
        <asp:Button ID="btnReply" runat="server" CssClass="btn big" Text="Send reply"
            OnClick="btnReply_Click" ValidationGroup="rep" />
    </asp:Panel>

</asp:Content>
