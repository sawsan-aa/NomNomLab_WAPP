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
                "SELECT Name, Email, Role, Points, IsActive FROM Users WHERE UserId=@id",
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

            lblSaved.Visible = true;
        }
    }
}
