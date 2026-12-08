using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace CG_Dashboard
{
    public partial class Bar_Reports : System.Web.UI.Page
    {
        private string GetReportPageMode()
        {
            string vm = ViewState["ReportPageMode"] as string;
            if (!string.IsNullOrEmpty(vm)) return vm.Trim().ToLowerInvariant();
            string qm = (Request.QueryString["mode"] ?? "").Trim().ToLowerInvariant();
            return qm;
        }

        private bool IsRecoverySaleMode()
        {
            return GetReportPageMode() == "recovery";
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
                string qMode = (Request.QueryString["mode"] ?? "").Trim().ToLowerInvariant();
                ViewState["ReportPageMode"] = qMode;
            }

            string pageMode = GetReportPageMode();
            string activeBar = BarDatabaseHelper.GetActiveBarSystem();
            bool recoveryMode = (pageMode == "recovery");
            bool canReports = PermissionManager.CanAccessUrlForCurrentUser("Bar_Reports.aspx?bar=" + activeBar);
            bool canAdminRecovery = recoveryMode && PermissionManager.CanAccessUrlForCurrentUser("Bar_Settlement_Recovery.aspx?bar=" + activeBar);
            if (!canReports && !canAdminRecovery)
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
                string monthFirstStr = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToString("yyyy-MM-dd");
                string todayStr = DateTime.Now.ToString("yyyy-MM-dd");
                txtRecoveryMonth.Text = currentMonth;
                txtDailyFromDate.Text = todayStr;
                txtDailyToDate.Text = todayStr;
                txtIndFromDate.Text = todayStr;
                txtIndToDate.Text = todayStr;
                txtAnaFromDate.Text = monthFirstStr;
                txtAnaToDate.Text = todayStr;
                txtUserLogFromDate.Text = todayStr;
                txtUserLogToDate.Text = todayStr;
                txtCrossMonth.Text = currentMonth;
                txtPLMonth.Text = currentMonth;

                UpdateUIForActiveSystem();
                LoadStationsDropdown();
                LoadStockCategoriesDropdown();
                if (pageMode == "hub")
                {
                    ShowReportsHub();
                }
                else if (pageMode == "daily")
                {
                    ShowDailyTransactionReportView();
                    LoadDailyTransactionReport();
                }
                else if (pageMode == "indconsumption")
                {
                    ShowIndConsumptionView();
                    LoadIndConsumptionRanking();
                }
                else if (pageMode == "analysis")
                {
                    ShowCommonAnalysisView();
                    LoadCommonBarAnalysis();
                }
                else if (pageMode == "stock")
                {
                    ShowStockReportView();
                    LoadStockReport();
                }
                else if (pageMode == "userlogs")
                {
                    ShowUserTransactionsView();
                    LoadUserTransactionsReport();
                }
                else if (pageMode == "recovery")
                {
                    LoadAvailableRecoveryMonthsDropdown();
                    SetActiveTab(1);
                    GenerateMonthlyRecoveryReport(false);
                }
                else
                {
                    SetActiveTab(2);
                    GenerateCrossAccount();
                }
            }
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";
            string pageMode = GetReportPageMode();
            bool recoveryMode = (pageMode == "recovery");
            bool hubMode = (pageMode == "hub");
            bool dailyMode = (pageMode == "daily");
            bool indMode = (pageMode == "indconsumption");
            bool anaMode = (pageMode == "analysis");
            bool stockMode = (pageMode == "stock");
            bool userLogMode = (pageMode == "userlogs");
            bool accountingMode = !recoveryMode && !hubMode && !dailyMode && !indMode && !anaMode && !stockMode && !userLogMode;
            string sysName = (activeSystem == BarDatabaseHelper.SystemSeniorSailors) ? "Senior Sailors' Bar" : "Officers' Bar";

            lblCurrentStation.Text = station;
            ulReportTabs.Visible = accountingMode;
            liTabMonthlyRecovery.Visible = false;
            hlBackToAdminFromRecovery.Visible = recoveryMode;
            hlBackToAdminFromRecovery.NavigateUrl = $"~/Bar_Settlement_Recovery.aspx?bar={activeSystem}&mode=admin";

            hlBackFromReportsHub.Visible = (activeSystem == BarDatabaseHelper.SystemOfficers);
            hlBackToReportsHub.Visible = dailyMode || indMode || anaMode || stockMode || userLogMode || accountingMode;
            hlBackToReportsHub.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=hub";
            hlGoDailyTransactionReport.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=daily";
            hlGoAccountReports.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=accounting";
            hlGoIndConsumptionRanking.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=indconsumption";
            hlGoCommonAnalysis.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=analysis";
            hlGoStockReport.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=stock";
            hlGoUserTransactions.NavigateUrl = $"~/Bar_Reports.aspx?bar={activeSystem}&mode=userlogs";

            if (hubMode)
            {
                lblPageTitle.Text = $"{sysName} - Report and Analysis";
                lblPageSubtitle.InnerText = "Choose Daily Transaction Report, Account Reports, Individual Consumption, Common Bar Analysis, Stock Report, or User Transactions";
            }
            else if (dailyMode)
            {
                lblPageTitle.Text = $"{sysName} - Daily Transaction Report";
                lblPageSubtitle.InnerText = "Inspect daily item sales, cost, profit & available stock along with recoveries, cash in/out & lost/damage";
            }
            else if (indMode)
            {
                lblPageTitle.Text = $"{sysName} - Individual Consumption";
                lblPageSubtitle.InnerText = "Analyze highest to lowest consumption by member and inspect item consumption details for any date or range";
            }
            else if (anaMode)
            {
                lblPageTitle.Text = $"{sysName} - Common Bar Analysis";
                lblPageSubtitle.InnerText = "Graphical decision support for item type mix, fast-moving items, sales trends, and stock reorder alerts";
            }
            else if (stockMode)
            {
                lblPageTitle.Text = $"{sysName} - Stock Report";
                lblPageSubtitle.InnerText = "View current live stock quantities, bottle equivalents, FIFO batch cost & selling values, and stock alerts";
            }
            else if (userLogMode)
            {
                lblPageTitle.Text = $"{sysName} - User Transactions";
                lblPageSubtitle.InnerText = "Inspect system user logs and operational activities across POS sales, purchases, approvals, recoveries, cash book, stock & audit logs";
            }
            else if (recoveryMode)
            {
                lblPageTitle.Text = $"{sysName} - Generate Monthly Recovery Sale";
                lblPageSubtitle.InnerText = "Generate monthly recovery & salary deduction statements, inspect previous months, print, export Excel, or void generated months";
            }
            else
            {
                lblPageTitle.Text = $"{sysName} - Account Reports";
                lblPageSubtitle.InnerText = "Generate monthly stock cross-accounts (CROSACOUNT), cashbook ledger & profit/loss statements";
            }
        }

        private void ShowReportsHub()
        {
            pnlReportsHub.Visible = true;
            pnlDailyTransactionReport.Visible = false;
            pnlIndConsumptionAnalysis.Visible = false;
            pnlCommonAnalysis.Visible = false;
            pnlStockReport.Visible = false;
            pnlUserTransactions.Visible = false;
            pnlMonthlyRecovery.Visible = false;
            pnlCrossAccount.Visible = false;
            pnlCashBook.Visible = false;
            pnlProfitLoss.Visible = false;
        }

        private void ShowDailyTransactionReportView()
        {
            pnlReportsHub.Visible = false;
            pnlDailyTransactionReport.Visible = true;
            pnlIndConsumptionAnalysis.Visible = false;
            pnlCommonAnalysis.Visible = false;
            pnlStockReport.Visible = false;
            pnlUserTransactions.Visible = false;
            pnlMonthlyRecovery.Visible = false;
            pnlCrossAccount.Visible = false;
            pnlCashBook.Visible = false;
            pnlProfitLoss.Visible = false;
        }

        private void ShowIndConsumptionView()
        {
            pnlReportsHub.Visible = false;
            pnlDailyTransactionReport.Visible = false;
            pnlIndConsumptionAnalysis.Visible = true;
            pnlCommonAnalysis.Visible = false;
            pnlStockReport.Visible = false;
            pnlUserTransactions.Visible = false;
            pnlMonthlyRecovery.Visible = false;
            pnlCrossAccount.Visible = false;
            pnlCashBook.Visible = false;
            pnlProfitLoss.Visible = false;
        }

        private void ShowCommonAnalysisView()
        {
            pnlReportsHub.Visible = false;
            pnlDailyTransactionReport.Visible = false;
            pnlIndConsumptionAnalysis.Visible = false;
            pnlCommonAnalysis.Visible = true;
            pnlStockReport.Visible = false;
            pnlUserTransactions.Visible = false;
            pnlMonthlyRecovery.Visible = false;
            pnlCrossAccount.Visible = false;
            pnlCashBook.Visible = false;
            pnlProfitLoss.Visible = false;
        }

        private void ShowStockReportView()
        {
            pnlReportsHub.Visible = false;
            pnlDailyTransactionReport.Visible = false;
            pnlIndConsumptionAnalysis.Visible = false;
            pnlCommonAnalysis.Visible = false;
            pnlStockReport.Visible = true;
            pnlUserTransactions.Visible = false;
            pnlMonthlyRecovery.Visible = false;
            pnlCrossAccount.Visible = false;
            pnlCashBook.Visible = false;
            pnlProfitLoss.Visible = false;
        }

        private void ShowUserTransactionsView()
        {
            pnlReportsHub.Visible = false;
            pnlDailyTransactionReport.Visible = false;
            pnlIndConsumptionAnalysis.Visible = false;
            pnlCommonAnalysis.Visible = false;
            pnlStockReport.Visible = false;
            pnlUserTransactions.Visible = true;
            pnlMonthlyRecovery.Visible = false;
            pnlCrossAccount.Visible = false;
            pnlCashBook.Visible = false;
            pnlProfitLoss.Visible = false;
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
            LoadStockCategoriesDropdown();
            string mode = GetReportPageMode();
            if (mode == "hub")
            {
                ShowReportsHub();
            }
            else if (mode == "daily" || pnlDailyTransactionReport.Visible)
            {
                ShowDailyTransactionReportView();
                LoadDailyTransactionReport();
            }
            else if (mode == "indconsumption" || pnlIndConsumptionAnalysis.Visible)
            {
                ShowIndConsumptionView();
                LoadIndConsumptionRanking();
            }
            else if (mode == "analysis" || pnlCommonAnalysis.Visible)
            {
                ShowCommonAnalysisView();
                LoadCommonBarAnalysis();
            }
            else if (mode == "stock" || pnlStockReport.Visible)
            {
                ShowStockReportView();
                LoadStockReport();
            }
            else if (mode == "userlogs" || pnlUserTransactions.Visible)
            {
                ShowUserTransactionsView();
                LoadUserTransactionsReport();
            }
            else if (mode == "recovery" || pnlMonthlyRecovery.Visible)
            {
                LoadAvailableRecoveryMonthsDropdown();
                GenerateMonthlyRecoveryReport(false);
            }
            else if (pnlCrossAccount.Visible) GenerateCrossAccount();
            else if (pnlCashBook.Visible) LoadCashBook();
            else if (pnlProfitLoss.Visible) CalculateProfitLoss();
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

                    ddlRecoveryStation.DataSource = dt;
                    ddlRecoveryStation.DataTextField = "StationName";
                    ddlRecoveryStation.DataValueField = "LocationID";
                    ddlRecoveryStation.DataBind();

                    ListItem liRec = ddlRecoveryStation.Items.FindByText(currStation);
                    if (liRec != null) ddlRecoveryStation.SelectedValue = liRec.Value;

                    string nic = Session["NIC_Number"] as string;
                    bool isAdminUser = PermissionManager.IsSuperAdminNic(nic) ||
                                       string.Equals(Session["User_type"] as string, "Admin", StringComparison.OrdinalIgnoreCase);
                    ddlRecoveryStation.Enabled = isAdminUser;

                    ddlDailyStation.Items.Clear();
                    if (isAdminUser)
                    {
                        ddlDailyStation.Items.Add(new ListItem("All Stations", "0"));
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        ddlDailyStation.Items.Add(new ListItem(row["StationName"].ToString(), row["LocationID"].ToString()));
                    }
                    ListItem liDaily = ddlDailyStation.Items.FindByText(currStation);
                    if (liDaily != null) ddlDailyStation.SelectedValue = liDaily.Value;
                    ddlDailyStation.Enabled = isAdminUser;

                    ddlIndStation.Items.Clear();
                    if (isAdminUser)
                    {
                        ddlIndStation.Items.Add(new ListItem("All Stations", "0"));
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        ddlIndStation.Items.Add(new ListItem(row["StationName"].ToString(), row["LocationID"].ToString()));
                    }
                    ListItem liInd = ddlIndStation.Items.FindByText(currStation);
                    if (liInd != null) ddlIndStation.SelectedValue = liInd.Value;
                    ddlIndStation.Enabled = isAdminUser;

                    ddlAnaStation.Items.Clear();
                    if (isAdminUser)
                    {
                        ddlAnaStation.Items.Add(new ListItem("All Stations", "0"));
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        ddlAnaStation.Items.Add(new ListItem(row["StationName"].ToString(), row["LocationID"].ToString()));
                    }
                    ListItem liAna = ddlAnaStation.Items.FindByText(currStation);
                    if (liAna != null) ddlAnaStation.SelectedValue = liAna.Value;
                    ddlAnaStation.Enabled = isAdminUser;

                    ddlStockStation.Items.Clear();
                    if (isAdminUser)
                    {
                        ddlStockStation.Items.Add(new ListItem("All Stations", "0"));
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        ddlStockStation.Items.Add(new ListItem(row["StationName"].ToString(), row["LocationID"].ToString()));
                    }
                    ListItem liStock = ddlStockStation.Items.FindByText(currStation);
                    if (liStock != null) ddlStockStation.SelectedValue = liStock.Value;
                    ddlStockStation.Enabled = isAdminUser;

                    ddlUserLogStation.Items.Clear();
                    if (isAdminUser)
                    {
                        ddlUserLogStation.Items.Add(new ListItem("All Stations", "0"));
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        ddlUserLogStation.Items.Add(new ListItem(row["StationName"].ToString(), row["LocationID"].ToString()));
                    }
                    ListItem liUserLog = ddlUserLogStation.Items.FindByText(currStation);
                    if (liUserLog != null) ddlUserLogStation.SelectedValue = liUserLog.Value;
                    ddlUserLogStation.Enabled = isAdminUser;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading stations: " + ex.Message, "danger");
            }
        }

        #region Navigation Tabs

        protected void tabBtnMonthlyRecovery_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            SetActiveTab(1);
            GenerateMonthlyRecoveryReport(false);
        }

        protected void tabBtnCrossAccount_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            SetActiveTab(2);
            GenerateCrossAccount();
        }

        protected void tabBtnCashBook_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            SetActiveTab(3);
            LoadCashBook();
        }

        protected void tabBtnProfitLoss_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            SetActiveTab(4);
            CalculateProfitLoss();
        }

        private void SetActiveTab(int tabIndex)
        {
            pnlReportsHub.Visible = false;
            pnlDailyTransactionReport.Visible = false;
            pnlIndConsumptionAnalysis.Visible = false;
            pnlCommonAnalysis.Visible = false;
            pnlStockReport.Visible = false;
            pnlUserTransactions.Visible = false;

            tabBtnMonthlyRecovery.CssClass = (tabIndex == 1) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnCrossAccount.CssClass = (tabIndex == 2) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnCashBook.CssClass = (tabIndex == 3) ? "nav-link active fw-bold" : "nav-link fw-bold";
            tabBtnProfitLoss.CssClass = (tabIndex == 4) ? "nav-link active fw-bold" : "nav-link fw-bold";

            pnlMonthlyRecovery.Visible = (tabIndex == 1);
            pnlCrossAccount.Visible = (tabIndex == 2);
            pnlCashBook.Visible = (tabIndex == 3);
            pnlProfitLoss.Visible = (tabIndex == 4);
        }

        #endregion

        #region Daily Transaction Report

        protected void btnLoadDailyTransactionReport_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadDailyTransactionReport();
        }

        protected void btnExportDailyTransactionsExcel_Click(object sender, EventArgs e)
        {
            LoadDailyTransactionReport();
            string fStr = (txtDailyFromDate.Text ?? DateTime.Now.ToString("yyyy-MM-dd")).Trim();
            string tStr = (txtDailyToDate.Text ?? DateTime.Now.ToString("yyyy-MM-dd")).Trim();
            ExportTwoGridsToExcel(
                gvDailyTransactionReport, "Sales & Profit",
                gvDailyOtherTransactions, "Other Transactions",
                $"Bar_Daily_Transactions_{fStr}_to_{tStr}.xlsx");
        }

        private void ExportTwoGridsToExcel(GridView gv1, string sheet1, GridView gv2, string sheet2, string fileName)
        {
            ExcelPackage.License.SetNonCommercialOrganization("Sri Lanka Coast Guard");

            using (ExcelPackage package = new ExcelPackage())
            {
                WriteGridSheet(package, gv1, sheet1);
                WriteGridSheet(package, gv2, sheet2);

                string safeName = Regex.Replace(fileName, "[^A-Za-z0-9_.-]", "_");
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=" + safeName);
                Response.BinaryWrite(package.GetAsByteArray());
                Response.Flush();
                Response.End();
            }
        }

        private static void WriteGridSheet(ExcelPackage package, GridView gv, string sheetTitle)
        {
            string safeSheet = Regex.Replace(string.IsNullOrWhiteSpace(sheetTitle) ? "Sheet" : sheetTitle, @"[\[\]\*\?:/\\]", " ").Trim();
            if (safeSheet.Length > 31) safeSheet = safeSheet.Substring(0, 31);
            if (string.IsNullOrEmpty(safeSheet)) safeSheet = "Sheet";

            var exportCols = new List<int>();
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                if (gv.Columns[i].Visible && gv.Columns[i] is BoundField) exportCols.Add(i);
            }

            ExcelWorksheet ws = package.Workbook.Worksheets.Add(safeSheet);
            for (int colIdx = 0; colIdx < exportCols.Count; colIdx++)
            {
                int srcIdx = exportCols[colIdx];
                var hCell = ws.Cells[1, colIdx + 1];
                hCell.Value = HttpUtility.HtmlDecode(gv.Columns[srcIdx].HeaderText ?? "").Trim();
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

            int excelRow = 2;
            foreach (GridViewRow row in gv.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                WriteGridRowToExcel(ws, gv, exportCols, row, excelRow, false);
                excelRow++;
            }

            if (gv.ShowFooter && gv.FooterRow != null && gv.FooterRow.Visible)
            {
                WriteGridRowToExcel(ws, gv, exportCols, gv.FooterRow, excelRow, true);
                excelRow++;
            }

            if (exportCols.Count > 0)
            {
                ws.Cells[1, 1, Math.Max(1, excelRow - 1), exportCols.Count].AutoFitColumns(10, 55);
            }
        }

        private static void WriteGridRowToExcel(ExcelWorksheet ws, GridView gv, List<int> exportCols, GridViewRow row, int excelRow, bool isFooter)
        {
            for (int colIdx = 0; colIdx < exportCols.Count; colIdx++)
            {
                int srcIdx = exportCols[colIdx];
                string rawText = HttpUtility.HtmlDecode(row.Cells[srcIdx].Text ?? "").Replace("\u00A0", " ").Trim();
                var cell = ws.Cells[excelRow, colIdx + 1];
                BoundField bf = gv.Columns[srcIdx] as BoundField;
                string colHeader = HttpUtility.HtmlDecode(gv.Columns[srcIdx].HeaderText ?? "");
                bool isDecimalCol = bf != null &&
                    ((bf.DataFormatString != null && (bf.DataFormatString.Contains("N2") || bf.DataFormatString.Contains("F2"))) ||
                     Regex.IsMatch(colHeader, @"(Amount|Recovery|Payment|Pending|Deduction|Balance|Cash|Total|Revenue|COGS|Profit|Cost|Sell|Qty|Stock|Rs\.)", RegexOptions.IgnoreCase));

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

                if (isFooter)
                {
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(226, 232, 240));
                }

                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.Top.Style = isFooter ? ExcelBorderStyle.Double : ExcelBorderStyle.Thin;
                cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }
        }

        private void LoadDailyTransactionReport()
        {
            DateTime fDate, tDate;
            if (!DateTime.TryParse((txtDailyFromDate.Text ?? "").Trim(), out fDate))
            {
                ShowAlert("Enter a valid From Date.", "warning");
                return;
            }
            if (!DateTime.TryParse((txtDailyToDate.Text ?? "").Trim(), out tDate) || tDate.Date < fDate.Date)
            {
                ShowAlert("Enter a valid To Date on or after From Date.", "warning");
                return;
            }
            DateTime tEnd = tDate.Date.AddDays(1);

            int locId = 0;
            if (ddlDailyStation.SelectedItem != null) int.TryParse(ddlDailyStation.SelectedValue, out locId);
            string typeFilter = (ddlDailyTransType.SelectedValue ?? "ALL").Trim();
            string search = (txtDailySearch.Text ?? "").Trim();

            bool includeSales = (typeFilter == "ALL" || typeFilter == "POS_ALL" || typeFilter == "MonthlyAccount" || typeFilter == "DirectCash");
            bool includeRecoveries = (typeFilter == "ALL" || typeFilter == "OTHER_ALL" || typeFilter == "Recovery");
            bool includeCashBook = (typeFilter == "ALL" || typeFilter == "OTHER_ALL" || typeFilter == "CashBook");
            bool includeDamageLoss = (typeFilter == "ALL" || typeFilter == "OTHER_ALL" || typeFilter == "DamageLoss");

            divDailySalesSection.Visible = includeSales;
            divDailyOtherSection.Visible = (includeRecoveries || includeCashBook || includeDamageLoss);

            try
            {
                DataTable dtSales = new DataTable();
                dtSales.Columns.Add("SellItem", typeof(string));
                dtSales.Columns.Add("ServingUnit", typeof(string));
                dtSales.Columns.Add("StationName", typeof(string));
                dtSales.Columns.Add("QtySold", typeof(decimal));
                dtSales.Columns.Add("AmountSell", typeof(decimal));
                dtSales.Columns.Add("AvailableStock", typeof(decimal));
                dtSales.Columns.Add("UnitCost", typeof(decimal));
                dtSales.Columns.Add("TotalCost", typeof(decimal));
                dtSales.Columns.Add("Profit", typeof(decimal));

                DataTable dtOther = new DataTable();
                dtOther.Columns.Add("TransDate", typeof(DateTime));
                dtOther.Columns.Add("StationName", typeof(string));
                dtOther.Columns.Add("TransCategory", typeof(string));
                dtOther.Columns.Add("ReferenceNo", typeof(string));
                dtOther.Columns.Add("PartyOrItem", typeof(string));
                dtOther.Columns.Add("Details", typeof(string));
                dtOther.Columns.Add("QtyDisplay", typeof(string));
                dtOther.Columns.Add("Amount", typeof(decimal));
                dtOther.Columns.Add("OperatorID", typeof(string));

                decimal sumAmountSell = 0, sumTotalCost = 0, sumProfit = 0, sumRecovery = 0, sumCashBookIn = 0, sumCashBookOut = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // SECTION 1: Daily Item Sales & Profit (Sell Item, Amount Sell, Available Stock, Unit Cost, Total Cost, Profit)
                    if (includeSales)
                    {
                        string salesTypeClause = "";
                        if (typeFilter == "MonthlyAccount") salesTypeClause = " AND h.CustomerType = 'MonthlyAccount'";
                        else if (typeFilter == "DirectCash") salesTypeClause = " AND h.CustomerType IN ('DirectCash', 'Visitor')";

                        string itemSalesSql = $@"
                            ;WITH sold AS (
                                SELECT h.LocationID,
                                       d.ItemID,
                                       SUM(d.Quantity) AS QtySold,
                                       SUM(CASE WHEN a.AllocationID IS NULL THEN d.SubTotal ELSE a.Quantity * a.UnitPrice END) AS AmountSell,
                                       SUM(CASE WHEN a.AllocationID IS NULL THEN d.Quantity * ISNULL(i.CurrentPurchasePrice, 0)
                                                WHEN pi.PurchaseItemID IS NOT NULL THEN a.Quantity * pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity, 0)
                                                WHEN i.SalesUnit = 'Tot' THEN a.Quantity * b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0)
                                                ELSE a.Quantity * b.CostPerPurchaseUnit END) AS TotalCost
                                FROM dbo.Bar_Sale_Details d
                                INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                                INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                                LEFT JOIN dbo.Bar_Sale_Batch_Allocations a ON a.SaleDetailID = d.SaleDetailID
                                LEFT JOIN dbo.Bar_Stock_Batches b ON b.BatchID = a.BatchID
                                LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID = b.PurchaseItemID
                                WHERE h.IsCancelled = 0
                                  AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                                  AND (@locId = 0 OR h.LocationID = @locId)
                                  {salesTypeClause}
                                GROUP BY h.LocationID, d.ItemID
                            ),
                            avail AS (
                                SELECT LocationID, ItemID, ISNULL(SUM(RemainingQuantity), 0) AS AvailableStock
                                FROM dbo.Bar_Stock_Batches
                                WHERE RemainingQuantity > 0
                                  AND (@locId = 0 OR LocationID = @locId)
                                GROUP BY LocationID, ItemID
                            )
                            SELECT i.ItemName AS SellItem,
                                   i.SalesUnit AS ServingUnit,
                                   loc.StationName,
                                   s.QtySold,
                                   s.AmountSell,
                                   ISNULL(av.AvailableStock, 0) AS AvailableStock,
                                   CASE WHEN s.QtySold > 0 THEN (s.TotalCost / s.QtySold) ELSE ISNULL(i.CurrentPurchasePrice, 0) END AS UnitCost,
                                   s.TotalCost,
                                   (s.AmountSell - s.TotalCost) AS Profit
                            FROM sold s
                            INNER JOIN dbo.Bar_Items i ON i.ItemID = s.ItemID
                            INNER JOIN dbo.Bar_Locations loc ON loc.LocationID = s.LocationID
                            LEFT JOIN avail av ON av.LocationID = s.LocationID AND av.ItemID = s.ItemID
                            ORDER BY loc.StationName, i.ItemName";

                        using (SqlCommand cmd = new SqlCommand(itemSalesSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string item = r["SellItem"].ToString();
                                    string unit = r["ServingUnit"].ToString();
                                    string st = r["StationName"].ToString();
                                    if (!MatchesDailySearch(search, item, unit, st)) continue;

                                    decimal qty = Convert.ToDecimal(r["QtySold"]);
                                    decimal amtSell = Convert.ToDecimal(r["AmountSell"]);
                                    decimal avail = Convert.ToDecimal(r["AvailableStock"]);
                                    decimal uCost = Convert.ToDecimal(r["UnitCost"]);
                                    decimal tCost = Convert.ToDecimal(r["TotalCost"]);
                                    decimal profit = Convert.ToDecimal(r["Profit"]);

                                    dtSales.Rows.Add(item, unit, st, qty, amtSell, avail, uCost, tCost, profit);
                                    sumAmountSell += amtSell;
                                    sumTotalCost += tCost;
                                    sumProfit += profit;
                                }
                            }
                        }
                    }

                    // SECTION 2A: Individual Recoveries
                    if (includeRecoveries)
                    {
                        string recSql = @"
                            SELECT ISNULL(r.CreatedDate, CAST(r.ConfirmationDate AS DATETIME)) AS TransDate,
                                   l.StationName,
                                   r.PaymentType,
                                   r.RecoveryReceiptNo AS ReferenceNo,
                                   ISNULL(r.CustomerOfficialNo, '') AS OfficialNo,
                                   ISNULL(
                                       (SELECT TOP 1 b.CustomerName FROM dbo.Bar_Monthly_Bills b WHERE b.CustomerNIC = r.CustomerNIC ORDER BY b.BillID DESC),
                                       ISNULL((SELECT TOP 1 s.CustomerName FROM dbo.Bar_Sales_Headers s WHERE s.CustomerNIC = r.CustomerNIC ORDER BY s.SaleID DESC), r.CustomerNIC)
                                   ) AS PartyName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(ISNULL(r.Remarks, ''))), ''), 'Bill Settlement Recovery') AS Details,
                                   r.AmountReceived AS Amount,
                                   r.OperatorLoginID AS OperatorID
                            FROM dbo.Bar_Recoveries r
                            INNER JOIN dbo.Bar_Locations l ON r.ProcessingLocationID = l.LocationID
                            WHERE r.RecoveryStatus = 'Confirmed'
                              AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) >= @fDate
                              AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) < @tEnd
                              AND (@locId = 0 OR r.ProcessingLocationID = @locId)";

                        using (SqlCommand cmd = new SqlCommand(recSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string pType = r["PaymentType"]?.ToString() ?? "Cash";
                                    string label = $"Individual Recovery ({pType})";
                                    string party = string.IsNullOrWhiteSpace(r["OfficialNo"]?.ToString())
                                        ? r["PartyName"].ToString()
                                        : $"{r["OfficialNo"]} - {r["PartyName"]}";
                                    decimal amt = Convert.ToDecimal(r["Amount"]);

                                    if (!MatchesDailySearch(search, r["ReferenceNo"], party, r["Details"], label, r["StationName"])) continue;

                                    dtOther.Rows.Add(Convert.ToDateTime(r["TransDate"]), r["StationName"].ToString(), label,
                                        r["ReferenceNo"].ToString(), party, r["Details"].ToString(), "-", amt, r["OperatorID"].ToString());

                                    sumRecovery += amt;
                                }
                            }
                        }
                    }

                    // SECTION 2B: Cash Book Entries (Cash Out, Cash In, Purchases, Expenses)
                    if (includeCashBook)
                    {
                        string cbSql = @"
                            SELECT c.TransactionDate AS TransDate,
                                   l.StationName,
                                   c.TransType,
                                   ISNULL(c.ReferenceNo, '-') AS ReferenceNo,
                                   ISNULL(c.Description, '-') AS Details,
                                   c.CashIn,
                                   c.CashOut,
                                   c.OperatorLoginID AS OperatorID
                            FROM dbo.Bar_Cash_Transactions c
                            INNER JOIN dbo.Bar_Locations l ON c.LocationID = l.LocationID
                            WHERE c.TransType NOT IN ('CASH_SALE', 'DIRECT_BILL_PAYMENT')
                              AND c.TransactionDate >= @fDate AND c.TransactionDate < @tEnd
                              AND (@locId = 0 OR c.LocationID = @locId)";

                        using (SqlCommand cmd = new SqlCommand(cbSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    decimal cIn = Convert.ToDecimal(r["CashIn"]);
                                    decimal cOut = Convert.ToDecimal(r["CashOut"]);
                                    string tType = r["TransType"].ToString();
                                    string label = (cOut > 0 && cIn == 0) ? $"Cash Out ({tType})" : $"Cash In ({tType})";
                                    decimal amt = (cOut > 0 && cIn == 0) ? -cOut : cIn;

                                    if (!MatchesDailySearch(search, r["ReferenceNo"], tType, r["Details"], label, r["StationName"])) continue;

                                    dtOther.Rows.Add(Convert.ToDateTime(r["TransDate"]), r["StationName"].ToString(), label,
                                        r["ReferenceNo"].ToString(), tType, r["Details"].ToString(), "-", amt, r["OperatorID"].ToString());

                                    sumCashBookIn += cIn;
                                    sumCashBookOut += cOut;
                                }
                            }
                        }
                    }

                    // SECTION 2C: Lost / Damage / Breakage / Stock Adjustments / Sale Reversals
                    if (includeDamageLoss)
                    {
                        string stockSql = @"
                            SELECT l.TransactionDate AS TransDate,
                                   loc.StationName,
                                   l.MovementType,
                                   ISNULL(l.ReferenceNo, '-') AS ReferenceNo,
                                   i.ItemName + ' (' + i.SalesUnit + ')' AS ItemLabel,
                                   ISNULL(l.Remarks, '-') AS Details,
                                   l.QtyTotsOrUnits,
                                   i.SalesUnit,
                                   (l.QtyTotsOrUnits * ISNULL(i.CurrentPurchasePrice, 0)) AS EstValue,
                                   l.OperatorLoginID AS OperatorID
                            FROM dbo.Bar_Stock_Ledger l
                            INNER JOIN dbo.Bar_Items i ON i.ItemID = l.ItemID
                            INNER JOIN dbo.Bar_Locations loc ON loc.LocationID = l.LocationID
                            WHERE l.MovementType IN ('DAMAGE_EXPIRED', 'STOCK_ADJUSTMENT', 'SALE_REVERSAL', 'PURCHASE_VOID')
                              AND l.TransactionDate >= @fDate AND l.TransactionDate < @tEnd
                              AND (@locId = 0 OR l.LocationID = @locId)";

                        using (SqlCommand cmd = new SqlCommand(stockSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string mv = r["MovementType"].ToString();
                                    string label = string.Equals(mv, "DAMAGE_EXPIRED", StringComparison.OrdinalIgnoreCase)
                                        ? "Lost / Damage"
                                        : (string.Equals(mv, "STOCK_ADJUSTMENT", StringComparison.OrdinalIgnoreCase)
                                            ? "Stock Adjustment"
                                            : (string.Equals(mv, "SALE_REVERSAL", StringComparison.OrdinalIgnoreCase) ? "Sale Reversal / Void" : mv));
                                    decimal qty = Convert.ToDecimal(r["QtyTotsOrUnits"]);
                                    string qtyDisp = $"{(qty > 0 ? "+" : "")}{qty:0.##} {r["SalesUnit"]}";
                                    decimal estVal = Convert.ToDecimal(r["EstValue"]);
                                    string itemLabel = r["ItemLabel"].ToString();

                                    if (!MatchesDailySearch(search, r["ReferenceNo"], itemLabel, r["Details"], label, r["StationName"])) continue;

                                    dtOther.Rows.Add(Convert.ToDateTime(r["TransDate"]), r["StationName"].ToString(), label,
                                        r["ReferenceNo"].ToString(), itemLabel, r["Details"].ToString(), qtyDisp, estVal, r["OperatorID"].ToString());
                                }
                            }
                        }
                    }
                }

                DataView dvOther = dtOther.DefaultView;
                dvOther.Sort = "TransDate DESC";
                DataTable sortedOther = dvOther.ToTable();

                lblDailyPosCredit.Text = sumAmountSell.ToString("N2");
                lblDailyPosCash.Text = sumTotalCost.ToString("N2");
                lblDailyTransCount.Text = sumProfit.ToString("N2");
                lblDailyRecoveryTotal.Text = sumRecovery.ToString("N2");
                lblDailyCashBookNet.Text = (sumCashBookIn - sumCashBookOut).ToString("N2");

                lblDailySalesItemCount.Text = dtSales.Rows.Count.ToString("N0");
                lblDailyOtherCount.Text = sortedOther.Rows.Count.ToString("N0");

                gvDailyTransactionReport.ShowFooter = (dtSales.Rows.Count > 0);
                gvDailyTransactionReport.DataSource = dtSales;
                gvDailyTransactionReport.DataBind();
                if (gvDailyTransactionReport.FooterRow != null && dtSales.Rows.Count > 0)
                {
                    gvDailyTransactionReport.FooterRow.CssClass = "table-secondary fw-bold";
                    gvDailyTransactionReport.FooterRow.Cells[0].Text = "GRAND TOTAL";
                    gvDailyTransactionReport.FooterRow.Cells[0].CssClass = "fw-bold text-dark";
                    gvDailyTransactionReport.FooterRow.Cells[4].Text = sumAmountSell.ToString("N2");
                    gvDailyTransactionReport.FooterRow.Cells[4].CssClass = "text-end fw-bold text-primary text-nowrap";
                    gvDailyTransactionReport.FooterRow.Cells[7].Text = sumTotalCost.ToString("N2");
                    gvDailyTransactionReport.FooterRow.Cells[7].CssClass = "text-end fw-bold text-danger text-nowrap";
                    gvDailyTransactionReport.FooterRow.Cells[8].Text = sumProfit.ToString("N2");
                    gvDailyTransactionReport.FooterRow.Cells[8].CssClass = "text-end fw-bold text-success text-nowrap";
                }

                gvDailyOtherTransactions.DataSource = sortedOther;
                gvDailyOtherTransactions.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading Daily Transaction Report: " + ex.Message, "danger");
            }
        }

        private static bool MatchesDailySearch(string search, params object[] values)
        {
            if (string.IsNullOrEmpty(search)) return true;
            foreach (object v in values)
            {
                string s = v?.ToString() ?? "";
                if (s.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        #endregion

        #region Individual Consumption Analysis

        private sealed class IndConsumerAccum
        {
            public string PersonKey;
            public string NIC = "";
            public string OfficialNo = "";
            public string RankRate = "";
            public string PersonName = "";
            public string PostedStation = "";
            public int TotalBills;
            public decimal CreditTotal;
            public decimal CashTotal;
            public decimal TotalConsumed;
        }

        protected void btnLoadIndConsumption_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadIndConsumptionRanking();
        }

        protected void btnExportIndConsumptionExcel_Click(object sender, EventArgs e)
        {
            LoadIndConsumptionRanking();
            string fStr = (txtIndFromDate.Text ?? DateTime.Now.ToString("yyyy-MM-dd")).Trim();
            string tStr = (txtIndToDate.Text ?? DateTime.Now.ToString("yyyy-MM-dd")).Trim();
            ExportGridToExcel(gvIndConsumptionRanking, $"Bar_Individual_Consumption_{fStr}_to_{tStr}.xlsx", "Individual Consumption");
        }

        private void LoadIndConsumptionRanking()
        {
            DateTime fDate, tDate;
            if (!DateTime.TryParse((txtIndFromDate.Text ?? "").Trim(), out fDate))
            {
                ShowAlert("Enter a valid From Date.", "warning");
                return;
            }
            if (!DateTime.TryParse((txtIndToDate.Text ?? "").Trim(), out tDate) || tDate.Date < fDate.Date)
            {
                ShowAlert("Enter a valid To Date on or after From Date.", "warning");
                return;
            }
            DateTime tEnd = tDate.Date.AddDays(1);

            int locId = 0;
            if (ddlIndStation.SelectedItem != null) int.TryParse(ddlIndStation.SelectedValue, out locId);
            string payType = (ddlIndPayType.SelectedValue ?? "ALL").Trim();
            string search = (txtIndSearch.Text ?? "").Trim();

            string typeClause = "";
            if (payType == "MonthlyAccount") typeClause = " AND h.CustomerType = 'MonthlyAccount'";
            else if (payType == "DirectCash") typeClause = " AND h.CustomerType IN ('DirectCash', 'Visitor')";

            var consumers = new List<IndConsumerAccum>();
            var nicLookup = new Dictionary<string, IndConsumerAccum>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = $@"
                        SELECT
                            CASE
                                WHEN NULLIF(LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))), '') IS NOT NULL
                                    THEN 'NIC|' + LTRIM(RTRIM(h.CustomerNIC))
                                ELSE 'ANON|' + LTRIM(RTRIM(ISNULL(h.CustomerOfficialNo, ''))) + '|' + LTRIM(RTRIM(ISNULL(h.CustomerName, '')))
                            END AS PersonKey,
                            MAX(LTRIM(RTRIM(ISNULL(h.CustomerNIC, '')))) AS CustomerNIC,
                            MAX(LTRIM(RTRIM(ISNULL(h.CustomerOfficialNo, '')))) AS OfficialNo,
                            MAX(LTRIM(RTRIM(ISNULL(h.CustomerName, '')))) AS PersonName,
                            MAX(l.StationName) AS SaleStation,
                            COUNT(DISTINCT h.SaleID) AS TotalBills,
                            ISNULL(SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN h.TotalAmount ELSE 0 END), 0) AS CreditTotal,
                            ISNULL(SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN h.TotalAmount ELSE 0 END), 0) AS CashTotal,
                            ISNULL(SUM(h.TotalAmount), 0) AS TotalConsumed
                        FROM dbo.Bar_Sales_Headers h
                        INNER JOIN dbo.Bar_Locations l ON l.LocationID = h.LocationID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                          {typeClause}
                        GROUP BY
                            CASE
                                WHEN NULLIF(LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))), '') IS NOT NULL
                                    THEN 'NIC|' + LTRIM(RTRIM(h.CustomerNIC))
                                ELSE 'ANON|' + LTRIM(RTRIM(ISNULL(h.CustomerOfficialNo, ''))) + '|' + LTRIM(RTRIM(ISNULL(h.CustomerName, '')))
                            END
                        HAVING ISNULL(SUM(h.TotalAmount), 0) > 0
                        ORDER BY TotalConsumed DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var acc = new IndConsumerAccum
                                {
                                    PersonKey = r["PersonKey"].ToString(),
                                    NIC = r["CustomerNIC"].ToString(),
                                    OfficialNo = r["OfficialNo"].ToString(),
                                    PersonName = r["PersonName"].ToString(),
                                    PostedStation = r["SaleStation"].ToString(),
                                    TotalBills = Convert.ToInt32(r["TotalBills"]),
                                    CreditTotal = Convert.ToDecimal(r["CreditTotal"]),
                                    CashTotal = Convert.ToDecimal(r["CashTotal"]),
                                    TotalConsumed = Convert.ToDecimal(r["TotalConsumed"])
                                };
                                consumers.Add(acc);
                                if (!string.IsNullOrEmpty(acc.NIC) && !nicLookup.ContainsKey(acc.NIC))
                                {
                                    nicLookup[acc.NIC] = acc;
                                }
                            }
                        }
                    }
                }

                // Enrich Rank, Name, Official No & Posted Station from CGHRMS
                string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                if (!string.IsNullOrEmpty(hrmsConnStr) && nicLookup.Count > 0)
                {
                    try
                    {
                        string hrmsSql = @"
                            SELECT LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
                                   LTRIM(RTRIM(ISNULL(OFFICIAL_NO_Navy, ''))) AS OFFICIAL_NO_Navy,
                                   LTRIM(RTRIM(ISNULL(OCGN_SLCG_number, ''))) AS OCGN_SLCG_number,
                                   LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
                                   LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
                                   LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME,
                                   LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
                                   LTRIM(RTRIM(ISNULL(Station, ''))) AS Station
                            FROM dbo.SLCG_Person
                            WHERE ISNULL(NATIONAL_ID, '') <> ''";

                        using (SqlConnection hConn = new SqlConnection(hrmsConnStr))
                        using (SqlCommand hCmd = new SqlCommand(hrmsSql, hConn))
                        {
                            hConn.Open();
                            using (SqlDataReader r = hCmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string nic = r["NATIONAL_ID"].ToString();
                                    IndConsumerAccum acc;
                                    if (!nicLookup.TryGetValue(nic, out acc)) continue;

                                    string rank = r["RANK_RATE"].ToString();
                                    if (!string.IsNullOrEmpty(rank)) acc.RankRate = rank;

                                    string offNavy = r["OFFICIAL_NO_Navy"].ToString();
                                    string ocgnNo = r["OCGN_SLCG_number"].ToString();
                                    string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                                    if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                                    {
                                        offNo = $"{offNavy} ({ocgnNo})";
                                    }
                                    if (!string.IsNullOrEmpty(offNo)) acc.OfficialNo = offNo;

                                    string init = r["NAME_initial"].ToString();
                                    string surname = r["NAME_surname"].ToString();
                                    string full = r["FULL_NAME"].ToString();
                                    string hName = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;
                                    if (!string.IsNullOrEmpty(hName)) acc.PersonName = hName;

                                    string st = r["Station"].ToString();
                                    if (!string.IsNullOrEmpty(st)) acc.PostedStation = st;
                                }
                            }
                        }
                    }
                    catch { }
                }

                // Filter and sort Highest to Lowest
                var filtered = new List<IndConsumerAccum>();
                foreach (var acc in consumers)
                {
                    if (!MatchesDailySearch(search, acc.OfficialNo, acc.RankRate, acc.PersonName, acc.PostedStation, acc.NIC)) continue;
                    filtered.Add(acc);
                }

                filtered.Sort((a, b) =>
                {
                    int cmp = b.TotalConsumed.CompareTo(a.TotalConsumed);
                    return cmp != 0 ? cmp : string.Compare(a.PersonName ?? "", b.PersonName ?? "", StringComparison.OrdinalIgnoreCase);
                });

                DataTable dt = new DataTable();
                dt.Columns.Add("PersonKey", typeof(string));
                dt.Columns.Add("RankOrder", typeof(int));
                dt.Columns.Add("OfficialNo", typeof(string));
                dt.Columns.Add("RankRate", typeof(string));
                dt.Columns.Add("PersonName", typeof(string));
                dt.Columns.Add("PostedStation", typeof(string));
                dt.Columns.Add("TotalBills", typeof(int));
                dt.Columns.Add("CreditTotal", typeof(decimal));
                dt.Columns.Add("CashTotal", typeof(decimal));
                dt.Columns.Add("TotalConsumed", typeof(decimal));

                decimal sumTotal = 0, sumCredit = 0, sumCash = 0;
                int rankNum = 1;

                foreach (var acc in filtered)
                {
                    dt.Rows.Add(
                        acc.PersonKey,
                        rankNum,
                        string.IsNullOrEmpty(acc.OfficialNo) ? "-" : acc.OfficialNo,
                        string.IsNullOrEmpty(acc.RankRate) ? "-" : acc.RankRate,
                        string.IsNullOrEmpty(acc.PersonName) ? acc.NIC : acc.PersonName,
                        string.IsNullOrEmpty(acc.PostedStation) ? "-" : acc.PostedStation,
                        acc.TotalBills,
                        acc.CreditTotal,
                        acc.CashTotal,
                        acc.TotalConsumed
                    );

                    sumTotal += acc.TotalConsumed;
                    sumCredit += acc.CreditTotal;
                    sumCash += acc.CashTotal;
                    rankNum++;
                }

                lblIndTotalConsumption.Text = sumTotal.ToString("N2");
                lblIndCreditTotal.Text = sumCredit.ToString("N2");
                lblIndCashTotal.Text = sumCash.ToString("N2");
                lblIndMemberCount.Text = filtered.Count.ToString("N0");
                lblIndTopConsumer.Text = (filtered.Count > 0)
                    ? $"{(string.IsNullOrEmpty(filtered[0].RankRate) ? "" : filtered[0].RankRate + " ")}{filtered[0].PersonName} (Rs. {filtered[0].TotalConsumed:N2})"
                    : "-";

                gvIndConsumptionRanking.DataSource = dt;
                gvIndConsumptionRanking.DataBind();

                // Build clean graphical analytics charts matching active filters
                BuildIndConsumptionCharts(fDate.Date, tEnd, locId, typeClause, search, filtered, sumTotal, sumCredit, sumCash);
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading Individual Consumption ranking: " + ex.Message, "danger");
            }
        }

        private void BuildIndConsumptionCharts(
            DateTime fDate,
            DateTime tEnd,
            int locId,
            string typeClause,
            string search,
            List<IndConsumerAccum> filteredConsumers,
            decimal sumTotal,
            decimal sumCredit,
            decimal sumCash)
        {
            // Optional member NIC constraint if user typed a Search filter
            string personClause = "";
            var matchedNics = new List<string>();
            bool usePersonScope = !string.IsNullOrWhiteSpace(search);
            if (usePersonScope)
            {
                foreach (var c in filteredConsumers)
                {
                    if (!string.IsNullOrWhiteSpace(c.NIC) && !matchedNics.Contains(c.NIC)) matchedNics.Add(c.NIC);
                }
                if (matchedNics.Count == 0)
                {
                    litChartItemTypes.Text = "<div class='text-center text-muted small py-4'>No consumption data for selected filter.</div>";
                    litChartTopItems.Text = "<div class='text-center text-muted small py-4'>No item sales for selected filter.</div>";
                    return;
                }
                var pNames = new List<string>();
                for (int i = 0; i < matchedNics.Count && i < 100; i++) pNames.Add("@pNic" + i);
                personClause = " AND LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))) IN (" + string.Join(",", pNames) + ")";
            }

            var catRows = new List<Tuple<string, decimal, decimal>>(); // Category, Qty, Amount
            var itemRows = new List<Tuple<string, string, decimal, decimal>>(); // ItemName, Unit, Qty, Amount

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    string catSql = $@"
                        SELECT ISNULL(c.CategoryName, 'Uncategorized') AS CategoryName,
                               ISNULL(SUM(d.Quantity), 0) AS TotalQty,
                               ISNULL(SUM(d.SubTotal), 0) AS TotalAmt
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                        LEFT JOIN dbo.Bar_Item_Categories c ON c.CategoryID = i.CategoryID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                          {typeClause}
                          {personClause}
                        GROUP BY ISNULL(c.CategoryName, 'Uncategorized')
                        HAVING ISNULL(SUM(d.SubTotal), 0) > 0
                        ORDER BY TotalAmt DESC";

                    using (SqlCommand cmd = new SqlCommand(catSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        if (usePersonScope)
                        {
                            for (int i = 0; i < matchedNics.Count && i < 100; i++) cmd.Parameters.AddWithValue("@pNic" + i, matchedNics[i]);
                        }
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                catRows.Add(Tuple.Create(r["CategoryName"].ToString(), Convert.ToDecimal(r["TotalQty"]), Convert.ToDecimal(r["TotalAmt"])));
                            }
                        }
                    }

                    string topItemSql = $@"
                        SELECT TOP 8
                               i.ItemName,
                               i.SalesUnit,
                               ISNULL(SUM(d.Quantity), 0) AS TotalQty,
                               ISNULL(SUM(d.SubTotal), 0) AS TotalAmt
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                          {typeClause}
                          {personClause}
                        GROUP BY i.ItemName, i.SalesUnit
                        HAVING ISNULL(SUM(d.SubTotal), 0) > 0
                        ORDER BY TotalAmt DESC, TotalQty DESC";

                    using (SqlCommand cmd = new SqlCommand(topItemSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        if (usePersonScope)
                        {
                            for (int i = 0; i < matchedNics.Count && i < 100; i++) cmd.Parameters.AddWithValue("@pNic" + i, matchedNics[i]);
                        }
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                itemRows.Add(Tuple.Create(r["ItemName"].ToString(), r["SalesUnit"].ToString(), Convert.ToDecimal(r["TotalQty"]), Convert.ToDecimal(r["TotalAmt"])));
                            }
                        }
                    }
                }
            }
            catch { }

            string[] palette = { "#1d4ed8", "#16a34a", "#f59e0b", "#7c3aed", "#dc2626", "#0891b2", "#64748b" };

            // 1. Render Item Type SVG Donut + Legend
            if (catRows.Count == 0)
            {
                litChartItemTypes.Text = "<div class='text-center text-muted small py-4'>No item category sales in this period.</div>";
            }
            else
            {
                decimal catGrand = 0;
                foreach (var c in catRows) catGrand += c.Item3;
                double radius = 52.0;
                double circ = 2.0 * Math.PI * radius;
                double offset = 0.0;

                StringBuilder sbSvg = new StringBuilder();
                sbSvg.Append("<div class='d-flex align-items-center gap-3 flex-wrap'>");
                sbSvg.Append("<div class='flex-shrink-0 text-center'>");
                sbSvg.Append("<svg width='136' height='136' viewBox='0 0 140 140'>");
                sbSvg.Append("<circle cx='70' cy='70' r='52' fill='none' stroke='#e2e8f0' stroke-width='20'></circle>");
                for (int i = 0; i < catRows.Count; i++)
                {
                    double frac = catGrand > 0 ? (double)(catRows[i].Item3 / catGrand) : 0.0;
                    double segLen = frac * circ;
                    string col = palette[i % palette.Length];
                    sbSvg.AppendFormat(CultureInfo.InvariantCulture,
                        "<circle cx='70' cy='70' r='52' fill='none' stroke='{0}' stroke-width='20' stroke-dasharray='{1:0.##} {2:0.##}' stroke-dashoffset='{3:0.##}' transform='rotate(-90 70 70)'><title>{4}: Rs. {5:N2} ({6:0.0}%)</title></circle>",
                        col, segLen, circ, -offset,
                        HttpUtility.HtmlEncode(catRows[i].Item1), catRows[i].Item3, frac * 100.0);
                    offset += segLen;
                }
                sbSvg.Append($"<text x='70' y='66' text-anchor='middle' font-size='10' fill='#64748b' font-weight='bold'>TOTAL</text>");
                sbSvg.Append($"<text x='70' y='81' text-anchor='middle' font-size='11' fill='#0f172a' font-weight='bold'>{catRows.Count} Types</text>");
                sbSvg.Append("</svg></div>");

                sbSvg.Append("<div class='flex-grow-1 small' style='min-width: 170px;'>");
                for (int i = 0; i < catRows.Count; i++)
                {
                    decimal pct = catGrand > 0 ? (catRows[i].Item3 / catGrand) * 100m : 0m;
                    string col = palette[i % palette.Length];
                    sbSvg.Append("<div class='d-flex justify-content-between align-items-center mb-1'>");
                    sbSvg.Append($"<span class='text-truncate me-2'><span style='display:inline-block;width:10px;height:10px;border-radius:2px;background:{col};margin-right:6px;'></span><strong>{Server.HtmlEncode(catRows[i].Item1)}</strong> <span class='text-muted'>({catRows[i].Item2:0.##})</span></span>");
                    sbSvg.Append($"<span class='text-nowrap fw-bold'>{pct:0.0}% &bull; Rs. {catRows[i].Item3:N0}</span>");
                    sbSvg.Append("</div>");
                }
                sbSvg.Append("</div></div>");
                litChartItemTypes.Text = sbSvg.ToString();
            }

            // 2. Render Top Consumed Items Horizontal Bar Chart
            if (itemRows.Count == 0)
            {
                litChartTopItems.Text = "<div class='text-center text-muted small py-4'>No item sales in this period.</div>";
            }
            else
            {
                decimal maxAmt = 0;
                foreach (var it in itemRows) if (it.Item4 > maxAmt) maxAmt = it.Item4;

                StringBuilder sbItems = new StringBuilder();
                for (int i = 0; i < itemRows.Count; i++)
                {
                    var it = itemRows[i];
                    decimal widthPct = maxAmt > 0 ? Math.Max(4m, (it.Item4 / maxAmt) * 100m) : 0m;
                    string col = palette[i % palette.Length];
                    sbItems.Append("<div class='mb-2 small'>");
                    sbItems.Append("<div class='d-flex justify-content-between mb-1'>");
                    sbItems.Append($"<span class='fw-bold text-truncate me-2'>{Server.HtmlEncode(it.Item1)} <span class='text-muted fw-normal'>({it.Item3:0.##} {Server.HtmlEncode(it.Item2)})</span></span>");
                    sbItems.Append($"<span class='fw-bold text-nowrap'>Rs. {it.Item4:N0}</span>");
                    sbItems.Append("</div>");
                    sbItems.AppendFormat(CultureInfo.InvariantCulture,
                        "<div class='progress' style='height: 9px; background-color: #e2e8f0;'><div class='progress-bar' role='progressbar' style='width:{0:0.#}%; background-color:{1};'></div></div>",
                        widthPct, col);
                    sbItems.Append("</div>");
                }
                litChartTopItems.Text = sbItems.ToString();
            }
        }

        protected void btnCloseIndDetailModal_Click(object sender, EventArgs e)
        {
            pnlIndConsumptionDetailModal.Visible = false;
        }

        protected void gvIndConsumptionRanking_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewPersonItems")
            {
                string key = e.CommandArgument?.ToString() ?? "";
                if (!string.IsNullOrEmpty(key))
                {
                    OpenIndPersonDetailModal(key);
                }
            }
        }

        private void OpenIndPersonDetailModal(string personKey)
        {
            DateTime fDate, tDate;
            if (!DateTime.TryParse((txtIndFromDate.Text ?? "").Trim(), out fDate) ||
                !DateTime.TryParse((txtIndToDate.Text ?? "").Trim(), out tDate))
            {
                ShowAlert("Enter a valid date range first.", "warning");
                return;
            }
            DateTime tEnd = tDate.Date.AddDays(1);

            int locId = 0;
            if (ddlIndStation.SelectedItem != null) int.TryParse(ddlIndStation.SelectedValue, out locId);
            string payType = (ddlIndPayType.SelectedValue ?? "ALL").Trim();

            string typeClause = "";
            if (payType == "MonthlyAccount") typeClause = " AND h.CustomerType = 'MonthlyAccount'";
            else if (payType == "DirectCash") typeClause = " AND h.CustomerType IN ('DirectCash', 'Visitor')";

            string nicVal = "";
            string anonOff = "";
            string anonName = "";
            string personFilterSql;

            if (personKey.StartsWith("NIC|", StringComparison.OrdinalIgnoreCase))
            {
                nicVal = personKey.Substring(4);
                personFilterSql = " AND LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))) = @nicVal";
            }
            else
            {
                string rest = personKey.StartsWith("ANON|", StringComparison.OrdinalIgnoreCase) ? personKey.Substring(5) : personKey;
                string[] parts = rest.Split(new[] { '|' }, 2);
                anonOff = parts.Length > 0 ? parts[0] : "";
                anonName = parts.Length > 1 ? parts[1] : "";
                personFilterSql = " AND LTRIM(RTRIM(ISNULL(h.CustomerNIC, ''))) = '' AND LTRIM(RTRIM(ISNULL(h.CustomerOfficialNo, ''))) = @anonOff AND LTRIM(RTRIM(ISNULL(h.CustomerName, ''))) = @anonName";
            }

            string pName = anonName, pRank = "-", pOffNo = anonOff, pStation = "-";
            decimal creditTot = 0, cashTot = 0, grandTot = 0;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // 1. Item consumption breakdown
                    string itemsSql = $@"
                        SELECT i.ItemName,
                               i.SalesUnit AS ServingUnit,
                               ISNULL(SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN d.Quantity ELSE 0 END), 0) AS CreditQty,
                               ISNULL(SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN d.Quantity ELSE 0 END), 0) AS CashQty,
                               ISNULL(SUM(d.Quantity), 0) AS TotalQty,
                               ISNULL(SUM(d.SubTotal), 0) AS TotalAmount
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                          {typeClause}
                          {personFilterSql}
                        GROUP BY i.ItemName, i.SalesUnit
                        ORDER BY TotalAmount DESC, TotalQty DESC";

                    DataTable dtItems = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(itemsSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        if (!string.IsNullOrEmpty(nicVal)) cmd.Parameters.AddWithValue("@nicVal", nicVal);
                        else { cmd.Parameters.AddWithValue("@anonOff", anonOff); cmd.Parameters.AddWithValue("@anonName", anonName); }
                        new SqlDataAdapter(cmd).Fill(dtItems);
                    }
                    gvIndPersonItems.DataSource = dtItems;
                    gvIndPersonItems.DataBind();

                    // 2. POS receipts list
                    string billsSql = $@"
                        SELECT h.ReceiptNo,
                               h.SaleDate,
                               l.StationName,
                               CASE
                                   WHEN h.CustomerType = 'MonthlyAccount' THEN 'Monthly Account'
                                   WHEN h.CustomerType = 'Visitor' THEN 'Visitor Cash'
                                   ELSE 'Direct Cash'
                               END AS PayTypeLabel,
                               h.CustomerType,
                               h.TotalAmount,
                               ISNULL(h.CustomerName, '') AS CustomerName,
                               ISNULL(h.CustomerOfficialNo, '') AS CustomerOfficialNo
                        FROM dbo.Bar_Sales_Headers h
                        INNER JOIN dbo.Bar_Locations l ON l.LocationID = h.LocationID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                          {typeClause}
                          {personFilterSql}
                        ORDER BY h.SaleDate DESC, h.SaleID DESC";

                    DataTable dtBills = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(billsSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        if (!string.IsNullOrEmpty(nicVal)) cmd.Parameters.AddWithValue("@nicVal", nicVal);
                        else { cmd.Parameters.AddWithValue("@anonOff", anonOff); cmd.Parameters.AddWithValue("@anonName", anonName); }
                        new SqlDataAdapter(cmd).Fill(dtBills);
                    }

                    foreach (DataRow r in dtBills.Rows)
                    {
                        decimal amt = Convert.ToDecimal(r["TotalAmount"]);
                        grandTot += amt;
                        if (string.Equals(r["CustomerType"].ToString(), "MonthlyAccount", StringComparison.OrdinalIgnoreCase)) creditTot += amt;
                        else cashTot += amt;

                        if (string.IsNullOrWhiteSpace(pName) && !string.IsNullOrWhiteSpace(r["CustomerName"]?.ToString())) pName = r["CustomerName"].ToString().Trim();
                        if (string.IsNullOrWhiteSpace(pOffNo) && !string.IsNullOrWhiteSpace(r["CustomerOfficialNo"]?.ToString())) pOffNo = r["CustomerOfficialNo"].ToString().Trim();
                        if (pStation == "-" && !string.IsNullOrWhiteSpace(r["StationName"]?.ToString())) pStation = r["StationName"].ToString().Trim();
                    }
                    gvIndPersonBills.DataSource = dtBills;
                    gvIndPersonBills.DataBind();
                }

                // Enrich from CGHRMS
                string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                if (!string.IsNullOrEmpty(hrmsConnStr) && !string.IsNullOrEmpty(nicVal))
                {
                    try
                    {
                        using (SqlConnection hConn = new SqlConnection(hrmsConnStr))
                        using (SqlCommand hCmd = new SqlCommand("SELECT TOP 1 OFFICIAL_NO_Navy, OCGN_SLCG_number, NAME_initial, NAME_surname, FULL_NAME, RANK_RATE, Station FROM dbo.SLCG_Person WHERE LTRIM(RTRIM(NATIONAL_ID)) = @nic", hConn))
                        {
                            hCmd.Parameters.AddWithValue("@nic", nicVal);
                            hConn.Open();
                            using (SqlDataReader r = hCmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    string rank = (r["RANK_RATE"]?.ToString() ?? "").Trim();
                                    if (!string.IsNullOrEmpty(rank)) pRank = rank;

                                    string offNavy = (r["OFFICIAL_NO_Navy"]?.ToString() ?? "").Trim();
                                    string ocgnNo = (r["OCGN_SLCG_number"]?.ToString() ?? "").Trim();
                                    string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                                    if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                                    {
                                        offNo = $"{offNavy} ({ocgnNo})";
                                    }
                                    if (!string.IsNullOrEmpty(offNo)) pOffNo = offNo;

                                    string init = (r["NAME_initial"]?.ToString() ?? "").Trim();
                                    string surname = (r["NAME_surname"]?.ToString() ?? "").Trim();
                                    string full = (r["FULL_NAME"]?.ToString() ?? "").Trim();
                                    string hName = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;
                                    if (!string.IsNullOrEmpty(hName)) pName = hName;

                                    string st = (r["Station"]?.ToString() ?? "").Trim();
                                    if (!string.IsNullOrEmpty(st)) pStation = st;
                                }
                            }
                        }
                    }
                    catch { }
                }

                lblIndDetName.Text = string.IsNullOrEmpty(pName) ? "-" : pName;
                lblIndDetRank.Text = string.IsNullOrEmpty(pRank) ? "-" : pRank;
                lblIndDetOffNo.Text = string.IsNullOrEmpty(pOffNo) ? "-" : pOffNo;
                lblIndDetStation.Text = string.IsNullOrEmpty(pStation) ? "-" : pStation;
                lblIndDetPeriod.Text = (fDate.Date == tDate.Date) ? $"{fDate:yyyy-MM-dd}" : $"{fDate:yyyy-MM-dd} to {tDate:yyyy-MM-dd}";
                lblIndDetCredit.Text = creditTot.ToString("N2");
                lblIndDetCash.Text = cashTot.ToString("N2");
                lblIndDetTotal.Text = grandTot.ToString("N2");

                pnlIndConsumptionDetailModal.Visible = true;
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading individual consumption details: " + ex.Message, "danger");
            }
        }

        #endregion

        #region Common Bar & Consumption Analysis

        protected void btnLoadCommonAnalysis_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadCommonBarAnalysis();
        }

        private void LoadCommonBarAnalysis()
        {
            DateTime fDate, tDate;
            if (!DateTime.TryParse((txtAnaFromDate.Text ?? "").Trim(), out fDate))
            {
                ShowAlert("Enter a valid From Date.", "warning");
                return;
            }
            if (!DateTime.TryParse((txtAnaToDate.Text ?? "").Trim(), out tDate) || tDate.Date < fDate.Date)
            {
                ShowAlert("Enter a valid To Date on or after From Date.", "warning");
                return;
            }
            DateTime tEnd = tDate.Date.AddDays(1);

            int locId = 0;
            if (ddlAnaStation.SelectedItem != null) int.TryParse(ddlAnaStation.SelectedValue, out locId);

            decimal totalRev = 0, totalCost = 0, totalCredit = 0, totalCash = 0;
            var catRows = new List<Tuple<string, decimal, decimal>>(); // Category, Qty, Amount
            var topItems = new List<Tuple<string, string, decimal, decimal, decimal>>(); // Item, Unit, Qty, Rev, Profit
            var dayRows = new List<Tuple<string, decimal, decimal, decimal>>(); // DateStr, Credit, Cash, Total
            var lowStockRows = new List<Tuple<string, string, decimal, int>>(); // Item, Unit, Avail, MinAlert
            int lowStockCount = 0;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // 1. Revenue, COGS, Credit vs Cash summary
                    string kpiSql = @"
                        SELECT
                            ISNULL(SUM(CASE WHEN a.AllocationID IS NULL THEN d.SubTotal ELSE a.Quantity * a.UnitPrice END), 0) AS TotalRev,
                            ISNULL(SUM(CASE WHEN a.AllocationID IS NULL THEN d.Quantity * ISNULL(i.CurrentPurchasePrice, 0)
                                            WHEN pi.PurchaseItemID IS NOT NULL THEN a.Quantity * pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity, 0)
                                            WHEN i.SalesUnit = 'Tot' THEN a.Quantity * b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0)
                                            ELSE a.Quantity * b.CostPerPurchaseUnit END), 0) AS TotalCost,
                            ISNULL(SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN (CASE WHEN a.AllocationID IS NULL THEN d.SubTotal ELSE a.Quantity * a.UnitPrice END) ELSE 0 END), 0) AS CreditRev,
                            ISNULL(SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN (CASE WHEN a.AllocationID IS NULL THEN d.SubTotal ELSE a.Quantity * a.UnitPrice END) ELSE 0 END), 0) AS CashRev
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                        LEFT JOIN dbo.Bar_Sale_Batch_Allocations a ON a.SaleDetailID = d.SaleDetailID
                        LEFT JOIN dbo.Bar_Stock_Batches b ON b.BatchID = a.BatchID
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID = b.PurchaseItemID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)";
                    using (SqlCommand cmd = new SqlCommand(kpiSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                totalRev = Convert.ToDecimal(r["TotalRev"]);
                                totalCost = Convert.ToDecimal(r["TotalCost"]);
                                totalCredit = Convert.ToDecimal(r["CreditRev"]);
                                totalCash = Convert.ToDecimal(r["CashRev"]);
                            }
                        }
                    }

                    // 2. Consumption by Item Type
                    string catSql = @"
                        SELECT ISNULL(c.CategoryName, 'Uncategorized') AS CategoryName,
                               ISNULL(SUM(d.Quantity), 0) AS TotalQty,
                               ISNULL(SUM(d.SubTotal), 0) AS TotalAmt
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                        LEFT JOIN dbo.Bar_Item_Categories c ON c.CategoryID = i.CategoryID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                        GROUP BY ISNULL(c.CategoryName, 'Uncategorized')
                        HAVING ISNULL(SUM(d.SubTotal), 0) > 0
                        ORDER BY TotalAmt DESC";
                    using (SqlCommand cmd = new SqlCommand(catSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read()) catRows.Add(Tuple.Create(r["CategoryName"].ToString(), Convert.ToDecimal(r["TotalQty"]), Convert.ToDecimal(r["TotalAmt"])));
                        }
                    }

                    // 3. Top 8 Items & Profit
                    string itemSql = @"
                        SELECT TOP 8
                               i.ItemName,
                               i.SalesUnit,
                               ISNULL(SUM(d.Quantity), 0) AS TotalQty,
                               ISNULL(SUM(CASE WHEN a.AllocationID IS NULL THEN d.SubTotal ELSE a.Quantity * a.UnitPrice END), 0) AS TotalRev,
                               ISNULL(SUM(CASE WHEN a.AllocationID IS NULL THEN d.Quantity * ISNULL(i.CurrentPurchasePrice, 0)
                                               WHEN pi.PurchaseItemID IS NOT NULL THEN a.Quantity * pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity, 0)
                                               WHEN i.SalesUnit = 'Tot' THEN a.Quantity * b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0)
                                               ELSE a.Quantity * b.CostPerPurchaseUnit END), 0) AS TotalCost
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = d.SaleID
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = d.ItemID
                        LEFT JOIN dbo.Bar_Sale_Batch_Allocations a ON a.SaleDetailID = d.SaleDetailID
                        LEFT JOIN dbo.Bar_Stock_Batches b ON b.BatchID = a.BatchID
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID = b.PurchaseItemID
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                        GROUP BY i.ItemName, i.SalesUnit
                        HAVING ISNULL(SUM(d.SubTotal), 0) > 0
                        ORDER BY TotalRev DESC, TotalQty DESC";
                    using (SqlCommand cmd = new SqlCommand(itemSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                decimal rev = Convert.ToDecimal(r["TotalRev"]);
                                decimal cost = Convert.ToDecimal(r["TotalCost"]);
                                topItems.Add(Tuple.Create(r["ItemName"].ToString(), r["SalesUnit"].ToString(), Convert.ToDecimal(r["TotalQty"]), rev, rev - cost));
                            }
                        }
                    }

                    // 4. Daily Sales Trend (up to 14 active days)
                    string daySql = @"
                        SELECT TOP 14
                               CONVERT(VARCHAR(10), CAST(h.SaleDate AS DATE), 120) AS DayKey,
                               ISNULL(SUM(CASE WHEN h.CustomerType = 'MonthlyAccount' THEN h.TotalAmount ELSE 0 END), 0) AS CreditAmt,
                               ISNULL(SUM(CASE WHEN h.CustomerType IN ('DirectCash', 'Visitor') THEN h.TotalAmount ELSE 0 END), 0) AS CashAmt,
                               ISNULL(SUM(h.TotalAmount), 0) AS TotalAmt
                        FROM dbo.Bar_Sales_Headers h
                        WHERE h.IsCancelled = 0
                          AND h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                          AND (@locId = 0 OR h.LocationID = @locId)
                        GROUP BY CAST(h.SaleDate AS DATE)
                        ORDER BY CAST(h.SaleDate AS DATE) DESC";
                    using (SqlCommand cmd = new SqlCommand(daySql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                        cmd.Parameters.AddWithValue("@tEnd", tEnd);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                dayRows.Add(Tuple.Create(r["DayKey"].ToString(), Convert.ToDecimal(r["CreditAmt"]), Convert.ToDecimal(r["CashAmt"]), Convert.ToDecimal(r["TotalAmt"])));
                            }
                        }
                    }
                    dayRows.Reverse(); // chronological order

                    // 5. Stock Health / Low Stock Alerts
                    string stockSql = @"
                        ;WITH avail AS (
                            SELECT ItemID, ISNULL(SUM(RemainingQuantity), 0) AS AvailQty
                            FROM dbo.Bar_Stock_Batches
                            WHERE RemainingQuantity > 0
                              AND (@locId = 0 OR LocationID = @locId)
                            GROUP BY ItemID
                        )
                        SELECT i.ItemName, i.SalesUnit, ISNULL(a.AvailQty, 0) AS AvailQty, ISNULL(i.MinStockAlert, 5) AS MinAlert
                        FROM dbo.Bar_Items i
                        LEFT JOIN avail a ON a.ItemID = i.ItemID
                        WHERE i.IsActive = 1
                          AND ISNULL(a.AvailQty, 0) <= ISNULL(i.MinStockAlert, 5)
                        ORDER BY ISNULL(a.AvailQty, 0) ASC, i.ItemName ASC";
                    using (SqlCommand cmd = new SqlCommand(stockSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                lowStockCount++;
                                if (lowStockRows.Count < 8)
                                {
                                    lowStockRows.Add(Tuple.Create(r["ItemName"].ToString(), r["SalesUnit"].ToString(), Convert.ToDecimal(r["AvailQty"]), Convert.ToInt32(r["MinAlert"])));
                                }
                            }
                        }
                    }
                }

                // Populate KPI Cards
                decimal grossProfit = totalRev - totalCost;
                decimal marginPct = totalRev > 0 ? (grossProfit / totalRev) * 100m : 0m;
                decimal creditPct = totalRev > 0 ? (totalCredit / totalRev) * 100m : 0m;
                decimal cashPct = totalRev > 0 ? 100m - creditPct : 0m;

                lblAnaTotalRevenue.Text = totalRev.ToString("N2");
                lblAnaTotalCost.Text = totalCost.ToString("N2");
                lblAnaProfitMargin.Text = $"Rs. {grossProfit:N2} ({marginPct:0.0}%)";
                lblAnaPaySplit.Text = $"<span class='text-primary'>{creditPct:0.0}% Credit</span> / <span class='text-success'>{cashPct:0.0}% Cash</span>";
                lblAnaLowStockCount.Text = lowStockCount.ToString("N0");

                string[] palette = { "#1d4ed8", "#16a34a", "#f59e0b", "#7c3aed", "#dc2626", "#0891b2", "#64748b" };

                // Render Chart A: Item Types Donut
                if (catRows.Count == 0)
                {
                    litAnaItemTypes.Text = "<div class='text-center text-muted small py-4'>No consumption data in selected period.</div>";
                }
                else
                {
                    decimal catGrand = 0;
                    foreach (var c in catRows) catGrand += c.Item3;
                    double radius = 56.0, circ = 2.0 * Math.PI * radius, offset = 0.0;
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<div class='d-flex align-items-center gap-3 flex-wrap'>");
                    sb.Append("<div class='flex-shrink-0 text-center'><svg width='146' height='146' viewBox='0 0 150 150'>");
                    sb.Append("<circle cx='75' cy='75' r='56' fill='none' stroke='#e2e8f0' stroke-width='22'></circle>");
                    for (int i = 0; i < catRows.Count; i++)
                    {
                        double frac = catGrand > 0 ? (double)(catRows[i].Item3 / catGrand) : 0.0;
                        double segLen = frac * circ;
                        string col = palette[i % palette.Length];
                        sb.AppendFormat(CultureInfo.InvariantCulture,
                            "<circle cx='75' cy='75' r='56' fill='none' stroke='{0}' stroke-width='22' stroke-dasharray='{1:0.##} {2:0.##}' stroke-dashoffset='{3:0.##}' transform='rotate(-90 75 75)'><title>{4}: Rs. {5:N2} ({6:0.0}%)</title></circle>",
                            col, segLen, circ, -offset, HttpUtility.HtmlEncode(catRows[i].Item1), catRows[i].Item3, frac * 100.0);
                        offset += segLen;
                    }
                    sb.Append($"<text x='75' y='71' text-anchor='middle' font-size='10' fill='#64748b' font-weight='bold'>CATEGORIES</text>");
                    sb.Append($"<text x='75' y='86' text-anchor='middle' font-size='12' fill='#0f172a' font-weight='bold'>{catRows.Count}</text>");
                    sb.Append("</svg></div><div class='flex-grow-1 small' style='min-width: 190px;'>");
                    for (int i = 0; i < catRows.Count; i++)
                    {
                        decimal pct = catGrand > 0 ? (catRows[i].Item3 / catGrand) * 100m : 0m;
                        string col = palette[i % palette.Length];
                        sb.Append("<div class='d-flex justify-content-between align-items-center mb-1'>");
                        sb.Append($"<span class='text-truncate me-2'><span style='display:inline-block;width:10px;height:10px;border-radius:2px;background:{col};margin-right:6px;'></span><strong>{Server.HtmlEncode(catRows[i].Item1)}</strong> <span class='text-muted'>({catRows[i].Item2:0.##})</span></span>");
                        sb.Append($"<span class='text-nowrap fw-bold'>{pct:0.0}% &bull; Rs. {catRows[i].Item3:N0}</span>");
                        sb.Append("</div>");
                    }
                    sb.Append("</div></div>");
                    litAnaItemTypes.Text = sb.ToString();
                }

                // Render Chart B: Top Items & Profit
                if (topItems.Count == 0)
                {
                    litAnaTopItems.Text = "<div class='text-center text-muted small py-4'>No item sales in selected period.</div>";
                }
                else
                {
                    decimal maxRev = 0;
                    foreach (var it in topItems) if (it.Item4 > maxRev) maxRev = it.Item4;
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < topItems.Count; i++)
                    {
                        var it = topItems[i];
                        decimal wPct = maxRev > 0 ? Math.Max(4m, (it.Item4 / maxRev) * 100m) : 0m;
                        string col = palette[i % palette.Length];
                        sb.Append("<div class='mb-2 small'>");
                        sb.Append("<div class='d-flex justify-content-between mb-1'>");
                        sb.Append($"<span class='fw-bold text-truncate me-2'>{Server.HtmlEncode(it.Item1)} <span class='text-muted fw-normal'>({it.Item3:0.##} {Server.HtmlEncode(it.Item2)})</span></span>");
                        sb.Append($"<span class='text-nowrap'><strong>Rs. {it.Item4:N0}</strong> <span class='text-success'>(+{it.Item5:N0})</span></span>");
                        sb.Append("</div>");
                        sb.AppendFormat(CultureInfo.InvariantCulture,
                            "<div class='progress' style='height: 9px; background-color: #e2e8f0;'><div class='progress-bar' style='width:{0:0.#}%; background-color:{1};'></div></div>",
                            wPct, col);
                        sb.Append("</div>");
                    }
                    litAnaTopItems.Text = sb.ToString();
                }

                // Render Chart C: Daily Trend (Credit vs Cash)
                if (dayRows.Count == 0)
                {
                    litAnaDailyTrend.Text = "<div class='text-center text-muted small py-4'>No daily sales activity in selected period.</div>";
                }
                else
                {
                    decimal maxDay = 0;
                    foreach (var d in dayRows) if (d.Item4 > maxDay) maxDay = d.Item4;
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<div class='small mb-2'><span class='badge bg-primary me-1'>Credit</span><span class='badge bg-success'>Cash / Visitor</span></div>");
                    foreach (var d in dayRows)
                    {
                        decimal credW = maxDay > 0 ? (d.Item2 / maxDay) * 100m : 0m;
                        decimal cashW = maxDay > 0 ? (d.Item3 / maxDay) * 100m : 0m;
                        sb.Append("<div class='mb-2 small'>");
                        sb.Append($"<div class='d-flex justify-content-between mb-1'><strong>{Server.HtmlEncode(d.Item1)}</strong><span class='fw-bold'>Rs. {d.Item4:N0}</span></div>");
                        sb.AppendFormat(CultureInfo.InvariantCulture,
                            "<div class='progress' style='height: 10px; background-color: #e2e8f0;'><div class='progress-bar bg-primary' style='width:{0:0.#}%' title='Credit: Rs. {2:N2}'></div><div class='progress-bar bg-success' style='width:{1:0.#}%' title='Cash: Rs. {3:N2}'></div></div>",
                            credW, cashW, d.Item2, d.Item3);
                        sb.Append("</div>");
                    }
                    litAnaDailyTrend.Text = sb.ToString();
                }

                // Render Chart D: Low Stock & Reorder Alerts
                if (lowStockRows.Count == 0)
                {
                    litAnaStockAlerts.Text = "<div class='alert alert-success py-2 px-3 small mb-0'><i class='fas fa-check-circle me-1'></i> All active bar items are currently above minimum stock levels.</div>";
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var st in lowStockRows)
                    {
                        decimal ratio = st.Item4 > 0 ? Math.Min(100m, (st.Item3 / st.Item4) * 100m) : 0m;
                        string barClass = st.Item3 <= 0 ? "bg-danger" : "bg-warning";
                        sb.Append("<div class='mb-2 small'>");
                        sb.Append("<div class='d-flex justify-content-between mb-1'>");
                        sb.Append($"<span class='fw-bold text-truncate me-2'>{Server.HtmlEncode(st.Item1)}</span>");
                        sb.Append($"<span class='text-nowrap {(st.Item3 <= 0 ? "text-danger fw-bold" : "text-dark fw-bold")}'>Avail: {st.Item3:0.##} / Min: {st.Item4} {Server.HtmlEncode(st.Item2)}</span>");
                        sb.Append("</div>");
                        sb.AppendFormat(CultureInfo.InvariantCulture,
                            "<div class='progress' style='height: 8px; background-color: #fee2e2;'><div class='progress-bar {1}' style='width:{0:0.#}%;'></div></div>",
                            Math.Max(ratio, 3m), barClass);
                        sb.Append("</div>");
                    }
                    litAnaStockAlerts.Text = sb.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading Common Bar Analysis: " + ex.Message, "danger");
            }
        }

        #endregion

        #region Stock Report

        private void LoadStockCategoriesDropdown()
        {
            try
            {
                string prev = ddlStockCategory.SelectedValue;
                ddlStockCategory.Items.Clear();
                ddlStockCategory.Items.Add(new ListItem("All Categories", "0"));
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Bar_Item_Categories WHERE IsActive = 1 ORDER BY DisplayOrder, CategoryName", conn))
                {
                    conn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ddlStockCategory.Items.Add(new ListItem(r["CategoryName"].ToString(), r["CategoryID"].ToString()));
                        }
                    }
                }
                if (!string.IsNullOrEmpty(prev) && ddlStockCategory.Items.FindByValue(prev) != null)
                {
                    ddlStockCategory.SelectedValue = prev;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading stock categories: " + ex.Message, "danger");
            }
        }

        protected void btnLoadStockReport_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadStockReport();
        }

        protected void ddlStockFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadStockReport();
        }

        protected void btnStockKpiFilter_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LinkButton btn = sender as LinkButton;
            string targetMode = (btn != null && !string.IsNullOrEmpty(btn.CommandArgument))
                ? btn.CommandArgument.Trim().ToUpperInvariant()
                : "ALL";
            if (ddlStockStatus.Items.FindByValue(targetMode) != null)
            {
                ddlStockStatus.SelectedValue = targetMode;
            }
            LoadStockReport();
        }

        protected void btnExportStockExcel_Click(object sender, EventArgs e)
        {
            LoadStockReport();
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
            ExportGridToExcel(gvStockReport, $"Bar_Stock_Report_{stamp}.xlsx", "Stock Report");
        }

        private void LoadStockReport()
        {
            pnlStockBatchModal.Visible = false;
            int locId = 0;
            if (ddlStockStation.SelectedItem != null) int.TryParse(ddlStockStation.SelectedValue, out locId);
            int catId = 0;
            if (ddlStockCategory.SelectedItem != null) int.TryParse(ddlStockCategory.SelectedValue, out catId);
            string stockMode = (ddlStockStatus.SelectedValue ?? "ALL").Trim().ToUpperInvariant();

            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ItemID", typeof(int));
                dt.Columns.Add("StationName", typeof(string));
                dt.Columns.Add("ItemCode", typeof(string));
                dt.Columns.Add("ItemName", typeof(string));
                dt.Columns.Add("CategoryName", typeof(string));
                dt.Columns.Add("BatchDisplay", typeof(string));
                dt.Columns.Add("ReceivedDateDisplay", typeof(string));
                dt.Columns.Add("SourceReference", typeof(string));
                dt.Columns.Add("UnitDisplay", typeof(string));
                dt.Columns.Add("AvailableStock", typeof(decimal));
                dt.Columns.Add("StockQtyDisplay", typeof(string));
                dt.Columns.Add("MinStockAlert", typeof(int));
                dt.Columns.Add("UnitPurchasePrice", typeof(decimal));
                dt.Columns.Add("UnitSellingPrice", typeof(decimal));
                dt.Columns.Add("TotalCostValue", typeof(decimal));
                dt.Columns.Add("TotalSellValue", typeof(decimal));
                dt.Columns.Add("ExpectedProfit", typeof(decimal));
                dt.Columns.Add("ActiveBatchCount", typeof(int));
                dt.Columns.Add("StockStatusText", typeof(string));

                int inStockCount = 0, lowStockCount = 0, outStockCount = 0;
                decimal grandCostValue = 0m, grandSellValue = 0m;
                HashSet<int> countedItems = new HashSet<int>();

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string sql = @"
                        ;WITH itemTotals AS (
                            SELECT ItemID,
                                   ISNULL(SUM(RemainingQuantity), 0) AS TotalItemStock,
                                   COUNT(*) AS ActiveBatchCount
                            FROM dbo.Bar_Stock_Batches
                            WHERE RemainingQuantity > 0
                              AND (@locId = 0 OR LocationID = @locId)
                            GROUP BY ItemID
                        )
                        SELECT i.ItemID,
                               i.ItemCode,
                               i.ItemName,
                               c.CategoryName,
                               i.PurchaseUnit,
                               i.SalesUnit,
                               CASE WHEN i.TotVolumeML > 0 THEN FLOOR(i.BottleVolumeML / i.TotVolumeML) ELSE 1 END AS TotsPerBottle,
                               ISNULL(i.MinStockAlert, 5) AS MinStockAlert,
                               ISNULL(it.TotalItemStock, 0) AS TotalItemStock,
                               ISNULL(it.ActiveBatchCount, 0) AS ActiveBatchCount,
                               ISNULL(loc.StationName, '-') AS StationName,
                               ISNULL(b.BatchID, 0) AS BatchID,
                               b.ReceivedDate,
                               CASE
                                   WHEN b.BatchID IS NULL THEN '-'
                                   WHEN p.PurchaseID IS NOT NULL THEN
                                       COALESCE(NULLIF(LTRIM(RTRIM(p.PurchaseReference)), ''), '#' + CONVERT(varchar(20), p.PurchaseID))
                                       + CASE WHEN ISNULL(LTRIM(RTRIM(p.InvoiceNumber)), '') <> '' THEN ' (Inv: ' + p.InvoiceNumber + ')' ELSE '' END
                                   WHEN b.IsOpeningStock = 1 THEN 'Opening Stock'
                                   ELSE 'Stock Adjustment / Receipt'
                               END AS SourceReference,
                               ISNULL(b.RemainingQuantity, 0) AS BatchRemaining,
                               CASE WHEN b.BatchID IS NOT NULL THEN
                                         CASE WHEN pi.PurchaseItemID IS NOT NULL THEN (pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity, 0))
                                              WHEN i.SalesUnit = 'Tot' THEN (b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0))
                                              ELSE b.CostPerPurchaseUnit END
                                    WHEN i.SalesUnit = 'Tot' AND i.TotVolumeML > 0 THEN ISNULL(i.CurrentPurchasePrice, 0) / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0)
                                    ELSE ISNULL(i.CurrentPurchasePrice, 0) END AS UnitPurchasePrice,
                               CASE WHEN b.BatchID IS NOT NULL THEN ISNULL(b.SellingPricePerSalesUnit, 0)
                                    ELSE ISNULL(i.CurrentSalesPrice, 0) END AS UnitSellingPrice
                        FROM dbo.Bar_Items i
                        INNER JOIN dbo.Bar_Item_Categories c ON c.CategoryID = i.CategoryID
                        LEFT JOIN itemTotals it ON it.ItemID = i.ItemID
                        LEFT JOIN dbo.Bar_Stock_Batches b ON b.ItemID = i.ItemID AND b.RemainingQuantity > 0 AND (@locId = 0 OR b.LocationID = @locId)
                        LEFT JOIN dbo.Bar_Locations loc ON loc.LocationID = b.LocationID
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID = b.PurchaseItemID
                        LEFT JOIN dbo.Bar_Purchases p ON p.PurchaseID = pi.PurchaseID
                        WHERE i.IsActive = 1
                          AND (@catId = 0 OR i.CategoryID = @catId)
                        ORDER BY c.DisplayOrder, i.ItemName, loc.StationName, b.ReceivedDate, b.BatchID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@catId", catId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int itemId = Convert.ToInt32(r["ItemID"]);
                                decimal totalItemAvail = Convert.ToDecimal(r["TotalItemStock"]);
                                decimal batchAvail = Convert.ToDecimal(r["BatchRemaining"]);
                                int minAlert = Convert.ToInt32(r["MinStockAlert"]);
                                long batchId = Convert.ToInt64(r["BatchID"]);
                                decimal unitPurchase = Convert.ToDecimal(r["UnitPurchasePrice"]);
                                decimal unitSelling = Convert.ToDecimal(r["UnitSellingPrice"]);
                                decimal costVal = (batchId > 0) ? batchAvail * unitPurchase : 0m;
                                decimal sellVal = (batchId > 0) ? batchAvail * unitSelling : 0m;

                                string statusText;
                                if (totalItemAvail <= 0) statusText = "Out of Stock";
                                else if (totalItemAvail <= minAlert) statusText = "Low Stock";
                                else statusText = "In Stock";

                                if (countedItems.Add(itemId))
                                {
                                    if (totalItemAvail <= 0) outStockCount++;
                                    else if (totalItemAvail <= minAlert) lowStockCount++;
                                    else inStockCount++;
                                }

                                if (stockMode == "INSTOCK" && batchAvail <= 0) continue;
                                if (stockMode == "HEALTHY" && (totalItemAvail <= minAlert || batchAvail <= 0)) continue;
                                if (stockMode == "LOW" && (totalItemAvail <= 0 || totalItemAvail > minAlert || batchAvail <= 0)) continue;
                                if (stockMode == "OUT" && totalItemAvail > 0) continue;

                                grandCostValue += costVal;
                                grandSellValue += sellVal;

                                string pUnit = r["PurchaseUnit"].ToString();
                                string sUnit = r["SalesUnit"].ToString();
                                decimal totsPerBottle = Convert.ToDecimal(r["TotsPerBottle"]);
                                string unitDisp = string.Equals(pUnit, sUnit, StringComparison.OrdinalIgnoreCase) ? sUnit : $"{pUnit} -> {sUnit}";

                                string qtyDisp = $"{batchAvail:0.##} {sUnit}";
                                if (string.Equals(sUnit, "Tot", StringComparison.OrdinalIgnoreCase) && string.Equals(pUnit, "Bottle", StringComparison.OrdinalIgnoreCase) && totsPerBottle > 1 && batchAvail > 0)
                                {
                                    decimal approxBottles = batchAvail / totsPerBottle;
                                    qtyDisp += $" (~{approxBottles:0.#} {pUnit}s)";
                                }

                                string batchDisp = (batchId > 0) ? $"#{batchId}" : "-";
                                string recDateDisp = (r["ReceivedDate"] != DBNull.Value)
                                    ? Convert.ToDateTime(r["ReceivedDate"]).ToString("yyyy-MM-dd HH:mm")
                                    : "-";

                                dt.Rows.Add(
                                    itemId,
                                    r["StationName"].ToString(),
                                    r["ItemCode"].ToString(),
                                    r["ItemName"].ToString(),
                                    r["CategoryName"].ToString(),
                                    batchDisp,
                                    recDateDisp,
                                    r["SourceReference"].ToString(),
                                    unitDisp,
                                    batchAvail,
                                    qtyDisp,
                                    minAlert,
                                    Math.Round(unitPurchase, 2),
                                    Math.Round(unitSelling, 2),
                                    Math.Round(costVal, 2),
                                    Math.Round(sellVal, 2),
                                    Math.Round(sellVal - costVal, 2),
                                    Convert.ToInt32(r["ActiveBatchCount"]),
                                    statusText
                                );
                            }
                        }
                    }
                }

                lblStockListedCount.Text = dt.Rows.Count.ToString("N0");
                lblStockInStockCount.Text = inStockCount.ToString("N0");
                lblStockLowCount.Text = lowStockCount.ToString("N0");
                lblStockOutCount.Text = outStockCount.ToString("N0");
                lblStockTotalCostValue.Text = grandCostValue.ToString("N2");
                lblStockTotalSellValue.Text = grandSellValue.ToString("N2");
                lblStockExpectedProfit.Text = (grandSellValue - grandCostValue).ToString("N2");

                pnlStockKpiAll.Attributes["data-btn"] = btnStockKpiAll.ClientID;
                pnlStockKpiHealthy.Attributes["data-btn"] = btnStockKpiHealthy.ClientID;
                pnlStockKpiLow.Attributes["data-btn"] = btnStockKpiLow.ClientID;
                pnlStockKpiOut.Attributes["data-btn"] = btnStockKpiOut.ClientID;

                pnlStockKpiAll.Style["background-color"] = (stockMode == "ALL" || stockMode == "INSTOCK") ? "#ccfbf1" : "#f8fbfd";
                pnlStockKpiAll.Style["border-width"] = (stockMode == "ALL" || stockMode == "INSTOCK") ? "2px" : "1px";
                pnlStockKpiHealthy.Style["background-color"] = (stockMode == "HEALTHY") ? "#dcfce7" : "#f8fbfd";
                pnlStockKpiHealthy.Style["border-width"] = (stockMode == "HEALTHY") ? "2px" : "1px";
                pnlStockKpiLow.Style["background-color"] = (stockMode == "LOW") ? "#fef3c7" : "#f8fbfd";
                pnlStockKpiLow.Style["border-width"] = (stockMode == "LOW") ? "2px" : "1px";
                pnlStockKpiOut.Style["background-color"] = (stockMode == "OUT") ? "#fee2e2" : "#f8fbfd";
                pnlStockKpiOut.Style["border-width"] = (stockMode == "OUT") ? "2px" : "1px";

                gvStockReport.ShowFooter = (dt.Rows.Count > 0);
                gvStockReport.DataSource = dt;
                gvStockReport.DataBind();
                if (gvStockReport.FooterRow != null && dt.Rows.Count > 0)
                {
                    gvStockReport.FooterRow.CssClass = "grand-total-row table-secondary fw-bold";
                    gvStockReport.FooterRow.Cells[0].Text = "GRAND TOTAL";
                    gvStockReport.FooterRow.Cells[0].CssClass = "fw-bold text-dark";
                    gvStockReport.FooterRow.Cells[12].Text = grandCostValue.ToString("N2");
                    gvStockReport.FooterRow.Cells[12].CssClass = "text-end fw-bold text-dark text-nowrap";
                    gvStockReport.FooterRow.Cells[13].Text = grandSellValue.ToString("N2");
                    gvStockReport.FooterRow.Cells[13].CssClass = "text-end fw-bold text-primary text-nowrap";
                    gvStockReport.FooterRow.Cells[14].Text = (grandSellValue - grandCostValue).ToString("N2");
                    gvStockReport.FooterRow.Cells[14].CssClass = "text-end fw-bold text-success text-nowrap";
                }

                if (!string.IsNullOrWhiteSpace(txtStockSearch.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "reapplyStockFilter", "filterStockReportTable();", true);
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading Stock Report: " + ex.Message, "danger");
            }
        }

        protected void gvStockReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "StockStatusText"));
            if (e.Row.Cells.Count > 15)
            {
                if (status == "Out of Stock") e.Row.Cells[15].CssClass = "text-center fw-bold text-danger text-nowrap";
                else if (status == "Low Stock") e.Row.Cells[15].CssClass = "text-center fw-bold text-warning text-nowrap";
                else e.Row.Cells[15].CssClass = "text-center fw-bold text-success text-nowrap";
            }
            LinkButton btnBatches = e.Row.FindControl("btnViewStockBatches") as LinkButton;
            if (btnBatches != null)
            {
                int batchCnt = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ActiveBatchCount"));
                btnBatches.Visible = batchCnt > 0;
            }
        }

        protected void gvStockReport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewItemBatches")
            {
                int itemId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out itemId) && itemId > 0)
                {
                    LoadStockItemBatchesModal(itemId);
                }
            }
        }

        private void LoadStockItemBatchesModal(int itemId)
        {
            int locId = 0;
            if (ddlStockStation.SelectedItem != null) int.TryParse(ddlStockStation.SelectedValue, out locId);
            string stationLabel = ddlStockStation.SelectedItem != null ? ddlStockStation.SelectedItem.Text : "All Stations";

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    string itemName = "-", itemCode = "-", categoryName = "-", salesUnit = "";
                    using (SqlCommand cmdItem = new SqlCommand(@"
                        SELECT i.ItemName, i.ItemCode, i.SalesUnit, c.CategoryName
                        FROM dbo.Bar_Items i
                        INNER JOIN dbo.Bar_Item_Categories c ON c.CategoryID = i.CategoryID
                        WHERE i.ItemID = @itemId", conn))
                    {
                        cmdItem.Parameters.AddWithValue("@itemId", itemId);
                        using (SqlDataReader r = cmdItem.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                itemName = r["ItemName"].ToString();
                                itemCode = r["ItemCode"].ToString();
                                salesUnit = r["SalesUnit"].ToString();
                                categoryName = r["CategoryName"].ToString();
                            }
                        }
                    }

                    DataTable dt = new DataTable();
                    string batchSql = @"
                        SELECT loc.StationName,
                               b.BatchID,
                               b.ReceivedDate,
                               CASE
                                   WHEN p.PurchaseID IS NOT NULL THEN
                                       COALESCE(NULLIF(LTRIM(RTRIM(p.PurchaseReference)), ''), '#' + CONVERT(varchar(20), p.PurchaseID))
                                       + CASE WHEN ISNULL(LTRIM(RTRIM(p.InvoiceNumber)), '') <> '' THEN ' (Inv: ' + p.InvoiceNumber + ')' ELSE '' END
                                   WHEN b.IsOpeningStock = 1 THEN 'Opening Stock'
                                   ELSE 'Stock Adjustment / Receipt'
                               END AS SourceReference,
                               b.ReceivedQuantity,
                               b.RemainingQuantity,
                               CASE WHEN pi.PurchaseItemID IS NOT NULL THEN (pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity, 0))
                                    WHEN i.SalesUnit = 'Tot' THEN (b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0))
                                    ELSE b.CostPerPurchaseUnit END AS UnitCostPerSalesUnit,
                               b.SellingPricePerSalesUnit,
                               (b.RemainingQuantity *
                                   CASE WHEN pi.PurchaseItemID IS NOT NULL THEN (pi.UnitCostPrice * pi.ReceivedQuantity / NULLIF(b.ReceivedQuantity, 0))
                                        WHEN i.SalesUnit = 'Tot' THEN (b.CostPerPurchaseUnit / NULLIF(FLOOR(i.BottleVolumeML / NULLIF(i.TotVolumeML, 0)), 0))
                                        ELSE b.CostPerPurchaseUnit END) AS BatchCostValue,
                               (b.RemainingQuantity * b.SellingPricePerSalesUnit) AS BatchSellValue
                        FROM dbo.Bar_Stock_Batches b
                        INNER JOIN dbo.Bar_Items i ON i.ItemID = b.ItemID
                        INNER JOIN dbo.Bar_Locations loc ON loc.LocationID = b.LocationID
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID = b.PurchaseItemID
                        LEFT JOIN dbo.Bar_Purchases p ON p.PurchaseID = pi.PurchaseID
                        WHERE b.ItemID = @itemId
                          AND b.RemainingQuantity > 0
                          AND (@locId = 0 OR b.LocationID = @locId)
                        ORDER BY b.ReceivedDate, b.BatchID";

                    using (SqlCommand cmd = new SqlCommand(batchSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@itemId", itemId);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }

                    decimal totalQty = 0m, totalCost = 0m, totalSell = 0m;
                    foreach (DataRow row in dt.Rows)
                    {
                        totalQty += Convert.ToDecimal(row["RemainingQuantity"]);
                        totalCost += Convert.ToDecimal(row["BatchCostValue"]);
                        totalSell += Convert.ToDecimal(row["BatchSellValue"]);
                    }

                    lblBatchModalItemName.Text = itemName;
                    lblBatchModalItemCode.Text = itemCode;
                    lblBatchModalCategory.Text = categoryName;
                    lblBatchModalStation.Text = stationLabel;
                    lblBatchModalTotalQty.Text = $"{totalQty:0.##} {salesUnit}";
                    lblBatchModalCostValue.Text = totalCost.ToString("N2");
                    lblBatchModalSellValue.Text = totalSell.ToString("N2");

                    gvStockItemBatches.DataSource = dt;
                    gvStockItemBatches.DataBind();
                    pnlStockBatchModal.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading item batches: " + ex.Message, "danger");
            }
        }

        protected void btnCloseStockBatchModal_Click(object sender, EventArgs e)
        {
            pnlStockBatchModal.Visible = false;
        }

        #endregion

        #region User Transactions & System Activity Logs

        private sealed class UserLogEntry
        {
            public DateTime EventDate;
            public string StationName;
            public string OperatorLoginID;
            public string OperatorDisplay;
            public string ModuleKey;
            public string ModuleName;
            public string ActionType;
            public string ReferenceNo;
            public string Details;
            public decimal? AmountValue;
            public string SourceIP;
        }

        private sealed class UserLogSummaryAccum
        {
            public string OperatorLoginID;
            public string OperatorDisplay;
            public int PosCount;
            public int PurchaseCount;
            public int RecoveryCount;
            public int CashBookCount;
            public int StockOpCount;
            public int AuditCount;
            public int TotalCount;
            public DateTime LastActivity;
        }

        protected void btnLoadUserTransactions_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadUserTransactionsReport();
        }

        protected void btnExportUserLogsExcel_Click(object sender, EventArgs e)
        {
            LoadUserTransactionsReport();
            string fStr = (txtUserLogFromDate.Text ?? DateTime.Now.ToString("yyyy-MM-dd")).Trim();
            string tStr = (txtUserLogToDate.Text ?? DateTime.Now.ToString("yyyy-MM-dd")).Trim();
            ExportTwoGridsToExcel(
                gvUserTransactions, "User Activity Logs",
                gvUserLogSummary, "User Summary",
                $"Bar_User_Transactions_{fStr}_to_{tStr}.xlsx");
        }

        private void LoadUserTransactionsReport()
        {
            DateTime fDate, tDate;
            if (!DateTime.TryParse((txtUserLogFromDate.Text ?? "").Trim(), out fDate))
            {
                ShowAlert("Enter a valid From Date for User Transactions.", "warning");
                return;
            }
            if (!DateTime.TryParse((txtUserLogToDate.Text ?? "").Trim(), out tDate) || tDate.Date < fDate.Date)
            {
                ShowAlert("Enter a valid To Date on or after From Date.", "warning");
                return;
            }
            DateTime tEnd = tDate.Date.AddDays(1);

            int locId = 0;
            if (ddlUserLogStation.SelectedItem != null) int.TryParse(ddlUserLogStation.SelectedValue, out locId);
            string moduleFilter = (ddlUserLogModule.SelectedValue ?? "ALL").Trim().ToUpperInvariant();
            string selectedUser = (ddlUserLogOperator.SelectedValue ?? "").Trim();
            string search = (txtUserLogSearch.Text ?? "").Trim();

            var rawEntries = new List<UserLogEntry>();

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // 1. System / Admin Audit Logs (Bar_Audit_Log)
                    if (moduleFilter == "ALL" || moduleFilter == "AUDIT")
                    {
                        string auditSql = @"
                            SELECT a.EventTime,
                                   ISNULL(l.StationName, 'System / All') AS StationName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(a.OperatorLoginID)), ''), 'SYSTEM') AS OperatorLoginID,
                                   a.ActionType,
                                   a.Details,
                                   ISNULL(a.IPAddress, '-') AS IPAddress
                            FROM dbo.Bar_Audit_Log a
                            LEFT JOIN dbo.Bar_Locations l ON l.LocationID = a.LocationID
                            WHERE a.EventTime >= @fDate AND a.EventTime < @tEnd
                              AND (@locId = 0 OR a.LocationID = @locId OR a.LocationID IS NULL)";
                        using (SqlCommand cmd = new SqlCommand(auditSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["EventTime"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["OperatorLoginID"].ToString(),
                                        ModuleKey = "AUDIT",
                                        ModuleName = "Audit Log",
                                        ActionType = r["ActionType"].ToString(),
                                        ReferenceNo = "-",
                                        Details = r["Details"].ToString(),
                                        AmountValue = null,
                                        SourceIP = r["IPAddress"].ToString()
                                    });
                                }
                            }
                        }
                    }

                    // 2. POS Sales & Cancellations
                    if (moduleFilter == "ALL" || moduleFilter == "POS")
                    {
                        string posSql = @"
                            SELECT h.SaleDate,
                                   l.StationName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(h.OperatorLoginID)), ''), 'SYSTEM') AS OperatorLoginID,
                                   h.ReceiptNo,
                                   h.CustomerType,
                                   h.CustomerName,
                                   h.TotalAmount,
                                   h.IsCancelled
                            FROM dbo.Bar_Sales_Headers h
                            INNER JOIN dbo.Bar_Locations l ON l.LocationID = h.LocationID
                            WHERE h.SaleDate >= @fDate AND h.SaleDate < @tEnd
                              AND (@locId = 0 OR h.LocationID = @locId)";
                        using (SqlCommand cmd = new SqlCommand(posSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    bool cancelled = Convert.ToBoolean(r["IsCancelled"]);
                                    string cType = r["CustomerType"].ToString();
                                    string payLabel = (cType == "MonthlyAccount") ? "Credit Sale" : "Cash Sale";
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["SaleDate"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["OperatorLoginID"].ToString(),
                                        ModuleKey = "POS",
                                        ModuleName = "POS Sale",
                                        ActionType = cancelled ? $"POS Sale Cancelled ({payLabel})" : $"POS {payLabel}",
                                        ReferenceNo = r["ReceiptNo"].ToString(),
                                        Details = "Customer: " + r["CustomerName"].ToString(),
                                        AmountValue = Convert.ToDecimal(r["TotalAmount"]),
                                        SourceIP = "POS Counter"
                                    });
                                }
                            }
                        }
                    }

                    // 3. Purchases & Approvals
                    if (moduleFilter == "ALL" || moduleFilter == "PURCHASE")
                    {
                        string purSql = @"
                            SELECT p.CreatedDate,
                                   l.StationName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(p.OperatorLoginID)), ''), 'SYSTEM') AS OperatorLoginID,
                                   COALESCE(NULLIF(LTRIM(RTRIM(p.PurchaseReference)), ''), p.InvoiceNumber) AS RefNo,
                                   p.InvoiceNumber,
                                   p.PaymentMethod,
                                   ISNULL(p.ApprovalStatus, 'Approved') AS ApprovalStatus,
                                   p.TotalAmount
                            FROM dbo.Bar_Purchases p
                            INNER JOIN dbo.Bar_Locations l ON l.LocationID = p.LocationID
                            WHERE p.CreatedDate >= @fDate AND p.CreatedDate < @tEnd
                              AND (@locId = 0 OR p.LocationID = @locId)";
                        using (SqlCommand cmd = new SqlCommand(purSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["CreatedDate"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["OperatorLoginID"].ToString(),
                                        ModuleKey = "PURCHASE",
                                        ModuleName = "Purchase",
                                        ActionType = "Purchase Entry (" + r["ApprovalStatus"].ToString() + ")",
                                        ReferenceNo = r["RefNo"].ToString(),
                                        Details = $"Inv: {r["InvoiceNumber"]} | Payment: {r["PaymentMethod"]}",
                                        AmountValue = Convert.ToDecimal(r["TotalAmount"]),
                                        SourceIP = "Stock Receiving"
                                    });
                                }
                            }
                        }

                        string appSql = @"
                            SELECT p.DecisionDate,
                                   l.StationName,
                                   LTRIM(RTRIM(p.ApproverNIC)) AS ApproverNIC,
                                   COALESCE(NULLIF(LTRIM(RTRIM(p.PurchaseReference)), ''), p.InvoiceNumber) AS RefNo,
                                   p.InvoiceNumber,
                                   ISNULL(p.ApprovalStatus, 'Approved') AS ApprovalStatus,
                                   ISNULL(p.DecisionReason, '') AS DecisionReason,
                                   p.TotalAmount
                            FROM dbo.Bar_Purchases p
                            INNER JOIN dbo.Bar_Locations l ON l.LocationID = p.LocationID
                            WHERE NULLIF(LTRIM(RTRIM(p.ApproverNIC)), '') IS NOT NULL
                              AND p.DecisionDate IS NOT NULL
                              AND p.DecisionDate >= @fDate AND p.DecisionDate < @tEnd
                              AND (@locId = 0 OR p.LocationID = @locId)";
                        using (SqlCommand cmd = new SqlCommand(appSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string reason = r["DecisionReason"].ToString().Trim();
                                    string det = $"Inv: {r["InvoiceNumber"]}" + (string.IsNullOrEmpty(reason) ? "" : $" | Remarks: {reason}");
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["DecisionDate"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["ApproverNIC"].ToString(),
                                        ModuleKey = "PURCHASE",
                                        ModuleName = "Purchase",
                                        ActionType = "Purchase " + r["ApprovalStatus"].ToString(),
                                        ReferenceNo = r["RefNo"].ToString(),
                                        Details = det,
                                        AmountValue = Convert.ToDecimal(r["TotalAmount"]),
                                        SourceIP = "Stock Authorization"
                                    });
                                }
                            }
                        }
                    }

                    // 4. Recoveries & Settlements
                    if (moduleFilter == "ALL" || moduleFilter == "RECOVERY")
                    {
                        string recSql = @"
                            SELECT r.CreatedDate,
                                   l.StationName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(r.OperatorLoginID)), ''), 'SYSTEM') AS OperatorLoginID,
                                   r.RecoveryReceiptNo,
                                   r.PaymentType,
                                   r.RecoveryStatus,
                                   ISNULL(NULLIF(LTRIM(RTRIM(ISNULL(r.Remarks, ''))), ''), 'Bill Settlement Recovery') AS Remarks,
                                   r.AmountReceived
                            FROM dbo.Bar_Recoveries r
                            INNER JOIN dbo.Bar_Locations l ON l.LocationID = r.ProcessingLocationID
                            WHERE r.CreatedDate >= @fDate AND r.CreatedDate < @tEnd
                              AND (@locId = 0 OR r.ProcessingLocationID = @locId)";
                        using (SqlCommand cmd = new SqlCommand(recSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["CreatedDate"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["OperatorLoginID"].ToString(),
                                        ModuleKey = "RECOVERY",
                                        ModuleName = "Recovery",
                                        ActionType = $"Recovery ({r["PaymentType"]} - {r["RecoveryStatus"]})",
                                        ReferenceNo = r["RecoveryReceiptNo"].ToString(),
                                        Details = r["Remarks"].ToString(),
                                        AmountValue = Convert.ToDecimal(r["AmountReceived"]),
                                        SourceIP = "Settlements"
                                    });
                                }
                            }
                        }
                    }

                    // 5. Cash Book Transactions
                    if (moduleFilter == "ALL" || moduleFilter == "CASHBOOK")
                    {
                        string cbFilter = (moduleFilter == "ALL")
                            ? " AND c.TransType NOT IN ('CASH_SALE', 'DIRECT_BILL_PAYMENT')"
                            : "";
                        string cbSql = $@"
                            SELECT c.TransactionDate,
                                   l.StationName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(c.OperatorLoginID)), ''), 'SYSTEM') AS OperatorLoginID,
                                   c.TransType,
                                   ISNULL(c.ReferenceNo, '-') AS ReferenceNo,
                                   ISNULL(c.Description, '-') AS Description,
                                   CASE WHEN c.CashOut > 0 THEN -c.CashOut ELSE c.CashIn END AS NetAmt
                            FROM dbo.Bar_Cash_Transactions c
                            INNER JOIN dbo.Bar_Locations l ON l.LocationID = c.LocationID
                            WHERE c.TransactionDate >= @fDate AND c.TransactionDate < @tEnd
                              AND (@locId = 0 OR c.LocationID = @locId)
                              {cbFilter}";
                        using (SqlCommand cmd = new SqlCommand(cbSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["TransactionDate"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["OperatorLoginID"].ToString(),
                                        ModuleKey = "CASHBOOK",
                                        ModuleName = "Cash Book",
                                        ActionType = "Cash Book: " + r["TransType"].ToString(),
                                        ReferenceNo = r["ReferenceNo"].ToString(),
                                        Details = r["Description"].ToString(),
                                        AmountValue = Convert.ToDecimal(r["NetAmt"]),
                                        SourceIP = "Cash Ledger"
                                    });
                                }
                            }
                        }
                    }

                    // 6. Stock Damage / Adjustments / Reversals
                    if (moduleFilter == "ALL" || moduleFilter == "STOCK")
                    {
                        string stkSql = @"
                            SELECT l.TransactionDate,
                                   loc.StationName,
                                   ISNULL(NULLIF(LTRIM(RTRIM(l.OperatorLoginID)), ''), 'SYSTEM') AS OperatorLoginID,
                                   l.MovementType,
                                   ISNULL(l.ReferenceNo, '-') AS ReferenceNo,
                                   i.ItemName,
                                   i.SalesUnit,
                                   l.QtyTotsOrUnits,
                                   ISNULL(l.Remarks, '') AS Remarks
                            FROM dbo.Bar_Stock_Ledger l
                            INNER JOIN dbo.Bar_Items i ON i.ItemID = l.ItemID
                            INNER JOIN dbo.Bar_Locations loc ON loc.LocationID = l.LocationID
                            WHERE l.MovementType IN ('DAMAGE_EXPIRED', 'STOCK_ADJUSTMENT', 'SALE_REVERSAL', 'PURCHASE_VOID')
                              AND l.TransactionDate >= @fDate AND l.TransactionDate < @tEnd
                              AND (@locId = 0 OR l.LocationID = @locId)";
                        using (SqlCommand cmd = new SqlCommand(stkSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fDate", fDate.Date);
                            cmd.Parameters.AddWithValue("@tEnd", tEnd);
                            cmd.Parameters.AddWithValue("@locId", locId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    decimal qty = Convert.ToDecimal(r["QtyTotsOrUnits"]);
                                    string rmk = r["Remarks"].ToString().Trim();
                                    string det = $"{r["ItemName"]} ({(qty > 0 ? "+" : "")}{qty:0.##} {r["SalesUnit"]})" +
                                                 (string.IsNullOrEmpty(rmk) ? "" : $" - {rmk}");
                                    rawEntries.Add(new UserLogEntry
                                    {
                                        EventDate = Convert.ToDateTime(r["TransactionDate"]),
                                        StationName = r["StationName"].ToString(),
                                        OperatorLoginID = r["OperatorLoginID"].ToString(),
                                        ModuleKey = "STOCK",
                                        ModuleName = "Stock Op",
                                        ActionType = r["MovementType"].ToString(),
                                        ReferenceNo = r["ReferenceNo"].ToString(),
                                        Details = det,
                                        AmountValue = null,
                                        SourceIP = "Stock Ledger"
                                    });
                                }
                            }
                        }
                    }
                }

                // Resolve operator Rank & Name from CGHRMS
                var operatorNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                if (!string.IsNullOrEmpty(hrmsConnStr) && rawEntries.Count > 0)
                {
                    try
                    {
                        using (SqlConnection hConn = new SqlConnection(hrmsConnStr))
                        using (SqlCommand hCmd = new SqlCommand(@"
                            SELECT LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
                                   LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
                                   LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
                                   LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
                                   LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME
                            FROM dbo.SLCG_Person
                            WHERE ISNULL(NATIONAL_ID, '') <> ''", hConn))
                        {
                            hConn.Open();
                            using (SqlDataReader r = hCmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string pNic = r["NATIONAL_ID"].ToString();
                                    if (string.IsNullOrEmpty(pNic) || operatorNames.ContainsKey(pNic)) continue;
                                    string rank = r["RANK_RATE"].ToString();
                                    string initName = (r["NAME_initial"].ToString() + " " + r["NAME_surname"].ToString()).Trim();
                                    string fullName = !string.IsNullOrEmpty(initName) ? initName : r["FULL_NAME"].ToString();
                                    string disp = (rank + " " + fullName).Trim();
                                    if (!string.IsNullOrEmpty(disp)) operatorNames[pNic] = disp;
                                }
                            }
                        }
                    }
                    catch { }
                }

                // Populate operator dropdown while enriching each entry
                var distinctOps = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var entry in rawEntries)
                {
                    string opId = entry.OperatorLoginID;
                    string opName;
                    entry.OperatorDisplay = operatorNames.TryGetValue(opId, out opName) ? opName : opId;
                    if (!distinctOps.ContainsKey(opId))
                    {
                        distinctOps[opId] = string.Equals(entry.OperatorDisplay, opId, StringComparison.OrdinalIgnoreCase)
                            ? opId
                            : $"{entry.OperatorDisplay} ({opId})";
                    }
                }

                ddlUserLogOperator.Items.Clear();
                ddlUserLogOperator.Items.Add(new ListItem("All System Users", ""));
                foreach (var kv in distinctOps)
                {
                    ddlUserLogOperator.Items.Add(new ListItem(kv.Value, kv.Key));
                }
                if (!string.IsNullOrEmpty(selectedUser) && ddlUserLogOperator.Items.FindByValue(selectedUser) != null)
                {
                    ddlUserLogOperator.SelectedValue = selectedUser;
                }
                else
                {
                    selectedUser = "";
                }

                // Filter by selected operator + text search and build tables
                var filtered = new List<UserLogEntry>();
                foreach (var e in rawEntries)
                {
                    if (!string.IsNullOrEmpty(selectedUser) && !string.Equals(e.OperatorLoginID, selectedUser, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!MatchesDailySearch(search, e.OperatorLoginID, e.OperatorDisplay, e.StationName, e.ModuleName, e.ActionType, e.ReferenceNo, e.Details, e.SourceIP)) continue;
                    filtered.Add(e);
                }

                filtered.Sort((a, b) => b.EventDate.CompareTo(a.EventDate));

                DataTable dtDetails = new DataTable();
                dtDetails.Columns.Add("EventDate", typeof(DateTime));
                dtDetails.Columns.Add("StationName", typeof(string));
                dtDetails.Columns.Add("OperatorDisplay", typeof(string));
                dtDetails.Columns.Add("OperatorLoginID", typeof(string));
                dtDetails.Columns.Add("ModuleName", typeof(string));
                dtDetails.Columns.Add("ActionType", typeof(string));
                dtDetails.Columns.Add("ReferenceNo", typeof(string));
                dtDetails.Columns.Add("Details", typeof(string));
                dtDetails.Columns.Add("AmountDisplay", typeof(string));
                dtDetails.Columns.Add("SourceIP", typeof(string));

                var summaryMap = new Dictionary<string, UserLogSummaryAccum>(StringComparer.OrdinalIgnoreCase);
                int cntSalesRec = 0, cntStockPur = 0, cntAudit = 0;

                foreach (var e in filtered)
                {
                    string amtStr = e.AmountValue.HasValue ? e.AmountValue.Value.ToString("N2") : "-";
                    dtDetails.Rows.Add(e.EventDate, e.StationName, e.OperatorDisplay, e.OperatorLoginID,
                        e.ModuleName, e.ActionType, e.ReferenceNo, e.Details, amtStr, e.SourceIP);

                    UserLogSummaryAccum sumAcc;
                    if (!summaryMap.TryGetValue(e.OperatorLoginID, out sumAcc))
                    {
                        sumAcc = new UserLogSummaryAccum
                        {
                            OperatorLoginID = e.OperatorLoginID,
                            OperatorDisplay = e.OperatorDisplay,
                            LastActivity = e.EventDate
                        };
                        summaryMap[e.OperatorLoginID] = sumAcc;
                    }
                    if (e.EventDate > sumAcc.LastActivity) sumAcc.LastActivity = e.EventDate;
                    sumAcc.TotalCount++;

                    if (e.ModuleKey == "POS") { sumAcc.PosCount++; cntSalesRec++; }
                    else if (e.ModuleKey == "PURCHASE") { sumAcc.PurchaseCount++; cntStockPur++; }
                    else if (e.ModuleKey == "RECOVERY") { sumAcc.RecoveryCount++; cntSalesRec++; }
                    else if (e.ModuleKey == "CASHBOOK") { sumAcc.CashBookCount++; }
                    else if (e.ModuleKey == "STOCK") { sumAcc.StockOpCount++; cntStockPur++; }
                    else if (e.ModuleKey == "AUDIT") { sumAcc.AuditCount++; cntAudit++; }
                }

                var summaryList = new List<UserLogSummaryAccum>(summaryMap.Values);
                summaryList.Sort((a, b) => b.TotalCount.CompareTo(a.TotalCount));

                DataTable dtSummary = new DataTable();
                dtSummary.Columns.Add("OperatorDisplay", typeof(string));
                dtSummary.Columns.Add("OperatorLoginID", typeof(string));
                dtSummary.Columns.Add("PosCount", typeof(int));
                dtSummary.Columns.Add("PurchaseCount", typeof(int));
                dtSummary.Columns.Add("RecoveryCount", typeof(int));
                dtSummary.Columns.Add("CashBookCount", typeof(int));
                dtSummary.Columns.Add("StockOpCount", typeof(int));
                dtSummary.Columns.Add("AuditCount", typeof(int));
                dtSummary.Columns.Add("TotalCount", typeof(int));
                dtSummary.Columns.Add("LastActivity", typeof(DateTime));

                foreach (var s in summaryList)
                {
                    dtSummary.Rows.Add(s.OperatorDisplay, s.OperatorLoginID, s.PosCount, s.PurchaseCount,
                        s.RecoveryCount, s.CashBookCount, s.StockOpCount, s.AuditCount, s.TotalCount, s.LastActivity);
                }

                lblUserLogTotalCount.Text = filtered.Count.ToString("N0");
                lblUserLogUserCount.Text = summaryList.Count.ToString("N0");
                lblUserLogSalesRecCount.Text = cntSalesRec.ToString("N0");
                lblUserLogStockPurCount.Text = cntStockPur.ToString("N0");
                lblUserLogAuditCount.Text = cntAudit.ToString("N0");

                gvUserLogSummary.DataSource = dtSummary;
                gvUserLogSummary.DataBind();

                gvUserTransactions.DataSource = dtDetails;
                gvUserTransactions.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading User Transactions & Logs: " + ex.Message, "danger");
            }
        }

        #endregion

        #region Monthly Recovery Report

        private sealed class MemberRecoveryAccum
        {
            public string NIC;
            public string OfficialNo = "";
            public string RankRate = "";
            public string Name = "";
            public string Station = "";
            public decimal MonthlyRecovery;
            public decimal CashPayment;
            public decimal MessSubAmount;
            public decimal LatestPriorPending;
            public decimal AllocToPriorInMonth;
        }

        private bool GetSelectedRecoveryStation(out int locId, out string stationName)
        {
            locId = 0;
            stationName = "";
            if (ddlRecoveryStation.SelectedItem != null &&
                int.TryParse(ddlRecoveryStation.SelectedValue, out locId) && locId > 0)
            {
                stationName = (ddlRecoveryStation.SelectedItem.Text ?? "").Trim();
                return true;
            }
            return false;
        }

        protected void ddlRecoveryStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            LoadAvailableRecoveryMonthsDropdown();
            GenerateMonthlyRecoveryReport(false);
        }

        protected void txtRecoveryMonth_TextChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            GenerateMonthlyRecoveryReport(false);
            SyncPreviousMonthDropdownSelection(txtRecoveryMonth.Text.Trim());
        }

        protected void btnViewMonthlyRecovery_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            GenerateMonthlyRecoveryReport(false);
            string mYear = txtRecoveryMonth.Text.Trim();
            SyncPreviousMonthDropdownSelection(mYear);
        }

        protected void ddlPreviousRecoveryMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            string selMonth = (ddlPreviousRecoveryMonth.SelectedValue ?? "").Trim();
            if (!string.IsNullOrEmpty(selMonth))
            {
                txtRecoveryMonth.Text = selMonth;
            }
            GenerateMonthlyRecoveryReport(false);
        }

        protected void btnGenerateMonthlyRecovery_Click(object sender, EventArgs e)
        {
            int locId;
            string stationName;
            if (!GetSelectedRecoveryStation(out locId, out stationName))
            {
                ShowAlert("Please select a valid Station before generating Monthly Recovery Sale.", "warning");
                return;
            }

            string monthYear = (txtRecoveryMonth.Text ?? "").Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            if (IsMonthlyRecoveryBatchGenerated(monthYear, locId))
            {
                UpdateRecoveryBatchStateUI(monthYear, locId, stationName);
                ShowAlert($"Monthly Recovery Sale for <strong>{Server.HtmlEncode(stationName)}</strong> ({monthYear}) has already been generated. Please Void it first if you need to re-generate.", "warning");
                return;
            }

            GenerateMonthlyRecoveryReport(true);
            LoadAvailableRecoveryMonthsDropdown();
        }

        private void EnsureMonthlyRecoveryBatchSchema(SqlConnection conn, SqlTransaction tran = null)
        {
            string sql = @"
                IF OBJECT_ID('dbo.Bar_Monthly_Recovery_Batches', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Bar_Monthly_Recovery_Batches (
                        BatchID BIGINT IDENTITY(1,1) PRIMARY KEY,
                        BillingMonthYear VARCHAR(7) NOT NULL,
                        LocationID INT NOT NULL DEFAULT 0,
                        StationName NVARCHAR(100) NULL,
                        BatchStatus VARCHAR(20) NOT NULL DEFAULT 'Generated',
                        MemberCount INT NOT NULL DEFAULT 0,
                        TotalMonthlyRecovery DECIMAL(18,2) NOT NULL DEFAULT 0.00,
                        TotalCashPayment DECIMAL(18,2) NOT NULL DEFAULT 0.00,
                        TotalMessSub DECIMAL(18,2) NOT NULL DEFAULT 0.00,
                        TotalPrevPending DECIMAL(18,2) NOT NULL DEFAULT 0.00,
                        GrandTotalDeduction DECIMAL(18,2) NOT NULL DEFAULT 0.00,
                        GeneratedByNIC VARCHAR(50) NOT NULL,
                        GeneratedDate DATETIME NOT NULL DEFAULT GETDATE(),
                        VoidedByNIC VARCHAR(50) NULL,
                        VoidedDate DATETIME NULL,
                        VoidReason NVARCHAR(250) NULL,
                        CONSTRAINT UQ_Bar_Recovery_Batch_MonthLoc UNIQUE(BillingMonthYear, LocationID)
                    );
                END
                ELSE
                BEGIN
                    IF COL_LENGTH('dbo.Bar_Monthly_Recovery_Batches', 'LocationID') IS NULL
                    BEGIN
                        ALTER TABLE dbo.Bar_Monthly_Recovery_Batches ADD LocationID INT NOT NULL DEFAULT 0;
                        ALTER TABLE dbo.Bar_Monthly_Recovery_Batches ADD StationName NVARCHAR(100) NULL;
                        DECLARE @uqName NVARCHAR(128);
                        SELECT TOP 1 @uqName = kc.name
                        FROM sys.key_constraints kc
                        WHERE kc.parent_object_id = OBJECT_ID('dbo.Bar_Monthly_Recovery_Batches') AND kc.type = 'UQ';
                        IF @uqName IS NOT NULL
                            EXEC('ALTER TABLE dbo.Bar_Monthly_Recovery_Batches DROP CONSTRAINT [' + @uqName + ']');
                        ALTER TABLE dbo.Bar_Monthly_Recovery_Batches ADD CONSTRAINT UQ_Bar_Recovery_Batch_MonthLoc UNIQUE(BillingMonthYear, LocationID);
                    END;
                END;
                IF OBJECT_ID('dbo.Bar_Monthly_Bills', 'U') IS NOT NULL AND COL_LENGTH('dbo.Bar_Monthly_Bills', 'BatchLocationID') IS NULL
                BEGIN
                    ALTER TABLE dbo.Bar_Monthly_Bills ADD BatchLocationID INT NULL;
                END;";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private bool IsMonthlyRecoveryBatchGenerated(string monthYear, int locId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMonthlyRecoveryBatchSchema(conn);
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 BatchStatus FROM dbo.Bar_Monthly_Recovery_Batches WHERE BillingMonthYear = @mYear AND LocationID = @locId", conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        object res = cmd.ExecuteScalar();
                        return string.Equals(res?.ToString(), "Generated", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private void UpdateRecoveryBatchStateUI(string monthYear, int locId, string stationName)
        {
            string status = "";
            string genDateStr = "", voidDateStr = "";

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMonthlyRecoveryBatchSchema(conn);
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 BatchStatus, GeneratedDate, VoidedDate FROM dbo.Bar_Monthly_Recovery_Batches WHERE BillingMonthYear = @mYear AND LocationID = @locId", conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                status = r["BatchStatus"]?.ToString() ?? "";
                                if (r["GeneratedDate"] != DBNull.Value) genDateStr = Convert.ToDateTime(r["GeneratedDate"]).ToString("yyyy-MM-dd HH:mm");
                                if (r["VoidedDate"] != DBNull.Value) voidDateStr = Convert.ToDateTime(r["VoidedDate"]).ToString("yyyy-MM-dd HH:mm");
                            }
                        }
                    }
                }
            }
            catch { }

            bool isGenerated = string.Equals(status, "Generated", StringComparison.OrdinalIgnoreCase);
            bool isVoided = string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase);

            if (isGenerated)
            {
                btnGenerateMonthlyRecovery.Enabled = false;
                btnGenerateMonthlyRecovery.CssClass = "btn btn-secondary fw-bold w-100 disabled";
                btnGenerateMonthlyRecovery.Text = "<i class='fas fa-check-circle me-1'></i> Generated";
                btnGenerateMonthlyRecovery.ToolTip = $"Already generated for {stationName} ({monthYear}). Void it first if you need to re-generate.";
                divVoidRecoveryBtnCol.Visible = true;
                btnOpenVoidRecoveryBatch.Visible = true;
                lblRecoveryBatchStatus.Text = $"<span class='badge bg-success'><i class='fas fa-lock me-1'></i> {Server.HtmlEncode(stationName)} &bull; Generated ({Server.HtmlEncode(genDateStr)})</span>";
            }
            else if (isVoided)
            {
                btnGenerateMonthlyRecovery.Enabled = true;
                btnGenerateMonthlyRecovery.CssClass = "btn btn-primary fw-bold w-100";
                btnGenerateMonthlyRecovery.Text = "<i class='fas fa-sync-alt me-1'></i> Generate";
                btnGenerateMonthlyRecovery.ToolTip = $"Previous generate for {stationName} ({monthYear}) was voided. Ready to re-generate.";
                divVoidRecoveryBtnCol.Visible = false;
                btnOpenVoidRecoveryBatch.Visible = false;
                lblRecoveryBatchStatus.Text = $"<span class='badge bg-warning text-dark'><i class='fas fa-undo me-1'></i> {Server.HtmlEncode(stationName)} &bull; Voided ({Server.HtmlEncode(voidDateStr)}) &mdash; Ready to Generate</span>";
            }
            else
            {
                btnGenerateMonthlyRecovery.Enabled = true;
                btnGenerateMonthlyRecovery.CssClass = "btn btn-primary fw-bold w-100";
                btnGenerateMonthlyRecovery.Text = "<i class='fas fa-sync-alt me-1'></i> Generate";
                btnGenerateMonthlyRecovery.ToolTip = $"Generate and apply monthly recovery deductions for {stationName} ({monthYear}).";
                divVoidRecoveryBtnCol.Visible = false;
                btnOpenVoidRecoveryBatch.Visible = false;
                lblRecoveryBatchStatus.Text = $"<span class='badge bg-light text-dark'>{Server.HtmlEncode(stationName)} &bull; Not Generated Yet</span>";
            }
        }

        protected void btnOpenVoidRecoveryBatch_Click(object sender, EventArgs e)
        {
            int locId;
            string stationName;
            if (!GetSelectedRecoveryStation(out locId, out stationName))
            {
                ShowAlert("Please select a valid Station first.", "warning");
                return;
            }

            string monthYear = (txtRecoveryMonth.Text ?? "").Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            lblVoidBatchMonth.Text = monthYear;
            lblVoidBatchStation.Text = stationName;
            hdnVoidBatchLocId.Value = locId.ToString();
            lblVoidBatchError.Text = "";
            txtVoidBatchReason.Text = "";
            txtVoidBatchPassword.Text = "";
            pnlVoidRecoveryBatchModal.Visible = true;
        }

        protected void btnCancelVoidRecoveryBatch_Click(object sender, EventArgs e)
        {
            txtVoidBatchPassword.Text = "";
            lblVoidBatchError.Text = "";
            pnlVoidRecoveryBatchModal.Visible = false;
        }

        protected void btnConfirmVoidRecoveryBatch_Click(object sender, EventArgs e)
        {
            string monthYear = (lblVoidBatchMonth.Text ?? "").Trim();
            string stationName = (lblVoidBatchStation.Text ?? "").Trim();
            int locId = 0;
            int.TryParse(hdnVoidBatchLocId.Value, out locId);
            string reason = (txtVoidBatchReason.Text ?? "").Trim();
            string pwd = txtVoidBatchPassword.Text ?? "";
            string nic = Session["NIC_Number"] as string ?? "SYSTEM";
            string loginId = Session["Login_ID"] as string;

            if (locId <= 0)
            {
                lblVoidBatchError.Text = "<div class='alert alert-danger py-1 px-2 small mb-2'>Invalid station selected.</div>";
                return;
            }

            if (string.IsNullOrEmpty(reason))
            {
                lblVoidBatchError.Text = "<div class='alert alert-danger py-1 px-2 small mb-2'>Please enter a void reason / remarks.</div>";
                return;
            }

            string pwdError;
            if (!PermissionManager.VerifyActiveUserPassword(nic, loginId, pwd, out pwdError))
            {
                txtVoidBatchPassword.Text = "";
                lblVoidBatchError.Text = $"<div class='alert alert-danger py-1 px-2 small mb-2'>{Server.HtmlEncode(string.IsNullOrEmpty(pwdError) ? "Invalid password. Void cancelled." : pwdError)}</div>";
                return;
            }

            try
            {
                int voidedBills = 0;
                int releasedAllocations = 0;
                int salaryLockedBills = 0;

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            EnsureMonthlyRecoveryBatchSchema(conn, tran);

                            using (SqlCommand cmdChk = new SqlCommand(@"
                                SELECT COUNT(1) FROM dbo.Bar_Monthly_Bills
                                WHERE BillingMonthYear = @mYear AND ConfirmedSalaryDeduction > 0
                                  AND (BatchLocationID = @locId OR (BatchLocationID IS NULL AND EXISTS (SELECT 1 FROM dbo.Bar_Monthly_Bill_Breakdown bd WHERE bd.BillID = dbo.Bar_Monthly_Bills.BillID AND bd.ConsumptionLocationID = @locId)))", conn, tran))
                            {
                                cmdChk.Parameters.AddWithValue("@mYear", monthYear);
                                cmdChk.Parameters.AddWithValue("@locId", locId);
                                salaryLockedBills = Convert.ToInt32(cmdChk.ExecuteScalar());
                            }

                            string delAllocSql = @"
                                DELETE a
                                FROM dbo.Bar_Recovery_Allocations a
                                INNER JOIN dbo.Bar_Monthly_Bills b ON a.BillID = b.BillID
                                WHERE b.BillingMonthYear = @mYear
                                  AND b.ConfirmedSalaryDeduction = 0
                                  AND (b.BatchLocationID = @locId OR (b.BatchLocationID IS NULL AND EXISTS (SELECT 1 FROM dbo.Bar_Monthly_Bill_Breakdown bd WHERE bd.BillID = b.BillID AND bd.ConsumptionLocationID = @locId)))";
                            using (SqlCommand cmdDelA = new SqlCommand(delAllocSql, conn, tran))
                            {
                                cmdDelA.Parameters.AddWithValue("@mYear", monthYear);
                                cmdDelA.Parameters.AddWithValue("@locId", locId);
                                releasedAllocations = cmdDelA.ExecuteNonQuery();
                            }

                            string delBillsSql = @"
                                DELETE FROM dbo.Bar_Monthly_Bills
                                WHERE BillingMonthYear = @mYear
                                  AND ConfirmedSalaryDeduction = 0
                                  AND (BatchLocationID = @locId OR (BatchLocationID IS NULL AND EXISTS (SELECT 1 FROM dbo.Bar_Monthly_Bill_Breakdown bd WHERE bd.BillID = dbo.Bar_Monthly_Bills.BillID AND bd.ConsumptionLocationID = @locId)))";
                            using (SqlCommand cmdDelB = new SqlCommand(delBillsSql, conn, tran))
                            {
                                cmdDelB.Parameters.AddWithValue("@mYear", monthYear);
                                cmdDelB.Parameters.AddWithValue("@locId", locId);
                                voidedBills = cmdDelB.ExecuteNonQuery();
                            }

                            string upBatchSql = @"
                                UPDATE dbo.Bar_Monthly_Recovery_Batches
                                SET BatchStatus = 'Voided',
                                    VoidedByNIC = @nic,
                                    VoidedDate = GETDATE(),
                                    VoidReason = @reason
                                WHERE BillingMonthYear = @mYear AND LocationID = @locId";
                            using (SqlCommand cmdUpB = new SqlCommand(upBatchSql, conn, tran))
                            {
                                cmdUpB.Parameters.AddWithValue("@nic", nic);
                                cmdUpB.Parameters.AddWithValue("@reason", reason.Length > 250 ? reason.Substring(0, 250) : reason);
                                cmdUpB.Parameters.AddWithValue("@mYear", monthYear);
                                cmdUpB.Parameters.AddWithValue("@locId", locId);
                                cmdUpB.ExecuteNonQuery();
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

                txtVoidBatchPassword.Text = "";
                lblVoidBatchError.Text = "";
                pnlVoidRecoveryBatchModal.Visible = false;

                txtRecoveryMonth.Text = monthYear;
                GenerateMonthlyRecoveryReport(false);
                LoadAvailableRecoveryMonthsDropdown();

                string salaryNote = (salaryLockedBills > 0)
                    ? $" ({salaryLockedBills} already salary-confirmed bill(s) were preserved.)"
                    : "";

                lblMessage.Text =
                    $"<div class='alert alert-warning alert-dismissible fade show shadow-sm' role='alert'>" +
                    $"<i class='fas fa-undo me-2'></i><strong>Monthly Recovery Generation Voided ({Server.HtmlEncode(stationName)} &bull; {Server.HtmlEncode(monthYear)})</strong> &mdash; " +
                    $"Reversed <strong>{voidedBills}</strong> bill record(s) and released <strong>{releasedAllocations}</strong> cash allocation(s). " +
                    $"The <strong>Generate</strong> button is now unlocked for re-generation.{Server.HtmlEncode(salaryNote)}" +
                    $"<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";

                string swalHtml = $"<div class='text-start small'>Station: <strong>{HttpUtility.JavaScriptStringEncode(stationName)}</strong><br/>Month <strong>{HttpUtility.JavaScriptStringEncode(monthYear)}</strong> has been <strong>VOIDED</strong> cleanly.<br/>Reversed Bills: <b>{voidedBills}</b> &bull; Released Cash Allocations: <b>{releasedAllocations}</b><br/><br/>The <strong>Generate</strong> button is now unlocked so you can correct data and re-generate.</div>";
                string js = $"if (window.Swal) {{ Swal.fire({{ icon: 'info', title: 'Generate Voided!', html: '{HttpUtility.JavaScriptStringEncode(swalHtml)}', confirmButtonText: 'OK', confirmButtonColor: '#0d6efd' }}); }}";
                ScriptManager.RegisterStartupScript(this, GetType(), "VoidRecoveryBatchSwal", js, true);
            }
            catch (Exception ex)
            {
                lblVoidBatchError.Text = $"<div class='alert alert-danger py-1 px-2 small mb-2'>Void failed: {Server.HtmlEncode(ex.Message)}</div>";
            }
        }

        private void LoadAvailableRecoveryMonthsDropdown()
        {
            try
            {
                int locId;
                string stationName;
                bool hasStation = GetSelectedRecoveryStation(out locId, out stationName);

                string currentMonth = DateTime.Now.ToString("yyyy-MM");
                var months = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
                months.Add(currentMonth);

                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    EnsureMonthlyRecoveryBatchSchema(conn);
                    string sql = @"
                        SELECT BillingMonthYear AS M FROM dbo.Bar_Monthly_Recovery_Batches WHERE BillingMonthYear IS NOT NULL AND (@locId = 0 OR LocationID = @locId)
                        UNION
                        SELECT CONVERT(VARCHAR(7), SaleDate, 120) AS M FROM dbo.Bar_Sales_Headers WHERE CustomerType = 'MonthlyAccount' AND IsCancelled = 0 AND (@locId = 0 OR LocationID = @locId)
                        UNION
                        SELECT CONVERT(VARCHAR(7), ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)), 120) AS M FROM dbo.Bar_Recoveries WHERE RecoveryStatus = 'Confirmed' AND (@locId = 0 OR ProcessingLocationID = @locId)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", hasStation ? locId : 0);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string m = (r["M"]?.ToString() ?? "").Trim();
                                if (Regex.IsMatch(m, @"^\d{4}-\d{2}$")) months.Add(m);
                            }
                        }
                    }

                    string checkMess = "IF OBJECT_ID('dbo.Bar_Monthly_Mess_Subscriptions', 'U') IS NOT NULL SELECT DISTINCT BillingMonthYear FROM dbo.Bar_Monthly_Mess_Subscriptions WHERE BillingMonthYear IS NOT NULL AND (@stName = '' OR LTRIM(RTRIM(ISNULL(Station, ''))) = @stName)";
                    using (SqlCommand cmdM = new SqlCommand(checkMess, conn))
                    {
                        cmdM.Parameters.AddWithValue("@stName", hasStation ? stationName : "");
                        using (SqlDataReader r = cmdM.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string m = (r[0]?.ToString() ?? "").Trim();
                                if (Regex.IsMatch(m, @"^\d{4}-\d{2}$")) months.Add(m);
                            }
                        }
                    }
                }

                var ordered = new List<string>(months);
                ordered.Sort((a, b) => string.Compare(b, a, StringComparison.OrdinalIgnoreCase));

                ddlPreviousRecoveryMonth.Items.Clear();
                ddlPreviousRecoveryMonth.Items.Add(new ListItem("-- Select Current / Previous Month --", ""));
                foreach (string m in ordered)
                {
                    DateTime dt;
                    string label = DateTime.TryParseExact(m + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                        ? $"{m} ({dt:MMMM yyyy})"
                        : m;
                    ddlPreviousRecoveryMonth.Items.Add(new ListItem(label, m));
                }

                SyncPreviousMonthDropdownSelection(txtRecoveryMonth.Text.Trim());
            }
            catch { }
        }

        private void SyncPreviousMonthDropdownSelection(string monthYear)
        {
            if (string.IsNullOrEmpty(monthYear)) return;
            ListItem li = ddlPreviousRecoveryMonth.Items.FindByValue(monthYear);
            if (li != null) ddlPreviousRecoveryMonth.SelectedValue = monthYear;
        }

        protected void btnCloseRecoveryMemberModal_Click(object sender, EventArgs e)
        {
            pnlRecoveryMemberModal.Visible = false;
        }

        protected void gvMonthlyRecovery_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewMemberDetail")
            {
                string nic = (e.CommandArgument?.ToString() ?? "").Trim();
                if (!string.IsNullOrEmpty(nic))
                {
                    OpenMemberRecoveryDetailModal(nic);
                }
            }
        }

        private void OpenMemberRecoveryDetailModal(string nic)
        {
            int locId;
            string stationName;
            if (!GetSelectedRecoveryStation(out locId, out stationName))
            {
                ShowAlert("Please select a valid Station first.", "warning");
                return;
            }

            string monthYear = (txtRecoveryMonth.Text ?? "").Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            DateTime monthStart;
            if (!DateTime.TryParseExact(monthYear, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out monthStart))
            {
                ShowAlert("Enter a valid Month (YYYY-MM).", "warning");
                return;
            }
            DateTime monthEnd = monthStart.AddMonths(1);

            string mName = nic, mRank = "-", mOffNo = "-", mStation = stationName;
            decimal monthlyRec = 0, cashPay = 0, messSub = 0, latestPrior = 0, allocPrior = 0;

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    string posBillsSql = @"
                        SELECT h.ReceiptNo,
                               h.SaleDate,
                               l.StationName,
                               ISNULL(STUFF((
                                   SELECT ', ' + i.ItemName + ' x ' + CAST(CAST(d.Quantity AS INT) AS VARCHAR(20))
                                   FROM dbo.Bar_Sale_Details d
                                   INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                                   WHERE d.SaleID = h.SaleID
                                   FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''), '-') AS ItemsSummary,
                               h.TotalAmount,
                               h.CustomerName,
                               h.CustomerOfficialNo
                        FROM dbo.Bar_Sales_Headers h
                        INNER JOIN dbo.Bar_Locations l ON h.LocationID = l.LocationID
                        WHERE h.CustomerType = 'MonthlyAccount'
                          AND h.IsCancelled = 0
                          AND h.LocationID = @locId
                          AND LTRIM(RTRIM(h.CustomerNIC)) = @nic
                          AND h.SaleDate >= @mStart AND h.SaleDate < @mEnd
                        ORDER BY h.SaleDate DESC, h.SaleID DESC";
                    DataTable dtPos = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(posBillsSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        new SqlDataAdapter(cmd).Fill(dtPos);
                    }
                    foreach (DataRow r in dtPos.Rows)
                    {
                        monthlyRec += Convert.ToDecimal(r["TotalAmount"]);
                        if (mName == nic && !string.IsNullOrWhiteSpace(r["CustomerName"]?.ToString())) mName = r["CustomerName"].ToString().Trim();
                        if (mOffNo == "-" && !string.IsNullOrWhiteSpace(r["CustomerOfficialNo"]?.ToString())) mOffNo = r["CustomerOfficialNo"].ToString().Trim();
                    }
                    gvRecMemberPosBills.DataSource = dtPos;
                    gvRecMemberPosBills.DataBind();

                    string cashRecSql = @"
                        SELECT RecoveryReceiptNo,
                               ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)) AS ConfirmationDate,
                               PaymentType,
                               ISNULL(Remarks, '') AS Remarks,
                               AmountReceived,
                               CustomerOfficialNo
                        FROM dbo.Bar_Recoveries
                        WHERE RecoveryStatus = 'Confirmed'
                          AND PaymentType IN ('Cash', 'BankTransfer')
                          AND ProcessingLocationID = @locId
                          AND LTRIM(RTRIM(CustomerNIC)) = @nic
                          AND ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)) >= @mStart
                          AND ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)) < @mEnd
                        ORDER BY ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)) DESC, RecoveryID DESC";
                    DataTable dtCash = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(cashRecSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        new SqlDataAdapter(cmd).Fill(dtCash);
                    }
                    foreach (DataRow r in dtCash.Rows)
                    {
                        cashPay += Convert.ToDecimal(r["AmountReceived"]);
                        if (mOffNo == "-" && !string.IsNullOrWhiteSpace(r["CustomerOfficialNo"]?.ToString())) mOffNo = r["CustomerOfficialNo"].ToString().Trim();
                    }
                    gvRecMemberCashReceipts.DataSource = dtCash;
                    gvRecMemberCashReceipts.DataBind();

                    string allocSql = @"
                        SELECT ISNULL(SUM(a.AllocatedAmount), 0)
                        FROM dbo.Bar_Recoveries r
                        INNER JOIN dbo.Bar_Recovery_Allocations a ON r.RecoveryID = a.RecoveryID
                        INNER JOIN dbo.Bar_Monthly_Bills b ON a.BillID = b.BillID
                        WHERE r.RecoveryStatus = 'Confirmed'
                          AND r.PaymentType IN ('Cash', 'BankTransfer')
                          AND r.ProcessingLocationID = @locId
                          AND LTRIM(RTRIM(r.CustomerNIC)) = @nic
                          AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) >= @mStart
                          AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) < @mEnd
                          AND b.BillingMonthYear < @mYear";
                    using (SqlCommand cmd = new SqlCommand(allocSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        object v = cmd.ExecuteScalar();
                        if (v != null && v != DBNull.Value) allocPrior = Convert.ToDecimal(v);
                    }

                    string messSql = @"
                        IF OBJECT_ID('dbo.Bar_Monthly_Mess_Subscriptions', 'U') IS NOT NULL
                        SELECT TOP 1 MessSubAmount, CustomerName, CustomerOfficialNo, RankRate, Station
                        FROM dbo.Bar_Monthly_Mess_Subscriptions
                        WHERE BillingMonthYear = @mYear
                          AND LTRIM(RTRIM(CustomerNIC)) = @nic
                          AND ISNULL(SubStatus, 'Active') = 'Active'
                          AND LTRIM(RTRIM(ISNULL(Station, ''))) = @stName";
                    using (SqlCommand cmd = new SqlCommand(messSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@stName", stationName);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                messSub = Convert.ToDecimal(r["MessSubAmount"]);
                                if (mName == nic && !string.IsNullOrWhiteSpace(r["CustomerName"]?.ToString())) mName = r["CustomerName"].ToString().Trim();
                                if (mOffNo == "-" && !string.IsNullOrWhiteSpace(r["CustomerOfficialNo"]?.ToString())) mOffNo = r["CustomerOfficialNo"].ToString().Trim();
                                if (!string.IsNullOrWhiteSpace(r["RankRate"]?.ToString())) mRank = r["RankRate"].ToString().Trim();
                                if (!string.IsNullOrWhiteSpace(r["Station"]?.ToString())) mStation = r["Station"].ToString().Trim();
                            }
                        }
                    }

                    string prevSql = @"
                        SELECT TOP 1 ISNULL(PendingRecoveryBalance, 0) AS PendingRecoveryBalance, CustomerName, CustomerOfficialNo
                        FROM dbo.Bar_Monthly_Bills
                        WHERE BillingMonthYear < @mYear AND LTRIM(RTRIM(CustomerNIC)) = @nic
                        ORDER BY BillingMonthYear DESC, BillID DESC";
                    using (SqlCommand cmd = new SqlCommand(prevSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        cmd.Parameters.AddWithValue("@nic", nic);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                latestPrior = Convert.ToDecimal(r["PendingRecoveryBalance"]);
                                if (mName == nic && !string.IsNullOrWhiteSpace(r["CustomerName"]?.ToString())) mName = r["CustomerName"].ToString().Trim();
                                if (mOffNo == "-" && !string.IsNullOrWhiteSpace(r["CustomerOfficialNo"]?.ToString())) mOffNo = r["CustomerOfficialNo"].ToString().Trim();
                            }
                        }
                    }
                }

                string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                if (!string.IsNullOrEmpty(hrmsConnStr))
                {
                    try
                    {
                        using (SqlConnection hConn = new SqlConnection(hrmsConnStr))
                        using (SqlCommand hCmd = new SqlCommand("SELECT TOP 1 OFFICIAL_NO_Navy, OCGN_SLCG_number, NAME_initial, NAME_surname, FULL_NAME, RANK_RATE, Station FROM dbo.SLCG_Person WHERE LTRIM(RTRIM(NATIONAL_ID)) = @nic", hConn))
                        {
                            hCmd.Parameters.AddWithValue("@nic", nic);
                            hConn.Open();
                            using (SqlDataReader r = hCmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    string rank = (r["RANK_RATE"]?.ToString() ?? "").Trim();
                                    if (!string.IsNullOrEmpty(rank)) mRank = rank;

                                    string offNavy = (r["OFFICIAL_NO_Navy"]?.ToString() ?? "").Trim();
                                    string ocgnNo = (r["OCGN_SLCG_number"]?.ToString() ?? "").Trim();
                                    string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                                    if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                                    {
                                        offNo = $"{offNavy} ({ocgnNo})";
                                    }
                                    if (!string.IsNullOrEmpty(offNo)) mOffNo = offNo;

                                    string init = (r["NAME_initial"]?.ToString() ?? "").Trim();
                                    string surname = (r["NAME_surname"]?.ToString() ?? "").Trim();
                                    string full = (r["FULL_NAME"]?.ToString() ?? "").Trim();
                                    string hName = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;
                                    if (!string.IsNullOrEmpty(hName)) mName = hName;

                                    string st = (r["Station"]?.ToString() ?? "").Trim();
                                    if (!string.IsNullOrEmpty(st)) mStation = st;
                                }
                            }
                        }
                    }
                    catch { }
                }

                decimal prevPending = latestPrior + allocPrior;
                decimal totalDeduct = Math.Max(0m, prevPending + monthlyRec + messSub - cashPay);

                lblModalRecMonth.Text = monthYear;
                lblModalRecName.Text = mName;
                lblModalRecRank.Text = mRank;
                lblModalRecOffNo.Text = mOffNo;
                lblModalRecStation.Text = mStation;
                lblModalRecMonthly.Text = monthlyRec.ToString("N2");
                lblModalRecCash.Text = cashPay.ToString("N2");
                lblModalRecMessSub.Text = messSub.ToString("N2");
                lblModalRecPrev.Text = prevPending.ToString("N2");
                lblModalRecTotalDeduct.Text = totalDeduct.ToString("N2");

                pnlRecoveryMemberModal.Visible = true;
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading member recovery details: " + ex.Message, "danger");
            }
        }

        protected void btnExportMonthlyRecoveryExcel_Click(object sender, EventArgs e)
        {
            GenerateMonthlyRecoveryReport(false);
            string mYear = string.IsNullOrWhiteSpace(txtRecoveryMonth.Text) ? DateTime.Now.ToString("yyyy-MM") : txtRecoveryMonth.Text.Trim();
            ExportGridToExcel(gvMonthlyRecovery, $"Wardroom_Bar_Monthly_Recovery_Report_{mYear}.xlsx", "Monthly Recovery");
        }

        private void GenerateMonthlyRecoveryReport(bool applyDeductionsAndVerify = false)
        {
            int locId;
            string stationName;
            if (!GetSelectedRecoveryStation(out locId, out stationName))
            {
                ShowAlert("Please select a valid Station first.", "warning");
                return;
            }

            string monthYear = (txtRecoveryMonth.Text ?? "").Trim();
            if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Now.ToString("yyyy-MM");

            DateTime monthStart;
            if (!DateTime.TryParseExact(monthYear, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out monthStart))
            {
                ShowAlert("Enter a valid Month (YYYY-MM).", "warning");
                return;
            }
            DateTime monthEnd = monthStart.AddMonths(1);
            txtRecoveryMonth.Text = monthYear;

            var map = new Dictionary<string, MemberRecoveryAccum>(StringComparer.OrdinalIgnoreCase);

            Func<string, MemberRecoveryAccum> getOrAdd = nic =>
            {
                string key = (nic ?? "").Trim();
                MemberRecoveryAccum acc;
                if (!map.TryGetValue(key, out acc))
                {
                    acc = new MemberRecoveryAccum { NIC = key };
                    map[key] = acc;
                }
                return acc;
            };

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();

                    // Ensure Bar_Monthly_Mess_Subscriptions exists safely
                    string ensureSql = @"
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
                        END;";
                    using (SqlCommand cmdEnsure = new SqlCommand(ensureSql, conn))
                    {
                        cmdEnsure.ExecuteNonQuery();
                    }

                    // 1. POS MonthlyAccount / Credit sales total for the month & station
                    string posSql = @"
                        SELECT LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC,
                               MAX(LTRIM(RTRIM(ISNULL(CustomerOfficialNo, '')))) AS CustomerOfficialNo,
                               MAX(LTRIM(RTRIM(ISNULL(CustomerName, '')))) AS CustomerName,
                               ISNULL(SUM(TotalAmount), 0) AS MonthlyRecovery
                        FROM dbo.Bar_Sales_Headers
                        WHERE CustomerType = 'MonthlyAccount'
                          AND IsCancelled = 0
                          AND LocationID = @locId
                          AND SaleDate >= @mStart AND SaleDate < @mEnd
                          AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL
                        GROUP BY LTRIM(RTRIM(CustomerNIC))";
                    using (SqlCommand cmd = new SqlCommand(posSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var acc = getOrAdd(r["CustomerNIC"].ToString());
                                if (string.IsNullOrEmpty(acc.OfficialNo)) acc.OfficialNo = r["CustomerOfficialNo"].ToString();
                                if (string.IsNullOrEmpty(acc.Name)) acc.Name = r["CustomerName"].ToString();
                                acc.MonthlyRecovery = Convert.ToDecimal(r["MonthlyRecovery"]);
                            }
                        }
                    }

                    // 2a. Confirmed direct bill cash payments recorded in the selected month & station
                    string cashRecSql = @"
                        SELECT LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC,
                               MAX(LTRIM(RTRIM(ISNULL(CustomerOfficialNo, '')))) AS CustomerOfficialNo,
                               ISNULL(SUM(AmountReceived), 0) AS CashPaidInMonth
                        FROM dbo.Bar_Recoveries
                        WHERE RecoveryStatus = 'Confirmed'
                          AND PaymentType IN ('Cash', 'BankTransfer')
                          AND ProcessingLocationID = @locId
                          AND ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)) >= @mStart
                          AND ISNULL(ConfirmationDate, CAST(CreatedDate AS DATE)) < @mEnd
                          AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL
                        GROUP BY LTRIM(RTRIM(CustomerNIC))";
                    using (SqlCommand cmd = new SqlCommand(cashRecSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var acc = getOrAdd(r["CustomerNIC"].ToString());
                                if (string.IsNullOrEmpty(acc.OfficialNo)) acc.OfficialNo = r["CustomerOfficialNo"].ToString();
                                acc.CashPayment = Convert.ToDecimal(r["CashPaidInMonth"]);
                            }
                        }
                    }

                    // 2b. Portion of those station recoveries allocated to prior months (< @mYear) so PrevPending reflects balance entering @mYear
                    string allocPriorSql = @"
                        SELECT LTRIM(RTRIM(r.CustomerNIC)) AS CustomerNIC,
                               ISNULL(SUM(a.AllocatedAmount), 0) AS AllocToPrior
                        FROM dbo.Bar_Recoveries r
                        INNER JOIN dbo.Bar_Recovery_Allocations a ON r.RecoveryID = a.RecoveryID
                        INNER JOIN dbo.Bar_Monthly_Bills b ON a.BillID = b.BillID
                        WHERE r.RecoveryStatus = 'Confirmed'
                          AND r.PaymentType IN ('Cash', 'BankTransfer')
                          AND r.ProcessingLocationID = @locId
                          AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) >= @mStart
                          AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) < @mEnd
                          AND b.BillingMonthYear < @mYear
                          AND NULLIF(LTRIM(RTRIM(ISNULL(r.CustomerNIC, ''))), '') IS NOT NULL
                        GROUP BY LTRIM(RTRIM(r.CustomerNIC))";
                    using (SqlCommand cmd = new SqlCommand(allocPriorSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@mStart", monthStart);
                        cmd.Parameters.AddWithValue("@mEnd", monthEnd);
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var acc = getOrAdd(r["CustomerNIC"].ToString());
                                acc.AllocToPriorInMonth = Convert.ToDecimal(r["AllocToPrior"]);
                            }
                        }
                    }

                    // 3. Mess Sub Amount for the selected month & station
                    string messSql = @"
                        SELECT LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC,
                               MAX(LTRIM(RTRIM(ISNULL(CustomerOfficialNo, '')))) AS CustomerOfficialNo,
                               MAX(LTRIM(RTRIM(ISNULL(CustomerName, '')))) AS CustomerName,
                               MAX(LTRIM(RTRIM(ISNULL(RankRate, '')))) AS RankRate,
                               MAX(LTRIM(RTRIM(ISNULL(Station, '')))) AS Station,
                               ISNULL(SUM(MessSubAmount), 0) AS MessSubAmount
                        FROM dbo.Bar_Monthly_Mess_Subscriptions
                        WHERE BillingMonthYear = @mYear
                          AND ISNULL(SubStatus, 'Active') = 'Active'
                          AND MessSubAmount > 0
                          AND LTRIM(RTRIM(ISNULL(Station, ''))) = @stName
                          AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL
                        GROUP BY LTRIM(RTRIM(CustomerNIC))";
                    using (SqlCommand cmd = new SqlCommand(messSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        cmd.Parameters.AddWithValue("@stName", stationName);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var acc = getOrAdd(r["CustomerNIC"].ToString());
                                if (string.IsNullOrEmpty(acc.OfficialNo)) acc.OfficialNo = r["CustomerOfficialNo"].ToString();
                                if (string.IsNullOrEmpty(acc.Name)) acc.Name = r["CustomerName"].ToString();
                                if (string.IsNullOrEmpty(acc.RankRate)) acc.RankRate = r["RankRate"].ToString();
                                if (string.IsNullOrEmpty(acc.Station)) acc.Station = r["Station"].ToString();
                                acc.MessSubAmount = Convert.ToDecimal(r["MessSubAmount"]);
                            }
                        }
                    }

                    // 4. Previous months pending amount (latest prior monthly bill < @mYear per member)
                    string prevSql = @"
                        ;WITH PriorBills AS (
                            SELECT LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC,
                                   LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))) AS CustomerOfficialNo,
                                   LTRIM(RTRIM(ISNULL(CustomerName, ''))) AS CustomerName,
                                   ISNULL(PendingRecoveryBalance, 0) AS PendingRecoveryBalance,
                                   ROW_NUMBER() OVER (PARTITION BY LTRIM(RTRIM(CustomerNIC)) ORDER BY BillingMonthYear DESC, BillID DESC) AS rn
                            FROM dbo.Bar_Monthly_Bills
                            WHERE BillingMonthYear < @mYear
                              AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL
                        )
                        SELECT CustomerNIC, CustomerOfficialNo, CustomerName, PendingRecoveryBalance
                        FROM PriorBills
                        WHERE rn = 1 AND PendingRecoveryBalance > 0";
                    using (SqlCommand cmd = new SqlCommand(prevSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mYear", monthYear);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var acc = getOrAdd(r["CustomerNIC"].ToString());
                                if (string.IsNullOrEmpty(acc.OfficialNo)) acc.OfficialNo = r["CustomerOfficialNo"].ToString();
                                if (string.IsNullOrEmpty(acc.Name)) acc.Name = r["CustomerName"].ToString();
                                acc.LatestPriorPending = Convert.ToDecimal(r["PendingRecoveryBalance"]);
                            }
                        }
                    }

                    // Include existing month bills & enrich names before potential DB consolidation
                    if (applyDeductionsAndVerify)
                    {
                        string existSql = @"
                            SELECT LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC,
                                   LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))) AS CustomerOfficialNo,
                                   LTRIM(RTRIM(ISNULL(CustomerName, ''))) AS CustomerName
                            FROM dbo.Bar_Monthly_Bills
                            WHERE BillingMonthYear = @mYear
                              AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL";
                        using (SqlCommand cmdEx = new SqlCommand(existSql, conn))
                        {
                            cmdEx.Parameters.AddWithValue("@mYear", monthYear);
                            using (SqlDataReader r = cmdEx.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    var acc = getOrAdd(r["CustomerNIC"].ToString());
                                    if (string.IsNullOrEmpty(acc.OfficialNo)) acc.OfficialNo = r["CustomerOfficialNo"].ToString();
                                    if (string.IsNullOrEmpty(acc.Name)) acc.Name = r["CustomerName"].ToString();
                                }
                            }
                        }
                    }
                }

                // 5. Enrich Rank, Name, Official No, Station from CGHRMS
                string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                if (!string.IsNullOrEmpty(hrmsConnStr) && map.Count > 0)
                {
                    try
                    {
                        string hrmsSql = @"
                            SELECT LTRIM(RTRIM(ISNULL(NATIONAL_ID, ''))) AS NATIONAL_ID,
                                   LTRIM(RTRIM(ISNULL(OFFICIAL_NO_Navy, ''))) AS OFFICIAL_NO_Navy,
                                   LTRIM(RTRIM(ISNULL(OCGN_SLCG_number, ''))) AS OCGN_SLCG_number,
                                   LTRIM(RTRIM(ISNULL(NAME_initial, ''))) AS NAME_initial,
                                   LTRIM(RTRIM(ISNULL(NAME_surname, ''))) AS NAME_surname,
                                   LTRIM(RTRIM(ISNULL(FULL_NAME, ''))) AS FULL_NAME,
                                   LTRIM(RTRIM(ISNULL(RANK_RATE, ''))) AS RANK_RATE,
                                   LTRIM(RTRIM(ISNULL(Station, ''))) AS Station
                            FROM dbo.SLCG_Person
                            WHERE ISNULL(NATIONAL_ID, '') <> ''";

                        using (SqlConnection hConn = new SqlConnection(hrmsConnStr))
                        using (SqlCommand hCmd = new SqlCommand(hrmsSql, hConn))
                        {
                            hConn.Open();
                            using (SqlDataReader r = hCmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string nic = r["NATIONAL_ID"].ToString();
                                    MemberRecoveryAccum acc;
                                    if (!map.TryGetValue(nic, out acc)) continue;

                                    string rank = r["RANK_RATE"].ToString();
                                    if (!string.IsNullOrEmpty(rank)) acc.RankRate = rank;

                                    string offNavy = r["OFFICIAL_NO_Navy"].ToString();
                                    string ocgnNo = r["OCGN_SLCG_number"].ToString();
                                    string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                                    if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                                    {
                                        offNo = $"{offNavy} ({ocgnNo})";
                                    }
                                    if (!string.IsNullOrEmpty(offNo)) acc.OfficialNo = offNo;

                                    string init = r["NAME_initial"].ToString();
                                    string surname = r["NAME_surname"].ToString();
                                    string full = r["FULL_NAME"].ToString();
                                    string hName = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;
                                    if (!string.IsNullOrEmpty(hName)) acc.Name = hName;

                                    string st = r["Station"].ToString();
                                    if (!string.IsNullOrEmpty(st)) acc.Station = st;
                                }
                            }
                        }
                    }
                    catch { }
                }

                // 5b. Build station-scoped member map (members posted to this station OR with activity at this station)
                var stationMap = new Dictionary<string, MemberRecoveryAccum>(StringComparer.OrdinalIgnoreCase);
                foreach (var acc in map.Values)
                {
                    decimal prevPending = acc.LatestPriorPending + acc.AllocToPriorInMonth;
                    if (acc.MonthlyRecovery == 0 && acc.CashPayment == 0 && acc.MessSubAmount == 0 && prevPending == 0) continue;

                    bool belongsToStation = string.Equals((acc.Station ?? "").Trim(), stationName, StringComparison.OrdinalIgnoreCase) ||
                                            acc.MonthlyRecovery > 0 ||
                                            acc.CashPayment > 0 ||
                                            acc.MessSubAmount > 0;
                    if (!belongsToStation) continue;

                    stationMap[acc.NIC] = acc;
                }

                // 5c. When Generate is clicked, consolidate/sync monthly bills and apply cash payment deductions in DB for this station
                int syncedBillCount = 0;
                int newlyAllocatedCashCount = 0;
                decimal newlyAllocatedCashTotal = 0;
                if (applyDeductionsAndVerify)
                {
                    ApplyMonthlyRecoveryToDatabase(monthYear, locId, stationName, monthStart, monthEnd, stationMap,
                        out syncedBillCount, out newlyAllocatedCashCount, out newlyAllocatedCashTotal);
                }

                // 6. Build final sorted & search-filtered table
                string searchFilter = (txtRecoverySearch.Text ?? "").Trim();

                var rows = new List<MemberRecoveryAccum>();
                foreach (var acc in stationMap.Values)
                {
                    if (!string.IsNullOrEmpty(searchFilter))
                    {
                        bool match = (acc.Name ?? "").IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     (acc.RankRate ?? "").IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     (acc.OfficialNo ?? "").IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     (acc.NIC ?? "").IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0;
                        if (!match) continue;
                    }

                    rows.Add(acc);
                }

                rows.Sort((a, b) =>
                {
                    int cmp = string.Compare(a.OfficialNo ?? "", b.OfficialNo ?? "", StringComparison.OrdinalIgnoreCase);
                    return cmp != 0 ? cmp : string.Compare(a.Name ?? "", b.Name ?? "", StringComparison.OrdinalIgnoreCase);
                });

                DataTable dt = new DataTable();
                dt.Columns.Add("CustomerNIC", typeof(string));
                dt.Columns.Add("CustomerName", typeof(string));
                dt.Columns.Add("RankRate", typeof(string));
                dt.Columns.Add("CustomerOfficialNo", typeof(string));
                dt.Columns.Add("MonthlyRecoveryAmount", typeof(decimal));
                dt.Columns.Add("CashPaymentAmount", typeof(decimal));
                dt.Columns.Add("MessSubAmount", typeof(decimal));
                dt.Columns.Add("PrevPendingAmount", typeof(decimal));
                dt.Columns.Add("TotalDeductionAmount", typeof(decimal));

                decimal sumMonthlyRec = 0, sumCashPay = 0, sumMessSub = 0, sumPrevPend = 0, sumTotalDeduct = 0;

                foreach (var acc in rows)
                {
                    decimal prevPending = acc.LatestPriorPending + acc.AllocToPriorInMonth;
                    decimal totalDeduct = prevPending + acc.MonthlyRecovery + acc.MessSubAmount - acc.CashPayment;
                    if (totalDeduct < 0) totalDeduct = 0;

                    dt.Rows.Add(
                        acc.NIC,
                        string.IsNullOrEmpty(acc.Name) ? acc.NIC : acc.Name,
                        string.IsNullOrEmpty(acc.RankRate) ? "-" : acc.RankRate,
                        string.IsNullOrEmpty(acc.OfficialNo) ? "-" : acc.OfficialNo,
                        acc.MonthlyRecovery,
                        acc.CashPayment,
                        acc.MessSubAmount,
                        prevPending,
                        totalDeduct
                    );

                    sumMonthlyRec += acc.MonthlyRecovery;
                    sumCashPay += acc.CashPayment;
                    sumMessSub += acc.MessSubAmount;
                    sumPrevPend += prevPending;
                    sumTotalDeduct += totalDeduct;
                }

                lblRecTotalMonthlyRecovery.Text = sumMonthlyRec.ToString("N2");
                lblRecTotalCashPayment.Text = sumCashPay.ToString("N2");
                lblRecTotalMessSub.Text = sumMessSub.ToString("N2");
                lblRecTotalPrevPending.Text = sumPrevPend.ToString("N2");
                lblRecGrandTotalDeduction.Text = sumTotalDeduct.ToString("N2");
                lblRecMemberCount.Text = rows.Count.ToString("N0");

                gvMonthlyRecovery.DataSource = dt;
                gvMonthlyRecovery.DataBind();

                if (applyDeductionsAndVerify)
                {
                    string allocNote = (newlyAllocatedCashCount > 0)
                        ? $"<br/>Applied <strong>{newlyAllocatedCashCount}</strong> pending cash recovery receipt(s) (<strong>Rs. {newlyAllocatedCashTotal:N2}</strong>) directly against open monthly bills."
                        : "";

                    lblMessage.Text =
                        $"<div class='alert alert-success alert-dismissible fade show shadow-sm' role='alert'>" +
                        $"<i class='fas fa-check-circle me-2'></i><strong>Monthly Recovery Report Generated &amp; Verified ({Server.HtmlEncode(stationName)} &bull; {Server.HtmlEncode(monthYear)})</strong> &mdash; " +
                        $"Processed <strong>{rows.Count}</strong> member(s) and updated <strong>{syncedBillCount}</strong> monthly bill record(s). " +
                        $"POS Recovery: <strong>Rs. {sumMonthlyRec:N2}</strong> | Mess Sub: <strong>Rs. {sumMessSub:N2}</strong> | " +
                        $"Prev Pending: <strong>Rs. {sumPrevPend:N2}</strong> | Cash Deducted: <strong class='text-success'>- Rs. {sumCashPay:N2}</strong> | " +
                        $"Net Total Deduction: <strong class='text-danger'>Rs. {sumTotalDeduct:N2}</strong>." +
                        allocNote +
                        $"<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";

                    string safeMonth = HttpUtility.JavaScriptStringEncode(monthYear);
                    string safeStation = HttpUtility.JavaScriptStringEncode(stationName);
                    string allocSwalRow = (newlyAllocatedCashCount > 0)
                        ? $"<div class='text-success small mt-2'><i class='fas fa-check'></i> Allocated <b>{newlyAllocatedCashCount}</b> open cash payment(s): <b>Rs. {newlyAllocatedCashTotal:N2}</b></div>"
                        : "";

                    string swalHtml =
                        $"<div class='text-start small'>" +
                        $"<div class='mb-2'>Station: <strong>{safeStation}</strong> &bull; Month: <strong>{safeMonth}</strong><br/>Members: <strong>{rows.Count}</strong> &bull; Bills Synced: <strong>{syncedBillCount}</strong></div>" +
                        $"<table class='table table-sm table-bordered mb-1'>" +
                        $"<tr><td>Monthly Recovery (POS)</td><td class='text-end fw-bold'>+ Rs. {sumMonthlyRec:N2}</td></tr>" +
                        $"<tr><td>Mess Sub Amount</td><td class='text-end fw-bold'>+ Rs. {sumMessSub:N2}</td></tr>" +
                        $"<tr><td>Prev Months Pending</td><td class='text-end fw-bold'>+ Rs. {sumPrevPend:N2}</td></tr>" +
                        $"<tr class='table-success'><td>Cash Payment Deducted</td><td class='text-end fw-bold text-success'>- Rs. {sumCashPay:N2}</td></tr>" +
                        $"<tr class='table-danger'><th>Net Total Deduction</th><th class='text-end text-danger'>Rs. {sumTotalDeduct:N2}</th></tr>" +
                        $"</table>" +
                        allocSwalRow +
                        $"<div class='text-muted mt-2'>Report generated and all deductions &amp; balances executed accurately for {safeStation}.</div>" +
                        $"</div>";

                    string jsSwal = $"if (window.Swal) {{ Swal.fire({{ icon: 'success', title: 'Monthly Recovery Generated!', html: '{HttpUtility.JavaScriptStringEncode(swalHtml)}', confirmButtonText: 'Verified & OK', confirmButtonColor: '#198754' }}); }}";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MonthlyRecoveryVerifiedSwal", jsSwal, true);
                }

                UpdateRecoveryBatchStateUI(monthYear, locId, stationName);
            }
            catch (Exception ex)
            {
                ShowAlert("Error generating Monthly Recovery Report: " + ex.Message, "danger");
            }
        }

        private void ApplyMonthlyRecoveryToDatabase(
            string monthYear,
            int locId,
            string stationName,
            DateTime monthStart,
            DateTime monthEnd,
            Dictionary<string, MemberRecoveryAccum> map,
            out int syncedBillCount,
            out int newlyAllocatedCashCount,
            out decimal newlyAllocatedCashTotal)
        {
            syncedBillCount = 0;
            newlyAllocatedCashCount = 0;
            newlyAllocatedCashTotal = 0;
            string operatorNic = Session["NIC_Number"] as string ?? "SYSTEM";

            using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        EnsureMonthlyRecoveryBatchSchema(conn, tran);
                        string alterSql = @"
                            IF COL_LENGTH('dbo.Bar_Monthly_Bills', 'MessSubAmount') IS NULL
                            BEGIN
                                ALTER TABLE dbo.Bar_Monthly_Bills ADD MessSubAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00;
                            END;";
                        using (SqlCommand cmdAlter = new SqlCommand(alterSql, conn, tran))
                        {
                            cmdAlter.ExecuteNonQuery();
                        }

                        // Preload existing monthly bills for target month
                        var existingBills = new Dictionary<string, Tuple<long, decimal, decimal>>(StringComparer.OrdinalIgnoreCase);
                        string existSql = @"
                            SELECT BillID, LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC, DirectPaidAmount, ConfirmedSalaryDeduction
                            FROM dbo.Bar_Monthly_Bills WITH (UPDLOCK, HOLDLOCK)
                            WHERE BillingMonthYear = @mYear
                              AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL";
                        using (SqlCommand cmdEx = new SqlCommand(existSql, conn, tran))
                        {
                            cmdEx.Parameters.AddWithValue("@mYear", monthYear);
                            using (SqlDataReader r = cmdEx.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    existingBills[r["CustomerNIC"].ToString()] = Tuple.Create(
                                        Convert.ToInt64(r["BillID"]),
                                        Convert.ToDecimal(r["DirectPaidAmount"]),
                                        Convert.ToDecimal(r["ConfirmedSalaryDeduction"])
                                    );
                                }
                            }
                        }

                        // Preload station POS breakdown for target month & station
                        var stationBreakdowns = new Dictionary<string, List<KeyValuePair<int, decimal>>>(StringComparer.OrdinalIgnoreCase);
                        string brkSql = @"
                            SELECT LTRIM(RTRIM(CustomerNIC)) AS CustomerNIC, LocationID, ISNULL(SUM(TotalAmount), 0) AS StationTotal
                            FROM dbo.Bar_Sales_Headers
                            WHERE CustomerType = 'MonthlyAccount'
                              AND IsCancelled = 0
                              AND LocationID = @locId
                              AND SaleDate >= @mStart AND SaleDate < @mEnd
                              AND NULLIF(LTRIM(RTRIM(ISNULL(CustomerNIC, ''))), '') IS NOT NULL
                            GROUP BY LTRIM(RTRIM(CustomerNIC)), LocationID";
                        using (SqlCommand cmdBrk = new SqlCommand(brkSql, conn, tran))
                        {
                            cmdBrk.Parameters.AddWithValue("@locId", locId);
                            cmdBrk.Parameters.AddWithValue("@mStart", monthStart);
                            cmdBrk.Parameters.AddWithValue("@mEnd", monthEnd);
                            using (SqlDataReader r = cmdBrk.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string nic = r["CustomerNIC"].ToString();
                                    List<KeyValuePair<int, decimal>> list;
                                    if (!stationBreakdowns.TryGetValue(nic, out list))
                                    {
                                        list = new List<KeyValuePair<int, decimal>>();
                                        stationBreakdowns[nic] = list;
                                    }
                                    list.Add(new KeyValuePair<int, decimal>(Convert.ToInt32(r["LocationID"]), Convert.ToDecimal(r["StationTotal"])));
                                }
                            }
                        }

                        // Preload unallocated confirmed direct recoveries for this station
                        var unallocatedRecoveries = new Dictionary<string, List<Tuple<long, decimal>>>(StringComparer.OrdinalIgnoreCase);
                        string unallocSql = @"
                            SELECT r.RecoveryID,
                                   LTRIM(RTRIM(r.CustomerNIC)) AS CustomerNIC,
                                   (r.AmountReceived - ISNULL(SUM(a.AllocatedAmount), 0)) AS RemainingAmt
                            FROM dbo.Bar_Recoveries r
                            LEFT JOIN dbo.Bar_Recovery_Allocations a ON r.RecoveryID = a.RecoveryID
                            WHERE r.RecoveryStatus = 'Confirmed'
                              AND r.PaymentType IN ('Cash', 'BankTransfer')
                              AND r.ProcessingLocationID = @locId
                              AND ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) < @mEnd
                              AND NULLIF(LTRIM(RTRIM(ISNULL(r.CustomerNIC, ''))), '') IS NOT NULL
                            GROUP BY r.RecoveryID, LTRIM(RTRIM(r.CustomerNIC)), r.AmountReceived, r.ConfirmationDate, r.CreatedDate
                            HAVING (r.AmountReceived - ISNULL(SUM(a.AllocatedAmount), 0)) > 0
                            ORDER BY ISNULL(r.ConfirmationDate, CAST(r.CreatedDate AS DATE)) ASC, r.RecoveryID ASC";
                        using (SqlCommand cmdUn = new SqlCommand(unallocSql, conn, tran))
                        {
                            cmdUn.Parameters.AddWithValue("@locId", locId);
                            cmdUn.Parameters.AddWithValue("@mEnd", monthEnd);
                            using (SqlDataReader r = cmdUn.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string nic = r["CustomerNIC"].ToString();
                                    List<Tuple<long, decimal>> list;
                                    if (!unallocatedRecoveries.TryGetValue(nic, out list))
                                    {
                                        list = new List<Tuple<long, decimal>>();
                                        unallocatedRecoveries[nic] = list;
                                    }
                                    list.Add(Tuple.Create(Convert.ToInt64(r["RecoveryID"]), Convert.ToDecimal(r["RemainingAmt"])));
                                }
                            }
                        }

                        foreach (var acc in map.Values)
                        {
                            decimal prevOut = acc.LatestPriorPending;
                            decimal currCons = acc.MonthlyRecovery;
                            decimal messSub = acc.MessSubAmount;
                            decimal consolidatedTotal = prevOut + currCons + messSub;

                            Tuple<long, decimal, decimal> exBill;
                            bool hasExistingBill = existingBills.TryGetValue(acc.NIC, out exBill);
                            if (!hasExistingBill && consolidatedTotal <= 0) continue;

                            long billId = hasExistingBill ? exBill.Item1 : 0;
                            decimal directPaid = hasExistingBill ? exBill.Item2 : 0;
                            decimal salaryDeduct = hasExistingBill ? exBill.Item3 : 0;

                            string safeOff = string.IsNullOrEmpty(acc.OfficialNo) ? "-" : acc.OfficialNo;
                            if (safeOff.Length > 30) safeOff = safeOff.Substring(0, 30);
                            string safeName = string.IsNullOrEmpty(acc.Name) ? acc.NIC : acc.Name;
                            if (safeName.Length > 150) safeName = safeName.Substring(0, 150);

                            decimal pendingBal = consolidatedTotal - directPaid - salaryDeduct;
                            if (pendingBal < 0) pendingBal = 0;

                            if (!hasExistingBill)
                            {
                                string initStatus = (pendingBal == 0) ? "FullySettled" : "Unsettled";
                                string inSql = @"
                                    INSERT INTO dbo.Bar_Monthly_Bills
                                    (BillingMonthYear, CustomerNIC, CustomerOfficialNo, CustomerName, PreviousOutstanding, CurrentConsumption, MessSubAmount, ConsolidatedTotal, DirectPaidAmount, ConfirmedSalaryDeduction, PendingRecoveryBalance, BillStatus, GeneratedDate, GeneratedBy, BatchLocationID)
                                    VALUES
                                    (@mYear, @nic, @off, @name, @prev, @curr, @messSub, @total, 0.00, 0.00, @pending, @status, GETDATE(), @genBy, @locId);
                                    SELECT SCOPE_IDENTITY();";
                                using (SqlCommand cmdIn = new SqlCommand(inSql, conn, tran))
                                {
                                    cmdIn.Parameters.AddWithValue("@mYear", monthYear);
                                    cmdIn.Parameters.AddWithValue("@nic", acc.NIC);
                                    cmdIn.Parameters.AddWithValue("@off", safeOff);
                                    cmdIn.Parameters.AddWithValue("@name", safeName);
                                    cmdIn.Parameters.AddWithValue("@prev", prevOut);
                                    cmdIn.Parameters.AddWithValue("@curr", currCons);
                                    cmdIn.Parameters.AddWithValue("@messSub", messSub);
                                    cmdIn.Parameters.AddWithValue("@total", consolidatedTotal);
                                    cmdIn.Parameters.AddWithValue("@pending", pendingBal);
                                    cmdIn.Parameters.AddWithValue("@status", initStatus);
                                    cmdIn.Parameters.AddWithValue("@genBy", operatorNic);
                                    cmdIn.Parameters.AddWithValue("@locId", locId);
                                    billId = Convert.ToInt64(cmdIn.ExecuteScalar());
                                }
                            }

                            // Allocate any unallocated cash recovery receipts against open balance on this bill
                            List<Tuple<long, decimal>> recList;
                            if (pendingBal > 0 && unallocatedRecoveries.TryGetValue(acc.NIC, out recList))
                            {
                                foreach (var rec in recList)
                                {
                                    if (pendingBal <= 0) break;
                                    decimal alloc = Math.Min(rec.Item2, pendingBal);
                                    if (alloc <= 0) continue;

                                    string allocSql = "INSERT INTO dbo.Bar_Recovery_Allocations (RecoveryID, BillID, AllocatedAmount) VALUES (@rId, @bId, @alloc)";
                                    using (SqlCommand cmdAl = new SqlCommand(allocSql, conn, tran))
                                    {
                                        cmdAl.Parameters.AddWithValue("@rId", rec.Item1);
                                        cmdAl.Parameters.AddWithValue("@bId", billId);
                                        cmdAl.Parameters.AddWithValue("@alloc", alloc);
                                        cmdAl.ExecuteNonQuery();
                                    }

                                    directPaid += alloc;
                                    pendingBal -= alloc;
                                    newlyAllocatedCashCount++;
                                    newlyAllocatedCashTotal += alloc;
                                }
                            }

                            string finalStatus = (pendingBal == 0) ? "FullySettled" : ((directPaid > 0 || salaryDeduct > 0) ? "PartiallySettled" : "Unsettled");
                            string upSql = @"
                                UPDATE dbo.Bar_Monthly_Bills
                                SET CustomerOfficialNo = @off,
                                    CustomerName = @name,
                                    PreviousOutstanding = @prev,
                                    CurrentConsumption = @curr,
                                    MessSubAmount = @messSub,
                                    ConsolidatedTotal = @total,
                                    DirectPaidAmount = @direct,
                                    PendingRecoveryBalance = @pending,
                                    BillStatus = @status,
                                    GeneratedDate = GETDATE(),
                                    GeneratedBy = @genBy,
                                    BatchLocationID = @locId
                                WHERE BillID = @billId";
                            using (SqlCommand cmdUp = new SqlCommand(upSql, conn, tran))
                            {
                                cmdUp.Parameters.AddWithValue("@off", safeOff);
                                cmdUp.Parameters.AddWithValue("@name", safeName);
                                cmdUp.Parameters.AddWithValue("@prev", prevOut);
                                cmdUp.Parameters.AddWithValue("@curr", currCons);
                                cmdUp.Parameters.AddWithValue("@messSub", messSub);
                                cmdUp.Parameters.AddWithValue("@total", consolidatedTotal);
                                cmdUp.Parameters.AddWithValue("@direct", directPaid);
                                cmdUp.Parameters.AddWithValue("@pending", pendingBal);
                                cmdUp.Parameters.AddWithValue("@status", finalStatus);
                                cmdUp.Parameters.AddWithValue("@genBy", operatorNic);
                                cmdUp.Parameters.AddWithValue("@locId", locId);
                                cmdUp.Parameters.AddWithValue("@billId", billId);
                                cmdUp.ExecuteNonQuery();
                            }

                            // Refresh station breakdown for this bill
                            using (SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Bar_Monthly_Bill_Breakdown WHERE BillID = @billId", conn, tran))
                            {
                                cmdDel.Parameters.AddWithValue("@billId", billId);
                                cmdDel.ExecuteNonQuery();
                            }

                            List<KeyValuePair<int, decimal>> brks;
                            if (stationBreakdowns.TryGetValue(acc.NIC, out brks))
                            {
                                foreach (var kv in brks)
                                {
                                    using (SqlCommand cmdIB = new SqlCommand("INSERT INTO dbo.Bar_Monthly_Bill_Breakdown (BillID, ConsumptionLocationID, LocationSubTotal) VALUES (@billId, @locId, @subTotal)", conn, tran))
                                    {
                                        cmdIB.Parameters.AddWithValue("@billId", billId);
                                        cmdIB.Parameters.AddWithValue("@locId", kv.Key);
                                        cmdIB.Parameters.AddWithValue("@subTotal", kv.Value);
                                        cmdIB.ExecuteNonQuery();
                                    }
                                }
                            }

                            syncedBillCount++;
                        }

                        // Record active Generated batch for considering month (across full month totals)
                        EnsureMonthlyRecoveryBatchSchema(conn, tran);
                        int fullMembers = 0;
                        decimal fullPos = 0, fullCash = 0, fullMess = 0, fullPrev = 0, fullDeduct = 0;
                        foreach (var acc in map.Values)
                        {
                            decimal pp = acc.LatestPriorPending + acc.AllocToPriorInMonth;
                            if (acc.MonthlyRecovery == 0 && acc.CashPayment == 0 && acc.MessSubAmount == 0 && pp == 0) continue;
                            fullMembers++;
                            fullPos += acc.MonthlyRecovery;
                            fullCash += acc.CashPayment;
                            fullMess += acc.MessSubAmount;
                            fullPrev += pp;
                            decimal td = pp + acc.MonthlyRecovery + acc.MessSubAmount - acc.CashPayment;
                            if (td > 0) fullDeduct += td;
                        }

                        string batchSql = @"
                            IF EXISTS (SELECT 1 FROM dbo.Bar_Monthly_Recovery_Batches WHERE BillingMonthYear = @mYear AND LocationID = @locId)
                            BEGIN
                                UPDATE dbo.Bar_Monthly_Recovery_Batches
                                SET BatchStatus = 'Generated',
                                    StationName = @stName,
                                    MemberCount = @mc,
                                    TotalMonthlyRecovery = @tmr,
                                    TotalCashPayment = @tcp,
                                    TotalMessSub = @tms,
                                    TotalPrevPending = @tpp,
                                    GrandTotalDeduction = @gtd,
                                    GeneratedByNIC = @genBy,
                                    GeneratedDate = GETDATE(),
                                    VoidedByNIC = NULL,
                                    VoidedDate = NULL,
                                    VoidReason = NULL
                                WHERE BillingMonthYear = @mYear AND LocationID = @locId;
                            END
                            ELSE
                            BEGIN
                                INSERT INTO dbo.Bar_Monthly_Recovery_Batches
                                (BillingMonthYear, LocationID, StationName, BatchStatus, MemberCount, TotalMonthlyRecovery, TotalCashPayment, TotalMessSub, TotalPrevPending, GrandTotalDeduction, GeneratedByNIC, GeneratedDate)
                                VALUES
                                (@mYear, @locId, @stName, 'Generated', @mc, @tmr, @tcp, @tms, @tpp, @gtd, @genBy, GETDATE());
                            END;";
                        using (SqlCommand cmdBatch = new SqlCommand(batchSql, conn, tran))
                        {
                            cmdBatch.Parameters.AddWithValue("@mYear", monthYear);
                            cmdBatch.Parameters.AddWithValue("@locId", locId);
                            cmdBatch.Parameters.AddWithValue("@stName", stationName);
                            cmdBatch.Parameters.AddWithValue("@mc", fullMembers);
                            cmdBatch.Parameters.AddWithValue("@tmr", fullPos);
                            cmdBatch.Parameters.AddWithValue("@tcp", fullCash);
                            cmdBatch.Parameters.AddWithValue("@tms", fullMess);
                            cmdBatch.Parameters.AddWithValue("@tpp", fullPrev);
                            cmdBatch.Parameters.AddWithValue("@gtd", fullDeduct);
                            cmdBatch.Parameters.AddWithValue("@genBy", operatorNic);
                            cmdBatch.ExecuteNonQuery();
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
                              SUM(CASE WHEN l.TransactionDate>=@mStart AND l.MovementType IN ('PURCHASE_RECEIPT','PURCHASE_VOID') THEN l.QtyTotsOrUnits ELSE 0 END) PurchasedQty,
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

                    gvCrossAccount.ShowFooter = (dt.Rows.Count > 0);
                    gvCrossAccount.DataSource = dt;
                    gvCrossAccount.DataBind();
                    if (gvCrossAccount.FooterRow != null && dt.Rows.Count > 0)
                    {
                        gvCrossAccount.FooterRow.CssClass = "table-secondary fw-bold";
                        gvCrossAccount.FooterRow.Cells[0].Text = "GRAND TOTAL";
                        gvCrossAccount.FooterRow.Cells[0].CssClass = "fw-bold text-dark";
                        gvCrossAccount.FooterRow.Cells[12].Text = totCOGS.ToString("N2");
                        gvCrossAccount.FooterRow.Cells[12].CssClass = "text-end fw-bold text-dark text-nowrap";
                        gvCrossAccount.FooterRow.Cells[13].Text = totRevenue.ToString("N2");
                        gvCrossAccount.FooterRow.Cells[13].CssClass = "text-end fw-bold text-primary text-nowrap";
                        gvCrossAccount.FooterRow.Cells[14].Text = totGrossProfit.ToString("N2");
                        gvCrossAccount.FooterRow.Cells[14].CssClass = "text-end fw-bold text-success text-nowrap";
                    }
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

        private void ExportGridToExcel(GridView gv, string fileName, string sheetTitle = "Report")
        {
            ExcelPackage.License.SetNonCommercialOrganization("Sri Lanka Coast Guard");

            using (ExcelPackage package = new ExcelPackage())
            {
                WriteGridSheet(package, gv, string.IsNullOrWhiteSpace(sheetTitle) ? "Report" : sheetTitle);

                string safeName = Regex.Replace(fileName, "[^A-Za-z0-9_.-]", "_");
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=" + safeName);
                Response.BinaryWrite(package.GetAsByteArray());
                Response.Flush();
                Response.End();
            }
        }

        private void ExportGridToCSV(GridView gv, string fileName)
        {
            ExportGridToExcel(gv, Path.ChangeExtension(fileName, ".xlsx"), "Report");
        }

        private void ShowAlert(string message, string alertType)
        {
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{Server.HtmlEncode(message)}<button type='button' class='btn-close' data-bs-dismiss='alert'></button></div>";
        }
    }
}

