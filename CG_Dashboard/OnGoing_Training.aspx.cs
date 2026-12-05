using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class OnGoing_Training : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            //SqlConnection con1 = new SqlConnection(strcon2);
            //if (con1.State == ConnectionState.Open)
            //{
            //    con1.Close();
            //}
            //con1.Open();
            //SqlCommand cmd1 = con1.CreateCommand();
            //cmd1.CommandType = CommandType.Text;
            //cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description  from Ship_Craft ";
            //cmd1.ExecuteNonQuery();
            //DataTable dt1 = new DataTable();
            //SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            //da1.Fill(dt1);
            //GridView1.DataSource = dt1;
            //GridView1.datetime
            //dateOfBirth.DefaultCellStyle.Format = "MM/dd/yyyy";
            //GridView1.DataBind();
            //con1.Close();

            if (!Page.IsPostBack)
            {

                SqlConnection con = new SqlConnection(strcon);
                string com = "Select Course_Type from Local_Traning_Course group by Course_Type";
                SqlDataAdapter adpt = new SqlDataAdapter(com, con);
                DataTable dt = new DataTable();
                adpt.Fill(dt);
                DropDownList1.DataSource = dt;
                //DropDownList1.DataBind();
                //DropDownList1.DataTextField = "Location";
                DropDownList1.DataValueField = "Course_Type";
                DropDownList1.DataBind();
            }
            Label3.Text = Calendar1.SelectedDate.ToShortDateString();
            try
            {
                SqlConnection con2 = new SqlConnection(strcon);
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }
                con2.Open();
                SqlCommand cmd2 = con2.CreateCommand();
                cmd2.CommandType = CommandType.Text;
                cmd2.CommandText = "select Course_Name,Venue,Remarks, FORMAT(Commence_date,'dd/MM/yyyy') As Commence_date,FORMAT(Terminate_Date,'dd/MM/yyyy') As Terminate_Date from Ongoing_Training where R_Date='" + Label3.Text + "'";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
            }
            catch (Exception ex)
            {

            }

            if (!Page.IsPostBack)
            {

                Label3.Text = Calendar1.SelectedDate.ToShortDateString();
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
                DropDownList2.Items.Clear();
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();

                }

                SqlCommand cmd = new SqlCommand("Select Course_Name from Local_Traning_Course where Course_Type='" + DropDownList1.Text.Trim() + "' group by Course_Name", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    
                    while (dr.Read())
                    {
                        
                        DropDownList2.Items.Add(dr.GetValue(0).ToString());

                    }

                }
           

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Closed)
                {
                    con1.Open();
                }

                SqlCommand cmd1 = new SqlCommand("INSERT INTO Ongoing_Training(Course_Name,Venue,Remarks,Commence_date,Terminate_Date,R_Date) values(@Course_Name,@Venue,@Remarks,@Commence_date,@Terminate_Date,@R_Date)", con1);

                cmd1.Parameters.AddWithValue("@Course_Name", DropDownList2.Text.Trim());
                cmd1.Parameters.AddWithValue("@Venue", TextBox7.Text.Trim());
                cmd1.Parameters.AddWithValue("@Remarks", TextBox1.Text.Trim());
                cmd1.Parameters.AddWithValue("@Commence_date", Calendar2.SelectedDate.ToShortDateString());
                cmd1.Parameters.AddWithValue("@Terminate_Date", Calendar3.SelectedDate.ToShortDateString());
                cmd1.Parameters.AddWithValue("@R_Date", Label3.Text.Trim());

                cmd1.ExecuteNonQuery();
                con1.Close();
                Response.Write("<script>alert('record added Successfully');</script>");
                SqlConnection con2 = new SqlConnection(strcon);
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }
                con2.Open();
                SqlCommand cmd2 = con2.CreateCommand();
                cmd2.CommandType = CommandType.Text;
                cmd2.CommandText = "select Course_Name,Venue,Remarks, FORMAT(Commence_date,'dd/MM/yyyy') As Commence_date,FORMAT(Terminate_Date,'dd/MM/yyyy') As Terminate_Date from Ongoing_Training where R_Date='" + Label3.Text + "'";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
                TextBox7.Text = "0";
                TextBox1.Text = "0";

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label3.Text = Calendar1.SelectedDate.ToShortDateString();
            try
            {
                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select Course_Name,Venue,Remarks, FORMAT(Commence_date,'dd/MM/yyyy') As Commence_date,FORMAT(Terminate_Date,'dd/MM/yyyy') As Terminate_Date from Ongoing_Training where R_Date='" + Label3.Text + "'";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView1.DataSource = dt1;
                GridView1.DataBind();
                con1.Close();
            }
            catch (Exception ex)
            {

            }
        }
    }
}