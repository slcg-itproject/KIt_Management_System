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
                FROM [CG_Dashboard].dbo.Member_Sign_Up m
                " + StockAuthorizationService.BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                JOIN [CG_Dashboard].dbo.UserPagePermissions up WITH (UPDLOCK,HOLDLOCK)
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

        public static string SubmitAndOncharge(string bar, string operatorNic,
            int supplierId, int locationId, string invoice, DateTime invoiceDate,
            string paymentMethod, string remarks, DataTable items)
        {
            StockAuthorizationService.AuthorizationPage(bar);
            if (string.IsNullOrWhiteSpace(operatorNic))
                throw new InvalidOperationException("An active operator account is required.");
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

                        if (paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase))
                        {
                            using (var cmd = new SqlCommand(@"
                                DECLARE @previous DECIMAL(18,2)=0;
                                SELECT TOP 1 @previous=Balance FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK,HOLDLOCK)
                                WHERE LocationID=@loc ORDER BY CashTransID DESC;
                                INSERT dbo.Bar_Cash_Transactions
                                  (LocationID,TransactionDate,TransType,CashIn,CashOut,Balance,
                                   ReferenceNo,Description,OperatorLoginID)
                                VALUES (@loc,GETDATE(),'CASH_PURCHASE',0,@total,@previous-@total,
                                        @invoice,'Direct oncharge '+@ref,@actor);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@loc", locationId);
                                cmd.Parameters.AddWithValue("@total", total);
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
                        SELECT 1 FROM [CG_Dashboard].dbo.UserPagePermissions up
                        JOIN [CG_Dashboard].dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(up.NIC_Number))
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
                            if (payment.Equals("Cash", StringComparison.OrdinalIgnoreCase))
                            {
                                using (var cmd = new SqlCommand(@"
                                    DECLARE @previous DECIMAL(18,2)=0;
                                    SELECT TOP 1 @previous=Balance FROM dbo.Bar_Cash_Transactions WITH (UPDLOCK,HOLDLOCK)
                                    WHERE LocationID=@loc ORDER BY CashTransID DESC;
                                    INSERT dbo.Bar_Cash_Transactions
                                      (LocationID,TransactionDate,TransType,CashIn,CashOut,Balance,
                                       ReferenceNo,Description,OperatorLoginID)
                                    VALUES (@loc,GETDATE(),'CASH_PURCHASE',0,@total,@previous-@total,
                                            @invoice,'Approved purchase '+@ref,@actor);", conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@loc", locationId);
                                    cmd.Parameters.AddWithValue("@total", total);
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
                        // Complete any historic request from the retired Inbox workflow.
                        // New stock submissions never create Inbox rows.
                        using (var cmd = new SqlCommand(@"
                            UPDATE [CG_Dashboard].dbo.INBOX SET MSG_Status='Completed'
                            WHERE MSG_RefID=@ref AND MSG_Type='BAR_PURCHASE_APPROVAL'
                              AND MSG_Status='Pending'", conn, tx))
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
    }
}
