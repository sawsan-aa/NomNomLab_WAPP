using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Account
{
    public partial class Register : Page
    {
        protected DropDownList ddlRole;
        protected TextBox txtName;
        protected TextBox txtEmail;
        protected TextBox txtPassword;
        protected TextBox txtConfirm;
        protected DropDownList ddlAvatar;
        protected TextBox txtAge;
        protected TextBox txtParentEmail;
        protected Label lblError;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        // Custom validator - make sure the email is not already taken
        protected void cvEmail_ServerValidate(object source, ServerValidateEventArgs args)
        {
            object count = Db.GetValue("SELECT COUNT(*) FROM Users WHERE Email=@e",
                Db.P("@e", txtEmail.Text.Trim()));
            args.IsValid = Convert.ToInt32(count) == 0;
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // only kids and parents can sign themselves up (chef/admin are made by admin)
            string role = ddlRole.SelectedValue;
            if (role != "kid" && role != "parent") role = "kid";

            string salt = PasswordHelper.MakeSalt();
            string hash = PasswordHelper.Hash(txtPassword.Text, salt);

            // for a kid: keep their age and try to link a parent if they gave an email
            object age = DBNull.Value;
            object parentId = DBNull.Value;

            if (role == "kid")
            {
                int a;
                if (int.TryParse(txtAge.Text, out a)) age = a;

                if (txtParentEmail.Text.Trim() != "")
                {
                    object pid = Db.GetValue("SELECT UserId FROM Users WHERE Email=@e AND Role='parent'",
                        Db.P("@e", txtParentEmail.Text.Trim()));
                    if (pid != null) parentId = pid;
                }
            }

            Db.Run("INSERT INTO Users (Name, Email, PasswordHash, Salt, Role, Age, AvatarType, AvatarValue, LinkedParentId) " +
                   "VALUES (@n,@e,@h,@s,@r,@age,'emoji',@av,@pid)",
                Db.P("@n", txtName.Text.Trim()),
                Db.P("@e", txtEmail.Text.Trim()),
                Db.P("@h", hash),
                Db.P("@s", salt),
                Db.P("@r", role),
                Db.P("@age", age),
                Db.P("@av", ddlAvatar.SelectedValue),
                Db.P("@pid", parentId));

            Response.Redirect("~/Account/Login.aspx?registered=1");
        }
    }
}
