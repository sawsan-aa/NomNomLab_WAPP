using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace NomNomLab_WAPP.Kid
{
    public partial class Profile : Page
    {

        // the icon avatars a kid can choose from
        private static readonly string[] AvatarChoices =
        {
            "fox", "child", "dino", "cat", "dog", "panda", "unicorn", "frog", "lion", "tiger",
            "woman", "penguin", "robot", "alien", "cook_Male", "woman-cook", "man", "butterfly",
            "bust_in_silhouette", "star"
        };

        public void Page_Load(object sender, EventArgs e)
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

            // ---- hero card ----
            if (atype == "photo")
            {
                imgAvatar.ImageUrl = ResolveUrl(aval);
                imgAvatar.CssClass = "avatar-photo";
            }
            else
            {
                imgAvatar.ImageUrl = ResolveUrl("~/Icons/" + aval + ".ico");
                imgAvatar.CssClass = "avatar-icon";
            }
            lblName.Text = HttpUtility.HtmlEncode(name);
            lblAge.Text = r["Age"] == DBNull.Value ? "" : " &bull; age " + r["Age"];
            lblXp.Text = points.ToString();
            lblStreak.Text = streak.ToString();
            lblBadges.Text = badges.ToString();

            // ---- progress ----
            int total = Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM Sessions"));
            int done = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(DISTINCT SessionId) FROM Progress WHERE KidId=@k AND Status='completed'", Db.P("@k", kid)));
            int pct = total > 0 ? done * 100 / total : 0;
            progFill.Style["width"] = pct + "%";
            lblSessCount.Text = done + "/" + total + " sessions";

            DataTable labs = Db.GetTable("SELECT LabId, Title FROM Labs ORDER BY OrderNo");
            labs.Columns.Add("Done", typeof(bool));
            foreach (DataRow lab in labs.Rows)
                lab["Done"] = Gamification.LabAssessmentPassed(kid, Convert.ToInt32(lab["LabId"]));
            rptLabChips.DataSource = labs;
            rptLabChips.DataBind();

            // ---- certificate banner ----
            lnkCert.Visible = Gamification.AllLabsPassed(kid);

            // ---- badge shelf ----
            DataTable bd = Db.GetTable("SELECT BadgeId, Title, IconName FROM Badges ORDER BY BadgeId");
            bd.Columns.Add("Has", typeof(bool));
            foreach (DataRow row in bd.Rows)
                row["Has"] = Gamification.HasBadge(kid, Convert.ToInt32(row["BadgeId"]));
            rptBadges.DataSource = bd;
            rptBadges.DataBind();

            // ---- avatar picker grid ----
            DataTable avs = new DataTable();
            avs.Columns.Add("Name", typeof(string));
            avs.Columns.Add("Sel", typeof(bool));
            foreach (string nm in AvatarChoices)
            {
                DataRow ar = avs.NewRow();
                ar["Name"] = nm;
                ar["Sel"] = atype == "icon" && aval == nm;
                avs.Rows.Add(ar);
            }
            rptAvatars.DataSource = avs;
            rptAvatars.DataBind();

            if (atype == "icon" && !IsPostBack) hidAvatar.Value = aval;
        }

        public void btnDone_Click(object sender, EventArgs e)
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
