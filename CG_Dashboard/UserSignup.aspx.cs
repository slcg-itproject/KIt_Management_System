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
    public partial class UserSignup : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Enable all fields initially
                SetFieldsEditable(true);
                // Clear all fields
                ClearForm();

                // Disable Sign Up button initially until search is done
                Button1.Enabled = false;
                Button1.CssClass = "btn btn-secondary btn-block btn-lg";
            }
        }

        // Method to check if member already exists and load their data
        private bool LoadExistingMemberData(string nicNumber)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT SLCG_Appoinment, U_Status, Initials, SurName, Name_with_Initials, " +
                        "NAVY_Official_Number, SLCG_ID_TYPE, SLCG_Official_Number, email, Contact_No, " +
                        "Contact_No1, Login_ID FROM Member_Sign_Up WHERE NIC_Number = @nic", con);
                    cmd.Parameters.AddWithValue("@nic", nicNumber);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // Load Appointment and Status
                        Label3.Text = dr["SLCG_Appoinment"].ToString();
                        Label4.Text = dr["U_Status"].ToString();

                        // Load all other data
                        TextBox1.Text = dr["Initials"].ToString();
                        TextBox2.Text = dr["SurName"].ToString();
                        TextBox11.Text = dr["Name_with_Initials"].ToString();
                        TextBox3.Text = dr["NAVY_Official_Number"].ToString();

                        // Set dropdown value
                        string slcgType = dr["SLCG_ID_TYPE"].ToString();
                        if (DropDownList1.Items.FindByText(slcgType) != null)
                        {
                            DropDownList1.SelectedValue = slcgType;
                        }

                        TextBox4.Text = dr["SLCG_Official_Number"].ToString();
                        TextBox6.Text = dr["email"].ToString();
                        TextBox7.Text = dr["Contact_No"].ToString();
                        TextBox9.Text = dr["Contact_No1"].ToString();
                        TextBox10.Text = dr["Login_ID"].ToString();

                        // Disable all fields since member already exists
                        SetAllFieldsDisabled();

                        // Change button text and disable signup
                        Button1.Enabled = false;
                        Button1.Text = "Already Registered";
                        Button1.CssClass = "btn btn-secondary btn-block btn-lg";

                        // Show message
                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "alert", "alert('Member already registered! Status: " + dr["U_Status"].ToString() + "');", true);

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "alert", "alert('Error checking existing member: " + ex.Message.Replace("'", "") + "');", true);
            }
            return false;
        }

        // Method to disable all fields when member already exists
        private void SetAllFieldsDisabled()
        {
            TextBox1.Enabled = false;
            TextBox2.Enabled = false;
            TextBox3.Enabled = false;
            TextBox4.Enabled = false;
            TextBox5.Enabled = true;  // Keep NIC enabled for search
            TextBox6.Enabled = false;
            TextBox7.Enabled = false;
            TextBox8.Enabled = false;
            TextBox9.Enabled = false;
            TextBox10.Enabled = false;
            TextBox11.Enabled = false;
            TextBox12.Enabled = false;
            TextBox13.Enabled = false;
            DropDownList1.Enabled = false;

            // Apply disabled styles
            DisableFieldStyles();
        }

        // Method to apply disabled styles
        private void DisableFieldStyles()
        {
            TextBox1.CssClass = "form-control disabled-field";
            TextBox2.CssClass = "form-control disabled-field";
            TextBox3.CssClass = "form-control disabled-field";
            TextBox4.CssClass = "form-control disabled-field";
            TextBox5.CssClass = "form-control enabled-field";
            TextBox6.CssClass = "form-control disabled-field";
            TextBox7.CssClass = "form-control disabled-field";
            TextBox8.CssClass = "form-control disabled-field";
            TextBox9.CssClass = "form-control disabled-field";
            TextBox10.CssClass = "form-control disabled-field";
            TextBox11.CssClass = "form-control disabled-field";
            TextBox12.CssClass = "form-control disabled-field";
            TextBox13.CssClass = "form-control disabled-field";
            DropDownList1.CssClass = "disabled-field";
        }

        // Method to set fields as editable or disabled
        private void SetFieldsEditable(bool enable)
        {
            if (enable)
            {
                // Make all fields enabled/editable
                TextBox1.Enabled = false;
                TextBox2.Enabled = false;
                TextBox3.Enabled = false;
                TextBox4.Enabled = false;
                TextBox5.Enabled = true;  // NIC should be enabled for search
                TextBox6.Enabled = true;  // Email - enabled for user input
                TextBox7.Enabled = true;  // Contact No 01 - enabled for user input
                TextBox9.Enabled = true;  // Contact No 02 - enabled for user input
                TextBox11.Enabled = false;
                TextBox12.Enabled = true; // SLCG Appoinment - enabled for user input
                DropDownList1.Enabled = false;
                TextBox8.Enabled = true;  // Login Credentials
                TextBox10.Enabled = true; // Login Credentials
                TextBox13.Enabled = true; // Login Credentials

                // Reset label texts to default
                Label3.Text = "Appoinment";
                Label4.Text = "Your status";

                // Apply CSS classes for visual feedback
                ApplyFieldStyles();
            }
            else
            {
                // Disable all fields (not used currently)
                foreach (Control ctrl in Controls)
                {
                    if (ctrl is TextBox)
                        ((TextBox)ctrl).Enabled = false;
                }
            }
        }

        // Apply visual styles to enabled/disabled fields
        private void ApplyFieldStyles()
        {
            // Disabled fields (loaded from DB)
            TextBox1.CssClass = "form-control disabled-field";
            TextBox2.CssClass = "form-control disabled-field";
            TextBox3.CssClass = "form-control disabled-field";
            TextBox4.CssClass = "form-control disabled-field";
            TextBox11.CssClass = "form-control disabled-field";
            DropDownList1.CssClass = "disabled-field";

            // Enabled fields (user can edit)
            TextBox5.CssClass = "form-control enabled-field";
            TextBox6.CssClass = "form-control enabled-field";
            TextBox7.CssClass = "form-control enabled-field";
            TextBox9.CssClass = "form-control enabled-field";
            TextBox12.CssClass = "form-control enabled-field";
            TextBox8.CssClass = "form-control enabled-field";
            TextBox10.CssClass = "form-control enabled-field";
            TextBox13.CssClass = "form-control enabled-field";
        }

        // Method to check if NATIONAL_ID exists in SLCG_Person table
        private bool CheckNationalIDExists(string nationalId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM SLCG_Person WHERE NATIONAL_ID = @nic", con);
                    cmd.Parameters.AddWithValue("@nic", nationalId);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "alert",
                    $"alert('Error checking NIC: {ex.Message.Replace("'", "")}');",
                    true
                );
                return false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // Check if NIC is entered and search was performed
            if (string.IsNullOrEmpty(TextBox5.Text.Trim()))
            {
                Response.Write("<script>alert('Please search and load your details first using NIC number');</script>");
                return;
            }

            // Check if data was loaded from SLCG_Person (verify if disabled fields have data)
            if (string.IsNullOrEmpty(TextBox1.Text.Trim()) && string.IsNullOrEmpty(TextBox2.Text.Trim()))
            {
                Response.Write("<script>alert('Please click Search button first to verify your NIC number in SLCG database');</script>");
                return;
            }

            // Check if NATIONAL_ID exists in SLCG_Person table
            if (!CheckNationalIDExists(TextBox5.Text.Trim()))
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "alert",
                    "alert('NATIONAL ID does not exist in SLCG Database. You are not authorized to sign up. Please contact administrator.');",
                    true
                );
                return;
            }

            // sign up button click event
            if (checkMemberExists())
            {
                Response.Write("<script>alert('Member Already Exist with this Member NIC, try other ID or Contact System Administrator for reset your Password');</script>");
            }
            else
            {
                signUpNewMember();
            }

            // user defined method
            bool checkMemberExists()
            {
                try
                {
                    SqlConnection con = new SqlConnection(PCGDASHBOARD);
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand("SELECT * from Member_Sign_Up where NIC_Number='" + TextBox5.Text.Trim() + "';", con);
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

            void signUpNewMember()
            {
                // Check password match FIRST
                if (TextBox8.Text.Trim() != TextBox13.Text.Trim())
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Passwords do not match. Please re-enter.');",
                        true
                    );
                    TextBox8.Text = "";
                    TextBox13.Text = "";
                    TextBox13.Focus();
                    return;
                }

                // Check if required fields are filled
                if (string.IsNullOrEmpty(TextBox6.Text.Trim()))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Email is required.');",
                        true
                    );
                    return;
                }

                if (string.IsNullOrEmpty(TextBox10.Text.Trim()))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Login ID is required.');",
                        true
                    );
                    return;
                }

                // Proceed to INSERT
                try
                {
                    using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO Member_Sign_Up
                            (
                                NIC_Number, Initials, SurName, Name_with_Initials,
                                NAVY_Official_Number, SLCG_ID_TYPE, SLCG_Official_Number,
                                email, Contact_No, Contact_No1, Login_ID, UPassword,
                                SLCG_Appoinment, User_type, Clearance_level, U_Status
                            )
                            VALUES
                            (
                                @NIC_Number, @Initials, @SurName, @Name_with_Initials,
                                @NAVY_Official_Number, @SLCG_ID_TYPE, @SLCG_Official_Number,
                                @email, @Contact_No, @Contact_No1, @Login_ID, @UPassword,
                                @SLCG_Appoinment, @User_type, @Clearance_level, @U_Status
                            )", con);

                        cmd.Parameters.AddWithValue("@NIC_Number", TextBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@Initials", TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@SurName", TextBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Name_with_Initials", TextBox11.Text.Trim());
                        cmd.Parameters.AddWithValue("@NAVY_Official_Number", TextBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@SLCG_ID_TYPE", DropDownList1.SelectedValue);
                        cmd.Parameters.AddWithValue("@SLCG_Official_Number", TextBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", TextBox6.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contact_No", TextBox7.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contact_No1", TextBox9.Text.Trim());
                        cmd.Parameters.AddWithValue("@Login_ID", TextBox10.Text.Trim());
                        cmd.Parameters.AddWithValue("@UPassword", TextBox13.Text.Trim());
                        cmd.Parameters.AddWithValue("@SLCG_Appoinment", TextBox12.Text.Trim());
                        cmd.Parameters.AddWithValue("@User_type", "User");
                        cmd.Parameters.AddWithValue("@Clearance_level", "Level 01");
                        cmd.Parameters.AddWithValue("@U_Status", "Pending");

                        cmd.ExecuteNonQuery();

                        // Update the appointment and status labels after successful signup
                        Label3.Text = TextBox12.Text.Trim();
                        Label4.Text = "Pending";
                    }

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Sign Up Successful. Go to User Login to Login');",
                        true
                    );

                    ClearForm();

                    // Disable Sign Up button again after successful signup
                    Button1.Enabled = false;
                    Button1.CssClass = "btn btn-secondary btn-block btn-lg";
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        $"alert('Error during signup: {ex.Message.Replace("'", "")}');",
                        true
                    );
                }
            }
        }

        private void ClearForm()
        {
            TextBox1.Text = TextBox2.Text = TextBox3.Text = "";
            TextBox4.Text = TextBox5.Text = TextBox6.Text = "";
            TextBox7.Text = TextBox8.Text = TextBox9.Text = "";
            TextBox10.Text = TextBox11.Text = TextBox12.Text = TextBox13.Text = "";
            DropDownList1.ClearSelection();
            TextBox5.Focus();

            // Reset the labels
            Label3.Text = "Appoinment";
            Label4.Text = "Your status";

            // Reset field states after clear
            SetFieldsEditable(true);

            // Reset button
            Button1.Enabled = false;
            Button1.Text = "Sign Up";
            Button1.CssClass = "btn btn-secondary btn-block btn-lg";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            // Validate NIC input
            if (string.IsNullOrEmpty(TextBox5.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "alert", "alert('Please enter NIC Number to search');", true);
                TextBox5.Focus();
                return;
            }

            // First, check if member already exists in Member_Sign_Up
            if (LoadExistingMemberData(TextBox5.Text.Trim()))
            {
                // Member exists, data loaded and fields disabled
                return;
            }

            // If member doesn't exist, proceed to search in SLCG_Person
            try
            {
                using (SqlConnection con = new SqlConnection(PCGHRMS))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM SLCG_Person WHERE NATIONAL_ID = @nic", con);
                    cmd.Parameters.AddWithValue("@nic", TextBox5.Text.Trim());
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // Load data from database
                        TextBox1.Text = dr["NAME_initial"].ToString();
                        TextBox11.Text = dr["FULL_NAME"].ToString();

                        // Set dropdown value
                        string slcgType = dr["SLCG_ID_TYPE"].ToString();
                        if (DropDownList1.Items.FindByText(slcgType) != null)
                        {
                            DropDownList1.SelectedValue = slcgType;
                        }

                        TextBox2.Text = dr["NAME_surname"].ToString();
                        TextBox3.Text = dr["OFFICIAL_NO_Navy"].ToString();
                        TextBox4.Text = dr["OCGN_SLCG_number"].ToString();
                        TextBox7.Text = dr["PERMANENT_TELEPHONE"].ToString();
                        TextBox9.Text = dr["mobile"].ToString();

                        // Set the loaded fields as disabled (read-only)
                        TextBox1.Enabled = false;
                        TextBox2.Enabled = false;
                        TextBox3.Enabled = false;
                        TextBox4.Enabled = false;
                        TextBox11.Enabled = false;
                        DropDownList1.Enabled = false;

                        // Keep these fields enabled for user input
                        TextBox6.Enabled = true;  // Email
                        TextBox12.Enabled = true; // SLCG Appoinment
                        TextBox7.Enabled = true;  // Contact No 01
                        TextBox9.Enabled = true;  // Contact No 02
                        TextBox8.Enabled = true;  // Password
                        TextBox10.Enabled = true; // Login ID
                        TextBox13.Enabled = true; // Confirm Password
                        TextBox5.Enabled = true;  // NIC (keep enabled)

                        // Apply visual styles
                        ApplyFieldStyles();

                        // Reset labels to default for new registration
                        Label3.Text = "Appoinment";
                        Label4.Text = "Your status";

                        // Enable Sign Up button after successful search
                        Button1.Enabled = true;
                        Button1.Text = "Sign Up";
                        Button1.CssClass = "btn btn-success btn-block btn-lg";

                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "alert", "alert('Record found! NIC verified in SLCG Database. Please complete the enabled fields and Sign Up.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "alert", "alert('No Records Found with this NIC Number in SLCG Database. You are not authorized to sign up.');", true);
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "alert", "alert('Error: " + ex.Message.Replace("'", "") + "');", true);
            }
        }
    }
}