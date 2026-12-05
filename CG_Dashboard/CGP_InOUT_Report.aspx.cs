using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Linq;

namespace CG_Dashboard
{
    public partial class CGP_InOUT_Report : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetDefaultDates();
                LoadStations();
                LoadReport();
            }
        }

        private void SetDefaultDates()
        {
            if (string.IsNullOrEmpty(txtFromDate.Text))
            {
                txtFromDate.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
            }
            if (string.IsNullOrEmpty(txtToDate.Text))
            {
                txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void LoadStations()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string query = @"SELECT DISTINCT STATION 
                                   FROM IN_OUT 
                                   WHERE STATION IS NOT NULL AND STATION != '' 
                                   ORDER BY STATION";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlStation.Items.Clear();
                    ddlStation.Items.Add(new ListItem("-- All Stations --", ""));

                    if (dt.Rows.Count > 0)
                    {
                        var groupedStations = dt.AsEnumerable()
                            .Select(row => row["STATION"].ToString())
                            .Where(s => !string.IsNullOrEmpty(s))
                            .GroupBy(s => s[0].ToString().ToUpper())
                            .OrderBy(g => g.Key);

                        foreach (var group in groupedStations)
                        {
                            ListItem groupHeader = new ListItem($"── {group.Key} ──", "");
                            groupHeader.Attributes.Add("disabled", "disabled");
                            groupHeader.Attributes.Add("style", "background-color:#f0f0f0; font-weight:bold;");
                            ddlStation.Items.Add(groupHeader);

                            foreach (string station in group.OrderBy(s => s))
                            {
                                ddlStation.Items.Add(new ListItem(station, station));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading stations: " + ex.Message);
                ddlStation.Items.Add(new ListItem("-- All Stations --", ""));
            }
        }

        protected void btnLoadReport_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
            txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtNavyOfficialNumber.Text = "";
            txtNICNumber.Text = "";
            txtRankRate.Text = "";
            txtCreatedBy.Text = "";
            ddlStation.SelectedIndex = 0;
            ddlInOut.SelectedIndex = 0;
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                DataTable dt = GetFilteredData();

                DataTable displayDt = CreateDisplayDataTable(dt);

                gvInOutData.DataSource = displayDt;
                gvInOutData.DataBind();

                UpdateSummary(dt);
                LoadPersonnelSummary(dt);
                LoadDailySummary(dt);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error loading report: " + ex.Message);
            }
        }

        private DataTable GetFilteredData()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(strcon))
            {
                StringBuilder query = new StringBuilder();
                query.Append(@"SELECT RID, NIC_Number, NAME_initial, SurName, Other_Name, Rank_Rate, 
                              Navy_Official_Number, SLCG_ID_Type, SLCG_Number, REASON, STATION, BASE, 
                              IN_OUT, IN_Out_Date, IN_OUT_TIME, REMARKS, CreatedBy, CreatedDate 
                              FROM IN_OUT WHERE 1=1");

                // Add filters
                if (!string.IsNullOrEmpty(txtFromDate.Text))
                {
                    query.Append(" AND IN_Out_Date >= @FromDate");
                }
                if (!string.IsNullOrEmpty(txtToDate.Text))
                {
                    query.Append(" AND IN_Out_Date <= @ToDate");
                }
                if (!string.IsNullOrEmpty(txtNavyOfficialNumber.Text))
                {
                    query.Append(" AND Navy_Official_Number LIKE @NavyOfficialNumber");
                }
                if (!string.IsNullOrEmpty(txtNICNumber.Text))
                {
                    query.Append(" AND NIC_Number LIKE @NICNumber");
                }
                if (!string.IsNullOrEmpty(txtRankRate.Text))
                {
                    query.Append(" AND Rank_Rate LIKE @RankRate");
                }
                if (!string.IsNullOrEmpty(ddlStation.SelectedValue))
                {
                    query.Append(" AND STATION = @Station");
                }
                if (!string.IsNullOrEmpty(ddlInOut.SelectedValue))
                {
                    query.Append(" AND IN_OUT = @InOut");
                }
                if (!string.IsNullOrEmpty(txtCreatedBy.Text))
                {
                    query.Append(" AND CreatedBy LIKE @CreatedBy");
                }

                query.Append(" ORDER BY IN_Out_Date DESC, IN_OUT_TIME DESC");

                using (SqlCommand cmd = new SqlCommand(query.ToString(), conn))
                {
                    if (!string.IsNullOrEmpty(txtFromDate.Text))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", DateTime.Parse(txtFromDate.Text));
                    }
                    if (!string.IsNullOrEmpty(txtToDate.Text))
                    {
                        cmd.Parameters.AddWithValue("@ToDate", DateTime.Parse(txtToDate.Text));
                    }
                    if (!string.IsNullOrEmpty(txtNavyOfficialNumber.Text))
                    {
                        cmd.Parameters.AddWithValue("@NavyOfficialNumber", "%" + txtNavyOfficialNumber.Text + "%");
                    }
                    if (!string.IsNullOrEmpty(txtNICNumber.Text))
                    {
                        cmd.Parameters.AddWithValue("@NICNumber", "%" + txtNICNumber.Text + "%");
                    }
                    if (!string.IsNullOrEmpty(txtRankRate.Text))
                    {
                        cmd.Parameters.AddWithValue("@RankRate", "%" + txtRankRate.Text + "%");
                    }
                    if (!string.IsNullOrEmpty(ddlStation.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@Station", ddlStation.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(ddlInOut.SelectedValue))
                    {
                        cmd.Parameters.AddWithValue("@InOut", ddlInOut.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(txtCreatedBy.Text))
                    {
                        cmd.Parameters.AddWithValue("@CreatedBy", "%" + txtCreatedBy.Text + "%");
                    }

                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private DataTable CreateDisplayDataTable(DataTable sourceDt)
        {
            DataTable displayDt = new DataTable();

            displayDt.Columns.Add("IN_Out_Date", typeof(string));
            displayDt.Columns.Add("IN_OUT_TIME", typeof(string));
            displayDt.Columns.Add("IN_OUT", typeof(string));
            displayDt.Columns.Add("Navy_Official_Number", typeof(string));
            displayDt.Columns.Add("SLCG_ID_Type", typeof(string));
            displayDt.Columns.Add("SLCG_Number", typeof(string));
            displayDt.Columns.Add("NIC_Number", typeof(string));
            displayDt.Columns.Add("NAME_initial", typeof(string));
            displayDt.Columns.Add("SurName", typeof(string));
            displayDt.Columns.Add("Other_Name", typeof(string));
            displayDt.Columns.Add("Rank_Rate", typeof(string));
            displayDt.Columns.Add("STATION", typeof(string));
            displayDt.Columns.Add("BASE", typeof(string));
            displayDt.Columns.Add("REASON", typeof(string));
            displayDt.Columns.Add("REMARKS", typeof(string));
            displayDt.Columns.Add("CreatedBy", typeof(string));
            displayDt.Columns.Add("CreatedDate", typeof(string));

            foreach (DataRow sourceRow in sourceDt.Rows)
            {
                DataRow displayRow = displayDt.NewRow();

                if (sourceRow["IN_Out_Date"] != DBNull.Value)
                {
                    displayRow["IN_Out_Date"] = Convert.ToDateTime(sourceRow["IN_Out_Date"]).ToString("yyyy-MM-dd");
                }
                else
                {
                    displayRow["IN_Out_Date"] = "";
                }

                if (sourceRow["IN_OUT_TIME"] != DBNull.Value)
                {
                    if (sourceRow["IN_OUT_TIME"] is TimeSpan)
                    {
                        TimeSpan timeValue = (TimeSpan)sourceRow["IN_OUT_TIME"];
                        displayRow["IN_OUT_TIME"] = DateTime.Today.Add(timeValue).ToString("hh:mm:ss tt");
                    }
                    else if (sourceRow["IN_OUT_TIME"] is DateTime)
                    {
                        DateTime timeValue = (DateTime)sourceRow["IN_OUT_TIME"];
                        displayRow["IN_OUT_TIME"] = timeValue.ToString("hh:mm:ss tt");
                    }
                    else
                    {
                        displayRow["IN_OUT_TIME"] = sourceRow["IN_OUT_TIME"].ToString();
                    }
                }
                else
                {
                    displayRow["IN_OUT_TIME"] = "";
                }

                displayRow["IN_OUT"] = sourceRow["IN_OUT"].ToString();
                displayRow["Navy_Official_Number"] = sourceRow["Navy_Official_Number"].ToString();
                displayRow["SLCG_ID_Type"] = sourceRow["SLCG_ID_Type"].ToString();
                displayRow["SLCG_Number"] = sourceRow["SLCG_Number"].ToString();
                displayRow["NIC_Number"] = sourceRow["NIC_Number"].ToString();
                displayRow["NAME_initial"] = sourceRow["NAME_initial"].ToString();
                displayRow["SurName"] = sourceRow["SurName"].ToString();
                displayRow["Other_Name"] = sourceRow["Other_Name"].ToString();
                displayRow["Rank_Rate"] = sourceRow["Rank_Rate"].ToString();
                displayRow["STATION"] = sourceRow["STATION"].ToString();
                displayRow["BASE"] = sourceRow["BASE"].ToString();
                displayRow["REASON"] = sourceRow["REASON"].ToString();
                displayRow["REMARKS"] = sourceRow["REMARKS"].ToString();
                displayRow["CreatedBy"] = sourceRow["CreatedBy"].ToString();

                if (sourceRow["CreatedDate"] != DBNull.Value)
                {
                    displayRow["CreatedDate"] = Convert.ToDateTime(sourceRow["CreatedDate"]).ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    displayRow["CreatedDate"] = "";
                }

                displayDt.Rows.Add(displayRow);
            }

            return displayDt;
        }

        private void UpdateSummary(DataTable dt)
        {
            int totalIN = 0;
            int totalOUT = 0;

            foreach (DataRow row in dt.Rows)
            {
                string inOut = row["IN_OUT"].ToString().ToUpper();
                if (inOut == "IN")
                    totalIN++;
                else if (inOut == "OUT")
                    totalOUT++;
            }

            lblTotalIN.Text = totalIN.ToString("N0");
            lblTotalOUT.Text = totalOUT.ToString("N0");
            lblTotalTransactions.Text = dt.Rows.Count.ToString("N0");

            var uniquePersonnel = dt.AsEnumerable()
                                    .Select(row => row["NIC_Number"].ToString())
                                    .Where(x => !string.IsNullOrEmpty(x))
                                    .Distinct()
                                    .Count();
            lblUniquePersonnel.Text = uniquePersonnel.ToString();
        }

        private void LoadPersonnelSummary(DataTable dt)
        {
            DataTable summaryDT = new DataTable();
            summaryDT.Columns.Add("NavyOfficialNumber", typeof(string));
            summaryDT.Columns.Add("SLCGNumber", typeof(string));
            summaryDT.Columns.Add("FullName", typeof(string));
            summaryDT.Columns.Add("NIC_Number", typeof(string));
            summaryDT.Columns.Add("Rank_Rate", typeof(string));
            summaryDT.Columns.Add("Station", typeof(string));
            summaryDT.Columns.Add("TotalIN", typeof(int));
            summaryDT.Columns.Add("TotalOUT", typeof(int));
            summaryDT.Columns.Add("TotalTransactions", typeof(int));
            summaryDT.Columns.Add("LastINDate", typeof(string));
            summaryDT.Columns.Add("LastOUTDate", typeof(string));

            var groupedData = from row in dt.AsEnumerable()
                              group row by new
                              {
                                  NavyOfficialNumber = row["Navy_Official_Number"].ToString(),
                                  SLCGNumber = row["SLCG_Number"].ToString(),
                                  NIC_Number = row["NIC_Number"].ToString(),
                                  Name = (row["NAME_initial"].ToString() + " " + row["SurName"].ToString() + " " + row["Other_Name"].ToString()).Trim(),
                                  Rank_Rate = row["Rank_Rate"].ToString(),
                                  Station = row["STATION"].ToString()
                              } into grp
                              select new
                              {
                                  grp.Key.NavyOfficialNumber,
                                  grp.Key.SLCGNumber,
                                  grp.Key.NIC_Number,
                                  grp.Key.Name,
                                  grp.Key.Rank_Rate,
                                  grp.Key.Station,
                                  TotalIN = grp.Count(x => x["IN_OUT"].ToString().ToUpper() == "IN"),
                                  TotalOUT = grp.Count(x => x["IN_OUT"].ToString().ToUpper() == "OUT"),
                                  LastIN = grp.Where(x => x["IN_OUT"].ToString().ToUpper() == "IN")
                                              .OrderByDescending(x => x["IN_Out_Date"])
                                              .Select(x => Convert.ToDateTime(x["IN_Out_Date"]).ToString("yyyy-MM-dd"))
                                              .FirstOrDefault(),
                                  LastOUT = grp.Where(x => x["IN_OUT"].ToString().ToUpper() == "OUT")
                                               .OrderByDescending(x => x["IN_Out_Date"])
                                               .Select(x => Convert.ToDateTime(x["IN_Out_Date"]).ToString("yyyy-MM-dd"))
                                               .FirstOrDefault()
                              };

            foreach (var item in groupedData)
            {
                string fullName = string.IsNullOrEmpty(item.Name) ? item.NIC_Number : item.Name;
                summaryDT.Rows.Add(item.NavyOfficialNumber, item.SLCGNumber, fullName, item.NIC_Number,
                                  item.Rank_Rate, item.Station, item.TotalIN, item.TotalOUT,
                                  item.TotalIN + item.TotalOUT, item.LastIN, item.LastOUT);
            }

            gvPersonnelSummary.DataSource = summaryDT;
            gvPersonnelSummary.DataBind();
        }

        private void LoadDailySummary(DataTable dt)
        {
            DataTable dailyDT = new DataTable();
            dailyDT.Columns.Add("Date", typeof(string));
            dailyDT.Columns.Add("TotalIN", typeof(int));
            dailyDT.Columns.Add("TotalOUT", typeof(int));
            dailyDT.Columns.Add("TotalTransactions", typeof(int));
            dailyDT.Columns.Add("UniquePersonnel", typeof(int));

            var groupedData = from row in dt.AsEnumerable()
                              where row["IN_Out_Date"] != DBNull.Value
                              group row by Convert.ToDateTime(row["IN_Out_Date"]).ToString("yyyy-MM-dd") into grp
                              select new
                              {
                                  Date = grp.Key,
                                  TotalIN = grp.Count(x => x["IN_OUT"].ToString().ToUpper() == "IN"),
                                  TotalOUT = grp.Count(x => x["IN_OUT"].ToString().ToUpper() == "OUT"),
                                  UniquePersonnel = grp.Select(x => x["NIC_Number"].ToString()).Distinct().Count()
                              };

            foreach (var item in groupedData.OrderByDescending(x => x.Date))
            {
                dailyDT.Rows.Add(item.Date, item.TotalIN, item.TotalOUT,
                                item.TotalIN + item.TotalOUT, item.UniquePersonnel);
            }

            gvDailySummary.DataSource = dailyDT;
            gvDailySummary.DataBind();
        }

        protected void gvInOutData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvInOutData.PageIndex = e.NewPageIndex;
            LoadReport();
        }

        protected void gvPersonnelSummary_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPersonnelSummary.PageIndex = e.NewPageIndex;
            LoadReport();
        }

        protected void gvInOutData_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells.Count > 2)
                {
                    string inOut = e.Row.Cells[2].Text;
                    if (inOut.ToUpper() == "IN")
                    {
                        e.Row.Cells[2].Text = "<span class='status-badge status-in'>IN</span>";
                    }
                    else if (inOut.ToUpper() == "OUT")
                    {
                        e.Row.Cells[2].Text = "<span class='status-badge status-out'>OUT</span>";
                    }
                }
            }
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetFilteredData();
                DataTable displayDt = CreateDisplayDataTable(dt);

                if (displayDt.Rows.Count > 0)
                {
                    string attachment = "attachment; filename=GateInOutReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    string tab = "";
                    foreach (DataColumn dc in displayDt.Columns)
                    {
                        Response.Write(tab + dc.ColumnName);
                        tab = "\t";
                    }
                    Response.Write("\n");

                    foreach (DataRow dr in displayDt.Rows)
                    {
                        tab = "";
                        for (int i = 0; i < displayDt.Columns.Count; i++)
                        {
                            Response.Write(tab + dr[i].ToString());
                            tab = "\t";
                        }
                        Response.Write("\n");
                    }
                    Response.End();
                }
                else
                {
                    ShowErrorMessage("No data to export!");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error exporting to Excel: " + ex.Message);
            }
        }

        private void ShowErrorMessage(string message)
        {
            string script = $"alert('{message.Replace("'", "\\'")}');";
            ClientScript.RegisterStartupScript(this.GetType(), "Error", script, true);
        }
    }
}