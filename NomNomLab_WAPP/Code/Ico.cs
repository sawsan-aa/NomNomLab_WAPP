using System.Text;
using System.Web;

namespace NomNomLab_WAPP
{
    // Makes an <img> tag for an icon in the Icons folder, by its file name
    // (without the extension), e.g. Ico.File("star"). The size is written inline
    // so it never depends on a stylesheet that the browser might have cached.
    public static class Ico
    {
        private static string Build(string file, int px)
        {
            string url = VirtualPathUtility.ToAbsolute("~/Icons/" + file + ".ico");
            return "<img src='" + url + "' alt='' style='height:" + px +
                   "px;width:auto;vertical-align:-0.2em' />";
        }

        // normal inline icon (about the size of the text next to it)
        public static string File(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return Build(name, 22);
        }

        // icon at a chosen size in pixels
        public static string FilePx(string name, int px)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return Build(name, px);
        }

        // a round avatar - either an uploaded photo or one of the icon avatars
        public static string Avatar(string type, string value, int px)
        {
            if (type == "photo" && !string.IsNullOrEmpty(value))
            {
                string url = VirtualPathUtility.ToAbsolute(value);
                return "<img src='" + url + "' alt='' style='height:" + px + "px;width:" + px +
                       "px;border-radius:50%;object-fit:cover;vertical-align:-0.2em' />";
            }
            return Build(string.IsNullOrEmpty(value) ? "child" : value, px);
        }

        // a row of 5 star pictures, filled up to 'rating'
        public static string Stars(int rating)
        {
            string url = VirtualPathUtility.ToAbsolute("~/Icons/star.ico");
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                string dim = i < rating ? "" : "opacity:0.25;";
                sb.Append("<img src='" + url + "' alt='' style='" + dim +
                          "height:20px;width:auto;vertical-align:-0.2em' />");
            }
            return sb.ToString();
        }
    }
}
