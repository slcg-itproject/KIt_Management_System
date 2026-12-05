using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;

// Alias to resolve ListItem ambiguity
using ListItem = System.Web.UI.WebControls.ListItem;

namespace CG_Dashboard
{
    public partial class Uniform_Stock_View : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private DataTable currentStockData = null;
        private DataTable currentSummaryData = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            // EPPlus license context (for EPPlus 5+)
#if EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
#endif

            if (!IsPostBack)
            {
                LoadStockData();
                LoadSummaryData();
                LoadItemFilter();
            }
        }

        #region Database Methods

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        #endregion

        #region Load Data

        private void LoadItemFilter()
        {
            try
            {
                string query = "SELECT DISTINCT ItemName FROM Stock ORDER BY ItemName";
                DataTable dt = ExecuteQuery(query);

                ddlItemFilter.DataSource = dt;
                ddlItemFilter.DataTextField = "ItemName";
                ddlItemFilter.DataValueField = "ItemName";
                ddlItemFilter.DataBind();
                ddlItemFilter.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- All Items --", ""));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading item filter: " + ex.Message);
            }
        }

        private void LoadStockData()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string itemFilter = ddlItemFilter.SelectedValue;
                string dateFrom = txtDateFrom.Text;
                string dateTo = txtDateTo.Text;

                string query = @"SELECT 
                                    StockID, ReferenceNo, OrderNo, ItemCode, ItemName, 
                                    Quantity, Price, Total, AuthorizationDate
                                 FROM Stock
                                 WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                {
                    query += @" AND (ItemName LIKE @Search 
                               OR ItemCode LIKE @Search 
                               OR OrderNo LIKE @Search 
                               OR ReferenceNo LIKE @Search)";
                }

                if (!string.IsNullOrEmpty(itemFilter))
                {
                    query += " AND ItemName = @ItemFilter";
                }

                if (!string.IsNullOrEmpty(dateFrom))
                {
                    query += " AND CAST(AuthorizationDate AS DATE) >= @DateFrom";
                }

                if (!string.IsNullOrEmpty(dateTo))
                {
                    query += " AND CAST(AuthorizationDate AS DATE) <= @DateTo";
                }

                query += " ORDER BY AuthorizationDate DESC, StockID DESC";

                SqlParameter[] parameters = null;
                int paramIndex = 0;
                int paramCount = 0;

                if (!string.IsNullOrEmpty(search)) paramCount++;
                if (!string.IsNullOrEmpty(itemFilter)) paramCount++;
                if (!string.IsNullOrEmpty(dateFrom)) paramCount++;
                if (!string.IsNullOrEmpty(dateTo)) paramCount++;

                if (paramCount > 0)
                {
                    parameters = new SqlParameter[paramCount];

                    if (!string.IsNullOrEmpty(search))
                    {
                        parameters[paramIndex] = new SqlParameter("@Search", "%" + search + "%");
                        paramIndex++;
                    }

                    if (!string.IsNullOrEmpty(itemFilter))
                    {
                        parameters[paramIndex] = new SqlParameter("@ItemFilter", itemFilter);
                        paramIndex++;
                    }

                    if (!string.IsNullOrEmpty(dateFrom))
                    {
                        parameters[paramIndex] = new SqlParameter("@DateFrom", DateTime.Parse(dateFrom));
                        paramIndex++;
                    }

                    if (!string.IsNullOrEmpty(dateTo))
                    {
                        parameters[paramIndex] = new SqlParameter("@DateTo", DateTime.Parse(dateTo));
                        paramIndex++;
                    }
                }

                currentStockData = ExecuteQuery(query, parameters);
                gvStock.DataSource = currentStockData;
                gvStock.DataBind();

                lblTotalRecords.Text = currentStockData.Rows.Count.ToString();
                UpdateStatistics(currentStockData);
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading stock data: " + ex.Message, "danger");
            }
        }

        private void UpdateStatistics(DataTable dt)
        {
            try
            {
                if (dt.Rows.Count > 0)
                {
                    int totalItems = dt.Rows.Count;
                    int totalQty = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        totalQty += Convert.ToInt32(row["Quantity"]);
                    }

                    lblTotalItems.Text = totalItems.ToString();
                    lblTotalQty.Text = totalQty.ToString();

                    DataTable uniqueDt = dt.DefaultView.ToTable(true, "ItemName");
                    lblUniqueItems.Text = uniqueDt.Rows.Count.ToString();

                    DataTable ordersDt = dt.DefaultView.ToTable(true, "OrderNo");
                    lblTotalOrders.Text = ordersDt.Rows.Count.ToString();
                }
                else
                {
                    lblTotalItems.Text = "0";
                    lblTotalQty.Text = "0";
                    lblUniqueItems.Text = "0";
                    lblTotalOrders.Text = "0";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error updating statistics: " + ex.Message);
            }
        }

        private void LoadSummaryData()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string itemFilter = ddlItemFilter.SelectedValue;
                string dateFrom = txtDateFrom.Text;
                string dateTo = txtDateTo.Text;

                string query = @"SELECT 
                                    ItemCode, 
                                    ItemName, 
                                    SUM(Quantity) AS TotalQuantity,
                                    AVG(Price) AS AveragePrice,
                                    COUNT(*) AS Entries
                                 FROM Stock
                                 WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                {
                    query += @" AND (ItemName LIKE @Search 
                               OR ItemCode LIKE @Search)";
                }

                if (!string.IsNullOrEmpty(itemFilter))
                {
                    query += " AND ItemName = @ItemFilter";
                }

                if (!string.IsNullOrEmpty(dateFrom))
                {
                    query += " AND CAST(AuthorizationDate AS DATE) >= @DateFrom";
                }

                if (!string.IsNullOrEmpty(dateTo))
                {
                    query += " AND CAST(AuthorizationDate AS DATE) <= @DateTo";
                }

                query += " GROUP BY ItemCode, ItemName ORDER BY ItemName";

                SqlParameter[] parameters = null;
                int paramIndex = 0;
                int paramCount = 0;

                if (!string.IsNullOrEmpty(search)) paramCount++;
                if (!string.IsNullOrEmpty(itemFilter)) paramCount++;
                if (!string.IsNullOrEmpty(dateFrom)) paramCount++;
                if (!string.IsNullOrEmpty(dateTo)) paramCount++;

                if (paramCount > 0)
                {
                    parameters = new SqlParameter[paramCount];

                    if (!string.IsNullOrEmpty(search))
                    {
                        parameters[paramIndex] = new SqlParameter("@Search", "%" + search + "%");
                        paramIndex++;
                    }

                    if (!string.IsNullOrEmpty(itemFilter))
                    {
                        parameters[paramIndex] = new SqlParameter("@ItemFilter", itemFilter);
                        paramIndex++;
                    }

                    if (!string.IsNullOrEmpty(dateFrom))
                    {
                        parameters[paramIndex] = new SqlParameter("@DateFrom", DateTime.Parse(dateFrom));
                        paramIndex++;
                    }

                    if (!string.IsNullOrEmpty(dateTo))
                    {
                        parameters[paramIndex] = new SqlParameter("@DateTo", DateTime.Parse(dateTo));
                        paramIndex++;
                    }
                }

                currentSummaryData = ExecuteQuery(query, parameters);
                gvSummary.DataSource = currentSummaryData;
                gvSummary.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading summary: " + ex.Message);
            }
        }

        #endregion

        #region GridView Events

        protected void gvStock_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                string referenceNo = e.CommandArgument.ToString();
                ViewStockDetails(referenceNo);
                ClientScript.RegisterStartupScript(this.GetType(), "showView", "showViewModal();", true);
            }
        }

        private void ViewStockDetails(string referenceNo)
        {
            try
            {
                string query = @"SELECT 
                                    ReferenceNo, OrderNo, BillNumber, SupplierName, 
                                    ItemCode, ItemName, Quantity, Price, Total,
                                    AuthorizedBy, AuthorizationDate
                                 FROM Stock
                                 WHERE ReferenceNo = @ReferenceNo";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReferenceNo", referenceNo)
                };

                DataTable dt = ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    string html = "<div class='table-responsive'>";
                    html += "<table class='table table-bordered'>";

                    html += "<thead><tr>";
                    html += "<th>#</th>";
                    html += "<th>Item Code</th>";
                    html += "<th>Item Name</th>";
                    html += "<th>Qty</th>";
                    html += "<th>Price</th>";
                    html += "<th>Total</th>";
                    html += "</tr></thead><tbody>";

                    int rowNum = 0;
                    decimal grandTotal = 0;
                    string orderNo = "", billNo = "", supplier = "", authorizedBy = "", authDate = "";

                    foreach (DataRow row in dt.Rows)
                    {
                        rowNum++;
                        if (rowNum == 1)
                        {
                            orderNo = row["OrderNo"].ToString();
                            billNo = row["BillNumber"]?.ToString() ?? "-";
                            supplier = row["SupplierName"]?.ToString() ?? "-";
                            authorizedBy = row["AuthorizedBy"]?.ToString() ?? "-";
                            authDate = row["AuthorizationDate"] != DBNull.Value ?
                                Convert.ToDateTime(row["AuthorizationDate"]).ToString("dd/MM/yyyy HH:mm") : "-";
                        }

                        decimal total = Convert.ToDecimal(row["Total"]);
                        grandTotal += total;

                        html += "<tr>";
                        html += "<td>" + rowNum + "</td>";
                        html += "<td>" + row["ItemCode"] + "</td>";
                        html += "<td>" + row["ItemName"] + "</td>";
                        html += "<td class='text-center'>" + row["Quantity"] + "</td>";
                        html += "<td class='text-end'>" + Convert.ToDecimal(row["Price"]).ToString("N2") + "</td>";
                        html += "<td class='text-end'>" + total.ToString("N2") + "</td>";
                        html += "</tr>";
                    }

                    html += "</tbody></table>";
                    html += "</div>";

                    html += "<div class='summary-box mt-3'>";
                    html += "<div class='row'>";
                    html += "<div class='col-md-6'>";
                    html += "<strong>Reference:</strong> " + referenceNo + "<br/>";
                    html += "<strong>Order No:</strong> " + orderNo + "<br/>";
                    html += "<strong>Bill No:</strong> " + billNo + "<br/>";
                    html += "<strong>Supplier:</strong> " + supplier + "<br/>";
                    html += "</div>";
                    html += "<div class='col-md-6 text-end'>";
                    html += "<strong>Authorized By:</strong> " + authorizedBy + "<br/>";
                    html += "<strong>Auth Date:</strong> " + authDate + "<br/>";
                    html += "<strong>Total Amount:</strong> <span class='total-amount' style='font-size:20px;color:#38a169;'>" + grandTotal.ToString("N2") + "</span>";
                    html += "</div>";
                    html += "</div>";
                    html += "</div>";

                    string safeHtml = html.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
                    ClientScript.RegisterStartupScript(this.GetType(), "viewContent",
                        "document.getElementById('viewContent').innerHTML = '" + safeHtml + "';", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
            }
        }

        protected void gvStock_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f7fafc'";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor=''";
            }
        }

        protected void gvStock_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvStock.PageIndex = e.NewPageIndex;
            LoadStockData();
        }

        protected void gvSummary_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f7fafc'";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor=''";
            }
        }

        #endregion

        #region Button Events

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadStockData();
            LoadSummaryData();
            ShowMessage("Filter applied successfully.", "success");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlItemFilter.SelectedIndex = 0;
            txtDateFrom.Text = "";
            txtDateTo.Text = "";
            LoadStockData();
            LoadSummaryData();
            ShowMessage("Data refreshed successfully.", "success");
        }

        #endregion

        #region Export Functions

        private DataTable GetExportData()
        {
            if (currentStockData == null || currentStockData.Rows.Count == 0)
            {
                LoadStockData();
            }
            return currentStockData;
        }

        private DataTable GetExportSummaryData()
        {
            if (currentSummaryData == null || currentSummaryData.Rows.Count == 0)
            {
                LoadSummaryData();
            }
            return currentSummaryData;
        }

        // ============================================================
        // SUMMARY EXPORTS
        // ============================================================

        protected void lnkSummaryExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = GetExportSummaryData();
            if (dt.Rows.Count == 0)
            {
                ShowMessage("No summary data to export.", "warning");
                return;
            }
            ExportToExcel(dt, "StockSummary_" + DateTime.Now.ToString("yyyyMMdd"));
        }

        protected void lnkSummaryPDF_Click(object sender, EventArgs e)
        {
            DataTable dt = GetExportSummaryData();
            if (dt.Rows.Count == 0)
            {
                ShowMessage("No summary data to export.", "warning");
                return;
            }
            ExportToPDF(dt, "StockSummary_" + DateTime.Now.ToString("yyyyMMdd"), "Stock Summary Report");
        }

        protected void lnkSummaryWord_Click(object sender, EventArgs e)
        {
            DataTable dt = GetExportSummaryData();
            if (dt.Rows.Count == 0)
            {
                ShowMessage("No summary data to export.", "warning");
                return;
            }
            ExportToWord(dt, "StockSummary_" + DateTime.Now.ToString("yyyyMMdd"), "Stock Summary Report");
        }

        // ============================================================
        // INVENTORY EXPORTS
        // ============================================================

        protected void lnkInventoryExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = GetExportData();
            if (dt.Rows.Count == 0)
            {
                ShowMessage("No stock data to export.", "warning");
                return;
            }
            ExportToExcel(dt, "StockInventory_" + DateTime.Now.ToString("yyyyMMdd"));
        }

        protected void lnkInventoryPDF_Click(object sender, EventArgs e)
        {
            DataTable dt = GetExportData();
            if (dt.Rows.Count == 0)
            {
                ShowMessage("No stock data to export.", "warning");
                return;
            }
            ExportToPDF(dt, "StockInventory_" + DateTime.Now.ToString("yyyyMMdd"), "Stock Inventory Report");
        }

        protected void lnkInventoryWord_Click(object sender, EventArgs e)
        {
            DataTable dt = GetExportData();
            if (dt.Rows.Count == 0)
            {
                ShowMessage("No stock data to export.", "warning");
                return;
            }
            ExportToWord(dt, "StockInventory_" + DateTime.Now.ToString("yyyyMMdd"), "Stock Inventory Report");
        }

        #endregion

        #region Export Helpers

        private void ExportToExcel(DataTable dt, string fileName)
        {
            try
            {
                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Stock Data");

                    // Set header style
                    using (var range = worksheet.Cells[1, 1, 1, dt.Columns.Count])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(45, 55, 72));
                        range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Add headers
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = dt.Columns[i].ColumnName;
                    }

                    // Add data
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            object value = dt.Rows[row][col];
                            worksheet.Cells[row + 2, col + 1].Value = value;
                        }
                    }

                    worksheet.Cells.AutoFitColumns();

                    // Add title
                    worksheet.Cells[1, 1, 1, dt.Columns.Count].Merge = true;
                    worksheet.Cells[1, 1].Value = fileName.Replace("_", " ");
                    worksheet.Cells[1, 1].Style.Font.Size = 16;
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.InsertRow(1, 1);

                    worksheet.Cells[2, 1, 2, dt.Columns.Count].Merge = true;
                    worksheet.Cells[2, 1].Value = "Generated: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cells[2, 1].Style.Font.Italic = true;
                    worksheet.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells[dt.Rows.Count + 3, 1, dt.Rows.Count + 3, dt.Columns.Count].Merge = true;
                    worksheet.Cells[dt.Rows.Count + 3, 1].Value = "Total Records: " + dt.Rows.Count;
                    worksheet.Cells[dt.Rows.Count + 3, 1].Style.Font.Bold = true;
                    worksheet.Cells[dt.Rows.Count + 3, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName + ".xlsx");
                    Response.BinaryWrite(package.GetAsByteArray());
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting to Excel: " + ex.Message, "danger");
            }
        }

        private void ExportToPDF(DataTable dt, string fileName, string title)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    Document doc = new Document(PageSize.A4, 20f, 20f, 20f, 20f);
                    PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                    doc.Open();

                    // Title
                    Paragraph titleParagraph = new Paragraph(title, new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD));
                    titleParagraph.Alignment = Element.ALIGN_CENTER;
                    doc.Add(titleParagraph);

                    // Date
                    Paragraph dateParagraph = new Paragraph("Generated: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                        new Font(Font.FontFamily.HELVETICA, 10, Font.ITALIC));
                    dateParagraph.Alignment = Element.ALIGN_CENTER;
                    doc.Add(dateParagraph);

                    // Total records
                    Paragraph recordsParagraph = new Paragraph("Total Records: " + dt.Rows.Count,
                        new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD));
                    recordsParagraph.Alignment = Element.ALIGN_CENTER;
                    doc.Add(recordsParagraph);

                    doc.Add(new Paragraph(" "));

                    // Table
                    PdfPTable table = new PdfPTable(dt.Columns.Count);
                    table.WidthPercentage = 100;

                    // Headers
                    foreach (DataColumn col in dt.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(col.ColumnName, new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD)));
                        cell.BackgroundColor = new BaseColor(45, 55, 72);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.Padding = 5;
                        table.AddCell(cell);
                    }

                    // Data
                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn col in dt.Columns)
                        {
                            string value = row[col].ToString();
                            if (col.DataType == typeof(decimal) || col.DataType == typeof(double))
                            {
                                if (!string.IsNullOrEmpty(value))
                                {
                                    decimal num = Convert.ToDecimal(value);
                                    value = num.ToString("N2");
                                }
                            }
                            PdfPCell cell = new PdfPCell(new Phrase(value, new Font(Font.FontFamily.HELVETICA, 9)));
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell.Padding = 5;
                            table.AddCell(cell);
                        }
                    }

                    doc.Add(table);

                    // Footer
                    doc.Add(new Paragraph(" "));
                    Paragraph footer = new Paragraph(title + " - Generated on " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") +
                        "\nCG Dashboard - Uniform Management System", new Font(Font.FontFamily.HELVETICA, 8));
                    footer.Alignment = Element.ALIGN_CENTER;
                    doc.Add(footer);

                    doc.Close();

                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName + ".pdf");
                    Response.BinaryWrite(ms.ToArray());
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting to PDF: " + ex.Message, "danger");
            }
        }

        private void ExportToWord(DataTable dt, string fileName, string title)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("<html xmlns:o='urn:schemas-microsoft-com:office:office' ");
                sb.Append("xmlns:w='urn:schemas-microsoft-com:office:word' ");
                sb.Append("xmlns='http://www.w3.org/TR/REC-html40'>");
                sb.Append("<head>");
                sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8'>");
                sb.Append("<!--[if gte mso 9]>");
                sb.Append("<xml>");
                sb.Append("<w:WordDocument>");
                sb.Append("<w:View>Print</w:View>");
                sb.Append("<w:Zoom>100</w:Zoom>");
                sb.Append("</w:WordDocument>");
                sb.Append("</xml>");
                sb.Append("<![endif]-->");
                sb.Append("<style>");
                sb.Append("body { font-family: 'Arial', sans-serif; padding: 30px; }");
                sb.Append("h1 { color: #2d3748; border-bottom: 3px solid #667eea; padding-bottom: 10px; }");
                sb.Append(".report-header { margin-bottom: 20px; }");
                sb.Append(".report-header p { margin: 3px 0; }");
                sb.Append("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
                sb.Append("th { background-color: #2d3748; color: white; font-weight: bold; padding: 8px; border: 1px solid #2d3748; }");
                sb.Append("td { padding: 6px 10px; border: 1px solid #ddd; }");
                sb.Append(".footer { margin-top: 30px; text-align: center; color: #999; font-size: 11px; border-top: 1px solid #ddd; padding-top: 15px; }");
                sb.Append("</style>");
                sb.Append("</head><body>");

                sb.Append("<div class='report-header'>");
                sb.Append("<h1>" + title + "</h1>");
                sb.Append("<p><strong>Generated:</strong> " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "</p>");
                sb.Append("<p><strong>Total Records:</strong> " + dt.Rows.Count + "</p>");
                sb.Append("</div>");

                sb.Append("<table>");
                sb.Append("<thead><tr>");
                foreach (DataColumn col in dt.Columns)
                {
                    sb.Append("<th>" + col.ColumnName + "</th>");
                }
                sb.Append("</tr></thead>");
                sb.Append("<tbody>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<tr>");
                    foreach (DataColumn col in dt.Columns)
                    {
                        string value = row[col].ToString();
                        if (col.DataType == typeof(decimal) || col.DataType == typeof(double))
                        {
                            if (!string.IsNullOrEmpty(value))
                            {
                                decimal num = Convert.ToDecimal(value);
                                value = num.ToString("N2");
                            }
                        }
                        sb.Append("<td>" + value + "</td>");
                    }
                    sb.Append("</tr>");
                }
                sb.Append("</tbody>");
                sb.Append("</table>");

                sb.Append("<div class='footer'>");
                sb.Append(title + " - Generated on " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "<br/>");
                sb.Append("CG Dashboard - Uniform Management System");
                sb.Append("</div>");
                sb.Append("</body></html>");

                Response.Clear();
                Response.ContentType = "application/msword";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName + ".doc");
                Response.Write(sb.ToString());
                Response.End();
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting to Word: " + ex.Message, "danger");
            }
        }

        #endregion

        #region UI Helpers

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }

        #endregion
    }
}