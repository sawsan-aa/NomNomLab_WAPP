using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.Kid
{
    public partial class Path : Page
    {
        public void Page_Load(object sender, EventArgs e)
        {
            int kid = Current.UserId;

            // certificate banner if all four labs are done
            pnlCert.Visible = Gamification.AllLabsPassed(kid);

            // lessons an admin unlocked just for this kid
            DataTable special = Db.GetTable(
                "SELECT s.SessionId, s.Title FROM KidUnlocks u JOIN Sessions s ON u.SessionId = s.SessionId " +
                "WHERE u.KidId=@k ORDER BY s.Title", Db.P("@k", kid));
            if (special.Rows.Count > 0)
            {
                pnlUnlocked.Visible = true;
                rptUnlocked.DataSource = special;
                rptUnlocked.DataBind();
            }

            // the four labs, with the extra columns the page shows
            DataTable labs = Db.GetTable(
                "SELECT LabId, Title, Description, IconName FROM Labs ORDER BY OrderNo");
            labs.Columns.Add("Unlocked", typeof(bool));
            labs.Columns.Add("Passed", typeof(bool));
            labs.Columns.Add("CardClass", typeof(string));
            labs.Columns.Add("Progress", typeof(string));
            labs.Columns.Add("LabUrl", typeof(string));

            int n = 0;
            foreach (DataRow lab in labs.Rows)
            {
                n++;
                int labId = Convert.ToInt32(lab["LabId"]);
                bool unlocked = Gamification.IsLabUnlocked(kid, labId);

                int total = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(*) FROM Sessions WHERE LabId=@l", Db.P("@l", labId)));
                int done = Convert.ToInt32(Db.GetValue(
                    "SELECT COUNT(DISTINCT p.SessionId) FROM Progress p JOIN Sessions s ON p.SessionId=s.SessionId " +
                    "WHERE p.KidId=@k AND s.LabId=@l AND p.Status='completed'",
                    Db.P("@k", kid), Db.P("@l", labId)));

                lab["Unlocked"] = unlocked;
                lab["Passed"] = Gamification.LabAssessmentPassed(kid, labId);
                lab["Progress"] = done + " / " + total;
                lab["LabUrl"] = ResolveUrl("~/Kid/Lab.aspx?id=" + labId);

                if (unlocked)
                {
                    lab["CardClass"] = "lab lab-" + (((n - 1) % 4) + 1);   // soft colour per lab
                }
                else
                {
                    lab["CardClass"] = "lab locked";
                    lab["IconName"] = "lock";   // show a padlock instead of the lab icon
                }
            }

            rptLabs.DataSource = labs;
            rptLabs.DataBind();
        }
    }
}
