using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Chef
{
    public partial class Author : Page
    {
        protected DropDownList ddlLab;
        protected TextBox txtTitle;
        protected TextBox txtSummary;
        protected TextBox txtRecipe;
        protected TextBox txtServings;
        protected CheckBox chkPhoto;
        protected CheckBox chkVerify;
        protected CustomValidator cvIngredients;
        protected CustomValidator cvSteps;
        protected TextBox txtIng1, txtIng2, txtIng3, txtIng4;
        protected TextBox txtAmt1, txtAmt2, txtAmt3, txtAmt4;
        protected TextBox txtUnit1, txtUnit2, txtUnit3, txtUnit4;
        protected TextBox txtStep1, txtStep2, txtStep3, txtStep4;
        protected Button btnCreate;
        protected Label lblDone;
        protected Literal litExisting;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlLab.DataSource = Db.GetTable("SELECT LabId, Title FROM Labs ORDER BY OrderNo");
                ddlLab.DataTextField = "Title";
                ddlLab.DataValueField = "LabId";
                ddlLab.DataBind();

                BindExisting();
            }
        }

        // ----- the two custom checks -----
        protected void cvIngredients_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = txtIng1.Text.Trim() != "" || txtIng2.Text.Trim() != "" ||
                           txtIng3.Text.Trim() != "" || txtIng4.Text.Trim() != "";
        }

        protected void cvSteps_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = txtStep1.Text.Trim() != "" || txtStep2.Text.Trim() != "" ||
                           txtStep3.Text.Trim() != "" || txtStep4.Text.Trim() != "";
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int labId = Convert.ToInt32(ddlLab.SelectedValue);

            // put the new session at the end of the lab
            int nextOrder = Convert.ToInt32(Db.GetValue(
                "SELECT ISNULL(MAX(OrderNo),0)+1 FROM Sessions WHERE LabId=@l", Db.P("@l", labId)));

            // insert the session and get its new id back
            int sessionId = Convert.ToInt32(Db.GetValue(
                "INSERT INTO Sessions (LabId, OrderNo, Title, Summary, Type, RequiresParentVerification, AllowsDishPhoto, AuthorChefId, IconName) " +
                "VALUES (@l,@o,@t,@s,'activeCooking',@rv,@ap,@chef,'shallow-pan-of-food'); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@l", labId),
                Db.P("@o", nextOrder),
                Db.P("@t", txtTitle.Text.Trim()),
                Db.P("@s", txtSummary.Text.Trim()),
                Db.P("@rv", chkVerify.Checked),
                Db.P("@ap", chkPhoto.Checked),
                Db.P("@chef", Current.UserId)));

            // the recipe for this session
            int recipeId = Convert.ToInt32(Db.GetValue(
                "INSERT INTO Recipes (SessionId, Title, Servings) VALUES (@s,@t,@v); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@s", sessionId),
                Db.P("@t", txtRecipe.Text.Trim()),
                Db.P("@v", Convert.ToInt32(txtServings.Text))));

            // ingredients (only the rows that were filled)
            AddIngredient(recipeId, txtIng1, txtAmt1, txtUnit1);
            AddIngredient(recipeId, txtIng2, txtAmt2, txtUnit2);
            AddIngredient(recipeId, txtIng3, txtAmt3, txtUnit3);
            AddIngredient(recipeId, txtIng4, txtAmt4, txtUnit4);

            // steps
            int stepOrder = 1;
            stepOrder = AddStep(sessionId, txtStep1, stepOrder);
            stepOrder = AddStep(sessionId, txtStep2, stepOrder);
            stepOrder = AddStep(sessionId, txtStep3, stepOrder);
            stepOrder = AddStep(sessionId, txtStep4, stepOrder);

            lblDone.Visible = true;
            ClearForm();
            BindExisting();
        }

        private void AddIngredient(int recipeId, TextBox name, TextBox amount, TextBox unit)
        {
            if (name.Text.Trim() == "") return;
            Db.Run("INSERT INTO RecipeIngredients (RecipeId, Name, Amount, Unit) VALUES (@r,@n,@a,@u)",
                Db.P("@r", recipeId), Db.P("@n", name.Text.Trim()),
                Db.P("@a", amount.Text.Trim()), Db.P("@u", unit.Text.Trim()));
        }

        private int AddStep(int sessionId, TextBox step, int order)
        {
            if (step.Text.Trim() == "") return order;
            Db.Run("INSERT INTO StepVideos (SessionId, OrderNo, StepText, IllustrationRef) VALUES (@s,@o,@t,'shallow-pan-of-food')",
                Db.P("@s", sessionId), Db.P("@o", order), Db.P("@t", step.Text.Trim()));
            return order + 1;
        }

        private void ClearForm()
        {
            txtTitle.Text = ""; txtSummary.Text = ""; txtRecipe.Text = ""; txtServings.Text = "1";
            txtIng1.Text = txtIng2.Text = txtIng3.Text = txtIng4.Text = "";
            txtAmt1.Text = txtAmt2.Text = txtAmt3.Text = txtAmt4.Text = "";
            txtUnit1.Text = txtUnit2.Text = txtUnit3.Text = txtUnit4.Text = "";
            txtStep1.Text = txtStep2.Text = txtStep3.Text = txtStep4.Text = "";
        }

        private void BindExisting()
        {
            DataTable dt = Db.GetTable(
                "SELECT s.Title, l.Title AS LabTitle FROM Sessions s JOIN Labs l ON s.LabId=l.LabId " +
                "WHERE s.Type='activeCooking' ORDER BY l.OrderNo, s.OrderNo");

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<div class='session-row'><span style='flex:1'>" +
                    HttpUtility.HtmlEncode(row["Title"].ToString()) + "</span><span class='muted'>" +
                    HttpUtility.HtmlEncode(row["LabTitle"].ToString()) + "</span></div>");
            }
            litExisting.Text = sb.ToString();
        }
    }
}
