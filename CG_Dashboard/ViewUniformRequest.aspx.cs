using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class ViewUniformRequest : System.Web.UI.Page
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

                if (string.IsNullOrEmpty(requestID))
                {
                    ShowError("No request specified.");
                    return;
                }

                LoadRequest(requestID);
            }
        }

        private void LoadRequest(string requestID)
        {
            try
            {
                lblRequestID.Text = requestID;

                string currentNIC = Session["NIC_Number"].ToString();
                bool isPrivileged = IsPrivilegedUser();

                // ------------------------------------------------------
                // 1) Load header
                // ------------------------------------------------------
                string headerQuery = @"
                    SELECT 
                        RequestID, NICNumber, OfficialNo, FullName, RankRate, [Base], Station,
                        SLCGIDType, OCGN_SLCG_Number,
                        DivisionalOfficerNIC, DivisionalOfficerName,
                        RequestDate, RequestStatus,
                        RejectionReason,
                        CreatedBy, CreatedDate
                    FROM Uniform_Request
                    WHERE RequestID = @RequestID";

                if (!isPrivileged)
                {
                    headerQuery += @" AND (NICNumber = @CurrentNIC OR DivisionalOfficerNIC = @CurrentNIC)";
                }

                DataTable dtHeader;
                using (SqlConnection conn = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand(headerQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    if (!isPrivileged)
                        cmd.Parameters.AddWithValue("@CurrentNIC", currentNIC);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        dtHeader = new DataTable();
                        da.Fill(dtHeader);
                    }
                }

                if (dtHeader.Rows.Count == 0)
                {
                    ShowError("Request not found or you do not have permission to view it: " + requestID);
                    return;
                }

                DataRow h = dtHeader.Rows[0];
                divRequestInfo.Visible = true;

                lblRequestDate.Text = h["RequestDate"] != DBNull.Value
                    ? Convert.ToDateTime(h["RequestDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "";

                string status = h["RequestStatus"]?.ToString() ?? "Pending";
                spanStatus.InnerHtml = "<span class='status-badge status-" + GetStatusClass(status) + "'>"
                                     + GetStatusDisplay(status) + "</span>";

                lblFullName.Text = h["FullName"]?.ToString() ?? "";
                lblNIC.Text = h["NICNumber"]?.ToString() ?? "";
                lblOfficialNo.Text = h["OfficialNo"]?.ToString() ?? "";
                lblRank.Text = h["RankRate"]?.ToString() ?? "";
                lblBase.Text = h["Base"]?.ToString() ?? "";
                lblStation.Text = h["Station"]?.ToString() ?? "";
                lblSLCGType.Text = h["SLCGIDType"]?.ToString() ?? "";
                lblOCGNNumber.Text = h["OCGN_SLCG_Number"]?.ToString() ?? "";
                lblDivOfficerName.Text = h["DivisionalOfficerName"]?.ToString() ?? "(Not assigned)";
                lblDivOfficerNIC.Text = h["DivisionalOfficerNIC"]?.ToString() ?? "";

                lblSubmittedBy.Text = h["CreatedBy"]?.ToString() ?? "";
                lblSubmittedOn.Text = h["CreatedDate"] != DBNull.Value
                    ? Convert.ToDateTime(h["CreatedDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "";

                string rejectReason = h["RejectionReason"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(rejectReason))
                {
                    pnlRejectReason.Visible = true;
                    lblRejectReason.Text = rejectReason;
                }

                // ------------------------------------------------------
                // 2) Load items
                // ------------------------------------------------------
                string itemsQuery = @"
                    SELECT 
                        RequestItemID,
                        ItemCode,
                        ItemName,
                        RequestedQuantity,
                        DO_RecommendedQuantity,
                        KIT_ApprovedQuantity,
                        FinalIssuedQuantity,
                        Status,
                        Remarks
                    FROM Uniform_Request_Items
                    WHERE RequestID = @RequestID
                    ORDER BY RequestItemID";

                DataTable dtItems;
                using (SqlConnection conn = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand(itemsQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        dtItems = new DataTable();
                        da.Fill(dtItems);
                    }
                }

                gvItems.DataSource = dtItems;
                gvItems.DataBind();

                // ------------------------------------------------------
                // 3) Load INBOX timeline
                // ------------------------------------------------------
                string timelineQuery = @"
                    SELECT MSG_Type, MSG_Status, Certified_officer_ID, CreatedDate
                    FROM INBOX
                    WHERE MSG_RefID = @RequestID
                    ORDER BY CreatedDate ASC";

                DataTable dtTimeline;
                using (SqlConnection conn = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand(timelineQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        dtTimeline = new DataTable();
                        da.Fill(dtTimeline);
                    }
                }

                rptTimeline.DataSource = dtTimeline;
                rptTimeline.DataBind();
            }
            catch (Exception ex)
            {
                ShowError("Error loading request: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("ViewUniformRequest error: " + ex);
            }
        }

        private bool IsPrivilegedUser()
        {
            string role = Session["Role"]?.ToString() ?? Session["UserRole"]?.ToString() ?? "";
            string userType = Session["UserType"]?.ToString() ?? "";
            string userCategory = Session["User_Category"]?.ToString() ?? "";

            if (!string.IsNullOrEmpty(role))
            {
                string r = role.ToLower();
                if (r.Contains("admin") || r.Contains("kit") || r.Contains("authoriz")
                    || r.Contains("officer") || r.Contains("do") || r.Contains("divisional"))
                    return true;
            }
            if (!string.IsNullOrEmpty(userType))
            {
                string u = userType.ToLower();
                if (u.Contains("admin") || u.Contains("kit") || u.Contains("officer"))
                    return true;
            }
            if (!string.IsNullOrEmpty(userCategory))
            {
                string c = userCategory.ToLower();
                if (c.Contains("admin") || c.Contains("kit") || c.Contains("officer"))
                    return true;
            }

            try
            {
                string nic = Session["NIC_Number"]?.ToString();
                if (!string.IsNullOrEmpty(nic))
                {
                    string q = "SELECT COUNT(*) FROM AuthorizationPersonnel WHERE NationalID = @NIC AND Status = 'Active'";
                    using (SqlConnection conn = new SqlConnection(strcon))
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@NIC", nic);
                        conn.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch { }

            return false;
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            string requestID = Request.QueryString["RequestID"];
            if (!string.IsNullOrEmpty(requestID))
                LoadRequest(requestID);
        }

        private void ShowError(string message)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            divRequestInfo.Visible = false;
        }

        // =====================================================================
        // HELPERS USED BY THE .ASPX MARKUP
        // These MUST be protected (not private) so ASP.NET can bind to them.
        // =====================================================================

        protected string GetStatusClass(string status)
        {
            if (string.IsNullOrEmpty(status)) return "pending";
            switch (status.ToLower())
            {
                case "pending":
                case "requested":
                    return "pending";
                case "do_recommended":
                    return "do-recommended";
                case "kit_oic_approved":
                case "kit_approved":
                    return "kit-approved";
                case "issued":
                    return "issued";
                case "rejected":
                    return "rejected";
                default:
                    return "pending";
            }
        }

        protected string GetStatusDisplay(string status)
        {
            if (string.IsNullOrEmpty(status)) return "Pending";
            switch (status.ToLower())
            {
                case "pending": return "Pending";
                case "do_recommended": return "DO Recommended";
                case "kit_oic_approved":
                case "kit_approved": return "KIT Approved";
                case "issued": return "Issued";
                case "rejected": return "Rejected";
                default: return status;
            }
        }

        protected string GetTimelineClass(string msgStatus)
        {
            if (string.IsNullOrEmpty(msgStatus)) return "";
            switch (msgStatus.ToLower())
            {
                case "approved":
                case "recommended":
                    return "done";
                case "rejected":
                    return "rejected";
                default:
                    return "";
            }
        }

        protected string GetTimelineIcon(string msgType)
        {
            if (string.IsNullOrEmpty(msgType)) return "fa-circle";
            switch (msgType.ToLower())
            {
                case "do_recommendation": return "fa-user-tie";
                case "kit_approval": return "fa-clipboard-check";
                case "item_oncharg": return "fa-box";
                default: return "fa-circle";
            }
        }

        protected string GetTimelineTitle(string msgType)
        {
            if (string.IsNullOrEmpty(msgType)) return "Notification";
            switch (msgType.ToLower())
            {
                case "do_recommendation": return "Divisional Officer Review";
                case "kit_approval": return "KIT Officer Approval";
                case "item_oncharg": return "Item On-Charge";
                default: return msgType;
            }
        }
    }
}