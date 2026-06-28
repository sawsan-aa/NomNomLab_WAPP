using System;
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

            string role = Current.Role;

            if (role == "kid") Response.Redirect("~/Kid/Path.aspx");
            else if (role == "parent") Response.Redirect("~/Parent/Dashboard.aspx");
            else if (role == "chef") Response.Redirect("~/Chef/Dashboard.aspx");
            else if (role == "admin") Response.Redirect("~/Admin/Dashboard.aspx");
            else Response.Redirect("~/Account/Login.aspx");
        }
    }
}
