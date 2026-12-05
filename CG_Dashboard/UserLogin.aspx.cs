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
    public partial class UserLogin : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Nameforlogin;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Member_Sign_Up WHERE Login_ID=@login AND UPassword=@pwd AND U_Status='Active'",
                    con);

                cmd.Parameters.AddWithValue("@login", TextBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@pwd", TextBox2.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string nameForLogin = dr["Name_with_Initials"].ToString();

                    Session["Login_ID"] = dr["Login_ID"].ToString();
                    Session["NIC_Number"] = dr["NIC_Number"].ToString();
                    Session["User_type"] = dr["User_type"].ToString();
                    Session["Clearance_level"] = dr["Clearance_level"].ToString();
                    Session["U_Status"] = dr["U_Status"].ToString();

                    string initial, surname;
                    initial= dr["Initials"].ToString();
                    surname = dr["SurName"].ToString();
                    Session["Name_with_Initials"] = initial+" "+ surname;

                    // Set session and redirect server-side to ensure session persists
                    Response.Redirect("~/Home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "loginFail",
                        "alert('Invalid credentials or please contact SLCG IT Department for account activation');",
                        true
                    );
                }

                con.Close();


            }
            catch (Exception ex)
            {

            }
        }
    }
}