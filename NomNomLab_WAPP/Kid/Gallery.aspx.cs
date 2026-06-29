using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.Kid
{
    public partial class Gallery : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = Db.GetTable(
                "SELECT d.PhotoPath, d.Status, d.ParentRating, d.ParentComment, d.ChefFeedback, s.Title " +
                "FROM DishSubmissions d JOIN Sessions s ON d.SessionId = s.SessionId " +
                "WHERE d.KidId=@k ORDER BY d.SubmittedAt DESC",
                Db.P("@k", Current.UserId));

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
                lblEmpty.Text = "You have not made any dishes yet. Go cook something! " + Ico.File("shallow-pan-of-food");
                return;
            }

            // add the bits the page shows so the markup stays simple
            dt.Columns.Add("PhotoUrl", typeof(string));
            dt.Columns.Add("Verified", typeof(bool));
            dt.Columns.Add("Stars", typeof(string));
            dt.Columns.Add("Comment", typeof(string));
            dt.Columns.Add("Chef", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                row["PhotoUrl"] = ResolveUrl(row["PhotoPath"].ToString());
                bool verified = row["Status"].ToString() == "verified";
                row["Verified"] = verified;
                int rating = row["ParentRating"] == DBNull.Value ? 0 : Convert.ToInt32(row["ParentRating"]);
                row["Stars"] = verified ? Ico.Stars(rating) : "";
                row["Comment"] = row["ParentComment"] == DBNull.Value ? "" : row["ParentComment"].ToString();
                row["Chef"] = row["ChefFeedback"] == DBNull.Value ? "" : row["ChefFeedback"].ToString();
            }

            rptDishes.DataSource = dt;
            rptDishes.DataBind();
        }
    }
}
