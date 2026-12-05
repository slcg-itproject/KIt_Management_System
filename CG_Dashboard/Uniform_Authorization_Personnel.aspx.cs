using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Authorization_Personnel : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string hrmsConnection = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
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

            if (!IsPostBack)
            {
                LoadPersonnel();
                LoadStatistics();
                LoadSearchResults();
                UpdateInboxBadge();

                if (Master != null)
                {
                    Label lblUser = (Label)Master.FindControl("Label2");
                    if (lblUser != null)
                    {
                        lblUser.Text = "User: " + currentUser + " | " + DateTime.Now.ToString("dd MMM yyyy HH:mm");
                    }
                }
            }

            // Handle postback for delete
            string eventTarget = Request.Params["__EVENTTARGET"];
            string eventArgument = Request.Params["__EVENTARGUMENT"];

            if (!string.IsNullOrEmpty(eventTarget))
            {
                if (eventTarget == "DeleteRecord")
                {
                    PerformDelete(Convert.ToInt32(eventArgument));
                }
                else if (eventTarget == "ToggleStatus")
                {
                    PerformToggleStatus(Convert.ToInt32(eventArgument));
                }
            }
        }

        #region Database Methods

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null, string connString = null)
        {
            string cs = string.IsNullOrEmpty(connString) ? connectionString : connString;
            using (SqlConnection conn = new SqlConnection(cs))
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

        private int ExecuteNonQuery(string query, SqlParameter[] parameters = null, string connString = null)
        {
            string cs = string.IsNullOrEmpty(connString) ? connectionString : connString;
            using (SqlConnection conn = new SqlConnection(cs))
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

        private object ExecuteScalar(string query, SqlParameter[] parameters = null, string connString = null)
        {
            string cs = string.IsNullOrEmpty(connString) ? connectionString : connString;
            using (SqlConnection conn = new SqlConnection(cs))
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

        #region Helper Methods

        protected string GetPhotoUrl(string nationalID)
        {
            try
            {
                if (string.IsNullOrEmpty(nationalID))
                    return "";

                string query = "SELECT HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @NationalID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@NationalID", nationalID)
                };

                using (SqlConnection conn = new SqlConnection(hrmsConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddRange(parameters);
                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] imageData = (byte[])result;
                            if (imageData.Length > 0)
                            {
                                string base64String = Convert.ToBase64String(imageData);
                                return "data:image/jpeg;base64," + base64String;
                            }
                        }
                    }
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        protected string GetRoleIcon(string role)
        {
            switch (role)
            {
                case "Admin": return "crown";
                case "Authorizer": return "user-shield";
                default: return "eye";
            }
        }

        #endregion

        #region Load Data Methods

        private void LoadPersonnel()
        {
            string search = txtSearch.Text.Trim();

            string query = @"SELECT AuthID, OfficialNo, NationalID, FullName, RankRate, 
                                    Status, Role, CreatedDate, ModifiedDate
                             FROM AuthorizationPersonnel";

            if (!string.IsNullOrEmpty(search))
            {
                query += @" WHERE FullName LIKE @Search 
                           OR OfficialNo LIKE @Search 
                           OR NationalID LIKE @Search";
            }

            query += " ORDER BY FullName";

            DataTable dt;
            if (!string.IsNullOrEmpty(search))
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Search", "%" + search + "%")
                };
                dt = ExecuteQuery(query, parameters);
            }
            else
            {
                dt = ExecuteQuery(query);
            }

            gvPersonnel.DataSource = dt;
            gvPersonnel.DataBind();
            lblRecordCount.Text = dt.Rows.Count.ToString();
        }

        private void LoadSearchResults()
        {
            string search = txtSearchPerson.Text.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                try
                {
                    string query = @"SELECT TOP 20 
                                     OFFICIAL_NO_Navy, 
                                     NATIONAL_ID, 
                                     FULL_NAME, 
                                     RANK_RATE
                                     FROM SLCG_Person
                                     WHERE OFFICIAL_NO_Navy LIKE '%' + @Search + '%'
                                     OR NATIONAL_ID LIKE '%' + @Search + '%'
                                     OR FULL_NAME LIKE '%' + @Search + '%'
                                     OR OCGN_SLCG_number LIKE '%' + @Search + '%'
                                     ORDER BY FULL_NAME";

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Search", search)
                    };

                    DataTable dt = ExecuteQuery(query, parameters, hrmsConnection);

                    gvSearchResults.DataSource = dt;
                    gvSearchResults.DataBind();
                    pnlSearchResults.Visible = (dt.Rows.Count > 0);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "searchError",
                        "showErrorMessage('Error searching: " + ex.Message.Replace("'", "\\'") + "');", true);
                    pnlSearchResults.Visible = false;
                }
            }
            else
            {
                pnlSearchResults.Visible = false;
            }
        }

        private void LoadStatistics()
        {
            try
            {
                string totalQuery = "SELECT COUNT(*) FROM AuthorizationPersonnel";
                object totalResult = ExecuteScalar(totalQuery);
                lblTotal.Text = totalResult.ToString();
                lblTotalCount.Text = totalResult.ToString();

                string activeQuery = "SELECT COUNT(*) FROM AuthorizationPersonnel WHERE Status = 'Active'";
                lblActive.Text = ExecuteScalar(activeQuery).ToString();

                string inactiveQuery = "SELECT COUNT(*) FROM AuthorizationPersonnel WHERE Status = 'Inactive'";
                lblInactive.Text = ExecuteScalar(inactiveQuery).ToString();

                string pendingQuery = @"SELECT COUNT(*) FROM INBOX 
                                        WHERE Certified_officer_ID = @UserId 
                                        AND MSG_Status = 'Pending'";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserId", currentUser)
                };
                lblPendingAuth.Text = ExecuteScalar(pendingQuery, parameters).ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading statistics: " + ex.Message);
                lblTotal.Text = "0";
                lblActive.Text = "0";
                lblInactive.Text = "0";
                lblPendingAuth.Text = "0";
            }
        }

        private void UpdateInboxBadge()
        {
            try
            {
                string query = @"SELECT COUNT(*) FROM INBOX 
                                 WHERE Certified_officer_ID = @UserId 
                                 AND MSG_Status = 'Pending'";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserId", currentUser)
                };
                int count = Convert.ToInt32(ExecuteScalar(query, parameters));

                ClientScript.RegisterStartupScript(this.GetType(), "inboxBadge",
                    "$('#inboxBadge').text('" + count + "');", true);
            }
            catch { }
        }

        #endregion

        #region Search Events

        protected void btnSearchPersonnel_Click(object sender, EventArgs e)
        {
            LoadSearchResults();
            if (pnlSearchResults.Visible == false)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noResults",
                    "showErrorMessage('No personnel found. Try a different search term.');", true);
            }
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchPerson.Text = "";
            hdnSelectedNIC.Value = "";
            hdnSelectedOfficialNo.Value = "";
            hdnSelectedName.Value = "";
            txtSelectedPerson.Text = "";
            lblSelectedInfo.Visible = false;
            pnlSearchResults.Visible = false;
            gvSearchResults.DataSource = null;
            gvSearchResults.DataBind();
        }

        protected void gvSearchResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvSearchResults.SelectedRow;
            if (row != null)
            {
                string nic = gvSearchResults.DataKeys[row.RowIndex].Value.ToString();
                string officialNo = row.Cells[1].Text;
                string fullName = row.Cells[3].Text;

                hdnSelectedNIC.Value = nic;
                hdnSelectedOfficialNo.Value = officialNo;
                hdnSelectedName.Value = fullName;
                txtSelectedPerson.Text = fullName + " (" + officialNo + ")";
                lblSelectedInfo.Visible = true;
                lblSelectedInfo.Text = "Selected: " + fullName;

                pnlSearchResults.Visible = false;
            }
        }

        #endregion

        #region Add Personnel

        protected void btnAddPersonnel_Click(object sender, EventArgs e)
        {
            string nationalID = hdnSelectedNIC.Value;

            if (string.IsNullOrEmpty(nationalID))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noSelection",
                    "showErrorMessage('Please search and select a personnel first.');", true);
                return;
            }

            string checkQuery = "SELECT COUNT(*) FROM AuthorizationPersonnel WHERE NationalID = @NationalID";
            SqlParameter[] checkParams = new SqlParameter[]
            {
                new SqlParameter("@NationalID", nationalID)
            };

            int existing = Convert.ToInt32(ExecuteScalar(checkQuery, checkParams));
            if (existing > 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "exists",
                    "showErrorMessage('Personnel already exists in authorization list.');", true);
                return;
            }

            try
            {
                string getPersonQuery = "SELECT OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE FROM SLCG_Person WHERE NATIONAL_ID = @NationalID";
                SqlParameter[] getParams = new SqlParameter[]
                {
                    new SqlParameter("@NationalID", nationalID)
                };

                DataTable personData = ExecuteQuery(getPersonQuery, getParams, hrmsConnection);

                if (personData.Rows.Count == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "notFound",
                        "showErrorMessage('Personnel not found in the system. Please check the NIC number.');", true);
                    return;
                }

                DataRow row = personData.Rows[0];
                string officialNo = row["OFFICIAL_NO_Navy"]?.ToString() ?? "";
                string fullName = row["FULL_NAME"]?.ToString() ?? "";
                string rankRate = row["RANK_RATE"]?.ToString() ?? "";

                string insertQuery = @"INSERT INTO AuthorizationPersonnel 
                                       (OfficialNo, NationalID, FullName, RankRate, Status, Role, CreatedBy)
                                       VALUES (@OfficialNo, @NationalID, @FullName, @RankRate, 'Active', 'Authorizer', @CreatedBy)";

                SqlParameter[] insertParams = new SqlParameter[]
                {
                    new SqlParameter("@OfficialNo", officialNo),
                    new SqlParameter("@NationalID", nationalID),
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@RankRate", rankRate),
                    new SqlParameter("@CreatedBy", currentUser)
                };

                int result = ExecuteNonQuery(insertQuery, insertParams);

                if (result > 0)
                {
                    LogAudit("INSERT", "AuthorizationPersonnel", null, null,
                        "Added personnel with NIC: " + nationalID, currentUser);

                    btnClearSearch_Click(null, null);
                    LoadPersonnel();
                    LoadStatistics();

                    ClientScript.RegisterStartupScript(this.GetType(), "success",
                        "showSuccessMessage('Personnel added successfully!');", true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "error",
                        "showErrorMessage('Failed to add personnel.');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        #endregion

        #region Toggle Status (Active/Disable)

        private void PerformToggleStatus(int authID)
        {
            try
            {
                // Get current status and name
                string infoQuery = "SELECT Status, FullName FROM AuthorizationPersonnel WHERE AuthID = @AuthID";
                SqlParameter[] infoParams = new SqlParameter[]
                {
                    new SqlParameter("@AuthID", authID)
                };
                DataTable infoData = ExecuteQuery(infoQuery, infoParams);

                if (infoData.Rows.Count == 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "notFound",
                        "showErrorMessage('Personnel not found.');", true);
                    return;
                }

                string currentStatus = infoData.Rows[0]["Status"].ToString();
                string fullName = infoData.Rows[0]["FullName"].ToString();
                string newStatus = currentStatus == "Active" ? "Inactive" : "Active";

                // Update status
                string updateQuery = @"UPDATE AuthorizationPersonnel 
                                       SET Status = @Status, 
                                           ModifiedDate = GETDATE(),
                                           ModifiedBy = @ModifiedBy
                                       WHERE AuthID = @AuthID";

                SqlParameter[] updateParams = new SqlParameter[]
                {
                    new SqlParameter("@AuthID", authID),
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@ModifiedBy", currentUser)
                };

                int result = ExecuteNonQuery(updateQuery, updateParams);

                if (result > 0)
                {
                    LogAudit("UPDATE_STATUS", "AuthorizationPersonnel", authID,
                        "Status: " + currentStatus, "Status: " + newStatus, currentUser);

                    ClientScript.RegisterStartupScript(this.GetType(), "success",
                        "showSuccessMessage('Personnel " + (newStatus == "Active" ? "activated" : "disabled") + " successfully!');", true);

                    LoadPersonnel();
                    LoadStatistics();
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "error",
                        "showErrorMessage('Failed to update status.');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        #endregion

        #region GridView Events

        protected void gvPersonnel_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int authID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRecord")
            {
                LoadPersonnelForEdit(authID);
                ClientScript.RegisterStartupScript(this.GetType(), "showEdit", "showEditModal();", true);
            }
            else if (e.CommandName == "ViewRecord")
            {
                ViewPersonnelDetails(authID);
                ClientScript.RegisterStartupScript(this.GetType(), "showView", "showViewModal();", true);
            }
        }

        private void LoadPersonnelForEdit(int authID)
        {
            try
            {
                string query = "SELECT * FROM AuthorizationPersonnel WHERE AuthID = @AuthID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AuthID", authID)
                };

                DataTable dt = ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hdnEditID.Value = authID.ToString();
                    txtEditName.Text = row["FullName"].ToString();
                    txtEditNIC.Text = row["NationalID"].ToString();
                    txtEditRank.Text = row["RankRate"].ToString();
                    ddlEditStatus.SelectedValue = row["Status"].ToString();
                    ddlEditRole.SelectedValue = row["Role"].ToString();

                    string nationalID = row["NationalID"].ToString();
                    string photoUrl = GetPhotoUrl(nationalID);
                    if (!string.IsNullOrEmpty(photoUrl))
                    {
                        imgEditPhoto.ImageUrl = photoUrl;
                        imgEditPhoto.Visible = true;
                        lblEditPlaceholder.Visible = false;
                    }
                    else
                    {
                        imgEditPhoto.Visible = false;
                        lblEditPlaceholder.Visible = true;
                        string name = row["FullName"].ToString();
                        lblEditPlaceholder.Text = name.Length > 0 ? name[0].ToString().ToUpper() : "?";
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error loading details: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        private void ViewPersonnelDetails(int authID)
        {
            try
            {
                string query = "SELECT * FROM AuthorizationPersonnel WHERE AuthID = @AuthID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AuthID", authID)
                };

                DataTable dt = ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string nationalID = row["NationalID"].ToString();
                    string photoUrl = GetPhotoUrl(nationalID);

                    string photoHtml = "";
                    if (!string.IsNullOrEmpty(photoUrl))
                    {
                        photoHtml = "<img src='" + photoUrl + "' class='personnel-photo-lg mb-3' />";
                    }
                    else
                    {
                        string name = row["FullName"].ToString();
                        char initial = name.Length > 0 ? name[0] : '?';
                        photoHtml = "<div class='photo-placeholder-lg mb-3'>" + initial + "</div>";
                    }

                    string html = "";
                    html += "<div class='text-center'>" + photoHtml + "</div>";
                    html += "<div class='row g-3'>";
                    html += "<div class='col-md-6'><label class='text-muted small'>Official No</label><p class='fw-bold'>" + row["OfficialNo"] + "</p></div>";
                    html += "<div class='col-md-6'><label class='text-muted small'>NIC</label><p class='fw-bold'>" + row["NationalID"] + "</p></div>";
                    html += "<div class='col-12'><label class='text-muted small'>Full Name</label><p class='fw-bold'>" + row["FullName"] + "</p></div>";
                    html += "<div class='col-md-6'><label class='text-muted small'>Rank</label><p class='fw-bold'>" + row["RankRate"] + "</p></div>";

                    string statusClass = row["Status"].ToString() == "Active" ? "status-active" : "status-inactive";
                    html += "<div class='col-md-6'><label class='text-muted small'>Status</label><p><span class='status-badge " + statusClass + "'>" + row["Status"] + "</span></p></div>";

                    string roleLower = row["Role"].ToString().ToLower();
                    html += "<div class='col-md-6'><label class='text-muted small'>Role</label><p><span class='role-badge role-" + roleLower + "'>" + row["Role"] + "</span></p></div>";

                    html += "<div class='col-md-6'><label class='text-muted small'>Created By</label><p class='fw-bold'>" + row["CreatedBy"] + "</p></div>";

                    string createdDate = row["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(row["CreatedDate"]).ToString("dd MMM yyyy HH:mm") : "N/A";
                    html += "<div class='col-md-6'><label class='text-muted small'>Created Date</label><p class='fw-bold'>" + createdDate + "</p></div>";

                    string modifiedDate = row["ModifiedDate"] != DBNull.Value ? Convert.ToDateTime(row["ModifiedDate"]).ToString("dd MMM yyyy HH:mm") : "N/A";
                    html += "<div class='col-12'><label class='text-muted small'>Last Modified</label><p class='fw-bold'>" + modifiedDate + "</p></div>";
                    html += "</div>";

                    string safeHtml = html.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
                    ClientScript.RegisterStartupScript(this.GetType(), "viewContent",
                        "document.getElementById('viewContent').innerHTML = '" + safeHtml + "';", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error viewing details: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void gvPersonnel_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f7fafc'";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor=''";

                Image imgPhoto = (Image)e.Row.FindControl("imgPersonnel");
                if (imgPhoto != null)
                {
                    DataRowView drv = (DataRowView)e.Row.DataItem;
                    string nationalID = drv["NationalID"]?.ToString();
                    if (!string.IsNullOrEmpty(nationalID))
                    {
                        string photoUrl = GetPhotoUrl(nationalID);
                        if (!string.IsNullOrEmpty(photoUrl))
                        {
                            imgPhoto.ImageUrl = photoUrl;
                        }
                        else
                        {
                            string name = drv["FullName"]?.ToString() ?? "?";
                            char initial = name.Length > 0 ? name[0] : '?';
                            imgPhoto.ImageUrl = "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='40' height='40'%3E%3Crect width='40' height='40' fill='%23667eea'/%3E%3Ctext x='20' y='26' text-anchor='middle' fill='white' font-size='18' font-weight='bold' font-family='Arial'%3E" + initial + "%3C/text%3E%3C/svg%3E";
                        }
                    }
                }
            }
        }

        protected void gvPersonnel_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPersonnel.PageIndex = e.NewPageIndex;
            LoadPersonnel();
        }

        #endregion

        #region Update Personnel

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int authID = Convert.ToInt32(hdnEditID.Value);
            string status = ddlEditStatus.SelectedValue;
            string role = ddlEditRole.SelectedValue;

            if (authID == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Invalid personnel ID.');", true);
                return;
            }

            string oldQuery = "SELECT Status, Role FROM AuthorizationPersonnel WHERE AuthID = @AuthID";
            SqlParameter[] oldParams = new SqlParameter[]
            {
                new SqlParameter("@AuthID", authID)
            };
            DataTable oldData = ExecuteQuery(oldQuery, oldParams);
            string oldValue = oldData.Rows.Count > 0 ?
                "Status: " + oldData.Rows[0]["Status"] + ", Role: " + oldData.Rows[0]["Role"] : "";

            string query = @"UPDATE AuthorizationPersonnel 
                             SET Status = @Status, 
                                 Role = @Role,
                                 ModifiedDate = GETDATE(),
                                 ModifiedBy = @ModifiedBy
                             WHERE AuthID = @AuthID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@AuthID", authID),
                new SqlParameter("@Status", status),
                new SqlParameter("@Role", role),
                new SqlParameter("@ModifiedBy", currentUser)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    LogAudit("UPDATE", "AuthorizationPersonnel", authID, oldValue,
                        "Status: " + status + ", Role: " + role, currentUser);

                    ClientScript.RegisterStartupScript(this.GetType(), "success",
                        "showSuccessMessage('Personnel updated successfully!');", true);

                    LoadPersonnel();
                    LoadStatistics();
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "error",
                        "showErrorMessage('Failed to update personnel.');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        #endregion

        #region Delete Method

        private void PerformDelete(int authID)
        {
            try
            {
                string nameQuery = "SELECT FullName FROM AuthorizationPersonnel WHERE AuthID = @AuthID";
                SqlParameter[] nameParams = new SqlParameter[]
                {
                    new SqlParameter("@AuthID", authID)
                };
                object nameResult = ExecuteScalar(nameQuery, nameParams);
                string fullName = nameResult?.ToString() ?? "Unknown";

                string query = "DELETE FROM AuthorizationPersonnel WHERE AuthID = @AuthID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AuthID", authID)
                };

                int result = ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    LogAudit("DELETE", "AuthorizationPersonnel", authID,
                        "Removed personnel: " + fullName, null, currentUser);

                    ClientScript.RegisterStartupScript(this.GetType(), "success",
                        "showSuccessMessage('Personnel removed successfully!');", true);
                    LoadPersonnel();
                    LoadStatistics();
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "error",
                        "showErrorMessage('Failed to remove personnel.');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        #endregion

        #region Button Events

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPersonnel();
            LoadStatistics();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadPersonnel();
            LoadStatistics();
            ClientScript.RegisterStartupScript(this.GetType(), "refresh",
                "showSuccessMessage('Data refreshed successfully!');", true);
        }

        protected void btnViewAudit_Click(object sender, EventArgs e)
        {
            LoadAuditLog();
            ClientScript.RegisterStartupScript(this.GetType(), "showAudit", "showAuditModal();", true);
        }

        #endregion

        #region Audit Log

        private void LogAudit(string actionType, string tableName, int? recordID,
            string oldValue, string newValue, string performedBy)
        {
            string query = @"INSERT INTO AuditLog 
                             (ActionType, TableName, RecordID, OldValue, NewValue, PerformedBy)
                             VALUES (@ActionType, @TableName, @RecordID, @OldValue, 
                                     @NewValue, @PerformedBy)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ActionType", actionType),
                new SqlParameter("@TableName", tableName),
                new SqlParameter("@RecordID", recordID.HasValue ? (object)recordID.Value : DBNull.Value),
                new SqlParameter("@OldValue", string.IsNullOrEmpty(oldValue) ? DBNull.Value : (object)oldValue),
                new SqlParameter("@NewValue", string.IsNullOrEmpty(newValue) ? DBNull.Value : (object)newValue),
                new SqlParameter("@PerformedBy", performedBy)
            };

            ExecuteNonQuery(query, parameters);
        }

        private void LoadAuditLog()
        {
            try
            {
                string query = @"SELECT TOP 50 LogID, ActionType, TableName, RecordID, 
                                        OldValue, NewValue, PerformedBy, PerformedDate 
                                 FROM AuditLog 
                                 WHERE TableName = 'AuthorizationPersonnel'
                                 ORDER BY PerformedDate DESC";

                DataTable dt = ExecuteQuery(query);

                string html = "<div class='list-group'>";
                foreach (DataRow row in dt.Rows)
                {
                    string actionType = row["ActionType"].ToString();
                    string actionClass = actionType == "INSERT" ? "success" : (actionType == "UPDATE" ? "warning" : "danger");
                    string actionIcon = actionType == "INSERT" ? "plus-circle" : (actionType == "UPDATE" ? "edit" : "trash-alt");

                    html += "<div class='list-group-item list-group-item-" + actionClass + " list-group-item-action'>";
                    html += "<div class='d-flex w-100 justify-content-between'>";
                    html += "<h6 class='mb-1'><i class='fas fa-" + actionIcon + "'></i> " + actionType + "</h6>";
                    html += "<small>" + Convert.ToDateTime(row["PerformedDate"]).ToString("dd MMM yyyy HH:mm:ss") + "</small>";
                    html += "</div>";
                    html += "<p class='mb-1 small'>Table: " + row["TableName"] + " | Record ID: " + row["RecordID"] + "</p>";
                    html += "<p class='mb-0 small text-muted'><i class='fas fa-user'></i> By: " + row["PerformedBy"] + "</p>";

                    if (row["OldValue"] != DBNull.Value && !string.IsNullOrEmpty(row["OldValue"]?.ToString()))
                    {
                        html += "<p class='mb-0 small mt-1'><strong>Old Value:</strong> " + row["OldValue"] + "</p>";
                    }
                    if (row["NewValue"] != DBNull.Value && !string.IsNullOrEmpty(row["NewValue"]?.ToString()))
                    {
                        html += "<p class='mb-0 small'><strong>New Value:</strong> " + row["NewValue"] + "</p>";
                    }

                    html += "</div>";
                }
                html += "</div>";

                if (dt.Rows.Count == 0)
                {
                    html = "<div class='empty-state'><i class='fas fa-history'></i><h5>No Audit Logs</h5><p>No activity recorded yet.</p></div>";
                }

                string safeHtml = html.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
                ClientScript.RegisterStartupScript(this.GetType(), "audit",
                    "document.getElementById('auditContent').innerHTML = '" + safeHtml + "';", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "showErrorMessage('Error loading audit log: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        #endregion
    }
}