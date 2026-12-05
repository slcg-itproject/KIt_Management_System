using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bar_Reports : System.Web.UI.Page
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
                "Bar_Reports.aspx?bar=" + BarDatabaseHelper.GetActiveBarSystem()))
            { Response.Redirect("~/AccessDenied.aspx"); return; }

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

                string currentMonth = DateTime.Now.ToString("yyyy-MM");
                txtCrossMonth.Text = currentMonth;
                txtPLMonth.Text = currentMonth;
                txtSalesFromDate.Text = DateTime.Now.ToString("yyyy-MM-01");
                txtSalesToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                UpdateUIForActiveSystem();
                LoadStationsDropdown();
                GenerateCrossAccount();
            }
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";

            lblCurrentStation.Text = station;
            lblPageTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                ? "Senior Sailors' Bar - Financial & Accounting Reports"
                : "Officers' Bar - Financial & Accounting Reports";
        }

        protected void ddlSystemSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (!(PermissionManager.IsSuperAdminNic(nic) ||
                  string.Equals(Session["User_type"] as string, "Admin", StringComparison.OrdinalIgnoreCase)))
            { Response.Redirect("~/AccessDenied.aspx"); return; }
            Session["Bar_System_Mode"] = ddlSystemSelector.SelectedValue;
            UpdateUIForActiveSystem();
            LoadStationsDropdown();
            GenerateCrossAccount();
        }

        private void LoadStationsDropdown()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT LocationID, StationName FROM dbo.Bar_Locations WHERE IsActive = 1 ORDER BY StationName", conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlCrossStation.DataSource = dt;
                    ddlCrossStation.DataTextField = "StationName";
                    ddlCrossStation.DataValueField = "LocationID";
                    ddlCrossStation.DataBind();

                    string currStation = BarDatabaseHelper.GetCurrentOperatorStation();
                    ListItem li = ddlCrossStation.Items.FindByText(currStation);
                    if (li != null) ddlCrossStation.SelectedValue = li.Value;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading stations: " + ex.Message, "danger");
            }
        }

        #region Navigation Tabs

        protected void tabBtnCrossAccount_Click(object sender, EventArgs e)
        {
            SetActiveTab(1);
            GenerateCrossAccount();
        }

        protected void tabBtnDailySales_Click(object sender, EventArgs e)
        {
            SetActiveTab(2);
            LoadDailySales();
        }

        protected void tabBtnCashBook_Click(object sender, EventArgs e)
        {
            SetActiveTab(3);
            LoadCashBook();
        }

        protected void tabBtnProfitLoss_Click(object sender, EventArgs e)
        {
            SetActiveTab(4);
            CalculateProfitLoss();
        }

        protected void tabBtnMemberStatement_Click(object sender, EventArgs e)
        {
            SetActiveTab(5);
        }

        private void SetActiveTab(int tabIndex)
        {
            tabBtnCrossAccount.CssClass = (tabIndex == 1) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnDailySales.CssClass = (tabIndex == 2) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnCashBook.CssClass = (tabIndex == 3) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnProfitLoss.CssClass = (tabIndex == 4) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnMemberStatement.CssClass = (tabIndex == 5) ? "nav-link active fw-bold" : "nav-link fw-bold";

            pnlCrossAccount.Visible = (tabIndex == 1);
            pnlDailySales.Visible = (tabIndex == 2);
            pnlCashBook.Visible = (tabIndex == 3);
            pnlProfitLoss.Visible = (tabIndex == 4);
            pnlMemberStatement.Visible = (tabIndex == 5);
        }

        #endregion

        #region Monthly Stock Cross-Account (CROSACOUNT / CROSS AC)

        protected void btnGenerateCrossAccount_Click(object sender, EventArgs e)
        {
            GenerateCrossAccount();
        }

        private void GenerateCrossAccount()
        {
            string monthYear = txtCrossMonth.Text.Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            DateTime monthStart;
            if (!DateTime.TryParseExact(monthYear, "yyyy-MM", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out monthStart))
            { ShowAlert("Enter a valid billing month.", "warning"); return; }
            DateTime monthEnd = monthStart.AddMonths(1);

            int locId = 0;
            if (ddlCrossStation.SelectedItem != null)
            {
                int.TryParse(ddlCrossStation.SelectedValue, out locId);
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    // Keep historical movement and financial valuation separate.
                    // Pending/rejected purchases have no ledger receipt or batch.
                    string sql = @"
                        WITH movement AS (
                            SELECT l.ItemID,
                              SUM(CASE WHEN l.TransactionDate<@mStart THEN l.QtyTotsOrUnits ELSE 0 END) OpeningStockQty,
                              SUM(CASE WHEN l.TransactionDate>=@mStart AND l.MovementType='PURCHASE_RECEIPT' THEN l.QtyTotsOrUnits ELSE 0 END) PurchasedQty,
                              SUM(CASE WHEN l.TransactionDate>=@mStart AND l.MovementType='POS_SALE' THEN -l.QtyTotsOrUnits ELSE 0 END) SoldQty,
                              SUM(CASE WHEN l.TransactionDate>=@mStart AND l.MovementType='SALE_REVERSAL' THEN l.QtyTotsOrUnits ELSE 0 END) ReversedQty,
                              SUM(CASE WHEN l.TransactionDate>=@mStart AND l.MovementType='DAMAGE_EXPIRED' THEN -l.QtyTotsOrUnits ELSE 0 END) DamagedQty,
                              SUM(CASE WHEN l.TransactionDate>=@mStart AND l.MovementType='STOCK_ADJUSTMENT' THEN l.QtyTotsOrUnits ELSE 0 END) AdjustmentQty,
                              SUM(l.QtyTotsOrUnits) ClosingStockQty
                            FROM dbo.Bar_Stock_Ledger l
                            WHERE l.LocationID=@locId AND l.TransactionDate<@mEnd
                            GROUP BY l.ItemID
                        ), sales AS (
                            SELECT d.ItemID,
                              SUM(CASE WHEN a.AllocationID IS NULL THEN d.SubTotal
                                       ELSE a.Quantity*a.UnitPrice END) SalesRevenue,
                              SUM(CASE WHEN a.AllocationID IS NULL THEN d.Quantity*ISNULL(i.CurrentPurchasePrice,0)
                                       WHEN pi.PurchaseItemID IS NOT NULL THEN a.Quantity*pi.UnitCostPrice*pi.ReceivedQuantity/NULLIF(b.ReceivedQuantity,0)
                                       WHEN i.SalesUnit='Tot' THEN a.Quantity*b.CostPerPurchaseUnit/NULLIF(FLOOR(i.BottleVolumeML/NULLIF(i.TotVolumeML,0)),0)
                                       ELSE a.Quantity*b.CostPerPurchaseUnit END) COGS
                            FROM dbo.Bar_Sale_Details d
                            JOIN dbo.Bar_Sales_Headers h ON h.SaleID=d.SaleID
                            JOIN dbo.Bar_Items i ON i.ItemID=d.ItemID
                            LEFT JOIN dbo.Bar_Sale_Batch_Allocations a ON a.SaleDetailID=d.SaleDetailID
                            LEFT JOIN dbo.Bar_Stock_Batches b ON b.BatchID=a.BatchID
                            LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID
                            WHERE h.LocationID=@locId AND h.SaleDate>=@mStart AND h.SaleDate<@mEnd AND h.IsCancelled=0
                            GROUP BY d.ItemID
                        ), available AS (
                            SELECT ItemID,SUM(RemainingQuantity) AvailableStockQty
                            FROM dbo.Bar_Stock_Batches
                            WHERE LocationID=@locId AND RemainingQuantity>0
                            GROUP BY ItemID
                        )
                        SELECT i.ItemID,i.ItemName,i.SalesUnit AS ServingUnit,
                               i.CurrentPurchasePrice AS UnitCostPrice,i.CurrentSalesPrice AS SellingPrice,
                               CASE WHEN ISNULL(m.OpeningStockQty,0)<0 THEN 0 ELSE ISNULL(m.OpeningStockQty,0) END OpeningStockQty,
                               ISNULL(m.PurchasedQty,0) PurchasedQty,ISNULL(m.SoldQty,0) SoldQty,
                               ISNULL(m.ReversedQty,0) ReversedQty,ISNULL(m.DamagedQty,0) DamagedQty,
                               ISNULL(m.AdjustmentQty,0) AdjustmentQty,
                               CASE WHEN ISNULL(m.ClosingStockQty,0)<0 THEN 0 ELSE ISNULL(m.ClosingStockQty,0) END ClosingStockQty,
                               ISNULL(av.AvailableStockQty,0) AvailableStockQty,
                               ISNULL(s.COGS,0) COGS,ISNULL(s.SalesRevenue,0) SalesRevenue,
                               ISNULL(s.SalesRevenue,0)-ISNULL(s.COGS,0) GrossProfit
                        FROM dbo.Bar_Items i
                        LEFT JOIN movement m ON m.ItemID=i.ItemID
                        LEFT JOIN sales s ON s.ItemID=i.ItemID
                        LEFT JOIN available av ON av.ItemID=i.ItemID
                        WHERE i.IsActive = 1
                          AND (m.ItemID IS NOT NULL OR s.ItemID IS NOT NULL OR av.ItemID IS NOT NULL)
                        ORDER BY i.ItemName";

                    DataTable dt = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }

                    decimal totRevenue = 0;
                    decimal totCOGS = 0;
                    decimal totGrossProfit = 0;

                    foreach (DataRow r in dt.Rows)
                    {
                        totRevenue += Convert.ToDecimal(r["SalesRevenue"]);
                        totCOGS += Convert.ToDecimal(r["COGS"]);
                        totGrossProfit += Convert.ToDecimal(r["GrossProfit"]);
                    }

                    lblCrossTotalRevenue.Text = totRevenue.ToString("N2");
                    lblCrossTotalCOGS.Text = totCOGS.ToString("N2");
                    lblCrossTotalProfit.Text = totGrossProfit.ToString("N2");
                    decimal margin = (totRevenue > 0) ? (totGrossProfit / totRevenue) * 100 : 0;
                    lblCrossMarginPercent.Text = margin.ToString("F2");

                    gvCrossAccount.DataSource = dt;
                    gvCrossAccount.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error generating Cross-Account: " + ex.Message, "danger");
            }
        }

        protected void btnExportCrossExcel_Click(object sender, EventArgs e)
        {
            ExportGridToCSV(gvCrossAccount, $"Wardroom_Bar_CROSACOUNT_{txtCrossMonth.Text.Trim()}.csv");
        }

        #endregion

        #region Daily Sales & POS Summary

        protected void btnFilterDailySales_Click(object sender, EventArgs e)
        {
            LoadDailySales();
        }

        private void LoadDailySales()
        {
            DateTime fDate;
            if (!DateTime.TryParse(txtSalesFromDate.Text.Trim(), out fDate))
            { ShowAlert("Enter a valid From Date.", "warning"); return; }

            DateTime tDate;
            if (!DateTime.TryParse(txtSalesToDate.Text.Trim(), out tDate) || tDate.Date < fDate.Date)
            { ShowAlert("Enter a valid To Date on or after the From Date.", "warning"); return; }
            tDate = tDate.AddDays(1); // include full day

            string sType = ddlSalesTypeFilter.SelectedValue;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT 
                            s.SaleID, 
                            s.ReceiptNo, 
                            s.SaleDate, 
                            s.CreatedDate,
                            l.StationName, 
                            s.CustomerType, 
                            s.CustomerOfficialNo, 
                            s.CustomerName, 
                            s.TotalAmount, 
                            s.OperatorLoginID 
                        FROM dbo.Bar_Sales_Headers s
                        INNER JOIN dbo.Bar_Locations l ON s.LocationID = l.LocationID
                        WHERE s.SaleDate >= @fDate AND s.SaleDate < @tDate AND s.IsCancelled = 0 ";

                    if (sType != "ALL")
                    {
                        sql += " AND s.CustomerType = @sType ";
                    }

                    sql += " ORDER BY s.SaleID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate);
                        cmd.Parameters.AddWithValue("@tDate", tDate);
                        if (sType != "ALL") cmd.Parameters.AddWithValue("@sType", sType);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        decimal grandTotal = 0;
                        decimal accountTotal = 0;
                        decimal cashTotal = 0;

                        foreach (DataRow r in dt.Rows)
                        {
                            decimal amt = Convert.ToDecimal(r["TotalAmount"]);
                            string ct = r["CustomerType"].ToString();
                            grandTotal += amt;
                            if (ct == "MonthlyAccount") accountTotal += amt;
                            else cashTotal += amt;
                        }

                        lblDailyTotalSales.Text = grandTotal.ToString("N2");
                        lblDailyAccountSales.Text = accountTotal.ToString("N2");
                        lblDailyCashSales.Text = cashTotal.ToString("N2");

                        gvDailySales.DataSource = dt;
                        gvDailySales.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading daily sales: " + ex.Message, "danger");
            }
        }

        protected void btnExportDailySalesExcel_Click(object sender, EventArgs e)
        {
            ExportGridToCSV(gvDailySales, $"Wardroom_Bar_Daily_Sales_{DateTime.Now:yyyyMMdd}.csv");
        }

        #endregion

        #region Cash Book & Transactions (CSH SUMARY)

        private void LoadCashBook()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId;
                    using (SqlCommand location = new SqlCommand(
                        "SELECT TOP 1 LocationID FROM dbo.Bar_Locations WHERE StationName=@station AND IsActive=1", conn))
                    {
                        location.Parameters.AddWithValue("@station", BarDatabaseHelper.GetCurrentOperatorStation() ?? "");
                        object id = location.ExecuteScalar();
                        locId = id == null ? 0 : Convert.ToInt32(id);
                    }

                    string sql = @"
                        SELECT TOP 50 
                            TransactionDate, 
                            TransType, 
                            ReferenceNo, 
                            Description, 
                            CashIn, 
                            CashOut, 
                            Balance, 
                            OperatorLoginID 
                        FROM dbo.Bar_Cash_Transactions 
                        WHERE LocationID = @locId 
                        ORDER BY CashTransID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvCashBook.DataSource = dt;
                        gvCashBook.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading cash book: " + ex.Message, "danger");
            }
        }

        protected void btnExportCashExcel_Click(object sender, EventArgs e)
        {
            ExportGridToCSV(gvCashBook, $"Wardroom_Bar_Cash_Book_{DateTime.Now:yyyyMMdd}.csv");
        }

        #endregion

        #region Profit & Loss Summary (PRO&LOST)

        protected void btnGeneratePL_Click(object sender, EventArgs e)
        {
            CalculateProfitLoss();
        }

        private void CalculateProfitLoss()
        {
            string monthYear = txtPLMonth.Text.Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            DateTime mStart;
            if (!DateTime.TryParseExact(monthYear, "yyyy-MM", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out mStart))
            { ShowAlert("Enter a valid Profit & Loss month.", "warning"); return; }
            DateTime mEnd = mStart.AddMonths(1);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // Calculate sales revenue & COGS across all stations for the month
                    string sql = @"
                        SELECT 
                            ISNULL(SUM(CASE WHEN a.AllocationID IS NULL THEN d.SubTotal
                                            ELSE a.Quantity*a.UnitPrice END), 0) AS GrossRevenue,
                            ISNULL(SUM(CASE WHEN a.AllocationID IS NULL THEN d.Quantity * ISNULL(i.CurrentPurchasePrice,0)
                                 WHEN pi.PurchaseItemID IS NOT NULL THEN a.Quantity * pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity,0)
                                 WHEN i.SalesUnit='Tot' THEN a.Quantity * b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML,0)),0)
                                 ELSE a.Quantity * b.CostPerPurchaseUnit END), 0) AS CostOfSales
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON d.SaleID = h.SaleID
                        LEFT JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        LEFT JOIN dbo.Bar_Sale_Batch_Allocations a ON a.SaleDetailID=d.SaleDetailID
                        LEFT JOIN dbo.Bar_Stock_Batches b ON b.BatchID=a.BatchID
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID
                        WHERE h.SaleDate >= @mStart AND h.SaleDate < @mEnd AND h.IsCancelled=0";

                    decimal grossRev = 0;
                    decimal cogs = 0;

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mStart", mStart);
                        cmd.Parameters.AddWithValue("@mEnd", mEnd);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                grossRev = Convert.ToDecimal(rdr["GrossRevenue"]);
                                cogs = Convert.ToDecimal(rdr["CostOfSales"]);
                            }
                        }
                    }

                    // Damage loss
                    string dmgSql = @"
                        SELECT ISNULL(SUM(CASE
                          WHEN a.AdjustmentAllocationID IS NULL THEN -l.QtyTotsOrUnits*ISNULL(i.CurrentPurchasePrice,0)
                          WHEN pi.PurchaseItemID IS NOT NULL THEN a.Quantity*pi.UnitCostPrice*pi.ReceivedQuantity/NULLIF(b.ReceivedQuantity,0)
                          WHEN i.SalesUnit='Tot' THEN a.Quantity*b.CostPerPurchaseUnit/NULLIF(FLOOR(i.BottleVolumeML/NULLIF(i.TotVolumeML,0)),0)
                          ELSE a.Quantity*b.CostPerPurchaseUnit END),0) AS DamageLoss
                        FROM dbo.Bar_Stock_Ledger l
                        JOIN dbo.Bar_Items i ON l.ItemID=i.ItemID
                        LEFT JOIN dbo.Bar_Stock_Adjustment_Batch_Allocations a ON a.LedgerID=l.LedgerID
                        LEFT JOIN dbo.Bar_Stock_Batches b ON b.BatchID=a.BatchID
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID
                        WHERE l.TransactionDate>=@mStart AND l.TransactionDate<@mEnd
                          AND l.QtyTotsOrUnits<0
                          AND l.MovementType IN ('DAMAGE_EXPIRED','STOCK_ADJUSTMENT')";

                    decimal dmgLoss = 0;
                    using (SqlCommand cmdDmg = new SqlCommand(dmgSql, conn))
                    {
                        cmdDmg.Parameters.AddWithValue("@mStart", mStart);
                        cmdDmg.Parameters.AddWithValue("@mEnd", mEnd);
                        var obj = cmdDmg.ExecuteScalar();
                        if (obj != null && obj != DBNull.Value) dmgLoss = Convert.ToDecimal(obj);
                    }

                    decimal grossProfit = grossRev - cogs;
                    decimal netSurplus = grossProfit - dmgLoss;

                    lblPLGrossRevenue.Text = grossRev.ToString("N2");
                    lblPLCostOfSales.Text = cogs.ToString("N2");
                    lblPLGrossProfit.Text = grossProfit.ToString("N2");
                    lblPLDamageLoss.Text = dmgLoss.ToString("N2");
                    lblPLNetSurplus.Text = netSurplus.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error calculating Profit & Loss: " + ex.Message, "danger");
            }
        }

        #endregion

        #region Member Consumption Statement

        protected void btnSearchMemberStatement_Click(object sender, EventArgs e)
        {
            string q = txtMemberStatementSearch.Text.Trim();
            if (string.IsNullOrEmpty(q)) return;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT DISTINCT TOP 15 CustomerNIC, CustomerOfficialNo, CustomerName 
                        FROM dbo.Bar_Sales_Headers 
                        WHERE CustomerType = 'MonthlyAccount' 
                          AND IsCancelled = 0
                          AND (CustomerOfficialNo LIKE @q OR CustomerNIC LIKE @q OR CustomerName LIKE @q)
                        ORDER BY CustomerOfficialNo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlMemberStatementResults.Items.Clear();

                        if (dt.Rows.Count == 0)
                        {
                            ddlMemberStatementResults.Visible = false;
                            divMemberStatementDetails.Visible = false;
                            ShowAlert("No consumption records found for member: " + q, "warning");
                            return;
                        }

                        foreach (DataRow r in dt.Rows)
                        {
                            string off = r["CustomerOfficialNo"].ToString();
                            string name = r["CustomerName"].ToString();
                            string nic = r["CustomerNIC"].ToString();
                            ddlMemberStatementResults.Items.Add(new ListItem($"{off} - {name} ({nic})", nic));
                        }

                        ddlMemberStatementResults.Visible = true;
                        LoadMemberStatement(ddlMemberStatementResults.Items[0].Value, ddlMemberStatementResults.Items[0].Text);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error searching member: " + ex.Message, "danger");
            }
        }

        protected void ddlMemberStatementResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMemberStatement(ddlMemberStatementResults.SelectedValue, ddlMemberStatementResults.SelectedItem.Text);
        }

        private void LoadMemberStatement(string nic, string title)
        {
            lblStatementMemberTitle.Text = (BarDatabaseHelper.GetActiveBarSystem() == BarDatabaseHelper.SystemSeniorSailors
                ? "Senior Sailors' Bar" : "Officers' Bar") + " Consumption Statement: " + Server.HtmlEncode(title);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT 
                            s.ReceiptNo, 
                            s.SaleDate, 
                            s.CreatedDate,
                            l.StationName, 
                            s.TotalAmount, 
                            s.OperatorLoginID 
                        FROM dbo.Bar_Sales_Headers s
                        INNER JOIN dbo.Bar_Locations l ON s.LocationID = l.LocationID
                        WHERE s.CustomerNIC = @nic AND s.CustomerType='MonthlyAccount' AND s.IsCancelled = 0
                        ORDER BY s.SaleID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        decimal total = 0;
                        foreach (DataRow row in dt.Rows) total += Convert.ToDecimal(row["TotalAmount"]);
                        lblStatementTotal.Text = total.ToString("N2");

                        gvMemberStatement.DataSource = dt;
                        gvMemberStatement.DataBind();
                        divMemberStatementDetails.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading statement: " + ex.Message, "danger");
            }
        }

        #endregion

        private void ExportGridToCSV(GridView gv, string fileName)
        {
            Response.Clear();
            Response.Buffer = true;
            string safeName = Regex.Replace(fileName, "[^A-Za-z0-9_.-]", "_");
            Response.AddHeader("content-disposition", "attachment;filename=" + safeName);
            Response.ContentEncoding = Encoding.UTF8;
            Response.ContentType = "text/csv; charset=utf-8";

            using (StringWriter sw = new StringWriter())
            {
                bool first = true;
                for (int i = 0; i < gv.Columns.Count; i++)
                {
                    if (gv.Columns[i] is BoundField)
                    {
                        if (!first) sw.Write(",");
                        sw.Write("\"" + gv.Columns[i].HeaderText.Replace("\"", "\"\"") + "\"");
                        first = false;
                    }
                }
                sw.WriteLine();

                foreach (GridViewRow row in gv.Rows)
                {
                    first = true;
                    for (int i = 0; i < gv.Columns.Count; i++)
                    {
                        if (gv.Columns[i] is BoundField)
                        {
                            string value = HttpUtility.HtmlDecode(row.Cells[i].Text).Trim();
                            if (!first) sw.Write(",");
                            sw.Write("\"" + value.Replace("\"", "\"\"") + "\"");
                            first = false;
                        }
                    }
                    sw.WriteLine();
                }

            Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{Server.HtmlEncode(message)}<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";
        }
    }
}

