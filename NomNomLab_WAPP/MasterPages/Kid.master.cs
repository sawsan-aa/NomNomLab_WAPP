using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.MasterPages
{
    public partial class Kid : MasterPage
    {
        protected string KidName = "";
        protected int Points = 0;
        protected int Streak = 0;
        protected string AvatarType = "icon";
        protected string AvatarValue = "fox";

        protected void Page_Load(object sender, EventArgs e)
        {
            // grab the kid's name, points, streak and avatar for the header
            DataTable dt = Db.GetTable(
                "SELECT Name, Points, StreakDays, AvatarType, AvatarValue FROM Users WHERE UserId=@id",
                Db.P("@id", Current.UserId));
            if (dt.Rows.Count > 0)
            {
                KidName = dt.Rows[0]["Name"].ToString();
                Points = Convert.ToInt32(dt.Rows[0]["Points"]);
                Streak = Convert.ToInt32(dt.Rows[0]["StreakDays"]);
                if (dt.Rows[0]["AvatarType"] != DBNull.Value) AvatarType = dt.Rows[0]["AvatarType"].ToString();
                if (dt.Rows[0]["AvatarValue"] != DBNull.Value) AvatarValue = dt.Rows[0]["AvatarValue"].ToString();
            }
        }
    }
}
