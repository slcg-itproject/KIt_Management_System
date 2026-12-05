using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCGService : System.Web.UI.Page
    {
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        // Properties to store state
        private int CurrentEntryID
        {
            get
            {
                if (ViewState["CurrentEntryID"] != null)
                    return Convert.ToInt32(ViewState["CurrentEntryID"]);
                return 0;
            }
            set
            {
                ViewState["CurrentEntryID"] = value;
            }
        }

        private bool IsUpdateMode
        {
            get
            {
                if (ViewState["IsUpdateMode"] != null)
                    return Convert.ToBoolean(ViewState["IsUpdateMode"]);
                return false;
            }
            set
            {
                ViewState["IsUpdateMode"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyActionPermissions();
            if (!IsPostBack)
            {
                LoadBaseNames(); // Load Base names on initial page load
                HideMessage();
                ResetUpdateMode();
                string transferredNic = Session["HRMSServiceSearchNIC"] as string;
                Session.Remove("HRMSServiceSearchNIC");
                if (!string.IsNullOrWhiteSpace(transferredNic))
                {
                    ddlSearchBy.SelectedValue = "By NIC";
                    txtSearch.Text = transferredNic;
                    SearchByNIC(transferredNic);
                }
            }
        }

        private void ApplyActionPermissions()
        {
            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl);

            // Hide or show Action column in GridView
            if (GridView1.Columns.Count > 11)
            {
                GridView1.Columns[11].Visible = canPerformActions;
            }

            // Hide or show Update / Delete section
            Panel3.Visible = canPerformActions;

            // Form action buttons
            if (!canPerformActions)
            {
                btnSave.Visible = false;
                btnUpdate.Visible = false;
                btnCancelUpdate.Visible = false;
                btnLoadForUpdate.Visible = false;
                btnDeleteByEntryNo.Visible = false;
            }
            else
            {
                btnSave.Visible = !IsUpdateMode;
                btnUpdate.Visible = IsUpdateMode;
                btnCancelUpdate.Visible = IsUpdateMode;
                btnLoadForUpdate.Visible = true;
                btnDeleteByEntryNo.Visible = true;
            }
        }

        private void LoadBaseNames()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT DISTINCT Base_NAME FROM Base_Station WHERE Base_NAME IS NOT NULL ORDER BY Base_NAME", con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        DropDownList1.Items.Clear();
                        DropDownList1.Items.Add(new ListItem("-- Select Base --", ""));

                        while (dr.Read())
                        {
                            string baseName = dr["Base_NAME"].ToString();
                            if (!string.IsNullOrEmpty(baseName))
                            {
                                DropDownList1.Items.Add(new ListItem(baseName, baseName));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add(new ListItem("-- Error Loading --", ""));
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedBase = DropDownList1.SelectedValue;
            if (!string.IsNullOrEmpty(selectedBase))
            {
                LoadStationsForBase(selectedBase);
            }
        }

        private void LoadStationsForBase(string baseName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT DISTINCT Station_NAME FROM Base_Station WHERE Base_NAME = @BaseName AND Station_NAME IS NOT NULL ORDER BY Station_NAME", con))
                {
                    cmd.Parameters.AddWithValue("@BaseName", baseName);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        DropDownList2.Items.Clear();
                        DropDownList2.Items.Add(new ListItem("-- Select Station --", ""));

                        while (dr.Read())
                        {
                            string stationName = dr["Station_NAME"].ToString();
                            if (!string.IsNullOrEmpty(stationName))
                            {
                                DropDownList2.Items.Add(new ListItem(stationName, stationName));
                            }
                        }

                        if (DropDownList2.Items.Count == 1)
                        {
                            DropDownList2.Items.Add(new ListItem("No stations found", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DropDownList2.Items.Clear();
                DropDownList2.Items.Add(new ListItem("-- Error Loading Stations --", ""));
            }
        }

        // UPDATED: BindGridView with sorting by From Date (Oldest to Newest)
        private void BindGridView(string navyID = "")
        {
            try
            {
                string query = @"SELECT [SR_Entery_Numberint], [SR_Number], [RANK_RATE], 
                                [From_IN_Date], [ToDate], [DTG], [REF_Date], 
                                [BASE], [Station], [Appoinment], [Remarks]
                                FROM [service_record]";

                // If Navy ID is provided, filter by it
                if (!string.IsNullOrEmpty(navyID))
                {
                    query += " WHERE [OFFICIAL_NO_Navy] = @NavyID";
                }

                // ORDER BY From Date in ASCENDING order (oldest to newest)
                query += " ORDER BY [From_IN_Date] ASC";

                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(navyID))
                    {
                        cmd.Parameters.AddWithValue("@NavyID", navyID);
                    }

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    if (GridView1.Columns.Count > 11)
                    {
                        GridView1.Columns[11].Visible = PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl);
                    }

                    // Update record count label
                    if (!string.IsNullOrEmpty(navyID))
                    {
                        lblRecordCount.Text = $"Records Found: {dt.Rows.Count} for Navy ID: {navyID}";
                    }
                    else
                    {
                        lblRecordCount.Text = $"Total Records: {dt.Rows.Count}";
                    }

                    // Store Navy ID in ViewState for paging
                    ViewState["CurrentNavyID"] = navyID;
                }
            }
            catch (Exception ex)
            {
                lblRecordCount.Text = "Error loading records: " + ex.Message;
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;

            // Get stored Navy ID
            string navyID = ViewState["CurrentNavyID"] as string;

            if (!string.IsNullOrEmpty(navyID))
            {
                BindGridView(navyID);
            }
            else
            {
                BindGridView();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRecord")
            {
                if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
                {
                    ShowMessage("Access Denied: You do not have permission to perform this action.", "error");
                    return;
                }

                if (int.TryParse(e.CommandArgument?.ToString(), out int entryNumber))
                {
                    DeleteServiceRecord(entryNumber);
                }
            }
        }

        // Load record for update by Entry Number
        protected void btnLoadForUpdate_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "error");
                return;
            }

            string entryNumberStr = txtEntryNumber.Text.Trim();

            if (string.IsNullOrEmpty(entryNumberStr))
            {
                ShowMessage("Please enter an Entry Number", "error");
                return;
            }

            if (!int.TryParse(entryNumberStr, out int entryNumber))
            {
                ShowMessage("Invalid Entry Number format", "error");
                return;
            }

            LoadRecordForUpdate(entryNumber);
        }

        // Delete record by Entry Number
        protected void btnDeleteByEntryNo_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "error");
                return;
            }

            string entryNumberStr = txtEntryNumber.Text.Trim();

            if (string.IsNullOrEmpty(entryNumberStr))
            {
                ShowMessage("Please enter an Entry Number to delete", "error");
                return;
            }

            if (!int.TryParse(entryNumberStr, out int entryNumber))
            {
                ShowMessage("Invalid Entry Number format", "error");
                return;
            }

            DeleteServiceRecord(entryNumber);
        }

        private void DeleteServiceRecord(int entryNumber)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "error");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    string query = "DELETE FROM [service_record] WHERE [SR_Entery_Numberint] = @EntryNo";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@EntryNo", entryNumber);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ShowMessage($"Service record #{entryNumber} deleted successfully!", "success");

                            // If this was the record currently loaded in update mode, reset form
                            if (CurrentEntryID == entryNumber)
                            {
                                ResetUpdateMode();
                                txtEntryNumber.Text = "";
                            }

                            // Refresh GridView
                            string navyID = ViewState["CurrentNavyID"] as string;
                            if (string.IsNullOrEmpty(navyID))
                            {
                                navyID = TextBox4.Text.Trim();
                            }

                            if (!string.IsNullOrEmpty(navyID))
                            {
                                BindGridView(navyID);
                            }
                            else
                            {
                                BindGridView();
                            }
                        }
                        else
                        {
                            ShowMessage($"No service record found with Entry Number #{entryNumber}.", "error");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting service record: " + ex.Message, "error");
            }
        }

        private void LoadRecordForUpdate(int entryNumber)
        {
            try
            {
                string query = @"SELECT sr.*, sp.NAME_initial, sp.NAME_surname 
                                FROM [service_record] sr
                                LEFT JOIN [SLCG_Person] sp ON sr.OFFICIAL_NO_Navy = sp.OFFICIAL_NO_Navy
                                WHERE sr.[SR_Entery_Numberint] = @EntryNumber";

                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EntryNumber", entryNumber);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Set update mode with the entry number
                            SetUpdateMode(true, entryNumber);

                            // Fill the form fields
                            TextBox1.Text = dr["NAME_initial"].ToString();
                            TextBox2.Text = dr["NAME_surname"].ToString();
                            TextBox3.Text = dr["RANK_RATE"].ToString();
                            TextBox4.Text = dr["OFFICIAL_NO_Navy"].ToString();
                            TextBox5.Text = dr["SLCG_ID_TYPE"].ToString();
                            TextBox6.Text = dr["OCGN_SLCG_number"].ToString();

                            // SR Number
                            txtSRNumber.Text = dr["SR_Number"].ToString();

                            // Dates
                            TextBox7.Text = FormatDateForTextBox(dr["From_IN_Date"].ToString());
                            TextBox8.Text = dr["DTG"].ToString();
                            TextBox10.Text = FormatDateForTextBox(dr["REF_Date"].ToString());

                            // To Date handling
                            string toDate = dr["ToDate"].ToString();
                            if (!string.IsNullOrEmpty(toDate))
                            {
                                CheckBox1.Checked = true;
                                TextBox9.Text = FormatDateForTextBox(toDate);
                                TextBox9.Enabled = true;
                            }
                            else
                            {
                                CheckBox1.Checked = false;
                                TextBox9.Text = "";
                                TextBox9.Enabled = false;
                            }

                            // Base and Station
                            string baseName = dr["BASE"].ToString();
                            if (!string.IsNullOrEmpty(baseName))
                            {
                                DropDownList1.SelectedValue = baseName;

                                // Load stations for selected base
                                LoadStationsForBase(baseName);

                                // Select the station
                                string station = dr["Station"].ToString();
                                if (!string.IsNullOrEmpty(station))
                                {
                                    DropDownList2.SelectedValue = station;
                                }
                            }

                            // Appointment and Remarks
                            TextBox11.Text = dr["Appoinment"].ToString();
                            TextBox12.Text = dr["Remarks"].ToString();

                            // Show current entry info
                            lblCurrentEntry.Text = entryNumber.ToString();
                            pnlCurrentEntry.Visible = true;

                            ShowMessage($"Record #{entryNumber} loaded for update", "success");

                            // Load GridView for this Navy ID
                            string navyID = dr["OFFICIAL_NO_Navy"].ToString();
                            if (!string.IsNullOrEmpty(navyID))
                            {
                                BindGridView(navyID);
                            }
                        }
                        else
                        {
                            ShowMessage($"No record found with Entry Number: {entryNumber}", "error");
                            ResetUpdateMode();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading record: " + ex.Message, "error");
                ResetUpdateMode();
            }
        }

        private string FormatDateForTextBox(string dateValue)
        {
            if (string.IsNullOrEmpty(dateValue))
                return "";

            if (DateTime.TryParse(dateValue, out DateTime date))
            {
                return date.ToString("yyyy-MM-dd");
            }

            return dateValue;
        }

        private void SetUpdateMode(bool enabled, int entryNumber = 0)
        {
            IsUpdateMode = enabled;
            CurrentEntryID = entryNumber;

            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl);

            // Show/hide buttons according to permissions and update mode
            if (!canPerformActions)
            {
                btnSave.Visible = false;
                btnUpdate.Visible = false;
                btnCancelUpdate.Visible = false;
            }
            else
            {
                btnSave.Visible = !enabled;
                btnUpdate.Visible = enabled;
                btnCancelUpdate.Visible = enabled;
            }

            // Disable Navy ID field in update mode (should not change)
            TextBox4.Enabled = !enabled;

            // Store entry number in ViewState
            if (enabled)
            {
                ViewState["UpdateEntryID"] = entryNumber;
            }
            else
            {
                ViewState["UpdateEntryID"] = null;
            }
        }

        private void ResetUpdateMode()
        {
            SetUpdateMode(false);
            CurrentEntryID = 0;
            pnlCurrentEntry.Visible = false;
            txtEntryNumber.Text = "";
        }

        protected void ddlSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSearchBy.SelectedValue == "By SLCG ID")
            {
                ddlCategory.Visible = true;
            }
            else
            {
                ddlCategory.Visible = false;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Reset update mode when doing new search
            ResetUpdateMode();

            string searchValue = txtSearch.Text.Trim();

            if (ddlSearchBy.SelectedValue == "By SLCG ID")
            {
                SearchBySLCGID(searchValue);
            }
            else if (ddlSearchBy.SelectedValue == "By Navy ID")
            {
                SearchByNavyID(searchValue);
            }
            else if (ddlSearchBy.SelectedValue == "By NIC")
            {
                SearchByNIC(searchValue);
            }
        }

        private void SearchBySLCGID(string searchValue)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT * FROM SLCG_Person WHERE SLCG_ID_TYPE=@SLCGType AND OCGN_SLCG_number=@SLCGNo", con))
                {
                    cmd.Parameters.AddWithValue("@SLCGType", ddlCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@SLCGNo", searchValue);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Fill the form fields
                            TextBox1.Text = dr["NAME_initial"].ToString();
                            TextBox2.Text = dr["NAME_surname"].ToString();
                            TextBox3.Text = dr["RANK_RATE"].ToString();
                            TextBox4.Text = dr["OFFICIAL_NO_Navy"].ToString();
                            TextBox5.Text = dr["SLCG_ID_TYPE"].ToString();
                            TextBox6.Text = dr["OCGN_SLCG_number"].ToString();

                            // Now search for service records for this person
                            string navyID = dr["OFFICIAL_NO_Navy"].ToString();
                            BindGridView(navyID); // Load only this person's records
                        }
                        else
                        {
                            ShowMessage("No record found with the given SLCG ID", "error");
                            BindGridView(); // Show all records
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, "error");
            }
        }

        private void SearchByNavyID(string searchValue)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT * FROM SLCG_Person WHERE OFFICIAL_NO_Navy=@OFFICIAL_NO_Navy", con))
                {
                    cmd.Parameters.AddWithValue("@OFFICIAL_NO_Navy", searchValue);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            TextBox1.Text = dr["NAME_initial"].ToString();
                            TextBox2.Text = dr["NAME_surname"].ToString();
                            TextBox3.Text = dr["RANK_RATE"].ToString();
                            TextBox4.Text = dr["OFFICIAL_NO_Navy"].ToString();
                            TextBox5.Text = dr["SLCG_ID_TYPE"].ToString();
                            TextBox6.Text = dr["OCGN_SLCG_number"].ToString();

                            // Search service records for this Navy ID
                            BindGridView(searchValue);
                        }
                        else
                        {
                            ShowMessage("No record found with the given Navy ID", "error");
                            BindGridView(); // Show all records
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, "error");
            }
        }

        private void SearchByNIC(string searchValue)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT * FROM SLCG_Person WHERE NATIONAL_ID=@NATIONAL_ID", con))
                {
                    cmd.Parameters.AddWithValue("@NATIONAL_ID", searchValue);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            TextBox1.Text = dr["NAME_initial"].ToString();
                            TextBox2.Text = dr["NAME_surname"].ToString();
                            TextBox3.Text = dr["RANK_RATE"].ToString();
                            TextBox4.Text = dr["OFFICIAL_NO_Navy"].ToString();
                            TextBox5.Text = dr["SLCG_ID_TYPE"].ToString();
                            TextBox6.Text = dr["OCGN_SLCG_number"].ToString();

                            // Get Navy ID and search service records
                            string navyID = dr["OFFICIAL_NO_Navy"].ToString();
                            BindGridView(navyID);
                        }
                        else
                        {
                            ShowMessage("No record found with the given NIC", "error");
                            BindGridView(); // Show all records
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, "error");
            }
        }

        // Helper method to get the last record for a Navy ID
        private DataRow GetLastServiceRecord(string navyID)
        {
            try
            {
                string query = @"SELECT TOP 1 [SR_Entery_Numberint], [From_IN_Date], [ToDate]
                                FROM [service_record] 
                                WHERE [OFFICIAL_NO_Navy] = @NavyID 
                                ORDER BY [SR_Entery_Numberint] DESC";

                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@NavyID", navyID);
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error retrieving last record: " + ex.Message, "error");
            }

            return null;
        }

        // Helper method to update the ToDate of the last record
        private bool UpdateLastRecordToDate(string navyID, string newToDate)
        {
            try
            {
                string query = @"UPDATE [service_record] 
                                SET [ToDate] = @ToDate
                                WHERE [SR_Entery_Numberint] = (
                                    SELECT TOP 1 [SR_Entery_Numberint]
                                    FROM [service_record] 
                                    WHERE [OFFICIAL_NO_Navy] = @NavyID 
                                    ORDER BY [SR_Entery_Numberint] DESC
                                )";

                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@NavyID", navyID);
                    cmd.Parameters.AddWithValue("@ToDate", string.IsNullOrEmpty(newToDate) ? DBNull.Value : (object)newToDate);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating last record: " + ex.Message, "error");
                return false;
            }
        }

        // NEW METHOD: Update AVAILABILITY in SLCG_Person table when Station is "NAVY"
        private bool UpdatePersonAvailability(string navyID)
        {
            try
            {
                string query = @"UPDATE [SLCG_Person] 
                                SET [AVAILABILITY] = @Availability
                                WHERE [OFFICIAL_NO_Navy] = @NavyID";

                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@NavyID", navyID);
                    cmd.Parameters.AddWithValue("@Availability", "OUT OF STATION");

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating person availability: " + ex.Message, "error");
                return false;
            }
        }

        private string GetNicByNavyId(string navyID)
        {
            if (string.IsNullOrEmpty(navyID)) return null;

            // First check HRMS SLCG_Person
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 NATIONAL_ID FROM SLCG_Person WHERE OFFICIAL_NO_Navy = @nid", con))
                {
                    cmd.Parameters.AddWithValue("@nid", navyID.Trim());
                    con.Open();
                    var r = cmd.ExecuteScalar();
                    if (r != null && !string.IsNullOrWhiteSpace(r.ToString()))
                        return r.ToString().Trim();
                }
            }
            catch { }

            // Fallback: check Member_Sign_Up by NAVY_Official_Number
            try
            {
                string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
                using (SqlConnection con = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 NIC_Number FROM Member_Sign_Up WHERE NAVY_Official_Number = @nid", con))
                {
                    cmd.Parameters.AddWithValue("@nid", navyID.Trim());
                    con.Open();
                    var r = cmd.ExecuteScalar();
                    if (r != null && !string.IsNullOrWhiteSpace(r.ToString()))
                        return r.ToString().Trim();
                }
            }
            catch { }

            return null;
        }

        // Insert Data into service_record table
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "error");
                return;
            }

            if (IsUpdateMode)
            {
                ShowMessage("Please use Update button for existing records", "warning");
                return;
            }

            try
            {
                // Validate required fields
                if (!ValidateForm())
                {
                    return;
                }

                // Get values from form
                string navyID = TextBox4.Text.Trim();
                string rankRate = TextBox3.Text.Trim();
                string slcgIDType = TextBox5.Text.Trim();
                string slcgNumber = TextBox6.Text.Trim();

                // Parse SR Number
                int srNumber = 0;
                if (!string.IsNullOrEmpty(txtSRNumber.Text.Trim()))
                {
                    int.TryParse(txtSRNumber.Text.Trim(), out srNumber);
                }

                // Get dates
                string fromDate = TextBox7.Text;
                string dtg = TextBox8.Text;
                string refDate = TextBox10.Text;

                // Get ToDate - only if checkbox is checked (Completed = true)
                string toDate = "";
                if (CheckBox1.Checked)
                {
                    // If "Completed" is checked, use the entered ToDate
                    toDate = TextBox9.Text;
                }
                else
                {
                    // If "Completed" is NOT checked, send NULL
                    toDate = null;
                }

                // Get Base and Station
                string baseName = DropDownList1.SelectedValue;
                string station = DropDownList2.SelectedValue;

                // Get Appointment and Remarks
                string appointment = TextBox11.Text.Trim();
                string remarks = TextBox12.Text.Trim();

                // STEP 1: Check if this user has previous records
                DataRow lastRecord = GetLastServiceRecord(navyID);

                // STEP 2: If previous record exists and doesn't have ToDate, update it with current FromDate
                if (lastRecord != null)
                {
                    string lastToDate = lastRecord["ToDate"].ToString();

                    // If the last record doesn't have a ToDate, update it with current FromDate
                    if (string.IsNullOrEmpty(lastToDate))
                    {
                        bool updated = UpdateLastRecordToDate(navyID, fromDate);
                        if (updated)
                        {
                            ShowMessage("Previous service record updated successfully!", "success");
                        }
                    }
                }

                // NEW STEP: Check if Station is "NAVY" and update SLCG_Person table
                bool availabilityUpdated = false;
                if (station.ToUpper() == "NAVY")
                {
                    availabilityUpdated = UpdatePersonAvailability(navyID);
                    if (availabilityUpdated)
                    {
                        ShowMessage("Person availability updated to 'OUT OF STATION'", "success");
                    }
                }

                // STEP 3: Insert new record
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = @"INSERT INTO [service_record] 
                                   ([SR_Number], [RANK_RATE], [OFFICIAL_NO_Navy], 
                                    [SLCG_ID_TYPE], [OCGN_SLCG_number], [From_IN_Date], 
                                    [ToDate], [DTG], [REF_Date], [BASE], [Station], 
                                    [Appoinment], [Remarks])
                                   VALUES 
                                   (@SR_Number, @RANK_RATE, @OFFICIAL_NO_Navy, 
                                    @SLCG_ID_TYPE, @OCGN_SLCG_number, @From_IN_Date, 
                                    @ToDate, @DTG, @REF_Date, @BASE, @Station, 
                                    @Appoinment, @Remarks)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SR_Number", srNumber > 0 ? (object)srNumber : DBNull.Value);
                        cmd.Parameters.AddWithValue("@RANK_RATE", string.IsNullOrEmpty(rankRate) ? DBNull.Value : (object)rankRate);
                        cmd.Parameters.AddWithValue("@OFFICIAL_NO_Navy", string.IsNullOrEmpty(navyID) ? DBNull.Value : (object)navyID);
                        cmd.Parameters.AddWithValue("@SLCG_ID_TYPE", string.IsNullOrEmpty(slcgIDType) ? DBNull.Value : (object)slcgIDType);
                        cmd.Parameters.AddWithValue("@OCGN_SLCG_number", string.IsNullOrEmpty(slcgNumber) ? DBNull.Value : (object)slcgNumber);
                        cmd.Parameters.AddWithValue("@From_IN_Date", string.IsNullOrEmpty(fromDate) ? DBNull.Value : (object)fromDate);

                        // Handle ToDate based on checkbox
                        if (toDate == null)
                        {
                            cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
                        }
                        else if (string.IsNullOrEmpty(toDate))
                        {
                            cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ToDate", toDate);
                        }

                        cmd.Parameters.AddWithValue("@DTG", string.IsNullOrEmpty(dtg) ? DBNull.Value : (object)dtg);
                        cmd.Parameters.AddWithValue("@REF_Date", string.IsNullOrEmpty(refDate) ? DBNull.Value : (object)refDate);
                        cmd.Parameters.AddWithValue("@BASE", string.IsNullOrEmpty(baseName) ? DBNull.Value : (object)baseName);
                        cmd.Parameters.AddWithValue("@Station", string.IsNullOrEmpty(station) ? DBNull.Value : (object)station);
                        cmd.Parameters.AddWithValue("@Appoinment", string.IsNullOrEmpty(appointment) ? DBNull.Value : (object)appointment);
                        cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(remarks) ? DBNull.Value : (object)remarks);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Clear form after successful save
                            ClearForm();

                            // Refresh GridView to show only current Navy ID's records
                            BindGridView(navyID);

                            // If Station is NAVY, recommend account suspension with link to Member_Management.aspx
                            if (station.ToUpper() == "NAVY")
                            {
                                string targetNic = GetNicByNavyId(navyID);
                                string memberMgmtUrl = string.IsNullOrEmpty(targetNic) 
                                    ? "Member_Management.aspx" 
                                    : "Member_Management.aspx?nic=" + Server.UrlEncode(targetNic);

                                string script = $@"
                                    Swal.fire({{
                                        title: 'Service Record Saved & Assigned to NAVY',
                                        html: 'Personnel availability updated to <b>OUT OF STATION</b> in HRMS.<br/><br/><span style=""color:#d9534f;font-weight:bold;"">Recommendation:</span> This user is assigned to NAVY. It is strongly recommended to <b>SUSPEND</b> the user\'s CG Dashboard account.<br/><br/>Would you like to proceed to Account Suspension in Member Management now?',
                                        icon: 'warning',
                                        showCancelButton: true,
                                        confirmButtonColor: '#d33',
                                        cancelButtonColor: '#3085d6',
                                        confirmButtonText: 'Proceed to Suspend Account',
                                        cancelButtonText: 'Stay on this page'
                                    }}).then((result) => {{
                                        if (result.isConfirmed) {{
                                            window.location.href = '{memberMgmtUrl}';
                                        }}
                                    }});";

                                ClientScript.RegisterStartupScript(this.GetType(), "NavySuspensionPrompt", script, true);
                                ShowMessage("Service record saved! Personnel availability updated to OUT OF STATION. Account suspension is recommended.", "warning");
                            }
                            else
                            {
                                ShowMessage("Service record saved successfully!", "success");
                            }
                        }
                        else
                        {
                            ShowMessage("Failed to save service record.", "error");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                ShowMessage("Database error: " + sqlEx.Message, "error");
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "error");
            }
        }

        // Update Data in service_record table
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "error");
                return;
            }

            if (!IsUpdateMode || CurrentEntryID == 0)
            {
                ShowMessage("No record selected for update", "error");
                return;
            }

            try
            {
                // Validate required fields
                if (!ValidateForm())
                {
                    return;
                }

                // Get values from form
                string navyID = TextBox4.Text.Trim();
                string rankRate = TextBox3.Text.Trim();
                string slcgIDType = TextBox5.Text.Trim();
                string slcgNumber = TextBox6.Text.Trim();

                // Parse SR Number
                int srNumber = 0;
                if (!string.IsNullOrEmpty(txtSRNumber.Text.Trim()))
                {
                    int.TryParse(txtSRNumber.Text.Trim(), out srNumber);
                }

                // Get dates
                string fromDate = TextBox7.Text;
                string dtg = TextBox8.Text;
                string refDate = TextBox10.Text;

                // Get ToDate - only if checkbox is checked (Completed = true)
                string toDate = "";
                if (CheckBox1.Checked)
                {
                    // If "Completed" is checked, use the entered ToDate
                    toDate = TextBox9.Text;
                }
                else
                {
                    // If "Completed" is NOT checked, send NULL
                    toDate = null;
                }

                // Get Base and Station
                string baseName = DropDownList1.SelectedValue;
                string station = DropDownList2.SelectedValue;

                // Get Appointment and Remarks
                string appointment = TextBox11.Text.Trim();
                string remarks = TextBox12.Text.Trim();

                // NEW: Check if Station is "NAVY" and update SLCG_Person table
                bool availabilityUpdated = false;
                if (station.ToUpper() == "NAVY")
                {
                    availabilityUpdated = UpdatePersonAvailability(navyID);
                    if (availabilityUpdated)
                    {
                        ShowMessage("Person availability updated to 'OUT OF STATION'", "success");
                    }
                }

                // Update record - FIXED: Using CurrentEntryID property
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = @"UPDATE [service_record] 
                                   SET [SR_Number] = @SR_Number,
                                       [RANK_RATE] = @RANK_RATE,
                                       [OFFICIAL_NO_Navy] = @OFFICIAL_NO_Navy,
                                       [SLCG_ID_TYPE] = @SLCG_ID_TYPE,
                                       [OCGN_SLCG_number] = @OCGN_SLCG_number,
                                       [From_IN_Date] = @From_IN_Date,
                                       [ToDate] = @ToDate,
                                       [DTG] = @DTG,
                                       [REF_Date] = @REF_Date,
                                       [BASE] = @BASE,
                                       [Station] = @Station,
                                       [Appoinment] = @Appoinment,
                                       [Remarks] = @Remarks
                                   WHERE [SR_Entery_Numberint] = @EntryNumber";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // FIXED: Using CurrentEntryID property which is stored in ViewState
                        cmd.Parameters.AddWithValue("@EntryNumber", CurrentEntryID);
                        cmd.Parameters.AddWithValue("@SR_Number", srNumber > 0 ? (object)srNumber : DBNull.Value);
                        cmd.Parameters.AddWithValue("@RANK_RATE", string.IsNullOrEmpty(rankRate) ? DBNull.Value : (object)rankRate);
                        cmd.Parameters.AddWithValue("@OFFICIAL_NO_Navy", string.IsNullOrEmpty(navyID) ? DBNull.Value : (object)navyID);
                        cmd.Parameters.AddWithValue("@SLCG_ID_TYPE", string.IsNullOrEmpty(slcgIDType) ? DBNull.Value : (object)slcgIDType);
                        cmd.Parameters.AddWithValue("@OCGN_SLCG_number", string.IsNullOrEmpty(slcgNumber) ? DBNull.Value : (object)slcgNumber);
                        cmd.Parameters.AddWithValue("@From_IN_Date", string.IsNullOrEmpty(fromDate) ? DBNull.Value : (object)fromDate);

                        // Handle ToDate based on checkbox
                        if (toDate == null)
                        {
                            cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
                        }
                        else if (string.IsNullOrEmpty(toDate))
                        {
                            cmd.Parameters.AddWithValue("@ToDate", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ToDate", toDate);
                        }

                        cmd.Parameters.AddWithValue("@DTG", string.IsNullOrEmpty(dtg) ? DBNull.Value : (object)dtg);
                        cmd.Parameters.AddWithValue("@REF_Date", string.IsNullOrEmpty(refDate) ? DBNull.Value : (object)refDate);
                        cmd.Parameters.AddWithValue("@BASE", string.IsNullOrEmpty(baseName) ? DBNull.Value : (object)baseName);
                        cmd.Parameters.AddWithValue("@Station", string.IsNullOrEmpty(station) ? DBNull.Value : (object)station);
                        cmd.Parameters.AddWithValue("@Appoinment", string.IsNullOrEmpty(appointment) ? DBNull.Value : (object)appointment);
                        cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(remarks) ? DBNull.Value : (object)remarks);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ShowMessage($"Record #{CurrentEntryID} updated successfully!", "success");

                            // Clear form after successful update
                            ClearForm();
                            ResetUpdateMode();

                            // Refresh GridView to show only current Navy ID's records
                            BindGridView(navyID);
                        }
                        else
                        {
                            ShowMessage("Failed to update service record.", "error");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                ShowMessage("Database error: " + sqlEx.Message, "error");
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "error");
            }
        }

        protected void btnCancelUpdate_Click(object sender, EventArgs e)
        {
            ClearForm();
            ResetUpdateMode();
            ShowMessage("Update cancelled", "warning");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ResetUpdateMode();
            HideMessage();

            // Clear search parameters
            ViewState["CurrentNavyID"] = null;

            // Show all records in GridView
            BindGridView();
        }

        private void ClearForm()
        {
            // Clear all form fields except search fields
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            txtSRNumber.Text = "";
            DropDownList1.SelectedIndex = 0;
            DropDownList2.Items.Clear();
            DropDownList2.Items.Add(new ListItem("-- Select Station --", ""));
            TextBox7.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox10.Text = "";
            CheckBox1.Checked = false;
            TextBox11.Text = "";
            TextBox12.Text = "";

            // Enable Navy ID field
            TextBox4.Enabled = true;
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            if (type == "success")
            {
                pnlMessage.CssClass = "message success-message";
            }
            else if (type == "error")
            {
                pnlMessage.CssClass = "message error-message";
            }
            else if (type == "warning")
            {
                pnlMessage.CssClass = "message warning-message";
            }
        }

        private void HideMessage()
        {
            pnlMessage.Visible = false;
            lblMessage.Text = "";
        }

        // Add this method to handle form validation
        private bool ValidateForm()
        {
            if (string.IsNullOrEmpty(TextBox4.Text.Trim()))
            {
                ShowMessage("Navy ID is required!", "error");
                TextBox4.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(TextBox3.Text.Trim()))
            {
                ShowMessage("Rank/Rate is required!", "error");
                TextBox3.Focus();
                return false;
            }

            if (DropDownList1.SelectedIndex == 0)
            {
                ShowMessage("Please select a Base!", "error");
                DropDownList1.Focus();
                return false;
            }

            if (DropDownList2.SelectedIndex == 0)
            {
                ShowMessage("Please select a Station!", "error");
                DropDownList2.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(TextBox7.Text))
            {
                ShowMessage("From Date is required!", "error");
                TextBox7.Focus();
                return false;
            }

            return true;
        }

        // Event handler for checkbox change
        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Enable/disable ToDate textbox based on checkbox
            TextBox9.Enabled = CheckBox1.Checked;

            if (!CheckBox1.Checked)
            {
                TextBox9.Text = ""; // Clear ToDate if checkbox is unchecked
            }
        }
    }
}
