using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace CG_Dashboard
{
    public partial class Leisure_Boats_yacht_Movement : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Ref1;
        int sum,local,forign,crow;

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

                SqlCommand cmd1 = new SqlCommand("INSERT INTO Leisure_Yacht_movement(Boat_Name,Location,Local_P,Foreign_P,Crew,Total_passengers,Out_Time,In_Time,R_Date) values(@Boat_Name,@Location,@Local_P,@Foreign_P,@Crew,@Total_passengers,@Out_Time,@In_Time,@R_Date)", con1);

                cmd1.Parameters.AddWithValue("@Boat_Name", TextBox4.Text.Trim());
                cmd1.Parameters.AddWithValue("@Location", TextBox11.Text.Trim());
                cmd1.Parameters.AddWithValue("@Local_P", Convert.ToInt32(TextBox5.Text.Trim()));
                cmd1.Parameters.AddWithValue("@Foreign_P", Convert.ToInt32(TextBox6.Text.Trim()));
                cmd1.Parameters.AddWithValue("@Crew", Convert.ToInt32(TextBox7.Text.Trim()));
                cmd1.Parameters.AddWithValue("@Total_passengers", Convert.ToInt32(TextBox8.Text.Trim()));
                cmd1.Parameters.AddWithValue("@Out_Time", TextBox1.Text.Trim());
                cmd1.Parameters.AddWithValue("@In_Time", TextBox2.Text.Trim());
                cmd1.Parameters.AddWithValue("@R_Date",Convert.ToDateTime( Label3.Text.Trim()));

                cmd1.ExecuteNonQuery();
                con1.Close();
                Response.Write("<script>alert('Deployment record added Successfully');</script>");
                SqlConnection con2 = new SqlConnection(strcon);
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }
                con2.Open();
                SqlCommand cmd2 = con2.CreateCommand();
                cmd2.CommandType = CommandType.Text;
                cmd2.CommandText = "select Boat_Name,Location,Local_P,Foreign_P,Crew,Total_passengers,Out_Time,In_Time,R_Date  from Leisure_Yacht_movement where R_Date='" + Label3.Text + "'";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
                TextBox4.Text = "";
                TextBox11.Text = "";
                TextBox5.Text = "0";
                TextBox6.Text = "0";
                TextBox7.Text = "0";
                TextBox8.Text = "0";
                TextBox1.Text = "";
                TextBox2.Text = "";

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Label3.Text= Calendar1.SelectedDate.ToShortDateString();
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label3.Text= Calendar1.SelectedDate.ToShortDateString();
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
                cmd1.CommandText = "select Boat_Name,Location,Local_P,Foreign_P,Crew,Total_passengers,Out_Time,In_Time,R_Date  from Leisure_Yacht_movement where R_Date='" + Label3.Text + "'";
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

        protected void Button2_Click(object sender, EventArgs e)
        {
            local = Convert.ToInt32(TextBox5.Text);
            forign = Convert.ToInt32(TextBox6.Text);
            crow = Convert.ToInt32(TextBox7.Text);
            sum=local+forign+crow;
            TextBox8.Text=sum.ToString();
        }
    }
}