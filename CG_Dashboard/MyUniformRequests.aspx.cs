using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class MyUniformRequests : System.Web.UI.Page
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
                LoadRequests();
            }
        }

        private void LoadRequests()
        {
            try
            {
                string nic = Session["NIC_Number"].ToString();
                string statusFilter = ddlFilterStatus.SelectedValue;

                string query = @"
                    SELECT 
                        r.RequestID,
                        r.RequestDate,
                        r.RequestStatus,
                        r.DivisionalOfficerName,
                        (SELECT COUNT(*) FROM Uniform_Request_Items i WHERE i.RequestID = r.RequestID) AS ItemCount
                    FROM Uniform_Request r
                    WHERE r.NICNumber = @NIC";

                if (!string.IsNullOrEmpty(statusFilter))
                {
                    query += " AND r.RequestStatus = @Status";
                }

                query += " ORDER BY r.RequestDate DESC";

                DataTable dt;
                using (SqlConnection conn = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NIC", nic);
                    if (!string.IsNullOrEmpty(statusFilter))
                        cmd.Parameters.AddWithValue("@Status", statusFilter);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        dt = new DataTable();
                        da.Fill(dt);
                    }
                }

                gvRequests.DataSource = dt;
                gvRequests.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading requests: " + ex.Message);
                gvRequests.DataSource = null;
                gvRequests.DataBind();
            }
        }

        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewRequest")
            {
                string requestID = e.CommandArgument?.ToString();
                if (!string.IsNullOrEmpty(requestID))
                {
                    Response.Redirect("~/ViewUniformRequest.aspx?RequestID=" + Server.UrlEncode(requestID));
                }
            }
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRequests();
        }

        protected void btnNewRequest_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CreateUniformRequest.aspx");
        }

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
    }
}