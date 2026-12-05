using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Handover : Page
    {
        private readonly string dash = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private readonly string hrms = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        private string Nic { get { return Convert.ToString(Session["NIC_Number"]); } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Nic)) { Response.Redirect("~/UserLogin.aspx"); return; }
            if (!IsPostBack)
            {
                try { LoadPage(); }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Uniform handover page: " + ex);
                    Show(ex is InvalidOperationException ? ex.Message : "Unable to load your uniform handover.", false);
                    btnSubmit.Visible = false;
                }
            }
        }

        private void LoadPage()
        {
            var person = GetPerson();
            lblPerson.Text = Server.HtmlEncode(Convert.ToString(person["SLCG_ID_TYPE"]) +
                Convert.ToString(person["OCGN_SLCG_number"]) + " | " +
                Convert.ToString(person["FULL_NAME"]) + " | " + Convert.ToString(person["RANK_RATE"]) +
                " | " + Convert.ToString(person["BRANCH"]) + " | " +
                Convert.ToString(person["BASE"]) + " / " + Convert.ToString(person["Station"]));

            using (var con = new SqlConnection(dash))
            {
                con.Open();
                using (var cmd = new SqlCommand(@"SELECT HandoverID,HandoverReference
FROM dbo.Uniform_Handover_Master WHERE PersonnelNIC=@nic AND Status='Returned for Correction'
ORDER BY HandoverID DESC", con))
                {
                    cmd.Parameters.AddWithValue("@nic", Nic);
                    using (var reader = cmd.ExecuteReader())
                    {
                        ddlCorrection.DataSource = reader;
                        ddlCorrection.DataTextField = "HandoverReference";
                        ddlCorrection.DataValueField = "HandoverID";
                        ddlCorrection.DataBind();
                    }
                    ddlCorrection.Items.Insert(0, new ListItem("New handover", ""));
                }
                using (var cmd = new SqlCommand(@"
WITH issued AS (
    SELECT ii.SizeID,SUM(ii.IssuedQuantity) AS Qty
    FROM dbo.Uniform_Issue ui JOIN dbo.Uniform_Issue_Items ii
      ON ui.IssueReferenceID=ii.IssueReferenceID
    WHERE ui.NICNumber=@nic AND ui.IssueStatus='Issued'
    GROUP BY ii.SizeID
), returned AS (
    SELECT d.SizeID,SUM(d.RequestedQuantity) AS Qty
    FROM dbo.Uniform_Handover_Master h JOIN dbo.Uniform_Handover_Details d ON d.HandoverID=h.HandoverID
    WHERE h.PersonnelNIC=@nic AND h.Status NOT IN ('Rejected','Returned for Correction','Superseded')
    GROUP BY d.SizeID
)
SELECT i.SizeID,s.KitGroup,s.KitSize,i.Qty AS IssuedQuantity,
    ISNULL(r.Qty,0) AS ReturnedQuantity,i.Qty-ISNULL(r.Qty,0) AS AvailableQuantity
FROM issued i JOIN dbo.UniformSizes s ON s.SizeID=i.SizeID
LEFT JOIN returned r ON r.SizeID=i.SizeID
WHERE i.Qty>ISNULL(r.Qty,0) ORDER BY s.KitGroup,s.KitSize", con))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@nic", Nic);
                    var table = new DataTable(); adapter.Fill(table);
                    gvItems.DataSource = table; gvItems.DataBind();
                }
                using (var cmd = new SqlCommand(@"SELECT HandoverReference,SubmittedDate,Status
FROM dbo.Uniform_Handover_Master WHERE PersonnelNIC=@nic ORDER BY HandoverID DESC", con))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@nic", Nic);
                    var table = new DataTable(); adapter.Fill(table);
                    gvHistory.DataSource = table; gvHistory.DataBind();
                }
            }
        }

        private DataRow GetPerson()
        {
            using (var con = new SqlConnection(hrms))
            using (var cmd = new SqlCommand(@"SELECT TOP 1 NATIONAL_ID,OFFICIAL_NO_Navy,FULL_NAME,RANK_RATE,
SLCG_ID_TYPE,OCGN_SLCG_number,BRANCH,BASE,Station
FROM dbo.SLCG_Person WHERE NATIONAL_ID=@nic", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@nic", Nic);
                var table = new DataTable(); adapter.Fill(table);
                if (table.Rows.Count != 1) throw new InvalidOperationException("Your personnel record could not be found.");
                return table.Rows[0];
            }
        }

        private sealed class Selection
        {
            public int SizeID;
            public int Quantity;
            public string Remarks;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx"); return;
            }
            var selections = new List<Selection>();
            foreach (GridViewRow row in gvItems.Rows)
            {
                var quantity = row.FindControl("txtQuantity") as TextBox;
                var remarks = row.FindControl("txtRemarks") as TextBox;
                int count;
                if (quantity == null || !int.TryParse(quantity.Text, out count) || count < 0)
                { Show("Enter a valid nonnegative quantity for every item.", false); return; }
                if (count > 0) selections.Add(new Selection { SizeID = Convert.ToInt32(gvItems.DataKeys[row.RowIndex].Value),
                    Quantity = count, Remarks = remarks == null ? "" : remarks.Text.Trim() });
            }
            if (selections.Count == 0) { Show("Select at least one item to return.", false); return; }
            long correctionId = 0;
            if (!string.IsNullOrEmpty(ddlCorrection.SelectedValue) &&
                !long.TryParse(ddlCorrection.SelectedValue, out correctionId))
            { Show("Select a valid request to correct.", false); return; }

            try
            {
                var person = GetPerson();
                bool officer = SLCGPersonnelHelper.IsOfficer(Convert.ToString(person["SLCG_ID_TYPE"]));
                string officerNic = null;
                using (var con = new SqlConnection(dash))
                {
                    con.Open();
                    using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        var reference = "UHO-" + Guid.NewGuid().ToString("N").Substring(0, 20).ToUpperInvariant();
                        if (correctionId > 0)
                        {
                            using (var cmd = new SqlCommand(@"UPDATE dbo.Uniform_Handover_Master
SET Status='Superseded',UpdatedBy=@nic,UpdatedDate=SYSUTCDATETIME()
WHERE HandoverID=@old AND PersonnelNIC=@nic AND Status='Returned for Correction'", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@old", correctionId);
                                cmd.Parameters.AddWithValue("@nic", Nic);
                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The selected correction request is no longer available.");
                            }
                            using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Handover_Audit_Log
(HandoverID,ActionType,PreviousStatus,NewStatus,Remarks,PerformedBy)
VALUES (@old,'Resubmitted','Returned for Correction','Superseded',@reference,@nic)", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@old", correctionId);
                                cmd.Parameters.AddWithValue("@reference", reference);
                                cmd.Parameters.AddWithValue("@nic", Nic);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        if (!officer)
                        {
                            using (var cmd = new SqlCommand(@"SELECT TOP 1 r.DivisionalOfficerNIC
FROM dbo.Uniform_Request r JOIN dbo.AuthorizationPersonnel a
 ON a.NationalID=r.DivisionalOfficerNIC AND a.Status='Active'
WHERE r.NICNumber=@nic AND r.DivisionalOfficerNIC IS NOT NULL
ORDER BY r.RequestDate DESC", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@nic", Nic);
                                officerNic = Convert.ToString(cmd.ExecuteScalar());
                            }
                            if (string.IsNullOrWhiteSpace(officerNic))
                                throw new InvalidOperationException("No active Divisional Officer is linked to your uniform request. Contact Kit Stores.");
                        }
                        foreach (var item in selections)
                        {
                            using (var cmd = new SqlCommand(@"
SELECT ISNULL((SELECT SUM(ii.IssuedQuantity) FROM dbo.Uniform_Issue ui WITH (UPDLOCK,HOLDLOCK)
 JOIN dbo.Uniform_Issue_Items ii ON ii.IssueReferenceID=ui.IssueReferenceID
 WHERE ui.NICNumber=@nic AND ui.IssueStatus='Issued' AND ii.SizeID=@size),0)
-ISNULL((SELECT SUM(d.RequestedQuantity) FROM dbo.Uniform_Handover_Master h WITH (UPDLOCK,HOLDLOCK)
 JOIN dbo.Uniform_Handover_Details d ON d.HandoverID=h.HandoverID
 WHERE h.PersonnelNIC=@nic AND h.Status NOT IN ('Rejected','Returned for Correction','Superseded')
 AND d.SizeID=@size),0)", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@nic", Nic);
                                cmd.Parameters.AddWithValue("@size", item.SizeID);
                                if (Convert.ToInt32(cmd.ExecuteScalar()) < item.Quantity)
                                    throw new InvalidOperationException("The requested quantity exceeds your remaining issued quantity.");
                            }
                        }
                        string status = officer ? "Forwarded to Kit Stores" : "Pending Divisional Officer Approval";
                        long handoverId;
                        using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Handover_Master
(HandoverReference,PersonnelNIC,OfficialNo,FullName,RankRate,Station,Division,OfficerCategory,
 DivisionalOfficerNIC,CorrectionOfHandoverID,Status,CreatedBy)
OUTPUT INSERTED.HandoverID VALUES
(@ref,@nic,@official,@name,@rank,@station,@division,@officer,@do,@correction,@status,@nic)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.Parameters.AddWithValue("@nic", Nic);
                            cmd.Parameters.AddWithValue("@official", Convert.ToString(person["OFFICIAL_NO_Navy"]));
                            cmd.Parameters.AddWithValue("@name", Convert.ToString(person["FULL_NAME"]));
                            cmd.Parameters.AddWithValue("@rank", Convert.ToString(person["RANK_RATE"]));
                            cmd.Parameters.AddWithValue("@station", Convert.ToString(person["Station"]));
                            cmd.Parameters.AddWithValue("@division", Convert.ToString(person["BASE"]));
                            cmd.Parameters.AddWithValue("@officer", officer);
                            cmd.Parameters.AddWithValue("@do", (object)officerNic ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@correction", correctionId > 0 ? (object)correctionId : DBNull.Value);
                            cmd.Parameters.AddWithValue("@status", status);
                            handoverId = Convert.ToInt64(cmd.ExecuteScalar());
                        }
                        foreach (var item in selections)
                        {
                            using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Handover_Details
(HandoverID,SizeID,RequestedQuantity,Remarks) VALUES (@h,@s,@q,@r)", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@h", handoverId);
                                cmd.Parameters.AddWithValue("@s", item.SizeID);
                                cmd.Parameters.AddWithValue("@q", item.Quantity);
                                cmd.Parameters.AddWithValue("@r", item.Remarks);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Handover_Audit_Log
(HandoverID,ActionType,NewStatus,PerformedBy) VALUES (@h,'Submitted',@s,@nic)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@h", handoverId);
                            cmd.Parameters.AddWithValue("@s", status);
                            cmd.Parameters.AddWithValue("@nic", Nic);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                        Show("Handover submitted. Reference: " + reference, true);
                    }
                }
                LoadPage();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Uniform handover submission: " + ex);
                Show(ex is InvalidOperationException ? ex.Message : "Handover could not be submitted. Please try again.", false);
            }
        }

        private void Show(string text, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(text);
            lblMessage.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
        }
    }
}
