using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace CG_Dashboard
{
    public partial class GateInOutPersonal : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtSearchNIC.Focus();
                lblBaseInfo.Text = Session["BASE"]?.ToString() ?? "No Base Assigned";

                // Display the recording officer
                string currentUserNIC = Session["NIC_Number"]?.ToString() ?? "System";
                string currentUserName = Session["Name_with_Initials"]?.ToString() ?? currentUserNIC;
                lblRecordedBy.Text = $"{currentUserName} ({currentUserNIC})";

                // Store the logged-in user's NIC from session for CreatedBy
                ViewState["CurrentUserNIC"] = currentUserNIC;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearchNIC.Text))
            {
                string nicNumber = ExtractNICFromInput(txtSearchNIC.Text.Trim());
                if (!string.IsNullOrEmpty(nicNumber))
                {
                    txtSearchNIC.Text = nicNumber;
                    SearchPersonByNIC(nicNumber);
                    SearchGateMovementByNIC(nicNumber);
                }
                else
                {
                    ShowMessage("Could not extract NIC number from input!", "warning");
                }
            }
            else
            {
                ShowMessage("Please scan QR code or enter NIC Number to search!", "warning");
            }
            txtSearchNIC.Focus();
        }

        private string ExtractNICFromInput(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            input = input.Trim();

            if (input.StartsWith("http://") || input.StartsWith("https://"))
            {
                string[] separators = { "/", "?", " ", "&" };
                string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                string lastPart = parts.Length > 0 ? parts[parts.Length - 1] : input;

                if (lastPart.Contains("="))
                {
                    string[] paramParts = lastPart.Split('=');
                    lastPart = paramParts.Length > 1 ? paramParts[1] : lastPart;
                }

                Match nicMatch = Regex.Match(lastPart, @"(\d{9}[Vv]|\d{12}|\d{9,12})");
                if (nicMatch.Success)
                {
                    return nicMatch.Groups[1].Value.ToUpper();
                }
                return lastPart;
            }

            Match directMatch = Regex.Match(input, @"(\d{9}[Vv]|\d{12}|\d{9,12})");
            if (directMatch.Success)
            {
                return directMatch.Groups[1].Value.ToUpper();
            }

            return input;
        }

        private void SearchPersonByNIC(string nicNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    string sqlQuery = @"SELECT 
                                        OFFICIAL_NO_Navy, 
                                        NATIONAL_ID, 
                                        OCGN_SLCG_number, 
                                        SLCG_ID_TYPE,
                                        NAME_initial, 
                                        NAME_surname, 
                                        FULL_NAME, 
                                        RANK_RATE, 
                                        BASE, 
                                        Station, 
                                        BRANCH, 
                                        GENDER, 
                                        mobile, 
                                        PERMANENT_TELEPHONE, 
                                        PRESENT_ADDRESS, 
                                        PERMANENT_ADDRESS,
                                        HRMS_PHOTO
                                       FROM SLCG_Person 
                                       WHERE NATIONAL_ID = @Number";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Number", nicNumber);
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows && reader.Read())
                            {
                                // Navy Official Number
                                txtOfficialNumber.Text = reader["OFFICIAL_NO_Navy"] != DBNull.Value ? reader["OFFICIAL_NO_Navy"].ToString() : "";

                                // SLCG ID Type - from database
                                string slcgIdType = reader["SLCG_ID_TYPE"] != DBNull.Value ? reader["SLCG_ID_TYPE"].ToString() : "";
                                txtSLCGIDType.Text = !string.IsNullOrEmpty(slcgIdType) ? slcgIdType : "Not Assigned";

                                // SLCG Number
                                txtSLCGNumber.Text = reader["OCGN_SLCG_number"] != DBNull.Value ? reader["OCGN_SLCG_number"].ToString() : "";

                                // Other fields
                                txtNIC.Text = reader["NATIONAL_ID"] != DBNull.Value ? reader["NATIONAL_ID"].ToString() : "";
                                txtRankRate.Text = reader["RANK_RATE"] != DBNull.Value ? reader["RANK_RATE"].ToString() : "";
                                txtInitial.Text = reader["NAME_initial"] != DBNull.Value ? reader["NAME_initial"].ToString() : "";
                                txtSurname.Text = reader["NAME_surname"] != DBNull.Value ? reader["NAME_surname"].ToString() : "";
                                txtFullName.Text = reader["FULL_NAME"] != DBNull.Value ? reader["FULL_NAME"].ToString() : "";
                                txtBase.Text = reader["BASE"] != DBNull.Value ? reader["BASE"].ToString() : "";
                                txtPresentStation.Text = reader["Station"] != DBNull.Value ? reader["Station"].ToString() : "";
                                txtBranch.Text = reader["BRANCH"] != DBNull.Value ? reader["BRANCH"].ToString() : "";
                                txtGender.Text = reader["GENDER"] != DBNull.Value ? reader["GENDER"].ToString() : "";
                                txtContactNumber.Text = reader["mobile"] != DBNull.Value ? reader["mobile"].ToString() : "";
                                txtTNumber.Text = reader["PERMANENT_TELEPHONE"] != DBNull.Value ? reader["PERMANENT_TELEPHONE"].ToString() : "";
                                txtPresentAddress.Text = reader["PRESENT_ADDRESS"] != DBNull.Value ? reader["PRESENT_ADDRESS"].ToString() : "";
                                txtPermanentAddress.Text = reader["PERMANENT_ADDRESS"] != DBNull.Value ? reader["PERMANENT_ADDRESS"].ToString() : "";

                                LoadPersonPhoto(reader);
                                ShowMessage($"Person record found for NIC: {nicNumber}", "success");
                            }
                            else
                            {
                                ClearPersonalInfoFields();
                                ShowMessage($"No person record found for NIC: {nicNumber}", "warning");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Database error (Person): {ex.Message}", "danger");
            }
        }

        private void LoadPersonPhoto(SqlDataReader reader)
        {
            try
            {
                if (reader["HRMS_PHOTO"] != DBNull.Value)
                {
                    byte[] imageBytes = (byte[])reader["HRMS_PHOTO"];
                    string base64String = Convert.ToBase64String(imageBytes);
                    imgPersonPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                    imgPersonPhoto.Style.Add("max-width", "180px");
                    imgPersonPhoto.Style.Add("max-height", "180px");
                    imgPersonPhoto.Style.Add("border", "2px solid #0a58ca");
                    imgPersonPhoto.Style.Add("border-radius", "8px");
                    imgPersonPhoto.Style.Add("padding", "5px");
                    imgPersonPhoto.Style.Add("object-fit", "cover");
                }
                else
                {
                    SetDefaultPhoto();
                }
            }
            catch (Exception ex)
            {
                SetDefaultPhoto();
                System.Diagnostics.Debug.WriteLine($"Photo load error: {ex.Message}");
            }
        }

        private void SetDefaultPhoto()
        {
            imgPersonPhoto.ImageUrl = "~/Images/default-user.png";
            imgPersonPhoto.Style.Add("max-width", "180px");
            imgPersonPhoto.Style.Add("max-height", "180px");
            imgPersonPhoto.Style.Add("border", "2px solid #ddd");
            imgPersonPhoto.Style.Add("border-radius", "8px");
            imgPersonPhoto.Style.Add("padding", "5px");
        }

        private void SearchGateMovementByNIC(string nicNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string sqlQuery = @"SELECT TOP 1 
                                        STATION, 
                                        IN_Out_Date, 
                                        IN_OUT_TIME,
                                        REASON,
                                        REMARKS,
                                        IN_OUT
                                       FROM IN_OUT 
                                       WHERE NIC_Number = @NATIONAL_ID 
                                       ORDER BY RID DESC";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@NATIONAL_ID", nicNumber);
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows && reader.Read())
                            {
                                txtStation.Text = reader["STATION"] != DBNull.Value ? reader["STATION"].ToString() : "";

                                if (reader["IN_Out_Date"] != DBNull.Value)
                                {
                                    DateTime dateValue = Convert.ToDateTime(reader["IN_Out_Date"]);
                                    txtLastDate.Text = dateValue.ToString("yyyy-MM-dd");
                                }
                                else
                                {
                                    txtLastDate.Text = "";
                                }

                                if (reader["IN_OUT_TIME"] != DBNull.Value)
                                {
                                    if (reader["IN_OUT_TIME"] is TimeSpan)
                                    {
                                        TimeSpan timeValue = (TimeSpan)reader["IN_OUT_TIME"];
                                        txtLastTime.Text = DateTime.Today.Add(timeValue).ToString("hh:mm:ss tt");
                                    }
                                    else
                                    {
                                        txtLastTime.Text = reader["IN_OUT_TIME"].ToString();
                                    }
                                }
                                else
                                {
                                    txtLastTime.Text = "";
                                }

                                txtLastStatus.Text = reader["IN_OUT"] != DBNull.Value ? reader["IN_OUT"].ToString() : "";
                                ShowMessage($"Last movement record found for NIC: {nicNumber}", "info");
                            }
                            else
                            {
                                ClearGateMovementFields();
                                ShowMessage($"No gate movement history found for NIC: {nicNumber}", "info");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Database error (Gate Movement): {ex.Message}", "danger");
                ClearGateMovementFields();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(txtNIC.Text))
                {
                    ShowMessage("NIC Number is required! Please search for a personnel first.", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(txtFullName.Text))
                {
                    ShowMessage("Full Name is required! Please search for a personnel first.", "danger");
                    return;
                }

                if (string.IsNullOrEmpty(ddlReason.SelectedValue))
                {
                    ShowMessage("Please select a Reason!", "danger");
                    ddlReason.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(ddlInOut.SelectedValue))
                {
                    ShowMessage("Please select IN/OUT status!", "danger");
                    ddlInOut.Focus();
                    return;
                }

                // Get CreatedBy from session
                string createdBy = Session["NIC_Number"]?.ToString() ?? "System";
                string currentStation = lblBaseInfo.Text;
                string navyOfficialNumber = txtOfficialNumber.Text;
                string slcgNumber = txtSLCGNumber.Text;
                string slcgIdType = txtSLCGIDType.Text;

                // Insert new record into IN_OUT table
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string insertQuery = @"INSERT INTO IN_OUT 
                                  (NIC_Number, NAME_initial, SurName, Other_Name, Rank_Rate, 
                                   Navy_Official_Number, SLCG_ID_Type, SLCG_Number,
                                   REASON, STATION, BASE, IN_OUT, 
                                   IN_Out_Date, IN_OUT_TIME, REMARKS, CreatedBy) 
                                  VALUES 
                                  (@NIC_Number, @NAME_initial, @SurName, @Other_Name, @Rank_Rate,
                                   @Navy_Official_Number, @SLCG_ID_Type, @SLCG_Number,
                                   @REASON, @STATION, @BASE, @IN_OUT,
                                   @IN_Out_Date, @IN_OUT_TIME, @REMARKS, @CreatedBy)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@NIC_Number", txtNIC.Text);
                        cmd.Parameters.AddWithValue("@NAME_initial", txtInitial.Text);
                        cmd.Parameters.AddWithValue("@SurName", txtSurname.Text);
                        cmd.Parameters.AddWithValue("@Other_Name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@Rank_Rate", txtRankRate.Text);

                        // New fields
                        cmd.Parameters.AddWithValue("@Navy_Official_Number", navyOfficialNumber);
                        cmd.Parameters.AddWithValue("@SLCG_ID_Type", slcgIdType);
                        cmd.Parameters.AddWithValue("@SLCG_Number", slcgNumber);

                        cmd.Parameters.AddWithValue("@REASON", ddlReason.SelectedValue);
                        cmd.Parameters.AddWithValue("@STATION", currentStation);
                        cmd.Parameters.AddWithValue("@BASE", txtBase.Text);
                        cmd.Parameters.AddWithValue("@IN_OUT", ddlInOut.SelectedValue);
                        cmd.Parameters.AddWithValue("@IN_Out_Date", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@IN_OUT_TIME", DateTime.Now.ToString("HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@REMARKS", txtRemarks.Text.Trim());
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage($"Record submitted successfully! ID Type: {slcgIdType}, Reason: {ddlReason.SelectedValue}, IN/OUT: {ddlInOut.SelectedValue}, Recorded By: {createdBy}", "success");

                // After successful submission, refresh the gate movement history
                if (!string.IsNullOrEmpty(txtNIC.Text))
                {
                    SearchGateMovementByNIC(txtNIC.Text);
                }

                // Clear only the movement entry fields, keep personnel info
                txtRemarks.Text = "";
                ddlReason.SelectedIndex = 0;
                ddlInOut.SelectedIndex = 0;
                txtSearchNIC.Text = "";
                txtSearchNIC.Focus();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
            txtSearchNIC.Focus();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
            ShowMessage("Form has been reset.", "info");
            txtSearchNIC.Focus();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllFields();
            ShowMessage("All fields cleared.", "info");
            txtSearchNIC.Focus();
        }

        private void ClearPersonalInfoFields()
        {
            txtOfficialNumber.Text = "";
            txtSLCGIDType.Text = "";
            txtSLCGNumber.Text = "";
            txtNIC.Text = "";
            txtRankRate.Text = "";
            txtInitial.Text = "";
            txtSurname.Text = "";
            txtFullName.Text = "";
            txtBase.Text = "";
            txtPresentStation.Text = "";
            txtBranch.Text = "";
            txtGender.Text = "";
            txtContactNumber.Text = "";
            txtTNumber.Text = "";
            txtPresentAddress.Text = "";
            txtPermanentAddress.Text = "";
            SetDefaultPhoto();
        }

        private void ClearGateMovementFields()
        {
            txtStation.Text = "";
            txtLastDate.Text = "";
            txtLastStatus.Text = "";
            txtLastTime.Text = "";
        }

        private void ClearForm()
        {
            ClearPersonalInfoFields();
            ClearGateMovementFields();
            txtRemarks.Text = "";
            txtSearchNIC.Text = "";
            ddlReason.SelectedIndex = 0;
            ddlInOut.SelectedIndex = 0;
        }

        private void ClearAllFields()
        {
            ClearForm();
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = $"alert alert-{type} w-100";
            lblMessage.Visible = true;

            if (type != "danger")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "HideMessage",
                    "setTimeout(function(){ var msg = document.getElementById('" + lblMessage.ClientID + "'); if(msg) msg.style.display='none'; }, 5000);", true);
            }
        }
    }
}