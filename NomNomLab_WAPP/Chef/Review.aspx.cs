using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Chef
{
    public partial class Review : Page
    {

        public void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDishes();
            }
        }

        private void BindDishes()
        {
            gvDishes.DataSource = Db.GetTable(
                "SELECT d.SubmissionId, k.Name AS KidName, s.Title AS SessionTitle, d.ParentRating, d.ChefFeedback " +
                "FROM DishSubmissions d JOIN Users k ON d.KidId=k.UserId JOIN Sessions s ON d.SessionId=s.SessionId " +
                "WHERE d.Status='verified' ORDER BY d.VerifiedAt DESC");
            gvDishes.DataBind();
        }

        public void gvDishes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int subId = Convert.ToInt32(gvDishes.SelectedDataKey.Value);
            DataTable d = Db.GetTable("SELECT PhotoPath, ChefFeedback FROM DishSubmissions WHERE SubmissionId=@s",
                Db.P("@s", subId));
            if (d.Rows.Count == 0) return;

            hidSub.Value = subId.ToString();
            imgDish.ImageUrl = ResolveUrl(d.Rows[0]["PhotoPath"].ToString());
            txtFeedback.Text = d.Rows[0]["ChefFeedback"] == DBNull.Value ? "" : d.Rows[0]["ChefFeedback"].ToString();
            pnlReview.Visible = true;
        }

        public void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Db.Run("UPDATE DishSubmissions SET ChefFeedback=@f WHERE SubmissionId=@s",
                Db.P("@f", txtFeedback.Text.Trim()),
                Db.P("@s", Convert.ToInt32(hidSub.Value)));

            pnlReview.Visible = false;
            lblDone.Visible = true;
            BindDishes();
        }
    }
}
