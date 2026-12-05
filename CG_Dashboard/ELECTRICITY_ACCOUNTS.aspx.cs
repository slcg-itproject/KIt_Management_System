using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Reflection.Emit;
using System.Globalization;
using System.Diagnostics;
using System.IO;

namespace CG_Dashboard
{
    public partial class ELECTRICITY_ACCOUNTS : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            BindAccounts();
        }

        private void BindAccounts(string accountNumber = null)
        {
            try
            {
                using (var connection = new SqlConnection(PCGDASHBOARD))
                using (var command = new SqlCommand("SELECT Account_Number, Location, Account_type, Certified_officer FROM dbo.SLCG_Electricity_Accounts WHERE @Account_Number IS NULL OR Account_Number=@Account_Number", connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Account_Number", SqlDbType.Char, 30).Value = accountNumber == null ? (object)DBNull.Value : accountNumber;
                    var accounts = new DataTable();
                    adapter.Fill(accounts);
                    GridView4.DataSource = accounts;
                    GridView4.DataBind();
                }
            }
            catch (Exception ex)
            {
                LogError("Account list", ex);
                ShowUpdateMessage("The account list could not be loaded. Please try again.", false);
            }
        }

        private void ShowUpdateMessage(string message, bool success)
        {
            UpdateMessage.Text = HttpUtility.HtmlEncode(message);
            UpdateMessage.CssClass = success ? "text-success" : "text-danger";
        }

        private void LogError(string action, Exception exception)
        {
            try
            {
                string path = Server.MapPath("~/App_Data/ElectricityAccounts.log");
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.AppendAllText(path, DateTime.UtcNow.ToString("o") + " " + action + Environment.NewLine + exception + Environment.NewLine);
            }
            catch (Exception loggingException)
            {
                System.Diagnostics.Trace.TraceError("Electricity account logging failed: {0}; original error: {1}", loggingException, exception);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (checkAccountExists())
            {

                Response.Write("<script>alert('Member Already Exist with this Member ID, try other ID');</script>");
            }
            else
            {
                AddNewAccount();
            }

            // user defined method
            bool checkAccountExists()
            {
                try
                {
                    SqlConnection con = new SqlConnection(PCGDASHBOARD);
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand("SELECT * from SLCG_Electricity_Accounts where Account_Number=@Account_Number", con);
                    cmd.Parameters.AddWithValue("@Account_Number", TextBox2.Text.Trim());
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

            void AddNewAccount()
            {
                //Response.Write("<script>alert('Testing');</script>");
                try
                {
                    SqlConnection con = new SqlConnection(PCGDASHBOARD);
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand("INSERT INTO SLCG_Electricity_Accounts(Account_Number,Location,Account_type,Certified_officer,Certified_officer_ID) values(@Account_Number,@Location,@Account_type,@Certified_officer,@Certified_officer_ID)", con);
                    cmd.Parameters.AddWithValue("@Account_Number", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@Location", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Account_type", list1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Certified_officer", Label2.Text.Trim());
                    cmd.Parameters.AddWithValue("@Certified_officer_ID", Label4.Text.Trim());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    Response.Write("<script>alert('Account add Successful...');</script>");



                    try
                    {
                        SqlConnection con2 = new SqlConnection(PCGDASHBOARD);
                        if (con2.State == ConnectionState.Open)
                        {
                            con2.Close();
                        }
                        con2.Open();
                        SqlCommand cmd2 = con2.CreateCommand();
                        cmd2.CommandType = CommandType.Text;
                        cmd2.CommandText = "select Account_Number,Location,Account_type,Certified_officer from SLCG_Electricity_Accounts";
                        cmd2.ExecuteNonQuery();
                        DataTable dt2 = new DataTable();
                        SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                        da2.Fill(dt2);
                        GridView4.DataSource = dt2;
                        GridView4.DataBind();
                        con2.Close();
                    }
                    catch (Exception ex)
                    {

                    }
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('" + ex.Message + "');</script>");
                }
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            UpdateMessage.Text = "";
            ViewState["ElectricityAccountNumber"] = null;
            ViewState["SelectedOfficerID"] = null;
            ViewState["OriginalAccountType"] = null;
            string accountNumber = TextBox3.Text.Trim();
            if (accountNumber.Length == 0)
            {
                ShowUpdateMessage("Enter an account number to load.", false);
                return;
            }
            try
            {
                using (var con = new SqlConnection(PCGDASHBOARD))
                using (var cmd = new SqlCommand("SELECT Account_Number, Location, Account_type, Certified_officer, Certified_officer_ID FROM dbo.SLCG_Electricity_Accounts WHERE Account_Number=@Account_Number", con))
                {
                    cmd.Parameters.Add("@Account_Number", SqlDbType.Char, 30).Value = accountNumber;
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowUpdateMessage("Account not found.", false);
                            return;
                        }
                        TextBox2.Text = Convert.ToString(reader[0]).Trim();
                        TextBox1.Text = Convert.ToString(reader[1]);
                        string accountType = Convert.ToString(reader[2]);
                        ViewState["OriginalAccountType"] = accountType;
                        if (accountType == "CEB") accountType = "EDL";
                        ListItem accountItem = list1.Items.FindByValue(accountType);
                        if (accountItem != null)
                        {
                            list1.ClearSelection();
                            accountItem.Selected = true;
                        }
                        Label2.Text = Convert.ToString(reader[3]);
                        Label4.Text = Convert.ToString(reader[4]);
                        ViewState["ElectricityAccountNumber"] = TextBox2.Text;
                    }
                }
                BindAccounts(accountNumber);
            }
            catch (Exception ex)
            {
                LogError("Account load", ex);
                ShowUpdateMessage("The account could not be loaded. Please try again.", false);
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            UpdateMessage.Text = "";
            string accountNumber = Convert.ToString(ViewState["ElectricityAccountNumber"]);
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                ShowUpdateMessage("Load an existing account before updating it.", false);
                return;
            }
            string location = TextBox1.Text.Trim();
            if (location.Length == 0 || location.Length > 30)
            {
                ShowUpdateMessage("Enter a location of 30 characters or fewer.", false);
                return;
            }
            try
            {
                string officerName = Label2.Text.Trim();
                string officerID = Label4.Text.Trim();
                string savedAccountType = list1.SelectedValue;
                string originalAccountType = Convert.ToString(ViewState["OriginalAccountType"]);
                if (list1.Items.FindByValue(originalAccountType) == null && savedAccountType == "EDL")
                    savedAccountType = originalAccountType;
                string selectedID = Convert.ToString(ViewState["SelectedOfficerID"]);
                if (!string.IsNullOrWhiteSpace(selectedID))
                {
                    DataTable officers = CertifiedOfficerSearch.FindSelected(PCGHRMS, selectedID);
                    if (officers.Rows.Count != 1 || CertifiedOfficerSearch.Identifier(officers.Rows[0]) != selectedID)
                    {
                        ShowUpdateMessage("The selected officer could not be verified. Search again.", false);
                        return;
                    }
                    officerName = CertifiedOfficerSearch.Name(officers.Rows[0]);
                    officerID = CertifiedOfficerSearch.Identifier(officers.Rows[0]);
                }
                if (officerName.Length == 0 || officerID.Length == 0 || officerName == "Name" || officerID == "ID")
                {
                    ShowUpdateMessage("Select a valid officer before updating the account.", false);
                    return;
                }
                using (var con = new SqlConnection(PCGDASHBOARD))
                using (var cmd = new SqlCommand("UPDATE dbo.SLCG_Electricity_Accounts SET Location=@Location, Account_type=@Account_type, Certified_officer=@Certified_officer, Certified_officer_ID=@Certified_officer_ID WHERE Account_Number=@Account_Number", con))
                {
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar, 30).Value = location;
                    cmd.Parameters.Add("@Account_type", SqlDbType.VarChar, 20).Value = savedAccountType.Length == 0 ? (object)DBNull.Value : savedAccountType;
                    cmd.Parameters.Add("@Certified_officer", SqlDbType.VarChar, 900).Value = officerName;
                    cmd.Parameters.Add("@Certified_officer_ID", SqlDbType.VarChar, 50).Value = officerID;
                    cmd.Parameters.Add("@Account_Number", SqlDbType.Char, 30).Value = accountNumber;
                    con.Open();
                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        ShowUpdateMessage("Account not found. Reload it and try again.", false);
                        return;
                    }
                }
                Label2.Text = officerName;
                Label4.Text = officerID;
                TextBox2.Text = accountNumber;
                ViewState["OriginalAccountType"] = savedAccountType;
                ViewState["SelectedOfficerID"] = null;
                ShowUpdateMessage("Account updated successfully.", true);
                BindAccounts();
            }
            catch (Exception ex)
            {
                LogError("Account update", ex);
                ShowUpdateMessage("The account could not be updated. Please try again or contact the administrator.", false);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(PCGDASHBOARD);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                SqlCommand cmd = new SqlCommand("DELETE from SLCG_Electricity_Accounts WHERE Account_Number=@Account_Number", con);
                cmd.Parameters.AddWithValue("@Account_Number", TextBox3.Text.Trim());

                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('Member Deleted Successfully');</script>");
                GridView4.DataBind();
                Response.Redirect("ELECTRICITY_ACCOUNTS.aspx");

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("ELECTRICITY_ACCOUNTS.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("Master_Bill_Cerculation.aspx");
        }

        protected void Dropdownlist2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewState["SelectedOfficerID"] = null;
            if (string.IsNullOrWhiteSpace(Dropdownlist2.SelectedValue)) return;
            try
            {
                DataTable officers = CertifiedOfficerSearch.FindSelected(PCGHRMS, Dropdownlist2.SelectedValue);
                if (officers.Rows.Count == 1 && CertifiedOfficerSearch.Identifier(officers.Rows[0]) == Dropdownlist2.SelectedValue)
                    SelectOfficer(officers.Rows[0]);
                else ShowUpdateMessage("The selected officer could not be verified. Search again.", false);
            }
            catch (Exception ex)
            {
                LogError("Officer selection", ex);
                ShowUpdateMessage("The selected officer could not be loaded. Please try again.", false);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Label2.Text = "";
            Label4.Text = "";
            ViewState["SelectedOfficerID"] = null;
            Dropdownlist2.Items.Clear();
            Dropdownlist2.Visible = false;
            if (string.IsNullOrWhiteSpace(TextBox4.Text))
            {
                ShowUpdateMessage("Enter an official number or NIC to search.", false);
                return;
            }
            try
            {
                DataTable officers = CertifiedOfficerSearch.Find(PCGHRMS, TextBox4.Text);
                if (officers.Rows.Count == 1)
                {
                    SelectOfficer(officers.Rows[0]);
                }
                else if (officers.Rows.Count > 1)
                {
                    Dropdownlist2.Items.Add(new ListItem("Select matching officer", ""));
                    foreach (DataRow officer in officers.Rows)
                        Dropdownlist2.Items.Add(new ListItem(
                            CertifiedOfficerSearch.Name(officer) + " (" + Convert.ToString(officer["OFFICIAL_NO_Navy"]) + " / " + Convert.ToString(officer["NATIONAL_ID"]) + ")",
                            CertifiedOfficerSearch.Identifier(officer)));
                    Dropdownlist2.Visible = true;
                }
                else ShowUpdateMessage("No officer found.", false);
            }
            catch (Exception ex)
            {
                LogError("Officer search", ex);
                ShowUpdateMessage("Officer search failed. Please try again.", false);
            }
        }

        private void SelectOfficer(DataRow officer)
        {
            Label2.Text = CertifiedOfficerSearch.Name(officer);
            Label4.Text = CertifiedOfficerSearch.Identifier(officer);
            ViewState["SelectedOfficerID"] = Label4.Text;
        }
    }
}

