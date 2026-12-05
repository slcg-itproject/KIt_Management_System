using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Reflection.Emit;

namespace CG_Dashboard
{
    public partial class Fishing_vessels_in_Custody : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select Regional_Director,Location,Vessel_Number,Vessel_Name,Vessel_Type,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(Released_Date,'dd/MM/yyyy') As Released_Date from Fishing_Vessels_IN_Custody";
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
                con.Close();

                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Closed)
                {
                    con1.Open();

                }

                SqlCommand cmd1 = new SqlCommand("Select Location from Arrested_Location where Regional_Director='RDSR'", con);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                if (dr1.HasRows)
                {

                    while (dr1.Read())
                    {

                        DropDownList1.Items.Add(dr1.GetValue(0).ToString());

                    }

                }


            }
            catch (Exception ex)
            {

            }
        }

        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList1.Items.Clear();
            SqlConnection con = new SqlConnection(strcon);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();

            }

            SqlCommand cmd = new SqlCommand("Select Location from Arrested_Location where Regional_Director='" + DropDownList3.Text.Trim() + "' group by Location", con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {

                while (dr.Read())
                {

                    DropDownList1.Items.Add(dr.GetValue(0).ToString());

                }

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

                SqlCommand cmd1 = new SqlCommand("INSERT INTO Fishing_Vessels_IN_Custody(Regional_Director,Location,Vessel_Number,Vessel_Name,Vessel_Type,Arrested_Date,Remarks) values(@Regional_Director,@Location,@Vessel_Number,@Vessel_Name,@Vessel_Type,@Arrested_Date,@Remarks)", con1);

                cmd1.Parameters.AddWithValue("@Regional_Director", DropDownList3.Text.Trim());
                cmd1.Parameters.AddWithValue("@Location", DropDownList1.Text.Trim());
                cmd1.Parameters.AddWithValue("@Vessel_Number", TextBox6.Text.Trim());
                cmd1.Parameters.AddWithValue("@Vessel_Name", TextBox5.Text.Trim());
                cmd1.Parameters.AddWithValue("@Vessel_Type", DropDownList2.Text.Trim());
                cmd1.Parameters.AddWithValue("@Arrested_Date", TextBox7.Text.Trim());
                cmd1.Parameters.AddWithValue("@Remarks", TextBox2.Text.Trim());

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
                cmd2.CommandText = "select Regional_Director,Location,Vessel_Number,Vessel_Name,Vessel_Type,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(Released_Date,'dd/MM/yyyy') As Released_Date from Fishing_Vessels_IN_Custody ";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView1.DataSource = dt2;
                GridView1.DataBind();
                con2.Close();
                TextBox6.Text = "";
                TextBox5.Text = "";
                TextBox7.Text = "";
                TextBox2.Text = "";
                TextBox1.Text = "";

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Fishing_Vessels_IN_Custody WHERE Vessel_Number=@number", con);
                cmd.Parameters.Add("@number", SqlDbType.VarChar, 30).Value = TextBox6.Text.Trim();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count >= 1)
                {

                    DropDownList3.Text = dt.Rows[0][1].ToString();
                    DropDownList1.Text = dt.Rows[0][2].ToString();
                    TextBox6.Text = dt.Rows[0][3].ToString();
                    TextBox5.Text = dt.Rows[0][4].ToString();
                    DropDownList2.Text= dt.Rows[0][5].ToString();
                    TextBox7.Text =Convert.ToDateTime( dt.Rows[0][6]).ToString("dd/MMM/yyyy");
                    TextBox2.Text= dt.Rows[0][7].ToString();
                    TextBox1.Text = Convert.ToDateTime(dt.Rows[0][8]).ToString("dd/MMM/yyyy");
                }
                else
                {
                    Response.Write("<script>alert('Invalid Registration Number');</script>");
                }


            }
            catch (Exception ex)
            {
               // Response.Write("<script>alert('" + ex.Message + "');</script>");

            }
            SqlConnection con1 = new SqlConnection(strcon2);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select Regional_Director,Location,Vessel_Number,Vessel_Name,Vessel_Type,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(Released_Date,'dd/MM/yyyy') As Released_Date from Fishing_Vessels_IN_Custody where Vessel_Number=@number";
            cmd1.Parameters.Add("@number", SqlDbType.VarChar, 30).Value = TextBox6.Text.Trim();
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            GridView1.DataSource = dt1;
            GridView1.DataBind();
            con1.Close();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            { 
            SqlConnection con = new SqlConnection(strcon);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            SqlCommand cmd = new SqlCommand("UPDATE Fishing_Vessels_IN_Custody SET Regional_Director=@Regional_Director,Location=@Location,Vessel_Name=@Vessel_Name,Vessel_Type=@Vessel_Type,Arrested_Date=@Arrested_Date,Remarks=@Remarks,Released_Date=@Released_Date WHERE Vessel_Number=@number", con);
            cmd.Parameters.Add("@number", SqlDbType.VarChar, 30).Value = TextBox6.Text.Trim();

            string text = DropDownList2.SelectedItem.Text;
                cmd.Parameters.AddWithValue("@Regional_Director", DropDownList3.Text.Trim());
                cmd.Parameters.AddWithValue("@Location", DropDownList1.Text.Trim());
                cmd.Parameters.AddWithValue("@Vessel_Name", TextBox5.Text.Trim());
                cmd.Parameters.AddWithValue("@Vessel_Type", DropDownList2.Text.Trim());
                cmd.Parameters.AddWithValue("@Arrested_Date", TextBox7.Text.Trim());
                cmd.Parameters.AddWithValue("@Remarks", TextBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@Released_Date", TextBox1.Text.Trim());

                cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script>alert('Ship/Craft Details Updated Updated Successfully');</script>");
            SqlConnection con1 = new SqlConnection(strcon2);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select Regional_Director,Location,Vessel_Number,Vessel_Name,Vessel_Type,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(Released_Date,'dd/MM/yyyy') As Released_Date from Fishing_Vessels_IN_Custody";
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
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
}
    }
}
