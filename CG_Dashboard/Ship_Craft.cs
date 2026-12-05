using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services.Description;
using System.Web.UI.Adapters;
using System.ComponentModel;
using System.Web.ModelBinding;
using System.Web.UI.HtmlControls;
using System.Web.Routing;
using System.Web.Caching;
using System.Web.SessionState;
using System.Security.Principal;
using System.Collections;
using System.Reflection.Emit;

namespace CG_Dashboard
{
    public partial class Ship_Craft : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Ref1;


        protected void Page_Load(object sender, EventArgs e)
        {
            // Ref1 = Session["fullname"].ToString();
            SqlConnection con1 = new SqlConnection(strcon2);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description  from Ship_Craft ";
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            GridView1.DataSource = dt1;
            GridView1.DataBind();
            con1.Close();

            if (!Page.IsPostBack)
            {
                SqlConnection con = new SqlConnection(strcon);
                string com = "Select Location from Location";
                SqlDataAdapter adpt = new SqlDataAdapter(com, con);
                DataTable dt = new DataTable();
                adpt.Fill(dt);
                DropDownList1.DataSource = dt;
                DropDownList1.DataBind();
                //DropDownList1.DataTextField = "Location";
                DropDownList1.DataValueField = "Location";
                DropDownList1.DataBind();
            }


        }

        // add importer
        protected void Button2_Click(object sender, EventArgs e)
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

        protected void Button3_Click(object sender, EventArgs e)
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

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (checkIfShip_craftExist())
            {
                DeleteShip_Craft();

            }
            else
            {
                Response.Write("<script>alert('Author does not exist');</script>");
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

                cmd.Parameters.AddWithValue("@Ship_Craft", TextBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@Location", DropDownList1.Text.Trim());
                cmd.Parameters.AddWithValue("@OP_NOP_Status", DropDownList2.Text.Trim());
                cmd.Parameters.AddWithValue("@NOP_Date", Calendar1.SelectedDate.ToShortDateString());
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
                cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description  from Ship_Craft";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView1.DataSource = dt1;
                GridView1.DataBind();
                con1.Close();
                clearForm();
               
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

       
        void clearForm()
        {
            TextBox1.Text = "";
            TextBox5.Text = "";
            DropDownList1.Text = "";
            DropDownList2.Text = "";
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

                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Ship_Craft WHERE Ship_Craft = @ship", con);
                cmd.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = TextBox1.Text.Trim();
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

        private void GetShip_CraftByID()
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Ship_Craft WHERE Ship_Craft = @ship", con);
                cmd.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = TextBox1.Text.Trim();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                if (dt.Rows.Count >= 1)
                {
                    TextBox1.Text = dt.Rows[0][0].ToString();
                    DropDownList1.Text = dt.Rows[0][1].ToString();
                    DropDownList2.Text = dt.Rows[0][2].ToString();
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
        }

        private void UpdateShip_Craft()
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("UPDATE dbo.Ship_Craft SET Location=@Location,OP_NOP_Status=@OP_NOP_Status,NOP_Date=@NOP_Date,Description=@Description WHERE Ship_Craft=@ship", con);
                cmd.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = TextBox1.Text.Trim();

                string text = DropDownList1.SelectedItem.Text;
                cmd.Parameters.AddWithValue("@Location", text);
                cmd.Parameters.AddWithValue("@OP_NOP_Status", DropDownList2.Text);
                cmd.Parameters.AddWithValue("@NOP_Date", Calendar1.SelectedDate.ToShortDateString());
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
                cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description  from Ship_Craft ";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView1.DataSource = dt1;
                GridView1.DataBind();
                con1.Close();
                clearForm();
                
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        private void DeleteShip_Craft()
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                // Retain the craft and its operational history when it is removed from service.
                SqlCommand cmd = new SqlCommand("UPDATE dbo.Ship_Craft SET OP_NOP_Status = 'N/OP', NOP_Date = CAST(GETDATE() AS date) WHERE Ship_Craft = @ship", con);
                cmd.Parameters.Add("@ship", SqlDbType.VarChar, 100).Value = TextBox1.Text.Trim();

                int affected = cmd.ExecuteNonQuery();
                con.Close();
                if (affected == 0) { Response.Write("<script>alert('Ship/Craft not found');</script>"); return; }
                Response.Write("<script>alert('Ship/Craft marked inactive');</script>");
                SqlConnection con1 = new SqlConnection(strcon2);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description  from Ship_Craft ";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView1.DataSource = dt1;
                GridView1.DataBind();
                con1.Close();
                clearForm();

                

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            GetShip_CraftByID();
            SqlConnection con1 = new SqlConnection(strcon2);
            if (con1.State == ConnectionState.Open)
            {
                con1.Close();
            }
            con1.Open();
            SqlCommand cmd1 = con1.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "select Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description  from Ship_Craft ";
            cmd1.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt1);
            GridView1.DataSource = dt1;
            GridView1.DataBind();
            con1.Close();
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {

            //Label3.Text = Calendar1.SelectedDate.ToShortDateString();
            //TextBox2.text=Calendar1.SelectedDate.ToShortDateString();
            
            try
            {
                //SqlConnection con1 = new SqlConnection(strcon2);
                //if (con1.State == ConnectionState.Open)
                //{
                //    con1.Close();
                //}
                //con1.Open();
                //SqlCommand cmd1 = con1.CreateCommand();
                //cmd1.CommandType = CommandType.Text;
                //cmd1.CommandText = "select Ship,Location,Deployment_Time,Sector_Task  from CG_Deployment where Deployment_Date='" + TextBox3.Text + "' ";
                //cmd1.ExecuteNonQuery();
                //DataTable dt1 = new DataTable();
                //SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                //da1.Fill(dt1);
                //GridView1.DataSource = dt1;
                //GridView1.DataBind();
                //con1.Close();
            }
            catch (Exception ex)
            {

            }

        }



    }
}
