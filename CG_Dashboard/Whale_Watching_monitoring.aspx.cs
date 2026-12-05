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
    public partial class Whale_Watching_monitoring : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Ref1;
        int sum, SS, JS, Ws,police,wl;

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

                SqlCommand cmd1 = new SqlCommand("INSERT INTO Whele_Watching_Duty(Location,SS,JS,WS,Police,WL,Total_Duty,R_Date) values(@Location,@SS,@JS,@WS,@Police,@WL,@Total_Duty,@R_Date)", con1);

                cmd1.Parameters.AddWithValue("@Location", TextBox4.Text.Trim());
                cmd1.Parameters.AddWithValue("@SS", Convert.ToInt32(TextBox5.Text.Trim()));
                cmd1.Parameters.AddWithValue("@JS", Convert.ToInt32(TextBox6.Text.Trim()));
                cmd1.Parameters.AddWithValue("@WS", Convert.ToInt32(TextBox7.Text.Trim()));
                cmd1.Parameters.AddWithValue("@Police", Convert.ToInt32(TextBox2.Text.Trim()));
                cmd1.Parameters.AddWithValue("@WL", Convert.ToInt32(TextBox3.Text.Trim()));
                cmd1.Parameters.AddWithValue("@Total_Duty", Convert.ToInt32(TextBox8.Text.Trim()));
                cmd1.Parameters.AddWithValue("@R_Date", Convert.ToDateTime(Label3.Text.Trim()));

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
                cmd2.CommandText = "select Location,SS,JS,WS,Police,WL,Total_Duty,R_Date  from Whele_Watching_Duty where R_Date='" + Label3.Text + "'";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
                TextBox4.Text = "";
                TextBox5.Text = "0";
                TextBox6.Text = "0";
                TextBox7.Text = "0";
                TextBox2.Text = "0";
                TextBox3.Text = "0";
                TextBox8.Text = "0";

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SS = Convert.ToInt32(TextBox5.Text);
            JS = Convert.ToInt32(TextBox6.Text);
            Ws = Convert.ToInt32(TextBox7.Text);
            police = Convert.ToInt32(TextBox2.Text);
            wl = Convert.ToInt32(TextBox3.Text);
            sum = ((((SS + JS) + Ws) + police) + wl);
            TextBox8.Text = sum.ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Label3.Text = Calendar1.SelectedDate.ToShortDateString();
        }
    }
}