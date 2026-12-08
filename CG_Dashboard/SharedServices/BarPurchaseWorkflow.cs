using System;
using System.Data;
using System.Data.SqlClient;

namespace CG_Dashboard
{
    // The same workflow runs against one selected bar database per request.
    public static class BarPurchaseWorkflow
    {
        private static bool CanAuthorize(SqlConnection conn, SqlTransaction tx, string bar, string actorNic, string submitterNic)
        {
            if (string.Equals((actorNic ?? "").Trim(), (submitterNic ?? "").Trim(), StringComparison.OrdinalIgnoreCase)) return false;
            if (PermissionManager.IsSuperAdminNic(actorNic) && PermissionManager.IsAccountActive(actorNic))
                return true;
            var caps = StockAuthorizationService.GetSchemaCaps(conn, tx);
            string sql = @"
                SELECT COUNT(1)
                FROM " + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up m
                " + StockAuthorizationService.BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                JOIN " + BarDatabaseHelper.UserDbRef + @".dbo.UserPagePermissions up WITH (UPDLOCK,HOLDLOCK)
                  ON LTRIM(RTRIM(up.NIC_Number))=LTRIM(RTRIM(m.NIC_Number)) AND up.PageUrl=@page
                WHERE LTRIM(RTRIM(m.NIC_Number)) = LTRIM(RTRIM(@actor))
                  AND LTRIM(RTRIM(m.NIC_Number)) <> LTRIM(RTRIM(@submitter))
                  AND m.U_Status = 'Active'
                  AND p.NATIONAL_ID IS NOT NULL
                  AND " + StockAuthorizationService.BuildOfficerPredicate(caps, "p", "m") + @"
                  AND " + StockAuthorizationService.BuildAvailabilityPredicate("p") + @"
                  AND up.AllowAccess=1 AND up.AllowActions=1";
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@actor", (actorNic ?? "").Trim());
                cmd.Parameters.AddWithValue("@submitter", (submitterNic ?? "").Trim());
                cmd.Parameters.AddWithValue("@page", StockAuthorizationService.AuthorizationPage(bar));
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static string Submit(string bar, string submitterNic,
            int supplierId, int locationId, string invoice, DateTime invoiceDate,
            string paymentMethod, string remarks, DataTable items)
        {
            StockAuthorizationService.AuthorizationPage(bar);
            if (string.IsNullOrWhiteSpace(submitterNic))
                throw new InvalidOperationException("An active submitting user is required.");
            if (string.IsNullOrWhiteSpace(invoice) || items == null || items.Rows.Count == 0)
                throw new InvalidOperationException("Invoice and at least one item are required.");

            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        decimal total = 0;
                        foreach (DataRow item in items.Rows)
                        {
                            decimal qty = Convert.ToDecimal(item["ReceivedQty"]);
                            decimal cost = Convert.ToDecimal(item["UnitCost"]);
                            decimal selling = Convert.ToDecimal(item["SellingPrice"]);
                            if (qty <= 0 || cost < 0 || selling <= 0)
                                throw new InvalidOperationException("Each purchase line requires positive quantity and selling price.");
                            total += qty * cost;
                        }

                        int purchaseId;
                        using (var cmd = new SqlCommand(@"
                            INSERT dbo.Bar_Purchases
                              (InvoiceNumber,SupplierID,LocationID,PurchaseDate,TotalAmount,PaymentMethod,
                               ReceivedByNIC,OperatorLoginID,Remarks,CreatedDate,ApprovalStatus,SubmittedDate)
                            VALUES (@invoice,@supplier,@location,@date,@total,@payment,
                                    @submitter,@submitter,@remarks,GETDATE(),'Pending',GETDATE());
                            SELECT CONVERT(int,SCOPE_IDENTITY());", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@invoice", invoice);
                            cmd.Parameters.AddWithValue("@supplier", supplierId);
                            cmd.Parameters.AddWithValue("@location", locationId);
                            cmd.Parameters.AddWithValue("@date", invoiceDate.Date);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@payment", paymentMethod);
                            cmd.Parameters.AddWithValue("@submitter", submitterNic);
                            cmd.Parameters.AddWithValue("@remarks", (object)remarks ?? DBNull.Value);
                            purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        string reference = string.Format("BAR-{0}-{1:D8}",
                            bar == BarDatabaseHelper.SystemSeniorSailors ? "S" : "O", purchaseId);
                        using (var cmd = new SqlCommand("UPDATE dbo.Bar_Purchases SET PurchaseReference=@ref WHERE PurchaseID=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (DataRow item in items.Rows)
                        {
                            int itemId = Convert.ToInt32(item["ItemID"]);
                            decimal qty = Convert.ToDecimal(item["ReceivedQty"]);
                            decimal cost = Convert.ToDecimal(item["UnitCost"]);
                            decimal selling = Convert.ToDecimal(item["SellingPrice"]);
                            decimal stockUnits;
                            // Re-read the configured conversion. ViewState is not an inventory authority.
                            using (var cmd = new SqlCommand(@"
                                SELECT PurchaseUnit,SalesUnit,BottleVolumeML,TotVolumeML
                                FROM dbo.Bar_Items WHERE ItemID=@item AND IsActive=1", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@item", itemId);
                                using (var rd = cmd.ExecuteReader())
                                {
                                    if (!rd.Read()) throw new InvalidOperationException("An invoice item is inactive or missing.");
                                    string purchaseUnit = rd.GetString(0);
                                    if (item.Table.Columns.Contains("PurchaseUnit") && !string.IsNullOrWhiteSpace(Convert.ToString(item["PurchaseUnit"])))
                                        purchaseUnit = Convert.ToString(item["PurchaseUnit"]).Trim();
                                    string salesUnit = rd.GetString(1);
                                    decimal bottle = rd.GetDecimal(2);
                                    decimal tot = rd.GetDecimal(3);
                                    if (salesUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase) && tot <= 0)
                                        throw new InvalidOperationException("Invalid tot conversion for an invoice item.");
                                    stockUnits = qty * (salesUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase) &&
                                        purchaseUnit.Equals("Bottle", StringComparison.OrdinalIgnoreCase)
                                        ? Math.Floor(bottle / tot) : 1);
                                }
                            }
                            if (stockUnits <= 0) throw new InvalidOperationException("Invalid item unit conversion.");
                            using (var cmd = new SqlCommand(@"
                                INSERT dbo.Bar_Purchase_Items
                                  (PurchaseID,ItemID,ReceivedQuantity,UnitCostPrice,SubTotal,
                                   SellingPricePerSalesUnit,StockUnitsReceived)
                                VALUES (@purchase,@item,@qty,@cost,@subtotal,@selling,@stock)", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@purchase", purchaseId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                cmd.Parameters.AddWithValue("@qty", qty);
                                cmd.Parameters.AddWithValue("@cost", cost);
                                cmd.Parameters.AddWithValue("@subtotal", qty * cost);
                                cmd.Parameters.AddWithValue("@selling", selling);
                                cmd.Parameters.AddWithValue("@stock", stockUnits);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        using (var cmd = new SqlCommand(@"
                            INSERT dbo.Bar_Purchase_Approval_Audit(PurchaseID,EventType,ActorNIC,RevisionNumber)
                            VALUES(@id,'Submitted',@nic,1)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            cmd.Parameters.AddWithValue("@nic", submitterNic);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                        return reference;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static void EnsurePurchasePaymentSchema(SqlConnection conn)
        {
            const string ddl = @"
                IF COL_LENGTH('dbo.Bar_Purchases', 'PaymentMethod') IS NOT NULL
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM sys.columns
                        WHERE object_id = OBJECT_ID('dbo.Bar_Purchases')
                          AND name = 'PaymentMethod'
                          AND max_length > 0 AND max_length < 100
                    )
                    BEGIN
                        ALTER TABLE dbo.Bar_Purchases ALTER COLUMN PaymentMethod VARCHAR(100) NOT NULL;
                    END
                END;
                IF OBJECT_ID('dbo.Bar_Purchase_Payments', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Bar_Purchase_Payments (
                        PurchasePaymentID INT IDENTITY(1,1) PRIMARY KEY,
                        PurchaseID INT NOT NULL FOREIGN KEY REFERENCES dbo.Bar_Purchases(PurchaseID) ON DELETE CASCADE,
                        PaymentType VARCHAR(20) NOT NULL,
                        Amount DECIMAL(18,2) NOT NULL,
                        ChequeNo VARCHAR(100) NULL,
                        BankName NVARCHAR(150) NULL,
                        ChequeDate DATE NULL,
                        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                    );
                    CREATE NONCLUSTERED INDEX IX_Bar_Purchase_Payments_Purchase ON dbo.Bar_Purchase_Payments(PurchaseID);
                END;";
            using (var cmd = new SqlCommand(ddl, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public static string SubmitAndOncharge(string bar, string operatorNic,
            int supplierId, int locationId, string invoice, DateTime invoiceDate,
            string paymentMethod, string remarks, DataTable items)
        {
            return SubmitAndOncharge(bar, operatorNic, supplierId, locationId, invoice, invoiceDate,
                paymentMethod, remarks, items, null);
        }

        public static string SubmitAndOncharge(string bar, string operatorNic,
            int supplierId, int locationId, string invoice, DateTime invoiceDate,
            string paymentMethod, string remarks, DataTable items, DataTable paymentSplits)
        {
            StockAuthorizationService.AuthorizationPage(bar);
            if (string.IsNullOrWhiteSpace(operatorNic))
                throw new InvalidOperationException("An active operator account is required.");
            if (string.IsNullOrWhiteSpace(invoice) || items == null || items.Rows.Count == 0)
                throw new InvalidOperationException("Invoice and at least one item are required.");

            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            {
                conn.Open();
                EnsurePurchasePaymentSchema(conn);
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        decimal total = 0;
                        foreach (DataRow item in items.Rows)
                        {
                            decimal qty = Convert.ToDecimal(item["ReceivedQty"]);
                            decimal cost = Convert.ToDecimal(item["UnitCost"]);
                            decimal selling = Convert.ToDecimal(item["SellingPrice"]);
                            if (qty <= 0 || cost < 0 || selling <= 0)
                                throw new InvalidOperationException("Each purchase line requires positive quantity and selling price.");
                            total += qty * cost;
                        }

                        decimal cashOutAmount = 0m;
                        if (paymentSplits != null && paymentSplits.Rows.Count > 0)
                        {
                            decimal splitTotal = 0m;
                            foreach (DataRow pr in paymentSplits.Rows)
                            {
                                string pType = Convert.ToString(pr["PaymentType"]).Trim();
                                decimal pAmt = Convert.ToDecimal(pr["Amount"]);
                                if (pAmt <= 0)
                                    throw new InvalidOperationException("Each payment breakdown entry must be greater than zero.");
                                if (string.Equals(pType, "Cheque", StringComparison.OrdinalIgnoreCase))
                                {
                                    string cNo = Convert.ToString(pr["ChequeNo"]).Trim();
                                    string bName = Convert.ToString(pr["BankName"]).Trim();
                                    if (string.IsNullOrEmpty(cNo) || string.IsNullOrEmpty(bName) || pr["ChequeDate"] == DBNull.Value)
                                        throw new InvalidOperationException("Each cheque entry requires Cheque No, Bank, and Cheque Date.");
                                }
                                else if (string.Equals(pType, "Cash", StringComparison.OrdinalIgnoreCase))
                                {
                                    cashOutAmount += pAmt;
                                }
                                else if (!string.Equals(pType, "Credit", StringComparison.OrdinalIgnoreCase))
                                {
                                    throw new InvalidOperationException("Unsupported payment type: " + pType);
                                }
                                splitTotal += pAmt;
                            }
                            if (Math.Abs(splitTotal - total) > 0.01m)
                                throw new InvalidOperationException($"Payment total (Rs. {splitTotal:N2}) must match Invoice Total (Rs. {total:N2}).");
                        }
                        else if (string.Equals(paymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
                        {
                            cashOutAmount = total;
                        }

                        int purchaseId;
                        using (var cmd = new SqlCommand(@"
                            INSERT dbo.Bar_Purchases
                              (InvoiceNumber,SupplierID,LocationID,PurchaseDate,TotalAmount,PaymentMethod,
                               ReceivedByNIC,OperatorLoginID,Remarks,CreatedDate,ApprovalStatus,SubmittedDate,
                               DecisionDate,DecisionByNIC,DecisionReason,
                               DecisionOfficerName,DecisionOfficerOfficialNo)
                            VALUES (@invoice,@supplier,@location,@date,@total,@payment,
                                    @operator,@operator,@remarks,GETDATE(),'Approved',GETDATE(),
                                    GETDATE(),LTRIM(RTRIM(@operator)),'Direct Oncharge',
                                    (SELECT TOP 1 COALESCE(NULLIF(NAME_initial,''),FULL_NAME)
                                     FROM [SLCG_HRMS].dbo.SLCG_Person WHERE LTRIM(RTRIM(NATIONAL_ID))=LTRIM(RTRIM(@operator))),
                                    (SELECT TOP 1 COALESCE(NULLIF(OCGN_SLCG_number,''),OFFICIAL_NO_Navy)
                                     FROM [SLCG_HRMS].dbo.SLCG_Person WHERE LTRIM(RTRIM(NATIONAL_ID))=LTRIM(RTRIM(@operator))));
                            SELECT CONVERT(int,SCOPE_IDENTITY());", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@invoice", invoice);
                            cmd.Parameters.AddWithValue("@supplier", supplierId);
                            cmd.Parameters.AddWithValue("@location", locationId);
                            cmd.Parameters.AddWithValue("@date", invoiceDate.Date);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@payment", paymentMethod);
                            cmd.Parameters.AddWithValue("@operator", operatorNic.Trim());
                            cmd.Parameters.AddWithValue("@remarks", (object)remarks ?? DBNull.Value);
                            purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string reference = string.Format("BAR-{0}-{1:D8}",
                            bar == BarDatabaseHelper.SystemSeniorSailors ? "S" : "O", purchaseId);
                        using (var cmd = new SqlCommand("UPDATE dbo.Bar_Purchases SET PurchaseReference=@ref WHERE PurchaseID=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (DataRow item in items.Rows)
                        {
                            int itemId = Convert.ToInt32(item["ItemID"]);
                            decimal qty = Convert.ToDecimal(item["ReceivedQty"]);
                            decimal cost = Convert.ToDecimal(item["UnitCost"]);
                            decimal selling = Convert.ToDecimal(item["SellingPrice"]);
                            decimal stockUnits;
                            using (var cmd = new SqlCommand(@"
                                SELECT PurchaseUnit,SalesUnit,BottleVolumeML,TotVolumeML
                                FROM dbo.Bar_Items WHERE ItemID=@item AND IsActive=1", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@item", itemId);
                                using (var rd = cmd.ExecuteReader())
                                {
                                    if (!rd.Read()) throw new InvalidOperationException("An invoice item is inactive or missing.");
                                    string purchaseUnit = rd.GetString(0);
                                    if (item.Table.Columns.Contains("PurchaseUnit") && !string.IsNullOrWhiteSpace(Convert.ToString(item["PurchaseUnit"])))
                                        purchaseUnit = Convert.ToString(item["PurchaseUnit"]).Trim();
                                    string salesUnit = rd.GetString(1);
                                    decimal bottle = rd.GetDecimal(2);
                                    decimal tot = rd.GetDecimal(3);
                                    if (salesUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase) && tot <= 0)
                                        throw new InvalidOperationException("Invalid tot conversion for an invoice item.");
                                    stockUnits = qty * (salesUnit.Equals("Tot", StringComparison.OrdinalIgnoreCase) &&
                                        purchaseUnit.Equals("Bottle", StringComparison.OrdinalIgnoreCase)
                                        ? Math.Floor(bottle / tot) : 1);
                                }
                            }
                            if (stockUnits <= 0) throw new InvalidOperationException("Invalid item unit conversion.");

                            decimal batchBalance;
                            using (var cmd = new SqlCommand(@"
                                SELECT ISNULL(SUM(RemainingQuantity),0) FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                batchBalance = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                            decimal ledgerBalance;
                            using (var cmd = new SqlCommand(@"
                                SELECT ISNULL(SUM(QtyTotsOrUnits),0) FROM dbo.Bar_Stock_Ledger WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                ledgerBalance = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                            if (ledgerBalance < 0) throw new InvalidOperationException("Legacy negative stock must be reconciled before oncharge.");
                            if (ledgerBalance != batchBalance)
                                throw new InvalidOperationException("Stock ledger and FIFO batches do not match. Reconcile stock before oncharge.");

                            int purchaseItemId;
                            using (var cmd = new SqlCommand(@"
                                INSERT dbo.Bar_Purchase_Items
                                  (PurchaseID,ItemID,ReceivedQuantity,UnitCostPrice,SubTotal,
                                   SellingPricePerSalesUnit,StockUnitsReceived)
                                VALUES (@purchase,@item,@qty,@cost,@subtotal,@selling,@stock);
                                SELECT CONVERT(int,SCOPE_IDENTITY());", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@purchase", purchaseId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                cmd.Parameters.AddWithValue("@qty", qty);
                                cmd.Parameters.AddWithValue("@cost", cost);
                                cmd.Parameters.AddWithValue("@subtotal", qty * cost);
                                cmd.Parameters.AddWithValue("@selling", selling);
                                cmd.Parameters.AddWithValue("@stock", stockUnits);
                                purchaseItemId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            using (var cmd = new SqlCommand(@"
                                INSERT dbo.Bar_Stock_Batches
                                  (LocationID,ItemID,PurchaseItemID,ReceivedDate,ReceivedQuantity,
                                   RemainingQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit)
                                VALUES (@loc,@item,@line,GETDATE(),@stock,@stock,@cost,@selling);
                                DECLARE @batch BIGINT=CONVERT(BIGINT,SCOPE_IDENTITY());
                                INSERT dbo.Bar_Stock_Ledger
                                  (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                                   BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                                VALUES (@loc,@item,GETDATE(),'PURCHASE_RECEIPT',@stock,
                                        @previous+@stock,@ref,'Direct oncharge batch '+CONVERT(varchar(30),@batch),@actor);
                                INSERT dbo.Bar_Stock_Approval_Audit
                                  (PurchaseReference,PurchaseID,PurchaseItemID,ItemID,LocationID,
                                   ReceivedQuantity,StockUnitsReceived,CostPerPurchaseUnit,SellingPricePerSalesUnit,
                                   SubmittedByNIC,SubmittedDate,ApprovedByNIC,PreviousStockQuantity,
                                   UpdatedStockQuantity,BatchID,InvoiceNumber)
                                VALUES (@ref,@purchase,@line,@item,@loc,@received,@stock,@cost,@selling,
                                        @actor,GETDATE(),@actor,@previous,@previous+@stock,@batch,@invoice);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                cmd.Parameters.AddWithValue("@line", purchaseItemId);
                                cmd.Parameters.AddWithValue("@purchase", purchaseId);
                                cmd.Parameters.AddWithValue("@received", qty);
                                cmd.Parameters.AddWithValue("@stock", stockUnits);
                                cmd.Parameters.AddWithValue("@cost", cost);
                                cmd.Parameters.AddWithValue("@selling", selling);
                                cmd.Parameters.AddWithValue("@previous", ledgerBalance);
                                cmd.Parameters.AddWithValue("@ref", reference);
                                cmd.Parameters.AddWithValue("@actor", operatorNic.Trim());
                                cmd.Parameters.AddWithValue("@invoice", invoice);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (paymentSplits != null && paymentSplits.Rows.Count > 0)
                        {
                            foreach (DataRow pr in paymentSplits.Rows)
                            {
                                using (var pcmd = new SqlCommand(@"
                                    INSERT dbo.Bar_Purchase_Payments
                                      (PurchaseID,PaymentType,Amount,ChequeNo,BankName,ChequeDate)
                                    VALUES (@pid,@ptype,@amt,@cno,@bank,@cdate);", conn, tx))
                                {
                                    string pType = Convert.ToString(pr["PaymentType"]).Trim();
                                    pcmd.Parameters.AddWithValue("@pid", purchaseId);
                                    pcmd.Parameters.AddWithValue("@ptype", pType);
                                    pcmd.Parameters.AddWithValue("@amt", Convert.ToDecimal(pr["Amount"]));
                                    bool isCheque = string.Equals(pType, "Cheque", StringComparison.OrdinalIgnoreCase);
                                    pcmd.Parameters.AddWithValue("@cno", isCheque ? (object)Convert.ToString(pr["ChequeNo"]).Trim() : DBNull.Value);
                                    pcmd.Parameters.AddWithValue("@bank", isCheque ? (object)Convert.ToString(pr["BankName"]).Trim() : DBNull.Value);
                                    pcmd.Parameters.AddWithValue("@cdate", isCheque ? (object)Convert.ToDateTime(pr["ChequeDate"]).Date : DBNull.Value);
                                    pcmd.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            using (var pcmd = new SqlCommand(@"
                                INSERT dbo.Bar_Purchase_Payments
                                  (PurchaseID,PaymentType,Amount,ChequeNo,BankName,ChequeDate)
                                VALUES (@pid,@ptype,@amt,NULL,NULL,NULL);", conn, tx))
                            {
                                pcmd.Parameters.AddWithValue("@pid", purchaseId);
                                pcmd.Parameters.AddWithValue("@ptype", paymentMethod);
                                pcmd.Parameters.AddWithValue("@amt", total);
                                pcmd.ExecuteNonQuery();
                            }
                        }

                        if (cashOutAmount > 0)
                        {
                            using (var cmd = new SqlCommand(@"
                                DECLARE @previous DECIMAL(18,2)=0;
                                SELECT TOP 1 @previous=Balance FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc ORDER BY CashTransID DESC;
                                INSERT dbo.Bar_Cash_Transactions
                                  (LocationID,TransactionDate,TransType,CashIn,CashOut,Balance,
                                   ReferenceNo,Description,OperatorLoginID)
                                VALUES (@loc,GETDATE(),'CASH_PURCHASE',0,@cashOut,@previous-@cashOut,
                                        @invoice,'Direct oncharge '+@ref,@actor);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@cashOut", cashOutAmount);
                                cmd.Parameters.AddWithValue("@invoice", invoice);
                                cmd.Parameters.AddWithValue("@ref", reference);
                                cmd.Parameters.AddWithValue("@actor", operatorNic.Trim());
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (var cmd = new SqlCommand(@"
                            INSERT dbo.Bar_Purchase_Approval_Audit(PurchaseID,EventType,ActorNIC,RevisionNumber,Reason,Details)
                            VALUES(@id,'Approved',@nic,1,'Direct Oncharge',@ref)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            cmd.Parameters.AddWithValue("@nic", operatorNic.Trim());
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return reference;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static DataSet GetForOfficer(string bar, string reference, string officerNic)
        {
            StockAuthorizationService.AuthorizationPage(bar);
            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            {
                conn.Open();
                var caps = StockAuthorizationService.GetSchemaCaps(conn);
                var ds = new DataSet();
                string sql = @"
                    SELECT p.PurchaseID,p.PurchaseReference,p.ApprovalStatus,p.ApproverNIC,
                           p.ReceivedByNIC,p.SubmittedDate,p.InvoiceNumber,p.PurchaseDate,
                           p.TotalAmount,p.PaymentMethod,p.Remarks,s.SupplierName,
                           p.DecisionByNIC,p.DecisionOfficerName,p.DecisionOfficerOfficialNo,
                           p.DecisionDate,p.DecisionReason,
                           CASE WHEN @bar='SeniorSailors' THEN 'Senior Sailors' ELSE 'Officers' END BarType
                    FROM dbo.Bar_Purchases p JOIN dbo.Bar_Suppliers s ON s.SupplierID=p.SupplierID
                    WHERE p.PurchaseReference=@ref AND (LTRIM(RTRIM(p.ReceivedByNIC))=LTRIM(RTRIM(@nic)) OR @super=1 OR EXISTS (
                        SELECT 1 FROM " + BarDatabaseHelper.UserDbRef + @".dbo.UserPagePermissions up
                        JOIN " + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(up.NIC_Number))
                        " + StockAuthorizationService.BuildMemberToPersonOuterApply(caps, "m", "hp") + @"
                        WHERE LTRIM(RTRIM(up.NIC_Number))=LTRIM(RTRIM(@nic)) AND up.PageUrl=@page AND up.AllowAccess=1
                          AND m.U_Status='Active'
                          AND hp.NATIONAL_ID IS NOT NULL
                          AND " + StockAuthorizationService.BuildOfficerPredicate(caps, "hp", "m") + @"
                          AND " + StockAuthorizationService.BuildAvailabilityPredicate("hp") + @"))";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ref", reference);
                    cmd.Parameters.AddWithValue("@nic", (officerNic ?? "").Trim());
                    cmd.Parameters.AddWithValue("@bar", bar);
                    cmd.Parameters.AddWithValue("@page", StockAuthorizationService.AuthorizationPage(bar));
                    cmd.Parameters.AddWithValue("@super", PermissionManager.IsSuperAdminNic(officerNic) &&
                        PermissionManager.IsAccountActive(officerNic));
                    new SqlDataAdapter(cmd).Fill(ds, "Purchase");
                }
                if (ds.Tables["Purchase"].Rows.Count == 0) return ds;
                int id = Convert.ToInt32(ds.Tables["Purchase"].Rows[0]["PurchaseID"]);
                using (var cmd = new SqlCommand(@"
                    SELECT i.ItemCode,i.ItemName,pi.ReceivedQuantity,pi.UnitCostPrice,
                           pi.SellingPricePerSalesUnit,pi.StockUnitsReceived,pi.SubTotal,
                           i.SalesUnit,i.PurchaseUnit
                    FROM dbo.Bar_Purchase_Items pi JOIN dbo.Bar_Items i ON i.ItemID=pi.ItemID
                    WHERE pi.PurchaseID=@id ORDER BY pi.PurchaseItemID", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    new SqlDataAdapter(cmd).Fill(ds, "Items");
                }
                return ds;
            }
        }

        public static void Decide(string bar, string reference, string actorNic, bool approve, string reason)
        {
            StockAuthorizationService.AuthorizationPage(bar);
            if (!approve && string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("A rejection reason is required.");
            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int id, locationId;
                        string submitter, payment, invoice;
                        decimal total;
                        using (var cmd = new SqlCommand(@"
                            SELECT PurchaseID,LocationID,ReceivedByNIC,PaymentMethod,
                                   InvoiceNumber,TotalAmount
                            FROM dbo.Bar_Purchases WITH (UPDLOCK,HOLDLOCK)
                            WHERE PurchaseReference=@ref AND ApprovalStatus='Pending'", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ref", reference);
                            using (var rd = cmd.ExecuteReader())
                            {
                                if (!rd.Read()) throw new InvalidOperationException("Purchase is not pending approval.");
                                id = rd.GetInt32(0);
                                locationId = rd.GetInt32(1);
                                submitter = rd.GetString(2);
                                payment = rd.GetString(3);
                                invoice = rd.GetString(4);
                                total = rd.GetDecimal(5);
                            }
                        }
                        if (string.Equals(actorNic, submitter, StringComparison.OrdinalIgnoreCase) ||
                            !CanAuthorize(conn, tx, bar, actorNic, submitter))
                            throw new UnauthorizedAccessException("Allow Access and Allow Actions for this bar's Stock Authorization page are required.");

                        if (approve)
                        {
                            var lines = new DataTable();
                            using (var cmd = new SqlCommand(@"
                                SELECT PurchaseItemID,ItemID,ReceivedQuantity,StockUnitsReceived,UnitCostPrice,
                                       SellingPricePerSalesUnit
                                FROM dbo.Bar_Purchase_Items WHERE PurchaseID=@id ORDER BY PurchaseItemID", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                new SqlDataAdapter(cmd).Fill(lines);
                            }
                            if (lines.Rows.Count == 0) throw new InvalidOperationException("Purchase has no lines.");
                            foreach (DataRow line in lines.Rows)
                            {
                                int itemId = Convert.ToInt32(line["ItemID"]);
                                decimal stock = Convert.ToDecimal(line["StockUnitsReceived"]);
                                decimal selling = Convert.ToDecimal(line["SellingPricePerSalesUnit"]);
                                if (stock <= 0 || selling <= 0) throw new InvalidOperationException("Invalid purchase line stock or price.");
                                decimal batchBalance;
                                using (var cmd = new SqlCommand(@"
                                    SELECT ISNULL(SUM(RemainingQuantity),0) FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                                    WHERE LocationID=@loc AND ItemID=@item", conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@loc", locationId);
                                    cmd.Parameters.AddWithValue("@item", itemId);
                                    batchBalance = Convert.ToDecimal(cmd.ExecuteScalar());
                                }
                                decimal balance;
                                using (var cmd = new SqlCommand(@"
                                    SELECT ISNULL(SUM(QtyTotsOrUnits),0) FROM dbo.Bar_Stock_Ledger WITH (UPDLOCK,HOLDLOCK)
                                    WHERE LocationID=@loc AND ItemID=@item", conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@loc", locationId);
                                    cmd.Parameters.AddWithValue("@item", itemId);
                                    balance = Convert.ToDecimal(cmd.ExecuteScalar());
                                }
                                if (balance < 0) throw new InvalidOperationException("Legacy negative stock must be reconciled before approval.");
                                if (balance != batchBalance)
                                    throw new InvalidOperationException("Stock ledger and FIFO batches do not match. Reconcile stock before approval.");
                                using (var cmd = new SqlCommand(@"
                                    INSERT dbo.Bar_Stock_Batches
                                      (LocationID,ItemID,PurchaseItemID,ReceivedDate,ReceivedQuantity,
                                       RemainingQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit)
                                    VALUES (@loc,@item,@line,GETDATE(),@stock,@stock,@cost,@selling);
                                    DECLARE @batch BIGINT=CONVERT(BIGINT,SCOPE_IDENTITY());
                                    INSERT dbo.Bar_Stock_Ledger
                                      (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                                       BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                                    VALUES (@loc,@item,GETDATE(),'PURCHASE_RECEIPT',@stock,
                                            @previous+@stock,@ref,'Approved purchase batch '+CONVERT(varchar(30),@batch),@actor);
                                    INSERT dbo.Bar_Stock_Approval_Audit
                                      (PurchaseReference,PurchaseID,PurchaseItemID,ItemID,LocationID,
                                       ReceivedQuantity,StockUnitsReceived,CostPerPurchaseUnit,SellingPricePerSalesUnit,
                                       SubmittedByNIC,SubmittedDate,ApprovedByNIC,PreviousStockQuantity,
                                       UpdatedStockQuantity,BatchID,InvoiceNumber)
                                    SELECT @ref,p.PurchaseID,@line,@item,@loc,@received,@stock,@cost,@selling,
                                           p.ReceivedByNIC,p.SubmittedDate,@actor,@previous,
                                           @previous+@stock,@batch,p.InvoiceNumber
                                    FROM dbo.Bar_Purchases p WHERE p.PurchaseID=@purchase;", conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@loc", locationId);
                                    cmd.Parameters.AddWithValue("@item", itemId);
                                    cmd.Parameters.AddWithValue("@line", Convert.ToInt32(line["PurchaseItemID"]));
                                    cmd.Parameters.AddWithValue("@purchase", id);
                                    cmd.Parameters.AddWithValue("@received", Convert.ToDecimal(line["ReceivedQuantity"]));
                                    cmd.Parameters.AddWithValue("@stock", stock);
                                    cmd.Parameters.AddWithValue("@cost", Convert.ToDecimal(line["UnitCostPrice"]));
                                    cmd.Parameters.AddWithValue("@selling", selling);
                                    cmd.Parameters.AddWithValue("@previous", balance);
                                    cmd.Parameters.AddWithValue("@ref", reference);
                                    cmd.Parameters.AddWithValue("@actor", actorNic);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            decimal cashOutAmount = 0m;
                            bool hasSplitRows = false;
                            using (var cmd = new SqlCommand(@"
                                IF OBJECT_ID('dbo.Bar_Purchase_Payments', 'U') IS NOT NULL
                                    SELECT COUNT(1), ISNULL(SUM(CASE WHEN PaymentType='Cash' THEN Amount ELSE 0 END),0)
                                    FROM dbo.Bar_Purchase_Payments WHERE PurchaseID=@id;
                                ELSE
                                    SELECT 0, 0;", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                using (var rdr = cmd.ExecuteReader())
                                {
                                    if (rdr.Read())
                                    {
                                        hasSplitRows = Convert.ToInt32(rdr[0]) > 0;
                                        cashOutAmount = Convert.ToDecimal(rdr[1]);
                                    }
                                }
                            }
                            if (!hasSplitRows && payment.Equals("Cash", StringComparison.OrdinalIgnoreCase))
                            {
                                cashOutAmount = total;
                            }
                            if (cashOutAmount > 0)
                            {
                                using (var cmd = new SqlCommand(@"
                                    DECLARE @previous DECIMAL(18,2)=0;
                                    SELECT TOP 1 @previous=Balance FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK,HOLDLOCK)
                                    WHERE LocationID=@loc ORDER BY CashTransID DESC;
                                    INSERT dbo.Bar_Cash_Transactions
                                      (LocationID,TransactionDate,TransType,CashIn,CashOut,Balance,
                                       ReferenceNo,Description,OperatorLoginID)
                                    VALUES (@loc,GETDATE(),'CASH_PURCHASE',0,@cashOut,@previous-@cashOut,
                                            @invoice,'Approved purchase '+@ref,@actor);", conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@loc", locationId);
                                    cmd.Parameters.AddWithValue("@cashOut", cashOutAmount);
                                    cmd.Parameters.AddWithValue("@invoice", invoice);
                                    cmd.Parameters.AddWithValue("@ref", reference);
                                    cmd.Parameters.AddWithValue("@actor", actorNic);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.Bar_Purchases
                            SET ApprovalStatus=@status,DecisionDate=GETDATE(),DecisionReason=@reason,
                                DecisionByNIC=LTRIM(RTRIM(@actor)),
                                DecisionOfficerName=(SELECT TOP 1 COALESCE(NULLIF(NAME_initial,''),FULL_NAME)
                                                     FROM [SLCG_HRMS].dbo.SLCG_Person WHERE LTRIM(RTRIM(NATIONAL_ID))=LTRIM(RTRIM(@actor))),
                                DecisionOfficerOfficialNo=(SELECT TOP 1 COALESCE(NULLIF(OCGN_SLCG_number,''),OFFICIAL_NO_Navy)
                                                           FROM [SLCG_HRMS].dbo.SLCG_Person WHERE LTRIM(RTRIM(NATIONAL_ID))=LTRIM(RTRIM(@actor)))
                            WHERE PurchaseID=@id AND ApprovalStatus='Pending';
                            IF @@ROWCOUNT <> 1 THROW 50001,'Purchase already decided',1;
                            INSERT dbo.Bar_Purchase_Approval_Audit
                              (PurchaseID,EventType,ActorNIC,RevisionNumber,Reason,Details)
                            VALUES (@id,@status,@actor,1,@reason,@ref);", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@status", approve ? "Approved" : "Rejected");
                            cmd.Parameters.AddWithValue("@reason", (object)reason ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@actor", actorNic);
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.ExecuteNonQuery();
                        }
                        // Complete any historic request from the retired Inbox workflow if INBOX exists.
                        using (var cmd = new SqlCommand(@"
                            IF OBJECT_ID('" + BarDatabaseHelper.UserDbRef + @".dbo.INBOX', 'U') IS NOT NULL
                                UPDATE " + BarDatabaseHelper.UserDbRef + @".dbo.INBOX SET MSG_Status='Completed'
                                WHERE MSG_RefID=@ref AND MSG_Type='BAR_PURCHASE_APPROVAL'
                                  AND MSG_Status='Pending';", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static string VoidOncharge(string bar, int purchaseId, int expectedLocationId, string operatorNic, string reason)
        {
            StockAuthorizationService.AuthorizationPage(bar);
            if (string.IsNullOrWhiteSpace(operatorNic))
                throw new InvalidOperationException("An active operator account is required.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("A void reason is required.");

            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            {
                conn.Open();
                EnsurePurchasePaymentSchema(conn);
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int locationId;
                        string status, invoice, reference, paymentMethod;
                        decimal total;
                        using (var cmd = new SqlCommand(@"
                            SELECT LocationID, ISNULL(ApprovalStatus, 'Approved') AS ApprovalStatus,
                                   InvoiceNumber, ISNULL(PurchaseReference, '') AS PurchaseReference,
                                   PaymentMethod, TotalAmount
                            FROM dbo.Bar_Purchases WITH (UPDLOCK,HOLDLOCK)
                            WHERE PurchaseID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            using (var rd = cmd.ExecuteReader())
                            {
                                if (!rd.Read())
                                    throw new InvalidOperationException("Oncharge record could not be found.");
                                locationId = Convert.ToInt32(rd["LocationID"]);
                                status = Convert.ToString(rd["ApprovalStatus"]).Trim();
                                invoice = Convert.ToString(rd["InvoiceNumber"]);
                                reference = Convert.ToString(rd["PurchaseReference"]);
                                paymentMethod = Convert.ToString(rd["PaymentMethod"]);
                                total = Convert.ToDecimal(rd["TotalAmount"]);
                            }
                        }

                        if (locationId != expectedLocationId)
                            throw new UnauthorizedAccessException("This oncharge record belongs to another station.");
                        if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("This oncharge transaction has already been voided.");
                        if (!string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException($"Only Approved/Oncharged records can be voided (current status: {status}).");

                        if (string.IsNullOrEmpty(reference))
                            reference = "#" + purchaseId;

                        var lines = new DataTable();
                        using (var cmd = new SqlCommand(@"
                            SELECT
                                pi.PurchaseItemID,
                                pi.ItemID,
                                i.ItemName,
                                ISNULL(pi.StockUnitsReceived, 0) AS StockUnitsReceived,
                                b.BatchID,
                                b.ReceivedQuantity AS BatchReceivedQty,
                                b.RemainingQuantity AS BatchRemainingQty
                            FROM dbo.Bar_Purchase_Items pi
                            INNER JOIN dbo.Bar_Items i ON i.ItemID = pi.ItemID
                            LEFT JOIN dbo.Bar_Stock_Batches b WITH (UPDLOCK,HOLDLOCK) ON b.PurchaseItemID = pi.PurchaseItemID
                            WHERE pi.PurchaseID = @id
                            ORDER BY pi.PurchaseItemID", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            new SqlDataAdapter(cmd).Fill(lines);
                        }

                        if (lines.Rows.Count == 0)
                            throw new InvalidOperationException("Oncharge has no item lines to reverse.");

                        foreach (DataRow line in lines.Rows)
                        {
                            string itemName = Convert.ToString(line["ItemName"]);
                            if (line["BatchID"] == DBNull.Value)
                                throw new InvalidOperationException($"Inventory batch record is missing for '{itemName}'; cannot void safely.");

                            decimal receivedQty = Convert.ToDecimal(line["BatchReceivedQty"]);
                            decimal remainingQty = Convert.ToDecimal(line["BatchRemainingQty"]);
                            long batchId = Convert.ToInt64(line["BatchID"]);

                            if (remainingQty < receivedQty)
                            {
                                decimal usedQty = receivedQty - remainingQty;
                                throw new InvalidOperationException(
                                    $"Cannot void: '{itemName}' from this invoice already has {usedQty:0.##} unit(s) sold or adjusted from Lot #{batchId}.");
                            }
                        }

                        foreach (DataRow line in lines.Rows)
                        {
                            int itemId = Convert.ToInt32(line["ItemID"]);
                            long batchId = Convert.ToInt64(line["BatchID"]);
                            decimal receivedQty = Convert.ToDecimal(line["BatchReceivedQty"]);

                            decimal batchBalance;
                            using (var cmd = new SqlCommand(@"
                                SELECT ISNULL(SUM(RemainingQuantity),0) FROM dbo.Bar_Stock_Batches WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                batchBalance = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                            decimal ledgerBalance;
                            using (var cmd = new SqlCommand(@"
                                SELECT ISNULL(SUM(QtyTotsOrUnits),0) FROM dbo.Bar_Stock_Ledger WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc AND ItemID=@item", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                ledgerBalance = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                            if (ledgerBalance != batchBalance || ledgerBalance < receivedQty)
                                throw new InvalidOperationException("Stock ledger and FIFO batches do not match. Reconcile stock before voiding.");

                            using (var cmd = new SqlCommand(@"
                                UPDATE dbo.Bar_Stock_Batches
                                SET RemainingQuantity = 0
                                WHERE BatchID = @batch AND RemainingQuantity = ReceivedQuantity AND ReceivedQuantity = @qty;
                                IF @@ROWCOUNT <> 1 THROW 50007, 'Oncharge batch changed during void', 1;
                                INSERT dbo.Bar_Stock_Ledger
                                  (LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,
                                   BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                                VALUES (@loc,@item,GETDATE(),'PURCHASE_VOID',-@qty,@prev-@qty,@ref,
                                        'Void oncharge batch '+CONVERT(varchar(30),@batch)+': '+@reason,@actor);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@batch", batchId);
                                cmd.Parameters.AddWithValue("@qty", receivedQty);
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@item", itemId);
                                cmd.Parameters.AddWithValue("@prev", ledgerBalance);
                                cmd.Parameters.AddWithValue("@ref", reference);
                                cmd.Parameters.AddWithValue("@reason", reason.Trim());
                                cmd.Parameters.AddWithValue("@actor", operatorNic.Trim());
                                cmd.ExecuteNonQuery();
                            }
                        }

                        decimal cashOutAmount = 0m;
                        bool hasSplitRows = false;
                        using (var cmd = new SqlCommand(@"
                            SELECT COUNT(1), ISNULL(SUM(CASE WHEN PaymentType='Cash' THEN Amount ELSE 0 END),0)
                            FROM dbo.Bar_Purchase_Payments WHERE PurchaseID=@id;", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            using (var rdr = cmd.ExecuteReader())
                            {
                                if (rdr.Read())
                                {
                                    hasSplitRows = Convert.ToInt32(rdr[0]) > 0;
                                    cashOutAmount = Convert.ToDecimal(rdr[1]);
                                }
                            }
                        }
                        if (!hasSplitRows && string.Equals(paymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
                        {
                            cashOutAmount = total;
                        }
                        if (cashOutAmount > 0)
                        {
                            using (var cmd = new SqlCommand(@"
                                DECLARE @previous DECIMAL(18,2)=0;
                                SELECT TOP 1 @previous=Balance FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc ORDER BY CashTransID DESC;
                                INSERT dbo.Bar_Cash_Transactions
                                  (LocationID,TransactionDate,TransType,CashIn,CashOut,Balance,
                                   ReferenceNo,Description,OperatorLoginID)
                                VALUES (@loc,GETDATE(),'CASH_PURCHASE_VOID',@cashAmt,0,@previous+@cashAmt,
                                        @invoice,'Void oncharge '+@ref,@actor);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@cashAmt", cashOutAmount);
                                cmd.Parameters.AddWithValue("@invoice", invoice);
                                cmd.Parameters.AddWithValue("@ref", reference);
                                cmd.Parameters.AddWithValue("@actor", operatorNic.Trim());
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (var cmd = new SqlCommand(@"
                            UPDATE dbo.Bar_Purchases
                            SET ApprovalStatus='Voided',
                                DecisionDate=GETDATE(),
                                DecisionReason=@reason,
                                DecisionByNIC=LTRIM(RTRIM(@actor))
                            WHERE PurchaseID=@id AND ApprovalStatus='Approved';
                            IF @@ROWCOUNT <> 1 THROW 50008, 'Oncharge already voided or modified', 1;
                            INSERT dbo.Bar_Purchase_Approval_Audit
                              (PurchaseID,EventType,ActorNIC,RevisionNumber,Reason,Details)
                            VALUES (@id,'Voided',@actor,1,@reason,@ref);", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", purchaseId);
                            cmd.Parameters.AddWithValue("@reason", reason.Trim());
                            cmd.Parameters.AddWithValue("@actor", operatorNic.Trim());
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return reference;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }
    }
}
