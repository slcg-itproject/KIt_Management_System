using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CG_Dashboard
{
    public partial class IdentityCardPrint : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strconHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null)
                {
                    string formID = Request.QueryString["ID"].ToString();
                    hdnFormID.Value = formID;
                    LoadCardData(formID);
                }
                else
                {
                    ShowMessage("No card selected for printing.", "warning");
                }
            }
        }

        private void LoadCardData(string formID)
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
                            hdnMSG_RefID.Value = dr["MSG_RefID"]?.ToString();
                            string personNIC = dr["NationalIdentityCardNo"]?.ToString();

                            // Front Side Data
                            lblSurname.Text = dr["Surname"]?.ToString();
                            lblOtherNames.Text = dr["OtherNames"]?.ToString();
                            lblRankRate.Text = dr["RankRate"]?.ToString();
                            lblOfficialNumber.Text = dr["OfficialNumber"]?.ToString();
                            lblNationalID.Text = dr["NationalIdentityCardNo"]?.ToString();
                            lblBloodGroup.Text = dr["BloodGroup"]?.ToString();

                            if (dr["DateOfBirth"] != DBNull.Value)
                                lblDateOfBirth.Text = Convert.ToDateTime(dr["DateOfBirth"]).ToString("yyyy-MM-dd");

                            lblHeight.Text = dr["Height"]?.ToString();
                            lblColorEyes.Text = dr["ColorOfEyes"]?.ToString();
                            lblColorHair.Text = dr["ColorOfHair"]?.ToString();

                            // Card Details
                            lblCardNumber.Text = "SL-CG-" + dr["ID"]?.ToString().PadLeft(6, '0');

                            if (dr["NewIdentityCardIssueDate"] != DBNull.Value)
                                lblIssueDate.Text = Convert.ToDateTime(dr["NewIdentityCardIssueDate"]).ToString("yyyy-MM-dd");

                            if (dr["NewIdentityCardValidTill"] != DBNull.Value)
                                lblValidTill.Text = Convert.ToDateTime(dr["NewIdentityCardValidTill"]).ToString("yyyy-MM-dd");

                            lblRefNumber.Text = "Ref: " + dr["MSG_RefID"]?.ToString();

                            // Back Side Data
                            lblIdentificationMark.Text = dr["IdentificationMark"]?.ToString();
                            lblShipEstablishment.Text = dr["ShipEstablishment"]?.ToString();
                            lblCG204ANumber.Text = dr["CG204ACardNumber"]?.ToString();
                            lblOtherInfo.Text = dr["AnyOtherInfo"]?.ToString();

                            // Barcode
                            string barcodeData = "SL-CG-" + dr["ID"]?.ToString().PadLeft(6, '0') + "|" + dr["NationalIdentityCardNo"]?.ToString();
                            lblBarcode.Text = barcodeData;
                            lblBarcodeRef.Text = dr["MSG_RefID"]?.ToString();

                            // Print Date
                            lblPrintDate.Text = "Printed: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                            // Status
                            lblStatus.Text = "APPROVED";

                            // Load Person Photo
                            if (!string.IsNullOrEmpty(personNIC))
                            {
                                LoadPersonPhoto(personNIC);
                            }
                        }
                        dr.Close();
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading card data: " + ex.Message, "danger");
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

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("DirectorApproval.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }
    }
}