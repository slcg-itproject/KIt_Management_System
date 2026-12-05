using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class AddTelecommunication_Confirmation : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        string MSG_RefID, Certified_Officer_ID;
        string Invoice_Number, Certified_Officer, SLCG_Appoinment;
        int stage;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Button11.Visible = false;
                Button12.Visible = false;
                Button13.Visible = false;

                // Check for Inbox routing session
                if (Session["MSG_RefID"] != null && Session["Certified_Officer_ID"] != null)
                {
                    MSG_RefID = Session["MSG_RefID"].ToString();
                    Certified_Officer_ID = Session["Certified_Officer_ID"].ToString();
                    LoadFromInboxSession();
                }
            }
        }

        private void LoadFromInboxSession()
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();
                string sql = @"SELECT Invoice_Number, Certified_Officer, SLCG_Appoinment, stage
                               FROM Telecommunication_Conformation
                               WHERE MSG_RefID = @MSG_RefID
                                 AND Certified_Officer_ID = @Certified_Officer_ID
                                 AND C_Status = 'Pending'";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmd.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);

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
                                Button11.Visible = true;
                                Label22.Text = Certified_Officer;
                                Label23.Text = SLCG_Appoinment;
                            }
                            else if (stage == 2)
                            {
                                Button12.Visible = true;
                                Label26.Text = Certified_Officer;
                                Label27.Text = SLCG_Appoinment;

                                // Load Stage 1 details
                                LoadStageDetail(1, Label22, Label23, Label24);
                            }
                            else if (stage == 3)
                            {
                                Button13.Visible = true;
                                Label30.Text = Certified_Officer;
                                Label31.Text = SLCG_Appoinment;

                                // Load Stage 1 and Stage 2 details
                                LoadStageDetail(1, Label22, Label23, Label24);
                                LoadStageDetail(2, Label26, Label27, Label28);
                            }

                            Label3.Text = Invoice_Number;
                            TextBox1.Text = Invoice_Number;
                        }
                    }
                }

                // Load forwarded accounts grid
                if (!string.IsNullOrEmpty(Invoice_Number))
                {
                    LoadForwardedAccountsGrid(Invoice_Number);
                }
            }
        }

        private void LoadStageDetail(int stageNumber, Label lblOfficer, Label lblAppt, Label lblDate)
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();
                string sql = "SELECT Certified_Officer, SLCG_Appoinment, Authorise_Date FROM Telecommunication_Conformation WHERE MSG_RefID = @MSG_RefID AND stage = @stage";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmd.Parameters.AddWithValue("@stage", stageNumber);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblOfficer.Text = dr["Certified_Officer"].ToString();
                            lblAppt.Text = dr["SLCG_Appoinment"].ToString();
                            if (dr["Authorise_Date"] != DBNull.Value)
                            {
                                lblDate.Text = Convert.ToDateTime(dr["Authorise_Date"]).ToString("yyyy-MM-dd HH:mm");
                            }
                        }
                    }
                }
            }
        }

        private void LoadForwardedAccountsGrid(string invoiceNum)
        {
            using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
            {
                con.Open();
                string sql = "SELECT MSG_RefID, Account_Number, Certified_Officer, Certified_Officer_ID, Bill_Status, Authorise_Date FROM Telecommunication_Forward WHERE Invoice_Number = @Invoice_Number";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }

        // ============================================================
        // Search Invoice
        // ============================================================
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
                    "SELECT MSG_RefID, Account_Number, Certified_Officer, Certified_Officer_ID, Bill_Status, Authorise_Date FROM Telecommunication_Forward WHERE Invoice_Number = @Invoice_Number", con))
                {
                    cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNum);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                        Label3.Text = invoiceNum;
                        Label18.Text = "Active / Under Review";
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No telecommunication accounts found for this invoice.');", true);
                        return;
                    }
                }

                // 2. Load Stage 1
                LoadStageForInvoice(con, invoiceNum, 1, Label8, Label9, Label19, Button5, Label22, Label23, Label24);

                // 3. Load Stage 2
                LoadStageForInvoice(con, invoiceNum, 2, Label11, Label13, Label20, Button7, Label26, Label27, Label28);

                // 4. Load Stage 3
                LoadStageForInvoice(con, invoiceNum, 3, Label15, Label17, Label21, Button9, Label30, Label31, Label32);
            }
        }

        private void LoadStageForInvoice(SqlConnection con, string invoiceNum, int stageNum,
            Label lblName, Label lblId, Label lblAppt, Button btnSend,
            Label lblHistName, Label lblHistAppt, Label lblHistDate)
        {
            string sql = @"SELECT Certified_Officer, Certified_Officer_ID, SLCG_Appoinment, C_Status, Authorise_Date
                           FROM Telecommunication_Conformation
                           WHERE Invoice_Number = @Invoice_Number AND stage = @stage";

            using (SqlCommand cmd = new SqlCommand(sql, con))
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

                        string status = dr["C_Status"].ToString();
                        lblHistName.Text = dr["Certified_Officer"].ToString();
                        lblHistAppt.Text = dr["SLCG_Appoinment"].ToString();

                        if (status == "Authorized" && dr["Authorise_Date"] != DBNull.Value)
                        {
                            lblHistDate.Text = Convert.ToDateTime(dr["Authorise_Date"]).ToString("yyyy-MM-dd HH:mm");
                        }
                        else
                        {
                            lblHistDate.Text = status;
                        }

                        // Disable send if already created
                        btnSend.Enabled = false;
                        btnSend.CssClass = "btn btn-secondary btn-sm flex-fill";
                        btnSend.Text = "Already Sent";
                    }
                    else
                    {
                        lblName.Text = "—";
                        lblId.Text = "—";
                        lblAppt.Text = "—";
                        lblHistName.Text = "Pending";
                        lblHistAppt.Text = "—";
                        lblHistDate.Text = "—";

                        btnSend.Enabled = true;
                        btnSend.CssClass = "btn btn-success btn-sm flex-fill";
                        btnSend.Text = (stageNum == 3) ? "Send for Payment Certification" : "Send for Recommendation";
                    }
                }
            }
        }

        // ============================================================
        // Officer Verification (Buttons 2, 3, 4)
        // ============================================================
        protected void Button2_Click(object sender, EventArgs e)
        {
            VerifyOfficerByOfficialNo(TextBox2.Text.Trim(), Label8, Label9, Label19);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            VerifyOfficerByOfficialNo(TextBox3.Text.Trim(), Label11, Label13, Label20);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            VerifyOfficerByOfficialNo(TextBox4.Text.Trim(), Label15, Label17, Label21);
        }

        private void VerifyOfficerByOfficialNo(string officialNo, Label lblName, Label lblId, Label lblAppt)
        {
            if (string.IsNullOrWhiteSpace(officialNo))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an official number.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Name_with_Initials, NIC_Number, Appointment_SLCG FROM Member_Sign_Up WHERE Official_Number = @Official_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Official_Number", officialNo);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                lblName.Text = dr["Name_with_Initials"].ToString();
                                lblId.Text = dr["NIC_Number"].ToString();
                                lblAppt.Text = dr["Appointment_SLCG"].ToString();
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Officer not found.');", true);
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

        // ============================================================
        // Send Recommendation / Certification (Buttons 5, 7, 9)
        // ============================================================
        protected void Button5_Click(object sender, EventArgs e)
        {
            SendStageConfirmation(1, Label8.Text.Trim(), Label9.Text.Trim(), Label19.Text.Trim(), Button5);
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            SendStageConfirmation(2, Label11.Text.Trim(), Label13.Text.Trim(), Label20.Text.Trim(), Button7);
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            SendStageConfirmation(3, Label15.Text.Trim(), Label17.Text.Trim(), Label21.Text.Trim(), Button9);
        }

        private void SendStageConfirmation(int stageNum, string officerName, string officerId, string appointment, Button btnSend)
        {
            if (string.IsNullOrWhiteSpace(Label3.Text) || Label3.Text == "—")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please search an invoice first.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(officerName) || officerName == "—" || string.IsNullOrWhiteSpace(officerId) || officerId == "—")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please verify and select an officer first.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    // Check if stage already exists
                    using (SqlCommand checkCmd = new SqlCommand("SELECT 1 FROM Telecommunication_Conformation WHERE Invoice_Number = @Invoice_Number AND stage = @stage", con))
                    {
                        checkCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@stage", stageNum);
                        object exists = checkCmd.ExecuteScalar();
                        if (exists != null)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Stage " + stageNum + " has already been sent.');", true);
                            return;
                        }
                    }

                    string msgRefId = "TELCONF" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    // 1. Insert into Telecommunication_Conformation
                    string insertConfQuery = @"INSERT INTO Telecommunication_Conformation 
                        (MSG_RefID, Invoice_Number, Certified_Officer, Certified_Officer_ID, SLCG_Appoinment, C_Status, stage)
                        VALUES 
                        (@MSG_RefID, @Invoice_Number, @Certified_Officer, @Certified_Officer_ID, @SLCG_Appoinment, 'Pending', @stage)";

                    using (SqlCommand cmdConf = new SqlCommand(insertConfQuery, con))
                    {
                        cmdConf.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdConf.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                        cmdConf.Parameters.AddWithValue("@Certified_Officer", officerName);
                        cmdConf.Parameters.AddWithValue("@Certified_Officer_ID", officerId);
                        cmdConf.Parameters.AddWithValue("@SLCG_Appoinment", appointment);
                        cmdConf.Parameters.AddWithValue("@stage", stageNum);
                        cmdConf.ExecuteNonQuery();
                    }

                    // 2. Insert into INBOX
                    string insertInboxQuery = @"INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_Officer_ID, MSG_Status)
                                                VALUES (@MSG_RefID, 'TELCONF', @Certified_Officer_ID, 'Pending')";

                    using (SqlCommand cmdInbox = new SqlCommand(insertInboxQuery, con))
                    {
                        cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                        cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", officerId);
                        cmdInbox.ExecuteNonQuery();
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Stage " + stageNum + " sent successfully to officer inbox.');", true);
                btnSend.Enabled = false;
                btnSend.CssClass = "btn btn-secondary btn-sm flex-fill";
                btnSend.Text = "Already Sent";
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        // ============================================================
        // Stage Authorization (Buttons 11, 12, 13)
        // ============================================================
        protected void Button11_Click(object sender, EventArgs e)
        {
            AuthorizeCurrentStage(1);
        }

        protected void Button12_Click(object sender, EventArgs e)
        {
            AuthorizeCurrentStage(2);
        }

        protected void Button13_Click(object sender, EventArgs e)
        {
            AuthorizeCurrentStage(3);
        }

        private void AuthorizeCurrentStage(int stageNum)
        {
            string sessionMsgRef = Session["MSG_RefID"]?.ToString();
            string sessionOfficerId = Session["Certified_Officer_ID"]?.ToString();

            if (string.IsNullOrEmpty(sessionMsgRef) || string.IsNullOrEmpty(sessionOfficerId))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Session expired. Please re-open from Inbox.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    DateTime now = DateTime.Now;

                    // 1. Update INBOX
                    using (SqlCommand cmdInbox = new SqlCommand(
                        "UPDATE INBOX SET MSG_Status = 'Authorized' WHERE MSG_RefID = @MSG_RefID AND Certified_officer_ID = @Certified_Officer_ID", con))
                    {
                        cmdInbox.Parameters.AddWithValue("@MSG_RefID", sessionMsgRef);
                        cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", sessionOfficerId);
                        cmdInbox.ExecuteNonQuery();
                    }

                    // 2. Update Telecommunication_Conformation
                    using (SqlCommand cmdTelecom = new SqlCommand(
                        "UPDATE Telecommunication_Conformation SET C_Status = 'Authorized', Authorise_Date = @AuthDate WHERE MSG_RefID = @MSG_RefID AND Certified_Officer_ID = @Certified_Officer_ID", con))
                    {
                        cmdTelecom.Parameters.AddWithValue("@AuthDate", now);
                        cmdTelecom.Parameters.AddWithValue("@MSG_RefID", sessionMsgRef);
                        cmdTelecom.Parameters.AddWithValue("@Certified_Officer_ID", sessionOfficerId);
                        cmdTelecom.ExecuteNonQuery();
                    }
                }

                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "stageSuccess",
                    @"alert('Stage " + stageNum + @" authorized successfully.');
                      if (window.opener && !window.opener.closed) {
                          window.opener.location.href = 'Inbox.aspx';
                      }
                      window.close();",
                    true
                );
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        // ============================================================
        // Update Stage Officer (Buttons 6, 8, 10)
        // ============================================================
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
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();

                    using (SqlCommand checkCmd = new SqlCommand("SELECT C_Status FROM Telecommunication_Conformation WHERE Invoice_Number = @Invoice_Number AND stage = @stage", con))
                    {
                        checkCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@stage", stageNum);

                        object statusObj = checkCmd.ExecuteScalar();
                        if (statusObj == null)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('No record found for this stage.');", true);
                            return;
                        }

                        if (statusObj.ToString() == "Authorized")
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Unable to update. This stage is already authorized.');", true);
                            return;
                        }
                    }

                    using (SqlCommand updateCmd = new SqlCommand(
                        @"UPDATE Telecommunication_Conformation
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
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }
}

