using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Admin
{
    public partial class Users : Page
    {
        protected TextBox txtSearch;
        protected GridView gvUsers;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers("");
            }
        }

        private void BindUsers(string search)
        {
            gvUsers.DataSource = Db.GetTable(
                "SELECT UserId, Name, Email, Role, IsActive FROM Users " +
                "WHERE Name LIKE @s OR Email LIKE @s ORDER BY UserId",
                Db.P("@s", "%" + search + "%"));
            gvUsers.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindUsers(txtSearch.Text.Trim());
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleActive")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Db.Run("UPDATE Users SET IsActive = CASE WHEN IsActive=1 THEN 0 ELSE 1 END WHERE UserId=@id",
                    Db.P("@id", id));
                BindUsers(txtSearch.Text.Trim());
            }
        }
    }
}
