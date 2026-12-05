using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_Registration : System.Web.UI.Page
    {
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private string currentPersonnelId = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure session is preserved
            if (Session["PersonnelRecordId"] != null && string.IsNullOrEmpty(currentPersonnelId))
            {
                currentPersonnelId = Session["PersonnelRecordId"].ToString();
                System.Diagnostics.Debug.WriteLine($"Page_Load: Retrieved PersonnelRecordId = {currentPersonnelId}");
            }

            if (!IsPostBack)
            {
                LoadAllDropdowns();
                LoadAllRecords();

                // Check if coming from AuthorizedRecords page
                if (Session["PersonnelRecordId"] != null)
                {
                    currentPersonnelId = Session["PersonnelRecordId"].ToString();
                    System.Diagnostics.Debug.WriteLine($"SLCG_Registration: Retrieved PersonnelRecordId = {currentPersonnelId}");
                    LoadFromPersonnelDetails(currentPersonnelId);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("SLCG_Registration: No PersonnelRecordId found in Session");
                }
            }
        }

        private void LoadAllDropdowns()
        {
            // Religion dropdown
            ddlReligion.Items.Clear();
            ddlReligion.Items.Add(new ListItem("-- Select Religion --", ""));
            ddlReligion.Items.Add(new ListItem("Buddhist", "Buddhist"));
            ddlReligion.Items.Add(new ListItem("Hindu", "Hindu"));
            ddlReligion.Items.Add(new ListItem("Islam", "Islam"));
            ddlReligion.Items.Add(new ListItem("Christian", "Christian"));
            ddlReligion.Items.Add(new ListItem("Catholic", "Catholic"));
            ddlReligion.Items.Add(new ListItem("Other", "Other"));

            // Marital Status dropdown
            ddlMaritalStatus.Items.Clear();
            ddlMaritalStatus.Items.Add(new ListItem("-- Select Marital Status --", ""));
            ddlMaritalStatus.Items.Add(new ListItem("Single", "Single"));
            ddlMaritalStatus.Items.Add(new ListItem("Married", "Married"));
            ddlMaritalStatus.Items.Add(new ListItem("Divorced", "Divorced"));
            ddlMaritalStatus.Items.Add(new ListItem("Widowed", "Widowed"));

            // Race dropdown
            ddlRace.Items.Clear();
            ddlRace.Items.Add(new ListItem("-- Select Race --", ""));
            ddlRace.Items.Add(new ListItem("Sinhalese", "Sinhalese"));
            ddlRace.Items.Add(new ListItem("Tamil", "Tamil"));
            ddlRace.Items.Add(new ListItem("Muslim", "Muslim"));
            ddlRace.Items.Add(new ListItem("Burger", "Burger"));
            ddlRace.Items.Add(new ListItem("Malay", "Malay"));
            ddlRace.Items.Add(new ListItem("Other", "Other"));

            // Gender dropdown
            ddlGender.Items.Clear();
            ddlGender.Items.Add(new ListItem("-- Select Gender --", ""));
            ddlGender.Items.Add(new ListItem("Male", "Male"));
            ddlGender.Items.Add(new ListItem("Female", "Female"));

            // Blood Group dropdown
            ddlBloodGroup.Items.Clear();
            ddlBloodGroup.Items.Add(new ListItem("-- Select Blood Group --", ""));
            ddlBloodGroup.Items.Add(new ListItem("A+", "A+"));
            ddlBloodGroup.Items.Add(new ListItem("A-", "A-"));
            ddlBloodGroup.Items.Add(new ListItem("B+", "B+"));
            ddlBloodGroup.Items.Add(new ListItem("B-", "B-"));
            ddlBloodGroup.Items.Add(new ListItem("O+", "O+"));
            ddlBloodGroup.Items.Add(new ListItem("O-", "O-"));
            ddlBloodGroup.Items.Add(new ListItem("AB+", "AB+"));
            ddlBloodGroup.Items.Add(new ListItem("AB-", "AB-"));

            // Service Type dropdown
            ddlServiceType.Items.Clear();
            ddlServiceType.Items.Add(new ListItem("-- Select Service Type --", ""));
            ddlServiceType.Items.Add(new ListItem("RNF", "RNF"));
            ddlServiceType.Items.Add(new ListItem("VNF", "VNF"));

            // Availability dropdown
            ddlAvailability.Items.Clear();
            ddlAvailability.Items.Add(new ListItem("ON STATION", "ON STATION"));
            ddlAvailability.Items.Add(new ListItem("OUT OF STATION", "OUT OF STATION"));

            // Load from database
            LoadBases();
            LoadProvinces();
        }

        private void LoadBases()
        {
            ddlBase.Items.Clear();
            ddlBase.Items.Add(new ListItem("-- Select Base --", ""));
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    string query = "SELECT Base_NAME FROM Base WHERE Base_NAME IS NOT NULL ORDER BY Base_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string baseName = dr["Base_NAME"].ToString().Trim();
                                if (!string.IsNullOrEmpty(baseName))
                                {
                                    ddlBase.Items.Add(new ListItem(baseName, baseName));
                                }
                            }
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ddlBase.Items.Add(new ListItem("SLCG Headquarters", "SLCG Headquarters"));
                ddlBase.Items.Add(new ListItem("SLCG ROHANA", "SLCG ROHANA"));
            }
        }

        private void LoadProvinces()
        {
            ddlProvince.Items.Clear();
            ddlProvince.Items.Add(new ListItem("-- Select Province --", ""));
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    string query = "SELECT DISTINCT Privince_NAME FROM Districts WHERE Privince_NAME IS NOT NULL ORDER BY Privince_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string province = dr["Privince_NAME"].ToString().Trim();
                                if (!string.IsNullOrEmpty(province))
                                {
                                    ddlProvince.Items.Add(new ListItem(province, province));
                                }
                            }
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ddlProvince.Items.Add(new ListItem("Western", "Western"));
                ddlProvince.Items.Add(new ListItem("Central", "Central"));
                ddlProvince.Items.Add(new ListItem("Southern", "Southern"));
            }
        }

        private void LoadRankRateByType()
        {
            string slcgType = ddlSLCGType.SelectedValue;
            ddlRankRate.Items.Clear();
            ddlRankRate.Items.Add(new ListItem("-- Select Rank/Rate --", ""));

            if (string.IsNullOrEmpty(slcgType)) return;

            bool isOfficer = SLCGPersonnelHelper.IsOfficer(slcgType);

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    if (isOfficer)
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT Rank_NAME FROM ORank ORDER BY Rank_NAME", con))
                        using (SqlDataReader dr = cmd.ExecuteReader())
                            while (dr.Read())
                                ddlRankRate.Items.Add(new ListItem(dr["Rank_NAME"].ToString(), dr["Rank_NAME"].ToString()));
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT Rate_NAME FROM SRate ORDER BY Rate_NAME", con))
                        using (SqlDataReader dr = cmd.ExecuteReader())
                            while (dr.Read())
                                ddlRankRate.Items.Add(new ListItem(dr["Rate_NAME"].ToString(), dr["Rate_NAME"].ToString()));
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading Rank/Rate: " + ex.Message);
                if (isOfficer)
                {
                    ddlRankRate.Items.Add(new ListItem("Captain", "Captain"));
                    ddlRankRate.Items.Add(new ListItem("Commander", "Commander"));
                    ddlRankRate.Items.Add(new ListItem("Lieutenant", "Lieutenant"));
                }
                else
                {
                    ddlRankRate.Items.Add(new ListItem("Chief Petty Officer", "Chief Petty Officer"));
                    ddlRankRate.Items.Add(new ListItem("Petty Officer", "Petty Officer"));
                    ddlRankRate.Items.Add(new ListItem("Leading Rate", "Leading Rate"));
                }
            }
        }

        private void LoadBranchesByType()
        {
            string slcgType = ddlSLCGType.SelectedValue;
            ddlBranch.Items.Clear();
            ddlBranch.Items.Add(new ListItem("-- Select Branch --", ""));

            if (string.IsNullOrEmpty(slcgType)) return;

            string personType = SLCGPersonnelHelper.GetPersonType(slcgType);
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    string query = "SELECT BRANCH_NAMES FROM BRANCH WHERE Person_Type_NAME = @PersonType ORDER BY BRANCH_NAMES";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PersonType", personType);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string branch = dr["BRANCH_NAMES"].ToString().Trim();
                                if (!string.IsNullOrEmpty(branch))
                                {
                                    ddlBranch.Items.Add(new ListItem(branch, branch));
                                }
                            }
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading branches: {ex.Message}");
            }
        }

        private void LoadStations()
        {
            string baseName = ddlBase.SelectedValue;
            ddlStation.Items.Clear();
            ddlStation.Items.Add(new ListItem("-- Select Station --", ""));
            if (string.IsNullOrEmpty(baseName)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    string query = "SELECT Station_NAME FROM Base_Station WHERE Base_NAME = @BaseName ORDER BY Station_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@BaseName", baseName);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string station = dr["Station_NAME"].ToString().Trim();
                                if (!string.IsNullOrEmpty(station))
                                {
                                    ddlStation.Items.Add(new ListItem(station, station));
                                }
                            }
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex) { }
        }

        private void LoadDistricts()
        {
            string province = ddlProvince.SelectedValue;
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add(new ListItem("-- Select District --", ""));
            if (string.IsNullOrEmpty(province)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    string query = "SELECT Districts_NAME FROM Districts WHERE Privince_NAME = @Province ORDER BY Districts_NAME";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Province", province);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string district = dr["Districts_NAME"].ToString().Trim();
                                if (!string.IsNullOrEmpty(district))
                                {
                                    ddlDistrict.Items.Add(new ListItem(district, district));
                                }
                            }
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex) { }
        }

        private void LoadAllRecords(string searchType = "", string searchValue = "")
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RowNumber");
            dt.Columns.Add("OFFICIAL_NO_Navy");
            dt.Columns.Add("NATIONAL_ID");
            dt.Columns.Add("FULL_NAME");
            dt.Columns.Add("RANK_RATE");
            dt.Columns.Add("SLCG_ID_TYPE");
            dt.Columns.Add("OCGN_SLCG_number");
            dt.Columns.Add("AVAILABILITY");

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = "SELECT OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE, SLCG_ID_TYPE, OCGN_SLCG_number, AVAILABILITY FROM SLCG_Person";
                    if (!string.IsNullOrEmpty(searchValue) && !string.IsNullOrEmpty(searchType))
                    {
                        query += " WHERE " + searchType + " LIKE @SearchValue";
                    }
                    query += " ORDER BY FULL_NAME";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(searchValue))
                            cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            int rowNum = 1;
                            while (dr.Read())
                            {
                                DataRow row = dt.NewRow();
                                row["RowNumber"] = rowNum++;
                                row["OFFICIAL_NO_Navy"] = dr["OFFICIAL_NO_Navy"];
                                row["NATIONAL_ID"] = dr["NATIONAL_ID"];
                                row["FULL_NAME"] = dr["FULL_NAME"];
                                row["RANK_RATE"] = dr["RANK_RATE"];
                                row["SLCG_ID_TYPE"] = dr["SLCG_ID_TYPE"];
                                row["OCGN_SLCG_number"] = dr["OCGN_SLCG_number"];
                                row["AVAILABILITY"] = dr["AVAILABILITY"];
                                dt.Rows.Add(row);
                            }
                        }
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading records: " + ex.Message, "danger");
            }

            gvPersonnel.DataSource = dt;
            gvPersonnel.DataBind();
        }

        private void LoadFromPersonnelDetails(string recordId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"
                        SELECT PersonType, OfficialNo, SurnameInitials, FullName, RankRate, 
                               ForceType, Intake, Branch, DateEnlistment, DateJoiningSLCG,
                               ShipEstablishment, SubStation, DOB, Gender, Religion, NIC, 
                               Height, BloodGroup, PermAddress, PresAddress, Province, District,
                               Mobile, PermPhone, MaritalStatus, MarriageDate, NOKName, 
                               NOKRelationship, NOKAddress, Electorate, GADivision, GSDivision,
                               PoliceStation, Race
                        FROM PersonnelDetails 
                        WHERE Record_ID = @RecordID AND Recommendations = 'Yes'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RecordID", recordId);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            string personType = dr["PersonType"]?.ToString();

                            if (personType == "Officer")
                                ddlSLCGType.SelectedValue = "OCGN";
                            else if (personType == "Sailor")
                                ddlSLCGType.SelectedValue = "SCGN";

                            LoadRankRateByType();
                            LoadBranchesByType();

                            txtOfficialNo.Text = dr["OfficialNo"]?.ToString();
                            txtNIC.Text = dr["NIC"]?.ToString();
                            txtFullName.Text = dr["FullName"]?.ToString();
                            txtInitials.Text = dr["SurnameInitials"]?.ToString();
                            txtSurname.Text = ExtractSurname(dr["FullName"]?.ToString());
                            txtSLCGNo.Text = dr["OfficialNo"]?.ToString();

                            SetDropDownValue(ddlRankRate, dr["RankRate"]);
                            SetDropDownValue(ddlBranch, dr["Branch"]);
                            txtBatch.Text = dr["Intake"]?.ToString();
                            SetDropDownValue(ddlServiceType, dr["ForceType"]);
                            SetDropDownValue(ddlBase, dr["ShipEstablishment"]);

                            if (!string.IsNullOrEmpty(ddlBase.SelectedValue))
                            {
                                LoadStations();
                            }
                            SetDropDownValue(ddlStation, dr["SubStation"]);

                            txtDateEnlistment.Text = dr["DateEnlistment"] != DBNull.Value ? Convert.ToDateTime(dr["DateEnlistment"]).ToString("yyyy-MM-dd") : "";
                            txtDateJoinSLCG.Text = dr["DateJoiningSLCG"] != DBNull.Value ? Convert.ToDateTime(dr["DateJoiningSLCG"]).ToString("yyyy-MM-dd") : "";

                            SetDropDownValue(ddlGender, dr["Gender"]);
                            txtDOB.Text = dr["DOB"] != DBNull.Value ? Convert.ToDateTime(dr["DOB"]).ToString("yyyy-MM-dd") : "";
                            txtHeight.Text = SLCGPersonnelHelper.FormatHeightForDisplay(dr["Height"]);
                            SetDropDownValue(ddlBloodGroup, dr["BloodGroup"]);

                            string religionValue = dr["Religion"]?.ToString();
                            if (!string.IsNullOrEmpty(religionValue))
                            {
                                SetDropDownValue(ddlReligion, religionValue);
                            }

                            string raceValue = dr["Race"]?.ToString();
                            if (!string.IsNullOrEmpty(raceValue))
                            {
                                SetDropDownValue(ddlRace, raceValue);
                            }

                            txtMobile.Text = dr["Mobile"]?.ToString();
                            txtTelephone.Text = dr["PermPhone"]?.ToString();

                            string maritalStatusValue = dr["MaritalStatus"]?.ToString();
                            if (!string.IsNullOrEmpty(maritalStatusValue))
                            {
                                SetDropDownValue(ddlMaritalStatus, maritalStatusValue);
                            }

                            if (dr["MarriageDate"] != DBNull.Value)
                            {
                                txtMarriageDate.Text = Convert.ToDateTime(dr["MarriageDate"]).ToString("yyyy-MM-dd");
                            }

                            SetDropDownValue(ddlProvince, dr["Province"]);
                            if (!string.IsNullOrEmpty(ddlProvince.SelectedValue))
                            {
                                LoadDistricts();
                            }
                            SetDropDownValue(ddlDistrict, dr["District"]);
                            txtGADivision.Text = dr["GADivision"]?.ToString();
                            txtGSDivision.Text = dr["GSDivision"]?.ToString();
                            txtPermanentAddress.Text = dr["PermAddress"]?.ToString();
                            txtPresentAddress.Text = dr["PresAddress"]?.ToString();

                            string policeStationValue = dr["PoliceStation"]?.ToString();
                            if (!string.IsNullOrEmpty(policeStationValue))
                            {
                                txtPoliceStation.Text = policeStationValue;
                            }

                            txtNOKName.Text = dr["NOKName"]?.ToString();
                            txtNOKRelationship.Text = dr["NOKRelationship"]?.ToString();
                            txtNOKAddress.Text = dr["NOKAddress"]?.ToString();

                            ShowMessage("Record loaded from authorized list. Please review and click Insert to save.", "success");
                            lblFormTitle.Text = "Register New Personnel (From Authorization)";
                        }
                        else
                        {
                            ShowMessage("Record not found or not authorized.", "warning");
                        }
                        dr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, "danger");
            }
        }

        private string ExtractSurname(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return "";
            string[] parts = fullName.Trim().Split(' ');
            return parts.Length > 0 ? parts[parts.Length - 1] : "";
        }

        private void SetDropDownValue(DropDownList ddl, object value)
        {
            if (ddl != null && value != null && value != DBNull.Value)
            {
                string val = value.ToString().Trim();

                // First, clear any existing selection
                ddl.ClearSelection();

                // Try to find by value
                ListItem item = ddl.Items.FindByValue(val);
                if (item != null)
                {
                    item.Selected = true;
                    return;
                }

                // Try to find by text
                item = ddl.Items.FindByText(val);
                if (item != null)
                {
                    item.Selected = true;
                    return;
                }

                // Try case-insensitive match
                foreach (ListItem li in ddl.Items)
                {
                    if (li.Value.Equals(val, StringComparison.OrdinalIgnoreCase))
                    {
                        li.Selected = true;
                        return;
                    }
                    if (li.Text.Equals(val, StringComparison.OrdinalIgnoreCase))
                    {
                        li.Selected = true;
                        return;
                    }
                }
            }
        }

        protected void ddlSLCGType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRankRateByType();
            LoadBranchesByType();
        }

        protected void ddlBase_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStations();
        }

        protected void ddlProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDistricts();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchType = ddlSearchType.SelectedValue;
            string searchValue = txtSearchValue.Text.Trim();
            LoadAllRecords(searchType, searchValue);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchValue.Text = "";
            LoadAllRecords();
        }

        protected void gvPersonnel_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPersonnel.PageIndex = e.NewPageIndex;
            LoadAllRecords();
        }

        protected void gvPersonnel_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvPersonnel.SelectedRow;
            string officialNo = row.Cells[1].Text;
            LoadPersonForEdit(officialNo);
            btnInsert.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            lblFormTitle.Text = "Edit/Delete Personnel Record";
        }

        private void LoadPersonForEdit(string officialNo)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = "SELECT * FROM SLCG_Person WHERE OFFICIAL_NO_Navy = @OfficialNo";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficialNo", officialNo);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            txtOfficialNo.Text = dr["OFFICIAL_NO_Navy"]?.ToString();
                            txtNIC.Text = dr["NATIONAL_ID"]?.ToString();
                            txtFullName.Text = dr["FULL_NAME"]?.ToString();
                            txtInitials.Text = dr["NAME_initial"]?.ToString();
                            txtSurname.Text = dr["NAME_surname"]?.ToString();

                            // Set SLCG Type first
                            string slcgType = dr["SLCG_ID_TYPE"]?.ToString();
                            if (!string.IsNullOrEmpty(slcgType))
                            {
                                ddlSLCGType.ClearSelection();
                                ListItem typeItem = ddlSLCGType.Items.FindByValue(slcgType);
                                if (typeItem != null)
                                {
                                    typeItem.Selected = true;
                                }
                            }

                            // Load dependent dropdowns AFTER setting the type
                            LoadRankRateByType();
                            LoadBranchesByType();

                            txtSLCGNo.Text = dr["OCGN_SLCG_number"]?.ToString();

                            // Set other dropdowns with proper clearing
                            SetDropDownValue(ddlRankRate, dr["RANK_RATE"]);
                            SetDropDownValue(ddlBranch, dr["BRANCH"]);
                            txtBatch.Text = dr["BATCH"]?.ToString();
                            SetDropDownValue(ddlServiceType, dr["SERVICE_TYPE"]);
                            SetDropDownValue(ddlBase, dr["BASE"]);

                            LoadStations();
                            SetDropDownValue(ddlStation, dr["Station"]);

                            txtDateEnlistment.Text = dr["DATE_OF_ENLISTMENT"] != DBNull.Value ? Convert.ToDateTime(dr["DATE_OF_ENLISTMENT"]).ToString("yyyy-MM-dd") : "";
                            txtDateJoinSLCG.Text = dr["DATE_OF_JOIN_SLCG"] != DBNull.Value ? Convert.ToDateTime(dr["DATE_OF_JOIN_SLCG"]).ToString("yyyy-MM-dd") : "";

                            SetDropDownValue(ddlGender, dr["GENDER"]);
                            txtDOB.Text = dr["DATE_OF_BIRTH"] != DBNull.Value ? Convert.ToDateTime(dr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd") : "";
                            txtHeight.Text = SLCGPersonnelHelper.FormatHeightForDisplay(dr["HEIGHT"]);
                            SetDropDownValue(ddlBloodGroup, dr["BLOOD_GROUP"]);
                            SetDropDownValue(ddlReligion, dr["RELIGION"]);
                            SetDropDownValue(ddlRace, dr["RACE"]);

                            txtMobile.Text = dr["mobile"]?.ToString();
                            txtTelephone.Text = dr["PERMANENT_TELEPHONE"]?.ToString();
                            SetDropDownValue(ddlMaritalStatus, dr["MARITAL_STATUS"]);

                            txtMarriageDate.Text = dr["MARITAL_STATUS_Date"] != DBNull.Value ? Convert.ToDateTime(dr["MARITAL_STATUS_Date"]).ToString("yyyy-MM-dd") : "";

                            SetDropDownValue(ddlProvince, dr["PROVINCE"]);
                            LoadDistricts();
                            SetDropDownValue(ddlDistrict, dr["DISTRICT"]);

                            txtGADivision.Text = dr["GA_DIVISION"]?.ToString();
                            txtGSDivision.Text = dr["GS_DIVISION"]?.ToString();
                            txtPermanentAddress.Text = dr["PERMANENT_ADDRESS"]?.ToString();
                            txtPresentAddress.Text = dr["PRESENT_ADDRESS"]?.ToString();
                            txtNOKName.Text = dr["NEXT_OF_KIN_NAME"]?.ToString();
                            txtNOKRelationship.Text = dr["RELATION_SHIP"]?.ToString();
                            txtNOKAddress.Text = dr["NOK_ADDRESS"]?.ToString();

                            string availability = dr["AVAILABILITY"]?.ToString();
                            if (!string.IsNullOrEmpty(availability))
                            {
                                ddlAvailability.ClearSelection();
                                ListItem availItem = ddlAvailability.Items.FindByValue(availability);
                                if (availItem == null)
                                {
                                    availItem = ddlAvailability.Items.FindByText(availability);
                                }
                                if (availItem == null)
                                {
                                    // Preserve legacy or existing unlisted value without loss
                                    availItem = new ListItem(availability, availability);
                                    ddlAvailability.Items.Add(availItem);
                                }
                                availItem.Selected = true;
                            }

                            txtPoliceStation.Text = dr["NEAREST_POLICE_STATION"]?.ToString();

                            hfRecordId.Value = officialNo;
                        }
                        dr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading record: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine($"LoadPersonForEdit Error: {ex.Message}");
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrEmpty(txtOfficialNo.Text))
            { ShowMessage("Official Navy Number is required", "warning"); return false; }
            if (string.IsNullOrEmpty(txtNIC.Text))
            { ShowMessage("NIC Number is required", "warning"); return false; }
            if (string.IsNullOrEmpty(txtFullName.Text))
            { ShowMessage("Full Name is required", "warning"); return false; }
            if (string.IsNullOrEmpty(ddlSLCGType.SelectedValue))
            { ShowMessage("SLCG Type is required", "warning"); return false; }
            if (string.IsNullOrEmpty(txtSLCGNo.Text))
            { ShowMessage("SLCG Number is required", "warning"); return false; }
            if (string.IsNullOrEmpty(ddlRankRate.SelectedValue))
            { ShowMessage("Rank/Rate is required", "warning"); return false; }
            return true;
        }

        private string TruncateString(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            if (value.Length <= maxLength) return value;
            return value.Substring(0, maxLength);
        }

        private DateTime? GetDateValue(string dateStr)
        {
            if (DateTime.TryParse(dateStr, out DateTime date))
                return date;
            return null;
        }

        private float? GetFloatValue(string value)
        {
            if (float.TryParse(value, out float result))
                return result;
            return null;
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) return;
            if (Session["HRMSDocumentNIC"] != null)
            {
                ShowMessage("A record was already inserted. Complete or close its document before starting another.", "warning");
                return;
            }
            if (!ValidateForm()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    using (var insertTransaction = con.BeginTransaction(IsolationLevel.Serializable))
                    {

                    // Trim and truncate all values
                    string officialNo = TruncateString(txtOfficialNo.Text.Trim(), 30);
                    string nic = TruncateString(txtNIC.Text.Trim(), 30);
                    string slcgType = TruncateString(ddlSLCGType.SelectedValue, 10);
                    string slcgNo = TruncateString(txtSLCGNo.Text.Trim(), 30);
                    string initials = TruncateString(txtInitials.Text.Trim(), 10);
                    string surname = TruncateString(txtSurname.Text.Trim(), 30);
                    string fullName = TruncateString(txtFullName.Text.Trim(), 800);
                    string rankRate = TruncateString(ddlRankRate.SelectedValue, 50);
                    string branch = TruncateString(ddlBranch.SelectedValue, 30);
                    string batch = TruncateString(txtBatch.Text.Trim(), 30);
                    string baseName = TruncateString(ddlBase.SelectedValue, 50);
                    string station = TruncateString(ddlStation.SelectedValue, 50);
                    string serviceType = TruncateString(ddlServiceType.SelectedValue, 30);
                    string gender = TruncateString(ddlGender.SelectedValue, 10);
                    string religion = TruncateString(ddlReligion.SelectedValue, 30);
                    string race = TruncateString(ddlRace.SelectedValue, 30);
                    string mobile = TruncateString(txtMobile.Text.Trim(), 15);
                    string telephone = TruncateString(txtTelephone.Text.Trim(), 20);
                    string maritalStatus = TruncateString(ddlMaritalStatus.SelectedValue, 30);
                    string province = TruncateString(ddlProvince.SelectedValue, 50);
                    string district = TruncateString(ddlDistrict.SelectedValue, 30);
                    string gaDivision = TruncateString(txtGADivision.Text.Trim(), 30);
                    string gsDivision = TruncateString(txtGSDivision.Text.Trim(), 30);
                    string permanentAddress = TruncateString(txtPermanentAddress.Text.Trim(), 600);
                    string presentAddress = TruncateString(txtPresentAddress.Text.Trim(), 600);
                    string nokName = TruncateString(txtNOKName.Text.Trim(), 200);
                    string nokRelationship = TruncateString(txtNOKRelationship.Text.Trim(), 30);
                    string nokAddress = TruncateString(txtNOKAddress.Text.Trim(), 600);
                    string availability = TruncateString(ddlAvailability.SelectedValue, 20);
                    string policeStation = TruncateString(txtPoliceStation.Text.Trim(), 50);

                    // Check for duplicate
                    string checkQuery = "SELECT COUNT(*) FROM SLCG_Person WHERE OFFICIAL_NO_Navy = @OfficialNo OR OCGN_SLCG_number = @SLCGNo OR NATIONAL_ID = @NIC";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con, insertTransaction))
                    {
                        checkCmd.Parameters.AddWithValue("@OfficialNo", officialNo);
                        checkCmd.Parameters.AddWithValue("@SLCGNo", slcgNo);
                        checkCmd.Parameters.AddWithValue("@NIC", nic);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            insertTransaction.Rollback();
                            ShowMessage("Record already exists with this Official No or SLCG Number!", "warning");
                            return;
                        }
                    }

                    // Get date values
                    DateTime? dateEnlistment = GetDateValue(txtDateEnlistment.Text);
                    DateTime? dateJoinSLCG = GetDateValue(txtDateJoinSLCG.Text);
                    DateTime? dateOfBirth = GetDateValue(txtDOB.Text);
                    DateTime? marriageDate = GetDateValue(txtMarriageDate.Text);
                    float? height = SLCGPersonnelHelper.ParseHeightInputForDb(txtHeight.Text);

                    string query = @"
                        INSERT INTO SLCG_Person (
                            OFFICIAL_NO_Navy, NATIONAL_ID, SLCG_ID_TYPE, OCGN_SLCG_number,
                            NAME_initial, NAME_surname, FULL_NAME, RANK_RATE, BRANCH, BATCH,
                            BASE, Station, SERVICE_TYPE, GENDER, DATE_OF_BIRTH, HEIGHT,
                            BLOOD_GROUP, RELIGION, RACE, mobile, PERMANENT_TELEPHONE,
                            MARITAL_STATUS, MARITAL_STATUS_Date, PROVINCE, DISTRICT,
                            GA_DIVISION, GS_DIVISION, PERMANENT_ADDRESS, PRESENT_ADDRESS,
                            NEXT_OF_KIN_NAME, RELATION_SHIP, NOK_ADDRESS, AVAILABILITY,
                            DATE_OF_ENLISTMENT, DATE_OF_JOIN_SLCG, NEAREST_POLICE_STATION
                        ) VALUES (
                            @OfficialNo, @NIC, @SLCGType, @SLCGNo,
                            @Initials, @Surname, @FullName, @RankRate, @Branch, @Batch,
                            @Base, @Station, @ServiceType, @Gender, @DOB, @Height,
                            @BloodGroup, @Religion, @Race, @Mobile, @Telephone,
                            @MaritalStatus, @MarriageDate, @Province, @District,
                            @GADivision, @GSDivision, @PermAddress, @PresentAddress,
                            @NOKName, @NOKRelationship, @NOKAddress, @Availability,
                            @DateEnlistment, @DateJoinSLCG, @PoliceStation
                        )";

                    using (SqlCommand cmd = new SqlCommand(query, con, insertTransaction))
                    {
                        cmd.Parameters.AddWithValue("@OfficialNo", string.IsNullOrEmpty(officialNo) ? (object)DBNull.Value : officialNo);
                        cmd.Parameters.AddWithValue("@NIC", string.IsNullOrEmpty(nic) ? (object)DBNull.Value : nic);
                        cmd.Parameters.AddWithValue("@SLCGType", string.IsNullOrEmpty(slcgType) ? (object)DBNull.Value : slcgType);
                        cmd.Parameters.AddWithValue("@SLCGNo", string.IsNullOrEmpty(slcgNo) ? (object)DBNull.Value : slcgNo);
                        cmd.Parameters.AddWithValue("@Initials", string.IsNullOrEmpty(initials) ? (object)DBNull.Value : initials);
                        cmd.Parameters.AddWithValue("@Surname", string.IsNullOrEmpty(surname) ? (object)DBNull.Value : surname);
                        cmd.Parameters.AddWithValue("@FullName", string.IsNullOrEmpty(fullName) ? (object)DBNull.Value : fullName);
                        cmd.Parameters.AddWithValue("@RankRate", string.IsNullOrEmpty(rankRate) ? (object)DBNull.Value : rankRate);
                        cmd.Parameters.AddWithValue("@Branch", string.IsNullOrEmpty(branch) ? (object)DBNull.Value : branch);
                        cmd.Parameters.AddWithValue("@Batch", string.IsNullOrEmpty(batch) ? (object)DBNull.Value : batch);
                        cmd.Parameters.AddWithValue("@Base", string.IsNullOrEmpty(baseName) ? (object)DBNull.Value : baseName);
                        cmd.Parameters.AddWithValue("@Station", string.IsNullOrEmpty(station) ? (object)DBNull.Value : station);
                        cmd.Parameters.AddWithValue("@ServiceType", string.IsNullOrEmpty(serviceType) ? (object)DBNull.Value : serviceType);
                        cmd.Parameters.AddWithValue("@Gender", string.IsNullOrEmpty(gender) ? (object)DBNull.Value : gender);
                        cmd.Parameters.AddWithValue("@DOB", dateOfBirth.HasValue ? (object)dateOfBirth.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Height", height.HasValue ? (object)height.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@BloodGroup", string.IsNullOrEmpty(ddlBloodGroup.SelectedValue) ? (object)DBNull.Value : ddlBloodGroup.SelectedValue);
                        cmd.Parameters.AddWithValue("@Religion", string.IsNullOrEmpty(religion) ? (object)DBNull.Value : religion);
                        cmd.Parameters.AddWithValue("@Race", string.IsNullOrEmpty(race) ? (object)DBNull.Value : race);
                        cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrEmpty(mobile) ? (object)DBNull.Value : mobile);
                        cmd.Parameters.AddWithValue("@Telephone", string.IsNullOrEmpty(telephone) ? (object)DBNull.Value : telephone);
                        cmd.Parameters.AddWithValue("@MaritalStatus", string.IsNullOrEmpty(maritalStatus) ? (object)DBNull.Value : maritalStatus);
                        cmd.Parameters.AddWithValue("@MarriageDate", marriageDate.HasValue ? (object)marriageDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Province", string.IsNullOrEmpty(province) ? (object)DBNull.Value : province);
                        cmd.Parameters.AddWithValue("@District", string.IsNullOrEmpty(district) ? (object)DBNull.Value : district);
                        cmd.Parameters.AddWithValue("@GADivision", string.IsNullOrEmpty(gaDivision) ? (object)DBNull.Value : gaDivision);
                        cmd.Parameters.AddWithValue("@GSDivision", string.IsNullOrEmpty(gsDivision) ? (object)DBNull.Value : gsDivision);
                        cmd.Parameters.AddWithValue("@PermAddress", string.IsNullOrEmpty(permanentAddress) ? (object)DBNull.Value : permanentAddress);
                        cmd.Parameters.AddWithValue("@PresentAddress", string.IsNullOrEmpty(presentAddress) ? (object)DBNull.Value : presentAddress);
                        cmd.Parameters.AddWithValue("@NOKName", string.IsNullOrEmpty(nokName) ? (object)DBNull.Value : nokName);
                        cmd.Parameters.AddWithValue("@NOKRelationship", string.IsNullOrEmpty(nokRelationship) ? (object)DBNull.Value : nokRelationship);
                        cmd.Parameters.AddWithValue("@NOKAddress", string.IsNullOrEmpty(nokAddress) ? (object)DBNull.Value : nokAddress);
                        cmd.Parameters.AddWithValue("@Availability", string.IsNullOrEmpty(availability) ? (object)DBNull.Value : availability);
                        cmd.Parameters.AddWithValue("@DateEnlistment", dateEnlistment.HasValue ? (object)dateEnlistment.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@DateJoinSLCG", dateJoinSLCG.HasValue ? (object)dateJoinSLCG.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@PoliceStation", string.IsNullOrEmpty(policeStation) ? (object)DBNull.Value : policeStation);

                        int rowsInserted = cmd.ExecuteNonQuery();
                        insertTransaction.Commit();

                        if (rowsInserted > 0)
                        {
                            Session["HRMSDocumentNIC"] = nic;
                            System.Diagnostics.Debug.WriteLine($"Record inserted successfully into SLCG_Person. Rows: {rowsInserted}");
                            System.Diagnostics.Debug.WriteLine($"currentPersonnelId value: '{currentPersonnelId}'");

                            // Update Recommendations to "Done"
                            bool updateSuccess = false;

                            if (!string.IsNullOrEmpty(currentPersonnelId))
                            {
                                updateSuccess = UpdateRecommendationsToDone(currentPersonnelId);
                            }

                            // If currentPersonnelId is empty, try to get from session
                            if (!updateSuccess && Session["PersonnelRecordId"] != null)
                            {
                                string sessionId = Session["PersonnelRecordId"].ToString();
                                System.Diagnostics.Debug.WriteLine($"Trying with session ID: {sessionId}");
                                updateSuccess = UpdateRecommendationsToDone(sessionId);
                                if (updateSuccess)
                                    currentPersonnelId = sessionId;
                            }

                            // If still not updated, try to find by OfficialNo or NIC
                            if (!updateSuccess)
                            {
                                System.Diagnostics.Debug.WriteLine("Trying to find record by OfficialNo or NIC");
                                updateSuccess = UpdateRecommendationsByDetails(officialNo, nic);
                            }

                            if (updateSuccess)
                            {
                                // Delete from INBOX
                                DeleteFromInbox(currentPersonnelId);
                                Session.Remove("PersonnelRecordId");
                                ShowMessage("Record inserted successfully and removed from authorization list!", "success");
                            }
                            else
                            {
                                ShowMessage("Record inserted into HRMS but failed to update authorization status. Please manually check.", "warning");
                            }

                            Response.Redirect("~/HRMSDocument.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;
                        }
                        else
                        {
                            ShowMessage("Failed to insert record.", "danger");
                        }
                    }
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowMessage("SQL Error: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        // Method to update Recommendations to "Done"
        private bool UpdateRecommendationsToDone(string recordId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"UpdateRecommendationsToDone called with ID: {recordId}");

                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();

                    // First check if the record exists and get current value
                    string checkQuery = "SELECT Record_ID, Recommendations FROM PersonnelDetails WHERE Record_ID = @RecordID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@RecordID", recordId);
                        using (SqlDataReader dr = checkCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string currentRecommendation = dr["Recommendations"]?.ToString();
                                System.Diagnostics.Debug.WriteLine($"Record found! Current Recommendations value: '{currentRecommendation}'");
                                dr.Close();
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"Record with ID {recordId} NOT found in PersonnelDetails!");
                                dr.Close();
                                return false;
                            }
                        }
                    }

                    // Update the record
                    string updateQuery = "UPDATE PersonnelDetails SET Recommendations = 'Done' WHERE Record_ID = @RecordID";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                    {
                        updateCmd.Parameters.AddWithValue("@RecordID", recordId);
                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"UPDATE executed. Rows affected: {rowsAffected}");

                        if (rowsAffected > 0)
                        {
                            // Verify the update
                            string verifyQuery = "SELECT Recommendations FROM PersonnelDetails WHERE Record_ID = @RecordID";
                            using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, con))
                            {
                                verifyCmd.Parameters.AddWithValue("@RecordID", recordId);
                                object result = verifyCmd.ExecuteScalar();
                                System.Diagnostics.Debug.WriteLine($"Verification - New Recommendations value: '{result}'");
                                return result != null && result.ToString() == "Done";
                            }
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in UpdateRecommendationsToDone: {ex.Message}");
                return false;
            }
        }

        // Alternative method to update by OfficialNo or NIC
        private bool UpdateRecommendationsByDetails(string officialNo, string nic)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();

                    // Try to find the record by OfficialNo or NIC
                    string findQuery = "SELECT Record_ID FROM PersonnelDetails WHERE OfficialNo = @OfficialNo OR NIC = @NIC";
                    using (SqlCommand findCmd = new SqlCommand(findQuery, con))
                    {
                        findCmd.Parameters.AddWithValue("@OfficialNo", officialNo);
                        findCmd.Parameters.AddWithValue("@NIC", nic);
                        object result = findCmd.ExecuteScalar();

                        if (result != null)
                        {
                            string foundId = result.ToString();
                            System.Diagnostics.Debug.WriteLine($"Found record by details with ID: {foundId}");
                            currentPersonnelId = foundId;
                            return UpdateRecommendationsToDone(foundId);
                        }
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in UpdateRecommendationsByDetails: {ex.Message}");
                return false;
            }
        }

        // Method to delete from INBOX
        private void DeleteFromInbox(string recordId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    string delInbox = "DELETE FROM INBOX WHERE MSG_RefID = @PID";
                    using (SqlCommand cmd = new SqlCommand(delInbox, con))
                    {
                        cmd.Parameters.AddWithValue("@PID", recordId);
                        int inboxDel = cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"INBOX deleted: {inboxDel} records for MSG_RefID={recordId}");
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting from INBOX: {ex.Message}");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            if (string.IsNullOrEmpty(hfRecordId.Value))
            {
                ShowMessage("No record selected for update", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string officialNo = TruncateString(txtOfficialNo.Text.Trim(), 30);
                    string nic = TruncateString(txtNIC.Text.Trim(), 30);
                    string slcgType = TruncateString(ddlSLCGType.SelectedValue, 10);
                    string slcgNo = TruncateString(txtSLCGNo.Text.Trim(), 30);
                    string initials = TruncateString(txtInitials.Text.Trim(), 10);
                    string surname = TruncateString(txtSurname.Text.Trim(), 30);
                    string fullName = TruncateString(txtFullName.Text.Trim(), 800);
                    string rankRate = TruncateString(ddlRankRate.SelectedValue, 50);
                    string branch = TruncateString(ddlBranch.SelectedValue, 30);
                    string batch = TruncateString(txtBatch.Text.Trim(), 30);
                    string baseName = TruncateString(ddlBase.SelectedValue, 50);
                    string station = TruncateString(ddlStation.SelectedValue, 50);
                    string serviceType = TruncateString(ddlServiceType.SelectedValue, 30);
                    string gender = TruncateString(ddlGender.SelectedValue, 10);
                    string religion = TruncateString(ddlReligion.SelectedValue, 30);
                    string race = TruncateString(ddlRace.SelectedValue, 30);
                    string mobile = TruncateString(txtMobile.Text.Trim(), 15);
                    string telephone = TruncateString(txtTelephone.Text.Trim(), 20);
                    string maritalStatus = TruncateString(ddlMaritalStatus.SelectedValue, 30);
                    string province = TruncateString(ddlProvince.SelectedValue, 50);
                    string district = TruncateString(ddlDistrict.SelectedValue, 30);
                    string gaDivision = TruncateString(txtGADivision.Text.Trim(), 30);
                    string gsDivision = TruncateString(txtGSDivision.Text.Trim(), 30);
                    string permanentAddress = TruncateString(txtPermanentAddress.Text.Trim(), 600);
                    string presentAddress = TruncateString(txtPresentAddress.Text.Trim(), 600);
                    string nokName = TruncateString(txtNOKName.Text.Trim(), 200);
                    string nokRelationship = TruncateString(txtNOKRelationship.Text.Trim(), 30);
                    string nokAddress = TruncateString(txtNOKAddress.Text.Trim(), 600);
                    string availability = TruncateString(ddlAvailability.SelectedValue, 20);
                    string policeStation = TruncateString(txtPoliceStation.Text.Trim(), 50);

                    DateTime? dateEnlistment = GetDateValue(txtDateEnlistment.Text);
                    DateTime? dateJoinSLCG = GetDateValue(txtDateJoinSLCG.Text);
                    DateTime? dateOfBirth = GetDateValue(txtDOB.Text);
                    DateTime? marriageDate = GetDateValue(txtMarriageDate.Text);
                    float? height = SLCGPersonnelHelper.ParseHeightInputForDb(txtHeight.Text);

                    string query = @"
                        UPDATE SLCG_Person SET 
                            NATIONAL_ID = @NIC, SLCG_ID_TYPE = @SLCGType, OCGN_SLCG_number = @SLCGNo,
                            NAME_initial = @Initials, NAME_surname = @Surname, FULL_NAME = @FullName,
                            RANK_RATE = @RankRate, BRANCH = @Branch, BATCH = @Batch,
                            BASE = @Base, Station = @Station, SERVICE_TYPE = @ServiceType,
                            GENDER = @Gender, DATE_OF_BIRTH = @DOB, HEIGHT = @Height,
                            BLOOD_GROUP = @BloodGroup, RELIGION = @Religion, RACE = @Race,
                            mobile = @Mobile, PERMANENT_TELEPHONE = @Telephone,
                            MARITAL_STATUS = @MaritalStatus, MARITAL_STATUS_Date = @MarriageDate,
                            PROVINCE = @Province, DISTRICT = @District, GA_DIVISION = @GADivision,
                            GS_DIVISION = @GSDivision, PERMANENT_ADDRESS = @PermAddress,
                            PRESENT_ADDRESS = @PresentAddress, NEXT_OF_KIN_NAME = @NOKName,
                            RELATION_SHIP = @NOKRelationship, NOK_ADDRESS = @NOKAddress,
                            AVAILABILITY = @Availability, DATE_OF_ENLISTMENT = @DateEnlistment,
                            DATE_OF_JOIN_SLCG = @DateJoinSLCG, NEAREST_POLICE_STATION = @PoliceStation
                        WHERE OFFICIAL_NO_Navy = @OfficialNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficialNo", officialNo);
                        cmd.Parameters.AddWithValue("@NIC", string.IsNullOrEmpty(nic) ? (object)DBNull.Value : nic);
                        cmd.Parameters.AddWithValue("@SLCGType", string.IsNullOrEmpty(slcgType) ? (object)DBNull.Value : slcgType);
                        cmd.Parameters.AddWithValue("@SLCGNo", string.IsNullOrEmpty(slcgNo) ? (object)DBNull.Value : slcgNo);
                        cmd.Parameters.AddWithValue("@Initials", string.IsNullOrEmpty(initials) ? (object)DBNull.Value : initials);
                        cmd.Parameters.AddWithValue("@Surname", string.IsNullOrEmpty(surname) ? (object)DBNull.Value : surname);
                        cmd.Parameters.AddWithValue("@FullName", string.IsNullOrEmpty(fullName) ? (object)DBNull.Value : fullName);
                        cmd.Parameters.AddWithValue("@RankRate", string.IsNullOrEmpty(rankRate) ? (object)DBNull.Value : rankRate);
                        cmd.Parameters.AddWithValue("@Branch", string.IsNullOrEmpty(branch) ? (object)DBNull.Value : branch);
                        cmd.Parameters.AddWithValue("@Batch", string.IsNullOrEmpty(batch) ? (object)DBNull.Value : batch);
                        cmd.Parameters.AddWithValue("@Base", string.IsNullOrEmpty(baseName) ? (object)DBNull.Value : baseName);
                        cmd.Parameters.AddWithValue("@Station", string.IsNullOrEmpty(station) ? (object)DBNull.Value : station);
                        cmd.Parameters.AddWithValue("@ServiceType", string.IsNullOrEmpty(serviceType) ? (object)DBNull.Value : serviceType);
                        cmd.Parameters.AddWithValue("@Gender", string.IsNullOrEmpty(gender) ? (object)DBNull.Value : gender);
                        cmd.Parameters.AddWithValue("@DOB", dateOfBirth.HasValue ? (object)dateOfBirth.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Height", height.HasValue ? (object)height.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@BloodGroup", string.IsNullOrEmpty(ddlBloodGroup.SelectedValue) ? (object)DBNull.Value : ddlBloodGroup.SelectedValue);
                        cmd.Parameters.AddWithValue("@Religion", string.IsNullOrEmpty(religion) ? (object)DBNull.Value : religion);
                        cmd.Parameters.AddWithValue("@Race", string.IsNullOrEmpty(race) ? (object)DBNull.Value : race);
                        cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrEmpty(mobile) ? (object)DBNull.Value : mobile);
                        cmd.Parameters.AddWithValue("@Telephone", string.IsNullOrEmpty(telephone) ? (object)DBNull.Value : telephone);
                        cmd.Parameters.AddWithValue("@MaritalStatus", string.IsNullOrEmpty(maritalStatus) ? (object)DBNull.Value : maritalStatus);
                        cmd.Parameters.AddWithValue("@MarriageDate", marriageDate.HasValue ? (object)marriageDate.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Province", string.IsNullOrEmpty(province) ? (object)DBNull.Value : province);
                        cmd.Parameters.AddWithValue("@District", string.IsNullOrEmpty(district) ? (object)DBNull.Value : district);
                        cmd.Parameters.AddWithValue("@GADivision", string.IsNullOrEmpty(gaDivision) ? (object)DBNull.Value : gaDivision);
                        cmd.Parameters.AddWithValue("@GSDivision", string.IsNullOrEmpty(gsDivision) ? (object)DBNull.Value : gsDivision);
                        cmd.Parameters.AddWithValue("@PermAddress", string.IsNullOrEmpty(permanentAddress) ? (object)DBNull.Value : permanentAddress);
                        cmd.Parameters.AddWithValue("@PresentAddress", string.IsNullOrEmpty(presentAddress) ? (object)DBNull.Value : presentAddress);
                        cmd.Parameters.AddWithValue("@NOKName", string.IsNullOrEmpty(nokName) ? (object)DBNull.Value : nokName);
                        cmd.Parameters.AddWithValue("@NOKRelationship", string.IsNullOrEmpty(nokRelationship) ? (object)DBNull.Value : nokRelationship);
                        cmd.Parameters.AddWithValue("@NOKAddress", string.IsNullOrEmpty(nokAddress) ? (object)DBNull.Value : nokAddress);
                        cmd.Parameters.AddWithValue("@Availability", string.IsNullOrEmpty(availability) ? (object)DBNull.Value : availability);
                        cmd.Parameters.AddWithValue("@DateEnlistment", dateEnlistment.HasValue ? (object)dateEnlistment.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@DateJoinSLCG", dateJoinSLCG.HasValue ? (object)dateJoinSLCG.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@PoliceStation", string.IsNullOrEmpty(policeStation) ? (object)DBNull.Value : policeStation);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        ShowMessage("Record updated successfully!", "success");
                        LoadAllRecords();
                        ClearForm();
                        btnInsert.Visible = true;
                        btnUpdate.Visible = false;
                        btnDelete.Visible = false;
                        lblFormTitle.Text = "Register New Personnel";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hfRecordId.Value))
            {
                ShowMessage("No record selected for deletion", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = "DELETE FROM SLCG_Person WHERE OFFICIAL_NO_Navy = @OfficialNo";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficialNo", txtOfficialNo.Text.Trim());
                        con.Open();
                        cmd.ExecuteNonQuery();
                        ShowMessage("Record deleted successfully!", "success");
                        LoadAllRecords();
                        ClearForm();
                        btnInsert.Visible = true;
                        btnUpdate.Visible = false;
                        btnDelete.Visible = false;
                        lblFormTitle.Text = "Register New Personnel";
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
        }

        private void ClearForm()
        {
            txtOfficialNo.Text = "";
            txtNIC.Text = "";
            txtFullName.Text = "";
            txtInitials.Text = "";
            txtSurname.Text = "";
            ddlSLCGType.ClearSelection();
            ddlSLCGType.SelectedIndex = 0;
            txtSLCGNo.Text = "";
            ddlRankRate.ClearSelection();
            ddlRankRate.SelectedIndex = 0;
            ddlBranch.ClearSelection();
            ddlBranch.SelectedIndex = 0;
            txtBatch.Text = "";
            ddlServiceType.ClearSelection();
            ddlServiceType.SelectedIndex = 0;
            ddlBase.ClearSelection();
            ddlBase.SelectedIndex = 0;
            ddlStation.ClearSelection();
            ddlStation.SelectedIndex = 0;
            txtDateEnlistment.Text = "";
            txtDateJoinSLCG.Text = "";
            ddlGender.ClearSelection();
            ddlGender.SelectedIndex = 0;
            txtDOB.Text = "";
            txtHeight.Text = "";
            ddlBloodGroup.ClearSelection();
            ddlBloodGroup.SelectedIndex = 0;
            ddlReligion.ClearSelection();
            ddlReligion.SelectedIndex = 0;
            ddlRace.ClearSelection();
            ddlRace.SelectedIndex = 0;
            txtMobile.Text = "";
            txtTelephone.Text = "";
            ddlMaritalStatus.ClearSelection();
            ddlMaritalStatus.SelectedIndex = 0;
            txtMarriageDate.Text = "";
            ddlProvince.ClearSelection();
            ddlProvince.SelectedIndex = 0;
            ddlDistrict.ClearSelection();
            ddlDistrict.SelectedIndex = 0;
            txtGADivision.Text = "";
            txtGSDivision.Text = "";
            txtPermanentAddress.Text = "";
            txtPresentAddress.Text = "";
            txtNOKName.Text = "";
            txtNOKRelationship.Text = "";
            txtNOKAddress.Text = "";
            ddlAvailability.ClearSelection();
            ddlAvailability.SelectedIndex = 0;
            txtPoliceStation.Text = "";
            hfRecordId.Value = "";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            lblFormTitle.Text = "Register New Personnel";
            currentPersonnelId = "";
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}
