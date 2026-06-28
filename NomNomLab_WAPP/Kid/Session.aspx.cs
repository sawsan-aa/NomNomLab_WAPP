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
        protected HtmlAnchor backLink;
        protected Literal litTitle;
        protected Literal litSummary;
        protected Panel pnlInstruction;
        protected NomNomLab_WAPP.Controls.MiniGame ucGame;
        protected Button btnDone;
        protected Panel pnlCooking;
        protected Literal litRecipe;
        protected Literal litServings;
        protected Repeater rptIngredients;
        protected Repeater rptSteps;
        protected Panel pnlPhoto;
        protected FileUpload fileDish;
        protected Label lblPhotoErr;
        protected Button btnFinish;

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
                "SELECT SessionId, LabId, Title, Summary, Type, AllowsDishPhoto, LockedByAdmin FROM Sessions WHERE SessionId=@s",
                Db.P("@s", sid));
            if (s.Rows.Count == 0)
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            DataRow row = s.Rows[0];
            int labId = Convert.ToInt32(row["LabId"]);

            // safety check - lab must be unlocked for this kid
            if (!Gamification.IsLabUnlocked(kid, labId))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            // admin may have locked this single session
            if (Convert.ToBoolean(row["LockedByAdmin"]))
            {
                Response.Redirect("~/Kid/Lab.aspx?id=" + labId);
                return;
            }

            backLink.HRef = ResolveUrl("~/Kid/Lab.aspx?id=" + labId);
            litTitle.Text = HttpUtility.HtmlEncode(row["Title"].ToString());
            litSummary.Text = HttpUtility.HtmlEncode(row["Summary"].ToString());

            string type = row["Type"].ToString();

            if (type == "instructions")
            {
                pnlInstruction.Visible = true;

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

                // the form lives in the master page; make sure it can carry a file upload
                Page.Form.Enctype = "multipart/form-data";

                DataTable r = Db.GetTable(
                    "SELECT RecipeId, Title, Servings FROM Recipes WHERE SessionId=@s", Db.P("@s", sid));
                if (r.Rows.Count > 0)
                {
                    int recipeId = Convert.ToInt32(r.Rows[0]["RecipeId"]);
                    litRecipe.Text = HttpUtility.HtmlEncode(r.Rows[0]["Title"].ToString());
                    litServings.Text = r.Rows[0]["Servings"].ToString();

                    rptIngredients.DataSource = Db.GetTable(
                        "SELECT Name, Amount, Unit FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
                    rptIngredients.DataBind();
                }

                rptSteps.DataSource = Db.GetTable(
                    "SELECT StepText, IllustrationRef FROM StepVideos WHERE SessionId=@s ORDER BY OrderNo",
                    Db.P("@s", sid));
                rptSteps.DataBind();
            }
        }

        // ---- instruction session finished ----
        protected void btnDone_Click(object sender, EventArgs e)
        {
            Gamification.CompleteSession(Current.UserId, SessionId);
            GoNext();
        }

        // ---- cooking session finished ----
        protected void btnFinish_Click(object sender, EventArgs e)
        {
            int sid = SessionId;
            bool allowsPhoto = Convert.ToBoolean(Db.GetValue(
                "SELECT AllowsDishPhoto FROM Sessions WHERE SessionId=@s", Db.P("@s", sid)));

            if (allowsPhoto)
            {
                if (!fileDish.HasFile)
                {
                    lblPhotoErr.Text = "Please add a photo of your dish before finishing.";
                    return;
                }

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

                Db.Run("INSERT INTO DishSubmissions (KidId, SessionId, PhotoPath, Status) VALUES (@k,@s,@p,'pending')",
                    Db.P("@k", Current.UserId), Db.P("@s", sid), Db.P("@p", "~/Uploads/" + fileName));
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
