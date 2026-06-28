using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Certificate : Page
    {
        protected Literal litName;
        protected Literal litDate;

        protected void Page_Load(object sender, EventArgs e)
        {
            // only show the certificate if all four labs are really passed
            if (!Gamification.AllLabsPassed(Current.UserId))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            object name = Db.GetValue("SELECT Name FROM Users WHERE UserId=@id", Db.P("@id", Current.UserId));
            litName.Text = HttpUtility.HtmlEncode(name == null ? "" : name.ToString());
            litDate.Text = DateTime.Now.ToString("d MMMM yyyy");
        }
    }
}
