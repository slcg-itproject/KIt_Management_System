using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class DivisionalOfficerApproval : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NIC_Number"] == null)
            {
                Response.Redirect("UserLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string requestID = Request.QueryString["RequestID"];
                if (!string.IsNullOrEmpty(requestID))
                {
                    LoadRequestDetails(requestID);
                }
                else
                {
                    ShowMessage("No Request ID provided.", "danger");
                }
            }
        }

        private void LoadRequestDetails(string requestID)
        {
            try
            {
                // Load Request Header
                string query = @"
                    SELECT 
                        RequestID, NICNumber, OfficialNo, FullName, RankRate, [Base], Station,
                        SLCGIDType, OCGN_SLCG_Number, DivisionalOfficerNIC, DivisionalOfficerName,
                        RequestDate, RequestStatus
                    FROM Uniform_Request
                    WHERE RequestID = @RequestID";

                DataTable dt = GetData(query, new Dictionary<string, object> { { "@RequestID", requestID } });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblRequestID.Text = row["RequestID"].ToString();
                    lblNIC.Text = row["NICNumber"].ToString();
                    lblFullName.Text = row["FullName"].ToString();
                    lblRank.Text = row["RankRate"].ToString();
                    lblBase.Text = row["Base"].ToString();
                    lblStation.Text = row["Station"].ToString();
                    lblSLCGType.Text = row["SLCGIDType"].ToString();
                    lblRequestDate.Text = Convert.ToDateTime(row["RequestDate"]).ToString("dd/MM/yyyy HH:mm");
                    lblStatus.Text = row["RequestStatus"].ToString();

                    // Set status badge class
                    string status = row["RequestStatus"].ToString().Replace(" ", "_");
                    lblStatus.CssClass = "status-badge status-" + status;

                    // Load Request Items
                    LoadRequestItems(requestID);
                }
                else
                {
                    ShowMessage($"Request with ID {requestID} not found in database.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading request: {ex.Message}", "danger");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        private void LoadRequestItems(string requestID)
        {
            try
            {
                string query = @"
                    SELECT 
                        RequestItemID, ItemCode, ItemName, RequestedQuantity, 
                        DO_RecommendedQuantity, KIT_ApprovedQuantity, FinalIssuedQuantity, Status
                    FROM Uniform_Request_Items
                    WHERE RequestID = @RequestID
                    ORDER BY ItemName";

                DataTable dt = GetData(query, new Dictionary<string, object> { { "@RequestID", requestID } });
                gvItems.DataSource = dt;
                gvItems.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading items: {ex.Message}", "danger");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        protected void btnRecommend_Click(object sender, EventArgs e)
        {
            try
            {
                string requestID = lblRequestID.Text;
                string currentUserNIC = Session["NIC_Number"].ToString();
                string currentUserName = Session["Name_with_Initials"]?.ToString() ?? currentUserNIC;
                bool allValid = true;
                List<string> validationErrors = new List<string>();
                Dictionary<string, int> recommendations = new Dictionary<string, int>();

                // Validate and collect recommended quantities
                foreach (GridViewRow row in gvItems.Rows)
                {
                    TextBox txtQty = (TextBox)row.FindControl("txtRecommendedQty");
                    if (txtQty != null)
                    {
                        int qty;
                        if (int.TryParse(txtQty.Text, out qty))
                        {
                            if (qty < 0 || qty > 2)
                            {
                                allValid = false;
                                validationErrors.Add($"Quantity must be between 0 and 2 for item in row {row.RowIndex + 1}");
                            }
                            else
                            {
                                string itemCode = row.Cells[0].Text;
                                recommendations[itemCode] = qty;
                            }
                        }
                        else
                        {
                            allValid = false;
                            validationErrors.Add($"Invalid quantity format in row {row.RowIndex + 1}");
                        }
                    }
                }

                if (!allValid)
                {
                    ShowMessage($"Please fix the following errors: {string.Join("; ", validationErrors)}", "danger");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Update each item with DO recommended quantity
                        foreach (var recommendation in recommendations)
                        {
                            string updateQuery = @"
                                UPDATE Uniform_Request_Items 
                                SET DO_RecommendedQuantity = @RecommendedQty,
                                    Status = 'DO_Recommended',
                                    ModifiedDate = GETDATE(),
                                    ModifiedBy = @ModifiedBy
                                WHERE RequestID = @RequestID AND ItemCode = @ItemCode";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@RecommendedQty", recommendation.Value);
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.Parameters.AddWithValue("@ItemCode", recommendation.Key);
                                cmd.Parameters.AddWithValue("@ModifiedBy", currentUserNIC);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Update request status
                        string updateRequestQuery = @"
                            UPDATE Uniform_Request 
                            SET RequestStatus = 'DO_Recommended',
                                ModifiedDate = GETDATE(),
                                ModifiedBy = @ModifiedBy
                            WHERE RequestID = @RequestID";

                        using (SqlCommand cmd = new SqlCommand(updateRequestQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@ModifiedBy", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        // Update INBOX status for this request
                        string updateInboxQuery = @"
                            UPDATE INBOX 
                            SET MSG_Status = 'Processed'
                            WHERE MSG_RefID = @RequestID AND MSG_Type = 'DO_Recommendation'";

                        using (SqlCommand cmd = new SqlCommand(updateInboxQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        // Create notification for KIT OIC
                        string insertInboxQuery = @"
                            INSERT INTO INBOX (
                                MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status
                            ) VALUES (
                                @MSG_RefID, @MSG_Type, @Certified_officer_ID, @MSG_Status
                            )";

                        using (SqlCommand cmd = new SqlCommand(insertInboxQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MSG_RefID", requestID);
                            cmd.Parameters.AddWithValue("@MSG_Type", "KIT_Approval");
                            cmd.Parameters.AddWithValue("@Certified_officer_ID", "KIT_OIC");
                            cmd.Parameters.AddWithValue("@MSG_Status", "Pending");
                            cmd.ExecuteNonQuery();
                        }

                        // Audit Log
                        string auditQuery = @"
                            INSERT INTO AuditLog (
                                ActionType, TableName, RecordID, NewValue, PerformedBy, PerformedDate
                            ) VALUES (
                                @ActionType, @TableName, @RecordID, @NewValue, @PerformedBy, @PerformedDate
                            )";

                        using (SqlCommand cmd = new SqlCommand(auditQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ActionType", "UPDATE");
                            cmd.Parameters.AddWithValue("@TableName", "Uniform_Request");
                            cmd.Parameters.AddWithValue("@RecordID", requestID);
                            cmd.Parameters.AddWithValue("@NewValue", $"Request recommended by DO: {currentUserNIC}");
                            cmd.Parameters.AddWithValue("@PerformedBy", currentUserNIC);
                            cmd.Parameters.AddWithValue("@PerformedDate", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        ShowMessage($"Request {requestID} has been recommended successfully and forwarded to KIT OIC.", "success");

                        // Disable controls after successful recommendation
                        gvItems.Enabled = false;
                        btnRecommend.Enabled = false;
                        btnReject.Enabled = false;
                        txtRemarks.Enabled = false;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ShowMessage($"Error processing recommendation: {ex.Message}", "danger");
                        System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "danger");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                string requestID = lblRequestID.Text;
                string currentUserNIC = Session["NIC_Number"].ToString();
                string remarks = txtRemarks.Text.Trim();

                if (string.IsNullOrEmpty(remarks))
                {
                    ShowMessage("Please provide rejection remarks.", "warning");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Update request status to Rejected
                        string updateRequestQuery = @"
                            UPDATE Uniform_Request 
                            SET RequestStatus = 'DO_Rejected',
                                RejectionReason = @Remarks,
                                ModifiedDate = GETDATE(),
                                ModifiedBy = @ModifiedBy
                            WHERE RequestID = @RequestID";

                        using (SqlCommand cmd = new SqlCommand(updateRequestQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@Remarks", remarks);
                            cmd.Parameters.AddWithValue("@ModifiedBy", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        // Update item status
                        string updateItemsQuery = @"
                            UPDATE Uniform_Request_Items 
                            SET Status = 'DO_Rejected',
                                ModifiedDate = GETDATE(),
                                ModifiedBy = @ModifiedBy
                            WHERE RequestID = @RequestID";

                        using (SqlCommand cmd = new SqlCommand(updateItemsQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@ModifiedBy", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        // Update INBOX status
                        string updateInboxQuery = @"
                            UPDATE INBOX 
                            SET MSG_Status = 'Processed'
                            WHERE MSG_RefID = @RequestID AND MSG_Type = 'DO_Recommendation'";

                        using (SqlCommand cmd = new SqlCommand(updateInboxQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        // Audit Log
                        string auditQuery = @"
                            INSERT INTO AuditLog (
                                ActionType, TableName, RecordID, NewValue, PerformedBy, PerformedDate
                            ) VALUES (
                                @ActionType, @TableName, @RecordID, @NewValue, @PerformedBy, @PerformedDate
                            )";

                        using (SqlCommand cmd = new SqlCommand(auditQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ActionType", "UPDATE");
                            cmd.Parameters.AddWithValue("@TableName", "Uniform_Request");
                            cmd.Parameters.AddWithValue("@RecordID", requestID);
                            cmd.Parameters.AddWithValue("@NewValue", $"Request rejected by DO: {currentUserNIC}. Reason: {remarks}");
                            cmd.Parameters.AddWithValue("@PerformedBy", currentUserNIC);
                            cmd.Parameters.AddWithValue("@PerformedDate", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        ShowMessage($"Request {requestID} has been rejected.", "warning");

                        // Disable controls after rejection
                        gvItems.Enabled = false;
                        btnRecommend.Enabled = false;
                        btnReject.Enabled = false;
                        txtRemarks.Enabled = false;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ShowMessage($"Error processing rejection: {ex.Message}", "danger");
                        System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "danger");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inbox.aspx");
        }

        private DataTable GetData(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strcon))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}