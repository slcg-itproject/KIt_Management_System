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
    public partial class Home : System.Web.UI.Page
    {
        protected string WelcomeName
        {
            get
            {
                string name = Convert.ToString(Session["Name_with_Initials"]).Trim();
                return name.Length == 0 ? "Welcome to the platform" :
                    "Welcome, " + Server.HtmlEncode(name);
            }
        }
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon3 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon4 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon5 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon6 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon7 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon8 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon9 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon10 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon11 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon12 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon13 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon14 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string Ref1;
        string Dateforinsert;
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = DateTime.Now.ToShortDateString();
            // If user is not authenticated, avoid loading protected grid data
            var nic = Session?["NIC_Number"] as string;
            bool isAuthenticated = !string.IsNullOrWhiteSpace(nic);
            if (!isAuthenticated)
            {
                // Hide all GridView controls to prevent server-side data loading or binding for unauthenticated users
                GridView1.Visible = false;
                GridView2.Visible = false;
                GridView4.Visible = false;
                GridView5.Visible = false;
                GridView6.Visible = false;
                GridView7.Visible = false;
                GridView8.Visible = false;
                GridView9.Visible = false;
                GridView10.Visible = false;
                GridView11.Visible = false;
                GridView12.Visible = false;
                GridView13.Visible = false;
                GridView14.Visible = false;
                GridView15.Visible = false;
                return;
            }
            // Calendar1_SelectionChanged binds the selected date; avoid loading today's
            // fourteen report queries again immediately before that event runs.
            if (IsPostBack) return;
            try
            {
                SqlConnection con1 = new SqlConnection(strcon);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select Ship,Location,FORMAT(Deployment_Date,'dd/MM/yyyy') As Date,Sector_Task  from CG_Deployment where Deployment_Date='" + DateTime.Now.ToShortDateString() + "' ";
                //cmd1.CommandText = "select Ship,Location,Deployment_Time,Sector_Task  from CG_Deployment where Deployment_Date='" + Label1.Text + "' ";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView7.DataSource = dt1;
                GridView7.DataBind();
                con1.Close();
                ////////////////////////
                SqlConnection con2 = new SqlConnection(strcon2);
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }
                con2.Open();
                SqlCommand cmd2 = con2.CreateCommand();
                cmd2.CommandType = CommandType.Text;
                cmd2.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description from Ship_Craft";
                //cmd1.CommandText = "select Ship,Location,Deployment_Time,Sector_Task  from CG_Deployment where Deployment_Date='" + Label1.Text + "' ";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView2.DataSource = dt2;
                GridView2.DataBind();
                con2.Close();
                //////////////////////////////////////////////////
                SqlConnection con3 = new SqlConnection(strcon3);
                if (con3.State == ConnectionState.Open)
                {
                    con3.Close();
                }
                con3.Open();
                SqlCommand cmd3 = con3.CreateCommand();
                cmd3.CommandType = CommandType.Text;
                cmd3.CommandText = "select Boat_Name,Location,Local_P,Foreign_P,Crew,Total_passengers,Out_Time,In_Time  from Leisure_Yacht_movement where R_Date='" + DateTime.Now.ToShortDateString() + "'";
                cmd3.ExecuteNonQuery();
                DataTable dt3 = new DataTable();
                SqlDataAdapter da3 = new SqlDataAdapter(cmd3);
                da3.Fill(dt3);
                GridView1.DataSource = dt3;
                GridView1.DataBind();
                con3.Close();
                //////////////////////////////////////////////////
                SqlConnection con4 = new SqlConnection(strcon4);
                if (con4.State == ConnectionState.Open)
                {
                    con4.Close();
                }
                con4.Open();
                SqlCommand cmd4 = con4.CreateCommand();
                cmd4.CommandType = CommandType.Text;
                cmd4.CommandText = "select Boat_Name,Local_P,Foreign_P,Crew,Total_passengers,Out_Time  from Whele_Watching_Mirissa where R_Date='" + DateTime.Now.ToShortDateString() + "'";
                cmd4.ExecuteNonQuery();
                DataTable dt4 = new DataTable();
                SqlDataAdapter da4 = new SqlDataAdapter(cmd4);
                da4.Fill(dt4);
                GridView4.DataSource = dt4;
                GridView4.DataBind();
                con4.Close();
                //////////////////////////////////////////////////
                SqlConnection con5 = new SqlConnection(strcon5);
                if (con5.State == ConnectionState.Open)
                {
                    con5.Close();
                }
                con5.Open();
                SqlCommand cmd5 = con5.CreateCommand();
                cmd5.CommandType = CommandType.Text;
                cmd5.CommandText = "select Location,SS,JS,WS,Police,WL,Total_Duty from Whele_Watching_Duty where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd5.ExecuteNonQuery();
                DataTable dt5 = new DataTable();
                SqlDataAdapter da5 = new SqlDataAdapter(cmd5);
                da5.Fill(dt5);
                GridView5.DataSource = dt5;
                GridView5.DataBind();
                con5.Close();
                //////////////////////////////////////////////////
                SqlConnection con6 = new SqlConnection(strcon6);
                if (con6.State == ConnectionState.Open)
                {
                    con6.Close();
                }
                con6.Open();
                SqlCommand cmd6 = con6.CreateCommand();
                cmd6.CommandType = CommandType.Text;
                cmd6.CommandText = "select Boat_Name,Local_P,Foreign_P,Crew,Total_passengers,Out_Time from Whele_Watching_Kalpitiya where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd6.ExecuteNonQuery();
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter(cmd6);
                da6.Fill(dt6);
                GridView6.DataSource = dt6;
                GridView6.DataBind();
                con6.Close();
                //////////////////////////////////////////////////
                SqlConnection con7 = new SqlConnection(strcon7);
                if (con7.State == ConnectionState.Open)
                {
                    con7.Close();
                }
                con7.Open();
                SqlCommand cmd7 = con7.CreateCommand();
                cmd7.CommandType = CommandType.Text;
                cmd7.CommandText = "select Region,F_From,F_To,Location,FORMAT(R_Date,'dd/MM/yyyy') As Record_Date from Drone_Operation where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd7.ExecuteNonQuery();
                DataTable dt7 = new DataTable();
                SqlDataAdapter da7 = new SqlDataAdapter(cmd7);
                da7.Fill(dt7);
                GridView8.DataSource = dt7;
                GridView8.DataBind();
                con7.Close();
                //////////////////////////////////////////////////
                SqlConnection con8 = new SqlConnection(strcon8);
                if (con8.State == ConnectionState.Open)
                {
                    con8.Close();
                }
                con8.Open();
                SqlCommand cmd8 = con8.CreateCommand();
                cmd8.CommandType = CommandType.Text;
                cmd8.CommandText = "select Vessel_Name,Reported_Incident,FORMAT(Reported_Date,'dd/MM/yyyy') As Reported_Date,Remarks,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Distress_SAR where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd8.ExecuteNonQuery();
                DataTable dt8 = new DataTable();
                SqlDataAdapter da8 = new SqlDataAdapter(cmd8);
                da8.Fill(dt8);
                GridView9.DataSource = dt8;
                GridView9.DataBind();
                con8.Close();
                //////////////////////////////////////////////////
                SqlConnection con9 = new SqlConnection(strcon9);
                if (con9.State == ConnectionState.Open)
                {
                    con9.Close();
                }
                con9.Open();
                SqlCommand cmd9 = con9.CreateCommand();
                cmd9.CommandType = CommandType.Text;
                cmd9.CommandText = "select Region,Vessel_Name,Vessel_Number,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Suspicious_Arrested_Boat where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd9.ExecuteNonQuery();
                DataTable dt9 = new DataTable();
                SqlDataAdapter da9 = new SqlDataAdapter(cmd9);
                da9.Fill(dt9);
                GridView10.DataSource = dt9;
                GridView10.DataBind();
                con9.Close();
                //////////////////////////////////////////////////
                SqlConnection con10 = new SqlConnection(strcon10);
                if (con10.State == ConnectionState.Open)
                {
                    con10.Close();
                }
                con10.Open();
                SqlCommand cmd10 = con10.CreateCommand();
                cmd10.CommandType = CommandType.Text;
                cmd10.CommandText = "select Regional_Director,Location,Vessel_Number,Vessel_Name,Vessel_Type,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(Released_Date,'dd/MM/yyyy') As Released_Date from Fishing_Vessels_IN_Custody ORDER by Regional_Director";
                cmd10.ExecuteNonQuery();
                DataTable dt10 = new DataTable();
                SqlDataAdapter da10 = new SqlDataAdapter(cmd10);
                da10.Fill(dt10);
                GridView11.DataSource = dt10;
                GridView11.DataBind();
                con10.Close();
                //////////////////////////////////////////////////
                SqlConnection con11 = new SqlConnection(strcon11);
                if (con11.State == ConnectionState.Open)
                {
                    con11.Close();
                }
                con11.Open();
                SqlCommand cmd11 = con11.CreateCommand();
                cmd11.CommandType = CommandType.Text;
                cmd11.CommandText = "select Vehicle_Number,DTG,Remarks,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Long_Distance_Vehicle_Movement where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd11.ExecuteNonQuery();
                DataTable dt11 = new DataTable();
                SqlDataAdapter da11 = new SqlDataAdapter(cmd11);
                da11.Fill(dt11);
                GridView12.DataSource = dt11;
                GridView12.DataBind();
                con11.Close();
                //////////////////////////////////////////////////
                SqlConnection con12 = new SqlConnection(strcon12);
                if (con12.State == ConnectionState.Open)
                {
                    con12.Close();
                }
                con12.Open();
                SqlCommand cmd12 = con12.CreateCommand();
                cmd12.CommandType = CommandType.Text;
                cmd12.CommandText = "select Course_Name,Venue,Remarks,FORMAT(Commence_date,'dd/MM/yyyy') As Commence_date,FORMAT(Terminate_Date,'dd/MM/yyyy') As Terminate_Date,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Ongoing_Training where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd12.ExecuteNonQuery();
                DataTable dt12 = new DataTable();
                SqlDataAdapter da12 = new SqlDataAdapter(cmd12);
                da12.Fill(dt12);
                GridView13.DataSource = dt12;
                GridView13.DataBind();
                con12.Close();
                //////////////////////////////////////////////////
                SqlConnection con13 = new SqlConnection(strcon13);
                if (con13.State == ConnectionState.Open)
                {
                    con13.Close();
                }
                con13.Open();
                SqlCommand cmd13 = con13.CreateCommand();
                cmd13.CommandType = CommandType.Text;
                cmd13.CommandText = "select Rain,Wind,Sea,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Weather_forecast where R_Date = '" + DateTime.Now.ToShortDateString() + "'";
                cmd13.ExecuteNonQuery();
                DataTable dt13 = new DataTable();
                SqlDataAdapter da13 = new SqlDataAdapter(cmd13);
                da13.Fill(dt13);
                GridView14.DataSource = dt13;
                GridView14.DataBind();
                con13.Close();
                //////////////////////////////////////////////////
                SqlConnection con14 = new SqlConnection(strcon14);
                if (con14.State == ConnectionState.Open)
                {
                    con14.Close();
                }
                con14.Open();
                SqlCommand cmd14 = con14.CreateCommand();
                cmd14.CommandType = CommandType.Text;
                cmd14.CommandText = "select Court_Number,Remarks,person_involved,Court,FORMAT(Court_Date,'dd/MM/yyyy') As Court_Date,FORMAT(Case_Closed_On,'dd/MM/yyyy') As Case_Closed_On from Court_Details";
                cmd14.ExecuteNonQuery();
                DataTable dt14 = new DataTable();
                SqlDataAdapter da14 = new SqlDataAdapter(cmd14);
                da14.Fill(dt14);
                GridView15.DataSource = dt14;
                GridView15.DataBind();
                con14.Close();
            }
            catch (Exception ex)
            {

            }
        }
        // Add these methods to your Home.aspx.cs file (inside the partial class)

        protected void RenameGridViewHeaders(GridView gridView)
        {
            if (gridView.Rows.Count > 0 || gridView.HeaderRow != null)
            {
                for (int i = 0; i < gridView.HeaderRow.Cells.Count; i++)
                {
                    string originalText = gridView.HeaderRow.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        // Replace underscore with space
                        string newText = originalText.Replace("_", " ");
                        gridView.HeaderRow.Cells[i].Text = newText;
                    }
                }
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView4_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView5_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView6_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView7_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView8_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView9_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView10_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView11_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView12_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView13_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView14_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }

        protected void GridView15_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    string originalText = e.Row.Cells[i].Text;
                    if (!string.IsNullOrEmpty(originalText))
                    {
                        e.Row.Cells[i].Text = originalText.Replace("_", " ");
                    }
                }
            }
        }
        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label1.Text= Calendar1.SelectedDate.ToShortDateString();
            try
            {
                SqlConnection con1 = new SqlConnection(strcon);
                if (con1.State == ConnectionState.Open)
                {
                    con1.Close();
                }
                con1.Open();
                SqlCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = "select Ship,Location,FORMAT(Deployment_Date,'dd/MM/yyyy') As Date,Sector_Task  from CG_Deployment where Deployment_Date='" + Label1.Text + "' ";
                //cmd1.CommandText = "select Ship,Location,Deployment_Time,Sector_Task  from CG_Deployment where Deployment_Date='" + Label1.Text + "' ";
                cmd1.ExecuteNonQuery();
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                da1.Fill(dt1);
                GridView7.DataSource = dt1;
                GridView7.DataBind();
                con1.Close();
                ////////////////////////
                SqlConnection con2 = new SqlConnection(strcon2);
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }
                con2.Open();
                SqlCommand cmd2 = con2.CreateCommand();
                cmd2.CommandType = CommandType.Text;
                cmd2.CommandText = "select Ship_Craft,Location,OP_NOP_Status,FORMAT(NOP_Date,'dd/MM/yyyy') As NOP_Date,Description from Ship_Craft";
                //cmd1.CommandText = "select Ship,Location,Deployment_Time,Sector_Task  from CG_Deployment where Deployment_Date='" + Label1.Text + "' ";
                cmd2.ExecuteNonQuery();
                DataTable dt2 = new DataTable();
                SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                da2.Fill(dt2);
                GridView2.DataSource = dt2;
                GridView2.DataBind();
                con2.Close();
                //////////////////////////////////////////////////
                SqlConnection con3 = new SqlConnection(strcon3);
                if (con3.State == ConnectionState.Open)
                {
                    con3.Close();
                }
                con3.Open();
                SqlCommand cmd3 = con3.CreateCommand();
                cmd3.CommandType = CommandType.Text;
                cmd3.CommandText = "select Boat_Name,Location,Local_P,Foreign_P,Crew,Total_passengers,Out_Time,In_Time  from Leisure_Yacht_movement where R_Date='" + Label1.Text + "'";
                cmd3.ExecuteNonQuery();
                DataTable dt3 = new DataTable();
                SqlDataAdapter da3 = new SqlDataAdapter(cmd3);
                da3.Fill(dt3);
                GridView1.DataSource = dt3;
                GridView1.DataBind();
                con3.Close();
                //////////////////////////////////////////////////
                SqlConnection con4 = new SqlConnection(strcon4);
                if (con4.State == ConnectionState.Open)
                {
                    con4.Close();
                }
                con4.Open();
                SqlCommand cmd4 = con4.CreateCommand();
                cmd4.CommandType = CommandType.Text;
                cmd4.CommandText = "select Boat_Name,Local_P,Foreign_P,Crew,Total_passengers,Out_Time  from Whele_Watching_Mirissa where R_Date='" + Label1.Text + "'";
                cmd4.ExecuteNonQuery();
                DataTable dt4 = new DataTable();
                SqlDataAdapter da4 = new SqlDataAdapter(cmd4);
                da4.Fill(dt4);
                GridView4.DataSource = dt4;
                GridView4.DataBind();
                con4.Close();
                /////////////////////////////////////////////////////////////////
                SqlConnection con5 = new SqlConnection(strcon5);
                if (con5.State == ConnectionState.Open)
                {
                    con5.Close();
                }
                con5.Open();
                SqlCommand cmd5 = con5.CreateCommand();
                cmd5.CommandType = CommandType.Text;
                cmd5.CommandText = "select Location,SS,JS,WS,Police,WL,Total_Duty,R_Date from Whele_Watching_Duty where R_Date = '" + Label1.Text + "'";
                cmd5.ExecuteNonQuery();
                DataTable dt5 = new DataTable();
                SqlDataAdapter da5 = new SqlDataAdapter(cmd5);
                da5.Fill(dt5);
                GridView5.DataSource = dt5;
                GridView5.DataBind();
                con5.Close();
                //////////////////////////////////////////////////
                SqlConnection con6 = new SqlConnection(strcon6);
                if (con6.State == ConnectionState.Open)
                {
                    con6.Close();
                }
                con6.Open();
                SqlCommand cmd6 = con6.CreateCommand();
                cmd6.CommandType = CommandType.Text;
                cmd6.CommandText = "select Boat_Name,Local_P,Foreign_P,Crew,Total_passengers,Out_Time from Whele_Watching_Kalpitiya where R_Date = '" + Label1.Text + "'";
                cmd6.ExecuteNonQuery();
                DataTable dt6 = new DataTable();
                SqlDataAdapter da6 = new SqlDataAdapter(cmd6);
                da6.Fill(dt6);
                GridView6.DataSource = dt6;
                GridView6.DataBind();
                con6.Close();
                //////////////////////////////////////////////////
                SqlConnection con7 = new SqlConnection(strcon7);
                if (con7.State == ConnectionState.Open)
                {
                    con7.Close();
                }
                con7.Open();
                SqlCommand cmd7 = con7.CreateCommand();
                cmd7.CommandType = CommandType.Text;
                cmd7.CommandText = "select Region,F_From,F_To,Location,FORMAT(R_Date,'dd/MM/yyyy') As Record_Date from Drone_Operation where R_Date = '" + Label1.Text + "'";
                cmd7.ExecuteNonQuery();
                DataTable dt7 = new DataTable();
                SqlDataAdapter da7 = new SqlDataAdapter(cmd7);
                da7.Fill(dt7);
                GridView8.DataSource = dt7;
                GridView8.DataBind();
                con7.Close();
                //////////////////////////////////////////////////
                SqlConnection con8 = new SqlConnection(strcon8);
                if (con8.State == ConnectionState.Open)
                {
                    con8.Close();
                }
                con8.Open();
                SqlCommand cmd8 = con8.CreateCommand();
                cmd8.CommandType = CommandType.Text;
                cmd8.CommandText = "select Vessel_Name,Reported_Incident,FORMAT(Reported_Date,'dd/MM/yyyy') As Reported_Date,Remarks,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Distress_SAR where R_Date = '" + Label1.Text + "'";
                cmd8.ExecuteNonQuery();
                DataTable dt8 = new DataTable();
                SqlDataAdapter da8 = new SqlDataAdapter(cmd8);
                da8.Fill(dt8);
                GridView9.DataSource = dt8;
                GridView9.DataBind();
                con8.Close();
                //////////////////////////////////////////////////
                SqlConnection con9 = new SqlConnection(strcon9);
                if (con9.State == ConnectionState.Open)
                {
                    con9.Close();
                }
                con9.Open();
                SqlCommand cmd9 = con9.CreateCommand();
                cmd9.CommandType = CommandType.Text;
                cmd9.CommandText = "select Region,Vessel_Name,Vessel_Number,FORMAT(Arrested_Date,'dd/MM/yyyy') As Arrested_Date,Remarks,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Suspicious_Arrested_Boat where R_Date = '" + Label1.Text + "'";
                cmd9.ExecuteNonQuery();
                DataTable dt9 = new DataTable();
                SqlDataAdapter da9 = new SqlDataAdapter(cmd9);
                da9.Fill(dt9);
                GridView10.DataSource = dt9;
                GridView10.DataBind();
                con9.Close();
                //////////////////////////////////////////////////
                SqlConnection con11 = new SqlConnection(strcon11);
                if (con11.State == ConnectionState.Open)
                {
                    con11.Close();
                }
                con11.Open();
                SqlCommand cmd11 = con11.CreateCommand();
                cmd11.CommandType = CommandType.Text;
                cmd11.CommandText = "select Vehicle_Number,DTG,Remarks,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Long_Distance_Vehicle_Movement where R_Date = '" + Label1.Text + "'";
                cmd11.ExecuteNonQuery();
                DataTable dt11 = new DataTable();
                SqlDataAdapter da11 = new SqlDataAdapter(cmd11);
                da11.Fill(dt11);
                GridView12.DataSource = dt11;
                GridView12.DataBind();
                con11.Close();
                //////////////////////////////////////////////////
                SqlConnection con12 = new SqlConnection(strcon12);
                if (con12.State == ConnectionState.Open)
                {
                    con12.Close();
                }
                con12.Open();
                SqlCommand cmd12 = con12.CreateCommand();
                cmd12.CommandType = CommandType.Text;
                cmd12.CommandText = "select Course_Name,Venue,Remarks,FORMAT(Commence_date,'dd/MM/yyyy') As Commence_date,FORMAT(Terminate_Date,'dd/MM/yyyy') As Terminate_Date,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Ongoing_Training where R_Date = '" + Label1.Text + "'";
                cmd12.ExecuteNonQuery();
                DataTable dt12 = new DataTable();
                SqlDataAdapter da12 = new SqlDataAdapter(cmd12);
                da12.Fill(dt12);
                GridView13.DataSource = dt12;
                GridView13.DataBind();
                con12.Close();
                //////////////////////////////////////////////////
                SqlConnection con13 = new SqlConnection(strcon13);
                if (con13.State == ConnectionState.Open)
                {
                    con13.Close();
                }
                con13.Open();
                SqlCommand cmd13 = con13.CreateCommand();
                cmd13.CommandType = CommandType.Text;
                cmd13.CommandText = "select Rain,Wind,Sea,FORMAT(R_Date,'dd/MM/yyyy') As R_Date from Weather_forecast where R_Date = '" + Label1.Text + "'";
                cmd13.ExecuteNonQuery();
                DataTable dt13 = new DataTable();
                SqlDataAdapter da13 = new SqlDataAdapter(cmd13);
                da13.Fill(dt13);
                GridView14.DataSource = dt13;
                GridView14.DataBind();
                con13.Close();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
