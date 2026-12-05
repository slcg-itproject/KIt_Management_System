using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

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
                SetFieldsEditable(true);
                ClearForm();

                Button1.Enabled = false;
                Button1.CssClass = "btn btn-secondary btn-signup";
            }
        }

        private string NormalizeLoginToken(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return Regex.Replace(value.Trim().ToLowerInvariant(), "[^a-z0-9]+", string.Empty);
        }

        private string GenerateBaseLoginId(string initials, string surname)
        {
            string left = NormalizeLoginToken(initials);
            string right = NormalizeLoginToken(surname);

            if (!string.IsNullOrEmpty(left) && !string.IsNullOrEmpty(right))
                return left + "-" + right;
            if (!string.IsNullOrEmpty(right))
                return right;
            return left;
        }

        private bool IsLoginIdInUse(string loginId)
        {
            if (string.IsNullOrWhiteSpace(loginId)) return false;
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Member_Sign_Up WHERE LOWER(LTRIM(RTRIM(Login_ID))) = @loginId", con))
                {
                    cmd.Parameters.AddWithValue("@loginId", loginId.Trim().ToLowerInvariant());
                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private string GenerateUniqueLoginId(string initials, string surname)
        {
            string baseId = GenerateBaseLoginId(initials, surname);
            if (string.IsNullOrEmpty(baseId)) return string.Empty;

            if (!IsLoginIdInUse(baseId))
                return baseId;

            for (int suffix = 2; suffix <= 99; suffix++)
            {
                string candidate = baseId + "-" + suffix;
                if (!IsLoginIdInUse(candidate))
                    return candidate;
            }

            return baseId;
        }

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
                        string appt = dr["SLCG_Appoinment"].ToString();
                        string status = dr["U_Status"].ToString();
                        Label3.Text = string.IsNullOrWhiteSpace(appt) ? "Not Assigned" : appt;
                        Label4.Text = string.IsNullOrWhiteSpace(status) ? "Registered" : status;

                        TextBox1.Text = dr["Initials"].ToString();
                        TextBox2.Text = dr["SurName"].ToString();
                        TextBox11.Text = dr["Name_with_Initials"].ToString();
                        TextBox3.Text = dr["NAVY_Official_Number"].ToString();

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

                        SetAllFieldsDisabled();

                        Button1.Enabled = false;
                        Button1.Text = "Already Registered";
                        Button1.CssClass = "btn btn-secondary btn-signup";

                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "alert", "alert('Member already registered! Status: " + status.Replace("'", "") + "');", true);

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

        private void SetAllFieldsDisabled()
        {
            TextBox1.Enabled = false;
            TextBox2.Enabled = false;
            TextBox3.Enabled = false;
            TextBox4.Enabled = false;
            TextBox5.Enabled = true;
            TextBox6.Enabled = false;
            TextBox7.Enabled = false;
            TextBox8.Enabled = false;
            TextBox9.Enabled = false;
            TextBox10.ReadOnly = true;
            TextBox10.Enabled = false;
            TextBox11.Enabled = false;
            TextBox12.Enabled = false;
            TextBox13.Enabled = false;
            DropDownList1.Enabled = false;

            DisableFieldStyles();
        }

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
            TextBox10.CssClass = "form-control readonly-auto-field";
            TextBox11.CssClass = "form-control disabled-field";
            TextBox12.CssClass = "form-control disabled-field";
            TextBox13.CssClass = "form-control disabled-field";
            DropDownList1.CssClass = "form-control disabled-field";
        }

        private void SetFieldsEditable(bool enable)
        {
            if (enable)
            {
                TextBox1.Enabled = false;
                TextBox2.Enabled = false;
                TextBox3.Enabled = false;
                TextBox4.Enabled = false;
                TextBox5.Enabled = true;
                TextBox6.Enabled = true;
                TextBox7.Enabled = true;
                TextBox9.Enabled = true;
                TextBox11.Enabled = false;
                TextBox12.Enabled = true;
                DropDownList1.Enabled = false;
                TextBox8.Enabled = true;
                TextBox10.Enabled = true;
                TextBox10.ReadOnly = true;
                TextBox13.Enabled = true;

                Label3.Text = "Appointment";
                Label4.Text = "Your status";

                ApplyFieldStyles();
            }
            else
            {
                foreach (Control ctrl in Controls)
                {
                    if (ctrl is TextBox)
                        ((TextBox)ctrl).Enabled = false;
                }
            }
        }

        private void ApplyFieldStyles()
        {
            TextBox1.CssClass = "form-control disabled-field";
            TextBox2.CssClass = "form-control disabled-field";
            TextBox3.CssClass = "form-control disabled-field";
            TextBox4.CssClass = "form-control disabled-field";
            TextBox11.CssClass = "form-control disabled-field";
            DropDownList1.CssClass = "form-control disabled-field";

            TextBox5.CssClass = "form-control enabled-field";
            TextBox6.CssClass = "form-control enabled-field";
            TextBox7.CssClass = "form-control enabled-field";
            TextBox9.CssClass = "form-control enabled-field";
            TextBox12.CssClass = "form-control enabled-field";
            TextBox8.CssClass = "form-control enabled-field";
            TextBox10.CssClass = "form-control readonly-auto-field";
            TextBox13.CssClass = "form-control enabled-field";
        }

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
            if (string.IsNullOrEmpty(TextBox5.Text.Trim()))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Please search and load your details first using NIC number.');", true);
                return;
            }

            if (string.IsNullOrEmpty(TextBox1.Text.Trim()) && string.IsNullOrEmpty(TextBox2.Text.Trim()))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Please click Search NIC first to verify your NIC number in the SLCG database.');", true);
                return;
            }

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

            if (checkMemberExists())
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Member already exists with this NIC. Please sign in or contact your Administrator to reset your password.');", true);
            }
            else
            {
                signUpNewMember();
            }

            bool checkMemberExists()
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Member_Sign_Up WHERE NIC_Number = @nic", con))
                    {
                        cmd.Parameters.AddWithValue("@nic", TextBox5.Text.Trim());
                        con.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        $"alert('{ex.Message.Replace("'", "")}');", true);
                    return false;
                }
            }

            void signUpNewMember()
            {
                string password = TextBox8.Text.Trim();
                string confirmPassword = TextBox13.Text.Trim();

                if (string.IsNullOrEmpty(password))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Please enter a password.');",
                        true
                    );
                    TextBox8.Focus();
                    return;
                }

                if (password != confirmPassword)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Passwords do not match. Please re-enter.');",
                        true
                    );
                    TextBox8.Text = "";
                    TextBox13.Text = "";
                    TextBox8.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(TextBox6.Text.Trim()))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Email address is required.');",
                        true
                    );
                    TextBox6.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(TextBox7.Text.Trim()))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Primary Contact No 01 is required.');",
                        true
                    );
                    TextBox7.Focus();
                    return;
                }

                string generatedLoginId = GenerateUniqueLoginId(TextBox1.Text, TextBox2.Text);
                if (string.IsNullOrEmpty(generatedLoginId))
                {
                    generatedLoginId = TextBox10.Text.Trim().ToLowerInvariant();
                }
                else
                {
                    TextBox10.Text = generatedLoginId;
                }

                if (string.IsNullOrEmpty(generatedLoginId))
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        "alert('Unable to generate Login ID from Initials and Surname.');",
                        true
                    );
                    return;
                }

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
                        cmd.Parameters.AddWithValue("@Login_ID", generatedLoginId);
                        cmd.Parameters.AddWithValue("@UPassword", confirmPassword);
                        cmd.Parameters.AddWithValue("@SLCG_Appoinment", TextBox12.Text.Trim());
                        cmd.Parameters.AddWithValue("@User_type", "User");
                        cmd.Parameters.AddWithValue("@Clearance_level", "Level 01");
                        cmd.Parameters.AddWithValue("@U_Status", "Pending");

                        cmd.ExecuteNonQuery();

                        Label3.Text = string.IsNullOrWhiteSpace(TextBox12.Text) ? "User" : TextBox12.Text.Trim();
                        Label4.Text = "Pending";
                    }

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "alert",
                        $"alert('Registration request submitted! Your Login ID is: {generatedLoginId}. Your request has been sent to the System Administrator for approval.');",
                        true
                    );

                    ClearForm();

                    Button1.Enabled = false;
                    Button1.CssClass = "btn btn-secondary btn-signup";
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

            Label3.Text = "Appointment";
            Label4.Text = "Your status";

            SetFieldsEditable(true);

            Button1.Enabled = false;
            Button1.Text = "Sign Up";
            Button1.CssClass = "btn btn-secondary btn-signup";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TextBox5.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "alert", "alert('Please enter NIC Number to search');", true);
                TextBox5.Focus();
                return;
            }

            if (LoadExistingMemberData(TextBox5.Text.Trim()))
            {
                return;
            }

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
                        string initials = dr["NAME_initial"].ToString().Trim();
                        string surname = dr["NAME_surname"].ToString().Trim();

                        TextBox1.Text = initials;
                        TextBox2.Text = surname;
                        TextBox11.Text = dr["FULL_NAME"].ToString();

                        string slcgType = dr["SLCG_ID_TYPE"].ToString();
                        if (DropDownList1.Items.FindByText(slcgType) != null)
                        {
                            DropDownList1.SelectedValue = slcgType;
                        }

                        TextBox3.Text = dr["OFFICIAL_NO_Navy"].ToString();
                        TextBox4.Text = dr["OCGN_SLCG_number"].ToString();
                        TextBox7.Text = dr["PERMANENT_TELEPHONE"].ToString();
                        TextBox9.Text = dr["mobile"].ToString();

                        // Auto-generate lowercase initial-surname Login ID
                        TextBox10.Text = GenerateUniqueLoginId(initials, surname);
                        TextBox10.Enabled = true;
                        TextBox10.ReadOnly = true;

                        TextBox1.Enabled = false;
                        TextBox2.Enabled = false;
                        TextBox3.Enabled = false;
                        TextBox4.Enabled = false;
                        TextBox11.Enabled = false;
                        DropDownList1.Enabled = false;

                        TextBox6.Enabled = true;
                        TextBox12.Enabled = true;
                        TextBox7.Enabled = true;
                        TextBox9.Enabled = true;
                        TextBox8.Enabled = true;
                        TextBox13.Enabled = true;
                        TextBox5.Enabled = true;

                        ApplyFieldStyles();

                        Label3.Text = "Appointment";
                        Label4.Text = "Ready to Register";

                        Button1.Enabled = true;
                        Button1.Text = "Sign Up";
                        Button1.CssClass = "btn btn-success btn-signup shadow-sm";

                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "alert", $"alert('Record found! NIC verified in SLCG Database. Your auto-generated Login ID is: {TextBox10.Text.Replace("'", "")}. Please complete the enabled fields and set your password.');", true);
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
