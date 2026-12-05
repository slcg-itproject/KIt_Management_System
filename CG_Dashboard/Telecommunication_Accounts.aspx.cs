using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace CG_Dashboard
{
    public partial class Telecommunication_Accounts : System.Web.UI.Page
    {
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Account_Number, Location, Account_type, Certified_officer FROM SLCG_Telecommunication_Accounts", con))
                    {
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        GridView4.DataSource = dt;
                        GridView4.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                LogUpdateError("Account list", ex);
                ShowUpdateMessage("The account list could not be loaded. Please try again.", false);
            }
        }

        private void ShowUpdateMessage(string message, bool success)
        {
            UpdateMessage.Text = HttpUtility.HtmlEncode(message);
            UpdateMessage.CssClass = success ? "text-success" : "text-danger";
        }

        private void LogUpdateError(string action, Exception exception)
        {
            try
            {
                string path = Server.MapPath("~/App_Data/TelecommunicationAccounts.log");
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.AppendAllText(path, DateTime.UtcNow.ToString("o") + " " + action + Environment.NewLine + exception + Environment.NewLine);
            }
            catch (Exception loggingException)
            {
                System.Diagnostics.Trace.TraceError("Telecommunication account logging failed: {0}; original error: {1}", loggingException, exception);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox2.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an account number.');", true);
                return;
            }

            if (CheckAccountExists())
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Telecommunication Account already exists with this Account Number, please try another.');", true);
            }
            else
            {
                AddNewAccount();
            }
        }

        private bool CheckAccountExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT 1 FROM SLCG_Telecommunication_Accounts WHERE Account_Number = @Account_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Account_Number", TextBox2.Text.Trim());
                        object res = cmd.ExecuteScalar();
                        return (res != null);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
                return false;
            }
        }

        private void AddNewAccount()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    string insertQuery = @"INSERT INTO SLCG_Telecommunication_Accounts
                                            (Account_Number, Location, Account_type, Certified_officer, Certified_officer_ID) 
                                           VALUES 
                                            (@Account_Number, @Location, @Account_type, @Certified_officer, @Certified_officer_ID)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Account_Number", TextBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Location", TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Account_type", list1.SelectedValue);
                        cmd.Parameters.AddWithValue("@Certified_officer", Label2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Certified_officer_ID", Label4.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Telecommunication Account Added Successfully.');", true);
                ClearForm();
                BindGrid();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            UpdateMessage.Text = "";
            ViewState["TelecomAccountNumber"] = null;
            ViewState["SelectedOfficerID"] = null;
            ViewState["OriginalAccountType"] = null;
            ViewState["DisplayedAccountType"] = null;
            if (string.IsNullOrWhiteSpace(TextBox3.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an account number to search.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Account_Number, Location, Account_type, Certified_officer, Certified_officer_ID FROM SLCG_Telecommunication_Accounts WHERE Account_Number = @Account_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Account_Number", TextBox3.Text.Trim());

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                TextBox2.Text = dr["Account_Number"].ToString();
                                ViewState["TelecomAccountNumber"] = TextBox2.Text.Trim();
                                TextBox1.Text = dr["Location"].ToString();

                                string accType = dr["Account_type"].ToString();
                                ViewState["OriginalAccountType"] = accType;
                                ListItem item = list1.Items.FindByValue(accType);
                                if (item != null)
                                {
                                    list1.ClearSelection();
                                    item.Selected = true;
                                }
                                ViewState["DisplayedAccountType"] = list1.SelectedValue;

                                Label2.Text = dr["Certified_officer"].ToString();
                                Label4.Text = dr["Certified_officer_ID"].ToString();
                            }
                            else
                            {
                                ShowUpdateMessage("Account not found.", false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogUpdateError("Account load", ex);
                ShowUpdateMessage("The account could not be loaded. Please try again.", false);
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            UpdateMessage.Text = "";
            string accountNumber = Convert.ToString(ViewState["TelecomAccountNumber"]);
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                ShowUpdateMessage("Load an existing account before updating it.", false);
                return;
            }
            string location = TextBox1.Text.Trim();
            if (location.Length == 0 || location.Length > 50)
            {
                ShowUpdateMessage("Enter a location of 50 characters or fewer.", false);
                return;
            }
            try
            {
                string officerName = Label2.Text.Trim();
                string officerID = Label4.Text.Trim();
                string accountType = list1.SelectedValue;
                string originalAccountType = Convert.ToString(ViewState["OriginalAccountType"]);
                if (list1.Items.FindByValue(originalAccountType) == null && accountType == Convert.ToString(ViewState["DisplayedAccountType"]))
                    accountType = originalAccountType;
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
                if (officerName.Length == 0 || officerID.Length == 0 || officerName == "Not Selected" || officerID == "Not Selected")
                {
                    ShowUpdateMessage("Select a valid officer before updating the account.", false);
                    return;
                }
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    string updateQuery = @"UPDATE SLCG_Telecommunication_Accounts 
                                           SET Location = @Location, 
                                               Account_type = @Account_type, 
                                               Certified_officer = @Certified_officer, 
                                               Certified_officer_ID = @Certified_officer_ID 
                                           WHERE Account_Number = @Account_Number";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.Add("@Account_Number", SqlDbType.VarChar, 30).Value = accountNumber;
                        cmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = location;
                        cmd.Parameters.Add("@Account_type", SqlDbType.VarChar, 50).Value = accountType.Length == 0 ? (object)DBNull.Value : accountType;
                        cmd.Parameters.Add("@Certified_officer", SqlDbType.VarChar, 900).Value = officerName;
                        cmd.Parameters.Add("@Certified_officer_ID", SqlDbType.VarChar, 50).Value = officerID;

                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 1)
                        {
                            Label2.Text = officerName;
                            Label4.Text = officerID;
                            TextBox2.Text = accountNumber;
                            ViewState["SelectedOfficerID"] = null;
                            ViewState["OriginalAccountType"] = accountType;
                            ShowUpdateMessage("Account updated successfully.", true);
                            BindGrid();
                        }
                        else
                        {
                            ShowUpdateMessage("Account not found. Reload it and try again.", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogUpdateError("Account update", ex);
                ShowUpdateMessage("The account could not be updated. Please try again or contact the administrator.", false);
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string accountToDelete = !string.IsNullOrWhiteSpace(TextBox3.Text) ? TextBox3.Text.Trim() : TextBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountToDelete))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please specify an account number to delete.');", true);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(PCGDASHBOARD))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM SLCG_Telecommunication_Accounts WHERE Account_Number = @Account_Number", con))
                    {
                        cmd.Parameters.AddWithValue("@Account_Number", accountToDelete);
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Telecommunication Account Deleted Successfully.');", true);
                            ClearForm();
                            BindGrid();
                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Account not found.');", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + ex.Message.Replace("'", "") + "');", true);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            UpdateMessage.Text = "";
            Label2.Text = "Not Selected";
            Label4.Text = "Not Selected";
            ViewState["SelectedOfficerID"] = null;
            Dropdownlist2.Items.Clear();
            Dropdownlist2.Visible = false;
            if (string.IsNullOrWhiteSpace(TextBox4.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter an official number or NIC.');", true);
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
                else ClientScript.RegisterStartupScript(GetType(), "officerNotFound", "alert('No officer found.');", true);
            }
            catch (Exception ex)
            {
                LogUpdateError("Officer search", ex);
                ShowUpdateMessage("Officer search failed. Please try again.", false);
            }
        }

        protected void Dropdownlist2_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMessage.Text = "";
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
                LogUpdateError("Officer selection", ex);
                ShowUpdateMessage("The selected officer could not be loaded. Please try again.", false);
            }
        }

        private void SelectOfficer(DataRow officer)
        {
            Label2.Text = CertifiedOfficerSearch.Name(officer);
            Label4.Text = CertifiedOfficerSearch.Identifier(officer);
            ViewState["SelectedOfficerID"] = Label4.Text;
        }

        private void ClearForm()
        {
            ViewState["TelecomAccountNumber"] = null;
            ViewState["SelectedOfficerID"] = null;
            ViewState["OriginalAccountType"] = null;
            ViewState["DisplayedAccountType"] = null;
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            list1.SelectedIndex = 0;
            Label2.Text = "Not Selected";
            Label4.Text = "Not Selected";
            Dropdownlist2.Visible = false;
        }
    }
}

