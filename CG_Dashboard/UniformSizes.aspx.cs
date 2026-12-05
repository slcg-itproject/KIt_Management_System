using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class UniformSizes : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private string currentUser = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Get current user (modify based on your authentication system)
            if (Session["UserName"] != null)
            {
                currentUser = Session["UserName"].ToString();
            }
            else
            {
                currentUser = "Admin";
            }

            if (!IsPostBack)
            {
                LoadKitGroups();
                LoadUniformSizes();
                LoadStatistics();

                // Update master page label with user info
                if (Master != null)
                {
                    Label lblUser = (Label)Master.FindControl("Label2");
                    if (lblUser != null)
                    {
                        lblUser.Text = $"👤 {currentUser} | {DateTime.Now:dd MMM yyyy HH:mm}";
                    }
                }
            }

            // Handle postback for delete
            string eventTarget = Request.Params["__EVENTTARGET"];
            string eventArgument = Request.Params["__EVENTARGUMENT"];
            if (!string.IsNullOrEmpty(eventTarget) && eventTarget == "DeleteRecord")
            {
                PerformDelete(Convert.ToInt32(eventArgument));
            }
        }

        private void LoadKitGroups()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT GroupID, GroupName FROM UniformKitGroups WHERE IsActive = 1 ORDER BY GroupName";
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlKitGroup.DataSource = dt;
                    ddlKitGroup.DataTextField = "GroupName";
                    ddlKitGroup.DataValueField = "GroupName";
                    ddlKitGroup.DataBind();
                    ddlKitGroup.Items.Insert(0, new ListItem("-- Select Kit Group --", ""));
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error loading kit groups: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void LoadUniformSizes()
        {
            try
            {
                string genderFilter = ddlGenderFilter.SelectedValue;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query;
                    SqlCommand cmd;

                    if (!string.IsNullOrEmpty(genderFilter))
                    {
                        query = "SELECT SizeID, KitGroup, KitSize, Gender, Priority, IsActive, CreatedBy, ModifiedBy, CreatedDate, LastModified FROM UniformSizes WHERE Gender = @Gender ORDER BY KitGroup, Priority";
                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Gender", genderFilter);
                    }
                    else
                    {
                        query = "SELECT SizeID, KitGroup, KitSize, Gender, Priority, IsActive, CreatedBy, ModifiedBy, CreatedDate, LastModified FROM UniformSizes ORDER BY KitGroup, Gender, Priority";
                        cmd = new SqlCommand(query, con);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvUniformSizes.DataSource = dt;
                    gvUniformSizes.DataBind();
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error loading data: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM UniformSizes", con);
                    lblTotalItems.Text = cmdTotal.ExecuteScalar().ToString();

                    SqlCommand cmdActive = new SqlCommand("SELECT COUNT(*) FROM UniformSizes WHERE IsActive = 1", con);
                    lblActiveItems.Text = cmdActive.ExecuteScalar().ToString();

                    SqlCommand cmdGroups = new SqlCommand("SELECT COUNT(*) FROM UniformKitGroups WHERE IsActive = 1", con);
                    lblKitGroups.Text = cmdGroups.ExecuteScalar().ToString();

                    SqlCommand cmdMale = new SqlCommand("SELECT COUNT(*) FROM UniformSizes WHERE Gender = 'Male'", con);
                    lblMaleItems.Text = cmdMale.ExecuteScalar().ToString();

                    SqlCommand cmdFemale = new SqlCommand("SELECT COUNT(*) FROM UniformSizes WHERE Gender = 'Female'", con);
                    lblFemaleItems.Text = cmdFemale.ExecuteScalar().ToString();

                    SqlCommand cmdUnisex = new SqlCommand("SELECT COUNT(*) FROM UniformSizes WHERE Gender = 'Unisex'", con);
                    lblUnisexItems.Text = cmdUnisex.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading statistics: {ex.Message}");
                // Set default values
                lblTotalItems.Text = "0";
                lblActiveItems.Text = "0";
                lblKitGroups.Text = "0";
                lblMaleItems.Text = "0";
                lblFemaleItems.Text = "0";
                lblUnisexItems.Text = "0";
            }
        }

        protected void btnSaveRecord_Click(object sender, EventArgs e)
        {
            int editingID = Convert.ToInt32(hfEditingSizeID.Value);

            if (editingID == 0)
            {
                AddNewRecord();
            }
            else
            {
                UpdateRecord(editingID);
            }
        }

        private void AddNewRecord()
        {
            try
            {
                if (ddlKitGroup.SelectedIndex == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showErrorMessage('Please select a Kit Group.');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtKitSize.Text))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showErrorMessage('Please enter Kit Size.');", true);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    int priority;

                    // Auto-generate priority if not provided
                    if (string.IsNullOrWhiteSpace(txtPriority.Text))
                    {
                        SqlCommand priorityCmd = new SqlCommand("SELECT ISNULL(MAX(Priority), 0) + 1 FROM UniformSizes WHERE KitGroup = @KitGroup AND Gender = @Gender", con);
                        priorityCmd.Parameters.AddWithValue("@KitGroup", ddlKitGroup.SelectedValue);
                        priorityCmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                        object result = priorityCmd.ExecuteScalar();
                        priority = result != null ? Convert.ToInt32(result) : 1;
                    }
                    else
                    {
                        priority = Convert.ToInt32(txtPriority.Text);
                    }

                    bool isActive = ddlStatus.SelectedValue == "1";

                    // Check for duplicate
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM UniformSizes WHERE KitGroup = @KitGroup AND KitSize = @KitSize AND Gender = @Gender", con);
                    checkCmd.Parameters.AddWithValue("@KitGroup", ddlKitGroup.SelectedValue);
                    checkCmd.Parameters.AddWithValue("@KitSize", txtKitSize.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "showErrorMessage('A record with this Kit Group, Size, and Gender already exists!');", true);
                        return;
                    }

                    // Insert using stored procedure
                    SqlCommand cmd = new SqlCommand("sp_InsertUniformSize", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KitGroup", ddlKitGroup.SelectedValue);
                    cmd.Parameters.AddWithValue("@KitSize", txtKitSize.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                    cmd.Parameters.AddWithValue("@Priority", priority);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@CreatedBy", currentUser);
                    cmd.ExecuteNonQuery();

                    // Clear form
                    ClearForm();

                    LoadUniformSizes();
                    LoadStatistics();

                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showSuccessMessage('Size added successfully!');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error adding record: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void UpdateRecord(int sizeID)
        {
            try
            {
                if (ddlKitGroup.SelectedIndex == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showErrorMessage('Please select a Kit Group.');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtKitSize.Text))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showErrorMessage('Please enter Kit Size.');", true);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    int priority = string.IsNullOrWhiteSpace(txtPriority.Text) ? 0 : Convert.ToInt32(txtPriority.Text);
                    bool isActive = ddlStatus.SelectedValue == "1";

                    SqlCommand cmd = new SqlCommand("sp_UpdateUniformSize", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SizeID", sizeID);
                    cmd.Parameters.AddWithValue("@KitGroup", ddlKitGroup.SelectedValue);
                    cmd.Parameters.AddWithValue("@KitSize", txtKitSize.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                    cmd.Parameters.AddWithValue("@Priority", priority);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@ModifiedBy", currentUser);
                    cmd.ExecuteNonQuery();

                    // Clear form and exit edit mode
                    ClearForm();
                    ResetToAddMode();

                    LoadUniformSizes();
                    LoadStatistics();

                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showSuccessMessage('Size updated successfully!');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error updating record: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void gvUniformSizes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int sizeID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRecord")
            {
                LoadItemForEdit(sizeID);
            }
            else if (e.CommandName == "ViewRecord")
            {
                ViewItemDetails(sizeID);
            }
        }

        private void LoadItemForEdit(int sizeID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM UniformSizes WHERE SizeID = @SizeID", con);
                    cmd.Parameters.AddWithValue("@SizeID", sizeID);

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        hfEditingSizeID.Value = dr["SizeID"].ToString();
                        ddlKitGroup.SelectedValue = dr["KitGroup"].ToString();
                        txtKitSize.Text = dr["KitSize"].ToString();
                        ddlGender.SelectedValue = dr["Gender"].ToString();
                        txtPriority.Text = dr["Priority"].ToString();
                        ddlStatus.SelectedValue = Convert.ToBoolean(dr["IsActive"]) ? "1" : "0";

                        // Show edit mode UI
                        ClientScript.RegisterStartupScript(this.GetType(), "editMode", "showEditMode();", true);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error loading item for edit: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void PerformDelete(int sizeID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM UniformSizes WHERE SizeID = @SizeID", con);
                    cmd.Parameters.AddWithValue("@SizeID", sizeID);

                    // Also log to audit table
                    SqlCommand logCmd = new SqlCommand("INSERT INTO AuditLog (ActionType, TableName, RecordID, PerformedBy, PerformedDate) VALUES ('DELETE', 'UniformSizes', @SizeID, @PerformedBy, GETDATE())", con);
                    logCmd.Parameters.AddWithValue("@SizeID", sizeID);
                    logCmd.Parameters.AddWithValue("@PerformedBy", currentUser);
                    logCmd.ExecuteNonQuery();

                    cmd.ExecuteNonQuery();

                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "showSuccessMessage('Size deleted successfully!');", true);
                    LoadUniformSizes();
                    LoadStatistics();
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error deleting item: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void ViewItemDetails(int sizeID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM UniformSizes WHERE SizeID = @SizeID", con);
                    cmd.Parameters.AddWithValue("@SizeID", sizeID);

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        string statusClass = Convert.ToBoolean(dr["IsActive"]) ? "status-active" : "status-inactive";
                        string statusText = Convert.ToBoolean(dr["IsActive"]) ? "Active" : "Inactive";
                        string genderIcon = dr["Gender"].ToString() == "Male" ? "👨" : (dr["Gender"].ToString() == "Female" ? "👩" : "👥");

                        string html = $@"
                            <div class='card'>
                                <div class='card-body'>
                                    <table class='table table-bordered'>
                                        <tr>
                                            <th width='40%'><i class='fas fa-id-badge'></i> Size ID:</th>
                                            <td><strong>{dr["SizeID"]}</strong></td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-folder-tree'></i> Kit Group:</th>
                                            <td><span class='group-badge'>{dr["KitGroup"]}</span></td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-ruler'></i> Kit Size:</th>
                                            <td><span class='badge badge-primary badge-pill px-3 py-2'>{dr["KitSize"]}</span></td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-venus-mars'></i> Gender:</th>
                                            <td>{genderIcon} {dr["Gender"]}</td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-sort-numeric-down'></i> Priority:</th>
                                            <td><span class='priority-number'>{dr["Priority"]}</span></td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-toggle-on'></i> Status:</th>
                                            <td><span class='status-badge {statusClass}'>{statusText}</span></td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-user-plus'></i> Created By:</th>
                                            <td>{dr["CreatedBy"]}</td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-calendar-plus'></i> Created Date:</th>
                                            <td>{Convert.ToDateTime(dr["CreatedDate"]):dd MMM yyyy, hh:mm tt}</td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-user-edit'></i> Modified By:</th>
                                            <td>{dr["ModifiedBy"]}</td>
                                        </tr>
                                        <tr>
                                            <th><i class='fas fa-calendar-edit'></i> Last Modified:</th>
                                            <td>{Convert.ToDateTime(dr["LastModified"]):dd MMM yyyy, hh:mm tt}</td>
                                        </tr>
                                    </table>
                                </div>
                            </div>";

                        string safeHtml = html.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
                        ClientScript.RegisterStartupScript(this.GetType(), "view", $"document.getElementById('viewContent').innerHTML = '{safeHtml}'; $('#viewModal').modal('show');", true);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error viewing details: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                string genderFilter = ddlGenderFilter.SelectedValue;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"SELECT SizeID, KitGroup, KitSize, Gender, Priority, IsActive, CreatedBy, ModifiedBy, CreatedDate, LastModified 
                                   FROM UniformSizes 
                                   WHERE KitGroup LIKE @SearchTerm 
                                      OR KitSize LIKE @SearchTerm 
                                      OR Gender LIKE @SearchTerm 
                                   ORDER BY KitGroup, Gender, Priority";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Apply gender filter if needed
                    if (!string.IsNullOrEmpty(genderFilter))
                    {
                        DataView dv = dt.DefaultView;
                        dv.RowFilter = $"Gender = '{genderFilter}'";
                        gvUniformSizes.DataSource = dv.ToTable();
                    }
                    else
                    {
                        gvUniformSizes.DataSource = dt;
                    }
                    gvUniformSizes.DataBind();

                    if (dt.Rows.Count == 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "info", "showErrorMessage('No matching records found.');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error searching: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlGenderFilter.SelectedIndex = 0;
            LoadUniformSizes();
            LoadStatistics();
            ClientScript.RegisterStartupScript(this.GetType(), "refresh", "showSuccessMessage('Data refreshed successfully!');", true);
        }

        protected void ddlGenderFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadUniformSizes();
            LoadStatistics();
        }

        protected void gvUniformSizes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUniformSizes.PageIndex = e.NewPageIndex;
            LoadUniformSizes();
        }

        protected void gvUniformSizes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f8f9fa'";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor=''";
            }
        }

        protected void btnViewAudit_Click(object sender, EventArgs e)
        {
            LoadAuditLog();
            ClientScript.RegisterStartupScript(this.GetType(), "showAudit", "$('#auditModal').modal('show');", true);
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ClearForm();
            ResetToAddMode();
            ClientScript.RegisterStartupScript(this.GetType(), "resetMode", "hideEditMode(); showSuccessMessage('Edit cancelled.');", true);
        }

        private void LoadAuditLog()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT TOP 50 LogID, ActionType, TableName, RecordID, OldValue, NewValue, PerformedBy, PerformedDate 
                                                     FROM AuditLog ORDER BY PerformedDate DESC", con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    string html = "<div class='list-group'>";
                    foreach (DataRow row in dt.Rows)
                    {
                        string actionClass = row["ActionType"].ToString() == "INSERT" ? "success" :
                                           (row["ActionType"].ToString() == "UPDATE" ? "warning" : "danger");

                        string actionIcon = row["ActionType"].ToString() == "INSERT" ? "plus-circle" :
                                           (row["ActionType"].ToString() == "UPDATE" ? "edit" : "trash-alt");

                        html += $@"
                            <div class='list-group-item list-group-item-{actionClass} list-group-item-action'>
                                <div class='d-flex w-100 justify-content-between'>
                                    <h6 class='mb-1'><i class='fas fa-{actionIcon}'></i> {row["ActionType"]}</h6>
                                    <small>{Convert.ToDateTime(row["PerformedDate"]):dd MMM yyyy HH:mm:ss}</small>
                                </div>
                                <p class='mb-1 small'>Table: {row["TableName"]} | Record ID: {row["RecordID"]}</p>
                                <p class='mb-0 small text-muted'>
                                    <i class='fas fa-user'></i> By: {row["PerformedBy"]}
                                </p>";

                        if (row["OldValue"] != DBNull.Value && !string.IsNullOrEmpty(row["OldValue"].ToString()))
                        {
                            html += $"<p class='mb-0 small mt-1'><strong>Old Value:</strong> {row["OldValue"]}</p>";
                        }
                        if (row["NewValue"] != DBNull.Value && !string.IsNullOrEmpty(row["NewValue"].ToString()))
                        {
                            html += $"<p class='mb-0 small'><strong>New Value:</strong> {row["NewValue"]}</p>";
                        }

                        html += "</div>";
                    }
                    html += "</div>";

                    if (dt.Rows.Count == 0)
                    {
                        html = "<div class='text-center p-5'><i class='fas fa-history fa-3x text-muted mb-3'></i><p>No audit logs found.</p></div>";
                    }

                    string safeHtml = html.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
                    ClientScript.RegisterStartupScript(this.GetType(), "audit", $"document.getElementById('auditContent').innerHTML = '{safeHtml}';", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"showErrorMessage('Error loading audit log: {ex.Message.Replace("'", "\\'")}');", true);
            }
        }

        private void ClearForm()
        {
            hfEditingSizeID.Value = "0";
            if (ddlKitGroup.Items.Count > 0) ddlKitGroup.SelectedIndex = 0;
            txtKitSize.Text = "";
            if (ddlGender.Items.Count > 0) ddlGender.SelectedIndex = 0;
            txtPriority.Text = "";
            if (ddlStatus.Items.Count > 0) ddlStatus.SelectedIndex = 0;
        }

        private void ResetToAddMode()
        {
            hfEditingSizeID.Value = "0";
            if (ddlKitGroup.Items.Count > 0) ddlKitGroup.SelectedIndex = 0;
            txtKitSize.Text = "";
            if (ddlGender.Items.Count > 0) ddlGender.SelectedIndex = 0;
            txtPriority.Text = "";
            if (ddlStatus.Items.Count > 0) ddlStatus.SelectedIndex = 0;
        }
    }
}