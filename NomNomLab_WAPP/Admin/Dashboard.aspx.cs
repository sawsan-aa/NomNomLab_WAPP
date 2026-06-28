using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Admin
{
    public partial class Dashboard : Page
    {
        protected Literal litUsers;
        protected Literal litKids;
        protected Literal litSessions;
        protected Literal litSubs;
        protected Literal litPending;

        protected void Page_Load(object sender, EventArgs e)
        {
            litUsers.Text = Db.GetValue("SELECT COUNT(*) FROM Users").ToString();
            litKids.Text = Db.GetValue("SELECT COUNT(*) FROM Users WHERE Role='kid'").ToString();
            litSessions.Text = Db.GetValue("SELECT COUNT(*) FROM Sessions").ToString();
            litSubs.Text = Db.GetValue("SELECT COUNT(*) FROM DishSubmissions").ToString();
            litPending.Text = Db.GetValue("SELECT COUNT(*) FROM DishSubmissions WHERE Status='pending'").ToString();
        }
    }
}
