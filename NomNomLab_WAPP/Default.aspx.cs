using System;
using System.Data;
using System.Web.Security;
using System.Web.UI;

namespace NomNomLab_WAPP
{
    // The home page. It just sends each user to the right area depending on
    // their role. (Anonymous visitors are sent to login by web.config.)
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            // The login cookie can live longer than the session (e.g. "remember me").
            // If the session was lost, rebuild it from the cookie so we don't bounce
            // back and forth with the login page.
            if (Current.UserId == 0)
            {
                DataTable u = Db.GetTable("SELECT UserId, Name, Role FROM Users WHERE Email=@e",
                    Db.P("@e", User.Identity.Name));
                if (u.Rows.Count == 0)
                {
                    FormsAuthentication.SignOut();
                    Response.Redirect("~/Account/Login.aspx");
                    return;
                }
                Session["UserId"] = Convert.ToInt32(u.Rows[0]["UserId"]);
                Session["Role"] = u.Rows[0]["Role"].ToString();
                Session["Name"] = u.Rows[0]["Name"].ToString();
            }

            string role = Current.Role;

            if (role == "kid") Response.Redirect("~/Kid/Path.aspx");
            else if (role == "parent") Response.Redirect("~/Parent/Dashboard.aspx");
            else if (role == "chef") Response.Redirect("~/Chef/Dashboard.aspx");
            else if (role == "admin") Response.Redirect("~/Admin/Dashboard.aspx");
            else Response.Redirect("~/Account/Login.aspx");
        }
    }
}
