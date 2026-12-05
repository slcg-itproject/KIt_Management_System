using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace CG_Dashboard
{
    public partial class SLCG_Ships_Craft : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Ref1;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Ref1 = Session["fullname"].ToString();
            
            
            SqlConnection con1 = new SqlConnection(strcon2);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description  from Ship_Craft ";
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            GridView1.DataSource = dt1;
            //GridView1.datetime
            //dateOfBirth.DefaultCellStyle.Format = "MM/dd/yyyy";
            GridView1.DataBind();
            con1.Close();

            if (!Page.IsPostBack)
            {
                
                SqlConnection con = new SqlConnection(strcon);
                string com = "Select Location from Location";
                SqlDataAdapter adpt = new SqlDataAdapter(com, con);
                DataTable dt = new DataTable();
                adpt.Fill(dt);
                DropDownList2.DataSource = dt;
                DropDownList2.DataBind();
                //DropDownList1.DataTextField = "Location";
                DropDownList2.DataValueField = "Location";
                DropDownList2.DataBind();
            }

        }

        private void AddNewShip_Craft()
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("INSERT INTO Ship_Craft(Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description) values(@Ship_Craft,@Location,@OP_NOP_Status,@NOP_Date,@Description)", con);

                cmd.Parameters.AddWithValue("@Ship_Craft", TextBox15.Text.Trim());
                cmd.Parameters.AddWithValue("@Location", DropDownList2.Text.Trim());
                cmd.Parameters.AddWithValue("@OP_NOP_Status", DropDownList3.Text.Trim());
                cmd.Parameters.AddWithValue("@NOP_Date", Label5.Text.Trim()); 
                cmd.Parameters.AddWithValue("@Description", TextBox5.Text.Trim());

                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('Ship / Craft added Successfully');</script>");
                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description  from Ship_Craft ";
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

        bool checkIfShip_craftExist()
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("SELECT * from Ship_Craft where Ship_Craft='" + TextBox15.Text.Trim() + "';", con);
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


        private void UpdateShip_Craft()
        {
            try
            {
                if (DropDownList3.Text == "N/OP")
                {
                    SqlConnection con = new SqlConnection(strcon);
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    SqlCommand cmd = new SqlCommand("UPDATE Ship_Craft SET Location=@Location,OP_NOP_Status=@OP_NOP_Status,NOP_Date=@NOP_Date,Description=@Description  WHERE Ship_Craft='" + TextBox15.Text.Trim() + "'", con);

                    string text = DropDownList2.SelectedItem.Text;
                    cmd.Parameters.AddWithValue("@Location", DropDownList2.Text);
                    cmd.Parameters.AddWithValue("@OP_NOP_Status", DropDownList3.Text);
                    cmd.Parameters.AddWithValue("@NOP_Date", Label5.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", TextBox5.Text.Trim());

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
                    cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description  from Ship_Craft";
                    cmd1.ExecuteNonQuery();
                    DataTable dt1 = new DataTable();
                    SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                    da1.Fill(dt1);
                    GridView1.DataSource = dt1;
                    GridView1.DataBind();
                    con1.Close();
                }
                else if(DropDownList3.Text=="OP")
                {
                    SqlConnection con = new SqlConnection(strcon);
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    SqlCommand cmd = new SqlCommand("UPDATE Ship_Craft SET Location=@Location,OP_NOP_Status=@OP_NOP_Status,NOP_Date=@NOP_Date,Description=@Description  WHERE Ship_Craft='" + TextBox15.Text.Trim() + "'", con);

                    string text = DropDownList2.SelectedItem.Text;
                    cmd.Parameters.AddWithValue("@Location", DropDownList2.Text);
                    cmd.Parameters.AddWithValue("@OP_NOP_Status", DropDownList3.Text);
                    cmd.Parameters.AddWithValue("@NOP_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", TextBox5.Text.Trim());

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
                    cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description  from Ship_Craft";
                    cmd1.ExecuteNonQuery();
                    DataTable dt1 = new DataTable();
                    SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                    da1.Fill(dt1);
                    GridView1.DataSource = dt1;
                    GridView1.DataBind();
                    con1.Close();

                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (checkIfShip_craftExist())
            {
                Response.Write("<script>alert('Ship / Craft with this Registration Number already Exist. You cannot add another  with the same Registration ');</script>");
            }
            else
            {
                AddNewShip_Craft();
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label5.Text = Calendar1.SelectedDate.ToShortDateString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (checkIfShip_craftExist())
            {
                UpdateShip_Craft();

            }
            else
            {
                Response.Write("<script>alert('Author does not exist');</script>");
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

                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Ship_Craft WHERE Ship_Craft=@ship", con);
                cmd.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = TextBox15.Text.Trim();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count >= 1)
                {
                    
                    DropDownList2.Text = dt.Rows[0][1].ToString();
                    DropDownList3.Text = dt.Rows[0][2].ToString();
                    Calendar1.SelectedDate = Convert.ToDateTime(dt.Rows[0][3].ToString());
                    TextBox5.Text = dt.Rows[0][4].ToString();

                }
                else
                {
                    Response.Write("<script>alert('Invalid Registration Number');</script>");
                }


            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");

            }
            SqlConnection con1 = new SqlConnection(strcon2);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description from Ship_Craft where Ship_Craft=@ship";
            cmd1.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = TextBox15.Text.Trim();
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            GridView1.DataSource = dt1;
            GridView1.DataBind();
            con1.Close();
        }
    }
}
