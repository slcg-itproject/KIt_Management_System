using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class AuthorizedRecords : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAuthorizedRecords();
            }
        }

        private void LoadAuthorizedRecords(string searchTerm = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"
                SELECT Record_ID, FullName, OfficialNo, NIC, RankRate, 
                       ReviewDate, Recommendations,
                       CASE 
                           WHEN Recommendations = 'Yes' THEN '<span class=""badge-authorized"">✓ Authorized</span>'
                           ELSE 'Pending'
                       END AS Status
                FROM PersonnelDetails 
                WHERE Recommendations = 'Yes' 
                AND ReviewDate IS NOT NULL
                ORDER BY ReviewDate DESC";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query = @"
                    SELECT Record_ID, FullName, OfficialNo, NIC, RankRate, 
                           ReviewDate, Recommendations,
                           CASE 
                               WHEN Recommendations = 'Yes' THEN '<span class=""badge-authorized"">✓ Authorized</span>'
                               ELSE 'Pending'
                           END AS Status
                    FROM PersonnelDetails 
                    WHERE Recommendations = 'Yes' 
                    AND ReviewDate IS NOT NULL
                    AND (FullName LIKE @SearchTerm 
                       OR OfficialNo LIKE @SearchTerm 
                       OR NIC LIKE @SearchTerm)
                    ORDER BY ReviewDate DESC";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(searchTerm))
                        {
                            cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                        }

                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        gvAuthorizedRecords.DataSource = dt;
                        gvAuthorizedRecords.DataBind();
                        con.Close();
                    }
                }

                if (gvAuthorizedRecords.Rows.Count == 0)
                {
                    ShowMessage("No authorized records found.", "info");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading records: " + ex.Message, "danger");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAuthorizedRecords(txtSearch.Text.Trim());
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadAuthorizedRecords();
        }

        protected void gvAuthorizedRecords_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAuthorizedRecords.PageIndex = e.NewPageIndex;
            LoadAuthorizedRecords(txtSearch.Text.Trim());
        }

        protected void lnkRegister_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            string recordId = btn.CommandArgument; // Now string instead of int

            // Store in session - this is the PersonnelDetails Record_ID (now varchar)
            Session["PersonnelRecordId"] = recordId;

            // Debug - check if session is set
            System.Diagnostics.Debug.WriteLine($"AuthorizedRecords: Setting Session PersonnelRecordId = {recordId}");

            // Redirect to registration page
            Response.Redirect("SLCG_Registration.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}