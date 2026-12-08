using System;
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
        private static string ConnStr => ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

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

            EnsureSchemaAndSeed();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                SetActiveTab(registerTab: true);
                bool canSetupOfficers = PermissionManager.CanAccessUrlForCurrentUser("Bill_Officer_Setup.aspx");
                lnkOfficerSetup.Visible = canSetupOfficers;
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
            btnTabRegister.CssClass = registerTab ? "nav-link active" : "nav-link";
            btnTabCategories.CssClass = registerTab ? "nav-link" : "nav-link active";
        }

        protected void btnTabRegister_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab(registerTab: true);
            LoadAllDropdowns();
            LoadCertifyingOfficerSuggestions();
            BindBillsGrid();
        }

        protected void btnTabCategories_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab(registerTab: false);
            LoadAllDropdowns();
            BindLocationsGrid();
            BindBillTypesGrid();
            BindSubCategoriesGrid();
        }

        private DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnStr))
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
            using (var con = new SqlConnection(ConnStr))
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
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        private void EnsureSchemaAndSeed()
        {
            ExecuteNonQuery(@"
IF OBJECT_ID('dbo.Bill_Types', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Types (
        BillTypeID INT IDENTITY(1,1) PRIMARY KEY,
        TypeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Bill_Types_TypeName UNIQUE,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Types_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Types_CreatedDate DEFAULT (GETDATE())
    );
END;
IF OBJECT_ID('dbo.Bill_SubCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_SubCategories (
        SubCategoryID INT IDENTITY(1,1) PRIMARY KEY,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_SubCategories_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID),
        SubCategoryName NVARCHAR(150) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_SubCategories_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_SubCategories_CreatedDate DEFAULT (GETDATE()),
        CONSTRAINT UQ_Bill_SubCategories_Type_Name UNIQUE (BillTypeID, SubCategoryName)
    );
END;
IF OBJECT_ID('dbo.Bill_Locations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Locations (
        LocationID INT IDENTITY(1,1) PRIMARY KEY,
        LocationName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Bill_Locations_Name UNIQUE,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Locations_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Locations_CreatedDate DEFAULT (GETDATE())
    );
END;
IF OBJECT_ID('dbo.Bill_Registrations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Registrations (
        BillRegID INT IDENTITY(1,1) PRIMARY KEY,
        LocationID INT NULL CONSTRAINT FK_Bill_Registrations_Location FOREIGN KEY REFERENCES dbo.Bill_Locations(LocationID),
        StationName NVARCHAR(150) NOT NULL,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_Registrations_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID),
        SubCategoryID INT NOT NULL CONSTRAINT FK_Bill_Registrations_SubCat FOREIGN KEY REFERENCES dbo.Bill_SubCategories(SubCategoryID),
        AccountNumber NVARCHAR(100) NOT NULL,
        CertifyingOfficer NVARCHAR(200) NULL,
        ConnectionName NVARCHAR(200) NULL,
        BillingCycle NVARCHAR(50) NOT NULL CONSTRAINT DF_Bill_Registrations_Cycle DEFAULT ('Monthly'),
        Remarks NVARCHAR(500) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Registrations_IsActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Registrations_CreatedDate DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL
    );
END;
IF COL_LENGTH('dbo.Bill_Registrations', 'LocationID') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD LocationID INT NULL CONSTRAINT FK_Bill_Registrations_Location FOREIGN KEY REFERENCES dbo.Bill_Locations(LocationID);
IF COL_LENGTH('dbo.Bill_Registrations', 'CertifyingOfficer') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD CertifyingOfficer NVARCHAR(200) NULL;
IF COL_LENGTH('dbo.Bill_Registrations', 'MaxUsageAmount') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD MaxUsageAmount DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.Bill_Registrations', 'PhoneNumber') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD PhoneNumber NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.Bill_Registrations', 'EndUser') IS NULL
    ALTER TABLE dbo.Bill_Registrations ADD EndUser NVARCHAR(200) NULL;
IF OBJECT_ID('dbo.Bill_Custom_Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Custom_Users (
        CustomUserID INT IDENTITY(1,1) PRIMARY KEY,
        EntryType NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_Custom_Users_Type DEFAULT (N'User'),
        FullName NVARCHAR(200) NOT NULL,
        DesignationOrRank NVARCHAR(100) NULL,
        ReferenceNo NVARCHAR(100) NULL,
        ContactNo NVARCHAR(50) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_Custom_Users_Active DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_Custom_Users_Created DEFAULT (GETDATE())
    );
END;
IF COL_LENGTH('dbo.Bill_Custom_Users', 'EntryType') IS NULL
    ALTER TABLE dbo.Bill_Custom_Users ADD EntryType NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_Custom_Users_Type DEFAULT (N'User');
IF OBJECT_ID('dbo.Bill_Designated_Officers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Designated_Officers (
        OfficerAssignID INT IDENTITY(1,1) PRIMARY KEY,
        OfficerNIC NVARCHAR(25) NOT NULL,
        OfficerRole NVARCHAR(30) NOT NULL,
        OfficerName NVARCHAR(200) NOT NULL,
        OfficialNo NVARCHAR(50) NULL,
        RankRate NVARCHAR(100) NULL,
        LoginID NVARCHAR(50) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_DesigOff_Active DEFAULT (1),
        AssignedBy NVARCHAR(100) NULL,
        AssignedDate DATETIME NOT NULL CONSTRAINT DF_Bill_DesigOff_Date DEFAULT (GETDATE()),
        CONSTRAINT UQ_Bill_DesigOff_NIC_Role UNIQUE (OfficerNIC, OfficerRole)
    );
END;");

            int typeCount = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM dbo.Bill_Types"));
            if (typeCount == 0)
            {
                ExecuteNonQuery(@"
INSERT INTO dbo.Bill_Types (TypeName, CreatedBy) VALUES (N'Electricity', N'system'), (N'Telephone', N'system'), (N'Water', N'system');
DECLARE @ElecId INT = (SELECT TOP 1 BillTypeID FROM dbo.Bill_Types WHERE TypeName = N'Electricity');
DECLARE @TelId INT = (SELECT TOP 1 BillTypeID FROM dbo.Bill_Types WHERE TypeName = N'Telephone');
DECLARE @WaterId INT = (SELECT TOP 1 BillTypeID FROM dbo.Bill_Types WHERE TypeName = N'Water');
INSERT INTO dbo.Bill_SubCategories (BillTypeID, SubCategoryName, CreatedBy) VALUES
    (@ElecId, N'LECO', N'system'), (@ElecId, N'EDL', N'system'), (@ElecId, N'HARBOUR', N'system'),
    (@TelId, N'Dialog TV', N'system'), (@TelId, N'Pure TV', N'system'), (@TelId, N'LSLT', N'system'),
    (@WaterId, N'NWSDB', N'system');");
            }

            int locCount = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM dbo.Bill_Locations"));
            if (locCount == 0)
            {
                ExecuteNonQuery(@"INSERT INTO dbo.Bill_Locations (LocationName, CreatedBy) VALUES (N'SLCG HQ', N'system'), (N'Rohana', N'system');");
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

                DataTable dt = QueryTable(@"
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
            string prevLoc = ddlLocation.SelectedValue;
            ddlLocation.DataSource = dtLocations;
            ddlLocation.DataTextField = "LocationName";
            ddlLocation.DataValueField = "LocationID";
            ddlLocation.DataBind();
            ddlLocation.Items.Insert(0, new ListItem("-- Select Location --", ""));
            if (!string.IsNullOrEmpty(prevLoc) && ddlLocation.Items.FindByValue(prevLoc) != null)
                ddlLocation.SelectedValue = prevLoc;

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
            if (ddlLocation.Items.Count > 0)
                ddlLocation.SelectedIndex = 0;
            if (ddlBillType.Items.Count > 0)
                ddlBillType.SelectedIndex = 0;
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

                string locVal = Convert.ToString(row["LocationID"]);
                if (!string.IsNullOrEmpty(locVal) && ddlLocation.Items.FindByValue(locVal) != null)
                    ddlLocation.SelectedValue = locVal;

                string typeVal = Convert.ToString(row["BillTypeID"]);
                if (ddlBillType.Items.FindByValue(typeVal) != null)
                    ddlBillType.SelectedValue = typeVal;
                LoadSubCategoryDropdown();
                ToggleMaxUsageVisibility();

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
                ExecuteNonQuery("DELETE FROM dbo.Bill_Registrations WHERE BillRegID = @id",
                    new SqlParameter("@id", billRegId));
                if (hfEditBillRegId.Value == billRegId.ToString())
                    ClearBillForm();
                BindBillsGrid();
                ShowStatus("Registered bill deleted.", true);
            }
        }

        // ================= MANAGE LOCATIONS =================

        private void BindLocationsGrid()
        {
            gvLocations.DataSource = QueryTable("SELECT LocationID, LocationName FROM dbo.Bill_Locations ORDER BY LocationName");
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

        protected void gvLocations_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!CanModify()) return;

            int id = Convert.ToInt32(gvLocations.DataKeys[e.RowIndex].Value);
            int regCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Registrations WHERE LocationID = @id",
                new SqlParameter("@id", id)));
            if (regCount > 0)
            {
                ShowStatus("Cannot delete this Location because it is used by registered bills.", false);
                return;
            }

            ExecuteNonQuery("DELETE FROM dbo.Bill_Locations WHERE LocationID = @id", new SqlParameter("@id", id));
            LoadAllDropdowns();
            BindLocationsGrid();
            ShowStatus("Location deleted.", true);
        }

        // ================= MANAGE BILL TYPES =================

        private void BindBillTypesGrid()
        {
            gvBillTypes.DataSource = QueryTable("SELECT BillTypeID, TypeName FROM dbo.Bill_Types ORDER BY TypeName");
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

        protected void gvBillTypes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!CanModify()) return;

            int id = Convert.ToInt32(gvBillTypes.DataKeys[e.RowIndex].Value);
            int subCount = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM dbo.Bill_SubCategories WHERE BillTypeID = @id",
                new SqlParameter("@id", id)));
            int regCount = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM dbo.Bill_Registrations WHERE BillTypeID = @id",
                new SqlParameter("@id", id)));

            if (subCount > 0 || regCount > 0)
            {
                ShowStatus("Cannot delete this Bill Type because it has linked sub categories or registered bills. Delete those first.", false);
                return;
            }

            ExecuteNonQuery("DELETE FROM dbo.Bill_Types WHERE BillTypeID = @id", new SqlParameter("@id", id));
            LoadAllDropdowns();
            BindBillTypesGrid();
            ShowStatus("Bill Type deleted.", true);
        }

        // ================= MANAGE SUB CATEGORIES =================

        private void BindSubCategoriesGrid()
        {
            int filterTypeId;
            bool hasFilter = int.TryParse(ddlSubCatFilterType.SelectedValue, out filterTypeId);
            DataTable dt = QueryTable(@"
SELECT s.SubCategoryID, s.BillTypeID, t.TypeName, s.SubCategoryName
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

        protected void gvSubCategories_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!CanModify()) return;

            int subId = Convert.ToInt32(gvSubCategories.DataKeys[e.RowIndex].Values["SubCategoryID"]);
            int regCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Bill_Registrations WHERE SubCategoryID = @id",
                new SqlParameter("@id", subId)));
            if (regCount > 0)
            {
                ShowStatus("Cannot delete this Sub Category because it is used by registered bills.", false);
                return;
            }

            ExecuteNonQuery("DELETE FROM dbo.Bill_SubCategories WHERE SubCategoryID = @id",
                new SqlParameter("@id", subId));
            LoadSubCategoryDropdown();
            BindSubCategoriesGrid();
            ShowStatus("Sub Category deleted.", true);
        }

        // ================= HR DB LOOKUP & NON-HR CUSTOM USERS =================

        protected void btnFindHrUser_Click(object sender, EventArgs e)
        {
            HideStatus();
            ddlHrMatches.Items.Clear();
            string term = (txtHrSearch.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(term))
            {
                ShowStatus("Enter an Official No, Name, or NIC to search HR DB.", false);
                return;
            }

            try
            {
                string hrmsConn = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(hrmsConn))
                {
                    ShowStatus("HR DB connection (CGHRMS) is not configured.", false);
                    return;
                }

                using (var con = new SqlConnection(hrmsConn))
                using (var cmd = new SqlCommand(@"
SELECT TOP 25
    LTRIM(RTRIM(
        ISNULL(RANK_RATE, '') + ' ' + ISNULL(NAME_initial, '') + ' ' + ISNULL(NAME_surname, '') +
        CASE WHEN NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)), '') IS NOT NULL THEN ' (' + LTRIM(RTRIM(OFFICIAL_NO_Navy)) + ')'
             WHEN NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)), '') IS NOT NULL THEN ' (' + LTRIM(RTRIM(OCGN_SLCG_number)) + ')'
             ELSE '' END
    )) AS DisplayName
FROM dbo.SLCG_Person
WHERE OFFICIAL_NO_Navy LIKE @q
   OR OCGN_SLCG_number LIKE @q
   OR NATIONAL_ID LIKE @q
   OR NAME_initial LIKE @q
   OR NAME_surname LIKE @q
   OR FULL_NAME LIKE @q
ORDER BY NAME_initial, NAME_surname", con))
                {
                    cmd.Parameters.AddWithValue("@q", "%" + term + "%");
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0)
                        {
                            ddlHrMatches.Items.Add(new ListItem("-- No HR match found --", ""));
                            ShowStatus("No personnel found in HR DB for '" + term + "'. You can type the End User or Location directly as text.", false);
                            return;
                        }
                        foreach (DataRow row in dt.Rows)
                        {
                            string disp = Convert.ToString(row["DisplayName"]).Trim();
                            if (!string.IsNullOrEmpty(disp))
                                ddlHrMatches.Items.Add(new ListItem(disp, disp));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowStatus("HR DB lookup failed: " + ex.Message, false);
            }
        }

        protected void btnUseHrEndUser_Click(object sender, EventArgs e)
        {
            if (ddlHrMatches.SelectedItem != null && !string.IsNullOrWhiteSpace(ddlHrMatches.SelectedValue))
                txtEndUser.Text = ddlHrMatches.SelectedValue;
        }

        protected void btnUseHrOfficer_Click(object sender, EventArgs e)
        {
            if (ddlHrMatches.SelectedItem != null && !string.IsNullOrWhiteSpace(ddlHrMatches.SelectedValue))
                txtCertifyingOfficer.Text = ddlHrMatches.SelectedValue;
        }
    }
}
