using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bill_Analysis_Dashboard : Page
    {
        private static string ConnStr => ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Analysis_Dashboard.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                lnkOpenReports.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Reports.aspx");

                SetDefaultDates();
                LoadFilterDropdowns();
                LoadDashboard();
            }
        }

        private void SetDefaultDates()
        {
            DateTime today = DateTime.Today;
            txtFromDate.Text = new DateTime(today.Year, 1, 1).ToString("yyyy-MM-dd");
            txtToDate.Text = today.ToString("yyyy-MM-dd");
        }

        private DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnStr))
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

        private bool TableExists(string tableName)
        {
            DataTable dt = QueryTable("SELECT OBJECT_ID(@tbl, 'U')", new SqlParameter("@tbl", tableName));
            return dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value;
        }

        private void LoadFilterDropdowns()
        {
            ddlFilterType.Items.Clear();
            ddlFilterType.Items.Add(new ListItem("-- All Types --", ""));
            if (TableExists("dbo.Bill_Types"))
            {
                DataTable dtTypes = QueryTable("SELECT BillTypeID, TypeName FROM dbo.Bill_Types WHERE IsActive = 1 ORDER BY TypeName");
                foreach (DataRow r in dtTypes.Rows)
                    ddlFilterType.Items.Add(new ListItem(Convert.ToString(r["TypeName"]), Convert.ToString(r["BillTypeID"])));
            }

            ddlFilterLocation.Items.Clear();
            ddlFilterLocation.Items.Add(new ListItem("-- All Locations --", ""));
            if (TableExists("dbo.Bill_Locations"))
            {
                DataTable dtLocs = QueryTable("SELECT LocationName FROM dbo.Bill_Locations WHERE IsActive = 1 ORDER BY LocationName");
                foreach (DataRow r in dtLocs.Rows)
                {
                    string loc = Convert.ToString(r["LocationName"]);
                    ddlFilterLocation.Items.Add(new ListItem(loc, loc));
                }
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            SetDefaultDates();
            if (ddlFilterType.Items.Count > 0) ddlFilterType.SelectedIndex = 0;
            if (ddlFilterLocation.Items.Count > 0) ddlFilterLocation.SelectedIndex = 0;
            ddlFilterStatus.SelectedValue = "All";
            LoadDashboard();
        }

        protected string GetStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                return "badge badge-success bg-success text-white";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
                return "badge badge-danger bg-danger text-white";
            return "badge badge-warning bg-warning text-dark";
        }

        private SqlParameter[] BuildFilterParameters(out DateTime? fromDt, out DateTime? toDt, out int? billTypeId, out string locationName, out string approvalStatus)
        {
            DateTime tmp;
            fromDt = DateTime.TryParseExact(txtFromDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmp) ? (DateTime?)tmp : null;
            toDt = DateTime.TryParseExact(txtToDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmp) ? (DateTime?)tmp : null;
            int tid;
            billTypeId = int.TryParse(ddlFilterType.SelectedValue, out tid) ? (int?)tid : null;
            locationName = string.IsNullOrWhiteSpace(ddlFilterLocation.SelectedValue) ? null : ddlFilterLocation.SelectedValue.Trim();
            approvalStatus = string.IsNullOrWhiteSpace(ddlFilterStatus.SelectedValue) ? "All" : ddlFilterStatus.SelectedValue;

            return new[]
            {
                new SqlParameter("@fromDate", fromDt.HasValue ? (object)fromDt.Value.Date : DBNull.Value),
                new SqlParameter("@toDate", toDt.HasValue ? (object)toDt.Value.Date : DBNull.Value),
                new SqlParameter("@typeId", billTypeId.HasValue ? (object)billTypeId.Value : DBNull.Value),
                new SqlParameter("@locName", (object)locationName ?? DBNull.Value),
                new SqlParameter("@status", approvalStatus)
            };
        }

        private void LoadDashboard()
        {
            bool hasRegs = TableExists("dbo.Bill_Registrations");
            bool hasHdrs = TableExists("dbo.Bill_Payment_Headers");
            bool hasItems = TableExists("dbo.Bill_Payment_Items");

            if (!hasRegs || !hasHdrs || !hasItems)
            {
                lblKpiRegistered.Text = "0";
                lblKpiBatches.Text = "0";
                lblKpiTotalCharges.Text = "0.00";
                lblKpiTotalPayments.Text = "0.00";
                lblKpiExceptions.Text = "0";
                litMonthlyTrendChart.Text = "<p class=\"text-muted mb-0\">No bill tables initialized yet.</p>";
                litTypeBreakdown.Text = "<p class=\"text-muted mb-0\">No data available.</p>";
                litLocationBreakdown.Text = "<p class=\"text-muted mb-0\">No data available.</p>";
                litApprovalBreakdown.Text = "<p class=\"text-muted mb-0\">No data available.</p>";
                gvOverLimit.DataSource = null;
                gvOverLimit.DataBind();
                gvRecentBatches.DataSource = null;
                gvRecentBatches.DataBind();
                return;
            }

            DateTime? fromDt, toDt;
            int? billTypeId;
            string locationName, approvalStatus;
            BuildFilterParameters(out fromDt, out toDt, out billTypeId, out locationName, out approvalStatus);

            Func<SqlParameter[]> freshParams = () => new[]
            {
                new SqlParameter("@fromDate", fromDt.HasValue ? (object)fromDt.Value.Date : DBNull.Value),
                new SqlParameter("@toDate", toDt.HasValue ? (object)toDt.Value.Date : DBNull.Value),
                new SqlParameter("@typeId", billTypeId.HasValue ? (object)billTypeId.Value : DBNull.Value),
                new SqlParameter("@locName", (object)locationName ?? DBNull.Value),
                new SqlParameter("@status", approvalStatus)
            };

            string regSql = @"
SELECT COUNT(*) AS TotalReg,
       SUM(CASE WHEN MaxUsageAmount IS NOT NULL AND MaxUsageAmount > 0 THEN 1 ELSE 0 END) AS WithLimit
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
WHERE r.IsActive = 1
  AND (@typeId IS NULL OR r.BillTypeID = @typeId)
  AND (@locName IS NULL OR ISNULL(l.LocationName, r.StationName) = @locName)";
            DataTable dtReg = QueryTable(regSql,
                new SqlParameter("@typeId", billTypeId.HasValue ? (object)billTypeId.Value : DBNull.Value),
                new SqlParameter("@locName", (object)locationName ?? DBNull.Value));
            int totalReg = dtReg.Rows.Count > 0 ? Convert.ToInt32(dtReg.Rows[0]["TotalReg"]) : 0;
            int withLimit = dtReg.Rows.Count > 0 && dtReg.Rows[0]["WithLimit"] != DBNull.Value ? Convert.ToInt32(dtReg.Rows[0]["WithLimit"]) : 0;
            lblKpiRegistered.Text = totalReg.ToString("N0");
            lblKpiRegisteredSub.Text = withLimit + " with Max Usage Limit";

            string baseWhere = @"
WHERE (@fromDate IS NULL OR h.PaymentDate >= @fromDate)
  AND (@toDate IS NULL OR h.PaymentDate <= @toDate)
  AND (@typeId IS NULL OR h.BillTypeID = @typeId)
  AND (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)
  AND (@locName IS NULL OR i.LocationName = @locName)";

            DataTable dtKpi = QueryTable(@"
SELECT COUNT(DISTINCT h.PaymentBatchID) AS BatchCount,
       COUNT(DISTINCT CASE WHEN ISNULL(h.ApprovalStatus, N'Pending') = N'Pending' THEN h.PaymentBatchID END) AS PendingCount,
       COUNT(DISTINCT CASE WHEN ISNULL(h.ApprovalStatus, N'Pending') = N'Approved' THEN h.PaymentBatchID END) AS ApprovedCount,
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS TotalCharges,
       ISNULL(SUM(i.PaymentsAmount), 0) AS TotalPayments
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID " + baseWhere, freshParams());

            int batchCount = dtKpi.Rows.Count > 0 ? Convert.ToInt32(dtKpi.Rows[0]["BatchCount"]) : 0;
            int pendingCount = dtKpi.Rows.Count > 0 ? Convert.ToInt32(dtKpi.Rows[0]["PendingCount"]) : 0;
            int approvedCount = dtKpi.Rows.Count > 0 ? Convert.ToInt32(dtKpi.Rows[0]["ApprovedCount"]) : 0;
            decimal totalCharges = dtKpi.Rows.Count > 0 ? Convert.ToDecimal(dtKpi.Rows[0]["TotalCharges"]) : 0m;
            decimal totalPayments = dtKpi.Rows.Count > 0 ? Convert.ToDecimal(dtKpi.Rows[0]["TotalPayments"]) : 0m;

            lblKpiBatches.Text = batchCount.ToString("N0");
            lblKpiBatchesSub.Text = pendingCount + " Pending | " + approvedCount + " Approved";
            lblKpiTotalCharges.Text = totalCharges.ToString("N2");
            lblKpiTotalPayments.Text = totalPayments.ToString("N2");

            // Over-limit Telephone lines
            DataTable dtOver = QueryTable(@"
SELECT CONVERT(VARCHAR(10), h.PaymentDate, 103) AS PaymentDateStr,
       i.LocationName,
       CASE WHEN NULLIF(LTRIM(RTRIM(i.MeterReading)), '') IS NOT NULL THEN i.MeterReading + N' (' + i.AccountNumber + N')' ELSE i.AccountNumber END AS AccountOrPhone,
       r.MaxUsageAmount,
       i.NetMonthlyCharge,
       (i.NetMonthlyCharge - r.MaxUsageAmount) AS ExcessAmount
FROM dbo.Bill_Payment_Items i
INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
INNER JOIN dbo.Bill_Registrations r ON i.BillRegID = r.BillRegID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID " + baseWhere + @"
  AND t.TypeName LIKE N'%Telephone%'
  AND r.MaxUsageAmount IS NOT NULL
  AND r.MaxUsageAmount > 0
  AND i.NetMonthlyCharge > r.MaxUsageAmount
ORDER BY (i.NetMonthlyCharge - r.MaxUsageAmount) DESC", freshParams());

            lblKpiExceptions.Text = dtOver.Rows.Count.ToString("N0");
            lblKpiOutstandingSub.Text = dtOver.Rows.Count == 1 ? "1 line over Max Limit" : dtOver.Rows.Count + " lines over Max Limit";

            var dtOverBind = new DataTable();
            dtOverBind.Columns.Add("PaymentDateStr");
            dtOverBind.Columns.Add("LocationName");
            dtOverBind.Columns.Add("AccountOrPhone");
            dtOverBind.Columns.Add("MaxLimitStr");
            dtOverBind.Columns.Add("ChargeStr");
            dtOverBind.Columns.Add("ExcessStr");
            foreach (DataRow r in dtOver.Rows)
            {
                dtOverBind.Rows.Add(
                    Convert.ToString(r["PaymentDateStr"]),
                    Convert.ToString(r["LocationName"]),
                    Convert.ToString(r["AccountOrPhone"]),
                    Convert.ToDecimal(r["MaxUsageAmount"]).ToString("N2"),
                    Convert.ToDecimal(r["NetMonthlyCharge"]).ToString("N2"),
                    Convert.ToDecimal(r["ExcessAmount"]).ToString("N2"));
            }
            gvOverLimit.DataSource = dtOverBind;
            gvOverLimit.DataBind();

            // Monthly trend chart (SVG)
            DataTable dtMonthly = QueryTable(@"
SELECT YEAR(h.PaymentDate) AS Yr,
       MONTH(h.PaymentDate) AS Mo,
       CONVERT(CHAR(7), h.PaymentDate, 120) AS MonthKey,
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS ChargesAmt,
       ISNULL(SUM(i.PaymentsAmount), 0) AS PaidAmt
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID " + baseWhere + @"
GROUP BY YEAR(h.PaymentDate), MONTH(h.PaymentDate), CONVERT(CHAR(7), h.PaymentDate, 120)
ORDER BY Yr, Mo", freshParams());
            litMonthlyTrendChart.Text = RenderMonthlyTrendSvg(dtMonthly);

            // Spend by Bill Type
            DataTable dtByType = QueryTable(@"
SELECT t.TypeName,
       COUNT(DISTINCT h.PaymentBatchID) AS Batches,
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS TotalAmt
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID " + baseWhere + @"
GROUP BY t.TypeName
ORDER BY TotalAmt DESC", freshParams());
            litTypeBreakdown.Text = RenderHorizontalBars(dtByType, "TypeName", "TotalAmt", "Batches", new[] { "#135a7c", "#0d9488", "#d97706", "#4f46e5", "#0284c7" }, "batches");

            // Top Locations
            DataTable dtByLoc = QueryTable(@"
SELECT TOP 8 i.LocationName,
       COUNT(i.PaymentItemID) AS LineItems,
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS TotalAmt
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID " + baseWhere + @"
GROUP BY i.LocationName
ORDER BY TotalAmt DESC", freshParams());
            litLocationBreakdown.Text = RenderHorizontalBars(dtByLoc, "LocationName", "TotalAmt", "LineItems", new[] { "#0d3b66", "#1d7ca8", "#0d9488", "#6f42c1", "#b45309" }, "entries");

            // Approval Status breakdown
            DataTable dtByStatus = QueryTable(@"
SELECT ISNULL(h.ApprovalStatus, N'Pending') AS ApprovalStatus,
       COUNT(DISTINCT h.PaymentBatchID) AS Batches,
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS TotalAmt
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID " + baseWhere + @"
GROUP BY ISNULL(h.ApprovalStatus, N'Pending')
ORDER BY TotalAmt DESC", freshParams());
            litApprovalBreakdown.Text = RenderStatusBreakdown(dtByStatus);

            // Recent Batches
            DataTable dtRecent = QueryTable(@"
SELECT DISTINCT TOP 10 h.PaymentBatchID,
       CONVERT(VARCHAR(10), h.PaymentDate, 103) AS PaymentDateStr,
       ISNULL(NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), ''), N'-') AS MasterInvoiceNo,
       (t.TypeName + N' - ' + s.SubCategoryName) AS CategoryDisplay,
       h.TotalNetCharge,
       ISNULL(h.ApprovalStatus, N'Pending') AS ApprovalStatus,
       h.PaymentDate
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID " + baseWhere + @"
ORDER BY h.PaymentBatchID DESC", freshParams());
            var dtRecentBind = new DataTable();
            dtRecentBind.Columns.Add("PaymentBatchID");
            dtRecentBind.Columns.Add("PaymentDateStr");
            dtRecentBind.Columns.Add("MasterInvoiceNo");
            dtRecentBind.Columns.Add("CategoryDisplay");
            dtRecentBind.Columns.Add("TotalChargesStr");
            dtRecentBind.Columns.Add("ApprovalStatus");
            foreach (DataRow r in dtRecent.Rows)
            {
                dtRecentBind.Rows.Add(
                    Convert.ToString(r["PaymentBatchID"]),
                    Convert.ToString(r["PaymentDateStr"]),
                    Convert.ToString(r["MasterInvoiceNo"]),
                    Convert.ToString(r["CategoryDisplay"]),
                    Convert.ToDecimal(r["TotalNetCharge"]).ToString("N2"),
                    Convert.ToString(r["ApprovalStatus"]));
            }
            gvRecentBatches.DataSource = dtRecentBind;
            gvRecentBatches.DataBind();
        }

        private string RenderMonthlyTrendSvg(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return "<p class=\"text-muted mb-0\">No payment records found in the selected date range.</p>";

            decimal maxVal = 0m;
            foreach (DataRow r in dt.Rows)
            {
                decimal c = Convert.ToDecimal(r["ChargesAmt"]);
                decimal p = Convert.ToDecimal(r["PaidAmt"]);
                if (c > maxVal) maxVal = c;
                if (p > maxVal) maxVal = p;
            }
            if (maxVal <= 0m) maxVal = 1m;

            int count = dt.Rows.Count;
            int groupWidth = Math.Max(68, 520 / Math.Max(1, count));
            int svgWidth = Math.Max(540, count * groupWidth + 70);
            int chartHeight = 200;
            int topPad = 24;
            int leftPad = 56;
            int barWidth = Math.Min(22, Math.Max(12, (groupWidth - 20) / 2));

            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"d-flex justify-content-end small mb-2\"><span class=\"mr-3\"><span style=\"display:inline-block;width:12px;height:12px;background:#135a7c;border-radius:2px;margin-right:4px;\"></span>Charges</span><span><span style=\"display:inline-block;width:12px;height:12px;background:#0d9488;border-radius:2px;margin-right:4px;\"></span>Payments</span></div>");
            sb.AppendFormat("<svg viewBox=\"0 0 {0} {1}\" style=\"width:100%;max-height:260px;min-width:{0}px;\" role=\"img\" aria-label=\"Monthly Expenditure vs Payment Chart\">", svgWidth, chartHeight + 52);

            for (int g = 0; g <= 4; g++)
            {
                int y = topPad + (int)(chartHeight * (1.0 - g / 4.0));
                decimal tickVal = maxVal * g / 4m;
                sb.AppendFormat("<line x1=\"{0}\" y1=\"{1}\" x2=\"{2}\" y2=\"{1}\" stroke=\"#e2e8f0\" stroke-width=\"1\" />", leftPad, y, svgWidth - 15);
                sb.AppendFormat("<text x=\"{0}\" y=\"{1}\" text-anchor=\"end\" font-size=\"10\" fill=\"#64748b\">{2}</text>", leftPad - 6, y + 3, FormatShortMoney(tickVal));
            }

            int idx = 0;
            foreach (DataRow r in dt.Rows)
            {
                string mKey = Convert.ToString(r["MonthKey"]);
                decimal chg = Convert.ToDecimal(r["ChargesAmt"]);
                decimal pay = Convert.ToDecimal(r["PaidAmt"]);

                int hChg = (int)Math.Round((double)(chg / maxVal) * chartHeight);
                int hPay = (int)Math.Round((double)(pay / maxVal) * chartHeight);
                int gx = leftPad + 16 + idx * groupWidth;
                int yChg = topPad + chartHeight - hChg;
                int yPay = topPad + chartHeight - hPay;

                sb.AppendFormat("<rect x=\"{0}\" y=\"{1}\" width=\"{2}\" height=\"{3}\" rx=\"3\" fill=\"#135a7c\"><title>{4} Charges: Rs. {5:N2}</title></rect>",
                    gx, yChg, barWidth, Math.Max(2, hChg), Server.HtmlEncode(mKey), chg);
                sb.AppendFormat("<rect x=\"{0}\" y=\"{1}\" width=\"{2}\" height=\"{3}\" rx=\"3\" fill=\"#0d9488\"><title>{4} Payments: Rs. {5:N2}</title></rect>",
                    gx + barWidth + 4, yPay, barWidth, Math.Max(2, hPay), Server.HtmlEncode(mKey), pay);
                sb.AppendFormat("<text x=\"{0}\" y=\"{1}\" text-anchor=\"middle\" font-size=\"10\" font-weight=\"600\" fill=\"#334155\">{2}</text>",
                    gx + barWidth + 2, topPad + chartHeight + 16, Server.HtmlEncode(mKey));
                idx++;
            }

            sb.Append("</svg>");
            return sb.ToString();
        }

        private string FormatShortMoney(decimal val)
        {
            if (val >= 1000000m) return (val / 1000000m).ToString("0.0") + "M";
            if (val >= 1000m) return (val / 1000m).ToString("0") + "K";
            return val.ToString("0");
        }

        private string RenderHorizontalBars(DataTable dt, string labelCol, string amountCol, string countCol, string[] palette, string countUnit)
        {
            if (dt.Rows.Count == 0)
                return "<p class=\"text-muted mb-0\">No data found for selected filters.</p>";

            decimal grandTotal = 0m;
            decimal maxAmt = 0m;
            foreach (DataRow r in dt.Rows)
            {
                decimal amt = Convert.ToDecimal(r[amountCol]);
                grandTotal += amt;
                if (amt > maxAmt) maxAmt = amt;
            }
            if (maxAmt <= 0m) maxAmt = 1m;
            if (grandTotal <= 0m) grandTotal = 1m;

            var sb = new StringBuilder();
            int i = 0;
            foreach (DataRow r in dt.Rows)
            {
                string label = Convert.ToString(r[labelCol]);
                decimal amt = Convert.ToDecimal(r[amountCol]);
                int cnt = Convert.ToInt32(r[countCol]);
                double barPct = Math.Min(100.0, Math.Max(2.0, (double)(amt / maxAmt) * 100.0));
                double sharePct = (double)(amt / grandTotal) * 100.0;
                string color = palette[i % palette.Length];

                sb.Append("<div class=\"mb-3\">");
                sb.Append("<div class=\"d-flex justify-content-between align-items-center small mb-1\">");
                sb.AppendFormat("<span class=\"font-weight-bold text-dark\">{0} <span class=\"text-muted font-weight-normal\">({1} {2})</span></span>",
                    Server.HtmlEncode(label), cnt, Server.HtmlEncode(countUnit));
                sb.AppendFormat("<span class=\"font-weight-bold\">Rs. {0:N2} <span class=\"text-muted\">({1:0.0}%)</span></span>", amt, sharePct);
                sb.Append("</div>");
                sb.Append("<div class=\"bar-track\">");
                sb.AppendFormat("<div class=\"bar-fill\" style=\"width:{0:0.0}%;background:{1};\"></div>", barPct, color);
                sb.Append("</div></div>");
                i++;
            }
            return sb.ToString();
        }

        private string RenderStatusBreakdown(DataTable dt)
        {
            if (dt.Rows.Count == 0)
                return "<p class=\"text-muted mb-0\">No approval data found for selected filters.</p>";

            decimal totalAmt = 0m;
            int totalBatches = 0;
            foreach (DataRow r in dt.Rows)
            {
                totalAmt += Convert.ToDecimal(r["TotalAmt"]);
                totalBatches += Convert.ToInt32(r["Batches"]);
            }
            if (totalBatches <= 0) totalBatches = 1;

            var sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                string st = Convert.ToString(r["ApprovalStatus"]);
                int cnt = Convert.ToInt32(r["Batches"]);
                decimal amt = Convert.ToDecimal(r["TotalAmt"]);
                double pct = (double)cnt / totalBatches * 100.0;
                string color = string.Equals(st, "Approved", StringComparison.OrdinalIgnoreCase) ? "#16a34a"
                             : string.Equals(st, "Rejected", StringComparison.OrdinalIgnoreCase) ? "#dc2626" : "#d97706";

                sb.Append("<div class=\"mb-3\">");
                sb.Append("<div class=\"d-flex justify-content-between align-items-center small mb-1\">");
                sb.AppendFormat("<span class=\"font-weight-bold\">{0} <span class=\"text-muted font-weight-normal\">({1} batches | {2:0.0}%)</span></span>",
                    Server.HtmlEncode(st), cnt, pct);
                sb.AppendFormat("<span class=\"font-weight-bold\">Rs. {0:N2}</span>", amt);
                sb.Append("</div>");
                sb.Append("<div class=\"bar-track\">");
                sb.AppendFormat("<div class=\"bar-fill\" style=\"width:{0:0.0}%;background:{1};\"></div>", Math.Max(3.0, pct), color);
                sb.Append("</div></div>");
            }
            return sb.ToString();
        }
    }
}
