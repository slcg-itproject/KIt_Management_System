using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Inbox : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string currentUserNIC;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadInboxData();
            }
        }

        // ============================================================
        // LOAD INBOX
        // ============================================================
        private void LoadInboxData()
        {
            currentUserNIC = Session["NIC_Number"]?.ToString();

            if (string.IsNullOrEmpty(currentUserNIC))
            {
                ShowMessage("User not authenticated. Please login again.", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    // Left join PersonnelDetails, Uniform_Request, Water_Forward, Member_Sign_Up
                    string query = @"
                        SELECT 
                            i.Record_ID, 
                            i.MSG_RefID, 
                            CASE WHEN i.MSG_Type = 'BAR_PURCHASE_APPROVAL'
                                 THEN 'BAR PURCHASE - STOCK UPDATE APPROVAL REQUIRED'
                                 WHEN i.MSG_Type = 'BAR_PURCHASE_APPROVED'
                                 THEN 'BAR PURCHASE APPROVED'
                                 WHEN i.MSG_Type = 'BAR_PURCHASE_REJECTED'
                                 THEN 'BAR PURCHASE REJECTED'
                                 ELSE i.MSG_Type END AS MSG_Type,
                            COALESCE(pd.FullName, ur.FullName, wf.Certified_Officer, msu.Name_with_Initials) AS FullName,
                            COALESCE(pd.SubmissionDate, ur.RequestDate, wf.Authorise_Date, i.CreatedDate)   AS SubmissionDate
                        FROM INBOX i
                        LEFT JOIN PersonnelDetails pd  ON i.MSG_RefID = CONVERT(varchar(50), pd.Record_ID)
                        LEFT JOIN Uniform_Request  ur  ON i.MSG_RefID = CONVERT(varchar(50), ur.RequestID)
                        LEFT JOIN Water_Forward    wf  ON i.MSG_RefID = wf.MSG_RefID AND i.Certified_officer_ID = wf.Certified_Officer_ID
                        LEFT JOIN Member_Sign_Up   msu ON i.Certified_officer_ID = msu.NIC_Number
                        WHERE LOWER(i.MSG_Status) = 'pending' 
                          AND i.Certified_officer_ID = @OfficerNIC
                        ORDER BY i.Record_ID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficerNIC", currentUserNIC);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(dr);

                        // Ensure MSG_RefID is treated as string for display
                        if (dt.Columns.Contains("MSG_RefID"))
                        {
                            dt.Columns["MSG_RefID"].DataType = typeof(string);
                        }

                        GridView2.DataSource = dt;
                        GridView2.DataBind();
                        con.Close();
                    }
                }

                if (GridView2.Rows.Count == 0)
                {
                    ShowMessage("No pending actions found.", "info");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading inbox: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine($"Inbox Load Error: {ex.Message}");
            }
        }

        // ============================================================
        // TAKE ACTION — main router for all inbox item types
        // ============================================================
        protected void TakeAction_Click(object sender, EventArgs e)
        {
            currentUserNIC = Session["NIC_Number"]?.ToString();
            if (string.IsNullOrEmpty(currentUserNIC) || !PermissionManager.IsAccountActive(currentUserNIC))
            {
                ShowMessage("Account is inactive or session has expired. Action denied.", "danger");
                return;
            }

            LinkButton btn = (LinkButton)sender;
            string[] args = btn.CommandArgument.Split('|');

            // args[0] = Record_ID (int from INBOX table)
            // args[1] = MSG_RefID (varchar; PersonnelDetails Record_ID or Uniform_Request RequestID)
            // args[2] = MSG_Type
            string recordId = args[0];
            string msgRefId = args[1];
            string msgType = args[2];

            // 1. Verify that the logged-in user is the intended recipient of this directive in INBOX
            if (!VerifyRecipient(recordId, currentUserNIC))
            {
                ShowMessage("Unauthorized: You are not the authorized recipient of this directive.", "danger");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"TakeAction - Record_ID: {recordId}, MSG_RefID: {msgRefId}, MSG_Type: {msgType}");

            string destinationPage = null;
            string redirectUrl = null;

            // ============================================================
            // UNIFORM REQUEST — DO_Recommendation or KIT_Approval
            // ============================================================
            if (msgType == "BAR PURCHASE - STOCK UPDATE APPROVAL REQUIRED" ||
                msgType == "BAR PURCHASE APPROVED" || msgType == "BAR PURCHASE REJECTED")
            {
                if (!msgRefId.StartsWith("BAR-O-", StringComparison.Ordinal) &&
                    !msgRefId.StartsWith("BAR-S-", StringComparison.Ordinal))
                {
                    ShowMessage("Invalid bar purchase reference.", "danger");
                    return;
                }
                destinationPage = "Bar_Purchase_Approval.aspx";
                redirectUrl = destinationPage + "?ref=" + Server.UrlEncode(msgRefId);
            }
            else if (msgType == "DO_Recommendation" || msgType == "KIT_Approval")
            {
                Session["UniformRequestID"] = msgRefId;
                Session["UniformMSG_Type"] = msgType;
                Session["UniformRecordID"] = recordId;

                if (msgType == "DO_Recommendation")
                {
                    destinationPage = "DivisionalOfficerApproval.aspx";
                    redirectUrl = "DivisionalOfficerApproval.aspx?RequestID=" + Server.UrlEncode(msgRefId);
                }
                else if (msgType == "KIT_Approval")
                {
                    destinationPage = "KITOICApproval.aspx";
                    redirectUrl = "KITOICApproval.aspx?RequestID=" + Server.UrlEncode(msgRefId);
                }
            }
            // ============================================================
            // UNIFORM REQUEST — Issue Confirmation (requester confirms)
            // ============================================================
            else if (msgType == "Issue_Confirmation")
            {
                Session["UniformRequestID"] = msgRefId;
                Session["UniformMSG_Type"] = msgType;
                Session["UniformRecordID"] = recordId;

                destinationPage = "UniformHistory.aspx";
                redirectUrl = "UniformHistory.aspx";
            }
            // ============================================================
            // UNIFORM STOCK ENTRY (Item Oncharg)
            // ============================================================
            else if (msgType == "Item Oncharg" || msgType == "Uniform Stock" || msgType == "Stock Entry")
            {
                Session["AuthReferenceNo"] = msgRefId;
                Session["AuthRecordID"] = recordId;
                Session["AuthMode"] = "Authorize";

                destinationPage = "Uniform_Authorization.aspx";
                redirectUrl = "Uniform_Authorization.aspx?Ref=" + Server.UrlEncode(msgRefId);
            }
            // ============================================================
            // EXISTING — ELECTRICITY BILL
            // ============================================================
            else if (msgType == "ELB")
            {
                Session["MSG_RefID"] = msgRefId;
                Session["Certified_Officer_ID"] = currentUserNIC;
                destinationPage = "Electricity_View.aspx";
                redirectUrl = "Electricity_View.aspx";
            }
            // ============================================================
            // EXISTING — ELECTRICITY CONFIRMATION
            // ============================================================
            else if (msgType == "ELECONF")
            {
                Session["MSG_RefID"] = msgRefId;
                Session["Certified_Officer_ID"] = currentUserNIC;
                destinationPage = "AddElectricity_Conformation.aspx";
                redirectUrl = "AddElectricity_Conformation.aspx";
            }
            // ============================================================
            // NEW — WATER BILL
            // ============================================================
            else if (msgType == "WTB")
            {
                Session["MSG_RefID"] = msgRefId;
                Session["Certified_Officer_ID"] = currentUserNIC;
                destinationPage = "Water_View.aspx";
                redirectUrl = "Water_View.aspx";
            }
            // ============================================================
            // NEW — WATER BILL CONFIRMATION
            // ============================================================
            else if (msgType == "WATCONF")
            {
                Session["MSG_RefID"] = msgRefId;
                Session["Certified_Officer_ID"] = currentUserNIC;
                destinationPage = "AddWater_Confirmation.aspx";
                redirectUrl = "AddWater_Confirmation.aspx";
            }
            // ============================================================
            // NEW — TELECOMMUNICATION BILL
            // ============================================================
            else if (msgType == "TELB")
            {
                Session["MSG_RefID"] = msgRefId;
                Session["Certified_Officer_ID"] = currentUserNIC;
                destinationPage = "Telecommunication_View.aspx";
                redirectUrl = "Telecommunication_View.aspx";
            }
            // ============================================================
            // NEW — TELECOMMUNICATION BILL CONFIRMATION
            // ============================================================
            else if (msgType == "TELCONF")
            {
                Session["MSG_RefID"] = msgRefId;
                Session["Certified_Officer_ID"] = currentUserNIC;
                destinationPage = "AddTelecommunication_Confirmation.aspx";
                redirectUrl = "AddTelecommunication_Confirmation.aspx";
            }
            // ============================================================
            // EXISTING — IDENTITY CARD
            // ============================================================
            else if (msgType == "IDENTITY CARD")
            {
                Session["ReviewRecordID"] = msgRefId;
                Session["ReviewMSG_Type"] = msgType;
                Session["ReviewMode"] = "Review";

                destinationPage = "IdentityCardForm.aspx";
                redirectUrl = "IdentityCardForm.aspx?Ref=" + Server.UrlEncode(msgRefId) + "&RecordID=" + recordId;
            }
            // ============================================================
            // DEFAULT — PERSONNEL DETAILS REVIEW
            // ============================================================
            else
            {
                Session["ReviewRecordID"] = msgRefId;
                Session["ReviewMSG_Type"] = msgType;
                Session["ReviewMode"] = "Review";

                destinationPage = "PersonnelDetails.aspx";
                redirectUrl = "PersonnelDetails.aspx?Mode=Review&RecordID=" + Server.UrlEncode(msgRefId);
            }

            if (!string.IsNullOrEmpty(destinationPage))
            {
                // Issue server-side temporary full access ticket for this destination page
                string token = PermissionManager.IssueDirectiveTemporaryTicket(currentUserNIC, "/" + destinationPage, recordId, msgRefId);
                
                string separator = redirectUrl.Contains("?") ? "&" : "?";
                Response.Redirect(redirectUrl + separator + "dtoken=" + Server.UrlEncode(token));
            }
        }

        private bool VerifyRecipient(string recordId, string officerNic)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM INBOX WHERE Record_ID = @rec AND Certified_officer_ID = @nic AND LOWER(MSG_Status) = 'pending'", con))
                {
                    cmd.Parameters.AddWithValue("@rec", recordId);
                    cmd.Parameters.AddWithValue("@nic", officerNic);
                    con.Open();
                    var res = cmd.ExecuteScalar();
                    return res != null && Convert.ToInt32(res) > 0;
                }
            }
            catch { return false; }
        }

        // ============================================================
        // DOWNLOAD FILE (existing)
        // ============================================================
        protected void DownloadFile(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            string recordId = btn.CommandArgument;

            string MSG_RefID = "", Certified_Officer_ID = "", MSG_Type = "";
            string query = "SELECT MSG_RefID, Certified_officer_ID, MSG_Type FROM INBOX WHERE Record_ID = @Record_ID";

            using (SqlConnection con = new SqlConnection(strcon))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Record_ID", recordId);
                con.Open();

                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    if (sdr.Read())
                    {
                        MSG_RefID = sdr["MSG_RefID"].ToString();
                        Certified_Officer_ID = sdr["Certified_officer_ID"].ToString();
                        MSG_Type = sdr["MSG_Type"].ToString();

                        Session["MSG_RefID"] = MSG_RefID;
                        Session["Certified_Officer_ID"] = Certified_Officer_ID;

                        string Fullurl = "";

                        if (MSG_Type == "ELB")
                        {
                            Fullurl = "Electricity_View.aspx";
                        }
                        else if (MSG_Type == "ELECONF")
                        {
                            Fullurl = "AddElectricity_Conformation.aspx";
                        }
                        else if (MSG_Type == "WTB")
                        {
                            Fullurl = "Water_View.aspx";
                        }
                        else if (MSG_Type == "WATCONF")
                        {
                            Fullurl = "AddWater_Confirmation.aspx";
                        }
                        else if (MSG_Type == "TELB")
                        {
                            Fullurl = "Telecommunication_View.aspx";
                        }
                        else if (MSG_Type == "TELCONF")
                        {
                            Fullurl = "AddTelecommunication_Confirmation.aspx";
                        }

                        if (!string.IsNullOrEmpty(Fullurl))
                        {
                            OpenNewBrowserWindow(Fullurl, this);
                        }
                    }
                }
            }
        }

        public static void OpenNewBrowserWindow(string Url, Control control)
        {
            ScriptManager.RegisterStartupScript(control, control.GetType(), "Open", "window.open('" + Url + "');", true);
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }

        // ============================================================
        // EXISTING — RowCommand handler for uniform request links
        // ============================================================
        protected void gvInbox_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "OpenRequest")
            {
                string msgRefID = e.CommandArgument.ToString();
                string msgType = GetMessageType(msgRefID);

                switch (msgType)
                {
                    case "DO_Recommendation":
                        Response.Redirect("DivisionalOfficerApproval.aspx?RequestID=" + msgRefID);
                        break;
                    case "KIT_Approval":
                        Response.Redirect("KITOICApproval.aspx?RequestID=" + msgRefID);
                        break;
                    case "Issue_Confirmation":
                        Response.Redirect("UniformHistory.aspx");
                        break;
                    default:
                        Response.Redirect("ViewUniformRequest.aspx?RequestID=" + msgRefID);
                        break;
                }
            }
        }

        private string GetMessageType(string msgRefID)
        {
            string query = "SELECT MSG_Type FROM INBOX WHERE MSG_RefID = @RefID";
            using (SqlConnection conn = new SqlConnection(strcon))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RefID", msgRefID);
                    conn.Open();
                    return cmd.ExecuteScalar()?.ToString() ?? "";
                }
            }
        }
    }
}
