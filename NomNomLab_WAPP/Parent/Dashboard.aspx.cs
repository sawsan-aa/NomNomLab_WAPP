using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.Parent
{
    public partial class Dashboard : Page
    {
        public void Page_Load(object sender, EventArgs e)
        {
            int parentId = Current.UserId;

            int pending = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM DishSubmissions d JOIN Users k ON d.KidId=k.UserId " +
                "WHERE d.Status='pending' AND k.LinkedParentId=@p", Db.P("@p", parentId)));
            if (pending > 0)
            {
                pnlPending.Visible = true;
                lblPending.Text = pending.ToString();
            }

            DataTable kids = Db.GetTable(
                "SELECT UserId, Name, Points, StreakDays, AvatarValue FROM Users WHERE LinkedParentId=@p AND Role='kid' ORDER BY Name",
                Db.P("@p", parentId));

            if (kids.Rows.Count == 0)
            {
                lblNoKids.Visible = true;
                return;
            }

            kids.Columns.Add("LabsPassed", typeof(int));
            foreach (DataRow k in kids.Rows)
            {
                int kidId = Convert.ToInt32(k["UserId"]);
                k["LabsPassed"] = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(*) FROM Progress p JOIN Quizzes q ON p.QuizId=q.QuizId " +
                    "WHERE p.KidId=@k AND q.IsLabAssessment=1 AND p.Status='passed'", Db.P("@k", kidId)));
            }

            rptKids.DataSource = kids;
            rptKids.DataBind();
        }
    }
}
