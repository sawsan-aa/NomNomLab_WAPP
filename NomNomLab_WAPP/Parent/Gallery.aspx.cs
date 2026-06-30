using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.Parent
{
    public partial class Gallery : Page
    {
        public void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = Db.GetTable(
                "SELECT k.Name AS KidName, s.Title, d.PhotoPath, d.Status, d.ParentRating " +
                "FROM DishSubmissions d JOIN Users k ON d.KidId = k.UserId " +
                "JOIN Sessions s ON d.SessionId = s.SessionId " +
                "WHERE k.LinkedParentId=@p ORDER BY d.SubmittedAt DESC",
                Db.P("@p", Current.UserId));

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
                return;
            }

            dt.Columns.Add("PhotoUrl", typeof(string));
            dt.Columns.Add("Verified", typeof(bool));
            dt.Columns.Add("Rating", typeof(int));

            foreach (DataRow row in dt.Rows)
            {
                row["PhotoUrl"] = ResolveUrl(row["PhotoPath"].ToString());
                bool verified = row["Status"].ToString() == "verified";
                row["Verified"] = verified;
                row["Rating"] = (verified && row["ParentRating"] != DBNull.Value)
                    ? Convert.ToInt32(row["ParentRating"]) : 0;
            }

            rptDishes.DataSource = dt;
            rptDishes.DataBind();
        }
    }
}
