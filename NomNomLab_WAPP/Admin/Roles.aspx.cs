using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Admin
{
    public partial class Roles : Page
    {
        protected GridView gvRoles;
        protected HiddenField hidRoleId;
        protected TextBox txtRoleName;
        protected TextBox txtPerms;
        protected Button btnSaveRole;
        protected Button btnNewRole;
        protected Label lblSaved;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRoles();
            }
        }

        private void BindRoles()
        {
            gvRoles.DataSource = Db.GetTable("SELECT RoleId, Name, PermissionsJson FROM Roles ORDER BY RoleId");
            gvRoles.DataBind();
        }

        protected void gvRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            int roleId = Convert.ToInt32(gvRoles.SelectedDataKey.Value);
            DataTable r = Db.GetTable("SELECT Name, PermissionsJson FROM Roles WHERE RoleId=@id", Db.P("@id", roleId));
            if (r.Rows.Count > 0)
            {
                hidRoleId.Value = roleId.ToString();
                txtRoleName.Text = r.Rows[0]["Name"].ToString();
                txtPerms.Text = r.Rows[0]["PermissionsJson"].ToString();
            }
        }

        protected void btnSaveRole_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (hidRoleId.Value == "")
            {
                // new role
                Db.Run("INSERT INTO Roles (Name, PermissionsJson) VALUES (@n,@p)",
                    Db.P("@n", txtRoleName.Text.Trim()), Db.P("@p", txtPerms.Text.Trim()));
            }
            else
            {
                // update the one we are editing
                Db.Run("UPDATE Roles SET Name=@n, PermissionsJson=@p WHERE RoleId=@id",
                    Db.P("@n", txtRoleName.Text.Trim()),
                    Db.P("@p", txtPerms.Text.Trim()),
                    Db.P("@id", Convert.ToInt32(hidRoleId.Value)));
            }

            ClearForm();
            lblSaved.Visible = true;
            BindRoles();
        }

        protected void btnNewRole_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hidRoleId.Value = "";
            txtRoleName.Text = "";
            txtPerms.Text = "";
            gvRoles.SelectedIndex = -1;
        }
    }
}
