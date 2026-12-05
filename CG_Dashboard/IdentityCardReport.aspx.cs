using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;

namespace CG_Dashboard
{
    public partial class IdentityCardReport : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strconHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null)
                {
                    int cardId;
                    if (!int.TryParse(Request.QueryString["ID"], out cardId) || cardId <= 0)
                        cardId = 0;
                    string reference;
                    if (cardId > 0)
                    {
                        using (var con = new SqlConnection(strcon))
                        using (var cmd = new SqlCommand("SELECT MSG_RefID FROM dbo.CG_IdentityCard WHERE ID = @ID", con))
                        {
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = cardId;
                            con.Open();
                            reference = Convert.ToString(cmd.ExecuteScalar());
                        }
                    }
                    else reference = null;
                    RedirectToPrinting(reference);
                }
                else
                {
                    RedirectToPrinting(null);
                }
            }
        }

        private void RedirectToPrinting(string reference)
        {
            string url = "~/IDCard_Printing.aspx";
            if (!string.IsNullOrWhiteSpace(reference)) url += "?ref=" + Server.UrlEncode(reference);
            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void LoadReportData(string formID)
        {
            try
            {
                // Get Identity Card Data
                DataTable dtCardData = GetIdentityCardData(formID);

                // Get Personnel Data
                DataTable dtPersonData = GetPersonnelData(dtCardData);

                // Clear existing data sources
                ReportViewer1.LocalReport.DataSources.Clear();

                // Set report path
                string reportPath = Server.MapPath("~/Reports/IdentityCardReport.rdlc");
                ReportViewer1.LocalReport.ReportPath = reportPath;

                // Add Data Sources
                ReportDataSource rdsCard = new ReportDataSource("IdentityCardDataSet", dtCardData);
                ReportDataSource rdsPerson = new ReportDataSource("PersonnelDataSet", dtPersonData);

                ReportViewer1.LocalReport.DataSources.Add(rdsCard);
                ReportViewer1.LocalReport.DataSources.Add(rdsPerson);

                // Set parameters
                ReportParameter[] parameters = new ReportParameter[]
                {
                    new ReportParameter("PrintDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm")),
                    new ReportParameter("ReportTitle", "Sri Lanka Coast Guard - Identity Card"),
                    new ReportParameter("CompanyName", "Sri Lanka Coast Guard"),
                    new ReportParameter("LogoPath", Server.MapPath("~/images/cg-logo.png"))
                };
                ReportViewer1.LocalReport.SetParameters(parameters);

                // Refresh the report
                ReportViewer1.LocalReport.Refresh();

                // Set status
                lblStatus.Text = "APPROVED";
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading report: " + ex.Message, "danger");
            }
        }

        private DataTable GetIdentityCardData(string formID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = @"SELECT 
                                    ID, MSG_RefID, Surname, OtherNames, RankRate, 
                                    OfficialNumber, NationalIdentityCardNo, BloodGroup,
                                    DateOfBirth, Height, ColorOfEyes, ColorOfHair,
                                    IdentificationMark, ShipEstablishment, 
                                    NewIdentityCardIssueDate, NewIdentityCardValidTill,
                                    CG204ACardNumber, AnyOtherInfo, CommandingOfficerStatus,
                                    DirectorApproval, CommandingOfficerRecommendation
                                    FROM CG_IdentityCard 
                                    WHERE ID = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(formID));
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        con.Close();
                    }
                }

                // Add computed columns
                dt.Columns.Add("CardNumber", typeof(string));
                dt.Columns.Add("FullName", typeof(string));
                dt.Columns.Add("Age", typeof(int));

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    row["CardNumber"] = "SL-CG-" + formID.PadLeft(6, '0');
                    row["FullName"] = row["Surname"].ToString() + " " + row["OtherNames"].ToString();

                    if (row["DateOfBirth"] != DBNull.Value)
                    {
                        DateTime dob = Convert.ToDateTime(row["DateOfBirth"]);
                        row["Age"] = DateTime.Now.Year - dob.Year;
                        if (DateTime.Now < dob.AddYears((int)row["Age"])) row["Age"] = (int)row["Age"] - 1;
                    }
                    else
                    {
                        row["Age"] = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading identity card data: " + ex.Message);
            }
            return dt;
        }

        private DataTable GetPersonnelData(DataTable cardData)
        {
            DataTable dt = new DataTable();
            try
            {
                if (cardData.Rows.Count > 0)
                {
                    string nationalID = cardData.Rows[0]["NationalIdentityCardNo"].ToString();
                    if (!string.IsNullOrEmpty(nationalID))
                    {
                        using (SqlConnection con = new SqlConnection(strconHRMS))
                        {
                            string query = @"SELECT 
                                            OFFICIAL_NO_Navy, NATIONAL_ID, OCGN_SLCG_number,
                                            FULL_NAME, RANK_RATE, BASE, Station,
                                            BLOOD_GROUP, HEIGHT, DATE_OF_BIRTH, 
                                            HRMS_PHOTO, IdentificationMarks
                                            FROM SLCG_Person 
                                            WHERE NATIONAL_ID = @NationalID";

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@NationalID", nationalID);
                                con.Open();
                                SqlDataAdapter da = new SqlDataAdapter(cmd);
                                da.Fill(dt);
                                con.Close();
                            }
                        }

                        // Add photo as base64 string
                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            if (row["HRMS_PHOTO"] != DBNull.Value && row["HRMS_PHOTO"] != null)
                            {
                                byte[] imageData = (byte[])row["HRMS_PHOTO"];
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    dt.Columns.Add("PhotoBase64", typeof(string));
                                    row["PhotoBase64"] = "data:image/jpeg;base64," + base64String;
                                }
                                else
                                {
                                    dt.Columns.Add("PhotoBase64", typeof(string));
                                    row["PhotoBase64"] = "";
                                }
                            }
                            else
                            {
                                dt.Columns.Add("PhotoBase64", typeof(string));
                                dt.Rows[0]["PhotoBase64"] = "";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading personnel data: " + ex.Message);
            }
            return dt;
        }

        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;

                byte[] bytes = ReportViewer1.LocalReport.Render(
                    "PDF",
                    null,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=IdentityCard_" + hdnFormID.Value + ".pdf");
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting PDF: " + ex.Message, "danger");
            }
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;

                byte[] bytes = ReportViewer1.LocalReport.Render(
                    "Excel",
                    null,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);

                Response.Clear();
                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", "attachment; filename=IdentityCard_" + hdnFormID.Value + ".xls");
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting Excel: " + ex.Message, "danger");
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
