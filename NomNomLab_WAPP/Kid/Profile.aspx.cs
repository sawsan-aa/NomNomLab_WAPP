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
        protected Literal litHero;
        protected Literal litProgress;
        protected Literal litCert;
        protected Literal litBadges;
        protected Literal litAvatars;
        protected HiddenField hidAvatar;
        protected FileUpload fileAvatar;
        protected Button btnDone;
        protected Label lblAvatarErr;

        // the icon avatars a kid can choose from
        private static readonly string[] AvatarChoices =
        {
            "fox", "child", "dino", "cat", "dog", "panda", "unicorn", "frog", "lion", "tiger",
            "woman", "penguin", "robot", "alien", "cook_Male", "woman-cook", "man", "butterfly",
            "bust_in_silhouette", "star"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";   // so a photo can upload
            LoadProfile();
        }

        private void LoadProfile()
        {
            int kid = Current.UserId;

            DataTable u = Db.GetTable(
                "SELECT Name, Age, Points, StreakDays, AvatarType, AvatarValue FROM Users WHERE UserId=@id",
                Db.P("@id", kid));
            if (u.Rows.Count == 0) return;

            DataRow r = u.Rows[0];
            string name = r["Name"].ToString();
            string atype = r["AvatarType"] == DBNull.Value ? "icon" : r["AvatarType"].ToString();
            string aval = r["AvatarValue"] == DBNull.Value ? "fox" : r["AvatarValue"].ToString();
            int points = Convert.ToInt32(r["Points"]);
            int streak = Convert.ToInt32(r["StreakDays"]);
            int badges = Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM UserBadges WHERE UserId=@k", Db.P("@k", kid)));
            string age = r["Age"] == DBNull.Value ? "" : " &bull; age " + r["Age"];

            // ---- hero card ----
            StringBuilder h = new StringBuilder();
            h.Append("<div class='card profile-hero'>");
            h.Append("<div class='avatar-big'>" + Ico.Avatar(atype, aval, 84) + "</div>");
            h.Append("<h2>" + HttpUtility.HtmlEncode(name) + "</h2>");
            h.Append("<p class='muted'>Lab Chef" + age + "</p>");
            h.Append("<button type='button' class='btn grey' onclick='openAvatar()'>" +
                     Ico.File("woman-cook") + " Change avatar</button>");
            h.Append("<div class='hero-stats'>");
            h.Append("<div class='stat'>" + Ico.FilePx("star", 26) + "<b>" + points + "</b><span>XP</span></div>");
            h.Append("<div class='stat'>" + Ico.FilePx("fire", 26) + "<b>" + streak + "</b><span>streak</span></div>");
            h.Append("<div class='stat'>" + Ico.FilePx("medal", 26) + "<b>" + badges + "</b><span>badges</span></div>");
            h.Append("</div></div>");
            litHero.Text = h.ToString();

            // ---- progress ----
            int total = Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM Sessions"));
            int done = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(DISTINCT SessionId) FROM Progress WHERE KidId=@k AND Status='completed'", Db.P("@k", kid)));
            int pct = total > 0 ? done * 100 / total : 0;

            StringBuilder p = new StringBuilder();
            p.Append("<div class='card'>");
            p.Append("<div style='display:flex;justify-content:space-between;align-items:center'>" +
                     "<b>Progress</b><span class='muted'>" + done + "/" + total + " sessions</span></div>");
            p.Append("<div class='pbar'><div class='pbar-fill' style='width:" + pct + "%'></div></div>");
            p.Append("<div class='lab-chips'>");
            DataTable labs = Db.GetTable("SELECT LabId, Title FROM Labs ORDER BY OrderNo");
            foreach (DataRow lab in labs.Rows)
            {
                bool passed = Gamification.LabAssessmentPassed(kid, Convert.ToInt32(lab["LabId"]));
                p.Append("<span class='lab-chip" + (passed ? " done" : "") + "'>" +
                         (passed ? Ico.File("tick") + " " : "") +
                         HttpUtility.HtmlEncode(lab["Title"].ToString()) + "</span>");
            }
            p.Append("</div></div>");
            litProgress.Text = p.ToString();

            // ---- certificate banner ----
            if (Gamification.AllLabsPassed(kid))
            {
                litCert.Text =
                    "<a class='cert-banner' href='" + ResolveUrl("~/Kid/Certificate.aspx") + "'>" +
                    Ico.FilePx("graduation-cap", 30) + " <b>Junior Chef Certificate</b>" +
                    "<div>Tap to claim &amp; celebrate!</div></a>";
            }

            // ---- badge shelf ----
            DataTable bd = Db.GetTable("SELECT BadgeId, Title, IconName FROM Badges ORDER BY BadgeId");
            StringBuilder b = new StringBuilder();
            foreach (DataRow row in bd.Rows)
            {
                bool has = Gamification.HasBadge(kid, Convert.ToInt32(row["BadgeId"]));
                b.Append("<div class='badge-item" + (has ? "" : " locked") + "'>");
                b.Append("<div class='ico'>" + Ico.FilePx(row["IconName"].ToString(), 40) + "</div>");
                b.Append("<div><b>" + HttpUtility.HtmlEncode(row["Title"].ToString()) + "</b></div>");
                b.Append("</div>");
            }
            litBadges.Text = b.ToString();

            // ---- avatar picker grid ----
            StringBuilder av = new StringBuilder();
            foreach (string nm in AvatarChoices)
            {
                bool sel = atype == "icon" && aval == nm;
                av.Append("<div class='avatar-opt" + (sel ? " sel" : "") + "' data-name='" + nm +
                          "' onclick='pickAvatar(this)'>" + Ico.FilePx(nm, 40) + "</div>");
            }
            litAvatars.Text = av.ToString();
            if (atype == "icon" && !IsPostBack) hidAvatar.Value = aval;
        }

        protected void btnDone_Click(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            if (fileAvatar.HasFile)
            {
                string ext = System.IO.Path.GetExtension(fileAvatar.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    lblAvatarErr.Text = "Only jpg or png photos please.";
                    return;
                }
                if (fileAvatar.PostedFile.ContentLength > 4 * 1024 * 1024)
                {
                    lblAvatarErr.Text = "That photo is too big (max 4 MB).";
                    return;
                }
                string fn = "avatar_" + kid + "_" + DateTime.Now.Ticks + ext;
                fileAvatar.SaveAs(Server.MapPath("~/Uploads/" + fn));
                Db.Run("UPDATE Users SET AvatarType='photo', AvatarValue=@v WHERE UserId=@id",
                    Db.P("@v", "~/Uploads/" + fn), Db.P("@id", kid));
            }
            else
            {
                string pick = hidAvatar.Value;
                bool ok = false;
                foreach (string a in AvatarChoices) if (a == pick) ok = true;
                if (ok)
                {
                    Db.Run("UPDATE Users SET AvatarType='icon', AvatarValue=@v WHERE UserId=@id",
                        Db.P("@v", pick), Db.P("@id", kid));
                }
            }

            Response.Redirect(ResolveUrl("~/Kid/Profile.aspx"));
        }
    }
}
