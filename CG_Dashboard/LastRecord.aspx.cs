using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class LastRecord : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLastRecord();
                LoadRecentHistory();
                lblLastUpdate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        private void LoadLastRecord()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"SELECT TOP 1 
                                    NIC_Number, 
                                    NAME_initial, 
                                    SurName, 
                                    Other_Name, 
                                    Rank_Rate, 
                                    Navy_Official_Number,
                                    SLCG_ID_Type,
                                    SLCG_Number,
                                    REASON, 
                                    STATION,
                                    BASE,
                                    IN_OUT, 
                                    IN_Out_Date, 
                                    IN_OUT_TIME, 
                                    REMARKS,
                                    CreatedBy
                                   FROM IN_OUT 
                                   ORDER BY RID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lblNICNumber.Text = reader["NIC_Number"]?.ToString() ?? "---";

                            string nameInitial = reader["NAME_initial"]?.ToString() ?? "";
                            string surName = reader["SurName"]?.ToString() ?? "";
                            string otherName = reader["Other_Name"]?.ToString() ?? "";
                            string fullName = (nameInitial + " " + surName + " " + otherName).Trim();
                            lblFullName.Text = string.IsNullOrEmpty(fullName) ? "---" : fullName;

                            lblOFFNumber.Text = reader["Navy_Official_Number"]?.ToString() ?? "---";
                            lblRankRate.Text = reader["Rank_Rate"]?.ToString() ?? "---";
                            lblOFFNumberType.Text = reader["SLCG_ID_Type"]?.ToString() ?? "---";
                            lblSLCGNumber.Text = reader["SLCG_Number"]?.ToString() ?? "---";
                            lblStation.Text = reader["STATION"]?.ToString() ?? "---";
                            lblBase.Text = reader["BASE"]?.ToString() ?? "---";
                            lblReason.Text = reader["REASON"]?.ToString() ?? "---";

                            if (reader["IN_Out_Date"] != DBNull.Value)
                            {
                                DateTime dateValue = Convert.ToDateTime(reader["IN_Out_Date"]);
                                lblDate.Text = dateValue.ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                lblDate.Text = "---";
                            }

                            if (reader["IN_OUT_TIME"] != DBNull.Value)
                            {
                                if (reader["IN_OUT_TIME"] is TimeSpan)
                                {
                                    TimeSpan timeValue = (TimeSpan)reader["IN_OUT_TIME"];
                                    lblTime.Text = DateTime.Today.Add(timeValue).ToString("hh:mm:ss tt");
                                }
                                else
                                {
                                    lblTime.Text = reader["IN_OUT_TIME"].ToString();
                                }
                            }
                            else
                            {
                                lblTime.Text = "---";
                            }

                            lblRemarks.Text = reader["REMARKS"]?.ToString() ?? "---";
                            lblCreatedBy.Text = reader["CreatedBy"]?.ToString() ?? "---";

                            Session["LastInOutStatus"] = reader["IN_OUT"]?.ToString() ?? "";
                            LoadUserPhoto(reader["NIC_Number"]?.ToString());
                        }
                        else
                        {
                            ShowNoDataMessage();
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void LoadUserPhoto(string nicNumber)
        {
            try
            {
                if (!string.IsNullOrEmpty(nicNumber) && nicNumber != "---" && nicNumber != "No records found")
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string photoQuery = @"SELECT TOP 1 HRMS_PHOTO FROM SLCG_Person WHERE NATIONAL_ID = @NIC";
                        using (SqlCommand cmd = new SqlCommand(photoQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@NIC", nicNumber);
                            conn.Open();
                            object photoObj = cmd.ExecuteScalar();

                            if (photoObj != DBNull.Value && photoObj != null)
                            {
                                byte[] imageData = (byte[])photoObj;
                                if (imageData != null && imageData.Length > 0)
                                {
                                    string base64String = Convert.ToBase64String(imageData);
                                    imgUserPhoto.ImageUrl = "data:image/jpeg;base64," + base64String;
                                    imgUserPhoto.Visible = true;
                                    litDefaultPhoto.Visible = false;
                                    return;
                                }
                            }
                            ShowDefaultPhoto();
                        }
                    }
                }
                else
                {
                    ShowDefaultPhoto();
                }
            }
            catch
            {
                ShowDefaultPhoto();
            }
        }

        private void ShowDefaultPhoto()
        {
            imgUserPhoto.Visible = false;
            litDefaultPhoto.Visible = true;
        }

        private void ShowNoDataMessage()
        {
            lblNICNumber.Text = "No records found";
            lblFullName.Text = "---";
            lblOFFNumber.Text = "---";
            lblRankRate.Text = "---";
            lblOFFNumberType.Text = "---";
            lblSLCGNumber.Text = "---";
            lblStation.Text = "---";
            lblBase.Text = "---";
            lblReason.Text = "---";
            lblDate.Text = "---";
            lblTime.Text = "---";
            lblRemarks.Text = "---";
            lblCreatedBy.Text = "---";
            Session["LastInOutStatus"] = "";
            ShowDefaultPhoto();
        }

        private void ShowErrorMessage(string error)
        {
            lblNICNumber.Text = "Error";
            lblFullName.Text = "---";
            lblOFFNumber.Text = "---";
            lblRankRate.Text = "---";
            lblOFFNumberType.Text = "---";
            lblSLCGNumber.Text = "---";
            lblStation.Text = "---";
            lblBase.Text = "---";
            lblReason.Text = "---";
            lblDate.Text = "---";
            lblTime.Text = "---";
            lblRemarks.Text = "---";
            lblCreatedBy.Text = "---";
            Session["LastInOutStatus"] = "";
            ShowDefaultPhoto();
        }

        private void LoadRecentHistory()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"SELECT TOP 10 
                                    CONVERT(varchar, IN_Out_Date, 23) AS IN_Out_Date,
                                    CASE 
                                        WHEN IN_OUT_TIME IS NOT NULL THEN 
                                            CONVERT(varchar, IN_OUT_TIME, 108)
                                        ELSE NULL 
                                    END AS IN_OUT_TIME,
                                    IN_OUT,
                                    Navy_Official_Number,
                                    SLCG_Number,
                                    NAME_initial,
                                    SurName,
                                    Rank_Rate,
                                    STATION,
                                    REASON
                                   FROM IN_OUT 
                                   ORDER BY RID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);

                    gvRecentHistory.DataSource = dt;
                    gvRecentHistory.DataBind();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }

        protected string GetStatusClass()
        {
            string status = Session["LastInOutStatus"]?.ToString() ?? "";
            if (status == "IN") return "status-in";
            if (status == "OUT") return "status-out";
            return "";
        }

        protected string GetStatusIcon()
        {
            string status = Session["LastInOutStatus"]?.ToString() ?? "";
            if (status == "IN") return "fas fa-sign-in-alt";
            if (status == "OUT") return "fas fa-sign-out-alt";
            return "fas fa-circle";
        }

        protected string GetStatusText()
        {
            string status = Session["LastInOutStatus"]?.ToString() ?? "";
            if (status == "IN") return "PERSON ENTERED";
            if (status == "OUT") return "PERSON EXITED";
            return "NO DATA";
        }
    }
}