using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Data;
using System.Web.Services.Description;

namespace CG_Dashboard
{
    public partial class Master_Bill_Cerculation : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string type, invoiceid, NewEID;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Label10.Text = "ELB";
            if (!this.IsPostBack)
            {
                this.BindGrid();



                if (!this.IsPostBack)
                {
                    string constr = ConfigurationManager.ConnectionStrings["CGDash"].ToString();
                    // connection string  
                    SqlConnection con = new SqlConnection(constr);
                    con.Open();

                    SqlCommand com = new SqlCommand("select Account_Number from SLCG_Electricity_Accounts", con);
                    // table name   
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataSet ds = new DataSet();
                    da.Fill(ds);  // fill dataset  
                    Dropdownlist2.DataTextField = ds.Tables[0].Columns["Account_Number"].ToString(); // text field name of table dispalyed in dropdown       
                    Dropdownlist2.DataValueField = ds.Tables[0].Columns["Account_Number"].ToString();
                    // to retrive specific  textfield name   
                    Dropdownlist2.DataSource = ds.Tables[0];      //assigning datasource to the dropdownlist  
                    Dropdownlist2.DataBind();
                    //binding dropdownlist  

                    try
                    {
                        SqlConnection con11 = new SqlConnection(PCGDASHBOARD);
                        if (con11.State == ConnectionState.Closed)
                        {
                            con11.Open();
                        }

                        SqlCommand cmd11 = new SqlCommand("select Account_Number,Certified_officer,Certified_officer_ID from SLCG_Electricity_Accounts where Account_Number ='" + Dropdownlist2.SelectedValue + "'", con);
                        SqlDataAdapter da11 = new SqlDataAdapter(cmd11);
                        DataTable dt11 = new DataTable();
                        da11.Fill(dt11);

                        if (dt11.Rows.Count >= 1)
                        {

                            Label2.Text = dt11.Rows[0][0].ToString();
                            Label4.Text = dt11.Rows[0][1].ToString();
                            Label6.Text = dt11.Rows[0][2].ToString();

                        }
                        else
                        {
                            Response.Write("<script>alert('Invalid Registration Number');</script>");
                        }
                        //type = Label10.Text;
                        //invoiceid = TextBox3.Text;
                        //NewEID = (type + '-' + invoiceid).ToString();
                        //Label10.Text = NewEID;

                    }
                    catch (Exception ex)
                    {
                        Response.Write("<script>alert('" + ex.Message + "');</script>");

                    }


                }
            }
            SqlConnection con1 = new SqlConnection(PCGDASHBOARD);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select * from SLCG_Electricity_Masterbill ";
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            //GridView4.DataSource = dt1;            
            //GridView4.DataBind();

            GridView1.DataSource = dt1;
            GridView1.DataBind();
            con1.Close();

            SqlConnection con2 = new SqlConnection(PCGDASHBOARD);
            if (con2.State == ConnectionState.Open)
            {
                con2.Close();
            }
            con2.Open();
            SqlCommand cmd2 = con2.CreateCommand();
            cmd2.CommandType = CommandType.Text;
            cmd2.CommandText = "select ERecord_ID,MSG_RefID,Invoice_Number,Account_Number,Certified_Officer,Remarks,Bill_Status from Electricity_Forward where Bill_Status='Pending'";
            cmd2.ExecuteNonQuery();
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
            da2.Fill(dt2);
            GridView4.DataSource = dt2;
            GridView4.DataBind();
            con2.Close();

        }

        private void BindGrid()
        {
            string query = "select * from SLCG_Electricity_Masterbill";
            string constr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(query))
                {
                    cmd.Connection = con;
                    con.Open();
                    GridView1.DataSource = cmd.ExecuteReader();
                    GridView1.DataBind();
                    con.Close();
                }
            }
        }

        protected void DownloadFile(object sender, EventArgs e)
        {
            int id = int.Parse((sender as LinkButton).CommandArgument);
            byte[] bytes;
            string Invoice_Number, Document_Name;
            string query = "SELECT Invoice_Number, Document_Name,Invoice FROM SLCG_Electricity_Masterbill WHERE ID=@ID";
            string constr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(query))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Connection = con;
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        sdr.Read();
                        bytes = (byte[])sdr["Invoice"];
                        Invoice_Number = sdr["Invoice_Number"].ToString();
                        Document_Name = sdr["Document_Name"].ToString();
                    }
                    con.Close();
                }
            }
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = Invoice_Number;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Document_Name);
            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("ELECTRICITY_ACCOUNTS.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("Master_Bill_Cerculation.aspx");
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            string filename = Path.GetFileName(FileUpload1.PostedFile.FileName);
            string contentType = FileUpload1.PostedFile.ContentType;
            using (Stream fs = FileUpload1.PostedFile.InputStream)
            {
                using (BinaryReader br = new BinaryReader(fs))
                {
                    byte[] bytes = br.ReadBytes((Int32)fs.Length);
                    string constr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(constr))
                    {
                        string query = "INSERT INTO SLCG_Electricity_Masterbill(Invoice_Number,Document_Name,Invoice) VALUES (@Invoice_Number,@Document_Name,@Invoice)";
                        using (SqlCommand cmd = new SqlCommand(query))
                        {
                            cmd.Connection = con;
                            cmd.Parameters.AddWithValue("@Invoice_Number", TextBox1.Text.Trim());
                            cmd.Parameters.AddWithValue("@Document_Name", filename);
                            cmd.Parameters.AddWithValue("@Invoice", bytes);
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
            }
            lblMessage.Text = "File uploaded successfully.";
            try
            {
                SqlConnection con2 = new SqlConnection(PCGDASHBOARD);
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }
                con2.Open();
                SqlCommand cmd2 = con2.CreateCommand();
                cmd2.CommandType = CommandType.Text;
                cmd2.CommandText = "select * from SLCG_Electricity_Masterbill";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();

                TextBox3.Text=TextBox1.Text;
            }
            catch (Exception ex)
            {

            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Label10.Text = "ELB";
            SqlConnection con1 = new SqlConnection(PCGDASHBOARD);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select * from SLCG_Electricity_Masterbill where Invoice_Number='" + TextBox3.Text + "'";
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            GridView1.DataSource = dt1;
            GridView1.DataBind();
            con1.Close();
            type=Label10.Text;
            invoiceid=TextBox3.Text;
            NewEID = (type+'-'+invoiceid).ToString();
            Label10.Text = NewEID;

            SqlConnection con2 = new SqlConnection(PCGDASHBOARD);
            if (con2.State == ConnectionState.Open)
            {
                con2.Close();
            }
            con2.Open();
            SqlCommand cmd2 = con2.CreateCommand();
            cmd2.CommandType = CommandType.Text;
            cmd2.CommandText = "select ERecord_ID,MSG_Type,MSG_RefID,Account_Number,Certified_Officer,Remarks,Bill_Status from Electricity_Forward where Invoice_Number='" + TextBox3.Text + "'";
            cmd2.ExecuteNonQuery();
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
            da2.Fill(dt2);
            GridView4.DataSource = dt2;
            GridView4.DataBind();
            con2.Close();
        }

        protected void Accountadd_Click(object sender, EventArgs e)
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    string query = "INSERT INTO Electricity_Forward(MSG_RefID,MSG_Type,Invoice_Number,Account_Number,Certified_Officer,Certified_Officer_ID,Remarks) VALUES (@MSG_RefID,@MSG_Type,@Invoice_Number,@Account_Number,@Certified_Officer,@Certified_Officer_ID,@Remarks)";
                    using (SqlCommand cmd = new SqlCommand(query))
                    {
                        cmd.Connection = con;
                        cmd.Parameters.AddWithValue("@MSG_Type", Label7.Text.Trim());
                        cmd.Parameters.AddWithValue("@MSG_RefID", Label10.Text.Trim());
                        cmd.Parameters.AddWithValue("@Invoice_Number", TextBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@Account_Number", Label2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Certified_Officer", Label4.Text.Trim());
                        cmd.Parameters.AddWithValue("@Certified_Officer_ID", Label6.Text.Trim());
                        cmd.Parameters.AddWithValue("@Remarks", TextBox4.Text.Trim());
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                SqlConnection con1 = new SqlConnection(PCGDASHBOARD);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select ERecord_ID,MSG_Type,MSG_RefID,Account_Number,Certified_Officer,Remarks,Bill_Status from Electricity_Forward where MSG_RefID='" + Label10.Text.Trim() + "'";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView4.DataSource = dt1;
                GridView4.DataBind();
                con1.Close();


                string constr3 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
                using (SqlConnection con3 = new SqlConnection(constr3))
                {
                    string query3 = "INSERT INTO INBOX(MSG_RefID,MSG_Type,Certified_Officer_ID) VALUES (@MSG_RefID,@MSG_Type,@Certified_Officer_ID)";
                    using (SqlCommand cmd3 = new SqlCommand(query3))
                    {
                        cmd3.Connection = con3;
                        cmd3.Parameters.AddWithValue("@MSG_Type", Label7.Text.Trim());
                        cmd3.Parameters.AddWithValue("@MSG_RefID", Label10.Text.Trim());
                        cmd3.Parameters.AddWithValue("@Certified_Officer_ID", Label6.Text.Trim());
                        con3.Open();
                        cmd3.ExecuteNonQuery();
                        con3.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(PCGDASHBOARD);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("DELETE from Electricity_Forward WHERE ERecord_ID='" + TextBox5.Text.Trim() + "'", con);

                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('Record Deleted Successfully');</script>");
                GridView4.DataBind();



                SqlConnection con1 = new SqlConnection(PCGDASHBOARD);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select ERecord_ID,MSG_RefID,Invoice_Number,Account_Number,Certified_Officer,Remarks,Bill_Status from Electricity_Forward where MSG_RefID='" + Label10.Text.Trim() + "'";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView4.DataSource = dt1;
                GridView4.DataBind();
                con1.Close();

                SqlConnection con3 = new SqlConnection(PCGDASHBOARD);
                if (con3.State == ConnectionState.Closed)
                {
                    con3.Open();
                }
                SqlCommand cmd3 = new SqlCommand("DELETE from INBOX WHERE MSG_RefID ='" + Label10.Text.Trim() + "'", con3);
                cmd3.ExecuteNonQuery();
                con3.Close();
               

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(PCGDASHBOARD);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("DELETE from SLCG_Electricity_Masterbill WHERE Invoice_Number='" + TextBox3.Text.Trim() + "'", con);

                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('Masterbill  Deleted Successfully');</script>");
                GridView1.DataBind();
                Response.Redirect("Master_Bill_Cerculation.aspx");

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Dropdownlist2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(PCGDASHBOARD);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("select Account_Number,Certified_officer,Certified_officer_ID from SLCG_Electricity_Accounts where Account_Number ='" + Dropdownlist2.SelectedValue + "'", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count >= 1)
                {

                    Label2.Text = dt.Rows[0][0].ToString();
                    Label4.Text = dt.Rows[0][1].ToString();
                    Label6.Text = dt.Rows[0][2].ToString();

                }
                else
                {
                    Response.Write("<script>alert('Invalid Registration Number');</script>");
                }
                //type = Label10.Text;
                //invoiceid = TextBox3.Text;
                //NewEID = (type + '-' + invoiceid).ToString();
                //Label10.Text = NewEID;

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");

            }
        }
    }
}