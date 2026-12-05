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
            // Personnel & Administration
            { "SLCG_PersonalRegister.aspx", "Personnel & Administration" },
            { "SLCG_Registration.aspx", "Personnel & Administration" },
            { "SLCGService.aspx", "Personnel & Administration" },
            { "Service.aspx", "Personnel & Administration" },
            { "AuthorizedRecords.aspx", "Personnel & Administration" },
            { "DirectorApproval.aspx", "Personnel & Administration" },
            { "PersonnelDetails.aspx", "Personnel & Administration" },
            { "IdentityCardForm.aspx", "Personnel & Administration" },
            { "IdentityCardPrint.aspx", "Personnel & Administration" },
            { "IdentityCardReport.aspx", "Personnel & Administration" },
            { "IDCard_Printing.aspx", "Personnel & Administration" },
            { "IDCard_Media_Upload.aspx", "Media Unit" },
            { "Admin_Meeting.aspx", "Personnel & Administration" },
            { "CG_Generals.aspx", "Personnel & Administration" },
            { "DG_Memorandum.aspx", "Personnel & Administration" },
            { "Book_References.aspx", "Personnel & Administration" },
            { "PersonalProfile.aspx", "Personnel & Administration" },
            { "UserProfile.aspx", "Personnel & Administration" },
            { "Profile.aspx", "Personnel & Administration" },

            // Operation Department
            { "Add_Diployment.aspx", "Operation Department" },
            { "Drone_operation.aspx", "Operation Department" },
            { "Operations_Patrol.aspx", "Operation Department" },
            { "Operations_Dashboard.aspx", "Operation Department" },
            { "Operations_Assets.aspx", "Operation Department" },
            { "Fishing_vessels_in_Custody.aspx", "Operation Department" },
            { "Leisure_Boats_yacht_Movement.aspx", "Operation Department" },
            { "Long_Distance_Vehicle_Movement.aspx", "Operation Department" },
            { "Suspicious_Arrested_Boat.aspx", "Operation Department" },
            { "Vessels_On_Distress_SAR.aspx", "Operation Department" },
            { "Wether Forecast.aspx", "Operation Department" },
            { "Whale_Watching_Kalpitiya .aspx", "Operation Department" },
            { "Whale_Watching_Kalpitiya.aspx", "Operation Department" },
            { "Whale_Watching_Mirissa.aspx", "Operation Department" },
            { "Whale_Watching_monitoring.aspx", "Operation Department" },
            { "Ship_Craft.aspx", "Operation Department" },
            { "SLCG_Ships_Craft.aspx", "Operation Department" },

            // Internal Audit Unit
            { "IA_Dashboard.aspx", "Internal Audit Unit" },
            { "IA_DocumentList.aspx", "Internal Audit Unit" },
            { "IA_DocumentUpload.aspx", "Internal Audit Unit" },
            { "IA_AuditPlans.aspx", "Internal Audit Unit" },
            { "IA_Circulars.aspx", "Internal Audit Unit" },
            { "IA_AuditTasks.aspx", "Internal Audit Unit" },
            { "IA_Report_SLCG_Pub.aspx", "Internal Audit Unit" },
            { "IA_Queries_MOD_Pub.aspx", "Internal Audit Unit" },
            { "IA_SpecialAudit.aspx", "Internal Audit Unit" },
            { "IA_Meeting_SLCG.aspx", "Internal Audit Unit" },
            { "IA_Meeting_MOD.aspx", "Internal Audit Unit" },
            { "IA_Findings.aspx", "Internal Audit Unit" },
            { "IA_Report_SLCG_Res.aspx", "Internal Audit Unit" },
            { "IA_Queries_MOD_Res.aspx", "Internal Audit Unit" },
            { "IA_SpecialAuditReports.aspx", "Internal Audit Unit" },
            { "IA_ParliamentReports.aspx", "Internal Audit Unit" },
            { "IA_QuarterlyReturns.aspx", "Internal Audit Unit" },
            { "IA_ImportedLetters.aspx", "Internal Audit Unit" },
            { "IA_SpecialFundsReports.aspx", "Internal Audit Unit" },
            { "IA_OtherLetters.aspx", "Internal Audit Unit" },

            // Training Department
            { "CourseEnrollment.aspx", "Training Department" },
            { "CourseEnrollmentReport.aspx", "Training Department" },
            { "ConferenceEnrollment.aspx", "Training Department" },
            { "ConferenceEnrollmentReport.aspx", "Training Department" },
            { "OnGoing_Training.aspx", "Training Department" },
            { "WorkshopManagement.aspx", "Training Department" },
            { "CourseManagement.aspx", "Training Department" },

            // Electrical Department (Electricity & Telecommunication)
            { "ELECTRICITY_ACCOUNTS.aspx", "Electrical Department" },
            { "Master_Bill_Cerculation.aspx", "Electrical Department" },
            { "AddElectricity_Conformation.aspx", "Electrical Department" },
            { "Electricity_View.aspx", "Electrical Department" },
            { "Telecommunication_Accounts.aspx", "Electrical Department" },
            { "Master_Telecommunication_Bill_Circulation.aspx", "Electrical Department" },
            { "AddTelecommunication_Confirmation.aspx", "Electrical Department" },
            { "Telecommunication_Bill_History.aspx", "Electrical Department" },
            { "Telecommunication_View.aspx", "Electrical Department" },

            // Civil Engineering Department (Water Bill)
            { "Water_Accounts.aspx", "Civil Engineering Department" },
            { "Master_Water_Bill_Circulation.aspx", "Civil Engineering Department" },
            { "AddWater_Confirmation.aspx", "Civil Engineering Department" },
            { "Water_Bill_History.aspx", "Civil Engineering Department" },
            { "Water_View.aspx", "Civil Engineering Department" },

            // Provost Department
            { "GateInOutPersonal.aspx", "Provost Department" },
            { "CGP_InOUT_Report.aspx", "Provost Department" },
            { "LastRecord.aspx", "Provost Department" },
            { "Court_Details.aspx", "Provost Department" },

            // Logistics Department (Uniform Management)
            { "CreateUniformRequest.aspx", "Logistics Department" },
            { "MyUniformRequests.aspx", "Logistics Department" },
            { "ViewUniformRequest.aspx", "Logistics Department" },
            { "UniformHistory.aspx", "Logistics Department" },
            { "UniformReports.aspx", "Logistics Department" },
            { "ManageUniformMappings.aspx", "Logistics Department" },
            { "Uniform_Authorization.aspx", "Logistics Department" },
            { "Uniform_Issue.aspx", "Logistics Department" },
            { "Uniform_Authorization_Personnel.aspx", "Logistics Department" },
            { "Uniform_Stock_Entry.aspx", "Logistics Department" },
            { "Uniform_Stock_View.aspx", "Logistics Department" },
            { "UniformSizes.aspx", "Logistics Department" },
            { "Uniform_Handover.aspx", "Logistics Department" },
            { "Uniform_Return.aspx", "Logistics Department" },
            { "Uniform_Handover_Approval.aspx", "Logistics Department" },
            { "Uniform_Handover_Inspection.aspx", "Logistics Department" },
            { "Uniform_Reusable_Stock.aspx", "Logistics Department" },
            { "Uniform_Destroyed_Items.aspx", "Logistics Department" },
            { "Uniform_Issue_History.aspx", "Logistics Department" },
            { "Uniform_Handover_Report.aspx", "Logistics Department" },
            { "DivisionalOfficerApproval.aspx", "Logistics Department" },
            { "KITOICApproval.aspx", "Logistics Department" },
            { "IssueConfirmation.aspx", "Logistics Department" },

            // IT Technology Department
            { "Member_Management.aspx", "IT Technology Department" },
            { "Permission_Management.aspx", "IT Technology Department" },
            { "IT_Equipment_Dashboard.aspx", "IT Technology Department" },
            { "IT_Equipment_Register.aspx", "IT Technology Department" },
            { "IT_Equipment_Movement.aspx", "IT Technology Department" },
            { "IT_Equipment_Repair.aspx", "IT Technology Department" },
            { "IT_Equipment_Reports.aspx", "IT Technology Department" },
            { "IT_Equipment_Import.aspx", "IT Technology Department" },
            { "IT_Equipment_Import_History.aspx", "IT Technology Department" },

            // Core / Dashboard System
            { "Home.aspx", "Core & Dashboard" },
            { "Inbox.aspx", "Core & Dashboard" },

            // Officers' Bar Management
            { "Bar_POS_Sales.aspx?bar=Officers", "Officers' Bar" },
            { "Bar_Item_Management.aspx?bar=Officers", "Officers' Bar" },
            { "Bar_Purchase_Management.aspx?bar=Officers", "Officers' Bar" },
            { "Bar_Settlement_Recovery.aspx?bar=Officers", "Officers' Bar" },
            { "Bar_Reports.aspx?bar=Officers", "Officers' Bar" },
            { "Officer_Bar_Stock_Authorization.aspx", "Officers' Bar" },

            // Senior Sailors' Bar Management
            { "Bar_POS_Sales.aspx?bar=SeniorSailors", "Senior Sailors' Bar" },
            { "Bar_Item_Management.aspx?bar=SeniorSailors", "Senior Sailors' Bar" },
            { "Bar_Purchase_Management.aspx?bar=SeniorSailors", "Senior Sailors' Bar" },
            { "Bar_Settlement_Recovery.aspx?bar=SeniorSailors", "Senior Sailors' Bar" },
            { "Bar_Reports.aspx?bar=SeniorSailors", "Senior Sailors' Bar" },
            { "Senior_Sailors_Bar_Stock_Authorization.aspx", "Senior Sailors' Bar" }
        };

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
                RegisterAllPagesFromFileSystem();
                BindClassificationPages();
                pnlSelectedUser.Visible = false;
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
            string sql = "SELECT NIC_Number, Name_with_Initials, Login_ID, email, U_Status, User_type FROM Member_Sign_Up WHERE Login_ID = @login";
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        string status = Convert.ToString(rdr["U_Status"]);
                        string badgeClass = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? "bg-success" : "bg-danger";

                        lblSelectedInfo.Text = $"<b>Name:</b> {Server.HtmlEncode(Convert.ToString(rdr["Name_with_Initials"]))} &nbsp;|&nbsp; " +
                                              $"<b>NIC:</b> {Server.HtmlEncode(Convert.ToString(rdr["NIC_Number"]))} &nbsp;|&nbsp; " +
                                              $"<b>Login ID:</b> {Server.HtmlEncode(login)} &nbsp;|&nbsp; " +
                                              $"<b>Status:</b> <span class='badge {badgeClass}'>{Server.HtmlEncode(status)}</span>";
                        pnlSelectedUser.Visible = true;
                        ViewState["SelectedLogin"] = login;
                        ViewState["SelectedNic"] = Convert.ToString(rdr["NIC_Number"]);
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
    INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName, IsActive) VALUES (@pname + ' (Officers)', @url1, 'Officers'' Bar', 1);
IF NOT EXISTS (SELECT 1 FROM ApplicationPages WITH (UPDLOCK,HOLDLOCK) WHERE PageUrl = @url2) 
    INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName, IsActive) VALUES (@pname + ' (Senior Sailors)', @url2, 'Senior Sailors'' Bar', 1);
COMMIT;";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@url1", "/" + fname + "?bar=Officers");
                            cmd.Parameters.AddWithValue("@url2", "/" + fname + "?bar=SeniorSailors");
                            cmd.Parameters.AddWithValue("@pname", name);
                            try { cmd.ExecuteNonQuery(); } catch (Exception ex) { System.Diagnostics.Trace.TraceError("Page registration: " + ex); }
                            continue;
                        }

                        cmd.CommandText = "SET XACT_ABORT ON; BEGIN TRAN; IF NOT EXISTS (SELECT 1 FROM ApplicationPages WITH (UPDLOCK,HOLDLOCK) WHERE PageUrl = @url) INSERT INTO ApplicationPages (PageName, PageUrl, ModuleName) VALUES (@pname, @url, @module); COMMIT;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@url", url);
                        cmd.Parameters.AddWithValue("@pname", name);
                        string module = fname.Equals("Officer_Bar_Stock_Authorization.aspx", StringComparison.OrdinalIgnoreCase)
                            ? "Officers' Bar" : fname.Equals("Senior_Sailors_Bar_Stock_Authorization.aspx", StringComparison.OrdinalIgnoreCase)
                            ? "Senior Sailors' Bar" : PageDepartmentMap.ContainsKey(fname) ? PageDepartmentMap[fname] :
                            fname.StartsWith("Uniform", StringComparison.OrdinalIgnoreCase) ? "Logistics Department" : "General & Others";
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
