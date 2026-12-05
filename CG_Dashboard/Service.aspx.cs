using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Service : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string Province_NAME;
        string Status, ssType, typeval;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Debug info
                System.Diagnostics.Debug.WriteLine($"Page_Load: IsPostBack = false");
                System.Diagnostics.Debug.WriteLine($"GridView1 exists: {GridView1 != null}");
                System.Diagnostics.Debug.WriteLine($"resultsContainer exists: {resultsContainer != null}");

                LoadAllDropdowns();
            }
        }

        private void LoadAllDropdowns()
        {
            try
            {
                LoadBranches();
                LoadBases();
                LoadProvincesToBothLists();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading dropdown data: " + ex.Message);
            }
        }

        // 1. Load BRANCH_NAMES to DropDownList1
        private void LoadBranches()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT DISTINCT BRANCH_NAMES FROM BRANCH WHERE BRANCH_NAMES IS NOT NULL ORDER BY BRANCH_NAMES";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        DropDownList1.Items.Clear();
                        DropDownList1.Items.Add(new ListItem("Select Branch", ""));

                        while (reader.Read())
                        {
                            string branchName = reader["BRANCH_NAMES"].ToString();
                            DropDownList1.Items.Add(new ListItem(branchName, branchName));
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading branches: " + ex.Message);
            }
        }

        // Helper to get selected Availability filter (All, ON STATION, OUT OF STATION)
        private string GetSelectedAvailabilityFilter()
        {
            if (ddlAvailabilityFilter != null && !string.IsNullOrEmpty(ddlAvailabilityFilter.SelectedValue))
            {
                string val = ddlAvailabilityFilter.SelectedValue;
                if (val == "ON STATION" || val == "OUT OF STATION")
                {
                    return val;
                }
            }
            return null;
        }

        // 2. Load Rank or Rate based on personnel type selection
        protected void DropDownList9_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = DropDownList9.SelectedValue;
            LoadRanksOrRates(selectedType);
            ssType = DropDownList9.SelectedValue;
            if (ssType == "OFFICER")
            {
                typeval = "OCGN";
            }
            else if (ssType == "SAILOR")
            {
                typeval = "SCGN";
            }
            Label14.Text = ssType;
        }

        private void LoadRanksOrRates(string personnelType)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "";
                    string columnName = "";

                    if (personnelType == "OFFICER")
                    {
                        query = "SELECT Rank_NAME FROM ORank WHERE Rank_NAME IS NOT NULL ORDER BY Rank_NAME";
                        columnName = "Rank_NAME";
                        DropDownList4.Items.Clear();
                        DropDownList4.Items.Add(new ListItem("Select Rank", ""));
                    }
                    else if (personnelType == "SAILOR")
                    {
                        query = "SELECT Rate_NAME FROM SRate WHERE Rate_NAME IS NOT NULL ORDER BY Rate_NAME";
                        columnName = "Rate_NAME";
                        DropDownList4.Items.Clear();
                        DropDownList4.Items.Add(new ListItem("Select Rate", ""));
                    }
                    else
                    {
                        DropDownList4.Items.Clear();
                        DropDownList4.Items.Add(new ListItem("Select", ""));
                        return;
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            string name = reader[columnName].ToString();
                            DropDownList4.Items.Add(new ListItem(name, name));
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading ranks/rates: " + ex.Message);
            }
        }

        // 3. Load Base_NAME to DropDownList5
        private void LoadBases()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT DISTINCT Base_NAME FROM Base_Station WHERE Base_NAME IS NOT NULL ORDER BY Base_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        DropDownList5.Items.Clear();
                        DropDownList5.Items.Add(new ListItem("Select Base", ""));

                        while (reader.Read())
                        {
                            string baseName = reader["Base_NAME"].ToString();
                            DropDownList5.Items.Add(new ListItem(baseName, baseName));
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading bases: " + ex.Message);
            }
        }

        // 4. Load Station_NAME based on selected Base
        protected void DropDownList5_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedBase = DropDownList5.SelectedValue;
            if (!string.IsNullOrEmpty(selectedBase))
            {
                LoadStations(selectedBase);
            }
        }

        private void LoadStations(string baseName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT DISTINCT Station_NAME FROM Base_Station WHERE Base_NAME = @BaseName AND Station_NAME IS NOT NULL ORDER BY Station_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BaseName", baseName);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        DropDownList6.Items.Clear();
                        DropDownList6.Items.Add(new ListItem("Select Station", ""));

                        while (reader.Read())
                        {
                            string stationName = reader["Station_NAME"].ToString();
                            DropDownList6.Items.Add(new ListItem(stationName, stationName));
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading stations: " + ex.Message);
            }
        }

        // 5. Load Privince_NAME to BOTH DropDownList7 and DropDownList8
        private void LoadProvincesToBothLists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT Privince_NAME FROM Districts group by Privince_NAME ORDER BY Privince_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        // Clear and load DropDownList7
                        DropDownList7.Items.Clear();
                        DropDownList7.Items.Add(new ListItem("Select Province", ""));

                        // Clear and load DropDownList8
                        DropDownList8.Items.Clear();
                        DropDownList8.Items.Add(new ListItem("Select Province", ""));

                        while (reader.Read())
                        {
                            string provinceName = reader["Privince_NAME"].ToString();
                            DropDownList7.Items.Add(new ListItem(provinceName, provinceName));
                            DropDownList8.Items.Add(new ListItem(provinceName, provinceName));
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading provinces: " + ex.Message);
            }
        }

        // 6. Load Districts to DropDownList10 based on selected Province in DropDownList8
        protected void DropDownList8_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedProvince = DropDownList8.SelectedValue;
            if (!string.IsNullOrEmpty(selectedProvince))
            {
                LoadDistrictsByProvinceToDropDown10(selectedProvince);
            }
            else
            {
                DropDownList10.Items.Clear();
                DropDownList10.Items.Add(new ListItem("Select District", ""));
            }
            Province_NAME = DropDownList8.SelectedValue;// For "By Province" search criteria

            Label1.Text = Province_NAME.Replace(" Province", "");
        }

        private void LoadDistrictsByProvinceToDropDown10(string provinceName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT Districts_NAME FROM Districts WHERE Privince_NAME = @ProvinceName AND Districts_NAME IS NOT NULL ORDER BY Districts_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProvinceName", provinceName);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        DropDownList10.Items.Clear();
                        DropDownList10.Items.Add(new ListItem("Select District", ""));

                        while (reader.Read())
                        {
                            string districtName = reader["Districts_NAME"].ToString();
                            DropDownList10.Items.Add(new ListItem(districtName, districtName));
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading districts: " + ex.Message);
            }
        }

        // 7. When province is selected in DropDownList7 (for province search)
        protected void DropDownList7_SelectedIndexChanged(object sender, EventArgs e)
        {
            Province_NAME = DropDownList7.SelectedValue;// For "By Province" search criteria

            Label13.Text = Province_NAME.Replace(" Province", "");
        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList2.SelectedValue == "By SLCG ID")
            {
                DropDownList3.Visible = true;
                DropDownList3.Style.Remove("display");
            }
            else
            {
                DropDownList3.Visible = false;
                DropDownList3.Style["display"] = "none";
            }
        }

        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Status = RadioButton1.Text;// Handle active status change
            Label2.Text = Status;
        }

        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Status = RadioButton2.Text;// Handle active status change
            Label2.Text = Status;
        }

        // MAIN SEARCH BUTTON CLICK
        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                //System.Diagnostics.Debug.WriteLine($"Button2_Click started");
                if (DropDownList2.SelectedValue == "By NIC")
                {
                    LoadPersonByNIC();
                }
                else if (DropDownList2.SelectedValue == "By Navy ID")
                {
                    LoadPersonByNavyID();
                }
                else if (DropDownList2.SelectedValue == "By SLCG ID")
                {
                    // Validate inputs
                    if (DropDownList3.SelectedValue == "" || DropDownList3.SelectedValue == "Select Type")
                    {
                        ShowErrorMessage("Please select SLCG Type (OCGN/SCGN)");
                        return;
                    }

                    if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                    {
                        ShowErrorMessage("Please enter SLCG Number");
                        return;
                    }
                    LoadPersonBySLCGID();
                }




                //LoadPersonBySLCGID();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Button2_Click error: " + ex.Message);
            }
        }

        private void LoadPersonBySLCGID()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"LoadPersonBySLCGID started");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Officoal Number',
                                           NATIONAL_ID AS 'NIC',
                                           SLCG_ID_TYPE AS 'Type',
                                           OCGN_SLCG_number AS 'CG Number',
                                           NAME_initial AS 'Initial',
                                           NAME_surname AS 'Surname',
                                           FULL_NAME AS 'FULL NAME',
                                           RANK_RATE AS 'RANK/RATE',
                                           BASE,
                                           Station,AVAILABILITY 
                                    FROM SLCG_Person 
                                    WHERE SLCG_ID_TYPE = @SLCGType 
                                    AND OCGN_SLCG_number = @SLCGNo";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    System.Diagnostics.Debug.WriteLine($"Query: {query}");
                    System.Diagnostics.Debug.WriteLine($"Connection string: {connectionString}");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SLCGType", DropDownList3.SelectedValue);
                        cmd.Parameters.AddWithValue("@SLCGNo", txtSearch.Text.Trim());
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }

                        con.Open();
                        System.Diagnostics.Debug.WriteLine($"Database connection opened successfully");

                        // Create a DataTable to hold the results
                        DataTable dt = new DataTable();

                        // Use SqlDataAdapter to fill the DataTable
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        System.Diagnostics.Debug.WriteLine($"DataTable filled with {dt.Rows.Count} rows");

                        if (dt.Rows.Count > 0)
                        {
                            // Bind the DataTable to GridView1
                            GridView1.DataSource = dt;
                            GridView1.DataBind();

                            System.Diagnostics.Debug.WriteLine($"GridView bound with {GridView1.Rows.Count} rows");

                            // Update result count label
                            lblResultCount.Text = dt.Rows.Count + " record(s) found";

                            // Show results container
                            resultsContainer.Style["display"] = "block";

                            // Ensure CSS class is applied
                            GridView1.CssClass = "results-gridview";

                            System.Diagnostics.Debug.WriteLine($"Results container displayed");
                        }
                        else
                        {
                            GridView1.DataSource = null;
                            GridView1.DataBind();
                            lblResultCount.Text = "0 records found";
                            resultsContainer.Style["display"] = "none";

                            System.Diagnostics.Debug.WriteLine($"No records found");

                            ShowErrorMessage("No record found with the given SLCG ID");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                GridView1.DataSource = null;
                GridView1.DataBind();
                resultsContainer.Style["display"] = "none";

                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                GridView1.DataSource = null;
                GridView1.DataBind();
                resultsContainer.Style["display"] = "none";

                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }


        // Utility methods for messages
        private void ShowErrorMessage(string message)
        {
            string script = $"alert('{message.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "ShowError", script, true);
            System.Diagnostics.Debug.WriteLine($"Error: {message}");
        }

        private void ShowInfoMessage(string message)
        {
            string script = $"alert('{message.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "ShowInfo", script, true);
        }

        // Other search methods (for future implementation)
        private void LoadPersonByNavyID()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"LoadPersonBySLCGID started");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Officoal Number',
                                           NATIONAL_ID AS 'NIC',
                                           SLCG_ID_TYPE AS 'Type',
                                           OCGN_SLCG_number AS 'CG Number',
                                           NAME_initial AS 'Initial',
                                           NAME_surname AS 'Surname',
                                           FULL_NAME AS 'FULL NAME',
                                           RANK_RATE AS 'RANK/RATE',
                                           BASE,
                                           Station,AVAILABILITY 
                                    FROM SLCG_Person 
                                    WHERE  OFFICIAL_NO_Navy = @OFFICIAL_NO_Navy";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    System.Diagnostics.Debug.WriteLine($"Query: {query}");
                    System.Diagnostics.Debug.WriteLine($"Connection string: {connectionString}");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OFFICIAL_NO_Navy", txtSearch.Text.Trim());
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }

                        con.Open();
                        System.Diagnostics.Debug.WriteLine($"Database connection opened successfully");

                        // Create a DataTable to hold the results
                        DataTable dt = new DataTable();

                        // Use SqlDataAdapter to fill the DataTable
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        System.Diagnostics.Debug.WriteLine($"DataTable filled with {dt.Rows.Count} rows");

                        if (dt.Rows.Count > 0)
                        {
                            // Bind the DataTable to GridView1
                            GridView1.DataSource = dt;
                            GridView1.DataBind();

                            System.Diagnostics.Debug.WriteLine($"GridView bound with {GridView1.Rows.Count} rows");

                            // Update result count label
                            lblResultCount.Text = dt.Rows.Count + " record(s) found";

                            // Show results container
                            resultsContainer.Style["display"] = "block";

                            // Ensure CSS class is applied
                            GridView1.CssClass = "results-gridview";

                            System.Diagnostics.Debug.WriteLine($"Results container displayed");
                        }
                        else
                        {
                            GridView1.DataSource = null;
                            GridView1.DataBind();
                            lblResultCount.Text = "0 records found";
                            resultsContainer.Style["display"] = "none";

                            System.Diagnostics.Debug.WriteLine($"No records found");

                            ShowErrorMessage("No record found with the given SLCG ID");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                GridView1.DataSource = null;
                GridView1.DataBind();
                resultsContainer.Style["display"] = "none";

                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                GridView1.DataSource = null;
                GridView1.DataBind();
                resultsContainer.Style["display"] = "none";

                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }

        private void LoadPersonByNIC()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"LoadPersonBySLCGID started");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Officoal Number',
                                           NATIONAL_ID AS 'NIC',
                                           SLCG_ID_TYPE AS 'Type',
                                           OCGN_SLCG_number AS 'CG Number',
                                           NAME_initial AS 'Initial',
                                           NAME_surname AS 'Surname',
                                           FULL_NAME AS 'FULL NAME',
                                           RANK_RATE AS 'RANK/RATE',
                                           BASE,
                                           Station,AVAILABILITY 
                                    FROM SLCG_Person 
                                    WHERE  NATIONAL_ID = @NATIONAL_ID";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    System.Diagnostics.Debug.WriteLine($"Query: {query}");
                    System.Diagnostics.Debug.WriteLine($"Connection string: {connectionString}");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NATIONAL_ID", txtSearch.Text.Trim());
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }

                        con.Open();
                        System.Diagnostics.Debug.WriteLine($"Database connection opened successfully");

                        // Create a DataTable to hold the results
                        DataTable dt = new DataTable();

                        // Use SqlDataAdapter to fill the DataTable
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        System.Diagnostics.Debug.WriteLine($"DataTable filled with {dt.Rows.Count} rows");

                        if (dt.Rows.Count > 0)
                        {
                            // Bind the DataTable to GridView1
                            GridView1.DataSource = dt;
                            GridView1.DataBind();

                            System.Diagnostics.Debug.WriteLine($"GridView bound with {GridView1.Rows.Count} rows");

                            // Update result count label
                            lblResultCount.Text = dt.Rows.Count + " record(s) found";

                            // Show results container
                            resultsContainer.Style["display"] = "block";

                            // Ensure CSS class is applied
                            GridView1.CssClass = "results-gridview";

                            System.Diagnostics.Debug.WriteLine($"Results container displayed");
                        }
                        else
                        {
                            GridView1.DataSource = null;
                            GridView1.DataBind();
                            lblResultCount.Text = "0 records found";
                            resultsContainer.Style["display"] = "none";

                            System.Diagnostics.Debug.WriteLine($"No records found");

                            ShowErrorMessage("No record found with the given SLCG ID");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                GridView1.DataSource = null;
                GridView1.DataBind();
                resultsContainer.Style["display"] = "none";

                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                GridView1.DataSource = null;
                GridView1.DataBind();
                resultsContainer.Style["display"] = "none";

                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            LoadPersonByBranch();
        }
        private void LoadPersonByBranch()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"LoadPersonByBranch started");

                // Validate input
                if (DropDownList1.SelectedValue == "" || DropDownList1.SelectedValue == "Select Branch")
                {
                    ShowErrorMessage("Please select a branch");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Official Number',
                                   NATIONAL_ID AS 'NIC',
                                   SLCG_ID_TYPE AS 'Type',
                                   OCGN_SLCG_number AS 'CG Number',
                                   NAME_initial AS 'Initial',
                                   NAME_surname AS 'Surname',
                                   FULL_NAME AS 'FULL NAME',
                                   RANK_RATE AS 'RANK/RATE',
                                   BASE,
                                   Station,
                                   AVAILABILITY 
                            FROM SLCG_Person 
                            WHERE BRANCH = @BRANCH";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    System.Diagnostics.Debug.WriteLine($"Query: {query}");
                    System.Diagnostics.Debug.WriteLine($"Branch selected: {DropDownList1.SelectedValue}");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BRANCH", DropDownList1.SelectedValue);
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }

                        con.Open();
                        System.Diagnostics.Debug.WriteLine($"Database connection opened successfully");

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        System.Diagnostics.Debug.WriteLine($"DataTable filled with {dt.Rows.Count} rows");

                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }
        private void LoadPersonByRank()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"LoadPersonByRank started");

                // Validate input - Check if Rank/Rate is selected
                if (DropDownList4.SelectedValue == "" || DropDownList4.SelectedValue == "Select Rank" ||
                    DropDownList4.SelectedValue == "Select Rate" || DropDownList4.SelectedValue == "Select")
                {
                    ShowErrorMessage("Please select a Rank/Rate");
                    return;
                }

                // Check if personnel type is selected first
                if (DropDownList9.SelectedValue == "" || DropDownList9.SelectedValue == "Select Personnel Type")
                {
                    ShowErrorMessage("Please select Personnel Type (OFFICER/SAILOR) first");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Official Number',
                                   NATIONAL_ID AS 'NIC',
                                   SLCG_ID_TYPE AS 'Type',
                                   OCGN_SLCG_number AS 'CG Number',
                                   NAME_initial AS 'Initial',
                                   NAME_surname AS 'Surname',
                                   FULL_NAME AS 'FULL NAME',
                                   RANK_RATE AS 'RANK/RATE',
                                   BASE,
                                   Station,
                                   AVAILABILITY 
                            FROM SLCG_Person 
                            WHERE RANK_RATE = @RANK_RATE";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    System.Diagnostics.Debug.WriteLine($"Query: {query}");
                    System.Diagnostics.Debug.WriteLine($"Rank/Rate selected: {DropDownList4.SelectedValue}");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RANK_RATE", DropDownList4.SelectedValue);
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }

                        con.Open();
                        System.Diagnostics.Debug.WriteLine($"Database connection opened successfully");

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        System.Diagnostics.Debug.WriteLine($"DataTable filled with {dt.Rows.Count} rows");

                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }
        private void LoadPersonByBase()
        {
            try
            {


                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Official Number',
                                   NATIONAL_ID AS 'NIC',
                                   SLCG_ID_TYPE AS 'Type',
                                   OCGN_SLCG_number AS 'CG Number',
                                   NAME_initial AS 'Initial',
                                   NAME_surname AS 'Surname',
                                   FULL_NAME AS 'FULL NAME',
                                   RANK_RATE AS 'RANK/RATE',
                                   BASE,
                                   Station,
                                   AVAILABILITY 
                            FROM SLCG_Person 
                            WHERE BASE = @BASE and Station = @Station";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BASE", DropDownList5.SelectedValue);
                        cmd.Parameters.AddWithValue("@Station", DropDownList6.SelectedValue);
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }
                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }

        private void LoadPersonByProvince()
        {
            try
            {


                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Official Number',
                                   NATIONAL_ID AS 'NIC',
                                   SLCG_ID_TYPE AS 'Type',
                                   OCGN_SLCG_number AS 'CG Number',
                                   NAME_initial AS 'Initial',
                                   NAME_surname AS 'Surname',
                                   FULL_NAME AS 'FULL NAME',
                                   RANK_RATE AS 'RANK/RATE',
                                   BASE,
                                   Station,
                                   AVAILABILITY 
                            FROM SLCG_Person 
                            WHERE PROVINCE = @PROVINCE ";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PROVINCE", Label13.Text);
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }
                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }
        private void LoadPersonByDistrict()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Service Number',
                                   NATIONAL_ID AS 'NIC Number',
                                   FULL_NAME AS 'Name',
                                   SLCG_ID_TYPE AS 'SLCG Type',
                                   DISTRICT AS 'District',
                                   ISNULL(PERMANENT_ADDRESS, '') AS 'Permanent Address',
                                   ISNULL(PRESENT_ADDRESS, '') AS 'Present Address',
                                   AVAILABILITY AS 'Personnel Availability'
                            FROM SLCG_Person 
                            WHERE DISTRICT = @DISTRICT";

                    string province = Label1.Text;
                    bool hasProvince = !string.IsNullOrEmpty(province) && province != "Select Province" && province != "Label";
                    if (hasProvince)
                    {
                        query += " AND PROVINCE = @PROVINCE";
                    }

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " AND AVAILABILITY = @AvailabilityFilter";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DISTRICT", DropDownList10.SelectedValue);
                        if (hasProvince)
                        {
                            cmd.Parameters.AddWithValue("@PROVINCE", province);
                        }
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }
                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }
        private void LoadPersonByStatus()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string status = Label2.Text;
                    if (string.IsNullOrEmpty(status))
                    {
                        status = RadioButton1.Checked ? "ON STATION" : (RadioButton2.Checked ? "OUT OF STATION" : "");
                    }

                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Official Number',
                                   NATIONAL_ID AS 'NIC',
                                   SLCG_ID_TYPE AS 'Type',
                                   OCGN_SLCG_number AS 'CG Number',
                                   NAME_initial AS 'Initial',
                                   NAME_surname AS 'Surname',
                                   FULL_NAME AS 'FULL NAME',
                                   RANK_RATE AS 'RANK/RATE',
                                   BASE,
                                   Station,
                                   AVAILABILITY 
                            FROM SLCG_Person WHERE ";

                    string personnelType = DropDownList9.SelectedValue?.ToUpper();
                    if (personnelType == "OFFICER")
                    {
                        query += "SLCG_ID_TYPE LIKE '%OCGN%'";
                    }
                    else if (personnelType == "SAILOR")
                    {
                        query += "SLCG_ID_TYPE NOT LIKE '%OCGN%'";
                    }
                    else
                    {
                        query += "1=1";
                    }

                    if (!string.IsNullOrEmpty(status))
                    {
                        query += " AND AVAILABILITY = @AVAILABILITY";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(status))
                        {
                            cmd.Parameters.AddWithValue("@AVAILABILITY", status);
                        }
                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }
        private void LoadAllPerson()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy AS 'Official Number',
                                   NATIONAL_ID AS 'NIC',
                                   SLCG_ID_TYPE AS 'Type',
                                   OCGN_SLCG_number AS 'CG Number',
                                   NAME_initial AS 'Initial',
                                   NAME_surname AS 'Surname',
                                   FULL_NAME AS 'FULL NAME',
                                   RANK_RATE AS 'RANK/RATE',
                                   BASE,
                                   Station,
                                   AVAILABILITY 
                            FROM SLCG_Person ";

                    string availFilter = GetSelectedAvailabilityFilter();
                    if (!string.IsNullOrEmpty(availFilter))
                    {
                        query += " WHERE AVAILABILITY = @AvailabilityFilter";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(availFilter))
                        {
                            cmd.Parameters.AddWithValue("@AvailabilityFilter", availFilter);
                        }
                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        BindDataToGridView(dt);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                HandleGridViewError();
                ShowErrorMessage("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                HandleGridViewError();
                ShowErrorMessage("Error loading data: " + ex.Message);
            }
        }

        private void BindDataToGridView(DataTable dt)
        {
            try
            {
                if (dt.Rows.Count > 0)
                {
                    // Bind the DataTable to GridView1
                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    System.Diagnostics.Debug.WriteLine($"GridView bound with {GridView1.Rows.Count} rows");

                    // Update result count label
                    lblResultCount.Text = dt.Rows.Count + " record(s) found";

                    // Show results container
                    resultsContainer.Style["display"] = "block";

                    // Ensure CSS class is applied
                    GridView1.CssClass = "results-gridview";

                    System.Diagnostics.Debug.WriteLine($"Results container displayed");
                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                    lblResultCount.Text = "0 records found";
                    resultsContainer.Style["display"] = "none";

                    System.Diagnostics.Debug.WriteLine($"No records found");

                    ShowInfoMessage("No records found with the selected criteria");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"BindDataToGridView Error: {ex.Message}");
                throw;
            }
        }

        private void HandleGridViewError()
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            resultsContainer.Style["display"] = "none";
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            LoadPersonByRank();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            LoadPersonByBase();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            LoadPersonByProvince();
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            LoadAllPerson();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            LoadPersonByStatus();
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            LoadPersonByDistrict();
        }
    }
}
