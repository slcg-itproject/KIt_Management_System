using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class AddElectricity_Conformation : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string MSG_RefID, Certified_officer_ID;
        string Invoice_Number, Certified_Officer, SLCG_Appoinment;
        int stage;

        // Helper method to safely format date
        private string FormatDate(object dateValue)
        {
            return dateValue != DBNull.Value && dateValue != null
                ? Convert.ToDateTime(dateValue).ToString("dd/MM/yyyy")
                : string.Empty;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MSG_RefID = Session["MSG_RefID"]?.ToString();
                Certified_officer_ID = Session["Certified_Officer_ID"]?.ToString();

                if (MSG_RefID != null && Certified_officer_ID != null)
                {
                    LoadElectricityData();
                }
            }
        }

        private void LoadElectricityData()
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                string sql = @"SELECT Invoice_Number, Certified_Officer, SLCG_Appoinment, stage
                       FROM Electricity_Conformation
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
                                using (SqlConnection con1 = new SqlConnection(strcon2))
                                {
                                    SqlCommand cmd1 = new SqlCommand(
                                        @"SELECT Certified_Officer,SLCG_Appoinment,Authorise_Date
              FROM Electricity_Conformation
              WHERE MSG_RefID = @MSG_RefID and stage = @stage", con1);

                                    cmd1.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                                    cmd1.Parameters.AddWithValue("@stage", 1);

                                    con1.Open();
                                    SqlDataReader dr1 = cmd1.ExecuteReader();

                                    if (dr1.Read())
                                    {
                                        Label22.Text = dr1["Certified_Officer"].ToString();
                                        Label23.Text = dr1["SLCG_Appoinment"].ToString();
                                        Label24.Text = FormatDate(dr1["Authorise_Date"]);
                                    }
                                    else
                                    {
                                        Label22.Text = "Not Found";
                                        Label23.Text = "Not Found";
                                        Label24.Text = "Not Found";
                                    }
                                    con1.Close();
                                }
                            }
                            else if (stage == 3)
                            {
                                Label30.Text = Certified_Officer;
                                Label31.Text = SLCG_Appoinment;
                                Button13.Visible = true;
                                using (SqlConnection con1 = new SqlConnection(strcon2))
                                {
                                    SqlCommand cmd1 = new SqlCommand(
                                        @"SELECT Certified_Officer,SLCG_Appoinment,Authorise_Date
              FROM Electricity_Conformation
              WHERE MSG_RefID = @MSG_RefID and stage = @stage", con1);

                                    cmd1.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                                    cmd1.Parameters.AddWithValue("@stage", 1);

                                    con1.Open();
                                    SqlDataReader dr1 = cmd1.ExecuteReader();

                                    if (dr1.Read())
                                    {
                                        Label22.Text = dr1["Certified_Officer"].ToString();
                                        Label23.Text = dr1["SLCG_Appoinment"].ToString();
                                        Label24.Text = FormatDate(dr1["Authorise_Date"]);
                                    }
                                    else
                                    {
                                        Label22.Text = "Not Found";
                                        Label23.Text = "Not Found";
                                        Label24.Text = "Not Found";
                                    }
                                    con1.Close();
                                }
                                using (SqlConnection con2 = new SqlConnection(strcon2))
                                {
                                    SqlCommand cmd2 = new SqlCommand(
                                        @"SELECT Certified_Officer,SLCG_Appoinment,Authorise_Date
              FROM Electricity_Conformation
              WHERE MSG_RefID = @MSG_RefID and stage = @stage", con2);

                                    cmd2.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                                    cmd2.Parameters.AddWithValue("@stage", 2);

                                    con2.Open();
                                    SqlDataReader dr2 = cmd2.ExecuteReader();

                                    if (dr2.Read())
                                    {
                                        Label26.Text = dr2["Certified_Officer"].ToString();
                                        Label27.Text = dr2["SLCG_Appoinment"].ToString();
                                        Label28.Text = FormatDate(dr2["Authorise_Date"]);
                                    }
                                    else
                                    {
                                        Label26.Text = "Not Found";
                                        Label27.Text = "Not Found";
                                        Label28.Text = "Not Found";
                                    }
                                    con2.Close();
                                }
                            }
                        }
                        else
                        {
                            Response.Write("<script>alert('No records found');</script>");
                            return;
                        }
                    }
                }
            }

            LoadInvoiceGrid(Invoice_Number);
        }

        private void LoadInvoiceGrid(string Invoice_Number)
        {
            using (SqlConnection con1 = new SqlConnection(strcon2))
            {
                string sql = "SELECT MSG_RefID, Account_Number, Certified_Officer,Certified_Officer_ID, Bill_Status, Authorise_Date FROM Electricity_Forward WHERE Invoice_Number = @Invoice_Number ";

                using (SqlCommand cmd1 = new SqlCommand(sql, con1))
                {
                    cmd1.Parameters.AddWithValue("@Invoice_Number", Invoice_Number);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd1))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
            using (SqlConnection con = new SqlConnection(strcon2))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT MSG_RefID,Invoice_Number
              FROM Electricity_Forward
              WHERE Invoice_Number = @Invoice_Number ", con);

                cmd.Parameters.AddWithValue("@Invoice_Number", Invoice_Number);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label18.Text = dr["MSG_RefID"].ToString();
                    Label3.Text = dr["Invoice_Number"].ToString();
                }
                else
                {
                    Label18.Text = "Not Found";
                    Label3.Text = "Not Found";
                }
                con.Close();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT MSG_RefID, Account_Number, Certified_Officer,
                     Certified_Officer_ID, Bill_Status, Authorise_Date
              FROM Electricity_Forward
              WHERE Invoice_Number = @Invoice_Number ", con);

                cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(strcon2))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT MSG_RefID,Invoice_Number
              FROM Electricity_Forward
              WHERE Invoice_Number = @Invoice_Number ", con);

                cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label18.Text = dr["MSG_RefID"].ToString();
                    Label3.Text = dr["Invoice_Number"].ToString();
                }
                else
                {
                    Label18.Text = "Not Found";
                    Label3.Text = "Not Found";
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Certified_Officer, Certified_Officer_ID,SLCG_Appoinment,Authorise_Date
              FROM Electricity_Conformation
              WHERE Invoice_Number = @Invoice_Number and stage='1'", con);

                cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label8.Text = dr["Certified_Officer"].ToString();
                    Label9.Text = dr["Certified_Officer_ID"].ToString();
                    Label19.Text = dr["SLCG_Appoinment"].ToString();
                    Button5.Enabled = false;

                    Label22.Text = dr["Certified_Officer"].ToString();
                    Label23.Text = dr["SLCG_Appoinment"].ToString();
                    Label24.Text = FormatDate(dr["Authorise_Date"]);
                }
                else
                {
                    Label8.Text = "Not Found";
                    Label9.Text = "";
                    Label19.Text = "";

                    Label22.Text = "";
                    Label23.Text = "";
                    Label24.Text = "";
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Certified_Officer, Certified_Officer_ID,SLCG_Appoinment,Authorise_Date
              FROM Electricity_Conformation
              WHERE Invoice_Number = @Invoice_Number and stage='2'", con);

                cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label11.Text = dr["Certified_Officer"].ToString();
                    Label13.Text = dr["Certified_Officer_ID"].ToString();
                    Label20.Text = dr["SLCG_Appoinment"].ToString();
                    Button7.Enabled = false;

                    Label26.Text = dr["Certified_Officer"].ToString();
                    Label27.Text = dr["SLCG_Appoinment"].ToString();
                    Label28.Text = FormatDate(dr["Authorise_Date"]);
                }
                else
                {
                    Label11.Text = "Not Found";
                    Label13.Text = "";
                    Label20.Text = "";

                    Label26.Text = "";
                    Label27.Text = "";
                    Label28.Text = "";
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Certified_Officer, Certified_Officer_ID,SLCG_Appoinment,Authorise_Date
              FROM Electricity_Conformation
              WHERE Invoice_Number = @Invoice_Number and stage='3'", con);

                cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label15.Text = dr["Certified_Officer"].ToString();
                    Label17.Text = dr["Certified_Officer_ID"].ToString();
                    Label21.Text = dr["SLCG_Appoinment"].ToString();
                    Button9.Enabled = false;

                    Label30.Text = dr["Certified_Officer"].ToString();
                    Label31.Text = dr["SLCG_Appoinment"].ToString();
                    Label32.Text = FormatDate(dr["Authorise_Date"]);
                }
                else
                {
                    Label15.Text = "Not Found";
                    Label17.Text = "";
                    Label21.Text = "";

                    Label30.Text = "";
                    Label31.Text = "";
                    Label32.Text = "";
                }
                con.Close();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Name_with_Initials, NIC_Number,SLCG_Appoinment
              FROM Member_Sign_Up
              WHERE NIC_Number = @NIC_Number", con);

                cmd.Parameters.AddWithValue("@NIC_Number", TextBox2.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label8.Text = dr["Name_with_Initials"].ToString();
                    Label9.Text = dr["NIC_Number"].ToString();
                    Label19.Text = dr["SLCG_Appoinment"].ToString();
                    Button5.Enabled = true;
                }
                else
                {
                    Label8.Text = "Not Found";
                    Label9.Text = "";
                    Label19.Text = "";
                }
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Name_with_Initials, NIC_Number,SLCG_Appoinment
              FROM Member_Sign_Up
              WHERE NIC_Number = @NIC_Number", con);

                cmd.Parameters.AddWithValue("@NIC_Number", TextBox3.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label11.Text = dr["Name_with_Initials"].ToString();
                    Label13.Text = dr["NIC_Number"].ToString();
                    Label20.Text = dr["SLCG_Appoinment"].ToString();
                    Button7.Enabled = true;
                }
                else
                {
                    Label11.Text = "Not Found";
                    Label13.Text = "";
                    Label20.Text = "";
                }
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Name_with_Initials, NIC_Number,SLCG_Appoinment
              FROM Member_Sign_Up
              WHERE NIC_Number = @NIC_Number", con);

                cmd.Parameters.AddWithValue("@NIC_Number", TextBox4.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Label15.Text = dr["Name_with_Initials"].ToString();
                    Label17.Text = dr["NIC_Number"].ToString();
                    Label21.Text = dr["SLCG_Appoinment"].ToString();
                    Button9.Enabled = true;
                }
                else
                {
                    Label15.Text = "Not Found";
                    Label17.Text = "";
                    Label21.Text = "";
                }
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Electricity_Conformation
          (MSG_RefID, Invoice_Number, Certified_Officer,
           Certified_Officer_ID, SLCG_Appoinment, stage)
          VALUES
          (@MSG_RefID, @Invoice_Number, @Certified_Officer,
           @Certified_Officer_ID, @SLCG_Appoinment, @stage)", con);

                cmd.Parameters.AddWithValue("@MSG_RefID", Label18.Text + "/C1");
                cmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                cmd.Parameters.AddWithValue("@Certified_Officer", Label8.Text.Trim());
                cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label9.Text.Trim());
                cmd.Parameters.AddWithValue("@SLCG_Appoinment", Label19.Text.Trim());
                cmd.Parameters.AddWithValue("@stage", 1);

                con.Open();
                cmd.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    "alert('Electricity confirmation HOD saved successfully.');",
                    true);
            }

            using (SqlConnection con1 = new SqlConnection(strcon2))
            {
                SqlCommand cmd1 = new SqlCommand(
                    @"INSERT INTO INBOX
          (MSG_RefID, MSG_Type, Certified_officer_ID)
          VALUES
          (@MSG_RefID, @MSG_Type, @Certified_officer_ID)", con1);

                cmd1.Parameters.AddWithValue("@MSG_RefID", Label18.Text + "/C1");
                cmd1.Parameters.AddWithValue("@MSG_Type", "ELECONF");
                cmd1.Parameters.AddWithValue("@Certified_officer_ID", Label9.Text.Trim());

                con1.Open();
                cmd1.ExecuteNonQuery();
            }
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Electricity_Conformation
          (MSG_RefID, Invoice_Number, Certified_Officer,
           Certified_Officer_ID, SLCG_Appoinment, stage)
          VALUES
          (@MSG_RefID, @Invoice_Number, @Certified_Officer,
           @Certified_Officer_ID, @SLCG_Appoinment, @stage)", con);

                cmd.Parameters.AddWithValue("@MSG_RefID", Label18.Text + "/C1");
                cmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                cmd.Parameters.AddWithValue("@Certified_Officer", Label11.Text.Trim());
                cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label13.Text.Trim());
                cmd.Parameters.AddWithValue("@SLCG_Appoinment", Label20.Text.Trim());
                cmd.Parameters.AddWithValue("@stage", 2);

                con.Open();
                cmd.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    "alert('Electricity confirmation DLOG saved successfully.');",
                    true);
            }
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Electricity_Conformation
          (MSG_RefID, Invoice_Number, Certified_Officer,
           Certified_Officer_ID, SLCG_Appoinment, stage)
          VALUES
          (@MSG_RefID, @Invoice_Number, @Certified_Officer,
           @Certified_Officer_ID, @SLCG_Appoinment, @stage)", con);

                cmd.Parameters.AddWithValue("@MSG_RefID", Label18.Text + "/C1");
                cmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                cmd.Parameters.AddWithValue("@Certified_Officer", Label15.Text.Trim());
                cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label17.Text.Trim());
                cmd.Parameters.AddWithValue("@SLCG_Appoinment", Label21.Text.Trim());
                cmd.Parameters.AddWithValue("@stage", 3);

                con.Open();
                cmd.ExecuteNonQuery();
                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    "alert('Electricity confirmation Account Branch saved successfully.');",
                    true);
            }
        }

        protected void Button11_Click(object sender, EventArgs e)
        {
            // Get values from session safely
            string MSG_RefID = Session["MSG_RefID"]?.ToString();
            string Certified_Officer_ID = Session["Certified_Officer_ID"]?.ToString();

            // Check before updating
            if (string.IsNullOrWhiteSpace(MSG_RefID) || string.IsNullOrWhiteSpace(Certified_Officer_ID))
            {
                Response.Write("<script>alert('MSG_RefID or Certified_Officer_ID not set in session');</script>");
                return;
            }

            // Proceed with update
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                using (SqlCommand cmdInbox = new SqlCommand(
                    @"UPDATE INBOX
          SET MSG_Status = 'Authorized'
          WHERE MSG_RefID = @MSG_RefID
            AND Certified_Officer_ID = @Certified_Officer_ID",
                    con))
                {
                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);

                    cmdInbox.ExecuteNonQuery();
                }

                using (SqlCommand cmdElectricity = new SqlCommand(
                    @"UPDATE Electricity_Conformation
          SET C_Status = @C_Status,
              Authorise_Date = @AuthoriseDate
          WHERE MSG_RefID = @MSG_RefID
            AND Certified_Officer_ID = @Certified_Officer_ID",
                    con))
                {
                    cmdElectricity.Parameters.AddWithValue("@C_Status", "Authorized");
                    cmdElectricity.Parameters.AddWithValue("@AuthoriseDate", DateTime.Now);
                    cmdElectricity.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmdElectricity.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);

                    cmdElectricity.ExecuteNonQuery();
                }
            }

            string sql = @"SELECT MSG_RefID, Certified_Officer_ID
               FROM Electricity_Conformation
               WHERE Invoice_Number = @Invoice_Number
               AND stage = 2";

            using (SqlConnection con = new SqlConnection(strcon))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        string MSG_RefID1 = dr["MSG_RefID"].ToString();
                        string Certified_Officer_ID1 = dr["Certified_Officer_ID"].ToString();

                        using (SqlConnection con1 = new SqlConnection(strcon2))
                        {
                            SqlCommand cmd1 = new SqlCommand(
                                @"INSERT INTO INBOX
          (MSG_RefID, MSG_Type, Certified_officer_ID)
          VALUES
          (@MSG_RefID, @MSG_Type, @Certified_officer_ID)", con1);

                            cmd1.Parameters.AddWithValue("@MSG_RefID", MSG_RefID1);
                            cmd1.Parameters.AddWithValue("@MSG_Type", "ELECONF");
                            cmd1.Parameters.AddWithValue("@Certified_officer_ID", Certified_Officer_ID1);

                            con1.Open();
                            cmd1.ExecuteNonQuery();
                        }

                        ScriptManager.RegisterStartupScript(
                            this,
                            this.GetType(),
                            "closeAndRefresh",
                            @"alert('Authorization completed successfully.');
      if (window.opener && !window.opener.closed) {
          window.opener.location.href = 'Inbox.aspx';
      }
      window.close();",
                            true
                        );
                    }
                    else
                    {
                        Response.Write("<script>alert('No approved record found');</script>");
                    }
                }
            }
        }

        protected void Button12_Click(object sender, EventArgs e)
        {
            // Get values from session safely
            string MSG_RefID = Session["MSG_RefID"]?.ToString();
            string Certified_Officer_ID = Session["Certified_Officer_ID"]?.ToString();

            // Check before updating
            if (string.IsNullOrWhiteSpace(MSG_RefID) || string.IsNullOrWhiteSpace(Certified_Officer_ID))
            {
                Response.Write("<script>alert('MSG_RefID or Certified_Officer_ID not set in session');</script>");
                return;
            }

            // Proceed with update
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                using (SqlCommand cmdInbox = new SqlCommand(
                    @"UPDATE INBOX
          SET MSG_Status = 'Authorized'
          WHERE MSG_RefID = @MSG_RefID
            AND Certified_Officer_ID = @Certified_Officer_ID",
                    con))
                {
                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);

                    cmdInbox.ExecuteNonQuery();
                }

                using (SqlCommand cmdElectricity = new SqlCommand(
                    @"UPDATE Electricity_Conformation
          SET C_Status = @C_Status,
              Authorise_Date = @AuthoriseDate
          WHERE MSG_RefID = @MSG_RefID
            AND Certified_Officer_ID = @Certified_Officer_ID",
                    con))
                {
                    cmdElectricity.Parameters.AddWithValue("@C_Status", "Authorized");
                    cmdElectricity.Parameters.AddWithValue("@AuthoriseDate", DateTime.Now);
                    cmdElectricity.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmdElectricity.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);

                    cmdElectricity.ExecuteNonQuery();
                }
            }

            string sql = @"SELECT MSG_RefID, Certified_Officer_ID
               FROM Electricity_Conformation
               WHERE Invoice_Number = @Invoice_Number
               AND stage = 3";

            using (SqlConnection con = new SqlConnection(strcon))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        string MSG_RefID1 = dr["MSG_RefID"].ToString();
                        string Certified_Officer_ID1 = dr["Certified_Officer_ID"].ToString();

                        using (SqlConnection con1 = new SqlConnection(strcon2))
                        {
                            SqlCommand cmd1 = new SqlCommand(
                                @"INSERT INTO INBOX
          (MSG_RefID, MSG_Type, Certified_officer_ID)
          VALUES
          (@MSG_RefID, @MSG_Type, @Certified_officer_ID)", con1);

                            cmd1.Parameters.AddWithValue("@MSG_RefID", MSG_RefID1);
                            cmd1.Parameters.AddWithValue("@MSG_Type", "ELECONF");
                            cmd1.Parameters.AddWithValue("@Certified_officer_ID", Certified_Officer_ID1);

                            con1.Open();
                            cmd1.ExecuteNonQuery();
                        }

                        ScriptManager.RegisterStartupScript(
                            this,
                            this.GetType(),
                            "closeAndRefresh",
                            @"alert('Authorization completed successfully.');
      if (window.opener && !window.opener.closed) {
          window.opener.location.href = 'Inbox.aspx';
      }
      window.close();",
                            true
                        );
                    }
                    else
                    {
                        Response.Write("<script>alert('No approved record found');</script>");
                    }
                }
            }
        }

        protected void Button13_Click(object sender, EventArgs e)
        {
            // Get values from session safely
            string MSG_RefID = Session["MSG_RefID"]?.ToString();
            string Certified_Officer_ID = Session["Certified_Officer_ID"]?.ToString();

            // Check before updating
            if (string.IsNullOrWhiteSpace(MSG_RefID) || string.IsNullOrWhiteSpace(Certified_Officer_ID))
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "sessionError",
                    "alert('MSG_RefID or Certified Officer ID not set in session');",
                    true
                );
                return;
            }

            // Proceed with update
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                using (SqlCommand cmdInbox = new SqlCommand(
                    @"UPDATE INBOX
          SET MSG_Status = 'Authorized'
          WHERE MSG_RefID = @MSG_RefID
            AND Certified_Officer_ID = @Certified_Officer_ID",
                    con))
                {
                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmdInbox.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);
                    cmdInbox.ExecuteNonQuery();
                }

                using (SqlCommand cmdElectricity = new SqlCommand(
                    @"UPDATE Electricity_Conformation
          SET C_Status = @C_Status,
              Authorise_Date = @AuthoriseDate
          WHERE MSG_RefID = @MSG_RefID
            AND Certified_Officer_ID = @Certified_Officer_ID",
                    con))
                {
                    cmdElectricity.Parameters.AddWithValue("@C_Status", "Authorized");
                    cmdElectricity.Parameters.AddWithValue("@AuthoriseDate", DateTime.Now);
                    cmdElectricity.Parameters.AddWithValue("@MSG_RefID", MSG_RefID);
                    cmdElectricity.Parameters.AddWithValue("@Certified_Officer_ID", Certified_Officer_ID);
                    cmdElectricity.ExecuteNonQuery();
                }
            }

            // Close this tab & refresh Inbox.aspx
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "closeAndRefresh",
                @"alert('Authorization completed successfully.');
      if (window.opener && !window.opener.closed) {
          window.opener.location.href = 'Inbox.aspx';
      }
      window.close();",
                true
            );
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                // 1️⃣ Check current status
                SqlCommand checkCmd = new SqlCommand(
                    @"SELECT C_Status
          FROM Electricity_Conformation
          WHERE Invoice_Number = @Invoice_Number
            AND stage = 1", con);

                checkCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());

                object statusObj = checkCmd.ExecuteScalar();

                if (statusObj == null)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('No record found for this invoice.');",
                        true);
                    return;
                }

                string currentStatus = statusObj.ToString();

                // 2️⃣ If already authorized
                if (currentStatus.Equals("Authorized", StringComparison.OrdinalIgnoreCase))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to update. This invoice is already authorized.');",
                        true);
                    return;
                }

                // 3️⃣ If Pending → allow update
                SqlCommand updateCmd = new SqlCommand(
                    @"UPDATE Electricity_Conformation
          SET Certified_Officer = @Certified_Officer,
              Certified_Officer_ID = @Certified_Officer_ID,
              SLCG_Appoinment = @SLCG_Appoinment
          WHERE Invoice_Number = @Invoice_Number
            AND stage = 1
            AND C_Status = 'Pending'", con);

                updateCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                updateCmd.Parameters.AddWithValue("@Certified_Officer", Label8.Text.Trim());
                updateCmd.Parameters.AddWithValue("@Certified_Officer_ID", Label9.Text.Trim());
                updateCmd.Parameters.AddWithValue("@SLCG_Appoinment", Label19.Text.Trim());

                int rowsAffected = updateCmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Record updated successfully.');",
                        true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to update the record.');",
                        true);
                }
            }
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                // 1️⃣ Check current status
                SqlCommand checkCmd = new SqlCommand(
                    @"SELECT C_Status
          FROM Electricity_Conformation
          WHERE Invoice_Number = @Invoice_Number
            AND stage = 2", con);

                checkCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());

                object statusObj = checkCmd.ExecuteScalar();

                if (statusObj == null)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('No record found for this invoice.');",
                        true);
                    return;
                }

                string currentStatus = statusObj.ToString();

                // 2️⃣ Block if already authorized
                if (currentStatus.Equals("Authorized", StringComparison.OrdinalIgnoreCase))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to update. This invoice is already authorized.');",
                        true);
                    return;
                }

                // 3️⃣ Update only if Pending
                SqlCommand updateCmd = new SqlCommand(
                    @"UPDATE Electricity_Conformation
          SET Certified_Officer = @Certified_Officer,
              Certified_Officer_ID = @Certified_Officer_ID,
              SLCG_Appoinment = @SLCG_Appoinment
          WHERE Invoice_Number = @Invoice_Number
            AND stage = 2
            AND C_Status = 'Pending'", con);

                updateCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                updateCmd.Parameters.AddWithValue("@Certified_Officer", Label11.Text.Trim());
                updateCmd.Parameters.AddWithValue("@Certified_Officer_ID", Label13.Text.Trim());
                updateCmd.Parameters.AddWithValue("@SLCG_Appoinment", Label20.Text.Trim());

                int rowsAffected = updateCmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Record updated successfully.');",
                        true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to update the record.');",
                        true);
                }
            }
        }

        protected void Button10_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();

                // 1️⃣ Check current status
                SqlCommand checkCmd = new SqlCommand(
                    @"SELECT C_Status
          FROM Electricity_Conformation
          WHERE Invoice_Number = @Invoice_Number
            AND stage = 3", con);

                checkCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());

                object statusObj = checkCmd.ExecuteScalar();

                if (statusObj == null)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('No record found for this invoice.');",
                        true);
                    return;
                }

                string currentStatus = statusObj.ToString();

                // 2️⃣ Block if already authorized
                if (currentStatus.Equals("Authorized", StringComparison.OrdinalIgnoreCase))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to update. This invoice is already authorized.');",
                        true);
                    return;
                }

                // 3️⃣ Update only if Pending
                SqlCommand updateCmd = new SqlCommand(
                    @"UPDATE Electricity_Conformation
          SET Certified_Officer = @Certified_Officer,
              Certified_Officer_ID = @Certified_Officer_ID,
              SLCG_Appoinment = @SLCG_Appoinment
          WHERE Invoice_Number = @Invoice_Number
            AND stage = 3
            AND C_Status = 'Pending'", con);

                updateCmd.Parameters.AddWithValue("@Invoice_Number", Label3.Text.Trim());
                updateCmd.Parameters.AddWithValue("@Certified_Officer", Label15.Text.Trim());
                updateCmd.Parameters.AddWithValue("@Certified_Officer_ID", Label17.Text.Trim());
                updateCmd.Parameters.AddWithValue("@SLCG_Appoinment", Label21.Text.Trim());

                int rowsAffected = updateCmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Record updated successfully.');",
                        true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to update the record.');",
                        true);
                }
            }
        }
    }
}