using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Account
{
    public partial class Login : Page
    {
        protected TextBox txtEmail;
        protected TextBox txtPassword;
        protected CheckBox chkRemember;
        protected Label lblError;
        protected Label lblMsg;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // if you are already logged in there is no need to log in again
                if (User.Identity.IsAuthenticated)
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                // show a little message after someone just registered
                if (Request.QueryString["registered"] == "1")
                {
                    lblMsg.Text = "Account made! You can log in now.";
                    lblMsg.Visible = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // simple lockout - stop trying after 5 wrong goes in this session
            int tries = Session["LoginTries"] == null ? 0 : (int)Session["LoginTries"];
            if (tries >= 5)
            {
                lblError.Text = "Too many tries. Please refresh the page and try again.";
                return;
            }

            string email = txtEmail.Text.Trim();
            string pwd = txtPassword.Text;

            DataTable dt = Db.GetTable(
                "SELECT UserId, Name, Role, PasswordHash, Salt, IsActive FROM Users WHERE Email=@e",
                Db.P("@e", email));

            if (dt.Rows.Count == 0)
            {
                Session["LoginTries"] = tries + 1;
                lblError.Text = "We could not find that email or password.";
                return;
            }

            DataRow row = dt.Rows[0];

            if (!Convert.ToBoolean(row["IsActive"]))
            {
                lblError.Text = "This account has been turned off. Please ask the admin.";
                return;
            }

            string salt = row["Salt"].ToString();
            string typedHash = PasswordHelper.Hash(pwd, salt);

            if (typedHash != row["PasswordHash"].ToString())
            {
                Session["LoginTries"] = tries + 1;
                lblError.Text = "We could not find that email or password.";
                return;
            }

            // password matches - remember who they are
            Session["LoginTries"] = 0;
            int userId = Convert.ToInt32(row["UserId"]);
            string role = row["Role"].ToString();
            string name = row["Name"].ToString();

            Session["UserId"] = userId;
            Session["Role"] = role;
            Session["Name"] = name;

            // make the login cookie and keep the role inside it (UserData)
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1, email, DateTime.Now, DateTime.Now.AddMinutes(60), chkRemember.Checked, role);
            string encrypted = FormsAuthentication.Encrypt(ticket);
            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted);
            if (chkRemember.Checked) cookie.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Add(cookie);

            Response.Redirect("~/Default.aspx");
        }
    }
}
