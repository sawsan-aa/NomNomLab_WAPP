using System;
using System.Web.Security;
using System.Web.UI;

namespace NomNomLab_WAPP.Account
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // clear the login cookie and the session, then go back to login
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}
