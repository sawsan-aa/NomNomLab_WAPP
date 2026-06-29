<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/Chef.master" AutoEventWireup="true" CodeBehind="Review.aspx.cs" Inherits="NomNomLab_WAPP.Chef.Review" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Review Dishes</h2>

    <asp:Label ID="lblDone" runat="server" CssClass="ok" Visible="false" Text="Feedback saved!" />

    <asp:GridView ID="gvDishes" runat="server" CssClass="grid" AutoGenerateColumns="false"
        DataKeyNames="SubmissionId" OnSelectedIndexChanged="gvDishes_SelectedIndexChanged"
        EmptyDataText="No verified dishes yet.">
        <Columns>
            <asp:CommandField ShowSelectButton="true" SelectText="Open" />
            <asp:BoundField DataField="KidName" HeaderText="Kid" />
            <asp:BoundField DataField="SessionTitle" HeaderText="Dish" />
            <asp:BoundField DataField="ParentRating" HeaderText="Stars" />
            <asp:TemplateField HeaderText="Feedback?">
                <ItemTemplate><%# (Eval("ChefFeedback") == null || Eval("ChefFeedback").ToString() == "") ? "—" : NomNomLab_WAPP.Ico.File("tick") %></ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <asp:Panel ID="pnlReview" runat="server" Visible="false" CssClass="card">
        <h3>Add feedback</h3>
        <asp:HiddenField ID="hidSub" runat="server" />
        <asp:Image ID="imgDish" runat="server" Width="220" />
        <div class="field">
            <label>Chef feedback</label>
            <asp:TextBox ID="txtFeedback" runat="server" TextMode="MultiLine" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtFeedback"
                ValidationExpression="^[\s\S]{0,300}$"
                ErrorMessage="Feedback is too long (max 300 letters)." CssClass="error" Display="Dynamic" ValidationGroup="f" />
        </div>
        <asp:Button ID="btnSave" runat="server" CssClass="btn big" Text="Save feedback"
            OnClick="btnSave_Click" ValidationGroup="f" />
    </asp:Panel>

</asp:Content>
