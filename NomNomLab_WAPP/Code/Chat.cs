using System.Data;
using System.Text;
using System.Web;

namespace NomNomLab_WAPP
{
    // The chat thread between a kid and their parent. Every message is one row
    // in ChatMessages, tagged with who sent it ('kid' or 'parent').
    public static class Chat
    {
        public static void Send(int kidId, string fromRole, string body)
        {
            if (string.IsNullOrEmpty(body)) return;
            if (body.Length > 500) body = body.Substring(0, 500);
            Db.Run("INSERT INTO ChatMessages (KidId, FromRole, Body) VALUES (@k,@r,@b)",
                Db.P("@k", kidId), Db.P("@r", fromRole), Db.P("@b", body));
        }

        // builds the chat bubbles (kid on the right, parent on the left)
        public static string Render(int kidId, string kidName, string parentName)
        {
            DataTable dt = Db.GetTable(
                "SELECT FromRole, Body FROM ChatMessages WHERE KidId=@k ORDER BY ChatId",
                Db.P("@k", kidId));

            if (dt.Rows.Count == 0)
                return "<p class='muted'>No messages yet. Say hi!</p>";

            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                bool isKid = r["FromRole"].ToString() == "kid";
                string who = isKid ? kidName : parentName;
                sb.Append("<div class='msg " + (isKid ? "kid" : "parent") + "'>");
                sb.Append("<span class='who'>" + HttpUtility.HtmlEncode(who) + "</span>");
                sb.Append(HttpUtility.HtmlEncode(r["Body"].ToString()));
                sb.Append("</div>");
            }
            return sb.ToString();
        }
    }
}
