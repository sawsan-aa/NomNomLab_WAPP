using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Session : Page
    {
        // instruction panel
        protected HtmlAnchor backLink;
        protected Literal litTitle;
        protected Literal litSummary;
        protected Panel pnlInstruction;
        protected NomNomLab_WAPP.Controls.MiniGame ucGame;
        protected Button btnDone;

        // cooking panel
        protected Panel pnlCooking;
        protected HtmlAnchor backLink2;
        protected HtmlAnchor printLink;
        protected Repeater rptIngredients;
        protected Repeater rptSteps;
        protected Repeater rptRecipeSteps;
        protected Panel pnlPhoto;
        protected FileUpload fileDish;
        protected Button btnSample;
        protected HiddenField hidUseSample;
        protected Label lblSample;
        protected Label lblPhotoErr;
        protected Button btnFinish;

        // chat with parent
        protected Literal litChat;
        protected TextBox txtChat;
        protected Button btnSend;
        protected FileUpload fileVoice;
        protected Button btnVoice;
        protected string ParentName = "your grown-up";

        // little values the cooking markup reads
        protected string SessionTitle = "";
        protected string RecipeTitle = "";
        protected string LabTitle = "";
        protected string HeroColor = "#3FB6A8";
        protected string SessionIcon = "shallow-pan-of-food";
        protected string ServingsText = "1";
        protected string TimeText = "~15 min";
        protected int StepCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            // we load on every load so the page still shows the recipe if the
            // photo check fails and we come back with an error message.
            LoadSession();
        }

        private int SessionId
        {
            get
            {
                int id;
                int.TryParse(Request.QueryString["id"], out id);
                return id;
            }
        }

        private void LoadSession()
        {
            int kid = Current.UserId;
            int sid = SessionId;

            DataTable s = Db.GetTable(
                "SELECT SessionId, LabId, Title, Summary, Type, AllowsDishPhoto, LockedByAdmin, IconName FROM Sessions WHERE SessionId=@s",
                Db.P("@s", sid));
            if (s.Rows.Count == 0)
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            DataRow row = s.Rows[0];
            int labId = Convert.ToInt32(row["LabId"]);

            // safety check - the kid must be allowed to open this session
            if (!Gamification.CanKidOpenSession(kid, sid))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            string type = row["Type"].ToString();
            SessionTitle = row["Title"].ToString();
            if (row["IconName"] != DBNull.Value && row["IconName"].ToString() != "")
                SessionIcon = row["IconName"].ToString();

            if (type == "instructions")
            {
                pnlInstruction.Visible = true;
                backLink.HRef = ResolveUrl("~/Kid/Lab.aspx?id=" + labId);
                litTitle.Text = HttpUtility.HtmlEncode(SessionTitle);
                litSummary.Text = HttpUtility.HtmlEncode(row["Summary"].ToString());

                DataTable g = Db.GetTable(
                    "SELECT Kind, Prompt, DataJson FROM Interactions WHERE SessionId=@s", Db.P("@s", sid));
                if (g.Rows.Count > 0)
                {
                    ucGame.Kind = g.Rows[0]["Kind"].ToString();
                    ucGame.Prompt = g.Rows[0]["Prompt"].ToString();
                    ucGame.DataJson = g.Rows[0]["DataJson"].ToString();
                }
            }
            else
            {
                pnlCooking.Visible = true;
                pnlPhoto.Visible = Convert.ToBoolean(row["AllowsDishPhoto"]);
                Page.Form.Enctype = "multipart/form-data";   // so the photo can upload

                backLink2.HRef = ResolveUrl("~/Kid/Lab.aspx?id=" + labId);

                // lab name + colour for the hero banner
                DataTable lab = Db.GetTable("SELECT Title, ThemeColor FROM Labs WHERE LabId=@l", Db.P("@l", labId));
                if (lab.Rows.Count > 0)
                {
                    LabTitle = lab.Rows[0]["Title"].ToString();
                    if (lab.Rows[0]["ThemeColor"] != DBNull.Value && lab.Rows[0]["ThemeColor"].ToString() != "")
                        HeroColor = lab.Rows[0]["ThemeColor"].ToString();
                }

                // recipe + ingredients
                DataTable r = Db.GetTable(
                    "SELECT RecipeId, Title, Servings FROM Recipes WHERE SessionId=@s", Db.P("@s", sid));
                if (r.Rows.Count > 0)
                {
                    int recipeId = Convert.ToInt32(r.Rows[0]["RecipeId"]);
                    RecipeTitle = r.Rows[0]["Title"].ToString();
                    ServingsText = r.Rows[0]["Servings"].ToString();
                    printLink.HRef = ResolveUrl("~/Kid/PrintRecipe.aspx?id=" + recipeId);

                    rptIngredients.DataSource = Db.GetTable(
                        "SELECT Name, Amount, Unit FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
                    rptIngredients.DataBind();
                }
                else
                {
                    RecipeTitle = SessionTitle;
                }

                // steps (shown both as the watch-and-cook cards and the recipe steps)
                DataTable steps = Db.GetTable(
                    "SELECT StepText, IllustrationRef, VideoUrl FROM StepVideos WHERE SessionId=@s ORDER BY OrderNo",
                    Db.P("@s", sid));
                StepCount = steps.Rows.Count;
                TimeText = "~" + (5 + StepCount * 2) + " min";

                rptSteps.DataSource = steps;
                rptSteps.DataBind();
                rptRecipeSteps.DataSource = steps;
                rptRecipeSteps.DataBind();

                // who the kid is chatting with (their linked parent)
                object pid = Db.GetValue("SELECT LinkedParentId FROM Users WHERE UserId=@k", Db.P("@k", kid));
                if (pid != null && pid != DBNull.Value)
                {
                    object pname = Db.GetValue("SELECT Name FROM Users WHERE UserId=@p", Db.P("@p", pid));
                    if (pname != null) ParentName = pname.ToString();
                }
                BindChat();
            }
        }

        private void BindChat()
        {
            litChat.Text = Chat.Render(Current.UserId, Current.Name, ParentName);
        }

        // a step shows its real video if the chef uploaded one, else a play picture
        protected string StepMedia(object videoUrl, object illus)
        {
            string vid = videoUrl == null ? "" : videoUrl.ToString();
            if (!string.IsNullOrEmpty(vid))
            {
                return "<video class='step-video' controls src='" + ResolveUrl(vid) + "'></video>";
            }
            string icon = illus == null ? "shallow-pan-of-food" : illus.ToString();
            return "<span class='play-stack'>" + Ico.FilePx(icon, 64) + "<span class='play-btn'></span></span>";
        }

        // a quick-message chip: send it and add the matching parent auto-reply
        protected void Chip_Command(object sender, CommandEventArgs e)
        {
            string code = e.CommandArgument.ToString();
            string q = "", reply = "";
            if (code == "burn") { q = "It's burning!"; reply = "Oh no! Turn the heat down and call me right away."; }
            else if (code == "salt") { q = "Too salty"; reply = "Add a little water or more food to balance it out."; }
            else if (code == "set") { q = "It's not setting"; reply = "Pop it in the fridge a bit longer, it will set."; }
            else if (code == "swap") { q = "Can I swap an ingredient?"; reply = "Sure! Use something similar we have at home."; }
            else if (code == "ml") { q = "How much is 250 ml?"; reply = "About one cup, sweetie."; }

            if (q != "")
            {
                Chat.Send(Current.UserId, "kid", q);
                Chat.Send(Current.UserId, "parent", reply);
            }
            BindChat();
        }

        // kid typed their own message - no auto-reply, the real parent answers this one
        protected void btnSend_Click(object sender, EventArgs e)
        {
            string msg = txtChat.Text.Trim();
            if (msg != "")
            {
                Chat.Send(Current.UserId, "kid", msg);
                txtChat.Text = "";
            }
            BindChat();
        }

        // kid recorded a voice message
        protected void btnVoice_Click(object sender, EventArgs e)
        {
            if (fileVoice.HasFile)
            {
                string ext = System.IO.Path.GetExtension(fileVoice.FileName).ToLower();
                if (ext == "") ext = ".webm";
                if (ext == ".webm" || ext == ".ogg" || ext == ".mp4" || ext == ".m4a" || ext == ".wav")
                {
                    string fn = "voice_" + Current.UserId + "_" + DateTime.Now.Ticks + ext;
                    fileVoice.SaveAs(Server.MapPath("~/Uploads/" + fn));
                    Chat.SendVoice(Current.UserId, "kid", "~/Uploads/" + fn);
                }
            }
            BindChat();
        }

        // ---- instruction session finished ----
        protected void btnDone_Click(object sender, EventArgs e)
        {
            Gamification.CompleteSession(Current.UserId, SessionId);
            GoNext();
        }

        // ---- "use a sample dish" instead of a real photo ----
        protected void btnSample_Click(object sender, EventArgs e)
        {
            hidUseSample.Value = "1";
            lblSample.Visible = true;
        }

        // ---- cooking session finished ----
        protected void btnFinish_Click(object sender, EventArgs e)
        {
            int sid = SessionId;
            bool allowsPhoto = Convert.ToBoolean(Db.GetValue(
                "SELECT AllowsDishPhoto FROM Sessions WHERE SessionId=@s", Db.P("@s", sid)));

            if (allowsPhoto)
            {
                string photoPath = null;

                if (fileDish.HasFile)
                {
                    string ext = System.IO.Path.GetExtension(fileDish.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                    {
                        lblPhotoErr.Text = "Only jpg or png photos please.";
                        return;
                    }
                    if (fileDish.PostedFile.ContentLength > 4 * 1024 * 1024)
                    {
                        lblPhotoErr.Text = "That photo is too big (max 4 MB).";
                        return;
                    }

                    // make our own safe file name, don't trust the kid's file name
                    string fileName = "dish_" + Current.UserId + "_" + sid + "_" + DateTime.Now.Ticks + ext;
                    fileDish.SaveAs(Server.MapPath("~/Uploads/" + fileName));
                    photoPath = "~/Uploads/" + fileName;
                }
                else if (hidUseSample.Value == "1")
                {
                    // use the session's food icon as a stand-in picture
                    object icon = Db.GetValue("SELECT IconName FROM Sessions WHERE SessionId=@s", Db.P("@s", sid));
                    string ic = (icon == null || icon == DBNull.Value) ? "shallow-pan-of-food" : icon.ToString();
                    photoPath = "~/Icons/" + ic + ".ico";
                }
                else
                {
                    lblPhotoErr.Text = "Please add a photo, or tap 'Use sample dish'.";
                    return;
                }

                Db.Run("INSERT INTO DishSubmissions (KidId, SessionId, PhotoPath, Status) VALUES (@k,@s,@p,'pending')",
                    Db.P("@k", Current.UserId), Db.P("@s", sid), Db.P("@p", photoPath));
            }

            Gamification.CompleteSession(Current.UserId, sid);
            GoNext();
        }

        // after a session, go to its quiz if it has one, otherwise back to the lab
        private void GoNext()
        {
            int sid = SessionId;
            object quiz = Db.GetValue("SELECT QuizId FROM Quizzes WHERE SessionId=@s", Db.P("@s", sid));
            if (quiz != null)
            {
                Response.Redirect("~/Kid/Quiz.aspx?quiz=" + Convert.ToInt32(quiz));
            }
            else
            {
                object labId = Db.GetValue("SELECT LabId FROM Sessions WHERE SessionId=@s", Db.P("@s", sid));
                Response.Redirect("~/Kid/Lab.aspx?id=" + Convert.ToInt32(labId));
            }
        }
    }
}
