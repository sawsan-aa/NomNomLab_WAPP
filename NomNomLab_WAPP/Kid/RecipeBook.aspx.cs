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
        protected Literal litPages;
        protected int RecipeCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            // every recipe, with its session + lab so we can colour the page
            DataTable recs = Db.GetTable(
                "SELECT r.RecipeId, r.Title AS RTitle, r.Servings, s.SessionId, s.IconName, " +
                "l.Title AS LabTitle, l.ThemeColor " +
                "FROM Recipes r JOIN Sessions s ON r.SessionId = s.SessionId " +
                "JOIN Labs l ON s.LabId = l.LabId ORDER BY l.OrderNo, s.OrderNo");

            RecipeCount = recs.Rows.Count;

            StringBuilder sb = new StringBuilder();
            bool first = true;
            foreach (DataRow r in recs.Rows)
            {
                int recipeId = Convert.ToInt32(r["RecipeId"]);
                int sessionId = Convert.ToInt32(r["SessionId"]);
                string title = HttpUtility.HtmlEncode(r["RTitle"].ToString());
                string servings = r["Servings"].ToString();
                string labTitle = HttpUtility.HtmlEncode(r["LabTitle"].ToString());
                string icon = r["IconName"] == DBNull.Value ? "shallow-pan-of-food" : r["IconName"].ToString();
                string colour = r["ThemeColor"] == DBNull.Value ? "#3FB6A8" : r["ThemeColor"].ToString();

                DataTable ing = Db.GetTable(
                    "SELECT Name, Amount, Unit FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
                DataTable steps = Db.GetTable(
                    "SELECT StepText FROM StepVideos WHERE SessionId=@s ORDER BY OrderNo", Db.P("@s", sessionId));
                int timeMin = 5 + steps.Rows.Count * 2;

                string printUrl = ResolveUrl("~/Kid/PrintRecipe.aspx?id=" + recipeId);
                string makeUrl = ResolveUrl("~/Kid/Session.aspx?id=" + sessionId);

                sb.Append("<div class='book-page" + (first ? " show" : "") + "' data-print='" + printUrl + "' data-make='" + makeUrl + "'>");

                // hero banner in the lab colour
                sb.Append("<div class='sess-hero' style='background:" + colour + "'>");
                sb.Append("<div>" + Ico.FilePx(icon, 30) + "</div>");
                sb.Append("<h2>" + title + "</h2>");
                sb.Append("<p>" + labTitle + " &bull; Serves " + servings + "</p>");
                sb.Append("<span class='hero-big'>" + Ico.FilePx(icon, 96) + "</span>");
                sb.Append("</div>");

                // inner recipe card
                sb.Append("<div class='card'>");
                sb.Append("<span class='pill'>" + Ico.File("knife") + " Serves " + servings + "</span>");
                sb.Append("<span class='pill'>" + Ico.File("timer-clock") + " ~" + timeMin + " min</span>");

                sb.Append("<h4 class='rc-h'>INGREDIENTS</h4>");
                foreach (DataRow i in ing.Rows)
                {
                    sb.Append("<div class='ing-row'><span>" + HttpUtility.HtmlEncode(i["Name"].ToString()) +
                        "</span><span class='amt'>" + HttpUtility.HtmlEncode(i["Amount"].ToString()) + " " +
                        HttpUtility.HtmlEncode(i["Unit"].ToString()) + "</span></div>");
                }

                sb.Append("<h4 class='rc-h'>STEPS</h4>");
                int n = 1;
                foreach (DataRow st in steps.Rows)
                {
                    sb.Append("<div class='rstep'><span class='num'>" + n + "</span><span>" +
                        HttpUtility.HtmlEncode(st["StepText"].ToString()) + "</span></div>");
                    n++;
                }
                sb.Append("</div>");   // card

                sb.Append("</div>");   // book-page
                first = false;
            }

            litPages.Text = sb.ToString();
        }
    }
}
