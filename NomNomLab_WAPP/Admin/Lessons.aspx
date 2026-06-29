<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Admin.master" AutoEventWireup="true" CodeBehind="Lessons.aspx.cs" Inherits="NomNomLab_WAPP.Admin.Lessons" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Lessons</h2>
    <p class="muted">Lock or unlock labs and sessions for everyone.</p>

    <h3>Labs</h3>
    <asp:GridView ID="gvLabs" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="LabId" OnRowCommand="gvLabs_RowCommand" OnSelectedIndexChanged="gvLabs_SelectedIndexChanged">
        <Columns>
            <asp:CommandField ShowSelectButton="true" SelectText="Edit" />
            <asp:BoundField DataField="Title" HeaderText="Title" />
            <asp:BoundField DataField="OrderNo" HeaderText="Order" />
            <asp:TemplateField HeaderText="Locked">
                <ItemTemplate><%# Convert.ToBoolean(Eval("LockedByAdmin")) ? NomNomLab_WAPP.Ico.File("lock") + " Yes" : "No" %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CssClass="btn grey" CommandName="ToggleLab"
                        CommandArgument='<%# Eval("LabId") %>'
                        Text='<%# Convert.ToBoolean(Eval("LockedByAdmin")) ? "Unlock" : "Lock" %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <div class="card">
        <h3>Edit lab</h3>
        <asp:HiddenField ID="hidLabId" runat="server" />
        <asp:Label ID="lblPick" runat="server" CssClass="notice" Visible="false" Text="Click Edit on a lab first." />

        <div class="field">
            <label>Title</label>
            <asp:TextBox ID="txtLabTitle" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLabTitle"
                ErrorMessage="Title is required." CssClass="error" Display="Dynamic" ValidationGroup="lab" />
        </div>

        <div class="field">
            <label>Order number</label>
            <asp:TextBox ID="txtLabOrder" runat="server" TextMode="Number" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLabOrder"
                ErrorMessage="Order is required." CssClass="error" Display="Dynamic" ValidationGroup="lab" />
            <asp:RangeValidator runat="server" ControlToValidate="txtLabOrder" Type="Integer" MinimumValue="1" MaximumValue="99"
                ErrorMessage="Order must be a number (1-99)." CssClass="error" Display="Dynamic" ValidationGroup="lab" />
            <asp:CustomValidator ID="cvOrder" runat="server" ControlToValidate="txtLabOrder"
                OnServerValidate="cvOrder_ServerValidate"
                ErrorMessage="Another lab already uses that order number." CssClass="error" Display="Dynamic" ValidationGroup="lab" />
        </div>

        <asp:Button ID="btnSaveLab" runat="server" CssClass="btn" Text="Save lab"
            OnClick="btnSaveLab_Click" ValidationGroup="lab" />
        <asp:Label ID="lblLabSaved" runat="server" CssClass="ok" Visible="false" Text="Lab saved." />
    </div>

    <h3>Sessions</h3>
    <asp:GridView ID="gvSessions" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="SessionId" OnRowCommand="gvSessions_RowCommand">
        <Columns>
            <asp:BoundField DataField="Title" HeaderText="Session" />
            <asp:BoundField DataField="LabTitle" HeaderText="Lab" />
            <asp:BoundField DataField="OrderNo" HeaderText="Order" />
            <asp:TemplateField HeaderText="Locked">
                <ItemTemplate><%# Convert.ToBoolean(Eval("LockedByAdmin")) ? NomNomLab_WAPP.Ico.File("lock") + " Yes" : "No" %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CssClass="btn grey" CommandName="ToggleSession"
                        CommandArgument='<%# Eval("SessionId") %>'
                        Text='<%# Convert.ToBoolean(Eval("LockedByAdmin")) ? "Unlock" : "Lock" %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>
