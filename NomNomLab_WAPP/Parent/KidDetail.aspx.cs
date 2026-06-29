using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Parent
{
    public partial class KidDetail : Page
    {
        protected Literal litName;
        protected Literal litPoints;
        protected Literal litStreak;
        protected Literal litBadges;
        protected Literal litDishes;
        protected Literal litChatWho;
        protected Literal litChat;
        protected TextBox txtChat;
        protected Button btnSend;
        protected FileUpload fileVoice;
        protected Button btnVoice;

        private int _kidId;
        private string _kidName = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";   // for the voice messages
            int parentId = Current.UserId;

            int kidId;
            if (!int.TryParse(Request.QueryString["id"], out kidId))
            {
                Response.Redirect("~/Parent/Dashboard.aspx");
                return;
            }

            // ownership check - this kid must really belong to this parent
            DataTable kid = Db.GetTable(
                "SELECT Name, Points, StreakDays FROM Users WHERE UserId=@k AND LinkedParentId=@p AND Role='kid'",
                Db.P("@k", kidId), Db.P("@p", parentId));
            if (kid.Rows.Count == 0)
            {
                Response.Redirect("~/Parent/Dashboard.aspx");
                return;
            }

            _kidId = kidId;
            _kidName = kid.Rows[0]["Name"].ToString();
            litName.Text = HttpUtility.HtmlEncode(_kidName);
            litChatWho.Text = HttpUtility.HtmlEncode(_kidName);
            litPoints.Text = kid.Rows[0]["Points"].ToString();
            litStreak.Text = kid.Rows[0]["StreakDays"].ToString();

            // badges
            DataTable badges = Db.GetTable(
                "SELECT b.Title, b.IconName FROM UserBadges ub JOIN Badges b ON ub.BadgeId=b.BadgeId WHERE ub.UserId=@k",
                Db.P("@k", kidId));
            if (badges.Rows.Count == 0)
            {
                litBadges.Text = "<p class='muted'>No badges yet.</p>";
            }
            else
            {
                StringBuilder bs = new StringBuilder();
                foreach (DataRow b in badges.Rows)
                {
                    bs.Append("<div class='badge-item'><div class='ico'>" + Ico.FilePx(b["IconName"].ToString(), 36) + "</div><div>" +
                        HttpUtility.HtmlEncode(b["Title"].ToString()) + "</div></div>");
                }
                litBadges.Text = bs.ToString();
            }

            // dishes
            DataTable dishes = Db.GetTable(
                "SELECT s.Title, d.Status, d.ParentRating FROM DishSubmissions d JOIN Sessions s ON d.SessionId=s.SessionId " +
                "WHERE d.KidId=@k ORDER BY d.SubmittedAt DESC", Db.P("@k", kidId));
            if (dishes.Rows.Count == 0)
            {
                litDishes.Text = "<p class='muted'>No dishes submitted yet.</p>";
            }
            else
            {
                StringBuilder ds = new StringBuilder();
                foreach (DataRow d in dishes.Rows)
                {
                    ds.Append("<div class='session-row'><span style='flex:1'>" +
                        HttpUtility.HtmlEncode(d["Title"].ToString()) + "</span><span>" +
                        (d["Status"].ToString() == "verified" ? Ico.File("tick") + " verified" : Ico.File("timer-clock") + " pending") + "</span></div>");
                }
                litDishes.Text = ds.ToString();
            }

            BindChat();
        }

        private void BindChat()
        {
            litChat.Text = Chat.Render(_kidId, _kidName, Current.Name);
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            // Page_Load already checked this kid belongs to this parent, so _kidId is safe
            string msg = txtChat.Text.Trim();
            if (msg != "" && _kidId > 0)
            {
                Chat.Send(_kidId, "parent", msg);
                txtChat.Text = "";
            }
            BindChat();
        }

        protected void btnVoice_Click(object sender, EventArgs e)
        {
            if (_kidId > 0 && fileVoice.HasFile)
            {
                string ext = System.IO.Path.GetExtension(fileVoice.FileName).ToLower();
                if (ext == "") ext = ".webm";
                if (ext == ".webm" || ext == ".ogg" || ext == ".mp4" || ext == ".m4a" || ext == ".wav")
                {
                    string fn = "voice_p" + Current.UserId + "_" + DateTime.Now.Ticks + ext;
                    fileVoice.SaveAs(Server.MapPath("~/Uploads/" + fn));
                    Chat.SendVoice(_kidId, "parent", "~/Uploads/" + fn);
                }
            }
            BindChat();
        }
    }
}
