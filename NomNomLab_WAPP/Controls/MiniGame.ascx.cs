using System;
using System.Web.UI;

namespace NomNomLab_WAPP.Controls
{
    // A reusable mini-game. The Session page sets the Kind and the data, and the
    // actual game runs in the browser (see Scripts/minigames.js).
    public partial class MiniGame : UserControl
    {
        public string Kind { get; set; }
        public string Prompt { get; set; }
        public string DataJson { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}
