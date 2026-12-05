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
    public partial class Master_Telecommunication_Bill_Circulation : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                Label7.Text = "TELB";
                Label10.Text = "TELB";
                BindMasterBillGrid();
                LoadTelecomAccountsDropdown();
                LoadForwardedBillsGrid();
            }
        }

        private void LoadTelecomAccountsDropdown()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("SELECT Account_Number FROM SLCG_Telecommunication_Accounts", con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(com);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        Dropdownlist2.DataTextField = ds.Tables[0].Columns["Account_Number"].ToString();
                        Dropdownlist2.DataValueField = ds.Tables[0].Columns["Account_Number"].ToString();
                        Dropdownlist2.DataSource = ds.Tables[0];
                        Dropdownlist2.DataBind();
                        Dropdownlist2.Items.Insert(0, new ListItem("-- Select Telecommunication Account --", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading telecom accounts: " + ex.Message);
            }
        }

        protected void Dropdownlist2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Dropdownlist2.SelectedValue == "0")
            {
                ClearAccountSelection();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Account_Number, Location, Account_type, Certified_officer, Certified_officer_ID FROM SLCG_Telecommunication_Accounts WHERE Account_Number = @Account_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Account_Number", Dropdownlist2.SelectedValue);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Label1.Text = dr["Account_Number"].ToString();
                                Label2.Text = dr["Location"].ToString();
                                Label3.Text = dr["Account_type"].ToString();
                                Label4.Text = dr["Certified_officer"].ToString();
                                Label5.Text = dr["Certified_officer_ID"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error fetching account details: " + ex.Message.Replace("'", "") + "');", true);
            }
        }

        private void ClearAccountSelection()
        {
            Label1.Text = "Not Selected";
            Label2.Text = "Not Selected";
            Label3.Text = "Not Selected";
            Label4.Text = "Not Selected";
            Label5.Text = "Not Selected";
        }

        private void BindMasterBillGrid()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Invoice_Number, Document_Name FROM SLCG_Telecommunication_Masterbill ORDER BY ID DESC", con))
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
                System.Diagnostics.Debug.WriteLine("Error binding master bills: " + ex.Message);
            }
        }

        private void LoadForwardedBillsGrid()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    string query = "SELECT TRecord_ID, MSG_RefID, Invoice_Number, Account_Number, Certified_Officer, Remarks, Bill_Status FROM Telecommunication_Forward WHERE Bill_Status = 'Pending'";

                    if (!string.IsNullOrWhiteSpace(TextBox3.Text))
                    {
                        query = "SELECT TRecord_ID, MSG_Type, MSG_RefID, Account_Number, Certified_Officer, Remarks, Bill_Status FROM Telecommunication_Forward WHERE Invoice_Number = @Invoice_Number";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(TextBox3.Text))
                        {
                            cmd.Parameters.AddWithValue("@Invoice_Number", TextBox3.Text.Trim());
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

        protected void DownloadFile(object sender, EventArgs e)
        {
            int id = int.Parse((sender as LinkButton).CommandArgument);
            byte[] bytes;
            string fileName;

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT Invoice_Number, Document_Name, Invoice FROM SLCG_Telecommunication_Masterbill WHERE ID = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.Read())
                        {
                            bytes = (byte[])sdr["Invoice"];
                            fileName = sdr["Document_Name"].ToString();
                        }
                        else
                        {
                            return;
                        }
                    }
                    con.Close();
                }
            }

            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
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
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    using (SqlCommand checkCmd = new SqlCommand("SELECT 1 FROM SLCG_Telecommunication_Masterbill WHERE Invoice_Number = @Invoice_Number", con))
                    {
                        checkCmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());
                        object exists = checkCmd.ExecuteScalar();
                        if (exists != null)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('This Master Bill Invoice Number already exists.');", true);
                            return;
                        }
                    }

                    string filename = Path.GetFileName(FileUpload1.PostedFile.FileName);
                    using (Stream fs = FileUpload1.PostedFile.InputStream)
                    {
                        using (BinaryReader br = new BinaryReader(fs))
                        {
                            byte[] bytes = br.ReadBytes((int)fs.Length);
                            string query = "INSERT INTO SLCG_Telecommunication_Masterbill (Invoice_Number, Document_Name, Invoice) VALUES (@Invoice_Number, @Document_Name, @Invoice)";

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());
                                cmd.Parameters.AddWithValue("@Document_Name", filename);
                                cmd.Parameters.AddWithValue("@Invoice", bytes);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                lblMessage.Text = "Master Telecommunication Bill uploaded successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                TextBox1.Text = "";
                BindMasterBillGrid();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string invoiceToDelete = !string.IsNullOrWhiteSpace(TextBox3.Text) ? TextBox3.Text.Trim() : TextBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(invoiceToDelete))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please provide an Invoice Number to delete.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM SLCG_Telecommunication_Masterbill WHERE Invoice_Number = @Invoice_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Invoice_Number", invoiceToDelete);
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Master Telecommunication Bill deleted successfully.');", true);
                            BindMasterBillGrid();
                            TextBox1.Text = "";
                            TextBox3.Text = "";
                            LoadForwardedBillsGrid();
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Master Bill not found.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox3.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an Invoice Number to search.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Invoice_Number, Document_Name FROM SLCG_Telecommunication_Masterbill WHERE Invoice_Number = @Invoice_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Invoice_Number", TextBox3.Text.Trim());
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                            LoadForwardedBillsGrid();
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Master bill found. You can now select accounts and forward.');", true);
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invoice Number not found in Master Bills.');", true);
                            BindMasterBillGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Accountadd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox3.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please search/select an Invoice Number first.');", true);
                return;
            }

            if (Dropdownlist2.SelectedValue == "0" || string.IsNullOrWhiteSpace(Label1.Text) || Label1.Text == "Not Selected")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a valid telecommunication account.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(Label5.Text) || Label5.Text == "Not Selected")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Selected account does not have a certified officer assigned.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    using (SqlCommand checkCmd = new SqlCommand("SELECT 1 FROM Telecommunication_Forward WHERE Invoice_Number = @Invoice_Number AND Account_Number = @Account_Number", con))
                    {
                        checkCmd.Parameters.AddWithValue("@Invoice_Number", TextBox3.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@Account_Number", Label1.Text.Trim());
                        object alreadyForwarded = checkCmd.ExecuteScalar();
                        if (alreadyForwarded != null)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('This account has already been forwarded for this invoice.');", true);
                            return;
                        }
                    }

                    string msgRefId = "TELB" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    string insertForwardQuery = @"INSERT INTO Telecommunication_Forward 
                        (MSG_RefID, MSG_Type, Invoice_Number, Account_Number, Certified_Officer, Certified_Officer_ID, Remarks, Bill_Status) 
                        VALUES 
                        (@MSG_RefID, @MSG_Type, @Invoice_Number, @Account_Number, @Certified_Officer, @Certified_Officer_ID, @Remarks, 'Pending')";

                    using (SqlCommand cmdForward = new SqlCommand(insertForwardQuery, con))
                    {
                        cmdForward.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdForward.Parameters.AddWithValue("@MSG_Type", "TELB");
                        cmdForward.Parameters.AddWithValue("@Invoice_Number", TextBox3.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Account_Number", Label1.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Certified_Officer", Label4.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Certified_Officer_ID", Label5.Text.Trim());
                        cmdForward.Parameters.AddWithValue("@Remarks", TextBox4.Text.Trim());
                        cmdForward.ExecuteNonQuery();
                    }

                    string insertInboxQuery = @"INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_Officer_ID, MSG_Status) 
                                                VALUES (@MSG_RefID, @MSG_Type, @Certified_Officer_ID, 'Pending')";

                    using (SqlCommand cmdInbox = new SqlCommand(insertInboxQuery, con))
                    {
                        cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdInbox.Parameters.AddWithValue("@MSG_Type", "TELB");
                        cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", Label5.Text.Trim());
                        cmdInbox.ExecuteNonQuery();
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Master Telecommunication Bill forwarded to officer successfully.');", true);
                TextBox4.Text = "";
                Dropdownlist2.SelectedIndex = 0;
                ClearAccountSelection();
                LoadForwardedBillsGrid();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox5.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter a Record ID to delete.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    string msgRefId = null;
                    using (SqlCommand getRefCmd = new SqlCommand("SELECT MSG_RefID FROM Telecommunication_Forward WHERE TRecord_ID = @TRecord_ID", con))
                    {
                        getRefCmd.Parameters.AddWithValue("@TRecord_ID", TextBox5.Text.Trim());
                        object refObj = getRefCmd.ExecuteScalar();
                        if (refObj != null)
                        {
                            msgRefId = refObj.ToString();
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Telecommunication_Forward WHERE TRecord_ID = @TRecord_ID", con))
                    {
                        cmd.Parameters.AddWithValue("@TRecord_ID", TextBox5.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            if (!string.IsNullOrEmpty(msgRefId))
                            {
                                using (SqlCommand cmdInbox = new SqlCommand("DELETE FROM INBOX WHERE MSG_RefID = @MSG_RefID", con))
                                {
                                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                                    cmdInbox.ExecuteNonQuery();
                                }
                            }

                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Forwarded record deleted successfully.');", true);
                            TextBox5.Text = "";
                            LoadForwardedBillsGrid();
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Record ID not found.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }
}

