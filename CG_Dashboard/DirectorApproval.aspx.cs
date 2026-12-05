using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Drawing;
using System.IO;
using System.Web.UI.HtmlControls;
using QRCoder;

namespace CG_Dashboard
{
    public partial class DirectorApproval : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strconHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null && Request.QueryString["Ref"] != null)
                {
                    string formID = Request.QueryString["ID"].ToString();
                    string msgRefID = Request.QueryString["Ref"].ToString();

                    hdnFormID.Value = formID;
                    hdnMSG_RefID.Value = msgRefID;

                    LoadApplicationDetails(formID);
                    divListView.Visible = false;
                    divGrid.Visible = false;
                    divApplicationView.Visible = true;
                }
                else
                {
                    LoadPendingApprovals();
                    divListView.Visible = true;
                    divGrid.Visible = true;
                    divApplicationView.Visible = false;
                }
            }
            else
            {
                // Handle signature preview on postback
                if (fuPersonSignature.HasFile)
                {
                    ShowUploadedSignature(fuPersonSignature, imgPersonSignature, divPersonSignaturePlaceholder);
                }
                if (fuIssuerSignature.HasFile)
                {
                    ShowUploadedSignature(fuIssuerSignature, imgIssuerSignature, divIssuerSignaturePlaceholder);
                }
            }
        }

        private void ShowUploadedSignature(FileUpload fu, System.Web.UI.WebControls.Image img, HtmlGenericControl placeholder)
        {
            if (fu.HasFile && fu.PostedFile.ContentLength > 0)
            {
                try
                {
                    byte[] imageData = GetImageBytes(fu);
                    if (imageData != null && imageData.Length > 0)
                    {
                        string base64String = Convert.ToBase64String(imageData);
                        img.ImageUrl = "data:image/jpeg;base64," + base64String;
                        img.Visible = true;
                        placeholder.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error displaying uploaded signature: " + ex.Message);
                }
            }
        }

        private void LoadPendingApprovals()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"
                        SELECT ID, MSG_RefID, Surname, OtherNames, RankRate, 
                               OfficialNumber, NationalIdentityCardNo,
                               CommandingOfficerStatus, CommandingOfficerDate
                        FROM CG_IdentityCard 
                        WHERE CurrentStage = 'Director'
                        ORDER BY ID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        con.Close();

                        gvPendingApprovals.DataSource = dt;
                        gvPendingApprovals.DataBind();

                        if (dt.Rows.Count == 0)
                        {
                            ShowMessage("No pending approvals found.", "info");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading pending approvals: " + ex.Message, "danger");
            }
        }

        private void LoadApplicationDetails(string formID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"SELECT * FROM CG_IdentityCard WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(formID));
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            hdnFormID.Value = dr["ID"].ToString();
                            hdnMSG_RefID.Value = dr["MSG_RefID"].ToString();
                            hdnPersonNIC.Value = dr["NationalIdentityCardNo"]?.ToString();

                            string stage = dr["CurrentStage"]?.ToString();
                            SetStatusLabel(stage);

                            // SECTION A - Read Only
                            txtSurname.Text = dr["Surname"]?.ToString();
                            txtOtherNames.Text = dr["OtherNames"]?.ToString();
                            txtRankRate.Text = dr["RankRate"]?.ToString();
                            txtOfficialNumber.Text = dr["OfficialNumber"]?.ToString();
                            txtHeight.Text = dr["Height"]?.ToString();
                            txtColorEyes.Text = dr["ColorOfEyes"]?.ToString();
                            txtColorHair.Text = dr["ColorOfHair"]?.ToString();

                            if (dr["DateOfBirth"] != DBNull.Value)
                                txtDateOfBirth.Text = Convert.ToDateTime(dr["DateOfBirth"]).ToString("yyyy-MM-dd");

                            txtNavalID.Text = dr["NavalIdentityCardNo"]?.ToString();
                            txtBloodGroup.Text = dr["BloodGroup"]?.ToString();
                            txtIdentificationMark.Text = dr["IdentificationMark"]?.ToString();
                            txtNationalID.Text = dr["NationalIdentityCardNo"]?.ToString();
                            txtOldID.Text = dr["OldIdentityCardNo"]?.ToString();
                            txtReason.Text = dr["ReasonForApplying"]?.ToString();
                            txtReasonPayment.Text = dr["ReasonForPayment"]?.ToString();
                            txtRecommendationIssue.Text = dr["RecommendationOnIssue"]?.ToString();
                            txtShipEstablishment.Text = dr["ShipEstablishment"]?.ToString();

                            if (dr["DivisionalOfficerDate"] != DBNull.Value)
                                txtDivisionalDate.Text = Convert.ToDateTime(dr["DivisionalOfficerDate"]).ToString("yyyy-MM-dd");

                            if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
                            {
                                LoadPersonPhoto(hdnPersonNIC.Value);
                                LoadPersonPhotoForApproval(hdnPersonNIC.Value);
                            }

                            LoadExistingImages(Convert.ToInt32(formID));

                            // SECTION B - Read Only
                            if (dr["CommandingOfficerID"] != DBNull.Value)
                            {
                                string coID = dr["CommandingOfficerID"].ToString();
                                LoadCommandingOfficerDetails(coID);
                            }

                            lblCORecommendation.Text = dr["CommandingOfficerStatus"]?.ToString() ?? "Not Recommended";
                            txtCOComments.Text = dr["CommandingOfficerRecommendation"]?.ToString();

                            if (dr["CommandingOfficerDate"] != DBNull.Value)
                                lblCODate.Text = Convert.ToDateTime(dr["CommandingOfficerDate"]).ToString("yyyy-MM-dd");

                            // SECTION C - Editable
                            if (dr["NewIdentityCardIssueDate"] != DBNull.Value)
                                txtNewIssueDate.Text = Convert.ToDateTime(dr["NewIdentityCardIssueDate"]).ToString("yyyy-MM-dd");

                            if (dr["NewIdentityCardValidTill"] != DBNull.Value)
                                txtValidTill.Text = Convert.ToDateTime(dr["NewIdentityCardValidTill"]).ToString("yyyy-MM-dd");

                            txtCG204ANumber.Text = dr["CG204ACardNumber"]?.ToString();
                            txtOtherInfo.Text = dr["AnyOtherInfo"]?.ToString();

                            if (dr["DirectorDate"] != DBNull.Value)
                                txtDirectorDate.Text = Convert.ToDateTime(dr["DirectorDate"]).ToString("yyyy-MM-dd");

                            string coStatus = dr["CommandingOfficerStatus"]?.ToString();
                            if (!string.IsNullOrEmpty(coStatus))
                            {
                                if (coStatus == "Recommended")
                                {
                                    lblCORecommendation.ForeColor = System.Drawing.Color.Green;
                                }
                                else if (coStatus == "Rejected")
                                {
                                    lblCORecommendation.ForeColor = System.Drawing.Color.Red;
                                }
                            }

                            GenerateQRCode(dr["NationalIdentityCardNo"]?.ToString());

                            if (string.IsNullOrEmpty(txtDirectorDate.Text))
                            {
                                txtDirectorDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            }
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading application details: " + ex.Message, "danger");
            }
        }

        private void LoadExistingImages(int formID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = "SELECT PersonPhoto, PersonSignature, IssuerSignature, QRCode, QRCodeText FROM CG_IdentityCard WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", formID);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            if (dr["PersonPhoto"] != DBNull.Value && dr["PersonPhoto"] != null)
                            {
                                byte[] imageData = (byte[])dr["PersonPhoto"];
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    imgPersonPhotoApproval.ImageUrl = "data:image/jpeg;base64," + base64String;
                                    imgPersonPhotoApproval.Visible = true;
                                    divPersonPhotoPlaceholder.Visible = false;
                                }
                            }

                            if (dr["PersonSignature"] != DBNull.Value && dr["PersonSignature"] != null)
                            {
                                byte[] imageData = (byte[])dr["PersonSignature"];
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    imgPersonSignature.ImageUrl = "data:image/jpeg;base64," + base64String;
                                    imgPersonSignature.Visible = true;
                                    divPersonSignaturePlaceholder.Visible = false;
                                }
                            }

                            if (dr["IssuerSignature"] != DBNull.Value && dr["IssuerSignature"] != null)
                            {
                                byte[] imageData = (byte[])dr["IssuerSignature"];
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    imgIssuerSignature.ImageUrl = "data:image/jpeg;base64," + base64String;
                                    imgIssuerSignature.Visible = true;
                                    divIssuerSignaturePlaceholder.Visible = false;
                                }
                            }

                            if (dr["QRCode"] != DBNull.Value && dr["QRCode"] != null)
                            {
                                byte[] imageData = (byte[])dr["QRCode"];
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    imgQRCode.ImageUrl = "data:image/png;base64," + base64String;
                                    imgQRCode.Visible = true;
                                    divQRPlaceholder.Visible = false;
                                }
                            }

                            if (dr["QRCodeText"] != DBNull.Value)
                            {
                                lblQRText.Text = dr["QRCodeText"].ToString();
                            }
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading images: " + ex.Message);
            }
        }

        private void GenerateQRCode(string nationalID)
        {
            try
            {
                if (string.IsNullOrEmpty(nationalID))
                {
                    imgQRCode.Visible = false;
                    divQRPlaceholder.Visible = true;
                    return;
                }

                string qrData = nationalID.Trim();
                lblQRText.Text = qrData;

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        using (System.Drawing.Bitmap qrBitmap = qrCode.GetGraphic(20))
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                byte[] byteImage = ms.ToArray();
                                string base64String = Convert.ToBase64String(byteImage);
                                imgQRCode.ImageUrl = "data:image/png;base64," + base64String;
                                imgQRCode.Visible = true;
                                divQRPlaceholder.Visible = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error generating QR Code: " + ex.Message);
                imgQRCode.Visible = false;
                divQRPlaceholder.Visible = true;
            }
        }

        private void LoadPersonPhoto(string nationalID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = "SELECT HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @NationalID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NationalID", nationalID);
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

        private void LoadPersonPhotoForApproval(string nationalID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = "SELECT HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @NationalID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NationalID", nationalID);
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        con.Close();

                        if (result != null && result != DBNull.Value)
                        {
                            byte[] imageData = (byte[])result;
                            if (imageData != null && imageData.Length > 0)
                            {
                                string base64String = Convert.ToBase64String(imageData);
                                imgPersonPhotoApproval.ImageUrl = "data:image/jpeg;base64," + base64String;
                                imgPersonPhotoApproval.Visible = true;
                                divPersonPhotoPlaceholder.Visible = false;
                                return;
                            }
                        }
                    }
                }
                imgPersonPhotoApproval.Visible = false;
                divPersonPhotoPlaceholder.Visible = true;
            }
            catch
            {
                imgPersonPhotoApproval.Visible = false;
                divPersonPhotoPlaceholder.Visible = true;
            }
        }

        private void LoadCommandingOfficerDetails(string officerID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strconHRMS))
                {
                    string query = @"SELECT OFFICIAL_NO_Navy, NATIONAL_ID, OCGN_SLCG_number, 
                                   FULL_NAME, RANK_RATE, Station, SLCG_ID_TYPE, HRMS_PHOTO
                            FROM SLCG_Person 
                            WHERE NATIONAL_ID = @OfficerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@OfficerID", officerID);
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

        private void SetStatusLabel(string stage)
        {
            if (string.IsNullOrEmpty(stage))
            {
                lblApplicationStatus.Text = "DRAFT";
                lblApplicationStatus.CssClass = "status-badge status-draft";
                return;
            }

            switch (stage)
            {
                case "Divisional Officer":
                    lblApplicationStatus.Text = "WITH DIVISIONAL OFFICER";
                    lblApplicationStatus.CssClass = "status-badge status-divisional";
                    break;
                case "Commanding Officer":
                    lblApplicationStatus.Text = "WITH COMMANDING OFFICER";
                    lblApplicationStatus.CssClass = "status-badge status-commanding";
                    break;
                case "Director":
                    lblApplicationStatus.Text = "WITH DIRECTOR - PENDING";
                    lblApplicationStatus.CssClass = "status-badge status-director";
                    break;
                case "Approved":
                    lblApplicationStatus.Text = "APPROVED";
                    lblApplicationStatus.CssClass = "status-badge status-approved";
                    break;
                case "Rejected":
                    lblApplicationStatus.Text = "REJECTED";
                    lblApplicationStatus.CssClass = "status-badge status-rejected";
                    break;
                default:
                    lblApplicationStatus.Text = stage.ToUpper();
                    lblApplicationStatus.CssClass = "status-badge";
                    break;
            }
        }

        private byte[] GetImageBytes(FileUpload fileUpload)
        {
            if (fileUpload.HasFile && fileUpload.PostedFile.ContentLength > 0)
            {
                using (Stream stream = fileUpload.PostedFile.InputStream)
                {
                    byte[] bytes = new byte[stream.Length];
                    stream.Read(bytes, 0, (int)stream.Length);
                    return bytes;
                }
            }
            return null;
        }

        private byte[] GetPersonPhotoBytes()
        {
            try
            {
                if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
                {
                    using (SqlConnection con = new SqlConnection(strconHRMS))
                    {
                        string query = "SELECT HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @NationalID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@NationalID", hdnPersonNIC.Value.Trim());
                            con.Open();
                            object result = cmd.ExecuteScalar();
                            con.Close();

                            if (result != null && result != DBNull.Value)
                            {
                                return (byte[])result;
                            }
                        }
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        protected void gvPendingApprovals_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Review")
            {
                string[] args = e.CommandArgument.ToString().Split('|');
                string formID = args[0];
                string msgRefID = args[1];

                Response.Redirect("DirectorApproval.aspx?ID=" + formID + "&Ref=" + msgRefID);
            }
        }

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            Response.Redirect("DirectorApproval.aspx");
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlApproval.SelectedValue))
                {
                    ShowMessage("Please select approval status.", "warning");
                    return;
                }

                if (ddlApproval.SelectedValue != "Approved")
                {
                    ShowMessage("Please select 'Approved' to approve this application.", "warning");
                    return;
                }

                SubmitApproval("Approved");
            }
            catch (Exception ex)
            {
                ShowMessage("Error approving application: " + ex.Message, "danger");
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlApproval.SelectedValue))
                {
                    ShowMessage("Please select approval status.", "warning");
                    return;
                }

                if (ddlApproval.SelectedValue != "Not Approved")
                {
                    ShowMessage("Please select 'Not Approved' to reject this application.", "warning");
                    return;
                }

                SubmitApproval("Rejected");
            }
            catch (Exception ex)
            {
                ShowMessage("Error rejecting application: " + ex.Message, "danger");
            }
        }

        // ===== FIXED SUBMIT APPROVAL WITH EXPLICIT SQLDBTYPE =====
        private void SubmitApproval(string status)
        {
            // Validate required fields
            if (string.IsNullOrEmpty(txtNewIssueDate.Text) && status == "Approved")
            {
                ShowMessage("Please enter Issue Date.", "warning");
                return;
            }

            if (string.IsNullOrEmpty(txtValidTill.Text) && status == "Approved")
            {
                ShowMessage("Please enter Valid Till date.", "warning");
                return;
            }

            if (string.IsNullOrEmpty(txtCG204ANumber.Text) && status == "Approved")
            {
                ShowMessage("Please enter CG 204/A Card Number.", "warning");
                return;
            }

            string finalStage = (status == "Approved") ? "Approved" : "Rejected";

            // Get images
            byte[] personPhoto = GetPersonPhotoBytes();
            byte[] personSignature = GetImageBytes(fuPersonSignature);
            byte[] issuerSignature = GetImageBytes(fuIssuerSignature);

            // Generate QR Code with NationalID only
            byte[] qrCodeBytes = null;
            string qrText = "";
            if (!string.IsNullOrEmpty(hdnPersonNIC.Value))
            {
                qrText = hdnPersonNIC.Value.Trim();
                try
                {
                    using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                    {
                        QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                        using (QRCode qrCode = new QRCode(qrCodeData))
                        {
                            using (System.Drawing.Bitmap qrBitmap = qrCode.GetGraphic(20))
                            {
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                    qrCodeBytes = ms.ToArray();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("QR Code generation error: " + ex.Message);
                }
            }

            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                // Use stored procedure with explicit parameter types
                using (SqlCommand cmd = new SqlCommand("sp_UpdateIdentityCardApproval", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters with explicit SqlDbType
                    cmd.Parameters.Add("@FormID", SqlDbType.Int).Value = Convert.ToInt32(hdnFormID.Value);

                    // Date parameters
                    if (!string.IsNullOrEmpty(txtNewIssueDate.Text))
                        cmd.Parameters.Add("@IssueDate", SqlDbType.Date).Value = DateTime.Parse(txtNewIssueDate.Text);
                    else
                        cmd.Parameters.Add("@IssueDate", SqlDbType.Date).Value = DBNull.Value;

                    if (!string.IsNullOrEmpty(txtValidTill.Text))
                        cmd.Parameters.Add("@ValidTill", SqlDbType.Date).Value = DateTime.Parse(txtValidTill.Text);
                    else
                        cmd.Parameters.Add("@ValidTill", SqlDbType.Date).Value = DBNull.Value;

                    // String parameters
                    cmd.Parameters.Add("@CG204A", SqlDbType.VarChar, 50).Value = txtCG204ANumber.Text ?? "";
                    cmd.Parameters.Add("@OtherInfo", SqlDbType.VarChar, 500).Value = txtOtherInfo.Text ?? "";
                    cmd.Parameters.Add("@Approval", SqlDbType.VarChar, 20).Value = status;

                    if (!string.IsNullOrEmpty(txtDirectorDate.Text))
                        cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = DateTime.Parse(txtDirectorDate.Text);
                    else
                        cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = DateTime.Now;

                    cmd.Parameters.Add("@Stage", SqlDbType.VarChar, 20).Value = finalStage;

                    // ===== BINARY PARAMETERS WITH EXPLICIT SqlDbType =====
                    // PersonPhoto
                    SqlParameter paramPersonPhoto = new SqlParameter("@PersonPhoto", SqlDbType.VarBinary, -1);
                    if (personPhoto != null && personPhoto.Length > 0)
                        paramPersonPhoto.Value = personPhoto;
                    else
                        paramPersonPhoto.Value = DBNull.Value;
                    cmd.Parameters.Add(paramPersonPhoto);

                    // PersonSignature
                    SqlParameter paramPersonSignature = new SqlParameter("@PersonSignature", SqlDbType.VarBinary, -1);
                    if (personSignature != null && personSignature.Length > 0)
                        paramPersonSignature.Value = personSignature;
                    else
                        paramPersonSignature.Value = DBNull.Value;
                    cmd.Parameters.Add(paramPersonSignature);

                    // IssuerSignature
                    SqlParameter paramIssuerSignature = new SqlParameter("@IssuerSignature", SqlDbType.VarBinary, -1);
                    if (issuerSignature != null && issuerSignature.Length > 0)
                        paramIssuerSignature.Value = issuerSignature;
                    else
                        paramIssuerSignature.Value = DBNull.Value;
                    cmd.Parameters.Add(paramIssuerSignature);

                    // QRCode
                    SqlParameter paramQRCode = new SqlParameter("@QRCode", SqlDbType.VarBinary, -1);
                    if (qrCodeBytes != null && qrCodeBytes.Length > 0)
                        paramQRCode.Value = qrCodeBytes;
                    else
                        paramQRCode.Value = DBNull.Value;
                    cmd.Parameters.Add(paramQRCode);

                    // QRCodeText
                    cmd.Parameters.Add("@QRCodeText", SqlDbType.VarChar, 200).Value = qrText ?? "";

                    // Execute and get result
                    object result = cmd.ExecuteScalar();
                    int rowsAffected = result != null ? Convert.ToInt32(result) : 0;

                    if (rowsAffected == 0)
                    {
                        throw new Exception("No rows were updated. The application may have been already processed.");
                    }
                }

                // Update Workflow Status
                string updateWorkflowQuery = @"UPDATE CG_AuthorizationWorkflow 
                                             SET Status = 'Completed', Comments = @Comments
                                             WHERE MSG_RefID = @MSG_RefID AND Status = 'Pending'";

                using (SqlCommand cmd = new SqlCommand(updateWorkflowQuery, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                    cmd.Parameters.AddWithValue("@Comments", "Application " + status.ToLower());
                    cmd.ExecuteNonQuery();
                }

                // Update Inbox Status
                string updateInbox = "UPDATE INBOX SET MSG_Status = 'completed' WHERE FormID = @FormID AND MSG_Type = 'IDENTITY CARD'";
                using (SqlCommand cmd = new SqlCommand(updateInbox, con))
                {
                    cmd.Parameters.AddWithValue("@FormID", Convert.ToInt32(hdnFormID.Value));
                    cmd.ExecuteNonQuery();
                }

                // Create workflow entry for completion
                string currentUser = Session["NIC_Number"]?.ToString() ?? "Director";
                string workflowQuery = @"INSERT INTO CG_AuthorizationWorkflow 
                                       (MSG_RefID, FormID, FromOfficerID, ToOfficerID, ActionType, ActionDate, Status, Comments)
                                       VALUES (@MSG_RefID, @FormID, @FromOfficer, @ToOfficer, @Action, @Date, 'Completed', @Comments)";

                using (SqlCommand cmd = new SqlCommand(workflowQuery, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", hdnMSG_RefID.Value);
                    cmd.Parameters.AddWithValue("@FormID", Convert.ToInt32(hdnFormID.Value));
                    cmd.Parameters.AddWithValue("@FromOfficer", currentUser);
                    cmd.Parameters.AddWithValue("@ToOfficer", "Director");
                    cmd.Parameters.AddWithValue("@Action", status);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Comments", "Final decision: " + status);
                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }

            ShowMessage("✓ Application " + status.ToLower() + " successfully!", "success");
            Response.AddHeader("REFRESH", "2;URL=DirectorApproval.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}