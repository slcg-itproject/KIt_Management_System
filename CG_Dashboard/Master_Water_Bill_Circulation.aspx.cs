using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Master_Water_Bill_Circulation : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                Label7.Text = "WTB";
                Label10.Text = "WTB";
                BindMasterBillGrid();
                LoadWaterAccountsDropdown();
                LoadForwardedBillsGrid();
            }
        }

        private void BindMasterBillGrid()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Invoice_Number, Document_Name FROM SLCG_Water_Masterbill ORDER BY ID DESC", con))
                    {
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading master bills: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void LoadWaterAccountsDropdown()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("SELECT Account_Number FROM SLCG_Water_Accounts ORDER BY Account_Number", con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(com);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        Dropdownlist2.DataSource = dt;
                        Dropdownlist2.DataTextField = "Account_Number";
                        Dropdownlist2.DataValueField = "Account_Number";
                        Dropdownlist2.DataBind();

                        if (Dropdownlist2.Items.Count > 0)
                        {
                            PopulateSelectedAccountDetails(Dropdownlist2.SelectedValue);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading water accounts: " + ex.Message);
            }
        }

        private void PopulateSelectedAccountDetails(string accountNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Account_Number, Certified_officer, Certified_officer_ID FROM SLCG_Water_Accounts WHERE Account_Number = @AccNo", con))
                    {
                        cmd.Parameters.AddWithValue("@AccNo", accountNumber);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            Label2.Text = dt.Rows[0]["Account_Number"].ToString();
                            Label4.Text = dt.Rows[0]["Certified_officer"].ToString();
                            Label6.Text = dt.Rows[0]["Certified_officer_ID"].ToString();
                        }
                        else
                        {
                            Label2.Text = "Not Selected";
                            Label4.Text = "Not Selected";
                            Label6.Text = "Not Selected";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        private void LoadForwardedBillsGrid(string invoiceNumber = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    string query;
                    if (!string.IsNullOrEmpty(invoiceNumber))
                    {
                        query = "SELECT WRecord_ID, MSG_Type, MSG_RefID, Invoice_Number, Account_Number, Certified_Officer, Remarks, Bill_Status, Authorise_Date FROM Water_Forward WHERE Invoice_Number = @Invoice ORDER BY WRecord_ID DESC";
                    }
                    else
                    {
                        query = "SELECT WRecord_ID, MSG_Type, MSG_RefID, Invoice_Number, Account_Number, Certified_Officer, Remarks, Bill_Status, Authorise_Date FROM Water_Forward WHERE Bill_Status = 'Pending' ORDER BY WRecord_ID DESC";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(invoiceNumber))
                        {
                            cmd.Parameters.AddWithValue("@Invoice", invoiceNumber);
                        }

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        GridView4.DataSource = dt;
                        GridView4.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading forwarded bills: " + ex.Message);
            }
        }

        protected void Dropdownlist2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Dropdownlist2.SelectedItem != null)
            {
                PopulateSelectedAccountDetails(Dropdownlist2.SelectedValue);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an Invoice Number.');", true);
                return;
            }

            if (!FileUpload1.HasFile)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a file to upload.');", true);
                return;
            }

            try
            {
                string filename = Path.GetFileName(FileUpload1.PostedFile.FileName);
                byte[] bytes;
                using (Stream fs = FileUpload1.PostedFile.InputStream)
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        bytes = br.ReadBytes((int)fs.Length);
                    }
                }

                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    string query = "INSERT INTO SLCG_Water_Masterbill(Invoice_Number, Document_Name, Invoice) VALUES (@Invoice_Number, @Document_Name, @Invoice)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Document_Name", filename);
                        cmd.Parameters.AddWithValue("@Invoice", bytes);
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "Master Water Bill uploaded successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                TextBox3.Text = TextBox1.Text.Trim();
                Label10.Text = "WTB-" + TextBox1.Text.Trim();

                BindMasterBillGrid();
                LoadForwardedBillsGrid(TextBox1.Text.Trim());
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Upload error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void DownloadFile(object sender, EventArgs e)
        {
            int id = int.Parse((sender as LinkButton).CommandArgument);
            byte[] bytes;
            string invoiceNumber, documentName;

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                string query = "SELECT Invoice_Number, Document_Name, Invoice FROM SLCG_Water_Masterbill WHERE ID = @ID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.Read())
                        {
                            bytes = (byte[])sdr["Invoice"];
                            invoiceNumber = sdr["Invoice_Number"].ToString();
                            documentName = sdr["Document_Name"].ToString();
                        }
                        else
                        {
                            return;
                        }
                    }
                }
            }

            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/octet-stream";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + documentName);
            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox3.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an Invoice Number to search.');", true);
                return;
            }

            string inv = TextBox3.Text.Trim();
            Label10.Text = "WTB-" + inv;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Invoice_Number, Document_Name FROM SLCG_Water_Masterbill WHERE Invoice_Number = @Invoice", con))
                    {
                        cmd.Parameters.AddWithValue("@Invoice", inv);
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }

                LoadForwardedBillsGrid(inv);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Accountadd_Click(object sender, EventArgs e)
        {
            string invoiceNum = TextBox3.Text.Trim();
            if (string.IsNullOrWhiteSpace(invoiceNum))
            {
                invoiceNum = TextBox1.Text.Trim();
                TextBox3.Text = invoiceNum;
            }

            if (string.IsNullOrWhiteSpace(invoiceNum))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please specify an Invoice Number first.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(Label2.Text) || Label2.Text == "Not Selected")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a valid water account.');", true);
                return;
            }

            string msgRefId = "WTB-" + invoiceNum;
            Label10.Text = msgRefId;

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    // 1. Insert into Water_Forward
                    string queryForward = @"INSERT INTO Water_Forward(MSG_RefID, MSG_Type, Invoice_Number, Account_Number, Certified_Officer, Certified_Officer_ID, Remarks, Bill_Status) 
                                           VALUES (@MSG_RefID, @MSG_Type, @Invoice_Number, @Account_Number, @Certified_Officer, @Certified_Officer_ID, @Remarks, 'Pending')";
                    using (SqlCommand cmdForward = new SqlCommand(queryForward, con))
                    {
                        cmdForward.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdForward.Parameters.AddWithValue("@MSG_Type", "WTB");
                        cmdForward.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                        cmdForward.Parameters.AddWithValue("@Account_Number", Label2.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Certified_Officer", Label4.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Certified_Officer_ID", Label6.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Remarks", TextBox4.Text.Trim());
                        cmdForward.ExecuteNonQuery();
                    }

                    // 2. Insert into INBOX for the certified officer
                    string queryInbox = @"INSERT INTO INBOX(MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status) 
                                         VALUES (@MSG_RefID, @MSG_Type, @Certified_Officer_ID, 'Pending')";
                    using (SqlCommand cmdInbox = new SqlCommand(queryInbox, con))
                    {
                        cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdInbox.Parameters.AddWithValue("@MSG_Type", "WTB");
                        cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", Label6.Text.Trim());
                        cmdInbox.ExecuteNonQuery();
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Water bill forwarded to certified officer successfully!');", true);
                TextBox4.Text = "";
                LoadForwardedBillsGrid(invoiceNum);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error forwarding bill: " + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox5.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a Record ID to remove.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    // Find MSG_RefID and Certified_Officer_ID before deleting
                    string refId = "";
                    string officerId = "";
                    using (SqlCommand findCmd = new SqlCommand("SELECT MSG_RefID, Certified_Officer_ID FROM Water_Forward WHERE WRecord_ID = @RecID", con))
                    {
                        findCmd.Parameters.AddWithValue("@RecID", TextBox5.Text.Trim());
                        using (SqlDataReader r = findCmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                refId = r["MSG_RefID"].ToString();
                                officerId = r["Certified_Officer_ID"].ToString();
                            }
                        }
                    }

                    // Delete from Water_Forward
                    using (SqlCommand delCmd = new SqlCommand("DELETE FROM Water_Forward WHERE WRecord_ID = @RecID", con))
                    {
                        delCmd.Parameters.AddWithValue("@RecID", TextBox5.Text.Trim());
                        delCmd.ExecuteNonQuery();
                    }

                    // Delete corresponding pending notification from INBOX
                    if (!string.IsNullOrEmpty(refId))
                    {
                        using (SqlCommand delInbox = new SqlCommand("DELETE FROM INBOX WHERE MSG_RefID = @RefID AND MSG_Type = 'WTB' AND Certified_officer_ID = @OffID AND MSG_Status = 'Pending'", con))
                        {
                            delInbox.Parameters.AddWithValue("@RefID", refId);
                            delInbox.Parameters.AddWithValue("@OffID", officerId);
                            delInbox.ExecuteNonQuery();
                        }
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Record removed successfully.');", true);
                TextBox5.Text = "";
                LoadForwardedBillsGrid(TextBox3.Text.Trim());
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string invoiceNum = !string.IsNullOrWhiteSpace(TextBox3.Text) ? TextBox3.Text.Trim() : TextBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(invoiceNum))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please specify an Invoice Number to delete.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM SLCG_Water_Masterbill WHERE Invoice_Number = @Invoice", con))
                    {
                        cmd.Parameters.AddWithValue("@Invoice", invoiceNum);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Master Water Bill Deleted Successfully.');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invoice Number not found.');", true);
                        }
                    }
                }

                TextBox1.Text = "";
                TextBox3.Text = "";
                BindMasterBillGrid();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }
}

