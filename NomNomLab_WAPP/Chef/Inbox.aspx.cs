using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Chef
{
    public partial class Inbox : Page
    {
        protected GridView gvMsgs;
        protected Label lblDone;
        protected Panel pnlMsg;
        protected Literal litSubject;
        protected Literal litBody;
        protected HiddenField hidMsg;
        protected TextBox txtReply;
        protected Button btnReply;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMsgs();
            }
        }

        private void BindMsgs()
        {
            gvMsgs.DataSource = Db.GetTable(
                "SELECT m.MessageId, u.Name AS FromName, m.Kind, m.Subject, m.Status " +
                "FROM Messages m JOIN Users u ON m.FromUserId=u.UserId " +
                "WHERE m.ToRole='chef' ORDER BY m.CreatedAt DESC");
            gvMsgs.DataBind();
        }

        protected void gvMsgs_SelectedIndexChanged(object sender, EventArgs e)
        {
            int msgId = Convert.ToInt32(gvMsgs.SelectedDataKey.Value);
            DataTable m = Db.GetTable("SELECT Subject, Body, Reply FROM Messages WHERE MessageId=@m", Db.P("@m", msgId));
            if (m.Rows.Count == 0) return;

            hidMsg.Value = msgId.ToString();
            litSubject.Text = HttpUtility.HtmlEncode(m.Rows[0]["Subject"].ToString());
            litBody.Text = HttpUtility.HtmlEncode(m.Rows[0]["Body"].ToString());
            txtReply.Text = m.Rows[0]["Reply"] == DBNull.Value ? "" : m.Rows[0]["Reply"].ToString();
            pnlMsg.Visible = true;

            // opening it counts as reading it
            Db.Run("UPDATE Messages SET Status='read' WHERE MessageId=@m AND Status='unread'", Db.P("@m", msgId));
        }

        protected void btnReply_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Db.Run("UPDATE Messages SET Reply=@r, Status='replied' WHERE MessageId=@m",
                Db.P("@r", txtReply.Text.Trim()),
                Db.P("@m", Convert.ToInt32(hidMsg.Value)));

            pnlMsg.Visible = false;
            lblDone.Visible = true;
            BindMsgs();
        }
    }
}
