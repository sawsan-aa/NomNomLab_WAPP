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
            DataTable dt = Db.GetTable("SELECT RecipeId, Title, Servings FROM Recipes ORDER BY Title");

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["RecipeId"]);
                string title = HttpUtility.HtmlEncode(row["Title"].ToString());

                sb.Append("<div class='dish'>");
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
