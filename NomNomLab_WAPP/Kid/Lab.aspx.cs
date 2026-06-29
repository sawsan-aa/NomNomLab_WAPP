using System;
using System.Data;
using System.Web;
using System.Web.UI;

namespace NomNomLab_WAPP.Kid
{
    public partial class Lab : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            int labId;
            if (!int.TryParse(Request.QueryString["id"], out labId))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return;
            }

            // the lab must be open for this kid (or have an admin unlock inside it)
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
            lblTitle.Text = HttpUtility.HtmlEncode(lab.Rows[0]["Title"].ToString());

            // sessions, with a couple of extra columns the page needs
            DataTable sessions = Db.GetTable(
                "SELECT SessionId, Title, Type, IconName FROM Sessions WHERE LabId=@l ORDER BY OrderNo",
                Db.P("@l", labId));
            sessions.Columns.Add("Done", typeof(bool));
            sessions.Columns.Add("CanOpen", typeof(bool));
            foreach (DataRow s in sessions.Rows)
            {
                int sid = Convert.ToInt32(s["SessionId"]);
                if (s["IconName"] == DBNull.Value || s["IconName"].ToString() == "")
                    s["IconName"] = s["Type"].ToString() == "activeCooking" ? "shallow-pan-of-food" : "raised-hand";
                s["Done"] = Gamification.IsSessionDone(kid, sid);
                s["CanOpen"] = Gamification.CanKidOpenSession(kid, sid);
            }
            rptSessions.DataSource = sessions;
            rptSessions.DataBind();

            // the end of lab assessment quiz
            object aq = Db.GetValue("SELECT QuizId FROM Quizzes WHERE LabId=@l AND IsLabAssessment=1", Db.P("@l", labId));
            if (aq != null)
            {
                pnlAssess.Visible = true;
                bool allDone = Gamification.AllSessionsDone(kid, labId);
                bool passed = Gamification.LabAssessmentPassed(kid, labId);
                lblPassStar.Text = passed ? Ico.File("star") : "";

                if (allDone)
                {
                    lnkQuiz.Visible = true;
                    lnkQuiz.NavigateUrl = ResolveUrl("~/Kid/Quiz.aspx?quiz=" + Convert.ToInt32(aq));
                    lnkQuiz.Text = passed ? "Try again" : "Take quiz";
                }
                else
                {
                    lblAssessLock.Visible = true;
                    lblAssessLock.Text = Ico.File("lock") + " finish all sessions first";
                }
            }
        }
    }
}
