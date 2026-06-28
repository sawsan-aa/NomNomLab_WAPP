using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Parent
{
    public partial class Gallery : Page
    {
        protected Literal litDishes;

        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = Db.GetTable(
                "SELECT k.Name AS KidName, s.Title, d.PhotoPath, d.Status, d.ParentRating " +
                "FROM DishSubmissions d JOIN Users k ON d.KidId = k.UserId " +
                "JOIN Sessions s ON d.SessionId = s.SessionId " +
                "WHERE k.LinkedParentId=@p ORDER BY d.SubmittedAt DESC",
                Db.P("@p", Current.UserId));

            if (dt.Rows.Count == 0)
            {
                litDishes.Text = "<p class='muted'>No dishes yet.</p>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<div class='dish'>");
                sb.Append("<img src='" + ResolveUrl(row["PhotoPath"].ToString()) + "' alt='dish' />");
                sb.Append("<h4>" + HttpUtility.HtmlEncode(row["Title"].ToString()) + "</h4>");
                sb.Append("<p class='muted'>by " + HttpUtility.HtmlEncode(row["KidName"].ToString()) + "</p>");
                if (row["Status"].ToString() == "verified")
                {
                    int r = row["ParentRating"] == DBNull.Value ? 0 : Convert.ToInt32(row["ParentRating"]);
                    string stars = "";
                    for (int i = 0; i < 5; i++) stars += (i < r) ? "★" : "☆";
                    sb.Append("<p class='stars'>" + stars + "</p>");
                }
                else
                {
                    sb.Append("<p class='muted'>⏳ pending</p>");
                }
                sb.Append("</div>");
            }
            litDishes.Text = sb.ToString();
        }
    }
}
