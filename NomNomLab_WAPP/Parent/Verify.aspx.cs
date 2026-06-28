using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Parent
{
    public partial class Verify : Page
    {
        protected GridView gvPending;
        protected Label lblDone;
        protected Panel pnlVerify;
        protected HiddenField hidSub;
        protected Image imgDish;
        protected DropDownList ddlRating;
        protected TextBox txtComment;
        protected Button btnApprove;
        protected Label lblErr;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPending();
            }
        }

        private void BindPending()
        {
            gvPending.DataSource = Db.GetTable(
                "SELECT d.SubmissionId, k.Name AS KidName, s.Title AS SessionTitle, d.SubmittedAt " +
                "FROM DishSubmissions d JOIN Users k ON d.KidId = k.UserId " +
                "JOIN Sessions s ON d.SessionId = s.SessionId " +
                "WHERE d.Status='pending' AND k.LinkedParentId=@p ORDER BY d.SubmittedAt",
                Db.P("@p", Current.UserId));
            gvPending.DataBind();
        }

        // a parent may only open a dish that belongs to one of their own kids
        private bool OwnsSubmission(int submissionId)
        {
            int n = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM DishSubmissions d JOIN Users k ON d.KidId = k.UserId " +
                "WHERE d.SubmissionId=@s AND k.LinkedParentId=@p",
                Db.P("@s", submissionId), Db.P("@p", Current.UserId)));
            return n > 0;
        }

        protected void gvPending_SelectedIndexChanged(object sender, EventArgs e)
        {
            int subId = Convert.ToInt32(gvPending.SelectedDataKey.Value);
            if (!OwnsSubmission(subId)) return;

            DataTable d = Db.GetTable("SELECT PhotoPath FROM DishSubmissions WHERE SubmissionId=@s", Db.P("@s", subId));
            if (d.Rows.Count == 0) return;

            hidSub.Value = subId.ToString();
            imgDish.ImageUrl = ResolveUrl(d.Rows[0]["PhotoPath"].ToString());
            pnlVerify.Visible = true;
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int subId = Convert.ToInt32(hidSub.Value);

            // re-check ownership before we change anything (never trust the page)
            if (!OwnsSubmission(subId))
            {
                lblErr.Text = "Sorry, that dish is not yours to verify.";
                return;
            }

            int rating = Convert.ToInt32(ddlRating.SelectedValue);

            Db.Run("UPDATE DishSubmissions SET Status='verified', ParentRating=@r, ParentComment=@c, VerifiedAt=@now " +
                   "WHERE SubmissionId=@s",
                Db.P("@r", rating),
                Db.P("@c", txtComment.Text.Trim() == "" ? (object)DBNull.Value : txtComment.Text.Trim()),
                Db.P("@now", DateTime.Now),
                Db.P("@s", subId));

            // give the kid a little reward for the verified dish
            object kidId = Db.GetValue("SELECT KidId FROM DishSubmissions WHERE SubmissionId=@s", Db.P("@s", subId));
            if (kidId != null)
            {
                Gamification.AddPoints(Convert.ToInt32(kidId), 20);
                Gamification.CheckBadges(Convert.ToInt32(kidId));
            }

            pnlVerify.Visible = false;
            lblDone.Visible = true;
            BindPending();
        }
    }
}
