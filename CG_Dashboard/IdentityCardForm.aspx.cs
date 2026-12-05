using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class IdentityCardForm : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strconHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            string currentUserNIC = GetCurrentUserNIC();
            hdnCurrentUserNIC.Value = currentUserNIC;

            if (!IsPostBack)
            {
                // Set both dates to system date (read-only)
                txtDivisionalDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtCODate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                if (Request.QueryString["Ref"] != null)
                {
                    string msgRefID = Request.QueryString["Ref"].ToString();
                    string inboxRecordID = Request.QueryString["RecordID"]?.ToString();

                    hdnMSG_RefID.Value = msgRefID;
                    hdnInboxRecordID.Value = inboxRecordID;

                    LoadIdentityCardData(msgRefID);
                }
                else
                {
                    GenerateReference();
                    hdnCurrentStage.Value = "Divisional Officer";
                    SetSectionVisibility();
                }

                hdnModalOpen.Value = "false";
            }
            else
            {
                if (hdnModalOpen.Value == "true")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "OpenModal", "openCOModal();", true);
                }
            }
        }

        private void GenerateReference()
        {
            string refID = "IC-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            hdnMSG_RefID.Value = refID;
            hdnFormID.Value = "0";
        }

        private string GetCurrentUserNIC()
        {
            string nic = Session["NIC_Number"]?.ToString();

            if (!string.IsNullOrEmpty(nic))
            {
                return nic.Trim();
            }

            string[] possibleKeys = { "NIC", "NIC_No", "UserNIC", "NationalID", "National_ID", "UserID" };
            foreach (string key in possibleKeys)
            {
                if (Session[key] != null)
                {
                    string value = Session[key].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        return value.Trim();
                    }
                }
            }

            if (Request.Cookies["UserNIC"] != null)
            {
                string cookieNIC = Request.Cookies["UserNIC"].Value;
                if (!string.IsNullOrEmpty(cookieNIC))
                {
                    return cookieNIC.Trim();
                }
            }

            return "";
        }

        // ===== LOAD IDENTITY CARD DATA =====
        private void LoadIdentityCardData(string msgRefID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"SELECT * FROM CG_IdentityCard WHERE MSG_RefID = @MSG_RefID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", msgRefID);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            hdnFormID.Value = dr["ID"].ToString();
                            hdnMSG_RefID.Value = dr["MSG_RefID"].ToString();
                            hdnCurrentStage.Value = dr["CurrentStage"].ToString();
                            hdnPersonNIC.Value = dr["NationalIdentityCardNo"]?.ToString();

                            if (dr["CommandingOfficerID"] != DBNull.Value)
                            {
                                hdnCOSelected.Value = dr["CommandingOfficerID"].ToString().Trim();
                            }
                            else
                            {
                                hdnCOSelected.Value = "";
                            }

                            // Load Section A data
                            txtSurname.Text = dr["Surname"]?.ToString();
                            txtOtherNames.Text = dr["OtherNames"]?.ToString();
                            txtRankRate.Text = dr["RankRate"]?.ToString();
                            txtOfficialNumber.Text = dr["OfficialNumber"]?.ToString();
                            txtHeight.Text = dr["Height"]?.ToString();

                            if (dr["ColorOfEyes"] != DBNull.Value)
                                ddlColorEyes.SelectedValue = dr["ColorOfEyes"].ToString();

                            if (dr["ColorOfHair"] != DBNull.Value)
                                ddlColorHair.SelectedValue = dr["ColorOfHair"].ToString();

                            if (dr["DateOfBirth"] != DBNull.Value)
                                txtDateOfBirth.Text = Convert.ToDateTime(dr["DateOfBirth"]).ToString("yyyy-MM-dd");

                            txtNavalID.Text = dr["NavalIdentityCardNo"]?.ToString();

                            if (dr["BloodGroup"] != DBNull.Value)
                                ddlBloodGroup.SelectedValue = dr["BloodGroup"].ToString();

                            txtIdentificationMark.Text = dr["IdentificationMark"]?.ToString();
                            txtNationalID.Text = dr["NationalIdentityCardNo"]?.ToString();
                            txtOldID.Text = dr["OldIdentityCardNo"]?.ToString();

                            if (dr["ReasonForApplying"] != DBNull.Value)
                            {
                                ddlReason.SelectedValue = dr["ReasonForApplying"].ToString();
                                CheckReasonForPayment(ddlReason.SelectedValue);
                            }

                            if (dr["RecommendationOnIssue"] != DBNull.Value)
                                ddlRecommendationIssue.SelectedValue = dr["RecommendationOnIssue"].ToString();

                            txtReasonPayment.Text = dr["ReasonForPayment"]?.ToString();
                            txtShipEstablishment.Text = dr["ShipEstablishment"]?.ToString();

                            // Set Divisional Date - always system date
                            txtDivisionalDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            // Set CO Date - always system date
                            txtCODate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                            if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
                            {
                                LoadPersonPhoto(hdnPersonNIC.Value);
                            }

                            if (!string.IsNullOrEmpty(hdnCOSelected.Value))
                            {
                                LoadCommandingOfficerDetails(hdnCOSelected.Value);
                                divSelectedCO.Style["display"] = "block";
                                divSelectedCOBox.Visible = true;
                            }
                            else
                            {
                                divSelectedCO.Style["display"] = "block";
                                divSelectedCOBox.Visible = false;
                            }

                            if (dr["CommandingOfficerStatus"] != DBNull.Value)
                            {
                                ddlCORecommendation.SelectedValue = dr["CommandingOfficerStatus"].ToString();
                            }

                            txtCOComments.Text = dr["CommandingOfficerRecommendation"]?.ToString();

                            SetStatusLabel(dr["CurrentStage"]?.ToString());
                            SetSectionVisibility();

                            LoadPersonProgress(hdnPersonNIC.Value);
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, "danger");
            }
        }

        // ===== LOAD PERSON PROGRESS =====
        private void LoadPersonProgress(string nationalID)
        {
            if (string.IsNullOrEmpty(nationalID))
            {
                divProgressTracker.Style["display"] = "none";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"SELECT TOP 1 ID, MSG_RefID, CurrentStage, CommandingOfficerID, 
                                   CommandingOfficerStatus, DirectorApproval,
                                   CreatedDate, DivisionalOfficerDate, CommandingOfficerDate, DirectorDate
                                   FROM CG_IdentityCard 
                                   WHERE NationalIdentityCardNo = @NationalID 
                                   ORDER BY ID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NationalID", nationalID);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            string currentStage = dr["CurrentStage"]?.ToString();
                            string msgRefID = dr["MSG_RefID"]?.ToString();
                            string commandingStatus = dr["CommandingOfficerStatus"]?.ToString();
                            string directorApproval = dr["DirectorApproval"]?.ToString();

                            divProgressTracker.Style["display"] = "block";
                            lblProgressRef.Text = "Ref: " + msgRefID;

                            ResetProgressSteps();
                            SetProgressStep(currentStage, commandingStatus, directorApproval);
                            SetProgressInfo(currentStage, commandingStatus, directorApproval);

                            if (!string.IsNullOrEmpty(msgRefID))
                            {
                                lnkViewExisting.NavigateUrl = "IdentityCardForm.aspx?Ref=" + msgRefID;
                                lnkViewExisting.Visible = true;
                            }
                        }
                        else
                        {
                            divProgressTracker.Style["display"] = "block";
                            lblProgressRef.Text = "";
                            ResetProgressSteps();
                            lblProgressInfo.Text = "No existing application found for this personnel.";
                            divProgressInfo.Attributes["class"] = "alert alert-info";
                            lnkViewExisting.Visible = false;
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading progress: " + ex.Message);
            }
        }

        private void ResetProgressSteps()
        {
            SetStepStatus(stepDraft, stepDraftStatus, "", "");
            SetStepStatus(stepDivisional, stepDivisionalStatus, "", "");
            SetStepStatus(stepCommanding, stepCommandingStatus, "", "");
            SetStepStatus(stepDirector, stepDirectorStatus, "", "");
            SetStepStatus(stepCompleted, stepCompletedStatus, "", "");
        }

        private void SetStepStatus(HtmlGenericControl step, HtmlGenericControl status, string cssClass, string text)
        {
            step.Attributes["class"] = "step";
            if (!string.IsNullOrEmpty(cssClass))
            {
                step.Attributes["class"] += " " + cssClass;
            }
            status.InnerHtml = text;
            status.Attributes["class"] = "step-status";
        }

        private void SetProgressStep(string stage, string commandingStatus, string directorApproval)
        {
            if (!string.IsNullOrEmpty(stage))
            {
                stepDraft.Attributes["class"] = "step completed";
                stepDraftStatus.InnerHtml = "Completed";
                stepDraftStatus.Attributes["class"] = "step-status completed";
            }

            switch (stage)
            {
                case "Divisional Officer":
                    stepDivisional.Attributes["class"] = "step active";
                    stepDivisionalStatus.InnerHtml = "In Progress";
                    stepDivisionalStatus.Attributes["class"] = "step-status in-progress";
                    break;

                case "Commanding Officer":
                    stepDivisional.Attributes["class"] = "step completed";
                    stepDivisionalStatus.InnerHtml = "Completed";
                    stepDivisionalStatus.Attributes["class"] = "step-status completed";

                    stepCommanding.Attributes["class"] = "step active";
                    stepCommandingStatus.InnerHtml = "In Progress";
                    stepCommandingStatus.Attributes["class"] = "step-status in-progress";
                    break;

                case "Director":
                    stepDivisional.Attributes["class"] = "step completed";
                    stepDivisionalStatus.InnerHtml = "Completed";
                    stepDivisionalStatus.Attributes["class"] = "step-status completed";

                    stepCommanding.Attributes["class"] = "step completed";
                    if (!string.IsNullOrEmpty(commandingStatus) && commandingStatus == "Recommended")
                    {
                        stepCommandingStatus.InnerHtml = "Recommended";
                        stepCommandingStatus.Attributes["class"] = "step-status completed";
                    }
                    else
                    {
                        stepCommandingStatus.InnerHtml = "Completed";
                        stepCommandingStatus.Attributes["class"] = "step-status completed";
                    }

                    stepDirector.Attributes["class"] = "step active";
                    stepDirectorStatus.InnerHtml = "In Progress";
                    stepDirectorStatus.Attributes["class"] = "step-status in-progress";
                    break;

                case "Approved":
                    stepDivisional.Attributes["class"] = "step completed";
                    stepDivisionalStatus.InnerHtml = "Completed";
                    stepDivisionalStatus.Attributes["class"] = "step-status completed";

                    stepCommanding.Attributes["class"] = "step completed";
                    stepCommandingStatus.InnerHtml = "Recommended";
                    stepCommandingStatus.Attributes["class"] = "step-status completed";

                    stepDirector.Attributes["class"] = "step completed";
                    stepDirectorStatus.InnerHtml = "Approved";
                    stepDirectorStatus.Attributes["class"] = "step-status completed";

                    stepCompleted.Attributes["class"] = "step completed";
                    stepCompletedStatus.InnerHtml = "Approved";
                    stepCompletedStatus.Attributes["class"] = "step-status completed";
                    break;

                case "Rejected":
                    stepDivisional.Attributes["class"] = "step completed";
                    stepDivisionalStatus.InnerHtml = "Completed";
                    stepDivisionalStatus.Attributes["class"] = "step-status completed";

                    stepCommanding.Attributes["class"] = "step rejected";
                    stepCommandingStatus.InnerHtml = "Rejected";
                    stepCommandingStatus.Attributes["class"] = "step-status rejected";

                    stepCompleted.Attributes["class"] = "step rejected";
                    stepCompletedStatus.InnerHtml = "Rejected";
                    stepCompletedStatus.Attributes["class"] = "step-status rejected";
                    break;

                default:
                    stepDraft.Attributes["class"] = "step active";
                    stepDraftStatus.InnerHtml = "In Progress";
                    stepDraftStatus.Attributes["class"] = "step-status in-progress";
                    break;
            }
        }

        private void SetProgressInfo(string stage, string commandingStatus, string directorApproval)
        {
            string infoText = "";
            string cssClass = "alert alert-info";

            switch (stage)
            {
                case "Divisional Officer":
                    infoText = "Application is currently with Divisional Officer for review and forwarding to Commanding Officer.";
                    cssClass = "alert alert-primary";
                    break;
                case "Commanding Officer":
                    infoText = "Application is currently with Commanding Officer for review and recommendation.";
                    cssClass = "alert alert-warning";
                    break;
                case "Director":
                    infoText = "Application is currently with Director for final approval.";
                    cssClass = "alert alert-info";
                    break;
                case "Approved":
                    infoText = "✓ Application has been APPROVED. Identity Card will be issued.";
                    cssClass = "alert alert-success";
                    break;
                case "Rejected":
                    infoText = "✗ Application has been REJECTED. Please contact your Commanding Officer for more details.";
                    cssClass = "alert alert-danger";
                    break;
                default:
                    infoText = "Application is in draft stage. Please complete the form and submit.";
                    cssClass = "alert alert-secondary";
                    break;
            }

            if (!string.IsNullOrEmpty(commandingStatus) && commandingStatus == "Rejected" && stage != "Rejected")
            {
                infoText = "✗ Commanding Officer has REJECTED this application. Please contact your Commanding Officer.";
                cssClass = "alert alert-danger";
            }

            lblProgressInfo.Text = infoText;
            divProgressInfo.Attributes["class"] = cssClass;
        }

        // ===== LOAD PERSON PHOTO =====
        private void LoadPersonPhoto(string nationalID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = "SELECT HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @NationalID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        con.Close();

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] imageData = (byte[])result;
                            if (imageData != null && imageData.Length > 0)
                            {
                                string base64String = Convert.ToBase64String(imageData);
                                imgPersonPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                                imgPersonPhoto.Visible = true;
                                divPhotoPlaceholder.Visible = false;
                                return;
                            }
                        }
                    }
                }
                imgPersonPhoto.Visible = false;
                divPhotoPlaceholder.Visible = true;
            }
            catch
            {
                imgPersonPhoto.Visible = false;
                divPhotoPlaceholder.Visible = true;
            }
        }

        // ===== LOAD COMMANDING OFFICER DETAILS =====
        private void LoadCommandingOfficerDetails(string officerID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = @"SELECT 
                                    OFFICIAL_NO_Navy, 
                                    NATIONAL_ID, 
                                    OCGN_SLCG_number, 
                                    FULL_NAME, 
                                    RANK_RATE, 
                                    Station, 
                                    SLCG_ID_TYPE, 
                                    HRMS_PHOTO
                                    FROM SLCG_Person 
                                    WHERE NATIONAL_ID = @OfficerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficerID", officerID.Trim());
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            string officerName = dr["FULL_NAME"]?.ToString();
                            string officialNo = dr["OFFICIAL_NO_Navy"]?.ToString();
                            string rankRate = dr["RANK_RATE"]?.ToString();
                            string station = dr["Station"]?.ToString();
                            string slcgID = dr["OCGN_SLCG_number"]?.ToString();
                            string slcgType = dr["SLCG_ID_TYPE"]?.ToString();

                            string displaySLCG = !string.IsNullOrEmpty(slcgType) ? slcgType + slcgID : slcgID;
                            lblSelectedCO.Text = officerName + " (" + officialNo + ")";
                            lblCODetails.Text = "Rank: " + rankRate + " | Station: " + station + " | SLCG ID: " + displaySLCG + " | National ID: " + officerID;

                            if (dr["HRMS_PHOTO"] != DBNull.Value && dr["HRMS_PHOTO"] != null)
                            {
                                byte[] photoData = (byte[])dr["HRMS_PHOTO"];
                                if (photoData != null && photoData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(photoData);
                                    imgCOPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                                    imgCOPhoto.Visible = true;
                                    divCOPhotoPlaceholder.Visible = false;
                                }
                                else
                                {
                                    imgCOPhoto.Visible = false;
                                    divCOPhotoPlaceholder.Visible = true;
                                }
                            }
                            else
                            {
                                imgCOPhoto.Visible = false;
                                divCOPhotoPlaceholder.Visible = true;
                            }

                            divSelectedCOBox.Visible = true;
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading CO details: " + ex.Message);
            }
        }

        // ===== LOAD COMMANDING OFFICER PHOTO =====
        private void LoadCommandingOfficerPhoto(string officerID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = "SELECT HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @OfficerID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficerID", officerID.Trim());
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        con.Close();

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] photoData = (byte[])result;
                            if (photoData != null && photoData.Length > 0)
                            {
                                string base64String = Convert.ToBase64String(photoData);
                                imgCOPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                                imgCOPhoto.Visible = true;
                                divCOPhotoPlaceholder.Visible = false;
                                return;
                            }
                        }
                    }
                }
                imgCOPhoto.Visible = false;
                divCOPhotoPlaceholder.Visible = true;
            }
            catch
            {
                imgCOPhoto.Visible = false;
                divCOPhotoPlaceholder.Visible = true;
            }
        }

        // ===== SET STATUS LABEL =====
        private void SetStatusLabel(string stage)
        {
            if (string.IsNullOrEmpty(stage))
            {
                lblStatus.Text = "DRAFT";
                lblStatus.Attributes["class"] = "status-badge status-draft";
                return;
            }

            switch (stage)
            {
                case "Divisional Officer":
                    lblStatus.Text = "WITH DIVISIONAL OFFICER";
                    lblStatus.Attributes["class"] = "status-badge status-divisional";
                    break;
                case "Commanding Officer":
                    lblStatus.Text = "WITH COMMANDING OFFICER";
                    lblStatus.Attributes["class"] = "status-badge status-commanding";
                    break;
                case "Director":
                    lblStatus.Text = "WITH DIRECTOR";
                    lblStatus.Attributes["class"] = "status-badge status-director";
                    break;
                case "Approved":
                    lblStatus.Text = "APPROVED";
                    lblStatus.Attributes["class"] = "status-badge status-approved";
                    break;
                case "Rejected":
                    lblStatus.Text = "REJECTED";
                    lblStatus.Attributes["class"] = "status-badge status-rejected";
                    break;
                default:
                    lblStatus.Text = stage.ToUpper();
                    lblStatus.Attributes["class"] = "status-badge";
                    break;
            }
        }

        // ===== SET SECTION VISIBILITY =====
        private void SetSectionVisibility()
        {
            string stage = hdnCurrentStage.Value;
            string currentUserNIC = hdnCurrentUserNIC.Value.Trim();
            string selectedCO = hdnCOSelected.Value.Trim();

            if (string.IsNullOrEmpty(currentUserNIC))
            {
                currentUserNIC = GetCurrentUserNIC();
                if (!string.IsNullOrEmpty(currentUserNIC))
                {
                    hdnCurrentUserNIC.Value = currentUserNIC;
                }
            }

            bool isEditable = !(stage == "Approved" || stage == "Rejected");

            sectionB.Visible = !string.IsNullOrEmpty(stage) &&
                                  (stage == "Commanding Officer" || stage == "Director" ||
                                   stage == "Approved" || stage == "Rejected");

            btnSaveDraft.Visible = isEditable && (stage == "Divisional Officer" || string.IsNullOrEmpty(stage));
            btnSelectCO.Visible = isEditable && (stage == "Divisional Officer" || string.IsNullOrEmpty(stage));
            btnSendToCO.Visible = isEditable && (stage == "Divisional Officer" || string.IsNullOrEmpty(stage));

            bool isAuthorizedCO = false;
            if (!string.IsNullOrEmpty(currentUserNIC) && !string.IsNullOrEmpty(selectedCO))
            {
                isAuthorizedCO = string.Equals(currentUserNIC.Trim(), selectedCO.Trim(), StringComparison.OrdinalIgnoreCase);
            }

            if (string.IsNullOrEmpty(stage) || stage == "Divisional Officer")
            {
                divSelectedCO.Visible = true;

                if (!string.IsNullOrEmpty(hdnCOSelected.Value))
                {
                    divSelectedCOBox.Visible = true;
                    btnChangeCO.Visible = true;
                }
                else
                {
                    divSelectedCOBox.Visible = false;
                }

                SetRecommendationSectionEnabled(false);
                lblAuthStatus.Text = "This form is in draft/divisional officer stage. Please select a Commanding Officer and send for approval.";
                lblAuthStatus.Attributes["class"] = "alert alert-info d-block";
                lblAuthStatus.Visible = true;
                btnCORecommend.Visible = false;
            }
            else if (stage == "Commanding Officer")
            {
                divSelectedCO.Visible = true;
                divSelectedCOBox.Visible = true;
                btnChangeCO.Visible = false;
                btnSelectCO.Visible = false;

                if (isAuthorizedCO)
                {
                    SetRecommendationSectionEnabled(true);
                    lblAuthStatus.Text = "✓ You are authorized to review and recommend this identity card application.";
                    lblAuthStatus.Attributes["class"] = "alert alert-success d-block";
                    lblAuthStatus.Visible = true;
                    btnCORecommend.Visible = true;
                }
                else
                {
                    SetRecommendationSectionEnabled(false);
                    if (string.IsNullOrEmpty(selectedCO))
                    {
                        lblAuthStatus.Text = "⚠ No Commanding Officer has been assigned to this application yet.";
                    }
                    else
                    {
                        lblAuthStatus.Text = $"⚠ You are not authorized to review this application. Your NIC: '{currentUserNIC}', Assigned CO NIC: '{selectedCO}'";
                    }
                    lblAuthStatus.Attributes["class"] = "alert alert-warning d-block";
                    lblAuthStatus.Visible = true;
                    btnCORecommend.Visible = false;
                }
            }
            else if (stage == "Director")
            {
                divSelectedCO.Visible = true;
                divSelectedCOBox.Visible = true;
                btnChangeCO.Visible = false;
                btnSelectCO.Visible = false;

                SetRecommendationSectionEnabled(false);
                btnCORecommend.Visible = false;

                lblAuthStatus.Text = "✓ This application has been forwarded to Director for final approval.";
                lblAuthStatus.Attributes["class"] = "alert alert-info d-block";
                lblAuthStatus.Visible = true;

                if (!string.IsNullOrEmpty(ddlCORecommendation.SelectedValue))
                {
                    string status = ddlCORecommendation.SelectedValue;
                    string statusText = status == "Recommended" ? "✓ RECOMMENDED" : "✗ REJECTED";
                    string statusClass = status == "Recommended" ? "text-success" : "text-danger";
                    lblAuthStatus.Text += $"<br/><strong>Commanding Officer's Recommendation: </strong><span class='{statusClass}'>{statusText}</span>";
                }
            }
            else if (stage == "Approved" || stage == "Rejected")
            {
                btnPrint.Visible = true;
                divSelectedCO.Visible = true;
                divSelectedCOBox.Visible = true;
                btnChangeCO.Visible = false;
                btnSelectCO.Visible = false;
                btnCORecommend.Visible = false;

                SetRecommendationSectionEnabled(false);

                lblAuthStatus.Text = "✓ This application has been " + stage.ToLower() + ".";
                lblAuthStatus.Attributes["class"] = "alert alert-" + (stage == "Approved" ? "success" : "danger") + " d-block";
                lblAuthStatus.Visible = true;
            }
            else
            {
                SetRecommendationSectionEnabled(false);
                btnCORecommend.Visible = false;
            }

            bool sectionAEditable = (stage == "Divisional Officer" || string.IsNullOrEmpty(stage));
            SetSectionAEditable(sectionAEditable);

            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                btnSaveDraft.Visible = false;
                btnSelectCO.Visible = false;
                btnSendToCO.Visible = false;
                btnChangeCO.Visible = false;
                btnCORecommend.Visible = false;
                btnNewApplication.Visible = false;
            }
        }

        private void SetRecommendationSectionEnabled(bool enabled)
        {
            ddlCORecommendation.Enabled = enabled;
            txtCOComments.Enabled = enabled;
            // CO Date is always read-only
            txtCODate.Enabled = false;

            if (enabled)
            {
                divRecommendationSection.Attributes["class"] = "row mt-3 authorized-section";
                divCommentsSection.Attributes["class"] = "row mt-3 authorized-section";
            }
            else
            {
                divRecommendationSection.Attributes["class"] = "row mt-3 disabled-section";
                divCommentsSection.Attributes["class"] = "row mt-3 disabled-section";
            }
        }

        private void SetSectionAEditable(bool editable)
        {
            txtSurname.Enabled = editable;
            txtOtherNames.Enabled = editable;
            txtRankRate.Enabled = editable;
            txtOfficialNumber.Enabled = editable;
            txtHeight.Enabled = editable;
            ddlColorEyes.Enabled = editable;
            ddlColorHair.Enabled = editable;
            txtDateOfBirth.Enabled = editable;
            txtNavalID.Enabled = editable;
            ddlBloodGroup.Enabled = editable;
            txtIdentificationMark.Enabled = editable;
            txtNationalID.Enabled = editable;
            txtOldID.Enabled = editable;
            ddlReason.Enabled = editable;
            ddlRecommendationIssue.Enabled = editable;
            txtReasonPayment.Enabled = editable;
            txtShipEstablishment.Enabled = editable;
            // Divisional Date is always read-only
            txtDivisionalDate.Enabled = false;
            btnSearchPerson.Enabled = editable;
            txtSearchPerson.Enabled = editable;
        }

        protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckReasonForPayment(ddlReason.SelectedValue);
        }

        private void CheckReasonForPayment(string reason)
        {
            if (reason == "Lost" || reason == "Damaged" || reason == "Change of Appearance")
            {
                divReasonPayment.Style["display"] = "block";
                txtReasonPayment.Text = "Payment required for " + reason.ToLower() + " identity card.";
            }
            else
            {
                divReasonPayment.Style["display"] = "none";
                txtReasonPayment.Text = "";
            }
        }

        // ===== SEARCH PERSONNEL =====
        protected void btnSearchPerson_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchPerson.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                ShowMessage("Please enter search criteria.", "warning");
                divPersonResults.Style["display"] = "none";
                return;
            }

            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = @"
                        SELECT TOP 20 
                            OFFICIAL_NO_Navy, 
                            NATIONAL_ID, 
                            OCGN_SLCG_number, 
                            FULL_NAME, 
                            RANK_RATE, 
                            BASE, 
                            HRMS_PHOTO,
                            SLCG_ID_TYPE,
                            NAME_surname,
                            NAME_initial,
                            BLOOD_GROUP,
                            HEIGHT,
                            DATE_OF_BIRTH,
                            IdentificationMarks
                        FROM SLCG_Person 
                        WHERE 
                            OFFICIAL_NO_Navy LIKE @Search 
                            OR NATIONAL_ID LIKE @Search 
                            OR FULL_NAME LIKE @Search
                            OR OCGN_SLCG_number LIKE @Search
                            OR NAME_surname LIKE @Search
                            OR NAME_initial LIKE @Search
                            OR (SLCG_ID_TYPE + OCGN_SLCG_number) LIKE @Search
                            OR (SLCG_ID_TYPE + ' ' + OCGN_SLCG_number) LIKE @Search
                        ORDER BY FULL_NAME";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        string searchPattern = "%" + searchTerm + "%";
                        cmd.Parameters.AddWithValue("@Search", searchPattern);
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        con.Close();
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    gvPersonSearch.DataSource = dt;
                    gvPersonSearch.DataBind();
                    divPersonResults.Style["display"] = "block";
                    lblSearchStatus.Text = dt.Rows.Count + " record(s) found.";

                    string searchLower = searchTerm.ToLower();
                    foreach (GridViewRow row in gvPersonSearch.Rows)
                    {
                        string officialNo = row.Cells[0]?.Text ?? "";
                        string nationalID = row.Cells[1]?.Text ?? "";
                        string slcgID = row.Cells[3]?.Text ?? "";
                        string fullName = row.Cells[4]?.Text ?? "";

                        if (officialNo.ToLower().Contains(searchLower) ||
                            nationalID.ToLower().Contains(searchLower) ||
                            slcgID.ToLower().Contains(searchLower) ||
                            fullName.ToLower().Contains(searchLower))
                        {
                            row.BackColor = Color.LightYellow;
                        }
                    }
                }
                else
                {
                    ShowMessage("No personnel found matching your search.", "info");
                    divPersonResults.Style["display"] = "none";
                    lblSearchStatus.Text = "No records found.";
                    divProgressTracker.Style["display"] = "none";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Search Error: {ex.Message}");
                ShowMessage("Error searching: " + ex.Message, "danger");
            }
        }

        protected void gvPersonSearch_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectPerson")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvPersonSearch.Rows[index];

                string nationalID = gvPersonSearch.DataKeys[index].Value.ToString().Trim();
                hdnSelectedPersonNIC.Value = nationalID;

                LoadPersonDataFromHRMS(nationalID);
                LoadPersonProgress(nationalID);

                divPersonResults.Style["display"] = "none";

                string fullName = row.Cells[4].Text;
                string slcgID = row.Cells[3].Text;
                string slcgType = row.Cells[2]?.Text ?? "";
                string displaySLCG = !string.IsNullOrEmpty(slcgType) ? slcgType + slcgID : slcgID;

                lblSearchStatus.Text = "✓ Data loaded for: " + fullName + " (SLCG ID: " + displaySLCG + ")";
                lblSearchStatus.ForeColor = System.Drawing.Color.Green;

                ShowMessage("Personnel data loaded successfully!", "success");
            }
        }

        // ===== LOAD PERSON DATA FROM HRMS =====
        private void LoadPersonDataFromHRMS(string nationalID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = @"SELECT 
                                    OFFICIAL_NO_Navy, 
                                    NATIONAL_ID, 
                                    OCGN_SLCG_number, 
                                    NAME_surname, 
                                    NAME_initial, 
                                    FULL_NAME, 
                                    RANK_RATE, 
                                    BASE,
                                    BLOOD_GROUP, 
                                    HEIGHT, 
                                    DATE_OF_BIRTH, 
                                    HRMS_PHOTO,
                                    IdentificationMarks
                                    FROM SLCG_Person 
                                    WHERE NATIONAL_ID = @NationalID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NationalID", nationalID.Trim());
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            hdnPersonNIC.Value = nationalID;

                            txtSurname.Text = dr["NAME_surname"]?.ToString();
                            txtOtherNames.Text = dr["NAME_initial"]?.ToString();
                            txtRankRate.Text = dr["RANK_RATE"]?.ToString();
                            txtOfficialNumber.Text = dr["OFFICIAL_NO_Navy"]?.ToString();
                            txtNationalID.Text = dr["NATIONAL_ID"]?.ToString();

                            if (dr["HEIGHT"] != DBNull.Value)
                                txtHeight.Text = dr["HEIGHT"].ToString();

                            if (dr["BLOOD_GROUP"] != DBNull.Value)
                                ddlBloodGroup.SelectedValue = dr["BLOOD_GROUP"].ToString();

                            if (dr["DATE_OF_BIRTH"] != DBNull.Value)
                                txtDateOfBirth.Text = Convert.ToDateTime(dr["DATE_OF_BIRTH"]).ToString("yyyy-MM-dd");

                            txtShipEstablishment.Text = dr["BASE"]?.ToString();
                            txtIdentificationMark.Text = dr["IdentificationMarks"]?.ToString();

                            if (dr["HRMS_PHOTO"] != DBNull.Value && dr["HRMS_PHOTO"] != null)
                            {
                                byte[] imageData = (byte[])dr["HRMS_PHOTO"];
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    imgPersonPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                                    imgPersonPhoto.Visible = true;
                                    divPhotoPlaceholder.Visible = false;
                                }
                                else
                                {
                                    imgPersonPhoto.Visible = false;
                                    divPhotoPlaceholder.Visible = true;
                                }
                            }
                            else
                            {
                                imgPersonPhoto.Visible = false;
                                divPhotoPlaceholder.Visible = true;
                            }

                            if (string.IsNullOrEmpty(txtDivisionalDate.Text))
                            {
                                txtDivisionalDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            }

                            if (!string.IsNullOrEmpty(ddlReason.SelectedValue))
                            {
                                CheckReasonForPayment(ddlReason.SelectedValue);
                            }
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading personnel data: " + ex.Message, "danger");
            }
        }

        // ===== NEW APPLICATION BUTTON =====
        protected void btnNewApplication_Click(object sender, EventArgs e)
        {
            GenerateReference();
            hdnCurrentStage.Value = "Divisional Officer";

            txtSurname.Text = "";
            txtOtherNames.Text = "";
            txtRankRate.Text = "";
            txtOfficialNumber.Text = "";
            txtHeight.Text = "";
            ddlColorEyes.SelectedIndex = 0;
            ddlColorHair.SelectedIndex = 0;
            txtDateOfBirth.Text = "";
            txtNavalID.Text = "";
            ddlBloodGroup.SelectedIndex = 0;
            txtIdentificationMark.Text = "";
            txtOldID.Text = "";
            ddlReason.SelectedIndex = 0;
            ddlRecommendationIssue.SelectedIndex = 0;
            txtReasonPayment.Text = "";
            txtShipEstablishment.Text = "";
            txtDivisionalDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtCODate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            hdnCOSelected.Value = "";
            hdnFormID.Value = "0";

            divSelectedCOBox.Visible = false;
            lblSelectedCO.Text = "";
            lblCODetails.Text = "";

            SetSectionVisibility();
            ShowMessage("New application started. Please fill in the details.", "info");
        }

        // ===== MODAL CO SEARCH =====
        protected void btnModalSearchCO_Click(object sender, EventArgs e)
        {
            string searchTerm = txtModalSearchCO.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                ShowMessage("Please enter search criteria.", "warning");
                divModalCOResults.Style["display"] = "none";
                return;
            }

            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = @"
                        SELECT TOP 20 
                            OFFICIAL_NO_Navy, 
                            NATIONAL_ID, 
                            OCGN_SLCG_number, 
                            FULL_NAME, 
                            RANK_RATE, 
                            Station, 
                            SLCG_ID_TYPE, 
                            HRMS_PHOTO
                        FROM SLCG_Person 
                        WHERE 
                            OFFICIAL_NO_Navy LIKE @Search 
                            OR NATIONAL_ID LIKE @Search 
                            OR FULL_NAME LIKE @Search
                            OR OCGN_SLCG_number LIKE @Search
                            OR (SLCG_ID_TYPE + OCGN_SLCG_number) LIKE @Search
                            OR (SLCG_ID_TYPE + ' ' + OCGN_SLCG_number) LIKE @Search
                        ORDER BY FULL_NAME";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        string searchPattern = "%" + searchTerm.Trim() + "%";
                        cmd.Parameters.AddWithValue("@Search", searchPattern);
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        con.Close();
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    gvModalCOSearch.DataSource = dt;
                    gvModalCOSearch.DataBind();
                    divModalCOResults.Style["display"] = "block";
                    lblModalSearchStatus.Text = dt.Rows.Count + " officer(s) found.";

                    string searchLower = searchTerm.ToLower().Trim();
                    foreach (GridViewRow row in gvModalCOSearch.Rows)
                    {
                        string officialNo = row.Cells[0]?.Text ?? "";
                        string nationalID = row.Cells[1]?.Text ?? "";
                        string slcgID = row.Cells[3]?.Text ?? "";
                        string fullName = row.Cells[4]?.Text ?? "";

                        if (officialNo.ToLower().Contains(searchLower) ||
                            nationalID.ToLower().Contains(searchLower) ||
                            slcgID.ToLower().Contains(searchLower) ||
                            fullName.ToLower().Contains(searchLower))
                        {
                            row.BackColor = Color.LightYellow;
                        }
                    }
                }
                else
                {
                    ShowMessage("No officers found matching your search.", "info");
                    divModalCOResults.Style["display"] = "none";
                    lblModalSearchStatus.Text = "No officers found.";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error searching: " + ex.Message, "danger");
            }

            hdnModalOpen.Value = "true";
        }

        // ===== SELECT COMMANDING OFFICER FROM MODAL =====
        protected void gvModalCOSearch_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectCOModal")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvModalCOSearch.Rows[index];

                string officerID = gvModalCOSearch.DataKeys[index].Value.ToString().Trim();
                string officerName = row.Cells[4].Text;
                string officialNo = row.Cells[0].Text;
                string rankRate = row.Cells[5].Text;
                string station = row.Cells[6].Text;
                string slcgID = row.Cells[3].Text;
                string slcgType = row.Cells[2]?.Text ?? "";

                hdnCOSelected.Value = officerID;

                string displaySLCG = !string.IsNullOrEmpty(slcgType) ? slcgType + slcgID : slcgID;
                lblSelectedCO.Text = officerName + " (" + officialNo + ")";
                lblCODetails.Text = "Rank: " + rankRate + " | Station: " + station + " | SLCG ID: " + displaySLCG + " | National ID: " + officerID;

                LoadCommandingOfficerPhoto(officerID);

                divSelectedCO.Style["display"] = "block";
                divSelectedCOBox.Visible = true;

                hdnModalOpen.Value = "false";
                ScriptManager.RegisterStartupScript(this, GetType(), "CloseModal", "closeCOModal();", true);

                ShowMessage("Commanding Officer selected successfully!", "success");
                SetSectionVisibility();
            }
        }

        // ===== SAVE DRAFT =====
        protected void btnSaveDraft_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "danger");
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(hdnMSG_RefID.Value))
                    GenerateReference();

                SaveIdentityCard("Divisional Officer");
                ShowMessage("Draft saved successfully!", "success");

                if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
                {
                    LoadPersonProgress(hdnPersonNIC.Value);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving draft: " + ex.Message, "danger");
            }
        }

        // ===== SEND TO COMMANDING OFFICER =====
        protected void btnSendToCO_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "danger");
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(txtSurname.Text) || string.IsNullOrEmpty(txtOfficialNumber.Text))
                {
                    ShowMessage("Please fill in Surname and Official Number at minimum.", "warning");
                    return;
                }

                if (string.IsNullOrEmpty(hdnPersonNIC.Value))
                {
                    ShowMessage("Please search and load personnel data first.", "warning");
                    return;
                }

                if (ddlReason.SelectedValue == "Lost" || ddlReason.SelectedValue == "Damaged" || ddlReason.SelectedValue == "Change of Appearance")
                {
                    if (string.IsNullOrEmpty(txtReasonPayment.Text))
                    {
                        ShowMessage("Please provide reason for payment.", "warning");
                        return;
                    }
                }

                string coNIC = hdnCOSelected.Value.Trim();
                if (string.IsNullOrEmpty(coNIC))
                {
                    ShowMessage("Please select a Commanding Officer first. Click 'Select Commanding Officer' button.", "warning");
                    return;
                }

                SaveIdentityCardWithCO("Divisional Officer", coNIC);
                UpdateFormStatus(hdnFormID.Value, "Commanding Officer");
                CreateInboxEntry(coNIC, "Commanding Officer");
                CreateWorkflowEntry(hdnFormID.Value, "Divisional Officer", coNIC, "Send");

                ShowMessage("✓ Application forwarded to Commanding Officer for approval successfully!", "success");

                LoadIdentityCardData(hdnMSG_RefID.Value);
                SetSectionVisibility();

                if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
                {
                    LoadPersonProgress(hdnPersonNIC.Value);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error sending to Commanding Officer: " + ex.Message, "danger");
            }
        }

        // ===== SAVE IDENTITY CARD WITH CO =====
        private void SaveIdentityCardWithCO(string stage, string coNIC)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();
                string query = "";

                if (hdnFormID.Value == "0")
                {
                    query = @"INSERT INTO CG_IdentityCard 
                             (MSG_RefID, Surname, OtherNames, RankRate, OfficialNumber, Height, 
                              ColorOfEyes, ColorOfHair, DateOfBirth, NavalIdentityCardNo, 
                              BloodGroup, IdentificationMark, NationalIdentityCardNo, 
                              OldIdentityCardNo, ReasonForApplying, RecommendationOnIssue, 
                              ReasonForPayment, ShipEstablishment, DivisionalOfficerDate, 
                              CommandingOfficerID, CurrentStage, CreatedDate)
                             VALUES 
                             (@MSG_RefID, @Surname, @OtherNames, @RankRate, @OfficialNumber, @Height,
                              @ColorOfEyes, @ColorOfHair, @DateOfBirth, @NavalIdentityCardNo,
                              @BloodGroup, @IdentificationMark, @NationalIdentityCardNo,
                              @OldIdentityCardNo, @ReasonForApplying, @RecommendationOnIssue,
                              @ReasonForPayment, @ShipEstablishment, @DivisionalOfficerDate,
                              @CommandingOfficerID, @CurrentStage, @CreatedDate);
                             SELECT SCOPE_IDENTITY();";
                }
                else
                {
                    query = @"UPDATE CG_IdentityCard SET 
                             Surname = @Surname, OtherNames = @OtherNames, RankRate = @RankRate,
                             OfficialNumber = @OfficialNumber, Height = @Height,
                             ColorOfEyes = @ColorOfEyes, ColorOfHair = @ColorOfHair,
                             DateOfBirth = @DateOfBirth, NavalIdentityCardNo = @NavalIdentityCardNo,
                             BloodGroup = @BloodGroup, IdentificationMark = @IdentificationMark,
                             NationalIdentityCardNo = @NationalIdentityCardNo,
                             OldIdentityCardNo = @OldIdentityCardNo,
                             ReasonForApplying = @ReasonForApplying,
                             RecommendationOnIssue = @RecommendationOnIssue,
                             ReasonForPayment = @ReasonForPayment,
                             ShipEstablishment = @ShipEstablishment,
                             DivisionalOfficerDate = @DivisionalOfficerDate,
                             CommandingOfficerID = @CommandingOfficerID,
                             CurrentStage = @CurrentStage,
                             LastUpdatedDate = @LastUpdatedDate
                             WHERE ID = @ID";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                    cmd.Parameters.AddWithValue("@Surname", txtSurname.Text ?? "");
                    cmd.Parameters.AddWithValue("@OtherNames", txtOtherNames.Text ?? "");
                    cmd.Parameters.AddWithValue("@RankRate", txtRankRate.Text ?? "");
                    cmd.Parameters.AddWithValue("@OfficialNumber", txtOfficialNumber.Text ?? "");
                    cmd.Parameters.AddWithValue("@Height", txtHeight.Text ?? "");
                    cmd.Parameters.AddWithValue("@ColorOfEyes", ddlColorEyes.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@ColorOfHair", ddlColorHair.SelectedValue ?? "");

                    if (!string.IsNullOrEmpty(txtDateOfBirth.Text))
                        cmd.Parameters.AddWithValue("@DateOfBirth", DateTime.Parse(txtDateOfBirth.Text));
                    else
                        cmd.Parameters.AddWithValue("@DateOfBirth", DBNull.Value);

                    cmd.Parameters.AddWithValue("@NavalIdentityCardNo", txtNavalID.Text ?? "");
                    cmd.Parameters.AddWithValue("@BloodGroup", ddlBloodGroup.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@IdentificationMark", txtIdentificationMark.Text ?? "");
                    cmd.Parameters.AddWithValue("@NationalIdentityCardNo", txtNationalID.Text ?? "");
                    cmd.Parameters.AddWithValue("@OldIdentityCardNo", txtOldID.Text ?? "");
                    cmd.Parameters.AddWithValue("@ReasonForApplying", ddlReason.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@RecommendationOnIssue", ddlRecommendationIssue.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@ReasonForPayment", txtReasonPayment.Text ?? "");
                    cmd.Parameters.AddWithValue("@ShipEstablishment", txtShipEstablishment.Text ?? "");

                    if (!string.IsNullOrEmpty(txtDivisionalDate.Text))
                        cmd.Parameters.AddWithValue("@DivisionalOfficerDate", DateTime.Parse(txtDivisionalDate.Text));
                    else
                        cmd.Parameters.AddWithValue("@DivisionalOfficerDate", DBNull.Value);

                    cmd.Parameters.AddWithValue("@CommandingOfficerID", coNIC.Trim());
                    cmd.Parameters.AddWithValue("@CurrentStage", stage);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@LastUpdatedDate", DateTime.Now);

                    if (hdnFormID.Value != "0")
                    {
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(hdnFormID.Value));
                    }

                    object result = cmd.ExecuteScalar();
                    if (result != null && hdnFormID.Value == "0")
                    {
                        hdnFormID.Value = result.ToString();
                    }
                }
                con.Close();
            }
        }

        private void SaveIdentityCard(string stage)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();
                string query = "";

                if (hdnFormID.Value == "0")
                {
                    query = @"INSERT INTO CG_IdentityCard 
                             (MSG_RefID, Surname, OtherNames, RankRate, OfficialNumber, Height, 
                              ColorOfEyes, ColorOfHair, DateOfBirth, NavalIdentityCardNo, 
                              BloodGroup, IdentificationMark, NationalIdentityCardNo, 
                              OldIdentityCardNo, ReasonForApplying, RecommendationOnIssue, 
                              ReasonForPayment, ShipEstablishment, DivisionalOfficerDate, 
                              CurrentStage, CreatedDate)
                             VALUES 
                             (@MSG_RefID, @Surname, @OtherNames, @RankRate, @OfficialNumber, @Height,
                              @ColorOfEyes, @ColorOfHair, @DateOfBirth, @NavalIdentityCardNo,
                              @BloodGroup, @IdentificationMark, @NationalIdentityCardNo,
                              @OldIdentityCardNo, @ReasonForApplying, @RecommendationOnIssue,
                              @ReasonForPayment, @ShipEstablishment, @DivisionalOfficerDate,
                              @CurrentStage, @CreatedDate);
                             SELECT SCOPE_IDENTITY();";
                }
                else
                {
                    query = @"UPDATE CG_IdentityCard SET 
                             Surname = @Surname, OtherNames = @OtherNames, RankRate = @RankRate,
                             OfficialNumber = @OfficialNumber, Height = @Height,
                             ColorOfEyes = @ColorOfEyes, ColorOfHair = @ColorOfHair,
                             DateOfBirth = @DateOfBirth, NavalIdentityCardNo = @NavalIdentityCardNo,
                             BloodGroup = @BloodGroup, IdentificationMark = @IdentificationMark,
                             NationalIdentityCardNo = @NationalIdentityCardNo,
                             OldIdentityCardNo = @OldIdentityCardNo,
                             ReasonForApplying = @ReasonForApplying,
                             RecommendationOnIssue = @RecommendationOnIssue,
                             ReasonForPayment = @ReasonForPayment,
                             ShipEstablishment = @ShipEstablishment,
                             DivisionalOfficerDate = @DivisionalOfficerDate,
                             CurrentStage = @CurrentStage,
                             LastUpdatedDate = @LastUpdatedDate
                             WHERE ID = @ID";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                    cmd.Parameters.AddWithValue("@Surname", txtSurname.Text ?? "");
                    cmd.Parameters.AddWithValue("@OtherNames", txtOtherNames.Text ?? "");
                    cmd.Parameters.AddWithValue("@RankRate", txtRankRate.Text ?? "");
                    cmd.Parameters.AddWithValue("@OfficialNumber", txtOfficialNumber.Text ?? "");
                    cmd.Parameters.AddWithValue("@Height", txtHeight.Text ?? "");
                    cmd.Parameters.AddWithValue("@ColorOfEyes", ddlColorEyes.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@ColorOfHair", ddlColorHair.SelectedValue ?? "");

                    if (!string.IsNullOrEmpty(txtDateOfBirth.Text))
                        cmd.Parameters.AddWithValue("@DateOfBirth", DateTime.Parse(txtDateOfBirth.Text));
                    else
                        cmd.Parameters.AddWithValue("@DateOfBirth", DBNull.Value);

                    cmd.Parameters.AddWithValue("@NavalIdentityCardNo", txtNavalID.Text ?? "");
                    cmd.Parameters.AddWithValue("@BloodGroup", ddlBloodGroup.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@IdentificationMark", txtIdentificationMark.Text ?? "");
                    cmd.Parameters.AddWithValue("@NationalIdentityCardNo", txtNationalID.Text ?? "");
                    cmd.Parameters.AddWithValue("@OldIdentityCardNo", txtOldID.Text ?? "");
                    cmd.Parameters.AddWithValue("@ReasonForApplying", ddlReason.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@RecommendationOnIssue", ddlRecommendationIssue.SelectedValue ?? "");
                    cmd.Parameters.AddWithValue("@ReasonForPayment", txtReasonPayment.Text ?? "");
                    cmd.Parameters.AddWithValue("@ShipEstablishment", txtShipEstablishment.Text ?? "");

                    if (!string.IsNullOrEmpty(txtDivisionalDate.Text))
                        cmd.Parameters.AddWithValue("@DivisionalOfficerDate", DateTime.Parse(txtDivisionalDate.Text));
                    else
                        cmd.Parameters.AddWithValue("@DivisionalOfficerDate", DBNull.Value);

                    cmd.Parameters.AddWithValue("@CurrentStage", stage);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@LastUpdatedDate", DateTime.Now);

                    if (hdnFormID.Value != "0")
                    {
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(hdnFormID.Value));
                    }

                    object result = cmd.ExecuteScalar();
                    if (result != null && hdnFormID.Value == "0")
                    {
                        hdnFormID.Value = result.ToString();
                    }
                }
                con.Close();
            }
        }

        private void UpdateFormStatus(string formID, string stage)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                string query = "UPDATE CG_IdentityCard SET CurrentStage = @Stage, LastUpdatedDate = @Date WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Stage", stage);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(formID));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        private void CreateInboxEntry(string officerID, string stage)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                string query = @"INSERT INTO INBOX 
                               (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status, FormID)
                               VALUES (@MSG_RefID, @MSG_Type, @OfficerID, @Status, @FormID)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                    cmd.Parameters.AddWithValue("@MSG_Type", "IDENTITY CARD");
                    cmd.Parameters.AddWithValue("@OfficerID", officerID.Trim());
                    cmd.Parameters.AddWithValue("@Status", "pending");
                    cmd.Parameters.AddWithValue("@FormID", Convert.ToInt32(hdnFormID.Value));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        private void CreateWorkflowEntry(string formID, string fromOfficer, string toOfficer, string action)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                string query = @"INSERT INTO CG_AuthorizationWorkflow 
                               (MSG_RefID, FormID, FromOfficerID, ToOfficerID, ActionType, ActionDate, Status, Comments)
                               VALUES (@MSG_RefID, @FormID, @FromOfficer, @ToOfficer, @Action, @Date, 'Pending', @Comments)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                    cmd.Parameters.AddWithValue("@FormID", Convert.ToInt32(formID));
                    cmd.Parameters.AddWithValue("@FromOfficer", fromOfficer.Trim());
                    cmd.Parameters.AddWithValue("@ToOfficer", toOfficer.Trim());
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Comments", "Workflow initiated: " + action);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        // ===== COMMANDING OFFICER RECOMMENDATION =====
        protected void btnCORecommend_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                ShowMessage("Access Denied: You do not have permission to perform this action.", "danger");
                return;
            }

            try
            {
                string currentUserNIC = GetCurrentUserNIC().Trim();
                string selectedCO = hdnCOSelected.Value.Trim();

                bool isAuthorized = false;
                if (!string.IsNullOrEmpty(currentUserNIC) && !string.IsNullOrEmpty(selectedCO))
                {
                    isAuthorized = string.Equals(currentUserNIC, selectedCO, StringComparison.OrdinalIgnoreCase);
                }

                if (!isAuthorized)
                {
                    ShowMessage("You are not authorized to submit this recommendation.", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(ddlCORecommendation.SelectedValue))
                {
                    ShowMessage("Please select a recommendation.", "warning");
                    return;
                }

                string recommendation = ddlCORecommendation.SelectedValue;
                string nextStage = (recommendation == "Recommended") ? "Director" : "Rejected";

                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"UPDATE CG_IdentityCard SET 
                                   CommandingOfficerID = @COID,
                                   CommandingOfficerRecommendation = @Comments,
                                   CommandingOfficerDate = @Date,
                                   CommandingOfficerStatus = @Status,
                                   CurrentStage = @Stage,
                                   LastUpdatedDate = @LastUpdated
                                   WHERE ID = @FormID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@COID", hdnCOSelected.Value);
                        cmd.Parameters.AddWithValue("@Comments", txtCOComments.Text ?? "");

                        // Use system date for CO Date
                        cmd.Parameters.AddWithValue("@Date", DateTime.Now);

                        cmd.Parameters.AddWithValue("@Status", recommendation);
                        cmd.Parameters.AddWithValue("@Stage", nextStage);
                        cmd.Parameters.AddWithValue("@LastUpdated", DateTime.Now);
                        cmd.Parameters.AddWithValue("@FormID", Convert.ToInt32(hdnFormID.Value));

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    string updateWorkflowQuery = @"UPDATE CG_AuthorizationWorkflow 
                                                 SET Status = 'Completed', Comments = @Comments
                                                 WHERE MSG_RefID = @MSG_RefID AND Status = 'Pending'";

                    using (SqlCommand cmd = new SqlCommand(updateWorkflowQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                        cmd.Parameters.AddWithValue("@Comments", "Recommendation submitted: " + recommendation);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    string updateInbox = "UPDATE INBOX SET MSG_Status = 'completed' WHERE FormID = @FormID AND MSG_Type = 'IDENTITY CARD'";
                    using (SqlCommand cmd = new SqlCommand(updateInbox, con))
                    {
                        cmd.Parameters.AddWithValue("@FormID", Convert.ToInt32(hdnFormID.Value));
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    if (recommendation == "Recommended")
                    {
                        string directorID = GetDirectorID();
                        if (!string.IsNullOrEmpty(directorID))
                        {
                            CreateInboxEntry(directorID, "Director");
                            CreateWorkflowEntry(hdnFormID.Value, hdnCOSelected.Value, directorID, "Recommend");
                        }
                    }
                }

                ShowMessage("✓ Recommendation submitted successfully! Form forwarded to Director.", "success");

                LoadIdentityCardData(hdnMSG_RefID.Value);
                SetSectionVisibility();

                if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
                {
                    LoadPersonProgress(hdnPersonNIC.Value);
                }

                if (recommendation == "Rejected")
                {
                    ShowMessage("✓ Recommendation submitted. Application has been rejected.", "info");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error submitting recommendation: " + ex.Message, "danger");
            }
        }

        private string GetDirectorID()
        {
            return "198765432V"; // Replace with actual Director NIC
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inbox.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.Attributes["class"] = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}