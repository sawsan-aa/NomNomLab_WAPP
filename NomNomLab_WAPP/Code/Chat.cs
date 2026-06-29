using System;
using System.Data;
using System.Text;
using System.Web;

namespace NomNomLab_WAPP
{
    // The chat thread between a kid and their parent. Every message is one row
    // in ChatMessages, tagged with who sent it ('kid' or 'parent'). A message is
    // either text (Body) or a recorded voice clip (AudioUrl).
    public static class Chat
    {
        public static void Send(int kidId, string fromRole, string body)
        {
            if (string.IsNullOrEmpty(body)) return;
            if (body.Length > 500) body = body.Substring(0, 500);
            Db.Run("INSERT INTO ChatMessages (KidId, FromRole, Body) VALUES (@k,@r,@b)",
                Db.P("@k", kidId), Db.P("@r", fromRole), Db.P("@b", body));
        }

        public static void SendVoice(int kidId, string fromRole, string audioUrl)
        {
            if (string.IsNullOrEmpty(audioUrl)) return;
            Db.Run("INSERT INTO ChatMessages (KidId, FromRole, Body, AudioUrl) VALUES (@k,@r,'(voice message)',@a)",
                Db.P("@k", kidId), Db.P("@r", fromRole), Db.P("@a", audioUrl));
        }

        // builds the chat bubbles (kid on the right, parent on the left)
        public static string Render(int kidId, string kidName, string parentName)
        {
            DataTable dt = Db.GetTable(
                "SELECT FromRole, Body, AudioUrl FROM ChatMessages WHERE KidId=@k ORDER BY ChatId",
                Db.P("@k", kidId));

            if (dt.Rows.Count == 0)
                return "<p class='muted'>No messages yet. Say hi!</p>";

            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                bool isKid = r["FromRole"].ToString() == "kid";
                string who = isKid ? kidName : parentName;
                string audio = r["AudioUrl"] == DBNull.Value ? "" : r["AudioUrl"].ToString();

                sb.Append("<div class='msg " + (isKid ? "kid" : "parent") + "'>");
                sb.Append("<span class='who'>" + HttpUtility.HtmlEncode(who) + "</span>");

                if (audio != "")
                {
                    // a recorded voice message
                    string url = VirtualPathUtility.ToAbsolute(audio);
                    sb.Append("<audio controls src='" + url + "' style='max-width:250px'></audio>");
                }
                else
                {
                    // a text message + a read-aloud button
                    string body = HttpUtility.HtmlEncode(r["Body"].ToString());
                    sb.Append("<span class='msg-text'>" + body + "</span> ");
                    sb.Append("<button type='button' class='msg-spk' title='Read aloud' onclick='speakMsg(this)'>" +
                              Ico.FilePx("speaker-on-volume", 16) + "</button>");
                }

                sb.Append("</div>");
            }
            return sb.ToString();
        }
    }
}
