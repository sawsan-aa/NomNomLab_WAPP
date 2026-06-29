using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Admin
{
    public partial class Dashboard : Page
    {
        protected Literal litOverview;
        protected Literal litFamily;

        protected void Page_Load(object sender, EventArgs e)
        {
            // --- overview ---
            int users = Count("SELECT COUNT(*) FROM Users");
            int sessions = Count("SELECT COUNT(*) FROM Sessions");
            int recipes = Count("SELECT COUNT(*) FROM Recipes");
            int subs = Count("SELECT COUNT(*) FROM DishSubmissions");
            int pending = Count("SELECT COUNT(*) FROM DishSubmissions WHERE Status='pending'");
            int messages = Count("SELECT COUNT(*) FROM Messages");

            litOverview.Text =
                Card("bust_in_silhouette", users, "Users") +
                Card("open-book", sessions, "Sessions") +
                Card("shallow-pan-of-food", recipes, "Recipes") +
                Card("Gallery", subs, "Dish submissions") +
                Card("timer-clock", pending, "Pending dishes") +
                Card("envelope", messages, "Messages");

            // --- children & parents ---
            int kids = Count("SELECT COUNT(*) FROM Users WHERE Role='kid'");
            int parents = Count("SELECT COUNT(*) FROM Users WHERE Role='parent'");
            int chefs = Count("SELECT COUNT(*) FROM Users WHERE Role='chef'");
            int admins = Count("SELECT COUNT(*) FROM Users WHERE Role='admin'");
            int linkedKids = Count("SELECT COUNT(*) FROM Users WHERE Role='kid' AND LinkedParentId IS NOT NULL");
            int unlinkedKids = kids - linkedKids;
            int avgPoints = Count("SELECT ISNULL(AVG(Points),0) FROM Users WHERE Role='kid'");

            litFamily.Text =
                Card("child", kids, "Children") +
                Card("woman", parents, "Parents") +
                Card("tick", linkedKids, "Kids with a parent") +
                Card("lock", unlinkedKids, "Kids with no parent") +
                Card("star", avgPoints, "Avg kid points") +
                Card("cook_Male", chefs, "Chefs") +
                Card("bar-chart", admins, "Admins");
        }

        private int Count(string sql)
        {
            object o = Db.GetValue(sql);
            return o == null ? 0 : Convert.ToInt32(o);
        }

        private string Card(string icon, int value, string label)
        {
            return "<div class='card stat-card'>" +
                   "<div>" + Ico.FilePx(icon, 34) + "</div>" +
                   "<h3>" + value + "</h3>" +
                   "<p class='muted'>" + label + "</p></div>";
        }
    }
}
