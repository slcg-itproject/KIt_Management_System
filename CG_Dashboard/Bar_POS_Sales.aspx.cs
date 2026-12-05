using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bar_POS_Sales : System.Web.UI.Page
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
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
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
                LoadAvailablePrinters();
                InitCartTable();
                LoadCategories();
                LoadItemsByCategory();
                LoadTodaySales();

                if (string.IsNullOrEmpty(txtBillDate.Text))
                {
                    txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                }
                txtBillDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
                UpdateBillDateDisplay();
                FocusInitialCustomerInput();
            }
        }

        private void FocusControlByClientId(Control ctrl, bool selectText = false)
        {
            if (ctrl == null || !ctrl.Visible) return;
            string script = selectText
                ? $"setTimeout(function(){{ var el=document.getElementById('{ctrl.ClientID}'); if(el && !el.disabled){{ el.focus(); if(el.select) el.select(); }} }}, 40);"
                : $"setTimeout(function(){{ var el=document.getElementById('{ctrl.ClientID}'); if(el && !el.disabled){{ el.focus(); }} }}, 40);";
            ScriptManager.RegisterStartupScript(this, GetType(), "posFocus_" + ctrl.ClientID, script, true);
        }

        private void FocusInitialCustomerInput()
        {
            if (rblCustomerType.SelectedValue == "DirectCash")
            {
                FocusControlByClientId(txtCashCustomerName, true);
            }
            else
            {
                FocusControlByClientId(txtCustomerSearch, false);
            }
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            bool hasValidStation = !string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);

            lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            lblPageTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                ? "Senior Sailors' Bar - Daily POS Sales Entry"
                : "Officers' Bar - Daily POS Sales Entry";

            // Enforce station validity
            if (!hasValidStation)
            {
                btnProcessSale.Enabled = false;
                btnAddToCart.Enabled = false;
                ShowAlert("<strong>Station Unresolved:</strong> Your user account is not currently assigned to a verified Coast Guard Station. POS sales transactions are disabled until your station is assigned.", "warning");
                return;
            }

            // Enforce Allow Actions permission check
            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser($"Bar_POS_Sales.aspx?bar={activeSystem}");
            if (!canPerformActions)
            {
                btnProcessSale.Enabled = false;
                btnProcessSale.CssClass = "btn btn-secondary btn-lg btn-block w-100 font-weight-bold shadow-sm disabled";
                btnProcessSale.ToolTip = "Allow Actions permission required to complete and issue receipts.";
                ShowAlert("<strong>Read-Only Access:</strong> You have viewing permission, but you are not authorized to process or issue sales transactions.", "info");
            }
            else
            {
                btnProcessSale.Enabled = true;
                btnProcessSale.CssClass = "btn btn-primary btn-lg btn-block w-100 font-weight-bold shadow-sm";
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
            ClearCart();
            ResetCustomerInfo();
            LoadCategories();
            LoadItemsByCategory();
            LoadTodaySales();
        }

        #region POS Printer Configuration

        private void LoadAvailablePrinters()
        {
            try
            {
                ddlPosPrinters.Items.Clear();

                string defaultPrinter = "";
                try
                {
                    PrinterSettings ps = new PrinterSettings();
                    defaultPrinter = ps.PrinterName;
                }
                catch { }

                if (PrinterSettings.InstalledPrinters.Count == 0)
                {
                    ListItem noneItem = new ListItem("-- No Printers Installed / Found --", "");
                    ddlPosPrinters.Items.Add(noneItem);
                    return;
                }

                string savedPrinter = Session["SelectedPosPrinter"] as string;

                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    bool isDefault = !string.IsNullOrEmpty(defaultPrinter) &&
                                     string.Equals(printer, defaultPrinter, StringComparison.OrdinalIgnoreCase);
                    string displayName = isDefault ? $"{printer} (Default Windows Printer)" : printer;

                    ddlPosPrinters.Items.Add(new ListItem(displayName, printer));
                }

                // Restore saved printer from session or default to system default
                string targetToSelect = !string.IsNullOrEmpty(savedPrinter) ? savedPrinter : defaultPrinter;
                if (!string.IsNullOrEmpty(targetToSelect))
                {
                    if (ddlPosPrinters.Items.FindByValue(targetToSelect) != null)
                    {
                        ddlPosPrinters.SelectedValue = targetToSelect;
                    }
                }

                string savedWidth = Session["SelectedThermalPaperSize"] as string;
                if (!string.IsNullOrEmpty(savedWidth) && ddlThermalPaperSize.Items.FindByValue(savedWidth) != null)
                {
                    ddlThermalPaperSize.SelectedValue = savedWidth;
                }
            }
            catch (Exception ex)
            {
                ddlPosPrinters.Items.Clear();
                ddlPosPrinters.Items.Add(new ListItem("Error detecting printers: " + ex.Message, ""));
            }
        }

        protected void ddlPosPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedPosPrinter"] = ddlPosPrinters.SelectedValue;
        }

        protected void ddlThermalPaperSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedThermalPaperSize"] = ddlThermalPaperSize.SelectedValue;
        }

        #endregion

        #region Bill Date Selection & Validation

        protected void txtBillDate_TextChanged(object sender, EventArgs e)
        {
            UpdateBillDateDisplay();
        }

        private void UpdateBillDateDisplay()
        {
            DateTime bDate;
            if (DateTime.TryParse(txtBillDate.Text.Trim(), out bDate))
            {
                if (bDate.Date > DateTime.Today)
                {
                    txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    bDate = DateTime.Today;
                    ShowAlert("<strong>Validation Notice:</strong> Future transaction dates are not permitted. Bill Date has been reset to today.", "warning");
                }
                else if (bDate.Date < DateTime.Today.AddDays(-365))
                {
                    txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    bDate = DateTime.Today;
                    ShowAlert("<strong>Validation Notice:</strong> Selected date cannot be more than 1 year in the past. Date reset to today.", "warning");
                }

                if (bDate.Date == DateTime.Today)
                {
                    lblBillDateBadge.Text = "Today's Date";
                    lblBillDateBadge.CssClass = "badge badge-success px-2 py-1";
                }
                else
                {
                    int daysAgo = (DateTime.Today - bDate.Date).Days;
                    lblBillDateBadge.Text = $"Delayed Entry ({daysAgo} day{(daysAgo > 1 ? "s" : "")} ago)";
                    lblBillDateBadge.CssClass = "badge badge-warning text-dark px-2 py-1";
                }

                lblSummaryBillDate.Text = bDate.ToString("dd-MMM-yyyy (dddd)");
            }
            else
            {
                txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                lblBillDateBadge.Text = "Today's Date";
                lblBillDateBadge.CssClass = "badge badge-success px-2 py-1";
                lblSummaryBillDate.Text = DateTime.Today.ToString("dd-MMM-yyyy (dddd)");
            }
        }

        #endregion

        #region Customer Handling & Verification

        protected void rblCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ctype = rblCustomerType.SelectedValue;
            if (ctype == "MonthlyAccount")
            {
                pnlCustomerSearch.Visible = true;
                pnlCashCustomer.Visible = false;
                pnlCashCalculation.Visible = false;
                lblSecondKpiTitle.Text = "Month Bill";
                ResetCustomerInfo();
                FocusControlByClientId(txtCustomerSearch, false);
            }
            else // DirectCash
            {
                pnlCustomerSearch.Visible = false;
                pnlCashCustomer.Visible = true;
                pnlCashCalculation.Visible = true;
                lblSecondKpiTitle.Text = "Month Bill";
                ResetCustomerInfo();
                FocusControlByClientId(txtCashCustomerName, true);
            }
        }

        protected void btnClearCustomer_Click(object sender, EventArgs e)
        {
            ResetCustomerInfo();
            FocusInitialCustomerInput();
        }

        protected void btnShowTodaySales_Click(object sender, EventArgs e)
        {
            LoadTodaySales();
            pnlTodaySalesModal.Visible = true;
        }

        protected void btnCloseTodaySales_Click(object sender, EventArgs e)
        {
            pnlTodaySalesModal.Visible = false;
        }

        protected void btnShowPrinterSettings_Click(object sender, EventArgs e)
        {
            pnlPosSettingsModal.Visible = true;
        }

        protected void btnClosePosSettings_Click(object sender, EventArgs e)
        {
            pnlPosSettingsModal.Visible = false;
        }

        protected void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            string search = txtCustomerSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                ShowAlert("Please enter an Official Number, NIC, or Name to search.", "warning");
                return;
            }

            SearchCustomerInHRMS(search);
        }

        private void SearchCustomerInHRMS(string query)
        {
            string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrEmpty(hrmsConnStr))
            {
                ShowAlert("HRMS database connection not configured.", "danger");
                return;
            }

            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            bool isOfficers = (activeSystem == BarDatabaseHelper.SystemOfficers);

            ddlCustomerResults.Items.Clear();

            // 1. Search in SLCG_Person HRMS table
            string sql = @"
                SELECT TOP 25 
                    NATIONAL_ID, 
                    ISNULL(OFFICIAL_NO_Navy, '') AS OFFICIAL_NO_Navy, 
                    ISNULL(OCGN_SLCG_number, '') AS OCGN_SLCG_number, 
                    ISNULL(NAME_initial, '') AS NAME_initial, 
                    ISNULL(NAME_surname, '') AS NAME_surname, 
                    ISNULL(FULL_NAME, '') AS FULL_NAME, 
                    ISNULL(RANK_RATE, '') AS RANK_RATE, 
                    ISNULL(Station, '') AS Station, 
                    ISNULL(SLCG_ID_TYPE, '') AS SLCG_ID_TYPE 
                FROM dbo.SLCG_Person 
                WHERE (OFFICIAL_NO_Navy LIKE @q 
                    OR OCGN_SLCG_number LIKE @q 
                    OR NATIONAL_ID LIKE @q 
                    OR FULL_NAME LIKE @q 
                    OR NAME_initial LIKE @q 
                    OR NAME_surname LIKE @q) ";

            if (isOfficers)
            {
                sql += " AND (SLCG_ID_TYPE LIKE '%OCGN%') ";
            }
            else
            {
                sql += " AND (SLCG_ID_TYPE LIKE '%SCGN%') ";
            }

            sql += " ORDER BY CASE WHEN OFFICIAL_NO_Navy <> '' THEN OFFICIAL_NO_Navy ELSE OCGN_SLCG_number END";

            try
            {
                using (SqlConnection conn = new SqlConnection(hrmsConnStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@q", "%" + query + "%");
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow r in dt.Rows)
                    {
                        string rank = r["RANK_RATE"]?.ToString() ?? "";
                        if (!isOfficers && !BarDatabaseHelper.IsSeniorSailorRank(rank))
                        {
                            continue; // Skip junior ratings
                        }

                        string offNavy = r["OFFICIAL_NO_Navy"]?.ToString().Trim() ?? "";
                        string ocgnNo = r["OCGN_SLCG_number"]?.ToString().Trim() ?? "";
                        string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                        if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                        {
                            offNo = $"{offNavy} ({ocgnNo})";
                        }

                        string init = r["NAME_initial"]?.ToString().Trim() ?? "";
                        string surname = r["NAME_surname"]?.ToString().Trim() ?? "";
                        string full = r["FULL_NAME"]?.ToString().Trim() ?? "";
                        string name = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;

                        string nic = r["NATIONAL_ID"]?.ToString().Trim() ?? "";
                        string station = r["Station"]?.ToString().Trim() ?? "";

                        string text = $"[MEMBER] {offNo} - {rank} {name} [{station}]";
                        string val = $"{nic}|{offNo}|{rank} {name}|{station}|{rank}";
                        ddlCustomerResults.Items.Add(new ListItem(text, val));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error searching personnel in HRMS: " + ex.Message, "danger");
            }

            // 2. Also search registered Visitor Customers in active Bar DB
            try
            {
                using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmdV = new SqlCommand(@"
                    SELECT TOP 15 VisitorID, VisitorName, ISNULL(OfficialNo, '') AS OfficialNo, ISNULL(NIC_Number, '') AS NIC_Number, 
                           ISNULL(ContactNumber, '') AS ContactNumber, ISNULL(Organization, '') AS Organization
                    FROM dbo.Bar_Visitor_Customers
                    WHERE IsActive = 1 AND (VisitorName LIKE @q OR OfficialNo LIKE @q OR NIC_Number LIKE @q OR Organization LIKE @q)
                    ORDER BY VisitorName", barConn))
                {
                    cmdV.Parameters.AddWithValue("@q", "%" + query + "%");
                    barConn.Open();
                    using (SqlDataReader vr = cmdV.ExecuteReader())
                    {
                        while (vr.Read())
                        {
                            int vid = Convert.ToInt32(vr["VisitorID"]);
                            string vName = vr["VisitorName"].ToString();
                            string vOff = vr["OfficialNo"].ToString();
                            string vNic = vr["NIC_Number"].ToString();
                            string vOrg = vr["Organization"].ToString();

                            string displayOff = !string.IsNullOrEmpty(vOff) ? vOff : (!string.IsNullOrEmpty(vNic) ? vNic : "VISITOR");
                            string displayOrg = !string.IsNullOrEmpty(vOrg) ? $" [{vOrg}]" : "";
                            string itemText = $"[VISITOR] {vName} ({displayOff}){displayOrg}";
                            string itemVal = $"VISITOR:{vid}|{vOff}|{vName}|{vOrg}|Visitor / External Customer|{vNic}";
                            ddlCustomerResults.Items.Add(new ListItem(itemText, itemVal));
                        }
                    }
                }
            }
            catch { }

            if (ddlCustomerResults.Items.Count > 0)
            {
                divCustomerPrompt.Visible = false;
                ddlCustomerResults.Visible = true;
                SelectCustomerFromValue(ddlCustomerResults.Items[0].Value);
                FocusControlByClientId(ddlCustomerResults, false);
            }
            else
            {
                divCustomerPrompt.Visible = true;
                ddlCustomerResults.Visible = false;
                pnlCustomerDetails.Visible = false;
                ShowAlert($"No matching personnel found for '<strong>{Server.HtmlEncode(query)}</strong>'.", "warning");
                FocusControlByClientId(txtCustomerSearch, true);
            }
        }

        protected void ddlCustomerResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlCustomerResults.SelectedValue))
            {
                SelectCustomerFromValue(ddlCustomerResults.SelectedValue);
                FocusControlByClientId(txtPosItemSearch, true);
            }
        }

        private void SelectCustomerFromValue(string val)
        {
            if (val.StartsWith("VISITOR:"))
            {
                // Format: VISITOR:{vid}|{offNo}|{name}|{organization}|Visitor / External Customer|{nic}
                string[] parts = val.Split('|');
                string vidStr = parts[0].Substring("VISITOR:".Length);
                string offNo = parts.Length > 1 ? parts[1] : "";
                string name = parts.Length > 2 ? parts[2] : "";
                string org = parts.Length > 3 ? parts[3] : "";
                string rank = parts.Length > 4 ? parts[4] : "Visitor";
                string nic = parts.Length > 5 ? parts[5] : "";

                lblCustTypeBadge.Text = "VISITOR";
                lblCustTypeBadge.CssClass = "badge badge-warning text-dark mr-1";

                lblCustNIC.Text = !string.IsNullOrEmpty(nic) ? nic : $"VISITOR-{vidStr}";
                lblCustOfficialNo.Text = !string.IsNullOrEmpty(offNo) ? offNo : "VISITOR";
                lblCustName.Text = name;
                lblCustStation.Text = !string.IsNullOrEmpty(org) ? org : "Visitor / Guest";
                lblCustRank.Text = rank;
                lblCustOutstanding.Text = "0.00";

                pnlCustomerDetails.Visible = true;
                pnlCashCalculation.Visible = true;
                pnlCustomerSearch.Visible = true;
                pnlCashCustomer.Visible = false;
                return;
            }

            // Member val format: nic|offNo|name|station|rank
            string[] memberParts = val.Split('|');
            if (memberParts.Length >= 4)
            {
                rblCustomerType.SelectedValue = "MonthlyAccount";
                lblCustTypeBadge.Text = "MEMBER";
                lblCustTypeBadge.CssClass = "badge badge-primary mr-1";

                lblCustNIC.Text = memberParts[0];
                lblCustOfficialNo.Text = memberParts[1];
                lblCustName.Text = memberParts[2];
                lblCustStation.Text = memberParts[3];
                lblCustRank.Text = memberParts.Length > 4 ? memberParts[4] : "";

                // Look up current month pending bill or balance in the active bar database
                LoadCustomerCurrentBill(memberParts[0]);

                pnlCustomerDetails.Visible = true;
                pnlCashCalculation.Visible = false;
            }
        }

        private void LoadCustomerCurrentBill(string nic)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string currentMonth = DateTime.Now.ToString("yyyy-MM");
                    string sql = "SELECT TOP 1 ConsolidatedTotal, PendingRecoveryBalance FROM dbo.Bar_Monthly_Bills WHERE CustomerNIC = @nic AND BillingMonthYear = @month";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@month", currentMonth);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                decimal pending = Convert.ToDecimal(rdr["PendingRecoveryBalance"] != DBNull.Value ? rdr["PendingRecoveryBalance"] : 0);
                                lblCustOutstanding.Text = pending.ToString("N2");
                            }
                            else
                            {
                                lblCustOutstanding.Text = "0.00";
                            }
                        }
                    }
                }
            }
            catch
            {
                lblCustOutstanding.Text = "0.00";
            }
        }

        private void ResetCustomerInfo()
        {
            txtCustomerSearch.Text = "";
            ddlCustomerResults.Items.Clear();
            ddlCustomerResults.Visible = false;
            divCustomerPrompt.Visible = true;
            pnlCustomerDetails.Visible = false;
            lblCustNIC.Text = "";
            lblCustOfficialNo.Text = "";
            lblCustName.Text = "";
            lblCustStation.Text = "";
            lblCustRank.Text = "";
            lblCustOutstanding.Text = "0.00";
            lblCustTypeBadge.Text = "";
        }

        #endregion

        #region Beverage & Item Dropdowns

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Bar_Item_Categories WHERE IsActive = 1 ORDER BY DisplayOrder, CategoryName", conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlCategory.Items.Clear();
                    ddlCategory.Items.Add(new ListItem("-- All Categories --", "0"));

                    foreach (DataRow r in dt.Rows)
                    {
                        ddlCategory.Items.Add(new ListItem(r["CategoryName"].ToString(), r["CategoryID"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading categories: " + ex.Message, "danger");
            }
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadItemsByCategory();
        }

        private void LoadItemsByCategory()
        {
            int catId = 0;
            int.TryParse(ddlCategory.SelectedValue, out catId);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                        BarDatabaseHelper.GetCurrentOperatorStation());
                    string sql = @"
                        SELECT 
                            i.ItemID, 
                            i.ItemCode, 
                            i.ItemName, 
                            i.SalesUnit, 
                            ISNULL((SELECT TOP 1 b.SellingPricePerSalesUnit FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0
                                    ORDER BY b.ReceivedDate,b.BatchID), 0) AS SellingPrice,
                            ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0), 0) AS AvailableStock
                        FROM dbo.Bar_Items i 
                        WHERE i.IsActive = 1 ";

                    if (catId > 0)
                    {
                        sql += " AND i.CategoryID = @catId ";
                    }

                    sql += @" ORDER BY CASE WHEN ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0), 0) > 0 THEN 0 ELSE 1 END, i.ItemName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@loc", locationId);
                        if (catId > 0) cmd.Parameters.AddWithValue("@catId", catId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlItem.Items.Clear();
                        ddlItem.Items.Add(new ListItem("-- Select Beverage Item --", "0"));

                        foreach (DataRow r in dt.Rows)
                        {
                            string id = r["ItemID"].ToString();
                            string name = r["ItemName"].ToString();
                            string unit = r["SalesUnit"].ToString();
                            decimal price = Convert.ToDecimal(r["SellingPrice"]);

                            string itemText = $"{name} ({unit} @ Rs. {price:N2})";
                            ddlItem.Items.Add(new ListItem(itemText, id));
                        }

                        rptSearchProducts.DataSource = dt;
                        rptSearchProducts.DataBind();
                    }
                }

                ClearItemDetails();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading items: " + ex.Message, "danger");
            }
        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            int itemId = 0;
            if (int.TryParse(ddlItem.SelectedValue, out itemId) && itemId > 0)
            {
                LoadItemDetails(itemId);
            }
            else
            {
                ClearItemDetails();
            }
        }

        private void LoadItemDetails(int itemId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    // Get Item details & current selling price from verified Bar_Items schema
                    string sql = @"
                        SELECT 
                            i.ItemID, 
                            i.ItemCode, 
                            i.ItemName, 
                            i.SalesUnit, 
                            ISNULL((SELECT TOP 1 b.SellingPricePerSalesUnit FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@locId AND b.ItemID=i.ItemID AND b.RemainingQuantity>0
                                    ORDER BY b.ReceivedDate,b.BatchID), 0) AS SellingPrice,
                            ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@locId AND b.ItemID=i.ItemID), 0) AS AvailableStock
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
                                string unit = rdr["SalesUnit"].ToString();
                                txtServingUnit.Text = unit;
                                decimal price = Convert.ToDecimal(rdr["SellingPrice"]);
                                txtUnitPrice.Text = price.ToString("F2");
                                decimal stock = Convert.ToDecimal(rdr["AvailableStock"]);
                                txtAvailableStock.Text = stock.ToString("F2");
                                lblUnitAvailMini.Text = $"{unit} / {stock:0.##}";
                                txtQuantity.Text = "1";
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

        private void ClearItemDetails()
        {
            txtServingUnit.Text = "";
            txtUnitPrice.Text = "0.00";
            txtAvailableStock.Text = "0.00";
            lblUnitAvailMini.Text = "-";
            txtQuantity.Text = "1";
        }

        #endregion

        #region Cart & Order Processing

        private void InitCartTable()
        {
            if (ViewState["CartDataTable"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ItemID", typeof(int));
                dt.Columns.Add("ItemCode", typeof(string));
                dt.Columns.Add("ItemName", typeof(string));
                dt.Columns.Add("ServingUnit", typeof(string));
                dt.Columns.Add("Quantity", typeof(decimal));
                dt.Columns.Add("UnitPrice", typeof(decimal));
                dt.Columns.Add("SubTotal", typeof(decimal));

                ViewState["CartDataTable"] = dt;
            }
            BindCartGrid();
        }

        private void BindCartGrid()
        {
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            gvCart.DataSource = dt;
            gvCart.DataBind();

            decimal grandTotal = 0;
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(r["SubTotal"]);
                }
            }
            lblCartGrandTotal.Text = grandTotal.ToString("N2");
        }

        protected void rptSearchProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "QuickAdd")
            {
                int itemId = 0;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out itemId) || itemId <= 0) return;

                TextBox rowQtyBox = e.Item.FindControl("txtRowQty") as TextBox;
                decimal qty = 0;
                string rawQty = rowQtyBox != null ? rowQtyBox.Text.Trim() : "1";
                if (!decimal.TryParse(rawQty, out qty) || qty <= 0)
                {
                    ShowAlert("Please enter a valid positive selling quantity.", "warning");
                    return;
                }

                if (ddlItem.Items.FindByValue(itemId.ToString()) != null)
                {
                    ddlItem.SelectedValue = itemId.ToString();
                }
                AddItemToCart(itemId, qty);
                if (rowQtyBox != null) rowQtyBox.Text = "1";
                LoadItemDetails(itemId);
                FocusControlByClientId(txtPosItemSearch, true);
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int itemId = 0;
            int.TryParse(ddlItem.SelectedValue, out itemId);
            if (itemId <= 0)
            {
                ShowAlert("Please select a beverage item first.", "warning");
                return;
            }

            decimal qty = 0;
            if (!decimal.TryParse(txtQuantity.Text.Trim(), out qty) || qty <= 0)
            {
                ShowAlert("Please enter a valid positive quantity.", "warning");
                return;
            }

            AddItemToCart(itemId, qty);
        }

        private void AddItemToCart(int itemId, decimal qty)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowAlert("Allow Actions permission is required to add items.", "danger");
                return;
            }

            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt == null)
            {
                InitCartTable();
                dt = ViewState["CartDataTable"] as DataTable;
            }
            decimal combinedQuantity = qty;
            foreach (DataRow existing in dt.Rows)
                if (Convert.ToInt32(existing["ItemID"]) == itemId)
                    combinedQuantity += Convert.ToDecimal(existing["Quantity"]);

            DataTable preview;
            string itemName, servingUnit;
            try
            {
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                        BarDatabaseHelper.GetCurrentOperatorStation());
                    using (var cmd = new SqlCommand(
                        "SELECT ItemName,SalesUnit FROM dbo.Bar_Items WHERE ItemID=@item AND IsActive=1", conn))
                    {
                        cmd.Parameters.AddWithValue("@item", itemId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("Item is not available.");
                            itemName = reader.GetString(0);
                            servingUnit = reader.GetString(1);
                        }
                    }
                    preview = BarInventoryService.PreviewSale(conn, locationId, itemId, combinedQuantity);
                }
            }
            catch (Exception ex)
            {
                ShowAlert(Server.HtmlEncode(ex.Message), "warning");
                return;
            }
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
                if (Convert.ToInt32(dt.Rows[i]["ItemID"]) == itemId) dt.Rows.RemoveAt(i);
            foreach (DataRow part in preview.Rows)
            {
                decimal partQty = Convert.ToDecimal(part["Quantity"]);
                decimal partPrice = Convert.ToDecimal(part["UnitPrice"]);
                DataRow line = dt.NewRow();
                line["ItemID"] = itemId;
                line["ItemCode"] = "";
                line["ItemName"] = itemName;
                line["ServingUnit"] = servingUnit;
                line["Quantity"] = partQty;
                line["UnitPrice"] = partPrice;
                line["SubTotal"] = partQty * partPrice;
                dt.Rows.Add(line);
            }
            ViewState["CartDataTable"] = dt;
            BindCartGrid();

            // Reset quantity to 1
            txtQuantity.Text = "1";
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                DataTable dt = ViewState["CartDataTable"] as DataTable;
                if (dt != null && index >= 0 && index < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(index);
                    ViewState["CartDataTable"] = dt;
                    BindCartGrid();
                }
            }
            else if (e.CommandName == "IncQty" || e.CommandName == "DecQty")
            {
                int itemId = 0;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out itemId) || itemId <= 0) return;

                if (e.CommandName == "IncQty")
                {
                    AddItemToCart(itemId, 1);
                    return;
                }

                DataTable dt = ViewState["CartDataTable"] as DataTable;
                if (dt == null) return;
                decimal currentTotal = 0;
                string itemName = "";
                string servingUnit = "";
                foreach (DataRow r in dt.Rows)
                {
                    if (Convert.ToInt32(r["ItemID"]) == itemId)
                    {
                        currentTotal += Convert.ToDecimal(r["Quantity"]);
                        itemName = Convert.ToString(r["ItemName"]);
                        servingUnit = Convert.ToString(r["ServingUnit"]);
                    }
                }
                decimal nextTotal = currentTotal - 1;
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                    if (Convert.ToInt32(dt.Rows[i]["ItemID"]) == itemId) dt.Rows.RemoveAt(i);

                if (nextTotal > 0)
                {
                    try
                    {
                        using (var conn = BarDatabaseHelper.GetBarConnection())
                        {
                            conn.Open();
                            int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());
                            DataTable preview = BarInventoryService.PreviewSale(conn, locationId, itemId, nextTotal);
                            foreach (DataRow part in preview.Rows)
                            {
                                decimal partQty = Convert.ToDecimal(part["Quantity"]);
                                decimal partPrice = Convert.ToDecimal(part["UnitPrice"]);
                                DataRow line = dt.NewRow();
                                line["ItemID"] = itemId;
                                line["ItemCode"] = "";
                                line["ItemName"] = itemName;
                                line["ServingUnit"] = servingUnit;
                                line["Quantity"] = partQty;
                                line["UnitPrice"] = partPrice;
                                line["SubTotal"] = partQty * partPrice;
                                dt.Rows.Add(line);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowAlert(Server.HtmlEncode(ex.Message), "warning");
                        return;
                    }
                }
                ViewState["CartDataTable"] = dt;
                BindCartGrid();
            }
        }

        protected void btnClearCart_Click(object sender, EventArgs e)
        {
            ClearCart();
        }

        private void ClearCart()
        {
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt != null)
            {
                dt.Rows.Clear();
                ViewState["CartDataTable"] = dt;
            }
            BindCartGrid();
        }

        protected void btnProcessSale_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowAlert("Allow Actions permission is required to process a sale.", "danger");
                return;
            }
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowAlert("The order cart is empty. Please add items before checking out.", "warning");
                return;
            }

            string customerType = rblCustomerType.SelectedValue;
            if (customerType == "MonthlyAccount" && string.Equals(lblCustTypeBadge.Text.Trim(), "VISITOR", StringComparison.OrdinalIgnoreCase))
            {
                customerType = "Visitor";
            }
            string custNIC = null;
            string custOffNo = null;
            string custName = null;

            if (customerType == "MonthlyAccount")
            {
                custNIC = lblCustNIC.Text.Trim();
                custOffNo = lblCustOfficialNo.Text.Trim();
                custName = lblCustName.Text.Trim();

                if (string.IsNullOrEmpty(custNIC))
                {
                    ShowAlert("Monthly Account sale requires customer identification. Please search and select an authorized member.", "danger");
                    return;
                }
            }
            else if (customerType == "Visitor")
            {
                custName = lblCustName.Text.Trim();
                custOffNo = lblCustOfficialNo.Text.Trim();
                custNIC = lblCustNIC.Text.Trim();

                if (string.IsNullOrEmpty(custName))
                {
                    ShowAlert("Visitor customer identification missing. Please register or select the visitor before checking out.", "danger");
                    return;
                }
                if (string.IsNullOrEmpty(custOffNo)) custOffNo = "VISITOR";
            }
            else // DirectCash
            {
                custName = txtCashCustomerName.Text.Trim();
                if (string.IsNullOrEmpty(custName))
                {
                    custName = "CASH GUEST / WALK-IN";
                }
                custOffNo = "CASH-SALE";
            }

            decimal grandTotal = 0;
            foreach (DataRow r in dt.Rows)
            {
                grandTotal += Convert.ToDecimal(r["SubTotal"]);
            }

            decimal cashReceived = grandTotal;
            decimal changeReturned = 0;

            if (customerType == "DirectCash" || customerType == "Visitor")
            {
                decimal cr = 0;
                if (decimal.TryParse(txtCashReceived.Text.Trim(), out cr))
                {
                    if (cr < grandTotal)
                    {
                        ShowAlert($"Cash received (Rs. {cr:N2}) is less than total amount (Rs. {grandTotal:N2}).", "warning");
                        return;
                    }
                    cashReceived = cr;
                    changeReturned = cr - grandTotal;
                }
                else
                {
                    cashReceived = grandTotal;
                    changeReturned = 0;
                }
            }

            string operatorNic = Session["NIC_Number"] as string;
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";

            // Validate and parse selected Bill Date
            DateTime selectedBillDate;
            if (!DateTime.TryParse(txtBillDate.Text.Trim(), out selectedBillDate))
            {
                ShowAlert("Please enter or select a valid Bill Date.", "warning");
                return;
            }

            if (selectedBillDate.Date > DateTime.Today)
            {
                ShowAlert("Future transaction dates are not permitted. Please select today or a valid past date.", "danger");
                return;
            }

            if (selectedBillDate.Date < DateTime.Today.AddDays(-365))
            {
                ShowAlert("Selected Bill Date cannot be more than 1 year in the past.", "warning");
                return;
            }

            // Combine selected date with current time
            DateTime billDateTime = (selectedBillDate.Date == DateTime.Today)
                ? DateTime.Now
                : selectedBillDate.Date.Add(DateTime.Now.TimeOfDay);

            // Generate unique receipt number: POS-YYYYMMDDHHmmss-RAND
            string receiptNo = $"POS-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            // 1. Insert into Bar_Sales_Headers (SaleDate = selected bill date, CreatedDate = current timestamp)
                            long saleId = 0;
                            string headerSql = @"
                                INSERT INTO dbo.Bar_Sales_Headers 
                                (ReceiptNo, SaleDate, LocationID, CustomerType, CustomerNIC, CustomerOfficialNo, CustomerName, TotalAmount, CashReceived, BalanceReturned, OperatorLoginID, IsReprinted, ReprintCount, IsCancelled, CreatedDate)
                                VALUES
                                (@ReceiptNo, @SaleDate, @LocationID, @CustomerType, @CustomerNIC, @CustomerOfficialNo, @CustomerName, @TotalAmount, @CashReceived, @BalanceReturned, @OperatorLoginID, 0, 0, 0, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmd = new SqlCommand(headerSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);
                                cmd.Parameters.AddWithValue("@SaleDate", billDateTime);
                                cmd.Parameters.AddWithValue("@LocationID", locationId);
                                cmd.Parameters.AddWithValue("@CustomerType", customerType);
                                cmd.Parameters.AddWithValue("@CustomerNIC", (object)custNIC ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CustomerOfficialNo", (object)custOffNo ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CustomerName", custName);
                                cmd.Parameters.AddWithValue("@TotalAmount", grandTotal);
                                cmd.Parameters.AddWithValue("@CashReceived", cashReceived);
                                cmd.Parameters.AddWithValue("@BalanceReturned", changeReturned);
                                cmd.Parameters.AddWithValue("@OperatorLoginID", operatorNic);

                                object res = cmd.ExecuteScalar();
                                saleId = Convert.ToInt64(res);
                            }

                            // FIFO allocations create one sale detail per price-bearing batch.
                            grandTotal = 0;
                            foreach (DataRow r in dt.Rows)
                            {
                                grandTotal += BarInventoryService.AllocateSale(conn, tran, saleId, locationId,
                                    Convert.ToInt32(r["ItemID"]), Convert.ToString(r["ServingUnit"]),
                                    Convert.ToDecimal(r["Quantity"]), billDateTime, receiptNo, operatorNic);
                            }
                            if (customerType == "DirectCash" || customerType == "Visitor")
                            {
                                decimal tendered;
                                if (!decimal.TryParse(txtCashReceived.Text.Trim(), out tendered))
                                    tendered = grandTotal;
                                if (tendered < grandTotal)
                                    throw new InvalidOperationException("Cash received is less than the FIFO-priced total (Rs. " + grandTotal.ToString("N2") + ").");
                                cashReceived = tendered;
                                changeReturned = tendered - grandTotal;
                            }
                            else
                            {
                                cashReceived = grandTotal;
                                changeReturned = 0;
                            }
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE dbo.Bar_Sales_Headers
                               SET TotalAmount=@total,CashReceived=@cash,BalanceReturned=@change
                               WHERE SaleID=@sale", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@total", grandTotal);
                                cmd.Parameters.AddWithValue("@cash", cashReceived);
                                cmd.Parameters.AddWithValue("@change", changeReturned);
                                cmd.Parameters.AddWithValue("@sale", saleId);
                                cmd.ExecuteNonQuery();
                            }
                            // 3. If Direct Cash or Visitor Sale, log in Bar_Cash_Transactions using the selected transaction date
                            if (customerType == "DirectCash" || customerType == "Visitor")
                            {
                                string cashSql = @"
                                    DECLARE @lastBal DECIMAL(18,2) = 0;
                                    SELECT TOP 1 @lastBal = Balance FROM dbo.Bar_Cash_Transactions WHERE LocationID = @LocationID ORDER BY CashTransID DESC;
                                    
                                    INSERT INTO dbo.Bar_Cash_Transactions 
                                    (LocationID, TransactionDate, TransType, CashIn, CashOut, Balance, ReferenceNo, Description, OperatorLoginID)
                                    VALUES
                                    (@LocationID, @TransactionDate, 'CASH_SALE', @Amount, 0.00, (@lastBal + @Amount), @ReferenceNo, @Desc, @OperatorLoginID);";

                                using (SqlCommand cmd = new SqlCommand(cashSql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@LocationID", locationId);
                                    cmd.Parameters.AddWithValue("@TransactionDate", billDateTime);
                                    cmd.Parameters.AddWithValue("@Amount", grandTotal);
                                    cmd.Parameters.AddWithValue("@ReferenceNo", receiptNo);
                                    string desc = (customerType == "Visitor")
                                        ? $"POS Visitor Sale: {receiptNo} ({custName}) - Bill Date: {selectedBillDate:yyyy-MM-dd}"
                                        : $"POS Cash Sale: {receiptNo} - Bill Date: {selectedBillDate:yyyy-MM-dd}";
                                    cmd.Parameters.AddWithValue("@Desc", desc);
                                    cmd.Parameters.AddWithValue("@OperatorLoginID", operatorNic);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Commit Transaction
                            tran.Commit();

                            // Reset workspace back to original clean state (updated stock, empty search & cart, reset customer) and show bill preview
                            ResetPosWorkspace(clearAlert: true);
                            LoadTodaySales();
                            LoadPosBillModal(saleId, isReprint: false);
                        }
                        catch (Exception exInner)
                        {
                            tran.Rollback();
                            ShowAlert("Failed to process transaction: " + exInner.Message, "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Database error during transaction: " + ex.Message, "danger");
            }
        }

        #endregion

        #region Today's Sales & Direct Reprint

        protected void btnRefreshTodaySales_Click(object sender, EventArgs e)
        {
            LoadTodaySales();
        }

        private void LoadTodaySales()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT TOP 25 
                            SaleID, 
                            ReceiptNo, 
                            SaleDate, 
                            CustomerType, 
                            CustomerOfficialNo, 
                            CustomerName, 
                            TotalAmount, 
                            OperatorLoginID,
                            IsReprinted,
                            IsCancelled
                        FROM dbo.Bar_Sales_Headers 
                        WHERE LocationID = @locId AND (CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE) OR CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE))
                        ORDER BY SaleID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvTodaySales.DataSource = dt;
                        gvTodaySales.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading today's sales: " + ex.Message, "danger");
            }
        }

        protected void gvTodaySales_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CancelSale")
            {
                if (!PermissionManager.CanPerformActionsForCurrentUser(
                    $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
                {
                    ShowAlert("Allow Actions permission is required to reverse a sale.", "danger");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtCancelReason.Text))
                {
                    ShowAlert("Enter a cancellation reason before reversing the sale.", "warning");
                    return;
                }
                try
                {
                    using (var conn = BarDatabaseHelper.GetBarConnection())
                    {
                        conn.Open();
                        int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                            BarDatabaseHelper.GetCurrentOperatorStation());
                        using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                        {
                            try
                            {
                                BarInventoryService.ReverseSale(conn, tx, Convert.ToInt64(e.CommandArgument),
                                    locationId, Session["NIC_Number"] as string, txtCancelReason.Text.Trim());
                                tx.Commit();
                            }
                            catch { tx.Rollback(); throw; }
                        }
                    }
                    txtCancelReason.Text = "";
                    LoadTodaySales();
                    ShowAlert("Sale reversed and the original FIFO batches restored.", "success");
                }
                catch (Exception ex)
                {
                    ShowAlert("Sale reversal failed: " + Server.HtmlEncode(ex.Message), "danger");
                }
                return;
            }
            if (e.CommandName == "ViewBill")
            {
                long saleId = Convert.ToInt64(e.CommandArgument);
                pnlTodaySalesModal.Visible = false;
                LoadPosBillModal(saleId, isReprint: true);
                return;
            }
            if (e.CommandName == "ReprintSale")
            {
                long saleId = Convert.ToInt64(e.CommandArgument);
                string printer = ddlPosPrinters.SelectedValue;
                string paperWidth = ddlThermalPaperSize.SelectedValue;
                string printMsg = "";
                string rNo = "";
                bool printed = BarThermalPrinter.PrintReceiptDirect(saleId, printer, paperWidth, isReprint: true, out printMsg, out rNo);
                LoadTodaySales();

                if (printed)
                {
                    ShowAlert($"<i class='fas fa-print me-1'></i> <strong>Duplicate Receipt Printed:</strong> Receipt <strong>{rNo}</strong> was sent directly to <strong>{printer}</strong>.", "info");
                }
                else
                {
                    ShowAlert($"<i class='fas fa-exclamation-triangle me-1'></i> <strong>Reprint Alert (Receipt: {rNo}):</strong> {printMsg}", "warning");
                }
            }
        }

        protected void gvTodaySales_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            bool cancelled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsCancelled"));
            var cancel = e.Row.FindControl("btnCancelSale") as LinkButton;
            var reprint = e.Row.FindControl("btnReprintSale") as LinkButton;
            if (cancel != null) cancel.Visible = !cancelled && PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
            if (reprint != null) reprint.Visible = !cancelled;
        }

        protected void btnPrintBillThermal_Click(object sender, EventArgs e)
        {
            long saleId = 0;
            if (!long.TryParse(hfActiveBillSaleId.Value, out saleId) || saleId <= 0)
            {
                ShowAlert("No active bill selected to print.", "warning");
                pnlPosBillModal.Visible = false;
                return;
            }

            bool isReprint = hfActiveBillIsReprint.Value == "1";
            string printer = ddlPosPrinters.SelectedValue;
            string paperWidth = ddlThermalPaperSize.SelectedValue;
            string printMsg = "";
            string rNo = "";

            bool printed = BarThermalPrinter.PrintReceiptDirect(saleId, printer, paperWidth, isReprint: isReprint, out printMsg, out rNo);
            LoadTodaySales();

            if (printed)
            {
                pnlPosBillModal.Visible = false;
                if (!isReprint)
                {
                    ResetPosWorkspace(clearAlert: true);
                    FocusInitialCustomerInput();
                }
                else
                {
                    ShowAlert($"<i class='fas fa-print mr-1'></i> <strong>Duplicate Receipt Printed:</strong> Bill <strong>{Server.HtmlEncode(rNo)}</strong> sent directly to <strong>{Server.HtmlEncode(printer)}</strong>.", "info");
                }
            }
            else
            {
                lblBillModalNotice.Visible = true;
                lblBillModalNotice.Text = $"<div class='alert alert-warning py-2 px-3 mb-0 small'><i class='fas fa-exclamation-triangle mr-1'></i> Thermal printer notice: {Server.HtmlEncode(printMsg)}. You can use <strong>Browser / PDF Print</strong> or check printer settings.</div>";
            }
        }

        protected void btnCloseBillModal_Click(object sender, EventArgs e)
        {
            pnlPosBillModal.Visible = false;
            if (hfActiveBillIsReprint.Value != "1")
            {
                ResetPosWorkspace(clearAlert: true);
                FocusInitialCustomerInput();
            }
        }

        private void ResetPosWorkspace(bool clearAlert)
        {
            ClearCart();

            txtPosItemSearch.Text = "";
            if (ddlCategory.Items.FindByValue("0") != null)
            {
                ddlCategory.SelectedValue = "0";
            }
            LoadItemsByCategory();

            txtCashCustomerName.Text = "CASH GUEST / WALK-IN";
            txtCashRemarks.Text = "";
            txtCashReceived.Text = "";
            txtChangeReturned.Text = "0.00";

            rblCustomerType.SelectedValue = "MonthlyAccount";
            pnlCustomerSearch.Visible = true;
            pnlCashCustomer.Visible = false;
            pnlCashCalculation.Visible = false;
            lblSecondKpiTitle.Text = "Month Bill";
            ResetCustomerInfo();

            if (clearAlert)
            {
                lblMessage.Text = "";
            }
        }

        private void LoadPosBillModal(long saleId, bool isReprint)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string headerSql = @"
                        SELECT TOP 1
                            s.SaleID,
                            s.ReceiptNo,
                            s.SaleDate,
                            s.CustomerType,
                            ISNULL(s.CustomerOfficialNo, '') AS CustomerOfficialNo,
                            ISNULL(s.CustomerName, '') AS CustomerName,
                            s.TotalAmount,
                            s.CashReceived,
                            s.BalanceReturned,
                            ISNULL(s.OperatorLoginID, '') AS OperatorLoginID
                        FROM dbo.Bar_Sales_Headers s
                        WHERE s.SaleID = @saleId AND s.LocationID = @locId AND s.IsCancelled = 0";

                    using (SqlCommand cmd = new SqlCommand(headerSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", saleId);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Unable to load bill preview for this transaction.", "warning");
                                return;
                            }

                            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                            lblBillBarTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                                ? "SENIOR SAILORS' WARDROOM BAR"
                                : "OFFICERS' WARDROOM BAR";
                            lblBillStation.Text = BarDatabaseHelper.GetCurrentOperatorStation() ?? "-";
                            lblBillReceiptNo.Text = rdr["ReceiptNo"].ToString();
                            lblBillDateTime.Text = Convert.ToDateTime(rdr["SaleDate"]).ToString("yyyy-MM-dd HH:mm");

                            string paperWidth = ddlThermalPaperSize.SelectedValue;
                            bool is58mm = string.Equals(paperWidth, "58mm", StringComparison.OrdinalIgnoreCase);
                            lblBillPaperBadge.Text = is58mm ? "58mm" : "80mm";
                            posBillPrintArea.Attributes["class"] = is58mm
                                ? "pos-receipt-paper roll-58"
                                : "pos-receipt-paper roll-80";
                            divBillReprintWatermark.Visible = isReprint;

                            string cType = rdr["CustomerType"].ToString();
                            lblBillCustomerType.Text = string.Equals(cType, "DirectCash", StringComparison.OrdinalIgnoreCase)
                                ? "DIRECT CASH"
                                : (string.Equals(cType, "Visitor", StringComparison.OrdinalIgnoreCase) ? "VISITOR" : "MONTHLY ACCOUNT");

                            string cName = rdr["CustomerName"].ToString().Trim();
                            string cOff = rdr["CustomerOfficialNo"].ToString().Trim();
                            lblBillCustomerName.Text = string.IsNullOrEmpty(cName) ? "Walk-in Cash Customer" : cName;
                            divBillOfficialRow.Visible = !string.IsNullOrEmpty(cOff);
                            lblBillCustomerOfficialNo.Text = cOff;
                            lblBillOperator.Text = rdr["OperatorLoginID"].ToString();

                            decimal totalAmt = Convert.ToDecimal(rdr["TotalAmount"]);
                            decimal cashRec = Convert.ToDecimal(rdr["CashReceived"]);
                            decimal changeRet = Convert.ToDecimal(rdr["BalanceReturned"]);
                            lblBillTotal.Text = totalAmt.ToString("N2");

                            bool isCash = string.Equals(cType, "DirectCash", StringComparison.OrdinalIgnoreCase);
                            pnlBillCashRow.Visible = isCash;
                            lblBillCashReceived.Text = cashRec.ToString("N2");
                            lblBillChangeReturned.Text = changeRet.ToString("N2");
                        }
                    }

                    string itemsSql = @"
                        SELECT
                            i.ItemName,
                            ISNULL(d.ServingUnit, '') AS ServingUnit,
                            d.Quantity,
                            d.UnitPrice,
                            d.SubTotal
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        WHERE d.SaleID = @saleId
                        ORDER BY d.SaleDetailID";

                    using (SqlCommand icmd = new SqlCommand(itemsSql, conn))
                    {
                        icmd.Parameters.AddWithValue("@saleId", saleId);
                        SqlDataAdapter da = new SqlDataAdapter(icmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvBillItems.DataSource = dt;
                        gvBillItems.DataBind();
                    }
                }

                hfActiveBillSaleId.Value = saleId.ToString();
                hfActiveBillIsReprint.Value = isReprint ? "1" : "0";
                lblBillModalNotice.Visible = false;
                lblBillModalNotice.Text = "";
                pnlPosBillModal.Visible = true;
                FocusControlByClientId(btnPrintBillThermal, false);
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading bill details: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        public string GetCustomerTypeBadge(string cType)
        {
            if (string.Equals(cType, "Visitor", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-warning text-dark'>Visitor</span>";
            }
            else if (string.Equals(cType, "DirectCash", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-success'>Direct Cash</span>";
            }
            else
            {
                return "<span class='badge badge-primary'>Monthly Account</span>";
            }
        }

        #endregion

        private void ShowAlert(string message, string alertType)
        {
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{message}<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }
    }
}

