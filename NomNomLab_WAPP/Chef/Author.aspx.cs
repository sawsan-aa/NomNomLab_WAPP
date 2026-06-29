using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Chef
{
    public partial class Author : Page
    {
        protected DropDownList ddlLab;
        protected TextBox txtTitle;
        protected TextBox txtSummary;
        protected TextBox txtRecipe;
        protected TextBox txtServings;
        protected DropDownList ddlIcon;
        protected CheckBox chkPhoto;
        protected CheckBox chkVerify;
        protected Button btnCreate;
        protected Label lblDone;
        protected Label lblError;
        protected Literal litExisting;

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";   // for the step videos

            if (!IsPostBack)
            {
                ddlLab.DataSource = Db.GetTable("SELECT LabId, Title FROM Labs ORDER BY OrderNo");
                ddlLab.DataTextField = "Title";
                ddlLab.DataValueField = "LabId";
                ddlLab.DataBind();

                BindExisting();
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // the ingredient + step rows are plain html inputs, so we read them as arrays
            string[] ingName = Request.Form.GetValues("ingName");
            string[] ingAmount = Request.Form.GetValues("ingAmount");
            string[] ingUnit = Request.Form.GetValues("ingUnit");
            string[] stepText = Request.Form.GetValues("stepText");

            if (!HasAny(ingName))
            {
                lblError.Text = "Please add at least one ingredient.";
                BindExisting();
                return;
            }
            if (!HasAny(stepText))
            {
                lblError.Text = "Please add at least one step.";
                BindExisting();
                return;
            }

            int labId = Convert.ToInt32(ddlLab.SelectedValue);
            int nextOrder = Convert.ToInt32(Db.GetValue(
                "SELECT ISNULL(MAX(OrderNo),0)+1 FROM Sessions WHERE LabId=@l", Db.P("@l", labId)));

            int sessionId = Convert.ToInt32(Db.GetValue(
                "INSERT INTO Sessions (LabId, OrderNo, Title, Summary, Type, RequiresParentVerification, AllowsDishPhoto, AuthorChefId, IconName) " +
                "VALUES (@l,@o,@t,@s,'activeCooking',@rv,@ap,@chef,@ic); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@l", labId),
                Db.P("@o", nextOrder),
                Db.P("@t", txtTitle.Text.Trim()),
                Db.P("@s", txtSummary.Text.Trim()),
                Db.P("@rv", chkVerify.Checked),
                Db.P("@ap", chkPhoto.Checked),
                Db.P("@chef", Current.UserId),
                Db.P("@ic", ddlIcon.SelectedValue)));

            int recipeId = Convert.ToInt32(Db.GetValue(
                "INSERT INTO Recipes (SessionId, Title, Servings) VALUES (@s,@t,@v); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@s", sessionId),
                Db.P("@t", txtRecipe.Text.Trim()),
                Db.P("@v", Convert.ToInt32(txtServings.Text))));

            // ingredients (skip blank rows)
            for (int i = 0; i < ingName.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(ingName[i])) continue;
                Db.Run("INSERT INTO RecipeIngredients (RecipeId, Name, Amount, Unit) VALUES (@r,@n,@a,@u)",
                    Db.P("@r", recipeId),
                    Db.P("@n", ingName[i].Trim()),
                    Db.P("@a", Pick(ingAmount, i)),
                    Db.P("@u", Pick(ingUnit, i)));
            }

            // step videos arrive in the same order as the step text rows
            List<HttpPostedFile> vids = new List<HttpPostedFile>();
            for (int i = 0; i < Request.Files.Count; i++)
            {
                if (Request.Files.GetKey(i) == "stepVid") vids.Add(Request.Files[i]);
            }

            int order = 1;
            for (int i = 0; i < stepText.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(stepText[i])) continue;

                string vidUrl = "";
                if (i < vids.Count && vids[i] != null && vids[i].ContentLength > 0)
                {
                    HttpPostedFile f = vids[i];
                    string ext = System.IO.Path.GetExtension(f.FileName).ToLower();
                    if (ext == ".mp4" || ext == ".webm" || ext == ".mov" || ext == ".ogg")
                    {
                        string fn = "stepvid_" + sessionId + "_" + order + "_" + DateTime.Now.Ticks + ext;
                        f.SaveAs(Server.MapPath("~/Uploads/" + fn));
                        vidUrl = "~/Uploads/" + fn;
                    }
                }

                Db.Run("INSERT INTO StepVideos (SessionId, OrderNo, StepText, VideoUrl, IllustrationRef) VALUES (@s,@o,@t,@v,@ic)",
                    Db.P("@s", sessionId),
                    Db.P("@o", order),
                    Db.P("@t", stepText[i].Trim()),
                    Db.P("@v", vidUrl),
                    Db.P("@ic", ddlIcon.SelectedValue));
                order++;
            }

            lblDone.Visible = true;
            BindExisting();
        }

        private static bool HasAny(string[] arr)
        {
            if (arr == null) return false;
            foreach (string s in arr) if (!string.IsNullOrWhiteSpace(s)) return true;
            return false;
        }

        // safely read the i-th value from an array that might be shorter/null
        private static string Pick(string[] arr, int i)
        {
            if (arr == null || i >= arr.Length || arr[i] == null) return "";
            return arr[i].Trim();
        }

        private void BindExisting()
        {
            DataTable dt = Db.GetTable(
                "SELECT s.Title, l.Title AS LabTitle FROM Sessions s JOIN Labs l ON s.LabId=l.LabId " +
                "WHERE s.Type='activeCooking' ORDER BY l.OrderNo, s.OrderNo");

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<div class='session-row'><span style='flex:1'>" +
                    HttpUtility.HtmlEncode(row["Title"].ToString()) + "</span><span class='muted'>" +
                    HttpUtility.HtmlEncode(row["LabTitle"].ToString()) + "</span></div>");
            }
            litExisting.Text = sb.ToString();
        }
    }
}
