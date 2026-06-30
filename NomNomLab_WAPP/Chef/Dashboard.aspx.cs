using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.Chef
{
    public partial class Dashboard : Page
    {
        public void Page_Load(object sender, EventArgs e)
        {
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
                pnlEmpty.Visible = true;
                return;
            }

            rptQueue.DataSource = dt;
            rptQueue.DataBind();
            lnkReviews.Visible = true;
        }
    }
}
