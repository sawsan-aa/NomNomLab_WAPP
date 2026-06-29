using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Lab : Page
    {
        protected Literal litTitle;
        protected Literal litSessions;

        protected void Page_Load(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            int labId;
            if (!int.TryParse(Request.QueryString["id"], out labId))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            // safety: don't let a kid open a lab that is locked for them
            // (unless the admin unlocked one of its sessions just for this kid)
            if (!Gamification.IsLabUnlocked(kid, labId) && !Gamification.KidHasOverrideInLab(kid, labId))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            DataTable lab = Db.GetTable("SELECT Title FROM Labs WHERE LabId=@l", Db.P("@l", labId));
            if (lab.Rows.Count == 0)
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }
            litTitle.Text = HttpUtility.HtmlEncode(lab.Rows[0]["Title"].ToString());

            DataTable sessions = Db.GetTable(
                "SELECT SessionId, Title, Type, LockedByAdmin, IconName FROM Sessions WHERE LabId=@l ORDER BY OrderNo",
                Db.P("@l", labId));

            StringBuilder sb = new StringBuilder();
            foreach (DataRow s in sessions.Rows)
            {
                int sid = Convert.ToInt32(s["SessionId"]);
                string title = HttpUtility.HtmlEncode(s["Title"].ToString());
                string type = s["Type"].ToString();
                // use the session's own icon, or a sensible default
                string iconName = s["IconName"] == DBNull.Value
                    ? (type == "activeCooking" ? "shallow-pan-of-food" : "raised-hand")
                    : s["IconName"].ToString();
                string icon = Ico.FilePx(iconName, 26);
                bool done = Gamification.IsSessionDone(kid, sid);
                bool canOpen = Gamification.CanKidOpenSession(kid, sid);

                sb.Append("<div class='session-row'>");
                sb.Append("<span>" + icon + "</span>");
                sb.Append("<span style='flex:1'>" + title + "</span>");
                if (done) sb.Append("<span class='done'>" + Ico.File("tick") + " done</span> ");
                if (canOpen)
                {
                    sb.Append("<a class='btn' href='" + ResolveUrl("~/Kid/Session.aspx?id=" + sid) + "'>" +
                              (done ? "Play again" : "Start") + "</a>");
                }
                else
                {
                    sb.Append("<span class='lock'>" + Ico.File("lock") + " locked</span>");
                }
                sb.Append("</div>");
            }

            // the end of lab assessment quiz
            object aq = Db.GetValue(
                "SELECT QuizId FROM Quizzes WHERE LabId=@l AND IsLabAssessment=1", Db.P("@l", labId));
            if (aq != null)
            {
                int quizId = Convert.ToInt32(aq);
                bool allDone = Gamification.AllSessionsDone(kid, labId);
                bool passed = Gamification.LabAssessmentPassed(kid, labId);

                sb.Append("<div class='session-row' style='background:#f3e8ff'>");
                sb.Append("<span>" + Ico.File("graduation-cap") + "</span>");
                sb.Append("<span style='flex:1'>Lab Assessment Quiz" + (passed ? " " + Ico.File("star") : "") + "</span>");
                if (allDone)
                {
                    sb.Append("<a class='btn' href='" + ResolveUrl("~/Kid/Quiz.aspx?quiz=" + quizId) + "'>" +
                              (passed ? "Try again" : "Take quiz") + "</a>");
                }
                else
                {
                    sb.Append("<span class='lock'>" + Ico.File("lock") + " finish all sessions first</span>");
                }
                sb.Append("</div>");
            }

            litSessions.Text = sb.ToString();
        }
    }
}
