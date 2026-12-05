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
    public partial class Vessels_On_Distress_SAR : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string refdate,reporteddate;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                
            }
            //refdate = Calendar1.SelectedDate.ToShortDateString();
            Label3.Text= Calendar1.SelectedDate.ToShortDateString();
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
                cmd2.CommandText = "select Vessel_Name,Reported_Incident,FORMAT(Reported_Date,'dd/MM/yyyy') As Reported_Date,Remarks  from Distress_SAR where R_Date='" + Label3.Text + "'";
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

                SqlCommand cmd1 = new SqlCommand("INSERT INTO Distress_SAR(Vessel_Name,Reported_Incident,Reported_Date,Remarks,R_Date) values(@Vessel_Name,@Reported_Incident,@Reported_Date,@Remarks,@R_Date)", con1);

                
                cmd1.Parameters.AddWithValue("@Vessel_Name", TextBox5.Text.Trim());
                cmd1.Parameters.AddWithValue("@Reported_Incident", TextBox6.Text.Trim());
                cmd1.Parameters.AddWithValue("@Reported_Date", Label4.Text.Trim());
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
                cmd2.CommandText = "select Vessel_Name,Reported_Incident,FORMAT(Reported_Date,'dd/MM/yyyy') As Reported_Date,Remarks  from Distress_SAR where R_Date='" + Label3.Text + "'";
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

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label3.Text= Calendar1.SelectedDate.ToShortDateString();
        }

        protected void Calendar2_SelectionChanged(object sender, EventArgs e)
        {
            Label4.Text= Calendar2.SelectedDate.ToShortDateString();
        }
    }
}