using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Kit_Register : Page
    {
        [Serializable]
        private class EntitlementDraft
        {
            public string PersonnelCategory { get; set; }
            public string RankOrNote { get; set; }
            public decimal InitialQty { get; set; }
            public decimal PeriodicQty { get; set; }
            public int? PeriodicYears { get; set; }
            public bool IsOnCondemnation { get; set; }
        }

        private sealed class MasterListSpec
        {
            public string Key { get; set; }
            public string Title { get; set; }
            public string TableName { get; set; }
            public string IdCol { get; set; }
            public string CodeCol { get; set; }
            public string CodeLabel { get; set; }
            public bool CodeRequired { get; set; }
            public string NameCol { get; set; }
            public string NameLabel { get; set; }
            public string ExtraCol { get; set; }
            public string ExtraLabel { get; set; }
            public bool HasSortOrder { get; set; }
            public string UsageSql { get; set; }
            public string CascadeSql { get; set; }
        }

        private static readonly Dictionary<string, MasterListSpec> MasterSpecs = new Dictionary<string, MasterListSpec>(StringComparer.OrdinalIgnoreCase)
        {
            {
                "CATEGORIES", new MasterListSpec
                {
                    Key = "CATEGORIES",
                    Title = "Kit Categories",
                    TableName = "dbo.Kit_Categories",
                    IdCol = "CategoryID",
                    CodeCol = "CategoryCode",
                    CodeLabel = "Category Code",
                    CodeRequired = false,
                    NameCol = "CategoryName",
                    NameLabel = "Category Name",
                    ExtraCol = "Description",
                    ExtraLabel = "Description",
                    HasSortOrder = false,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Items WHERE CategoryID = @id;",
                    CascadeSql = null
                }
            },
            {
                "SOURCES", new MasterListSpec
                {
                    Key = "SOURCES",
                    Title = "Issued / Supplied By",
                    TableName = "dbo.Kit_Sources",
                    IdCol = "SourceID",
                    CodeCol = "SourceCode",
                    CodeLabel = "Source Code (e.g. SLCG, SLN)",
                    CodeRequired = true,
                    NameCol = "SourceName",
                    NameLabel = "Display Label (Operator View)",
                    ExtraCol = null,
                    HasSortOrder = true,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Items k INNER JOIN dbo.Kit_Sources s ON s.SourceCode = k.SourceType WHERE s.SourceID = @id;",
                    CascadeSql = "UPDATE dbo.Kit_Items SET SourceType = @newCode WHERE SourceType = @oldCode;"
                }
            },
            {
                "UNITS", new MasterListSpec
                {
                    Key = "UNITS",
                    Title = "Counting Units",
                    TableName = "dbo.Kit_Units",
                    IdCol = "UnitID",
                    CodeCol = "UnitCode",
                    CodeLabel = "Unit Code (e.g. Nos, Pair)",
                    CodeRequired = true,
                    NameCol = "UnitName",
                    NameLabel = "Display Label (Operator View)",
                    ExtraCol = null,
                    HasSortOrder = true,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Items k INNER JOIN dbo.Kit_Units u ON u.UnitCode = k.UnitOfMeasure WHERE u.UnitID = @id;",
                    CascadeSql = "UPDATE dbo.Kit_Items SET UnitOfMeasure = @newCode WHERE UnitOfMeasure = @oldCode;"
                }
            },
            {
                "REPLACEMENT", new MasterListSpec
                {
                    Key = "REPLACEMENT",
                    Title = "Replacement Rules",
                    TableName = "dbo.Kit_Replacement_Rules",
                    IdCol = "RuleID",
                    CodeCol = "RuleCode",
                    CodeLabel = "Rule Code (e.g. Periodic)",
                    CodeRequired = true,
                    NameCol = "RuleName",
                    NameLabel = "Display Label (Operator View)",
                    ExtraCol = null,
                    HasSortOrder = true,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Items k INNER JOIN dbo.Kit_Replacement_Rules r ON r.RuleCode = k.DefaultReplacementMode WHERE r.RuleID = @id;",
                    CascadeSql = "UPDATE dbo.Kit_Items SET DefaultReplacementMode = @newCode WHERE DefaultReplacementMode = @oldCode;"
                }
            },
            {
                "SIZES", new MasterListSpec
                {
                    Key = "SIZES",
                    Title = "Size Types",
                    TableName = "dbo.Kit_Size_Groups",
                    IdCol = "SizeGroupID",
                    CodeCol = null,
                    NameCol = "GroupName",
                    NameLabel = "Size Type Name",
                    ExtraCol = "AvailableSizes",
                    ExtraLabel = "Available Sizes (comma-separated, e.g. S, M, L, XL)",
                    HasSortOrder = false,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Items WHERE SizeGroupID = @id;",
                    CascadeSql = null
                }
            },
            {
                "PERSONNEL", new MasterListSpec
                {
                    Key = "PERSONNEL",
                    Title = "Staff / Personnel Groups",
                    TableName = "dbo.Kit_Personnel_Groups",
                    IdCol = "PersonnelGroupID",
                    CodeCol = "GroupKey",
                    CodeLabel = "Group Key",
                    CodeRequired = true,
                    NameCol = "GroupName",
                    NameLabel = "Display Label (with Annex)",
                    ExtraCol = null,
                    HasSortOrder = true,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Item_Entitlements e INNER JOIN dbo.Kit_Personnel_Groups p ON p.GroupKey = e.PersonnelCategory WHERE p.PersonnelGroupID = @id;",
                    CascadeSql = "UPDATE dbo.Kit_Item_Entitlements SET PersonnelCategory = @newCode WHERE PersonnelCategory = @oldCode;"
                }
            },
            {
                "RANKNOTES", new MasterListSpec
                {
                    Key = "RANKNOTES",
                    Title = "Rank / Notes",
                    TableName = "dbo.Kit_Rank_Notes",
                    IdCol = "RankNoteID",
                    CodeCol = null,
                    NameCol = "NoteText",
                    NameLabel = "Rank / Note Label",
                    ExtraCol = "Description",
                    ExtraLabel = "Explanation / Annex Reference",
                    HasSortOrder = true,
                    UsageSql = "SELECT COUNT(1) FROM dbo.Kit_Item_Entitlements e INNER JOIN dbo.Kit_Rank_Notes r ON r.NoteText = e.RankOrNote WHERE r.RankNoteID = @id;",
                    CascadeSql = "UPDATE dbo.Kit_Item_Entitlements SET RankOrNote = @newName WHERE RankOrNote = @oldName;"
                }
            }
        };

        private const string DraftEntitlementsKey = "KitRegister_DraftEntitlements";

        private List<EntitlementDraft> DraftEntitlements
        {
            get
            {
                var list = ViewState[DraftEntitlementsKey] as List<EntitlementDraft>;
                if (list == null)
                {
                    list = new List<EntitlementDraft>();
                    ViewState[DraftEntitlementsKey] = list;
                }
                return list;
            }
            set { ViewState[DraftEntitlementsKey] = value ?? new List<EntitlementDraft>(); }
        }

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Kit_Register.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            KitDatabase.EnsureSchema();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                string tab = (Request.QueryString["tab"] ?? string.Empty).Trim();
                bool openMasterTab = string.Equals(tab, "categories", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(tab, "masters", StringComparison.OrdinalIgnoreCase);
                SetActiveTab(!openMasterTab);

                LoadAllMasterDropdowns();
                BindEntitlementDraftGrid();
                LoadKpis();
                BindKitItemsGrid();
                SwitchMasterKind("CATEGORIES");
            }
        }

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Kit_Register.aspx"))
                return true;

            ShowStatus("You have read-only access to Register Kit Item.", isSuccess: false);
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
            lnkTabRegister.CssClass = registerTab ? "nav-link active" : "nav-link";
            lnkTabCategories.CssClass = registerTab ? "nav-link" : "nav-link active";

            if (registerTab)
            {
                Title = "Register Kit Item - Kit Management System";
                litPageIcon.Text = "<i class='fas fa-boxes mr-2 text-warning'></i>";
                litPageTitle.Text = "Register Kit Item";
                litPageSubtitle.Text = "Register uniform & kit items, configure SLCGO 202 entitlement scales, size groups, and stock reorder levels";
            }
            else
            {
                Title = "Manage Kit Categories & Master Lists - Kit Management System";
                litPageIcon.Text = "<i class='fas fa-tags mr-2 text-warning'></i>";
                litPageTitle.Text = "Manage Kit Categories & Master Lists";
                litPageSubtitle.Text = "Manage categories, sources, counting units, replacement rules, size types, personnel groups, and rank notes";
            }
        }

        protected void lnkTabRegister_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab(true);
            LoadAllMasterDropdowns();
            BindKitItemsGrid();
        }

        protected void lnkTabCategories_Click(object sender, EventArgs e)
        {
            HideStatus();
            SetActiveTab(false);
            string kind = string.IsNullOrWhiteSpace(hdnMasterKind.Value) ? "CATEGORIES" : hdnMasterKind.Value;
            SwitchMasterKind(kind);
        }

        private static DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = KitDatabase.CreateConnection())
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

        private static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        private void LoadAllMasterDropdowns()
        {
            const string sql = @"
SELECT CategoryID AS Val, CategoryName AS Txt, IsActive FROM dbo.Kit_Categories ORDER BY CategoryName;
SELECT SourceCode AS Val, SourceName AS Txt, IsActive FROM dbo.Kit_Sources ORDER BY SortOrder, SourceName;
SELECT UnitCode AS Val, UnitName AS Txt FROM dbo.Kit_Units WHERE IsActive = 1 ORDER BY SortOrder, UnitName;
SELECT RuleCode AS Val, RuleName AS Txt FROM dbo.Kit_Replacement_Rules WHERE IsActive = 1 ORDER BY SortOrder, RuleName;
SELECT SizeGroupID, GroupName, AvailableSizes FROM dbo.Kit_Size_Groups WHERE IsActive = 1 ORDER BY GroupName;
SELECT GroupKey AS Val, GroupName AS Txt FROM dbo.Kit_Personnel_Groups WHERE IsActive = 1 ORDER BY SortOrder, GroupName;
SELECT NoteText AS Val, NoteText AS Txt FROM dbo.Kit_Rank_Notes WHERE IsActive = 1 ORDER BY SortOrder, NoteText;";

            var ds = new DataSet();
            using (var con = KitDatabase.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }

            BindLookupFromTable(ddlCategory, ds.Tables[0], "-- Select Category --", activeOnly: true);
            BindLookupFromTable(ddlFilterCategory, ds.Tables[0], "All Categories", activeOnly: false);

            BindLookupFromTable(ddlSourceType, ds.Tables[1], null, activeOnly: true);
            BindLookupFromTable(ddlFilterSource, ds.Tables[1], "All Sources", activeOnly: false);

            BindLookupFromTable(ddlUnit, ds.Tables[2], null, activeOnly: false);
            BindLookupFromTable(ddlReplacementMode, ds.Tables[3], null, activeOnly: false);

            BindSizeGroupTable(ds.Tables[4]);

            BindLookupFromTable(ddlEntPersonnelCategory, ds.Tables[5], null, activeOnly: false);
            BindLookupFromTable(ddlEntRankNote, ds.Tables[6], "-- All Ranks / No Specific Note --", activeOnly: false);
        }

        private static void BindLookupFromTable(DropDownList ddl, DataTable dt, string defaultText, bool activeOnly)
        {
            string prev = ddl.SelectedValue;
            ddl.Items.Clear();
            if (defaultText != null)
                ddl.Items.Add(new ListItem(defaultText, ""));
            bool hasActiveCol = dt.Columns.Contains("IsActive");
            foreach (DataRow row in dt.Rows)
            {
                if (activeOnly && hasActiveCol && !Convert.ToBoolean(row["IsActive"]))
                    continue;
                ddl.Items.Add(new ListItem(Convert.ToString(row["Txt"]), Convert.ToString(row["Val"])));
            }
            if (!string.IsNullOrEmpty(prev) && ddl.Items.FindByValue(prev) != null)
                ddl.SelectedValue = prev;
        }

        private void BindSizeGroupTable(DataTable dt)
        {
            string prev = ddlSizeGroup.SelectedValue;
            ddlSizeGroup.Items.Clear();
            ddlSizeGroup.Items.Add(new ListItem("No Size Needed (Standard / Free Size)", ""));
            foreach (DataRow row in dt.Rows)
            {
                string name = Convert.ToString(row["GroupName"]);
                string sizes = row["AvailableSizes"] == DBNull.Value ? string.Empty : Convert.ToString(row["AvailableSizes"]).Trim();
                string label = string.IsNullOrEmpty(sizes) || string.Equals(sizes, "Free Size", StringComparison.OrdinalIgnoreCase)
                    ? name
                    : name + " — [" + sizes + "]";
                ddlSizeGroup.Items.Add(new ListItem(label, Convert.ToString(row["SizeGroupID"])));
            }
            if (!string.IsNullOrEmpty(prev) && ddlSizeGroup.Items.FindByValue(prev) != null)
                ddlSizeGroup.SelectedValue = prev;
        }

        private void LoadKpis()
        {
            DataTable dt = QueryTable(@"
SELECT
    COUNT(1) AS TotalItems,
    SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveItems,
    SUM(CASE WHEN IsActive = 1 AND IsStitchable = 1 THEN 1 ELSE 0 END) AS StitchableItems,
    SUM(CASE WHEN IsActive = 1 AND AllowUsedReissue = 1 THEN 1 ELSE 0 END) AS ReissueItems
FROM dbo.Kit_Items;");
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                lblKpiTotalItems.Text = Convert.ToString(r["TotalItems"] == DBNull.Value ? 0 : r["TotalItems"]);
                lblKpiActiveItems.Text = Convert.ToString(r["ActiveItems"] == DBNull.Value ? 0 : r["ActiveItems"]);
                lblKpiStitchableItems.Text = Convert.ToString(r["StitchableItems"] == DBNull.Value ? 0 : r["StitchableItems"]);
                lblKpiReissueItems.Text = Convert.ToString(r["ReissueItems"] == DBNull.Value ? 0 : r["ReissueItems"]);
            }
        }

        private void BindEntitlementDraftGrid()
        {
            var list = DraftEntitlements;
            gvEntitlements.DataSource = list;
            gvEntitlements.DataBind();
            divEntitlementGrid.Visible = list.Count > 0;
        }

        protected void btnAddEntitlement_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            string category = ddlEntPersonnelCategory.SelectedValue;
            if (string.IsNullOrWhiteSpace(category))
            {
                ShowStatus("Please select a Staff / Personnel Group.", isSuccess: false);
                return;
            }
            string rankNote = (ddlEntRankNote.SelectedValue ?? string.Empty).Trim();

            decimal initialQty = 0m;
            decimal periodicQty = 0m;
            if (!decimal.TryParse((txtEntInitialQty.Text ?? "0").Trim(), out initialQty) || initialQty < 0)
            {
                ShowStatus("Initial quantity must be a valid non-negative number.", isSuccess: false);
                return;
            }
            if (!decimal.TryParse((txtEntPeriodicQty.Text ?? "0").Trim(), out periodicQty) || periodicQty < 0)
            {
                ShowStatus("Periodic quantity must be a valid non-negative number.", isSuccess: false);
                return;
            }

            bool onCondemnation = chkEntCondemnation.Checked;
            int? periodicYears = null;
            if (!onCondemnation && periodicQty > 0)
            {
                int yrs;
                if (!int.TryParse((txtEntPeriodicYears.Text ?? string.Empty).Trim(), out yrs) || yrs <= 0)
                {
                    ShowStatus("Enter Periodic Years (greater than 0) when Periodic Qty is specified, or select On Condemnation.", isSuccess: false);
                    return;
                }
                periodicYears = yrs;
            }

            var list = DraftEntitlements;
            list.Add(new EntitlementDraft
            {
                PersonnelCategory = category,
                RankOrNote = string.IsNullOrWhiteSpace(rankNote) ? null : rankNote,
                InitialQty = initialQty,
                PeriodicQty = onCondemnation ? 0m : periodicQty,
                PeriodicYears = onCondemnation ? (int?)null : periodicYears,
                IsOnCondemnation = onCondemnation
            });
            DraftEntitlements = list;

            if (ddlEntRankNote.Items.Count > 0) ddlEntRankNote.SelectedIndex = 0;
            txtEntInitialQty.Text = "1";
            txtEntPeriodicQty.Text = "0";
            txtEntPeriodicYears.Text = string.Empty;
            chkEntCondemnation.Checked = false;
            BindEntitlementDraftGrid();
        }

        protected void gvEntitlements_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveEnt")
            {
                if (!CanModify()) return;
                int idx;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out idx))
                {
                    var list = DraftEntitlements;
                    if (idx >= 0 && idx < list.Count)
                    {
                        list.RemoveAt(idx);
                        DraftEntitlements = list;
                        BindEntitlementDraftGrid();
                    }
                }
            }
        }

        protected void btnSaveItem_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            string code = (txtItemCode.Text ?? string.Empty).Trim().ToUpperInvariant();
            string name = (txtItemName.Text ?? string.Empty).Trim();
            string source = ddlSourceType.SelectedValue;
            string uom = ddlUnit.SelectedValue;
            string repMode = ddlReplacementMode.SelectedValue;
            string remarks = (txtRemarks.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                ShowStatus("Item Code is required.", isSuccess: false);
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowStatus("Item Name / Description is required.", isSuccess: false);
                return;
            }
            int categoryId;
            if (!int.TryParse(ddlCategory.SelectedValue, out categoryId) || categoryId <= 0)
            {
                ShowStatus("Please select a Kit Category.", isSuccess: false);
                return;
            }
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(uom) || string.IsNullOrWhiteSpace(repMode))
            {
                ShowStatus("Issued/Supplied By, Counting Unit, and Replacement Rule are required.", isSuccess: false);
                return;
            }

            bool requiresSize = chkRequiresSize.Checked;
            int sizeGroupId = 0;
            int? nullableSizeGroupId = null;
            if (requiresSize)
            {
                if (int.TryParse(ddlSizeGroup.SelectedValue, out sizeGroupId) && sizeGroupId > 0)
                    nullableSizeGroupId = sizeGroupId;
                else
                {
                    ShowStatus("Select a Size Type when 'Item Has Sizes' is checked.", isSuccess: false);
                    return;
                }
            }

            decimal minStock = 0m, reorder = 0m, maxStock = 0m;
            if (!decimal.TryParse((txtMinimumStock.Text ?? "0").Trim(), out minStock) || minStock < 0 ||
                !decimal.TryParse((txtReOrderLevel.Text ?? "0").Trim(), out reorder) || reorder < 0 ||
                !decimal.TryParse((txtMaximumStock.Text ?? "0").Trim(), out maxStock) || maxStock < 0)
            {
                ShowStatus("Stock levels (Minimum, Re-Order, Maximum) must be valid non-negative numbers.", isSuccess: false);
                return;
            }
            if (maxStock > 0 && reorder > maxStock)
            {
                ShowStatus("Re-Order Level cannot exceed Maximum Stock.", isSuccess: false);
                return;
            }
            if (reorder > 0 && minStock > reorder)
            {
                ShowStatus("Minimum Stock cannot exceed Re-Order Level.", isSuccess: false);
                return;
            }

            int editId = 0;
            int.TryParse(hdnEditKitItemId.Value, out editId);

            int dupCount = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.Kit_Items WHERE UPPER(LTRIM(RTRIM(ItemCode))) = @code AND KitItemID <> @id;",
                new SqlParameter("@code", code),
                new SqlParameter("@id", editId)));
            if (dupCount > 0)
            {
                ShowStatus("A Kit Item with code '" + code + "' already exists.", isSuccess: false);
                return;
            }

            using (var con = KitDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        int savedItemId = editId;
                        if (editId == 0)
                        {
                            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.Kit_Items
    (ItemCode, ItemName, CategoryID, SourceType, UnitOfMeasure, RequiresSize, SizeGroupID,
     IsStitchable, AllowUsedReissue, DefaultReplacementMode, ReOrderLevel, MinimumStock, MaximumStock,
     Remarks, IsActive, CreatedBy, CreatedDate)
VALUES
    (@code, @name, @cat, @src, @uom, @reqSize, @szId,
     @stitch, @reissue, @repMode, @reorder, @min, @max,
     @remarks, @active, @actor, GETDATE());
SELECT SCOPE_IDENTITY();", con, tx))
                            {
                                AddItemParameters(cmd, code, name, categoryId, source, uom, requiresSize, nullableSizeGroupId,
                                    chkIsStitchable.Checked, chkAllowUsedReissue.Checked, repMode, reorder, minStock, maxStock,
                                    remarks, chkIsActive.Checked, CurrentActor);
                                savedItemId = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        else
                        {
                            using (var cmd = new SqlCommand(@"
UPDATE dbo.Kit_Items
SET ItemCode = @code,
    ItemName = @name,
    CategoryID = @cat,
    SourceType = @src,
    UnitOfMeasure = @uom,
    RequiresSize = @reqSize,
    SizeGroupID = @szId,
    IsStitchable = @stitch,
    AllowUsedReissue = @reissue,
    DefaultReplacementMode = @repMode,
    ReOrderLevel = @reorder,
    MinimumStock = @min,
    MaximumStock = @max,
    Remarks = @remarks,
    IsActive = @active,
    ModifiedBy = @actor,
    ModifiedDate = GETDATE()
WHERE KitItemID = @id;", con, tx))
                            {
                                AddItemParameters(cmd, code, name, categoryId, source, uom, requiresSize, nullableSizeGroupId,
                                    chkIsStitchable.Checked, chkAllowUsedReissue.Checked, repMode, reorder, minStock, maxStock,
                                    remarks, chkIsActive.Checked, CurrentActor);
                                cmd.Parameters.AddWithValue("@id", editId);
                                cmd.ExecuteNonQuery();
                            }

                            using (var delEnt = new SqlCommand("DELETE FROM dbo.Kit_Item_Entitlements WHERE KitItemID = @id;", con, tx))
                            {
                                delEnt.Parameters.AddWithValue("@id", editId);
                                delEnt.ExecuteNonQuery();
                            }
                        }

                        foreach (var ent in DraftEntitlements)
                        {
                            using (var insEnt = new SqlCommand(@"
INSERT INTO dbo.Kit_Item_Entitlements
    (KitItemID, PersonnelCategory, RankOrNote, InitialQty, PeriodicQty, PeriodicYears, IsOnCondemnation, IsActive, CreatedBy, CreatedDate)
VALUES
    (@id, @pcat, @note, @init, @per, @yrs, @cond, 1, @actor, GETDATE());", con, tx))
                            {
                                insEnt.Parameters.AddWithValue("@id", savedItemId);
                                insEnt.Parameters.AddWithValue("@pcat", ent.PersonnelCategory);
                                insEnt.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(ent.RankOrNote) ? (object)DBNull.Value : ent.RankOrNote);
                                insEnt.Parameters.AddWithValue("@init", ent.InitialQty);
                                insEnt.Parameters.AddWithValue("@per", ent.PeriodicQty);
                                insEnt.Parameters.AddWithValue("@yrs", ent.PeriodicYears.HasValue ? (object)ent.PeriodicYears.Value : DBNull.Value);
                                insEnt.Parameters.AddWithValue("@cond", ent.IsOnCondemnation);
                                insEnt.Parameters.AddWithValue("@actor", CurrentActor);
                                insEnt.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus("Error saving kit item: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            PermissionManager.LogUserActivity(
                CurrentActor,
                editId == 0 ? "KitItemRegistered" : "KitItemUpdated",
                (editId == 0 ? "Registered" : "Updated") + $" kit item {code} - {name}",
                "Kit_Register.aspx");

            ResetItemForm();
            LoadKpis();
            BindKitItemsGrid();
            ShowStatus(editId == 0
                ? $"Kit item '{code} - {name}' registered successfully."
                : $"Kit item '{code} - {name}' updated successfully.", isSuccess: true);
        }

        private static void AddItemParameters(
            SqlCommand cmd, string code, string name, int categoryId, string source, string uom,
            bool requiresSize, int? sizeGroupId, bool isStitchable, bool allowUsedReissue,
            string repMode, decimal reorder, decimal minStock, decimal maxStock,
            string remarks, bool isActive, string actor)
        {
            cmd.Parameters.AddWithValue("@code", code);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@cat", categoryId);
            cmd.Parameters.AddWithValue("@src", source);
            cmd.Parameters.AddWithValue("@uom", uom);
            cmd.Parameters.AddWithValue("@reqSize", requiresSize);
            cmd.Parameters.AddWithValue("@szId", sizeGroupId.HasValue ? (object)sizeGroupId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@stitch", isStitchable);
            cmd.Parameters.AddWithValue("@reissue", allowUsedReissue);
            cmd.Parameters.AddWithValue("@repMode", repMode);
            cmd.Parameters.AddWithValue("@reorder", reorder);
            cmd.Parameters.AddWithValue("@min", minStock);
            cmd.Parameters.AddWithValue("@max", maxStock);
            cmd.Parameters.AddWithValue("@remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks);
            cmd.Parameters.AddWithValue("@active", isActive);
            cmd.Parameters.AddWithValue("@actor", actor);
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            HideStatus();
            ResetItemForm();
        }

        private void ResetItemForm()
        {
            hdnEditKitItemId.Value = "0";
            lblFormModeTitle.Text = "Register New Kit Item";
            btnSaveItem.Text = "Register Kit Item";
            btnCancelEditTop.Visible = false;

            txtItemCode.Text = string.Empty;
            txtItemName.Text = string.Empty;
            if (ddlCategory.Items.Count > 0) ddlCategory.SelectedIndex = 0;
            if (ddlSourceType.Items.Count > 0) ddlSourceType.SelectedIndex = 0;
            if (ddlUnit.Items.Count > 0) ddlUnit.SelectedIndex = 0;
            if (ddlReplacementMode.Items.Count > 0) ddlReplacementMode.SelectedIndex = 0;
            if (ddlSizeGroup.Items.Count > 0) ddlSizeGroup.SelectedIndex = 0;

            txtMinimumStock.Text = "0";
            txtReOrderLevel.Text = "0";
            txtMaximumStock.Text = "0";
            txtRemarks.Text = string.Empty;

            chkRequiresSize.Checked = false;
            chkIsStitchable.Checked = false;
            chkAllowUsedReissue.Checked = false;
            chkIsActive.Checked = true;

            DraftEntitlements = new List<EntitlementDraft>();
            BindEntitlementDraftGrid();
        }

        private void BindKitItemsGrid()
        {
            var where = new StringBuilder("WHERE 1=1");
            var parms = new List<SqlParameter>();

            string q = (txtFilterSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(q))
            {
                where.Append(" AND (k.ItemCode LIKE @q OR k.ItemName LIKE @q OR ISNULL(k.Remarks,'') LIKE @q)");
                parms.Add(new SqlParameter("@q", "%" + q + "%"));
            }

            int catId;
            if (int.TryParse(ddlFilterCategory.SelectedValue, out catId) && catId > 0)
            {
                where.Append(" AND k.CategoryID = @catId");
                parms.Add(new SqlParameter("@catId", catId));
            }

            string src = (ddlFilterSource.SelectedValue ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(src))
            {
                where.Append(" AND k.SourceType = @src");
                parms.Add(new SqlParameter("@src", src));
            }

            string st = (ddlFilterStatus.SelectedValue ?? string.Empty).Trim();
            if (st == "1" || st == "0")
            {
                where.Append(" AND k.IsActive = @act");
                parms.Add(new SqlParameter("@act", st == "1"));
            }

            string sql = $@"
SELECT
    k.KitItemID,
    k.ItemCode,
    k.ItemName,
    c.CategoryName,
    ISNULL(ks.SourceName, k.SourceType) AS SourceDisplayName,
    ISNULL(ku.UnitName, k.UnitOfMeasure) AS UnitDisplayName,
    ISNULL(kr.RuleName, k.DefaultReplacementMode) AS ReplacementDisplayName,
    k.RequiresSize,
    ISNULL(sg.GroupName, N'Standard') AS SizeGroupName,
    k.IsStitchable,
    k.AllowUsedReissue,
    k.ReOrderLevel,
    k.MinimumStock,
    k.MaximumStock,
    k.Remarks,
    k.IsActive,
    STUFF((
        SELECT N'; ' + ISNULL(pg.GroupName, e.PersonnelCategory) +
               CASE WHEN NULLIF(LTRIM(RTRIM(e.RankOrNote)), N'') IS NOT NULL THEN N' [' + e.RankOrNote + N']' ELSE N'' END +
               N' (Init: ' + CONVERT(NVARCHAR(20), CAST(e.InitialQty AS FLOAT)) +
               CASE WHEN e.IsOnCondemnation = 1 THEN N', On Condemnation'
                    WHEN e.PeriodicQty > 0 THEN N', ' + CONVERT(NVARCHAR(20), CAST(e.PeriodicQty AS FLOAT)) + N'/' + CONVERT(NVARCHAR(10), ISNULL(e.PeriodicYears, 1)) + N'yr'
                    ELSE N'' END + N')'
        FROM dbo.Kit_Item_Entitlements e
        LEFT JOIN dbo.Kit_Personnel_Groups pg ON pg.GroupKey = e.PersonnelCategory
        WHERE e.KitItemID = k.KitItemID AND e.IsActive = 1
        ORDER BY e.EntitlementID
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'') AS EntitlementSummary
FROM dbo.Kit_Items k
INNER JOIN dbo.Kit_Categories c ON c.CategoryID = k.CategoryID
LEFT JOIN dbo.Kit_Sources ks ON ks.SourceCode = k.SourceType
LEFT JOIN dbo.Kit_Units ku ON ku.UnitCode = k.UnitOfMeasure
LEFT JOIN dbo.Kit_Replacement_Rules kr ON kr.RuleCode = k.DefaultReplacementMode
LEFT JOIN dbo.Kit_Size_Groups sg ON sg.SizeGroupID = k.SizeGroupID
{where}
ORDER BY k.ItemCode ASC;";

            DataTable dt = QueryTable(sql, parms.ToArray());
            gvKitItems.DataSource = dt;
            gvKitItems.DataBind();
            lblItemCountPill.Text = dt.Rows.Count == 1 ? "1 item" : dt.Rows.Count + " items";
        }

        protected void btnFilterItems_Click(object sender, EventArgs e)
        {
            HideStatus();
            gvKitItems.PageIndex = 0;
            BindKitItemsGrid();
        }

        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            HideStatus();
            txtFilterSearch.Text = string.Empty;
            if (ddlFilterCategory.Items.Count > 0) ddlFilterCategory.SelectedIndex = 0;
            if (ddlFilterSource.Items.Count > 0) ddlFilterSource.SelectedIndex = 0;
            ddlFilterStatus.SelectedValue = "1";
            gvKitItems.PageIndex = 0;
            BindKitItemsGrid();
        }

        protected void gvKitItems_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvKitItems.PageIndex = e.NewPageIndex;
            BindKitItemsGrid();
        }

        protected void gvKitItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int itemId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out itemId))
                return;

            if (e.CommandName == "EditItem")
            {
                HideStatus();
                if (!CanModify()) return;
                LoadItemIntoForm(itemId);
            }
            else if (e.CommandName == "ToggleActive")
            {
                HideStatus();
                if (!CanModify()) return;
                ExecuteNonQuery(
                    "UPDATE dbo.Kit_Items SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE KitItemID = @id;",
                    new SqlParameter("@actor", CurrentActor),
                    new SqlParameter("@id", itemId));
                LoadKpis();
                BindKitItemsGrid();
                ShowStatus("Kit item status updated.", isSuccess: true);
            }
            else if (e.CommandName == "DeleteItem")
            {
                HideStatus();
                if (!CanModify()) return;
                try
                {
                    ExecuteNonQuery("DELETE FROM dbo.Kit_Items WHERE KitItemID = @id;", new SqlParameter("@id", itemId));
                    int editingId;
                    if (int.TryParse(hdnEditKitItemId.Value, out editingId) && editingId == itemId)
                        ResetItemForm();
                    LoadKpis();
                    BindKitItemsGrid();
                    ShowStatus("Kit item deleted.", isSuccess: true);
                }
                catch (SqlException ex)
                {
                    ShowStatus("Cannot delete kit item because it is referenced by existing records: " + ex.Message, isSuccess: false);
                }
            }
        }

        private void LoadItemIntoForm(int itemId)
        {
            DataTable dt = QueryTable("SELECT * FROM dbo.Kit_Items WHERE KitItemID = @id;", new SqlParameter("@id", itemId));
            if (dt.Rows.Count == 0)
            {
                ShowStatus("Kit item not found.", isSuccess: false);
                return;
            }

            DataRow r = dt.Rows[0];
            hdnEditKitItemId.Value = Convert.ToString(r["KitItemID"]);
            lblFormModeTitle.Text = "Edit Kit Item: " + Convert.ToString(r["ItemCode"]);
            btnSaveItem.Text = "Update Kit Item";
            btnCancelEditTop.Visible = true;

            txtItemCode.Text = Convert.ToString(r["ItemCode"]);
            txtItemName.Text = Convert.ToString(r["ItemName"]);

            EnsureAndSelectValue(ddlCategory, Convert.ToString(r["CategoryID"]));
            EnsureAndSelectValue(ddlSourceType, Convert.ToString(r["SourceType"]));
            EnsureAndSelectValue(ddlUnit, Convert.ToString(r["UnitOfMeasure"]));
            EnsureAndSelectValue(ddlReplacementMode, Convert.ToString(r["DefaultReplacementMode"]));

            chkRequiresSize.Checked = Convert.ToBoolean(r["RequiresSize"]);
            string sgVal = r["SizeGroupID"] == DBNull.Value ? "" : Convert.ToString(r["SizeGroupID"]);
            EnsureAndSelectValue(ddlSizeGroup, sgVal);

            chkIsStitchable.Checked = Convert.ToBoolean(r["IsStitchable"]);
            chkAllowUsedReissue.Checked = Convert.ToBoolean(r["AllowUsedReissue"]);
            chkIsActive.Checked = Convert.ToBoolean(r["IsActive"]);

            txtMinimumStock.Text = Convert.ToDecimal(r["MinimumStock"]).ToString("0.##");
            txtReOrderLevel.Text = Convert.ToDecimal(r["ReOrderLevel"]).ToString("0.##");
            txtMaximumStock.Text = Convert.ToDecimal(r["MaximumStock"]).ToString("0.##");
            txtRemarks.Text = r["Remarks"] == DBNull.Value ? string.Empty : Convert.ToString(r["Remarks"]);

            DataTable dtEnt = QueryTable(@"
SELECT PersonnelCategory, RankOrNote, InitialQty, PeriodicQty, PeriodicYears, IsOnCondemnation
FROM dbo.Kit_Item_Entitlements
WHERE KitItemID = @id AND IsActive = 1
ORDER BY EntitlementID;", new SqlParameter("@id", itemId));

            var drafts = new List<EntitlementDraft>();
            foreach (DataRow er in dtEnt.Rows)
            {
                drafts.Add(new EntitlementDraft
                {
                    PersonnelCategory = Convert.ToString(er["PersonnelCategory"]),
                    RankOrNote = er["RankOrNote"] == DBNull.Value ? null : Convert.ToString(er["RankOrNote"]),
                    InitialQty = Convert.ToDecimal(er["InitialQty"]),
                    PeriodicQty = Convert.ToDecimal(er["PeriodicQty"]),
                    PeriodicYears = er["PeriodicYears"] == DBNull.Value ? (int?)null : Convert.ToInt32(er["PeriodicYears"]),
                    IsOnCondemnation = Convert.ToBoolean(er["IsOnCondemnation"])
                });
            }
            DraftEntitlements = drafts;
            BindEntitlementDraftGrid();
        }

        private static void EnsureAndSelectValue(DropDownList ddl, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                if (ddl.Items.FindByValue("") != null) ddl.SelectedValue = "";
                return;
            }
            if (ddl.Items.FindByValue(value) == null)
                ddl.Items.Add(new ListItem(value + " (Inactive)", value));
            ddl.SelectedValue = value;
        }

        // ==================== TAB 2: UNIFIED MASTER LIST MANAGER ====================

        private MasterListSpec CurrentMasterSpec
        {
            get
            {
                string key = (hdnMasterKind.Value ?? "CATEGORIES").Trim();
                MasterListSpec spec;
                return MasterSpecs.TryGetValue(key, out spec) ? spec : MasterSpecs["CATEGORIES"];
            }
        }

        protected void MasterKind_Click(object sender, EventArgs e)
        {
            HideStatus();
            var btn = sender as LinkButton;
            string kind = btn != null ? btn.CommandArgument : "CATEGORIES";
            SwitchMasterKind(kind);
        }

        private void SwitchMasterKind(string kind)
        {
            if (!MasterSpecs.ContainsKey(kind))
                kind = "CATEGORIES";
            hdnMasterKind.Value = kind;

            var pills = new[]
            {
                lnkSelectMasterCategories,
                lnkSelectMasterSources,
                lnkSelectMasterUnits,
                lnkSelectMasterReplacement,
                lnkSelectMasterSizes,
                lnkSelectMasterPersonnel,
                lnkSelectMasterRankNotes
            };
            foreach (var p in pills)
            {
                if (p == null) continue;
                bool active = string.Equals(p.CommandArgument, kind, StringComparison.OrdinalIgnoreCase);
                p.CssClass = active ? "kit-master-pill active" : "kit-master-pill";
            }

            var spec = MasterSpecs[kind];
            ResetMasterForm(spec);
            BindMasterGrid(spec);
        }

        private void ResetMasterForm(MasterListSpec spec)
        {
            hdnMasterEditId.Value = "0";
            lblMasterFormTitle.Text = "Add " + spec.Title;
            lblMasterListTitle.Text = spec.Title;
            btnSaveMaster.Text = "Save Entry";

            divMasterCode.Visible = !string.IsNullOrEmpty(spec.CodeCol);
            lblMasterCode.Text = spec.CodeLabel ?? "Code";
            lblMasterCodeReq.Visible = spec.CodeRequired;
            txtMasterCode.Text = string.Empty;

            lblMasterName.Text = spec.NameLabel ?? "Name";
            txtMasterName.Text = string.Empty;

            divMasterExtra.Visible = !string.IsNullOrEmpty(spec.ExtraCol);
            lblMasterExtra.Text = spec.ExtraLabel ?? "Description";
            txtMasterExtra.Text = string.Empty;

            divMasterSort.Visible = spec.HasSortOrder;
            txtMasterSortOrder.Text = "10";

            chkMasterActive.Checked = true;
        }

        private void BindMasterGrid(MasterListSpec spec)
        {
            string codeExpr = string.IsNullOrEmpty(spec.CodeCol) ? "N''" : $"ISNULL({spec.CodeCol}, N'')";
            string extraExpr = string.IsNullOrEmpty(spec.ExtraCol) ? "N''" : $"ISNULL({spec.ExtraCol}, N'')";
            string sortExpr = spec.HasSortOrder ? "SortOrder" : "0";
            string orderBy = spec.HasSortOrder ? $"SortOrder, {spec.NameCol}" : spec.NameCol;
            string usageExpr = spec.UsageSql.Replace("@id", "m." + spec.IdCol).TrimEnd(';');

            string sql = $@"
SELECT
    m.{spec.IdCol} AS RecordID,
    {codeExpr} AS CodeVal,
    m.{spec.NameCol} AS NameVal,
    {extraExpr} AS ExtraVal,
    {sortExpr} AS SortVal,
    ({usageExpr}) AS UsageCount,
    m.IsActive
FROM {spec.TableName} m
ORDER BY {orderBy};";

            DataTable dt = QueryTable(sql);
            gvMasterList.Columns[0].Visible = !string.IsNullOrEmpty(spec.CodeCol);
            gvMasterList.Columns[0].HeaderText = spec.CodeLabel ?? "Code";
            gvMasterList.Columns[1].HeaderText = spec.NameLabel ?? "Display Label";
            gvMasterList.Columns[2].Visible = !string.IsNullOrEmpty(spec.ExtraCol);
            gvMasterList.Columns[2].HeaderText = spec.ExtraLabel ?? "Details";
            gvMasterList.Columns[3].Visible = spec.HasSortOrder;

            gvMasterList.DataSource = dt;
            gvMasterList.DataBind();
            lblMasterCountPill.Text = dt.Rows.Count == 1 ? "1 entry" : dt.Rows.Count + " entries";
        }

        protected void btnSaveMaster_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!CanModify()) return;

            var spec = CurrentMasterSpec;
            string code = (txtMasterCode.Text ?? string.Empty).Trim();
            string name = (txtMasterName.Text ?? string.Empty).Trim();
            string extra = (txtMasterExtra.Text ?? string.Empty).Trim();
            bool active = chkMasterActive.Checked;

            if (!string.IsNullOrEmpty(spec.CodeCol) && spec.CodeRequired && string.IsNullOrWhiteSpace(code))
            {
                ShowStatus((spec.CodeLabel ?? "Code") + " is required.", isSuccess: false);
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowStatus((spec.NameLabel ?? "Display Label") + " is required.", isSuccess: false);
                return;
            }

            int sortOrder = 10;
            if (spec.HasSortOrder && (!int.TryParse((txtMasterSortOrder.Text ?? "10").Trim(), out sortOrder) || sortOrder < 0))
            {
                ShowStatus("Display Order must be a non-negative whole number.", isSuccess: false);
                return;
            }

            int editId = 0;
            int.TryParse(hdnMasterEditId.Value, out editId);

            if (!string.IsNullOrEmpty(spec.CodeCol) && !string.IsNullOrWhiteSpace(code))
            {
                int dupCode = Convert.ToInt32(ExecuteScalar(
                    $"SELECT COUNT(1) FROM {spec.TableName} WHERE LOWER(LTRIM(RTRIM({spec.CodeCol}))) = LOWER(@code) AND {spec.IdCol} <> @id;",
                    new SqlParameter("@code", code),
                    new SqlParameter("@id", editId)));
                if (dupCode > 0)
                {
                    ShowStatus($"'{code}' already exists in {spec.Title}.", isSuccess: false);
                    return;
                }
            }

            int dupName = Convert.ToInt32(ExecuteScalar(
                $"SELECT COUNT(1) FROM {spec.TableName} WHERE LOWER(LTRIM(RTRIM({spec.NameCol}))) = LOWER(@name) AND {spec.IdCol} <> @id;",
                new SqlParameter("@name", name),
                new SqlParameter("@id", editId)));
            if (dupName > 0)
            {
                ShowStatus($"'{name}' already exists in {spec.Title}.", isSuccess: false);
                return;
            }

            using (var con = KitDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        string oldCode = null, oldName = null;
                        if (editId > 0)
                        {
                            string selOld = $"SELECT {(string.IsNullOrEmpty(spec.CodeCol) ? "NULL" : spec.CodeCol)} AS OldCode, {spec.NameCol} AS OldName FROM {spec.TableName} WHERE {spec.IdCol} = @id;";
                            using (var cmdOld = new SqlCommand(selOld, con, tx))
                            {
                                cmdOld.Parameters.AddWithValue("@id", editId);
                                using (var rdr = cmdOld.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        oldCode = rdr["OldCode"] == DBNull.Value ? null : Convert.ToString(rdr["OldCode"]);
                                        oldName = rdr["OldName"] == DBNull.Value ? null : Convert.ToString(rdr["OldName"]);
                                    }
                                }
                            }
                        }

                        var cols = new List<string> { spec.NameCol, "IsActive" };
                        var vals = new List<string> { "@name", "@act" };
                        var sets = new List<string> { $"{spec.NameCol} = @name", "IsActive = @act", "ModifiedBy = @actor", "ModifiedDate = GETDATE()" };

                        if (!string.IsNullOrEmpty(spec.CodeCol))
                        {
                            cols.Add(spec.CodeCol);
                            vals.Add("@code");
                            sets.Add($"{spec.CodeCol} = @code");
                        }
                        if (!string.IsNullOrEmpty(spec.ExtraCol))
                        {
                            cols.Add(spec.ExtraCol);
                            vals.Add("@extra");
                            sets.Add($"{spec.ExtraCol} = @extra");
                        }
                        if (spec.HasSortOrder)
                        {
                            cols.Add("SortOrder");
                            vals.Add("@sort");
                            sets.Add("SortOrder = @sort");
                        }

                        string sql;
                        if (editId == 0)
                        {
                            cols.Add("CreatedBy");
                            vals.Add("@actor");
                            sql = $"INSERT INTO {spec.TableName} ({string.Join(", ", cols)}) VALUES ({string.Join(", ", vals)});";
                        }
                        else
                        {
                            sql = $"UPDATE {spec.TableName} SET {string.Join(", ", sets)} WHERE {spec.IdCol} = @id;";
                        }

                        using (var cmd = new SqlCommand(sql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@act", active);
                            cmd.Parameters.AddWithValue("@actor", CurrentActor);
                            if (!string.IsNullOrEmpty(spec.CodeCol))
                                cmd.Parameters.AddWithValue("@code", string.IsNullOrWhiteSpace(code) ? (object)DBNull.Value : code);
                            if (!string.IsNullOrEmpty(spec.ExtraCol))
                                cmd.Parameters.AddWithValue("@extra", string.IsNullOrWhiteSpace(extra) ? (object)DBNull.Value : extra);
                            if (spec.HasSortOrder)
                                cmd.Parameters.AddWithValue("@sort", sortOrder);
                            if (editId > 0)
                                cmd.Parameters.AddWithValue("@id", editId);
                            cmd.ExecuteNonQuery();
                        }

                        if (editId > 0 && !string.IsNullOrEmpty(spec.CascadeSql))
                        {
                            bool codeChanged = !string.IsNullOrEmpty(spec.CodeCol) && !string.Equals(oldCode ?? "", code, StringComparison.Ordinal);
                            bool nameChanged = string.IsNullOrEmpty(spec.CodeCol) && !string.Equals(oldName ?? "", name, StringComparison.Ordinal);
                            if (codeChanged || nameChanged)
                            {
                                using (var cmdCasc = new SqlCommand(spec.CascadeSql, con, tx))
                                {
                                    cmdCasc.Parameters.AddWithValue("@oldCode", (object)oldCode ?? DBNull.Value);
                                    cmdCasc.Parameters.AddWithValue("@newCode", string.IsNullOrWhiteSpace(code) ? (object)DBNull.Value : code);
                                    cmdCasc.Parameters.AddWithValue("@oldName", (object)oldName ?? DBNull.Value);
                                    cmdCasc.Parameters.AddWithValue("@newName", name);
                                    cmdCasc.ExecuteNonQuery();
                                }
                            }
                        }

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowStatus($"Error saving entry in {spec.Title}: " + ex.Message, isSuccess: false);
                        return;
                    }
                }
            }

            ResetMasterForm(spec);
            LoadAllMasterDropdowns();
            BindMasterGrid(spec);
            ShowStatus($"{spec.Title} entry saved.", isSuccess: true);
        }

        protected void btnCancelMasterEdit_Click(object sender, EventArgs e)
        {
            HideStatus();
            ResetMasterForm(CurrentMasterSpec);
        }

        protected void gvMasterList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int recordId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out recordId))
                return;

            var spec = CurrentMasterSpec;
            if (e.CommandName == "EditMaster")
            {
                HideStatus();
                if (!CanModify()) return;

                string codeExpr = string.IsNullOrEmpty(spec.CodeCol) ? "NULL" : spec.CodeCol;
                string extraExpr = string.IsNullOrEmpty(spec.ExtraCol) ? "NULL" : spec.ExtraCol;
                string sortExpr = spec.HasSortOrder ? "SortOrder" : "10";
                DataTable dt = QueryTable(
                    $"SELECT {codeExpr} AS CodeVal, {spec.NameCol} AS NameVal, {extraExpr} AS ExtraVal, {sortExpr} AS SortVal, IsActive FROM {spec.TableName} WHERE {spec.IdCol} = @id;",
                    new SqlParameter("@id", recordId));
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    hdnMasterEditId.Value = recordId.ToString();
                    lblMasterFormTitle.Text = "Edit " + spec.Title;
                    btnSaveMaster.Text = "Update Entry";
                    txtMasterCode.Text = r["CodeVal"] == DBNull.Value ? string.Empty : Convert.ToString(r["CodeVal"]);
                    txtMasterName.Text = Convert.ToString(r["NameVal"]);
                    txtMasterExtra.Text = r["ExtraVal"] == DBNull.Value ? string.Empty : Convert.ToString(r["ExtraVal"]);
                    txtMasterSortOrder.Text = Convert.ToString(r["SortVal"]);
                    chkMasterActive.Checked = Convert.ToBoolean(r["IsActive"]);
                }
            }
            else if (e.CommandName == "ToggleMaster")
            {
                HideStatus();
                if (!CanModify()) return;

                ExecuteNonQuery(
                    $"UPDATE {spec.TableName} SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END, ModifiedBy = @actor, ModifiedDate = GETDATE() WHERE {spec.IdCol} = @id;",
                    new SqlParameter("@actor", CurrentActor),
                    new SqlParameter("@id", recordId));
                LoadAllMasterDropdowns();
                BindMasterGrid(spec);
                ShowStatus($"{spec.Title} entry status updated.", isSuccess: true);
            }
            else if (e.CommandName == "DeleteMaster")
            {
                HideStatus();
                if (!CanModify()) return;

                int inUse = Convert.ToInt32(ExecuteScalar(spec.UsageSql, new SqlParameter("@id", recordId)));
                if (inUse > 0)
                {
                    ShowStatus($"Cannot delete this entry because it is currently used by {inUse} kit record(s). Disable it instead.", isSuccess: false);
                    return;
                }

                ExecuteNonQuery($"DELETE FROM {spec.TableName} WHERE {spec.IdCol} = @id;", new SqlParameter("@id", recordId));
                int editingId;
                if (int.TryParse(hdnMasterEditId.Value, out editingId) && editingId == recordId)
                    ResetMasterForm(spec);
                LoadAllMasterDropdowns();
                BindMasterGrid(spec);
                ShowStatus($"{spec.Title} entry deleted.", isSuccess: true);
            }
        }
    }
}
