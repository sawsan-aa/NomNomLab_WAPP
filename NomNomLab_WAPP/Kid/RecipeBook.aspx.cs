using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class RecipeBook : Page
    {
        protected Literal litRecipes;

        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = Db.GetTable(
                "SELECT r.RecipeId, r.Title, r.Servings, s.IconName FROM Recipes r " +
                "JOIN Sessions s ON r.SessionId = s.SessionId ORDER BY r.Title");

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["RecipeId"]);
                string title = HttpUtility.HtmlEncode(row["Title"].ToString());
                string icon = row["IconName"] == DBNull.Value ? "shallow-pan-of-food" : row["IconName"].ToString();

                sb.Append("<div class='dish center'>");
                sb.Append("<div>" + Ico.FilePx(icon, 48) + "</div>");
                sb.Append("<h4>" + title + "</h4>");
                sb.Append("<p class='muted'>Serves " + row["Servings"] + "</p>");
                sb.Append("<a class='btn' target='_blank' href='" +
                    ResolveUrl("~/Kid/PrintRecipe.aspx?id=" + id) + "'>Print card</a>");
                sb.Append("</div>");
            }
            litRecipes.Text = sb.ToString();
        }
    }
}
