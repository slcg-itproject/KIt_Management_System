using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

namespace CG_Dashboard
{
    public partial class Permission_Management : System.Web.UI.Page
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        // Existing department mapping based exactly on Site1.Master navigation structure
        private static readonly Dictionary<string, string> PageDepartmentMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // User Profile & Account
            { "PersonalProfile.aspx", "User Account & Profile" },

            // User Activation & Permissions
            { "Member_Management.aspx", "User & Access Management" },
            { "Permission_Management.aspx", "User & Access Management" },
            { "Stock_Authorization_Management.aspx", "User & Access Management" },
            { "Stock_Authorization_Dashboard.aspx", "User & Access Management" },

            // Core / Dashboard
            { "Home.aspx", "Core & Dashboard" },

            // Bar Management System (Officers' Bar)
            { "Officers_Bar_Quick_Access.aspx", "Bar Management System" },
            { "Bar_POS_Sales.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Item_Management.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Purchase_Management.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Purchase_Approval.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Settlement_Recovery.aspx?bar=Officers", "Bar Management System" },
            { "Bar_Reports.aspx?bar=Officers", "Bar Management System" },
            { "Officer_Bar_Stock_Authorization.aspx", "Bar Management System" },

            // Bill Management System
            { "Bill_Management_Quick_Access.aspx", "Bill Management System" },
            { "Bill_Register.aspx", "Bill Management System" },
            { "Bill_Payment.aspx", "Bill Management System" },
            { "Bill_Approval.aspx", "Bill Management System" },
            { "Bill_Analysis_Dashboard.aspx", "Bill Management System" },
            { "Bill_Reports.aspx", "Bill Management System" },
            { "Bill_Search.aspx", "Bill Management System" },
            { "Bill_Officer_Setup.aspx", "Bill Management System" },

            // Kit Management System
            { "Kit_Management_Quick_Access.aspx", "Kit Management System" },
            { "Kit_Register.aspx", "Kit Management System" },
            { "Kit_Oncharge.aspx", "Kit Management System" }
        };

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (hdnRoleDeletePassword != null)
                hdnRoleDeletePassword.Value = string.Empty;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                EnsureRoleBuilderSchema();
                SeedDefaultModuleRoles();
                RegisterAllPagesFromFileSystem();
                BindClassificationPages();
                BindAssignModules();
                BindBuilderModules();
                BindExistingRoles();
                BindBuilderFunctionalities(null);
                pnlSelectedUser.Visible = false;

                string qLogin = (Request.QueryString["login"] ?? "").Trim();
                string qNic = (Request.QueryString["nic"] ?? "").Trim();
                if (string.Equals(Request.QueryString["tab"], "roles", StringComparison.OrdinalIgnoreCase))
                {
                    btnTabRoleBuilder_Click(null, EventArgs.Empty);
                }
                else if (!string.IsNullOrEmpty(qLogin))
                {
                    SelectUser(qLogin);
                }
                else if (!string.IsNullOrEmpty(qNic))
                {
                    string resolvedLogin = GetLoginForNic(qNic);
                    if (!string.IsNullOrEmpty(resolvedLogin))
                        SelectUser(resolvedLogin);
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string q = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(q))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Please enter search text.";
                return;
            }

            string sql = @"SELECT NIC_Number, ISNULL(Name_with_Initials,'') AS Name_with_Initials, email, Login_ID FROM Member_Sign_Up WHERE NIC_Number LIKE @q OR Login_ID LIKE @q OR email LIKE @q OR Name_with_Initials LIKE @q";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvResults.DataSource = dt;
                gvResults.DataBind();
            }
        }

        protected void gvResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectUser")
            {
                var btn = e.CommandSource as Button;
                if (btn != null)
                {
                    var row = btn.NamingContainer as GridViewRow;
                    if (row != null)
                    {
                        var key = gvResults.DataKeys[row.RowIndex]?.Value as string;
                        if (!string.IsNullOrEmpty(key)) SelectUser(key);
                    }
                }
            }
        }

        private void SelectUser(string login)
        {
            string sql = "SELECT NIC_Number, Name_with_Initials, Login_ID, email, U_Status, User_type, NAVY_Official_Number, SLCG_Official_Number, SLCG_Appoinment FROM Member_Sign_Up WHERE Login_ID = @login";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        string nic = Convert.ToString(rdr["NIC_Number"]);
                        string status = Convert.ToString(rdr["U_Status"]);
                        string navyNo = Convert.ToString(rdr["NAVY_Official_Number"]);
                        string slcgNo = Convert.ToString(rdr["SLCG_Official_Number"]);
                        string appt = Convert.ToString(rdr["SLCG_Appoinment"]);
                        string baseName = "-";
                        string stationName = "-";

                        try
                        {
                            var hrms = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
                            using (var hConn = new SqlConnection(hrms))
                            using (var hCmd = new SqlCommand("SELECT TOP 1 BASE, Station FROM dbo.SLCG_Person WHERE NATIONAL_ID = @nic", hConn))
                            {
                                hCmd.Parameters.AddWithValue("@nic", nic);
                                hConn.Open();
                                using (var hRdr = hCmd.ExecuteReader())
                                {
                                    if (hRdr.Read())
                                    {
                                        if (!string.IsNullOrWhiteSpace(Convert.ToString(hRdr["BASE"]))) baseName = Convert.ToString(hRdr["BASE"]);
                                        if (!string.IsNullOrWhiteSpace(Convert.ToString(hRdr["Station"]))) stationName = Convert.ToString(hRdr["Station"]);
                                    }
                                }
                            }
                        }
                        catch { }

                        string badgeClass = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? "bg-success text-white" : "bg-warning text-dark";
                        string officialDisplay = string.IsNullOrWhiteSpace(navyNo) ? (string.IsNullOrWhiteSpace(slcgNo) ? "-" : slcgNo)
                            : (string.IsNullOrWhiteSpace(slcgNo) ? navyNo : $"{navyNo} (SLCG: {slcgNo})");

                        lblSelectedInfo.Text =
                            $"<div class='row'>" +
                            $"<div class='col-md-4 mb-1'><b>Name:</b> {Server.HtmlEncode(Convert.ToString(rdr["Name_with_Initials"]))}</div>" +
                            $"<div class='col-md-4 mb-1'><b>NIC:</b> {Server.HtmlEncode(nic)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Official No.:</b> {Server.HtmlEncode(officialDisplay)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Base / Station:</b> {Server.HtmlEncode(baseName)} / {Server.HtmlEncode(stationName)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Appointment:</b> {Server.HtmlEncode(string.IsNullOrWhiteSpace(appt) ? "-" : appt)}</div>" +
                            $"<div class='col-md-4 mb-1'><b>Login ID:</b> {Server.HtmlEncode(login)} &nbsp;|&nbsp; <b>Status:</b> <span class='badge {badgeClass} px-2 py-1'>{Server.HtmlEncode(status)}</span></div>" +
                            $"</div>";
                        pnlSelectedUser.Visible = true;
                        ViewState["SelectedLogin"] = login;
                        ViewState["SelectedNic"] = Convert.ToString(rdr["NIC_Number"]);
                        bool isPending = string.Equals((status ?? "").Trim(), "Pending", StringComparison.OrdinalIgnoreCase);
                        pnlPendingApprovalBox.Visible = isPending || string.Equals(Request.QueryString["approve"], "1", StringComparison.OrdinalIgnoreCase);
                        btnApplyRoleOnly.Visible = !pnlPendingApprovalBox.Visible;
                        BindAssignRoles();
                        BindBarLocations(nic);
                        LoadAssignedRolesBadge(login);
                        LoadDepartmentWisePermissions(login);
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "User not found.";
                    }
                }
            }
        }

        protected void btnTabUserAccess_Click(object sender, EventArgs e)
        {
            pnlUserAccessTab.Visible = true;
            pnlRoleBuilderTab.Visible = false;
            btnTabUserAccess.CssClass = "btn btn-primary font-weight-bold";
            btnTabRoleBuilder.CssClass = "btn btn-outline-primary font-weight-bold";
            lblMessage.Text = "";
        }

        protected void btnTabRoleBuilder_Click(object sender, EventArgs e)
        {
            pnlUserAccessTab.Visible = false;
            pnlRoleBuilderTab.Visible = true;
            btnTabUserAccess.CssClass = "btn btn-outline-primary font-weight-bold";
            btnTabRoleBuilder.CssClass = "btn btn-primary font-weight-bold";
            lblMessage.Text = "";
            BindExistingRoles();
            if (gvBuilderFunctionalities.Rows.Count == 0)
            {
                BindBuilderFunctionalities(null);
            }
        }

        private void EnsureRoleBuilderSchema()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = @"
IF COL_LENGTH('dbo.Roles', 'ModuleName') IS NULL
    ALTER TABLE dbo.Roles ADD ModuleName NVARCHAR(150) NULL;
IF COL_LENGTH('dbo.Roles', 'Description') IS NULL
    ALTER TABLE dbo.Roles ADD Description NVARCHAR(300) NULL;
IF COL_LENGTH('dbo.Roles', 'IsAdminRole') IS NULL
    ALTER TABLE dbo.Roles ADD IsAdminRole BIT NOT NULL DEFAULT 0;

IF OBJECT_ID('dbo.ModuleRoleFunctionalities', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ModuleRoleFunctionalities
    (
        RoleFuncID INT IDENTITY(1,1) PRIMARY KEY,
        RoleID INT NOT NULL,
        PageUrl NVARCHAR(300) NOT NULL,
        PageName NVARCHAR(200) NOT NULL,
        AllowAccess BIT NOT NULL DEFAULT 1,
        AllowActions BIT NOT NULL DEFAULT 0
    );
END;
IF OBJECT_ID('dbo.UserBarLocations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserBarLocations
    (
        UserBarLocationID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number NVARCHAR(30) NOT NULL,
        LocationID INT NOT NULL,
        StationName NVARCHAR(150) NOT NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END";
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private List<PageItem> GetModuleFunctionalities(string moduleName)
        {
            var list = new List<PageItem>();
            if (string.Equals(moduleName, "Bar Management System", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Speed Access Hub", PageUrl = "/Officers_Bar_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Daily POS Sale", PageUrl = "/Bar_POS_Sales.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Quick Item Search & Product / Stock", PageUrl = "/Bar_Item_Management.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Purchases & Invoices (Oncharge & Stock Adjustment)", PageUrl = "/Bar_Purchase_Management.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Monthly Bills & Recovery (Cash Payment)", PageUrl = "/Bar_Settlement_Recovery.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Report & Analysis (incl. Individual Consumption)", PageUrl = "/Bar_Reports.aspx?bar=Officers", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Admin User (Mess Sub Amount & Monthly Recovery Sale)", PageUrl = "/Bar_Admin_User", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Void Facility (POS / Oncharge / Recovery)", PageUrl = "/Bar_Void_Facility", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Bill Management System", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Bill Speed Access Hub", PageUrl = "/Bill_Management_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Register Bill", PageUrl = "/Bill_Register.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Bill Payment", PageUrl = "/Bill_Payment.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Grant Bill Approval", PageUrl = "/Bill_Approval.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Analysis / Dashboard", PageUrl = "/Bill_Analysis_Dashboard.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Reports", PageUrl = "/Bill_Reports.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Search Bill", PageUrl = "/Bill_Search.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Set Bill Approval Authority", PageUrl = "/Bill_Officer_Setup.aspx", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "Kit Management System", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Kit Speed Access Hub", PageUrl = "/Kit_Management_Quick_Access.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Register Kit Item", PageUrl = "/Kit_Register.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Oncharge Item", PageUrl = "/Kit_Oncharge.aspx", DepartmentName = moduleName });
            }
            else if (string.Equals(moduleName, "User & Access Management", StringComparison.OrdinalIgnoreCase))
            {
                list.Add(new PageItem { PageName = "Member Management (User Registration Requests)", PageUrl = "/Member_Management.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Permission & Role Management", PageUrl = "/Permission_Management.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "Password Management", PageUrl = "/Password_Management.aspx", DepartmentName = moduleName });
                list.Add(new PageItem { PageName = "User Activity Log", PageUrl = "/User_Activity_Log.aspx", DepartmentName = moduleName });
            }
            return list;
        }

        private void SeedDefaultModuleRoles()
        {
            try
            {
                var defaults = new[]
                {
                    new
                    {
                        Name = "Manager",
                        Module = "Bar Management System",
                        Desc = "Full operational control including Void facility, POS, Stock, Purchases, Recovery & Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, true),
                            Tuple.Create("/Bar_POS_Sales.aspx?bar=Officers", "Daily POS Sale (incl. Void)", true, true),
                            Tuple.Create("/Bar_Item_Management.aspx?bar=Officers", "Quick Item Search & Product/Stock", true, true),
                            Tuple.Create("/Bar_Purchase_Management.aspx?bar=Officers", "Purchases & Invoices (Oncharge / Void)", true, true),
                            Tuple.Create("/Bar_Purchase_Approval.aspx?bar=Officers", "Purchase Approval", true, true),
                            Tuple.Create("/Bar_Settlement_Recovery.aspx?bar=Officers", "Cash Payment & Monthly Bills / Recovery", true, true),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Report & Analysis (incl. Void)", true, true),
                            Tuple.Create("/Bar_Admin_User", "Admin User (Mess Sub Amount & Monthly Recovery Sale)", true, true),
                            Tuple.Create("/Bar_Void_Facility", "Void Facility (POS / Oncharge / Recovery)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Cashier",
                        Module = "Bar Management System",
                        Desc = "POS transactions, Oncharge, Item Search, Cash Payment / Recovery & View Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, false),
                            Tuple.Create("/Bar_POS_Sales.aspx?bar=Officers", "Daily POS Sale", true, true),
                            Tuple.Create("/Bar_Purchase_Management.aspx?bar=Officers", "Purchases & Invoices (Oncharge)", true, true),
                            Tuple.Create("/Bar_Item_Management.aspx?bar=Officers", "Quick Item Search & Product/Stock", true, true),
                            Tuple.Create("/Bar_Settlement_Recovery.aspx?bar=Officers", "Cash Payment & Monthly Bills / Recovery", true, true),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Report & Analysis (View Only)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Admin",
                        Module = "Bar Management System",
                        Desc = "All privileges across Bar Management System",
                        IsAdmin = true,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, true),
                            Tuple.Create("/Bar_POS_Sales.aspx?bar=Officers", "Daily POS Sale", true, true),
                            Tuple.Create("/Bar_Item_Management.aspx?bar=Officers", "Quick Item Search & Product/Stock", true, true),
                            Tuple.Create("/Bar_Purchase_Management.aspx?bar=Officers", "Purchases & Invoices (Oncharge / Stock Adj.)", true, true),
                            Tuple.Create("/Bar_Purchase_Approval.aspx?bar=Officers", "Purchase Approval", true, true),
                            Tuple.Create("/Bar_Settlement_Recovery.aspx?bar=Officers", "Cash Payment & Monthly Bills / Recovery", true, true),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Report & Analysis", true, true),
                            Tuple.Create("/Bar_Admin_User", "Admin User (Mess Sub Amount & Monthly Recovery Sale)", true, true),
                            Tuple.Create("/Bar_Void_Facility", "Void Facility (POS / Oncharge / Recovery)", true, true)
                        }
                    },
                    new
                    {
                        Name = "Viewer",
                        Module = "Bar Management System",
                        Desc = "Individual Bar Member — view own account via Individual Consumption only",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Officers_Bar_Quick_Access.aspx", "Bar Speed Access Hub", true, false),
                            Tuple.Create("/Bar_Reports.aspx?bar=Officers", "Individual Consumption (View Own Account)", true, false)
                        }
                    },
                    new
                    {
                        Name = "Bill Admin",
                        Module = "Bill Management System",
                        Desc = "Full access across Bill Registration, Payments, Approval, Analysis, Reports & Officer Authority Setup",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, true),
                            Tuple.Create("/Bill_Register.aspx", "Register Bill", true, true),
                            Tuple.Create("/Bill_Payment.aspx", "Bill Payment", true, true),
                            Tuple.Create("/Bill_Approval.aspx", "Grant Bill Approval", true, true),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, true),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, true),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, true),
                            Tuple.Create("/Bill_Officer_Setup.aspx", "Set Bill Approval Authority", true, true)
                        }
                    },
                    new
                    {
                        Name = "Bill Operator",
                        Module = "Bill Management System",
                        Desc = "Register bills, record bill payments, and view Bill Analysis & Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, false),
                            Tuple.Create("/Bill_Register.aspx", "Register Bill", true, true),
                            Tuple.Create("/Bill_Payment.aspx", "Bill Payment", true, true),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, false),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, false),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, false)
                        }
                    },
                    new
                    {
                        Name = "Bill Approver",
                        Module = "Bill Management System",
                        Desc = "Review submitted bill payments, grant or reject bill approvals, and view Analysis & Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, false),
                            Tuple.Create("/Bill_Approval.aspx", "Grant Bill Approval", true, true),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, false),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, false),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, false)
                        }
                    },
                    new
                    {
                        Name = "Bill Viewer",
                        Module = "Bill Management System",
                        Desc = "Read-only access to Bill Analysis / Dashboard and Bill Reports",
                        IsAdmin = false,
                        Funcs = new[]
                        {
                            Tuple.Create("/Bill_Management_Quick_Access.aspx", "Bill Speed Access Hub", true, false),
                            Tuple.Create("/Bill_Analysis_Dashboard.aspx", "Analysis / Dashboard", true, false),
                            Tuple.Create("/Bill_Reports.aspx", "Reports", true, false),
                            Tuple.Create("/Bill_Search.aspx", "Search Bill", true, false)
                        }
                    }
                };

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    foreach (var d in defaults)
                    {
                        int roleId = 0;
                        using (var find = new SqlCommand("SELECT TOP 1 RoleID FROM dbo.Roles WHERE LOWER(LTRIM(RTRIM(RoleName))) = LOWER(@name)", conn))
                        {
                            find.Parameters.AddWithValue("@name", d.Name);
                            var res = find.ExecuteScalar();
                            if (res != null && res != DBNull.Value) roleId = Convert.ToInt32(res);
                        }

                        if (roleId == 0)
                        {
                            using (var ins = new SqlCommand(
                                "INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate) OUTPUT INSERTED.RoleID VALUES (@name, @mod, @desc, @adm, 1, GETDATE())", conn))
                            {
                                ins.Parameters.AddWithValue("@name", d.Name);
                                ins.Parameters.AddWithValue("@mod", d.Module);
                                ins.Parameters.AddWithValue("@desc", d.Desc);
                                ins.Parameters.AddWithValue("@adm", d.IsAdmin);
                                roleId = Convert.ToInt32(ins.ExecuteScalar());
                            }
                        }
                        // Preserve existing role settings and custom permissions.

                        foreach (var f in d.Funcs)
                        {
                            using (var insF = new SqlCommand(
                                "IF NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities WHERE RoleID=@rid AND PageUrl=@url) INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions) VALUES (@rid, @url, @pname, @acc, @act)", conn))
                            {
                                insF.Parameters.AddWithValue("@rid", roleId);
                                insF.Parameters.AddWithValue("@url", f.Item1);
                                insF.Parameters.AddWithValue("@pname", f.Item2);
                                insF.Parameters.AddWithValue("@acc", f.Item3);
                                insF.Parameters.AddWithValue("@act", f.Item4);
                                insF.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private List<string> GetSelectedAssignModules()
        {
            var mods = new List<string>();
            if (chkModBar != null && chkModBar.Checked) mods.Add("Bar Management System");
            if (chkModBill != null && chkModBill.Checked) mods.Add("Bill Management System");
            if (chkModUserMgmt != null && chkModUserMgmt.Checked) mods.Add("User & Access Management");
            return mods;
        }

        private void BindAssignModules()
        {
            if (chkModBar != null) chkModBar.Checked = true;
            if (chkModBill != null) chkModBill.Checked = false;
            if (chkModUserMgmt != null) chkModUserMgmt.Checked = false;
        }

        private void BindBuilderModules()
        {
            ddlBuilderModule.Items.Clear();
            ddlBuilderModule.Items.Add(new ListItem("Bar Management System", "Bar Management System"));
            ddlBuilderModule.Items.Add(new ListItem("Bill Management System", "Bill Management System"));
            ddlBuilderModule.Items.Add(new ListItem("Total System Administration", "User & Access Management"));
        }

        protected void ModuleSelection_CheckedChanged(object sender, EventArgs e)
        {
            BindAssignRoles();
            BindBarLocations(ViewState["SelectedNic"] as string);
        }

        private void BindBarLocations(string nic)
        {
            bool showBar = chkModBar != null && chkModBar.Checked;
            pnlBarLocations.Visible = showBar;
            if (!showBar) return;

            var grantedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(nic))
            {
                try
                {
                    using (var conn = new SqlConnection(connStr))
                    using (var cmd = new SqlCommand("SELECT LocationID FROM dbo.UserBarLocations WHERE NIC_Number = @nic", conn))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic.Trim());
                        conn.Open();
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read()) grantedIds.Add(Convert.ToString(rdr[0]));
                        }
                    }
                }
                catch { }
            }

            cblBarLocations.Items.Clear();
            try
            {
                using (var bConn = BarDatabaseHelper.GetBarConnection())
                using (var bCmd = new SqlCommand("SELECT LocationID, StationName FROM dbo.Bar_Locations WHERE IsActive = 1 ORDER BY StationName", bConn))
                {
                    bConn.Open();
                    using (var rdr = bCmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string id = Convert.ToString(rdr["LocationID"]);
                            var li = new ListItem(" " + Convert.ToString(rdr["StationName"]), id);
                            li.Selected = grantedIds.Contains(id);
                            cblBarLocations.Items.Add(li);
                        }
                    }
                }
            }
            catch { }
        }

        private void BindAssignRoles()
        {
            var mods = GetSelectedAssignModules();
            ddlAssignRole.Items.Clear();
            ddlAssignRole.Items.Add(new ListItem("-- Select Role --", ""));
            if (mods.Count > 0)
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT RoleID, RoleName, ISNULL(ModuleName, '') AS ModuleName FROM dbo.Roles WHERE IsActive = 1 AND ModuleName IS NOT NULL ORDER BY ModuleName, RoleName", conn))
                {
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            string mod = Convert.ToString(rdr["ModuleName"]);
                            if (!mods.Contains(mod, StringComparer.OrdinalIgnoreCase)) continue;
                            string text = mods.Count > 1 ? $"{mod} - {rdr["RoleName"]}" : Convert.ToString(rdr["RoleName"]);
                            ddlAssignRole.Items.Add(new ListItem(text, Convert.ToString(rdr["RoleID"])));
                        }
                    }
                }
            }
            BindRolePreview();
        }

        protected void ddlAssignRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRolePreview();
        }

        private void BindRolePreview()
        {
            var mods = GetSelectedAssignModules();
            var allFuncs = new List<PageItem>();
            foreach (var m in mods)
            {
                allFuncs.AddRange(GetModuleFunctionalities(m));
            }
            var roleGrants = new Dictionary<string, Tuple<bool, bool>>(StringComparer.OrdinalIgnoreCase);

            int roleId;
            if (int.TryParse(ddlAssignRole.SelectedValue, out roleId) && roleId > 0)
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var cmdDesc = new SqlCommand("SELECT Description FROM dbo.Roles WHERE RoleID = @rid", conn))
                    {
                        cmdDesc.Parameters.AddWithValue("@rid", roleId);
                        lblAssignRoleDesc.Text = Server.HtmlEncode(Convert.ToString(cmdDesc.ExecuteScalar()) ?? "");
                    }

                    using (var cmd = new SqlCommand(
                        "SELECT PageUrl, AllowAccess, AllowActions FROM dbo.ModuleRoleFunctionalities WHERE RoleID = @rid", conn))
                    {
                        cmd.Parameters.AddWithValue("@rid", roleId);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                roleGrants[Convert.ToString(rdr[0])] = Tuple.Create(Convert.ToBoolean(rdr[1]), Convert.ToBoolean(rdr[2]));
                            }
                        }
                    }
                }
            }
            else
            {
                lblAssignRoleDesc.Text = "";
            }

            var dt = new DataTable();
            dt.Columns.Add("PageName", typeof(string));
            dt.Columns.Add("PageUrl", typeof(string));
            dt.Columns.Add("AllowAccess", typeof(bool));
            dt.Columns.Add("AllowActions", typeof(bool));

            foreach (var f in allFuncs)
            {
                Tuple<bool, bool> grant;
                bool acc = roleGrants.TryGetValue(f.PageUrl, out grant) && grant.Item1;
                bool act = acc && grant != null && grant.Item2;
                dt.Rows.Add(f.PageName, f.PageUrl, acc, act);
            }

            gvRolePreview.DataSource = dt;
            gvRolePreview.DataBind();
            pnlRolePreview.Visible = dt.Rows.Count > 0;
        }

        private void LoadAssignedRolesBadge(string login)
        {
            try
            {
                var names = new List<string>();
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT r.RoleName FROM dbo.UserRoles ur JOIN dbo.Roles r ON r.RoleID = ur.RoleID WHERE ur.LoginID = @login AND ur.IsActive = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read()) names.Add(Convert.ToString(rdr[0]));
                    }
                }
                lblAssignedRolesBadge.Text = names.Count > 0 ? "Assigned: " + string.Join(", ", names) : "No Role Assigned";
            }
            catch { lblAssignedRolesBadge.Text = ""; }
        }

        protected void btnApplyRoleOnly_Click(object sender, EventArgs e)
        {
            ApplySelectedRoleToUser(false);
        }

        private void ShowSwal(string title, string message, string icon)
        {
            string safeTitle = (title ?? "").Replace("'", "\\'");
            string safeMsg = (message ?? "").Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
            string script = $"if(typeof Swal!=='undefined'){{Swal.fire({{title:'{safeTitle}',text:'{safeMsg}',icon:'{icon}'}});}}else{{alert('{safeMsg}');}}";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "permSwal_" + Guid.NewGuid().ToString("N"), script, true);
        }

        protected void btnApproveAndAssignRole_Click(object sender, EventArgs e)
        {
            string enteredPwd = txtApproveAdminPwd.Text ?? "";
            txtApproveAdminPwd.Text = string.Empty;

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                Session["NIC_Number"] as string,
                Session["Login_ID"] as string,
                enteredPwd,
                out pwdError))
            {
                string msg = string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed." : pwdError;
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = Server.HtmlEncode(msg);
                ShowSwal("Verification Failed", msg, "error");
                return;
            }

            ApplySelectedRoleToUser(true);
        }

        private void ApplySelectedRoleToUser(bool activateAccount)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            string selectedLogin = ViewState["SelectedLogin"] as string;
            string selectedNic = ViewState["SelectedNic"] as string;
            string currentLogin = GetLoginForNic(Session["NIC_Number"] as string) ?? "system";

            if (string.IsNullOrWhiteSpace(selectedLogin) || string.IsNullOrWhiteSpace(selectedNic))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "No user selected.";
                return;
            }

            int roleId;
            if (!int.TryParse(ddlAssignRole.SelectedValue, out roleId) || roleId <= 0)
            {
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = "Please select a module and user role first.";
                ShowSwal("Select Role", "Please select a module and user role first.", "warning");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            bool isAdminRole = false;
                            string roleName = "";
                            using (var cmdR = new SqlCommand("SELECT RoleName, ISNULL(IsAdminRole, 0) FROM dbo.Roles WHERE RoleID = @rid", conn, tx))
                            {
                                cmdR.Parameters.AddWithValue("@rid", roleId);
                                using (var rdr = cmdR.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        roleName = Convert.ToString(rdr[0]);
                                        isAdminRole = Convert.ToBoolean(rdr[1]);
                                    }
                                }
                            }

                            if (activateAccount)
                            {
                                using (var cmdAct = new SqlCommand(
                                    "UPDATE dbo.Member_Sign_Up SET U_Status = 'Active' WHERE NIC_Number = @nic", conn, tx))
                                {
                                    cmdAct.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdAct.ExecuteNonQuery();
                                }
                            }

                            if (isAdminRole && !PermissionManager.IsProtectedSuperAdminNic(selectedNic))
                            {
                                using (var cmdUt = new SqlCommand(
                                    "UPDATE dbo.Member_Sign_Up SET User_type = 'Admin' WHERE NIC_Number = @nic", conn, tx))
                                {
                                    cmdUt.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdUt.ExecuteNonQuery();
                                }
                            }

                            using (var cmdUr = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoles WHERE LoginID = @login AND RoleID = @rid)
    INSERT INTO dbo.UserRoles (LoginID, RoleID, IsActive, CreatedBy, CreatedDate) VALUES (@login, @rid, 1, @by, GETDATE())
ELSE
    UPDATE dbo.UserRoles SET IsActive = 1, ModifiedBy = @by, ModifiedDate = GETDATE() WHERE LoginID = @login AND RoleID = @rid", conn, tx))
                            {
                                cmdUr.Parameters.AddWithValue("@login", selectedLogin);
                                cmdUr.Parameters.AddWithValue("@rid", roleId);
                                cmdUr.Parameters.AddWithValue("@by", currentLogin);
                                cmdUr.ExecuteNonQuery();
                            }

                            var funcs = new List<Tuple<string, bool, bool>>();
                            for (int i = 0; i < gvRolePreview.Rows.Count; i++)
                            {
                                var row = gvRolePreview.Rows[i];
                                string rawUrl = Convert.ToString(gvRolePreview.DataKeys[i].Value);
                                var chkAcc = row.FindControl("chkPreviewAccess") as CheckBox;
                                var chkAct = row.FindControl("chkPreviewActions") as CheckBox;
                                bool allowAcc = chkAcc != null && chkAcc.Checked;
                                bool allowAct = allowAcc && chkAct != null && chkAct.Checked;
                                funcs.Add(Tuple.Create(PermissionManager.NormalizeUrl(rawUrl), allowAcc, allowAct));
                            }

                            foreach (var f in funcs)
                            {
                                if (string.IsNullOrEmpty(f.Item1)) continue;
                                using (var cmdUp = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, @url, @a, @b, @by, GETDATE())
ELSE
    UPDATE dbo.UserPagePermissions SET AllowAccess = @a, AllowActions = @b, ModifiedBy = @by, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = @url", conn, tx))
                                {
                                    cmdUp.Parameters.AddWithValue("@nic", selectedNic);
                                    cmdUp.Parameters.AddWithValue("@url", f.Item1);
                                    cmdUp.Parameters.AddWithValue("@a", f.Item2 ? 1 : 0);
                                    cmdUp.Parameters.AddWithValue("@b", (f.Item2 && f.Item3) ? 1 : 0);
                                    cmdUp.Parameters.AddWithValue("@by", currentLogin);
                                    cmdUp.ExecuteNonQuery();
                                }
                            }

                            if (chkModBar != null && chkModBar.Checked)
                            {
                                using (var delLoc = new SqlCommand("DELETE FROM dbo.UserBarLocations WHERE NIC_Number = @nic", conn, tx))
                                {
                                    delLoc.Parameters.AddWithValue("@nic", selectedNic);
                                    delLoc.ExecuteNonQuery();
                                }

                                foreach (ListItem li in cblBarLocations.Items)
                                {
                                    if (!li.Selected) continue;
                                    using (var insLoc = new SqlCommand(
                                        "INSERT INTO dbo.UserBarLocations (NIC_Number, LocationID, StationName, CreatedBy, CreatedDate) VALUES (@nic, @lid, @sname, @by, GETDATE())", conn, tx))
                                    {
                                        insLoc.Parameters.AddWithValue("@nic", selectedNic);
                                        insLoc.Parameters.AddWithValue("@lid", int.Parse(li.Value));
                                        insLoc.Parameters.AddWithValue("@sname", li.Text.Trim());
                                        insLoc.Parameters.AddWithValue("@by", currentLogin);
                                        insLoc.ExecuteNonQuery();
                                    }
                                }
                            }

                            using (var audit = new SqlCommand(
                                "INSERT INTO dbo.PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t, @a, @d, @by)", conn, tx))
                            {
                                audit.Parameters.AddWithValue("@t", selectedLogin);
                                audit.Parameters.AddWithValue("@a", activateAccount ? "ApproveAndAssignRole" : "AssignRole");
                                audit.Parameters.AddWithValue("@d", $"Modules: {string.Join(", ", GetSelectedAssignModules())}, Role: {roleName}");
                                audit.Parameters.AddWithValue("@by", currentLogin);
                                audit.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                SelectUser(selectedLogin);
                lblMessage.CssClass = "text-success font-weight-bold";
                string okMsg = activateAccount
                    ? $"Approved & activated {selectedLogin} with role {ddlAssignRole.SelectedItem.Text}."
                    : $"Applied role {ddlAssignRole.SelectedItem.Text} to {selectedLogin}.";
                lblMessage.Text = Server.HtmlEncode(okMsg);
                ShowSwal(activateAccount ? "Approved & Activated" : "Role Applied", okMsg, "success");
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-danger font-weight-bold";
                lblMessage.Text = "Error assigning role: " + Server.HtmlEncode(ex.Message);
                ShowSwal("Error", "Error assigning role: " + ex.Message, "error");
            }
        }

        private void BindExistingRoles()
        {
            string mod = ddlBuilderModule != null ? ddlBuilderModule.SelectedValue : "";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT r.RoleID, r.RoleName, ISNULL(r.ModuleName, 'General') AS ModuleName
                FROM dbo.Roles r
                WHERE r.IsActive = 1 AND ISNULL(r.ModuleName, '') = @mod
                ORDER BY r.RoleName", conn))
            {
                cmd.Parameters.AddWithValue("@mod", mod ?? "");
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                gvModuleRoles.DataSource = dt;
                gvModuleRoles.DataBind();
            }
        }

        protected void ddlBuilderModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindExistingRoles();
        }

        private void BindBuilderFunctionalities(int? roleId)
        {
            string mod = ddlBuilderModule.SelectedValue;
            var baseFuncs = GetModuleFunctionalities(mod);
            var existing = new Dictionary<string, Tuple<bool, bool>>(StringComparer.OrdinalIgnoreCase);

            if (roleId.HasValue && roleId.Value > 0)
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(
                    "SELECT PageUrl, AllowAccess, AllowActions FROM dbo.ModuleRoleFunctionalities WHERE RoleID = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", roleId.Value);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            existing[Convert.ToString(rdr[0])] = Tuple.Create(Convert.ToBoolean(rdr[1]), Convert.ToBoolean(rdr[2]));
                        }
                    }
                }
            }

            var dt = new DataTable();
            dt.Columns.Add("PageName", typeof(string));
            dt.Columns.Add("PageUrl", typeof(string));
            dt.Columns.Add("AllowAccess", typeof(bool));
            dt.Columns.Add("AllowActions", typeof(bool));

            foreach (var f in baseFuncs)
            {
                Tuple<bool, bool> grant;
                bool acc = existing.TryGetValue(f.PageUrl, out grant) && grant.Item1;
                bool act = acc && grant != null && grant.Item2;
                dt.Rows.Add(f.PageName, f.PageUrl, acc, act);
            }

            gvBuilderFunctionalities.DataSource = dt;
            gvBuilderFunctionalities.DataBind();
        }

        protected void btnNewRoleBuilder_Click(object sender, EventArgs e)
        {
            hfEditingRoleId.Value = "";
            txtRoleName.Text = "";
            txtRoleDescription.Text = "";
            chkRoleIsAdmin.Checked = false;
            lblRoleBuilderHeading.Text = "Create New User Role & Assign Functionalities";
            BindBuilderFunctionalities(null);
            lblMessage.Text = "";
        }

        protected void gvModuleRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int roleId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out roleId) || roleId <= 0) return;

            if (string.Equals(e.CommandName, "EditRole", StringComparison.OrdinalIgnoreCase))
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("SELECT RoleName, ModuleName, Description, ISNULL(IsAdminRole,0) FROM dbo.Roles WHERE RoleID = @rid", conn))
                {
                    cmd.Parameters.AddWithValue("@rid", roleId);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            hfEditingRoleId.Value = roleId.ToString();
                            txtRoleName.Text = Convert.ToString(rdr[0]);
                            string mod = Convert.ToString(rdr[1]);
                            if (ddlBuilderModule.Items.FindByValue(mod) != null) ddlBuilderModule.SelectedValue = mod;
                            txtRoleDescription.Text = Convert.ToString(rdr[2]);
                            chkRoleIsAdmin.Checked = Convert.ToBoolean(rdr[3]);
                            lblRoleBuilderHeading.Text = "Edit Role: " + Server.HtmlEncode(txtRoleName.Text);
                        }
                    }
                }
                BindBuilderFunctionalities(roleId);
            }
            else if (string.Equals(e.CommandName, "DeleteRole", StringComparison.OrdinalIgnoreCase))
            {
                string enteredPwd = hdnRoleDeletePassword.Value ?? "";
                hdnRoleDeletePassword.Value = string.Empty;

                string pwdError;
                if (!PermissionManager.VerifyActiveUserPassword(
                    Session["NIC_Number"] as string,
                    Session["Login_ID"] as string,
                    enteredPwd,
                    out pwdError))
                {
                    string errMsg = string.IsNullOrWhiteSpace(pwdError) ? "Password verification failed. Role deletion cancelled." : pwdError;
                    lblMessage.CssClass = "text-danger font-weight-bold";
                    lblMessage.Text = Server.HtmlEncode(errMsg);
                    ShowSwal("Verification Failed", errMsg, "error");
                    return;
                }

                string deletedRoleName = roleId.ToString();
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var getCmd = new SqlCommand("SELECT RoleName FROM dbo.Roles WHERE RoleID = @rid", conn))
                    {
                        getCmd.Parameters.AddWithValue("@rid", roleId);
                        var res = getCmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value) deletedRoleName = Convert.ToString(res);
                    }
                    using (var cmd = new SqlCommand("UPDATE dbo.Roles SET IsActive = 0 WHERE RoleID = @rid", conn))
                    {
                        cmd.Parameters.AddWithValue("@rid", roleId);
                        cmd.ExecuteNonQuery();
                    }
                }
                PermissionManager.LogUserActivity(deletedRoleName, "RoleDeleted", $"Deleted user role '{deletedRoleName}'", "/Permission_Management.aspx");
                if (hfEditingRoleId.Value == roleId.ToString()) btnNewRoleBuilder_Click(sender, e);
                BindExistingRoles();
                BindAssignRoles();
                lblMessage.CssClass = "text-success font-weight-bold";
                lblMessage.Text = $"Role '{Server.HtmlEncode(deletedRoleName)}' deleted.";
                ShowSwal("Role Deleted", $"Role '{deletedRoleName}' has been deleted.", "success");
            }
        }

        protected void btnSaveRoleBuilder_Click(object sender, EventArgs e)
        {
            string roleName = (txtRoleName.Text ?? "").Trim();
            string mod = ddlBuilderModule.SelectedValue;
            string desc = (txtRoleDescription.Text ?? "").Trim();
            bool isAdmin = chkRoleIsAdmin.Checked;

            if (string.IsNullOrWhiteSpace(roleName))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Please enter a Role Name.";
                return;
            }

            int roleId = 0;
            int.TryParse(hfEditingRoleId.Value, out roleId);

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (roleId == 0)
                        {
                            using (var findExisting = new SqlCommand("SELECT TOP 1 RoleID FROM dbo.Roles WHERE LOWER(LTRIM(RTRIM(RoleName))) = LOWER(@name)", conn, tx))
                            {
                                findExisting.Parameters.AddWithValue("@name", roleName);
                                var existingId = findExisting.ExecuteScalar();
                                if (existingId != null && existingId != DBNull.Value)
                                    roleId = Convert.ToInt32(existingId);
                            }
                        }

                        if (roleId > 0)
                        {
                            using (var upd = new SqlCommand(
                                "UPDATE dbo.Roles SET RoleName = @name, ModuleName = @mod, Description = @desc, IsAdminRole = @adm, IsActive = 1 WHERE RoleID = @rid", conn, tx))
                            {
                                upd.Parameters.AddWithValue("@name", roleName);
                                upd.Parameters.AddWithValue("@mod", mod);
                                upd.Parameters.AddWithValue("@desc", desc);
                                upd.Parameters.AddWithValue("@adm", isAdmin);
                                upd.Parameters.AddWithValue("@rid", roleId);
                                upd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var ins = new SqlCommand(
                                "INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate) OUTPUT INSERTED.RoleID VALUES (@name, @mod, @desc, @adm, 1, GETDATE())", conn, tx))
                            {
                                ins.Parameters.AddWithValue("@name", roleName);
                                ins.Parameters.AddWithValue("@mod", mod);
                                ins.Parameters.AddWithValue("@desc", desc);
                                ins.Parameters.AddWithValue("@adm", isAdmin);
                                roleId = Convert.ToInt32(ins.ExecuteScalar());
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "Error saving role: " + Server.HtmlEncode(ex.Message);
                        return;
                    }
                }
            }

            hfEditingRoleId.Value = "";
            txtRoleName.Text = "";
            txtRoleDescription.Text = "";
            chkRoleIsAdmin.Checked = false;
            lblRoleBuilderHeading.Text = "Create / Edit User Role";
            BindExistingRoles();
            BindAssignRoles();
            lblMessage.CssClass = "text-success font-weight-bold";
            lblMessage.Text = $"Role '{Server.HtmlEncode(roleName)}' saved successfully.";
        }

        private void LoadDepartmentWisePermissions(string login)
        {
            RegisterAllPagesFromFileSystem();

            var dtPages = new DataTable();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT PageName, PageUrl, ModuleName FROM ApplicationPages WHERE IsActive = 1", conn))
            {
                var da = new SqlDataAdapter(cmd);
                da.Fill(dtPages);
            }

            // Distinct normalized application pages
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var pageList = new List<PageItem>();

            foreach (DataRow r in dtPages.Rows)
            {
                try
                {
                    var raw = Convert.ToString(r["PageUrl"]);
                    if (string.IsNullOrEmpty(raw)) continue;

                    var norm = AccessControlService.NormalizeUrl(raw);
                    if (string.IsNullOrEmpty(norm)) continue;
                    var fname = Path.GetFileName(norm.Split('?')[0]);
                    if (string.IsNullOrEmpty(fname)) continue;

                    // Skip bar management pages here as they are added with explicit bar systems below
                    if (fname.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase)) continue;

                    if (!seen.Add(norm)) continue;

                    string dept = Convert.ToString(r["ModuleName"]);
                    if (string.IsNullOrWhiteSpace(dept) || dept == "General" || dept == "Uncategorized") dept = "General & Others";
                    if (PageDepartmentMap.TryGetValue(fname, out var d) && dept == "General & Others")
                    {
                        dept = d;
                    }
                    else if (dept == "General & Others" &&
                        (fname.StartsWith("Uniform_", StringComparison.OrdinalIgnoreCase) ||
                         fname.StartsWith("Uniform", StringComparison.OrdinalIgnoreCase)))
                    {
                        dept = "Logistics Department";
                    }

                    string dbPageName = Convert.ToString(r["PageName"]);
                    string displayName = !string.IsNullOrWhiteSpace(dbPageName)
                        ? dbPageName
                        : (fname.StartsWith("IT_Equipment_", StringComparison.OrdinalIgnoreCase)
                            ? "IT Equipment Management / " + Path.GetFileNameWithoutExtension(fname).Substring("IT_Equipment_".Length).Replace('_', ' ')
                            : Path.GetFileNameWithoutExtension(fname));

                    pageList.Add(new PageItem
                    {
                        PageName = displayName,
                        PageUrl = norm,
                        DepartmentName = dept
                    });
                }
                catch { }
            }

            // Explicitly ensure Wardroom Bar items for both Officers' Bar and Senior Sailors' Bar
            var barPages = new[]
            {
                new { File = "Bar_POS_Sales.aspx", Name = "Daily POS Sales Entry" },
                new { File = "Bar_Item_Management.aspx", Name = "Product & Stock Management" },
                new { File = "Bar_Purchase_Management.aspx", Name = "Purchases & Invoices" },
                new { File = "Bar_Settlement_Recovery.aspx", Name = "Monthly Bills & Salary Recovery" },
                new { File = "Bar_Reports.aspx", Name = "Accounting & Financial Reports" }
            };

            foreach (var bp in barPages)
            {
                // Officers' Bar
                pageList.Add(new PageItem
                {
                    PageName = bp.Name + " (Officers)",
                    PageUrl = "/" + bp.File + "?bar=Officers",
                    DepartmentName = "Officers' Bar"
                });

                // Senior Sailors' Bar
                pageList.Add(new PageItem
                {
                    PageName = bp.Name + " (Senior Sailors)",
                    PageUrl = "/" + bp.File + "?bar=SeniorSailors",
                    DepartmentName = "Senior Sailors' Bar"
                });
            }

            // Cache page list in ViewState/Session
            Session["DepartmentPagesList"] = pageList;

            // Group by department
            var depts = pageList
                .GroupBy(p => p.DepartmentName)
                .OrderBy(g => GetDepartmentSortOrder(g.Key))
                .Select(g => new
                {
                    DepartmentName = g.Key,
                    PageCount = g.Count()
                })
                .ToList();

            rptDepartments.DataSource = depts;
            rptDepartments.DataBind();

            pnlPermissionsGrid.Visible = true;
        }

        private int GetDepartmentSortOrder(string dept)
        {
            switch (dept)
            {
                case "Core & Dashboard": return 1;
                case "Personnel & Administration": return 2;
                case "Operation Department": return 3;
                case "Training Department": return 4;
                case "Electrical Department": return 5;
                case "Civil Engineering Department": return 6;
                case "Provost Department": return 7;
                case "Logistics Department": return 8;
                case "IT Technology Department": return 9;
                case "Officers' Bar": return 10;
                case "Senior Sailors' Bar": return 11;
                case "Bill Management System": return 12;
                case "Kit Management System": return 13;
                default: return 99;
            }
        }

        protected void rptDepartments_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var gv = e.Item.FindControl("gvDeptPages") as GridView;
                if (gv != null)
                {
                    string deptName = DataBinder.Eval(e.Item.DataItem, "DepartmentName") as string;
                    var pageList = Session["DepartmentPagesList"] as List<PageItem>;
                    if (pageList != null)
                    {
                        var deptPages = pageList.Where(p => p.DepartmentName == deptName).OrderBy(p => p.PageName).ToList();
                        gv.DataSource = deptPages;
                        gv.DataBind();
                    }
                }
            }
        }

        protected void gvDeptPages_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            var item = e.Row.DataItem as PageItem;
            if (item == null) return;

            var chkAllow = e.Row.FindControl("chkAllowAccess") as CheckBox;
            var chkActions = e.Row.FindControl("chkAllowActions") as CheckBox;
            if (chkAllow == null || chkActions == null) return;

            var nic = ViewState["SelectedNic"] as string;
            if (string.IsNullOrEmpty(nic))
            {
                nic = GetNicForLogin(ViewState["SelectedLogin"] as string);
            }

            var baseline = AccessControlService.BaselineFor(item.PageUrl);
            bool allowAccess = baseline.Access, allowActions = baseline.Actions;
            using (var conn = new SqlConnection(connStr))
            {
                bool isBar = item.PageUrl.IndexOf("?bar=", StringComparison.OrdinalIgnoreCase) >= 0;
                string query = isBar
                    ? "SELECT TOP 1 AllowAccess, AllowActions FROM UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url ORDER BY ISNULL(ModifiedDate,CreatedDate) DESC"
                    : "SELECT TOP 1 AllowAccess, AllowActions FROM UserPagePermissions WHERE NIC_Number = @nic AND (PageUrl = @url OR PageUrl LIKE '%' + @fname) ORDER BY ISNULL(ModifiedDate,CreatedDate) DESC";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@url", item.PageUrl);
                    cmd.Parameters.AddWithValue("@fname", Path.GetFileName(item.PageUrl));
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            allowAccess = Convert.ToBoolean(rdr[0]);
                            allowActions = allowAccess && Convert.ToBoolean(rdr[1]);
                        }
                    }
                }
            }

            chkAllow.Checked = allowAccess;
            chkActions.Checked = allowActions;

            bool selfService = item.PageUrl.Equals("/Uniform_Handover.aspx", StringComparison.OrdinalIgnoreCase) ||
                item.PageUrl.Equals("/Uniform_Return.aspx", StringComparison.OrdinalIgnoreCase);
            if (selfService)
            {
                chkAllow.Checked = true;
                chkActions.Checked = true;
                chkAllow.Enabled = false;
                chkActions.Enabled = false;
            }

            var state = e.Row.FindControl("lblGrantState") as Label;
            if (state != null)
            {
                state.Text = selfService ? "Authenticated self service" : allowActions ? "Full access" : allowAccess ? "Read only" : "No access";
                state.CssClass = selfService || allowActions ? "badge bg-success" : allowAccess ? "badge bg-info text-dark" : "badge bg-secondary";
            }
            if (allowActions) e.Row.CssClass += " table-success";
            else if (allowAccess) e.Row.CssClass += " table-info";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            var currentNic = Session["NIC_Number"] as string;
            var currentLogin = GetLoginForNic(currentNic);
            if (string.IsNullOrEmpty(currentLogin)) { Response.Redirect("~/AccessDenied.aspx"); return; }

            var selectedLogin = ViewState["SelectedLogin"] as string;
            var selectedNic = ViewState["SelectedNic"] as string;
            if (string.IsNullOrEmpty(selectedLogin) || string.IsNullOrEmpty(selectedNic))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "No user selected.";
                return;
            }
            if (string.Equals(currentNic, selectedNic, StringComparison.OrdinalIgnoreCase))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "You cannot change your own page permissions.";
                return;
            }
            if (PermissionManager.IsProtectedSuperAdminNic(selectedNic))
            {
                lblMessage.CssClass = "text-danger";
                lblMessage.Text = "Protected super administrator permissions cannot be downgraded here.";
                return;
            }

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                var tx = conn.BeginTransaction();
                cmd.Transaction = tx;
                try
                {
                    // Iterate through all departments and their child GridViews
                    foreach (RepeaterItem item in rptDepartments.Items)
                    {
                        var gv = item.FindControl("gvDeptPages") as GridView;
                        if (gv == null) continue;

                        for (int i = 0; i < gv.Rows.Count; i++)
                        {
                            var row = gv.Rows[i];
                            var pageUrl = gv.DataKeys[i].Value.ToString();
                            pageUrl = PermissionManager.NormalizeUrl(pageUrl);
                            if (string.Equals(pageUrl, "/Uniform_Handover.aspx", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(pageUrl, "/Uniform_Return.aspx", StringComparison.OrdinalIgnoreCase))
                                continue;

                            var chkAllow = row.FindControl("chkAllowAccess") as CheckBox;
                            var chkActions = row.FindControl("chkAllowActions") as CheckBox;

                            bool allowAccess = chkAllow != null && chkAllow.Checked;
                            bool allowActions = chkActions != null && chkActions.Checked;
                            if (allowActions && !allowAccess)
                                throw new InvalidOperationException("Allow Actions requires Allow Access for " + pageUrl);

                            cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM UserPagePermissions WHERE NIC_Number = @nic AND PageUrl = @url)
    INSERT INTO UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
    VALUES (@nic, @url, @a, @b, @by, GETDATE())
ELSE
    UPDATE UserPagePermissions SET AllowAccess = @a, AllowActions = @b, ModifiedBy = @by, ModifiedDate = GETDATE()
    WHERE NIC_Number = @nic AND PageUrl = @url";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@nic", selectedNic);
                            cmd.Parameters.AddWithValue("@url", pageUrl);
                            cmd.Parameters.AddWithValue("@a", allowAccess ? 1 : 0);
                            cmd.Parameters.AddWithValue("@b", allowActions ? 1 : 0);
                            cmd.Parameters.AddWithValue("@by", currentLogin);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Audit log
                    cmd.CommandText = "INSERT INTO PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t, @a, @d, @by)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@t", selectedLogin);
                    cmd.Parameters.AddWithValue("@a", "DepartmentWiseBulkUpdate");
                    cmd.Parameters.AddWithValue("@d", "Updated via Department-Wise Permission Management UI");
                    cmd.Parameters.AddWithValue("@by", currentLogin);
                    cmd.ExecuteNonQuery();

                    tx.Commit();
                    lblMessage.CssClass = "text-success fs-5";
                    lblMessage.Text = "✓ Permissions successfully saved against user " + Server.HtmlEncode(selectedLogin);

                    // Rebind to show updated states and row highlighting
                    LoadDepartmentWisePermissions(selectedLogin);
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = "Error saving permissions: " + ex.Message;
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlSelectedUser.Visible = false;
            pnlPermissionsGrid.Visible = false;
            lblMessage.Text = "";
        }

        private string GetLoginForNic(string nic)
        {
            if (string.IsNullOrEmpty(nic)) return null;
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 Login_ID FROM Member_Sign_Up WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                var r = cmd.ExecuteScalar();
                if (r != null) return r.ToString();
            }
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT TOP 1 Login_ID FROM Admin_Table WHERE NIC_Number = @nic", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                var r = cmd.ExecuteScalar();
                if (r != null) return r.ToString();
            }
            return null;
        }

        private string GetNicForLogin(string login)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT NIC_Number FROM Member_Sign_Up WHERE Login_ID = @login", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                var r = cmd.ExecuteScalar();
                return r != null ? r.ToString() : null;
            }
        }

        private void BindClassificationPages()
        {
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand("SELECT PageUrl, PageName FROM ApplicationPages WHERE IsActive=1 ORDER BY PageName", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    ddlClassifyPage.Items.Clear();
                    while (reader.Read())
                        ddlClassifyPage.Items.Add(new ListItem(Convert.ToString(reader["PageName"]), Convert.ToString(reader["PageUrl"])));
                }
            }
        }

        protected void btnClassify_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.IsAdministratorForCurrentUser() ||
                !AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            string pageUrl = ddlClassifyPage.SelectedValue;
            string department = txtClassifyDepartment.Text.Trim();
            if (string.IsNullOrWhiteSpace(pageUrl) || department.Length < 3 || department.Length > 200)
            { lblMessage.Text = "Select an interface and enter a department name."; return; }
            try
            {
                using (var connection = new SqlConnection(connStr))
                using (var command = new SqlCommand("UPDATE ApplicationPages SET ModuleName=@module WHERE PageUrl=@url AND IsActive=1", connection))
                {
                    command.Parameters.Add("@module", SqlDbType.NVarChar, 200).Value = department;
                    command.Parameters.Add("@url", SqlDbType.NVarChar, 300).Value = pageUrl;
                    connection.Open();
                    lblMessage.Text = command.ExecuteNonQuery() == 1 ? "Department updated." : "Interface not found.";
                }
                string selectedLogin = ViewState["SelectedLogin"] as string;
                if (!string.IsNullOrEmpty(selectedLogin)) LoadDepartmentWisePermissions(selectedLogin);
            }
            catch (Exception error)
            {
                System.Diagnostics.Trace.TraceError("Interface classification failed: " + error);
                lblMessage.Text = "Department could not be updated.";
            }
        }

        private void RegisterAllPagesFromFileSystem()
        {
            try
            {
                string root = Server.MapPath("~");
                var files = Directory.GetFiles(root, "*.aspx", SearchOption.TopDirectoryOnly);
                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    foreach (var f in files)
                    {
                        var rel = f.Substring(root.Length).Replace("\\", "/").TrimStart('/');
                        if (rel.StartsWith("App_Code", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.StartsWith("bin", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.StartsWith("obj", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.StartsWith("Publish", StringComparison.OrdinalIgnoreCase)) continue;
                        if (rel.EndsWith(".master", StringComparison.OrdinalIgnoreCase)) continue;

                        string fname = Path.GetFileName(rel);
                        if (fname.Equals("WebForm1.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("UserLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("AdminLogin.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("UserSignup.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("AccessDenied.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.Equals("HRMSDocument.aspx", StringComparison.OrdinalIgnoreCase) ||
                            fname.IndexOf("test", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        string url = "/" + fname;
                        string name = Path.GetFileNameWithoutExtension(fname);

                        if (fname.StartsWith("Bar_", StringComparison.OrdinalIgnoreCase))
                        {
                            cmd.CommandText = @"
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS (SELECT 1 FROM ApplicationPages WITH (UPDLOCK,HOLDLOCK) WHERE PageUrl = @url1) 
    INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName, IsActive) VALUES (@pname, @url1, 'Bar Management System', 1);
COMMIT;";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@url1", "/" + fname + "?bar=Officers");
                            cmd.Parameters.AddWithValue("@pname", name);
                            try { cmd.ExecuteNonQuery(); } catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
                            continue;
                        }

                        cmd.CommandText = "SET XACT_ABORT ON; BEGIN TRAN; IF NOT EXISTS (SELECT 1 FROM ApplicationPages WITH (UPDLOCK,HOLDLOCK) WHERE PageUrl = @url) INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName) VALUES (@pname, @url, @module); ELSE IF @module <> 'General' UPDATE ApplicationPages SET ModuleName = @module WHERE PageUrl = @url AND ISNULL(ModuleName, 'General') IN ('General', 'Uncategorized', ''); COMMIT;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@url", url);
                        cmd.Parameters.AddWithValue("@pname", name);
                        string module = PageDepartmentMap.ContainsKey(fname) ? PageDepartmentMap[fname] : "General";
                        cmd.Parameters.AddWithValue("@module", module);
                        try { cmd.ExecuteNonQuery(); } catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
                    }
                    // Report historical entries whose physical page has been removed or renamed.
                    // Keep the rows and grants for administrator review.
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT PageUrl FROM ApplicationPages WHERE IsActive=1";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string registered = Convert.ToString(reader[0]);
                            string filename = Path.GetFileName((registered ?? "").Split('?')[0]);
                            if (filename.Length > 0 && !File.Exists(Path.Combine(root, filename)))
                                System.Diagnostics.Trace.TraceWarning("Registered interface missing from application root: " + registered);
                        }
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
        }

        [Serializable]
        public class PageItem
        {
            public string PageName { get; set; }
            public string PageUrl { get; set; }
            public string DepartmentName { get; set; }
        }
    }
}
