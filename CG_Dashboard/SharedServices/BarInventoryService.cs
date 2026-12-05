using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace CG_Dashboard
{
    public class SharedBillMemberInfo
    {
        public string CustomerNIC { get; set; }
        public string CustomerOfficialNo { get; set; }
        public string CustomerName { get; set; }
    }

    public static class BarInventoryService
    {
        public class ConsumedBatchSlice
        {
            public int ItemId { get; set; }
            public string ServingUnit { get; set; }
            public long BatchId { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

        public static void EnsureSharedBillSchema(SqlConnection conn, SqlTransaction tx)
        {
            const string sql = @"
                IF OBJECT_ID('dbo.Bar_Shared_Bill_Links', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Bar_Shared_Bill_Links (
                        LinkID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        SharedGroupCode VARCHAR(50) NOT NULL,
                        SaleID BIGINT NOT NULL,
                        MemberOrder INT NOT NULL,
                        TotalMembers INT NOT NULL,
                        GrandTotal DECIMAL(18,2) NOT NULL,
                        ShareAmount DECIMAL(18,2) NOT NULL,
                        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                    );
                    CREATE NONCLUSTERED INDEX IX_Bar_Shared_Bill_Links_Group ON dbo.Bar_Shared_Bill_Links(SharedGroupCode);
                    CREATE UNIQUE NONCLUSTERED INDEX UX_Bar_Shared_Bill_Links_Sale ON dbo.Bar_Shared_Bill_Links(SaleID);
                END;";
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }
        public static DataTable PreviewSale(SqlConnection conn, int locationId, int itemId, decimal quantity,
            IDictionary<long, decimal> reservedBatchQuantities = null)
        {
            if (quantity <= 0) throw new InvalidOperationException("Quantity must be positive.");
            var result = new DataTable();
            result.Columns.Add("Quantity", typeof(decimal));
            result.Columns.Add("UnitPrice", typeof(decimal));
            var batches = new DataTable();
            using (var cmd = new SqlCommand(@"
                SELECT BatchID,RemainingQuantity,SellingPricePerSalesUnit
                FROM dbo.Bar_Stock_Batches
                WHERE LocationID=@loc AND ItemID=@item AND RemainingQuantity>0
                ORDER BY ReceivedDate,BatchID", conn))
            {
                cmd.Parameters.AddWithValue("@loc", locationId);
                cmd.Parameters.AddWithValue("@item", itemId);
                new SqlDataAdapter(cmd).Fill(batches);
            }
            decimal remaining = quantity;
            foreach (DataRow batch in batches.Rows)
            {
                if (remaining <= 0) break;
                long batchId = Convert.ToInt64(batch["BatchID"]);
                decimal batchRemaining = Convert.ToDecimal(batch["RemainingQuantity"]);
                if (reservedBatchQuantities != null && reservedBatchQuantities.TryGetValue(batchId, out decimal reserved))
                {
                    batchRemaining = Math.Max(0m, batchRemaining - reserved);
                }
                if (batchRemaining <= 0) continue;

                decimal take = Math.Min(remaining, batchRemaining);
                decimal price = Convert.ToDecimal(batch["SellingPricePerSalesUnit"]);
                if (result.Rows.Count > 0 && Convert.ToDecimal(result.Rows[result.Rows.Count - 1]["UnitPrice"]) == price)
                {
                    result.Rows[result.Rows.Count - 1]["Quantity"] = Convert.ToDecimal(result.Rows[result.Rows.Count - 1]["Quantity"]) + take;
                }
                else
                {
                    result.Rows.Add(take, price);
                }
                remaining -= take;
            }
            if (result.Rows.Count == 0 && batches.Rows.Count == 0)
                throw new InvalidOperationException("No stock available for issuing.");
            if (remaining > 0)
                throw new InvalidOperationException("Insufficient stock available. Please check the available quantity.");
            return result;
        }

        public static decimal AllocateSale(SqlConnection conn, SqlTransaction tx, long saleId,
            int locationId, int itemId, string servingUnit, decimal quantity,
            DateTime saleDate, string receiptNo, string operatorNic, long? specificBatchId = null)
        {
            var slices = ConsumeBatchesForItem(conn, tx, locationId, itemId, servingUnit, quantity, saleDate, receiptNo, operatorNic, specificBatchId);
            decimal total = 0;
            foreach (var slice in slices)
            {
                decimal sub = Math.Round(slice.Quantity * slice.UnitPrice, 2, MidpointRounding.AwayFromZero);
                InsertDetailAndBatchAllocation(conn, tx, saleId, slice.ItemId, slice.ServingUnit,
                    slice.Quantity, slice.UnitPrice, sub, slice.BatchId, slice.Quantity);
                total += sub;
            }
            return total;
        }

        private static void InsertDetailAndBatchAllocation(SqlConnection conn, SqlTransaction tx,
            long saleId, int itemId, string servingUnit, decimal detailQty, decimal unitPrice,
            decimal subTotal, long batchId, decimal allocQty)
        {
            long detailId;
            using (var cmd = new SqlCommand(@"
                INSERT dbo.Bar_Sale_Details(SaleID,ItemID,ServingUnit,Quantity,UnitPrice,SubTotal)
                VALUES(@sale,@item,@unit,@qty,@price,@subtotal);
                SELECT CONVERT(bigint,SCOPE_IDENTITY());", conn, tx))
            {
                cmd.Parameters.AddWithValue("@sale", saleId);
                cmd.Parameters.AddWithValue("@item", itemId);
                cmd.Parameters.AddWithValue("@unit", servingUnit);
                cmd.Parameters.AddWithValue("@qty", detailQty);
                cmd.Parameters.AddWithValue("@price", unitPrice);
                cmd.Parameters.AddWithValue("@subtotal", subTotal);
                detailId = Convert.ToInt64(cmd.ExecuteScalar());
            }

            using (var cmd = new SqlCommand(@"
                INSERT dbo.Bar_Sale_Batch_Allocations(SaleDetailID,BatchID,Quantity,UnitPrice)
                VALUES(@detail,@batch,@qty,@price);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@detail", detailId);
                cmd.Parameters.AddWithValue("@batch", batchId);
                cmd.Parameters.AddWithValue("@qty", allocQty);
                cmd.Parameters.AddWithValue("@price", unitPrice);
                cmd.ExecuteNonQuery();
            }
        }

        private static List<ConsumedBatchSlice> ConsumeBatchesForItem(SqlConnection conn, SqlTransaction tx,
            int locationId, int itemId, string servingUnit, decimal quantity,
            DateTime saleDate, string receiptNo, string operatorNic, long? specificBatchId)
        {
            if (quantity <= 0) throw new InvalidOperationException("Sale quantity must be positive.");
            var batches = new DataTable();
            using (var cmd = new SqlCommand(@"
                SELECT BatchID,RemainingQuantity,SellingPricePerSalesUnit
                FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                WHERE LocationID=@loc AND ItemID=@item AND RemainingQuantity>0
                ORDER BY ReceivedDate,BatchID", conn, tx))
            {
                cmd.Parameters.AddWithValue("@loc", locationId);
                cmd.Parameters.AddWithValue("@item", itemId);
                new SqlDataAdapter(cmd).Fill(batches);
            }
            decimal available = 0;
            foreach (DataRow row in batches.Rows) available += Convert.ToDecimal(row["RemainingQuantity"]);
            if (available == 0)
                throw new InvalidOperationException("No stock available for issuing.");
            if (available < quantity)
                throw new InvalidOperationException("Insufficient stock available. Please check the available quantity.");

            decimal ledgerBalance;
            using (var cmd = new SqlCommand(@"
                SELECT ISNULL(SUM(QtyTotsOrUnits),0) FROM dbo.Bar_Stock_Ledger WITH (UPDLOCK,HOLDLOCK)
                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
            {
                cmd.Parameters.AddWithValue("@loc", locationId);
                cmd.Parameters.AddWithValue("@item", itemId);
                ledgerBalance = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            if (ledgerBalance < quantity || ledgerBalance != available)
                throw new InvalidOperationException("Stock ledger and FIFO batches do not match. Reconcile stock before sale.");

            var slices = new List<ConsumedBatchSlice>();
            if (specificBatchId.HasValue && specificBatchId.Value > 0)
            {
                DataRow chosenBatch = null;
                foreach (DataRow row in batches.Rows)
                {
                    if (Convert.ToInt64(row["BatchID"]) == specificBatchId.Value)
                    {
                        chosenBatch = row;
                        break;
                    }
                }
                if (chosenBatch == null)
                    throw new InvalidOperationException("Selected stock lot #" + specificBatchId.Value + " has no remaining stock.");

                decimal batchAvailable = Convert.ToDecimal(chosenBatch["RemainingQuantity"]);
                if (batchAvailable < quantity)
                    throw new InvalidOperationException("Insufficient stock in selected lot #" + specificBatchId.Value + " (Available: " + batchAvailable.ToString("0.##") + ").");

                long batchId = specificBatchId.Value;
                decimal price = Convert.ToDecimal(chosenBatch["SellingPricePerSalesUnit"]);
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Bar_Stock_Batches SET RemainingQuantity=RemainingQuantity-@qty
                    WHERE BatchID=@batch AND RemainingQuantity>=@qty;
                    IF @@ROWCOUNT<>1 THROW 50002,'Selected stock lot changed during sale',1;
                    INSERT dbo.Bar_Stock_Ledger
                      (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                       BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                    VALUES(@loc,@item,@date,'POS_SALE',-@qty,@balance-@qty,@receipt,
                           'Selected lot '+CONVERT(varchar(30),@batch),@operator);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@batch", batchId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@date", saleDate);
                    cmd.Parameters.AddWithValue("@balance", ledgerBalance);
                    cmd.Parameters.AddWithValue("@receipt", receiptNo);
                    cmd.Parameters.AddWithValue("@operator", operatorNic);
                    cmd.ExecuteNonQuery();
                }

                slices.Add(new ConsumedBatchSlice
                {
                    ItemId = itemId,
                    ServingUnit = servingUnit,
                    BatchId = batchId,
                    Quantity = quantity,
                    UnitPrice = price
                });
                return slices;
            }

            decimal remaining = quantity;
            foreach (DataRow batch in batches.Rows)
            {
                if (remaining <= 0) break;
                long batchId = Convert.ToInt64(batch["BatchID"]);
                decimal take = Math.Min(remaining, Convert.ToDecimal(batch["RemainingQuantity"]));
                decimal price = Convert.ToDecimal(batch["SellingPricePerSalesUnit"]);
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Bar_Stock_Batches SET RemainingQuantity=RemainingQuantity-@qty
                    WHERE BatchID=@batch AND RemainingQuantity>=@qty;
                    IF @@ROWCOUNT<>1 THROW 50002,'FIFO batch changed during sale',1;
                    INSERT dbo.Bar_Stock_Ledger
                      (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                       BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                    VALUES(@loc,@item,@date,'POS_SALE',-@qty,@balance-@qty,@receipt,
                           'FIFO batch '+CONVERT(varchar(30),@batch),@operator);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@batch", batchId);
                    cmd.Parameters.AddWithValue("@qty", take);
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@date", saleDate);
                    cmd.Parameters.AddWithValue("@balance", ledgerBalance);
                    cmd.Parameters.AddWithValue("@receipt", receiptNo);
                    cmd.Parameters.AddWithValue("@operator", operatorNic);
                    cmd.ExecuteNonQuery();
                }

                slices.Add(new ConsumedBatchSlice
                {
                    ItemId = itemId,
                    ServingUnit = servingUnit,
                    BatchId = batchId,
                    Quantity = take,
                    UnitPrice = price
                });
                ledgerBalance -= take;
                remaining -= take;
            }
            return slices;
        }

        public static long AllocateSharedBillSale(SqlConnection conn, SqlTransaction tx,
            int locationId, DateTime saleDate, string sharedGroupCode, string operatorNic,
            DataTable cartTable, IList<SharedBillMemberInfo> members, out decimal grandTotal)
        {
            if (members == null || members.Count < 2)
                throw new InvalidOperationException("Shared bill requires at least 2 personnel.");
            if (cartTable == null || cartTable.Rows.Count == 0)
                throw new InvalidOperationException("Order cart is empty.");

            EnsureSharedBillSchema(conn, tx);

            // Deduct batches once: explicit lot selections first, then FIFO items
            var allSlices = new List<ConsumedBatchSlice>();
            foreach (DataRow r in cartTable.Rows)
            {
                long batchId = r["BatchID"] == DBNull.Value ? 0L : Convert.ToInt64(r["BatchID"]);
                if (batchId > 0)
                {
                    allSlices.AddRange(ConsumeBatchesForItem(conn, tx, locationId,
                        Convert.ToInt32(r["ItemID"]), Convert.ToString(r["ServingUnit"]),
                        Convert.ToDecimal(r["Quantity"]), saleDate, sharedGroupCode, operatorNic, batchId));
                }
            }
            foreach (DataRow r in cartTable.Rows)
            {
                long batchId = r["BatchID"] == DBNull.Value ? 0L : Convert.ToInt64(r["BatchID"]);
                if (batchId <= 0)
                {
                    allSlices.AddRange(ConsumeBatchesForItem(conn, tx, locationId,
                        Convert.ToInt32(r["ItemID"]), Convert.ToString(r["ServingUnit"]),
                        Convert.ToDecimal(r["Quantity"]), saleDate, sharedGroupCode, operatorNic, null));
                }
            }

            int n = members.Count;
            grandTotal = 0m;
            foreach (var slice in allSlices)
            {
                long qtyHundredths = (long)Math.Round(slice.Quantity * 100m, MidpointRounding.AwayFromZero);
                if (qtyHundredths < n)
                    throw new InvalidOperationException($"Item quantity ({slice.Quantity:0.##}) cannot be split across {n} members without dropping below 0.01 units per share.");
                grandTotal += Math.Round(slice.Quantity * slice.UnitPrice, 2, MidpointRounding.AwayFromZero);
            }

            long grandCents = (long)Math.Round(grandTotal * 100m, MidpointRounding.AwayFromZero);
            long baseMemberCents = grandCents / n;
            long remMemberCents = grandCents % n;

            long[] memberTargetCents = new long[n];
            for (int m = 0; m < n; m++)
            {
                memberTargetCents[m] = baseMemberCents + (m < remMemberCents ? 1L : 0L);
            }

            int sliceCount = allSlices.Count;
            decimal[,] shareQtys = new decimal[n, sliceCount];
            long[,] shareSubCents = new long[n, sliceCount];

            for (int s = 0; s < sliceCount; s++)
            {
                var slice = allSlices[s];
                long qtyHundredths = (long)Math.Round(slice.Quantity * 100m, MidpointRounding.AwayFromZero);
                long qBase = qtyHundredths / n;
                long qRem = qtyHundredths % n;

                long sliceCents = (long)Math.Round(slice.Quantity * slice.UnitPrice * 100m, MidpointRounding.AwayFromZero);
                long cBase = sliceCents / n;
                long cRem = sliceCents % n;

                for (int m = 0; m < n; m++)
                {
                    long qH = qBase + (((m + s) % n) < qRem ? 1L : 0L);
                    long sC = cBase + (((m + s) % n) < cRem ? 1L : 0L);
                    shareQtys[m, s] = qH / 100m;
                    shareSubCents[m, s] = sC;
                }
            }

            // Reconcile any +/- 1-cent multi-line rounding difference onto the last line per member
            // so each member's SUM(SubTotal) matches their exact equal target share.
            for (int m = 0; m < n; m++)
            {
                long rowSum = 0;
                for (int s = 0; s < sliceCount; s++) rowSum += shareSubCents[m, s];
                long diff = memberTargetCents[m] - rowSum;
                if (diff != 0 && sliceCount > 0)
                {
                    shareSubCents[m, sliceCount - 1] += diff;
                }
            }

            long firstSaleId = 0;
            for (int m = 0; m < n; m++)
            {
                var mem = members[m];
                decimal memberShare = memberTargetCents[m] / 100m;
                string memberReceipt = $"{sharedGroupCode}-S{m + 1}";

                long saleId;
                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Bar_Sales_Headers
                    (ReceiptNo, SaleDate, LocationID, CustomerType, CustomerNIC, CustomerOfficialNo, CustomerName, TotalAmount, CashReceived, BalanceReturned, OperatorLoginID, IsReprinted, ReprintCount, IsCancelled, CreatedDate)
                    VALUES
                    (@ReceiptNo, @SaleDate, @LocationID, 'MonthlyAccount', @CustomerNIC, @CustomerOfficialNo, @CustomerName, @TotalAmount, @TotalAmount, 0, @OperatorLoginID, 0, 0, 0, GETDATE());
                    SELECT CONVERT(bigint, SCOPE_IDENTITY());", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@ReceiptNo", memberReceipt);
                    cmd.Parameters.AddWithValue("@SaleDate", saleDate);
                    cmd.Parameters.AddWithValue("@LocationID", locationId);
                    cmd.Parameters.AddWithValue("@CustomerNIC", (object)mem.CustomerNIC ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CustomerOfficialNo", (object)mem.CustomerOfficialNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CustomerName", mem.CustomerName);
                    cmd.Parameters.AddWithValue("@TotalAmount", memberShare);
                    cmd.Parameters.AddWithValue("@OperatorLoginID", operatorNic);
                    saleId = Convert.ToInt64(cmd.ExecuteScalar());
                }

                if (firstSaleId == 0) firstSaleId = saleId;

                for (int s = 0; s < sliceCount; s++)
                {
                    var slice = allSlices[s];
                    decimal qtyShare = shareQtys[m, s];
                    decimal subShare = shareSubCents[m, s] / 100m;
                    InsertDetailAndBatchAllocation(conn, tx, saleId, slice.ItemId, slice.ServingUnit,
                        qtyShare, slice.UnitPrice, subShare, slice.BatchId, qtyShare);
                }

                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Bar_Shared_Bill_Links
                    (SharedGroupCode, SaleID, MemberOrder, TotalMembers, GrandTotal, ShareAmount)
                    VALUES (@group, @sale, @order, @totalMembers, @grandTotal, @shareAmount);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@group", sharedGroupCode);
                    cmd.Parameters.AddWithValue("@sale", saleId);
                    cmd.Parameters.AddWithValue("@order", m + 1);
                    cmd.Parameters.AddWithValue("@totalMembers", n);
                    cmd.Parameters.AddWithValue("@grandTotal", grandTotal);
                    cmd.Parameters.AddWithValue("@shareAmount", memberShare);
                    cmd.ExecuteNonQuery();
                }
            }

            return firstSaleId;
        }

        public static void ReverseSale(SqlConnection conn, SqlTransaction tx, long saleId,
            int expectedLocationId, string operatorNic, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("A cancellation reason is required.");

            EnsureSharedBillSchema(conn, tx);

            var linkedSaleIds = new List<long>();
            using (var cmd = new SqlCommand(@"
                SELECT l2.SaleID
                FROM dbo.Bar_Shared_Bill_Links l1
                INNER JOIN dbo.Bar_Shared_Bill_Links l2 ON l2.SharedGroupCode = l1.SharedGroupCode
                INNER JOIN dbo.Bar_Sales_Headers h ON h.SaleID = l2.SaleID
                WHERE l1.SaleID = @sale AND h.IsCancelled = 0
                ORDER BY l2.MemberOrder, l2.SaleID;", conn, tx))
            {
                cmd.Parameters.AddWithValue("@sale", saleId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) linkedSaleIds.Add(rd.GetInt64(0));
                }
            }

            if (linkedSaleIds.Count > 0)
            {
                foreach (long siblingId in linkedSaleIds)
                {
                    ReverseSingleSale(conn, tx, siblingId, expectedLocationId, operatorNic, reason);
                }
                return;
            }

            ReverseSingleSale(conn, tx, saleId, expectedLocationId, operatorNic, reason);
        }

        private static void ReverseSingleSale(SqlConnection conn, SqlTransaction tx, long saleId,
            int expectedLocationId, string operatorNic, string reason)
        {
            int locationId;
            string receipt;
            string customerType;
            string customerNic;
            DateTime saleDate;
            decimal saleTotal;
            using (var cmd = new SqlCommand(@"
                SELECT LocationID,ReceiptNo,CustomerType,CustomerNIC,SaleDate,TotalAmount
                FROM dbo.Bar_Sales_Headers WITH (UPDLOCK,HOLDLOCK)
                WHERE SaleID=@sale AND IsCancelled=0", conn, tx))
            {
                cmd.Parameters.AddWithValue("@sale", saleId);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("Sale already cancelled or missing.");
                    locationId = rd.GetInt32(0);
                    receipt = rd.GetString(1);
                    customerType = rd.GetString(2);
                    customerNic = rd.IsDBNull(3) ? null : rd.GetString(3);
                    saleDate = rd.GetDateTime(4);
                    saleTotal = rd.GetDecimal(5);
                }
            }
            if (locationId != expectedLocationId)
                throw new UnauthorizedAccessException("This receipt belongs to another station.");
            if (customerType == "MonthlyAccount")
            {
                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(1) FROM dbo.Bar_Monthly_Bills
                    WHERE CustomerNIC=@nic AND BillingMonthYear=@month", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@nic", customerNic);
                    cmd.Parameters.AddWithValue("@month", saleDate.ToString("yyyy-MM"));
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("A billed sale requires finance review before cancellation.");
                }
            }
            var allocations = new DataTable();
            using (var cmd = new SqlCommand(@"
                SELECT a.BatchID,d.ItemID,a.Quantity
                FROM dbo.Bar_Sale_Batch_Allocations a
                JOIN dbo.Bar_Sale_Details d ON d.SaleDetailID=a.SaleDetailID
                WHERE d.SaleID=@sale ORDER BY a.AllocationID", conn, tx))
            {
                cmd.Parameters.AddWithValue("@sale", saleId);
                new SqlDataAdapter(cmd).Fill(allocations);
            }
            if (allocations.Rows.Count == 0)
                throw new InvalidOperationException("This sale has no FIFO allocations; manual legacy review is required.");
            foreach (DataRow allocation in allocations.Rows)
            {
                long batchId = Convert.ToInt64(allocation["BatchID"]);
                int itemId = Convert.ToInt32(allocation["ItemID"]);
                decimal qty = Convert.ToDecimal(allocation["Quantity"]);
                using (var cmd = new SqlCommand(@"
                    DECLARE @balance DECIMAL(18,2);
                    SELECT @balance=ISNULL(SUM(QtyTotsOrUnits),0)
                    FROM dbo.Bar_Stock_Ledger WITH (UPDLOCK,HOLDLOCK)
                    WHERE LocationID=@loc AND ItemID=@item;
                    UPDATE dbo.Bar_Stock_Batches SET RemainingQuantity=RemainingQuantity+@qty
                    WHERE BatchID=@batch AND RemainingQuantity+@qty<=ReceivedQuantity;
                    IF @@ROWCOUNT<>1 THROW 50003,'FIFO batch restoration failed',1;
                    INSERT dbo.Bar_Stock_Ledger
                      (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                       BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                    VALUES(@loc,@item,GETDATE(),'SALE_REVERSAL',@qty,@balance+@qty,@receipt,
                           'Restored FIFO batch '+CONVERT(varchar(30),@batch),@operator);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@batch", batchId);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@receipt", receipt);
                    cmd.Parameters.AddWithValue("@operator", operatorNic);
                    cmd.ExecuteNonQuery();
                }
            }
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.Bar_Sales_Headers SET IsCancelled=1
                WHERE SaleID=@sale AND IsCancelled=0;
                IF @@ROWCOUNT<>1 THROW 50004,'Sale cancellation was already processed',1;", conn, tx))
            {
                cmd.Parameters.AddWithValue("@sale", saleId);
                cmd.ExecuteNonQuery();
            }
            if (customerType == "DirectCash" || customerType == "Visitor")
            {
                using (var cmd = new SqlCommand(@"
                    DECLARE @balance DECIMAL(18,2)=0;
                    SELECT TOP 1 @balance=Balance FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK,HOLDLOCK)
                    WHERE LocationID=@loc ORDER BY CashTransID DESC;
                    INSERT dbo.Bar_Cash_Transactions
                      (LocationID,TransactionDate,TransType,CashIn,CashOut,Balance,
                       ReferenceNo,Description,OperatorLoginID)
                    VALUES(@loc,GETDATE(),'CASH_SALE_REVERSAL',0,@total,@balance-@total,
                           @receipt,@reason,@operator);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@total", saleTotal);
                    cmd.Parameters.AddWithValue("@receipt", receipt);
                    cmd.Parameters.AddWithValue("@reason", reason);
                    cmd.Parameters.AddWithValue("@operator", operatorNic);
                    cmd.ExecuteNonQuery();
                }
            }
            using (var cmd = new SqlCommand(@"
                INSERT dbo.Bar_Audit_Log(OperatorLoginID,ActionType,Details,IPAddress)
                VALUES(@operator,'SALE_CANCEL',@details,'127.0.0.1')", conn, tx))
            {
                cmd.Parameters.AddWithValue("@operator", operatorNic);
                cmd.Parameters.AddWithValue("@details", "Cancelled receipt " + receipt + ": " + reason);
                cmd.ExecuteNonQuery();
            }
        }

        public static void AdjustStock(SqlConnection conn, SqlTransaction tx, int locationId,
            int itemId, decimal quantity, string movementType, string reason, string operatorNic)
        {
            if (quantity == 0 || string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("A nonzero adjustment and reason are required.");
            decimal ledgerBalance;
            using (var cmd = new SqlCommand(@"
                SELECT ISNULL(SUM(QtyTotsOrUnits),0) FROM dbo.Bar_Stock_Ledger WITH (UPDLOCK,HOLDLOCK)
                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
            {
                cmd.Parameters.AddWithValue("@loc", locationId);
                cmd.Parameters.AddWithValue("@item", itemId);
                ledgerBalance = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            decimal batchesBalance;
            using (var cmd = new SqlCommand(@"
                SELECT ISNULL(SUM(RemainingQuantity),0) FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
            {
                cmd.Parameters.AddWithValue("@loc", locationId);
                cmd.Parameters.AddWithValue("@item", itemId);
                batchesBalance = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            if (ledgerBalance != batchesBalance)
                throw new InvalidOperationException("Ledger and batch stock differ; review the legacy balance before adjustment.");

            var allocations = new List<KeyValuePair<long, decimal>>();
            if (quantity > 0)
            {
                decimal costPrice = 0m;
                decimal sellingPrice = 0m;
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1 CostPerPurchaseUnit, SellingPricePerSalesUnit
                    FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                    WHERE ItemID=@item AND SellingPricePerSalesUnit > 0
                    ORDER BY CASE WHEN LocationID=@loc THEN 0 ELSE 1 END, ReceivedDate DESC, BatchID DESC", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            costPrice = rd.GetDecimal(0);
                            sellingPrice = rd.GetDecimal(1);
                        }
                    }
                }
                if (sellingPrice <= 0)
                {
                    using (var cmd = new SqlCommand(@"
                        SELECT ISNULL(DefaultCostPrice,0), ISNULL(SellingPrice,0)
                        FROM dbo.Bar_Items WHERE ItemID=@item", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@item", itemId);
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                costPrice = rd.GetDecimal(0);
                                sellingPrice = rd.GetDecimal(1);
                            }
                        }
                    }
                }
                if (sellingPrice <= 0)
                    throw new InvalidOperationException("This item has no established batch selling price. Please submit initial stock through Oncharge first.");

                long newBatchId;
                using (var cmd = new SqlCommand(@"
                    INSERT dbo.Bar_Stock_Batches
                      (LocationID,ItemID,PurchaseItemID,ReceivedDate,ReceivedQuantity,
                       RemainingQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit,IsOpeningStock)
                    VALUES(@loc,@item,NULL,GETDATE(),@qty,@qty,@cost,@sell,0);
                    SELECT CONVERT(bigint,SCOPE_IDENTITY());", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@cost", costPrice);
                    cmd.Parameters.AddWithValue("@sell", sellingPrice);
                    newBatchId = Convert.ToInt64(cmd.ExecuteScalar());
                }
                allocations.Add(new KeyValuePair<long, decimal>(newBatchId, quantity));
            }
            else
            {
                if (batchesBalance < -quantity)
                    throw new InvalidOperationException("Adjustment exceeds available stock.");
                decimal remaining = -quantity;
                var batches = new DataTable();
                using (var cmd = new SqlCommand(@"
                    SELECT BatchID,RemainingQuantity FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                    WHERE LocationID=@loc AND ItemID=@item AND RemainingQuantity>0
                    ORDER BY ReceivedDate,BatchID", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    new SqlDataAdapter(cmd).Fill(batches);
                }
                foreach (DataRow row in batches.Rows)
                {
                    if (remaining <= 0) break;
                    decimal take = Math.Min(remaining, Convert.ToDecimal(row["RemainingQuantity"]));
                    using (var cmd = new SqlCommand(@"
                        UPDATE dbo.Bar_Stock_Batches SET RemainingQuantity=RemainingQuantity-@qty
                        WHERE BatchID=@batch AND RemainingQuantity>=@qty;
                        IF @@ROWCOUNT<>1 THROW 50006,'Adjustment batch changed',1;", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@batch", Convert.ToInt64(row["BatchID"]));
                        cmd.Parameters.AddWithValue("@qty", take);
                        cmd.ExecuteNonQuery();
                    }
                    allocations.Add(new KeyValuePair<long, decimal>(Convert.ToInt64(row["BatchID"]), take));
                    remaining -= take;
                }
                if (remaining != 0) throw new InvalidOperationException("Insufficient FIFO batches for adjustment.");
            }
            long ledgerId;
            using (var cmd = new SqlCommand(@"
                INSERT dbo.Bar_Stock_Ledger
                  (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                   BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                VALUES(@loc,@item,GETDATE(),@type,@qty,@balance+@qty,'STK-ADJ',@reason,@operator);
                SELECT CONVERT(bigint,SCOPE_IDENTITY());", conn, tx))
            {
                cmd.Parameters.AddWithValue("@loc", locationId);
                cmd.Parameters.AddWithValue("@item", itemId);
                cmd.Parameters.AddWithValue("@type", movementType);
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@balance", ledgerBalance);
                cmd.Parameters.AddWithValue("@reason", reason);
                cmd.Parameters.AddWithValue("@operator", operatorNic);
                ledgerId = Convert.ToInt64(cmd.ExecuteScalar());
            }
            foreach (var allocation in allocations)
            {
                using (var cmd = new SqlCommand(@"
                    INSERT dbo.Bar_Stock_Adjustment_Batch_Allocations(LedgerID,BatchID,Quantity)
                    VALUES(@ledger,@batch,@qty)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@ledger", ledgerId);
                    cmd.Parameters.AddWithValue("@batch", allocation.Key);
                    cmd.Parameters.AddWithValue("@qty", allocation.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
