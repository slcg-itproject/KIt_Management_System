using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bill_Register : Page
    {
        private static string ConnStr => BillDatabase.ConnectionString;

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Register.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            BillDatabase.EnsureSchema();

            string tab = (Request.QueryString["tab"] ?? string.Empty).Trim();
            bool openLocationMode = string.Equals(tab, "locations", StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(tab, "categories", StringComparison.OrdinalIgnoreCase);
            if (openLocationMode)
            {
                Title = "Manage Location - Bill Management System";
            }

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                if (openLocationMode)
                {
                    litPageIcon.Text = "<i class=\"fas fa-map-marked-alt mr-2 text-success\"></i>";
                    litPageTitle.Text = "Manage Location";
                    litPageSubtitle.Text = "Manage bill locations, bill types, and sub categories";
                    lnkRegisterBillPage.Visible = true;
                    SetActiveTab(registerTab: false);
                }
                else
                {
                    SetActiveTab(registerTab: true);
                }
                bool canSetupOfficers = PermissionManager.CanAccessUrlForCurrentUser("Bill_Officer_Setup.aspx");
                lnkInlineOfficerSetup.Visible = canSetupOfficers;
                LoadAllDropdowns();
                LoadCertifyingOfficerSuggestions();
                BindBillsGrid();
                BindLocationsGrid();
                BindBillTypesGrid();
                BindSubCategoriesGrid();
            }
        }

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Bill_Register.aspx"))
                return true;

            ShowStatus("You have read-only access to Bill Registration.", isSuccess: false);
            return false;
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess
                ? "alert alert-success shadow-sm mb-3"
                : "alert alert-danger shadow-sm mb-3";
            lblStatus.Text = Server.HtmlEncode(message);
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            lblStatus.Text = string.Empty;
        }

        private void SetActiveTab(bool registerTab)
        {
            pnlTabRegister.Visible = registerTab;
            pnlTabCategories.Visible = !registerTab;
        }

        private DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = BillDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var con = BillDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var con = BillDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        private void LoadCertifyingOfficerSuggestions()
        {
            try
            {
                DataTable dtDesignated = QueryTable(@"
SELECT LTRIM(RTRIM(
    ISNULL(NULLIF(LTRIM(RTRIM(RankRate)), '') + ' ', '')
    + LTRIM(RTRIM(OfficerName))
    + CASE WHEN NULLIF(LTRIM(RTRIM(OfficialNo)), '') IS NOT NULL
           THEN ' (' + LTRIM(RTRIM(OfficialNo)) + ')'
           ELSE '' END
)) AS OfficerDisplay
FROM dbo.Bill_Designated_Officers
WHERE OfficerRole = N'Certifying' AND IsActive = 1
ORDER BY OfficerName");

                ddlDesignatedCertifying.Items.Clear();
                ddlDesignatedCertifying.Items.Add(new ListItem("-- Select Designated Certifying Officer --", ""));
                foreach (DataRow row in dtDesignated.Rows)
                {
                    string val = Convert.ToString(row["OfficerDisplay"]).Trim();
                    if (!string.IsNullOrEmpty(val))
                        ddlDesignatedCertifying.Items.Add(new ListItem(val, val));
                }
                lblNoDesignatedCertifying.Visible = dtDesignated.Rows.Count == 0;

                DataTable dt = BillDatabase.QuerySharedUsers(@"
SELECT DISTINCT TOP 150
    LTRIM(RTRIM(
        ISNULL(NULLIF(LTRIM(RTRIM(Name_with_Initials)), ''), LTRIM(RTRIM(ISNULL(Initials,'') + ' ' + ISNULL(SurName,''))))
        + CASE WHEN NULLIF(LTRIM(RTRIM(NAVY_Official_Number)), '') IS NOT NULL
               THEN ' (' + LTRIM(RTRIM(NAVY_Official_Number)) + ')'
               ELSE '' END
    )) AS OfficerDisplay
FROM dbo.Member_Sign_Up
WHERE U_Status = 'Active'
ORDER BY OfficerDisplay");

                var sb = new StringBuilder();
                foreach (DataRow row in dtDesignated.Rows)
                {
                    string val = Convert.ToString(row["OfficerDisplay"]).Trim();
                    if (!string.IsNullOrEmpty(val))
                        sb.Append("<option value=\"").Append(Server.HtmlEncode(val)).Append("\"></option>");
                }
                foreach (DataRow row in dt.Rows)
                {
                    string val = Convert.ToString(row["OfficerDisplay"]).Trim();
                    if (!string.IsNullOrEmpty(val))
                        sb.Append("<option value=\"").Append(Server.HtmlEncode(val)).Append("\"></option>");
                }
                litCertifyingOfficers.Text = sb.ToString();
            }
            catch
            {
                ddlDesignatedCertifying.Items.Clear();
                ddlDesignatedCertifying.Items.Add(new ListItem("-- Select Designated Certifying Officer --", ""));
                lblNoDesignatedCertifying.Visible = false;
                litCertifyingOfficers.Text = string.Empty;
            }
        }

        private DataTable GetActiveBillTypes()
        {
            return QueryTable("SELECT BillTypeID, TypeName FROM dbo.Bill_Types WHERE IsActive = 1 ORDER BY TypeName");
        }

        private DataTable GetActiveLocations()
        {
            return QueryTable("SELECT LocationID, LocationName FROM dbo.Bill_Locations WHERE IsActive = 1 ORDER BY LocationName");
        }

        private void LoadAllDropdowns()
        {
            DataTable dtLocations = GetActiveLocations();

            string prevFilterLoc = ddlFilterLocation.SelectedValue;
            ddlFilterLocation.DataSource = dtLocations;
            ddlFilterLocation.DataTextField = "LocationName";
            ddlFilterLocation.DataValueField = "LocationID";
            ddlFilterLocation.DataBind();
            ddlFilterLocation.Items.Insert(0, new ListItem("-- All Locations --", ""));
            if (!string.IsNullOrEmpty(prevFilterLoc) && ddlFilterLocation.Items.FindByValue(prevFilterLoc) != null)
                ddlFilterLocation.SelectedValue = prevFilterLoc;

            DataTable dtTypes = GetActiveBillTypes();

            string prevType = ddlBillType.SelectedValue;
            ddlBillType.DataSource = dtTypes;
            ddlBillType.DataTextField = "TypeName";
            ddlBillType.DataValueField = "BillTypeID";
            ddlBillType.DataBind();
            if (!string.IsNullOrEmpty(prevType) && ddlBillType.Items.FindByValue(prevType) != null)
                ddlBillType.SelectedValue = prevType;

            LoadLocationDropdownForSelectedType();
            LoadSubCategoryDropdown();
            ToggleMaxUsageVisibility();

            string prevFilterType = ddlFilterType.SelectedValue;
            ddlFilterType.DataSource = dtTypes;
            ddlFilterType.DataTextField = "TypeName";
            ddlFilterType.DataValueField = "BillTypeID";
            ddlFilterType.DataBind();
            ddlFilterType.Items.Insert(0, new ListItem("-- All Bill Types --", ""));
            if (!string.IsNullOrEmpty(prevFilterType) && ddlFilterType.Items.FindByValue(prevFilterType) != null)
                ddlFilterType.SelectedValue = prevFilterType;

            ddlFilterSubCategory.Items.Clear();
            ddlFilterSubCategory.Items.Add(new ListItem("-- All Sub Categories --", ""));
            DataTable dtAllSubs = QueryTable("SELECT SubCategoryID, BillTypeID, SubCategoryName FROM dbo.Bill_SubCategories WHERE IsActive = 1 ORDER BY SubCategoryName");
            foreach (DataRow row in dtAllSubs.Rows)
            {
                var item = new ListItem(Convert.ToString(row["SubCategoryName"]), Convert.ToString(row["SubCategoryID"]));
                item.Attributes["data-type-id"] = Convert.ToString(row["BillTypeID"]);
                ddlFilterSubCategory.Items.Add(item);
            }

            string prevParentType = ddlSubCatParentType.SelectedValue;
            ddlSubCatParentType.DataSource = dtTypes;
            ddlSubCatParentType.DataTextField = "TypeName";
            ddlSubCatParentType.DataValueField = "BillTypeID";
            ddlSubCatParentType.DataBind();
            if (!string.IsNullOrEmpty(prevParentType) && ddlSubCatParentType.Items.FindByValue(prevParentType) != null)
                ddlSubCatParentType.SelectedValue = prevParentType;

            string prevSubFilter = ddlSubCatFilterType.SelectedValue;
            ddlSubCatFilterType.DataSource = dtTypes;
            ddlSubCatFilterType.DataTextField = "TypeName";
            ddlSubCatFilterType.DataValueField = "BillTypeID";
            ddlSubCatFilterType.DataBind();
            ddlSubCatFilterType.Items.Insert(0, new ListItem("-- All Bill Types --", ""));
            if (!string.IsNullOrEmpty(prevSubFilter) && ddlSubCatFilterType.Items.FindByValue(prevSubFilter) != null)
                ddlSubCatFilterType.SelectedValue = prevSubFilter;

            string prevMapType = ddlMapBillType.SelectedValue;
            ddlMapBillType.DataSource = dtTypes;
            ddlMapBillType.DataTextField = "TypeName";
            ddlMapBillType.DataValueField = "BillTypeID";
            ddlMapBillType.DataBind();
            if (!string.IsNullOrEmpty(prevMapType) && ddlMapBillType.Items.FindByValue(prevMapType) != null)
                ddlMapBillType.SelectedValue = prevMapType;

            LoadBillTypeLocationShuttle();
        }

        private void LoadLocationDropdownForSelectedType()
        {
            string prevLoc = ddlLocation.SelectedValue;
            ddlLocation.Items.Clear();

            int typeId;
            if (!int.TryParse(ddlBillType.SelectedValue, out typeId))
            {
                ddlLocation.Items.Insert(0, new ListItem("-- Select Location --", ""));
                return;
            }

            DataTable dt = QueryTable(@"
SELECT l.LocationID, l.LocationName
FROM dbo.Bill_Type_Locations m
INNER JOIN dbo.Bill_Locations l ON m.LocationID = l.LocationID
WHERE m.BillTypeID = @typeId AND l.IsActive = 1
ORDER BY l.LocationName",
                new SqlParameter("@typeId", typeId));

            ddlLocation.DataSource = dt;
            ddlLocation.DataTextField = "LocationName";
            ddlLocation.DataValueField = "LocationID";
            ddlLocation.DataBind();

            string placeholder = dt.Rows.Count > 0
                ? "-- Select Location --"
                : "-- No Locations Assigned (Configure in Tab 2) --";
            ddlLocation.Items.Insert(0, new ListItem(placeholder, ""));
            if (!string.IsNullOrEmpty(prevLoc) && ddlLocation.Items.FindByValue(prevLoc) != null)
                ddlLocation.SelectedValue = prevLoc;
        }

        private void LoadSubCategoryDropdown()
        {
            ddlSubCategory.Items.Clear();
            int typeId;
            if (!int.TryParse(ddlBillType.SelectedValue, out typeId))
            {
                ddlSubCategory.Items.Insert(0, new ListItem("-- Select Sub Category --", ""));
                return;
            }

            DataTable dt = QueryTable(
                "SELECT SubCategoryID, SubCategoryName FROM dbo.Bill_SubCategories WHERE BillTypeID = @typeId AND IsActive = 1 ORDER BY SubCategoryName",
                new SqlParameter("@typeId", typeId));
            ddlSubCategory.DataSource = dt;
            ddlSubCategory.DataTextField = "SubCategoryName";
            ddlSubCategory.DataValueField = "SubCategoryID";
            ddlSubCategory.DataBind();
            ddlSubCategory.Items.Insert(0, new ListItem("-- Select Sub Category --", ""));
        }

        private void ToggleMaxUsageVisibility()
        {
            string typeName = ddlBillType.SelectedItem != null ? ddlBillType.SelectedItem.Text.Trim() : string.Empty;
            bool isTel = typeName.Equals("Telephone", StringComparison.OrdinalIgnoreCase);
            pnlMaxUsage.Visible = isTel;
            pnlPhoneNumber.Visible = isTel;
            if (!isTel)
            {
                txtMaxUsageAmount.Text = string.Empty;
                txtPhoneNumber.Text = string.Empty;
            }
        }

        protected void ddlBillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLocationDropdownForSelectedType();
            LoadSubCategoryDropdown();
            ToggleMaxUsageVisibility();
        }

        protected void btnSaveBill_Click(object sender, EventArgs e)
        {
            if (!CanModify()) return;

            int locationId, typeId, subCatId;
            if (!int.TryParse(ddlLocation.SelectedValue, out locationId))
            {
                ShowStatus("Please select a Location.", false);
                return;
            }
            if (!int.TryParse(ddlBillType.SelectedValue, out typeId))
            {
                ShowStatus("Please select a valid Bill Type.", false);
                return;
            }
            if (!int.TryParse(ddlSubCategory.SelectedValue, out subCatId))
            {
                ShowStatus("Please select a Sub Category.", false);
                return;
            }

            string locationName = ddlLocation.SelectedItem.Text;
            string accountNo = (txtAccountNumber.Text ?? string.Empty).Trim();
            string certifyingOfficer = (txtCertifyingOfficer.Text ?? string.Empty).Trim();
            string phoneNo = pnlPhoneNumber.Visible ? (txtPhoneNumber.Text ?? string.Empty).Trim() : string.Empty;
            string endUser = (txtEndUser.Text ?? string.Empty).Trim();
            string cycle = ddlBillingCycle.SelectedValue;
            string remarks = (txtRemarks.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(accountNo))
            {
                ShowStatus("Account Number is required.", false);
                return;
            }
            if (string.IsNullOrWhiteSpace(certifyingOfficer))
            {
                ShowStatus("Certifying Officer is required.", false);
                return;
            }

            decimal? maxUsage = null;
            if (pnlMaxUsage.Visible && !string.IsNullOrWhiteSpace(txtMaxUsageAmount.Text))
            {
                decimal parsedMax;
                if (!decimal.TryParse(txtMaxUsageAmount.Text.Trim(), out parsedMax) || parsedMax < 0)
                {
                    ShowStatus("Please enter a valid Maximum Usage Limit (Rs.).", false);
                    return;
                }
                maxUsage = parsedMax;
            }

            int editId;
            if (int.TryParse(hfEditBillRegId.Value, out editId) && editId > 0)
            {
                ExecuteNonQuery(@"
UPDATE dbo.Bill_Registrations
SET LocationID = @locId,
    StationName = @locName,
    BillTypeID = @typeId,
    SubCategoryID = @subCatId,
    AccountNumber = @acc,
    CertifyingOfficer = @officer,
    PhoneNumber = @phone,
    EndUser = @endUser,
    BillingCycle = @cycle,
    MaxUsageAmount = @maxUsage,
    Remarks = @rem,
    ModifiedBy = @actor,
    ModifiedDate = GETDATE()
WHERE BillRegID = @id",
                    new SqlParameter("@locId", locationId),
                    new SqlParameter("@locName", locationName),
                    new SqlParameter("@typeId", typeId),
                    new SqlParameter("@subCatId", subCatId),
                    new SqlParameter("@acc", accountNo),
                    new SqlParameter("@officer", certifyingOfficer),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(phoneNo) ? (object)DBNull.Value : phoneNo),
                    new SqlParameter("@endUser", string.IsNullOrWhiteSpace(endUser) ? (object)DBNull.Value : endUser),
                    new SqlParameter("@cycle", cycle),
                    new SqlParameter("@maxUsage", maxUsage.HasValue ? (object)maxUsage.Value : DBNull.Value),
                    new SqlParameter("@rem", (object)remarks ?? DBNull.Value),
                    new SqlParameter("@actor", CurrentActor),
                    new SqlParameter("@id", editId));

                ClearBillForm();
                BindBillsGrid();
                ShowStatus("Registered bill updated successfully.", true);
            }
            else
            {
                int dup = Convert.ToInt32(ExecuteScalar(@"
SELECT COUNT(*) FROM dbo.Bill_Registrations
WHERE BillTypeID = @typeId AND SubCategoryID = @subCatId AND LOWER(LTRIM(RTRIM(AccountNumber))) = LOWER(@acc)",
                    new SqlParameter("@typeId", typeId),
                    new SqlParameter("@subCatId", subCatId),
                    new SqlParameter("@acc", accountNo)));
                if (dup > 0)
                {
                    ShowStatus("This Account Number is already registered under the selected Bill Type and Sub Category.", false);
                    return;
                }

                ExecuteNonQuery(@"
INSERT INTO dbo.Bill_Registrations (LocationID, StationName, BillTypeID, SubCategoryID, AccountNumber, CertifyingOfficer, PhoneNumber, EndUser, BillingCycle, MaxUsageAmount, Remarks, CreatedBy)
VALUES (@locId, @locName, @typeId, @subCatId, @acc, @officer, @phone, @endUser, @cycle, @maxUsage, @rem, @actor)",
                    new SqlParameter("@locId", locationId),
                    new SqlParameter("@locName", locationName),
                    new SqlParameter("@typeId", typeId),
                    new SqlParameter("@subCatId", subCatId),
                    new SqlParameter("@acc", accountNo),
                    new SqlParameter("@officer", certifyingOfficer),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(phoneNo) ? (object)DBNull.Value : phoneNo),
                    new SqlParameter("@endUser", string.IsNullOrWhiteSpace(endUser) ? (object)DBNull.Value : endUser),
                    new SqlParameter("@cycle", cycle),
                    new SqlParameter("@maxUsage", maxUsage.HasValue ? (object)maxUsage.Value : DBNull.Value),
                    new SqlParameter("@rem", (object)remarks ?? DBNull.Value),
                    new SqlParameter("@actor", CurrentActor));

                ClearBillForm();
                BindBillsGrid();
                ShowStatus("Bill registered successfully.", true);
            }
        }

        protected void btnClearBill_Click(object sender, EventArgs e)
        {
            HideStatus();
            ClearBillForm();
        }

        private void ClearBillForm()
        {
            hfEditBillRegId.Value = string.Empty;
            lblFormTitle.Text = "Register New Bill";
            btnSaveBill.Text = "Register Bill";
            if (ddlBillType.Items.Count > 0)
                ddlBillType.SelectedIndex = 0;
            LoadLocationDropdownForSelectedType();
            if (ddlLocation.Items.Count > 0)
                ddlLocation.SelectedIndex = 0;
            LoadSubCategoryDropdown();
            txtAccountNumber.Text = string.Empty;
            if (ddlDesignatedCertifying.Items.Count > 0)
                ddlDesignatedCertifying.SelectedIndex = 0;
            txtCertifyingOfficer.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtEndUser.Text = string.Empty;
            ddlBillingCycle.SelectedIndex = 0;
            txtMaxUsageAmount.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            ToggleMaxUsageVisibility();
        }

        private void BindBillsGrid()
        {
            string sql = @"
SELECT r.BillRegID, r.LocationID,
       ISNULL(l.LocationName, r.StationName) AS LocationDisplay,
       r.BillTypeID, t.TypeName, r.SubCategoryID, s.SubCategoryName,
       r.AccountNumber, ISNULL(r.PhoneNumber, N'') AS PhoneNumber,
       ISNULL(r.EndUser, N'') AS EndUser,
       ISNULL(r.CertifyingOfficer, N'') AS CertifyingOfficer,
       r.BillingCycle, r.MaxUsageAmount, ISNULL(r.Remarks, N'') AS Remarks, r.IsActive
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
INNER JOIN dbo.Bill_Types t ON r.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON r.SubCategoryID = s.SubCategoryID
ORDER BY r.BillRegID DESC";

            DataTable dt = QueryTable(sql);
            gvBills.DataSource = dt;
            gvBills.DataBind();
        }

        protected void gvBills_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            e.Row.Attributes["data-bill-row"] = "1";
            e.Row.Attributes["data-loc-id"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LocationID"));
            e.Row.Attributes["data-type-id"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "BillTypeID"));
            e.Row.Attributes["data-sub-id"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SubCategoryID"));
            string searchBlob = string.Join(" ",
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LocationDisplay")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TypeName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SubCategoryName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "AccountNumber")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PhoneNumber")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "EndUser")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CertifyingOfficer")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "BillingCycle")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Remarks")));
            e.Row.Attributes["data-search"] = searchBlob;
        }

        protected void gvBills_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int billRegId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out billRegId))
                return;

            if (e.CommandName == "EditBill")
            {
                DataTable dt = QueryTable("SELECT TOP 1 * FROM dbo.Bill_Registrations WHERE BillRegID = @id",
                    new SqlParameter("@id", billRegId));
                if (dt.Rows.Count == 0) return;

                DataRow row = dt.Rows[0];
                hfEditBillRegId.Value = billRegId.ToString();
                lblFormTitle.Text = "Edit Registered Bill #" + billRegId;
                btnSaveBill.Text = "Update Bill";

                string typeVal = Convert.ToString(row["BillTypeID"]);
                if (ddlBillType.Items.FindByValue(typeVal) != null)
                    ddlBillType.SelectedValue = typeVal;
                LoadLocationDropdownForSelectedType();
                LoadSubCategoryDropdown();
                ToggleMaxUsageVisibility();

                string locVal = Convert.ToString(row["LocationID"]);
                if (!string.IsNullOrEmpty(locVal))
                {
                    if (ddlLocation.Items.FindByValue(locVal) == null)
                    {
                        DataTable dtMissingLoc = QueryTable("SELECT TOP 1 LocationName FROM dbo.Bill_Locations WHERE LocationID = @id",
                            new SqlParameter("@id", Convert.ToInt32(locVal)));
                        if (dtMissingLoc.Rows.Count > 0)
                            ddlLocation.Items.Add(new ListItem(Convert.ToString(dtMissingLoc.Rows[0]["LocationName"]), locVal));
                    }
                    if (ddlLocation.Items.FindByValue(locVal) != null)
                        ddlLocation.SelectedValue = locVal;
                }

                string subVal = Convert.ToString(row["SubCategoryID"]);
                if (ddlSubCategory.Items.FindByValue(subVal) != null)
                    ddlSubCategory.SelectedValue = subVal;

                txtAccountNumber.Text = Convert.ToString(row["AccountNumber"]);
                txtPhoneNumber.Text = Convert.ToString(row["PhoneNumber"]);
                txtEndUser.Text = Convert.ToString(row["EndUser"]);
                txtCertifyingOfficer.Text = Convert.ToString(row["CertifyingOfficer"]);
                txtMaxUsageAmount.Text = row["MaxUsageAmount"] == DBNull.Value ? string.Empty : Convert.ToDecimal(row["MaxUsageAmount"]).ToString("0.00");
                txtRemarks.Text = Convert.ToString(row["Remarks"]);

                string cycle = Convert.ToString(row["BillingCycle"]);
                if (ddlBillingCycle.Items.FindByValue(cycle) != null)
                    ddlBillingCycle.SelectedValue = cycle;

                HideStatus();
            }
            else if (e.CommandName == "ToggleBill")
            {
                if (!CanModify()) return;
                ExecuteNonQuery(
                    "UPDATE dbo.Bill_Registrations SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE BillRegID = @id",
                    new SqlParameter("@actor", CurrentActor),
                    new SqlParameter("@id", billRegId));
                BindBillsGrid();
                ShowStatus("Bill status updated.", true);
            }
            else if (e.CommandName == "DeleteBill")
            {
                if (!CanModify()) return;
                ExecuteNonQuery("UPDATE dbo.Bill_Registrations SET IsActive = 0, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE BillRegID = @id",
                    new SqlParameter("@actor", CurrentActor),
                    new SqlParameter("@id", billRegId));
                if (hfEditBillRegId.Value == billRegId.ToString())
                    ClearBillForm();
                BindBillsGrid();
                ShowStatus("Registered bill deactivated; history retained.", true);
            }
        }

        private bool TryDeleteMasterRecord(string deleteSql, int id, string label)
        {
            try
            {
                ExecuteNonQuery(deleteSql, new SqlParameter("@id", id));
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 229)
                {
                    ShowStatus("Database delete permission is not enabled for this account. Run CG_Dashboard_SQL/03_Allow_Bill_Master_Delete.sql on BillManagementDB, or use Deactivate instead.", false);
                }
                else if (ex.Number == 547)
                {
                    ShowStatus("Cannot delete this " + label + " because it is referenced by existing records. Use Deactivate instead.", false);
                }
                else
                {
                    ShowStatus("Failed to delete " + label + ": " + ex.Message, false);
                }
                return false;
            }
        }

        // ================= MANAGE LOCATIONS =================

        private void BindLocationsGrid()
        {
            gvLocations.DataSource = QueryTable("SELECT LocationID, LocationName, IsActive FROM dbo.Bill_Locations ORDER BY LocationName");
            gvLocations.DataBind();
        }

        protected void btnAddLocation_Click(object sender, EventArgs e)
        {
            if (!CanModify()) return;

            string locName = (txtNewLocation.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(locName))
            {
                ShowStatus("Please enter a Location name.", false);
                return;
            }

            int exists = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Locations WHERE LOWER(LTRIM(RTRIM(LocationName))) = LOWER(@name)",
                new SqlParameter("@name", locName)));
            if (exists > 0)
            {
                ShowStatus("Location '" + locName + "' already exists.", false);
                return;
            }

            ExecuteNonQuery("INSERT INTO dbo.Bill_Locations (LocationName, CreatedBy) VALUES (@name, @actor)",
                new SqlParameter("@name", locName),
                new SqlParameter("@actor", CurrentActor));

            txtNewLocation.Text = string.Empty;
            LoadAllDropdowns();
            BindLocationsGrid();
            ShowStatus("Location '" + locName + "' added.", true);
        }

        protected void gvLocations_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvLocations.EditIndex = e.NewEditIndex;
            BindLocationsGrid();
        }

        protected void gvLocations_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvLocations.EditIndex = -1;
            BindLocationsGrid();
        }

        protected void gvLocations_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!CanModify()) return;

            int id = Convert.ToInt32(gvLocations.DataKeys[e.RowIndex].Value);
            var txt = gvLocations.Rows[e.RowIndex].FindControl("txtEditLocationName") as TextBox;
            string newName = (txt?.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(newName))
            {
                ShowStatus("Location name cannot be empty.", false);
                return;
            }

            int dup = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Locations WHERE LOWER(LTRIM(RTRIM(LocationName))) = LOWER(@name) AND LocationID <> @id",
                new SqlParameter("@name", newName),
                new SqlParameter("@id", id)));
            if (dup > 0)
            {
                ShowStatus("Another Location with name '" + newName + "' already exists.", false);
                return;
            }

            ExecuteNonQuery("UPDATE dbo.Bill_Locations SET LocationName = @name WHERE LocationID = @id",
                new SqlParameter("@name", newName),
                new SqlParameter("@id", id));

            gvLocations.EditIndex = -1;
            LoadAllDropdowns();
            BindLocationsGrid();
            BindBillsGrid();
            ShowStatus("Location updated.", true);
        }

        protected void gvLocations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive") return;
            if (!CanModify()) return;

            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            ExecuteNonQuery("UPDATE dbo.Bill_Locations SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE LocationID = @id",
                new SqlParameter("@id", id));
            LoadAllDropdowns();
            BindLocationsGrid();
            ShowStatus("Location status updated.", true);
        }

        protected void gvLocations_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!CanModify()) return;

            int id = Convert.ToInt32(gvLocations.DataKeys[e.RowIndex].Value);
            int regCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Registrations WHERE LocationID = @id",
                new SqlParameter("@id", id)));
            if (regCount > 0)
            {
                ShowStatus("Cannot delete this Location because it is used by registered bills. Use Deactivate instead.", false);
                return;
            }

            if (!TryDeleteMasterRecord("DELETE FROM dbo.Bill_Locations WHERE LocationID = @id", id, "Location"))
                return;

            if (gvLocations.EditIndex == e.RowIndex)
                gvLocations.EditIndex = -1;
            LoadAllDropdowns();
            BindLocationsGrid();
            ShowStatus("Location deleted.", true);
        }

        // ================= MANAGE BILL TYPES =================

        private void BindBillTypesGrid()
        {
            gvBillTypes.DataSource = QueryTable("SELECT BillTypeID, TypeName, IsActive FROM dbo.Bill_Types ORDER BY TypeName");
            gvBillTypes.DataBind();
        }

        protected void btnAddBillType_Click(object sender, EventArgs e)
        {
            if (!CanModify()) return;

            string typeName = (txtNewBillType.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(typeName))
            {
                ShowStatus("Please enter a Bill Type name.", false);
                return;
            }

            int exists = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Types WHERE LOWER(LTRIM(RTRIM(TypeName))) = LOWER(@name)",
                new SqlParameter("@name", typeName)));
            if (exists > 0)
            {
                ShowStatus("Bill Type '" + typeName + "' already exists.", false);
                return;
            }

            ExecuteNonQuery("INSERT INTO dbo.Bill_Types (TypeName, CreatedBy) VALUES (@name, @actor)",
                new SqlParameter("@name", typeName),
                new SqlParameter("@actor", CurrentActor));

            txtNewBillType.Text = string.Empty;
            LoadAllDropdowns();
            BindBillTypesGrid();
            ShowStatus("Bill Type '" + typeName + "' added.", true);
        }

        protected void gvBillTypes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvBillTypes.EditIndex = e.NewEditIndex;
            BindBillTypesGrid();
        }

        protected void gvBillTypes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvBillTypes.EditIndex = -1;
            BindBillTypesGrid();
        }

        protected void gvBillTypes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!CanModify()) return;

            int id = Convert.ToInt32(gvBillTypes.DataKeys[e.RowIndex].Value);
            var txt = gvBillTypes.Rows[e.RowIndex].FindControl("txtEditTypeName") as TextBox;
            string newName = (txt?.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(newName))
            {
                ShowStatus("Bill Type name cannot be empty.", false);
                return;
            }

            int dup = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Types WHERE LOWER(LTRIM(RTRIM(TypeName))) = LOWER(@name) AND BillTypeID <> @id",
                new SqlParameter("@name", newName),
                new SqlParameter("@id", id)));
            if (dup > 0)
            {
                ShowStatus("Another Bill Type with name '" + newName + "' already exists.", false);
                return;
            }

            ExecuteNonQuery("UPDATE dbo.Bill_Types SET TypeName = @name WHERE BillTypeID = @id",
                new SqlParameter("@name", newName),
                new SqlParameter("@id", id));

            gvBillTypes.EditIndex = -1;
            LoadAllDropdowns();
            BindBillTypesGrid();
            BindSubCategoriesGrid();
            ShowStatus("Bill Type updated.", true);
        }

        protected void gvBillTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive") return;
            if (!CanModify()) return;

            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            ExecuteNonQuery("UPDATE dbo.Bill_Types SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE BillTypeID = @id",
                new SqlParameter("@id", id));
            LoadAllDropdowns();
            BindBillTypesGrid();
            BindSubCategoriesGrid();
            ShowStatus("Bill Type status updated.", true);
        }

        protected void gvBillTypes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!CanModify()) return;

            int id = Convert.ToInt32(gvBillTypes.DataKeys[e.RowIndex].Value);
            int subCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_SubCategories WHERE BillTypeID = @id",
                new SqlParameter("@id", id)));
            int regCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Registrations WHERE BillTypeID = @id",
                new SqlParameter("@id", id)));
            int payCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Payment_Headers WHERE BillTypeID = @id",
                new SqlParameter("@id", id)));

            if (subCount > 0 || regCount > 0 || payCount > 0)
            {
                ShowStatus("Cannot delete this Bill Type because it has linked sub categories, registered bills, or payment records. Delete unused sub categories first or use Deactivate instead.", false);
                return;
            }

            if (!TryDeleteMasterRecord("DELETE FROM dbo.Bill_Types WHERE BillTypeID = @id", id, "Bill Type"))
                return;

            if (gvBillTypes.EditIndex == e.RowIndex)
                gvBillTypes.EditIndex = -1;
            LoadAllDropdowns();
            BindBillTypesGrid();
            BindSubCategoriesGrid();
            ShowStatus("Bill Type deleted.", true);
        }

        // ================= MANAGE SUB CATEGORIES =================

        private void BindSubCategoriesGrid()
        {
            int filterTypeId;
            bool hasFilter = int.TryParse(ddlSubCatFilterType.SelectedValue, out filterTypeId);
            DataTable dt = QueryTable(@"
SELECT s.SubCategoryID, s.BillTypeID, t.TypeName, s.SubCategoryName, s.IsActive
FROM dbo.Bill_SubCategories s
INNER JOIN dbo.Bill_Types t ON s.BillTypeID = t.BillTypeID
WHERE (@typeId IS NULL OR s.BillTypeID = @typeId)
ORDER BY t.TypeName, s.SubCategoryName",
                new SqlParameter("@typeId", hasFilter ? (object)filterTypeId : DBNull.Value));
            gvSubCategories.DataSource = dt;
            gvSubCategories.DataBind();
        }

        protected void ddlSubCatFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSubCategoriesGrid();
        }

        protected void btnAddSubCategory_Click(object sender, EventArgs e)
        {
            if (!CanModify()) return;

            int typeId;
            if (!int.TryParse(ddlSubCatParentType.SelectedValue, out typeId))
            {
                ShowStatus("Please select a parent Bill Type.", false);
                return;
            }

            string subName = (txtNewSubCategory.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(subName))
            {
                ShowStatus("Please enter a Sub Category name.", false);
                return;
            }

            int exists = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_SubCategories WHERE BillTypeID = @typeId AND LOWER(LTRIM(RTRIM(SubCategoryName))) = LOWER(@name)",
                new SqlParameter("@typeId", typeId),
                new SqlParameter("@name", subName)));
            if (exists > 0)
            {
                ShowStatus("Sub Category '" + subName + "' already exists under this Bill Type.", false);
                return;
            }

            ExecuteNonQuery(
                "INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES (@typeId, @name, @actor)",
                new SqlParameter("@typeId", typeId),
                new SqlParameter("@name", subName),
                new SqlParameter("@actor", CurrentActor));

            txtNewSubCategory.Text = string.Empty;
            LoadSubCategoryDropdown();
            BindSubCategoriesGrid();
            ShowStatus("Sub Category '" + subName + "' added.", true);
        }

        protected void gvSubCategories_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSubCategories.EditIndex = e.NewEditIndex;
            BindSubCategoriesGrid();
        }

        protected void gvSubCategories_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSubCategories.EditIndex = -1;
            BindSubCategoriesGrid();
        }

        protected void gvSubCategories_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                var ddl = e.Row.FindControl("ddlEditSubCatType") as DropDownList;
                if (ddl != null)
                {
                    ddl.DataSource = GetActiveBillTypes();
                    ddl.DataTextField = "TypeName";
                    ddl.DataValueField = "BillTypeID";
                    ddl.DataBind();
                    string currentTypeId = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "BillTypeID"));
                    if (ddl.Items.FindByValue(currentTypeId) != null)
                        ddl.SelectedValue = currentTypeId;
                }
            }
        }

        protected void gvSubCategories_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!CanModify()) return;

            int subId = Convert.ToInt32(gvSubCategories.DataKeys[e.RowIndex].Values["SubCategoryID"]);
            var ddl = gvSubCategories.Rows[e.RowIndex].FindControl("ddlEditSubCatType") as DropDownList;
            var txt = gvSubCategories.Rows[e.RowIndex].FindControl("txtEditSubCatName") as TextBox;

            int newTypeId;
            if (ddl == null || !int.TryParse(ddl.SelectedValue, out newTypeId))
            {
                ShowStatus("Invalid Bill Type selected.", false);
                return;
            }

            string newName = (txt?.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(newName))
            {
                ShowStatus("Sub Category name cannot be empty.", false);
                return;
            }

            int dup = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_SubCategories WHERE BillTypeID = @typeId AND LOWER(LTRIM(RTRIM(SubCategoryName))) = LOWER(@name) AND SubCategoryID <> @id",
                new SqlParameter("@typeId", newTypeId),
                new SqlParameter("@name", newName),
                new SqlParameter("@id", subId)));
            if (dup > 0)
            {
                ShowStatus("Sub Category '" + newName + "' already exists under the selected Bill Type.", false);
                return;
            }

            ExecuteNonQuery(
                "UPDATE dbo.Bill_SubCategories SET BillTypeID = @typeId, SubCategoryName = @name WHERE SubCategoryID = @id",
                new SqlParameter("@typeId", newTypeId),
                new SqlParameter("@name", newName),
                new SqlParameter("@id", subId));

            gvSubCategories.EditIndex = -1;
            LoadSubCategoryDropdown();
            BindSubCategoriesGrid();
            ShowStatus("Sub Category updated.", true);
        }

        protected void gvSubCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive") return;
            if (!CanModify()) return;

            int subId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out subId)) return;

            ExecuteNonQuery("UPDATE dbo.Bill_SubCategories SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE SubCategoryID = @id",
                new SqlParameter("@id", subId));
            LoadAllDropdowns();
            BindSubCategoriesGrid();
            ShowStatus("Sub Category status updated.", true);
        }

        protected void gvSubCategories_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!CanModify()) return;

            int subId = Convert.ToInt32(gvSubCategories.DataKeys[e.RowIndex].Values["SubCategoryID"]);
            int regCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Registrations WHERE SubCategoryID = @id",
                new SqlParameter("@id", subId)));
            int payCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Payment_Headers WHERE SubCategoryID = @id",
                new SqlParameter("@id", subId)));

            if (regCount > 0 || payCount > 0)
            {
                ShowStatus("Cannot delete this Sub Category because it is used by registered bills or payment records. Use Deactivate instead.", false);
                return;
            }

            if (!TryDeleteMasterRecord("DELETE FROM dbo.Bill_SubCategories WHERE SubCategoryID = @id", subId, "Sub Category"))
                return;

            if (gvSubCategories.EditIndex == e.RowIndex)
                gvSubCategories.EditIndex = -1;
            LoadAllDropdowns();
            BindSubCategoriesGrid();
            ShowStatus("Sub Category deleted.", true);
        }

        // ================= ASSIGN LOCATIONS TO BILL TYPE =================

        private void LoadBillTypeLocationShuttle()
        {
            lbAvailableLocations.Items.Clear();
            lbAssignedLocations.Items.Clear();

            int typeId;
            bool hasType = int.TryParse(ddlMapBillType.SelectedValue, out typeId);
            lblMapBillTypeName.Text = hasType && ddlMapBillType.SelectedItem != null
                ? ddlMapBillType.SelectedItem.Text
                : "-";

            btnMoveLocToRight.Enabled = hasType;
            btnMoveAllLocToRight.Enabled = hasType;
            btnMoveLocToLeft.Enabled = hasType;
            btnMoveAllLocToLeft.Enabled = hasType;

            if (!hasType)
            {
                lblAvailableLocCount.Text = "0";
                lblAssignedLocCount.Text = "0";
                return;
            }

            string searchTerm = (txtLocSearchLeft.Text ?? string.Empty).Trim();
            DataTable dtAvailable = QueryTable(@"
SELECT l.LocationID, l.LocationName
FROM dbo.Bill_Locations l
WHERE l.IsActive = 1
  AND NOT EXISTS (
      SELECT 1 FROM dbo.Bill_Type_Locations m
      WHERE m.BillTypeID = @typeId AND m.LocationID = l.LocationID
  )
  AND (@q = N'' OR l.LocationName LIKE N'%' + @q + N'%')
ORDER BY l.LocationName",
                new SqlParameter("@typeId", typeId),
                new SqlParameter("@q", searchTerm));

            lbAvailableLocations.DataSource = dtAvailable;
            lbAvailableLocations.DataTextField = "LocationName";
            lbAvailableLocations.DataValueField = "LocationID";
            lbAvailableLocations.DataBind();
            lblAvailableLocCount.Text = dtAvailable.Rows.Count.ToString();

            DataTable dtAssigned = QueryTable(@"
SELECT l.LocationID, l.LocationName
FROM dbo.Bill_Type_Locations m
INNER JOIN dbo.Bill_Locations l ON m.LocationID = l.LocationID
WHERE m.BillTypeID = @typeId AND l.IsActive = 1
ORDER BY l.LocationName",
                new SqlParameter("@typeId", typeId));

            lbAssignedLocations.DataSource = dtAssigned;
            lbAssignedLocations.DataTextField = "LocationName";
            lbAssignedLocations.DataValueField = "LocationID";
            lbAssignedLocations.DataBind();
            lblAssignedLocCount.Text = dtAssigned.Rows.Count.ToString();
        }

        private List<int> GetLocationIdsFromListBox(ListBox box, bool selectedOnly)
        {
            var ids = new List<int>();
            foreach (ListItem item in box.Items)
            {
                if (selectedOnly && !item.Selected) continue;
                int id;
                if (int.TryParse(item.Value, out id))
                    ids.Add(id);
            }
            return ids;
        }

        private void UpdateBillTypeLocations(bool addMode, IList<int> locationIds)
        {
            if (!CanModify()) return;

            int typeId;
            if (!int.TryParse(ddlMapBillType.SelectedValue, out typeId))
            {
                ShowStatus("Please select a Bill Type first.", false);
                return;
            }

            if (locationIds == null || locationIds.Count == 0)
            {
                ShowStatus(addMode ? "Select one or more locations from the left list to add." : "Select one or more locations from the right list to remove.", false);
                return;
            }

            using (var con = BillDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    foreach (int locId in locationIds)
                    {
                        string sql = addMode
                            ? @"IF NOT EXISTS (SELECT 1 FROM dbo.Bill_Type_Locations WHERE BillTypeID = @typeId AND LocationID = @locId)
                                    INSERT INTO dbo.Bill_Type_Locations (BillTypeID, LocationID, CreatedBy) VALUES (@typeId, @locId, @actor);"
                            : "DELETE FROM dbo.Bill_Type_Locations WHERE BillTypeID = @typeId AND LocationID = @locId;";

                        using (var cmd = new SqlCommand(sql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@typeId", typeId);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            if (addMode)
                                cmd.Parameters.AddWithValue("@actor", CurrentActor);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }

            LoadBillTypeLocationShuttle();
            LoadLocationDropdownForSelectedType();
            string typeName = ddlMapBillType.SelectedItem != null ? ddlMapBillType.SelectedItem.Text : "Bill Type";
            ShowStatus(string.Format("{0} location(s) {1} {2}.",
                locationIds.Count,
                addMode ? "assigned to" : "removed from",
                typeName), true);
        }

        protected void ddlMapBillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            HideStatus();
            LoadBillTypeLocationShuttle();
        }

        protected void btnFilterLocLeft_Click(object sender, EventArgs e)
        {
            HideStatus();
            LoadBillTypeLocationShuttle();
        }

        protected void btnClearLocFilterLeft_Click(object sender, EventArgs e)
        {
            HideStatus();
            txtLocSearchLeft.Text = string.Empty;
            LoadBillTypeLocationShuttle();
        }

        protected void btnMoveLocToRight_Click(object sender, EventArgs e)
        {
            UpdateBillTypeLocations(true, GetLocationIdsFromListBox(lbAvailableLocations, true));
        }

        protected void btnMoveAllLocToRight_Click(object sender, EventArgs e)
        {
            UpdateBillTypeLocations(true, GetLocationIdsFromListBox(lbAvailableLocations, false));
        }

        protected void btnMoveLocToLeft_Click(object sender, EventArgs e)
        {
            UpdateBillTypeLocations(false, GetLocationIdsFromListBox(lbAssignedLocations, true));
        }

        protected void btnMoveAllLocToLeft_Click(object sender, EventArgs e)
        {
            UpdateBillTypeLocations(false, GetLocationIdsFromListBox(lbAssignedLocations, false));
        }
    }
}
