using System;
using System.Security.Principal;
using System.Web;
using System.Web.Security;

namespace NomNomLab_WAPP
{
    public class Global : HttpApplication
    {
        // After the user is identified from their login cookie we read the role
        // we stored inside the ticket and put it on the User. This is what makes
        // the <allow roles="..."> rules in web.config actually work.
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated && User.Identity is FormsIdentity)
            {
                FormsIdentity id = (FormsIdentity)User.Identity;
                string role = id.Ticket.UserData;   // we saved the role here at login
                if (string.IsNullOrEmpty(role)) role = "";

                string[] roles = role.Split(',');
                Context.User = new GenericPrincipal(id, roles);
            }
        }
    }
}
