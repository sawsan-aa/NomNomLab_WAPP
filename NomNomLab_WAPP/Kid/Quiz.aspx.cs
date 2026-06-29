using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Quiz : Page
    {
        protected Literal litTitle;
        protected Panel pnlQuiz;
        protected Literal litQuestions;
        protected Label lblErr;
        protected Button btnSubmit;
        protected Panel pnlResult;
        protected Literal litResult;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!GuardAndLoad()) return;
                BuildQuestions();
            }
        }

        private int QuizId
        {
            get
            {
                int id;
                int.TryParse(Request.QueryString["quiz"], out id);
                return id;
            }
        }

        // make sure this kid is allowed to take this quiz, and set the title
        private bool GuardAndLoad()
        {
            int kid = Current.UserId;
            DataTable q = Db.GetTable(
                "SELECT Title, SessionId, LabId, IsLabAssessment FROM Quizzes WHERE QuizId=@q",
                Db.P("@q", QuizId));
            if (q.Rows.Count == 0)
            {
                Response.Redirect("~/Kid/Path.aspx");
                return false;
            }

            DataRow row = q.Rows[0];
            litTitle.Text = HttpUtility.HtmlEncode(row["Title"].ToString());

            // work out which lab this quiz belongs to and check it is unlocked
            int labId = 0;
            if (row["LabId"] != DBNull.Value)
            {
                labId = Convert.ToInt32(row["LabId"]);
            }
            else if (row["SessionId"] != DBNull.Value)
            {
                int sid = Convert.ToInt32(row["SessionId"]);
                labId = Convert.ToInt32(Db.GetValue("SELECT LabId FROM Sessions WHERE SessionId=@s", Db.P("@s", sid)));
            }

            if (labId > 0 && !Gamification.IsLabUnlocked(kid, labId))
            {
                Response.Redirect("~/Kid/Path.aspx");
                return false;
            }

            // the lab assessment can only be taken after every session is done
            if (Convert.ToBoolean(row["IsLabAssessment"]) && labId > 0 && !Gamification.AllSessionsDone(kid, labId))
            {
                Response.Redirect("~/Kid/Lab.aspx?id=" + labId);
                return false;
            }

            return true;
        }

        private void BuildQuestions()
        {
            DataTable qs = Db.GetTable(
                "SELECT QuestionId, Text, Options FROM QuizQuestions WHERE QuizId=@q ORDER BY QuestionId",
                Db.P("@q", QuizId));

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in qs.Rows)
            {
                int qid = Convert.ToInt32(row["QuestionId"]);
                string text = HttpUtility.HtmlEncode(row["Text"].ToString());
                string[] options = row["Options"].ToString().Split('|');

                sb.Append("<div class='question'>");
                sb.Append("<p><b>" + text + "</b></p>");
                for (int i = 0; i < options.Length; i++)
                {
                    string opt = HttpUtility.HtmlEncode(options[i]);
                    sb.Append("<label><input type='radio' name='q" + qid + "' value='" + i + "' /> " + opt + "</label>");
                }
                sb.Append("</div>");
            }
            litQuestions.Text = sb.ToString();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            DataTable qs = Db.GetTable(
                "SELECT QuestionId, Text, Options, CorrectIndex, Explanation FROM QuizQuestions WHERE QuizId=@q ORDER BY QuestionId",
                Db.P("@q", QuizId));

            // first check every question was answered
            foreach (DataRow row in qs.Rows)
            {
                int qid = Convert.ToInt32(row["QuestionId"]);
                if (string.IsNullOrEmpty(Request.Form["q" + qid]))
                {
                    lblErr.Text = "Please answer every question before submitting.";
                    return;
                }
            }

            int total = qs.Rows.Count;
            int correct = 0;
            StringBuilder review = new StringBuilder();

            foreach (DataRow row in qs.Rows)
            {
                int qid = Convert.ToInt32(row["QuestionId"]);
                int correctIndex = Convert.ToInt32(row["CorrectIndex"]);
                int chosen = Convert.ToInt32(Request.Form["q" + qid]);
                string[] options = row["Options"].ToString().Split('|');

                bool right = chosen == correctIndex;
                if (right) correct++;

                review.Append("<div class='question'>");
                review.Append("<p><b>" + HttpUtility.HtmlEncode(row["Text"].ToString()) + "</b></p>");
                review.Append("<p>" + (right ? Ico.File("tick") + " Correct!" : "The answer was: " +
                    HttpUtility.HtmlEncode(options[correctIndex])) + "</p>");
                if (row["Explanation"] != DBNull.Value)
                {
                    review.Append("<p class='muted'>" + HttpUtility.HtmlEncode(row["Explanation"].ToString()) + "</p>");
                }
                review.Append("</div>");
            }

            int score = (int)Math.Round(100.0 * correct / total);

            int passMark = Convert.ToInt32(Db.GetValue("SELECT PassMark FROM Quizzes WHERE QuizId=@q", Db.P("@q", QuizId)));
            bool passed = score >= passMark;

            Gamification.RecordQuiz(kid, QuizId, score, passed);

            // build the result screen
            StringBuilder res = new StringBuilder();
            res.Append("<div class='card center'>");
            res.Append("<h2>" + (passed ? "You passed! " + Ico.File("star") : "Keep trying!") + "</h2>");
            res.Append("<p style='font-size:24px'>Score: " + score + "%</p>");
            res.Append("</div>");
            res.Append(review.ToString());

            // where to go next
            string back = NextLink();
            res.Append("<p>");
            if (!passed)
            {
                res.Append("<a class='btn' href='" + ResolveUrl("~/Kid/Quiz.aspx?quiz=" + QuizId) + "'>Try again</a> ");
            }
            res.Append("<a class='btn grey' href='" + back + "'>Continue</a>");
            res.Append("</p>");

            litResult.Text = res.ToString();
            pnlQuiz.Visible = false;
            pnlResult.Visible = true;
        }

        private string NextLink()
        {
            DataTable q = Db.GetTable("SELECT SessionId, LabId FROM Quizzes WHERE QuizId=@q", Db.P("@q", QuizId));
            DataRow row = q.Rows[0];
            if (row["SessionId"] != DBNull.Value)
            {
                int sid = Convert.ToInt32(row["SessionId"]);
                object labId = Db.GetValue("SELECT LabId FROM Sessions WHERE SessionId=@s", Db.P("@s", sid));
                return ResolveUrl("~/Kid/Lab.aspx?id=" + Convert.ToInt32(labId));
            }
            return ResolveUrl("~/Kid/Path.aspx");
        }
    }
}
