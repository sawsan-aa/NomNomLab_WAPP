using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Path : Page
    {
        protected Literal litLabs;
        protected Literal litCert;

        protected void Page_Load(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            // certificate banner if all four labs are done
            if (Gamification.AllLabsPassed(kid))
            {
                litCert.Text =
                    "<div class='card center' style='background:#f3e8ff'>" +
                    "🏆 You finished every lab! " +
                    "<a class='btn' href='" + ResolveUrl("~/Kid/Certificate.aspx") + "'>Get my certificate</a>" +
                    "</div>";
            }

            DataTable labs = Db.GetTable(
                "SELECT LabId, Title, Description, ThemeColor, IconName FROM Labs ORDER BY OrderNo");

            StringBuilder sb = new StringBuilder();
            foreach (DataRow lab in labs.Rows)
            {
                int labId = Convert.ToInt32(lab["LabId"]);
                string title = HttpUtility.HtmlEncode(lab["Title"].ToString());
                string desc = HttpUtility.HtmlEncode(lab["Description"].ToString());
                string colour = lab["ThemeColor"].ToString();
                string icon = lab["IconName"].ToString();

                bool unlocked = Gamification.IsLabUnlocked(kid, labId);

                int total = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(*) FROM Sessions WHERE LabId=@l", Db.P("@l", labId)));
                int done = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(DISTINCT p.SessionId) FROM Progress p JOIN Sessions s ON p.SessionId=s.SessionId " +
                    "WHERE p.KidId=@k AND s.LabId=@l AND p.Status='completed'",
                    Db.P("@k", kid), Db.P("@l", labId)));
                bool passed = Gamification.LabAssessmentPassed(kid, labId);

                if (unlocked)
                {
                    sb.Append("<div class='lab' style='background:" + colour + "'>");
                    sb.Append("<div class='ico'>" + icon + "</div>");
                    sb.Append("<h3>" + title + (passed ? " ⭐" : "") + "</h3>");
                    sb.Append("<p>" + desc + "</p>");
                    sb.Append("<p>Sessions done: " + done + " / " + total + "</p>");
                    sb.Append("<a class='btn' href='" + ResolveUrl("~/Kid/Lab.aspx?id=" + labId) + "'>Open lab</a>");
                    sb.Append("</div>");
                }
                else
                {
                    sb.Append("<div class='lab locked'>");
                    sb.Append("<div class='ico'>🔒</div>");
                    sb.Append("<h3>" + title + "</h3>");
                    sb.Append("<p>Finish the lab before this one to unlock it.</p>");
                    sb.Append("</div>");
                }
            }

            litLabs.Text = sb.ToString();
        }
    }
}
