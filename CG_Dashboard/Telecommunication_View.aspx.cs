using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Telecommunication_View : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string msgRefId = Session["MSG_RefID"]?.ToString();
                string certifiedOfficerId = Session["Certified_Officer_ID"]?.ToString();

                if (string.IsNullOrEmpty(msgRefId) || string.IsNullOrEmpty(certifiedOfficerId))
                {
                    Response.Write("<script>alert('Invalid session parameters or session has expired.');</script>");
                    return;
                }

                LoadTelecomBillDetails(msgRefId, certifiedOfficerId);
            }
        }

        private void LoadTelecomBillDetails(string msgRefId, string certifiedOfficerId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Invoice_Number, Account_Number, Certified_Officer, Remarks FROM Telecommunication_Forward WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmd.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Label2.Text = dr["Invoice_Number"].ToString();
                                Label7.Text = dr["Account_Number"].ToString();
                                TextBox1.Text = dr["Remarks"].ToString();
                                Label4.Text = dr["Certified_Officer"].ToString();
                            }
                            else
                            {
                                Response.Write("<script>alert('Record not found or already processed.');</script>");
                                return;
                            }
                        }
                    }

                    // Load Masterbill document reference
                    using (SqlCommand cmdDoc = new SqlCommand("SELECT Invoice_Number, Document_Name FROM SLCG_Telecommunication_Masterbill WHERE Invoice_Number = @Invoice_Number", con))
                    {
                        cmdDoc.Parameters.AddWithValue("@Invoice_Number", Label2.Text);
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmdDoc);
                        da.Fill(dt);
                        GridView2.DataSource = dt;
                        GridView2.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error loading bill: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string msgRefId = Session["MSG_RefID"]?.ToString();
            string certifiedOfficerId = Session["Certified_Officer_ID"]?.ToString();

            if (string.IsNullOrEmpty(msgRefId) || string.IsNullOrEmpty(certifiedOfficerId))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "err", "alert('Session expired. Please re-open from Inbox.');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // 1. Update INBOX
                    using (SqlCommand cmdInbox = new SqlCommand(
                        @"UPDATE INBOX
                          SET MSG_Status = 'Authorized'
                          WHERE MSG_RefID = @MSG_RefID
                            AND Certified_officer_ID = @Certified_officer_ID", con, tran))
                    {
                        cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdInbox.Parameters.AddWithValue("@Certified_officer_ID", certifiedOfficerId);
                        cmdInbox.ExecuteNonQuery();
                    }

                    // 2. Update Telecommunication_Forward
                    DateTime currentDateTime = DateTime.Now;
                    using (SqlCommand cmdTelecom = new SqlCommand(
                        @"UPDATE Telecommunication_Forward 
                          SET Bill_Status = @BillStatus,
                              Authorise_Date = @AuthoriseDate,
                              Remarks = @Remarks
                          WHERE MSG_RefID = @MSG_RefID
                            AND Certified_Officer_ID = @Certified_officer_ID", con, tran))
                    {
                        cmdTelecom.Parameters.AddWithValue("@BillStatus", "Authorized");
                        cmdTelecom.Parameters.AddWithValue("@AuthoriseDate", currentDateTime);
                        cmdTelecom.Parameters.AddWithValue("@Remarks", TextBox1.Text.Trim());
                        cmdTelecom.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdTelecom.Parameters.AddWithValue("@Certified_officer_ID", certifiedOfficerId);
                        cmdTelecom.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }

                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "authSuccess",
                    @"alert('Telecommunication Bill Verified & Authorized Successfully');
                      if (window.opener && !window.opener.closed) {
                          window.opener.location.href = 'Inbox.aspx';
                      }
                      window.close();",
                    true
                );
            }
        }

        protected void DownloadFile(object sender, EventArgs e)
        {
            string invoiceNumber = (sender as LinkButton).CommandArgument;
            byte[] bytes = null;
            string documentName = "";

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();
                string query = "SELECT Invoice, Document_Name FROM SLCG_Telecommunication_Masterbill WHERE Invoice_Number = @Invoice_Number";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNumber);
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.Read())
                        {
                            bytes = (byte[])sdr["Invoice"];
                            documentName = sdr["Document_Name"].ToString();
                        }
                    }
                }
            }

            if (bytes != null)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + documentName);
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
            }
        }
    }
}

