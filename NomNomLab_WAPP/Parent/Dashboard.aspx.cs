using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Parent
{
    public partial class Dashboard : Page
    {
        protected Literal litPending;
        protected Literal litKids;

        protected void Page_Load(object sender, EventArgs e)
        {
            int parentId = Current.UserId;

            int pending = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM DishSubmissions d JOIN Users k ON d.KidId=k.UserId " +
                "WHERE d.Status='pending' AND k.LinkedParentId=@p", Db.P("@p", parentId)));

            if (pending > 0)
            {
                litPending.Text = "<div class='notice'>" + Ico.File("Gallery") + " You have <b>" + pending +
                    "</b> dish(es) waiting to be checked. " +
                    "<a class='btn' href='" + ResolveUrl("~/Parent/Verify.aspx") + "'>Verify now</a></div>";
            }

            DataTable kids = Db.GetTable(
                "SELECT UserId, Name, Points, StreakDays, AvatarValue FROM Users WHERE LinkedParentId=@p AND Role='kid' ORDER BY Name",
                Db.P("@p", parentId));

            if (kids.Rows.Count == 0)
            {
                litKids.Text = "<p class='muted'>No kids are linked to your account yet.</p>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (DataRow k in kids.Rows)
            {
                int kidId = Convert.ToInt32(k["UserId"]);
                int labsPassed = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(*) FROM Progress p JOIN Quizzes q ON p.QuizId=q.QuizId " +
                    "WHERE p.KidId=@k AND q.IsLabAssessment=1 AND p.Status='passed'", Db.P("@k", kidId)));

                sb.Append("<div class='card' style='width:240px'>");
                sb.Append("<div>" + Ico.FilePx(k["AvatarValue"].ToString(), 40) + "</div>");
                sb.Append("<h3>" + HttpUtility.HtmlEncode(k["Name"].ToString()) + "</h3>");
                sb.Append("<p>" + Ico.File("star") + " " + k["Points"] + " points</p>");
                sb.Append("<p>" + Ico.File("fire") + " " + k["StreakDays"] + " day streak</p>");
                sb.Append("<p>" + Ico.File("medal") + " " + labsPassed + " / 4 labs passed</p>");
                sb.Append("<a class='btn' href='" + ResolveUrl("~/Parent/KidDetail.aspx?id=" + kidId) + "'>See details</a>");
                sb.Append("</div>");
            }
            litKids.Text = sb.ToString();
        }
    }
}
