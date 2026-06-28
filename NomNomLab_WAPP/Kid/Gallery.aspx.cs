using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Gallery : Page
    {
        protected Literal litDishes;

        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = Db.GetTable(
                "SELECT d.PhotoPath, d.Status, d.ParentRating, d.ParentComment, d.ChefFeedback, s.Title " +
                "FROM DishSubmissions d JOIN Sessions s ON d.SessionId = s.SessionId " +
                "WHERE d.KidId=@k ORDER BY d.SubmittedAt DESC",
                Db.P("@k", Current.UserId));

            if (dt.Rows.Count == 0)
            {
                litDishes.Text = "<p>You have not made any dishes yet. Go cook something! 🍳</p>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                string title = HttpUtility.HtmlEncode(row["Title"].ToString());
                string photo = ResolveUrl(row["PhotoPath"].ToString());
                string status = row["Status"].ToString();

                sb.Append("<div class='dish'>");
                sb.Append("<img src='" + photo + "' alt='" + title + "' />");
                sb.Append("<h4>" + title + "</h4>");

                if (status == "verified")
                {
                    sb.Append("<p class='stars'>" + Stars(row["ParentRating"]) + "</p>");
                    if (row["ParentComment"] != DBNull.Value)
                        sb.Append("<p>" + HttpUtility.HtmlEncode(row["ParentComment"].ToString()) + "</p>");
                    if (row["ChefFeedback"] != DBNull.Value)
                        sb.Append("<p class='muted'>👨‍🍳 " + HttpUtility.HtmlEncode(row["ChefFeedback"].ToString()) + "</p>");
                }
                else
                {
                    sb.Append("<p class='muted'>⏳ Waiting for a grown up to check it.</p>");
                }
                sb.Append("</div>");
            }
            litDishes.Text = sb.ToString();
        }

        private string Stars(object rating)
        {
            if (rating == DBNull.Value) return "";
            int r = Convert.ToInt32(rating);
            string s = "";
            for (int i = 0; i < 5; i++) s += (i < r) ? "★" : "☆";
            return s;
        }
    }
}
