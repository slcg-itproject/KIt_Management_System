using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

namespace CG_Dashboard
{
    public partial class PersonnelDetails : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        // Session keys
        private const string SESSION_OFFICER_NIC = "CertifiedOfficerNIC";
        private const string SESSION_OFFICER_ID = "CertifiedOfficerID";
        private const string SESSION_OFFICER_NAME = "CertifiedOfficerName";
        private const string SESSION_OFFICER_OFFICIAL_NO = "CertifiedOfficerOfficialNo";
        private const string SESSION_OFFICER_RANK = "CertifiedOfficerRank";
        private const string SESSION_OFFICER_SELECTED = "CertifiedOfficerSelected";
        private const string MSG_TYPE = "HRMSRegister";

        // Review mode variables - Changed to string
        private bool IsReviewMode = false;
        private string ReviewRecordID = "";
        private bool IsPublicVisitor => string.IsNullOrWhiteSpace(Convert.ToString(Session["NIC_Number"]));

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPublicVisitor)
            {
                // Keep the original request and officer selection workflow, but do not
                // render officer personal details or record review to anonymous visitors.
                pnlOfficerSearch.Visible = true;
                pnlReviewModeIndicator.Visible = false;
                pnlReview.Visible = false;
                btnSave.Visible = false;
                btnSubmitReview.Visible = false;
                btnSubmit.Visible = true;
                if (!IsPostBack)
                {
                    LoadDropDowns();
                    LoadReligionAndRace();
                    LoadSelectedOfficerFromSession();
                }
                ddlReviewerSearchType.Items.Clear();
                ddlReviewerSearchType.Items.Add(new ListItem("Official Navy No", "OFFICIAL_NO_Navy"));
                pnlSelectedReviewer.Visible = Session[SESSION_OFFICER_SELECTED] is bool && (bool)Session[SESSION_OFFICER_SELECTED];
                pnlNoReviewer.Visible = !pnlSelectedReviewer.Visible;
                HidePublicOfficerDetails();
                return;
            }
            if (!IsPostBack)
            {
                // Check if this is a review request from Inbox
                string recordIdParam = Request.QueryString["RecordID"];
                string modeParam = Request.QueryString["Mode"];

                // Also try lowercase variations
                if (string.IsNullOrEmpty(recordIdParam))
                    recordIdParam = Request.QueryString["recordid"];
                if (string.IsNullOrEmpty(recordIdParam))
                    recordIdParam = Request.QueryString["RecordId"];

                System.Diagnostics.Debug.WriteLine($"RecordID Param: '{recordIdParam}', Mode Param: '{modeParam}'");

                if (!string.IsNullOrEmpty(recordIdParam) && modeParam == "Review")
                {
                    IsReviewMode = true;
                    ReviewRecordID = recordIdParam;

                    System.Diagnostics.Debug.WriteLine($"Review Mode ACTIVE. RecordID: {ReviewRecordID}");

                    // Hide officer search panel and show review mode indicator
                    pnlOfficerSearch.Visible = false;
                    pnlReviewModeIndicator.Visible = true;

                    // Hide submit and save buttons, show review panel
                    btnSubmit.Visible = false;
                    btnSave.Visible = false;
                    pnlReview.Visible = true;

                    // Load the record for review
                    LoadRecordForReview(ReviewRecordID);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Normal Mode - New Submission");
                    // Normal mode - new submission
                    pnlOfficerSearch.Visible = true;
                    pnlReviewModeIndicator.Visible = false;
                    pnlReview.Visible = false;
                    btnSubmit.Visible = true;
                    btnSave.Visible = true;

                    LoadDropDowns();
                    LoadReligionAndRace();
                    LoadSelectedOfficerFromSession();
                }

                if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
                {
                    btnSubmit.Visible = false;
                    btnSave.Visible = false;
                    btnSubmitReview.Visible = false;
                }
            }
        }

        // Method to generate DateTime-based unique ID
        private string GenerateRecordId()
        {
            // Format: CG + YYYYMMDDHHMMSS + 3-digit milliseconds
            // Example: CG20260115143025123
            string dateTimePart = DateTime.Now.ToString("yyyyMMddHHmmss");
            string milliseconds = DateTime.Now.Millisecond.ToString("D3");
            return $"CG{dateTimePart}{milliseconds}";
        }

        private void LoadReligionAndRace()
        {
            // Load Religion dropdown
            ddlReligion.Items.Clear();
            ddlReligion.Items.Add(new ListItem("-- Select Religion --", ""));
            ddlReligion.Items.Add(new ListItem("Buddhist", "Buddhist"));
            ddlReligion.Items.Add(new ListItem("Hindu", "Hindu"));
            ddlReligion.Items.Add(new ListItem("Islam", "Islam"));
            ddlReligion.Items.Add(new ListItem("Christian", "Christian"));
            ddlReligion.Items.Add(new ListItem("Catholic", "Catholic"));
            ddlReligion.Items.Add(new ListItem("Other", "Other"));

            // Load Race dropdown
            ddlRace.Items.Clear();
            ddlRace.Items.Add(new ListItem("-- Select Race --", ""));
            ddlRace.Items.Add(new ListItem("Sinhalese", "Sinhalese"));
            ddlRace.Items.Add(new ListItem("Tamil", "Tamil"));
            ddlRace.Items.Add(new ListItem("Muslim", "Muslim"));
            ddlRace.Items.Add(new ListItem("Burger", "Burger"));
            ddlRace.Items.Add(new ListItem("Malay", "Malay"));
            ddlRace.Items.Add(new ListItem("Other", "Other"));
        }

        private void LoadRecordForReview(string recordId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = "SELECT * FROM PersonnelDetails WHERE Record_ID = @RecordID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@RecordID", recordId);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            hfRecordID.Value = recordId;

                            // Get the person type first
                            string personType = dr["PersonType"]?.ToString() ?? "";

                            // Load dropdowns first
                            LoadForce();
                            LoadShipEstablishments();
                            LoadProvinces();
                            LoadReligionAndRace();

                            // Set Person Type
                            if (ddlPersonType.Items.FindByValue(personType) != null)
                                ddlPersonType.SelectedValue = personType;

                            // Load Rank/Rate based on person type
                            LoadRankRateByPersonType(personType);

                            // Load Branch based on person type
                            LoadBranchByPersonType(personType);

                            // Load Service Details
                            txtOfficialNo.Text = dr["OfficialNo"]?.ToString() ?? "";
                            txtSurnameInitials.Text = dr["SurnameInitials"]?.ToString() ?? "";
                            txtFullName.Text = dr["FullName"]?.ToString() ?? "";

                            if (ddlRankRate.Items.FindByValue(dr["RankRate"]?.ToString()) != null)
                                ddlRankRate.SelectedValue = dr["RankRate"]?.ToString() ?? "";

                            if (ddlForce.Items.FindByValue(dr["ForceType"]?.ToString()) != null)
                                ddlForce.SelectedValue = dr["ForceType"]?.ToString() ?? "";

                            txtIntake.Text = dr["Intake"]?.ToString() ?? "";

                            if (ddlBranch.Items.FindByValue(dr["Branch"]?.ToString()) != null)
                                ddlBranch.SelectedValue = dr["Branch"]?.ToString() ?? "";

                            txtSpecialization.Text = dr["Specialization"]?.ToString() ?? "";
                            txtDateEnlistment.Text = dr["DateEnlistment"] != DBNull.Value ? Convert.ToDateTime(dr["DateEnlistment"]).ToString("yyyy-MM-dd") : "";
                            txtDateJoining.Text = dr["DateJoiningSLCG"] != DBNull.Value ? Convert.ToDateTime(dr["DateJoiningSLCG"]).ToString("yyyy-MM-dd") : "";

                            if (ddlShipEstablishment.Items.FindByValue(dr["ShipEstablishment"]?.ToString()) != null)
                                ddlShipEstablishment.SelectedValue = dr["ShipEstablishment"]?.ToString() ?? "";

                            // Load Sub Stations based on Ship/Establishment
                            LoadSubStations();
                            if (ddlSubStation.Items.FindByValue(dr["SubStation"]?.ToString()) != null)
                                ddlSubStation.SelectedValue = dr["SubStation"]?.ToString() ?? "";

                            // Load Personal Details - Updated with Religion and Race
                            txtDOB.Text = dr["DOB"] != DBNull.Value ? Convert.ToDateTime(dr["DOB"]).ToString("yyyy-MM-dd") : "";

                            if (ddlGender.Items.FindByValue(dr["Gender"]?.ToString()) != null)
                                ddlGender.SelectedValue = dr["Gender"]?.ToString() ?? "";

                            // Load Religion
                            string religionValue = dr["Religion"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(religionValue) && ddlReligion.Items.FindByValue(religionValue) != null)
                                ddlReligion.SelectedValue = religionValue;

                            // Load Race (if column exists)
                            string raceValue = dr["Race"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(raceValue) && ddlRace.Items.FindByValue(raceValue) != null)
                                ddlRace.SelectedValue = raceValue;

                            txtNIC.Text = dr["NIC"]?.ToString() ?? "";
                            txtHeight.Text = dr["Height"]?.ToString() ?? "";

                            if (ddlBloodGroup.Items.FindByValue(dr["BloodGroup"]?.ToString()) != null)
                                ddlBloodGroup.SelectedValue = dr["BloodGroup"]?.ToString() ?? "";

                            txtPermAddress.Text = dr["PermAddress"]?.ToString() ?? "";
                            txtPresAddress.Text = dr["PresAddress"]?.ToString() ?? "";

                            // Load Location Details
                            if (ddlProvince.Items.FindByValue(dr["Province"]?.ToString()) != null)
                                ddlProvince.SelectedValue = dr["Province"]?.ToString() ?? "";

                            LoadDistricts();
                            if (ddlDistrict.Items.FindByValue(dr["District"]?.ToString()) != null)
                                ddlDistrict.SelectedValue = dr["District"]?.ToString() ?? "";

                            txtElectorate.Text = dr["Electorate"]?.ToString() ?? "";
                            txtGADivision.Text = dr["GADivision"]?.ToString() ?? "";
                            txtGSDivision.Text = dr["GSDivision"]?.ToString() ?? "";
                            txtPoliceStation.Text = dr["PoliceStation"]?.ToString() ?? "";
                            txtMobile.Text = dr["Mobile"]?.ToString() ?? "";
                            txtPermPhone.Text = dr["PermPhone"]?.ToString() ?? "";

                            // Load COVID Details
                            txtVaccineType.Text = dr["VaccineType"]?.ToString() ?? "";
                            txtFirstDose.Text = dr["FirstDose"] != DBNull.Value ? Convert.ToDateTime(dr["FirstDose"]).ToString("yyyy-MM-dd") : "";
                            txtSecondDose.Text = dr["SecondDose"] != DBNull.Value ? Convert.ToDateTime(dr["SecondDose"]).ToString("yyyy-MM-dd") : "";
                            txtBooster1.Text = dr["Booster1"] != DBNull.Value ? Convert.ToDateTime(dr["Booster1"]).ToString("yyyy-MM-dd") : "";
                            txtBooster2.Text = dr["Booster2"] != DBNull.Value ? Convert.ToDateTime(dr["Booster2"]).ToString("yyyy-MM-dd") : "";

                            if (ddlCovidPositive.Items.FindByValue(Convert.ToBoolean(dr["CovidPositive"]) ? "Yes" : "No") != null)
                                ddlCovidPositive.SelectedValue = Convert.ToBoolean(dr["CovidPositive"]) ? "Yes" : "No";

                            // Load NOK Details
                            if (ddlMaritalStatus.Items.FindByValue(dr["MaritalStatus"]?.ToString()) != null)
                                ddlMaritalStatus.SelectedValue = dr["MaritalStatus"]?.ToString() ?? "";

                            txtMarriageDate.Text = dr["MarriageDate"] != DBNull.Value ? Convert.ToDateTime(dr["MarriageDate"]).ToString("yyyy-MM-dd") : "";
                            txtNOKName.Text = dr["NOKName"]?.ToString() ?? "";
                            txtNOKRelationship.Text = dr["NOKRelationship"]?.ToString() ?? "";
                            txtNOKAddress.Text = dr["NOKAddress"]?.ToString() ?? "";

                            // Load existing recommendations if any
                            txtRecommendations.Text = dr["Recommendations"]?.ToString() ?? "";

                            ShowMessage($"Record loaded successfully for review. Record ID: {recordId}", "success");
                        }
                        else
                        {
                            ShowMessage($"Record with ID {recordId} not found in database.", "danger");
                        }
                        dr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading record: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine($"LoadRecordForReview Error: {ex.Message}");
            }
        }

        private void LoadRankRateByPersonType(string personType)
        {
            ddlRankRate.Items.Clear();
            ddlRankRate.Items.Add(new ListItem("-- Select Rank/Rate --", ""));

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    if (personType == "Officer")
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT Rank_NAME FROM ORank ORDER BY Rank_NAME", con))
                        using (SqlDataReader dr = cmd.ExecuteReader())
                            while (dr.Read())
                                ddlRankRate.Items.Add(new ListItem(dr["Rank_NAME"].ToString()));
                    }
                    else if (personType == "Sailor")
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT Rate_NAME FROM SRate ORDER BY Rate_NAME", con))
                        using (SqlDataReader dr = cmd.ExecuteReader())
                            while (dr.Read())
                                ddlRankRate.Items.Add(new ListItem(dr["Rate_NAME"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading Rank/Rate: " + ex.Message);
                if (personType == "Officer")
                {
                    ddlRankRate.Items.Add(new ListItem("Captain"));
                    ddlRankRate.Items.Add(new ListItem("Commander"));
                }
                else if (personType == "Sailor")
                {
                    ddlRankRate.Items.Add(new ListItem("Chief Petty Officer"));
                    ddlRankRate.Items.Add(new ListItem("Petty Officer"));
                }
            }
        }

        private void LoadBranchByPersonType(string personType)
        {
            ddlBranch.Items.Clear();
            ddlBranch.Items.Add(new ListItem("-- Select Branch --", ""));

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = "SELECT DISTINCT BRANCH_NAMES FROM BRANCH";
                    if (!string.IsNullOrEmpty(personType) && personType != "Civil Staff")
                        query += " WHERE Person_Type_NAME = @PersonType";
                    query += " ORDER BY BRANCH_NAMES";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(personType) && personType != "Civil Staff")
                            cmd.Parameters.AddWithValue("@PersonType", personType);
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                ddlBranch.Items.Add(new ListItem(dr["BRANCH_NAMES"].ToString()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading Branch: " + ex.Message);
                ddlBranch.Items.Add(new ListItem("Administration"));
                ddlBranch.Items.Add(new ListItem("Operations"));
            }
        }

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (IsPublicVisitor) { Response.Redirect("~/UserLogin.aspx"); return; }
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "danger");
                return;
            }
            // No longer require recommendation text to be entered
            // The Recommendations column will be set to "Yes" automatically

            if (string.IsNullOrEmpty(ReviewRecordID))
            {
                // Try to get from hidden field
                if (!string.IsNullOrEmpty(hfRecordID.Value))
                {
                    ReviewRecordID = hfRecordID.Value;
                }
                else
                {
                    ShowMessage("Invalid record ID for review. Please refresh the page and try again.", "danger");
                    return;
                }
            }

            try
            {
                // First, update PersonnelDetails table - Always set Recommendations to "Yes"
                string updateError = "";
                bool personnelUpdated = UpdatePersonnelDetailsWithReview(out updateError);

                if (personnelUpdated)
                {
                    // Update INBOX table
                    string inboxError = "";
                    bool inboxUpdated = UpdateInboxStatus(ReviewRecordID, "Authorized", out inboxError);

                    if (inboxUpdated)
                    {
                        // Clear the form
                        ClearForm();

                        // Display success message and redirect
                        string script = @"
                            alert('Record authorized successfully!');
                            window.location.href = 'Inbox.aspx';";

                        ClientScript.RegisterStartupScript(this.GetType(), "Redirect", script, true);
                    }
                    else
                    {
                        ShowMessage("Review submitted but inbox status update failed: " + inboxError, "warning");
                    }
                }
                else
                {
                    ShowMessage("Failed to update personnel details: " + updateError, "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error submitting review: " + ex.Message, "danger");
            }
        }

        private bool UpdatePersonnelDetailsWithReview(out string errorMessage)
        {
            errorMessage = "";

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();

                    // First check if record exists
                    string checkQuery = "SELECT COUNT(*) FROM PersonnelDetails WHERE Record_ID = @RecordID";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@RecordID", ReviewRecordID);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            errorMessage = $"Record with ID {ReviewRecordID} not found in database.";
                            return false;
                        }
                    }

                    string query = @"
                        UPDATE PersonnelDetails 
                        SET PersonType = @PersonType,
                            OfficialNo = @OfficialNo,
                            SurnameInitials = @SurnameInitials,
                            FullName = @FullName,
                            RankRate = @RankRate,
                            ForceType = @ForceType,
                            Intake = @Intake,
                            Branch = @Branch,
                            Specialization = @Specialization,
                            DateEnlistment = @DateEnlistment,
                            DateJoiningSLCG = @DateJoiningSLCG,
                            ShipEstablishment = @ShipEstablishment,
                            SubStation = @SubStation,
                            DOB = @DOB,
                            Gender = @Gender,
                            Religion = @Religion,
                            Race = @Race,
                            NIC = @NIC,
                            Height = @Height,
                            BloodGroup = @BloodGroup,
                            PermAddress = @PermAddress,
                            PresAddress = @PresAddress,
                            Province = @Province,
                            District = @District,
                            Electorate = @Electorate,
                            GADivision = @GADivision,
                            GSDivision = @GSDivision,
                            PoliceStation = @PoliceStation,
                            Mobile = @Mobile,
                            PermPhone = @PermPhone,
                            VaccineType = @VaccineType,
                            FirstDose = @FirstDose,
                            SecondDose = @SecondDose,
                            Booster1 = @Booster1,
                            Booster2 = @Booster2,
                            CovidPositive = @CovidPositive,
                            MaritalStatus = @MaritalStatus,
                            MarriageDate = @MarriageDate,
                            NOKName = @NOKName,
                            NOKRelationship = @NOKRelationship,
                            NOKAddress = @NOKAddress,
                            Recommendations = 'Yes',
                            ReviewDate = GETDATE()
                        WHERE Record_ID = @RecordID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Add all parameters
                        cmd.Parameters.AddWithValue("@PersonType", ddlPersonType.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@OfficialNo", txtOfficialNo.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@SurnameInitials", txtSurnameInitials.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@RankRate", ddlRankRate.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@ForceType", ddlForce.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Intake", txtIntake.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Branch", ddlBranch.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Specialization", txtSpecialization.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@DateEnlistment", ToDbDate(txtDateEnlistment.Text));
                        cmd.Parameters.AddWithValue("@DateJoiningSLCG", ToDbDate(txtDateJoining.Text));
                        cmd.Parameters.AddWithValue("@ShipEstablishment", ddlShipEstablishment.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@SubStation", ddlSubStation.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@DOB", ToDbDate(txtDOB.Text));
                        cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Religion", ddlReligion.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Race", ddlRace.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@NIC", txtNIC.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Height", txtHeight.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@BloodGroup", ddlBloodGroup.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@PermAddress", txtPermAddress.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PresAddress", txtPresAddress.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Province", ddlProvince.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@District", ddlDistrict.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Electorate", txtElectorate.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@GADivision", txtGADivision.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@GSDivision", txtGSDivision.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PoliceStation", txtPoliceStation.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PermPhone", txtPermPhone.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@VaccineType", txtVaccineType.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@FirstDose", ToDbDate(txtFirstDose.Text));
                        cmd.Parameters.AddWithValue("@SecondDose", ToDbDate(txtSecondDose.Text));
                        cmd.Parameters.AddWithValue("@Booster1", ToDbDate(txtBooster1.Text));
                        cmd.Parameters.AddWithValue("@Booster2", ToDbDate(txtBooster2.Text));
                        cmd.Parameters.AddWithValue("@CovidPositive", ddlCovidPositive.SelectedValue == "Yes");
                        cmd.Parameters.AddWithValue("@MaritalStatus", ddlMaritalStatus.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@MarriageDate", ToDbDate(txtMarriageDate.Text));
                        cmd.Parameters.AddWithValue("@NOKName", txtNOKName.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@NOKRelationship", txtNOKRelationship.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@NOKAddress", txtNOKAddress.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@RecordID", ReviewRecordID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            errorMessage = "No rows were updated. Record may not exist or no changes were made.";
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                errorMessage = "Database error: " + sqlEx.Message;
                System.Diagnostics.Debug.WriteLine($"SQL Error: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "General error: " + ex.Message;
                System.Diagnostics.Debug.WriteLine($"General Error: {ex.Message}");
                return false;
            }
        }

        private bool UpdateInboxStatus(string recordId, string status, out string errorMessage)
        {
            errorMessage = "";

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();

                    string query = @"
                        UPDATE INBOX 
                        SET MSG_Status = @Status 
                        WHERE MSG_RefID = @RefID AND MSG_Type = @MsgType";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@RefID", recordId);
                        cmd.Parameters.AddWithValue("@MsgType", MSG_TYPE);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            errorMessage = "INBOX record not found for RefID: " + recordId;
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private void LoadSelectedOfficerFromSession()
        {
            if (Session[SESSION_OFFICER_SELECTED] != null && (bool)Session[SESSION_OFFICER_SELECTED] == true)
            {
                pnlSelectedReviewer.Visible = true;
                pnlNoReviewer.Visible = false;
                hfReviewerSelected.Value = "true";

                lblReviewerName.Text = Session[SESSION_OFFICER_NAME]?.ToString() ?? "";
                lblReviewerOfficialNo.Text = Session[SESSION_OFFICER_OFFICIAL_NO]?.ToString() ?? "";
                lblReviewerNIC.Text = Session[SESSION_OFFICER_NIC]?.ToString() ?? "";
                lblReviewerRank.Text = Session[SESSION_OFFICER_RANK]?.ToString() ?? "";
                hfReviewerID.Value = Session[SESSION_OFFICER_ID]?.ToString() ?? "";
                hfReviewerNIC.Value = Session[SESSION_OFFICER_NIC]?.ToString() ?? "";
            }
            else
            {
                pnlSelectedReviewer.Visible = false;
                pnlNoReviewer.Visible = true;
                hfReviewerSelected.Value = "false";
            }
        }

        private void LoadDropDowns()
        {
            LoadForce();
            LoadGender();
            LoadBloodGroup();
            LoadMaritalStatus();
            LoadShipEstablishments();
            LoadProvinces();
        }

        private void LoadForce()
        {
            ddlForce.Items.Clear();
            ddlForce.Items.Add(new ListItem("-- Select Force --", ""));

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT SERVICE_NAMES FROM SERVICE_TYPE ORDER BY SERVICE_NAMES", con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                ddlForce.Items.Add(new ListItem(dr["SERVICE_NAMES"].ToString()));
                        }
                    }
                }
            }
            catch
            {
                ddlForce.Items.Add(new ListItem("RNF"));
                ddlForce.Items.Add(new ListItem("VNF"));
            }
        }

        private void LoadGender()
        {
            ddlGender.Items.Clear();
            ddlGender.Items.Add(new ListItem("-- Select --", ""));
            ddlGender.Items.Add(new ListItem("Male", "Male"));
            ddlGender.Items.Add(new ListItem("Female", "Female"));
        }

        private void LoadBloodGroup()
        {
            ddlBloodGroup.Items.Clear();
            ddlBloodGroup.Items.Add(new ListItem("--", ""));
            ddlBloodGroup.Items.Add(new ListItem("A+", "A+"));
            ddlBloodGroup.Items.Add(new ListItem("A-", "A-"));
            ddlBloodGroup.Items.Add(new ListItem("B+", "B+"));
            ddlBloodGroup.Items.Add(new ListItem("B-", "B-"));
            ddlBloodGroup.Items.Add(new ListItem("O+", "O+"));
            ddlBloodGroup.Items.Add(new ListItem("O-", "O-"));
            ddlBloodGroup.Items.Add(new ListItem("AB+", "AB+"));
            ddlBloodGroup.Items.Add(new ListItem("AB-", "AB-"));
        }

        private void LoadMaritalStatus()
        {
            ddlMaritalStatus.Items.Clear();
            ddlMaritalStatus.Items.Add(new ListItem("-- Select --", ""));
            ddlMaritalStatus.Items.Add(new ListItem("Single", "Single"));
            ddlMaritalStatus.Items.Add(new ListItem("Married", "Married"));
            ddlMaritalStatus.Items.Add(new ListItem("Divorced", "Divorced"));
            ddlMaritalStatus.Items.Add(new ListItem("Widowed", "Widowed"));
        }

        private void LoadShipEstablishments()
        {
            ddlShipEstablishment.Items.Clear();
            ddlShipEstablishment.Items.Add(new ListItem("-- Select Ship/Establishment --", ""));

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT Base_NAME FROM Base_Station WHERE Base_NAME IS NOT NULL AND Base_NAME != '' ORDER BY Base_NAME", con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                ddlShipEstablishment.Items.Add(new ListItem(dr["Base_NAME"].ToString()));
                        }
                    }
                }
            }
            catch
            {
                ddlShipEstablishment.Items.Add(new ListItem("SLNS Samudura"));
                ddlShipEstablishment.Items.Add(new ListItem("SLNS Sagara"));
            }
        }

        protected void ddlShipEstablishment_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubStations();
        }

        private void LoadSubStations()
        {
            string selectedBase = ddlShipEstablishment.SelectedValue;
            ddlSubStation.Items.Clear();
            ddlSubStation.Items.Add(new ListItem("-- Select Sub Station --", ""));

            if (string.IsNullOrEmpty(selectedBase)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT Station_NAME FROM Base_Station WHERE Base_NAME = @BaseName AND Station_NAME IS NOT NULL AND Station_NAME != '' ORDER BY Station_NAME", con))
                    {
                        cmd.Parameters.AddWithValue("@BaseName", selectedBase);
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                ddlSubStation.Items.Add(new ListItem(dr["Station_NAME"].ToString()));
                        }
                    }
                }
            }
            catch
            {
                ddlSubStation.Items.Add(new ListItem("Colombo Harbour"));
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
                    using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT Privince_NAME FROM Districts WHERE Privince_NAME IS NOT NULL AND Privince_NAME != '' ORDER BY Privince_NAME", con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                ddlProvince.Items.Add(new ListItem(dr["Privince_NAME"].ToString()));
                        }
                    }
                }
            }
            catch
            {
                ddlProvince.Items.Add(new ListItem("Western"));
                ddlProvince.Items.Add(new ListItem("Central"));
            }
        }

        protected void ddlProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDistricts();
        }

        private void LoadDistricts()
        {
            string selectedProvince = ddlProvince.SelectedValue;
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add(new ListItem("-- Select District --", ""));

            if (string.IsNullOrEmpty(selectedProvince)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT Districts_NAME FROM Districts WHERE Privince_NAME = @ProvinceName AND Districts_NAME IS NOT NULL AND Districts_NAME != '' ORDER BY Districts_NAME", con))
                    {
                        cmd.Parameters.AddWithValue("@ProvinceName", selectedProvince);
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                ddlDistrict.Items.Add(new ListItem(dr["Districts_NAME"].ToString()));
                        }
                    }
                }
            }
            catch
            {
                ddlDistrict.Items.Add(new ListItem("Colombo"));
            }
        }

        protected void ddlPersonType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string personType = ddlPersonType.SelectedValue;
            LoadRankRateByPersonType(personType);
            LoadBranchByPersonType(personType);
        }

        protected void btnSearchReviewer_Click(object sender, EventArgs e)
        {
            string searchType = ddlReviewerSearchType.SelectedValue;
            string searchValue = txtReviewerSearch.Text.Trim();
            if (IsPublicVisitor && (searchType != "OFFICIAL_NO_Navy" || searchValue.Length > 30))
            { ShowMessage("Enter a valid official number.", "warning"); return; }

            if (string.IsNullOrEmpty(searchValue))
            {
                ShowMessage("Please enter a search value.", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string query = "";
                    if (searchType == "OFFICIAL_NO_Navy")
                        query = "SELECT TOP 1 OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE FROM SLCG_Person WHERE OFFICIAL_NO_Navy = @SearchValue";
                    else if (searchType == "NATIONAL_ID")
                        query = "SELECT TOP 1 OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE FROM SLCG_Person WHERE NATIONAL_ID = @SearchValue";
                    else
                        query = "SELECT TOP 1 OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE FROM SLCG_Person WHERE OCGN_SLCG_number = @SearchValue";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SearchValue", searchValue);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            string officerNIC = dr["NATIONAL_ID"].ToString();
                            string officerOfficialNo = dr["OFFICIAL_NO_Navy"].ToString();
                            string officerName = dr["FULL_NAME"].ToString();
                            string officerRank = dr["RANK_RATE"].ToString();

                            Session[SESSION_OFFICER_NIC] = officerNIC;
                            Session[SESSION_OFFICER_ID] = officerOfficialNo;
                            Session[SESSION_OFFICER_NAME] = officerName;
                            Session[SESSION_OFFICER_OFFICIAL_NO] = officerOfficialNo;
                            Session[SESSION_OFFICER_RANK] = officerRank;
                            Session[SESSION_OFFICER_SELECTED] = true;

                            pnlSelectedReviewer.Visible = true;
                            pnlNoReviewer.Visible = false;
                            hfReviewerSelected.Value = "true";
                            hfReviewerID.Value = officerOfficialNo;
                            hfReviewerNIC.Value = officerNIC;

                            lblReviewerName.Text = officerName;
                            lblReviewerOfficialNo.Text = officerOfficialNo;
                            lblReviewerNIC.Text = officerNIC;
                            lblReviewerRank.Text = officerRank;

                            txtReviewerSearch.Text = "";

                            if (IsPublicVisitor)
                            {
                                HidePublicOfficerDetails();
                                ShowMessage("Certified officer selected successfully.", "success");
                            }
                            else ShowMessage($"Officer {officerName} (NIC: {officerNIC}) selected successfully.", "success");
                        }
                        else
                        {
                            ShowMessage("No officer found with the provided search criteria.", "warning");
                        }
                        dr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Officer search failed: " + ex);
                ShowMessage(IsPublicVisitor ? "Officer search is unavailable. Please try again later." : "Error: " + ex.Message, "danger");
            }
        }

        private void HidePublicOfficerDetails()
        {
            lblReviewerName.Text = pnlSelectedReviewer.Visible ? "Selected" : "";
            lblReviewerOfficialNo.Text = "";
            lblReviewerNIC.Text = "";
            lblReviewerRank.Text = "";
            hfReviewerID.Value = "";
            hfReviewerNIC.Value = "";
        }

        protected void btnClearReviewer_Click(object sender, EventArgs e)
        {
            Session.Remove(SESSION_OFFICER_NIC);
            Session.Remove(SESSION_OFFICER_ID);
            Session.Remove(SESSION_OFFICER_NAME);
            Session.Remove(SESSION_OFFICER_OFFICIAL_NO);
            Session.Remove(SESSION_OFFICER_RANK);
            Session[SESSION_OFFICER_SELECTED] = false;

            pnlSelectedReviewer.Visible = false;
            pnlNoReviewer.Visible = true;
            hfReviewerSelected.Value = "false";
            hfReviewerID.Value = "";
            hfReviewerNIC.Value = "";
            txtReviewerSearch.Text = "";

            ShowMessage("Officer selection cleared.", "info");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (IsPublicVisitor) return;
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "danger");
                return;
            }

            if (Session[SESSION_OFFICER_SELECTED] == null || (bool)Session[SESSION_OFFICER_SELECTED] != true)
            {
                ShowMessage("Please search and select a certified officer first.", "warning");
                return;
            }

            string recordId = InsertIntoDatabase(isDraft: true);
            if (!string.IsNullOrEmpty(recordId))
            {
                ShowMessage($"Draft saved successfully! Record ID: {recordId}", "success");
            }
            else
            {
                ShowMessage("Failed to save draft. Please check all fields.", "danger");
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (IsPublicVisitor && !ValidatePublicFields())
            { ShowMessage("Please check the NIC, dates and required details.", "warning"); return; }
            if (IsPublicVisitor) txtNIC.Text = txtNIC.Text.Trim().ToUpperInvariant();
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "danger");
                return;
            }

            if (Session[SESSION_OFFICER_SELECTED] == null || (bool)Session[SESSION_OFFICER_SELECTED] != true)
            {
                ShowMessage("Please search and select a certified officer first.", "warning");
                return;
            }

            if (ValidateRequiredFields())
            {
                string recordId = InsertIntoDatabase(isDraft: false);
                if (!string.IsNullOrEmpty(recordId))
                {
                    bool inboxInserted = InsertIntoInbox(recordId);
                    if (inboxInserted)
                    {
                        ShowMessage($"Data successfully saved! Record ID: {recordId}", "success");
                        ClearForm();
                    }
                    else
                    {
                        ShowMessage("Record saved but inbox entry failed.", "warning");
                    }
                }
                else
                {
                    ShowMessage("Failed to save record. Please check all fields.", "danger");
                }
            }
            else
            {
                ShowMessage("Please fill all required fields (marked with *).", "danger");
            }
        }

        private string InsertIntoDatabase(bool isDraft)
        {
            // Generate unique ID using DateTime
            string recordId = GenerateRecordId();
            string certifiedOfficerNIC = Session[SESSION_OFFICER_NIC]?.ToString() ?? "";

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"
                        INSERT INTO PersonnelDetails (
                            Record_ID, PersonType, OfficialNo, SurnameInitials, FullName, 
                            RankRate, ForceType, Intake, Branch, Specialization,
                            DateEnlistment, DateJoiningSLCG, ShipEstablishment, SubStation, 
                            DOB, Gender, Religion, Race, NIC, Height, BloodGroup,
                            PermAddress, PresAddress, Province, District, Electorate,
                            GADivision, GSDivision, PoliceStation, Mobile, PermPhone,
                            VaccineType, FirstDose, SecondDose, Booster1, Booster2,
                            CovidPositive, MaritalStatus, MarriageDate, NOKName, NOKRelationship,
                            NOKAddress, SubmissionDate, IsDraft, CertifiedOfficerID
                        ) VALUES (
                            @Record_ID, @PersonType, @OfficialNo, @SurnameInitials, @FullName,
                            @RankRate, @ForceType, @Intake, @Branch, @Specialization,
                            @DateEnlistment, @DateJoiningSLCG, @ShipEstablishment, @SubStation,
                            @DOB, @Gender, @Religion, @Race, @NIC, @Height, @BloodGroup,
                            @PermAddress, @PresAddress, @Province, @District, @Electorate,
                            @GADivision, @GSDivision, @PoliceStation, @Mobile, @PermPhone,
                            @VaccineType, @FirstDose, @SecondDose, @Booster1, @Booster2,
                            @CovidPositive, @MaritalStatus, @MarriageDate, @NOKName, @NOKRelationship,
                            @NOKAddress, GETDATE(), @IsDraft, @CertifiedOfficerID
                        );";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Record_ID", recordId);
                        cmd.Parameters.AddWithValue("@PersonType", ddlPersonType.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@OfficialNo", txtOfficialNo.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@SurnameInitials", txtSurnameInitials.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@RankRate", ddlRankRate.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@ForceType", ddlForce.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Intake", txtIntake.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Branch", ddlBranch.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Specialization", txtSpecialization.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@DateEnlistment", ToDbDate(txtDateEnlistment.Text));
                        cmd.Parameters.AddWithValue("@DateJoiningSLCG", ToDbDate(txtDateJoining.Text));
                        cmd.Parameters.AddWithValue("@ShipEstablishment", ddlShipEstablishment.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@SubStation", ddlSubStation.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@DOB", ToDbDate(txtDOB.Text));
                        cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Religion", ddlReligion.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Race", ddlRace.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@NIC", txtNIC.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Height", txtHeight.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@BloodGroup", ddlBloodGroup.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@PermAddress", txtPermAddress.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PresAddress", txtPresAddress.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Province", ddlProvince.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@District", ddlDistrict.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@Electorate", txtElectorate.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@GADivision", txtGADivision.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@GSDivision", txtGSDivision.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PoliceStation", txtPoliceStation.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PermPhone", txtPermPhone.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@VaccineType", txtVaccineType.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@FirstDose", ToDbDate(txtFirstDose.Text));
                        cmd.Parameters.AddWithValue("@SecondDose", ToDbDate(txtSecondDose.Text));
                        cmd.Parameters.AddWithValue("@Booster1", ToDbDate(txtBooster1.Text));
                        cmd.Parameters.AddWithValue("@Booster2", ToDbDate(txtBooster2.Text));
                        cmd.Parameters.AddWithValue("@CovidPositive", ddlCovidPositive.SelectedValue == "Yes");
                        cmd.Parameters.AddWithValue("@MaritalStatus", ddlMaritalStatus.SelectedValue ?? "");
                        cmd.Parameters.AddWithValue("@MarriageDate", ToDbDate(txtMarriageDate.Text));
                        cmd.Parameters.AddWithValue("@NOKName", txtNOKName.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@NOKRelationship", txtNOKRelationship.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@NOKAddress", txtNOKAddress.Text.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@IsDraft", isDraft);
                        cmd.Parameters.AddWithValue("@CertifiedOfficerID", certifiedOfficerNIC);

                        con.Open();
                        int rowsAffected;
                        using (var transaction = con.BeginTransaction(IsolationLevel.Serializable))
                        {
                            cmd.Transaction = transaction;
                            if (IsPublicVisitor)
                            {
                                using (var duplicate = new SqlCommand("SELECT COUNT(1) FROM PersonnelDetails WITH (UPDLOCK,HOLDLOCK) WHERE NIC=@nic AND IsDraft=0", con, transaction))
                                {
                                    duplicate.Parameters.Add("@nic", SqlDbType.NVarChar, 20).Value = txtNIC.Text.Trim();
                                    if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0) return "";
                                }
                            }
                            rowsAffected = cmd.ExecuteNonQuery();
                            transaction.Commit();
                        }

                        if (rowsAffected > 0)
                        {
                            return recordId;
                        }
                        else
                        {
                            return "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Personnel request insertion failed: " + ex);
                if (!IsPublicVisitor) ShowMessage("Database Error: " + ex.Message, "danger");
                return "";
            }
        }

        private bool InsertIntoInbox(string recordId)
        {
            string certifiedOfficerNIC = Session[SESSION_OFFICER_NIC]?.ToString() ?? "";

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"
                        INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status)
                        VALUES (@MSG_RefID, @MSG_Type, @Certified_officer_ID, @MSG_Status)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", recordId);
                        cmd.Parameters.AddWithValue("@MSG_Type", MSG_TYPE);
                        cmd.Parameters.AddWithValue("@Certified_officer_ID", certifiedOfficerNIC);
                        cmd.Parameters.AddWithValue("@MSG_Status", "pending");
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Personnel inbox insertion failed: " + ex);
                if (!IsPublicVisitor) ShowMessage("Inbox Error: " + ex.Message, "danger");
                return false;
            }
        }

        protected void ddlMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMarriageDate.Enabled = (ddlMaritalStatus.SelectedValue == "Married");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            ddlPersonType.SelectedIndex = 0;
            txtOfficialNo.Text = "";
            txtSurnameInitials.Text = "";
            txtFullName.Text = "";
            ddlRankRate.SelectedIndex = 0;
            ddlForce.SelectedIndex = 0;
            txtIntake.Text = "";
            ddlBranch.SelectedIndex = 0;
            txtSpecialization.Text = "";
            txtDateEnlistment.Text = "";
            txtDateJoining.Text = "";
            ddlShipEstablishment.SelectedIndex = 0;
            ddlSubStation.Items.Clear();
            ddlSubStation.Items.Add(new ListItem("-- Select Sub Station --", ""));
            txtDOB.Text = "";
            ddlGender.SelectedIndex = 0;
            ddlReligion.SelectedIndex = 0;
            ddlRace.SelectedIndex = 0;
            txtNIC.Text = "";
            txtHeight.Text = "";
            ddlBloodGroup.SelectedIndex = 0;
            txtPermAddress.Text = "";
            txtPresAddress.Text = "";
            ddlProvince.SelectedIndex = 0;
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add(new ListItem("-- Select District --", ""));
            txtElectorate.Text = "";
            txtGADivision.Text = "";
            txtGSDivision.Text = "";
            txtPoliceStation.Text = "";
            txtMobile.Text = "";
            txtPermPhone.Text = "";
            txtVaccineType.Text = "";
            txtFirstDose.Text = "";
            txtSecondDose.Text = "";
            txtBooster1.Text = "";
            txtBooster2.Text = "";
            ddlCovidPositive.SelectedIndex = 0;
            ddlMaritalStatus.SelectedIndex = 0;
            txtMarriageDate.Text = "";
            txtNOKName.Text = "";
            txtNOKRelationship.Text = "";
            txtNOKAddress.Text = "";
            txtRecommendations.Text = "";
        }

        private bool ValidateRequiredFields()
        {
            return !string.IsNullOrWhiteSpace(txtOfficialNo.Text) &&
                   !string.IsNullOrWhiteSpace(txtSurnameInitials.Text) &&
                   !string.IsNullOrWhiteSpace(txtFullName.Text) &&
                   ddlRankRate.SelectedIndex > 0 &&
                   !string.IsNullOrWhiteSpace(txtDateEnlistment.Text) &&
                   !string.IsNullOrWhiteSpace(txtDateJoining.Text) &&
                   !string.IsNullOrWhiteSpace(txtDOB.Text) &&
                   ddlGender.SelectedIndex > 0 &&
                   !string.IsNullOrWhiteSpace(txtNIC.Text) &&
                   ddlMaritalStatus.SelectedIndex > 0 &&
                   !string.IsNullOrWhiteSpace(txtNOKName.Text) &&
                   !string.IsNullOrWhiteSpace(txtNOKRelationship.Text);
        }

        private bool ValidatePublicFields()
        {
            string id = txtNIC.Text.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(id, @"^(?:[0-9]{9}[VX]|[0-9]{12})$")) return false;
            if (txtFullName.Text.Trim().Length > 200 || txtOfficialNo.Text.Trim().Length > 50 ||
                txtSurnameInitials.Text.Trim().Length > 100 || txtNOKName.Text.Trim().Length > 200 ||
                txtNOKRelationship.Text.Trim().Length > 50) return false;
            foreach (string date in new[] { txtDateEnlistment.Text, txtDateJoining.Text, txtDOB.Text })
                if (!DateTime.TryParse(date, out _)) return false;
            return true;
        }

        private object ToDbDate(string dateStr)
        {
            return DateTime.TryParse(dateStr, out DateTime dt) ? (object)dt : DBNull.Value;
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}
