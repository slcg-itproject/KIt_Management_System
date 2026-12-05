using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;

namespace CG_Dashboard
{
    public static class BarThermalPrinter
    {
        private class ReceiptItem
        {
            public string ItemName { get; set; }
            public string ServingUnit { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal SubTotal { get; set; }
        }

        private class SharedMemberSplit
        {
            public int MemberOrder { get; set; }
            public string CustomerOfficialNo { get; set; }
            public string CustomerName { get; set; }
            public decimal ShareAmount { get; set; }
            public string ReceiptNo { get; set; }
        }

        private class ReceiptData
        {
            public long SaleID { get; set; }
            public string ReceiptNo { get; set; }
            public DateTime SaleDate { get; set; }
            public DateTime CreatedDate { get; set; }
            public string CustomerType { get; set; }
            public string CustomerOfficialNo { get; set; }
            public string CustomerName { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal CashReceived { get; set; }
            public decimal BalanceReturned { get; set; }
            public string OperatorLoginID { get; set; }
            public bool IsReprinted { get; set; }
            public int ReprintCount { get; set; }
            public string StationName { get; set; }
            public string BaseName { get; set; }
            public string BarTitle { get; set; }
            public bool IsSharedBill { get; set; }
            public string SharedGroupCode { get; set; }
            public List<ReceiptItem> Items { get; set; } = new List<ReceiptItem>();
            public List<SharedMemberSplit> SharedMembers { get; set; } = new List<SharedMemberSplit>();
        }

        private static ReceiptData LoadReceiptData(long saleId, bool isReprint)
        {
            using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
            {
                conn.Open();

                if (isReprint)
                {
                    using (SqlCommand cmdUp = new SqlCommand("UPDATE dbo.Bar_Sales_Headers SET IsReprinted = 1, ReprintCount = ReprintCount + 1 WHERE SaleID = @saleId AND IsCancelled = 0", conn))
                    {
                        cmdUp.Parameters.AddWithValue("@saleId", saleId);
                        cmdUp.ExecuteNonQuery();
                    }
                }

                string sqlHeader = @"
                    SELECT 
                        s.SaleID,
                        s.ReceiptNo, 
                        s.SaleDate, 
                        s.CustomerType, 
                        s.CustomerOfficialNo, 
                        s.CustomerName, 
                        s.TotalAmount, 
                        s.CashReceived, 
                        s.BalanceReturned, 
                        s.OperatorLoginID, 
                        s.IsReprinted, 
                        s.ReprintCount,
                        s.CreatedDate,
                        l.StationName, 
                        l.BaseName
                    FROM dbo.Bar_Sales_Headers s
                    INNER JOIN dbo.Bar_Locations l ON s.LocationID = l.LocationID
                    WHERE s.SaleID = @saleId AND s.IsCancelled = 0";

                ReceiptData data = null;
                using (SqlCommand cmd = new SqlCommand(sqlHeader, conn))
                {
                    cmd.Parameters.AddWithValue("@saleId", saleId);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            data = new ReceiptData
                            {
                                SaleID = saleId,
                                ReceiptNo = rdr["ReceiptNo"].ToString(),
                                SaleDate = Convert.ToDateTime(rdr["SaleDate"]),
                                CreatedDate = rdr["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(rdr["CreatedDate"]) : DateTime.MinValue,
                                CustomerType = rdr["CustomerType"].ToString(),
                                CustomerOfficialNo = rdr["CustomerOfficialNo"]?.ToString() ?? "",
                                CustomerName = rdr["CustomerName"]?.ToString() ?? "",
                                TotalAmount = Convert.ToDecimal(rdr["TotalAmount"]),
                                CashReceived = Convert.ToDecimal(rdr["CashReceived"]),
                                BalanceReturned = Convert.ToDecimal(rdr["BalanceReturned"]),
                                OperatorLoginID = rdr["OperatorLoginID"]?.ToString() ?? "",
                                IsReprinted = Convert.ToBoolean(rdr["IsReprinted"]),
                                ReprintCount = Convert.ToInt32(rdr["ReprintCount"]),
                                StationName = rdr["StationName"]?.ToString() ?? "SLCG ROHANA",
                                BaseName = rdr["BaseName"]?.ToString() ?? ""
                            };
                        }
                    }
                }

                if (data == null) return null;

                string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                data.BarTitle = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                    ? "SENIOR SAILORS' WARDROOM BAR"
                    : "OFFICERS' WARDROOM BAR";

                string sqlShared = @"
                    IF OBJECT_ID('dbo.Bar_Shared_Bill_Links', 'U') IS NOT NULL
                    BEGIN
                        SELECT l2.MemberOrder, ISNULL(s.CustomerOfficialNo, '') AS CustomerOfficialNo,
                               s.CustomerName, l2.ShareAmount, s.ReceiptNo, l1.SharedGroupCode, l1.GrandTotal
                        FROM dbo.Bar_Shared_Bill_Links l1
                        INNER JOIN dbo.Bar_Shared_Bill_Links l2 ON l2.SharedGroupCode = l1.SharedGroupCode
                        INNER JOIN dbo.Bar_Sales_Headers s ON s.SaleID = l2.SaleID
                        WHERE l1.SaleID = @saleId
                        ORDER BY l2.MemberOrder;
                    END;";

                using (SqlCommand cmdShared = new SqlCommand(sqlShared, conn))
                {
                    cmdShared.Parameters.AddWithValue("@saleId", saleId);
                    using (SqlDataReader sr = cmdShared.ExecuteReader())
                    {
                        while (sr.Read())
                        {
                            data.IsSharedBill = true;
                            data.SharedGroupCode = sr["SharedGroupCode"].ToString();
                            data.TotalAmount = Convert.ToDecimal(sr["GrandTotal"]);
                            data.SharedMembers.Add(new SharedMemberSplit
                            {
                                MemberOrder = Convert.ToInt32(sr["MemberOrder"]),
                                CustomerOfficialNo = sr["CustomerOfficialNo"]?.ToString() ?? "",
                                CustomerName = sr["CustomerName"]?.ToString() ?? "",
                                ShareAmount = Convert.ToDecimal(sr["ShareAmount"]),
                                ReceiptNo = sr["ReceiptNo"]?.ToString() ?? ""
                            });
                        }
                    }
                }

                string sqlItems = data.IsSharedBill
                    ? @"
                        SELECT
                            i.ItemName,
                            d.ServingUnit,
                            SUM(d.Quantity) AS Quantity,
                            d.UnitPrice,
                            SUM(d.SubTotal) AS SubTotal
                        FROM dbo.Bar_Shared_Bill_Links l
                        INNER JOIN dbo.Bar_Sale_Details d ON d.SaleID = l.SaleID
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        WHERE l.SharedGroupCode = @groupCode
                        GROUP BY i.ItemID, i.ItemName, d.ServingUnit, d.UnitPrice
                        ORDER BY i.ItemName"
                    : @"
                        SELECT 
                            i.ItemName, 
                            d.ServingUnit, 
                            d.Quantity, 
                            d.UnitPrice, 
                            d.SubTotal
                        FROM dbo.Bar_Sale_Details d
                        INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                        WHERE d.SaleID = @saleId
                        ORDER BY d.SaleDetailID";

                using (SqlCommand cmd = new SqlCommand(sqlItems, conn))
                {
                    if (data.IsSharedBill)
                        cmd.Parameters.AddWithValue("@groupCode", data.SharedGroupCode);
                    else
                        cmd.Parameters.AddWithValue("@saleId", saleId);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            data.Items.Add(new ReceiptItem
                            {
                                ItemName = rdr["ItemName"].ToString(),
                                ServingUnit = rdr["ServingUnit"]?.ToString() ?? "",
                                Quantity = Convert.ToDecimal(rdr["Quantity"]),
                                UnitPrice = Convert.ToDecimal(rdr["UnitPrice"]),
                                SubTotal = Convert.ToDecimal(rdr["SubTotal"])
                            });
                        }
                    }
                }

                return data;
            }
        }

        /// <summary>
        /// Prints the sale receipt directly to the selected Windows POS printer without opening any browser window, tab, or popup dialog.
        /// </summary>
        public static bool PrintReceiptDirect(long saleId, string targetPrinter, string paperWidth, bool isReprint, out string message, out string receiptNo)
        {
            receiptNo = "";
            message = "";

            try
            {
                ReceiptData data = LoadReceiptData(saleId, isReprint);
                if (data == null)
                {
                    message = $"Receipt record #{saleId} could not be loaded from database.";
                    return false;
                }

                receiptNo = data.ReceiptNo;

                // Resolve printer
                string resolvedPrinter = targetPrinter;
                if (string.IsNullOrWhiteSpace(resolvedPrinter))
                {
                    try
                    {
                        resolvedPrinter = new PrinterSettings().PrinterName;
                    }
                    catch { }
                }

                if (string.IsNullOrWhiteSpace(resolvedPrinter))
                {
                    message = "No POS printer is configured or selected.";
                    return false;
                }

                PrintDocument pd = new PrintDocument();
                pd.PrinterSettings.PrinterName = resolvedPrinter;

                if (!pd.PrinterSettings.IsValid)
                {
                    message = $"Selected printer '{resolvedPrinter}' is offline or not installed on this system.";
                    return false;
                }

                // Suppress any Windows print progress/status dialogs
                pd.PrintController = new StandardPrintController();

                // Paper width and size configuration
                bool is58mm = string.Equals(paperWidth, "58mm", StringComparison.OrdinalIgnoreCase);
                string rollSearch = is58mm ? "58" : "80";

                foreach (PaperSize ps in pd.PrinterSettings.PaperSizes)
                {
                    if (ps.PaperName.IndexOf(rollSearch, StringComparison.OrdinalIgnoreCase) >= 0 &&
                        ps.PaperName.IndexOf("Roll", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        pd.DefaultPageSettings.PaperSize = ps;
                        break;
                    }
                }

                pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                pd.OriginAtMargins = false;

                pd.PrintPage += (sender, e) =>
                {
                    RenderReceiptOnGraphics(e.Graphics, data, is58mm);
                    e.HasMorePages = false;
                };

                pd.Print();
                message = $"Receipt {data.ReceiptNo} sent directly to printer '{resolvedPrinter}'.";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Direct printing failed on '{targetPrinter}': {ex.Message}";
                return false;
            }
        }

        private static void RenderReceiptOnGraphics(Graphics g, ReceiptData data, bool is58mm)
        {
            float clipWidth = g.VisibleClipBounds.Width;
            float left = is58mm ? 4f : 5f;
            float rightBuffer = is58mm ? 8f : 12f;
            float totalWidth;

            // Dynamically adapt to hardware printable width if available, or use safe defaults
            if (clipWidth > 150f && clipWidth < 400f)
            {
                totalWidth = clipWidth - left - rightBuffer;
            }
            else
            {
                totalWidth = is58mm ? 188f : 267f;
            }

            float y = 8f;

            using (Font fOrg = new Font("Arial", is58mm ? 8.5f : 9.5f, FontStyle.Bold))
            using (Font fTitle = new Font("Arial", is58mm ? 8.0f : 9.0f, FontStyle.Bold))
            using (Font fHeader = new Font("Arial", is58mm ? 7.5f : 8.0f, FontStyle.Bold))
            using (Font fRegular = new Font("Arial", is58mm ? 7.0f : 8.0f, FontStyle.Regular))
            using (Font fSmall = new Font("Arial", is58mm ? 6.5f : 7.0f, FontStyle.Regular))
            using (Font fWatermark = new Font("Arial", is58mm ? 7.0f : 7.5f, FontStyle.Bold))
            using (Pen penDashed = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash })
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center })
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, FormatFlags = StringFormatFlags.NoWrap })
            using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near })
            {
                // 1. Organization & Station Header
                g.DrawString("SRI LANKA COAST GUARD", fOrg, Brushes.Black, new RectangleF(left, y, totalWidth, 16), sfCenter);
                y += 16;
                g.DrawString(data.BarTitle, fTitle, Brushes.Black, new RectangleF(left, y, totalWidth, 15), sfCenter);
                y += 15;
                g.DrawString($"STATION: {data.StationName}", fRegular, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                y += 16;

                // Reprint watermark if applicable
                if (data.IsReprinted)
                {
                    g.DrawString($"*** REPRINT / DUPLICATE RECEIPT (#{data.ReprintCount}) ***", fWatermark, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                    y += 15;
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 5;

                // 2. Receipt Metadata
                string saleTypeDesc = data.IsSharedBill
                    ? $"SHARED BILL ({data.SharedMembers.Count} MEMBERS)"
                    : (data.CustomerType == "MonthlyAccount" ? "MONTHLY ACCOUNT" :
                       (data.CustomerType == "Visitor" ? "VISITOR / EXTERNAL SALE" : "DIRECT CASH"));

                g.DrawString($"Receipt No : {(data.IsSharedBill ? data.SharedGroupCode : data.ReceiptNo)}", fRegular, Brushes.Black, left, y);
                y += 13;
                g.DrawString($"Bill Date  : {data.SaleDate:yyyy-MM-dd HH:mm}", fRegular, Brushes.Black, left, y);
                y += 13;
                if (data.CreatedDate != DateTime.MinValue && data.CreatedDate.Date != data.SaleDate.Date)
                {
                    g.DrawString($"Processed  : {data.CreatedDate:yyyy-MM-dd HH:mm} (Delayed Entry)", fSmall, Brushes.Black, left, y);
                    y += 12;
                }
                g.DrawString($"Sale Type  : {saleTypeDesc}", fRegular, Brushes.Black, left, y);
                y += 13;

                if (data.IsSharedBill)
                {
                    g.DrawString($"Split Mode : Equal Share / Monthly A/C", fRegular, Brushes.Black, left, y);
                    y += 14;
                }
                else if (data.CustomerType == "MonthlyAccount")
                {
                    if (!string.IsNullOrEmpty(data.CustomerOfficialNo))
                    {
                        g.DrawString($"Official No: {data.CustomerOfficialNo}", fRegular, Brushes.Black, left, y);
                        y += 13;
                    }
                    g.DrawString($"Member     : {data.CustomerName}", fRegular, Brushes.Black, left, y);
                    y += 14;
                }
                else if (data.CustomerType == "Visitor")
                {
                    g.DrawString($"Customer   : {data.CustomerName} (VISITOR GUEST)", fRegular, Brushes.Black, left, y);
                    y += 13;
                    if (!string.IsNullOrEmpty(data.CustomerOfficialNo) && data.CustomerOfficialNo != "VISITOR")
                    {
                        g.DrawString($"Ref / OffNo: {data.CustomerOfficialNo}", fRegular, Brushes.Black, left, y);
                        y += 13;
                    }
                    y += 1;
                }
                else
                {
                    g.DrawString($"Customer   : {data.CustomerName}", fRegular, Brushes.Black, left, y);
                    y += 14;
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 5;

                // 3. Items Table Header
                float colItemWidth = is58mm ? 75f : 115f;
                float colQtyX = left + colItemWidth;
                float colQtyWidth = is58mm ? 22f : 28f;
                float colRateX = colQtyX + colQtyWidth;
                float colRateWidth = is58mm ? 43f : 54f;
                float colAmtX = colRateX + colRateWidth;
                float colAmtWidth = totalWidth - (colAmtX - left);

                g.DrawString("Item", fHeader, Brushes.Black, left, y);
                g.DrawString("Qty", fHeader, Brushes.Black, new RectangleF(colQtyX, y, colQtyWidth, 14), sfCenter);
                g.DrawString("Rate", fHeader, Brushes.Black, new RectangleF(colRateX, y, colRateWidth, 14), sfRight);
                g.DrawString("Amount", fHeader, Brushes.Black, new RectangleF(colAmtX, y, colAmtWidth, 14), sfRight);
                y += 15;

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 5;

                // 4. Item Rows
                foreach (var item in data.Items)
                {
                    string itemDisplay = string.IsNullOrEmpty(item.ServingUnit) 
                        ? item.ItemName 
                        : $"{item.ItemName} ({item.ServingUnit})";

                    // Truncate cleanly if too wide to avoid overlapping adjacent columns
                    if (is58mm && itemDisplay.Length > 13) itemDisplay = itemDisplay.Substring(0, 11) + "..";
                    else if (!is58mm && itemDisplay.Length > 20) itemDisplay = itemDisplay.Substring(0, 18) + "..";

                    g.DrawString(itemDisplay, fRegular, Brushes.Black, new RectangleF(left, y, colItemWidth, 14));
                    g.DrawString($"{item.Quantity:F0}", fRegular, Brushes.Black, new RectangleF(colQtyX, y, colQtyWidth, 14), sfCenter);
                    g.DrawString($"{item.UnitPrice:N2}", fRegular, Brushes.Black, new RectangleF(colRateX, y, colRateWidth, 14), sfRight);
                    g.DrawString($"{item.SubTotal:N2}", fRegular, Brushes.Black, new RectangleF(colAmtX, y, colAmtWidth, 14), sfRight);
                    y += 14;
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 6;

                // 5. Total & Cash Information
                g.DrawString("TOTAL AMOUNT:", fTitle, Brushes.Black, left, y);
                g.DrawString($"Rs. {data.TotalAmount:N2}", fOrg, Brushes.Black, new RectangleF(left, y, totalWidth, 18), sfRight);
                y += 18;

                if (data.CustomerType == "DirectCash" || data.CustomerType == "Visitor")
                {
                    g.DrawString("Cash Tendered:", fRegular, Brushes.Black, left, y);
                    g.DrawString($"Rs. {data.CashReceived:N2}", fRegular, Brushes.Black, new RectangleF(left, y, totalWidth, 13), sfRight);
                    y += 13;

                    g.DrawString("Change Returned:", fRegular, Brushes.Black, left, y);
                    g.DrawString($"Rs. {data.BalanceReturned:N2}", fRegular, Brushes.Black, new RectangleF(left, y, totalWidth, 13), sfRight);
                    y += 15;
                }

                if (data.IsSharedBill && data.SharedMembers.Count > 0)
                {
                    g.DrawLine(penDashed, left, y, left + totalWidth, y);
                    y += 5;
                    g.DrawString($"SHARED EQUAL SPLIT ({data.SharedMembers.Count} MEMBERS):", fHeader, Brushes.Black, left, y);
                    y += 13;
                    foreach (var m in data.SharedMembers)
                    {
                        string label = string.IsNullOrEmpty(m.CustomerOfficialNo) ? m.CustomerName : $"{m.CustomerOfficialNo} {m.CustomerName}";
                        if (is58mm && label.Length > 18) label = label.Substring(0, 16) + "..";
                        else if (!is58mm && label.Length > 26) label = label.Substring(0, 24) + "..";
                        g.DrawString($"{m.MemberOrder}. {label}", fSmall, Brushes.Black, left, y);
                        g.DrawString($"Rs. {m.ShareAmount:N2}", fSmall, Brushes.Black, new RectangleF(left, y, totalWidth, 13), sfRight);
                        y += 12;
                    }
                    y += 3;
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 12;

                // 6. Signatures & Footer
                g.DrawLine(Pens.Black, left, y + 10, left + (is58mm ? 100f : 130f), y + 10);
                y += 12;
                g.DrawString("Member / Customer Signature", fSmall, Brushes.Black, left, y);
                y += 12;
                g.DrawString($"Issued By: {data.OperatorLoginID}", fSmall, Brushes.Black, left, y);
                y += 14;
                g.DrawString("*** THANK YOU ***", fTitle, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                y += 30; // Paper advance feed for tear/cutter
            }
        }

        /// <summary>
        /// Generates the HTML receipt string for hidden frame printing or audit logging.
        /// </summary>
        public static string GenerateReceiptHtml(long saleId, bool isReprint)
        {
            ReceiptData data = LoadReceiptData(saleId, isReprint);
            if (data == null) return "";

            StringBuilder sb = new StringBuilder();
            sb.Append("<div class='receipt-header'>");
            sb.Append("<div style='font-size:12px; font-weight:bold;'>SRI LANKA COAST GUARD</div>");
            sb.Append($"<div class='receipt-title'>{data.BarTitle}</div>");
            sb.Append($"<div style='font-size:11px;'>STATION: {data.StationName}</div>");
            sb.Append("</div>");

            if (data.IsReprinted)
            {
                sb.Append($"<div class='reprint-watermark'>*** REPRINT / DUPLICATE RECEIPT (#{data.ReprintCount}) ***</div>");
            }

            string saleTypeDesc = data.IsSharedBill
                ? $"SHARED BILL ({data.SharedMembers.Count} MEMBERS)"
                : ((data.CustomerType == "MonthlyAccount") ? "MONTHLY ACCOUNT" :
                   (data.CustomerType == "Visitor") ? "VISITOR / EXTERNAL SALE" : "DIRECT CASH");

            sb.Append("<div style='font-size:11px; margin-bottom:5px;'>");
            sb.Append($"<div><strong>Receipt No:</strong> {(data.IsSharedBill ? data.SharedGroupCode : data.ReceiptNo)}</div>");
            sb.Append($"<div><strong>Bill Date:</strong> {data.SaleDate:yyyy-MM-dd HH:mm}</div>");
            if (data.CreatedDate != DateTime.MinValue && data.CreatedDate.Date != data.SaleDate.Date)
            {
                sb.Append($"<div><strong>Processed:</strong> {data.CreatedDate:yyyy-MM-dd HH:mm} (Delayed Entry)</div>");
            }
            sb.Append($"<div><strong>Sale Type:</strong> {saleTypeDesc}</div>");

            if (data.IsSharedBill)
            {
                sb.Append("<div><strong>Split Mode:</strong> Equal Share (Monthly A/C)</div>");
            }
            else if (data.CustomerType == "MonthlyAccount")
            {
                if (!string.IsNullOrEmpty(data.CustomerOfficialNo))
                {
                    sb.Append($"<div><strong>Official No:</strong> {data.CustomerOfficialNo}</div>");
                }
                sb.Append($"<div><strong>Member:</strong> {data.CustomerName}</div>");
            }
            else if (data.CustomerType == "Visitor")
            {
                sb.Append($"<div><strong>Customer:</strong> {data.CustomerName} (VISITOR GUEST)</div>");
                if (!string.IsNullOrEmpty(data.CustomerOfficialNo) && data.CustomerOfficialNo != "VISITOR")
                {
                    sb.Append($"<div><strong>Ref / Official No:</strong> {data.CustomerOfficialNo}</div>");
                }
            }
            else
            {
                sb.Append($"<div><strong>Customer:</strong> {data.CustomerName}</div>");
            }
            sb.Append("</div>");

            sb.Append("<div class='receipt-divider'></div>");
            sb.Append("<table class='receipt-table'>");
            sb.Append("<thead><tr><th>Item</th><th style='text-align:center;'>Qty</th><th style='text-align:right;'>Rate</th><th style='text-align:right;'>Amount</th></tr></thead>");
            sb.Append("<tbody>");

            foreach (var r in data.Items)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{r.ItemName} {(string.IsNullOrEmpty(r.ServingUnit) ? "" : "(" + r.ServingUnit + ")")}</td>");
                sb.Append($"<td style='text-align:center;'>{r.Quantity:F0}</td>");
                sb.Append($"<td style='text-align:right;'>{r.UnitPrice:N2}</td>");
                sb.Append($"<td style='text-align:right;'>{r.SubTotal:N2}</td>");
                sb.Append("</tr>");
            }

            sb.Append("</tbody></table>");
            sb.Append("<div class='receipt-divider'></div>");

            sb.Append("<div style='display:flex; justify-content:space-between; font-weight:bold; font-size:13px; margin:5px 0;'>");
            sb.Append("<span>TOTAL AMOUNT:</span>");
            sb.Append($"<span>Rs. {data.TotalAmount:N2}</span>");
            sb.Append("</div>");

            if (data.CustomerType == "DirectCash" || data.CustomerType == "Visitor")
            {
                sb.Append($"<div style='display:flex; justify-content:space-between; font-size:11px;'><span>Cash Tendered:</span><span>Rs. {data.CashReceived:N2}</span></div>");
                sb.Append($"<div style='display:flex; justify-content:space-between; font-size:11px;'><span>Change Returned:</span><span>Rs. {data.BalanceReturned:N2}</span></div>");
            }

            if (data.IsSharedBill && data.SharedMembers.Count > 0)
            {
                sb.Append("<div class='receipt-divider'></div>");
                sb.Append($"<div style='font-size:11px; font-weight:bold; margin-bottom:3px;'>SHARED EQUAL SPLIT ({data.SharedMembers.Count} MEMBERS)</div>");
                sb.Append("<table class='receipt-table'><tbody>");
                foreach (var m in data.SharedMembers)
                {
                    string lbl = string.IsNullOrEmpty(m.CustomerOfficialNo) ? m.CustomerName : $"{m.CustomerOfficialNo} - {m.CustomerName}";
                    sb.Append($"<tr><td>{m.MemberOrder}. {lbl}</td><td style='text-align:right;'><strong>Rs. {m.ShareAmount:N2}</strong></td></tr>");
                }
                sb.Append("</tbody></table>");
            }

            sb.Append("<div class='receipt-divider'></div>");
            sb.Append("<div style='margin-top:20px; font-size:10px;'>");
            sb.Append("<div style='border-top:1px dashed #000; width:140px; margin-top:25px; margin-bottom:2px;'></div>");
            sb.Append("<div>Member / Customer Signature</div>");
            sb.Append($"<div style='margin-top:8px;'>Issued By: {data.OperatorLoginID}</div>");
            sb.Append("<div style='text-align:center; margin-top:10px; font-style:italic;'>*** THANK YOU ***</div>");
            sb.Append("</div>");

            return sb.ToString();
        }

        private class RecoveryReceiptData
        {
            public long RecoveryID { get; set; }
            public string ReceiptNo { get; set; }
            public DateTime CreatedDate { get; set; }
            public string PaymentType { get; set; }
            public string CustomerNIC { get; set; }
            public string CustomerOfficialNo { get; set; }
            public string CustomerName { get; set; }
            public decimal AmountReceived { get; set; }
            public decimal RemainingPending { get; set; }
            public string Remarks { get; set; }
            public string OperatorLoginID { get; set; }
            public string StationName { get; set; }
            public string BarTitle { get; set; }
            public bool IsReprint { get; set; }
        }

        private static RecoveryReceiptData LoadRecoveryReceiptData(long recoveryId, bool isReprint)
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
                        if (!rdr.Read()) return null;

                        string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                        return new RecoveryReceiptData
                        {
                            RecoveryID = recoveryId,
                            ReceiptNo = rdr["RecoveryReceiptNo"].ToString(),
                            CreatedDate = Convert.ToDateTime(rdr["CreatedDate"]),
                            PaymentType = rdr["PaymentType"]?.ToString() ?? "Cash",
                            CustomerNIC = rdr["CustomerNIC"]?.ToString() ?? "",
                            CustomerOfficialNo = rdr["CustomerOfficialNo"]?.ToString() ?? "",
                            CustomerName = rdr["CustomerName"]?.ToString() ?? "",
                            AmountReceived = Convert.ToDecimal(rdr["AmountReceived"]),
                            RemainingPending = Convert.ToDecimal(rdr["RemainingPending"]),
                            Remarks = rdr["Remarks"]?.ToString() ?? "",
                            OperatorLoginID = rdr["OperatorLoginID"]?.ToString() ?? "",
                            StationName = rdr["StationName"]?.ToString() ?? "SLCG ROHANA",
                            BarTitle = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                                ? "SENIOR SAILORS' WARDROOM BAR"
                                : "OFFICERS' WARDROOM BAR",
                            IsReprint = isReprint
                        };
                    }
                }
            }
        }

        public static bool PrintRecoveryReceiptDirect(long recoveryId, string targetPrinter, string paperWidth, bool isReprint, out string message, out string receiptNo)
        {
            receiptNo = "";
            message = "";

            try
            {
                RecoveryReceiptData data = LoadRecoveryReceiptData(recoveryId, isReprint);
                if (data == null)
                {
                    message = $"Recovery receipt #{recoveryId} could not be loaded from database.";
                    return false;
                }

                receiptNo = data.ReceiptNo;

                string resolvedPrinter = targetPrinter;
                if (string.IsNullOrWhiteSpace(resolvedPrinter))
                {
                    try
                    {
                        resolvedPrinter = new PrinterSettings().PrinterName;
                    }
                    catch { }
                }

                if (string.IsNullOrWhiteSpace(resolvedPrinter))
                {
                    message = "No POS printer is configured or selected.";
                    return false;
                }

                PrintDocument pd = new PrintDocument();
                pd.PrinterSettings.PrinterName = resolvedPrinter;

                if (!pd.PrinterSettings.IsValid)
                {
                    message = $"Selected printer '{resolvedPrinter}' is offline or not installed on this system.";
                    return false;
                }

                pd.PrintController = new StandardPrintController();

                bool is58mm = string.Equals(paperWidth, "58mm", StringComparison.OrdinalIgnoreCase);
                string rollSearch = is58mm ? "58" : "80";

                foreach (PaperSize ps in pd.PrinterSettings.PaperSizes)
                {
                    if (ps.PaperName.IndexOf(rollSearch, StringComparison.OrdinalIgnoreCase) >= 0 &&
                        ps.PaperName.IndexOf("Roll", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        pd.DefaultPageSettings.PaperSize = ps;
                        break;
                    }
                }

                pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                pd.OriginAtMargins = false;

                pd.PrintPage += (sender, e) =>
                {
                    RenderRecoveryReceiptOnGraphics(e.Graphics, data, is58mm);
                    e.HasMorePages = false;
                };

                pd.Print();
                message = $"Payment receipt {data.ReceiptNo} sent directly to printer '{resolvedPrinter}'.";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Direct printing failed on '{targetPrinter}': {ex.Message}";
                return false;
            }
        }

        private static void RenderRecoveryReceiptOnGraphics(Graphics g, RecoveryReceiptData data, bool is58mm)
        {
            float clipWidth = g.VisibleClipBounds.Width;
            float left = is58mm ? 4f : 5f;
            float rightBuffer = is58mm ? 8f : 12f;
            float totalWidth = (clipWidth > 150f && clipWidth < 400f)
                ? (clipWidth - left - rightBuffer)
                : (is58mm ? 188f : 267f);

            float y = 8f;

            using (Font fOrg = new Font("Arial", is58mm ? 8.5f : 9.5f, FontStyle.Bold))
            using (Font fTitle = new Font("Arial", is58mm ? 8.0f : 9.0f, FontStyle.Bold))
            using (Font fRegular = new Font("Arial", is58mm ? 7.0f : 8.0f, FontStyle.Regular))
            using (Font fSmall = new Font("Arial", is58mm ? 6.5f : 7.0f, FontStyle.Regular))
            using (Font fWatermark = new Font("Arial", is58mm ? 7.0f : 7.5f, FontStyle.Bold))
            using (Pen penDashed = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash })
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center })
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString("SRI LANKA COAST GUARD", fOrg, Brushes.Black, new RectangleF(left, y, totalWidth, 16), sfCenter);
                y += 16;
                g.DrawString(data.BarTitle, fTitle, Brushes.Black, new RectangleF(left, y, totalWidth, 15), sfCenter);
                y += 15;
                g.DrawString($"STATION: {data.StationName}", fRegular, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                y += 15;
                g.DrawString("DIRECT RECOVERY / PAYMENT RECEIPT", fWatermark, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                y += 15;

                if (data.IsReprint)
                {
                    g.DrawString("*** REPRINT / DUPLICATE ***", fWatermark, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                    y += 14;
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 5;

                g.DrawString($"Receipt No : {data.ReceiptNo}", fRegular, Brushes.Black, left, y);
                y += 13;
                g.DrawString($"Date       : {data.CreatedDate:yyyy-MM-dd HH:mm}", fRegular, Brushes.Black, left, y);
                y += 13;
                g.DrawString($"Pay Method : {data.PaymentType}", fRegular, Brushes.Black, left, y);
                y += 13;
                if (!string.IsNullOrEmpty(data.CustomerOfficialNo))
                {
                    g.DrawString($"Official No: {data.CustomerOfficialNo}", fRegular, Brushes.Black, left, y);
                    y += 13;
                }
                if (!string.IsNullOrEmpty(data.CustomerName))
                {
                    g.DrawString($"Member     : {data.CustomerName}", fRegular, Brushes.Black, new RectangleF(left, y, totalWidth, 24));
                    y += (data.CustomerName.Length > (is58mm ? 22 : 30) ? 24 : 14);
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 6;

                g.DrawString("AMOUNT PAID:", fTitle, Brushes.Black, left, y);
                g.DrawString($"Rs. {data.AmountReceived:N2}", fOrg, Brushes.Black, new RectangleF(left, y, totalWidth, 18), sfRight);
                y += 18;

                g.DrawString("Remaining Balance:", fRegular, Brushes.Black, left, y);
                g.DrawString($"Rs. {data.RemainingPending:N2}", fTitle, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfRight);
                y += 15;

                if (!string.IsNullOrWhiteSpace(data.Remarks))
                {
                    g.DrawString($"Remarks: {data.Remarks}", fSmall, Brushes.Black, new RectangleF(left, y, totalWidth, 22));
                    y += 18;
                }

                g.DrawLine(penDashed, left, y, left + totalWidth, y);
                y += 12;

                g.DrawLine(Pens.Black, left, y + 10, left + (is58mm ? 100f : 130f), y + 10);
                y += 12;
                g.DrawString("Member Signature", fSmall, Brushes.Black, left, y);
                y += 12;
                g.DrawString($"Issued By: {data.OperatorLoginID}", fSmall, Brushes.Black, left, y);
                y += 14;
                g.DrawString("*** THANK YOU ***", fTitle, Brushes.Black, new RectangleF(left, y, totalWidth, 14), sfCenter);
                y += 30;
            }
        }
    }
}
