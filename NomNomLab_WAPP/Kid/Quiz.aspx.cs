using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Kid
{
    public partial class Quiz : Page
    {

        public void Page_Load(object sender, EventArgs e)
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
            rptQuestions.DataSource = qs;
            rptQuestions.DataBind();
        }

        // fill one question's radio buttons from its pipe-separated Options
        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            DataRowView row = (DataRowView)e.Item.DataItem;
            string[] options = row["Options"].ToString().Split('|');
            RadioButtonList rbl = (RadioButtonList)e.Item.FindControl("rblOptions");
            for (int i = 0; i < options.Length; i++)
            {
                rbl.Items.Add(new ListItem(options[i], i.ToString()));
            }
        }

        public void btnSubmit_Click(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            DataTable qs = Db.GetTable(
                "SELECT QuestionId, Text, Options, CorrectIndex, Explanation FROM QuizQuestions WHERE QuizId=@q ORDER BY QuestionId",
                Db.P("@q", QuizId));

            // first check every question was answered
            foreach (RepeaterItem item in rptQuestions.Items)
            {
                RadioButtonList rbl = (RadioButtonList)item.FindControl("rblOptions");
                if (rbl.SelectedIndex < 0)
                {
                    lblErr.Text = "Please answer every question before submitting.";
                    return;
                }
            }

            int total = qs.Rows.Count;
            int correct = 0;

            DataTable review = new DataTable();
            review.Columns.Add("QText", typeof(string));
            review.Columns.Add("Right", typeof(bool));
            review.Columns.Add("Answer", typeof(string));
            review.Columns.Add("Explanation", typeof(string));

            for (int i = 0; i < total; i++)
            {
                DataRow row = qs.Rows[i];
                RadioButtonList rbl = (RadioButtonList)rptQuestions.Items[i].FindControl("rblOptions");
                int chosen = rbl.SelectedIndex;
                int correctIndex = Convert.ToInt32(row["CorrectIndex"]);
                string[] options = row["Options"].ToString().Split('|');

                bool right = chosen == correctIndex;
                if (right) correct++;

                DataRow rr = review.NewRow();
                rr["QText"] = row["Text"].ToString();
                rr["Right"] = right;
                rr["Answer"] = options[correctIndex];
                rr["Explanation"] = row["Explanation"] == DBNull.Value ? "" : row["Explanation"].ToString();
                review.Rows.Add(rr);
            }

            int score = (int)Math.Round(100.0 * correct / total);
            int passMark = Convert.ToInt32(Db.GetValue("SELECT PassMark FROM Quizzes WHERE QuizId=@q", Db.P("@q", QuizId)));
            bool passed = score >= passMark;

            Gamification.RecordQuiz(kid, QuizId, score, passed);

            // result screen
            lblResultHead.Text = passed ? "You passed!" : "Keep trying!";
            imgPassStar.Visible = passed;
            lblScore.Text = score.ToString();
            rptReview.DataSource = review;
            rptReview.DataBind();

            if (!passed)
            {
                lnkTryAgain.Visible = true;
                lnkTryAgain.NavigateUrl = ResolveUrl("~/Kid/Quiz.aspx?quiz=" + QuizId);
            }
            lnkContinue.NavigateUrl = NextLink();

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
