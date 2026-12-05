using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class AddWater_Confirmation : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string MSG_RefID, Certified_officer_ID;
        string Invoice_Number, Certified_Officer, SLCG_Appoinment;
        int stage;

        private string FormatDate(object dateValue)
        {
            return (dateValue != DBNull.Value && dateValue != null)
                ? Convert.ToDateTime(dateValue).ToString("dd/MM/yyyy HH:mm")
                : string.Empty;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MSG_RefID = Session["MSG_RefID"]?.ToString();
                Certified_officer_ID = Session["Certified_Officer_ID"]?.ToString();

                if (!string.IsNullOrEmpty(MSG_RefID) && !string.IsNullOrEmpty(Certified_officer_ID))
                {
                    LoadWaterConfirmationData();
                }
            }
        }

        private void LoadWaterConfirmationData()
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                string sql = @"SELECT Invoice_Number, Certified_Officer, SLCG_Appoinment, stage
                               FROM Water_Conformation
                               WHERE MSG_RefID = @MSG_RefID
                                 AND Certified_Officer_ID = @Certified_Officer_ID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmd.Parameters.AddWithValue("@Certified_Officer_ID", Certified_officer_ID);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            Invoice_Number = dr["Invoice_Number"].ToString();
                            Certified_Officer = dr["Certified_Officer"].ToString();
                            SLCG_Appoinment = dr["SLCG_Appoinment"].ToString();
                            stage = Convert.ToInt32(dr["stage"]);

                            if (stage == 1)
                            {
                                Label22.Text = Certified_Officer;
                                Label23.Text = SLCG_Appoinment;
                                Button11.Visible = true;
                            }
                            else if (stage == 2)
                            {
                                Label26.Text = Certified_Officer;
                                Label27.Text = SLCG_Appoinment;
                                Button12.Visible = true;

                                // Load Stage 1 details
                                LoadStageDetail(1, Label22, Label23, Label24);
                            }
                            else if (stage == 3)
                            {
                                Label30.Text = Certified_Officer;
                                Label31.Text = SLCG_Appoinment;
                                Button13.Visible = true;

                                // Load Stage 1 and Stage 2 details
                                LoadStageDetail(1, Label22, Label23, Label24);
                                LoadStageDetail(2, Label26, Label27, Label28);
                            }
                        }
                        else
                        {
                            Response.Write("<script>alert('No water confirmation records found for this officer.');</script>");
                            return;
                        }
                    }
                }
            }

            LoadInvoiceGrid(Invoice_Number);
        }

        private void LoadStageDetail(int stageNumber, Label lblOfficer, Label lblAppt, Label lblDate)
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                string sql = "SELECT Certified_Officer, SLCG_Appoinment, Authorise_Date FROM Water_Conformation WHERE MSG_RefID = @MSG_RefID AND stage = @stage";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmd.Parameters.AddWithValue("@stage", stageNumber);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblOfficer.Text = dr["Certified_Officer"].ToString();
                            lblAppt.Text = dr["SLCG_Appoinment"].ToString();
                            lblDate.Text = FormatDate(dr["Authorise_Date"]);
                        }
                        else
                        {
                            lblOfficer.Text = "Not Found";
                            lblAppt.Text = "";
                            lblDate.Text = "";
                        }
                    }
                }
            }
        }

        private void LoadInvoiceGrid(string invNumber)
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();
                string sql = "SELECT MSG_RefID, Account_Number, Certified_Officer, Certified_Officer_ID, Bill_Status, Authorise_Date FROM Water_Forward WHERE Invoice_Number = @Invoice_Number";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Invoice_Number", invNumber);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }

                Label3.Text = invNumber;
                Label18.Text = "WTB-" + invNumber;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string invoiceNum = TextBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(invoiceNum))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an Invoice Number.');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();

                // 1. Load Forwarded accounts grid
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MSG_RefID, Account_Number, Certified_Officer, Certified_Officer_ID, Bill_Status, Authorise_Date FROM Water_Forward WHERE Invoice_Number = @Invoice_Number", con))
                {
                    cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }

                Label3.Text = invoiceNum;
                Label18.Text = "WTB-" + invoiceNum;

                // 2. Load Stage 1
                LoadStageForInvoice(con, invoiceNum, 1, Label8, Label9, Label19, Button5, Label22, Label23, Label24);

                // 3. Load Stage 2
                LoadStageForInvoice(con, invoiceNum, 2, Label11, Label13, Label20, Button7, Label26, Label27, Label28);

                // 4. Load Stage 3
                LoadStageForInvoice(con, invoiceNum, 3, Label15, Label17, Label21, Button9, Label30, Label31, Label32);
            }
        }

        private void LoadStageForInvoice(SqlConnection con, string invoiceNum, int stageNum,
            Label lblName, Label lblId, Label lblAppt, Button btnSave,
            Label lblRecName, Label lblRecAppt, Label lblRecDate)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Certified_Officer, Certified_Officer_ID, SLCG_Appoinment, Authorise_Date FROM Water_Conformation WHERE Invoice_Number = @Invoice_Number AND stage = @stage", con))
            {
                cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                cmd.Parameters.AddWithValue("@stage", stageNum);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblName.Text = dr["Certified_Officer"].ToString();
                        lblId.Text = dr["Certified_Officer_ID"].ToString();
                        lblAppt.Text = dr["SLCG_Appoinment"].ToString();
                        btnSave.Enabled = false;

                        lblRecName.Text = dr["Certified_Officer"].ToString();
                        lblRecAppt.Text = dr["SLCG_Appoinment"].ToString();
                        lblRecDate.Text = FormatDate(dr["Authorise_Date"]);
                    }
                    else
                    {
                        lblName.Text = "*";
                        lblId.Text = "*";
                        lblAppt.Text = "*";
                        btnSave.Enabled = true;

                        lblRecName.Text = "*";
                        lblRecAppt.Text = "*";
                        lblRecDate.Text = "Date";
                    }
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SearchOfficer(TextBox2.Text.Trim(), Label8, Label9, Label19, Button5);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            SearchOfficer(TextBox3.Text.Trim(), Label11, Label13, Label20, Button7);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            SearchOfficer(TextBox4.Text.Trim(), Label15, Label17, Label21, Button9);
        }

        private void SearchOfficer(string nic, Label lblName, Label lblId, Label lblAppt, Button btnEnable)
        {
            if (string.IsNullOrWhiteSpace(nic))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an NIC Number.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Name_with_Initials, NIC_Number, SLCG_Appoinment FROM Member_Sign_Up WHERE NIC_Number = @NIC_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@NIC_Number", nic);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                lblName.Text = dr["Name_with_Initials"].ToString();
                                lblId.Text = dr["NIC_Number"].ToString();
                                lblAppt.Text = dr["SLCG_Appoinment"].ToString();
                                btnEnable.Enabled = true;
                            }
                            else
                            {
                                lblName.Text = "Not Found";
                                lblId.Text = "";
                                lblAppt.Text = "";
                                btnEnable.Enabled = false;
                                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Officer record not found in system.');", true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            // Stage 1 Send to Authorization
            if (string.IsNullOrWhiteSpace(Label9.Text) || Label9.Text == "*" || Label9.Text == "Not Found")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please search and select a valid HOD officer first.');", true);
                return;
            }

            string msgRefId = Label18.Text + "/C1";
            string invoiceNum = Label3.Text.Trim();

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Water_Conformation (MSG_RefID, Invoice_Number, Certified_Officer, Certified_Officer_ID, SLCG_Appoinment, stage, C_Status) 
                          VALUES (@MSG_RefID, @Invoice_Number, @Certified_Officer, @Certified_Officer_ID, @SLCG_Appoinment, 1, 'Pending')", con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                        cmd.Parameters.AddWithValue("@Certified_Officer", Label8.Text.Trim());
                        cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label9.Text.Trim());
                        cmd.Parameters.AddWithValue("@SLCG_Appoinment", Label19.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdInbox = new SqlCommand(
                        @"INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status) 
                          VALUES (@MSG_RefID, @MSG_Type, @Certified_officer_ID, 'Pending')", con))
                    {
                        cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdInbox.Parameters.AddWithValue("@MSG_Type", "WATCONF");
                        cmdInbox.Parameters.AddWithValue("@Certified_officer_ID", Label9.Text.Trim());
                        cmdInbox.ExecuteNonQuery();
                    }
                }

                Button5.Enabled = false;
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Water bill confirmation sent to HOD successfully.');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            // Stage 2 Setup (DLOG)
            if (string.IsNullOrWhiteSpace(Label13.Text) || Label13.Text == "*" || Label13.Text == "Not Found")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please search and select a valid DLOG officer first.');", true);
                return;
            }

            string msgRefId = Label18.Text + "/C1";
            string invoiceNum = Label3.Text.Trim();

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Water_Conformation (MSG_RefID, Invoice_Number, Certified_Officer, Certified_Officer_ID, SLCG_Appoinment, stage, C_Status) 
                          VALUES (@MSG_RefID, @Invoice_Number, @Certified_Officer, @Certified_Officer_ID, @SLCG_Appoinment, 2, 'Pending')", con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                        cmd.Parameters.AddWithValue("@Certified_Officer", Label11.Text.Trim());
                        cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label13.Text.Trim());
                        cmd.Parameters.AddWithValue("@SLCG_Appoinment", Label20.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                Button7.Enabled = false;
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Water bill confirmation DLOG saved successfully.');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            // Stage 3 Setup (Account Branch)
            if (string.IsNullOrWhiteSpace(Label17.Text) || Label17.Text == "*" || Label17.Text == "Not Found")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please search and select a valid Account Branch officer first.');", true);
                return;
            }

            string msgRefId = Label18.Text + "/C1";
            string invoiceNum = Label3.Text.Trim();

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Water_Conformation (MSG_RefID, Invoice_Number, Certified_Officer, Certified_Officer_ID, SLCG_Appoinment, stage, C_Status) 
                          VALUES (@MSG_RefID, @Invoice_Number, @Certified_Officer, @Certified_Officer_ID, @SLCG_Appoinment, 3, 'Pending')", con))
                    {
                        cmd.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                        cmd.Parameters.AddWithValue("@Certified_Officer", Label15.Text.Trim());
                        cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label17.Text.Trim());
                        cmd.Parameters.AddWithValue("@SLCG_Appoinment", Label21.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                Button9.Enabled = false;
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Water bill confirmation Account Branch saved successfully.');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button11_Click(object sender, EventArgs e)
        {
            // Stage 1 Recommendation action
            string msgRefId = Session["MSG_RefID"]?.ToString();
            string certifiedOfficerId = Session["Certified_Officer_ID"]?.ToString();

            if (string.IsNullOrWhiteSpace(msgRefId) || string.IsNullOrWhiteSpace(certifiedOfficerId))
            {
                Response.Write("<script>alert('Session expired. Please re-open from Inbox.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();

                // 1. Authorize Stage 1 INBOX
                using (SqlCommand cmdInbox = new SqlCommand(
                    "UPDATE INBOX SET MSG_Status = 'Authorized' WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                {
                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);
                    cmdInbox.ExecuteNonQuery();
                }

                // 2. Authorize Stage 1 Water_Conformation
                using (SqlCommand cmdWater = new SqlCommand(
                    "UPDATE Water_Conformation SET C_Status = 'Authorized', Authorise_Date = @AuthDate WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                {
                    cmdWater.Parameters.AddWithValue("@AuthDate", DateTime.Now);
                    cmdWater.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdWater.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);
                    cmdWater.ExecuteNonQuery();
                }

                // 3. Find Stage 2 (DLOG) and dispatch to their INBOX
                string nextOfficerId = null;
                string nextRefId = null;
                using (SqlCommand cmdNext = new SqlCommand("SELECT MSG_RefID, Certified_Officer_ID FROM Water_Conformation WHERE Invoice_Number = @Invoice_Number AND stage = 2", con))
                {
                    cmdNext.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                    using (SqlDataReader dr = cmdNext.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            nextRefId = dr["MSG_RefID"].ToString();
                            nextOfficerId = dr["Certified_Officer_ID"].ToString();
                        }
                    }
                }

                if (!string.IsNullOrEmpty(nextOfficerId))
                {
                    using (SqlCommand cmdDispatch = new SqlCommand(
                        "INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status) VALUES (@MSG_RefID, 'WATCONF', @Certified_officer_ID, 'Pending')", con))
                    {
                        cmdDispatch.Parameters.AddWithValue("@MSG_RefID", nextRefId);
                        cmdDispatch.Parameters.AddWithValue("@Certified_officer_ID", nextOfficerId);
                        cmdDispatch.ExecuteNonQuery();
                    }
                }
            }

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "closeAndRefresh",
                @"alert('Stage 1 (HOD) Recommendation completed successfully.');
                  if (window.opener && !window.opener.closed) {
                      window.opener.location.href = 'Inbox.aspx';
                  }
                  window.close();",
                true
            );
        }

        protected void Button12_Click(object sender, EventArgs e)
        {
            // Stage 2 Recommendation action
            string msgRefId = Session["MSG_RefID"]?.ToString();
            string certifiedOfficerId = Session["Certified_Officer_ID"]?.ToString();

            if (string.IsNullOrWhiteSpace(msgRefId) || string.IsNullOrWhiteSpace(certifiedOfficerId))
            {
                Response.Write("<script>alert('Session expired. Please re-open from Inbox.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();

                // 1. Authorize Stage 2 INBOX
                using (SqlCommand cmdInbox = new SqlCommand(
                    "UPDATE INBOX SET MSG_Status = 'Authorized' WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                {
                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);
                    cmdInbox.ExecuteNonQuery();
                }

                // 2. Authorize Stage 2 Water_Conformation
                using (SqlCommand cmdWater = new SqlCommand(
                    "UPDATE Water_Conformation SET C_Status = 'Authorized', Authorise_Date = @AuthDate WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                {
                    cmdWater.Parameters.AddWithValue("@AuthDate", DateTime.Now);
                    cmdWater.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdWater.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);
                    cmdWater.ExecuteNonQuery();
                }

                // 3. Find Stage 3 (Account Branch) and dispatch to their INBOX
                string nextOfficerId = null;
                string nextRefId = null;
                using (SqlCommand cmdNext = new SqlCommand("SELECT MSG_RefID, Certified_Officer_ID FROM Water_Conformation WHERE Invoice_Number = @Invoice_Number AND stage = 3", con))
                {
                    cmdNext.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                    using (SqlDataReader dr = cmdNext.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            nextRefId = dr["MSG_RefID"].ToString();
                            nextOfficerId = dr["Certified_Officer_ID"].ToString();
                        }
                    }
                }

                if (!string.IsNullOrEmpty(nextOfficerId))
                {
                    using (SqlCommand cmdDispatch = new SqlCommand(
                        "INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status) VALUES (@MSG_RefID, 'WATCONF', @Certified_officer_ID, 'Pending')", con))
                    {
                        cmdDispatch.Parameters.AddWithValue("@MSG_RefID", nextRefId);
                        cmdDispatch.Parameters.AddWithValue("@Certified_officer_ID", nextOfficerId);
                        cmdDispatch.ExecuteNonQuery();
                    }
                }
            }

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "closeAndRefresh",
                @"alert('Stage 2 (DLOG) Recommendation completed successfully.');
                  if (window.opener && !window.opener.closed) {
                      window.opener.location.href = 'Inbox.aspx';
                  }
                  window.close();",
                true
            );
        }

        protected void Button13_Click(object sender, EventArgs e)
        {
            // Stage 3 Payment execution
            string msgRefId = Session["MSG_RefID"]?.ToString();
            string certifiedOfficerId = Session["Certified_Officer_ID"]?.ToString();

            if (string.IsNullOrWhiteSpace(msgRefId) || string.IsNullOrWhiteSpace(certifiedOfficerId))
            {
                Response.Write("<script>alert('Session expired. Please re-open from Inbox.');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();

                using (SqlCommand cmdInbox = new SqlCommand(
                    "UPDATE INBOX SET MSG_Status = 'Authorized' WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                {
                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);
                    cmdInbox.ExecuteNonQuery();
                }

                using (SqlCommand cmdWater = new SqlCommand(
                    "UPDATE Water_Conformation SET C_Status = 'Authorized', Authorise_Date = @AuthDate WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                {
                    cmdWater.Parameters.AddWithValue("@AuthDate", DateTime.Now);
                    cmdWater.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdWater.Parameters.AddWithValue("@Certified_Officer_ID", certifiedOfficerId);
                    cmdWater.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "closeAndRefresh",
                @"alert('Water Bill Payment Processed & Confirmed successfully.');
                  if (window.opener && !window.opener.closed) {
                      window.opener.location.href = 'Inbox.aspx';
                  }
                  window.close();",
                true
            );
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            UpdateStageOfficer(1, Label8.Text.Trim(), Label9.Text.Trim(), Label19.Text.Trim());
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            UpdateStageOfficer(2, Label11.Text.Trim(), Label13.Text.Trim(), Label20.Text.Trim());
        }

        protected void Button10_Click(object sender, EventArgs e)
        {
            UpdateStageOfficer(3, Label15.Text.Trim(), Label17.Text.Trim(), Label21.Text.Trim());
        }

        private void UpdateStageOfficer(int stageNum, string officerName, string officerId, string appointment)
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();

                using (SqlCommand checkCmd = new SqlCommand("SELECT C_Status FROM Water_Conformation WHERE Invoice_Number = @Invoice_Number AND stage = @stage", con))
                {
                    checkCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@stage", stageNum);

                    object statusObj = checkCmd.ExecuteScalar();
                    if (statusObj == null)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No record found for this stage.');", true);
                        return;
                    }

                    if (statusObj.ToString().Equals("Authorized", StringComparison.OrdinalIgnoreCase))
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Unable to update. This stage is already authorized.');", true);
                        return;
                    }
                }

                using (SqlCommand updateCmd = new SqlCommand(
                    @"UPDATE Water_Conformation
                      SET Certified_Officer = @Certified_Officer,
                          Certified_Officer_ID = @Certified_Officer_ID,
                          SLCG_Appoinment = @SLCG_Appoinment
                      WHERE Invoice_Number = @Invoice_Number
                        AND stage = @stage
                        AND C_Status = 'Pending'", con))
                {
                    updateCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                    updateCmd.Parameters.AddWithValue("@stage", stageNum);
                    updateCmd.Parameters.AddWithValue("@Certified_Officer", officerName);
                    updateCmd.Parameters.AddWithValue("@Certified_Officer_ID", officerId);
                    updateCmd.Parameters.AddWithValue("@SLCG_Appoinment", appointment);

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Stage " + stageNum + " officer updated successfully.');", true);
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Unable to update stage officer.');", true);
                    }
                }
            }
        }
    }
}

