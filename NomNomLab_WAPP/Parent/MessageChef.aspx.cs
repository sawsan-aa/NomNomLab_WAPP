using System;
using System.Data;
using System.Web.UI;

namespace NomNomLab_WAPP.Parent
{
    public partial class MessageChef : Page
    {

        public void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindHistory();
            }
        }

        public void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Db.Run("INSERT INTO Messages (FromUserId, FromRole, ToRole, Kind, Subject, Body, Status) " +
                   "VALUES (@u,'parent','chef',@k,@s,@b,'unread')",
                Db.P("@u", Current.UserId),
                Db.P("@k", ddlKind.SelectedValue),
                Db.P("@s", txtSubject.Text.Trim()),
                Db.P("@b", txtBody.Text.Trim()));

            txtSubject.Text = "";
            txtBody.Text = "";
            lblSent.Visible = true;
            BindHistory();
        }

        private void BindHistory()
        {
            DataTable msgs = Db.GetTable(
                "SELECT Subject, Body, Reply, Status, CreatedAt FROM Messages WHERE FromUserId=@u ORDER BY CreatedAt DESC",
                Db.P("@u", Current.UserId));

            if (msgs.Rows.Count == 0)
            {
                lblNoMsgs.Visible = true;
                rptHistory.Visible = false;
                return;
            }

            lblNoMsgs.Visible = false;
            rptHistory.Visible = true;
            rptHistory.DataSource = msgs;
            rptHistory.DataBind();
        }
    }
}
