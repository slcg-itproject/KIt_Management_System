using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bar_Item_Management : System.Web.UI.Page
    {
        private bool IsQuickSearchMode()
        {
            string vm = ViewState["ItemPageMode"] as string;
            if (!string.IsNullOrEmpty(vm)) return string.Equals(vm, "quicksearch", StringComparison.OrdinalIgnoreCase);
            return string.Equals((Request.QueryString["mode"] ?? "").Trim(), "quicksearch", StringComparison.OrdinalIgnoreCase);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verify Authentication & Account Status
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ViewState["ItemPageMode"] = (Request.QueryString["mode"] ?? "").Trim().ToLowerInvariant();
            }

            bool quickMode = IsQuickSearchMode();
            string activeBar = BarDatabaseHelper.GetActiveBarSystem();
            bool hasBarAccess = CanAccessCurrentBar() ||
                                (quickMode && (PermissionManager.CanAccessUrlForCurrentUser($"Bar_POS_Sales.aspx?bar={activeBar}") ||
                                               PermissionManager.CanAccessUrlForCurrentUser($"Bar_Purchase_Management.aspx?bar={activeBar}") ||
                                               PermissionManager.CanAccessUrlForCurrentUser($"Bar_Reports.aspx?bar={activeBar}")));
            if (!hasBarAccess)
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            // Check if Super Admin or Admin to show System Switcher
            bool isAdmin = PermissionManager.IsSuperAdminNic(nic) || 
                           string.Equals(Session["User_type"] as string, "Admin", StringComparison.OrdinalIgnoreCase);

            divSystemSwitcher.Visible = isAdmin;

            if (!IsPostBack)
            {
                string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                if (isAdmin && ddlSystemSelector.Items.FindByValue(activeSystem) != null)
                {
                    ddlSystemSelector.SelectedValue = activeSystem;
                }

                UpdateUIForActiveSystem();
                if (quickMode)
                {
                    LoadQuickSearchFilters(isAdmin);
                    string reqStock = (Request.QueryString["stock"] ?? "").Trim().ToUpperInvariant();
                    if (!string.IsNullOrEmpty(reqStock) && ddlQsStockFilter.Items.FindByValue(reqStock) != null)
                    {
                        ddlQsStockFilter.SelectedValue = reqStock;
                    }
                    LoadQuickSearchGrid();
                }
                else
                {
                    LoadCategories();
                    LoadItemsGrid();
                }
            }
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            bool hasValidStation = !string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
            bool quickMode = IsQuickSearchMode();
            string sysLabel = (activeSystem == BarDatabaseHelper.SystemSeniorSailors) ? "Senior Sailors' Bar" : "Officers' Bar";

            lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            pnlQuickItemSearchView.Visible = quickMode;
            pnlMasterItemManagement.Visible = !quickMode;
            hlBackToBarSystem.Visible = (activeSystem == BarDatabaseHelper.SystemOfficers);

            if (quickMode)
            {
                lblPageTitle.Text = $"{sysLabel} - Quick Item Search";
                lblPageSubtitle.InnerText = "Instantly check available bar items, live stock quantities, and current selling prices";
            }
            else
            {
                lblPageTitle.Text = $"{sysLabel} - Product & Stock Configuration";
                lblPageSubtitle.InnerText = "Register beverage items, bottle-to-tot conversions & minimum stock levels";

                // Page access permits adding a new product. Editing requires Allow Actions.
                btnSaveItem.Enabled = CanAccessCurrentBar();
                btnSaveItem.CssClass = btnSaveItem.Enabled
                    ? "btn btn-success px-4 font-weight-bold"
                    : "btn btn-secondary px-4 font-weight-bold disabled";
                btnManageCategories.Visible = CanEditCurrentBar();
            }
        }

        private bool CanAccessCurrentBar()
        {
            return PermissionManager.CanAccessUrlForCurrentUser(
                $"Bar_Item_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
        }

        private bool CanEditCurrentBar()
        {
            return PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Item_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
        }

        protected void ddlSystemSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (!(PermissionManager.IsSuperAdminNic(nic) ||
                  string.Equals(Session["User_type"] as string, "Admin", StringComparison.OrdinalIgnoreCase)))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            Session["Bar_System_Mode"] = ddlSystemSelector.SelectedValue;
            string modeSuffix = IsQuickSearchMode() ? "&mode=quicksearch" : "";
            Response.Redirect($"Bar_Item_Management.aspx?bar={Server.UrlEncode(ddlSystemSelector.SelectedValue)}{modeSuffix}", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void EnsureCategoryTypesTable(SqlConnection conn, SqlTransaction tx = null)
        {
            string sql = @"
                IF OBJECT_ID('dbo.Bar_Category_Types', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Bar_Category_Types (
                        CategoryTypeID INT IDENTITY(1,1) PRIMARY KEY,
                        TypeCode VARCHAR(30) NOT NULL UNIQUE,
                        DisplayLabel NVARCHAR(100) NOT NULL,
                        PurchaseUnit VARCHAR(20) NOT NULL DEFAULT 'Bottle',
                        SalesUnit VARCHAR(20) NOT NULL DEFAULT 'Bottle',
                        DisplayOrder INT NOT NULL DEFAULT 0,
                        IsActive BIT NOT NULL DEFAULT 1
                    );

                    INSERT INTO dbo.Bar_Category_Types (TypeCode, DisplayLabel, PurchaseUnit, SalesUnit, DisplayOrder, IsActive)
                    VALUES
                        ('Spirits', N'Spirits (Bottle -> Tot)', 'Bottle', 'Tot', 1, 1),
                        ('Beer', N'Beer (Bottle -> Bottle)', 'Bottle', 'Bottle', 2, 1),
                        ('Wine', N'Wine (Bottle -> Bottle)', 'Bottle', 'Bottle', 3, 1),
                        ('SoftDrink', N'Soft Drink / Mixer (Bottle)', 'Bottle', 'Bottle', 4, 1),
                        ('Snack', N'Bites & Snacks (Packet)', 'Packet', 'Packet', 5, 1),
                        ('Tobacco', N'Tobacco (Packet)', 'Packet', 'Packet', 6, 1);
                END;

                INSERT INTO dbo.Bar_Category_Types (TypeCode, DisplayLabel, PurchaseUnit, SalesUnit, DisplayOrder, IsActive)
                SELECT DISTINCT
                    LTRIM(RTRIM(c.CategoryType)),
                    LTRIM(RTRIM(c.CategoryType)),
                    CASE WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) IN ('snack', 'tobacco') THEN 'Packet' ELSE 'Bottle' END,
                    CASE WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) = 'spirits' THEN 'Tot'
                         WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) IN ('snack', 'tobacco') THEN 'Packet'
                         ELSE 'Bottle' END,
                    ISNULL((SELECT MAX(DisplayOrder) FROM dbo.Bar_Category_Types), 0) + 1,
                    1
                FROM dbo.Bar_Item_Categories c
                WHERE NULLIF(LTRIM(RTRIM(c.CategoryType)), '') IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.Bar_Category_Types t
                      WHERE LOWER(LTRIM(RTRIM(t.TypeCode))) = LOWER(LTRIM(RTRIM(c.CategoryType)))
                  );";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadCategories(string selectCategoryId = null)
        {
            try
            {
                string previousSelection = selectCategoryId ?? ddlCategory.SelectedValue;
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureCategoryTypesTable(conn);

                    string sql = @"
                        SELECT c.CategoryID, c.CategoryName, c.CategoryType,
                               ISNULL(t.PurchaseUnit, CASE WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) IN ('snack','tobacco') THEN 'Packet' ELSE 'Bottle' END) AS PurchaseUnit,
                               ISNULL(t.SalesUnit, CASE WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) = 'spirits' THEN 'Tot'
                                                        WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) IN ('snack','tobacco') THEN 'Packet'
                                                        ELSE 'Bottle' END) AS SalesUnit
                        FROM dbo.Bar_Item_Categories c
                        LEFT JOIN dbo.Bar_Category_Types t ON LOWER(LTRIM(RTRIM(t.TypeCode))) = LOWER(LTRIM(RTRIM(c.CategoryType)))
                        WHERE c.IsActive = 1
                        ORDER BY c.DisplayOrder, c.CategoryName, c.CategoryID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlCategory.DataSource = dt;
                        ddlCategory.DataTextField = "CategoryName";
                        ddlCategory.DataValueField = "CategoryID";
                        ddlCategory.DataBind();

                        if (!string.IsNullOrEmpty(previousSelection) && ddlCategory.Items.FindByValue(previousSelection) != null)
                        {
                            ddlCategory.SelectedValue = previousSelection;
                        }

                        StringBuilder json = new StringBuilder("{");
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (i > 0) json.Append(",");
                            string catId = HttpUtility.JavaScriptStringEncode(dt.Rows[i]["CategoryID"].ToString());
                            string catType = HttpUtility.JavaScriptStringEncode(dt.Rows[i]["CategoryType"]?.ToString() ?? "");
                            string pUnit = HttpUtility.JavaScriptStringEncode(dt.Rows[i]["PurchaseUnit"]?.ToString() ?? "Bottle");
                            string sUnit = HttpUtility.JavaScriptStringEncode(dt.Rows[i]["SalesUnit"]?.ToString() ?? "Bottle");
                            json.Append("\"").Append(catId).Append("\":{")
                                .Append("\"type\":\"").Append(catType).Append("\",")
                                .Append("\"purchaseUnit\":\"").Append(pUnit).Append("\",")
                                .Append("\"salesUnit\":\"").Append(sUnit).Append("\"}");
                        }
                        json.Append("}");
                        hfCategoryTypes.Value = json.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading categories: " + ex.Message, false);
            }
        }

        private void LoadItemsGrid(string filter = null)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    string sql = @"
                        SELECT i.ItemID, i.ItemCode, i.ItemName, c.CategoryName, i.PurchaseUnit, i.SalesUnit,
                               i.BottleVolumeML, i.TotVolumeML,
                               CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle,
                               i.CurrentPurchasePrice, i.CurrentSalesPrice, i.MinStockAlert, i.IsActive
                        FROM dbo.Bar_Items i
                        INNER JOIN dbo.Bar_Item_Categories c ON i.CategoryID = c.CategoryID";

                    if (!string.IsNullOrWhiteSpace(filter))
                    {
                        sql += " WHERE (i.ItemCode LIKE @q OR i.ItemName LIKE @q OR c.CategoryName LIKE @q)";
                    }
                    sql += " ORDER BY c.DisplayOrder, i.ItemName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(filter))
                        {
                            cmd.Parameters.AddWithValue("@q", "%" + filter.Trim() + "%");
                        }

                        conn.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvItems.DataSource = dt;
                        gvItems.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading items: " + ex.Message, false);
            }
        }

        protected void txtFilterSearch_TextChanged(object sender, EventArgs e)
        {
            LoadItemsGrid(txtFilterSearch.Text);
        }

        private void ResolveCategoryUnits(SqlConnection conn, SqlTransaction tx, int categoryId, out string purchaseUnit, out string salesUnit)
        {
            EnsureCategoryTypesTable(conn, tx);

            string categoryType = "";
            string categoryName = "";
            string configuredPurchase = "";
            string configuredSales = "";
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT c.CategoryType, c.CategoryName, t.PurchaseUnit, t.SalesUnit
                FROM dbo.Bar_Item_Categories c
                LEFT JOIN dbo.Bar_Category_Types t ON LOWER(LTRIM(RTRIM(t.TypeCode))) = LOWER(LTRIM(RTRIM(c.CategoryType)))
                WHERE c.CategoryID = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", categoryId);
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        categoryType = rdr["CategoryType"]?.ToString() ?? "";
                        categoryName = rdr["CategoryName"]?.ToString() ?? "";
                        configuredPurchase = rdr["PurchaseUnit"] != DBNull.Value ? rdr["PurchaseUnit"].ToString() : "";
                        configuredSales = rdr["SalesUnit"] != DBNull.Value ? rdr["SalesUnit"].ToString() : "";
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(configuredPurchase) && !string.IsNullOrWhiteSpace(configuredSales))
            {
                purchaseUnit = configuredPurchase;
                salesUnit = configuredSales;
                return;
            }

            if (string.Equals(categoryType, "Spirits", StringComparison.OrdinalIgnoreCase) ||
                (string.IsNullOrWhiteSpace(categoryType) &&
                 (categoryName.IndexOf("Spirit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                  categoryName.IndexOf("Arrack", StringComparison.OrdinalIgnoreCase) >= 0)))
            {
                purchaseUnit = "Bottle";
                salesUnit = "Tot";
            }
            else if (string.Equals(categoryType, "Snack", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(categoryType, "Tobacco", StringComparison.OrdinalIgnoreCase) ||
                     (string.IsNullOrWhiteSpace(categoryType) &&
                      (categoryName.IndexOf("Snack", StringComparison.OrdinalIgnoreCase) >= 0 ||
                       categoryName.IndexOf("Bite", StringComparison.OrdinalIgnoreCase) >= 0 ||
                       categoryName.IndexOf("Tobacco", StringComparison.OrdinalIgnoreCase) >= 0)))
            {
                purchaseUnit = "Packet";
                salesUnit = "Packet";
            }
            else
            {
                purchaseUnit = "Bottle";
                salesUnit = "Bottle";
            }
        }

        protected void btnSaveItem_Click(object sender, EventArgs e)
        {
            if (!CanAccessCurrentBar() ||
                (!string.IsNullOrEmpty(hfSelectedItemID.Value) && !CanEditCurrentBar()))
            {
                ShowMessage("You are not authorized to edit this product.", false);
                return;
            }
            string code = txtItemCode.Text.Trim();
            string name = txtItemName.Text.Trim();

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                ShowMessage("Item Code and Item Name are required.", false);
                return;
            }

            if (!int.TryParse(ddlCategory.SelectedValue, out int categoryId) || categoryId <= 0)
            {
                ShowMessage("Please select a valid category.", false);
                return;
            }

            if (!decimal.TryParse(txtBottleVolume.Text.Trim(), out decimal bVol) || bVol <= 0)
            {
                ShowMessage("Please enter a valid positive bottle volume (ml).", false);
                return;
            }

            if (!int.TryParse(txtMinStock.Text.Trim(), out int minStock) || minStock < 0)
            {
                ShowMessage("Please enter a valid minimum stock warning (0 or greater).", false);
                return;
            }

            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";
            bool isNew = string.IsNullOrEmpty(hfSelectedItemID.Value);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            ResolveCategoryUnits(conn, tx, categoryId, out string purchaseUnit, out string salesUnit);

                            decimal tVol;
                            if (string.Equals(salesUnit, "Tot", StringComparison.OrdinalIgnoreCase))
                            {
                                const decimal StandardTotVolumeML = 25.00m;
                                if (bVol < StandardTotVolumeML)
                                {
                                    ShowMessage("Bottle volume (ml) must be at least 25 ml for Tot-based categories.", false);
                                    tx.Rollback();
                                    return;
                                }
                                tVol = StandardTotVolumeML;
                            }
                            else
                            {
                                tVol = bVol;
                            }

                            int itemId = isNew ? 0 : Convert.ToInt32(hfSelectedItemID.Value);

                            using (SqlCommand cmdDup = new SqlCommand("SELECT COUNT(1) FROM dbo.Bar_Items WHERE ItemCode = @ItemCode AND ItemID <> @ItemID", conn, tx))
                            {
                                cmdDup.Parameters.AddWithValue("@ItemCode", code);
                                cmdDup.Parameters.AddWithValue("@ItemID", itemId);
                                if (Convert.ToInt32(cmdDup.ExecuteScalar()) > 0)
                                {
                                    tx.Rollback();
                                    ShowMessage($"Item Code '{code}' already exists. Please use a unique Item Code.", false);
                                    return;
                                }
                            }

                            if (isNew)
                            {
                                // Insert New Item (prices are assigned when on-charging / receiving stock)
                                string insertSql = @"
                                    INSERT INTO dbo.Bar_Items 
                                    (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
                                    VALUES 
                                    (@ItemCode, @ItemName, @CategoryID, @BottleVolumeML, @TotVolumeML, @PurchaseUnit, @SalesUnit, 0.00, 0.00, @MinStockAlert, 1);
                                    SELECT SCOPE_IDENTITY();";

                                using (SqlCommand cmd = new SqlCommand(insertSql, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@ItemCode", code);
                                    cmd.Parameters.AddWithValue("@ItemName", name);
                                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                                    cmd.Parameters.AddWithValue("@BottleVolumeML", bVol);
                                    cmd.Parameters.AddWithValue("@TotVolumeML", tVol);
                                    cmd.Parameters.AddWithValue("@PurchaseUnit", purchaseUnit);
                                    cmd.Parameters.AddWithValue("@SalesUnit", salesUnit);
                                    cmd.Parameters.AddWithValue("@MinStockAlert", minStock);

                                    itemId = Convert.ToInt32(cmd.ExecuteScalar());
                                }

                                AuditLog(conn, tx, operatorLogin, "ITEM_CREATE",
                                    $"Registered new item {code} - {name} (Bottle: {bVol:0.##} ml, Tot: {tVol:0.##} ml, MinStock: {minStock})");
                            }
                            else
                            {
                                itemId = Convert.ToInt32(hfSelectedItemID.Value);

                                bool isActive = hfEditIsActive.Value != "0";

                                // Update Item registration details and active status (preserve existing batch/master prices)
                                string updateSql = @"
                                    UPDATE dbo.Bar_Items 
                                    SET ItemCode = @ItemCode, ItemName = @ItemName, CategoryID = @CategoryID,
                                        BottleVolumeML = @BottleVolumeML, TotVolumeML = @TotVolumeML,
                                        PurchaseUnit = @PurchaseUnit, SalesUnit = @SalesUnit,
                                        MinStockAlert = @MinStockAlert, IsActive = @IsActive
                                    WHERE ItemID = @ItemID";

                                using (SqlCommand cmd = new SqlCommand(updateSql, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@ItemID", itemId);
                                    cmd.Parameters.AddWithValue("@ItemCode", code);
                                    cmd.Parameters.AddWithValue("@ItemName", name);
                                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                                    cmd.Parameters.AddWithValue("@BottleVolumeML", bVol);
                                    cmd.Parameters.AddWithValue("@TotVolumeML", tVol);
                                    cmd.Parameters.AddWithValue("@PurchaseUnit", purchaseUnit);
                                    cmd.Parameters.AddWithValue("@SalesUnit", salesUnit);
                                    cmd.Parameters.AddWithValue("@MinStockAlert", minStock);
                                    cmd.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
                                    cmd.ExecuteNonQuery();
                                }

                                AuditLog(conn, tx, operatorLogin, "ITEM_UPDATE",
                                    $"Updated item {code} - {name} (Bottle: {bVol:0.##} ml, Tot: {tVol:0.##} ml, MinStock: {minStock}, Active: {isActive})");
                            }

                            tx.Commit();
                            ClearForm();
                            ShowMessage("Item details successfully saved.", true);
                            LoadItemsGrid(txtFilterSearch.Text);
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving item: " + ex.Message, false);
            }
        }

        private void AuditLog(SqlConnection conn, SqlTransaction tx, string login, string action, string details)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.Bar_Audit_Log (OperatorLoginID, ActionType, Details, IPAddress) VALUES (@by, @act, @det, @ip)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@by", login);
                    cmd.Parameters.AddWithValue("@act", action);
                    cmd.Parameters.AddWithValue("@det", details);
                    cmd.Parameters.AddWithValue("@ip", Request.UserHostAddress ?? "127.0.0.1");
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        protected void gvItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditItem")
            {
                if (!CanEditCurrentBar())
                {
                    ShowMessage("Allow Actions permission is required to edit a product.", false);
                    return;
                }
                if (int.TryParse(Convert.ToString(e.CommandArgument), out int itemId) && itemId > 0)
                {
                    LoadItemForEdit(itemId);
                }
                else
                {
                    ShowMessage("Unable to identify the selected item for editing.", false);
                }
            }
            else if (e.CommandName == "DeleteItem")
            {
                if (!CanEditCurrentBar())
                {
                    ShowMessage("Allow Actions permission is required to delete a product.", false);
                    return;
                }
                if (int.TryParse(Convert.ToString(e.CommandArgument), out int itemId) && itemId > 0)
                {
                    DeleteItemIfZeroStock(itemId);
                }
                else
                {
                    ShowMessage("Unable to identify the selected item for deletion.", false);
                }
            }
        }

        protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var edit = e.Row.FindControl("btnEdit") as Button;
                if (edit != null) edit.Visible = CanEditCurrentBar();

                var del = e.Row.FindControl("btnDelete") as Button;
                if (del != null) del.Visible = CanEditCurrentBar();

                object keyVal = gvItems.DataKeys[e.Row.RowIndex]?.Value;
                if (keyVal != null && !string.IsNullOrEmpty(hfSelectedItemID.Value) &&
                    string.Equals(keyVal.ToString(), hfSelectedItemID.Value, StringComparison.Ordinal))
                {
                    e.Row.CssClass = (e.Row.CssClass + " table-warning").Trim();
                }
            }
        }

        private void DeleteItemIfZeroStock(int itemId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlCommand cmdCheck = new SqlCommand("SELECT ISNULL(SUM(RemainingQuantity), 0) FROM dbo.Bar_Stock_Batches WHERE ItemID = @id", conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@id", itemId);
                        decimal availQty = Convert.ToDecimal(cmdCheck.ExecuteScalar() ?? 0m);
                        if (availQty > 0m)
                        {
                            ShowMessage($"Cannot delete this item because available stock quantity is {availQty:N2}.", false);
                            return;
                        }
                    }

                    using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Bar_Items WHERE ItemID = @id", conn))
                    {
                        cmdDel.Parameters.AddWithValue("@id", itemId);
                        cmdDel.ExecuteNonQuery();
                    }
                }

                if (hfSelectedItemID.Value == itemId.ToString())
                {
                    hfSelectedItemID.Value = "";
                }
                LoadItemsGrid();
                ShowMessage("Item deleted successfully.", true);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ShowMessage("Cannot delete this item because it has existing purchase or sales history. You can mark it Inactive instead.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting item: " + ex.Message, false);
            }
        }

        private void LoadItemForEdit(int itemId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Bar_Items WHERE ItemID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", itemId);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string code = Convert.ToString(rdr["ItemCode"]);
                            string name = Convert.ToString(rdr["ItemName"]);

                            hfSelectedItemID.Value = itemId.ToString();
                            txtItemCode.Text = code;
                            txtItemName.Text = name;

                            string catId = Convert.ToString(rdr["CategoryID"]);
                            if (ddlCategory.Items.FindByValue(catId) == null)
                            {
                                LoadInactiveCategoryOption(catId);
                            }
                            if (ddlCategory.Items.FindByValue(catId) != null)
                                ddlCategory.SelectedValue = catId;

                            decimal bVol = rdr["BottleVolumeML"] != DBNull.Value ? Convert.ToDecimal(rdr["BottleVolumeML"]) : 750.00m;
                            int minStock = rdr["MinStockAlert"] != DBNull.Value ? Convert.ToInt32(rdr["MinStockAlert"]) : 5;
                            bool isActive = rdr["IsActive"] == DBNull.Value || Convert.ToBoolean(rdr["IsActive"]);

                            txtBottleVolume.Text = bVol.ToString("0.00");
                            txtMinStock.Text = minStock.ToString();
                            hfEditIsActive.Value = isActive ? "1" : "0";
                            pnlEditStatus.Visible = true;

                            lblFormMode.Text = "Editing Item: " + code;
                            lblFormMode.CssClass = "badge badge-warning text-dark px-2 py-1";
                            btnSaveItem.Text = "Update Product";

                            ShowMessage($"Editing '{code} - {name}'. Update the fields above and click Update Product.", true);
                            LoadItemsGrid(txtFilterSearch.Text);
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "ScrollToProductEditForm",
                                "var card = document.getElementById('productRegistrationCard'); if (card) { card.scrollIntoView({ behavior: 'smooth', block: 'start' }); }", true);
                        }
                        else
                        {
                            ShowMessage("The selected item could not be found.", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading item for editing: " + ex.Message, false);
            }
        }

        private void LoadInactiveCategoryOption(string categoryId)
        {
            if (!int.TryParse(categoryId, out int catId)) return;
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureCategoryTypesTable(conn);
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT c.CategoryName, c.CategoryType,
                               ISNULL(t.PurchaseUnit, CASE WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) IN ('snack','tobacco') THEN 'Packet' ELSE 'Bottle' END) AS PurchaseUnit,
                               ISNULL(t.SalesUnit, CASE WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) = 'spirits' THEN 'Tot'
                                                        WHEN LOWER(LTRIM(RTRIM(c.CategoryType))) IN ('snack','tobacco') THEN 'Packet'
                                                        ELSE 'Bottle' END) AS SalesUnit
                        FROM dbo.Bar_Item_Categories c
                        LEFT JOIN dbo.Bar_Category_Types t ON LOWER(LTRIM(RTRIM(t.TypeCode))) = LOWER(LTRIM(RTRIM(c.CategoryType)))
                        WHERE c.CategoryID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", catId);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                string name = Convert.ToString(rdr["CategoryName"]);
                                string type = Convert.ToString(rdr["CategoryType"]);
                                string pUnit = Convert.ToString(rdr["PurchaseUnit"]);
                                string sUnit = Convert.ToString(rdr["SalesUnit"]);
                                ddlCategory.Items.Add(new ListItem(name + " (Inactive)", categoryId));
                                if (!string.IsNullOrEmpty(hfCategoryTypes.Value) && hfCategoryTypes.Value.EndsWith("}"))
                                {
                                    string prefix = hfCategoryTypes.Value.TrimEnd('}');
                                    string sep = prefix.Length > 1 ? "," : "";
                                    hfCategoryTypes.Value = prefix + sep + "\"" +
                                        HttpUtility.JavaScriptStringEncode(categoryId) + "\":{" +
                                        "\"type\":\"" + HttpUtility.JavaScriptStringEncode(type) + "\"," +
                                        "\"purchaseUnit\":\"" + HttpUtility.JavaScriptStringEncode(pUnit) + "\"," +
                                        "\"salesUnit\":\"" + HttpUtility.JavaScriptStringEncode(sUnit) + "\"}}";
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void ClearForm()
        {
            hfSelectedItemID.Value = "";
            hfEditIsActive.Value = "1";
            pnlEditStatus.Visible = false;
            txtItemCode.Text = "";
            txtItemName.Text = "";
            LoadCategories();
            if (ddlCategory.Items.Count > 0)
                ddlCategory.SelectedIndex = 0;
            txtBottleVolume.Text = "750.00";
            txtMinStock.Text = "5";
            lblFormMode.Text = "Add New Item";
            lblFormMode.CssClass = "badge badge-light text-primary px-2 py-1";
            btnSaveItem.Text = "Save Product";
            lblMessage.Text = "";
            lblMessage.CssClass = "fw-bold d-block mb-3";
        }

        protected void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadItemsGrid(txtFilterSearch.Text);
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = (isSuccess ? "✓ " : "⚠ ") + message;
            lblMessage.CssClass = isSuccess ? "alert alert-success d-block" : "alert alert-danger d-block";
        }

        private void ShowCategoryModalMessage(string message, bool isSuccess)
        {
            lblCategoryModalMsg.Text = (isSuccess ? "✓ " : "⚠ ") + Server.HtmlEncode(message);
            lblCategoryModalMsg.CssClass = isSuccess ? "alert alert-success d-block mb-3" : "alert alert-danger d-block mb-3";
        }

        private int _categoryGridRowCount;

        private void BindCategoriesGrid()
        {
            using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT c.CategoryID, c.CategoryName, c.CategoryType, c.DisplayOrder, c.IsActive,
                       (SELECT COUNT(1) FROM dbo.Bar_Items i WHERE i.CategoryID = c.CategoryID) AS ItemCount
                FROM dbo.Bar_Item_Categories c
                ORDER BY c.DisplayOrder, c.CategoryName, c.CategoryID", conn))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                _categoryGridRowCount = dt.Rows.Count;
                gvCategories.DataSource = dt;
                gvCategories.DataBind();
            }
        }

        protected void gvCategories_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            var btnUp = e.Row.FindControl("btnMoveCatUp") as LinkButton;
            var btnDown = e.Row.FindControl("btnMoveCatDown") as LinkButton;

            if (btnUp != null && e.Row.RowIndex == 0)
            {
                btnUp.Enabled = false;
                btnUp.CssClass += " disabled";
            }
            if (btnDown != null && e.Row.RowIndex >= _categoryGridRowCount - 1)
            {
                btnDown.Enabled = false;
                btnDown.CssClass += " disabled";
            }
        }

        private void LoadCategoryTypeOptions(string selectTypeCode = null)
        {
            string previousSelection = selectTypeCode ?? ddlNewCategoryType.SelectedValue;
            using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
            {
                conn.Open();
                EnsureCategoryTypesTable(conn);
                using (SqlCommand cmd = new SqlCommand("SELECT TypeCode, DisplayLabel FROM dbo.Bar_Category_Types WHERE IsActive = 1 ORDER BY DisplayOrder, DisplayLabel, TypeCode", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlNewCategoryType.DataSource = dt;
                    ddlNewCategoryType.DataTextField = "DisplayLabel";
                    ddlNewCategoryType.DataValueField = "TypeCode";
                    ddlNewCategoryType.DataBind();

                    if (!string.IsNullOrEmpty(previousSelection) && ddlNewCategoryType.Items.FindByValue(previousSelection) != null)
                    {
                        ddlNewCategoryType.SelectedValue = previousSelection;
                    }
                }
            }
        }

        protected void btnManageCategories_Click(object sender, EventArgs e)
        {
            if (!CanEditCurrentBar())
            {
                ShowMessage("Allow Actions permission is required to manage categories.", false);
                return;
            }

            try
            {
                lblCategoryModalMsg.Text = "";
                lblCategoryModalMsg.CssClass = "d-none";
                txtNewCategoryName.Text = "";
                LoadCategoryTypeOptions();
                BindCategoriesGrid();
                pnlCategoryModal.Visible = true;
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading categories: " + ex.Message, false);
            }
        }

        protected void btnCloseCategoryModal_Click(object sender, EventArgs e)
        {
            pnlCategoryModal.Visible = false;
        }

        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (!CanEditCurrentBar())
            {
                ShowCategoryModalMessage("Allow Actions permission is required to add categories.", false);
                return;
            }

            string catName = txtNewCategoryName.Text.Trim();
            string catType = ddlNewCategoryType.SelectedValue;
            if (string.IsNullOrEmpty(catName))
            {
                ShowCategoryModalMessage("Category Name is required.", false);
                return;
            }

            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";

            try
            {
                int savedCategoryId;
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            int? existingId = null;
                            bool existingActive = false;
                            using (SqlCommand cmdCheck = new SqlCommand("SELECT TOP 1 CategoryID, IsActive FROM dbo.Bar_Item_Categories WHERE LOWER(LTRIM(RTRIM(CategoryName))) = LOWER(@name)", conn, tx))
                            {
                                cmdCheck.Parameters.AddWithValue("@name", catName);
                                using (var rdr = cmdCheck.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        existingId = Convert.ToInt32(rdr["CategoryID"]);
                                        existingActive = Convert.ToBoolean(rdr["IsActive"]);
                                    }
                                }
                            }

                            if (existingId.HasValue && existingActive)
                            {
                                tx.Rollback();
                                ShowCategoryModalMessage($"Category '{catName}' already exists.", false);
                                return;
                            }

                            if (existingId.HasValue)
                            {
                                savedCategoryId = existingId.Value;
                                using (SqlCommand cmdReactivate = new SqlCommand("UPDATE dbo.Bar_Item_Categories SET CategoryName = @name, CategoryType = @type, IsActive = 1 WHERE CategoryID = @id", conn, tx))
                                {
                                    cmdReactivate.Parameters.AddWithValue("@id", savedCategoryId);
                                    cmdReactivate.Parameters.AddWithValue("@name", catName);
                                    cmdReactivate.Parameters.AddWithValue("@type", catType);
                                    cmdReactivate.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (SqlCommand cmdInsert = new SqlCommand(@"
                                    INSERT INTO dbo.Bar_Item_Categories (CategoryName, CategoryType, DisplayOrder, IsActive)
                                    VALUES (@name, @type, ISNULL((SELECT MAX(DisplayOrder) FROM dbo.Bar_Item_Categories), 0) + 1, 1);
                                    SELECT SCOPE_IDENTITY();", conn, tx))
                                {
                                    cmdInsert.Parameters.AddWithValue("@name", catName);
                                    cmdInsert.Parameters.AddWithValue("@type", catType);
                                    savedCategoryId = Convert.ToInt32(cmdInsert.ExecuteScalar());
                                }
                            }

                            AuditLog(conn, tx, operatorLogin, "CATEGORY_CREATE", $"Added category '{catName}' ({catType})");
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                txtNewCategoryName.Text = "";
                LoadCategories(savedCategoryId.ToString());
                BindCategoriesGrid();
                ShowCategoryModalMessage($"Category '{catName}' added successfully.", true);
            }
            catch (Exception ex)
            {
                ShowCategoryModalMessage("Error adding category: " + ex.Message, false);
            }
        }

        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleCategory" &&
                e.CommandName != "DeleteCategory" &&
                e.CommandName != "MoveCategoryUp" &&
                e.CommandName != "MoveCategoryDown") return;

            if (!CanEditCurrentBar())
            {
                ShowCategoryModalMessage("Allow Actions permission is required to manage categories.", false);
                return;
            }

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int categoryId) || categoryId <= 0)
            {
                ShowCategoryModalMessage("Invalid category selected.", false);
                return;
            }

            if (e.CommandName == "ToggleCategory")
            {
                ToggleCategoryStatus(categoryId);
            }
            else if (e.CommandName == "DeleteCategory")
            {
                DeleteCategory(categoryId);
            }
            else if (e.CommandName == "MoveCategoryUp")
            {
                MoveCategory(categoryId, -1);
            }
            else if (e.CommandName == "MoveCategoryDown")
            {
                MoveCategory(categoryId, 1);
            }
        }

        private void MoveCategory(int categoryId, int direction)
        {
            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";

            try
            {
                string movedName = "";
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            var rows = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int, string>>();
                            using (SqlCommand cmdList = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Bar_Item_Categories ORDER BY DisplayOrder, CategoryName, CategoryID", conn, tx))
                            using (var rdr = cmdList.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    rows.Add(new System.Collections.Generic.KeyValuePair<int, string>(
                                        Convert.ToInt32(rdr["CategoryID"]),
                                        Convert.ToString(rdr["CategoryName"])));
                                }
                            }

                            int idx = rows.FindIndex(r => r.Key == categoryId);
                            int targetIdx = idx + direction;
                            if (idx < 0 || targetIdx < 0 || targetIdx >= rows.Count)
                            {
                                tx.Rollback();
                                return;
                            }

                            movedName = rows[idx].Value;
                            var tmp = rows[idx];
                            rows[idx] = rows[targetIdx];
                            rows[targetIdx] = tmp;

                            for (int i = 0; i < rows.Count; i++)
                            {
                                using (SqlCommand cmdUpd = new SqlCommand("UPDATE dbo.Bar_Item_Categories SET DisplayOrder = @ord WHERE CategoryID = @id", conn, tx))
                                {
                                    cmdUpd.Parameters.AddWithValue("@ord", i + 1);
                                    cmdUpd.Parameters.AddWithValue("@id", rows[i].Key);
                                    cmdUpd.ExecuteNonQuery();
                                }
                            }

                            AuditLog(conn, tx, operatorLogin, "CATEGORY_REORDER",
                                $"Moved category '{movedName}' {(direction < 0 ? "up" : "down")}");
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                LoadCategories();
                BindCategoriesGrid();
                LoadItemsGrid(txtFilterSearch.Text);
                ShowCategoryModalMessage($"Updated display order for '{movedName}'.", true);
            }
            catch (Exception ex)
            {
                ShowCategoryModalMessage("Error reordering category: " + ex.Message, false);
            }
        }

        private void ToggleCategoryStatus(int categoryId)
        {
            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";

            try
            {
                string catName = "";
                bool newActive = false;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            bool currentActive = true;
                            using (SqlCommand cmdGet = new SqlCommand("SELECT CategoryName, IsActive FROM dbo.Bar_Item_Categories WHERE CategoryID = @id", conn, tx))
                            {
                                cmdGet.Parameters.AddWithValue("@id", categoryId);
                                using (var rdr = cmdGet.ExecuteReader())
                                {
                                    if (!rdr.Read())
                                    {
                                        tx.Rollback();
                                        ShowCategoryModalMessage("Category not found.", false);
                                        return;
                                    }
                                    catName = Convert.ToString(rdr["CategoryName"]);
                                    currentActive = Convert.ToBoolean(rdr["IsActive"]);
                                }
                            }

                            newActive = !currentActive;
                            using (SqlCommand cmdUpd = new SqlCommand("UPDATE dbo.Bar_Item_Categories SET IsActive = @active WHERE CategoryID = @id", conn, tx))
                            {
                                cmdUpd.Parameters.AddWithValue("@id", categoryId);
                                cmdUpd.Parameters.AddWithValue("@active", newActive ? 1 : 0);
                                cmdUpd.ExecuteNonQuery();
                            }

                            AuditLog(conn, tx, operatorLogin,
                                newActive ? "CATEGORY_ACTIVATE" : "CATEGORY_DEACTIVATE",
                                $"{(newActive ? "Activated" : "Deactivated")} category '{catName}'");
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                LoadCategories();
                BindCategoriesGrid();
                ShowCategoryModalMessage(
                    newActive
                        ? $"Category '{catName}' activated and is now visible in the Category dropdown."
                        : $"Category '{catName}' deactivated and hidden from the Category dropdown.",
                    true);
            }
            catch (Exception ex)
            {
                ShowCategoryModalMessage("Error updating category status: " + ex.Message, false);
            }
        }

        private void DeleteCategory(int categoryId)
        {
            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";

            try
            {
                string deletedName = "";
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmdName = new SqlCommand("SELECT CategoryName FROM dbo.Bar_Item_Categories WHERE CategoryID = @id", conn, tx))
                            {
                                cmdName.Parameters.AddWithValue("@id", categoryId);
                                deletedName = Convert.ToString(cmdName.ExecuteScalar());
                            }

                            if (string.IsNullOrEmpty(deletedName))
                            {
                                tx.Rollback();
                                ShowCategoryModalMessage("Category not found.", false);
                                return;
                            }

                            int itemCount = 0;
                            using (SqlCommand cmdCount = new SqlCommand("SELECT COUNT(1) FROM dbo.Bar_Items WHERE CategoryID = @id", conn, tx))
                            {
                                cmdCount.Parameters.AddWithValue("@id", categoryId);
                                itemCount = Convert.ToInt32(cmdCount.ExecuteScalar());
                            }

                            if (itemCount > 0)
                            {
                                tx.Rollback();
                                ShowCategoryModalMessage($"Cannot delete '{deletedName}' because {itemCount} product(s) are assigned to it. Deactivate it instead, or reassign those products first.", false);
                                return;
                            }

                            using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Bar_Item_Categories WHERE CategoryID = @id", conn, tx))
                            {
                                cmdDel.Parameters.AddWithValue("@id", categoryId);
                                cmdDel.ExecuteNonQuery();
                            }

                            AuditLog(conn, tx, operatorLogin, "CATEGORY_DELETE", $"Deleted category '{deletedName}'");
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                LoadCategories();
                BindCategoriesGrid();
                LoadItemsGrid(txtFilterSearch.Text);
                ShowCategoryModalMessage($"Category '{deletedName}' deleted permanently.", true);
            }
            catch (Exception ex)
            {
                ShowCategoryModalMessage("Error deleting category: " + ex.Message, false);
            }
        }

        private void ShowCategoryTypeModalMessage(string message, bool isSuccess)
        {
            lblCategoryTypeModalMsg.Text = (isSuccess ? "✓ " : "⚠ ") + Server.HtmlEncode(message);
            lblCategoryTypeModalMsg.CssClass = isSuccess ? "alert alert-success d-block mb-3" : "alert alert-danger d-block mb-3";
        }

        private void ClearCategoryTypeForm()
        {
            hfSelectedCategoryTypeID.Value = "";
            txtTypeCode.Text = "";
            txtTypeLabel.Text = "";
            if (ddlTypePurchaseUnit.Items.FindByValue("Bottle") != null)
                ddlTypePurchaseUnit.SelectedValue = "Bottle";
            if (ddlTypeSalesUnit.Items.FindByValue("Bottle") != null)
                ddlTypeSalesUnit.SelectedValue = "Bottle";
            lblCategoryTypeFormTitle.Text = "Add New Category Type";
            btnSaveCategoryType.Text = "Add Type";
        }

        private void BindCategoryTypesGrid()
        {
            using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
            {
                conn.Open();
                EnsureCategoryTypesTable(conn);
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT t.CategoryTypeID, t.TypeCode, t.DisplayLabel, t.PurchaseUnit, t.SalesUnit, t.DisplayOrder, t.IsActive,
                           (SELECT COUNT(1) FROM dbo.Bar_Item_Categories c WHERE LOWER(LTRIM(RTRIM(c.CategoryType))) = LOWER(LTRIM(RTRIM(t.TypeCode)))) AS CategoryCount
                    FROM dbo.Bar_Category_Types t
                    ORDER BY t.DisplayOrder, t.DisplayLabel, t.CategoryTypeID", conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvCategoryTypes.DataSource = dt;
                    gvCategoryTypes.DataBind();
                }
            }
        }

        protected void btnManageCategoryTypes_Click(object sender, EventArgs e)
        {
            if (!CanEditCurrentBar())
            {
                ShowCategoryModalMessage("Allow Actions permission is required to manage category types.", false);
                return;
            }

            try
            {
                lblCategoryTypeModalMsg.Text = "";
                lblCategoryTypeModalMsg.CssClass = "d-none";
                ClearCategoryTypeForm();
                BindCategoryTypesGrid();
                pnlCategoryModal.Visible = false;
                pnlCategoryTypeModal.Visible = true;
            }
            catch (Exception ex)
            {
                ShowCategoryModalMessage("Error loading category types: " + ex.Message, false);
            }
        }

        protected void btnCloseCategoryTypeModal_Click(object sender, EventArgs e)
        {
            pnlCategoryTypeModal.Visible = false;
            LoadCategoryTypeOptions();
            BindCategoriesGrid();
            pnlCategoryModal.Visible = true;
        }

        protected void btnClearCategoryType_Click(object sender, EventArgs e)
        {
            ClearCategoryTypeForm();
            lblCategoryTypeModalMsg.Text = "";
            lblCategoryTypeModalMsg.CssClass = "d-none";
        }

        protected void btnSaveCategoryType_Click(object sender, EventArgs e)
        {
            if (!CanEditCurrentBar())
            {
                ShowCategoryTypeModalMessage("Allow Actions permission is required to configure category types.", false);
                return;
            }

            string typeCode = txtTypeCode.Text.Trim();
            string displayLabel = txtTypeLabel.Text.Trim();
            string purchaseUnit = ddlTypePurchaseUnit.SelectedValue;
            string salesUnit = ddlTypeSalesUnit.SelectedValue;

            if (string.IsNullOrEmpty(typeCode) || string.IsNullOrEmpty(displayLabel))
            {
                ShowCategoryTypeModalMessage("Type Code and Display Label are required.", false);
                return;
            }

            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";
            bool isNew = string.IsNullOrEmpty(hfSelectedCategoryTypeID.Value);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureCategoryTypesTable(conn);
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            if (isNew)
                            {
                                int? existingId = null;
                                bool existingActive = false;
                                using (SqlCommand cmdCheck = new SqlCommand("SELECT TOP 1 CategoryTypeID, IsActive FROM dbo.Bar_Category_Types WHERE LOWER(LTRIM(RTRIM(TypeCode))) = LOWER(@code)", conn, tx))
                                {
                                    cmdCheck.Parameters.AddWithValue("@code", typeCode);
                                    using (var rdr = cmdCheck.ExecuteReader())
                                    {
                                        if (rdr.Read())
                                        {
                                            existingId = Convert.ToInt32(rdr["CategoryTypeID"]);
                                            existingActive = Convert.ToBoolean(rdr["IsActive"]);
                                        }
                                    }
                                }

                                if (existingId.HasValue && existingActive)
                                {
                                    tx.Rollback();
                                    ShowCategoryTypeModalMessage($"Category Type '{typeCode}' already exists.", false);
                                    return;
                                }

                                if (existingId.HasValue)
                                {
                                    using (SqlCommand cmdReact = new SqlCommand(@"
                                        UPDATE dbo.Bar_Category_Types
                                        SET TypeCode = @code, DisplayLabel = @label, PurchaseUnit = @pu, SalesUnit = @su, IsActive = 1
                                        WHERE CategoryTypeID = @id", conn, tx))
                                    {
                                        cmdReact.Parameters.AddWithValue("@id", existingId.Value);
                                        cmdReact.Parameters.AddWithValue("@code", typeCode);
                                        cmdReact.Parameters.AddWithValue("@label", displayLabel);
                                        cmdReact.Parameters.AddWithValue("@pu", purchaseUnit);
                                        cmdReact.Parameters.AddWithValue("@su", salesUnit);
                                        cmdReact.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    using (SqlCommand cmdIns = new SqlCommand(@"
                                        INSERT INTO dbo.Bar_Category_Types (TypeCode, DisplayLabel, PurchaseUnit, SalesUnit, DisplayOrder, IsActive)
                                        VALUES (@code, @label, @pu, @su, ISNULL((SELECT MAX(DisplayOrder) FROM dbo.Bar_Category_Types), 0) + 1, 1);", conn, tx))
                                    {
                                        cmdIns.Parameters.AddWithValue("@code", typeCode);
                                        cmdIns.Parameters.AddWithValue("@label", displayLabel);
                                        cmdIns.Parameters.AddWithValue("@pu", purchaseUnit);
                                        cmdIns.Parameters.AddWithValue("@su", salesUnit);
                                        cmdIns.ExecuteNonQuery();
                                    }
                                }

                                AuditLog(conn, tx, operatorLogin, "CATEGORY_TYPE_CREATE",
                                    $"Added category type '{typeCode}' ({purchaseUnit} -> {salesUnit})");
                            }
                            else
                            {
                                int typeId = Convert.ToInt32(hfSelectedCategoryTypeID.Value);
                                using (SqlCommand cmdDup = new SqlCommand("SELECT COUNT(1) FROM dbo.Bar_Category_Types WHERE LOWER(LTRIM(RTRIM(TypeCode))) = LOWER(@code) AND CategoryTypeID <> @id", conn, tx))
                                {
                                    cmdDup.Parameters.AddWithValue("@code", typeCode);
                                    cmdDup.Parameters.AddWithValue("@id", typeId);
                                    if (Convert.ToInt32(cmdDup.ExecuteScalar()) > 0)
                                    {
                                        tx.Rollback();
                                        ShowCategoryTypeModalMessage($"Category Type '{typeCode}' already exists.", false);
                                        return;
                                    }
                                }

                                string oldCode = "";
                                using (SqlCommand cmdOld = new SqlCommand("SELECT TypeCode FROM dbo.Bar_Category_Types WHERE CategoryTypeID = @id", conn, tx))
                                {
                                    cmdOld.Parameters.AddWithValue("@id", typeId);
                                    oldCode = Convert.ToString(cmdOld.ExecuteScalar());
                                }

                                using (SqlCommand cmdUpd = new SqlCommand(@"
                                    UPDATE dbo.Bar_Category_Types
                                    SET TypeCode = @code, DisplayLabel = @label, PurchaseUnit = @pu, SalesUnit = @su
                                    WHERE CategoryTypeID = @id", conn, tx))
                                {
                                    cmdUpd.Parameters.AddWithValue("@id", typeId);
                                    cmdUpd.Parameters.AddWithValue("@code", typeCode);
                                    cmdUpd.Parameters.AddWithValue("@label", displayLabel);
                                    cmdUpd.Parameters.AddWithValue("@pu", purchaseUnit);
                                    cmdUpd.Parameters.AddWithValue("@su", salesUnit);
                                    cmdUpd.ExecuteNonQuery();
                                }

                                if (!string.IsNullOrEmpty(oldCode) && !string.Equals(oldCode, typeCode, StringComparison.OrdinalIgnoreCase))
                                {
                                    using (SqlCommand cmdSyncCat = new SqlCommand("UPDATE dbo.Bar_Item_Categories SET CategoryType = @newCode WHERE LOWER(LTRIM(RTRIM(CategoryType))) = LOWER(@oldCode)", conn, tx))
                                    {
                                        cmdSyncCat.Parameters.AddWithValue("@newCode", typeCode);
                                        cmdSyncCat.Parameters.AddWithValue("@oldCode", oldCode);
                                        cmdSyncCat.ExecuteNonQuery();
                                    }
                                }

                                AuditLog(conn, tx, operatorLogin, "CATEGORY_TYPE_UPDATE",
                                    $"Configured category type '{typeCode}' ({purchaseUnit} -> {salesUnit})");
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

                ClearCategoryTypeForm();
                LoadCategories();
                LoadCategoryTypeOptions(typeCode);
                BindCategoryTypesGrid();
                ShowCategoryTypeModalMessage($"Category Type '{typeCode}' saved.", true);
            }
            catch (Exception ex)
            {
                ShowCategoryTypeModalMessage("Error saving category type: " + ex.Message, false);
            }
        }

        protected void gvCategoryTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ConfigureType" && e.CommandName != "ToggleType" && e.CommandName != "DeleteType") return;

            if (!CanEditCurrentBar())
            {
                ShowCategoryTypeModalMessage("Allow Actions permission is required to manage category types.", false);
                return;
            }

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int typeId) || typeId <= 0)
            {
                ShowCategoryTypeModalMessage("Invalid category type selected.", false);
                return;
            }

            if (e.CommandName == "ConfigureType")
            {
                LoadCategoryTypeForConfigure(typeId);
            }
            else if (e.CommandName == "ToggleType")
            {
                ToggleCategoryTypeStatus(typeId);
            }
            else if (e.CommandName == "DeleteType")
            {
                DeleteCategoryType(typeId);
            }
        }

        private void LoadCategoryTypeForConfigure(int typeId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT CategoryTypeID, TypeCode, DisplayLabel, PurchaseUnit, SalesUnit FROM dbo.Bar_Category_Types WHERE CategoryTypeID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", typeId);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string code = Convert.ToString(rdr["TypeCode"]);
                            hfSelectedCategoryTypeID.Value = typeId.ToString();
                            txtTypeCode.Text = code;
                            txtTypeLabel.Text = Convert.ToString(rdr["DisplayLabel"]);
                            string pu = Convert.ToString(rdr["PurchaseUnit"]);
                            string su = Convert.ToString(rdr["SalesUnit"]);
                            if (ddlTypePurchaseUnit.Items.FindByValue(pu) != null)
                                ddlTypePurchaseUnit.SelectedValue = pu;
                            if (ddlTypeSalesUnit.Items.FindByValue(su) != null)
                                ddlTypeSalesUnit.SelectedValue = su;
                            lblCategoryTypeFormTitle.Text = "Configure Category Type: " + code;
                            btnSaveCategoryType.Text = "Update Type";
                            ShowCategoryTypeModalMessage($"Loaded '{code}' for configuration.", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowCategoryTypeModalMessage("Error loading category type: " + ex.Message, false);
            }
        }

        private void ToggleCategoryTypeStatus(int typeId)
        {
            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";

            try
            {
                string typeCode = "";
                bool newActive = false;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            bool currentActive = true;
                            using (SqlCommand cmdGet = new SqlCommand("SELECT TypeCode, IsActive FROM dbo.Bar_Category_Types WHERE CategoryTypeID = @id", conn, tx))
                            {
                                cmdGet.Parameters.AddWithValue("@id", typeId);
                                using (var rdr = cmdGet.ExecuteReader())
                                {
                                    if (!rdr.Read())
                                    {
                                        tx.Rollback();
                                        ShowCategoryTypeModalMessage("Category type not found.", false);
                                        return;
                                    }
                                    typeCode = Convert.ToString(rdr["TypeCode"]);
                                    currentActive = Convert.ToBoolean(rdr["IsActive"]);
                                }
                            }

                            newActive = !currentActive;
                            using (SqlCommand cmdUpd = new SqlCommand("UPDATE dbo.Bar_Category_Types SET IsActive = @active WHERE CategoryTypeID = @id", conn, tx))
                            {
                                cmdUpd.Parameters.AddWithValue("@id", typeId);
                                cmdUpd.Parameters.AddWithValue("@active", newActive ? 1 : 0);
                                cmdUpd.ExecuteNonQuery();
                            }

                            AuditLog(conn, tx, operatorLogin,
                                newActive ? "CATEGORY_TYPE_ACTIVATE" : "CATEGORY_TYPE_DEACTIVATE",
                                $"{(newActive ? "Activated" : "Deactivated")} category type '{typeCode}'");
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                LoadCategoryTypeOptions();
                BindCategoryTypesGrid();
                ShowCategoryTypeModalMessage(
                    newActive
                        ? $"Category Type '{typeCode}' activated."
                        : $"Category Type '{typeCode}' deactivated and hidden from Category Type dropdown.",
                    true);
            }
            catch (Exception ex)
            {
                ShowCategoryTypeModalMessage("Error updating category type status: " + ex.Message, false);
            }
        }

        private void DeleteCategoryType(int typeId)
        {
            string operatorLogin = Session["Login_ID"]?.ToString() ?? "System";

            try
            {
                string deletedCode = "";
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmdCode = new SqlCommand("SELECT TypeCode FROM dbo.Bar_Category_Types WHERE CategoryTypeID = @id", conn, tx))
                            {
                                cmdCode.Parameters.AddWithValue("@id", typeId);
                                deletedCode = Convert.ToString(cmdCode.ExecuteScalar());
                            }

                            if (string.IsNullOrEmpty(deletedCode))
                            {
                                tx.Rollback();
                                ShowCategoryTypeModalMessage("Category type not found.", false);
                                return;
                            }

                            int catCount = 0;
                            using (SqlCommand cmdCount = new SqlCommand("SELECT COUNT(1) FROM dbo.Bar_Item_Categories WHERE LOWER(LTRIM(RTRIM(CategoryType))) = LOWER(@code)", conn, tx))
                            {
                                cmdCount.Parameters.AddWithValue("@code", deletedCode);
                                catCount = Convert.ToInt32(cmdCount.ExecuteScalar());
                            }

                            if (catCount > 0)
                            {
                                tx.Rollback();
                                ShowCategoryTypeModalMessage($"Cannot delete '{deletedCode}' because {catCount} category/categories use it. Deactivate it instead, or reassign those categories first.", false);
                                return;
                            }

                            using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Bar_Category_Types WHERE CategoryTypeID = @id", conn, tx))
                            {
                                cmdDel.Parameters.AddWithValue("@id", typeId);
                                cmdDel.ExecuteNonQuery();
                            }

                            AuditLog(conn, tx, operatorLogin, "CATEGORY_TYPE_DELETE", $"Deleted category type '{deletedCode}'");
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                if (hfSelectedCategoryTypeID.Value == typeId.ToString())
                {
                    ClearCategoryTypeForm();
                }
                LoadCategories();
                LoadCategoryTypeOptions();
                BindCategoryTypesGrid();
                ShowCategoryTypeModalMessage($"Category Type '{deletedCode}' deleted permanently.", true);
            }
            catch (Exception ex)
            {
                ShowCategoryTypeModalMessage("Error deleting category type: " + ex.Message, false);
            }
        }

        #region Quick Item Search (?mode=quicksearch)

        private void LoadQuickSearchFilters(bool isAdmin)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    ddlQsStation.Items.Clear();
                    if (isAdmin) ddlQsStation.Items.Add(new ListItem("All Stations", "0"));
                    using (SqlCommand cmd = new SqlCommand("SELECT LocationID, StationName FROM dbo.Bar_Locations WHERE IsActive = 1 ORDER BY StationName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ddlQsStation.Items.Add(new ListItem(r["StationName"].ToString(), r["LocationID"].ToString()));
                        }
                    }

                    string currStation = BarDatabaseHelper.GetCurrentOperatorStation() ?? "";
                    ListItem liSt = ddlQsStation.Items.FindByText(currStation);
                    if (liSt != null) ddlQsStation.SelectedValue = liSt.Value;
                    ddlQsStation.Enabled = isAdmin;

                    ddlQsCategory.Items.Clear();
                    ddlQsCategory.Items.Add(new ListItem("All Categories", "0"));
                    using (SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Bar_Item_Categories WHERE IsActive = 1 ORDER BY DisplayOrder, CategoryName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ddlQsCategory.Items.Add(new ListItem(r["CategoryName"].ToString(), r["CategoryID"].ToString()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading quick search filters: " + ex.Message, false);
            }
        }

        protected void ddlQsFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadQuickSearchGrid();
        }

        protected void btnQsRefresh_Click(object sender, EventArgs e)
        {
            LoadQuickSearchGrid();
        }

        protected void btnQsKpiFilter_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;
            string targetMode = (btn != null && !string.IsNullOrEmpty(btn.CommandArgument))
                ? btn.CommandArgument.Trim().ToUpperInvariant()
                : "ALL";
            if (ddlQsStockFilter.Items.FindByValue(targetMode) != null)
            {
                ddlQsStockFilter.SelectedValue = targetMode;
            }
            LoadQuickSearchGrid();
        }

        private void LoadQuickSearchGrid()
        {
            int locId = 0;
            if (ddlQsStation.SelectedItem != null) int.TryParse(ddlQsStation.SelectedValue, out locId);
            int catId = 0;
            if (ddlQsCategory.SelectedItem != null) int.TryParse(ddlQsCategory.SelectedValue, out catId);
            string stockMode = (ddlQsStockFilter.SelectedValue ?? "INSTOCK").Trim().ToUpperInvariant();

            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ItemCode", typeof(string));
                dt.Columns.Add("ItemName", typeof(string));
                dt.Columns.Add("CategoryName", typeof(string));
                dt.Columns.Add("SalesUnit", typeof(string));
                dt.Columns.Add("UnitDisplay", typeof(string));
                dt.Columns.Add("AvailableStock", typeof(decimal));
                dt.Columns.Add("AvailableStockDisplay", typeof(string));
                dt.Columns.Add("MinStockAlert", typeof(int));
                dt.Columns.Add("SellingPrice", typeof(decimal));

                int inStockHealthy = 0, lowStock = 0, outOfStock = 0;
                decimal totalAvailableStock = 0m;
                var stockByUnit = new System.Collections.Generic.Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT i.ItemCode,
                               i.ItemName,
                               c.CategoryName,
                               i.PurchaseUnit,
                               i.SalesUnit,
                               CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle,
                               i.MinStockAlert,
                               ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                       WHERE (@locId = 0 OR b.LocationID = @locId)
                                         AND b.ItemID = i.ItemID
                                         AND b.RemainingQuantity > 0), 0) AS AvailableStock,
                               ISNULL(NULLIF((SELECT TOP 1 b.SellingPricePerSalesUnit FROM dbo.Bar_Stock_Batches b
                                       WHERE (@locId = 0 OR b.LocationID = @locId)
                                         AND b.ItemID = i.ItemID
                                         AND b.RemainingQuantity > 0
                                       ORDER BY b.ReceivedDate, b.BatchID), 0), i.CurrentSalesPrice) AS SellingPrice
                        FROM dbo.Bar_Items i
                        INNER JOIN dbo.Bar_Item_Categories c ON i.CategoryID = c.CategoryID
                        WHERE i.IsActive = 1
                          AND (@catId = 0 OR i.CategoryID = @catId)
                        ORDER BY c.DisplayOrder, i.ItemName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@catId", catId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                decimal avail = Convert.ToDecimal(r["AvailableStock"]);
                                int minAlert = r["MinStockAlert"] == DBNull.Value ? 5 : Convert.ToInt32(r["MinStockAlert"]);

                                if (avail <= 0) outOfStock++;
                                else if (avail <= minAlert) lowStock++;
                                else inStockHealthy++;

                                if (stockMode == "INSTOCK" && avail <= 0) continue;
                                if (stockMode == "HEALTHY" && avail <= minAlert) continue;
                                if (stockMode == "LOW" && (avail <= 0 || avail > minAlert)) continue;
                                if (stockMode == "OUT" && avail > 0) continue;

                                string pUnit = r["PurchaseUnit"].ToString();
                                string sUnit = r["SalesUnit"].ToString();
                                decimal totsPerBottle = Convert.ToDecimal(r["TotsPerBottle"]);
                                string unitDisp = string.Equals(pUnit, sUnit, StringComparison.OrdinalIgnoreCase) ? sUnit : $"{pUnit} -> {sUnit}";

                                string stockDisp = $"{avail:0.##} {sUnit}";
                                if (string.Equals(sUnit, "Tot", StringComparison.OrdinalIgnoreCase) && string.Equals(pUnit, "Bottle", StringComparison.OrdinalIgnoreCase) && totsPerBottle > 1 && avail > 0)
                                {
                                    decimal approxBottles = avail / totsPerBottle;
                                    stockDisp += $" (~{approxBottles:0.#} {pUnit}s)";
                                }

                                totalAvailableStock += avail;
                                if (!string.IsNullOrWhiteSpace(sUnit))
                                {
                                    stockByUnit[sUnit] = stockByUnit.ContainsKey(sUnit) ? (stockByUnit[sUnit] + avail) : avail;
                                }

                                dt.Rows.Add(
                                    r["ItemCode"].ToString(),
                                    r["ItemName"].ToString(),
                                    r["CategoryName"].ToString(),
                                    sUnit,
                                    unitDisp,
                                    avail,
                                    stockDisp,
                                    minAlert,
                                    Convert.ToDecimal(r["SellingPrice"])
                                );
                            }
                        }
                    }
                }

                lblQsTotalItems.Text = dt.Rows.Count.ToString("N0");
                lblQsTotalStockQty.Text = totalAvailableStock.ToString("#,##0.##");
                var unitSummaryList = new System.Collections.Generic.List<string>();
                foreach (var kv in stockByUnit)
                {
                    if (kv.Value > 0 || dt.Rows.Count > 0)
                    {
                        unitSummaryList.Add($"{kv.Value:#,##0.##} {kv.Key}{(kv.Value == 1m ? "" : "s")}");
                    }
                }
                lblQsStockUnitSummary.Text = unitSummaryList.Count > 0 ? string.Join(" • ", unitSummaryList) : "No available stock";
                lblQsInStockCount.Text = inStockHealthy.ToString("N0");
                lblQsLowStockCount.Text = lowStock.ToString("N0");
                lblQsOutOfStockCount.Text = outOfStock.ToString("N0");

                pnlQsKpiAll.Attributes["data-btn"] = btnQsKpiAll.ClientID;
                pnlQsKpiHealthy.Attributes["data-btn"] = btnQsKpiHealthy.ClientID;
                pnlQsKpiLow.Attributes["data-btn"] = btnQsKpiLow.ClientID;
                pnlQsKpiOut.Attributes["data-btn"] = btnQsKpiOut.ClientID;

                pnlQsKpiAll.Style["background-color"] = (stockMode == "ALL" || stockMode == "INSTOCK") ? "#e0f2fe" : "#f8fbfd";
                pnlQsKpiAll.Style["border-width"] = (stockMode == "ALL" || stockMode == "INSTOCK") ? "2px" : "1px";
                pnlQsKpiHealthy.Style["background-color"] = (stockMode == "HEALTHY") ? "#dcfce7" : "#f8fbfd";
                pnlQsKpiHealthy.Style["border-width"] = (stockMode == "HEALTHY") ? "2px" : "1px";
                pnlQsKpiLow.Style["background-color"] = (stockMode == "LOW") ? "#fef3c7" : "#f8fbfd";
                pnlQsKpiLow.Style["border-width"] = (stockMode == "LOW") ? "2px" : "1px";
                pnlQsKpiOut.Style["background-color"] = (stockMode == "OUT") ? "#fee2e2" : "#f8fbfd";
                pnlQsKpiOut.Style["border-width"] = (stockMode == "OUT") ? "2px" : "1px";

                gvQuickSearchResults.DataSource = dt;
                gvQuickSearchResults.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading quick search items: " + ex.Message, false);
            }
        }

        public string GetQuickSearchStatusBadge(decimal availableStock, int minAlert)
        {
            if (availableStock <= 0) return "<span class='badge bg-danger'>Out of Stock</span>";
            if (availableStock <= minAlert) return "<span class='badge bg-warning text-dark'>Low Stock</span>";
            return "<span class='badge bg-success'>In Stock</span>";
        }

        #endregion
    }
}

