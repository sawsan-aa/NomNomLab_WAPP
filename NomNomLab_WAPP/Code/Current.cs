using System.Web;

namespace NomNomLab_WAPP
{
    // Quick way to read who is logged in. We save these three things in Session
    // when the user logs in (see Login.aspx.cs).
    public static class Current
    {
        public static int UserId
        {
            get
            {
                object v = HttpContext.Current.Session["UserId"];
                if (v == null) return 0;
                return (int)v;
            }
        }

        public static string Role
        {
            get
            {
                object v = HttpContext.Current.Session["Role"];
                return v == null ? "" : v.ToString();
            }
        }

        public static string Name
        {
            get
            {
                object v = HttpContext.Current.Session["Name"];
                return v == null ? "" : v.ToString();
            }
        }
    }
}
