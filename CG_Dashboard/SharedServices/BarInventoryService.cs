using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace CG_Dashboard
{
    public static class BarInventoryService
    {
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

            decimal remaining = quantity, total = 0;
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
                long detailId;
                using (var cmd = new SqlCommand(@"
                    INSERT dbo.Bar_Sale_Details(SaleID,ItemID,ServingUnit,Quantity,UnitPrice,SubTotal)
                    VALUES(@sale,@item,@unit,@qty,@price,@subtotal);
                    SELECT CONVERT(bigint,SCOPE_IDENTITY());", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@sale", saleId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@unit", servingUnit);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@subtotal", quantity * price);
                    detailId = Convert.ToInt64(cmd.ExecuteScalar());
                }
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Bar_Stock_Batches SET RemainingQuantity=RemainingQuantity-@qty
                    WHERE BatchID=@batch AND RemainingQuantity>=@qty;
                    IF @@ROWCOUNT<>1 THROW 50002,'Selected stock lot changed during sale',1;
                    INSERT dbo.Bar_Sale_Batch_Allocations(SaleDetailID,BatchID,Quantity,UnitPrice)
                    VALUES(@detail,@batch,@qty,@price);
                    INSERT dbo.Bar_Stock_Ledger
                      (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                       BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                    VALUES(@loc,@item,@date,'POS_SALE',-@qty,@balance-@qty,@receipt,
                           'Selected lot '+CONVERT(varchar(30),@batch),@operator);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@batch", batchId);
                    cmd.Parameters.AddWithValue("@detail", detailId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@date", saleDate);
                    cmd.Parameters.AddWithValue("@balance", ledgerBalance);
                    cmd.Parameters.AddWithValue("@receipt", receiptNo);
                    cmd.Parameters.AddWithValue("@operator", operatorNic);
                    cmd.ExecuteNonQuery();
                }
                return quantity * price;
            }

            foreach (DataRow batch in batches.Rows)
            {
                if (remaining <= 0) break;
                long batchId = Convert.ToInt64(batch["BatchID"]);
                decimal take = Math.Min(remaining, Convert.ToDecimal(batch["RemainingQuantity"]));
                decimal price = Convert.ToDecimal(batch["SellingPricePerSalesUnit"]);
                long detailId;
                using (var cmd = new SqlCommand(@"
                    INSERT dbo.Bar_Sale_Details(SaleID,ItemID,ServingUnit,Quantity,UnitPrice,SubTotal)
                    VALUES(@sale,@item,@unit,@qty,@price,@subtotal);
                    SELECT CONVERT(bigint,SCOPE_IDENTITY());", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@sale", saleId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@unit", servingUnit);
                    cmd.Parameters.AddWithValue("@qty", take);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@subtotal", take * price);
                    detailId = Convert.ToInt64(cmd.ExecuteScalar());
                }
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.Bar_Stock_Batches SET RemainingQuantity=RemainingQuantity-@qty
                    WHERE BatchID=@batch AND RemainingQuantity>=@qty;
                    IF @@ROWCOUNT<>1 THROW 50002,'FIFO batch changed during sale',1;
                    INSERT dbo.Bar_Sale_Batch_Allocations(SaleDetailID,BatchID,Quantity,UnitPrice)
                    VALUES(@detail,@batch,@qty,@price);
                    INSERT dbo.Bar_Stock_Ledger
                      (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                       BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                    VALUES(@loc,@item,@date,'POS_SALE',-@qty,@balance-@qty,@receipt,
                           'FIFO batch '+CONVERT(varchar(30),@batch),@operator);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@batch", batchId);
                    cmd.Parameters.AddWithValue("@detail", detailId);
                    cmd.Parameters.AddWithValue("@qty", take);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@loc", locationId);
                    cmd.Parameters.AddWithValue("@item", itemId);
                    cmd.Parameters.AddWithValue("@date", saleDate);
                    cmd.Parameters.AddWithValue("@balance", ledgerBalance);
                    cmd.Parameters.AddWithValue("@receipt", receiptNo);
                    cmd.Parameters.AddWithValue("@operator", operatorNic);
                    cmd.ExecuteNonQuery();
                }
                ledgerBalance -= take;
                remaining -= take;
                total += take * price;
            }
            return total;
        }

        public static void ReverseSale(SqlConnection conn, SqlTransaction tx, long saleId,
            int expectedLocationId, string operatorNic, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("A cancellation reason is required.");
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
