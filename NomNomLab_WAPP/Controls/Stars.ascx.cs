using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Controls
{
    // Shows five star pictures, filled up to Rating and faded after it.
    public partial class Stars : UserControl
    {
        public int Rating { get; set; }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            Image[] stars = { s1, s2, s3, s4, s5 };
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].CssClass = i < Rating ? "star-on" : "star-off";
            }
        }
    }
}
