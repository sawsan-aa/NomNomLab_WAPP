using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NomNomLab_WAPP.Admin
{
    public partial class Lessons : Page
    {
        protected GridView gvLabs;
        protected GridView gvSessions;
        protected HiddenField hidLabId;
        protected Label lblPick;
        protected TextBox txtLabTitle;
        protected TextBox txtLabOrder;
        protected CustomValidator cvOrder;
        protected Button btnSaveLab;
        protected Label lblLabSaved;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLabs();
                BindSessions();
            }
        }

        private void BindLabs()
        {
            gvLabs.DataSource = Db.GetTable("SELECT LabId, Title, OrderNo, LockedByAdmin FROM Labs ORDER BY OrderNo");
            gvLabs.DataBind();
        }

        private void BindSessions()
        {
            gvSessions.DataSource = Db.GetTable(
                "SELECT s.SessionId, s.Title, s.OrderNo, s.LockedByAdmin, l.Title AS LabTitle " +
                "FROM Sessions s JOIN Labs l ON s.LabId = l.LabId ORDER BY l.OrderNo, s.OrderNo");
            gvSessions.DataBind();
        }

        // ----- labs -----
        protected void gvLabs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleLab")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Db.Run("UPDATE Labs SET LockedByAdmin = CASE WHEN LockedByAdmin=1 THEN 0 ELSE 1 END WHERE LabId=@id",
                    Db.P("@id", id));
                BindLabs();
            }
        }

        protected void gvLabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            int labId = Convert.ToInt32(gvLabs.SelectedDataKey.Value);
            DataTable l = Db.GetTable("SELECT Title, OrderNo FROM Labs WHERE LabId=@id", Db.P("@id", labId));
            if (l.Rows.Count > 0)
            {
                hidLabId.Value = labId.ToString();
                txtLabTitle.Text = l.Rows[0]["Title"].ToString();
                txtLabOrder.Text = l.Rows[0]["OrderNo"].ToString();
            }
        }

        // unique order check (a different lab must not already use this order)
        protected void cvOrder_ServerValidate(object source, ServerValidateEventArgs args)
        {
            int order;
            if (!int.TryParse(txtLabOrder.Text, out order)) { args.IsValid = true; return; }

            int currentId = hidLabId.Value == "" ? 0 : Convert.ToInt32(hidLabId.Value);
            int clash = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM Labs WHERE OrderNo=@o AND LabId<>@id",
                Db.P("@o", order), Db.P("@id", currentId)));
            args.IsValid = clash == 0;
        }

        protected void btnSaveLab_Click(object sender, EventArgs e)
        {
            if (hidLabId.Value == "")
            {
                lblPick.Visible = true;
                return;
            }
            if (!Page.IsValid) return;

            Db.Run("UPDATE Labs SET Title=@t, OrderNo=@o WHERE LabId=@id",
                Db.P("@t", txtLabTitle.Text.Trim()),
                Db.P("@o", Convert.ToInt32(txtLabOrder.Text)),
                Db.P("@id", Convert.ToInt32(hidLabId.Value)));

            lblLabSaved.Visible = true;
            BindLabs();
        }

        // ----- sessions -----
        protected void gvSessions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleSession")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Db.Run("UPDATE Sessions SET LockedByAdmin = CASE WHEN LockedByAdmin=1 THEN 0 ELSE 1 END WHERE SessionId=@id",
                    Db.P("@id", id));
                BindSessions();
            }
        }
    }
}
