using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Handover_Inspection : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack) { BindHandovers(); BindItems(); }
        }

        private void BindHandovers()
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"SELECT HandoverID,HandoverReference+' | '+ISNULL(FullName,'') AS DisplayName
FROM dbo.Uniform_Handover_Master WHERE Status='Forwarded to Kit Stores'
ORDER BY SubmittedDate", con))
            {
                con.Open();
                ddlHandover.DataSource = cmd.ExecuteReader();
                ddlHandover.DataTextField = "DisplayName";
                ddlHandover.DataValueField = "HandoverID";
                ddlHandover.DataBind();
                ddlHandover.Items.Insert(0, new ListItem("Select handover", ""));
            }
        }

        protected void ddlHandover_SelectedIndexChanged(object sender, EventArgs e) { BindItems(); }

        private void BindItems()
        {
            gvItems.DataSource = null; gvItems.DataBind(); lblPerson.Text = "";
            long id;
            if (!long.TryParse(ddlHandover.SelectedValue, out id)) return;
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand(@"SELECT PersonnelNIC,OfficialNo,FullName,RankRate,Division,Station
FROM dbo.Uniform_Handover_Master WHERE HandoverID=@id AND Status='Forwarded to Kit Stores'", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.Read()) lblPerson.Text = Server.HtmlEncode(
                            Convert.ToString(reader[0]) + " | " + Convert.ToString(reader[1]) + " | " +
                            Convert.ToString(reader[2]) + " | " + Convert.ToString(reader[3]) + " | " +
                            Convert.ToString(reader[4]) + " / " + Convert.ToString(reader[5]));
                }
                using (var cmd = new SqlCommand(@"SELECT d.HandoverDetailID,s.KitGroup,s.KitSize,d.RequestedQuantity
FROM dbo.Uniform_Handover_Details d JOIN dbo.UniformSizes s ON s.SizeID=d.SizeID
JOIN dbo.Uniform_Handover_Master h ON h.HandoverID=d.HandoverID
WHERE d.HandoverID=@id AND h.Status='Forwarded to Kit Stores'
ORDER BY s.KitGroup,s.KitSize", con))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    var table = new DataTable(); adapter.Fill(table);
                    gvItems.DataSource = table; gvItems.DataBind();
                }
            }
        }

        private sealed class Inspection
        {
            public long DetailId;
            public int Reusable;
            public int Destroyed;
            public string Remarks;
        }

        protected void btnComplete_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            long id;
            if (!long.TryParse(ddlHandover.SelectedValue, out id) || gvItems.Rows.Count == 0)
            { Show("Select a handover to inspect.", false); return; }
            var entries = new List<Inspection>();
            foreach (GridViewRow row in gvItems.Rows)
            {
                var reusable = row.FindControl("txtReusable") as TextBox;
                var destroyed = row.FindControl("txtDestroyed") as TextBox;
                var remarks = row.FindControl("txtRemarks") as TextBox;
                int good, bad;
                if (reusable == null || destroyed == null || !int.TryParse(reusable.Text, out good) ||
                    !int.TryParse(destroyed.Text, out bad) || good < 0 || bad < 0)
                { Show("Enter valid nonnegative inspection quantities.", false); return; }
                entries.Add(new Inspection { DetailId = Convert.ToInt64(gvItems.DataKeys[row.RowIndex].Value),
                    Reusable = good, Destroyed = bad, Remarks = remarks == null ? "" : remarks.Text.Trim() });
            }
            string nic = Convert.ToString(Session["NIC_Number"]);
            try
            {
                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (var cmd = new SqlCommand(@"UPDATE dbo.Uniform_Handover_Master
SET Status='Inspection Pending',UpdatedBy=@nic,UpdatedDate=SYSUTCDATETIME()
WHERE HandoverID=@id AND Status='Forwarded to Kit Stores'", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@nic", nic);
                            cmd.Parameters.AddWithValue("@id", id);
                            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("This handover is no longer pending.");
                        }
                        using (var cmd = new SqlCommand(@"SELECT COUNT(*) FROM dbo.Uniform_Handover_Details
WHERE HandoverID=@id", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != entries.Count)
                                throw new InvalidOperationException("The inspection must include every item in the handover.");
                        }
                        foreach (var item in entries)
                        {
                            int sizeId, requested;
                            using (var cmd = new SqlCommand(@"SELECT SizeID,RequestedQuantity FROM dbo.Uniform_Handover_Details WITH (UPDLOCK,HOLDLOCK)
WHERE HandoverDetailID=@detail AND HandoverID=@id AND AcceptedQuantity IS NULL", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@detail", item.DetailId);
                                cmd.Parameters.AddWithValue("@id", id);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) throw new InvalidOperationException("An item was already inspected.");
                                    sizeId = reader.GetInt32(0); requested = reader.GetInt32(1);
                                }
                            }
                            if ((long)item.Reusable + item.Destroyed != requested)
                                throw new InvalidOperationException("Every returned item must be assigned to reusable or destroyed stock.");
                            if (item.Reusable > 0)
                            using (var eligible = new SqlCommand(@"SELECT COUNT(*) FROM dbo.Uniform_Reusable_Eligibility
WHERE SizeID=@size", con, tx))
                            {
                                eligible.Parameters.AddWithValue("@size", sizeId);
                                if (Convert.ToInt32(eligible.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("This item is not approved for reusable stock.");
                            }
                            using (var cmd = new SqlCommand(@"UPDATE dbo.Uniform_Handover_Details
SET AcceptedQuantity=@q,ReusableQuantity=@good,DestroyedQuantity=@bad
WHERE HandoverDetailID=@detail AND AcceptedQuantity IS NULL;
INSERT dbo.Uniform_Handover_Inspection
(HandoverDetailID,AcceptedQuantity,ReusableQuantity,DestroyedQuantity,Remarks,InspectedBy)
VALUES (@detail,@q,@good,@bad,@remarks,@nic)", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@detail", item.DetailId);
                                cmd.Parameters.AddWithValue("@q", requested);
                                cmd.Parameters.AddWithValue("@good", item.Reusable);
                                cmd.Parameters.AddWithValue("@bad", item.Destroyed);
                                cmd.Parameters.AddWithValue("@remarks", item.Remarks);
                                cmd.Parameters.AddWithValue("@nic", nic);
                                cmd.ExecuteNonQuery();
                            }
                            if (item.Reusable > 0)
                            {
                                using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Reusable_Stock
(SizeID,SourceHandoverDetailID,ReceivedQuantity,AvailableQuantity,ReceivedBy,Remarks)
OUTPUT INSERTED.ReusableStockID VALUES (@size,@detail,@q,@q,@nic,@remarks)", con, tx))
                                {
                                    cmd.Parameters.AddWithValue("@size", sizeId);
                                    cmd.Parameters.AddWithValue("@detail", item.DetailId);
                                    cmd.Parameters.AddWithValue("@q", item.Reusable);
                                    cmd.Parameters.AddWithValue("@nic", nic);
                                    cmd.Parameters.AddWithValue("@remarks", item.Remarks);
                                    long stockId = Convert.ToInt64(cmd.ExecuteScalar());
                                    using (var ledger = new SqlCommand(@"INSERT dbo.Uniform_Reusable_Stock_Transactions
(ReusableStockID,QuantityDelta,TransactionType,SourceReference,PerformedBy)
VALUES (@stock,@q,'Handover',@source,@nic)", con, tx))
                                    {
                                        ledger.Parameters.AddWithValue("@stock", stockId);
                                        ledger.Parameters.AddWithValue("@q", item.Reusable);
                                        ledger.Parameters.AddWithValue("@source", Convert.ToString(item.DetailId));
                                        ledger.Parameters.AddWithValue("@nic", nic);
                                        ledger.ExecuteNonQuery();
                                    }
                                }
                            }
                            if (item.Destroyed > 0)
                            {
                                using (var cmd = new SqlCommand(@"INSERT dbo.Uniform_Destroyed_Items
(HandoverDetailID,SizeID,DestroyedQuantity,InspectionRemarks,InspectedBy)
VALUES (@detail,@size,@q,@remarks,@nic)", con, tx))
                                {
                                    cmd.Parameters.AddWithValue("@detail", item.DetailId);
                                    cmd.Parameters.AddWithValue("@size", sizeId);
                                    cmd.Parameters.AddWithValue("@q", item.Destroyed);
                                    cmd.Parameters.AddWithValue("@remarks", item.Remarks);
                                    cmd.Parameters.AddWithValue("@nic", nic);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        using (var cmd = new SqlCommand(@"UPDATE dbo.Uniform_Handover_Master
SET Status='Completed',UpdatedBy=@nic,UpdatedDate=SYSUTCDATETIME() WHERE HandoverID=@id AND Status='Inspection Pending';
INSERT dbo.Uniform_Handover_Audit_Log
(HandoverID,ActionType,PreviousStatus,NewStatus,PerformedBy)
VALUES (@id,'Inspection','Forwarded to Kit Stores','Completed',@nic)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@nic", nic);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                }
                Show("Inspection completed and stock disposition recorded.", true);
                BindHandovers(); BindItems();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Uniform handover inspection: " + ex);
                Show(ex is InvalidOperationException ? ex.Message : "Inspection could not be completed.", false);
            }
        }

        private void Show(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
        }
    }
}
