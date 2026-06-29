using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Admin
{
    public partial class UserDetail : Page
    {
        protected Label lblSaved;
        protected TextBox txtName;
        protected TextBox txtEmail;
        protected DropDownList ddlRole;
        protected TextBox txtPoints;
        protected CheckBox chkActive;
        protected Panel pnlParent;
        protected DropDownList ddlParent;
        protected Panel pnlLessons;
        protected Label lblLessonMsg;
        protected GridView gvLessons;
        protected Button btnSave;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUser();
            }
        }

        private int UserIdParam
        {
            get
            {
                int id;
                int.TryParse(Request.QueryString["id"], out id);
                return id;
            }
        }

        private void LoadUser()
        {
            DataTable u = Db.GetTable(
                "SELECT Name, Email, Role, Points, IsActive, LinkedParentId FROM Users WHERE UserId=@id",
                Db.P("@id", UserIdParam));
            if (u.Rows.Count == 0)
            {
                Response.Redirect("~/Admin/Users.aspx");
                return;
            }

            DataRow row = u.Rows[0];
            txtName.Text = row["Name"].ToString();
            txtEmail.Text = row["Email"].ToString();
            ddlRole.SelectedValue = row["Role"].ToString();
            txtPoints.Text = row["Points"].ToString();
            chkActive.Checked = Convert.ToBoolean(row["IsActive"]);

            // the parent link and lesson access only make sense for kids
            bool isKid = row["Role"].ToString() == "kid";
            pnlParent.Visible = isKid;
            pnlLessons.Visible = isKid;

            if (isKid)
            {
                LoadParents(row["LinkedParentId"]);
                BindLessons();
            }
        }

        private void LoadParents(object currentParentId)
        {
            ddlParent.Items.Clear();
            ddlParent.Items.Add(new ListItem("(none)", ""));

            DataTable parents = Db.GetTable("SELECT UserId, Name, Email FROM Users WHERE Role='parent' ORDER BY Name");
            foreach (DataRow p in parents.Rows)
            {
                ddlParent.Items.Add(new ListItem(
                    p["Name"] + " (" + p["Email"] + ")", p["UserId"].ToString()));
            }

            if (currentParentId != DBNull.Value)
            {
                ddlParent.SelectedValue = currentParentId.ToString();
            }
        }

        // build a list of every lesson with this kid's access + override state
        private void BindLessons()
        {
            DataTable dt = Db.GetTable(
                "SELECT s.SessionId, s.Title, l.Title AS LabTitle FROM Sessions s " +
                "JOIN Labs l ON s.LabId = l.LabId ORDER BY l.OrderNo, s.OrderNo");

            dt.Columns.Add("CanOpen", typeof(bool));
            dt.Columns.Add("HasOverride", typeof(bool));

            foreach (DataRow r in dt.Rows)
            {
                int sid = Convert.ToInt32(r["SessionId"]);
                r["CanOpen"] = Gamification.CanKidOpenSession(UserIdParam, sid);
                r["HasOverride"] = Gamification.HasSessionOverride(UserIdParam, sid);
            }

            gvLessons.DataSource = dt;
            gvLessons.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int points;
            if (!int.TryParse(txtPoints.Text, out points)) points = 0;

            Db.Run("UPDATE Users SET Name=@n, Email=@e, Role=@r, Points=@p, IsActive=@a WHERE UserId=@id",
                Db.P("@n", txtName.Text.Trim()),
                Db.P("@e", txtEmail.Text.Trim()),
                Db.P("@r", ddlRole.SelectedValue),
                Db.P("@p", points),
                Db.P("@a", chkActive.Checked),
                Db.P("@id", UserIdParam));

            // save the linked parent (only shown for kids)
            if (pnlParent.Visible)
            {
                object parentId = ddlParent.SelectedValue == ""
                    ? (object)DBNull.Value
                    : Convert.ToInt32(ddlParent.SelectedValue);
                Db.Run("UPDATE Users SET LinkedParentId=@pid WHERE UserId=@id",
                    Db.P("@pid", parentId), Db.P("@id", UserIdParam));
            }

            lblSaved.Visible = true;
        }

        // unlock / remove-unlock one lesson for this specific child
        protected void gvLessons_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int sid;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out sid)) return;

            if (e.CommandName == "Unlock")
            {
                if (!Gamification.HasSessionOverride(UserIdParam, sid))
                {
                    Db.Run("INSERT INTO KidUnlocks (KidId, SessionId) VALUES (@k,@s)",
                        Db.P("@k", UserIdParam), Db.P("@s", sid));
                }
                lblLessonMsg.Text = "Lesson unlocked for this child.";
                lblLessonMsg.Visible = true;
            }
            else if (e.CommandName == "RemoveUnlock")
            {
                Db.Run("DELETE FROM KidUnlocks WHERE KidId=@k AND SessionId=@s",
                    Db.P("@k", UserIdParam), Db.P("@s", sid));
                lblLessonMsg.Text = "Unlock removed.";
                lblLessonMsg.Visible = true;
            }

            BindLessons();
        }
    }
}
