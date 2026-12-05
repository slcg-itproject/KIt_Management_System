using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Court_Details : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView();
            }
        }

        // Method to bind GridView with all records
        private void BindGridView()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT Court_Number as [Court Number], Remarks as [Remarks], person_involved as [Person Involved], " +
                        "Court as [Court Name], FORMAT(Court_Date,'dd/MM/yyyy') As [Court Date], " +
                        "FORMAT(Case_Closed_On,'dd/MM/yyyy') As [Case Closed Date] " +
                        "FROM Court_Details ORDER BY Court_Date DESC", con);

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                // Optional: Show error message
                // Response.Write("<script>alert('Error loading data: " + ex.Message + "');</script>");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Court Date format
                DateTime courtDate;
                if (!DateTime.TryParseExact(TextBox7.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out courtDate))
                {
                    Response.Write("<script>alert('❌ Invalid Court Date format! Please use DD/MM/YYYY');</script>");
                    return;
                }

                // Validate Case Closed Date (optional)
                DateTime? caseClosedDate = null;
                if (!string.IsNullOrEmpty(TextBox1.Text.Trim()))
                {
                    DateTime tempDate;
                    if (DateTime.TryParseExact(TextBox1.Text.Trim(), "dd/MM/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate))
                    {
                        caseClosedDate = tempDate;
                    }
                    else
                    {
                        Response.Write("<script>alert('❌ Invalid Case Closed Date format! Use DD/MM/YYYY or leave empty');</script>");
                        return;
                    }
                }

                using (SqlConnection con1 = new SqlConnection(strcon2))
                {
                    con1.Open();
                    SqlCommand cmd1 = new SqlCommand(
                        @"INSERT INTO Court_Details 
                        (Court_Number, Remarks, person_involved, Court, Court_Date, Case_Closed_On)
                        VALUES (@Court_Number, @Remarks, @person_involved, @Court, @Court_Date, @Case_Closed_On)", con1);

                    cmd1.Parameters.Add("@Court_Number", SqlDbType.VarChar, 20).Value = TextBox6.Text.Trim();
                    cmd1.Parameters.Add("@Remarks", SqlDbType.VarChar, 8000).Value = TextBox5.Text.Trim();
                    cmd1.Parameters.Add("@person_involved", SqlDbType.VarChar, 1000).Value = TextBox3.Text.Trim();
                    cmd1.Parameters.Add("@Court", SqlDbType.VarChar, 50).Value = TextBox2.Text.Trim();
                    cmd1.Parameters.Add("@Court_Date", SqlDbType.Date).Value = courtDate;
                    cmd1.Parameters.Add("@Case_Closed_On", SqlDbType.Date).Value = caseClosedDate ?? (object)DBNull.Value;

                    cmd1.ExecuteNonQuery();
                    con1.Close();
                }

                // Clear form fields after successful add
                ClearFormFields();

                // Refresh GridView
                BindGridView();

                Response.Write("<script>alert('✅ Record added successfully!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('❌ Error: " + ex.Message.Replace("'", "\\'") + "');</script>");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TextBox6.Text.Trim()))
                {
                    Response.Write("<script>alert('⚠️ Please enter a Court Number to search');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM Court_Details WHERE Court_Number = @CourtNumber", con);
                    cmd.Parameters.AddWithValue("@CourtNumber", TextBox6.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count >= 1)
                    {
                        TextBox6.Text = dt.Rows[0]["Court_Number"].ToString();
                        TextBox5.Text = dt.Rows[0]["Remarks"].ToString();
                        TextBox3.Text = dt.Rows[0]["person_involved"].ToString();
                        TextBox2.Text = dt.Rows[0]["Court"].ToString();

                        if (dt.Rows[0]["Court_Date"] != DBNull.Value)
                            TextBox7.Text = Convert.ToDateTime(dt.Rows[0]["Court_Date"]).ToString("dd/MM/yyyy");
                        else
                            TextBox7.Text = "";

                        if (dt.Rows[0]["Case_Closed_On"] != DBNull.Value)
                            TextBox1.Text = Convert.ToDateTime(dt.Rows[0]["Case_Closed_On"]).ToString("dd/MM/yyyy");
                        else
                            TextBox1.Text = "";

                        Response.Write("<script>alert('🔍 Record found! You can now edit and update.');</script>");
                    }
                    else
                    {
                        Response.Write("<script>alert('⚠️ No record found with Court Number: " + TextBox6.Text.Trim() + "');</script>");
                        ClearFormFields();
                    }
                    con.Close();
                }

                // Refresh GridView with search results only
                RefreshGridViewForSearch();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('❌ Search error: " + ex.Message.Replace("'", "\\'") + "');</script>");
            }
        }

        private void RefreshGridViewForSearch()
        {
            try
            {
                using (SqlConnection con1 = new SqlConnection(strcon2))
                {
                    con1.Open();
                    SqlCommand cmd1 = new SqlCommand(
                        "SELECT Court_Number as [Court Number], Remarks as [Remarks], person_involved as [Person Involved], " +
                        "Court as [Court Name], FORMAT(Court_Date,'dd/MM/yyyy') As [Court Date], " +
                        "FORMAT(Case_Closed_On,'dd/MM/yyyy') As [Case Closed Date] " +
                        "FROM Court_Details WHERE Court_Number = @CourtNumber", con1);
                    cmd1.Parameters.AddWithValue("@CourtNumber", TextBox6.Text.Trim());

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
                // Fallback to full grid
                BindGridView();
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TextBox6.Text.Trim()))
                {
                    Response.Write("<script>alert('⚠️ Please search for a record before updating');</script>");
                    return;
                }

                // Validate date formats
                DateTime courtDate;
                if (!DateTime.TryParseExact(TextBox7.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out courtDate))
                {
                    Response.Write("<script>alert('❌ Invalid Court Date format! Please use DD/MM/YYYY');</script>");
                    return;
                }

                DateTime? caseClosedDate = null;
                if (!string.IsNullOrEmpty(TextBox1.Text.Trim()))
                {
                    DateTime tempDate;
                    if (DateTime.TryParseExact(TextBox1.Text.Trim(), "dd/MM/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate))
                    {
                        caseClosedDate = tempDate;
                    }
                }

                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Court_Details SET Remarks=@Remarks, person_involved=@person_involved, " +
                        "Court=@Court, Court_Date=@Court_Date, Case_Closed_On=@Case_Closed_On " +
                        "WHERE Court_Number=@CourtNumber", con);

                    cmd.Parameters.AddWithValue("@CourtNumber", TextBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@Remarks", TextBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@person_involved", TextBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@Court", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@Court_Date", courtDate);
                    cmd.Parameters.AddWithValue("@Case_Closed_On", caseClosedDate ?? (object)DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rowsAffected > 0)
                    {
                        Response.Write("<script>alert('✅ Record updated successfully!');</script>");

                        // Refresh full GridView
                        BindGridView();

                        // Optional: Clear form after update
                        ClearFormFields();
                    }
                    else
                    {
                        Response.Write("<script>alert('⚠️ No record found to update. Please search first.');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('❌ Update error: " + ex.Message.Replace("'", "\\'") + "');</script>");
            }
        }

        private void ClearFormFields()
        {
            TextBox6.Text = "";
            TextBox5.Text = "";
            TextBox3.Text = "";
            TextBox2.Text = "";
            TextBox7.Text = "";
            TextBox1.Text = "";
        }

        // Ensure GridView gets proper styling after binding
        protected void GridView1_PreRender(object sender, EventArgs e)
        {
            if (GridView1.Rows.Count > 0)
            {
                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
    }
}