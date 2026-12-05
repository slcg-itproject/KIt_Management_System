using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Telecommunication_Bill_History : System.Web.UI.Page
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

                    using (SqlCommand cmd1 = new SqlCommand("SELECT COUNT(1) FROM SLCG_Telecommunication_Masterbill", con))
                    {
                        lblTotalMasterBills.Text = cmd1.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd2 = new SqlCommand("SELECT COUNT(1) FROM Telecommunication_Forward", con))
                    {
                        lblTotalForwarded.Text = cmd2.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd3 = new SqlCommand("SELECT COUNT(1) FROM Telecommunication_Forward WHERE Bill_Status = 'Pending'", con))
                    {
                        lblPendingApprovals.Text = cmd3.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd4 = new SqlCommand("SELECT COUNT(1) FROM Telecommunication_Conformation WHERE stage = 3 AND C_Status = 'Authorized'", con))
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
                            tf.Invoice_Number,
                            tf.Account_Number,
                            COALESCE(ta.Location, 'N/A') AS Location,
                            tf.Certified_Officer,
                            tf.Bill_Status,
                            tf.Authorise_Date AS Officer_Date,
                            COALESCE(tc1.C_Status, 'Not Assigned') AS HOD_Status,
                            COALESCE(tc2.C_Status, 'Not Assigned') AS DLOG_Status,
                            COALESCE(tc3.C_Status, 'Not Assigned') AS Account_Status,
                            tc3.Authorise_Date AS Payment_Date
                        FROM Telecommunication_Forward tf
                        LEFT JOIN SLCG_Telecommunication_Accounts ta ON tf.Account_Number = ta.Account_Number
                        LEFT JOIN Telecommunication_Conformation tc1 ON tf.Invoice_Number = tc1.Invoice_Number AND tc1.stage = 1
                        LEFT JOIN Telecommunication_Conformation tc2 ON tf.Invoice_Number = tc2.Invoice_Number AND tc2.stage = 2
                        LEFT JOIN Telecommunication_Conformation tc3 ON tf.Invoice_Number = tc3.Invoice_Number AND tc3.stage = 3
                        WHERE 1=1 ";

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (!string.IsNullOrWhiteSpace(txtInvoiceSearch.Text))
                    {
                        query += " AND tf.Invoice_Number LIKE @Invoice ";
                        cmd.Parameters.AddWithValue("@Invoice", "%" + txtInvoiceSearch.Text.Trim() + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(txtAccountSearch.Text))
                    {
                        query += " AND tf.Account_Number LIKE @Account ";
                        cmd.Parameters.AddWithValue("@Account", "%" + txtAccountSearch.Text.Trim() + "%");
                    }

                    if (ddlStatusFilter.SelectedValue == "Authorized")
                    {
                        query += " AND tf.Bill_Status = 'Authorized' ";
                    }
                    else if (ddlStatusFilter.SelectedValue == "Pending")
                    {
                        query += " AND tf.Bill_Status = 'Pending' ";
                    }
                    else if (ddlStatusFilter.SelectedValue == "Paid")
                    {
                        query += " AND tc3.C_Status = 'Authorized' ";
                    }

                    if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
                    {
                        query += " AND tf.Authorise_Date >= @FromDate ";
                        cmd.Parameters.AddWithValue("@FromDate", DateTime.Parse(txtFromDate.Text));
                    }

                    if (!string.IsNullOrWhiteSpace(txtToDate.Text))
                    {
                        query += " AND tf.Authorise_Date <= @ToDate ";
                        cmd.Parameters.AddWithValue("@ToDate", DateTime.Parse(txtToDate.Text).AddDays(1).AddSeconds(-1));
                    }

                    query += " ORDER BY tf.TRecord_ID DESC";

                    cmd.CommandText = query;
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    gvTelecomHistory.DataSource = dt;
                    gvTelecomHistory.DataBind();

                    lblRecordCount.Text = $"{dt.Rows.Count} Record(s) Found";
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error fetching history: " + ex.Message.Replace("'", "") + "');", true);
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
            ddlStatusFilter.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtToDate.Text = "";
            BindHistoryGrid();
        }

        protected void gvTelecomHistory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                StyleStatusLabel(e.Row.FindControl("lblOfficerStatus") as Label);
                StyleStatusLabel(e.Row.FindControl("lblHODStatus") as Label);
                StyleStatusLabel(e.Row.FindControl("lblDLOGStatus") as Label);
                StyleStatusLabel(e.Row.FindControl("lblAccountStatus") as Label);
            }
        }

        private void StyleStatusLabel(Label lbl)
        {
            if (lbl == null) return;
            string text = lbl.Text.Trim();

            if (text == "Authorized")
            {
                lbl.CssClass = "badge-authorized";
            }
            else if (text == "Pending")
            {
                lbl.CssClass = "badge-pending";
            }
            else
            {
                lbl.CssClass = "badge-not-assigned";
            }
        }
    }
}

