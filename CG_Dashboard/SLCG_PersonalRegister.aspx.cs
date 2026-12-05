using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class SLCG_PersonalRegister : System.Web.UI.Page
    {
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InitializeSearchDropdowns();
                ClearAllFields();
            }
        }

        private void InitializeSearchDropdowns()
        {
            ddlSearchType.Items.Clear();
            ddlSearchType.Items.Add(new ListItem("Select Search Type", ""));
            ddlSearchType.Items.Add(new ListItem("By SLCG ID", "SLCG"));
            ddlSearchType.Items.Add(new ListItem("By Navy ID", "Navy"));
            ddlSearchType.Items.Add(new ListItem("By NIC", "NIC"));

            ddlSLCGTypeSearch.Items.Clear();
            ddlSLCGTypeSearch.Items.Add(new ListItem("Select SLCG Type", ""));
            using (var con = new SqlConnection(PCGHRMS))
            using (var cmd = new SqlCommand(@"SELECT DISTINCT LTRIM(RTRIM(SLCG_ID_TYPE)) AS IDType
FROM dbo.SLCG_Person WHERE SLCG_ID_TYPE IS NOT NULL
AND LTRIM(RTRIM(SLCG_ID_TYPE)) <> ''
AND LTRIM(RTRIM(SLCG_ID_TYPE)) <> 'EE 112455'
ORDER BY IDType", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                    {
                        var value = Convert.ToString(reader[0]);
                        ddlSLCGTypeSearch.Items.Add(new ListItem(value, value));
                    }
            }
        }

        protected void ddlSearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            divSLCGType.Visible = (ddlSearchType.SelectedValue == "SLCG");
            txtSearch.Text = "";

            if (ddlSearchType.SelectedValue == "SLCG")
                txtSearch.Attributes["placeholder"] = "Enter SLCG Number";
            else if (ddlSearchType.SelectedValue == "Navy")
                txtSearch.Attributes["placeholder"] = "Enter Navy ID";
            else if (ddlSearchType.SelectedValue == "NIC")
                txtSearch.Attributes["placeholder"] = "Enter NIC Number";
            else
                txtSearch.Attributes["placeholder"] = "Enter search value";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ClearAllFields();
            if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                ShowMessage("Please enter search value");
                return;
            }

            string searchType = ddlSearchType.SelectedValue;

            switch (searchType)
            {
                case "SLCG":
                    if (string.IsNullOrEmpty(ddlSLCGTypeSearch.SelectedValue))
                    {
                        ShowMessage("Please select SLCG Type first");
                        return;
                    }
                    LoadPersonBySLCGID();
                    break;
                case "Navy":
                    LoadPersonByNavyID();
                    break;
                case "NIC":
                    LoadPersonByNIC();
                    break;
                default:
                    ShowMessage("Please select search type");
                    break;
            }
        }

        private void LoadPersonBySLCGID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = @"SELECT * FROM SLCG_Person 
                                   WHERE SLCG_ID_TYPE = @SLCGType 
                                   AND OCGN_SLCG_number = @SLCGNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SLCGType", ddlSLCGTypeSearch.SelectedValue);
                        cmd.Parameters.AddWithValue("@SLCGNo", txtSearch.Text.Trim());
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string officialNo = dr["OFFICIAL_NO_Navy"]?.ToString();
                                PopulateFormFromDataReader(dr);
                                // Load service records using Official Number
                                LoadServiceRecords(officialNo);
                                LoadEnrollmentFindings(Convert.ToString(dr["NATIONAL_ID"]));
                                ShowMessage("Record found successfully!", false);
                                lblSearchStatus.Text = "✓ Record found";
                                lblSearchStatus.CssClass = "text-success";
                            }
                            else
                            {
                                ClearAllFields();
                                ShowMessage("No record found with the given SLCG ID");
                                lblSearchStatus.Text = "✗ No record found";
                                lblSearchStatus.CssClass = "text-danger";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading data: {ex.Message}");
            }
        }

        private void LoadPersonByNavyID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = @"SELECT * FROM SLCG_Person WHERE OFFICIAL_NO_Navy = @NavyID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NavyID", txtSearch.Text.Trim());
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string officialNo = dr["OFFICIAL_NO_Navy"]?.ToString();
                                PopulateFormFromDataReader(dr);
                                // Load service records using Official Number
                                LoadServiceRecords(officialNo);
                                LoadEnrollmentFindings(Convert.ToString(dr["NATIONAL_ID"]));
                                ShowMessage("Record found successfully!", false);
                                lblSearchStatus.Text = "✓ Record found";
                                lblSearchStatus.CssClass = "text-success";
                            }
                            else
                            {
                                ClearAllFields();
                                ShowMessage("No record found with the given Navy ID");
                                lblSearchStatus.Text = "✗ No record found";
                                lblSearchStatus.CssClass = "text-danger";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading data: {ex.Message}");
            }
        }

        private void LoadPersonByNIC()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = @"SELECT * FROM SLCG_Person WHERE NATIONAL_ID = @NIC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NIC", txtSearch.Text.Trim());
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string officialNo = dr["OFFICIAL_NO_Navy"]?.ToString();
                                PopulateFormFromDataReader(dr);
                                // Load service records using Official Number
                                LoadServiceRecords(officialNo);
                                LoadEnrollmentFindings(Convert.ToString(dr["NATIONAL_ID"]));
                                ShowMessage("Record found successfully!", false);
                                lblSearchStatus.Text = "✓ Record found";
                                lblSearchStatus.CssClass = "text-success";
                            }
                            else
                            {
                                ClearAllFields();
                                ShowMessage("No record found with the given NIC");
                                lblSearchStatus.Text = "✗ No record found";
                                lblSearchStatus.CssClass = "text-danger";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading data: {ex.Message}");
            }
        }

        private void LoadServiceRecords(string officialNo)
        {
            try
            {
                if (string.IsNullOrEmpty(officialNo))
                {
                    gvServiceRecords.DataSource = null;
                    gvServiceRecords.DataBind();
                    return;
                }

                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    // Using OFFICIAL_NO_Navy as the linking field
                    string query = @"SELECT From_IN_Date, ToDate, DTG, REF_Date, BASE, Station, Appoinment, Remarks 
                                   FROM service_record 
                                   WHERE OFFICIAL_NO_Navy = @OfficialNo
                                   ORDER BY From_IN_Date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficialNo", officialNo);
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                gvServiceRecords.DataSource = dt;
                gvServiceRecords.DataBind();

                // Show debug info
                System.Diagnostics.Debug.WriteLine($"Service records found for Official No {officialNo}: {dt.Rows.Count} records");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading service records: {ex.Message}");
                gvServiceRecords.DataSource = null;
                gvServiceRecords.DataBind();
            }
        }

        private void LoadEnrollmentFindings(string nationalId)
        {
            // Navy official numbers are not unique in the personnel table.
            // Both enrollment tables store the selected person's national ID.
            gvCourseFindings.DataSource = null;
            gvCourseFindings.DataBind();
            gvConferenceFindings.DataSource = null;
            gvConferenceFindings.DataBind();
            if (string.IsNullOrWhiteSpace(nationalId)) return;

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            {
                con.Open();
                BindEnrollment(con, @"SELECT Enrollment_ID, Course_NAME, Course_Type, Course_Location,
Duration_From, Duration_To, Course_Duration_Days, Status, Remarks, Cancel_Reason
FROM dbo.Course_Enrollment WHERE NATIONAL_ID = @NationalId
ORDER BY Enrollment_ID DESC", nationalId, gvCourseFindings);
                BindEnrollment(con, @"SELECT Enrollment_ID, Conference_NAME, Conference_Type, Conference_Location,
Duration_From, Duration_To, Conference_Duration_Days, Status, Remarks, Cancel_Reason
FROM dbo.Conference_Enrollment WHERE NATIONAL_ID = @NationalId
ORDER BY Enrollment_ID DESC", nationalId, gvConferenceFindings);
            }
        }

        private static void BindEnrollment(SqlConnection con, string sql, string nationalId, GridView grid)
        {
            using (var cmd = new SqlCommand(sql, con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@NationalId", nationalId.Trim());
                var table = new DataTable();
                adapter.Fill(table);
                grid.DataSource = table;
                grid.DataBind();
            }
        }

        private void PopulateFormFromDataReader(SqlDataReader dr)
        {
            // Basic Information
            txtSLCGType.Text = dr["SLCG_ID_TYPE"]?.ToString();
            txtSLCGNo.Text = dr["OCGN_SLCG_number"]?.ToString();
            txtNIC.Text = dr["NATIONAL_ID"]?.ToString();
            txtOfficialNo.Text = dr["OFFICIAL_NO_Navy"]?.ToString();
            txtInitial.Text = dr["NAME_initial"]?.ToString();
            txtSurname.Text = dr["NAME_surname"]?.ToString();
            txtFullName.Text = dr["FULL_NAME"]?.ToString();

            // Service Details
            txtRank.Text = dr["RANK_RATE"]?.ToString();
            txtBranch.Text = dr["BRANCH"]?.ToString();
            txtBatch.Text = dr["BATCH"]?.ToString();
            txtBase.Text = dr["BASE"]?.ToString();
            txtStation.Text = dr["Station"]?.ToString();

            // Service Type (convert code to display text if needed)
            string serviceType = dr["SERVICE_TYPE"]?.ToString();
            txtServiceType.Text = ConvertServiceTypeToDisplay(serviceType);

            // Dates
            if (dr["DATE_OF_ENLISTMENT"] != DBNull.Value)
                txtDateOfEnlistment.Text = Convert.ToDateTime(dr["DATE_OF_ENLISTMENT"]).ToString("yyyy-MM-dd");
            if (dr["DATE_OF_JOIN_SLCG"] != DBNull.Value)
                txtDateOfJoinSLCG.Text = Convert.ToDateTime(dr["DATE_OF_JOIN_SLCG"]).ToString("yyyy-MM-dd");

            // Availability Status
            string availability = dr["AVAILABILITY"]?.ToString();
            SetAvailabilityStatus(availability);

            // Personal Information
            txtGender.Text = dr["GENDER"]?.ToString();
            txtHeight.Text = SLCGPersonnelHelper.FormatHeightForDisplay(dr["HEIGHT"]);
            txtBloodGroup.Text = dr["BLOOD_GROUP"]?.ToString();

            if (dr["DATE_OF_BIRTH"] != DBNull.Value)
                txtDOB.Text = Convert.ToDateTime(dr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd");

            txtTelephone.Text = dr["PERMANENT_TELEPHONE"]?.ToString();
            txtMobile.Text = dr["mobile"]?.ToString();
            txtMaritalStatus.Text = dr["MARITAL_STATUS"]?.ToString();
            txtNOKName.Text = dr["NEXT_OF_KIN_NAME"]?.ToString();
            txtNOKAddress.Text = dr["NOK_ADDRESS"]?.ToString();
            txtRace.Text = dr["RACE"]?.ToString();
            txtReligion.Text = dr["RELIGION"]?.ToString();
            txtProvince.Text = dr["PROVINCE"]?.ToString();
            txtDistrict.Text = dr["DISTRICT"]?.ToString();
            txtGADivision.Text = dr["GA_DIVISION"]?.ToString();
            txtGSDivision.Text = dr["GS_DIVISION"]?.ToString();
            txtPermanentAddress.Text = dr["PERMANENT_ADDRESS"]?.ToString();
            txtPresentAddress.Text = dr["PRESENT_ADDRESS"]?.ToString();

            // Handle Photo
            LoadPhotoFromDatabase(dr);
        }

        private void SetAvailabilityStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
            {
                lblAvailabilityStatus.Text = "Not Specified";
                lblAvailabilityStatus.CssClass = "form-control readonly-field text-center status-other";
                return;
            }

            switch (status.ToUpper())
            {
                case "ON STATION":
                case "ACTIVE":
                    lblAvailabilityStatus.Text = "● ON STATION";
                    lblAvailabilityStatus.CssClass = "form-control readonly-field text-center status-active";
                    break;
                case "OUT OF STATION":
                case "INACTIVE":
                    lblAvailabilityStatus.Text = "● OUT OF STATION";
                    lblAvailabilityStatus.CssClass = "form-control readonly-field text-center status-inactive";
                    break;
                case "RETIRED":
                    lblAvailabilityStatus.Text = "● RETIRED";
                    lblAvailabilityStatus.CssClass = "form-control readonly-field text-center status-inactive";
                    break;
                case "RESERVE":
                    lblAvailabilityStatus.Text = "● RESERVE";
                    lblAvailabilityStatus.CssClass = "form-control readonly-field text-center status-other";
                    break;
                default:
                    lblAvailabilityStatus.Text = status;
                    lblAvailabilityStatus.CssClass = "form-control readonly-field text-center status-other";
                    break;
            }
        }

        private string ConvertServiceTypeToDisplay(string code)
        {
            if (string.IsNullOrEmpty(code)) return "";

            switch (code)
            {
                case "RNF": return "Regular Navy Force";
                case "VNR": return "Volunteer Navy Reserve";
                case "VAS": return "Volunteer Active Service";
                case "VNF": return "Volunteer Navy Force";
                case "RNR": return "Regular Navy Reserve";
                default: return code;
            }
        }

        private void LoadPhotoFromDatabase(SqlDataReader dr)
        {
            try
            {
                if (dr["HRMS_PHOTO"] != DBNull.Value)
                {
                    byte[] imageData = (byte[])dr["HRMS_PHOTO"];
                    if (imageData != null && imageData.Length > 0)
                    {
                        string base64String = Convert.ToBase64String(imageData);
                        imgPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                        lblPhotoStatus.Text = "Photo loaded";
                        lblPhotoStatus.CssClass = "text-success";
                    }
                    else
                    {
                        SetDefaultPhoto();
                    }
                }
                else
                {
                    SetDefaultPhoto();
                }
            }
            catch
            {
                SetDefaultPhoto();
                lblPhotoStatus.Text = "Unable to load photo";
                lblPhotoStatus.CssClass = "text-warning";
            }
        }

        private void SetDefaultPhoto()
        {
            imgPhoto.ImageUrl = "~/Images/default-person.png";
            lblPhotoStatus.Text = "No photo available";
            lblPhotoStatus.CssClass = "text-muted";
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            ClearAllFields();
            txtSearch.Text = "";
            ddlSearchType.SelectedIndex = 0;
            ddlSLCGTypeSearch.SelectedIndex = 0;
            divSLCGType.Visible = false;
            lblSearchStatus.Text = "";
        }

        private void ClearAllFields()
        {
            // Clear all textboxes
            txtSLCGType.Text = "";
            txtSLCGNo.Text = "";
            txtNIC.Text = "";
            txtOfficialNo.Text = "";
            txtInitial.Text = "";
            txtSurname.Text = "";
            txtFullName.Text = "";
            txtRank.Text = "";
            txtBranch.Text = "";
            txtBatch.Text = "";
            txtBase.Text = "";
            txtStation.Text = "";
            txtServiceType.Text = "";
            txtDateOfEnlistment.Text = "";
            txtDateOfJoinSLCG.Text = "";
            txtGender.Text = "";
            txtHeight.Text = "";
            txtBloodGroup.Text = "";
            txtDOB.Text = "";
            txtTelephone.Text = "";
            txtMobile.Text = "";
            txtMaritalStatus.Text = "";
            txtNOKName.Text = "";
            txtNOKAddress.Text = "";
            txtRace.Text = "";
            txtReligion.Text = "";
            txtProvince.Text = "";
            txtDistrict.Text = "";
            txtGADivision.Text = "";
            txtGSDivision.Text = "";
            txtPermanentAddress.Text = "";
            txtPresentAddress.Text = "";

            // Clear availability status
            lblAvailabilityStatus.Text = "";
            lblAvailabilityStatus.CssClass = "form-control readonly-field text-center";

            // Clear service records grid
            gvServiceRecords.DataSource = null;
            gvServiceRecords.DataBind();
            gvCourseFindings.DataSource = null;
            gvCourseFindings.DataBind();
            gvConferenceFindings.DataSource = null;
            gvConferenceFindings.DataBind();

            // Reset photo
            SetDefaultPhoto();
        }

        private void ShowMessage(string message, bool isError = true)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                $"alert('{message.Replace("'", "\\'")}');", true);
        }
    }
}
