using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace CG_Dashboard
{
    public partial class Bill_Reports : Page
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

            if (!AccessControlService.HasAccess("Bill_Reports.aspx"))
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

                lnkOpenDashboard.Visible = PermissionManager.CanAccessUrlForCurrentUser("Bill_Analysis_Dashboard.aspx");

                SetDefaultDates();
                LoadFilterDropdowns();
                BindReportPreview();
            }
        }

        private void SetDefaultDates()
        {
            DateTime today = DateTime.Today;
            txtFromDate.Text = new DateTime(today.Year, 1, 1).ToString("yyyy-MM-dd");
            txtToDate.Text = today.ToString("yyyy-MM-dd");
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success shadow-sm mb-3 no-print" : "alert alert-danger shadow-sm mb-3 no-print";
            lblStatus.Text = Server.HtmlEncode(message);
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
            ddlFilterType.Items.Add(new System.Web.UI.WebControls.ListItem("-- All Types --", ""));
            if (TableExists("dbo.Bill_Types"))
            {
                DataTable dtTypes = QueryTable("SELECT BillTypeID, TypeName FROM dbo.Bill_Types WHERE IsActive = 1 ORDER BY TypeName");
                foreach (DataRow r in dtTypes.Rows)
                    ddlFilterType.Items.Add(new System.Web.UI.WebControls.ListItem(Convert.ToString(r["TypeName"]), Convert.ToString(r["BillTypeID"])));
            }

            LoadSubCategoryFilter();

            ddlFilterLocation.Items.Clear();
            ddlFilterLocation.Items.Add(new System.Web.UI.WebControls.ListItem("-- All Locations --", ""));
            if (TableExists("dbo.Bill_Locations"))
            {
                DataTable dtLocs = QueryTable("SELECT LocationName FROM dbo.Bill_Locations WHERE IsActive = 1 ORDER BY LocationName");
                foreach (DataRow r in dtLocs.Rows)
                {
                    string loc = Convert.ToString(r["LocationName"]);
                    ddlFilterLocation.Items.Add(new System.Web.UI.WebControls.ListItem(loc, loc));
                }
            }
        }

        private void LoadSubCategoryFilter()
        {
            ddlFilterSubCategory.Items.Clear();
            ddlFilterSubCategory.Items.Add(new System.Web.UI.WebControls.ListItem("-- All Sub Categories --", ""));
            if (!TableExists("dbo.Bill_SubCategories")) return;

            int tid;
            bool hasType = int.TryParse(ddlFilterType.SelectedValue, out tid);
            string sql = hasType
                ? "SELECT SubCategoryID, SubCategoryName FROM dbo.Bill_SubCategories WHERE IsActive = 1 AND BillTypeID = @tid ORDER BY SubCategoryName"
                : "SELECT SubCategoryID, SubCategoryName FROM dbo.Bill_SubCategories WHERE IsActive = 1 ORDER BY SubCategoryName";
            DataTable dt = hasType
                ? QueryTable(sql, new SqlParameter("@tid", tid))
                : QueryTable(sql);
            foreach (DataRow r in dt.Rows)
                ddlFilterSubCategory.Items.Add(new System.Web.UI.WebControls.ListItem(Convert.ToString(r["SubCategoryName"]), Convert.ToString(r["SubCategoryID"])));
        }

        protected void ddlFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategoryFilter();
        }

        protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindReportPreview();
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            pnlStatus.Visible = false;
            BindReportPreview();
        }

        private DataTable BuildSelectedReportData(out string reportTitle, out string reportSubtitle, out string[] numericColumns)
        {
            string repType = ddlReportType.SelectedValue ?? "PaymentSummary";
            DateTime tmp;
            DateTime? fromDt = DateTime.TryParseExact(txtFromDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmp) ? (DateTime?)tmp : null;
            DateTime? toDt = DateTime.TryParseExact(txtToDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmp) ? (DateTime?)tmp : null;
            int tid, sid;
            int? typeId = int.TryParse(ddlFilterType.SelectedValue, out tid) ? (int?)tid : null;
            int? subId = int.TryParse(ddlFilterSubCategory.SelectedValue, out sid) ? (int?)sid : null;
            string locName = string.IsNullOrWhiteSpace(ddlFilterLocation.SelectedValue) ? null : ddlFilterLocation.SelectedValue.Trim();
            string status = string.IsNullOrWhiteSpace(ddlFilterStatus.SelectedValue) ? "All" : ddlFilterStatus.SelectedValue;

            reportSubtitle = string.Format("Period: {0} to {1} | Type: {2} | Location: {3} | Status: {4}",
                fromDt.HasValue ? fromDt.Value.ToString("dd/MM/yyyy") : "All",
                toDt.HasValue ? toDt.Value.ToString("dd/MM/yyyy") : "All",
                ddlFilterType.SelectedItem != null ? ddlFilterType.SelectedItem.Text : "All",
                ddlFilterLocation.SelectedItem != null ? ddlFilterLocation.SelectedItem.Text : "All",
                status);

            Func<SqlParameter[]> makeParams = () => new[]
            {
                new SqlParameter("@fromDate", fromDt.HasValue ? (object)fromDt.Value.Date : DBNull.Value),
                new SqlParameter("@toDate", toDt.HasValue ? (object)toDt.Value.Date : DBNull.Value),
                new SqlParameter("@typeId", typeId.HasValue ? (object)typeId.Value : DBNull.Value),
                new SqlParameter("@subId", subId.HasValue ? (object)subId.Value : DBNull.Value),
                new SqlParameter("@locName", (object)locName ?? DBNull.Value),
                new SqlParameter("@status", status)
            };

            if (!TableExists("dbo.Bill_Registrations"))
            {
                reportTitle = "Bill Report";
                numericColumns = new string[0];
                return new DataTable();
            }

            if (repType == "DetailedLedger")
            {
                reportTitle = "Detailed Itemized Bill Ledger";
                numericColumns = new[] { "Opening Balance", "Charges", "Tax", "Total Charges", "Payments", "Payment Due" };
                if (!TableExists("dbo.Bill_Payment_Headers") || !TableExists("dbo.Bill_Payment_Items"))
                    return new DataTable();

                return QueryTable(@"
SELECT h.PaymentBatchID AS [Batch #],
       CONVERT(VARCHAR(10), h.PaymentDate, 103) AS [Payment Date],
       ISNULL(NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), N''), N'-') AS [Invoice No],
       t.TypeName AS [Bill Type],
       s.SubCategoryName AS [Sub Category],
       i.LocationName AS [Location],
       i.AccountNumber AS [Account No],
       ISNULL(NULLIF(LTRIM(RTRIM(i.MeterReading)), N''), N'-') AS [Phone / Reading],
       ISNULL(NULLIF(LTRIM(RTRIM(i.BillMonth)), N''), ISNULL(h.BillPeriod, N'-')) AS [Bill Period],
       i.OpeningBalance AS [Opening Balance],
       CASE WHEN h.FormatType = N'EDL' THEN i.ElectricityCharge ELSE i.MonthlyCharges END AS [Charges],
       i.TaxAmount AS [Tax],
       i.NetMonthlyCharge AS [Total Charges],
       i.PaymentsAmount AS [Payments],
       i.PaymentDue AS [Payment Due],
       ISNULL(h.ApprovalStatus, N'Pending') AS [Approval Status]
FROM dbo.Bill_Payment_Items i
INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
WHERE (@fromDate IS NULL OR h.PaymentDate >= @fromDate)
  AND (@toDate IS NULL OR h.PaymentDate <= @toDate)
  AND (@typeId IS NULL OR h.BillTypeID = @typeId)
  AND (@subId IS NULL OR h.SubCategoryID = @subId)
  AND (@locName IS NULL OR i.LocationName = @locName)
  AND (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)
ORDER BY h.PaymentDate DESC, h.PaymentBatchID DESC, i.SerialNo ASC", makeParams());
            }
            if (repType == "LocationCategory")
            {
                reportTitle = "Location & Category Spend Summary";
                numericColumns = new[] { "Batches", "Line Entries", "Total Charges", "Total Tax", "Total Paid" };
                if (!TableExists("dbo.Bill_Payment_Headers") || !TableExists("dbo.Bill_Payment_Items"))
                    return new DataTable();

                return QueryTable(@"
SELECT i.LocationName AS [Location],
       t.TypeName AS [Bill Type],
       s.SubCategoryName AS [Sub Category],
       COUNT(DISTINCT h.PaymentBatchID) AS [Batches],
       COUNT(i.PaymentItemID) AS [Line Entries],
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS [Total Charges],
       ISNULL(SUM(i.TaxAmount), 0) AS [Total Tax],
       ISNULL(SUM(i.PaymentsAmount), 0) AS [Total Paid]
FROM dbo.Bill_Payment_Items i
INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
WHERE (@fromDate IS NULL OR h.PaymentDate >= @fromDate)
  AND (@toDate IS NULL OR h.PaymentDate <= @toDate)
  AND (@typeId IS NULL OR h.BillTypeID = @typeId)
  AND (@subId IS NULL OR h.SubCategoryID = @subId)
  AND (@locName IS NULL OR i.LocationName = @locName)
  AND (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)
GROUP BY i.LocationName, t.TypeName, s.SubCategoryName
ORDER BY [Total Charges] DESC, i.LocationName", makeParams());
            }
            if (repType == "TelUsage")
            {
                reportTitle = "Telephone Usage vs Max Usage Limit Report";
                numericColumns = new[] { "Max Limit (Rs.)", "Charges", "Tax", "Total Charges", "Total Payment", "Excess Over Limit" };
                if (!TableExists("dbo.Bill_Payment_Headers") || !TableExists("dbo.Bill_Payment_Items"))
                    return new DataTable();

                return QueryTable(@"
SELECT CONVERT(VARCHAR(10), h.PaymentDate, 103) AS [Payment Date],
       ISNULL(NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), N''), N'-') AS [Invoice No],
       i.LocationName AS [Location],
       ISNULL(NULLIF(LTRIM(RTRIM(r.PhoneNumber)), N''), ISNULL(i.MeterReading, N'-')) AS [Phone Number],
       i.AccountNumber AS [Account No],
       ISNULL(r.EndUser, N'-') AS [End User],
       ISNULL(r.MaxUsageAmount, 0) AS [Max Limit (Rs.)],
       i.MonthlyCharges AS [Charges],
       i.TaxAmount AS [Tax],
       i.NetMonthlyCharge AS [Total Charges],
       i.PaymentsAmount AS [Total Payment],
       CASE WHEN r.MaxUsageAmount IS NOT NULL AND r.MaxUsageAmount > 0 AND i.NetMonthlyCharge > r.MaxUsageAmount
            THEN (i.NetMonthlyCharge - r.MaxUsageAmount)
            ELSE 0 END AS [Excess Over Limit],
       CASE WHEN r.MaxUsageAmount IS NOT NULL AND r.MaxUsageAmount > 0 AND i.NetMonthlyCharge > r.MaxUsageAmount
            THEN N'OVER LIMIT' ELSE N'Within Limit' END AS [Limit Status]
FROM dbo.Bill_Payment_Items i
INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
INNER JOIN dbo.Bill_Registrations r ON i.BillRegID = r.BillRegID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
WHERE t.TypeName LIKE N'%Telephone%'
  AND (@fromDate IS NULL OR h.PaymentDate >= @fromDate)
  AND (@toDate IS NULL OR h.PaymentDate <= @toDate)
  AND (@subId IS NULL OR h.SubCategoryID = @subId)
  AND (@locName IS NULL OR i.LocationName = @locName)
  AND (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)
ORDER BY [Excess Over Limit] DESC, h.PaymentDate DESC", makeParams());
            }
            if (repType == "RegisteredDirectory")
            {
                reportTitle = "Registered Bills & Approval Authority Directory";
                numericColumns = new[] { "Max Usage Limit" };
                return QueryTable(@"
SELECT r.BillRegID AS [ID],
       ISNULL(l.LocationName, r.StationName) AS [Location],
       t.TypeName AS [Bill Type],
       s.SubCategoryName AS [Sub Category],
       r.AccountNumber AS [Account No],
       ISNULL(NULLIF(LTRIM(RTRIM(r.PhoneNumber)), N''), N'-') AS [Phone Number],
       ISNULL(NULLIF(LTRIM(RTRIM(r.EndUser)), N''), N'-') AS [End User],
       ISNULL(NULLIF(LTRIM(RTRIM(r.CertifyingOfficer)), N''), N'-') AS [Certifying Officer],
       r.BillingCycle AS [Cycle],
       ISNULL(r.MaxUsageAmount, 0) AS [Max Usage Limit],
       CASE WHEN r.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS [Status]
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
INNER JOIN dbo.Bill_Types t ON r.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON r.SubCategoryID = s.SubCategoryID
WHERE (@typeId IS NULL OR r.BillTypeID = @typeId)
  AND (@subId IS NULL OR r.SubCategoryID = @subId)
  AND (@locName IS NULL OR ISNULL(l.LocationName, r.StationName) = @locName)
ORDER BY [Location], [Bill Type], [Sub Category], [Account No]", makeParams());
            }

            // Default: PaymentSummary
            reportTitle = "Bill Payment Summary Report";
            numericColumns = new[] { "Total Charges", "Total Paid", "Total Due" };
            if (!TableExists("dbo.Bill_Payment_Headers") || !TableExists("dbo.Bill_Payment_Items"))
                return new DataTable();

            return QueryTable(@"
SELECT h.PaymentBatchID AS [Batch #],
       CONVERT(VARCHAR(10), h.PaymentDate, 103) AS [Payment Date],
       h.PaymentMode AS [Mode],
       h.FormatType AS [Format],
       ISNULL(NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), N''), N'-') AS [Invoice No],
       t.TypeName AS [Bill Type],
       s.SubCategoryName AS [Sub Category],
       ISNULL(NULLIF(LTRIM(RTRIM(h.BillPeriod)), N''), N'-') AS [Bill Period],
       COUNT(i.PaymentItemID) AS [Items],
       ISNULL(SUM(i.NetMonthlyCharge), 0) AS [Total Charges],
       ISNULL(SUM(i.PaymentsAmount), 0) AS [Total Paid],
       h.TotalPaymentDue AS [Total Due],
       ISNULL(h.ApprovalStatus, N'Pending') AS [Approval Status],
       ISNULL(NULLIF(LTRIM(RTRIM(h.ApprovedBy)), N''), N'-') AS [Approved By],
       ISNULL(h.CreatedBy, N'-') AS [Entered By]
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Payment_Items i ON h.PaymentBatchID = i.PaymentBatchID
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
WHERE (@fromDate IS NULL OR h.PaymentDate >= @fromDate)
  AND (@toDate IS NULL OR h.PaymentDate <= @toDate)
  AND (@typeId IS NULL OR h.BillTypeID = @typeId)
  AND (@subId IS NULL OR h.SubCategoryID = @subId)
  AND (@locName IS NULL OR i.LocationName = @locName)
  AND (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)
GROUP BY h.PaymentBatchID, h.PaymentDate, h.PaymentMode, h.FormatType, h.MasterInvoiceNo,
         t.TypeName, s.SubCategoryName, h.BillPeriod, h.TotalPaymentDue, h.ApprovalStatus,
         h.ApprovedBy, h.CreatedBy
ORDER BY h.PaymentBatchID DESC", makeParams());
        }

        private void BindReportPreview()
        {
            string title, subtitle;
            string[] numericCols;
            DataTable dt = BuildSelectedReportData(out title, out subtitle, out numericCols);

            lblReportHeading.Text = Server.HtmlEncode(title);
            lblReportMeta.Text = Server.HtmlEncode(subtitle);
            lblRowCount.Text = dt.Rows.Count + (dt.Rows.Count == 1 ? " row" : " rows");

            DataTable displayDt = dt.Copy();
            var numericSet = new HashSet<string>(numericCols, StringComparer.OrdinalIgnoreCase);

            // Convert decimal columns to formatted strings in display clone for crisp N2 display
            var formattedCols = new List<string>();
            foreach (DataColumn col in dt.Columns)
            {
                if (numericSet.Contains(col.ColumnName) && (col.DataType == typeof(decimal) || col.DataType == typeof(double)))
                    formattedCols.Add(col.ColumnName);
            }

            if (formattedCols.Count > 0)
            {
                var strDt = new DataTable();
                foreach (DataColumn c in dt.Columns)
                    strDt.Columns.Add(c.ColumnName, typeof(string));

                foreach (DataRow r in dt.Rows)
                {
                    var nr = strDt.NewRow();
                    foreach (DataColumn c in dt.Columns)
                    {
                        if (r[c] == DBNull.Value)
                            nr[c.ColumnName] = "-";
                        else if (numericSet.Contains(c.ColumnName) && (c.DataType == typeof(decimal) || c.DataType == typeof(double)))
                            nr[c.ColumnName] = Convert.ToDecimal(r[c]).ToString("N2");
                        else
                            nr[c.ColumnName] = Convert.ToString(r[c]);
                    }
                    strDt.Rows.Add(nr);
                }
                displayDt = strDt;
            }

            gvReport.DataSource = displayDt;
            gvReport.DataBind();

            var summaryParts = new List<string>();
            foreach (string colName in formattedCols)
            {
                decimal sum = 0m;
                foreach (DataRow r in dt.Rows)
                {
                    if (r[colName] != DBNull.Value)
                        sum += Convert.ToDecimal(r[colName]);
                }
                summaryParts.Add(Server.HtmlEncode(colName) + ": Rs. " + sum.ToString("N2"));
            }

            pnlTotalsBar.Visible = dt.Rows.Count > 0 && summaryParts.Count > 0;
            lblTotalsSummary.Text = string.Join(" &nbsp;&nbsp;|&nbsp;&nbsp; ", summaryParts);
        }

        protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            e.Row.Attributes["data-rep-row"] = "1";
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            string title, subtitle;
            string[] numericCols;
            DataTable dt = BuildSelectedReportData(out title, out subtitle, out numericCols);
            if (dt.Rows.Count == 0)
            {
                ShowStatus("No rows available to export for the selected criteria.", false);
                return;
            }

            var numericSet = new HashSet<string>(numericCols, StringComparer.OrdinalIgnoreCase);
            ExcelPackage.License.SetNonCommercialOrganization("SLCG");
            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Report");
                int colCount = dt.Columns.Count;

                ws.Cells[1, 1, 1, colCount].Merge = true;
                ws.Cells[1, 1].Value = title.ToUpperInvariant();
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = 13;
                ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                ws.Cells[2, 1, 2, colCount].Merge = true;
                ws.Cells[2, 1].Value = subtitle;
                ws.Cells[2, 1].Style.Font.Italic = true;
                ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                int hdrRow = 4;
                for (int c = 0; c < colCount; c++)
                {
                    ws.Cells[hdrRow, c + 1].Value = dt.Columns[c].ColumnName;
                    ws.Cells[hdrRow, c + 1].Style.Font.Bold = true;
                    ws.Cells[hdrRow, c + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[hdrRow, c + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(13, 59, 102));
                    ws.Cells[hdrRow, c + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                int rowIdx = hdrRow;
                foreach (DataRow dr in dt.Rows)
                {
                    rowIdx++;
                    for (int c = 0; c < colCount; c++)
                    {
                        DataColumn col = dt.Columns[c];
                        if (dr[c] == DBNull.Value)
                        {
                            ws.Cells[rowIdx, c + 1].Value = "";
                        }
                        else if (col.DataType == typeof(decimal) || col.DataType == typeof(double))
                        {
                            ws.Cells[rowIdx, c + 1].Value = Convert.ToDecimal(dr[c]);
                            ws.Cells[rowIdx, c + 1].Style.Numberformat.Format = "#,##0.00";
                        }
                        else if (col.DataType == typeof(int) || col.DataType == typeof(long))
                        {
                            ws.Cells[rowIdx, c + 1].Value = Convert.ToInt64(dr[c]);
                        }
                        else
                        {
                            ws.Cells[rowIdx, c + 1].Value = Convert.ToString(dr[c]);
                        }
                    }
                }

                // Totals row
                int totalRow = rowIdx + 1;
                ws.Cells[totalRow, 1].Value = "TOTAL";
                ws.Cells[totalRow, 1].Style.Font.Bold = true;
                for (int c = 0; c < colCount; c++)
                {
                    DataColumn col = dt.Columns[c];
                    if (numericSet.Contains(col.ColumnName) && (col.DataType == typeof(decimal) || col.DataType == typeof(double) || col.DataType == typeof(int)))
                    {
                        decimal sum = 0m;
                        foreach (DataRow dr in dt.Rows)
                            if (dr[c] != DBNull.Value) sum += Convert.ToDecimal(dr[c]);
                        ws.Cells[totalRow, c + 1].Value = sum;
                        if (col.DataType == typeof(decimal) || col.DataType == typeof(double))
                            ws.Cells[totalRow, c + 1].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[totalRow, c + 1].Style.Font.Bold = true;
                    }
                }

                ws.Cells[hdrRow, 1, totalRow, colCount].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                ws.Cells[hdrRow, 1, totalRow, colCount].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                ws.Cells[hdrRow, 1, totalRow, colCount].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                ws.Cells[hdrRow, 1, totalRow, colCount].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                ws.Cells[1, 1, totalRow, colCount].AutoFitColumns();

                byte[] bytes = pkg.GetAsByteArray();
                string fileName = "Bill_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.BinaryWrite(bytes);
                Response.End();
            }
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            string title, subtitle;
            string[] numericCols;
            DataTable dt = BuildSelectedReportData(out title, out subtitle, out numericCols);
            if (dt.Rows.Count == 0)
            {
                ShowStatus("No rows available to export for the selected criteria.", false);
                return;
            }

            var numericSet = new HashSet<string>(numericCols, StringComparer.OrdinalIgnoreCase);

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4.Rotate(), 20f, 20f, 24f, 24f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);
                var subFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, new BaseColor(71, 85, 105));
                var thFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7, BaseColor.WHITE);
                var tdFont = FontFactory.GetFont(FontFactory.HELVETICA, 7, BaseColor.BLACK);
                var tdBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7, BaseColor.BLACK);

                var pTitle = new Paragraph(title, titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 3f };
                var pSub = new Paragraph(subtitle, subFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 10f };
                doc.Add(pTitle);
                doc.Add(pSub);

                int colCount = dt.Columns.Count;
                var tbl = new PdfPTable(colCount) { WidthPercentage = 100 };
                var hdrBg = new BaseColor(13, 59, 102);

                for (int c = 0; c < colCount; c++)
                {
                    var cell = new PdfPCell(new Phrase(dt.Columns[c].ColumnName, thFont))
                    {
                        BackgroundColor = hdrBg,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 4f
                    };
                    tbl.AddCell(cell);
                }

                foreach (DataRow dr in dt.Rows)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        DataColumn col = dt.Columns[c];
                        bool isDec = numericSet.Contains(col.ColumnName) && (col.DataType == typeof(decimal) || col.DataType == typeof(double));
                        string val = dr[c] == DBNull.Value
                            ? "-"
                            : (isDec ? Convert.ToDecimal(dr[c]).ToString("N2") : Convert.ToString(dr[c]));
                        var cell = new PdfPCell(new Phrase(val, tdFont))
                        {
                            Padding = 3.5f,
                            HorizontalAlignment = isDec ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT
                        };
                        tbl.AddCell(cell);
                    }
                }

                // Totals Row
                var totBg = new BaseColor(241, 245, 249);
                for (int c = 0; c < colCount; c++)
                {
                    DataColumn col = dt.Columns[c];
                    string val = "";
                    int align = Element.ALIGN_LEFT;
                    if (c == 0)
                        val = "TOTAL";
                    else if (numericSet.Contains(col.ColumnName) && (col.DataType == typeof(decimal) || col.DataType == typeof(double) || col.DataType == typeof(int)))
                    {
                        decimal sum = 0m;
                        foreach (DataRow dr in dt.Rows)
                            if (dr[c] != DBNull.Value) sum += Convert.ToDecimal(dr[c]);
                        val = (col.DataType == typeof(decimal) || col.DataType == typeof(double)) ? sum.ToString("N2") : sum.ToString("N0");
                        align = Element.ALIGN_RIGHT;
                    }
                    var cell = new PdfPCell(new Phrase(val, tdBold))
                    {
                        BackgroundColor = totBg,
                        Padding = 4f,
                        HorizontalAlignment = align
                    };
                    tbl.AddCell(cell);
                }

                doc.Add(tbl);
                doc.Close();

                byte[] bytes = ms.ToArray();
                string fileName = "Bill_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.BinaryWrite(bytes);
                Response.End();
            }
        }
    }
}
