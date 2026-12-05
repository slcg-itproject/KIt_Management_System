using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using CG_Dashboard;

internal static class BarIntegrationHarness
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
    private static SqlConnection Open(string bar)
    {
        var connection = BarDatabaseHelper.GetBarConnection(bar);
        connection.Open();
        return connection;
    }
    private static object Scalar(SqlConnection connection, string sql, params SqlParameter[] parameters)
    {
        using (var command = new SqlCommand(sql, connection))
        {
            command.Parameters.AddRange(parameters);
            return command.ExecuteScalar();
        }
    }
    private static SqlParameter P(string name, object value) { return new SqlParameter(name, value); }
    private static DataTable Line(int itemId, decimal qty, decimal cost, decimal price)
    {
        var table = new DataTable();
        table.Columns.Add("ItemID", typeof(int));
        table.Columns.Add("ReceivedQty", typeof(decimal));
        table.Columns.Add("UnitCost", typeof(decimal));
        table.Columns.Add("SellingPrice", typeof(decimal));
        table.Rows.Add(itemId, qty, cost, price);
        return table;
    }
    private static void Fails(Action action, string label)
    {
        try { action(); throw new Exception(label + " unexpectedly succeeded"); }
        catch (UnauthorizedAccessException) { }
        catch (InvalidOperationException) { }
    }
    private static void TestPermissions()
    {
        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
        {
            conn.Open();
            using (var cmd = new SqlCommand(@"
                IF NOT EXISTS(SELECT 1 FROM dbo.Member_Sign_Up WHERE NIC_Number='TEST-NO')
                    INSERT dbo.Member_Sign_Up VALUES('TEST-NO','No access user','Active',0,'User');
                INSERT dbo.UserPagePermissions
                SELECT 'TEST-OTHER','/Bar_Item_Management.aspx?bar=Officers',1,0
                WHERE NOT EXISTS(SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number='TEST-OTHER' AND PageUrl='/Bar_Item_Management.aspx?bar=Officers');
                INSERT dbo.UserPagePermissions
                SELECT 'TEST-APP','/Bar_Item_Management.aspx?bar=Officers',1,1
                WHERE NOT EXISTS(SELECT 1 FROM dbo.UserPagePermissions WHERE NIC_Number='TEST-APP' AND PageUrl='/Bar_Item_Management.aspx?bar=Officers');", conn))
                cmd.ExecuteNonQuery();
        }
        TestPermission("TEST-NO", false, false);
        TestPermission("TEST-OTHER", true, false);
        TestPermission("TEST-APP", true, true);
        Console.WriteLine("Permissions: no access, access only, access plus actions passed");
    }
    private static void TestPermission(string nic, bool expectedAccess, bool expectedActions)
    {
        SetTestUser(nic, "User");
        bool access = PermissionManager.CanAccessUrlForCurrentUser("Bar_Item_Management.aspx?bar=Officers");
        bool actions = PermissionManager.CanPerformActionsForCurrentUser("Bar_Item_Management.aspx?bar=Officers");
        Check(access == expectedAccess && actions == expectedActions,
            nic + " permission result incorrect");
    }
    private static void SetTestUser(string nic, string role)
    {
        var request = new HttpRequest("", "http://localhost/Bar_Item_Management.aspx", "bar=Officers");
        var response = new HttpResponse(new StringWriter());
        var context = new HttpContext(request, response);
        var session = new HttpSessionStateContainer("test", new SessionStateItemCollection(),
            new HttpStaticObjectsCollection(), 20, true, HttpCookieMode.UseCookies,
            SessionStateMode.InProc, false);
        SessionStateUtility.AddHttpSessionStateToContext(context, session);
        HttpContext.Current = context;
        context.Session["NIC_Number"] = nic;
        context.Session["User_type"] = role;
    }
    private static void RunBar(string bar)
    {
        int item, supplier, location;
        using (var connection = Open(bar))
        {
            item = Convert.ToInt32(Scalar(connection,
                "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 AND SalesUnit='Bottle' ORDER BY ItemID"));
            supplier = Convert.ToInt32(Scalar(connection,
                "SELECT TOP 1 SupplierID FROM dbo.Bar_Suppliers WHERE IsActive=1 ORDER BY SupplierID"));
            string station = "INTEGRATION-" + Guid.NewGuid().ToString("N");
            location = Convert.ToInt32(Scalar(connection,
                "INSERT dbo.Bar_Locations(StationName,BaseName,PrinterType,IsActive) VALUES(@station,'TEST','58mm',1); SELECT CONVERT(int,SCOPE_IDENTITY())",
                P("@station", station)));
        }
        Check(StockAuthorizationService.HasBarPagePermission("TEST-APP", bar, true) &&
              StockAuthorizationService.HasBarPagePermission("TEST-APP2", bar, true) &&
              !StockAuthorizationService.HasBarPagePermission("TEST-OTHER", bar, true),
              bar + " page permission failed");

        string first = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "TEST-FIRST", DateTime.Today, "Credit", "Integration test", Line(item, 50, 400, 500));
        using (var connection = Open(bar))
        {
            Check(Convert.ToInt32(Scalar(connection,
                "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item AND LocationID=@loc",
                P("@item", item), P("@loc", location))) == 0, "Pending purchase increased stock");
            Check(Convert.ToInt32(Scalar(connection,
                "SELECT COUNT(*) FROM [CG_Dashboard].dbo.INBOX WHERE MSG_RefID=@ref",
                P("@ref", first))) == 0, "Submission created an Inbox request");
        }
        Fails(() => BarPurchaseWorkflow.Decide(bar, first, "TEST-OTHER", true, null), "wrong officer approval");
        Fails(() => BarPurchaseWorkflow.Decide(bar, first, "TEST-SUB", true, null), "self approval");
        BarPurchaseWorkflow.Decide(bar, first, "TEST-APP", true, null);
        Fails(() => BarPurchaseWorkflow.Decide(bar, first, "TEST-APP", true, null), "duplicate approval");

        string second = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "TEST-SECOND", DateTime.Today, "Credit", "Integration test", Line(item, 100, 450, 550));
        BarPurchaseWorkflow.Decide(bar, second, "TEST-APP2", true, null);
        using (var connection = Open(bar))
        {
            Check(Convert.ToDecimal(Scalar(connection,
                "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item AND LocationID=@loc",
                P("@item", item), P("@loc", location))) == 150, "Approved stock total incorrect");
            DataTable preview = BarInventoryService.PreviewSale(connection, location, item, 60);
            Check(preview.Rows.Count == 2 && Convert.ToDecimal(preview.Rows[0]["Quantity"]) == 50 &&
                Convert.ToDecimal(preview.Rows[0]["UnitPrice"]) == 500 &&
                Convert.ToDecimal(preview.Rows[1]["Quantity"]) == 10 &&
                Convert.ToDecimal(preview.Rows[1]["UnitPrice"]) == 550,
                "Cart preview did not split by FIFO price");
            string receipt = "IT-" + Guid.NewGuid().ToString("N").Substring(0, 16);
            using (var tx = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    long saleId;
                    using (var cmd = new SqlCommand(@"
                        INSERT dbo.Bar_Sales_Headers(ReceiptNo,LocationID,CustomerType,CustomerNIC,
                            CustomerName,OperatorLoginID)
                        VALUES(@receipt,@loc,'MonthlyAccount','TEST-CUSTOMER','Integration Test','TEST-SUB');
                        SELECT CONVERT(bigint,SCOPE_IDENTITY())", connection, tx))
                    {
                        cmd.Parameters.AddWithValue("@receipt", receipt);
                        cmd.Parameters.AddWithValue("@loc", location);
                        saleId = Convert.ToInt64(cmd.ExecuteScalar());
                    }
                    decimal total = BarInventoryService.AllocateSale(connection, tx, saleId,
                        location, item, "Bottle", 60, DateTime.Now, receipt, "TEST-SUB");
                    Check(total == 30500, "Batch-wise selling total incorrect");
                    using (var cmd = new SqlCommand(@"
                        UPDATE dbo.Bar_Sales_Headers SET TotalAmount=@total WHERE SaleID=@sale", connection, tx))
                    {
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@sale", saleId);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                    using (var cmd = new SqlCommand(@"
                        SELECT Quantity,UnitPrice FROM dbo.Bar_Sale_Details
                        WHERE SaleID=@sale ORDER BY SaleDetailID", connection))
                    {
                        cmd.Parameters.AddWithValue("@sale", saleId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            Check(reader.Read() && reader.GetDecimal(0) == 50 && reader.GetDecimal(1) == 500,
                                "Old batch allocation incorrect");
                            Check(reader.Read() && reader.GetDecimal(0) == 10 && reader.GetDecimal(1) == 550,
                                "New batch allocation incorrect");
                            Check(!reader.Read(), "Unexpected sale detail");
                        }
                    }
                    Check(Convert.ToDecimal(Scalar(connection,
                        "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item AND LocationID=@loc",
                        P("@item", item), P("@loc", location))) == 90, "FIFO remainder incorrect");
                    using (var reverse = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try { BarInventoryService.ReverseSale(connection, reverse, saleId, location,
                                  "TEST-SUB", "Integration reversal"); reverse.Commit(); }
                        catch { reverse.Rollback(); throw; }
                    }
                    Check(Convert.ToDecimal(Scalar(connection,
                        "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item AND LocationID=@loc",
                        P("@item", item), P("@loc", location))) == 150, "Reversal did not restore batches");
                }
                catch { if (tx.Connection != null) tx.Rollback(); throw; }
            }
        }
        string rejected = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "TEST-REJECT", DateTime.Today, "Credit", "Integration test", Line(item, 5, 500, 600));
        BarPurchaseWorkflow.Decide(bar, rejected, "TEST-APP", false, "Incorrect invoice");
        using (var connection = Open(bar))
        {
            Check(Convert.ToDecimal(Scalar(connection,
                "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item AND LocationID=@loc",
                P("@item", item), P("@loc", location))) == 150, "Rejected purchase affected stock");
            Check(Convert.ToInt32(Scalar(connection,
                "SELECT COUNT(*) FROM [CG_Dashboard].dbo.INBOX WHERE MSG_RefID=@ref",
                P("@ref", rejected))) == 0, "Rejection created an Inbox request");
        }
        Fails(() => BarPurchaseWorkflow.Decide(bar, rejected, "TEST-APP", false, ""),
            "rejection without reason");
        string cash = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "TEST-CASH", DateTime.Today, "Cash", "Integration test", Line(item, 3, 250, 350));
        using (var connection = Open(bar))
            Check(Convert.ToInt32(Scalar(connection,
                "SELECT COUNT(*) FROM dbo.Bar_Cash_Transactions WHERE ReferenceNo='TEST-CASH' AND LocationID=@loc",
                P("@loc", location))) == 0,
                "Pending cash purchase affected cashbook");
        BarPurchaseWorkflow.Decide(bar, cash, "TEST-APP", true, null);
        using (var connection = Open(bar))
            Check(Convert.ToInt32(Scalar(connection,
                "SELECT COUNT(*) FROM dbo.Bar_Cash_Transactions WHERE ReferenceNo='TEST-CASH' AND LocationID=@loc",
                P("@loc", location))) == 1,
                "Approved cash purchase missing cashbook entry");

        string parallel = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "TEST-PARALLEL", DateTime.Today, "Credit", "Integration test", Line(item, 2, 300, 400));
        Func<string, bool> attempt = actor =>
        {
            try { BarPurchaseWorkflow.Decide(bar, parallel, actor, true, null); return true; }
            catch (InvalidOperationException) { return false; }
        };
        var firstAttempt = Task.Run(() => attempt("TEST-APP"));
        var secondAttempt = Task.Run(() => attempt("TEST-APP2"));
        Task.WaitAll(firstAttempt, secondAttempt);
        Check((firstAttempt.Result ? 1 : 0) + (secondAttempt.Result ? 1 : 0) == 1,
            "Concurrent approval did not have exactly one winner");
        using (var connection = Open(bar))
            Check(Convert.ToInt32(Scalar(connection, @"
                SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b
                JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID
                JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID
                WHERE p.PurchaseReference=@ref", P("@ref", parallel))) == 1,
                "Concurrent approval duplicated a batch");

        using (var connection = Open(bar))
        {
            int totItem = Convert.ToInt32(Scalar(connection,
                "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 AND SalesUnit='Tot' ORDER BY ItemID"));
            string converted = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
                "TEST-TOT", DateTime.Today, "Credit", "Integration test", Line(totItem, 2, 1000, 80));
            BarPurchaseWorkflow.Decide(bar, converted, "TEST-APP", true, null);
            decimal expected = Convert.ToDecimal(Scalar(connection,
                "SELECT 2*FLOOR(BottleVolumeML/TotVolumeML) FROM dbo.Bar_Items WHERE ItemID=@item",
                P("@item", totItem)));
            decimal received = Convert.ToDecimal(Scalar(connection, @"
                SELECT b.ReceivedQuantity FROM dbo.Bar_Stock_Batches b
                JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseItemID=b.PurchaseItemID
                JOIN dbo.Bar_Purchases p ON p.PurchaseID=pi.PurchaseID
                WHERE p.PurchaseReference=@ref", P("@ref", converted)));
            Check(received == expected, "Bottle-to-tot conversion incorrect");
        }
        string inboxPending = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "TEST-UI-PENDING", DateTime.Today, "Credit", "Dashboard UI test", Line(item, 1, 100, 200));
        using (var connection = Open(bar))
        {
            int rohana = Convert.ToInt32(Scalar(connection,
                "SELECT LocationID FROM dbo.Bar_Locations WHERE StationName='SLCG ROHANA'"));
            string posStock = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, rohana,
                "TEST-POS-UI", DateTime.Today, "Credit", "POS UI test", Line(item, 5, 150, 222));
            BarPurchaseWorkflow.Decide(bar, posStock, "TEST-APP", true, null);
        }
        Console.WriteLine(bar + ": submit, no Inbox, approve, reject, FIFO, reversal, authorization passed; pending=" + inboxPending);
    }

    private static decimal Issue(string bar, int location, int item, decimal quantity)
    {
        using (var connection = Open(bar))
        using (var tx = connection.BeginTransaction(IsolationLevel.Serializable))
        {
            try
            {
                string receipt = "STRICT-" + Guid.NewGuid().ToString("N").Substring(0, 16);
                long sale;
                using (var cmd = new SqlCommand(@"
                    INSERT dbo.Bar_Sales_Headers(ReceiptNo,LocationID,CustomerType,CustomerNIC,CustomerName,OperatorLoginID)
                    VALUES(@receipt,@loc,'MonthlyAccount','FIFO-TEST','Strict issue test','TEST-SUB');
                    SELECT CONVERT(bigint,SCOPE_IDENTITY());", connection, tx))
                {
                    cmd.Parameters.AddWithValue("@receipt", receipt);
                    cmd.Parameters.AddWithValue("@loc", location);
                    sale = Convert.ToInt64(cmd.ExecuteScalar());
                }
                decimal total = BarInventoryService.AllocateSale(connection, tx, sale, location,
                    item, "Bottle", quantity, DateTime.Now, receipt, "TEST-SUB");
                tx.Commit();
                return total;
            }
            catch { tx.Rollback(); throw; }
        }
    }

    private static void StrictIssueTests(string bar)
    {
        using (var connection = Open(bar))
        {
            int item = Convert.ToInt32(Scalar(connection,
                "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 AND SalesUnit='Bottle' ORDER BY ItemID"));
            int location = Convert.ToInt32(Scalar(connection,
                "INSERT dbo.Bar_Locations(StationName,BaseName,PrinterType,IsActive) VALUES(@name,'TEST','58mm',1); SELECT CONVERT(int,SCOPE_IDENTITY())",
                P("@name", "STRICT-" + Guid.NewGuid().ToString("N"))));
            using (var cmd = new SqlCommand(@"
                INSERT dbo.Bar_Stock_Batches(LocationID,ItemID,ReceivedDate,ReceivedQuantity,RemainingQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit)
                VALUES(@loc,@item,DATEADD(day,-2,GETDATE()),5,5,100,200),
                      (@loc,@item,DATEADD(day,-1,GETDATE()),10,10,110,220);
                INSERT dbo.Bar_Stock_Ledger(LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                VALUES(@loc,@item,GETDATE(),'STOCK_ADJUSTMENT',5,5,'STRICT','Test opening','TEST'),
                      (@loc,@item,GETDATE(),'STOCK_ADJUSTMENT',10,15,'STRICT','Test opening','TEST');", connection))
            {
                cmd.Parameters.AddWithValue("@loc", location);
                cmd.Parameters.AddWithValue("@item", item);
                cmd.ExecuteNonQuery();
            }
            Check(Issue(bar, location, item, 5) == 1000, "Old batch issue failed");
            decimal old = Convert.ToDecimal(Scalar(connection,
                "SELECT TOP 1 RemainingQuantity FROM dbo.Bar_Stock_Batches WHERE LocationID=@loc AND ItemID=@item ORDER BY ReceivedDate,BatchID",
                P("@loc", location), P("@item", item)));
            Check(old == 0, "Old batch did not reach zero");
            Check(Issue(bar, location, item, 3) == 660, "New batch was not used after old reached zero");
            decimal available = Convert.ToDecimal(Scalar(connection,
                "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE LocationID=@loc AND ItemID=@item",
                P("@loc", location), P("@item", item)));
            Check(available == 7, "New batch did not retain seven units");
            try { Issue(bar, location, item, 8); throw new Exception("Oversell succeeded"); }
            catch (InvalidOperationException ex) { Check(ex.Message == "Insufficient stock available. Please check the available quantity.", "Oversell message incorrect"); }
            Fails(() => Issue(bar, location, item, 0), "zero quantity");
            Fails(() => Issue(bar, location, item, -1), "negative quantity");
            Issue(bar, location, item, 7);
            try { Issue(bar, location, item, 1); throw new Exception("Zero-stock sale succeeded"); }
            catch (InvalidOperationException ex) { Check(ex.Message == "No stock available for issuing.", "Zero-stock message incorrect"); }
            Check(Convert.ToDecimal(Scalar(connection,
                "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE LocationID=@loc AND ItemID=@item",
                P("@loc", location), P("@item", item))) == 0, "Final balance not zero");

            int concurrentLocation = Convert.ToInt32(Scalar(connection,
                "INSERT dbo.Bar_Locations(StationName,BaseName,PrinterType,IsActive) VALUES(@name,'TEST','58mm',1); SELECT CONVERT(int,SCOPE_IDENTITY())",
                P("@name", "CONCURRENT-" + Guid.NewGuid().ToString("N"))));
            using (var cmd = new SqlCommand(@"
                INSERT dbo.Bar_Stock_Batches(LocationID,ItemID,ReceivedDate,ReceivedQuantity,RemainingQuantity,CostPerPurchaseUnit,SellingPricePerSalesUnit)
                VALUES(@loc,@item,GETDATE(),5,5,100,200);
                INSERT dbo.Bar_Stock_Ledger(LocationID,ItemID,TransactionDate,MovementType,QtyTotsOrUnits,BalanceStockTotsOrUnits,ReferenceNo,Remarks,OperatorLoginID)
                VALUES(@loc,@item,GETDATE(),'STOCK_ADJUSTMENT',5,5,'STRICT','Concurrent test','TEST');", connection))
            {
                cmd.Parameters.AddWithValue("@loc", concurrentLocation);
                cmd.Parameters.AddWithValue("@item", item);
                cmd.ExecuteNonQuery();
            }
            Func<bool> attempt = () => { try { Issue(bar, concurrentLocation, item, 5); return true; }
                catch (InvalidOperationException) { return false; } };
            var first = Task.Run(attempt); var second = Task.Run(attempt);
            Task.WaitAll(first, second);
            Check((first.Result ? 1 : 0) + (second.Result ? 1 : 0) == 1,
                "Concurrent issuing had more than one winner");
            Check(Convert.ToDecimal(Scalar(connection,
                "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE LocationID=@loc AND ItemID=@item",
                P("@loc", concurrentLocation), P("@item", item))) == 0,
                "Concurrent issue balance not zero");
        }
        Console.WriteLine(bar + ": strict zero-stock, FIFO continuation, oversell and concurrent issue passed");
    }
    private static void TestAuthorizationPagePermissions()
    {
        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
        {
            conn.Open();
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.UserPagePermissions SET AllowActions=0
                WHERE NIC_Number='TEST-APP2' AND PageUrl='/Officer_Bar_Stock_Authorization.aspx';", conn))
                cmd.ExecuteNonQuery();
            Check(!StockAuthorizationService.HasBarPagePermission("TEST-APP2", "Officers", true),
                "Allow Actions revocation failed");
            Check(StockAuthorizationService.HasBarPagePermission("TEST-APP2", "Officers", false),
                "Allow Access should remain");
            Check(StockAuthorizationService.HasBarPagePermission("TEST-APP2", "SeniorSailors", true),
                "Bar permissions leaked across pages");
            string pending;
            using (var barConnection = Open("Officers"))
                pending = Convert.ToString(Scalar(barConnection,
                    "SELECT TOP 1 PurchaseReference FROM dbo.Bar_Purchases WHERE ApprovalStatus='Pending' ORDER BY PurchaseID DESC"));
            Fails(() => BarPurchaseWorkflow.Decide("Officers", pending, "TEST-APP2", true, null),
                "view-only officer authorization");
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.UserPagePermissions SET AllowActions=1
                WHERE NIC_Number='TEST-APP2' AND PageUrl='/Officer_Bar_Stock_Authorization.aspx';", conn))
                cmd.ExecuteNonQuery();
        }
        Console.WriteLine("Independent authorization page permissions passed");
    }
    private static void TestSuperAdmin()
    {
        const string super = "882403211v";
        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
        {
            conn.Open();
            Check(Convert.ToInt32(Scalar(conn,
                "SELECT COUNT(*) FROM dbo.UserPagePermissions WHERE NIC_Number=@nic",
                P("@nic", super))) == 0, "Super administrator test must have no page grants");
        }
        SetTestUser(super, "Admin");
        Check(PermissionManager.IsSuperAdminNic(super), "Super administrator NIC not recognized");
        foreach (string bar in new[] { "Officers", "SeniorSailors" })
        {
            string page = StockAuthorizationService.AuthorizationPage(bar);
            Check(StockAuthorizationService.HasBarPagePermission(super, bar, false) &&
                  StockAuthorizationService.HasBarPagePermission(super, bar, true) &&
                  PermissionManager.CanAccessUrlForCurrentUser(page) &&
                  PermissionManager.CanPerformActionsForCurrentUser(page),
                  bar + " super administrator page bypass failed");
            Check(PermissionManager.CanAccessUrlForCurrentUser("Bar_Item_Management.aspx?bar=" + bar) &&
                  PermissionManager.CanPerformActionsForCurrentUser("Bar_Item_Management.aspx?bar=" + bar) &&
                  PermissionManager.CanAccessUrlForCurrentUser("Bar_Reports.aspx?bar=" + bar),
                  bar + " super administrator management/report access failed");
            string reference;
            using (var connection = Open(bar))
                reference = Convert.ToString(Scalar(connection,
                    "SELECT TOP 1 PurchaseReference FROM dbo.Bar_Purchases WHERE ApprovalStatus='Pending' ORDER BY PurchaseID DESC"));
            Check(StockAuthorizationService.CanViewReference(super, reference),
                bar + " super administrator review access failed");
            Check(BarPurchaseWorkflow.GetForOfficer(bar, reference, super).Tables["Purchase"].Rows.Count == 1,
                bar + " super administrator detail query failed");
            BarPurchaseWorkflow.Decide(bar, reference, super, true, null);
            Fails(() => BarPurchaseWorkflow.Decide(bar, reference, super, true, null),
                "super administrator duplicate authorization");
        }
        using (var conn = Open("Officers"))
        {
            int item = Convert.ToInt32(Scalar(conn,
                "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 ORDER BY ItemID"));
            int supplier = Convert.ToInt32(Scalar(conn,
                "SELECT TOP 1 SupplierID FROM dbo.Bar_Suppliers WHERE IsActive=1 ORDER BY SupplierID"));
            int location = Convert.ToInt32(Scalar(conn,
                "SELECT TOP 1 LocationID FROM dbo.Bar_Locations WHERE StationName='SLCG ROHANA'"));
            string own = BarPurchaseWorkflow.Submit("Officers", super, supplier, location,
                "SUPER-SELF-" + Guid.NewGuid().ToString("N").Substring(0, 8), DateTime.Today,
                "Credit", "Self approval test", Line(item, 1, 100, 200));
            Fails(() => BarPurchaseWorkflow.Decide("Officers", own, super, true, null),
                "super administrator self approval");
        }
        Console.WriteLine("Super administrator without page grants can view and authorize both bars; duplicate blocked");
    }
    private static void ReportFixture(string bar)
    {
        string suffix = Guid.NewGuid().ToString("N").Substring(0, 8);
        string itemName = "REPORT-FIXTURE-" + (bar == "Officers" ? "O-" : "S-") + suffix;
        int item, supplier, location;
        using (var conn = Open(bar))
        {
            item = Convert.ToInt32(Scalar(conn, @"
                INSERT dbo.Bar_Items(ItemCode,ItemName,CategoryID,BottleVolumeML,TotVolumeML,
                    PurchaseUnit,SalesUnit,CurrentPurchasePrice,CurrentSalesPrice,MinStockAlert,IsActive)
                SELECT @name,@name,CategoryID,750,30,'Bottle','Bottle',0,0,5,1
                FROM (SELECT TOP 1 CategoryID FROM dbo.Bar_Item_Categories ORDER BY CategoryID) c;
                SELECT CONVERT(int,SCOPE_IDENTITY())", P("@name", itemName)));
            supplier = Convert.ToInt32(Scalar(conn,
                "SELECT TOP 1 SupplierID FROM dbo.Bar_Suppliers WHERE IsActive=1 ORDER BY SupplierID"));
            location = Convert.ToInt32(Scalar(conn,
                "SELECT LocationID FROM dbo.Bar_Locations WHERE StationName='SLCG ROHANA'"));
        }
        string old = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "RF-OLD-" + suffix, DateTime.Today, "Credit", "Report fixture old", Line(item, 5, 400, 500));
        string newer = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "RF-NEW-" + suffix, DateTime.Today, "Credit", "Report fixture new", Line(item, 10, 450, 550));
        string pending = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "RF-PEND-" + suffix, DateTime.Today, "Credit", "Report fixture pending", Line(item, 4, 600, 700));
        string rejected = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "RF-REJ-" + suffix, DateTime.Today, "Credit", "Report fixture rejected", Line(item, 4, 600, 700));
        BarPurchaseWorkflow.Decide(bar, old, "TEST-APP", true, null);
        BarPurchaseWorkflow.Decide(bar, newer, "TEST-APP2", true, null);
        BarPurchaseWorkflow.Decide(bar, rejected, "TEST-APP", false, "Report fixture rejection");
        int cashItem;
        using (var conn = Open(bar))
            cashItem = Convert.ToInt32(Scalar(conn,
                "SELECT TOP 1 ItemID FROM dbo.Bar_Items WHERE IsActive=1 AND ItemID<>@item ORDER BY ItemID",
                P("@item", item)));
        string cash = BarPurchaseWorkflow.Submit(bar, "TEST-SUB", supplier, location,
            "RF-CASH-" + suffix, DateTime.Today, "Cash", "Report fixture cashbook",
            Line(cashItem, 1, 50, 100));
        BarPurchaseWorkflow.Decide(bar, cash, "TEST-APP", true, null);
        using (var conn = Open(bar))
        using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
        {
            try
            {
                string receipt = "RF-" + suffix;
                long sale;
                using (var cmd = new SqlCommand(@"
                    INSERT dbo.Bar_Sales_Headers(ReceiptNo,LocationID,CustomerType,CustomerNIC,
                        CustomerName,OperatorLoginID)
                    VALUES(@receipt,@loc,'MonthlyAccount',@customer,'Report Test Member','TEST-SUB');
                    SELECT CONVERT(bigint,SCOPE_IDENTITY())", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@receipt", receipt);
                    cmd.Parameters.AddWithValue("@loc", location);
                    cmd.Parameters.AddWithValue("@customer", "REPORT-CUST-" + suffix);
                    sale = Convert.ToInt64(cmd.ExecuteScalar());
                }
                decimal total = BarInventoryService.AllocateSale(conn, tx, sale, location,
                    item, "Bottle", 7, DateTime.Now, receipt, "TEST-SUB");
                using (var cmd = new SqlCommand("UPDATE dbo.Bar_Sales_Headers SET TotalAmount=@total WHERE SaleID=@sale", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@sale", sale);
                    cmd.ExecuteNonQuery();
                }
                Check(total == 3600, "Report fixture FIFO revenue incorrect");
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }
        using (var conn = Open(bar))
        {
            Check(Convert.ToDecimal(Scalar(conn,
                "SELECT SUM(RemainingQuantity) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item", P("@item", item))) == 8,
                "Report fixture closing stock incorrect");
            Check(Convert.ToInt32(Scalar(conn,
                "SELECT COUNT(*) FROM dbo.Bar_Stock_Batches WHERE ItemID=@item", P("@item", item))) == 2,
                "Pending or rejected report fixture created a batch");
        }
        Console.WriteLine(bar + ": report fixture " + itemName + " qty 15/7/8, revenue 3600, COGS 2900, pending " + pending);
    }
    public static int Main()
    {
        try { TestPermissions(); RunBar("Officers"); StrictIssueTests("Officers"); ReportFixture("Officers"); RunBar("SeniorSailors"); StrictIssueTests("SeniorSailors"); ReportFixture("SeniorSailors"); TestAuthorizationPagePermissions(); TestSuperAdmin(); return 0; }
        catch (Exception ex) { Console.Error.WriteLine(ex.ToString()); return 1; }
    }
}
