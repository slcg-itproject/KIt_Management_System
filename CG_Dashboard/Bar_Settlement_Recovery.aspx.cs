using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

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

                UpdateUIForActiveSystem();
                LoadMonthlyBillsGrid();
                LoadRecentRecoveries();
            }
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            bool hasValidStation = !string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);

            lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            lblPageTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                ? "Senior Sailors' Bar - Monthly Bills & Salary Recovery"
                : "Officers' Bar - Monthly Bills & Salary Recovery";

            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser($"Bar_Settlement_Recovery.aspx?bar={activeSystem}");
            if (!canPerformActions || !hasValidStation)
            {
                btnRunConsolidation.Enabled = false;
                btnRunConsolidation.CssClass = "btn btn-secondary fw-bold disabled";
                btnConfirmDirectPayment.Enabled = false;
                btnConfirmDirectPayment.CssClass = "btn btn-secondary btn-lg fw-bold shadow-sm disabled";
                btnConfirmAllDeductions.Enabled = false;
                btnConfirmAllDeductions.CssClass = "btn btn-secondary fw-bold disabled";
            }
            else
            {
                btnRunConsolidation.Enabled = true;
                btnRunConsolidation.CssClass = "btn btn-primary fw-bold";
                btnConfirmDirectPayment.Enabled = true;
                btnConfirmDirectPayment.CssClass = "btn btn-success btn-lg fw-bold shadow-sm";
                btnConfirmAllDeductions.Enabled = true;
                btnConfirmAllDeductions.CssClass = "btn btn-success fw-bold";
            }
        }

        protected void ddlSystemSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["Bar_System_Mode"] = ddlSystemSelector.SelectedValue;
            UpdateUIForActiveSystem();
            LoadMonthlyBillsGrid();
            LoadRecentRecoveries();
            LoadSalarySchedule();
            pnlHistSelectedCustomer.Visible = false;
            pnlHistReportResults.Visible = false;
            ddlHistCustomerResults.Items.Clear();
            divHistCustomerSelectRow.Visible = false;
        }

        #region Navigation Tabs

        protected void tabBtnConsolidate_Click(object sender, EventArgs e)
        {
            SetActiveTab(1);
            LoadMonthlyBillsGrid();
        }

        protected void tabBtnDirectPay_Click(object sender, EventArgs e)
        {
            SetActiveTab(2);
            LoadRecentRecoveries();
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

                    // 1. Identify all members with consumption in this month or outstanding from previous month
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
                        ) AS M";

                    DataTable dtMembers = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(queryMembersSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        cmd.Parameters.AddWithValue("@prevMonth", prevMonth);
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

                        decimal consolidatedTotal = prevOutstanding + currentCons;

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
                                (BillingMonthYear, CustomerNIC, CustomerOfficialNo, CustomerName, PreviousOutstanding, CurrentConsumption, ConsolidatedTotal, DirectPaidAmount, ConfirmedSalaryDeduction, PendingRecoveryBalance, BillStatus, GeneratedDate, GeneratedBy)
                                VALUES 
                                (@mYear, @nic, @off, @name, @prev, @curr, @total, 0.00, 0.00, @pending, @status, GETDATE(), @genBy);
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmdIn = new SqlCommand(inSql, conn))
                            {
                                cmdIn.Parameters.AddWithValue("@mYear", monthYear);
                                cmdIn.Parameters.AddWithValue("@nic", cNIC);
                                cmdIn.Parameters.AddWithValue("@off", cOff);
                                cmdIn.Parameters.AddWithValue("@name", cName);
                                cmdIn.Parameters.AddWithValue("@prev", prevOutstanding);
                                cmdIn.Parameters.AddWithValue("@curr", currentCons);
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
                    string sql = @"
                        SELECT 
                            BillID, 
                            BillingMonthYear, 
                            CustomerOfficialNo, 
                            CustomerName, 
                            PreviousOutstanding, 
                            CurrentConsumption, 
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
            ExportGridToCSV(gvMonthlyBills, $"Wardroom_Bar_Bills_{txtBillingMonth.Text.Trim()}.csv");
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
                        SelectPayMember(ddlMemberResults.Items[0].Value);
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
            SelectPayMember(ddlMemberResults.SelectedValue);
        }

        private void SelectPayMember(string val)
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
                txtPayAmount.Text = totalPending.ToString("F2");
                pnlPayMemberDetails.Visible = true;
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
                            SelectPayMember(ddlMemberResults.SelectedValue);
                            LoadRecentRecoveries();
                            ShowAlert($"Direct payment of <strong>Rs. {payAmount:N2}</strong> recorded successfully! Receipt No: <strong>{receiptNo}</strong>", "success");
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
                            RecoveryReceiptNo, 
                            CreatedDate, 
                            CustomerOfficialNo, 
                            PaymentType, 
                            AmountReceived, 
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
            ExportGridToCSV(gvSalarySchedule, $"Wardroom_Bar_Salary_Deduction_Schedule_{txtSalaryMonth.Text.Trim()}.csv");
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

        protected void ddlHistFilterMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleHistoryFilterInputs();
            if (!string.IsNullOrWhiteSpace(lblHistCustNIC.Text))
            {
                LoadSelectedMemberHistory();
            }
        }

        private void ToggleHistoryFilterInputs()
        {
            bool isPeriod = string.Equals(ddlHistFilterMode.SelectedValue, "Period", StringComparison.OrdinalIgnoreCase);
            divHistMonthBox.Visible = !isPeriod;
            divHistPeriodBox.Visible = isPeriod;
            divHistMonthBox.Attributes["class"] = "col-lg-2 mb-2 mb-lg-0";
            divHistPeriodBox.Attributes["class"] = isPeriod ? "col-lg-4 mb-2 mb-lg-0" : "d-none";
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
                                string rank = r["RANK_RATE"]?.ToString() ?? "";
                                if (!isOfficers && !BarDatabaseHelper.IsSeniorSailorRank(rank))
                                {
                                    continue;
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

            // Also include any historical members from Bar_Sales_Headers in case they are not matched in HRMS filter
            try
            {
                using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmdH = new SqlCommand(@"
                    SELECT DISTINCT TOP 15
                        LTRIM(RTRIM(ISNULL(CustomerNIC, ''))) AS CustomerNIC,
                        LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))) AS CustomerOfficialNo,
                        LTRIM(RTRIM(ISNULL(CustomerName, ''))) AS CustomerName
                    FROM dbo.Bar_Sales_Headers
                    WHERE CustomerType = 'MonthlyAccount'
                      AND IsCancelled = 0
                      AND (CustomerOfficialNo LIKE @q OR CustomerNIC LIKE @q OR CustomerName LIKE @q)
                    ORDER BY CustomerOfficialNo", barConn))
                {
                    cmdH.Parameters.AddWithValue("@q", "%" + query + "%");
                    barConn.Open();
                    using (SqlDataReader sr = cmdH.ExecuteReader())
                    {
                        while (sr.Read())
                        {
                            string nic = sr["CustomerNIC"].ToString();
                            if (!string.IsNullOrEmpty(nic) && seenNics.Contains(nic)) continue;

                            string offNo = sr["CustomerOfficialNo"].ToString();
                            string name = sr["CustomerName"].ToString();
                            if (!string.IsNullOrEmpty(nic)) seenNics.Add(nic);

                            string text = $"[ACCOUNT] {offNo} - {name} ({nic})";
                            string val = $"{nic}|{offNo}|{name}|All Stations|Account Member";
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
                ShowAlert($"No matching member found for '<strong>{Server.HtmlEncode(query)}</strong>'.", "warning");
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
            if (string.IsNullOrWhiteSpace(lblHistCustNIC.Text) && string.IsNullOrWhiteSpace(lblHistCustOffNo.Text))
            {
                ShowAlert("Please search and select a customer first.", "warning");
                return;
            }
            LoadSelectedMemberHistory();
        }

        private void LoadSelectedMemberHistory()
        {
            string nic = lblHistCustNIC.Text.Trim();
            string offNo = lblHistCustOffNo.Text.Trim();
            if (string.IsNullOrEmpty(nic) && string.IsNullOrEmpty(offNo))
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
                if (!DateTime.TryParse(monthYear + "-01", out mStart))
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

                    string whereMember = @"
                        h.CustomerType = 'MonthlyAccount'
                        AND h.IsCancelled = 0
                        AND h.SaleDate >= @start AND h.SaleDate < @endEx
                        AND ((@nic <> '' AND LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))) = @nic)
                             OR (@nic = '' AND LTRIM(RTRIM(ISNULL(h.CustomerOfficialNo, ''))) = @off))";

                    // 1. Itemized Consumption Summary
                    string summarySql = @"
                        SELECT
                            i.ItemName,
                            ISNULL(d.ServingUnit, '') AS ServingUnit,
                            SUM(d.Quantity) AS TotalQty,
                            CASE WHEN SUM(d.Quantity) > 0 THEN SUM(d.SubTotal) / SUM(d.Quantity) ELSE 0 END AS AvgRate,
                            SUM(d.SubTotal) AS TotalCost
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON d.SaleID = h.SaleID
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        WHERE " + whereMember + @"
                        GROUP BY i.ItemName, ISNULL(d.ServingUnit, '')
                        ORDER BY SUM(d.SubTotal) DESC, i.ItemName";

                    DataTable dtSummary = new DataTable();
                    using (SqlCommand cmdS = new SqlCommand(summarySql, conn))
                    {
                        cmdS.Parameters.AddWithValue("@start", rangeStart);
                        cmdS.Parameters.AddWithValue("@endEx", rangeEndExclusive);
                        cmdS.Parameters.AddWithValue("@nic", nic);
                        cmdS.Parameters.AddWithValue("@off", offNo);
                        new SqlDataAdapter(cmdS).Fill(dtSummary);
                    }
                    gvHistItemSummary.DataSource = dtSummary;
                    gvHistItemSummary.DataBind();

                    // 2. Individual Transaction History (every receipt line)
                    string txnSql = @"
                        SELECT
                            h.SaleID,
                            h.SaleDate,
                            h.ReceiptNo,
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
                        WHERE " + whereMember + @"
                        ORDER BY h.SaleDate DESC, h.SaleID DESC, d.SaleDetailID ASC";

                    DataTable dtTxns = new DataTable();
                    using (SqlCommand cmdT = new SqlCommand(txnSql, conn))
                    {
                        cmdT.Parameters.AddWithValue("@start", rangeStart);
                        cmdT.Parameters.AddWithValue("@endEx", rangeEndExclusive);
                        cmdT.Parameters.AddWithValue("@nic", nic);
                        cmdT.Parameters.AddWithValue("@off", offNo);
                        new SqlDataAdapter(cmdT).Fill(dtTxns);
                    }
                    gvHistTransactions.DataSource = dtTxns;
                    gvHistTransactions.DataBind();

                    // Compute KPIs
                    var distinctSales = new System.Collections.Generic.HashSet<long>();
                    var distinctStations = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    decimal totalQty = 0;
                    decimal totalCost = 0;

                    foreach (DataRow r in dtTxns.Rows)
                    {
                        distinctSales.Add(Convert.ToInt64(r["SaleID"]));
                        string st = r["StationName"]?.ToString().Trim() ?? "";
                        if (!string.IsNullOrEmpty(st)) distinctStations.Add(st);
                        totalQty += Convert.ToDecimal(r["Quantity"]);
                        totalCost += Convert.ToDecimal(r["SubTotal"]);
                    }

                    lblHistPeriodLabel.Text = periodLabel;
                    lblHistReceiptCount.Text = distinctSales.Count.ToString();
                    lblHistTotalQty.Text = totalQty.ToString("0.##");
                    lblHistTotalCost.Text = totalCost.ToString("N2");
                    lblHistStationsVisited.Text = distinctStations.Count > 0 ? string.Join(", ", distinctStations) : "None";
                    lblHistPrintSub.Text = Server.HtmlEncode($"{lblHistCustOffNo.Text} - {lblHistCustName.Text} | Period: {periodLabel}");
                    pnlHistReportResults.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading member transaction history: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnExportHistExcel_Click(object sender, EventArgs e)
        {
            string safeOff = (lblHistCustOffNo.Text ?? "Member").Replace(" ", "_");
            ExportGridToCSV(gvHistTransactions, $"Member_Consumption_History_{safeOff}.csv");
        }

        #endregion

        private void ExportGridToCSV(GridView gv, string fileName)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", $"attachment;filename={fileName}");
            Response.Charset = "";
            Response.ContentType = "text/csv";

            using (StringWriter sw = new StringWriter())
            {
                // Header row
                for (int i = 0; i < gv.Columns.Count; i++)
                {
                    if (gv.Columns[i] is BoundField)
                    {
                        sw.Write($"\"{gv.Columns[i].HeaderText}\",");
                    }
                }
                sw.WriteLine();

                // Data rows
                foreach (GridViewRow row in gv.Rows)
                {
                    for (int i = 0; i < gv.Columns.Count; i++)
                    {
                        if (gv.Columns[i] is BoundField)
                        {
                            string text = row.Cells[i].Text.Replace("&nbsp;", "").Trim();
                            sw.Write($"\"{text}\",");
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
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{message}<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }
    }
}

