using System.Collections.Generic;
using System.Text;
using System.Web;

namespace NomNomLab_WAPP
{
    // Turns an emoji (or an icon name) into an <img> tag pointing at a PNG in the
    // Icons folder. If we don't have a matching picture we just show the original
    // text, so nothing ever breaks.
    public static class Ico
    {
        // emoji  ->  file name (without .png) in the Icons folder.
        // (joiner and "colour" marks are stripped first, so e.g. the man-cook
        //  emoji is stored as man + cooking.)
        private static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            // animals / avatars
            { "\U0001F98A", "fox" },
            { "\U0001F431", "cat" },
            { "\U0001F436", "dog" },
            { "\U0001F43C", "panda" },
            { "\U0001F42F", "tiger" },
            { "\U0001F981", "lion" },
            { "\U0001F438", "frog" },
            { "\U0001F427", "penguin" },
            { "\U0001F984", "unicorn" },
            { "\U0001F995", "dino" },
            { "\U0001F47D", "alien" },
            { "\U0001F916", "robot" },
            { "\U0001F98B", "butterfly" },
            // people
            { "\U0001F9D1", "child" },
            { "\U0001F600", "child" },                  // grinning face -> kid
            { "\U0001F46A", "child" },                  // family
            { "\U0001F468\U0001F373", "cook_Male" },    // man + cooking (joiner stripped)
            { "\U0001F469\U0001F373", "woman-cook" },   // woman + cooking
            { "\U0001F468", "man" },
            { "\U0001F469", "woman" },
            // symbols
            { "⭐", "star" },
            { "\U0001F525", "fire" },
            { "❄", "snowflake" },
            { "\U0001F3C6", "trophy" },
            { "\U0001F389", "star" },                   // party popper
            { "\U0001F3C5", "medal" },
            { "\U0001F9ED", "compass" },
            { "\U0001F5FA", "map" },
            { "\U0001F512", "lock" },
            { "\U0001F513", "lock" },
            { "✅", "tick" },
            { "✔", "tick" },
            { "✓", "tick" },
            { "\U0001F5A8", "printer" },
            { "\U0001F5BC", "Gallery" },
            { "\U0001F4F8", "Gallery" },                // camera
            { "\U0001F4D6", "open-book" },
            { "⏳", "timer-clock" },
            { "\U0001F9E0", "brain" },
            { "\U0001F37D", "plate" },
            { "\U0001F3AE", "raised-hand" },            // game -> tap
            { "\U0001F4DD", "graduation-cap" },         // memo -> assessment
            { "\U0001F6E0", "bar-chart" },              // tools -> admin
            { "\U0001F9EA", "star" },                   // test tube (decorative)
            { "\U0001F393", "graduation-cap" },
            { "✉", "envelope" },
            { "\U0001F321", "thermometer" },
            { "\U0001F4CF", "ruler" },
            { "\U0001F507", "muted-speaker" },
            { "\U0001F50A", "speaker-on-volume" },
            { "\U0001F9BA", "vest" },
            { "\U0001F964", "cup-with-straw" },
            // cooking / cleaning
            { "\U0001F373", "shallow-pan-of-food" },
            { "\U0001F4A7", "potable-water" },
            { "\U0001F6BF", "potable-water" },
            { "\U0001F6B0", "potable-water" },
            { "\U0001F9FC", "soap" },
            { "\U0001F9FB", "soap" },
            { "\U0001F932", "raised-hand" },
            { "\U0001F52A", "knife" },
            { "\U0001F374", "knife" },
            { "\U0001F944", "shallow-pan-of-food" },    // spoon
            { "\U0001F963", "pot-of-food" },            // bowl
            // foods
            { "\U0001F35E", "sandwich" },
            { "\U0001F9C0", "sandwich" },
            { "\U0001F96A", "sandwich" },
            { "\U0001F95A", "shallow-pan-of-food" },    // egg
            { "\U0001F345", "green-salad" },
            { "\U0001F36F", "pot-of-food" },            // honey
            { "\U0001F34E", "green-salad" },            // apple
            { "\U0001F966", "green-salad" },            // broccoli
            { "\U0001F357", "curry-rice" },             // poultry
            { "\U0001F354", "burger" },
            { "\U0001F355", "pizza" },
            { "\U0001F35D", "pasta" },
            { "\U0001F372", "pot-of-food" },
            { "\U0001F36A", "cookie" },
            { "\U0001F9C1", "cupcake" },
            { "\U0001F95E", "pancakes" },
            { "\U0001F368", "yogurt" },
        };

        // Build an <img>. The height is written inline (in px) so the size never
        // depends on a stylesheet that might be cached by the browser.
        private static string Build(string file, int px)
        {
            string url = VirtualPathUtility.ToAbsolute("~/Icons/" + file + ".ico");
            return "<img src='" + url + "' alt='' style='height:" + px +
                   "px;width:auto;vertical-align:-0.2em' />";
        }

        // emoji -> small inline icon (falls back to the emoji text if unknown)
        public static string Tag(string emoji)
        {
            string file = Lookup(emoji);
            if (file == null) return HttpUtility.HtmlEncode(emoji);
            return Build(file, 22);
        }

        // emoji -> bigger inline icon
        public static string Big(string emoji)
        {
            string file = Lookup(emoji);
            if (file == null) return HttpUtility.HtmlEncode(emoji);
            return Build(file, 30);
        }

        // when we already store the file name itself (e.g. avatars, lab/badge icons)
        public static string File(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return Build(name, 22);
        }

        public static string FilePx(string name, int px)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return Build(name, px);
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

        private static string Lookup(string emoji)
        {
            if (string.IsNullOrEmpty(emoji)) return null;
            // strip the zero-width joiner (‍) and the variation selector (️)
            string key = emoji.Replace("‍", "").Replace("️", "");
            string file;
            return Map.TryGetValue(key, out file) ? file : null;
        }
    }
}
