using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class ConferenceManagement : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadConferences();
            }
        }

        private void LoadConferences(string filterType = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [Conference], [Conference_NAME], [Conference_Type], [Duration_From], [Duration_To], [Conference_Location], [Details] FROM [Conference]";

                    if (!string.IsNullOrEmpty(filterType))
                    {
                        query += " WHERE [Conference_Type] = @Type";
                    }

                    query += " ORDER BY [Duration_From] DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(filterType))
                    {
                        cmd.Parameters.AddWithValue("@Type", filterType);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvConferences.DataSource = dt;
                    gvConferences.DataBind();
                    litTotalConferences.Text = dt.Rows.Count.ToString();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading conferences: " + ex.Message, "danger");
            }
        }

        private bool IsConferenceNameExists(string conferenceName, int excludeConferenceId = 0)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM [Conference] WHERE [Conference_NAME] = @Name AND [Conference] != @ExcludeId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", conferenceName.Trim());
                cmd.Parameters.AddWithValue("@ExcludeId", excludeConferenceId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                return count > 0;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Get form values
                string conferenceName = txtConferenceName.Text.Trim();
                string conferenceType = ddlConferenceType.SelectedValue;
                string location = txtLocation.Text.Trim();
                string startDateStr = txtStartDate.Text;
                string endDateStr = txtEndDate.Text;
                string details = string.IsNullOrEmpty(txtDetails.Text) ? "" : txtDetails.Text;

                // Validation
                if (string.IsNullOrEmpty(conferenceName))
                {
                    ShowMessage("❌ Conference name is required", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(conferenceType) || conferenceType == "-- Select Type --")
                {
                    ShowMessage("❌ Please select a conference type", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(location))
                {
                    ShowMessage("❌ Conference location is required", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(startDateStr))
                {
                    ShowMessage("❌ Start date is required", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(endDateStr))
                {
                    ShowMessage("❌ End date is required", "danger");
                    return;
                }

                // Check for duplicate
                if (IsConferenceNameExists(conferenceName))
                {
                    ShowMessage("⚠️ A conference with this name already exists!", "danger");
                    return;
                }

                // Parse dates
                DateTime startDate = Convert.ToDateTime(startDateStr);
                DateTime endDate = Convert.ToDateTime(endDateStr);

                if (endDate < startDate)
                {
                    ShowMessage("❌ End date cannot be before start date", "danger");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // INSERT with Details field
                    string query = @"INSERT INTO [Conference] 
                                   ([Conference_NAME], [Conference_Type], [Duration_From], [Duration_To], [Conference_Location], [Details]) 
                                   VALUES (@name, @type, @from, @to, @loc, @details)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", conferenceName);
                    cmd.Parameters.AddWithValue("@type", conferenceType);
                    cmd.Parameters.AddWithValue("@from", startDate);
                    cmd.Parameters.AddWithValue("@to", endDate);
                    cmd.Parameters.AddWithValue("@loc", location);
                    cmd.Parameters.AddWithValue("@details", details);

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ClearForm();
                        LoadConferences(ddlFilterType.SelectedValue);
                        ShowMessage("✅ Conference registered successfully!", "success");
                    }
                    else
                    {
                        ShowMessage("❌ Failed to register conference", "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (hfConferenceId.Value == "0")
                {
                    ShowMessage("⚠️ Please select a conference to update", "warning");
                    return;
                }

                // Get form values
                string conferenceName = txtConferenceName.Text.Trim();
                string conferenceType = ddlConferenceType.SelectedValue;
                string location = txtLocation.Text.Trim();
                string startDateStr = txtStartDate.Text;
                string endDateStr = txtEndDate.Text;
                string details = string.IsNullOrEmpty(txtDetails.Text) ? "" : txtDetails.Text;

                // Validation
                if (string.IsNullOrEmpty(conferenceName))
                {
                    ShowMessage("❌ Conference name is required", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(conferenceType) || conferenceType == "-- Select Type --")
                {
                    ShowMessage("❌ Please select a conference type", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(location))
                {
                    ShowMessage("❌ Conference location is required", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(startDateStr))
                {
                    ShowMessage("❌ Start date is required", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(endDateStr))
                {
                    ShowMessage("❌ End date is required", "danger");
                    return;
                }

                int conferenceId = Convert.ToInt32(hfConferenceId.Value);

                // Check for duplicate
                if (IsConferenceNameExists(conferenceName, conferenceId))
                {
                    ShowMessage("⚠️ A conference with this name already exists!", "danger");
                    return;
                }

                // Parse dates
                DateTime startDate = Convert.ToDateTime(startDateStr);
                DateTime endDate = Convert.ToDateTime(endDateStr);

                if (endDate < startDate)
                {
                    ShowMessage("❌ End date cannot be before start date", "danger");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // UPDATE with Details field
                    string query = @"UPDATE [Conference] 
                                   SET [Conference_NAME] = @name, 
                                       [Conference_Type] = @type, 
                                       [Duration_From] = @from, 
                                       [Duration_To] = @to, 
                                       [Conference_Location] = @loc,
                                       [Details] = @details
                                   WHERE [Conference] = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", conferenceId);
                    cmd.Parameters.AddWithValue("@name", conferenceName);
                    cmd.Parameters.AddWithValue("@type", conferenceType);
                    cmd.Parameters.AddWithValue("@from", startDate);
                    cmd.Parameters.AddWithValue("@to", endDate);
                    cmd.Parameters.AddWithValue("@loc", location);
                    cmd.Parameters.AddWithValue("@details", details);

                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ClearForm();
                        LoadConferences(ddlFilterType.SelectedValue);
                        ShowMessage("✅ Conference updated successfully!", "success");
                    }
                    else
                    {
                        ShowMessage("❌ Failed to update conference", "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ShowMessage("🧹 Form cleared", "info");
        }

        private void ClearForm()
        {
            txtConferenceName.Text = "";
            ddlConferenceType.SelectedIndex = 0;
            txtLocation.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
            txtDetails.Text = "";
            hfConferenceId.Value = "0";
        }

        protected void gvConferences_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditConference")
            {
                int conferenceId = Convert.ToInt32(e.CommandArgument);
                LoadConferenceForEdit(conferenceId);
            }
            else if (e.CommandName == "DeleteConference")
            {
                int conferenceId = Convert.ToInt32(e.CommandArgument);
                DeleteConference(conferenceId);
            }
            else if (e.CommandName == "ViewDetails")
            {
                int conferenceId = Convert.ToInt32(e.CommandArgument);
                LoadConferenceDetails(conferenceId);
            }
        }

        private void LoadConferenceForEdit(int conferenceId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [Conference_NAME], [Conference_Type], [Duration_From], [Duration_To], [Conference_Location], [Details] FROM [Conference] WHERE [Conference] = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", conferenceId);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtConferenceName.Text = dr["Conference_NAME"].ToString();
                        ddlConferenceType.SelectedValue = dr["Conference_Type"].ToString();
                        txtStartDate.Text = Convert.ToDateTime(dr["Duration_From"]).ToString("yyyy-MM-dd");
                        txtEndDate.Text = Convert.ToDateTime(dr["Duration_To"]).ToString("yyyy-MM-dd");
                        txtLocation.Text = dr["Conference_Location"].ToString();
                        txtDetails.Text = dr["Details"] != DBNull.Value ? dr["Details"].ToString() : "";
                        hfConferenceId.Value = conferenceId.ToString();
                    }
                    dr.Close();
                    conn.Close();
                }
                ShowMessage("✏️ Edit mode - Update and click Update", "info");

                // Scroll to form
                string script = "window.scrollTo({ top: 0, behavior: 'smooth' });";
                ClientScript.RegisterStartupScript(this.GetType(), "Scroll", script, true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading conference: " + ex.Message, "danger");
            }
        }

        private void LoadConferenceDetails(int conferenceId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [Conference], [Conference_NAME], [Conference_Type], [Duration_From], [Duration_To], [Conference_Location], [Details] FROM [Conference] WHERE [Conference] = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", conferenceId);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        string conferenceIdVal = dr["Conference"].ToString();
                        string conferenceName = dr["Conference_NAME"].ToString();
                        string conferenceType = dr["Conference_Type"].ToString();
                        string conferenceTypeDisplay = conferenceType == "Local" ? "🏠 Local" : "🌍 Foreign";
                        string startDate = Convert.ToDateTime(dr["Duration_From"]).ToString("dddd, MMMM dd, yyyy");
                        string endDate = Convert.ToDateTime(dr["Duration_To"]).ToString("dddd, MMMM dd, yyyy");
                        string location = dr["Conference_Location"].ToString();
                        string details = dr["Details"] != DBNull.Value ? dr["Details"].ToString() : "No additional details available";

                        // Escape for JavaScript
                        conferenceName = conferenceName.Replace("'", "\\'").Replace("\"", "\\\"");
                        location = location.Replace("'", "\\'").Replace("\"", "\\\"");
                        details = details.Replace("'", "\\'").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");

                        string script = $"showDetails('{conferenceIdVal}', '{conferenceName}', '{conferenceTypeDisplay}', '{startDate}', '{endDate}', '{location}', '{details}');";
                        ClientScript.RegisterStartupScript(this.GetType(), "ShowDetails", script, true);
                    }
                    dr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
            }
        }

        private void DeleteConference(int conferenceId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM [Conference] WHERE [Conference] = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", conferenceId);
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        LoadConferences(ddlFilterType.SelectedValue);
                        ShowMessage("✅ Conference deleted successfully!", "success");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting conference: " + ex.Message, "danger");
            }
        }

        protected void gvConferences_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblType = (Label)e.Row.FindControl("lblTypeBadge");
                if (lblType != null)
                {
                    string conferenceType = lblType.Text;
                    if (conferenceType == "Local")
                    {
                        lblType.CssClass = "badge-local";
                        lblType.Text = "🏠 Local";
                    }
                    else if (conferenceType == "Foreign")
                    {
                        lblType.CssClass = "badge-foreign";
                        lblType.Text = "🌍 Foreign";
                    }
                }
            }
        }

        protected void ddlFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadConferences(ddlFilterType.SelectedValue);
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            switch (type)
            {
                case "success":
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    break;
                case "danger":
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    break;
                case "warning":
                    lblMessage.ForeColor = System.Drawing.Color.Orange;
                    break;
                default:
                    lblMessage.ForeColor = System.Drawing.Color.Blue;
                    break;
            }
        }
    }
}