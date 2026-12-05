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
    public partial class AdminLogin : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();

                }
                using (SqlCommand cmd = new SqlCommand("select * from Admin_Table where Login_ID = @login AND UPassword = @pwd", con))
                {
                    cmd.Parameters.AddWithValue("@login", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@pwd", TextBox2.Text.Trim());
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            Response.Write("<script>alert('" + "Welcome Admin " + dr.GetValue(1).ToString() + "');</script>");
                            Session["username"] = dr.GetValue(6).ToString();
                            Session["fullname"] = dr.GetValue(1).ToString();
                            Session["role"] = "Admin";
                            Session["status"] = dr.GetValue(8).ToString();
                            // Ensure permission system uses Login_ID and User_type
                            Session["Login_ID"] = dr["Login_ID"].ToString();
                            Session["User_type"] = "Admin";
                            Session["Name_with_Initials"] = dr[1].ToString();
                            Session["NIC_Number"] = dr["NIC_Number"] != DBNull.Value ? dr["NIC_Number"].ToString() : "";
                        }
                        dr.Close();
                        Response.Redirect("Home.aspx");
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid credentials');</script>");
                    }
                    return;
                }
                

            }
            catch (Exception ex)
            {

            }
        }
    }
}