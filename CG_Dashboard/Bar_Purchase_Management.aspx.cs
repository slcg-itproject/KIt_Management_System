using System;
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
                UpdateUIForActiveSystem();
                if (!isAdjustMode)
                {
                    InitInvoiceItemsTable();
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
            UpdateUIForActiveSystem();
            bool isAdjustMode = (ViewState["IsAdjustMode"] as bool?) ?? false;
            if (!isAdjustMode)
            {
                ClearInvoiceForm();
                LoadSuppliers();
                LoadPurchaseItemsDropdown();
                pnlSelectedPurchaseItems.Visible = false;
                if (pnlOnchargeHistoryModal.Visible) LoadRecentPurchases();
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

        private void LoadSuppliers()
        {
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
                        ddlSupplier.Items.Add(new ListItem("Default Naval / Coast Guard Supplier", "1"));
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
                            i.PurchaseUnit, 
                            i.SalesUnit, 
                            CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle, 
                            ISNULL(i.CurrentPurchasePrice, 0) AS DefaultCost
                        FROM dbo.Bar_Items i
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
                            string code = r["ItemCode"].ToString();
                            string name = r["ItemName"].ToString();
                            string pUnit = r["PurchaseUnit"].ToString();
                            decimal cost = Convert.ToDecimal(r["DefaultCost"]);
                            string itemText = cost > 0
                                ? $"{name} ({code} · {pUnit} @ Rs. {cost:N2})"
                                : $"{name} ({code} · Unit: {pUnit})";
                            ddlPurchaseItem.Items.Add(new ListItem(itemText, id));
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
                            i.PurchaseUnit, 
                            i.SalesUnit, 
                            CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle, 
                            ISNULL(i.CurrentPurchasePrice, 0) AS DefaultCost
                        FROM dbo.Bar_Items i
                        WHERE i.ItemID = @itemId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@itemId", itemId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                decimal cost = Convert.ToDecimal(rdr["DefaultCost"]);
                                string pUnit = rdr["PurchaseUnit"]?.ToString() ?? "";
                                string sUnit = rdr["SalesUnit"]?.ToString() ?? "";
                                int tots = Convert.ToInt32(rdr["TotsPerBottle"] != DBNull.Value ? rdr["TotsPerBottle"] : 1);
                                int unitsPerPurchase = (sUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase) &&
                                                        pUnit.Equals("Bottle", StringComparison.OrdinalIgnoreCase) &&
                                                        tots > 0) ? tots : 1;

                                hfSalesUnitsPerPurchaseUnit.Value = unitsPerPurchase.ToString();
                                txtUnitCost.Text = cost > 0 ? cost.ToString("F2") : "";
                                txtBatchSellingPrice.Text = cost > 0
                                    ? Math.Round((cost / unitsPerPurchase) * 1.05m, 2, MidpointRounding.AwayFromZero).ToString("F2")
                                    : "";
                                txtReceivedQty.Text = "";

                                if (sUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase))
                                {
                                    lblConversionHint.Text = $"1 Bottle converts to {tots} Tots in inventory stock.";
                                }
                                else
                                {
                                    lblConversionHint.Text = $"Stock is maintained in {sUnit}s.";
                                }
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

            decimal stockToAdd = qty;
            if (salesUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase))
            {
                stockToAdd = qty * totsPerBottle;
            }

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

        private void ClearInvoiceForm()
        {
            txtInvoiceNo.Text = "";
            txtInvoiceRemarks.Text = "";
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
                        ddlPaymentMethod.SelectedValue, txtInvoiceRemarks.Text.Trim(), items);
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
            pnlSelectedPurchaseItems.Visible = false;
            LoadRecentPurchases();
            pnlOnchargeHistoryModal.Visible = true;
        }

        protected void btnCloseOnchargeHistory_Click(object sender, EventArgs e)
        {
            pnlSelectedPurchaseItems.Visible = false;
            pnlOnchargeHistoryModal.Visible = false;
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

        private void LoadRecentPurchases()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT TOP 20 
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
                        WHERE p.LocationID = @locId
                        ORDER BY p.PurchaseID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvRecentPurchases.DataSource = dt;
                        gvRecentPurchases.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading recent purchases: " + ex.Message, "danger");
            }
        }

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

