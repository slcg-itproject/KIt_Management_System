using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Authorization : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private string currentUser = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserNIC"] != null)
            {
                currentUser = Session["UserNIC"].ToString();
            }
            else
            {
                currentUser = "SYSTEM";
            }

            lblDateTime.Text = DateTime.Now.ToString("dd MMM yyyy HH:mm");

            if (!IsPostBack)
            {
                string referenceNo = Request.QueryString["Ref"];

                if (string.IsNullOrEmpty(referenceNo))
                {
                    // Check session
                    if (Session["AuthReferenceNo"] != null)
                    {
                        referenceNo = Session["AuthReferenceNo"].ToString();
                    }
                }

                if (!string.IsNullOrEmpty(referenceNo))
                {
                    LoadAuthorizationDetails(referenceNo);
                }
                else
                {
                    ShowMessage("No reference number provided. Please go back to inbox.", "warning");
                }
            }

            // Handle postback for approve
            string eventTarget = Request.Params["__EVENTTARGET"];
            string eventArgument = Request.Params["__EVENTARGUMENT"];
            if (!string.IsNullOrEmpty(eventTarget) && eventTarget == "ApproveRecord")
            {
                PerformApprove();
            }
        }

        #region Database Methods

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        #endregion

        #region Load Data

        private void LoadAuthorizationDetails(string referenceNo)
        {
            try
            {
                // Check if already processed
                string statusQuery = "SELECT Status FROM Staging_Stock_Entry WHERE ReferenceNo = @ReferenceNo";
                SqlParameter[] statusParams = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo)
                };

                object statusResult = ExecuteScalar(statusQuery, statusParams);
                string currentStatus = statusResult?.ToString() ?? "";

                if (currentStatus == "Approved" || currentStatus == "Rejected")
                {
                    pnlDetails.Visible = false;
                    pnlProcessed.Visible = true;
                    lblProcessedStatus.Text = currentStatus;
                    return;
                }

                // Load entry details
                string query = @"SELECT 
                                    ReferenceNo, OrderNo, BillNumber, SupplierName, 
                                    EntryDate, SubmittedBy, SubmissionDateTime,
                                    Status
                                 FROM Staging_Stock_Entry 
                                 WHERE ReferenceNo = @ReferenceNo";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo)
                };

                DataTable dt = ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblReference.Text = row["ReferenceNo"].ToString();
                    lblOrderNo.Text = row["OrderNo"].ToString();
                    lblBillNo.Text = row["BillNumber"]?.ToString() ?? "-";
                    lblSupplier.Text = row["SupplierName"]?.ToString() ?? "-";
                    lblEntryDate.Text = row["EntryDate"] != DBNull.Value ? Convert.ToDateTime(row["EntryDate"]).ToString("dd/MM/yyyy") : "-";
                    lblSubmittedBy.Text = row["SubmittedBy"]?.ToString() ?? "-";
                    lblSubmissionDate.Text = row["SubmissionDateTime"] != DBNull.Value ? Convert.ToDateTime(row["SubmissionDateTime"]).ToString("dd/MM/yyyy HH:mm") : "-";

                    // Load items
                    LoadItems(referenceNo);

                    // Store reference in session
                    Session["AuthReferenceNo"] = referenceNo;

                    pnlDetails.Visible = true;
                    pnlProcessed.Visible = false;
                }
                else
                {
                    ShowMessage("Entry not found.", "warning");
                    pnlDetails.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
            }
        }

        private void LoadItems(string referenceNo)
        {
            try
            {
                string query = @"SELECT 
                                    ItemCode, ItemName, Quantity, Price, Total
                                 FROM Staging_Stock_Items 
                                 WHERE StagingID IN (
                                     SELECT StagingID FROM Staging_Stock_Entry WHERE ReferenceNo = @ReferenceNo
                                 )
                                 ORDER BY StagingItemID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo)
                };

                DataTable dt = ExecuteQuery(query, parameters);

                gvItems.DataSource = dt;
                gvItems.DataBind();

                // Calculate totals
                int totalItems = 0;
                decimal totalAmount = 0;

                foreach (DataRow row in dt.Rows)
                {
                    totalItems++;
                    totalAmount += Convert.ToDecimal(row["Total"]);
                }

                lblTotalItems.Text = totalItems.ToString();
                lblTotalAmount.Text = totalAmount.ToString("N2");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading items: " + ex.Message);
            }
        }

        #endregion

        #region Actions

        private void PerformApprove()
        {
            try
            {
                string referenceNo = Session["AuthReferenceNo"]?.ToString();

                if (string.IsNullOrEmpty(referenceNo))
                {
                    ShowMessage("No reference found.", "danger");
                    return;
                }

                // Check if already processed
                string statusQuery = "SELECT Status FROM Staging_Stock_Entry WHERE ReferenceNo = @ReferenceNo";
                SqlParameter[] statusParams = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo)
                };

                object statusResult = ExecuteScalar(statusQuery, statusParams);
                string currentStatus = statusResult?.ToString() ?? "";

                if (currentStatus == "Approved" || currentStatus == "Rejected")
                {
                    ShowMessage("This entry has already been processed.", "warning");
                    LoadAuthorizationDetails(referenceNo);
                    return;
                }

                // Call stored procedure to approve
                string query = "EXEC sp_AuthorizeStockEntry @ReferenceNo, @Action, @AuthorizedBy";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo),
                    new SqlParameter("@Action", "Approve"),
                    new SqlParameter("@AuthorizedBy", currentUser)
                };

                int result = ExecuteNonQuery(query, parameters);

                if (result >= 0)
                {
                    ShowMessage("Stock entry approved successfully!", "success");
                    LoadAuthorizationDetails(referenceNo);
                }
                else
                {
                    ShowMessage("Failed to approve entry.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error approving: " + ex.Message, "danger");
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            // Use JavaScript confirmation
            ClientScript.RegisterStartupScript(this.GetType(), "confirmApprove",
                "confirmApprove();", true);
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            string referenceNo = Session["AuthReferenceNo"]?.ToString();

            if (string.IsNullOrEmpty(referenceNo))
            {
                ShowMessage("No reference found.", "danger");
                return;
            }

            // Show reject modal
            ClientScript.RegisterStartupScript(this.GetType(), "showReject",
                "showRejectModal('" + referenceNo + "');", true);
        }

        protected void btnConfirmReject_Click(object sender, EventArgs e)
        {
            try
            {
                string referenceNo = Session["AuthReferenceNo"]?.ToString();
                string rejectReason = txtRejectReason.Text.Trim();

                if (string.IsNullOrEmpty(referenceNo))
                {
                    ShowMessage("No reference found.", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(rejectReason))
                {
                    ShowMessage("Please provide a reason for rejection.", "warning");
                    return;
                }

                // Check if already processed
                string statusQuery = "SELECT Status FROM Staging_Stock_Entry WHERE ReferenceNo = @ReferenceNo";
                SqlParameter[] statusParams = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo)
                };

                object statusResult = ExecuteScalar(statusQuery, statusParams);
                string currentStatus = statusResult?.ToString() ?? "";

                if (currentStatus == "Approved" || currentStatus == "Rejected")
                {
                    ShowMessage("This entry has already been processed.", "warning");
                    LoadAuthorizationDetails(referenceNo);
                    return;
                }

                // Call stored procedure to reject
                string query = "EXEC sp_AuthorizeStockEntry @ReferenceNo, @Action, @AuthorizedBy, @RejectReason";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo),
                    new SqlParameter("@Action", "Reject"),
                    new SqlParameter("@AuthorizedBy", currentUser),
                    new SqlParameter("@RejectReason", rejectReason)
                };

                int result = ExecuteNonQuery(query, parameters);

                if (result >= 0)
                {
                    ShowMessage("Stock entry rejected.", "success");
                    txtRejectReason.Text = "";
                    LoadAuthorizationDetails(referenceNo);
                }
                else
                {
                    ShowMessage("Failed to reject entry.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error rejecting: " + ex.Message, "danger");
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Session["AuthReferenceNo"] = null;
            Response.Redirect("Inbox.aspx");
        }

        protected void btnSuccessOk_Click(object sender, EventArgs e)
        {
            Session["AuthReferenceNo"] = null;
            Response.Redirect("Inbox.aspx");
        }

        #endregion

        #region UI Helpers

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }

        #endregion
    }
}