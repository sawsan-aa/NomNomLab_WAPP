using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class PrintRecipe : Page
    {
        protected Literal litTitle;
        protected Literal litServings;
        protected Repeater rptIngredients;
        protected Repeater rptSteps;

        protected void Page_Load(object sender, EventArgs e)
        {
            int recipeId;
            if (!int.TryParse(Request.QueryString["id"], out recipeId))
            {
                Response.Redirect("~/Kid/RecipeBook.aspx");
                return;
            }

            DataTable r = Db.GetTable("SELECT SessionId, Title, Servings FROM Recipes WHERE RecipeId=@r",
                Db.P("@r", recipeId));
            if (r.Rows.Count == 0)
            {
                Response.Redirect("~/Kid/RecipeBook.aspx");
                return;
            }

            int sessionId = Convert.ToInt32(r.Rows[0]["SessionId"]);
            litTitle.Text = HttpUtility.HtmlEncode(r.Rows[0]["Title"].ToString());
            litServings.Text = r.Rows[0]["Servings"].ToString();

            rptIngredients.DataSource = Db.GetTable(
                "SELECT Name, Amount, Unit FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
            rptIngredients.DataBind();

            rptSteps.DataSource = Db.GetTable(
                "SELECT StepText FROM StepVideos WHERE SessionId=@s ORDER BY OrderNo", Db.P("@s", sessionId));
            rptSteps.DataBind();
        }
    }
}
