using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Profile : Page
    {
        protected Literal litAvatar;
        protected Literal litPoints;
        protected Literal litStreak;
        protected DropDownList ddlAvatar;
        protected Button btnAvatar;
        protected Label lblSaved;
        protected Literal litBadges;

        // the only avatars a kid is allowed to pick (icon file names)
        private static readonly string[] AllowedAvatars =
            { "fox", "cat", "dog", "panda", "tiger", "lion", "frog", "penguin", "unicorn",
              "dino", "alien", "robot", "butterfly", "child", "man", "woman" };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            DataTable u = Db.GetTable(
                "SELECT AvatarValue, Points, StreakDays FROM Users WHERE UserId=@id", Db.P("@id", Current.UserId));
            if (u.Rows.Count > 0)
            {
                string avatar = u.Rows[0]["AvatarValue"].ToString();
                litAvatar.Text = Ico.FilePx(avatar, 64);
                litPoints.Text = u.Rows[0]["Points"].ToString();
                litStreak.Text = u.Rows[0]["StreakDays"].ToString();
                if (ddlAvatar.Items.FindByValue(avatar) != null) ddlAvatar.SelectedValue = avatar;
            }

            BuildBadges();
        }

        private void BuildBadges()
        {
            DataTable badges = Db.GetTable("SELECT BadgeId, Title, Description, IconName FROM Badges ORDER BY BadgeId");

            StringBuilder sb = new StringBuilder();
            foreach (DataRow b in badges.Rows)
            {
                int badgeId = Convert.ToInt32(b["BadgeId"]);
                bool has = Gamification.HasBadge(Current.UserId, badgeId);

                sb.Append("<div class='badge-item" + (has ? "" : " locked") + "'>");
                sb.Append("<div class='ico'>" + Ico.FilePx(b["IconName"].ToString(), 40) + "</div>");
                sb.Append("<div><b>" + HttpUtility.HtmlEncode(b["Title"].ToString()) + "</b></div>");
                sb.Append("<div class='muted' style='font-size:12px'>" +
                    HttpUtility.HtmlEncode(b["Description"].ToString()) + "</div>");
                sb.Append("</div>");
            }
            litBadges.Text = sb.ToString();
        }

        protected void btnAvatar_Click(object sender, EventArgs e)
        {
            string picked = ddlAvatar.SelectedValue;

            // make sure it is one of the allowed avatars
            bool ok = false;
            foreach (string a in AllowedAvatars)
            {
                if (a == picked) ok = true;
            }
            if (!ok) return;

            Db.Run("UPDATE Users SET AvatarValue=@a WHERE UserId=@id",
                Db.P("@a", picked), Db.P("@id", Current.UserId));

            lblSaved.Visible = true;
            LoadProfile();
        }
    }
}
