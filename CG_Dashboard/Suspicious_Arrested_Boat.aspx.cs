using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection.Emit;

namespace CG_Dashboard
{
    public partial class Suspicious_Arrested_Boat : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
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
                cmd2.CommandText = "select Region,Vessel_Name,Vessel_Number,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks   from Suspicious_Arrested_Boat where R_Date='" + Label3.Text + "'";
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

               Label3.Text= Calendar1.SelectedDate.ToShortDateString(); 
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Closed)
                {
                    con1.Open();
                }

                SqlCommand cmd1 = new SqlCommand("INSERT INTO Suspicious_Arrested_Boat(Region,Vessel_Name,Vessel_Number,Arrested_Date,Remarks,R_Date) values(@Region,@Vessel_Name,@Vessel_Number,@Arrested_Date,@Remarks,@R_Date)", con1);

                cmd1.Parameters.AddWithValue("@Region", DropDownList3.Text.Trim());
                cmd1.Parameters.AddWithValue("@Vessel_Name", TextBox5.Text.Trim());
                cmd1.Parameters.AddWithValue("@Vessel_Number", TextBox6.Text.Trim());
                cmd1.Parameters.AddWithValue("@Arrested_Date", TextBox7.Text.Trim());
                cmd1.Parameters.AddWithValue("@Remarks", TextBox2.Text.Trim());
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
                cmd2.CommandText = "select Region,Vessel_Name,Vessel_Number,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks   from Suspicious_Arrested_Boat where R_Date='" + Label3.Text + "'";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
                TextBox2.Text = "";
                TextBox5.Text = "";
                TextBox6.Text = "";
                TextBox7.Text = "";

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label3.Text = "";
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
                cmd2.CommandText = "select Region,Vessel_Name,Vessel_Number,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks   from Suspicious_Arrested_Boat where R_Date='" + Label3.Text + "'";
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
        }
    }
}