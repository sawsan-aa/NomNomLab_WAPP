using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class RecipeBook : Page
    {
        public int RecipeCount = 0;

        public void Page_Load(object sender, EventArgs e)
        {
            // every recipe, with its session + lab so we can colour the page
            DataTable recs = Db.GetTable(
                "SELECT r.RecipeId, r.Title AS RTitle, r.Servings, s.SessionId, s.IconName, " +
                "l.Title AS LabTitle, l.OrderNo " +
                "FROM Recipes r JOIN Sessions s ON r.SessionId = s.SessionId " +
                "JOIN Labs l ON s.LabId = l.LabId ORDER BY l.OrderNo, s.OrderNo");

            RecipeCount = recs.Rows.Count;

            recs.Columns.Add("PageClass", typeof(string));
            recs.Columns.Add("PrintUrl", typeof(string));
            recs.Columns.Add("MakeUrl", typeof(string));
            recs.Columns.Add("ThemeClass", typeof(string));
            recs.Columns.Add("TimeMin", typeof(int));

            bool first = true;
            foreach (DataRow r in recs.Rows)
            {
                int recipeId = Convert.ToInt32(r["RecipeId"]);
                int sessionId = Convert.ToInt32(r["SessionId"]);
                int order = Convert.ToInt32(r["OrderNo"]);

                if (r["IconName"] == DBNull.Value || r["IconName"].ToString() == "")
                    r["IconName"] = "shallow-pan-of-food";

                r["ThemeClass"] = "lab-" + (((order - 1) % 4) + 1);   // soft colour per lab
                r["PageClass"] = first ? "book-page show" : "book-page";
                r["PrintUrl"] = ResolveUrl("~/Kid/PrintRecipe.aspx?id=" + recipeId);
                r["MakeUrl"] = ResolveUrl("~/Kid/Session.aspx?id=" + sessionId);

                int stepCount = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(*) FROM StepVideos WHERE SessionId=@s", Db.P("@s", sessionId)));
                r["TimeMin"] = 5 + stepCount * 2;

                first = false;
            }

            rptPages.DataSource = recs;
            rptPages.DataBind();
        }

        // fill the ingredients + steps lists for one recipe page
        protected void rptPages_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView r = (DataRowView)e.Item.DataItem;
            int recipeId = Convert.ToInt32(r["RecipeId"]);
            int sessionId = Convert.ToInt32(r["SessionId"]);

            Repeater rptIng = (Repeater)e.Item.FindControl("rptIng");
            rptIng.DataSource = Db.GetTable(
                "SELECT Name, Amount, Unit FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
            rptIng.DataBind();

            Repeater rptSteps = (Repeater)e.Item.FindControl("rptSteps");
            rptSteps.DataSource = Db.GetTable(
                "SELECT StepText FROM StepVideos WHERE SessionId=@s ORDER BY OrderNo", Db.P("@s", sessionId));
            rptSteps.DataBind();
        }
    }
}
