using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Parent
{
    public partial class MessageChef : Page
    {
        protected DropDownList ddlKind;
        protected TextBox txtSubject;
        protected TextBox txtBody;
        protected Button btnSend;
        protected Label lblSent;
        protected Literal litHistory;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindHistory();
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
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
                litHistory.Text = "<p class='muted'>You have not sent any messages yet.</p>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (DataRow m in msgs.Rows)
            {
                sb.Append("<div class='card'>");
                sb.Append("<b>" + HttpUtility.HtmlEncode(m["Subject"].ToString()) + "</b>");
                sb.Append("<p>" + HttpUtility.HtmlEncode(m["Body"].ToString()) + "</p>");
                if (m["Reply"] != DBNull.Value && m["Reply"].ToString() != "")
                {
                    sb.Append("<p class='ok'>" + Ico.File("cook_Male") + " Chef replied: " + HttpUtility.HtmlEncode(m["Reply"].ToString()) + "</p>");
                }
                else
                {
                    sb.Append("<p class='muted'>No reply yet.</p>");
                }
                sb.Append("</div>");
            }
            litHistory.Text = sb.ToString();
        }
    }
}
