using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bar_Purchase_Management : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verify Authentication & Account Status
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }
            if (!PermissionManager.CanAccessUrlForCurrentUser(
                $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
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

                bool isAdjustMode = string.Equals(Request.QueryString["mode"], "adjust", StringComparison.OrdinalIgnoreCase);
                ViewState["IsAdjustMode"] = isAdjustMode;

                txtInvoiceDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtChequeDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                UpdateUIForActiveSystem();
                if (!isAdjustMode)
                {
                    InitInvoiceItemsTable();
                    InitChequesTable();
                    UpdatePaymentPanelVisibility();
                    LoadSuppliers();
                    LoadPurchaseItemsDropdown();
                }
                else
                {
                    LoadAdjustItemsDropdown();
                }
            }
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            bool hasValidStation = !string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);

            bool isAdjustMode = (ViewState["IsAdjustMode"] as bool?) ??
                string.Equals(Request.QueryString["mode"], "adjust", StringComparison.OrdinalIgnoreCase);
            pnlReceiveInvoice.Visible = !isAdjustMode;
            pnlStockAdjustment.Visible = isAdjustMode;
            btnViewOnchargeHistory.Visible = !isAdjustMode;

            lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            if (isAdjustMode)
            {
                lblPageTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                    ? "Senior Sailors' Bar - Breakage, Damage & Stock Adjustment"
                    : "Officers' Bar - Breakage, Damage & Stock Adjustment";
                lblPageSubtitle.Text = "Record beverage breakage, expired items, and physical audit count stock reductions";
            }
            else
            {
                lblPageTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                    ? "Senior Sailors' Bar - Stock Oncharge"
                    : "Officers' Bar - Stock Oncharge";
                lblPageSubtitle.Text = "Receive beverage shipments, supplier invoices, and on-charge stock directly to inventory";
            }

            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser($"Bar_Purchase_Management.aspx?bar={activeSystem}");
            if (!canPerformActions || !hasValidStation)
            {
                btnSavePurchaseInvoice.Enabled = false;
                btnSavePurchaseInvoice.CssClass = "btn btn-secondary btn-lg btn-block w-100 font-weight-bold shadow-sm disabled";
                btnSubmitAdjustment.Enabled = false;
                btnSubmitAdjustment.CssClass = "btn btn-secondary btn-block w-100 font-weight-bold disabled";
            }
            else
            {
                btnSavePurchaseInvoice.Enabled = true;
                btnSavePurchaseInvoice.CssClass = "btn btn-success btn-lg btn-block w-100 font-weight-bold shadow-sm";
                btnSubmitAdjustment.Enabled = true;
                btnSubmitAdjustment.CssClass = "btn btn-warning btn-block w-100 font-weight-bold shadow-sm";
            }

            if (!canPerformActions)
            {
                btnSaveSupplier.Enabled = false;
                btnSaveSupplier.CssClass = "btn btn-secondary btn-sm font-weight-bold disabled";
            }
            else
            {
                btnSaveSupplier.Enabled = true;
                btnSaveSupplier.CssClass = "btn btn-success btn-sm font-weight-bold";
            }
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
            pnlVoidOnchargeModal.Visible = false;
            txtVoidPurchaseReason.Text = "";
            txtVoidPurchasePassword.Text = "";
            lblOnchargeHistoryAlert.Text = "";
            UpdateUIForActiveSystem();
            bool isAdjustMode = (ViewState["IsAdjustMode"] as bool?) ?? false;
            if (!isAdjustMode)
            {
                ClearInvoiceForm();
                LoadSuppliers();
                LoadPurchaseItemsDropdown();
                pnlSelectedPurchaseItems.Visible = false;
                if (pnlOnchargeHistoryModal.Visible) LoadRecentPurchases();
                if (pnlManageSuppliersModal.Visible)
                {
                    lblSupplierModalMessage.Text = "";
                    ResetSupplierForm();
                    LoadSuppliersGrid();
                }
            }
            else
            {
                LoadAdjustItemsDropdown();
                if (pnlAdjustmentHistoryModal.Visible) LoadRecentAdjustments();
            }
        }

        // Direct oncharge enabled: no approval officer strip needed.

        // Navigation tabs removed: Stock Adjustment is accessed directly via ?mode=adjust speed button.

        #region Purchase Invoice Data Loading & Handling

        private void LoadSuppliers(int? preferredSupplierId = null)
        {
            string previousSelected = ddlSupplier.SelectedValue;
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT SupplierID, SupplierName FROM dbo.Bar_Suppliers WHERE IsActive = 1 ORDER BY SupplierName", conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlSupplier.DataSource = dt;
                    ddlSupplier.DataTextField = "SupplierName";
                    ddlSupplier.DataValueField = "SupplierID";
                    ddlSupplier.DataBind();

                    if (ddlSupplier.Items.Count == 0)
                    {
                        ddlSupplier.Items.Add(new ListItem("-- Select Supplier --", "0"));
                    }
                    else
                    {
                        ddlSupplier.Items.Insert(0, new ListItem("-- Select Supplier --", "0"));

                        if (preferredSupplierId.HasValue)
                        {
                            ListItem prefItem = ddlSupplier.Items.FindByValue(preferredSupplierId.Value.ToString());
                            if (prefItem != null)
                            {
                                ddlSupplier.ClearSelection();
                                prefItem.Selected = true;
                            }
                        }
                        else if (!string.IsNullOrEmpty(previousSelected) && previousSelected != "0")
                        {
                            ListItem prevItem = ddlSupplier.Items.FindByValue(previousSelected);
                            if (prevItem != null)
                            {
                                ddlSupplier.ClearSelection();
                                prevItem.Selected = true;
                            }
                        }
                        else
                        {
                            ddlSupplier.SelectedValue = "0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading suppliers: " + ex.Message, "danger");
            }
        }

        private void LoadPurchaseItemsDropdown()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT 
                            i.ItemID, 
                            i.ItemCode, 
                            i.ItemName, 
                            ISNULL(c.CategoryName, '') AS Category,
                            i.PurchaseUnit, 
                            i.SalesUnit, 
                            CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle, 
                            ISNULL(i.CurrentPurchasePrice, 0) AS DefaultCost
                        FROM dbo.Bar_Items i
                        LEFT JOIN dbo.Bar_Item_Categories c ON c.CategoryID = i.CategoryID
                        WHERE i.IsActive = 1
                        ORDER BY i.ItemName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlPurchaseItem.Items.Clear();
                        ddlPurchaseItem.Items.Add(new ListItem("-- Select Item to Add --", "0"));

                        foreach (DataRow r in dt.Rows)
                        {
                            string id = r["ItemID"].ToString();
                            string name = r["ItemName"].ToString();
                            ddlPurchaseItem.Items.Add(new ListItem(name, id));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading beverage items: " + ex.Message, "danger");
            }
        }

        protected void ddlPurchaseItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            int itemId = 0;
            int.TryParse(ddlPurchaseItem.SelectedValue, out itemId);
            if (itemId <= 0)
            {
                txtUnitCost.Text = "";
                txtBatchSellingPrice.Text = "";
                txtReceivedQty.Text = "";
                hfSalesUnitsPerPurchaseUnit.Value = "1";
                lblConversionHint.Text = "Select a beverage item to view unit-to-stock conversion.";
                return;
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT 
                            i.ItemID, 
                            i.ItemName, 
                            ISNULL(c.CategoryName, '') AS Category,
                            i.PurchaseUnit, 
                            i.SalesUnit, 
                            CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle, 
                            ISNULL(i.CurrentPurchasePrice, 0) AS DefaultCost
                        FROM dbo.Bar_Items i
                        LEFT JOIN dbo.Bar_Item_Categories c ON c.CategoryID = i.CategoryID
                        WHERE i.ItemID = @itemId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@itemId", itemId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                decimal cost = Convert.ToDecimal(rdr["DefaultCost"]);
                                string sUnit = rdr["SalesUnit"]?.ToString() ?? "";
                                string cat = rdr["Category"]?.ToString() ?? "";
                                int tots = Convert.ToInt32(rdr["TotsPerBottle"] != DBNull.Value ? rdr["TotsPerBottle"] : 1);

                                string defaultUnit = ResolveDefaultOnchargeUnit(cat, sUnit);
                                if (ddlOnchargeUnit.Items.FindByValue(defaultUnit) != null)
                                    ddlOnchargeUnit.SelectedValue = defaultUnit;

                                hfSalesUnitsPerPurchaseUnit.Value = "1";
                                txtUnitCost.Text = cost > 0 ? cost.ToString("F2") : "";
                                txtBatchSellingPrice.Text = cost > 0
                                    ? Math.Round((cost * 105m) / 100m, 2, MidpointRounding.AwayFromZero).ToString("F2")
                                    : "";
                                txtReceivedQty.Text = "";

                                UpdateOnchargeConversionHint(ddlOnchargeUnit.SelectedValue, tots);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading item details: " + ex.Message, "danger");
            }
        }

        private string ResolveDefaultOnchargeUnit(string category, string currentSalesUnit)
        {
            string c = (category ?? "").ToLowerInvariant();
            if (c.Contains("arrack") || c.Contains("spirit"))
                return "Tot";
            if (c.Contains("beer") || c.Contains("wine") || c.Contains("soft") || c.Contains("water"))
                return "Bottle";
            if (c.Contains("bite") || c.Contains("snack"))
                return "Packet";

            if (string.Equals(currentSalesUnit, "Tot", StringComparison.OrdinalIgnoreCase)) return "Tot";
            if (string.Equals(currentSalesUnit, "Packet", StringComparison.OrdinalIgnoreCase)) return "Packet";
            return "Bottle";
        }

        private void UpdateOnchargeConversionHint(string unit, int totsPerBottle)
        {
            if (string.Equals(unit, "Tot", StringComparison.OrdinalIgnoreCase))
                lblConversionHint.Text = "Stock will be added in Tots (1:1).";
            else if (string.Equals(unit, "Packet", StringComparison.OrdinalIgnoreCase))
                lblConversionHint.Text = "Stock will be added in Packets (1:1).";
            else
                lblConversionHint.Text = "Stock will be added in Bottles (1:1).";
        }

        protected void ddlOnchargeUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            int itemId = 0;
            int.TryParse(ddlPurchaseItem.SelectedValue, out itemId);
            int tots = 1;
            if (itemId > 0)
            {
                try
                {
                    using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT CASE WHEN TotVolumeML > 0 THEN FLOOR(BottleVolumeML / TotVolumeML) ELSE 1 END FROM dbo.Bar_Items WHERE ItemID = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", itemId);
                            object res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value) tots = Convert.ToInt32(res);
                        }
                    }
                }
                catch { }
            }
            UpdateOnchargeConversionHint(ddlOnchargeUnit.SelectedValue, tots);
        }

        private void InitInvoiceItemsTable()
        {
            if (ViewState["InvoiceItemsTable"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ItemID", typeof(int));
                dt.Columns.Add("ItemName", typeof(string));
                dt.Columns.Add("PurchaseUnit", typeof(string));
                dt.Columns.Add("ReceivedQty", typeof(decimal));
                dt.Columns.Add("StockTotsToAdd", typeof(decimal));
                dt.Columns.Add("UnitCost", typeof(decimal));
                dt.Columns.Add("SellingPrice", typeof(decimal));
                dt.Columns.Add("SubTotal", typeof(decimal));

                ViewState["InvoiceItemsTable"] = dt;
            }
            BindInvoiceItemsGrid();
        }

        private void BindInvoiceItemsGrid()
        {
            DataTable dt = ViewState["InvoiceItemsTable"] as DataTable;
            gvInvoiceItems.DataSource = dt;
            gvInvoiceItems.DataBind();

            decimal total = 0;
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    total += Convert.ToDecimal(r["SubTotal"]);
                }
            }
            lblInvoiceGrandTotal.Text = total.ToString("N2");
        }

        protected void btnAddInvoiceItem_Click(object sender, EventArgs e)
        {
            int itemId = 0;
            int.TryParse(ddlPurchaseItem.SelectedValue, out itemId);
            if (itemId <= 0)
            {
                ShowAlert("Please select a beverage item first.", "warning");
                return;
            }

            decimal qty = 0;
            if (!decimal.TryParse(txtReceivedQty.Text.Trim(), out qty) || qty <= 0)
            {
                ShowAlert("Please enter a valid positive quantity received.", "warning");
                return;
            }

            decimal unitCost = 0;
            if (!decimal.TryParse(txtUnitCost.Text.Trim(), out unitCost) || unitCost < 0)
            {
                ShowAlert("Enter a valid purchase cost.", "warning");
                return;
            }
            decimal sellingPrice;
            if (!decimal.TryParse(txtBatchSellingPrice.Text.Trim(), out sellingPrice) || sellingPrice <= 0)
            {
                ShowAlert("Selling price per sales unit must be greater than zero.", "warning");
                return;
            }

            // Fetch item properties for tot conversion
            string itemName = "";
            string purchaseUnit = "";
            string salesUnit = "";
            int totsPerBottle = 1;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ItemName, PurchaseUnit, SalesUnit, CASE WHEN TotVolumeML > 0 THEN FLOOR(BottleVolumeML / TotVolumeML) ELSE 1 END AS TotsPerBottle FROM dbo.Bar_Items WHERE ItemID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", itemId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                itemName = rdr["ItemName"].ToString();
                                purchaseUnit = rdr["PurchaseUnit"]?.ToString() ?? "Bottle";
                                salesUnit = rdr["SalesUnit"]?.ToString() ?? "Bottle";
                                totsPerBottle = Convert.ToInt32(rdr["TotsPerBottle"] != DBNull.Value ? rdr["TotsPerBottle"] : 1);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error fetching item properties: " + ex.Message, "danger");
                return;
            }

            string selectedUnit = ddlOnchargeUnit.SelectedValue;
            if (!string.IsNullOrEmpty(selectedUnit))
            {
                salesUnit = selectedUnit;
                purchaseUnit = selectedUnit;
            }

            decimal stockToAdd = qty;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlCommand cmdUpd = new SqlCommand("UPDATE dbo.Bar_Items SET PurchaseUnit = @pu, SalesUnit = @su WHERE ItemID = @id AND (ISNULL(PurchaseUnit, '') <> @pu OR ISNULL(SalesUnit, '') <> @su)", conn))
                    {
                        cmdUpd.Parameters.AddWithValue("@pu", purchaseUnit);
                        cmdUpd.Parameters.AddWithValue("@su", salesUnit);
                        cmdUpd.Parameters.AddWithValue("@id", itemId);
                        cmdUpd.ExecuteNonQuery();
                    }
                }
            }
            catch { }

            DataTable dt = ViewState["InvoiceItemsTable"] as DataTable;
            if (dt == null)
            {
                InitInvoiceItemsTable();
                dt = ViewState["InvoiceItemsTable"] as DataTable;
            }

            // Check if already in list
            DataRow existing = null;
            foreach (DataRow r in dt.Rows)
            {
                if (Convert.ToInt32(r["ItemID"]) == itemId &&
                    Convert.ToDecimal(r["UnitCost"]) == unitCost &&
                    Convert.ToDecimal(r["SellingPrice"]) == sellingPrice)
                {
                    existing = r;
                    break;
                }
            }

            if (existing != null)
            {
                decimal newQty = Convert.ToDecimal(existing["ReceivedQty"]) + qty;
                decimal newStock = Convert.ToDecimal(existing["StockTotsToAdd"]) + stockToAdd;
                existing["ReceivedQty"] = newQty;
                existing["StockTotsToAdd"] = newStock;
                existing["UnitCost"] = unitCost;
                existing["SellingPrice"] = sellingPrice;
                existing["SubTotal"] = newQty * unitCost;
            }
            else
            {
                DataRow nr = dt.NewRow();
                nr["ItemID"] = itemId;
                nr["ItemName"] = itemName;
                nr["PurchaseUnit"] = purchaseUnit;
                nr["ReceivedQty"] = qty;
                nr["StockTotsToAdd"] = stockToAdd;
                nr["UnitCost"] = unitCost;
                nr["SellingPrice"] = sellingPrice;
                nr["SubTotal"] = qty * unitCost;
                dt.Rows.Add(nr);
            }

            ViewState["InvoiceItemsTable"] = dt;
            BindInvoiceItemsGrid();

            // Reset selection
            ddlPurchaseItem.SelectedValue = "0";
            txtReceivedQty.Text = "";
            txtUnitCost.Text = "";
            txtBatchSellingPrice.Text = "";
            hfSalesUnitsPerPurchaseUnit.Value = "1";
            lblConversionHint.Text = "Select a beverage item to view unit-to-stock conversion.";
        }

        protected void gvInvoiceItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                DataTable dt = ViewState["InvoiceItemsTable"] as DataTable;
                if (dt != null && index >= 0 && index < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(index);
                    ViewState["InvoiceItemsTable"] = dt;
                    BindInvoiceItemsGrid();
                }
            }
        }

        protected void btnClearInvoice_Click(object sender, EventArgs e)
        {
            ClearInvoiceForm();
        }

        private void InitChequesTable()
        {
            if (ViewState["PurchaseChequesTable"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ChequeNo", typeof(string));
                dt.Columns.Add("BankName", typeof(string));
                dt.Columns.Add("ChequeDate", typeof(DateTime));
                dt.Columns.Add("Amount", typeof(decimal));
                ViewState["PurchaseChequesTable"] = dt;
            }
            BindChequesGrid();
        }

        private void BindChequesGrid()
        {
            DataTable dt = ViewState["PurchaseChequesTable"] as DataTable;
            gvPurchaseCheques.DataSource = dt;
            gvPurchaseCheques.DataBind();
            gvPurchaseCheques.Visible = dt != null && dt.Rows.Count > 0;

            decimal sum = 0m;
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    sum += Convert.ToDecimal(r["Amount"]);
                }
            }
            hfAddedChequesTotal.Value = sum.ToString("0.00");
            lblSplitChequeTotal.Text = sum.ToString("N2");
        }

        protected void ddlPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePaymentPanelVisibility();
        }

        private void UpdatePaymentPanelVisibility()
        {
            string mode = ddlPaymentMethod.SelectedValue;
            bool isCheque = string.Equals(mode, "Cheque", StringComparison.OrdinalIgnoreCase);
            bool isMixed = string.Equals(mode, "Mixed", StringComparison.OrdinalIgnoreCase);

            pnlPaymentDetails.Visible = isCheque || isMixed;
            divSplitAmountsRow.Visible = isMixed;
            lblPaymentSectionTitle.Text = isMixed
                ? "Combination Payment (Cash / Cheque / Credit)"
                : "Cheque Payment Details (Single or Multiple Cheques)";

            if (string.IsNullOrWhiteSpace(txtChequeDate.Text))
            {
                txtChequeDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
            BindChequesGrid();
        }

        protected void btnAddCheque_Click(object sender, EventArgs e)
        {
            string chequeNo = (txtChequeNo.Text ?? "").Trim();
            string bankName = (txtChequeBank.Text ?? "").Trim();
            DateTime chequeDate;

            if (string.IsNullOrWhiteSpace(chequeNo))
            {
                ShowAlert("Please enter a Cheque No before adding.", "warning");
                return;
            }
            if (string.IsNullOrWhiteSpace(bankName))
            {
                ShowAlert("Please enter the Bank name for this cheque.", "warning");
                return;
            }
            if (!DateTime.TryParse(txtChequeDate.Text.Trim(), out chequeDate))
            {
                ShowAlert("Please select a valid Cheque Date.", "warning");
                return;
            }

            DataTable dt = ViewState["PurchaseChequesTable"] as DataTable;
            if (dt == null)
            {
                InitChequesTable();
                dt = ViewState["PurchaseChequesTable"] as DataTable;
            }

            decimal chequeAmt = 0m;
            if (string.IsNullOrWhiteSpace(txtChequeAmount.Text))
            {
                decimal invTotal = GetCurrentInvoiceTotal();
                decimal cashPart = 0m;
                decimal creditPart = 0m;
                if (string.Equals(ddlPaymentMethod.SelectedValue, "Mixed", StringComparison.OrdinalIgnoreCase))
                {
                    decimal.TryParse((txtPayCashAmount.Text ?? "").Trim(), out cashPart);
                    decimal.TryParse((txtPayCreditAmount.Text ?? "").Trim(), out creditPart);
                }
                decimal existingCheques = 0m;
                foreach (DataRow r in dt.Rows) existingCheques += Convert.ToDecimal(r["Amount"]);
                chequeAmt = Math.Round(invTotal - cashPart - creditPart - existingCheques, 2, MidpointRounding.AwayFromZero);
                if (chequeAmt <= 0)
                {
                    ShowAlert("Please enter a positive Cheque Amount (Rs.).", "warning");
                    return;
                }
            }
            else if (!decimal.TryParse(txtChequeAmount.Text.Trim(), out chequeAmt) || chequeAmt <= 0)
            {
                ShowAlert("Cheque Amount must be greater than zero.", "warning");
                return;
            }

            foreach (DataRow r in dt.Rows)
            {
                if (string.Equals(Convert.ToString(r["ChequeNo"]).Trim(), chequeNo, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Convert.ToString(r["BankName"]).Trim(), bankName, StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("This Cheque No and Bank is already added to the list.", "warning");
                    return;
                }
            }

            DataRow nr = dt.NewRow();
            nr["ChequeNo"] = chequeNo;
            nr["BankName"] = bankName;
            nr["ChequeDate"] = chequeDate.Date;
            nr["Amount"] = Math.Round(chequeAmt, 2, MidpointRounding.AwayFromZero);
            dt.Rows.Add(nr);
            ViewState["PurchaseChequesTable"] = dt;

            txtChequeNo.Text = "";
            txtChequeBank.Text = "";
            txtChequeAmount.Text = "";
            txtChequeDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            BindChequesGrid();
        }

        protected void gvPurchaseCheques_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveCheque") return;
            int index = -1;
            DataTable dt = ViewState["PurchaseChequesTable"] as DataTable;
            if (dt != null && int.TryParse(Convert.ToString(e.CommandArgument), out index) &&
                index >= 0 && index < dt.Rows.Count)
            {
                dt.Rows.RemoveAt(index);
                ViewState["PurchaseChequesTable"] = dt;
                BindChequesGrid();
            }
        }

        private decimal GetCurrentInvoiceTotal()
        {
            decimal total = 0m;
            DataTable dt = ViewState["InvoiceItemsTable"] as DataTable;
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    total += Convert.ToDecimal(r["SubTotal"]);
                }
            }
            return total;
        }

        private bool TryBuildPaymentBreakdown(decimal invoiceTotal, out string paymentSummary, out DataTable paymentSplits, out string errorMessage)
        {
            paymentSummary = "";
            errorMessage = null;

            paymentSplits = new DataTable();
            paymentSplits.Columns.Add("PaymentType", typeof(string));
            paymentSplits.Columns.Add("Amount", typeof(decimal));
            paymentSplits.Columns.Add("ChequeNo", typeof(string));
            paymentSplits.Columns.Add("BankName", typeof(string));
            paymentSplits.Columns.Add("ChequeDate", typeof(DateTime));

            string mode = ddlPaymentMethod.SelectedValue;

            if (string.Equals(mode, "Cash", StringComparison.OrdinalIgnoreCase))
            {
                paymentSummary = "Cash";
                paymentSplits.Rows.Add("Cash", invoiceTotal, DBNull.Value, DBNull.Value, DBNull.Value);
                return true;
            }

            if (string.Equals(mode, "Credit", StringComparison.OrdinalIgnoreCase))
            {
                paymentSummary = "Credit";
                paymentSplits.Rows.Add("Credit", invoiceTotal, DBNull.Value, DBNull.Value, DBNull.Value);
                return true;
            }

            DataTable gridCheques = ViewState["PurchaseChequesTable"] as DataTable;
            int gridChequeCount = gridCheques != null ? gridCheques.Rows.Count : 0;
            bool hasPendingChequeInput = !string.IsNullOrWhiteSpace(txtChequeNo.Text) ||
                                         !string.IsNullOrWhiteSpace(txtChequeBank.Text) ||
                                         !string.IsNullOrWhiteSpace(txtChequeAmount.Text);

            if (string.Equals(mode, "Cheque", StringComparison.OrdinalIgnoreCase))
            {
                if (gridChequeCount > 0)
                {
                    if (hasPendingChequeInput)
                    {
                        errorMessage = "You have unsaved cheque details typed above. Click <strong>+ Add</strong> to include that cheque, or clear those fields.";
                        return false;
                    }

                    decimal chequeTotal = 0m;
                    foreach (DataRow cr in gridCheques.Rows)
                    {
                        decimal amt = Convert.ToDecimal(cr["Amount"]);
                        chequeTotal += amt;
                        paymentSplits.Rows.Add("Cheque", amt, Convert.ToString(cr["ChequeNo"]), Convert.ToString(cr["BankName"]), Convert.ToDateTime(cr["ChequeDate"]).Date);
                    }
                    if (Math.Abs(chequeTotal - invoiceTotal) > 0.01m)
                    {
                        errorMessage = $"Total of entered cheques (Rs. {chequeTotal:N2}) must match Invoice Total (Rs. {invoiceTotal:N2}).";
                        return false;
                    }
                    paymentSummary = gridChequeCount == 1 ? "Cheque" : $"Cheque ({gridChequeCount} Cheques)";
                    return true;
                }

                string singleNo = (txtChequeNo.Text ?? "").Trim();
                string singleBank = (txtChequeBank.Text ?? "").Trim();
                DateTime singleDate;
                if (string.IsNullOrWhiteSpace(singleNo) || string.IsNullOrWhiteSpace(singleBank) || !DateTime.TryParse(txtChequeDate.Text.Trim(), out singleDate))
                {
                    errorMessage = "Please enter Cheque No, Bank, and Cheque Date.";
                    return false;
                }
                decimal singleAmt = invoiceTotal;
                if (!string.IsNullOrWhiteSpace(txtChequeAmount.Text))
                {
                    if (!decimal.TryParse(txtChequeAmount.Text.Trim(), out singleAmt) || singleAmt <= 0)
                    {
                        errorMessage = "Please enter a valid Cheque Amount.";
                        return false;
                    }
                    if (Math.Abs(singleAmt - invoiceTotal) > 0.01m)
                    {
                        errorMessage = $"Single cheque amount (Rs. {singleAmt:N2}) must equal Invoice Total (Rs. {invoiceTotal:N2}). Use '+ Add' if splitting across multiple cheques.";
                        return false;
                    }
                }
                paymentSplits.Rows.Add("Cheque", invoiceTotal, singleNo, singleBank, singleDate.Date);
                paymentSummary = "Cheque";
                return true;
            }

            if (string.Equals(mode, "Mixed", StringComparison.OrdinalIgnoreCase))
            {
                decimal cashAmt = 0m;
                decimal creditAmt = 0m;
                if (!string.IsNullOrWhiteSpace(txtPayCashAmount.Text))
                {
                    if (!decimal.TryParse(txtPayCashAmount.Text.Trim(), out cashAmt) || cashAmt < 0)
                    {
                        errorMessage = "Enter a valid non-negative Cash amount.";
                        return false;
                    }
                }
                if (!string.IsNullOrWhiteSpace(txtPayCreditAmount.Text))
                {
                    if (!decimal.TryParse(txtPayCreditAmount.Text.Trim(), out creditAmt) || creditAmt < 0)
                    {
                        errorMessage = "Enter a valid non-negative Credit amount.";
                        return false;
                    }
                }

                if (cashAmt > 0)
                    paymentSplits.Rows.Add("Cash", Math.Round(cashAmt, 2, MidpointRounding.AwayFromZero), DBNull.Value, DBNull.Value, DBNull.Value);

                int chequeCountUsed = 0;
                decimal chequeSum = 0m;
                if (gridChequeCount > 0)
                {
                    if (hasPendingChequeInput)
                    {
                        errorMessage = "You have unsaved cheque details typed above. Click <strong>+ Add</strong> to include that cheque, or clear those fields.";
                        return false;
                    }
                    foreach (DataRow cr in gridCheques.Rows)
                    {
                        decimal amt = Convert.ToDecimal(cr["Amount"]);
                        chequeSum += amt;
                        chequeCountUsed++;
                        paymentSplits.Rows.Add("Cheque", amt, Convert.ToString(cr["ChequeNo"]), Convert.ToString(cr["BankName"]), Convert.ToDateTime(cr["ChequeDate"]).Date);
                    }
                }
                else if (hasPendingChequeInput)
                {
                    string cNo = (txtChequeNo.Text ?? "").Trim();
                    string cBank = (txtChequeBank.Text ?? "").Trim();
                    DateTime cDate;
                    if (string.IsNullOrWhiteSpace(cNo) || string.IsNullOrWhiteSpace(cBank) || !DateTime.TryParse(txtChequeDate.Text.Trim(), out cDate))
                    {
                        errorMessage = "Please complete Cheque No, Bank, and Cheque Date for the cheque portion.";
                        return false;
                    }
                    decimal cAmt = 0m;
                    if (string.IsNullOrWhiteSpace(txtChequeAmount.Text))
                    {
                        cAmt = Math.Round(invoiceTotal - cashAmt - creditAmt, 2, MidpointRounding.AwayFromZero);
                        if (cAmt <= 0)
                        {
                            errorMessage = "Remaining balance for cheque is zero or negative. Enter explicit Cheque Amount or adjust Cash/Credit.";
                            return false;
                        }
                    }
                    else if (!decimal.TryParse(txtChequeAmount.Text.Trim(), out cAmt) || cAmt <= 0)
                    {
                        errorMessage = "Enter a valid positive Cheque Amount.";
                        return false;
                    }
                    chequeSum += cAmt;
                    chequeCountUsed = 1;
                    paymentSplits.Rows.Add("Cheque", Math.Round(cAmt, 2, MidpointRounding.AwayFromZero), cNo, cBank, cDate.Date);
                }

                if (creditAmt > 0)
                    paymentSplits.Rows.Add("Credit", Math.Round(creditAmt, 2, MidpointRounding.AwayFromZero), DBNull.Value, DBNull.Value, DBNull.Value);

                decimal allocatedTotal = cashAmt + chequeSum + creditAmt;
                if (paymentSplits.Rows.Count == 0 || allocatedTotal <= 0)
                {
                    errorMessage = "Enter amounts for Cash, Cheque, and/or Credit matching the Invoice Total.";
                    return false;
                }
                if (Math.Abs(allocatedTotal - invoiceTotal) > 0.01m)
                {
                    errorMessage = $"Combination payment total (Rs. {allocatedTotal:N2}) must equal Invoice Total (Rs. {invoiceTotal:N2}).";
                    return false;
                }

                var parts = new List<string>();
                if (cashAmt > 0) parts.Add("Cash");
                if (chequeCountUsed > 0) parts.Add(chequeCountUsed > 1 ? $"Cheque ({chequeCountUsed})" : "Cheque");
                if (creditAmt > 0) parts.Add("Credit");
                paymentSummary = string.Join(" + ", parts);
                return true;
            }

            errorMessage = "Invalid payment method selected.";
            return false;
        }

        private void ClearInvoiceForm()
        {
            txtInvoiceNo.Text = "";
            txtInvoiceRemarks.Text = "";
            if (ddlSupplier.Items.FindByValue("0") != null)
            {
                ddlSupplier.ClearSelection();
                ddlSupplier.SelectedValue = "0";
            }
            if (ddlPaymentMethod.Items.FindByValue("Cash") != null)
            {
                ddlPaymentMethod.ClearSelection();
                ddlPaymentMethod.SelectedValue = "Cash";
            }
            txtPayCashAmount.Text = "";
            txtPayCreditAmount.Text = "";
            txtChequeNo.Text = "";
            txtChequeBank.Text = "";
            txtChequeAmount.Text = "";
            txtChequeDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            DataTable cdt = ViewState["PurchaseChequesTable"] as DataTable;
            if (cdt != null)
            {
                cdt.Rows.Clear();
                ViewState["PurchaseChequesTable"] = cdt;
            }
            UpdatePaymentPanelVisibility();

            DataTable dt = ViewState["InvoiceItemsTable"] as DataTable;
            if (dt != null)
            {
                dt.Rows.Clear();
                ViewState["InvoiceItemsTable"] = dt;
            }
            BindInvoiceItemsGrid();
        }

        private void SubmitPurchaseDirect()
        {
            var items = ViewState["InvoiceItemsTable"] as DataTable;
            DateTime invoiceDate;
            int supplierId;
            if (items == null || items.Rows.Count == 0 ||
                string.IsNullOrWhiteSpace(txtInvoiceNo.Text) ||
                !DateTime.TryParse(txtInvoiceDate.Text, out invoiceDate) ||
                !int.TryParse(ddlSupplier.SelectedValue, out supplierId) || supplierId <= 0)
            {
                ShowAlert("Complete the invoice and its items.", "warning");
                return;
            }

            decimal invoiceTotal = GetCurrentInvoiceTotal();
            if (!TryBuildPaymentBreakdown(invoiceTotal, out string paymentSummary, out DataTable paymentSplits, out string payError))
            {
                ShowAlert(payError, "warning");
                return;
            }

            try
            {
                string bar = BarDatabaseHelper.GetActiveBarSystem();
                using (var conn = BarDatabaseHelper.GetBarConnection(bar))
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                        BarDatabaseHelper.GetCurrentOperatorStation());
                    string reference = BarPurchaseWorkflow.SubmitAndOncharge(bar,
                        Session["NIC_Number"] as string,
                        supplierId, locationId, txtInvoiceNo.Text.Trim(), invoiceDate,
                        paymentSummary, txtInvoiceRemarks.Text.Trim(), items, paymentSplits);
                    ClearInvoiceForm();
                    pnlSelectedPurchaseItems.Visible = false;
                    if (pnlOnchargeHistoryModal.Visible) LoadRecentPurchases();
                    ShowAlert("Stock on-charged directly! Reference <strong>" + Server.HtmlEncode(reference) +
                        "</strong> — inventory batches updated and ready for POS sales.", "success");
                    LoadOnchargeVoucher(null, reference);
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Stock oncharge failed: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnSavePurchaseInvoice_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowAlert("Allow Actions permission is required to oncharge stock.", "danger");
                return;
            }
            SubmitPurchaseDirect();
            return;
        }

        protected void btnViewOnchargeHistory_Click(object sender, EventArgs e)
        {
            lblOnchargeHistoryAlert.Text = "";
            ddlHistoryDateMode.SelectedValue = "All";
            txtHistoryFromDate.Text = "";
            txtHistoryToDate.Text = "";
            txtHistorySearch.Text = "";
            pnlSelectedPurchaseItems.Visible = false;
            LoadRecentPurchases();
            pnlOnchargeHistoryModal.Visible = true;
        }

        protected void btnSearchOnchargeHistory_Click(object sender, EventArgs e)
        {
            lblOnchargeHistoryAlert.Text = "";
            pnlSelectedPurchaseItems.Visible = false;
            LoadRecentPurchases();
        }

        protected void btnResetOnchargeHistory_Click(object sender, EventArgs e)
        {
            lblOnchargeHistoryAlert.Text = "";
            ddlHistoryDateMode.SelectedValue = "All";
            txtHistoryFromDate.Text = "";
            txtHistoryToDate.Text = "";
            txtHistorySearch.Text = "";
            pnlSelectedPurchaseItems.Visible = false;
            LoadRecentPurchases();
        }

        protected void btnCloseOnchargeHistory_Click(object sender, EventArgs e)
        {
            pnlSelectedPurchaseItems.Visible = false;
            pnlOnchargeHistoryModal.Visible = false;
            lblOnchargeHistoryAlert.Text = "";
        }

        protected void gvRecentPurchases_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ApprovalStatus")).Trim();
            bool canVoid = string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase) &&
                           PermissionManager.CanPerformActionsForCurrentUser($"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
            var voidBtn = e.Row.FindControl("btnVoidPurchaseFromHistory") as LinkButton;
            if (voidBtn != null) voidBtn.Visible = canVoid;
        }

        public string GetPurchaseStatusBadgeCss(string status)
        {
            if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase)) return "badge-danger";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase)) return "badge-secondary";
            if (string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase)) return "badge-warning text-dark";
            return "badge-success";
        }

        public string GetPurchaseStatusLabel(string status)
        {
            if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase)) return "Voided";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase)) return "Rejected";
            if (string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase)) return "Pending";
            return "Active";
        }

        protected void gvRecentPurchases_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int purchaseId = 0;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out purchaseId) || purchaseId <= 0)
                return;

            if (e.CommandName == "ViewItems")
            {
                LoadPurchaseLineDetails(purchaseId);
            }
            else if (e.CommandName == "OpenVoucher")
            {
                pnlOnchargeHistoryModal.Visible = false;
                LoadOnchargeVoucher(purchaseId, null);
            }
            else if (e.CommandName == "VoidPurchase")
            {
                OpenVoidOnchargeModal(purchaseId);
            }
        }

        private void ShowOnchargeHistoryAlert(string htmlMessage, string alertType)
        {
            lblOnchargeHistoryAlert.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-2 small' role='alert'>{htmlMessage}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        private void ShowVoidOnchargeModalAlert(string htmlMessage, string alertType)
        {
            lblVoidOnchargeModalAlert.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-2 small' role='alert'>{htmlMessage}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        private void OpenVoidOnchargeModal(int purchaseId)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowOnchargeHistoryAlert("Allow Actions permission is required to void an oncharge transaction.", "danger");
                return;
            }

            try
            {
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());
                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 1
                            p.PurchaseID,
                            p.InvoiceNumber,
                            ISNULL(p.PurchaseReference, '') AS PurchaseReference,
                            p.PurchaseDate,
                            s.SupplierName,
                            p.TotalAmount,
                            ISNULL(p.ApprovalStatus, 'Approved') AS ApprovalStatus
                        FROM dbo.Bar_Purchases p
                        INNER JOIN dbo.Bar_Suppliers s ON p.SupplierID = s.SupplierID
                        WHERE p.PurchaseID = @pid AND p.LocationID = @locId", conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", purchaseId);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowOnchargeHistoryAlert("Oncharge record could not be found at this station.", "warning");
                                return;
                            }

                            string status = Convert.ToString(rdr["ApprovalStatus"]).Trim();
                            if (!string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                            {
                                ShowOnchargeHistoryAlert($"Only active oncharge records can be voided (current status: {Server.HtmlEncode(status)}).", "warning");
                                return;
                            }

                            string refNo = Convert.ToString(rdr["PurchaseReference"]).Trim();
                            hfVoidPurchaseId.Value = purchaseId.ToString();
                            lblVoidPurchaseRef.Text = string.IsNullOrEmpty(refNo) ? ("#" + purchaseId) : refNo;
                            lblVoidPurchaseInvoiceNo.Text = Convert.ToString(rdr["InvoiceNumber"]);
                            lblVoidPurchaseDate.Text = Convert.ToDateTime(rdr["PurchaseDate"]).ToString("yyyy-MM-dd");
                            lblVoidPurchaseSupplier.Text = Convert.ToString(rdr["SupplierName"]);
                            lblVoidPurchaseTotal.Text = Convert.ToDecimal(rdr["TotalAmount"]).ToString("N2");
                        }
                    }
                }

                string loginId = (Session["Login_ID"] as string ?? "").Trim();
                string nic = (Session["NIC_Number"] as string ?? "").Trim();
                lblVoidPurchaseUserLogin.Text = !string.IsNullOrEmpty(loginId) ? loginId : nic;

                txtVoidPurchaseReason.Text = "";
                txtVoidPurchasePassword.Text = "";
                lblVoidOnchargeModalAlert.Text = "";
                pnlVoidOnchargeModal.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "focusVoidPurchaseReason",
                    $"setTimeout(function(){{ var el=document.getElementById('{txtVoidPurchaseReason.ClientID}'); if(el) el.focus(); }}, 40);", true);
            }
            catch (Exception ex)
            {
                ShowOnchargeHistoryAlert("Error loading oncharge record: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnCloseVoidOnchargeModal_Click(object sender, EventArgs e)
        {
            pnlVoidOnchargeModal.Visible = false;
            txtVoidPurchaseReason.Text = "";
            txtVoidPurchasePassword.Text = "";
            lblVoidOnchargeModalAlert.Text = "";
        }

        protected void btnConfirmVoidPurchase_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowVoidOnchargeModalAlert("Allow Actions permission is required to void an oncharge transaction.", "danger");
                return;
            }

            int purchaseId = 0;
            if (!int.TryParse(hfVoidPurchaseId.Value, out purchaseId) || purchaseId <= 0)
            {
                pnlVoidOnchargeModal.Visible = false;
                return;
            }

            string reason = (txtVoidPurchaseReason.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                ShowVoidOnchargeModalAlert("Please enter a void reason.", "warning");
                return;
            }

            string pwd = txtVoidPurchasePassword.Text ?? "";
            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(
                Session["NIC_Number"] as string,
                Session["Login_ID"] as string,
                pwd,
                out pwdError))
            {
                txtVoidPurchasePassword.Text = "";
                ShowVoidOnchargeModalAlert(Server.HtmlEncode(pwdError), "danger");
                return;
            }

            try
            {
                string bar = BarDatabaseHelper.GetActiveBarSystem();
                int locId;
                using (var conn = BarDatabaseHelper.GetBarConnection(bar))
                {
                    conn.Open();
                    locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());
                }

                string reference = BarPurchaseWorkflow.VoidOncharge(
                    bar,
                    purchaseId,
                    locId,
                    Session["NIC_Number"] as string,
                    reason);

                pnlVoidOnchargeModal.Visible = false;
                txtVoidPurchaseReason.Text = "";
                txtVoidPurchasePassword.Text = "";
                lblVoidOnchargeModalAlert.Text = "";
                pnlSelectedPurchaseItems.Visible = false;
                LoadRecentPurchases();
                ShowOnchargeHistoryAlert(
                    $"Oncharge <strong>{Server.HtmlEncode(reference)}</strong> voided, stock batches reversed, and ledger/cashbook updated.",
                    "success");
            }
            catch (Exception ex)
            {
                ShowVoidOnchargeModalAlert("Unable to void oncharge: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnCloseVoucherModal_Click(object sender, EventArgs e)
        {
            pnlOnchargeVoucherModal.Visible = false;
        }

        private void LoadOnchargeVoucher(int? purchaseId, string purchaseReference)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string headerSql = @"
                        SELECT TOP 1
                            p.PurchaseID,
                            p.InvoiceNumber,
                            ISNULL(p.PurchaseReference, '') AS PurchaseReference,
                            p.PurchaseDate,
                            p.CreatedDate,
                            s.SupplierName,
                            p.PaymentMethod,
                            p.TotalAmount,
                            p.OperatorLoginID,
                            ISNULL(p.DecisionOfficerName, '') AS DecisionOfficerName,
                            ISNULL(p.DecisionOfficerOfficialNo, '') AS DecisionOfficerOfficialNo,
                            ISNULL(p.ApprovalStatus, 'Approved') AS ApprovalStatus,
                            ISNULL(p.Remarks, '') AS Remarks
                        FROM dbo.Bar_Purchases p
                        INNER JOIN dbo.Bar_Suppliers s ON p.SupplierID = s.SupplierID
                        WHERE p.LocationID = @locId
                          AND ((@pid IS NOT NULL AND p.PurchaseID = @pid)
                               OR (@pref IS NOT NULL AND p.PurchaseReference = @pref))";

                    int resolvedPurchaseId = 0;
                    using (SqlCommand hcmd = new SqlCommand(headerSql, conn))
                    {
                        hcmd.Parameters.AddWithValue("@locId", locId);
                        hcmd.Parameters.AddWithValue("@pid", purchaseId.HasValue ? (object)purchaseId.Value : DBNull.Value);
                        hcmd.Parameters.AddWithValue("@pref", !string.IsNullOrEmpty(purchaseReference) ? (object)purchaseReference : DBNull.Value);

                        using (SqlDataReader rdr = hcmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Unable to load oncharge voucher details.", "warning");
                                return;
                            }

                            resolvedPurchaseId = Convert.ToInt32(rdr["PurchaseID"]);
                            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                            lblVoucherBarTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                                ? "Senior Sailors' Bar"
                                : "Officers' Bar";
                            lblVoucherStation.Text = BarDatabaseHelper.GetCurrentOperatorStation() ?? "-";

                            string refNo = rdr["PurchaseReference"].ToString();
                            lblVoucherRef.Text = string.IsNullOrEmpty(refNo) ? ("#" + resolvedPurchaseId) : refNo;
                            lblVoucherInvoiceNo.Text = rdr["InvoiceNumber"].ToString();
                            lblVoucherDate.Text = Convert.ToDateTime(rdr["PurchaseDate"]).ToString("yyyy-MM-dd");
                            lblVoucherSupplier.Text = rdr["SupplierName"].ToString();
                            lblVoucherPayment.Text = rdr["PaymentMethod"].ToString();
                            lblVoucherTotal.Text = Convert.ToDecimal(rdr["TotalAmount"]).ToString("N2");

                            string officerName = rdr["DecisionOfficerName"].ToString().Trim();
                            string officerNo = rdr["DecisionOfficerOfficialNo"].ToString().Trim();
                            string opNic = rdr["OperatorLoginID"].ToString().Trim();
                            lblVoucherOperator.Text = !string.IsNullOrEmpty(officerName)
                                ? (string.IsNullOrEmpty(officerNo) ? officerName : (officerNo + " " + officerName))
                                : opNic;

                            object createdObj = rdr["CreatedDate"];
                            lblVoucherTimestamp.Text = (createdObj != DBNull.Value)
                                ? Convert.ToDateTime(createdObj).ToString("yyyy-MM-dd HH:mm")
                                : DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                            string remarks = rdr["Remarks"].ToString().Trim();
                            divVoucherRemarks.Visible = !string.IsNullOrEmpty(remarks);
                            lblVoucherRemarks.Text = Server.HtmlEncode(remarks);

                            string voucherStatus = Convert.ToString(rdr["ApprovalStatus"]).Trim();
                            if (string.Equals(voucherStatus, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                lblVoucherStatusBadge.Text = "VOIDED";
                                lblVoucherStatusBadge.CssClass = "badge badge-danger";
                            }
                            else
                            {
                                lblVoucherStatusBadge.Text = "ONCHARGED TO INVENTORY";
                                lblVoucherStatusBadge.CssClass = "badge badge-success";
                            }
                        }
                    }

                    string itemsSql = @"
                        SELECT
                            i.ItemName,
                            ISNULL(i.PurchaseUnit, '') AS PurchaseUnit,
                            pi.ReceivedQuantity,
                            pi.StockUnitsReceived,
                            pi.UnitCostPrice,
                            pi.SellingPricePerSalesUnit,
                            pi.SubTotal
                        FROM dbo.Bar_Purchase_Items pi
                        INNER JOIN dbo.Bar_Items i ON pi.ItemID = i.ItemID
                        WHERE pi.PurchaseID = @pid
                        ORDER BY pi.PurchaseItemID";

                    using (SqlCommand icmd = new SqlCommand(itemsSql, conn))
                    {
                        icmd.Parameters.AddWithValue("@pid", resolvedPurchaseId);
                        SqlDataAdapter da = new SqlDataAdapter(icmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvVoucherItems.DataSource = dt;
                        gvVoucherItems.DataBind();
                    }

                    BindVoucherPayments(conn, resolvedPurchaseId);

                    pnlOnchargeVoucherModal.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading oncharge voucher details: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void LoadPurchaseLineDetails(int purchaseId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string headerSql = @"
                        SELECT TOP 1 p.InvoiceNumber, ISNULL(p.PurchaseReference, '') AS PurchaseReference, p.PurchaseDate, s.SupplierName
                        FROM dbo.Bar_Purchases p
                        INNER JOIN dbo.Bar_Suppliers s ON p.SupplierID = s.SupplierID
                        WHERE p.PurchaseID = @pid AND p.LocationID = @locId";

                    string headerText = null;
                    using (SqlCommand hcmd = new SqlCommand(headerSql, conn))
                    {
                        hcmd.Parameters.AddWithValue("@pid", purchaseId);
                        hcmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader rdr = hcmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                string refNo = rdr["PurchaseReference"].ToString();
                                string invNo = rdr["InvoiceNumber"].ToString();
                                string supplier = rdr["SupplierName"].ToString();
                                DateTime pDate = Convert.ToDateTime(rdr["PurchaseDate"]);
                                headerText = string.Format("Items for {0} (Invoice: {1} | {2} | {3:yyyy-MM-dd})",
                                    string.IsNullOrEmpty(refNo) ? ("#" + purchaseId) : refNo,
                                    invNo, supplier, pDate);
                            }
                        }
                    }

                    if (headerText == null)
                    {
                        pnlSelectedPurchaseItems.Visible = false;
                        return;
                    }

                    string itemsSql = @"
                        SELECT
                            i.ItemName,
                            ISNULL(i.PurchaseUnit, '') AS PurchaseUnit,
                            pi.ReceivedQuantity,
                            pi.StockUnitsReceived,
                            pi.UnitCostPrice,
                            pi.SellingPricePerSalesUnit,
                            pi.SubTotal
                        FROM dbo.Bar_Purchase_Items pi
                        INNER JOIN dbo.Bar_Items i ON pi.ItemID = i.ItemID
                        INNER JOIN dbo.Bar_Purchases p ON pi.PurchaseID = p.PurchaseID
                        WHERE pi.PurchaseID = @pid AND p.LocationID = @locId
                        ORDER BY pi.PurchaseItemID";

                    using (SqlCommand cmd = new SqlCommand(itemsSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", purchaseId);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        lblSelectedPurchaseHeader.Text = headerText;
                        BindSelectedPurchasePaymentsSummary(conn, purchaseId);
                        gvSelectedPurchaseItems.DataSource = dt;
                        gvSelectedPurchaseItems.DataBind();
                        pnlSelectedPurchaseItems.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading oncharge item details: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private DataTable FetchPurchasePayments(SqlConnection conn, int purchaseId)
        {
            DataTable dt = new DataTable();
            const string sql = @"
                IF OBJECT_ID('dbo.Bar_Purchase_Payments', 'U') IS NOT NULL
                BEGIN
                    SELECT
                        PaymentType,
                        Amount,
                        ISNULL(ChequeNo, '') AS ChequeNo,
                        ISNULL(BankName, '') AS BankName,
                        ChequeDate
                    FROM dbo.Bar_Purchase_Payments
                    WHERE PurchaseID = @pid
                    ORDER BY PurchasePaymentID;
                END
                ELSE
                BEGIN
                    SELECT TOP 0
                        CAST('' AS VARCHAR(20)) AS PaymentType,
                        CAST(0 AS DECIMAL(18,2)) AS Amount,
                        CAST('' AS VARCHAR(100)) AS ChequeNo,
                        CAST('' AS NVARCHAR(150)) AS BankName,
                        CAST(NULL AS DATE) AS ChequeDate;
                END";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@pid", purchaseId);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        private void BindVoucherPayments(SqlConnection conn, int purchaseId)
        {
            DataTable pdt = FetchPurchasePayments(conn, purchaseId);
            bool hasCheque = false;
            foreach (DataRow r in pdt.Rows)
            {
                if (string.Equals(Convert.ToString(r["PaymentType"]), "Cheque", StringComparison.OrdinalIgnoreCase))
                {
                    hasCheque = true;
                    break;
                }
            }

            if (pdt.Rows.Count > 1 || hasCheque)
            {
                pdt.Columns.Add("ChequeDetails", typeof(string));
                foreach (DataRow r in pdt.Rows)
                {
                    string pType = Convert.ToString(r["PaymentType"]);
                    if (string.Equals(pType, "Cheque", StringComparison.OrdinalIgnoreCase))
                    {
                        string cNo = Convert.ToString(r["ChequeNo"]);
                        string bank = Convert.ToString(r["BankName"]);
                        string cDate = r["ChequeDate"] == DBNull.Value ? "-" : Convert.ToDateTime(r["ChequeDate"]).ToString("yyyy-MM-dd");
                        r["ChequeDetails"] = $"Cheque #{cNo} \u00B7 {bank} ({cDate})";
                    }
                    else
                    {
                        r["ChequeDetails"] = "-";
                    }
                }
                gvVoucherPayments.DataSource = pdt;
                gvVoucherPayments.DataBind();
                divVoucherPayments.Visible = true;
            }
            else
            {
                divVoucherPayments.Visible = false;
            }
        }

        private void BindSelectedPurchasePaymentsSummary(SqlConnection conn, int purchaseId)
        {
            DataTable pdt = FetchPurchasePayments(conn, purchaseId);
            if (pdt.Rows.Count == 0)
            {
                divSelectedPurchasePayments.Visible = false;
                lblSelectedPurchasePayments.Text = "";
                return;
            }

            bool hasCheque = false;
            var parts = new List<string>();
            foreach (DataRow r in pdt.Rows)
            {
                string pType = Convert.ToString(r["PaymentType"]);
                decimal amt = Convert.ToDecimal(r["Amount"]);
                if (string.Equals(pType, "Cheque", StringComparison.OrdinalIgnoreCase))
                {
                    hasCheque = true;
                    string cNo = Server.HtmlEncode(Convert.ToString(r["ChequeNo"]));
                    string bank = Server.HtmlEncode(Convert.ToString(r["BankName"]));
                    string cDate = r["ChequeDate"] == DBNull.Value ? "-" : Convert.ToDateTime(r["ChequeDate"]).ToString("yyyy-MM-dd");
                    parts.Add($"Cheque #{cNo} ({bank}, {cDate}): <strong>Rs. {amt:N2}</strong>");
                }
                else
                {
                    parts.Add($"{Server.HtmlEncode(pType)}: <strong>Rs. {amt:N2}</strong>");
                }
            }

            if (pdt.Rows.Count > 1 || hasCheque)
            {
                lblSelectedPurchasePayments.Text = string.Join(" &nbsp;|&nbsp; ", parts);
                divSelectedPurchasePayments.Visible = true;
            }
            else
            {
                divSelectedPurchasePayments.Visible = false;
                lblSelectedPurchasePayments.Text = "";
            }
        }

        private void LoadRecentPurchases()
        {
            string mode = ddlHistoryDateMode.SelectedValue;
            DateTime fromDate = DateTime.MinValue;
            DateTime toDate = DateTime.MinValue;
            bool hasFrom = false;
            bool hasTo = false;

            if (string.Equals(mode, "SingleDate", StringComparison.OrdinalIgnoreCase))
            {
                if (!DateTime.TryParse((txtHistoryFromDate.Text ?? "").Trim(), out fromDate))
                {
                    ShowOnchargeHistoryAlert("Please select a Date to search.", "warning");
                    return;
                }
                hasFrom = true;
                hasTo = true;
                toDate = fromDate;
            }
            else if (string.Equals(mode, "DateRange", StringComparison.OrdinalIgnoreCase))
            {
                bool fromTyped = !string.IsNullOrWhiteSpace(txtHistoryFromDate.Text);
                bool toTyped = !string.IsNullOrWhiteSpace(txtHistoryToDate.Text);
                hasFrom = fromTyped && DateTime.TryParse(txtHistoryFromDate.Text.Trim(), out fromDate);
                hasTo = toTyped && DateTime.TryParse(txtHistoryToDate.Text.Trim(), out toDate);

                if (fromTyped && !hasFrom)
                {
                    ShowOnchargeHistoryAlert("Please enter a valid From Date.", "warning");
                    return;
                }
                if (toTyped && !hasTo)
                {
                    ShowOnchargeHistoryAlert("Please enter a valid To Date.", "warning");
                    return;
                }
                if (!hasFrom && !hasTo)
                {
                    ShowOnchargeHistoryAlert("Please select From Date and/or To Date for the date range.", "warning");
                    return;
                }
                if (hasFrom && hasTo && fromDate.Date > toDate.Date)
                {
                    ShowOnchargeHistoryAlert("From Date cannot be later than To Date.", "warning");
                    return;
                }
            }

            string keyword = (txtHistorySearch.Text ?? "").Trim();

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    var whereParts = new List<string> { "p.LocationID = @locId" };
                    if (hasFrom) whereParts.Add("CAST(p.PurchaseDate AS DATE) >= @fromDate");
                    if (hasTo) whereParts.Add("CAST(p.PurchaseDate AS DATE) <= @toDate");
                    if (!string.IsNullOrEmpty(keyword))
                    {
                        whereParts.Add("(p.InvoiceNumber LIKE @kw OR ISNULL(p.PurchaseReference, '') LIKE @kw OR s.SupplierName LIKE @kw)");
                    }

                    string sql = $@"
                        SELECT TOP 200 
                            p.PurchaseID, 
                            p.InvoiceNumber, 
                            p.PurchaseDate, 
                            s.SupplierName, 
                            p.PaymentMethod, 
                            p.TotalAmount, 
                            p.OperatorLoginID,
                            p.ApprovalStatus,
                            p.PurchaseReference,
                            p.DecisionReason
                        FROM dbo.Bar_Purchases p
                        INNER JOIN dbo.Bar_Suppliers s ON p.SupplierID = s.SupplierID
                        WHERE {string.Join(" AND ", whereParts)}
                        ORDER BY p.PurchaseDate DESC, p.PurchaseID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        if (hasFrom) cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                        if (hasTo) cmd.Parameters.AddWithValue("@toDate", toDate.Date);
                        if (!string.IsNullOrEmpty(keyword)) cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvRecentPurchases.DataSource = dt;
                        gvRecentPurchases.DataBind();

                        decimal activeTotal = 0m;
                        foreach (DataRow r in dt.Rows)
                        {
                            string st = Convert.ToString(r["ApprovalStatus"]).Trim();
                            if (!string.Equals(st, "Voided", StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(st, "Rejected", StringComparison.OrdinalIgnoreCase))
                            {
                                activeTotal += Convert.ToDecimal(r["TotalAmount"]);
                            }
                        }

                        string filterDesc;
                        if (string.Equals(mode, "SingleDate", StringComparison.OrdinalIgnoreCase))
                            filterDesc = $"Date: {fromDate:yyyy-MM-dd}";
                        else if (hasFrom || hasTo)
                            filterDesc = $"Range: {(hasFrom ? fromDate.ToString("yyyy-MM-dd") : "Beginning")} to {(hasTo ? toDate.ToString("yyyy-MM-dd") : "Latest")}";
                        else
                            filterDesc = "Latest to history";

                        if (!string.IsNullOrEmpty(keyword))
                            filterDesc += $" matching '{keyword}'";

                        lblHistorySummary.Text = $"Showing {dt.Rows.Count} record(s) ({filterDesc})";
                        lblHistoryTotal.Text = activeTotal.ToString("N2");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowOnchargeHistoryAlert("Error loading oncharge history: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        #region Supplier CRUD Management

        protected void btnOpenManageSuppliers_Click(object sender, EventArgs e)
        {
            lblSupplierModalMessage.Text = "";
            ResetSupplierForm();
            LoadSuppliersGrid();
            pnlManageSuppliersModal.Visible = true;
        }

        protected void btnCloseManageSuppliers_Click(object sender, EventArgs e)
        {
            pnlManageSuppliersModal.Visible = false;
            ResetSupplierForm();
            lblSupplierModalMessage.Text = "";
        }

        protected void btnCancelSupplierEdit_Click(object sender, EventArgs e)
        {
            lblSupplierModalMessage.Text = "";
            ResetSupplierForm();
        }

        protected void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowSupplierModalAlert("Allow Actions permission is required to add or edit suppliers.", "danger");
                return;
            }

            string supplierName = (txtSupplierName.Text ?? "").Trim();
            string contactPerson = (txtSupplierContactPerson.Text ?? "").Trim();
            string contactNo = (txtSupplierContactNo.Text ?? "").Trim();
            string address = (txtSupplierAddress.Text ?? "").Trim();
            bool isActive = chkSupplierActive.Checked;

            if (string.IsNullOrWhiteSpace(supplierName))
            {
                ShowSupplierModalAlert("Supplier Name is required.", "warning");
                return;
            }

            int editId = 0;
            int.TryParse(hfEditSupplierId.Value, out editId);

            try
            {
                int savedSupplierId = editId;
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    const string dupSql = @"
                        SELECT COUNT(1)
                        FROM dbo.Bar_Suppliers
                        WHERE LOWER(LTRIM(RTRIM(SupplierName))) = LOWER(@name)
                          AND SupplierID <> @id";
                    using (SqlCommand dupCmd = new SqlCommand(dupSql, conn))
                    {
                        dupCmd.Parameters.AddWithValue("@name", supplierName);
                        dupCmd.Parameters.AddWithValue("@id", editId);
                        int dupCount = Convert.ToInt32(dupCmd.ExecuteScalar());
                        if (dupCount > 0)
                        {
                            ShowSupplierModalAlert("A supplier with this name already exists.", "warning");
                            return;
                        }
                    }

                    if (editId <= 0)
                    {
                        const string insertSql = @"
                            INSERT INTO dbo.Bar_Suppliers (SupplierName, ContactPerson, ContactNo, Address, IsActive)
                            OUTPUT INSERTED.SupplierID
                            VALUES (@name, @person, @phone, @addr, @active)";
                        using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", supplierName);
                            cmd.Parameters.AddWithValue("@person", string.IsNullOrEmpty(contactPerson) ? (object)DBNull.Value : contactPerson);
                            cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(contactNo) ? (object)DBNull.Value : contactNo);
                            cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);
                            cmd.Parameters.AddWithValue("@active", isActive);
                            savedSupplierId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    else
                    {
                        const string updateSql = @"
                            UPDATE dbo.Bar_Suppliers
                            SET SupplierName = @name,
                                ContactPerson = @person,
                                ContactNo = @phone,
                                Address = @addr,
                                IsActive = @active
                            WHERE SupplierID = @id";
                        using (SqlCommand cmd = new SqlCommand(updateSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", editId);
                            cmd.Parameters.AddWithValue("@name", supplierName);
                            cmd.Parameters.AddWithValue("@person", string.IsNullOrEmpty(contactPerson) ? (object)DBNull.Value : contactPerson);
                            cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(contactNo) ? (object)DBNull.Value : contactNo);
                            cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);
                            cmd.Parameters.AddWithValue("@active", isActive);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows == 0)
                            {
                                ShowSupplierModalAlert("Selected supplier record was not found.", "warning");
                                LoadSuppliersGrid();
                                return;
                            }
                        }
                    }
                }

                ResetSupplierForm();
                LoadSuppliersGrid();
                LoadSuppliers(isActive ? (int?)savedSupplierId : null);
                if (pnlOnchargeHistoryModal.Visible) LoadRecentPurchases();

                ShowSupplierModalAlert(
                    (editId <= 0 ? "Added supplier " : "Updated supplier ") + "<strong>" + Server.HtmlEncode(supplierName) + "</strong>.",
                    "success");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowSupplierModalAlert("A supplier with this name already exists.", "warning");
            }
            catch (Exception ex)
            {
                ShowSupplierModalAlert("Error saving supplier: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void gvSuppliers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int supplierId = 0;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out supplierId) || supplierId <= 0)
                return;

            if (e.CommandName == "EditSupplier")
            {
                LoadSupplierForEdit(supplierId);
            }
            else if (e.CommandName == "DeleteSupplier")
            {
                if (!PermissionManager.CanPerformActionsForCurrentUser(
                    $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
                {
                    ShowSupplierModalAlert("Allow Actions permission is required to delete suppliers.", "danger");
                    return;
                }
                DeleteOrDeactivateSupplier(supplierId);
            }
        }

        private void LoadSupplierForEdit(int supplierId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT SupplierID, SupplierName, ISNULL(ContactPerson, '') AS ContactPerson, ISNULL(ContactNo, '') AS ContactNo, ISNULL(Address, '') AS Address, IsActive FROM dbo.Bar_Suppliers WHERE SupplierID = @id",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@id", supplierId);
                    conn.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            ShowSupplierModalAlert("Supplier record could not be found.", "warning");
                            return;
                        }

                        hfEditSupplierId.Value = supplierId.ToString();
                        txtSupplierName.Text = rdr["SupplierName"].ToString();
                        txtSupplierContactPerson.Text = rdr["ContactPerson"].ToString();
                        txtSupplierContactNo.Text = rdr["ContactNo"].ToString();
                        txtSupplierAddress.Text = rdr["Address"].ToString();
                        chkSupplierActive.Checked = Convert.ToBoolean(rdr["IsActive"]);

                        lblSupplierFormTitle.Text = "Edit Supplier";
                        btnSaveSupplier.Text = "<i class=\"fas fa-save mr-1\"></i> Update Supplier";
                        btnCancelSupplierEdit.Visible = true;
                        lblSupplierModalMessage.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowSupplierModalAlert("Error loading supplier details: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void DeleteOrDeactivateSupplier(int supplierId)
        {
            try
            {
                string supplierName = "";
                bool isActive = false;
                int purchaseCount = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    using (SqlCommand infoCmd = new SqlCommand(
                        "SELECT SupplierName, IsActive FROM dbo.Bar_Suppliers WHERE SupplierID = @id", conn))
                    {
                        infoCmd.Parameters.AddWithValue("@id", supplierId);
                        using (SqlDataReader rdr = infoCmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowSupplierModalAlert("Supplier record no longer exists.", "warning");
                                LoadSuppliersGrid();
                                return;
                            }
                            supplierName = rdr["SupplierName"].ToString();
                            isActive = Convert.ToBoolean(rdr["IsActive"]);
                        }
                    }

                    using (SqlCommand refCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.Bar_Purchases WHERE SupplierID = @id", conn))
                    {
                        refCmd.Parameters.AddWithValue("@id", supplierId);
                        purchaseCount = Convert.ToInt32(refCmd.ExecuteScalar());
                    }

                    if (purchaseCount == 0)
                    {
                        using (SqlCommand delCmd = new SqlCommand(
                            "DELETE FROM dbo.Bar_Suppliers WHERE SupplierID = @id", conn))
                        {
                            delCmd.Parameters.AddWithValue("@id", supplierId);
                            delCmd.ExecuteNonQuery();
                        }

                        if (hfEditSupplierId.Value == supplierId.ToString())
                            ResetSupplierForm();

                        LoadSuppliersGrid();
                        LoadSuppliers();
                        ShowSupplierModalAlert("Deleted supplier <strong>" + Server.HtmlEncode(supplierName) + "</strong>.", "success");
                    }
                    else if (isActive)
                    {
                        using (SqlCommand deactCmd = new SqlCommand(
                            "UPDATE dbo.Bar_Suppliers SET IsActive = 0 WHERE SupplierID = @id", conn))
                        {
                            deactCmd.Parameters.AddWithValue("@id", supplierId);
                            deactCmd.ExecuteNonQuery();
                        }

                        if (hfEditSupplierId.Value == supplierId.ToString())
                            ResetSupplierForm();

                        LoadSuppliersGrid();
                        LoadSuppliers();
                        ShowSupplierModalAlert(
                            "Supplier <strong>" + Server.HtmlEncode(supplierName) + "</strong> has existing purchase invoices (" + purchaseCount + ") and was marked <strong>Inactive</strong> instead of permanent deletion.",
                            "warning");
                    }
                    else
                    {
                        ShowSupplierModalAlert(
                            "Supplier <strong>" + Server.HtmlEncode(supplierName) + "</strong> is already <strong>Inactive</strong> and cannot be permanently removed because it is linked to " + purchaseCount + " purchase record(s).",
                            "info");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowSupplierModalAlert("Error deleting supplier: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void LoadSuppliersGrid()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT SupplierID, SupplierName, ISNULL(ContactPerson, '') AS ContactPerson, ISNULL(ContactNo, '') AS ContactNo, ISNULL(Address, '') AS Address, IsActive FROM dbo.Bar_Suppliers ORDER BY IsActive DESC, SupplierName ASC",
                    conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvSuppliers.DataSource = dt;
                    gvSuppliers.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowSupplierModalAlert("Error loading suppliers list: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void ResetSupplierForm()
        {
            hfEditSupplierId.Value = "0";
            txtSupplierName.Text = "";
            txtSupplierContactPerson.Text = "";
            txtSupplierContactNo.Text = "";
            txtSupplierAddress.Text = "";
            chkSupplierActive.Checked = true;
            lblSupplierFormTitle.Text = "Add New Supplier";
            btnSaveSupplier.Text = "<i class=\"fas fa-save mr-1\"></i> Save Supplier";
            btnCancelSupplierEdit.Visible = false;
        }

        private void ShowSupplierModalAlert(string message, string alertType)
        {
            lblSupplierModalMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-3' role='alert'>{message}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        #endregion

        #endregion

        #region Breakage, Damage & Stock Adjustments

        private void LoadAdjustItemsDropdown()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = "SELECT ItemID, ItemName, SalesUnit FROM dbo.Bar_Items WHERE IsActive = 1 ORDER BY ItemName";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlAdjustItem.Items.Clear();
                        ddlAdjustItem.Items.Add(new ListItem("-- Select Beverage Item --", "0"));

                        foreach (DataRow r in dt.Rows)
                        {
                            ddlAdjustItem.Items.Add(new ListItem(r["ItemName"].ToString(), r["ItemID"].ToString()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading items for adjustment: " + ex.Message, "danger");
            }
        }

        protected void ddlAdjustItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            int itemId = 0;
            int.TryParse(ddlAdjustItem.SelectedValue, out itemId);
            if (itemId <= 0)
            {
                txtCurrentStockOnHand.Text = "0.00";
                txtAdjustServingUnit.Text = "";
                return;
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT 
                            i.SalesUnit, 
                            ISNULL((SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches
                                    WHERE LocationID = @locId AND ItemID = i.ItemID AND RemainingQuantity > 0), 0) AS CurrentStock
                        FROM dbo.Bar_Items i
                        WHERE i.ItemID = @itemId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@itemId", itemId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                txtAdjustServingUnit.Text = rdr["SalesUnit"]?.ToString() ?? "";
                                decimal stock = Convert.ToDecimal(rdr["CurrentStock"]);
                                txtCurrentStockOnHand.Text = stock.ToString("F2");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error fetching stock balance: " + ex.Message, "danger");
            }
        }

        protected void btnSubmitAdjustment_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Purchase_Management.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowAlert("Allow Actions permission is required for stock adjustments.", "danger");
                return;
            }
            int itemId = 0;
            int.TryParse(ddlAdjustItem.SelectedValue, out itemId);
            if (itemId <= 0)
            {
                ShowAlert("Please select an item first.", "warning");
                return;
            }

            decimal enteredQty = 0;
            if (!decimal.TryParse(txtAdjustQuantity.Text.Trim(), out enteredQty) || enteredQty <= 0)
            {
                ShowAlert("Please enter a valid positive quantity.", "warning");
                return;
            }

            string selectedReason = ddlAdjustReason.SelectedValue;
            if (string.IsNullOrWhiteSpace(selectedReason))
            {
                ShowAlert("Please select a reason for this stock adjustment.", "warning");
                return;
            }

            string reason;
            if (string.Equals(selectedReason, "OTHER", StringComparison.OrdinalIgnoreCase))
            {
                string details = txtAdjustReason.Text.Trim();
                if (string.IsNullOrWhiteSpace(details))
                {
                    divOtherReasonBox.Style["display"] = "block";
                    ShowAlert("Please enter further details under the 'Other' category.", "warning");
                    return;
                }
                reason = "Other: " + details;
            }
            else
            {
                reason = selectedReason;
            }

            bool isAdd = string.Equals(ddlAdjustAction.SelectedValue, "ADD", StringComparison.OrdinalIgnoreCase);
            decimal qtyToApply = isAdd ? Math.Abs(enteredQty) : -Math.Abs(enteredQty);

            string movementType = (selectedReason.StartsWith("Breakage", StringComparison.OrdinalIgnoreCase) ||
                                   selectedReason.StartsWith("Damaged", StringComparison.OrdinalIgnoreCase) ||
                                   selectedReason.StartsWith("Expired", StringComparison.OrdinalIgnoreCase) ||
                                   selectedReason.StartsWith("Spillage", StringComparison.OrdinalIgnoreCase))
                ? "DAMAGE_EXPIRED"
                : "STOCK_ADJUSTMENT";

            if (isAdd && movementType == "DAMAGE_EXPIRED")
            {
                ShowAlert("Breakage, Damage, Expired, or Spillage reasons must use Minus (- Deduct).", "warning");
                return;
            }

            string operatorNic = Session["NIC_Number"] as string;
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    using (SqlTransaction tx = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            BarInventoryService.AdjustStock(conn, tx, locationId, itemId,
                                qtyToApply, movementType, reason, operatorNic);
                            tx.Commit();
                        }
                        catch { tx.Rollback(); throw; }
                    }
                }

                txtAdjustQuantity.Text = "";
                txtAdjustReason.Text = "";
                ddlAdjustReason.SelectedIndex = 0;
                divOtherReasonBox.Style["display"] = "none";
                ddlAdjustItem.SelectedValue = "0";
                txtCurrentStockOnHand.Text = "0.00";
                txtAdjustServingUnit.Text = "";

                if (pnlAdjustmentHistoryModal.Visible) LoadRecentAdjustments();
                ShowAlert((isAdd ? "Added +" : "Deducted -") + enteredQty.ToString("0.##") + " stock successfully (" + Server.HtmlEncode(reason) + ").", "success");
            }
            catch (Exception ex)
            {
                if (string.Equals(ddlAdjustReason.SelectedValue, "OTHER", StringComparison.OrdinalIgnoreCase))
                    divOtherReasonBox.Style["display"] = "block";
                ShowAlert("Error saving stock adjustment: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnViewAdjustmentHistory_Click(object sender, EventArgs e)
        {
            LoadRecentAdjustments();
            pnlAdjustmentHistoryModal.Visible = true;
        }

        protected void btnCloseAdjustmentHistory_Click(object sender, EventArgs e)
        {
            pnlAdjustmentHistoryModal.Visible = false;
        }

        private void LoadRecentAdjustments()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT TOP 50 
                            l.TransactionDate, 
                            i.ItemName, 
                            ISNULL(i.SalesUnit, '') AS SalesUnit,
                            l.MovementType, 
                            l.QtyTotsOrUnits, 
                            l.BalanceStockTotsOrUnits,
                            l.Remarks, 
                            l.OperatorLoginID
                        FROM dbo.Bar_Stock_Ledger l
                        INNER JOIN dbo.Bar_Items i ON l.ItemID = i.ItemID
                        WHERE l.LocationID = @locId AND l.MovementType IN ('DAMAGE_EXPIRED', 'STOCK_ADJUSTMENT')
                        ORDER BY l.LedgerID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvRecentAdjustments.DataSource = dt;
                        gvRecentAdjustments.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading recent adjustments: " + ex.Message, "danger");
            }
        }

        #endregion

        private void ShowAlert(string message, string alertType)
        {
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{message}<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }
    }
}

