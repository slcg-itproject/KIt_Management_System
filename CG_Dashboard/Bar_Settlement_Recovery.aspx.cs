using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace CG_Dashboard
{
    public partial class Bar_Settlement_Recovery : System.Web.UI.Page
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
                txtBillingMonth.Text = currentMonth;
                txtSalaryMonth.Text = currentMonth;
                txtHistMonth.Text = currentMonth;
                txtHistFromDate.Text = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToString("yyyy-MM-dd");
                txtHistToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtCashEntryDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtCashFilterFrom.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
                txtCashFilterTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtMessSubMonth.Text = currentMonth;

                string pageMode = ResolveQueryPageMode();
                ViewState["PageMode"] = pageMode;

                LoadRecoveryPrinters();
                UpdateUIForActiveSystem();
                if (pageMode == "consumption")
                {
                    SetActiveTab(4);
                    ToggleHistoryFilterInputs();
                }
                else if (pageMode == "cash")
                {
                    ShowCashHubPanel();
                }
                else if (pageMode == "recovery")
                {
                    SetActiveTab(2);
                    LoadRecentRecoveries();
                    FocusControlByClientId(txtMemberSearch, false);
                }
                else if (pageMode == "cashio")
                {
                    ShowCashPaymentReceivePanel();
                    PopulateCashTransTypes();
                    LoadCashBookEntries();
                }
                else if (pageMode == "admin")
                {
                    ShowAdminHubPanel();
                }
                else if (pageMode == "messsub")
                {
                    ShowMessSubPanel();
                    InitializeMessSubView();
                }
                else
                {
                    SetActiveTab(1);
                    LoadMonthlyBillsGrid();
                    LoadRecentRecoveries();
                }
            }
        }

        private string ResolveQueryPageMode()
        {
            string m = (Request.QueryString["mode"] ?? "").Trim().ToLowerInvariant();
            if (m == "consumption" || m == "cash" || m == "recovery" || m == "cashio" || m == "admin" || m == "messsub")
            {
                return m;
            }
            return "billing";
        }

        private string GetPageMode()
        {
            string m = ViewState["PageMode"] as string;
            if (!string.IsNullOrEmpty(m)) return m;
            return ResolveQueryPageMode();
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            bool hasValidStation = !string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);

            string pageMode = GetPageMode();
            string systemDisplay = (activeSystem == BarDatabaseHelper.SystemSeniorSailors) ? "Senior Sailors' Bar" : "Officers' Bar";
            ulRecoveryTabs.Visible = (pageMode == "billing");

            hlBackToQuickAccess.Visible = (activeSystem == BarDatabaseHelper.SystemOfficers);
            hlBackToCashHub.Visible = (pageMode == "recovery" || pageMode == "cashio");
            hlBackToCashHub.NavigateUrl = $"~/Bar_Settlement_Recovery.aspx?bar={activeSystem}&mode=cash";
            hlBackToAdminHub.Visible = (pageMode == "messsub");
            hlBackToAdminHub.NavigateUrl = $"~/Bar_Settlement_Recovery.aspx?bar={activeSystem}&mode=admin";
            hlGoIndividualRecovery.NavigateUrl = $"~/Bar_Settlement_Recovery.aspx?bar={activeSystem}&mode=recovery";
            hlGoCashPaymentReceive.NavigateUrl = $"~/Bar_Settlement_Recovery.aspx?bar={activeSystem}&mode=cashio";
            hlGoMessSubAmount.NavigateUrl = $"~/Bar_Settlement_Recovery.aspx?bar={activeSystem}&mode=messsub";
            hlGoMonthlyRecoverySale.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=recovery";

            lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            if (pageMode == "consumption")
            {
                lblPageTitle.Text = $"{systemDisplay} - Individual Consumption";
                lblPageSubtitle.InnerText = "Search any person to view Credit (Monthly Account) & Cash transactions, liquor/items consumed, and previous months history";
            }
            else if (pageMode == "cash")
            {
                lblPageTitle.Text = $"{systemDisplay} - Cash Payment";
                lblPageSubtitle.InnerText = "Choose Individual Recovery to settle member accounts or Cash Payment / Receive for bar cash book entries";
            }
            else if (pageMode == "recovery")
            {
                lblPageTitle.Text = $"{systemDisplay} - Individual Recovery";
                lblPageSubtitle.InnerText = "Search a member to inspect pending monthly bills and record direct recovery payments";
            }
            else if (pageMode == "cashio")
            {
                lblPageTitle.Text = $"{systemDisplay} - Cash Payment / Receive";
                lblPageSubtitle.InnerText = "Record direct bar cash receipts and cash payments and monitor station cash balance";
            }
            else if (pageMode == "admin")
            {
                lblPageTitle.Text = $"{systemDisplay} - Admin User";
                lblPageSubtitle.InnerText = "Administrative controls for Mess Subscription charges and Generate Monthly Recovery Sale";
            }
            else if (pageMode == "messsub")
            {
                lblPageTitle.Text = $"{systemDisplay} - Mess Sub Amount";
                lblPageSubtitle.InnerText = "Enter Mess Subscription amount and select personnel to deduct for the considering month";
            }
            else
            {
                lblPageTitle.Text = $"{systemDisplay} - Monthly Bills & Salary Recovery";
                lblPageSubtitle.InnerText = "Consolidate cross-station monthly consumption, process direct settlements & generate salary deduction schedules";
            }

            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}");
            if (!canPerformActions || !hasValidStation)
            {
                btnRunConsolidation.Enabled = false;
                btnRunConsolidation.CssClass = "btn btn-secondary fw-bold disabled";
                btnConfirmDirectPayment.Enabled = false;
                btnConfirmDirectPayment.CssClass = "btn btn-secondary btn-lg w-100 fw-bold shadow-sm disabled";
                btnConfirmAllDeductions.Enabled = false;
                btnConfirmAllDeductions.CssClass = "btn btn-secondary fw-bold disabled";
                btnSubmitCashEntry.Enabled = false;
                btnSubmitCashEntry.CssClass = "btn btn-secondary btn-lg btn-block w-100 font-weight-bold shadow-sm disabled";
                btnApplyMessSubAmount.Enabled = false;
                btnApplyMessSubAmount.CssClass = "btn btn-secondary btn-lg font-weight-bold shadow-sm disabled";
            }
            else
            {
                btnRunConsolidation.Enabled = true;
                btnRunConsolidation.CssClass = "btn btn-primary fw-bold";
                btnConfirmDirectPayment.Enabled = true;
                btnConfirmDirectPayment.CssClass = "btn btn-success btn-lg btn-block w-100 fw-bold shadow-sm btn-enter-focus";
                btnConfirmAllDeductions.Enabled = true;
                btnConfirmAllDeductions.CssClass = "btn btn-success fw-bold";
                btnSubmitCashEntry.Enabled = true;
                UpdateCashDirectionSubmitButtonStyle();
                btnApplyMessSubAmount.Enabled = true;
                btnApplyMessSubAmount.CssClass = "btn btn-success btn-lg font-weight-bold shadow-sm";
            }
        }

        protected void ddlSystemSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["Bar_System_Mode"] = ddlSystemSelector.SelectedValue;
            UpdateUIForActiveSystem();
            string pageMode = GetPageMode();
            if (pageMode == "billing")
            {
                LoadMonthlyBillsGrid();
                LoadRecentRecoveries();
                LoadSalarySchedule();
            }
            else if (pageMode == "recovery")
            {
                pnlPayMemberDetails.Visible = false;
                ddlMemberResults.Items.Clear();
                ddlMemberResults.Visible = false;
                LoadRecentRecoveries();
            }
            else if (pageMode == "cashio")
            {
                LoadCashBookEntries();
            }
            else if (pageMode == "messsub")
            {
                ViewState["MessSubSelectedNics"] = new System.Collections.Generic.List<string>();
                ddlMessSubStationFilter.Items.Clear();
                InitializeMessSubView();
            }
            pnlHistSelectedCustomer.Visible = false;
            pnlHistReportResults.Visible = false;
            ddlHistCustomerResults.Items.Clear();
            divHistCustomerSelectRow.Visible = false;
            gvHistMonthHistory.DataSource = null;
            gvHistMonthHistory.DataBind();
        }

        #region Navigation Tabs

        protected void tabBtnConsolidate_Click(object sender, EventArgs e)
        {
            SetActiveTab(1);
            LoadMonthlyBillsGrid();
        }

        private void FocusControlByClientId(Control ctrl, bool selectText = false)
        {
            if (ctrl == null || !ctrl.Visible) return;
            string script = selectText
                ? $"setTimeout(function(){{ var el=document.getElementById('{ctrl.ClientID}'); if(el && !el.disabled){{ el.focus(); if(el.select) el.select(); }} }}, 40);"
                : $"setTimeout(function(){{ var el=document.getElementById('{ctrl.ClientID}'); if(el && !el.disabled){{ el.focus(); }} }}, 40);";
            ScriptManager.RegisterStartupScript(this, GetType(), "recFocus_" + ctrl.ClientID, script, true);
        }

        private void LoadRecoveryPrinters()
        {
            try
            {
                ddlRecoveryPrinters.Items.Clear();

                string defaultPrinter = "";
                try
                {
                    defaultPrinter = new PrinterSettings().PrinterName;
                }
                catch { }

                if (PrinterSettings.InstalledPrinters.Count == 0)
                {
                    ddlRecoveryPrinters.Items.Add(new ListItem("-- No Printers Found --", ""));
                    return;
                }

                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    bool isDefault = !string.IsNullOrEmpty(defaultPrinter) &&
                                     string.Equals(printer, defaultPrinter, StringComparison.OrdinalIgnoreCase);
                    string displayName = isDefault ? $"{printer} (Default)" : printer;
                    ddlRecoveryPrinters.Items.Add(new ListItem(displayName, printer));
                }

                string savedPrinter = Session["SelectedPosPrinter"] as string;
                string target = !string.IsNullOrEmpty(savedPrinter) ? savedPrinter : defaultPrinter;
                if (!string.IsNullOrEmpty(target) && ddlRecoveryPrinters.Items.FindByValue(target) != null)
                {
                    ddlRecoveryPrinters.SelectedValue = target;
                }

                string savedWidth = Session["SelectedThermalPaperSize"] as string;
                if (!string.IsNullOrEmpty(savedWidth) && ddlRecoveryPaperSize.Items.FindByValue(savedWidth) != null)
                {
                    ddlRecoveryPaperSize.SelectedValue = savedWidth;
                }
            }
            catch (Exception ex)
            {
                ddlRecoveryPrinters.Items.Clear();
                ddlRecoveryPrinters.Items.Add(new ListItem("Printer error: " + ex.Message, ""));
            }
        }

        protected void ddlRecoveryPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedPosPrinter"] = ddlRecoveryPrinters.SelectedValue;
        }

        protected void ddlRecoveryPaperSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedThermalPaperSize"] = ddlRecoveryPaperSize.SelectedValue;
        }

        protected void tabBtnDirectPay_Click(object sender, EventArgs e)
        {
            SetActiveTab(2);
            LoadRecentRecoveries();
            FocusControlByClientId(txtMemberSearch, false);
        }

        protected void tabBtnSalaryRecovery_Click(object sender, EventArgs e)
        {
            SetActiveTab(3);
            LoadSalarySchedule();
        }

        protected void tabBtnMemberHistory_Click(object sender, EventArgs e)
        {
            SetActiveTab(4);
        }

        private void SetActiveTab(int tabIndex)
        {
            tabBtnConsolidate.CssClass = (tabIndex == 1) ? "nav-link active font-weight-bold" : "nav-link font-weight-bold";
            tabBtnDirectPay.CssClass = (tabIndex == 2) ? "nav-link active font-weight-bold" : "nav-link font-weight-bold";
            tabBtnSalaryRecovery.CssClass = (tabIndex == 3) ? "nav-link active font-weight-bold" : "nav-link font-weight-bold";
            tabBtnMemberHistory.CssClass = (tabIndex == 4) ? "nav-link active font-weight-bold" : "nav-link font-weight-bold";

            pnlConsolidation.Visible = (tabIndex == 1);
            pnlDirectPayment.Visible = (tabIndex == 2);
            pnlSalaryRecovery.Visible = (tabIndex == 3);
            pnlMemberHistory.Visible = (tabIndex == 4);
            pnlCashHub.Visible = false;
            pnlCashPaymentReceive.Visible = false;
            pnlAdminHub.Visible = false;
            pnlMessSubManager.Visible = false;
        }

        private void ShowCashHubPanel()
        {
            pnlConsolidation.Visible = false;
            pnlDirectPayment.Visible = false;
            pnlSalaryRecovery.Visible = false;
            pnlMemberHistory.Visible = false;
            pnlCashHub.Visible = true;
            pnlCashPaymentReceive.Visible = false;
            pnlAdminHub.Visible = false;
            pnlMessSubManager.Visible = false;
        }

        private void ShowCashPaymentReceivePanel()
        {
            pnlConsolidation.Visible = false;
            pnlDirectPayment.Visible = false;
            pnlSalaryRecovery.Visible = false;
            pnlMemberHistory.Visible = false;
            pnlCashHub.Visible = false;
            pnlCashPaymentReceive.Visible = true;
            pnlAdminHub.Visible = false;
            pnlMessSubManager.Visible = false;
        }

        private void ShowAdminHubPanel()
        {
            pnlConsolidation.Visible = false;
            pnlDirectPayment.Visible = false;
            pnlSalaryRecovery.Visible = false;
            pnlMemberHistory.Visible = false;
            pnlCashHub.Visible = false;
            pnlCashPaymentReceive.Visible = false;
            pnlAdminHub.Visible = true;
            pnlMessSubManager.Visible = false;
        }

        private void ShowMessSubPanel()
        {
            pnlConsolidation.Visible = false;
            pnlDirectPayment.Visible = false;
            pnlSalaryRecovery.Visible = false;
            pnlMemberHistory.Visible = false;
            pnlCashHub.Visible = false;
            pnlCashPaymentReceive.Visible = false;
            pnlAdminHub.Visible = false;
            pnlMessSubManager.Visible = true;
        }

        #endregion

        #region Monthly Bill Consolidation

        protected void btnRunConsolidation_Click(object sender, EventArgs e)
        {
            string monthYear = txtBillingMonth.Text.Trim();
            if (string.IsNullOrEmpty(monthYear))
            {
                ShowAlert("Please select a billing month (YYYY-MM).", "warning");
                return;
            }

            DateTime monthStart;
            if (!DateTime.TryParse(monthYear + "-01", out monthStart))
            {
                monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                monthYear = monthStart.ToString("yyyy-MM");
            }
            DateTime monthEnd = monthStart.AddMonths(1);
            string prevMonth = monthStart.AddMonths(-1).ToString("yyyy-MM");
            string operatorNic = Session["NIC_Number"] as string;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    // 1. Identify all members with consumption in this month, outstanding from previous month, or active Mess Sub deduction
                    string queryMembersSql = @"
                        SELECT DISTINCT CustomerNIC, CustomerOfficialNo, CustomerName 
                        FROM (
                            SELECT CustomerNIC, CustomerOfficialNo, CustomerName 
                            FROM dbo.Bar_Sales_Headers 
                            WHERE CustomerType = 'MonthlyAccount' 
                              AND IsCancelled = 0
                              AND SaleDate >= @mStart AND SaleDate < @mEnd 
                              AND CustomerNIC IS NOT NULL
                            UNION
                            SELECT CustomerNIC, CustomerOfficialNo, CustomerName 
                            FROM dbo.Bar_Monthly_Bills 
                            WHERE BillingMonthYear = @prevMonth AND PendingRecoveryBalance > 0
                            UNION
                            SELECT CustomerNIC, CustomerOfficialNo, CustomerName
                            FROM dbo.Bar_Monthly_Mess_Subscriptions
                            WHERE BillingMonthYear = @mYear AND MessSubAmount > 0 AND ISNULL(SubStatus, 'Active') = 'Active'
                        ) AS M";

                    DataTable dtMembers = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(queryMembersSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        cmd.Parameters.AddWithValue("@prevMonth", prevMonth);
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dtMembers);
                    }

                    int billCount = 0;

                    foreach (DataRow mRow in dtMembers.Rows)
                    {
                        string cNIC = mRow["CustomerNIC"].ToString();
                        string cOff = mRow["CustomerOfficialNo"].ToString();
                        string cName = mRow["CustomerName"].ToString();

                        // A. Previous outstanding
                        decimal prevOutstanding = 0;
                        using (SqlCommand cmdPrev = new SqlCommand("SELECT ISNULL(PendingRecoveryBalance, 0) FROM dbo.Bar_Monthly_Bills WHERE BillingMonthYear = @pMonth AND CustomerNIC = @nic", conn))
                        {
                            cmdPrev.Parameters.AddWithValue("@pMonth", prevMonth);
                            cmdPrev.Parameters.AddWithValue("@nic", cNIC);
                            var obj = cmdPrev.ExecuteScalar();
                            if (obj != null && obj != DBNull.Value) prevOutstanding = Convert.ToDecimal(obj);
                        }

                        // B. Current consumption & location breakdown
                        decimal currentCons = 0;
                        DataTable dtBreakdown = new DataTable();
                        string brkSql = @"
                            SELECT LocationID, SUM(TotalAmount) AS StationTotal 
                            FROM dbo.Bar_Sales_Headers 
                            WHERE CustomerType = 'MonthlyAccount' 
                              AND IsCancelled = 0
                              AND CustomerNIC = @nic 
                              AND SaleDate >= @mStart AND SaleDate < @mEnd 
                            GROUP BY LocationID";

                        using (SqlCommand cmdBrk = new SqlCommand(brkSql, conn))
                        {
                            cmdBrk.Parameters.AddWithValue("@nic", cNIC);
                            cmdBrk.Parameters.AddWithValue("@mStart", monthStart);
                            cmdBrk.Parameters.AddWithValue("@mEnd", monthEnd);
                            SqlDataAdapter daB = new SqlDataAdapter(cmdBrk);
                            daB.Fill(dtBreakdown);
                        }

                        foreach (DataRow bRow in dtBreakdown.Rows)
                        {
                            currentCons += Convert.ToDecimal(bRow["StationTotal"]);
                        }

                        decimal messSubAmt = 0;
                        using (SqlCommand cmdMess = new SqlCommand("SELECT ISNULL(MessSubAmount, 0) FROM dbo.Bar_Monthly_Mess_Subscriptions WHERE BillingMonthYear = @mYear AND CustomerNIC = @nic AND ISNULL(SubStatus, 'Active') = 'Active'", conn))
                        {
                            cmdMess.Parameters.AddWithValue("@mYear", monthYear);
                            cmdMess.Parameters.AddWithValue("@nic", cNIC);
                            var mObj = cmdMess.ExecuteScalar();
                            if (mObj != null && mObj != DBNull.Value) messSubAmt = Convert.ToDecimal(mObj);
                        }

                        decimal consolidatedTotal = prevOutstanding + currentCons + messSubAmt;

                        // C. Check if bill already exists for (monthYear, cNIC)
                        long billId = 0;
                        decimal directPaid = 0;
                        decimal salaryDeduct = 0;

                        using (SqlCommand cmdCheck = new SqlCommand("SELECT BillID, DirectPaidAmount, ConfirmedSalaryDeduction FROM dbo.Bar_Monthly_Bills WHERE BillingMonthYear = @mYear AND CustomerNIC = @nic", conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@mYear", monthYear);
                            cmdCheck.Parameters.AddWithValue("@nic", cNIC);
                            using (SqlDataReader rdr = cmdCheck.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    billId = Convert.ToInt64(rdr["BillID"]);
                                    directPaid = Convert.ToDecimal(rdr["DirectPaidAmount"]);
                                    salaryDeduct = Convert.ToDecimal(rdr["ConfirmedSalaryDeduction"]);
                                }
                            }
                        }

                        decimal pendingBal = consolidatedTotal - directPaid - salaryDeduct;
                        if (pendingBal < 0) pendingBal = 0;

                        string status = (pendingBal == 0) ? "FullySettled" : ((directPaid > 0 || salaryDeduct > 0) ? "PartiallySettled" : "Unsettled");

                        if (billId > 0)
                        {
                            // Update
                            string upSql = @"
                                UPDATE dbo.Bar_Monthly_Bills 
                                SET PreviousOutstanding = @prev, 
                                    CurrentConsumption = @curr, 
                                    MessSubAmount = @messSub,
                                    ConsolidatedTotal = @total, 
                                    PendingRecoveryBalance = @pending, 
                                    BillStatus = @status, 
                                    GeneratedDate = GETDATE(), 
                                    GeneratedBy = @genBy 
                                WHERE BillID = @billId";

                            using (SqlCommand cmdUp = new SqlCommand(upSql, conn))
                            {
                                cmdUp.Parameters.AddWithValue("@prev", prevOutstanding);
                                cmdUp.Parameters.AddWithValue("@curr", currentCons);
                                cmdUp.Parameters.AddWithValue("@messSub", messSubAmt);
                                cmdUp.Parameters.AddWithValue("@total", consolidatedTotal);
                                cmdUp.Parameters.AddWithValue("@pending", pendingBal);
                                cmdUp.Parameters.AddWithValue("@status", status);
                                cmdUp.Parameters.AddWithValue("@genBy", operatorNic);
                                cmdUp.Parameters.AddWithValue("@billId", billId);
                                cmdUp.ExecuteNonQuery();
                            }

                            // Delete existing breakdown and re-insert
                            using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Bar_Monthly_Bill_Breakdown WHERE BillID = @billId", conn))
                            {
                                cmdDel.Parameters.AddWithValue("@billId", billId);
                                cmdDel.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Insert
                            string inSql = @"
                                INSERT INTO dbo.Bar_Monthly_Bills 
                                (BillingMonthYear, CustomerNIC, CustomerOfficialNo, CustomerName, PreviousOutstanding, CurrentConsumption, MessSubAmount, ConsolidatedTotal, DirectPaidAmount, ConfirmedSalaryDeduction, PendingRecoveryBalance, BillStatus, GeneratedDate, GeneratedBy)
                                VALUES 
                                (@mYear, @nic, @off, @name, @prev, @curr, @messSub, @total, 0.00, 0.00, @pending, @status, GETDATE(), @genBy);
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmdIn = new SqlCommand(inSql, conn))
                            {
                                cmdIn.Parameters.AddWithValue("@mYear", monthYear);
                                cmdIn.Parameters.AddWithValue("@nic", cNIC);
                                cmdIn.Parameters.AddWithValue("@off", cOff);
                                cmdIn.Parameters.AddWithValue("@name", cName);
                                cmdIn.Parameters.AddWithValue("@prev", prevOutstanding);
                                cmdIn.Parameters.AddWithValue("@curr", currentCons);
                                cmdIn.Parameters.AddWithValue("@messSub", messSubAmt);
                                cmdIn.Parameters.AddWithValue("@total", consolidatedTotal);
                                cmdIn.Parameters.AddWithValue("@pending", pendingBal);
                                cmdIn.Parameters.AddWithValue("@status", status);
                                cmdIn.Parameters.AddWithValue("@genBy", operatorNic);
                                billId = Convert.ToInt64(cmdIn.ExecuteScalar());
                            }
                        }

                        // Re-insert station breakdown
                        foreach (DataRow bRow in dtBreakdown.Rows)
                        {
                            int locId = Convert.ToInt32(bRow["LocationID"]);
                            decimal subTotal = Convert.ToDecimal(bRow["StationTotal"]);

                            string inBrk = @"
                                INSERT INTO dbo.Bar_Monthly_Bill_Breakdown (BillID, ConsumptionLocationID, LocationSubTotal)
                                VALUES (@billId, @locId, @subTotal)";

                            using (SqlCommand cmdIB = new SqlCommand(inBrk, conn))
                            {
                                cmdIB.Parameters.AddWithValue("@billId", billId);
                                cmdIB.Parameters.AddWithValue("@locId", locId);
                                cmdIB.Parameters.AddWithValue("@subTotal", subTotal);
                                cmdIB.ExecuteNonQuery();
                            }
                        }

                        billCount++;
                    }

                    LoadMonthlyBillsGrid();
                    ShowAlert($"Consolidation completed successfully! <strong>{billCount}</strong> member monthly bills processed for month <strong>{monthYear}</strong>.", "success");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error during bill consolidation: " + ex.Message, "danger");
            }
        }

        private void LoadMonthlyBillsGrid()
        {
            string monthYear = txtBillingMonth.Text.Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);
                    string sql = @"
                        SELECT 
                            BillID, 
                            BillingMonthYear, 
                            CustomerOfficialNo, 
                            CustomerName, 
                            PreviousOutstanding, 
                            CurrentConsumption, 
                            ISNULL(MessSubAmount, 0) AS MessSubAmount,
                            ConsolidatedTotal, 
                            DirectPaidAmount, 
                            ConfirmedSalaryDeduction, 
                            PendingRecoveryBalance, 
                            BillStatus 
                        FROM dbo.Bar_Monthly_Bills 
                        WHERE BillingMonthYear = @mYear 
                        ORDER BY CustomerOfficialNo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvMonthlyBills.DataSource = dt;
                        gvMonthlyBills.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading bills: " + ex.Message, "danger");
            }
        }

        protected void gvMonthlyBills_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewBreakdown")
            {
                long billId = Convert.ToInt64(e.CommandArgument);
                LoadStationBreakdownModal(billId);
            }
            else if (e.CommandName == "ViewHistory")
            {
                long billId = Convert.ToInt64(e.CommandArgument);
                OpenMemberHistoryFromBill(billId);
            }
        }

        private void LoadStationBreakdownModal(long billId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // Bill Info
                    using (SqlCommand cmd = new SqlCommand("SELECT CustomerName, CustomerOfficialNo, BillingMonthYear FROM dbo.Bar_Monthly_Bills WHERE BillID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", billId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                lblModalMemberName.Text = $"{rdr["CustomerOfficialNo"]} - {rdr["CustomerName"]}";
                                lblModalMonth.Text = rdr["BillingMonthYear"].ToString();
                            }
                        }
                    }

                    // Breakdown
                    string sql = @"
                        SELECT l.StationName, l.BaseName, b.LocationSubTotal 
                        FROM dbo.Bar_Monthly_Bill_Breakdown b
                        INNER JOIN dbo.Bar_Locations l ON b.ConsumptionLocationID = l.LocationID
                        WHERE b.BillID = @id
                        ORDER BY l.StationName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", billId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvModalBreakdown.DataSource = dt;
                        gvModalBreakdown.DataBind();
                    }

                    pnlBreakdownModal.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading station breakdown: " + ex.Message, "danger");
            }
        }

        protected void btnCloseBreakdownModal_Click(object sender, EventArgs e)
        {
            pnlBreakdownModal.Visible = false;
        }

        public string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "FullySettled": return "badge bg-success";
                case "PartiallySettled": return "badge bg-info text-dark";
                case "RecoveryRequested": return "badge bg-warning text-dark";
                default: return "badge bg-danger";
            }
        }

        protected void btnExportBillsExcel_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(gvMonthlyBills, $"Wardroom_Bar_Bills_{txtBillingMonth.Text.Trim()}.xlsx", "Monthly Bills");
        }

        #endregion

        #region Direct Payment Processing

        protected void btnSearchMember_Click(object sender, EventArgs e)
        {
            string q = txtMemberSearch.Text.Trim();
            if (string.IsNullOrEmpty(q)) return;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT DISTINCT TOP 15 CustomerNIC, CustomerOfficialNo, CustomerName 
                        FROM dbo.Bar_Monthly_Bills 
                        WHERE CustomerOfficialNo LIKE @q OR CustomerNIC LIKE @q OR CustomerName LIKE @q
                        ORDER BY CustomerOfficialNo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlMemberResults.Items.Clear();

                        if (dt.Rows.Count == 0)
                        {
                            ddlMemberResults.Visible = false;
                            pnlPayMemberDetails.Visible = false;
                            ShowAlert("No member bills found matching: " + q, "warning");
                            return;
                        }

                        foreach (DataRow r in dt.Rows)
                        {
                            string off = r["CustomerOfficialNo"].ToString();
                            string name = r["CustomerName"].ToString();
                            string nic = r["CustomerNIC"].ToString();
                            ddlMemberResults.Items.Add(new ListItem($"{off} - {name} ({nic})", $"{nic}|{off}|{name}"));
                        }

                        ddlMemberResults.Visible = true;
                        SelectPayMember(ddlMemberResults.Items[0].Value, focusAmount: true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error searching member: " + ex.Message, "danger");
            }
        }

        protected void ddlMemberResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectPayMember(ddlMemberResults.SelectedValue, focusAmount: true);
        }

        private void SelectPayMember(string val, bool focusAmount = true)
        {
            string[] parts = val.Split('|');
            if (parts.Length >= 3)
            {
                lblPayMemberNIC.Text = parts[0];
                lblPayMemberOffNo.Text = parts[1];
                lblPayMemberName.Text = parts[2];

                // Calculate total pending recovery across all months
                decimal totalPending = 0;
                try
                {
                    using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(PendingRecoveryBalance), 0) FROM dbo.Bar_Monthly_Bills WHERE CustomerNIC = @nic", conn))
                        {
                            cmd.Parameters.AddWithValue("@nic", parts[0]);
                            totalPending = Convert.ToDecimal(cmd.ExecuteScalar());
                        }
                    }
                }
                catch { }

                lblPayTotalPending.Text = totalPending.ToString("N2");
                txtPayAmount.Text = string.Empty;
                pnlPayMemberDetails.Visible = true;
                if (focusAmount)
                {
                    FocusControlByClientId(txtPayAmount, false);
                }
            }
        }

        protected void btnConfirmDirectPayment_Click(object sender, EventArgs e)
        {
            string nic = lblPayMemberNIC.Text.Trim();
            if (string.IsNullOrEmpty(nic))
            {
                ShowAlert("Please search and select a member first.", "warning");
                return;
            }

            decimal payAmount = 0;
            if (!decimal.TryParse(txtPayAmount.Text.Trim(), out payAmount) || payAmount <= 0)
            {
                ShowAlert("Please enter a valid positive payment amount.", "warning");
                return;
            }

            string payType = ddlPayMethod.SelectedValue;
            string remarks = txtPayRemarks.Text.Trim();
            string operatorNic = Session["NIC_Number"] as string;
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";

            string receiptNo = $"REC-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert into Bar_Recoveries
                            long recoveryId = 0;
                            string rSql = @"
                                INSERT INTO dbo.Bar_Recoveries 
                                (RecoveryReceiptNo, CustomerNIC, CustomerOfficialNo, ProcessingLocationID, PaymentType, AmountReceived, ConfirmationDate, RecoveryStatus, OperatorLoginID, Remarks, CreatedDate)
                                VALUES 
                                (@recNo, @nic, @off, @locId, @pType, @amt, CAST(GETDATE() AS DATE), 'Confirmed', @op, @rem, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmd = new SqlCommand(rSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@recNo", receiptNo);
                                cmd.Parameters.AddWithValue("@nic", nic);
                                cmd.Parameters.AddWithValue("@off", lblPayMemberOffNo.Text.Trim());
                                cmd.Parameters.AddWithValue("@locId", locId);
                                cmd.Parameters.AddWithValue("@pType", payType);
                                cmd.Parameters.AddWithValue("@amt", payAmount);
                                cmd.Parameters.AddWithValue("@op", operatorNic);
                                cmd.Parameters.AddWithValue("@rem", remarks);
                                recoveryId = Convert.ToInt64(cmd.ExecuteScalar());
                            }

                            // 2. If Cash, update Cash Transactions
                            if (payType == "Cash")
                            {
                                string cSql = @"
                                    DECLARE @lastBal DECIMAL(18,2) = 0;
                                    SELECT TOP 1 @lastBal = Balance FROM dbo.Bar_Cash_Transactions WHERE LocationID = @locId ORDER BY CashTransID DESC;

                                    INSERT INTO dbo.Bar_Cash_Transactions 
                                    (LocationID, TransactionDate, TransType, CashIn, CashOut, Balance, ReferenceNo, Description, OperatorLoginID)
                                    VALUES 
                                    (@locId, GETDATE(), 'DIRECT_BILL_PAYMENT', @amt, 0.00, (@lastBal + @amt), @recNo, @desc, @op);";

                                using (SqlCommand cmd = new SqlCommand(cSql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@locId", locId);
                                    cmd.Parameters.AddWithValue("@amt", payAmount);
                                    cmd.Parameters.AddWithValue("@recNo", receiptNo);
                                    cmd.Parameters.AddWithValue("@desc", $"Direct Bill Payment: {receiptNo} ({lblPayMemberOffNo.Text.Trim()})");
                                    cmd.Parameters.AddWithValue("@op", operatorNic);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // 3. Allocate payment to oldest unpaid bills
                            decimal remainingToAllocate = payAmount;
                            DataTable dtBills = new DataTable();
                            string bSql = "SELECT BillID, PendingRecoveryBalance, DirectPaidAmount FROM dbo.Bar_Monthly_Bills WHERE CustomerNIC = @nic AND PendingRecoveryBalance > 0 ORDER BY BillingMonthYear ASC";
                            using (SqlCommand cmd = new SqlCommand(bSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@nic", nic);
                                SqlDataAdapter da = new SqlDataAdapter(cmd);
                                da.Fill(dtBills);
                            }

                            foreach (DataRow r in dtBills.Rows)
                            {
                                if (remainingToAllocate <= 0) break;

                                long bId = Convert.ToInt64(r["BillID"]);
                                decimal pending = Convert.ToDecimal(r["PendingRecoveryBalance"]);
                                decimal directPaid = Convert.ToDecimal(r["DirectPaidAmount"]);

                                decimal alloc = Math.Min(remainingToAllocate, pending);
                                decimal newPending = pending - alloc;
                                decimal newDirect = directPaid + alloc;
                                string newStatus = (newPending == 0) ? "FullySettled" : "PartiallySettled";

                                // Update Bill
                                string upBSql = @"
                                    UPDATE dbo.Bar_Monthly_Bills 
                                    SET DirectPaidAmount = @newD, PendingRecoveryBalance = @newP, BillStatus = @status 
                                    WHERE BillID = @bId";
                                using (SqlCommand cmdUp = new SqlCommand(upBSql, conn, tran))
                                {
                                    cmdUp.Parameters.AddWithValue("@newD", newDirect);
                                    cmdUp.Parameters.AddWithValue("@newP", newPending);
                                    cmdUp.Parameters.AddWithValue("@status", newStatus);
                                    cmdUp.Parameters.AddWithValue("@bId", bId);
                                    cmdUp.ExecuteNonQuery();
                                }

                                // Insert Allocation
                                string aSql = "INSERT INTO dbo.Bar_Recovery_Allocations (RecoveryID, BillID, AllocatedAmount) VALUES (@rId, @bId, @alloc)";
                                using (SqlCommand cmdA = new SqlCommand(aSql, conn, tran))
                                {
                                    cmdA.Parameters.AddWithValue("@rId", recoveryId);
                                    cmdA.Parameters.AddWithValue("@bId", bId);
                                    cmdA.Parameters.AddWithValue("@alloc", alloc);
                                    cmdA.ExecuteNonQuery();
                                }

                                remainingToAllocate -= alloc;
                            }

                            tran.Commit();

                            txtPayAmount.Text = "";
                            txtPayRemarks.Text = "";
                            SelectPayMember(ddlMemberResults.SelectedValue, focusAmount: false);
                            LoadRecentRecoveries();
                            ShowAlert($"Direct payment of <strong>Rs. {payAmount:N2}</strong> recorded successfully! Receipt No: <strong>{receiptNo}</strong>", "success");
                            LoadRecoveryBillModal(recoveryId, isReprint: false);
                        }
                        catch (Exception exInner)
                        {
                            tran.Rollback();
                            ShowAlert("Failed to process payment: " + exInner.Message, "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Database error during payment: " + ex.Message, "danger");
            }
        }

        private void LoadRecentRecoveries()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT TOP 20 
                            RecoveryID,
                            RecoveryReceiptNo, 
                            CreatedDate, 
                            CustomerOfficialNo, 
                            PaymentType, 
                            AmountReceived, 
                            ISNULL(RecoveryStatus, 'Confirmed') AS RecoveryStatus,
                            OperatorLoginID 
                        FROM dbo.Bar_Recoveries 
                        WHERE ProcessingLocationID = @locId 
                        ORDER BY RecoveryID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvRecentRecoveries.DataSource = dt;
                        gvRecentRecoveries.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading recent recoveries: " + ex.Message, "danger");
            }
        }

        public string GetRecoveryStatusBadge(string status)
        {
            if (string.Equals(status, "Reversed", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-danger'>Voided</span>";
            }
            return "<span class='badge badge-success'>Confirmed</span>";
        }

        protected void gvRecoveries_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RecoveryStatus") ?? "Confirmed");
            bool isReversed = string.Equals(status, "Reversed", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase);

            var btnPrint = (e.Row.FindControl("btnPrintRecentRecovery") ?? e.Row.FindControl("btnPrevPrintRecovery")) as LinkButton;
            var btnVoid = (e.Row.FindControl("btnVoidRecentRecovery") ?? e.Row.FindControl("btnPrevVoidRecovery")) as LinkButton;

            if (btnPrint != null) btnPrint.Visible = !isReversed;
            if (btnVoid != null) btnVoid.Visible = !isReversed && PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_Settlement_Recovery.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
        }

        protected void gvRecoveries_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            long recoveryId;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out recoveryId) || recoveryId <= 0) return;

            if (e.CommandName == "PrintReceipt")
            {
                LoadRecoveryBillModal(recoveryId, isReprint: true);
            }
            else if (e.CommandName == "VoidRecovery")
            {
                OpenVoidRecoveryModal(recoveryId);
            }
        }

        protected void btnShowPreviousRecoveries_Click(object sender, EventArgs e)
        {
            lblPrevRecModalAlert.Text = "";
            if (string.IsNullOrWhiteSpace(txtPrevRecFromDate.Text))
            {
                txtPrevRecFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            }
            if (string.IsNullOrWhiteSpace(txtPrevRecToDate.Text))
            {
                txtPrevRecToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
            LoadPreviousRecoveriesGrid();
            pnlPreviousRecoveriesModal.Visible = true;
            FocusControlByClientId(txtPrevRecSearch, false);
        }

        protected void btnSearchPreviousRecoveries_Click(object sender, EventArgs e)
        {
            lblPrevRecModalAlert.Text = "";
            LoadPreviousRecoveriesGrid();
        }

        protected void btnClosePreviousRecoveries_Click(object sender, EventArgs e)
        {
            pnlPreviousRecoveriesModal.Visible = false;
        }

        private void LoadPreviousRecoveriesGrid()
        {
            DateTime fromDt;
            DateTime toDt;
            if (!DateTime.TryParse(txtPrevRecFromDate.Text.Trim(), out fromDt))
                fromDt = DateTime.Today.AddDays(-30);
            if (!DateTime.TryParse(txtPrevRecToDate.Text.Trim(), out toDt))
                toDt = DateTime.Today;
            if (toDt.Date < fromDt.Date)
            {
                lblPrevRecModalAlert.Text = "<div class='alert alert-warning py-1 px-2 mb-2 small'>To Date must be on or after From Date.</div>";
                return;
            }

            string q = txtPrevRecSearch.Text.Trim();

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT TOP 200
                            r.RecoveryID,
                            r.RecoveryReceiptNo,
                            r.CreatedDate,
                            ISNULL(r.CustomerOfficialNo, '') AS CustomerOfficialNo,
                            ISNULL((SELECT TOP 1 b.CustomerName FROM dbo.Bar_Monthly_Bills b WHERE b.CustomerNIC = r.CustomerNIC ORDER BY b.BillID DESC), '') AS CustomerName,
                            r.PaymentType,
                            r.AmountReceived,
                            ISNULL(r.RecoveryStatus, 'Confirmed') AS RecoveryStatus,
                            ISNULL(r.OperatorLoginID, '') AS OperatorLoginID
                        FROM dbo.Bar_Recoveries r
                        WHERE r.ProcessingLocationID = @locId
                          AND r.CreatedDate >= @fromDt
                          AND r.CreatedDate < @toEx";

                    if (!string.IsNullOrEmpty(q))
                    {
                        sql += @"
                          AND (
                              r.RecoveryReceiptNo LIKE @q
                              OR ISNULL(r.CustomerOfficialNo, '') LIKE @q
                              OR ISNULL(r.CustomerNIC, '') LIKE @q
                              OR EXISTS (SELECT 1 FROM dbo.Bar_Monthly_Bills b WHERE b.CustomerNIC = r.CustomerNIC AND b.CustomerName LIKE @q)
                          )";
                    }

                    sql += " ORDER BY r.CreatedDate DESC, r.RecoveryID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@fromDt", fromDt.Date);
                        cmd.Parameters.AddWithValue("@toEx", toDt.Date.AddDays(1));
                        if (!string.IsNullOrEmpty(q))
                        {
                            cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                        }
                        DataTable dt = new DataTable();
                        new SqlDataAdapter(cmd).Fill(dt);
                        gvPreviousRecoveries.DataSource = dt;
                        gvPreviousRecoveries.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblPrevRecModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Error loading previous recoveries: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        private void OpenVoidRecoveryModal(long recoveryId)
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                ShowAlert("You do not have permission to void recovery transactions.", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT TOP 1
                            r.RecoveryReceiptNo,
                            r.AmountReceived,
                            r.PaymentType,
                            ISNULL(r.CustomerOfficialNo, '') AS CustomerOfficialNo,
                            ISNULL(r.RecoveryStatus, 'Confirmed') AS RecoveryStatus,
                            r.CreatedDate
                        FROM dbo.Bar_Recoveries r
                        WHERE r.RecoveryID = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", recoveryId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Recovery transaction not found.", "warning");
                                return;
                            }

                            string status = rdr["RecoveryStatus"].ToString();
                            if (string.Equals(status, "Reversed", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                ShowAlert("This recovery receipt is already voided.", "warning");
                                return;
                            }

                            hfVoidTargetKind.Value = "RECOVERY";
                            hfVoidTargetId.Value = recoveryId.ToString();
                            hfVoidSourceModal.Value = pnlPreviousRecoveriesModal.Visible ? "PREV_REC" : "";

                            lblVoidSummaryTitle.Text = "Void Direct Recovery Transaction";
                            lblVoidRefNo.Text = rdr["RecoveryReceiptNo"].ToString();
                            lblVoidTargetAmount.Text = Convert.ToDecimal(rdr["AmountReceived"]).ToString("N2");
                            lblVoidDetails.Text = Server.HtmlEncode(
                                $"Member: {rdr["CustomerOfficialNo"]} | Method: {rdr["PaymentType"]} | Date: {Convert.ToDateTime(rdr["CreatedDate"]):yyyy-MM-dd HH:mm}");
                        }
                    }
                }

                pnlPreviousRecoveriesModal.Visible = false;
                lblVoidModalAlert.Text = "";
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                pnlVoidRecoveryModal.Visible = true;
                FocusControlByClientId(txtRecoveryVoidReason, false);
            }
            catch (Exception ex)
            {
                ShowAlert("Error preparing void confirmation: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void LoadRecoveryBillModal(long recoveryId, bool isReprint)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT TOP 1
                            r.RecoveryID,
                            r.RecoveryReceiptNo,
                            r.CustomerNIC,
                            ISNULL(r.CustomerOfficialNo, '') AS CustomerOfficialNo,
                            r.PaymentType,
                            r.AmountReceived,
                            ISNULL(r.Remarks, '') AS Remarks,
                            ISNULL(r.OperatorLoginID, '') AS OperatorLoginID,
                            r.CreatedDate,
                            l.StationName,
                            ISNULL((SELECT TOP 1 b.CustomerName FROM dbo.Bar_Monthly_Bills b WHERE b.CustomerNIC = r.CustomerNIC ORDER BY b.BillID DESC), '') AS CustomerName,
                            ISNULL((SELECT SUM(b.PendingRecoveryBalance) FROM dbo.Bar_Monthly_Bills b WHERE b.CustomerNIC = r.CustomerNIC), 0) AS RemainingPending
                        FROM dbo.Bar_Recoveries r
                        INNER JOIN dbo.Bar_Locations l ON r.ProcessingLocationID = l.LocationID
                        WHERE r.RecoveryID = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", recoveryId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Unable to load recovery receipt preview.", "warning");
                                return;
                            }

                            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                            lblRecBillBarTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                                ? "SENIOR SAILORS' WARDROOM BAR"
                                : "OFFICERS' WARDROOM BAR";
                            lblRecBillStation.Text = rdr["StationName"]?.ToString() ?? (BarDatabaseHelper.GetCurrentOperatorStation() ?? "-");
                            lblRecBillReceiptNo.Text = rdr["RecoveryReceiptNo"].ToString();
                            lblRecBillDateTime.Text = Convert.ToDateTime(rdr["CreatedDate"]).ToString("yyyy-MM-dd HH:mm");
                            lblRecBillPayType.Text = rdr["PaymentType"]?.ToString() ?? "Cash";

                            string offNo = rdr["CustomerOfficialNo"]?.ToString().Trim() ?? "";
                            divRecBillOffNoRow.Visible = !string.IsNullOrEmpty(offNo);
                            lblRecBillOffNo.Text = offNo;

                            string custName = rdr["CustomerName"]?.ToString().Trim() ?? "";
                            if (string.IsNullOrEmpty(custName) && !string.IsNullOrEmpty(lblPayMemberName.Text))
                            {
                                custName = lblPayMemberName.Text.Trim();
                            }
                            lblRecBillMemberName.Text = string.IsNullOrEmpty(custName) ? "-" : custName;

                            lblRecBillAmountPaid.Text = Convert.ToDecimal(rdr["AmountReceived"]).ToString("N2");
                            lblRecBillPendingBalance.Text = Convert.ToDecimal(rdr["RemainingPending"]).ToString("N2");

                            string remarks = rdr["Remarks"]?.ToString().Trim() ?? "";
                            divRecBillRemarksRow.Visible = !string.IsNullOrEmpty(remarks);
                            lblRecBillRemarks.Text = Server.HtmlEncode(remarks);

                            lblRecBillOperator.Text = rdr["OperatorLoginID"]?.ToString() ?? "";

                            string paperWidth = ddlRecoveryPaperSize.SelectedValue;
                            bool is58mm = string.Equals(paperWidth, "58mm", StringComparison.OrdinalIgnoreCase);
                            lblRecBillPaperBadge.Text = is58mm ? "58mm" : "80mm";
                            recoveryBillPrintArea.Attributes["class"] = is58mm
                                ? "pos-receipt-paper roll-58 shadow-sm"
                                : "pos-receipt-paper roll-80 shadow-sm";
                            divRecBillReprintWatermark.Visible = isReprint;
                        }
                    }
                }

                hfActiveRecoveryId.Value = recoveryId.ToString();
                hfActiveRecoveryIsReprint.Value = isReprint ? "1" : "0";
                lblRecBillModalNotice.Visible = false;
                lblRecBillModalNotice.Text = "";
                pnlRecoveryBillModal.Visible = true;
                FocusControlByClientId(btnPrintRecoveryThermal, false);
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading recovery receipt: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnPrintRecoveryThermal_Click(object sender, EventArgs e)
        {
            long recoveryId = 0;
            if (!long.TryParse(hfActiveRecoveryId.Value, out recoveryId) || recoveryId <= 0)
            {
                ShowAlert("No recovery receipt selected to print.", "warning");
                pnlRecoveryBillModal.Visible = false;
                return;
            }

            bool isReprint = hfActiveRecoveryIsReprint.Value == "1";
            string printer = ddlRecoveryPrinters.SelectedValue;
            string paperWidth = ddlRecoveryPaperSize.SelectedValue;
            string printMsg = "";
            string rNo = "";

            bool printed = BarThermalPrinter.PrintRecoveryReceiptDirect(recoveryId, printer, paperWidth, isReprint, out printMsg, out rNo);
            if (printed)
            {
                pnlRecoveryBillModal.Visible = false;
                ShowAlert($"<i class='fas fa-print mr-1'></i> Payment receipt <strong>{Server.HtmlEncode(rNo)}</strong> sent directly to bill printer <strong>{Server.HtmlEncode(printer)}</strong>.", "info");
                FocusControlByClientId(txtMemberSearch, true);
            }
            else
            {
                lblRecBillModalNotice.Visible = true;
                lblRecBillModalNotice.Text = $"<div class='alert alert-warning py-2 px-3 mb-0 small'><i class='fas fa-exclamation-triangle mr-1'></i> Bill printer notice: {Server.HtmlEncode(printMsg)}. Use <strong>Browser Print</strong> below or verify printer connection.</div>";
            }
        }

        protected void btnCloseRecoveryBillModal_Click(object sender, EventArgs e)
        {
            pnlRecoveryBillModal.Visible = false;
            FocusControlByClientId(txtMemberSearch, true);
        }

        #endregion

        #region Salary Recovery Schedule & Confirmations

        protected void btnLoadSalarySchedule_Click(object sender, EventArgs e)
        {
            LoadSalarySchedule();
        }

        private void LoadSalarySchedule()
        {
            string monthYear = txtSalaryMonth.Text.Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT 
                            CustomerOfficialNo, 
                            CustomerName, 
                            CustomerNIC, 
                            BillingMonthYear, 
                            PendingRecoveryBalance, 
                            BillStatus 
                        FROM dbo.Bar_Monthly_Bills 
                        WHERE BillingMonthYear = @mYear AND PendingRecoveryBalance > 0
                        ORDER BY CustomerOfficialNo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvSalarySchedule.DataSource = dt;
                        gvSalarySchedule.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading salary schedule: " + ex.Message, "danger");
            }
        }

        protected void btnConfirmAllDeductions_Click(object sender, EventArgs e)
        {
            string monthYear = txtSalaryMonth.Text.Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");
            string operatorNic = Session["NIC_Number"] as string;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string sql = @"
                                UPDATE dbo.Bar_Monthly_Bills 
                                SET ConfirmedSalaryDeduction = ConfirmedSalaryDeduction + PendingRecoveryBalance, 
                                    PendingRecoveryBalance = 0.00, 
                                    BillStatus = 'FullySettled' 
                                WHERE BillingMonthYear = @mYear AND PendingRecoveryBalance > 0";

                            int updatedCount = 0;
                            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@mYear", monthYear);
                                updatedCount = cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            LoadSalarySchedule();
                            ShowAlert($"Confirmed salary recoveries for <strong>{updatedCount}</strong> members for month <strong>{monthYear}</strong>. All bills marked as Fully Settled.", "success");
                        }
                        catch (Exception exInner)
                        {
                            tran.Rollback();
                            ShowAlert("Failed confirming salary recoveries: " + exInner.Message, "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Database error during salary recovery confirmation: " + ex.Message, "danger");
            }
        }

        protected void btnExportSalaryExcel_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(gvSalarySchedule, $"Wardroom_Bar_Salary_Deduction_Schedule_{txtSalaryMonth.Text.Trim()}.xlsx", "Salary Schedule");
        }

        #endregion

        #region Member Consumption & Individual Transaction History

        private void OpenMemberHistoryFromBill(long billId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 CustomerNIC, CustomerOfficialNo, CustomerName, BillingMonthYear FROM dbo.Bar_Monthly_Bills WHERE BillID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", billId);
                    conn.Open();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                        {
                            ShowAlert("Unable to find monthly bill record.", "warning");
                            return;
                        }

                        string nic = rdr["CustomerNIC"].ToString().Trim();
                        string off = rdr["CustomerOfficialNo"].ToString().Trim();
                        string name = rdr["CustomerName"].ToString().Trim();
                        string mYear = rdr["BillingMonthYear"].ToString().Trim();

                        SetActiveTab(4);
                        ddlHistPaymentType.SelectedValue = "All";
                        ddlHistFilterMode.SelectedValue = "Month";
                        ToggleHistoryFilterInputs();
                        txtHistMonth.Text = mYear;
                        txtHistCustomerSearch.Text = !string.IsNullOrEmpty(off) ? off : nic;

                        ddlHistCustomerResults.Items.Clear();
                        string val = $"{nic}|{off}|{name}|All Stations|Member";
                        ddlHistCustomerResults.Items.Add(new ListItem($"[MEMBER] {off} - {name}", val));
                        divHistCustomerSelectRow.Visible = true;
                        SelectHistCustomerFromValue(val);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error opening member transaction history: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private bool HasSelectedHistCustomer()
        {
            return !string.IsNullOrWhiteSpace(lblHistCustNIC.Text) ||
                   !string.IsNullOrWhiteSpace(lblHistCustOffNo.Text) ||
                   !string.IsNullOrWhiteSpace(lblHistCustName.Text);
        }

        protected void ddlHistPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HasSelectedHistCustomer())
            {
                LoadSelectedMemberHistory();
            }
        }

        protected void txtHistMonth_TextChanged(object sender, EventArgs e)
        {
            ddlHistFilterMode.SelectedValue = "Month";
            ToggleHistoryFilterInputs();
            if (HasSelectedHistCustomer())
            {
                LoadSelectedMemberHistory();
            }
        }

        protected void btnHistPrevMonth_Click(object sender, EventArgs e)
        {
            ShiftHistMonth(-1);
        }

        protected void btnHistNextMonth_Click(object sender, EventArgs e)
        {
            ShiftHistMonth(1);
        }

        private void ShiftHistMonth(int deltaMonths)
        {
            DateTime mStart;
            if (!DateTime.TryParseExact(txtHistMonth.Text.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out mStart))
            {
                mStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            txtHistMonth.Text = mStart.AddMonths(deltaMonths).ToString("yyyy-MM");
            ddlHistFilterMode.SelectedValue = "Month";
            ToggleHistoryFilterInputs();
            if (HasSelectedHistCustomer())
            {
                LoadSelectedMemberHistory();
            }
        }

        protected void ddlHistFilterMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleHistoryFilterInputs();
            if (HasSelectedHistCustomer())
            {
                LoadSelectedMemberHistory();
            }
        }

        private void ToggleHistoryFilterInputs()
        {
            bool isPeriod = string.Equals(ddlHistFilterMode.SelectedValue, "Period", StringComparison.OrdinalIgnoreCase);
            divHistMonthBox.Visible = !isPeriod;
            divHistPeriodBox.Visible = isPeriod;
            divHistMonthBox.Attributes["class"] = "col-lg-3 mb-2 mb-lg-0";
            divHistPeriodBox.Attributes["class"] = isPeriod ? "col-lg-5 mb-2 mb-lg-0" : "d-none";
            divHistLoadBtnCol.Attributes["class"] = isPeriod ? "col-lg-12 mt-2 text-right" : "col-lg-2 mt-2 mt-lg-0";
        }

        protected void btnHistSearchCustomer_Click(object sender, EventArgs e)
        {
            string query = txtHistCustomerSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                ShowAlert("Please enter an Official Number, Name, or NIC to search.", "warning");
                return;
            }

            string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            bool isOfficers = (activeSystem == BarDatabaseHelper.SystemOfficers);

            ddlHistCustomerResults.Items.Clear();
            var seenNics = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seenNoNicKeys = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(hrmsConnStr))
            {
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

                sql += isOfficers ? " AND (SLCG_ID_TYPE LIKE '%OCGN%') " : " AND (SLCG_ID_TYPE LIKE '%SCGN%') ";
                sql += " ORDER BY CASE WHEN OFFICIAL_NO_Navy <> '' THEN OFFICIAL_NO_Navy ELSE OCGN_SLCG_number END";

                try
                {
                    using (SqlConnection conn = new SqlConnection(hrmsConnStr))
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@q", "%" + query + "%");
                        conn.Open();
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string rank = (r["RANK_RATE"]?.ToString() ?? "").Replace("|", " ");
                                if (!isOfficers && !BarDatabaseHelper.IsSeniorSailorRank(rank))
                                {
                                    continue;
                                }

                                string offNavy = r["OFFICIAL_NO_Navy"]?.ToString().Trim() ?? "";
                                string ocgnNo = r["OCGN_SLCG_number"]?.ToString().Trim() ?? "";
                                string offNo = (!string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo).Replace("|", " ");
                                if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                                {
                                    offNo = $"{offNavy} ({ocgnNo})".Replace("|", " ");
                                }

                                string init = r["NAME_initial"]?.ToString().Trim() ?? "";
                                string surname = r["NAME_surname"]?.ToString().Trim() ?? "";
                                string full = r["FULL_NAME"]?.ToString().Trim() ?? "";
                                string name = ((!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full).Replace("|", " ");
                                string nic = (r["NATIONAL_ID"]?.ToString().Trim() ?? "").Replace("|", "");
                                string station = (r["Station"]?.ToString().Trim() ?? "").Replace("|", " ");

                                if (!string.IsNullOrEmpty(nic)) seenNics.Add(nic);
                                string text = $"[MEMBER] {offNo} - {rank} {name} [{station}]";
                                string val = $"{nic}|{offNo}|{rank} {name}|{station}|{rank}";
                                ddlHistCustomerResults.Items.Add(new ListItem(text, val));
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowAlert("Error searching personnel in HRMS: " + Server.HtmlEncode(ex.Message), "danger");
                }
            }

            // Also include any historical members or cash/visitor customers from Bar_Sales_Headers across all payment types
            try
            {
                using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmdH = new SqlCommand(@"
                    SELECT TOP 20
                        LTRIM(RTRIM(ISNULL(CustomerNIC, ''))) AS CustomerNIC,
                        LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))) AS CustomerOfficialNo,
                        LTRIM(RTRIM(ISNULL(CustomerName, ''))) AS CustomerName,
                        MAX(CustomerType) AS LatestType
                    FROM dbo.Bar_Sales_Headers
                    WHERE IsCancelled = 0
                      AND (CustomerOfficialNo LIKE @q OR CustomerNIC LIKE @q OR CustomerName LIKE @q)
                    GROUP BY LTRIM(RTRIM(ISNULL(CustomerNIC, ''))),
                             LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))),
                             LTRIM(RTRIM(ISNULL(CustomerName, '')))
                    ORDER BY MAX(SaleDate) DESC, CustomerOfficialNo", barConn))
                {
                    cmdH.Parameters.AddWithValue("@q", "%" + query + "%");
                    barConn.Open();
                    using (SqlDataReader sr = cmdH.ExecuteReader())
                    {
                        while (sr.Read())
                        {
                            string nic = sr["CustomerNIC"].ToString().Replace("|", "");
                            if (!string.IsNullOrEmpty(nic) && seenNics.Contains(nic)) continue;

                            string offNo = sr["CustomerOfficialNo"].ToString().Replace("|", " ");
                            string name = sr["CustomerName"].ToString().Replace("|", " ");
                            string noNicKey = $"{offNo}|{name}".ToUpperInvariant();
                            if (string.IsNullOrEmpty(nic) && seenNoNicKeys.Contains(noNicKey)) continue;

                            if (!string.IsNullOrEmpty(nic)) seenNics.Add(nic);
                            else seenNoNicKeys.Add(noNicKey);

                            string latestType = sr["LatestType"].ToString();
                            string tag = string.Equals(latestType, "MonthlyAccount", StringComparison.OrdinalIgnoreCase)
                                ? "ACCOUNT"
                                : (string.Equals(latestType, "Visitor", StringComparison.OrdinalIgnoreCase) ? "VISITOR" : "CASH");

                            string nicDisplay = string.IsNullOrEmpty(nic) ? "No NIC" : nic;
                            string text = $"[{tag}] {offNo} - {name} ({nicDisplay})";
                            string val = $"{nic}|{offNo}|{name}|All Stations|{tag} Customer";
                            ddlHistCustomerResults.Items.Add(new ListItem(text, val));
                        }
                    }
                }
            }
            catch { }

            if (ddlHistCustomerResults.Items.Count > 0)
            {
                divHistCustomerSelectRow.Visible = true;
                SelectHistCustomerFromValue(ddlHistCustomerResults.Items[0].Value);
            }
            else
            {
                divHistCustomerSelectRow.Visible = false;
                pnlHistSelectedCustomer.Visible = false;
                pnlHistReportResults.Visible = false;
                ShowAlert($"No matching person found for '<strong>{Server.HtmlEncode(query)}</strong>'.", "warning");
            }
        }

        protected void ddlHistCustomerResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlHistCustomerResults.SelectedValue))
            {
                SelectHistCustomerFromValue(ddlHistCustomerResults.SelectedValue);
            }
        }

        private void SelectHistCustomerFromValue(string val)
        {
            string[] parts = val.Split('|');
            if (parts.Length < 3) return;

            lblHistCustNIC.Text = parts[0].Trim();
            lblHistCustOffNo.Text = parts[1].Trim();
            lblHistCustName.Text = parts[2].Trim();
            lblHistCustStation.Text = parts.Length > 3 ? parts[3].Trim() : "-";
            lblHistCustRank.Text = parts.Length > 4 ? parts[4].Trim() : "-";

            pnlHistSelectedCustomer.Visible = true;
            LoadSelectedMemberHistory();
        }

        protected void btnLoadMemberHistory_Click(object sender, EventArgs e)
        {
            if (!HasSelectedHistCustomer())
            {
                ShowAlert("Please search and select a person first.", "warning");
                return;
            }
            LoadSelectedMemberHistory();
        }

        private void LoadSelectedMemberHistory()
        {
            string nic = lblHistCustNIC.Text.Trim();
            string offNo = lblHistCustOffNo.Text.Trim();
            string custName = lblHistCustName.Text.Trim();
            if (string.IsNullOrEmpty(nic) && string.IsNullOrEmpty(offNo) && string.IsNullOrEmpty(custName))
            {
                return;
            }

            DateTime rangeStart;
            DateTime rangeEndExclusive;
            string periodLabel;

            bool isPeriod = string.Equals(ddlHistFilterMode.SelectedValue, "Period", StringComparison.OrdinalIgnoreCase);
            if (isPeriod)
            {
                DateTime fromDt;
                DateTime toDt;
                if (!DateTime.TryParse(txtHistFromDate.Text.Trim(), out fromDt) ||
                    !DateTime.TryParse(txtHistToDate.Text.Trim(), out toDt))
                {
                    ShowAlert("Please enter valid From and To dates.", "warning");
                    return;
                }
                if (toDt.Date < fromDt.Date)
                {
                    ShowAlert("To Date must be on or after From Date.", "warning");
                    return;
                }
                rangeStart = fromDt.Date;
                rangeEndExclusive = toDt.Date.AddDays(1);
                periodLabel = $"{fromDt:dd-MMM-yyyy} to {toDt:dd-MMM-yyyy}";
            }
            else
            {
                string monthYear = txtHistMonth.Text.Trim();
                DateTime mStart;
                if (!DateTime.TryParseExact(monthYear + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out mStart))
                {
                    mStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    txtHistMonth.Text = mStart.ToString("yyyy-MM");
                }
                rangeStart = mStart;
                rangeEndExclusive = mStart.AddMonths(1);
                periodLabel = mStart.ToString("MMMM yyyy");
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    string wherePersonAllHistory = @"
                        h.IsCancelled = 0
                        AND (
                            (@nic <> '' AND LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))) = @nic)
                            OR (@off <> '' AND @off <> 'CASH-SALE' AND @off <> 'VISITOR'
                                AND LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))) IN ('', @nic)
                                AND LTRIM(RTRIM(ISNULL(h.CustomerOfficialNo, ''))) = @off)
                            OR (@nic = '' AND (@off = '' OR @off = 'CASH-SALE' OR @off = 'VISITOR')
                                AND @name <> '' AND LTRIM(RTRIM(ISNULL(h.CustomerName, ''))) = @name)
                        )";

                    string payTypeFilter = "";
                    string selectedPayType = ddlHistPaymentType.SelectedValue;
                    if (string.Equals(selectedPayType, "MonthlyAccount", StringComparison.OrdinalIgnoreCase))
                    {
                        payTypeFilter = " AND h.CustomerType = 'MonthlyAccount' ";
                    }
                    else if (string.Equals(selectedPayType, "Cash", StringComparison.OrdinalIgnoreCase))
                    {
                        payTypeFilter = " AND h.CustomerType IN ('DirectCash', 'Visitor') ";
                    }

                    string wherePeriod = wherePersonAllHistory +
                        payTypeFilter +
                        " AND h.SaleDate >= @start AND h.SaleDate < @endEx ";

                    // 1. Itemized Consumption Summary (Liquor & Items consumed across Credit + Cash)
                    string summarySql = @"
                        SELECT
                            i.ItemName,
                            ISNULL(c.CategoryName, '') AS CategoryName,
                            ISNULL(d.ServingUnit, '') AS ServingUnit,
                            SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN d.Quantity ELSE 0 END) AS CreditQty,
                            SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN d.Quantity ELSE 0 END) AS CashQty,
                            SUM(d.Quantity) AS TotalQty,
                            CASE WHEN SUM(d.Quantity) > 0 THEN SUM(d.SubTotal) / SUM(d.Quantity) ELSE 0 END AS AvgRate,
                            SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN d.SubTotal ELSE 0 END) AS CreditCost,
                            SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN d.SubTotal ELSE 0 END) AS CashCost,
                            SUM(d.SubTotal) AS TotalCost
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON d.SaleID = h.SaleID
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        LEFT JOIN dbo.Bar_Item_Categories c ON i.CategoryID = c.CategoryID
                        WHERE " + wherePeriod + @"
                        GROUP BY i.ItemName, ISNULL(c.CategoryName, ''), ISNULL(d.ServingUnit, '')
                        ORDER BY SUM(d.SubTotal) DESC, i.ItemName";

                    DataTable dtSummary = new DataTable();
                    using (SqlCommand cmdS = new SqlCommand(summarySql, conn))
                    {
                        cmdS.Parameters.AddWithValue("@start", rangeStart);
                        cmdS.Parameters.AddWithValue("@endEx", rangeEndExclusive);
                        cmdS.Parameters.AddWithValue("@nic", nic);
                        cmdS.Parameters.AddWithValue("@off", offNo);
                        cmdS.Parameters.AddWithValue("@name", custName);
                        new SqlDataAdapter(cmdS).Fill(dtSummary);
                    }
                    gvHistItemSummary.DataSource = dtSummary;
                    gvHistItemSummary.DataBind();

                    // 2. Individual Transaction History (every Credit & Cash receipt line)
                    string txnSql = @"
                        SELECT
                            h.SaleID,
                            h.SaleDate,
                            h.ReceiptNo,
                            h.CustomerType,
                            l.StationName,
                            i.ItemName,
                            ISNULL(d.ServingUnit, '') AS ServingUnit,
                            d.Quantity,
                            d.UnitPrice,
                            d.SubTotal,
                            ISNULL(h.OperatorLoginID, '') AS OperatorLoginID
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON d.SaleID = h.SaleID
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        INNER JOIN dbo.Bar_Locations l ON h.LocationID = l.LocationID
                        WHERE " + wherePeriod + @"
                        ORDER BY h.SaleDate DESC, h.SaleID DESC, d.SaleDetailID ASC";

                    DataTable dtTxns = new DataTable();
                    using (SqlCommand cmdT = new SqlCommand(txnSql, conn))
                    {
                        cmdT.Parameters.AddWithValue("@start", rangeStart);
                        cmdT.Parameters.AddWithValue("@endEx", rangeEndExclusive);
                        cmdT.Parameters.AddWithValue("@nic", nic);
                        cmdT.Parameters.AddWithValue("@off", offNo);
                        cmdT.Parameters.AddWithValue("@name", custName);
                        new SqlDataAdapter(cmdT).Fill(dtTxns);
                    }
                    gvHistTransactions.DataSource = dtTxns;
                    gvHistTransactions.DataBind();

                    // Compute KPIs separated by Credit vs Cash
                    var distinctCreditSales = new System.Collections.Generic.HashSet<long>();
                    var distinctCashSales = new System.Collections.Generic.HashSet<long>();
                    var distinctAllSales = new System.Collections.Generic.HashSet<long>();
                    var distinctStations = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    decimal totalQty = 0;
                    decimal creditCost = 0;
                    decimal cashCost = 0;

                    foreach (DataRow r in dtTxns.Rows)
                    {
                        long saleId = Convert.ToInt64(r["SaleID"]);
                        string cType = r["CustomerType"]?.ToString() ?? "";
                        bool isCredit = string.Equals(cType, "MonthlyAccount", StringComparison.OrdinalIgnoreCase);
                        decimal lineCost = Convert.ToDecimal(r["SubTotal"]);

                        distinctAllSales.Add(saleId);
                        if (isCredit)
                        {
                            distinctCreditSales.Add(saleId);
                            creditCost += lineCost;
                        }
                        else
                        {
                            distinctCashSales.Add(saleId);
                            cashCost += lineCost;
                        }

                        string st = r["StationName"]?.ToString().Trim() ?? "";
                        if (!string.IsNullOrEmpty(st)) distinctStations.Add(st);
                        totalQty += Convert.ToDecimal(r["Quantity"]);
                    }

                    lblHistPeriodLabel.Text = periodLabel;
                    lblHistReceiptCount.Text = distinctAllSales.Count.ToString();
                    lblHistCreditCount.Text = distinctCreditSales.Count.ToString();
                    lblHistCreditCost.Text = creditCost.ToString("N2");
                    lblHistCashCount.Text = distinctCashSales.Count.ToString();
                    lblHistCashCost.Text = cashCost.ToString("N2");
                    lblHistTotalQty.Text = totalQty.ToString("0.##");
                    lblHistTotalCost.Text = (creditCost + cashCost).ToString("N2");
                    lblHistStationsVisited.Text = distinctStations.Count > 0 ? string.Join(", ", distinctStations) : "None";
                    lblHistPrintSub.Text = Server.HtmlEncode($"{lblHistCustOffNo.Text} - {lblHistCustName.Text} | Period: {periodLabel} | Type: {ddlHistPaymentType.SelectedItem.Text}");

                    // 3. Previous & Active Months Summary (all history across months so user can pick any previous month)
                    string monthHistorySql = @"
                        SELECT
                            CONVERT(VARCHAR(7), h.SaleDate, 120) AS MonthKey,
                            COUNT(DISTINCT CASE WHEN h.CustomerType = 'MonthlyAccount' THEN h.SaleID END) AS CreditBills,
                            ISNULL(SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN d.SubTotal ELSE 0 END), 0) AS CreditTotal,
                            COUNT(DISTINCT CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN h.SaleID END) AS CashBills,
                            ISNULL(SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN d.SubTotal ELSE 0 END), 0) AS CashTotal,
                            ISNULL(SUM(d.Quantity), 0) AS TotalQty,
                            ISNULL(SUM(d.SubTotal), 0) AS CombinedTotal
                        FROM dbo.Bar_Sales_Headers h
                        INNER JOIN dbo.Bar_Sale_Details d ON h.SaleID = d.SaleID
                        WHERE " + wherePersonAllHistory + @"
                        GROUP BY CONVERT(VARCHAR(7), h.SaleDate, 120)
                        ORDER BY CONVERT(VARCHAR(7), h.SaleDate, 120) DESC";

                    DataTable dtMonths = new DataTable();
                    using (SqlCommand cmdM = new SqlCommand(monthHistorySql, conn))
                    {
                        cmdM.Parameters.AddWithValue("@nic", nic);
                        cmdM.Parameters.AddWithValue("@off", offNo);
                        cmdM.Parameters.AddWithValue("@name", custName);
                        new SqlDataAdapter(cmdM).Fill(dtMonths);
                    }

                    dtMonths.Columns.Add("MonthDisplay", typeof(string));
                    foreach (DataRow mRow in dtMonths.Rows)
                    {
                        string mk = mRow["MonthKey"]?.ToString() ?? "";
                        DateTime mkDate;
                        mRow["MonthDisplay"] = DateTime.TryParseExact(mk + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out mkDate)
                            ? mkDate.ToString("MMMM yyyy")
                            : mk;
                    }

                    gvHistMonthHistory.DataSource = dtMonths;
                    gvHistMonthHistory.DataBind();

                    pnlHistReportResults.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading person consumption history: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void gvHistMonthHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectMonth")
            {
                string monthKey = (e.CommandArgument ?? "").ToString().Trim();
                if (!string.IsNullOrEmpty(monthKey))
                {
                    ddlHistFilterMode.SelectedValue = "Month";
                    ToggleHistoryFilterInputs();
                    txtHistMonth.Text = monthKey;
                    if (HasSelectedHistCustomer())
                    {
                        LoadSelectedMemberHistory();
                    }
                }
            }
        }

        public string GetPaymentTypeBadge(string customerType)
        {
            if (string.Equals(customerType, "MonthlyAccount", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-primary'>Credit (Monthly)</span>";
            }
            if (string.Equals(customerType, "Visitor", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-warning text-dark'>Cash (Visitor)</span>";
            }
            return "<span class='badge badge-success'>Direct Cash</span>";
        }

        protected void btnExportHistExcel_Click(object sender, EventArgs e)
        {
            string safeOff = Regex.Replace((lblHistCustOffNo.Text ?? "Member").Trim(), @"[^A-Za-z0-9_-]", "_");
            ExportGridToExcel(gvHistTransactions, $"Member_Consumption_History_{safeOff}.xlsx", "Consumption History");
        }

        #endregion

        #region Cash Payment / Receive

        protected void rblCashDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateCashTransTypes();
        }

        private void PopulateCashTransTypes()
        {
            bool isPayment = string.Equals(rblCashDirection.SelectedValue, "Payment", StringComparison.OrdinalIgnoreCase);

            if (isPayment)
            {
                divCashEntryHeader.Attributes["class"] = "card-header bg-danger text-white py-2";
                lblCashFormTitle.Text = "Record Cash Payment (Cash Out)";
            }
            else
            {
                divCashEntryHeader.Attributes["class"] = "card-header bg-success text-white py-2";
                lblCashFormTitle.Text = "Record Cash Receive (Cash In)";
            }

            UpdateCashDirectionSubmitButtonStyle();
        }

        private void UpdateCashDirectionSubmitButtonStyle()
        {
            if (!btnSubmitCashEntry.Enabled) return;

            bool isPayment = string.Equals(rblCashDirection.SelectedValue, "Payment", StringComparison.OrdinalIgnoreCase);
            if (isPayment)
            {
                btnSubmitCashEntry.CssClass = "btn btn-danger btn-lg btn-block w-100 font-weight-bold shadow-sm";
                btnSubmitCashEntry.Text = "<i class='fas fa-minus-circle mr-1'></i> Record Cash Payment";
            }
            else
            {
                btnSubmitCashEntry.CssClass = "btn btn-success btn-lg btn-block w-100 font-weight-bold shadow-sm";
                btnSubmitCashEntry.Text = "<i class='fas fa-plus-circle mr-1'></i> Record Cash Receive";
            }
        }

        protected void btnSubmitCashEntry_Click(object sender, EventArgs e)
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                ShowAlert("You do not have permission to record cash entries.", "danger");
                return;
            }

            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            if (string.IsNullOrWhiteSpace(station) || station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase))
            {
                ShowAlert("A valid station must be assigned before recording cash entries.", "danger");
                return;
            }

            DateTime entryDate;
            if (!DateTime.TryParse(txtCashEntryDate.Text.Trim(), out entryDate))
            {
                ShowAlert("Please select a valid transaction date.", "warning");
                return;
            }
            if (entryDate.Date > DateTime.Today)
            {
                ShowAlert("Future transaction dates are not allowed.", "warning");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtCashEntryAmount.Text.Trim(), out amount) || amount <= 0)
            {
                ShowAlert("Please enter a valid positive amount.", "warning");
                return;
            }

            string descText = txtCashDescription.Text.Trim();
            if (string.IsNullOrWhiteSpace(descText))
            {
                ShowAlert("Please enter reason / remarks for this cash entry.", "warning");
                FocusControlByClientId(txtCashDescription, false);
                return;
            }

            bool isPayment = string.Equals(rblCashDirection.SelectedValue, "Payment", StringComparison.OrdinalIgnoreCase);
            string transType = isPayment ? "CASH_PAYMENT" : "CASH_RECEIVE";
            string refNo = txtCashRefNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(refNo))
            {
                refNo = (isPayment ? "CPAY" : "CRCV") + $"-{DateTime.Now:yyyyMMdd-HHmmss}";
            }

            string fullDesc = descText.Length > 300 ? descText.Substring(0, 300) : descText;

            DateTime transTimestamp = (entryDate.Date == DateTime.Today)
                ? DateTime.Now
                : entryDate.Date.Add(DateTime.Now.TimeOfDay);
            string operatorNic = Session["NIC_Number"] as string ?? "SYSTEM";

            decimal cashIn = isPayment ? 0.00m : amount;
            decimal cashOut = isPayment ? amount : 0.00m;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            decimal newBalance = 0;
                            string sql = @"
                                DECLARE @lastBal DECIMAL(18,2) = 0;
                                SELECT TOP 1 @lastBal = Balance
                                FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK, HOLDLOCK)
                                WHERE LocationID = @locId
                                ORDER BY CashTransID DESC;

                                DECLARE @newBal DECIMAL(18,2) = @lastBal + @cashIn - @cashOut;

                                INSERT INTO dbo.Bar_Cash_Transactions
                                (LocationID, TransactionDate, TransType, CashIn, CashOut, Balance, ReferenceNo, Description, OperatorLoginID)
                                VALUES
                                (@locId, @tDate, @tType, @cashIn, @cashOut, @newBal, @refNo, @desc, @op);

                                SELECT @newBal;";

                            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@locId", locId);
                                cmd.Parameters.AddWithValue("@tDate", transTimestamp);
                                cmd.Parameters.AddWithValue("@tType", transType);
                                cmd.Parameters.AddWithValue("@cashIn", cashIn);
                                cmd.Parameters.AddWithValue("@cashOut", cashOut);
                                cmd.Parameters.AddWithValue("@refNo", refNo);
                                cmd.Parameters.AddWithValue("@desc", fullDesc);
                                cmd.Parameters.AddWithValue("@op", operatorNic);
                                newBalance = Convert.ToDecimal(cmd.ExecuteScalar());
                            }

                            tran.Commit();

                            txtCashEntryAmount.Text = "";
                            txtCashRefNo.Text = "";
                            txtCashDescription.Text = "";
                            LoadCashBookEntries();

                            string verb = isPayment ? "Cash Payment" : "Cash Receive";
                            ShowAlert($"{verb} of <strong>Rs. {amount:N2}</strong> recorded (Ref: <strong>{Server.HtmlEncode(refNo)}</strong>). Current station balance: <strong>Rs. {newBalance:N2}</strong>.", isPayment ? "warning" : "success");
                        }
                        catch (Exception exInner)
                        {
                            tran.Rollback();
                            ShowAlert("Failed to record cash entry: " + Server.HtmlEncode(exInner.Message), "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Database error recording cash entry: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnFilterCashEntries_Click(object sender, EventArgs e)
        {
            LoadCashBookEntries();
        }

        private void LoadCashBookEntries()
        {
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";
            DateTime fromDt;
            DateTime toDt;
            if (!DateTime.TryParse(txtCashFilterFrom.Text.Trim(), out fromDt))
                fromDt = DateTime.Today.AddDays(-30);
            if (!DateTime.TryParse(txtCashFilterTo.Text.Trim(), out toDt))
                toDt = DateTime.Today;
            if (toDt.Date < fromDt.Date)
                toDt = fromDt;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    decimal currentBal = 0;
                    using (SqlCommand cmdBal = new SqlCommand("SELECT TOP 1 ISNULL(Balance, 0) FROM dbo.Bar_Cash_Transactions WHERE LocationID = @locId ORDER BY CashTransID DESC", conn))
                    {
                        cmdBal.Parameters.AddWithValue("@locId", locId);
                        object balObj = cmdBal.ExecuteScalar();
                        if (balObj != null && balObj != DBNull.Value)
                        {
                            currentBal = Convert.ToDecimal(balObj);
                        }
                    }

                    string filterWhere = "";
                    string selectedFilter = ddlCashListFilter.SelectedValue;
                    if (selectedFilter == "ManualOnly")
                    {
                        filterWhere = " AND TransType IN ('CASH_RECEIVE','OPENING_BAL','TREASURER_RECEIVE','EXPENSE','TREASURER_TRANSFER','CASH_PAYMENT') ";
                    }
                    else if (selectedFilter == "CashIn")
                    {
                        filterWhere = " AND CashIn > 0 ";
                    }
                    else if (selectedFilter == "CashOut")
                    {
                        filterWhere = " AND CashOut > 0 ";
                    }

                    string sql = @"
                        SELECT TOP 200
                            CashTransID,
                            TransactionDate,
                            TransType,
                            ISNULL(ReferenceNo, '') AS ReferenceNo,
                            ISNULL(Description, '') AS Description,
                            CashIn,
                            CashOut,
                            Balance,
                            ISNULL(OperatorLoginID, '') AS OperatorLoginID
                        FROM dbo.Bar_Cash_Transactions
                        WHERE LocationID = @locId
                          AND TransactionDate >= @fromDt
                          AND TransactionDate < @toEx
                          " + filterWhere + @"
                        ORDER BY CashTransID DESC";

                    DataTable dt = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@fromDt", fromDt.Date);
                        cmd.Parameters.AddWithValue("@toEx", toDt.Date.AddDays(1));
                        new SqlDataAdapter(cmd).Fill(dt);
                    }

                    decimal totalIn = 0;
                    decimal totalOut = 0;
                    foreach (DataRow r in dt.Rows)
                    {
                        totalIn += Convert.ToDecimal(r["CashIn"]);
                        totalOut += Convert.ToDecimal(r["CashOut"]);
                    }

                    lblCashBookCurrentBalance.Text = currentBal.ToString("N2");
                    lblCashBookPeriodIn.Text = totalIn.ToString("N2");
                    lblCashBookPeriodOut.Text = totalOut.ToString("N2");

                    gvCashEntries.DataSource = dt;
                    gvCashEntries.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading cash book transactions: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private static bool IsManualCashTransType(string transType)
        {
            switch ((transType ?? "").Trim().ToUpperInvariant())
            {
                case "CASH_RECEIVE":
                case "OPENING_BAL":
                case "TREASURER_RECEIVE":
                case "EXPENSE":
                case "TREASURER_TRANSFER":
                case "CASH_PAYMENT":
                    return true;
                default:
                    return false;
            }
        }

        protected void gvCashEntries_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            var btnVoid = (e.Row.FindControl("btnVoidCashEntry") ?? e.Row.FindControl("btnPrevVoidCashEntry")) as LinkButton;
            var lblVoided = (e.Row.FindControl("lblCashVoidedTag") ?? e.Row.FindControl("lblPrevCashVoidedTag")) as Label;

            string tType = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TransType") ?? "");
            string desc = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Description") ?? "");
            bool alreadyVoided = desc.StartsWith("[VOIDED]", StringComparison.OrdinalIgnoreCase);

            if (btnVoid != null)
            {
                btnVoid.Visible = IsManualCashTransType(tType) && !alreadyVoided &&
                    PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
            }
            if (lblVoided != null)
            {
                lblVoided.Visible = alreadyVoided;
            }
        }

        protected void btnShowPreviousCashEntries_Click(object sender, EventArgs e)
        {
            lblPrevCashModalAlert.Text = "";
            if (string.IsNullOrWhiteSpace(txtPrevCashFromDate.Text))
            {
                txtPrevCashFromDate.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            }
            if (string.IsNullOrWhiteSpace(txtPrevCashToDate.Text))
            {
                txtPrevCashToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
            LoadPreviousCashEntriesGrid();
            pnlPreviousCashModal.Visible = true;
            FocusControlByClientId(txtPrevCashSearch, false);
        }

        protected void btnSearchPreviousCashEntries_Click(object sender, EventArgs e)
        {
            lblPrevCashModalAlert.Text = "";
            LoadPreviousCashEntriesGrid();
        }

        protected void btnClosePreviousCashEntries_Click(object sender, EventArgs e)
        {
            pnlPreviousCashModal.Visible = false;
        }

        private void LoadPreviousCashEntriesGrid()
        {
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";
            DateTime fromDt;
            DateTime toDt;
            if (!DateTime.TryParse(txtPrevCashFromDate.Text.Trim(), out fromDt))
                fromDt = DateTime.Today.AddDays(-30);
            if (!DateTime.TryParse(txtPrevCashToDate.Text.Trim(), out toDt))
                toDt = DateTime.Today;
            if (toDt.Date < fromDt.Date)
            {
                lblPrevCashModalAlert.Text = "<div class='alert alert-warning py-1 px-2 mb-2 small'>To Date must be on or after From Date.</div>";
                return;
            }

            string selectedFilter = ddlPrevCashFilter.SelectedValue;
            string filterWhere = "";
            if (selectedFilter == "ManualOnly")
            {
                filterWhere = " AND TransType IN ('CASH_RECEIVE','OPENING_BAL','TREASURER_RECEIVE','EXPENSE','TREASURER_TRANSFER','CASH_PAYMENT','CASH_ENTRY_VOID') ";
            }
            else if (selectedFilter == "CashIn")
            {
                filterWhere = " AND CashIn > 0 ";
            }
            else if (selectedFilter == "CashOut")
            {
                filterWhere = " AND CashOut > 0 ";
            }

            string q = txtPrevCashSearch.Text.Trim();
            if (!string.IsNullOrEmpty(q))
            {
                filterWhere += " AND (ISNULL(ReferenceNo, '') LIKE @q OR ISNULL(Description, '') LIKE @q OR ISNULL(OperatorLoginID, '') LIKE @q) ";
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    string sql = @"
                        SELECT TOP 250
                            CashTransID,
                            TransactionDate,
                            TransType,
                            ISNULL(ReferenceNo, '') AS ReferenceNo,
                            ISNULL(Description, '') AS Description,
                            CashIn,
                            CashOut,
                            Balance,
                            ISNULL(OperatorLoginID, '') AS OperatorLoginID
                        FROM dbo.Bar_Cash_Transactions
                        WHERE LocationID = @locId
                          AND TransactionDate >= @fromDt
                          AND TransactionDate < @toEx
                          " + filterWhere + @"
                        ORDER BY CashTransID DESC";

                    DataTable dt = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@fromDt", fromDt.Date);
                        cmd.Parameters.AddWithValue("@toEx", toDt.Date.AddDays(1));
                        if (!string.IsNullOrEmpty(q))
                        {
                            cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                        }
                        new SqlDataAdapter(cmd).Fill(dt);
                    }

                    gvPreviousCashEntries.DataSource = dt;
                    gvPreviousCashEntries.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblPrevCashModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Error loading previous cash entries: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        protected void gvCashEntries_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VoidCashEntry") return;
            long cashTransId;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out cashTransId) || cashTransId <= 0) return;

            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                ShowAlert("You do not have permission to void cash entries.", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 CashTransID, TransType, ReferenceNo, Description, CashIn, CashOut, TransactionDate
                        FROM dbo.Bar_Cash_Transactions
                        WHERE CashTransID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cashTransId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Cash entry not found.", "warning");
                                return;
                            }

                            string tType = rdr["TransType"]?.ToString() ?? "";
                            string desc = rdr["Description"]?.ToString() ?? "";
                            if (!IsManualCashTransType(tType))
                            {
                                ShowAlert("System-generated sales/oncharge/recovery cash entries must be voided from their respective modules.", "warning");
                                return;
                            }
                            if (desc.StartsWith("[VOIDED]", StringComparison.OrdinalIgnoreCase))
                            {
                                ShowAlert("This cash entry is already voided.", "warning");
                                return;
                            }

                            decimal cashIn = Convert.ToDecimal(rdr["CashIn"]);
                            decimal cashOut = Convert.ToDecimal(rdr["CashOut"]);
                            decimal amt = cashIn > 0 ? cashIn : cashOut;

                            hfVoidTargetKind.Value = "CASH_ENTRY";
                            hfVoidTargetId.Value = cashTransId.ToString();
                            hfVoidSourceModal.Value = pnlPreviousCashModal.Visible ? "PREV_CASH" : "";

                            lblVoidSummaryTitle.Text = "Void Cash Payment / Receive Entry";
                            lblVoidRefNo.Text = rdr["ReferenceNo"]?.ToString() ?? cashTransId.ToString();
                            lblVoidTargetAmount.Text = amt.ToString("N2");
                            lblVoidDetails.Text = Server.HtmlEncode(
                                $"{tType} | {desc} | Date: {Convert.ToDateTime(rdr["TransactionDate"]):yyyy-MM-dd HH:mm}");
                        }
                    }
                }

                pnlPreviousCashModal.Visible = false;
                lblVoidModalAlert.Text = "";
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                pnlVoidRecoveryModal.Visible = true;
                FocusControlByClientId(txtRecoveryVoidReason, false);
            }
            catch (Exception ex)
            {
                ShowAlert("Error opening cash entry void dialog: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnCancelVoidModal_Click(object sender, EventArgs e)
        {
            pnlVoidRecoveryModal.Visible = false;
            txtRecoveryVoidReason.Text = "";
            txtRecoveryVoidPassword.Text = "";
            lblVoidModalAlert.Text = "";
            if (hfVoidSourceModal.Value == "PREV_REC")
            {
                pnlPreviousRecoveriesModal.Visible = true;
            }
            else if (hfVoidSourceModal.Value == "PREV_CASH")
            {
                pnlPreviousCashModal.Visible = true;
            }
            else if (hfVoidSourceModal.Value == "PREV_MESSSUB")
            {
                pnlMessSubHistoryModal.Visible = true;
            }
        }

        protected void btnConfirmVoidEntry_Click(object sender, EventArgs e)
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                lblVoidModalAlert.Text = "<div class='alert alert-danger py-1 px-2 mb-2 small'>You do not have permission to void transactions.</div>";
                return;
            }

            string reason = txtRecoveryVoidReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                lblVoidModalAlert.Text = "<div class='alert alert-warning py-1 px-2 mb-2 small'>Please enter a void reason.</div>";
                FocusControlByClientId(txtRecoveryVoidReason, false);
                return;
            }

            string enteredPassword = txtRecoveryVoidPassword.Text ?? "";
            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(Session["NIC_Number"] as string, Session["Login_ID"] as string, enteredPassword, out pwdError))
            {
                txtRecoveryVoidPassword.Text = "";
                lblVoidModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>{Server.HtmlEncode(pwdError)}</div>";
                FocusControlByClientId(txtRecoveryVoidPassword, false);
                return;
            }

            long targetId;
            if (!long.TryParse(hfVoidTargetId.Value, out targetId) || targetId <= 0)
            {
                lblVoidModalAlert.Text = "<div class='alert alert-danger py-1 px-2 mb-2 small'>Invalid target record.</div>";
                return;
            }

            string kind = hfVoidTargetKind.Value;
            string operatorNic = Session["NIC_Number"] as string ?? "SYSTEM";

            if (kind == "RECOVERY")
            {
                EnactVoidRecovery(targetId, reason, operatorNic);
            }
            else if (kind == "CASH_ENTRY")
            {
                EnactVoidCashEntry(targetId, reason, operatorNic);
            }
            else if (kind == "MESS_SUB")
            {
                EnactVoidMessSub(targetId, reason, operatorNic);
            }
            else if (kind == "MESS_SUB_MONTH")
            {
                string monthToVoid = (ViewState["VoidMessSubMonthYear"] as string) ?? GetNormalizedMessSubMonth();
                EnactVoidWholeMessSubMonth(monthToVoid, reason, operatorNic);
            }
        }

        private void EnactVoidRecovery(long recoveryId, string reason, string operatorNic)
        {
            try
            {
                string receiptNo = "";
                decimal amount = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            int locId = 0;
                            string payType = "";
                            string offNo = "";
                            string status = "";

                            using (SqlCommand cmdRec = new SqlCommand(@"
                                SELECT TOP 1 RecoveryReceiptNo, ProcessingLocationID, PaymentType, AmountReceived,
                                       ISNULL(CustomerOfficialNo, '') AS CustomerOfficialNo,
                                       ISNULL(RecoveryStatus, 'Confirmed') AS RecoveryStatus
                                FROM dbo.Bar_Recoveries WITH (UPDLOCK, HOLDLOCK)
                                WHERE RecoveryID = @id", conn, tran))
                            {
                                cmdRec.Parameters.AddWithValue("@id", recoveryId);
                                using (SqlDataReader rdr = cmdRec.ExecuteReader())
                                {
                                    if (!rdr.Read())
                                    {
                                        throw new InvalidOperationException("Recovery transaction no longer exists.");
                                    }
                                    receiptNo = rdr["RecoveryReceiptNo"].ToString();
                                    locId = Convert.ToInt32(rdr["ProcessingLocationID"]);
                                    payType = rdr["PaymentType"].ToString();
                                    amount = Convert.ToDecimal(rdr["AmountReceived"]);
                                    offNo = rdr["CustomerOfficialNo"].ToString();
                                    status = rdr["RecoveryStatus"].ToString();
                                }
                            }

                            if (string.Equals(status, "Reversed", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                throw new InvalidOperationException("This recovery transaction has already been voided.");
                            }

                            DataTable dtAlloc = new DataTable();
                            using (SqlCommand cmdAlloc = new SqlCommand("SELECT AllocationID, BillID, AllocatedAmount FROM dbo.Bar_Recovery_Allocations WHERE RecoveryID = @id", conn, tran))
                            {
                                cmdAlloc.Parameters.AddWithValue("@id", recoveryId);
                                new SqlDataAdapter(cmdAlloc).Fill(dtAlloc);
                            }

                            foreach (DataRow aRow in dtAlloc.Rows)
                            {
                                long billId = Convert.ToInt64(aRow["BillID"]);
                                decimal allocatedAmt = Convert.ToDecimal(aRow["AllocatedAmount"]);

                                decimal directPaid = 0;
                                decimal salaryDed = 0;
                                decimal pendingBal = 0;
                                using (SqlCommand cmdB = new SqlCommand(@"
                                    SELECT DirectPaidAmount, ConfirmedSalaryDeduction, PendingRecoveryBalance
                                    FROM dbo.Bar_Monthly_Bills WITH (UPDLOCK, HOLDLOCK)
                                    WHERE BillID = @billId", conn, tran))
                                {
                                    cmdB.Parameters.AddWithValue("@billId", billId);
                                    using (SqlDataReader br = cmdB.ExecuteReader())
                                    {
                                        if (!br.Read()) continue;
                                        directPaid = Convert.ToDecimal(br["DirectPaidAmount"]);
                                        salaryDed = Convert.ToDecimal(br["ConfirmedSalaryDeduction"]);
                                        pendingBal = Convert.ToDecimal(br["PendingRecoveryBalance"]);
                                    }
                                }

                                decimal newDirect = Math.Max(0, directPaid - allocatedAmt);
                                decimal newPending = pendingBal + allocatedAmt;
                                string newStatus = (newPending <= 0) ? "FullySettled" : ((newDirect > 0 || salaryDed > 0) ? "PartiallySettled" : "Unsettled");

                                using (SqlCommand cmdUpB = new SqlCommand(@"
                                    UPDATE dbo.Bar_Monthly_Bills
                                    SET DirectPaidAmount = @newD, PendingRecoveryBalance = @newP, BillStatus = @status
                                    WHERE BillID = @billId", conn, tran))
                                {
                                    cmdUpB.Parameters.AddWithValue("@newD", newDirect);
                                    cmdUpB.Parameters.AddWithValue("@newP", newPending);
                                    cmdUpB.Parameters.AddWithValue("@status", newStatus);
                                    cmdUpB.Parameters.AddWithValue("@billId", billId);
                                    cmdUpB.ExecuteNonQuery();
                                }
                            }

                            if (string.Equals(payType, "Cash", StringComparison.OrdinalIgnoreCase) && amount > 0)
                            {
                                using (SqlCommand cmdCash = new SqlCommand(@"
                                    DECLARE @lastBal DECIMAL(18,2) = 0;
                                    SELECT TOP 1 @lastBal = Balance
                                    FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK, HOLDLOCK)
                                    WHERE LocationID = @locId
                                    ORDER BY CashTransID DESC;

                                    INSERT INTO dbo.Bar_Cash_Transactions
                                    (LocationID, TransactionDate, TransType, CashIn, CashOut, Balance, ReferenceNo, Description, OperatorLoginID)
                                    VALUES
                                    (@locId, GETDATE(), 'DIRECT_BILL_VOID', 0.00, @amt, (@lastBal - @amt), @recNo, @desc, @op);", conn, tran))
                                {
                                    cmdCash.Parameters.AddWithValue("@locId", locId);
                                    cmdCash.Parameters.AddWithValue("@amt", amount);
                                    cmdCash.Parameters.AddWithValue("@recNo", receiptNo);
                                    string cashDesc = $"Void Recovery {receiptNo} ({offNo}): {reason}";
                                    if (cashDesc.Length > 300) cashDesc = cashDesc.Substring(0, 300);
                                    cmdCash.Parameters.AddWithValue("@desc", cashDesc);
                                    cmdCash.Parameters.AddWithValue("@op", operatorNic);
                                    cmdCash.ExecuteNonQuery();
                                }
                            }

                            using (SqlCommand cmdUpRec = new SqlCommand(@"
                                UPDATE dbo.Bar_Recoveries
                                SET RecoveryStatus = 'Reversed',
                                    Remarks = LEFT(CASE WHEN ISNULL(Remarks, '') = '' THEN 'VOIDED (' + @op + '): ' + @reason ELSE Remarks + ' | VOIDED (' + @op + '): ' + @reason END, 500)
                                WHERE RecoveryID = @id", conn, tran))
                            {
                                cmdUpRec.Parameters.AddWithValue("@op", operatorNic);
                                cmdUpRec.Parameters.AddWithValue("@reason", reason);
                                cmdUpRec.Parameters.AddWithValue("@id", recoveryId);
                                cmdUpRec.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                pnlVoidRecoveryModal.Visible = false;
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                LoadRecentRecoveries();

                if (pnlPayMemberDetails.Visible && !string.IsNullOrWhiteSpace(lblPayMemberNIC.Text))
                {
                    SelectPayMember($"{lblPayMemberNIC.Text.Trim()}|{lblPayMemberOffNo.Text.Trim()}|{lblPayMemberName.Text.Trim()}", focusAmount: false);
                }

                if (hfVoidSourceModal.Value == "PREV_REC")
                {
                    LoadPreviousRecoveriesGrid();
                    pnlPreviousRecoveriesModal.Visible = true;
                    lblPrevRecModalAlert.Text = $"<div class='alert alert-success py-1 px-2 mb-2 small'>Recovery receipt <strong>{Server.HtmlEncode(receiptNo)}</strong> (Rs. {amount:N2}) voided and bill balances restored.</div>";
                }
                else
                {
                    ShowAlert($"Recovery receipt <strong>{Server.HtmlEncode(receiptNo)}</strong> (Rs. {amount:N2}) voided and bill balances restored.", "success");
                }
            }
            catch (Exception ex)
            {
                lblVoidModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Void failed: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        private void EnactVoidCashEntry(long cashTransId, string reason, string operatorNic)
        {
            try
            {
                string origRef = "";
                decimal amt = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            int locId = 0;
                            string tType = "";
                            string desc = "";
                            decimal cashIn = 0;
                            decimal cashOut = 0;

                            using (SqlCommand cmdSel = new SqlCommand(@"
                                SELECT TOP 1 LocationID, TransType, ISNULL(ReferenceNo, '') AS ReferenceNo,
                                       ISNULL(Description, '') AS Description, CashIn, CashOut
                                FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK, HOLDLOCK)
                                WHERE CashTransID = @id", conn, tran))
                            {
                                cmdSel.Parameters.AddWithValue("@id", cashTransId);
                                using (SqlDataReader rdr = cmdSel.ExecuteReader())
                                {
                                    if (!rdr.Read())
                                    {
                                        throw new InvalidOperationException("Cash entry not found.");
                                    }
                                    locId = Convert.ToInt32(rdr["LocationID"]);
                                    tType = rdr["TransType"].ToString();
                                    origRef = rdr["ReferenceNo"].ToString();
                                    desc = rdr["Description"].ToString();
                                    cashIn = Convert.ToDecimal(rdr["CashIn"]);
                                    cashOut = Convert.ToDecimal(rdr["CashOut"]);
                                }
                            }

                            if (!IsManualCashTransType(tType))
                            {
                                throw new InvalidOperationException("Only manual cash payment/receive entries can be voided here.");
                            }
                            if (desc.StartsWith("[VOIDED]", StringComparison.OrdinalIgnoreCase))
                            {
                                throw new InvalidOperationException("This cash entry is already voided.");
                            }

                            amt = cashIn > 0 ? cashIn : cashOut;
                            decimal revIn = cashOut;
                            decimal revOut = cashIn;

                            using (SqlCommand cmdMark = new SqlCommand(@"
                                UPDATE dbo.Bar_Cash_Transactions
                                SET Description = LEFT('[VOIDED] ' + ISNULL(Description, ''), 300)
                                WHERE CashTransID = @id", conn, tran))
                            {
                                cmdMark.Parameters.AddWithValue("@id", cashTransId);
                                cmdMark.ExecuteNonQuery();
                            }

                            string revRef = string.IsNullOrEmpty(origRef) ? ("VOID-" + cashTransId) : ("VOID-" + origRef);
                            if (revRef.Length > 50) revRef = revRef.Substring(0, 50);

                            string revDesc = $"Void {tType} ({origRef}) by {operatorNic}: {reason}";
                            if (revDesc.Length > 300) revDesc = revDesc.Substring(0, 300);

                            using (SqlCommand cmdRev = new SqlCommand(@"
                                DECLARE @lastBal DECIMAL(18,2) = 0;
                                SELECT TOP 1 @lastBal = Balance
                                FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK, HOLDLOCK)
                                WHERE LocationID = @locId
                                ORDER BY CashTransID DESC;

                                INSERT INTO dbo.Bar_Cash_Transactions
                                (LocationID, TransactionDate, TransType, CashIn, CashOut, Balance, ReferenceNo, Description, OperatorLoginID)
                                VALUES
                                (@locId, GETDATE(), 'CASH_ENTRY_VOID', @revIn, @revOut, (@lastBal + @revIn - @revOut), @refNo, @desc, @op);", conn, tran))
                            {
                                cmdRev.Parameters.AddWithValue("@locId", locId);
                                cmdRev.Parameters.AddWithValue("@revIn", revIn);
                                cmdRev.Parameters.AddWithValue("@revOut", revOut);
                                cmdRev.Parameters.AddWithValue("@refNo", revRef);
                                cmdRev.Parameters.AddWithValue("@desc", revDesc);
                                cmdRev.Parameters.AddWithValue("@op", operatorNic);
                                cmdRev.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                pnlVoidRecoveryModal.Visible = false;
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                LoadCashBookEntries();

                if (hfVoidSourceModal.Value == "PREV_CASH")
                {
                    LoadPreviousCashEntriesGrid();
                    pnlPreviousCashModal.Visible = true;
                    lblPrevCashModalAlert.Text = $"<div class='alert alert-success py-1 px-2 mb-2 small'>Cash entry <strong>{Server.HtmlEncode(origRef)}</strong> (Rs. {amt:N2}) voided and station cash balance updated.</div>";
                }
                else
                {
                    ShowAlert($"Cash entry <strong>{Server.HtmlEncode(origRef)}</strong> (Rs. {amt:N2}) voided and station cash balance updated.", "success");
                }
            }
            catch (Exception ex)
            {
                lblVoidModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Void failed: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        public string GetCashTransTypeBadge(string transType)
        {
            switch ((transType ?? "").Trim().ToUpperInvariant())
            {
                case "CASH_RECEIVE":
                    return "<span class='badge badge-success'>Cash Receive</span>";
                case "OPENING_BAL":
                    return "<span class='badge badge-info'>Opening Balance</span>";
                case "TREASURER_RECEIVE":
                    return "<span class='badge badge-primary'>Treasurer Receive</span>";
                case "EXPENSE":
                    return "<span class='badge badge-danger'>Bar Expense</span>";
                case "TREASURER_TRANSFER":
                    return "<span class='badge badge-warning text-dark'>Treasurer Transfer</span>";
                case "CASH_PAYMENT":
                    return "<span class='badge badge-danger'>Cash Payment</span>";
                case "CASH_ENTRY_VOID":
                    return "<span class='badge badge-dark'>Cash Entry Void</span>";
                case "DIRECT_BILL_PAYMENT":
                    return "<span class='badge badge-success'>Individual Recovery</span>";
                case "DIRECT_BILL_VOID":
                    return "<span class='badge badge-dark'>Recovery Void</span>";
                case "CASH_SALE":
                    return "<span class='badge badge-secondary'>POS Cash Sale</span>";
                case "CASH_SALE_VOID":
                    return "<span class='badge badge-dark'>POS Cash Void</span>";
                case "CASH_PURCHASE":
                    return "<span class='badge badge-warning text-dark'>Oncharge Cash</span>";
                case "CASH_PURCHASE_VOID":
                    return "<span class='badge badge-info'>Oncharge Void</span>";
                default:
                    return "<span class='badge badge-light border'>" + Server.HtmlEncode(transType ?? "") + "</span>";
            }
        }

        protected void btnExportCashEntriesCsv_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(gvCashEntries, $"Bar_Cash_Ledger_{DateTime.Now:yyyyMMdd}.xlsx", "Cash Ledger");
        }

        #endregion

        #region Admin User - Mess Sub Amount & Member Deduction

        private sealed class MessSubMemberInfo
        {
            public string NIC { get; set; }
            public string OfficialNo { get; set; }
            public string Name { get; set; }
            public string RankRate { get; set; }
            public string Station { get; set; }
        }

        private System.Collections.Generic.List<string> SelectedMessSubNics
        {
            get
            {
                var list = ViewState["MessSubSelectedNics"] as System.Collections.Generic.List<string>;
                if (list == null)
                {
                    list = new System.Collections.Generic.List<string>();
                    ViewState["MessSubSelectedNics"] = list;
                }
                return list;
            }
            set
            {
                ViewState["MessSubSelectedNics"] = value ?? new System.Collections.Generic.List<string>();
            }
        }

        private void EnsureMessSubSchema(SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
                IF OBJECT_ID('dbo.Bar_Monthly_Mess_Subscriptions', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Bar_Monthly_Mess_Subscriptions (
                        MessSubID BIGINT IDENTITY(1,1) PRIMARY KEY,
                        BillingMonthYear VARCHAR(7) NOT NULL,
                        CustomerNIC VARCHAR(50) NOT NULL,
                        CustomerOfficialNo VARCHAR(50) NOT NULL,
                        CustomerName NVARCHAR(150) NOT NULL,
                        RankRate NVARCHAR(50) NULL,
                        Station NVARCHAR(100) NULL,
                        MessSubAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
                        SubStatus VARCHAR(20) NOT NULL DEFAULT 'Active',
                        Remarks NVARCHAR(250) NULL,
                        AppliedByNIC VARCHAR(50) NOT NULL,
                        AppliedDate DATETIME NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT UQ_Bar_Monthly_Mess_Sub UNIQUE(BillingMonthYear, CustomerNIC)
                    );
                END;

                IF COL_LENGTH('dbo.Bar_Monthly_Mess_Subscriptions', 'SubStatus') IS NULL
                BEGIN
                    ALTER TABLE dbo.Bar_Monthly_Mess_Subscriptions ADD SubStatus VARCHAR(20) NOT NULL DEFAULT 'Active';
                END;

                IF COL_LENGTH('dbo.Bar_Monthly_Bills', 'MessSubAmount') IS NULL
                BEGIN
                    ALTER TABLE dbo.Bar_Monthly_Bills ADD MessSubAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00;
                END;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private void InitializeMessSubView()
        {
            if (string.IsNullOrWhiteSpace(txtMessSubMonth.Text))
            {
                txtMessSubMonth.Text = DateTime.Now.ToString("yyyy-MM");
            }
            LoadMessSubDualLists();
            LoadAppliedMessSubsGrid();
        }

        private System.Collections.Generic.List<MessSubMemberInfo> FetchEligibleMembersForActiveBar()
        {
            var members = new System.Collections.Generic.List<MessSubMemberInfo>();
            string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrEmpty(hrmsConnStr)) return members;

            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            bool isOfficers = (activeSystem == BarDatabaseHelper.SystemOfficers);

            string sql = @"
                SELECT
                    LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
                    LTRIM(RTRIM(ISNULL(OFFICIAL_NO_Navy, ''))) AS OFFICIAL_NO_Navy,
                    LTRIM(RTRIM(ISNULL(OCGN_SLCG_number, ''))) AS OCGN_SLCG_number,
                    LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
                    LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
                    LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME,
                    LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
                    LTRIM(RTRIM(ISNULL(Station, ''))) AS Station
                FROM dbo.SLCG_Person
                WHERE ISNULL(NATIONAL_ID, '') <> ''
                  AND " + (isOfficers ? "(SLCG_ID_TYPE LIKE '%OCGN%')" : "(SLCG_ID_TYPE LIKE '%SCGN%')") + @"
                ORDER BY CASE WHEN OFFICIAL_NO_Navy <> '' THEN OFFICIAL_NO_Navy ELSE OCGN_SLCG_number END, FULL_NAME";

            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (SqlConnection conn = new SqlConnection(hrmsConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string nic = r["NATIONAL_ID"].ToString();
                        if (string.IsNullOrEmpty(nic) || seen.Contains(nic)) continue;

                        string rank = r["RANK_RATE"].ToString();
                        if (!isOfficers && !BarDatabaseHelper.IsSeniorSailorRank(rank))
                        {
                            continue;
                        }

                        string offNavy = r["OFFICIAL_NO_Navy"].ToString();
                        string ocgnNo = r["OCGN_SLCG_number"].ToString();
                        string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                        if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                        {
                            offNo = $"{offNavy} ({ocgnNo})";
                        }

                        string init = r["NAME_initial"].ToString();
                        string surname = r["NAME_surname"].ToString();
                        string full = r["FULL_NAME"].ToString();
                        string name = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;
                        string station = r["Station"].ToString();

                        seen.Add(nic);
                        members.Add(new MessSubMemberInfo
                        {
                            NIC = nic,
                            OfficialNo = offNo,
                            Name = name,
                            RankRate = rank,
                            Station = station
                        });
                    }
                }
            }

            return members;
        }

        protected void btnAddMessSubUnregMember_Click(object sender, EventArgs e)
        {
            string offNo = txtMessSubUnregOffNo.Text.Trim().ToUpper();
            string name = txtMessSubUnregName.Text.Trim();

            if (string.IsNullOrEmpty(offNo) || string.IsNullOrEmpty(name))
            {
                ShowAlert("Please enter both Official Number and Full Name for the unregistered member.", "warning");
                return;
            }

            string cleanOffNo = System.Text.RegularExpressions.Regex.Replace(offNo, @"\s+", "");
            string nic = "UNREG-" + cleanOffNo;

            if (lbSelectedMembers.Items.FindByValue(nic) != null)
            {
                ShowAlert($"Member <strong>{Server.HtmlEncode(offNo)}</strong> is already in the Selected Members list.", "warning");
                return;
            }

            lbSelectedMembers.Items.Add(new ListItem($"{offNo} - {name} [Unregistered]", nic));
            var selectedList = SelectedMessSubNics;
            if (!selectedList.Exists(x => string.Equals(x, nic, StringComparison.OrdinalIgnoreCase)))
            {
                selectedList.Add(nic);
                SelectedMessSubNics = selectedList;
            }
            txtMessSubUnregOffNo.Text = "";
            txtMessSubUnregName.Text = "";

            lblSelectedMembersCount.Text = lbSelectedMembers.Items.Count.ToString();
            lblSelectedSummaryCount.Text = lbSelectedMembers.Items.Count.ToString();
            decimal rate;
            if (!decimal.TryParse(txtMessSubAmount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out rate) || rate < 0) rate = 0;
            lblMessSubPreviewTotal.Text = (rate * lbSelectedMembers.Items.Count).ToString("N2");
        }

        private string GetNormalizedMessSubMonth()
        {
            string monthYear = txtMessSubMonth.Text.Trim();
            DateTime dt;
            if (!DateTime.TryParseExact(monthYear + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                dt = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                monthYear = dt.ToString("yyyy-MM");
                txtMessSubMonth.Text = monthYear;
            }
            return monthYear;
        }

        private void LoadMessSubDualLists()
        {
            string monthYear = GetNormalizedMessSubMonth();
            lblMessSubTargetMonth.Text = monthYear;
            lblMessSubGridMonth.Text = monthYear;

            var allMembers = FetchEligibleMembersForActiveBar();

            // Load already-applied subscriptions for considering month
            var appliedMap = new System.Collections.Generic.Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection())
                {
                    barConn.Open();
                    EnsureMessSubSchema(barConn, null);
                    using (SqlCommand cmd = new SqlCommand("SELECT CustomerNIC, MessSubAmount FROM dbo.Bar_Monthly_Mess_Subscriptions WHERE BillingMonthYear = @mYear AND ISNULL(SubStatus, 'Active') = 'Active'", barConn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                string cNic = (rdr["CustomerNIC"]?.ToString() ?? "").Trim();
                                if (!string.IsNullOrEmpty(cNic))
                                {
                                    appliedMap[cNic] = Convert.ToDecimal(rdr["MessSubAmount"]);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // Populate Station filter if empty
            if (ddlMessSubStationFilter.Items.Count == 0)
            {
                string prevSelected = ddlMessSubStationFilter.SelectedValue;
                ddlMessSubStationFilter.Items.Clear();
                ddlMessSubStationFilter.Items.Add(new ListItem("All Stations", ""));
                var stations = new System.Collections.Generic.SortedSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var m in allMembers)
                {
                    if (!string.IsNullOrWhiteSpace(m.Station)) stations.Add(m.Station.Trim());
                }
                foreach (var st in stations)
                {
                    ddlMessSubStationFilter.Items.Add(new ListItem(st, st));
                }
                if (!string.IsNullOrEmpty(prevSelected) && ddlMessSubStationFilter.Items.FindByValue(prevSelected) != null)
                {
                    ddlMessSubStationFilter.SelectedValue = prevSelected;
                }
            }

            string stationFilter = ddlMessSubStationFilter.SelectedValue ?? "";
            string textFilter = (txtMessSubSearchLeft.Text ?? "").Trim();

            var selectedSet = new System.Collections.Generic.HashSet<string>(SelectedMessSubNics, StringComparer.OrdinalIgnoreCase);

            lbAvailableMembers.Items.Clear();
            lbSelectedMembers.Items.Clear();

            foreach (var m in allMembers)
            {
                string stationTag = string.IsNullOrEmpty(m.Station) ? "-" : m.Station;
                string rankTag = string.IsNullOrEmpty(m.RankRate) ? "" : m.RankRate + " ";
                string baseLabel = $"{m.OfficialNo} - {rankTag}{m.Name} [{stationTag}]";

                if (selectedSet.Contains(m.NIC))
                {
                    lbSelectedMembers.Items.Add(new ListItem(baseLabel, m.NIC));
                }
                else
                {
                    if (!string.IsNullOrEmpty(stationFilter) &&
                        !string.Equals(m.Station ?? "", stationFilter, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    if (!string.IsNullOrEmpty(textFilter) &&
                        m.OfficialNo.IndexOf(textFilter, StringComparison.OrdinalIgnoreCase) < 0 &&
                        m.Name.IndexOf(textFilter, StringComparison.OrdinalIgnoreCase) < 0 &&
                        m.NIC.IndexOf(textFilter, StringComparison.OrdinalIgnoreCase) < 0 &&
                        (m.RankRate ?? "").IndexOf(textFilter, StringComparison.OrdinalIgnoreCase) < 0 &&
                        (m.Station ?? "").IndexOf(textFilter, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        continue;
                    }

                    string appliedSuffix = appliedMap.ContainsKey(m.NIC)
                        ? $" (Deducted: Rs. {appliedMap[m.NIC]:N2})"
                        : "";
                    lbAvailableMembers.Items.Add(new ListItem(baseLabel + appliedSuffix, m.NIC));
                }
            }

            lblAvailableMembersCount.Text = lbAvailableMembers.Items.Count.ToString();
            lblSelectedMembersCount.Text = lbSelectedMembers.Items.Count.ToString();
            lblSelectedSummaryCount.Text = lbSelectedMembers.Items.Count.ToString();

            decimal rate = 0;
            decimal.TryParse(txtMessSubAmount.Text.Trim(), out rate);
            if (rate < 0) rate = 0;
            lblMessSubPreviewRate.Text = rate.ToString("N2");
            lblMessSubPreviewTotal.Text = (rate * lbSelectedMembers.Items.Count).ToString("N2");
        }

        private void LoadAppliedMessSubsGrid()
        {
            string monthYear = GetNormalizedMessSubMonth();
            lblMessSubGridMonth.Text = monthYear;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    string sql = @"
                        SELECT
                            MessSubID,
                            BillingMonthYear,
                            CustomerOfficialNo,
                            CustomerName,
                            ISNULL(RankRate, '') AS RankRate,
                            ISNULL(Station, '') AS Station,
                            MessSubAmount,
                            ISNULL(SubStatus, 'Active') AS SubStatus,
                            ISNULL(Remarks, '') AS Remarks,
                            AppliedByNIC,
                            AppliedDate
                        FROM dbo.Bar_Monthly_Mess_Subscriptions
                        WHERE BillingMonthYear = @mYear
                        ORDER BY CASE WHEN ISNULL(SubStatus, 'Active') = 'Active' THEN 0 ELSE 1 END, CustomerOfficialNo, CustomerName";

                    DataTable dt = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        new SqlDataAdapter(cmd).Fill(dt);
                    }

                    decimal total = 0;
                    int activeCount = 0;
                    foreach (DataRow r in dt.Rows)
                    {
                        if (!string.Equals(r["SubStatus"]?.ToString(), "Voided", StringComparison.OrdinalIgnoreCase))
                        {
                            total += Convert.ToDecimal(r["MessSubAmount"]);
                            activeCount++;
                        }
                    }

                    lblMessSubGridTotal.Text = total.ToString("N2");
                    btnVoidWholeMessSubMonth.Visible = activeCount > 0 && PermissionManager.CanPerformActionsForCurrentUser(
                        $"Bar_Settlement_Recovery.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
                    gvMonthMessSubs.DataSource = dt;
                    gvMonthMessSubs.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading applied Mess Sub deductions: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void txtMessSubMonth_TextChanged(object sender, EventArgs e)
        {
            GetNormalizedMessSubMonth();
            LoadMessSubDualLists();
            LoadAppliedMessSubsGrid();
        }

        protected void btnMessSubPrevMonth_Click(object sender, EventArgs e)
        {
            DateTime mStart;
            if (!DateTime.TryParseExact(GetNormalizedMessSubMonth() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out mStart))
            {
                mStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            txtMessSubMonth.Text = mStart.AddMonths(-1).ToString("yyyy-MM");
            LoadMessSubDualLists();
            LoadAppliedMessSubsGrid();
        }

        protected void btnMessSubNextMonth_Click(object sender, EventArgs e)
        {
            DateTime mStart;
            if (!DateTime.TryParseExact(GetNormalizedMessSubMonth() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out mStart))
            {
                mStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            txtMessSubMonth.Text = mStart.AddMonths(1).ToString("yyyy-MM");
            LoadMessSubDualLists();
            LoadAppliedMessSubsGrid();
        }

        protected void btnFilterMessSubLeft_Click(object sender, EventArgs e)
        {
            LoadMessSubDualLists();
        }

        protected void btnMoveSelectedToRight_Click(object sender, EventArgs e)
        {
            var list = SelectedMessSubNics;
            var set = new System.Collections.Generic.HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
            foreach (ListItem item in lbAvailableMembers.Items)
            {
                if (item.Selected && !set.Contains(item.Value))
                {
                    list.Add(item.Value);
                    set.Add(item.Value);
                }
            }
            SelectedMessSubNics = list;
            LoadMessSubDualLists();
        }

        protected void btnMoveAllToRight_Click(object sender, EventArgs e)
        {
            var list = SelectedMessSubNics;
            var set = new System.Collections.Generic.HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
            foreach (ListItem item in lbAvailableMembers.Items)
            {
                if (!set.Contains(item.Value))
                {
                    list.Add(item.Value);
                    set.Add(item.Value);
                }
            }
            SelectedMessSubNics = list;
            LoadMessSubDualLists();
        }

        protected void btnMoveSelectedToLeft_Click(object sender, EventArgs e)
        {
            var removeSet = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ListItem item in lbSelectedMembers.Items)
            {
                if (item.Selected)
                {
                    removeSet.Add(item.Value);
                }
            }
            if (removeSet.Count > 0)
            {
                var updated = new System.Collections.Generic.List<string>();
                foreach (string nic in SelectedMessSubNics)
                {
                    if (!removeSet.Contains(nic)) updated.Add(nic);
                }
                SelectedMessSubNics = updated;
            }
            LoadMessSubDualLists();
        }

        protected void btnMoveAllToLeft_Click(object sender, EventArgs e)
        {
            SelectedMessSubNics = new System.Collections.Generic.List<string>();
            LoadMessSubDualLists();
        }

        protected void btnApplyMessSubAmount_Click(object sender, EventArgs e)
        {
            lblMessSubStatusAlert.Text = "";
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                ShowMessSubFriendlyAlert("You do not have permission to apply Mess Sub deductions.", "danger");
                return;
            }

            string monthYear = GetNormalizedMessSubMonth();
            DateTime monthStart;
            if (!DateTime.TryParseExact(monthYear + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out monthStart))
            {
                ShowMessSubFriendlyAlert("Please select a valid considering month.", "warning");
                return;
            }
            DateTime monthEnd = monthStart.AddMonths(1);
            string prevMonth = monthStart.AddMonths(-1).ToString("yyyy-MM");

            decimal messSubAmt;
            if (!decimal.TryParse(txtMessSubAmount.Text.Trim(), out messSubAmt) || messSubAmt <= 0)
            {
                ShowMessSubFriendlyAlert("Please enter a valid positive Mess Sub Amount.", "warning");
                FocusControlByClientId(txtMessSubAmount, false);
                return;
            }

            var selectedNics = SelectedMessSubNics;
            if (selectedNics.Count == 0)
            {
                ShowMessSubFriendlyAlert("Please select at least one member from the Left list and move them to the Selected Members (Right) list.", "warning");
                return;
            }

            string remarks = txtMessSubRemarks.Text.Trim();
            if (string.IsNullOrEmpty(remarks)) remarks = "Monthly Mess Subscription";
            string operatorNic = Session["NIC_Number"] as string ?? "SYSTEM";

            try
            {
                var allMembers = FetchEligibleMembersForActiveBar();
                var memberMap = new System.Collections.Generic.Dictionary<string, MessSubMemberInfo>(StringComparer.OrdinalIgnoreCase);
                foreach (var m in allMembers)
                {
                    memberMap[m.NIC] = m;
                }

                int processedCount = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (string nic in selectedNics)
                            {
                                MessSubMemberInfo info;
                                if (!memberMap.TryGetValue(nic, out info))
                                {
                                    if (nic.StartsWith("UNREG-", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var li = lbSelectedMembers.Items.FindByValue(nic);
                                        string rawText = li != null ? li.Text : "";
                                        string offNo = nic.Substring("UNREG-".Length);
                                        string name = offNo;
                                        int dashIdx = rawText.IndexOf(" - ");
                                        if (dashIdx >= 0)
                                        {
                                            offNo = rawText.Substring(0, dashIdx).Trim();
                                            string rest = rawText.Substring(dashIdx + 3);
                                            int brIdx = rest.LastIndexOf(" [Unregistered]");
                                            name = (brIdx >= 0 ? rest.Substring(0, brIdx) : rest).Trim();
                                        }
                                        info = new MessSubMemberInfo
                                        {
                                            NIC = nic,
                                            OfficialNo = offNo,
                                            Name = name,
                                            RankRate = "Unregistered",
                                            Station = "Unregistered / Manual"
                                        };
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }

                                string upsertSubSql = @"
                                    IF EXISTS (SELECT 1 FROM dbo.Bar_Monthly_Mess_Subscriptions WHERE BillingMonthYear = @mYear AND CustomerNIC = @nic)
                                    BEGIN
                                        UPDATE dbo.Bar_Monthly_Mess_Subscriptions
                                        SET CustomerOfficialNo = @off,
                                            CustomerName = @name,
                                            RankRate = @rank,
                                            Station = @station,
                                            MessSubAmount = @amt,
                                            SubStatus = 'Active',
                                            Remarks = @rem,
                                            AppliedByNIC = @op,
                                            AppliedDate = GETDATE()
                                        WHERE BillingMonthYear = @mYear AND CustomerNIC = @nic;
                                    END
                                    ELSE
                                    BEGIN
                                        INSERT INTO dbo.Bar_Monthly_Mess_Subscriptions
                                        (BillingMonthYear, CustomerNIC, CustomerOfficialNo, CustomerName, RankRate, Station, MessSubAmount, SubStatus, Remarks, AppliedByNIC, AppliedDate)
                                        VALUES
                                        (@mYear, @nic, @off, @name, @rank, @station, @amt, 'Active', @rem, @op, GETDATE());
                                    END";

                                using (SqlCommand cmdSub = new SqlCommand(upsertSubSql, conn, tran))
                                {
                                    cmdSub.Parameters.AddWithValue("@mYear", monthYear);
                                    cmdSub.Parameters.AddWithValue("@nic", info.NIC);
                                    cmdSub.Parameters.AddWithValue("@off", info.OfficialNo);
                                    cmdSub.Parameters.AddWithValue("@name", string.IsNullOrEmpty(info.RankRate) ? info.Name : $"{info.RankRate} {info.Name}".Trim());
                                    cmdSub.Parameters.AddWithValue("@rank", info.RankRate ?? "");
                                    cmdSub.Parameters.AddWithValue("@station", info.Station ?? "");
                                    cmdSub.Parameters.AddWithValue("@amt", messSubAmt);
                                    cmdSub.Parameters.AddWithValue("@rem", remarks);
                                    cmdSub.Parameters.AddWithValue("@op", operatorNic);
                                    cmdSub.ExecuteNonQuery();
                                }

                                SyncMonthlyBillMessSub(conn, tran, monthYear, monthStart, monthEnd, prevMonth,
                                    info.NIC, info.OfficialNo,
                                    string.IsNullOrEmpty(info.RankRate) ? info.Name : $"{info.RankRate} {info.Name}".Trim(),
                                    messSubAmt, operatorNic);

                                processedCount++;
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                SelectedMessSubNics = new System.Collections.Generic.List<string>();
                LoadMessSubDualLists();
                LoadAppliedMessSubsGrid();

                decimal totalDeducted = messSubAmt * processedCount;
                string monthDisplay = monthStart.ToString("MMMM yyyy");
                string friendlyHtml = $"Mess Subscription of <strong>Rs. {messSubAmt:N2}</strong> per member (Total: <strong>Rs. {totalDeducted:N2}</strong>) has been successfully deducted for <strong>{processedCount} member(s)</strong> for <strong>{Server.HtmlEncode(monthDisplay)} ({monthYear})</strong>.";
                ShowMessSubFriendlyAlert(friendlyHtml, "success");

                string swalScript = $@"setTimeout(function(){{
                    if (window.Swal) {{
                        Swal.fire({{
                            icon: 'success',
                            title: 'Mess Sub Deducted Successfully',
                            html: '<strong>{processedCount} member(s)</strong> updated for <strong>{HttpUtility.JavaScriptStringEncode(monthDisplay)} ({HttpUtility.JavaScriptStringEncode(monthYear)})</strong>.<br/>Amount per Member: <strong>Rs. {messSubAmt:N2}</strong><br/>Total Deduction: <strong>Rs. {totalDeducted:N2}</strong>',
                            confirmButtonColor: '#198754'
                        }});
                    }}
                }}, 60);";
                ScriptManager.RegisterStartupScript(this, GetType(), "messSubAppliedSwal", swalScript, true);
            }
            catch (Exception ex)
            {
                ShowMessSubFriendlyAlert("Error deducting Mess Sub Amount: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void ShowMessSubFriendlyAlert(string htmlMessage, string alertType)
        {
            ShowAlert(htmlMessage, alertType);
            lblMessSubStatusAlert.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show mb-0 shadow-sm' role='alert'><i class='fas {(alertType == "success" ? "fa-check-circle" : "fa-exclamation-triangle")} mr-1'></i> {htmlMessage}<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        private void SyncMonthlyBillMessSub(SqlConnection conn, SqlTransaction tran, string monthYear, DateTime monthStart, DateTime monthEnd, string prevMonth,
            string cNIC, string cOff, string cName, decimal messSubAmt, string operatorNic)
        {
            decimal prevOutstanding = 0;
            using (SqlCommand cmdPrev = new SqlCommand("SELECT ISNULL(PendingRecoveryBalance, 0) FROM dbo.Bar_Monthly_Bills WHERE BillingMonthYear = @pMonth AND CustomerNIC = @nic", conn, tran))
            {
                cmdPrev.Parameters.AddWithValue("@pMonth", prevMonth);
                cmdPrev.Parameters.AddWithValue("@nic", cNIC);
                var obj = cmdPrev.ExecuteScalar();
                if (obj != null && obj != DBNull.Value) prevOutstanding = Convert.ToDecimal(obj);
            }

            decimal currentCons = 0;
            DataTable dtBreakdown = new DataTable();
            using (SqlCommand cmdBrk = new SqlCommand(@"
                SELECT LocationID, SUM(TotalAmount) AS StationTotal
                FROM dbo.Bar_Sales_Headers
                WHERE CustomerType = 'MonthlyAccount'
                  AND IsCancelled = 0
                  AND CustomerNIC = @nic
                  AND SaleDate >= @mStart AND SaleDate < @mEnd
                GROUP BY LocationID", conn, tran))
            {
                cmdBrk.Parameters.AddWithValue("@nic", cNIC);
                cmdBrk.Parameters.AddWithValue("@mStart", monthStart);
                cmdBrk.Parameters.AddWithValue("@mEnd", monthEnd);
                new SqlDataAdapter(cmdBrk).Fill(dtBreakdown);
            }
            foreach (DataRow bRow in dtBreakdown.Rows)
            {
                currentCons += Convert.ToDecimal(bRow["StationTotal"]);
            }

            long billId = 0;
            decimal directPaid = 0;
            decimal salaryDeduct = 0;
            using (SqlCommand cmdCheck = new SqlCommand("SELECT BillID, DirectPaidAmount, ConfirmedSalaryDeduction FROM dbo.Bar_Monthly_Bills WHERE BillingMonthYear = @mYear AND CustomerNIC = @nic", conn, tran))
            {
                cmdCheck.Parameters.AddWithValue("@mYear", monthYear);
                cmdCheck.Parameters.AddWithValue("@nic", cNIC);
                using (SqlDataReader rdr = cmdCheck.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        billId = Convert.ToInt64(rdr["BillID"]);
                        directPaid = Convert.ToDecimal(rdr["DirectPaidAmount"]);
                        salaryDeduct = Convert.ToDecimal(rdr["ConfirmedSalaryDeduction"]);
                    }
                }
            }

            decimal consolidatedTotal = prevOutstanding + currentCons + messSubAmt;
            decimal pendingBal = consolidatedTotal - directPaid - salaryDeduct;
            if (pendingBal < 0) pendingBal = 0;

            string status = (pendingBal == 0) ? "FullySettled" : ((directPaid > 0 || salaryDeduct > 0) ? "PartiallySettled" : "Unsettled");

            if (billId > 0)
            {
                if (messSubAmt == 0 && prevOutstanding == 0 && currentCons == 0 && directPaid == 0 && salaryDeduct == 0)
                {
                    using (SqlCommand cmdDelBill = new SqlCommand("DELETE FROM dbo.Bar_Monthly_Bills WHERE BillID = @billId", conn, tran))
                    {
                        cmdDelBill.Parameters.AddWithValue("@billId", billId);
                        cmdDelBill.ExecuteNonQuery();
                    }
                    return;
                }

                using (SqlCommand cmdUp = new SqlCommand(@"
                    UPDATE dbo.Bar_Monthly_Bills
                    SET PreviousOutstanding = @prev,
                        CurrentConsumption = @curr,
                        MessSubAmount = @messSub,
                        ConsolidatedTotal = @total,
                        PendingRecoveryBalance = @pending,
                        BillStatus = @status,
                        GeneratedDate = GETDATE(),
                        GeneratedBy = @genBy
                    WHERE BillID = @billId", conn, tran))
                {
                    cmdUp.Parameters.AddWithValue("@prev", prevOutstanding);
                    cmdUp.Parameters.AddWithValue("@curr", currentCons);
                    cmdUp.Parameters.AddWithValue("@messSub", messSubAmt);
                    cmdUp.Parameters.AddWithValue("@total", consolidatedTotal);
                    cmdUp.Parameters.AddWithValue("@pending", pendingBal);
                    cmdUp.Parameters.AddWithValue("@status", status);
                    cmdUp.Parameters.AddWithValue("@genBy", operatorNic);
                    cmdUp.Parameters.AddWithValue("@billId", billId);
                    cmdUp.ExecuteNonQuery();
                }

                using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Bar_Monthly_Bill_Breakdown WHERE BillID = @billId", conn, tran))
                {
                    cmdDel.Parameters.AddWithValue("@billId", billId);
                    cmdDel.ExecuteNonQuery();
                }
            }
            else if (messSubAmt > 0 || prevOutstanding > 0 || currentCons > 0)
            {
                using (SqlCommand cmdIn = new SqlCommand(@"
                    INSERT INTO dbo.Bar_Monthly_Bills
                    (BillingMonthYear, CustomerNIC, CustomerOfficialNo, CustomerName, PreviousOutstanding, CurrentConsumption, MessSubAmount, ConsolidatedTotal, DirectPaidAmount, ConfirmedSalaryDeduction, PendingRecoveryBalance, BillStatus, GeneratedDate, GeneratedBy)
                    VALUES
                    (@mYear, @nic, @off, @name, @prev, @curr, @messSub, @total, 0.00, 0.00, @pending, @status, GETDATE(), @genBy);
                    SELECT SCOPE_IDENTITY();", conn, tran))
                {
                    cmdIn.Parameters.AddWithValue("@mYear", monthYear);
                    cmdIn.Parameters.AddWithValue("@nic", cNIC);
                    cmdIn.Parameters.AddWithValue("@off", cOff);
                    cmdIn.Parameters.AddWithValue("@name", cName);
                    cmdIn.Parameters.AddWithValue("@prev", prevOutstanding);
                    cmdIn.Parameters.AddWithValue("@curr", currentCons);
                    cmdIn.Parameters.AddWithValue("@messSub", messSubAmt);
                    cmdIn.Parameters.AddWithValue("@total", consolidatedTotal);
                    cmdIn.Parameters.AddWithValue("@pending", pendingBal);
                    cmdIn.Parameters.AddWithValue("@status", status);
                    cmdIn.Parameters.AddWithValue("@genBy", operatorNic);
                    billId = Convert.ToInt64(cmdIn.ExecuteScalar());
                }
            }

            if (billId > 0)
            {
                foreach (DataRow bRow in dtBreakdown.Rows)
                {
                    using (SqlCommand cmdIB = new SqlCommand(@"
                        INSERT INTO dbo.Bar_Monthly_Bill_Breakdown (BillID, ConsumptionLocationID, LocationSubTotal)
                        VALUES (@billId, @locId, @subTotal)", conn, tran))
                    {
                        cmdIB.Parameters.AddWithValue("@billId", billId);
                        cmdIB.Parameters.AddWithValue("@locId", Convert.ToInt32(bRow["LocationID"]));
                        cmdIB.Parameters.AddWithValue("@subTotal", Convert.ToDecimal(bRow["StationTotal"]));
                        cmdIB.ExecuteNonQuery();
                    }
                }
            }
        }

        public string GetMessSubStatusBadge(string status)
        {
            if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-danger'>Voided</span>";
            }
            return "<span class='badge badge-success'>Active</span>";
        }

        protected void gvMonthMessSubs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SubStatus") ?? "Active");
            bool isVoided = string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase);

            var btnVoid = (e.Row.FindControl("btnVoidMessSubMember") ?? e.Row.FindControl("btnHistVoidMessSubMember")) as LinkButton;
            var lblVoided = (e.Row.FindControl("lblMessSubVoidedTag") ?? e.Row.FindControl("lblHistMessSubVoidedTag")) as Label;
            if (btnVoid != null)
            {
                btnVoid.Visible = !isVoided && PermissionManager.CanPerformActionsForCurrentUser(
                    $"Bar_Settlement_Recovery.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
            }
            if (lblVoided != null)
            {
                lblVoided.Visible = isVoided;
            }
        }

        protected void gvMonthMessSubs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VoidMessSub") return;
            long messSubId;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out messSubId) || messSubId <= 0) return;

            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                ShowMessSubFriendlyAlert("You do not have permission to void Mess Sub deductions.", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 BillingMonthYear, CustomerOfficialNo, CustomerName, MessSubAmount, ISNULL(SubStatus, 'Active') AS SubStatus
                        FROM dbo.Bar_Monthly_Mess_Subscriptions
                        WHERE MessSubID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", messSubId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowMessSubFriendlyAlert("Mess Sub record not found.", "warning");
                                return;
                            }

                            if (string.Equals(rdr["SubStatus"].ToString(), "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                ShowMessSubFriendlyAlert("This Mess Sub deduction is already voided.", "warning");
                                return;
                            }

                            hfVoidTargetKind.Value = "MESS_SUB";
                            hfVoidTargetId.Value = messSubId.ToString();
                            hfVoidSourceModal.Value = pnlMessSubHistoryModal.Visible ? "PREV_MESSSUB" : "";

                            lblVoidSummaryTitle.Text = "Void Mess Sub Deduction";
                            lblVoidRefNo.Text = $"{rdr["CustomerOfficialNo"]} ({rdr["BillingMonthYear"]})";
                            lblVoidTargetAmount.Text = Convert.ToDecimal(rdr["MessSubAmount"]).ToString("N2");
                            lblVoidDetails.Text = Server.HtmlEncode($"Member: {rdr["CustomerName"]} | Month: {rdr["BillingMonthYear"]}");
                        }
                    }
                }

                pnlMessSubHistoryModal.Visible = false;
                lblVoidModalAlert.Text = "";
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                pnlVoidRecoveryModal.Visible = true;
                FocusControlByClientId(txtRecoveryVoidReason, false);
            }
            catch (Exception ex)
            {
                ShowMessSubFriendlyAlert("Error opening Mess Sub void dialog: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnShowMessSubHistory_Click(object sender, EventArgs e)
        {
            lblHistMessAlert.Text = "";
            if (string.IsNullOrWhiteSpace(txtHistMessFromMonth.Text))
            {
                txtHistMessFromMonth.Text = DateTime.Now.AddMonths(-6).ToString("yyyy-MM");
            }
            if (string.IsNullOrWhiteSpace(txtHistMessToMonth.Text))
            {
                txtHistMessToMonth.Text = DateTime.Now.ToString("yyyy-MM");
            }
            LoadMessSubHistoryGrid();
            pnlMessSubHistoryModal.Visible = true;
            FocusControlByClientId(txtHistMessSearch, false);
        }

        protected void btnSearchMessSubHistory_Click(object sender, EventArgs e)
        {
            lblHistMessAlert.Text = "";
            LoadMessSubHistoryGrid();
        }

        protected void btnCloseMessSubHistory_Click(object sender, EventArgs e)
        {
            pnlMessSubHistoryModal.Visible = false;
        }

        protected void btnExportMessSubHistoryCsv_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(gvMessSubHistory, $"Mess_Sub_History_{DateTime.Now:yyyyMMdd}.xlsx", "Mess Sub History");
        }

        private void LoadMessSubHistoryGrid()
        {
            string fromMonth = (txtHistMessFromMonth.Text ?? "").Trim();
            string toMonth = (txtHistMessToMonth.Text ?? "").Trim();
            string statusFilter = ddlHistMessStatus.SelectedValue;
            string search = (txtHistMessSearch.Text ?? "").Trim();

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    string sql = @"
                        SELECT TOP 500
                            MessSubID,
                            BillingMonthYear,
                            CustomerOfficialNo,
                            CustomerName,
                            ISNULL(RankRate, '') AS RankRate,
                            ISNULL(Station, '') AS Station,
                            MessSubAmount,
                            ISNULL(SubStatus, 'Active') AS SubStatus,
                            ISNULL(Remarks, '') AS Remarks,
                            AppliedByNIC,
                            AppliedDate
                        FROM dbo.Bar_Monthly_Mess_Subscriptions
                        WHERE 1 = 1 ";

                    if (!string.IsNullOrEmpty(fromMonth))
                    {
                        sql += " AND BillingMonthYear >= @fromM ";
                    }
                    if (!string.IsNullOrEmpty(toMonth))
                    {
                        sql += " AND BillingMonthYear <= @toM ";
                    }
                    if (string.Equals(statusFilter, "Active", StringComparison.OrdinalIgnoreCase))
                    {
                        sql += " AND ISNULL(SubStatus, 'Active') = 'Active' ";
                    }
                    else if (string.Equals(statusFilter, "Voided", StringComparison.OrdinalIgnoreCase))
                    {
                        sql += " AND ISNULL(SubStatus, 'Active') = 'Voided' ";
                    }
                    if (!string.IsNullOrEmpty(search))
                    {
                        sql += @" AND (
                            CustomerOfficialNo LIKE @q
                            OR CustomerName LIKE @q
                            OR CustomerNIC LIKE @q
                            OR ISNULL(Station, '') LIKE @q
                            OR ISNULL(Remarks, '') LIKE @q
                        ) ";
                    }

                    sql += " ORDER BY BillingMonthYear DESC, AppliedDate DESC, MessSubID DESC";

                    DataTable dt = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(fromMonth)) cmd.Parameters.AddWithValue("@fromM", fromMonth);
                        if (!string.IsNullOrEmpty(toMonth)) cmd.Parameters.AddWithValue("@toM", toMonth);
                        if (!string.IsNullOrEmpty(search)) cmd.Parameters.AddWithValue("@q", "%" + search + "%");
                        new SqlDataAdapter(cmd).Fill(dt);
                    }

                    decimal activeTotal = 0;
                    decimal voidedTotal = 0;
                    foreach (DataRow r in dt.Rows)
                    {
                        decimal amt = Convert.ToDecimal(r["MessSubAmount"]);
                        if (string.Equals(r["SubStatus"]?.ToString(), "Voided", StringComparison.OrdinalIgnoreCase))
                            voidedTotal += amt;
                        else
                            activeTotal += amt;
                    }

                    lblHistMessCount.Text = dt.Rows.Count.ToString();
                    lblHistMessActiveTotal.Text = activeTotal.ToString("N2");
                    lblHistMessVoidedTotal.Text = voidedTotal.ToString("N2");

                    gvMessSubHistory.DataSource = dt;
                    gvMessSubHistory.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblHistMessAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Error loading Mess Sub transaction history: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        protected void btnVoidWholeMessSubMonth_Click(object sender, EventArgs e)
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            if (!PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}"))
            {
                ShowMessSubFriendlyAlert("You do not have permission to void Mess Sub deductions.", "danger");
                return;
            }

            string monthYear = GetNormalizedMessSubMonth();

            try
            {
                int activeCount = 0;
                decimal activeTotal = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT COUNT(*) AS Cnt, ISNULL(SUM(MessSubAmount), 0) AS Tot
                        FROM dbo.Bar_Monthly_Mess_Subscriptions
                        WHERE BillingMonthYear = @mYear
                          AND ISNULL(SubStatus, 'Active') = 'Active'", conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                activeCount = Convert.ToInt32(rdr["Cnt"]);
                                activeTotal = Convert.ToDecimal(rdr["Tot"]);
                            }
                        }
                    }
                }

                if (activeCount == 0)
                {
                    ShowMessSubFriendlyAlert($"There are no active Mess Sub deductions to void for <strong>{Server.HtmlEncode(monthYear)}</strong>.", "warning");
                    return;
                }

                hfVoidTargetKind.Value = "MESS_SUB_MONTH";
                hfVoidTargetId.Value = "1";
                hfVoidSourceModal.Value = "";
                ViewState["VoidMessSubMonthYear"] = monthYear;

                lblVoidSummaryTitle.Text = "Void Whole Month Mess Sub Deductions";
                lblVoidRefNo.Text = $"{monthYear} (ALL ACTIVE: {activeCount} member(s))";
                lblVoidTargetAmount.Text = activeTotal.ToString("N2");
                lblVoidDetails.Text = Server.HtmlEncode($"All {activeCount} active Mess Sub deductions for {monthYear} will be voided and restored from member monthly bills.");

                lblVoidModalAlert.Text = "";
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                pnlVoidRecoveryModal.Visible = true;
                FocusControlByClientId(txtRecoveryVoidReason, false);
            }
            catch (Exception ex)
            {
                ShowMessSubFriendlyAlert("Error preparing whole-month Mess Sub void: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private void EnactVoidWholeMessSubMonth(string monthYear, string reason, string operatorNic)
        {
            if (string.IsNullOrWhiteSpace(monthYear))
            {
                monthYear = GetNormalizedMessSubMonth();
            }

            try
            {
                int voidedCount = 0;
                decimal voidedTotal = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            DataTable dtActive = new DataTable();
                            using (SqlCommand cmdSel = new SqlCommand(@"
                                SELECT MessSubID, CustomerNIC, CustomerOfficialNo, CustomerName, MessSubAmount
                                FROM dbo.Bar_Monthly_Mess_Subscriptions WITH (UPDLOCK, HOLDLOCK)
                                WHERE BillingMonthYear = @mYear
                                  AND ISNULL(SubStatus, 'Active') = 'Active'", conn, tran))
                            {
                                cmdSel.Parameters.AddWithValue("@mYear", monthYear);
                                new SqlDataAdapter(cmdSel).Fill(dtActive);
                            }

                            if (dtActive.Rows.Count == 0)
                            {
                                throw new InvalidOperationException($"No active Mess Sub deductions remain for {monthYear}.");
                            }

                            using (SqlCommand cmdUpAll = new SqlCommand(@"
                                UPDATE dbo.Bar_Monthly_Mess_Subscriptions
                                SET SubStatus = 'Voided',
                                    Remarks = LEFT(CASE WHEN ISNULL(Remarks, '') = '' THEN 'VOIDED WHOLE MONTH (' + @op + '): ' + @reason ELSE Remarks + ' | VOIDED WHOLE MONTH (' + @op + '): ' + @reason END, 250)
                                WHERE BillingMonthYear = @mYear
                                  AND ISNULL(SubStatus, 'Active') = 'Active'", conn, tran))
                            {
                                cmdUpAll.Parameters.AddWithValue("@op", operatorNic);
                                cmdUpAll.Parameters.AddWithValue("@reason", reason);
                                cmdUpAll.Parameters.AddWithValue("@mYear", monthYear);
                                cmdUpAll.ExecuteNonQuery();
                            }

                            DateTime monthStart;
                            if (!DateTime.TryParseExact(monthYear + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out monthStart))
                            {
                                monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                            }
                            DateTime monthEnd = monthStart.AddMonths(1);
                            string prevMonth = monthStart.AddMonths(-1).ToString("yyyy-MM");

                            foreach (DataRow row in dtActive.Rows)
                            {
                                string cNic = row["CustomerNIC"].ToString();
                                string cOff = row["CustomerOfficialNo"].ToString();
                                string cName = row["CustomerName"].ToString();
                                decimal rowAmt = Convert.ToDecimal(row["MessSubAmount"]);

                                voidedTotal += rowAmt;
                                voidedCount++;

                                SyncMonthlyBillMessSub(conn, tran, monthYear, monthStart, monthEnd, prevMonth,
                                    cNic, cOff, cName, 0.00m, operatorNic);
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                pnlVoidRecoveryModal.Visible = false;
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                LoadMessSubDualLists();
                LoadAppliedMessSubsGrid();

                string friendlyMsg = $"Voided all <strong>{voidedCount}</strong> active Mess Sub deduction(s) totaling <strong>Rs. {voidedTotal:N2}</strong> for <strong>{Server.HtmlEncode(monthYear)}</strong> and restored all monthly bills.";
                ShowMessSubFriendlyAlert(friendlyMsg, "success");

                string swalBulkScript = $@"setTimeout(function(){{
                    if (window.Swal) {{
                        Swal.fire({{
                            icon: 'success',
                            title: 'Whole Month Mess Sub Voided',
                            html: 'Voided <strong>{voidedCount} member(s)</strong> for <strong>{HttpUtility.JavaScriptStringEncode(monthYear)}</strong>.<br/>Total Reversed: <strong>Rs. {voidedTotal:N2}</strong>',
                            confirmButtonColor: '#198754'
                        }});
                    }}
                }}, 60);";
                ScriptManager.RegisterStartupScript(this, GetType(), "messSubBulkVoidSwal", swalBulkScript, true);
            }
            catch (Exception ex)
            {
                lblVoidModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Void failed: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        private void EnactVoidMessSub(long messSubId, string reason, string operatorNic)
        {
            try
            {
                string monthYear = "";
                string cNic = "";
                string cOff = "";
                string cName = "";
                decimal amt = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMessSubSchema(conn, null);

                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            string status = "";
                            using (SqlCommand cmdSel = new SqlCommand(@"
                                SELECT TOP 1 BillingMonthYear, CustomerNIC, CustomerOfficialNo, CustomerName, MessSubAmount,
                                       ISNULL(SubStatus, 'Active') AS SubStatus
                                FROM dbo.Bar_Monthly_Mess_Subscriptions WITH (UPDLOCK, HOLDLOCK)
                                WHERE MessSubID = @id", conn, tran))
                            {
                                cmdSel.Parameters.AddWithValue("@id", messSubId);
                                using (SqlDataReader rdr = cmdSel.ExecuteReader())
                                {
                                    if (!rdr.Read())
                                    {
                                        throw new InvalidOperationException("Mess Sub record not found.");
                                    }
                                    monthYear = rdr["BillingMonthYear"].ToString();
                                    cNic = rdr["CustomerNIC"].ToString();
                                    cOff = rdr["CustomerOfficialNo"].ToString();
                                    cName = rdr["CustomerName"].ToString();
                                    amt = Convert.ToDecimal(rdr["MessSubAmount"]);
                                    status = rdr["SubStatus"].ToString();
                                }
                            }

                            if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
                            {
                                throw new InvalidOperationException("This Mess Sub deduction is already voided.");
                            }

                            using (SqlCommand cmdUp = new SqlCommand(@"
                                UPDATE dbo.Bar_Monthly_Mess_Subscriptions
                                SET SubStatus = 'Voided',
                                    Remarks = LEFT(CASE WHEN ISNULL(Remarks, '') = '' THEN 'VOIDED (' + @op + '): ' + @reason ELSE Remarks + ' | VOIDED (' + @op + '): ' + @reason END, 250)
                                WHERE MessSubID = @id", conn, tran))
                            {
                                cmdUp.Parameters.AddWithValue("@op", operatorNic);
                                cmdUp.Parameters.AddWithValue("@reason", reason);
                                cmdUp.Parameters.AddWithValue("@id", messSubId);
                                cmdUp.ExecuteNonQuery();
                            }

                            DateTime monthStart;
                            if (!DateTime.TryParseExact(monthYear + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out monthStart))
                            {
                                monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                            }
                            DateTime monthEnd = monthStart.AddMonths(1);
                            string prevMonth = monthStart.AddMonths(-1).ToString("yyyy-MM");

                            SyncMonthlyBillMessSub(conn, tran, monthYear, monthStart, monthEnd, prevMonth,
                                cNic, cOff, cName, 0.00m, operatorNic);

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                pnlVoidRecoveryModal.Visible = false;
                txtRecoveryVoidReason.Text = "";
                txtRecoveryVoidPassword.Text = "";
                LoadMessSubDualLists();
                LoadAppliedMessSubsGrid();

                string friendlyMsg = $"Voided Mess Sub deduction of <strong>Rs. {amt:N2}</strong> for <strong>{Server.HtmlEncode(cOff)} - {Server.HtmlEncode(cName)}</strong> ({monthYear}) and restored their monthly bill.";

                if (hfVoidSourceModal.Value == "PREV_MESSSUB")
                {
                    LoadMessSubHistoryGrid();
                    pnlMessSubHistoryModal.Visible = true;
                    lblHistMessAlert.Text = $"<div class='alert alert-success py-1 px-2 mb-2 small'>{friendlyMsg}</div>";
                }
                else
                {
                    ShowMessSubFriendlyAlert(friendlyMsg, "success");

                    string swalVoidScript = $@"setTimeout(function(){{
                        if (window.Swal) {{
                            Swal.fire({{
                                icon: 'success',
                                title: 'Mess Sub Voided',
                                html: 'Mess Sub deduction of <strong>Rs. {amt:N2}</strong> for <strong>{HttpUtility.JavaScriptStringEncode(cOff)} - {HttpUtility.JavaScriptStringEncode(cName)}</strong> ({HttpUtility.JavaScriptStringEncode(monthYear)}) has been voided.',
                                confirmButtonColor: '#198754'
                            }});
                        }}
                    }}, 60);";
                    ScriptManager.RegisterStartupScript(this, GetType(), "messSubVoidedSwal", swalVoidScript, true);
                }
            }
            catch (Exception ex)
            {
                lblVoidModalAlert.Text = $"<div class='alert alert-danger py-1 px-2 mb-2 small'>Void failed: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        #endregion

        private void ExportGridToExcel(GridView gv, string fileName, string sheetTitle = "Export")
        {
            ExcelPackage.License.SetNonCommercialOrganization("Sri Lanka Coast Guard");

            string safeSheet = Regex.Replace(string.IsNullOrWhiteSpace(sheetTitle) ? "Export" : sheetTitle, @"[\[\]\*\?:/\\]", " ").Trim();
            if (safeSheet.Length > 31) safeSheet = safeSheet.Substring(0, 31);
            if (string.IsNullOrEmpty(safeSheet)) safeSheet = "Export";

            // Collect exportable columns once
            var exportCols = new List<int>();
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                if (!gv.Columns[i].Visible) continue;
                string hdr = HttpUtility.HtmlDecode(gv.Columns[i].HeaderText ?? "").Trim();
                if (gv.Columns[i] is BoundField ||
                    (gv.Columns[i] is TemplateField &&
                     (string.Equals(hdr, "Type", StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(hdr, "Status", StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(hdr, "Date / By", StringComparison.OrdinalIgnoreCase))))
                {
                    exportCols.Add(i);
                }
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet ws = package.Workbook.Worksheets.Add(safeSheet);

                // Header row
                for (int colIdx = 0; colIdx < exportCols.Count; colIdx++)
                {
                    int srcIdx = exportCols[colIdx];
                    string headerText = HttpUtility.HtmlDecode(gv.Columns[srcIdx].HeaderText ?? "").Trim();
                    var hCell = ws.Cells[1, colIdx + 1];
                    hCell.Value = headerText;
                    hCell.Style.Font.Bold = true;
                    hCell.Style.Font.Color.SetColor(Color.White);
                    hCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    hCell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(26, 82, 118));
                    hCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    hCell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    hCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    hCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    hCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    hCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }
                ws.Row(1).Height = 22;

                // Data rows
                int excelRow = 2;
                foreach (GridViewRow row in gv.Rows)
                {
                    if (row.RowType != DataControlRowType.DataRow) continue;

                    for (int colIdx = 0; colIdx < exportCols.Count; colIdx++)
                    {
                        int srcIdx = exportCols[colIdx];
                        string rawText;

                        if (gv.Columns[srcIdx] is BoundField)
                        {
                            rawText = HttpUtility.HtmlDecode(row.Cells[srcIdx].Text ?? "").Replace("\u00A0", " ").Trim();
                        }
                        else
                        {
                            using (StringWriter cellSw = new StringWriter())
                            using (HtmlTextWriter htw = new HtmlTextWriter(cellSw))
                            {
                                row.Cells[srcIdx].RenderControl(htw);
                                string plain = Regex.Replace(HttpUtility.HtmlDecode(cellSw.ToString()), "<.*?>", " ");
                                rawText = Regex.Replace(plain, @"\s+", " ").Trim();
                            }
                        }

                        var cell = ws.Cells[excelRow, colIdx + 1];
                        BoundField bf = gv.Columns[srcIdx] as BoundField;
                        string colHeader = HttpUtility.HtmlDecode(gv.Columns[srcIdx].HeaderText ?? "");
                        bool isDecimalCol = bf != null &&
                            ((bf.DataFormatString != null && (bf.DataFormatString.Contains("N2") || bf.DataFormatString.Contains("F2"))) ||
                             Regex.IsMatch(colHeader, @"(Amount|Balance|Total|Cash|Credit|Recovery|Deduction|Sub|Price|Fee|Rs\.)", RegexOptions.IgnoreCase));

                        decimal numVal;
                        if (isDecimalCol && decimal.TryParse(rawText, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out numVal))
                        {
                            cell.Value = numVal;
                            cell.Style.Numberformat.Format = "#,##0.00";
                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        }
                        else
                        {
                            cell.Value = rawText;
                        }

                        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }

                    excelRow++;
                }

                if (exportCols.Count > 0)
                {
                    ws.Cells[1, 1, Math.Max(1, excelRow - 1), exportCols.Count].AutoFitColumns(10, 55);
                }

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment;filename={fileName}");
                Response.BinaryWrite(package.GetAsByteArray());
                Response.Flush();
                Response.End();
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering TemplateField cells during Excel export.
        }

        private void ShowAlert(string message, string alertType)
        {
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{message}<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }
    }
}

