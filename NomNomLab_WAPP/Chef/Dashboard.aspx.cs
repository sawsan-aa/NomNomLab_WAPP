using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Chef
{
    public partial class Dashboard : Page
    {
        protected Literal litQueue;
        protected Literal litUnread;
        protected Literal litRecipes;
        protected Literal litList;

        protected void Page_Load(object sender, EventArgs e)
        {
            // dishes that the parent verified but the chef has not commented on yet
            litQueue.Text = Db.GetValue(
                "SELECT COUNT(*) FROM DishSubmissions WHERE Status='verified' AND (ChefFeedback IS NULL OR ChefFeedback='')").ToString();

            litUnread.Text = Db.GetValue(
                "SELECT COUNT(*) FROM Messages WHERE ToRole='chef' AND Status='unread'").ToString();

            litRecipes.Text = Db.GetValue("SELECT COUNT(*) FROM Recipes").ToString();

            DataTable dt = Db.GetTable(
                "SELECT k.Name AS KidName, s.Title FROM DishSubmissions d " +
                "JOIN Users k ON d.KidId=k.UserId JOIN Sessions s ON d.SessionId=s.SessionId " +
                "WHERE d.Status='verified' AND (d.ChefFeedback IS NULL OR d.ChefFeedback='') ORDER BY d.VerifiedAt");

            if (dt.Rows.Count == 0)
            {
                litList.Text = "<p class='muted'>Nothing waiting. Great work! " + Ico.File("star") + "</p>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<div class='session-row'><span style='flex:1'>" +
                    HttpUtility.HtmlEncode(row["Title"].ToString()) + " - by " +
                    HttpUtility.HtmlEncode(row["KidName"].ToString()) + "</span></div>");
            }
            sb.Append("<p><a class='btn' href='" + ResolveUrl("~/Chef/Review.aspx") + "'>Go to reviews</a></p>");
            litList.Text = sb.ToString();
        }
    }
}
