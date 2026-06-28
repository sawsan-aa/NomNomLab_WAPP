using System;
using System.Web.UI;

namespace NomNomLab_WAPP.MasterPages
{
    public partial class Parent : MasterPage
    {
        protected int PendingCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            // count the dishes from this parent's kids that are still waiting
            object o = Db.GetValue(
                "SELECT COUNT(*) FROM DishSubmissions d JOIN Users k ON d.KidId = k.UserId " +
                "WHERE d.Status='pending' AND k.LinkedParentId=@pid",
                Db.P("@pid", Current.UserId));
            PendingCount = Convert.ToInt32(o);
        }
    }
}
