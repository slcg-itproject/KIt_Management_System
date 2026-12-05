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
    public partial class Add_Diployment : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Ref1;
        string Dateforinsert;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SqlConnection con = new SqlConnection(strcon);
                string com = "Select Ship_Craft from Ship_Craft";
                SqlDataAdapter adpt = new SqlDataAdapter(com, con);
                DataTable dt = new DataTable();
                adpt.Fill(dt);
                DropDownList2.DataSource = dt;
                DropDownList2.DataBind();
                DropDownList2.DataTextField = "Ship_Craft";
                DropDownList2.DataValueField = "Ship_Craft";
                DropDownList2.DataBind();
            }

            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            DateTime deploymentDate;
            if (!DateTime.TryParse(TextBox3.Text, out deploymentDate))
            {
                Response.Write("<script>alert('Select a valid deployment date');</script>");
                return;
            }
            if (CheckIfExist())
            {
                Response.Write("<script>alert('Deployment already Exist. You cannot add another  with the same Registration ');</script>");
            }
            else
            {
                AddNewRecord();
                
            }

        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();

                }
                SqlCommand cmd = new SqlCommand("select Location from Ship_Craft where Ship_Craft='" + DropDownList2.Text.Trim() + "' ", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        TextBox11.Text= dr.GetValue(0).ToString();
                        
                    }
                   
                }
                

            }
            catch (Exception ex)
            {

            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
             
            TextBox3.Text = Calendar1.SelectedDate.ToShortDateString();
            Dateforinsert = TextBox3.Text;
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
            cmd1.CommandText = "select ID,Ship,Location,Deployment_Time,Sector_Task from CG_Deployment where Deployment_Date=@date";
            cmd1.Parameters.Add("@date", SqlDbType.Date).Value = Calendar1.SelectedDate.Date;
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

        private bool CheckIfExist()
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("SELECT TOP (1) 1 FROM dbo.CG_Deployment WHERE Ship=@ship AND Deployment_Date=@date", con);
                cmd.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = DropDownList2.Text.Trim();
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Parse(TextBox3.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count >= 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
                return false;
            }
        }

        private void AddNewRecord()
        {

            try
            {
                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Closed)
                {
                    con1.Open();
                }

                SqlCommand cmd1 = new SqlCommand("INSERT INTO CG_Deployment(Ship,Location,Deployment_Time,Sector_Task,Deployment_Date) values(@Ship,@Location,@Deployment_Time,@Sector_Task,@Deployment_Date)", con1);

                cmd1.Parameters.AddWithValue("@Ship", DropDownList2.Text.Trim());
                cmd1.Parameters.AddWithValue("@Location", TextBox11.Text.Trim());
                cmd1.Parameters.AddWithValue("@Deployment_Time", TextBox1.Text.Trim());
                cmd1.Parameters.AddWithValue("@Sector_Task", TextBox2.Text.Trim());
                cmd1.Parameters.Add("@Deployment_Date", SqlDbType.Date).Value = DateTime.Parse(TextBox3.Text);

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
                cmd2.CommandText = "select ID,Ship,Location,Deployment_Time,Sector_Task from CG_Deployment where Deployment_Date=@date";
                cmd2.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Parse(TextBox3.Text);
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
                TextBox1.Text = "";
                TextBox2.Text = "";

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
    }
}
