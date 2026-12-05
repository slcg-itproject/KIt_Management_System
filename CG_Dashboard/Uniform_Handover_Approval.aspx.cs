using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Handover_Approval : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack) BindRequests();
        }

        private void BindRequests()
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"SELECT HandoverID,HandoverReference,FullName,Station,SubmittedDate
FROM dbo.Uniform_Handover_Master WHERE DivisionalOfficerNIC=@nic
AND OfficerCategory=0 AND Status='Pending Divisional Officer Approval'
AND EXISTS (SELECT 1 FROM dbo.AuthorizationPersonnel a
            WHERE a.NationalID=@nic AND a.Status='Active')
ORDER BY SubmittedDate", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@nic", Convert.ToString(Session["NIC_Number"]));
                var table = new DataTable(); adapter.Fill(table);
                gvRequests.DataSource = table; gvRequests.DataBind();
            }
        }

        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string decision = e.CommandName == "ApproveHandover" ? "Approved" :
                e.CommandName == "RejectHandover" ? "Rejected" :
                e.CommandName == "CorrectHandover" ? "Returned for Correction" : null;
            if (decision == null) return;
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            int rowIndex;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out rowIndex) ||
                rowIndex < 0 || rowIndex >= gvRequests.Rows.Count) return;
            long id = Convert.ToInt64(gvRequests.DataKeys[rowIndex].Value);
            var remarksControl = gvRequests.Rows[rowIndex].FindControl("txtRemarks") as TextBox;
            string remarks = remarksControl == null ? "" : remarksControl.Text.Trim();
            if (decision != "Approved" && remarks.Length == 0)
            { Show("Enter remarks for a rejection or correction.", false); return; }
            string nic = Convert.ToString(Session["NIC_Number"]);
            string newStatus = decision == "Approved" ? "Forwarded to Kit Stores" : decision;
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    using (var cmd = new SqlCommand(@"UPDATE dbo.Uniform_Handover_Master
SET Status=@next,UpdatedBy=@nic,UpdatedDate=SYSUTCDATETIME()
WHERE HandoverID=@id AND DivisionalOfficerNIC=@nic AND OfficerCategory=0
AND Status='Pending Divisional Officer Approval'
AND EXISTS (SELECT 1 FROM dbo.AuthorizationPersonnel a
            WHERE a.NationalID=@nic AND a.Status='Active')", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@next", newStatus);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@id", id);
                        if (cmd.ExecuteNonQuery() != 1)
                        { tx.Rollback(); Show("This handover is no longer available for your approval.", false); BindRequests(); return; }
                    }
                    using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Handover_Approval
(HandoverID,Decision,Remarks,DecidedBy) VALUES (@id,@decision,@remarks,@nic);
INSERT dbo.Uniform_Handover_Audit_Log
(HandoverID,ActionType,PreviousStatus,NewStatus,Remarks,PerformedBy)
VALUES (@id,@decision,'Pending Divisional Officer Approval',@next,@remarks,@nic)", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@decision", decision);
                        cmd.Parameters.AddWithValue("@next", newStatus);
                        cmd.Parameters.AddWithValue("@remarks", remarks);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
            Show("Decision recorded.", true);
            BindRequests();
        }

        private void Show(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
        }
    }
}
