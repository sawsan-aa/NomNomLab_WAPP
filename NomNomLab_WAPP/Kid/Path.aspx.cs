using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Path : Page
    {
        const int DailyGoal = 2;   // sessions a day we cheer the kid on for

        public void Page_Load(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            // ----- daily goal card -----
            object streak = Db.GetValue("SELECT StreakDays FROM Users WHERE UserId=@k", Db.P("@k", kid));
            int doneToday = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(DISTINCT SessionId) FROM Progress " +
                "WHERE KidId=@k AND Status='completed' AND CAST(CompletedAt AS DATE)=CAST(GETDATE() AS DATE)",
                Db.P("@k", kid)));

            lblStreak.Text = (streak == null ? 0 : Convert.ToInt32(streak)).ToString();
            lblGoal.Text = DailyGoal.ToString();
            int pct = doneToday >= DailyGoal ? 100 : doneToday * 100 / DailyGoal;
            goalFill.Style["width"] = pct + "%";
            lblGoalMsg.Text = doneToday >= DailyGoal
                ? "Goal done today - awesome!"
                : doneToday + " of " + DailyGoal + " done today - keep going!";

            // ----- certificate banner -----
            lnkCert.Visible = Gamification.AllLabsPassed(kid);

            // ----- labs (the sessions are bound per lab in ItemDataBound) -----
            DataTable labs = Db.GetTable(
                "SELECT LabId, Title, Description, IconName, OrderNo FROM Labs ORDER BY OrderNo");
            labs.Columns.Add("ThemeClass", typeof(string));
            labs.Columns.Add("Unlocked", typeof(bool));
            labs.Columns.Add("Completed", typeof(bool));
            labs.Columns.Add("HasAssess", typeof(bool));
            labs.Columns.Add("AssessPassed", typeof(bool));
            labs.Columns.Add("AssessLabel", typeof(string));
            labs.Columns.Add("AssessClass", typeof(string));
            labs.Columns.Add("AssessUrl", typeof(string));

            foreach (DataRow lab in labs.Rows)
            {
                int labId = Convert.ToInt32(lab["LabId"]);
                int order = Convert.ToInt32(lab["OrderNo"]);

                lab["ThemeClass"] = "theme-" + (((order - 1) % 4) + 1);
                lab["Unlocked"] = Gamification.IsLabUnlocked(kid, labId);
                lab["AssessPassed"] = false;   // set true below only when the test is passed

                bool allDone = Gamification.AllSessionsDone(kid, labId);
                bool passed = Gamification.LabAssessmentPassed(kid, labId);
                lab["Completed"] = passed;

                object aq = Db.GetValue(
                    "SELECT QuizId FROM Quizzes WHERE LabId=@l AND IsLabAssessment=1", Db.P("@l", labId));
                if (aq == null)
                {
                    lab["HasAssess"] = false;
                    lab["AssessLabel"] = "";
                    lab["AssessClass"] = "sess-card test";
                    lab["AssessUrl"] = "#";
                }
                else
                {
                    lab["HasAssess"] = true;
                    string quizUrl = ResolveUrl("~/Kid/Quiz.aspx?quiz=" + Convert.ToInt32(aq));
                    if (passed)
                    {
                        object sc = Db.GetValue(
                            "SELECT MAX(p.QuizScore) FROM Progress p JOIN Quizzes q ON p.QuizId=q.QuizId " +
                            "WHERE p.KidId=@k AND q.LabId=@l AND q.IsLabAssessment=1 AND p.Status='passed'",
                            Db.P("@k", kid), Db.P("@l", labId));
                        lab["AssessPassed"] = true;
                        lab["AssessLabel"] = (sc == null || sc == DBNull.Value ? 100 : Convert.ToInt32(sc)) + "%";
                        lab["AssessClass"] = "sess-card test";
                        lab["AssessUrl"] = quizUrl;
                    }
                    else if (allDone)
                    {
                        lab["AssessLabel"] = "Take";
                        lab["AssessClass"] = "sess-card test";
                        lab["AssessUrl"] = quizUrl;
                    }
                    else
                    {
                        lab["AssessLabel"] = "Locked";
                        lab["AssessClass"] = "sess-card test locked";
                        lab["AssessUrl"] = "#";
                    }
                }
            }

            rptLabs.DataSource = labs;
            rptLabs.DataBind();
        }

        // build the row of session cards for one lab
        protected void rptLabs_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView lab = (DataRowView)e.Item.DataItem;
            int kid = Current.UserId;
            int labId = Convert.ToInt32(lab["LabId"]);
            string theme = lab["ThemeClass"].ToString();

            DataTable sessions = Db.GetTable(
                "SELECT SessionId, Title, Type, IconName FROM Sessions WHERE LabId=@l ORDER BY OrderNo",
                Db.P("@l", labId));
            sessions.Columns.Add("Done", typeof(bool));
            sessions.Columns.Add("CanOpen", typeof(bool));
            sessions.Columns.Add("CardClass", typeof(string));
            sessions.Columns.Add("Url", typeof(string));

            foreach (DataRow s in sessions.Rows)
            {
                int sid = Convert.ToInt32(s["SessionId"]);
                if (s["IconName"] == DBNull.Value || s["IconName"].ToString() == "")
                    s["IconName"] = s["Type"].ToString() == "activeCooking" ? "shallow-pan-of-food" : "raised-hand";

                bool canOpen = Gamification.CanKidOpenSession(kid, sid);
                s["Done"] = Gamification.IsSessionDone(kid, sid);
                s["CanOpen"] = canOpen;
                s["CardClass"] = "sess-card " + theme + (canOpen ? "" : " locked");
                s["Url"] = canOpen ? ResolveUrl("~/Kid/Session.aspx?id=" + sid) : "#";
            }

            Repeater rptSessions = (Repeater)e.Item.FindControl("rptSessions");
            rptSessions.DataSource = sessions;
            rptSessions.DataBind();
        }
    }
}
