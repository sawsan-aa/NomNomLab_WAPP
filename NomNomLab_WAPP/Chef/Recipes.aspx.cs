using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Chef
{
    public partial class Recipes : Page
    {
        protected DropDownList ddlLab;
        protected TextBox txtTitle;
        protected TextBox txtSummary;
        protected TextBox txtRecipe;
        protected TextBox txtServings;
        protected CheckBox chkPhoto;
        protected CheckBox chkVerify;
        protected HiddenField hidIcon;
        protected HiddenField hidEditId;
        protected Literal litMode;
        protected Literal litIng;
        protected Literal litSteps;
        protected Literal litIcons;
        protected GridView gvRecipes;
        protected Button btnSave;
        protected Button btnNew;
        protected Label lblDone;
        protected Label lblError;

        protected string CurrentIcon = "shallow-pan-of-food";

        private static readonly string[] IconChoices =
        {
            "shallow-pan-of-food", "green-salad", "sandwich", "pizza", "burger", "pasta",
            "curry-rice", "pot-of-food", "yogurt", "pancakes", "cookie", "cupcake",
            "chocolate-bar", "cup-with-straw"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Form.Enctype = "multipart/form-data";   // for the step videos

            if (!IsPostBack)
            {
                ddlLab.DataSource = Db.GetTable("SELECT LabId, Title FROM Labs ORDER BY OrderNo");
                ddlLab.DataTextField = "Title";
                ddlLab.DataValueField = "LabId";
                ddlLab.DataBind();

                BindRecipes();

                int editId;
                int.TryParse(Request.QueryString["edit"], out editId);
                if (editId > 0)
                {
                    LoadForEdit(editId);
                }
                else
                {
                    hidIcon.Value = CurrentIcon;
                    litMode.Text = "New recipe";
                    litIng.Text = IngRow("", "", "");
                    litSteps.Text = StepRow("", "");
                }

                if (Request.QueryString["saved"] == "1") lblDone.Visible = true;
            }
            else
            {
                // postback: keep the rows the chef typed (plain inputs aren't view-stated)
                CurrentIcon = string.IsNullOrEmpty(hidIcon.Value) ? "shallow-pan-of-food" : hidIcon.Value;
                BuildRowsFromForm();
            }

            BuildIconGrid();
        }

        // ---------- existing recipes list ----------
        private void BindRecipes()
        {
            gvRecipes.DataSource = Db.GetTable(
                "SELECT s.SessionId, s.Title, l.Title AS LabTitle FROM Sessions s JOIN Labs l ON s.LabId=l.LabId " +
                "WHERE s.Type='activeCooking' ORDER BY l.OrderNo, s.OrderNo");
            gvRecipes.DataBind();
        }

        protected void gvRecipes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Del")
            {
                int sid = Convert.ToInt32(e.CommandArgument);
                Db.Run("DELETE FROM StepVideos WHERE SessionId=@s", Db.P("@s", sid));
                Db.Run("DELETE FROM RecipeIngredients WHERE RecipeId IN (SELECT RecipeId FROM Recipes WHERE SessionId=@s)", Db.P("@s", sid));
                Db.Run("DELETE FROM Recipes WHERE SessionId=@s", Db.P("@s", sid));
                Db.Run("DELETE FROM Sessions WHERE SessionId=@s", Db.P("@s", sid));
                Response.Redirect("~/Chef/Recipes.aspx");
            }
        }

        // ---------- load a recipe into the form for editing ----------
        private void LoadForEdit(int sessionId)
        {
            DataTable s = Db.GetTable(
                "SELECT Title, Summary, LabId, AllowsDishPhoto, RequiresParentVerification, IconName FROM Sessions WHERE SessionId=@s",
                Db.P("@s", sessionId));
            if (s.Rows.Count == 0) { Response.Redirect("~/Chef/Recipes.aspx"); return; }

            DataRow row = s.Rows[0];
            txtTitle.Text = row["Title"].ToString();
            txtSummary.Text = row["Summary"].ToString();
            chkPhoto.Checked = Convert.ToBoolean(row["AllowsDishPhoto"]);
            chkVerify.Checked = Convert.ToBoolean(row["RequiresParentVerification"]);
            if (ddlLab.Items.FindByValue(row["LabId"].ToString()) != null)
                ddlLab.SelectedValue = row["LabId"].ToString();
            CurrentIcon = row["IconName"] == DBNull.Value ? "shallow-pan-of-food" : row["IconName"].ToString();
            hidIcon.Value = CurrentIcon;
            hidEditId.Value = sessionId.ToString();
            litMode.Text = "Editing: " + HttpUtility.HtmlEncode(row["Title"].ToString());

            // ingredients
            StringBuilder ings = new StringBuilder();
            DataTable r = Db.GetTable("SELECT RecipeId, Title, Servings FROM Recipes WHERE SessionId=@s", Db.P("@s", sessionId));
            if (r.Rows.Count > 0)
            {
                int recipeId = Convert.ToInt32(r.Rows[0]["RecipeId"]);
                txtRecipe.Text = r.Rows[0]["Title"].ToString();
                txtServings.Text = r.Rows[0]["Servings"].ToString();
                DataTable ing = Db.GetTable("SELECT Name, Amount, Unit FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
                foreach (DataRow i in ing.Rows)
                    ings.Append(IngRow(i["Name"].ToString(), i["Amount"].ToString(), i["Unit"].ToString()));
            }
            if (ings.Length == 0) ings.Append(IngRow("", "", ""));
            litIng.Text = ings.ToString();

            // steps (carry the existing video so it isn't lost on save)
            StringBuilder st = new StringBuilder();
            DataTable steps = Db.GetTable("SELECT StepText, VideoUrl FROM StepVideos WHERE SessionId=@s ORDER BY OrderNo", Db.P("@s", sessionId));
            foreach (DataRow d in steps.Rows)
                st.Append(StepRow(d["StepText"].ToString(), d["VideoUrl"] == DBNull.Value ? "" : d["VideoUrl"].ToString()));
            if (st.Length == 0) st.Append(StepRow("", ""));
            litSteps.Text = st.ToString();
        }

        // ---------- rebuild the rows from what was posted ----------
        private void BuildRowsFromForm()
        {
            string[] ingN = Request.Form.GetValues("ingName");
            string[] ingA = Request.Form.GetValues("ingAmount");
            string[] ingU = Request.Form.GetValues("ingUnit");
            StringBuilder ings = new StringBuilder();
            if (ingN != null)
                for (int i = 0; i < ingN.Length; i++)
                    ings.Append(IngRow(ingN[i], Pick(ingA, i), Pick(ingU, i)));
            if (ings.Length == 0) ings.Append(IngRow("", "", ""));
            litIng.Text = ings.ToString();

            string[] stT = Request.Form.GetValues("stepText");
            string[] stOld = Request.Form.GetValues("stepOldVid");
            StringBuilder st = new StringBuilder();
            if (stT != null)
                for (int i = 0; i < stT.Length; i++)
                    st.Append(StepRow(stT[i], Pick(stOld, i)));
            if (st.Length == 0) st.Append(StepRow("", ""));
            litSteps.Text = st.ToString();

            litMode.Text = string.IsNullOrEmpty(hidEditId.Value) ? "New recipe" : "Editing recipe";
        }

        private void BuildIconGrid()
        {
            StringBuilder sb = new StringBuilder();
            foreach (string nm in IconChoices)
            {
                bool sel = nm == CurrentIcon;
                sb.Append("<div class='avatar-opt" + (sel ? " sel" : "") + "' data-name='" + nm +
                          "' onclick='pickIcon(this)'>" + Ico.FilePx(nm, 40) + "</div>");
            }
            litIcons.Text = sb.ToString();
        }

        // ---------- save (insert new or update existing) ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string[] ingName = Request.Form.GetValues("ingName");
            string[] ingAmount = Request.Form.GetValues("ingAmount");
            string[] ingUnit = Request.Form.GetValues("ingUnit");
            string[] stepText = Request.Form.GetValues("stepText");
            string[] stepOld = Request.Form.GetValues("stepOldVid");

            if (!HasAny(ingName)) { lblError.Text = "Please add at least one ingredient."; return; }
            if (!HasAny(stepText)) { lblError.Text = "Please add at least one step."; return; }

            string icon = "shallow-pan-of-food";
            foreach (string a in IconChoices) if (a == hidIcon.Value) icon = hidIcon.Value;

            int labId = Convert.ToInt32(ddlLab.SelectedValue);
            int editId;
            int.TryParse(hidEditId.Value, out editId);

            int sessionId;
            int recipeId;

            if (editId <= 0)
            {
                // new
                int nextOrder = Convert.ToInt32(Db.GetValue(
                    "SELECT ISNULL(MAX(OrderNo),0)+1 FROM Sessions WHERE LabId=@l", Db.P("@l", labId)));
                sessionId = Convert.ToInt32(Db.GetValue(
                    "INSERT INTO Sessions (LabId, OrderNo, Title, Summary, Type, RequiresParentVerification, AllowsDishPhoto, AuthorChefId, IconName) " +
                    "VALUES (@l,@o,@t,@s,'activeCooking',@rv,@ap,@chef,@ic); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@l", labId), Db.P("@o", nextOrder), Db.P("@t", txtTitle.Text.Trim()),
                    Db.P("@s", txtSummary.Text.Trim()), Db.P("@rv", chkVerify.Checked),
                    Db.P("@ap", chkPhoto.Checked), Db.P("@chef", Current.UserId), Db.P("@ic", icon)));
                recipeId = Convert.ToInt32(Db.GetValue(
                    "INSERT INTO Recipes (SessionId, Title, Servings) VALUES (@s,@t,@v); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@s", sessionId), Db.P("@t", txtRecipe.Text.Trim()), Db.P("@v", Convert.ToInt32(txtServings.Text))));
            }
            else
            {
                // edit existing
                sessionId = editId;
                Db.Run("UPDATE Sessions SET LabId=@l, Title=@t, Summary=@s, RequiresParentVerification=@rv, AllowsDishPhoto=@ap, IconName=@ic WHERE SessionId=@id",
                    Db.P("@l", labId), Db.P("@t", txtTitle.Text.Trim()), Db.P("@s", txtSummary.Text.Trim()),
                    Db.P("@rv", chkVerify.Checked), Db.P("@ap", chkPhoto.Checked), Db.P("@ic", icon), Db.P("@id", sessionId));

                object rid = Db.GetValue("SELECT RecipeId FROM Recipes WHERE SessionId=@s", Db.P("@s", sessionId));
                if (rid == null)
                {
                    recipeId = Convert.ToInt32(Db.GetValue(
                        "INSERT INTO Recipes (SessionId, Title, Servings) VALUES (@s,@t,@v); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        Db.P("@s", sessionId), Db.P("@t", txtRecipe.Text.Trim()), Db.P("@v", Convert.ToInt32(txtServings.Text))));
                }
                else
                {
                    recipeId = Convert.ToInt32(rid);
                    Db.Run("UPDATE Recipes SET Title=@t, Servings=@v WHERE RecipeId=@r",
                        Db.P("@t", txtRecipe.Text.Trim()), Db.P("@v", Convert.ToInt32(txtServings.Text)), Db.P("@r", recipeId));
                }

                // wipe old ingredients + steps, we re-add them below
                Db.Run("DELETE FROM RecipeIngredients WHERE RecipeId=@r", Db.P("@r", recipeId));
                Db.Run("DELETE FROM StepVideos WHERE SessionId=@s", Db.P("@s", sessionId));
            }

            // ingredients
            for (int i = 0; i < ingName.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(ingName[i])) continue;
                Db.Run("INSERT INTO RecipeIngredients (RecipeId, Name, Amount, Unit) VALUES (@r,@n,@a,@u)",
                    Db.P("@r", recipeId), Db.P("@n", ingName[i].Trim()),
                    Db.P("@a", Pick(ingAmount, i)), Db.P("@u", Pick(ingUnit, i)));
            }

            // step videos arrive in the same order as the step rows
            List<HttpPostedFile> vids = new List<HttpPostedFile>();
            for (int i = 0; i < Request.Files.Count; i++)
                if (Request.Files.GetKey(i) == "stepVid") vids.Add(Request.Files[i]);

            int order = 1;
            for (int i = 0; i < stepText.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(stepText[i])) continue;

                string vidUrl = Pick(stepOld, i);   // keep the old video unless a new one is picked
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
                    Db.P("@s", sessionId), Db.P("@o", order), Db.P("@t", stepText[i].Trim()),
                    Db.P("@v", vidUrl), Db.P("@ic", icon));
                order++;
            }

            Response.Redirect("~/Chef/Recipes.aspx?saved=1");
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Chef/Recipes.aspx");
        }

        // ---------- row html builders ----------
        private string IngRow(string name, string amount, string unit)
        {
            return "<div class='row-ing'>" +
                "<input type='text' name='ingName' placeholder='Name (e.g. Banana)' value=\"" + Att(name) + "\" />" +
                "<input type='text' name='ingAmount' placeholder='Amount' value=\"" + Att(amount) + "\" />" +
                "<input type='text' name='ingUnit' placeholder='Unit' value=\"" + Att(unit) + "\" />" +
                "<button type='button' class='btn grey' onclick='delRow(this)'>Remove</button></div>";
        }

        private string StepRow(string text, string oldVid)
        {
            string note = string.IsNullOrEmpty(oldVid) ? "" : "has a video";
            return "<div class='row-step'>" +
                "<input type='text' name='stepText' placeholder='Step instruction' value=\"" + Att(text) + "\" />" +
                "<input type='file' name='stepVid' accept='video/*' capture='environment' />" +
                "<input type='hidden' name='stepOldVid' value=\"" + Att(oldVid) + "\" />" +
                "<button type='button' class='btn grey' onclick='toggleRec(this)'>Record</button>" +
                "<button type='button' class='btn grey' onclick='delRow(this)'>Remove</button>" +
                "<span class='rec-note'>" + note + "</span></div>";
        }

        private static string Att(string s) { return HttpUtility.HtmlEncode(s ?? ""); }

        private static bool HasAny(string[] arr)
        {
            if (arr == null) return false;
            foreach (string s in arr) if (!string.IsNullOrWhiteSpace(s)) return true;
            return false;
        }

        private static string Pick(string[] arr, int i)
        {
            if (arr == null || i >= arr.Length || arr[i] == null) return "";
            return arr[i].Trim();
        }
    }
}
