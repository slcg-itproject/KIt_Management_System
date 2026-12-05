using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Water_Bill_History : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                BindHistoryGrid();
            }
        }

        private void LoadStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    using (SqlCommand cmd1 = new SqlCommand("SELECT COUNT(1) FROM SLCG_Water_Masterbill", con))
                    {
                        lblTotalMasterBills.Text = cmd1.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd2 = new SqlCommand("SELECT COUNT(1) FROM Water_Forward", con))
                    {
                        lblTotalForwarded.Text = cmd2.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd3 = new SqlCommand("SELECT COUNT(1) FROM Water_Forward WHERE Bill_Status = 'Pending'", con))
                    {
                        lblPendingApprovals.Text = cmd3.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd4 = new SqlCommand("SELECT COUNT(1) FROM Water_Conformation WHERE stage = 3 AND C_Status = 'Authorized'", con))
                    {
                        lblCompletedPayments.Text = cmd4.ExecuteScalar()?.ToString() ?? "0";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading stats: " + ex.Message);
            }
        }

        private void BindHistoryGrid()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    string query = @"
                        SELECT 
                            wf.Invoice_Number,
                            wf.Account_Number,
                            COALESCE(wa.Location, 'N/A') AS Location,
                            wf.Certified_Officer,
                            wf.Bill_Status,
                            wf.Authorise_Date AS Officer_Date,
                            COALESCE(wc1.C_Status, 'Not Assigned') AS HOD_Status,
                            COALESCE(wc2.C_Status, 'Not Assigned') AS DLOG_Status,
                            COALESCE(wc3.C_Status, 'Not Assigned') AS Account_Status,
                            wc3.Authorise_Date AS Payment_Date
                        FROM Water_Forward wf
                        LEFT JOIN SLCG_Water_Accounts wa ON wf.Account_Number = wa.Account_Number
                        LEFT JOIN Water_Conformation wc1 ON wf.Invoice_Number = wc1.Invoice_Number AND wc1.stage = 1
                        LEFT JOIN Water_Conformation wc2 ON wf.Invoice_Number = wc2.Invoice_Number AND wc2.stage = 2
                        LEFT JOIN Water_Conformation wc3 ON wf.Invoice_Number = wc3.Invoice_Number AND wc3.stage = 3
                        WHERE 1=1 ";

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (!string.IsNullOrWhiteSpace(txtInvoiceSearch.Text))
                    {
                        query += " AND wf.Invoice_Number LIKE @Invoice ";
                        cmd.Parameters.AddWithValue("@Invoice", "%" + txtInvoiceSearch.Text.Trim() + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(txtAccountSearch.Text))
                    {
                        query += " AND wf.Account_Number LIKE @Account ";
                        cmd.Parameters.AddWithValue("@Account", "%" + txtAccountSearch.Text.Trim() + "%");
                    }

                    if (ddlStatusFilter.SelectedValue == "Authorized")
                    {
                        query += " AND wf.Bill_Status = 'Authorized' ";
                    }
                    else if (ddlStatusFilter.SelectedValue == "Pending")
                    {
                        query += " AND wf.Bill_Status = 'Pending' ";
                    }
                    else if (ddlStatusFilter.SelectedValue == "Paid")
                    {
                        query += " AND wc3.C_Status = 'Authorized' ";
                    }

                    if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
                    {
                        DateTime fDate;
                        if (DateTime.TryParse(txtFromDate.Text, out fDate))
                        {
                            query += " AND wf.Authorise_Date >= @FromDate ";
                            cmd.Parameters.AddWithValue("@FromDate", fDate.Date);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(txtToDate.Text))
                    {
                        DateTime tDate;
                        if (DateTime.TryParse(txtToDate.Text, out tDate))
                        {
                            query += " AND wf.Authorise_Date <= @ToDate ";
                            cmd.Parameters.AddWithValue("@ToDate", tDate.Date.AddDays(1).AddSeconds(-1));
                        }
                    }

                    query += " ORDER BY wf.WRecord_ID DESC";

                    cmd.CommandText = query;

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    gvWaterHistory.DataSource = dt;
                    gvWaterHistory.DataBind();

                    lblRecordCount.Text = "Showing " + dt.Rows.Count + " record(s)";
                }
            }
            catch (Exception ex)
            {
                lblRecordCount.Text = "Error: " + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindHistoryGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtInvoiceSearch.Text = "";
            txtAccountSearch.Text = "";
            ddlStatusFilter.SelectedValue = "ALL";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            BindHistoryGrid();
        }
    }
}

