using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Xml.Linq;
using System.Linq;

namespace CG_Dashboard
{
    public static class ITEquipmentService
    {
        private static readonly string Connection = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        public static SqlConnection Open()
        {
            var connection = new SqlConnection(Connection);
            connection.Open();
            return connection;
        }

        public static bool CanView(string page)
        {
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            return session != null && !string.IsNullOrWhiteSpace(Convert.ToString(session["NIC_Number"])) &&
                   PermissionManager.CanAccessUrlForCurrentUser(page);
        }

        public static bool CanAct(string page)
        {
            return CanView(page) && PermissionManager.CanPerformActionsForCurrentUser(page);
        }

        public static bool CanImport()
        {
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            if (session == null || !CanAct("IT_Equipment_Import.aspx")) return false;
            return AccessControlService.IsAdministratorForCurrentUser();
        }

        public static string Actor
        {
            get
            {
                var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
                return session == null ? "" : Convert.ToString(session["Login_ID"]);
            }
        }

        public static void RequireView(string page)
        {
            if (!CanView(page)) throw new UnauthorizedAccessException("Equipment page access denied.");
        }

        public static void RequireAction(string page)
        {
            if (!CanAct(page)) throw new UnauthorizedAccessException("Equipment action access denied.");
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.AddRange(parameters);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static SqlParameter P(string name, SqlDbType type, object value, int size = 0)
        {
            var p = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
            p.Value = value == null || (value is string && string.IsNullOrWhiteSpace((string)value)) ? (object)DBNull.Value : value;
            return p;
        }

        public static DataTable Search(string term, string category, string status, string station)
        {
            return Query(@"SELECT TOP (500) AssetID, DepartmentSerialNo, Category, EquipmentName, Brand, Model,
SerialNumber, LedgerNumber, CurrentDepartment, CurrentBase, CurrentEndUser, CurrentOfficialNumber, CurrentNic, Status, PurchaseCost
FROM dbo.ITEquipmentAsset
WHERE (@term IS NULL OR DepartmentSerialNo LIKE @like OR SerialNumber LIKE @like OR Brand LIKE @like OR Model LIKE @like
   OR CurrentEndUser LIKE @like OR CurrentOfficialNumber LIKE @like OR CurrentNic LIKE @like OR LedgerNumber LIKE @like OR CurrentDepartment LIKE @like)
AND (@category IS NULL OR Category = @category)
AND (@status IS NULL OR Status = @status)
AND (@station IS NULL OR CurrentBase LIKE @stationLike)
ORDER BY DepartmentSerialNo", P("@term", SqlDbType.NVarChar, term, 150),
                P("@like", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(term) ? null : "%" + term.Trim() + "%", 350),
                P("@category", SqlDbType.NVarChar, category, 60),
                P("@status", SqlDbType.NVarChar, status, 40),
                P("@station", SqlDbType.NVarChar, station, 150),
                P("@stationLike", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(station) ? null : "%" + station.Trim() + "%", 350));
        }

        public static DataTable Asset(int id)
        {
            return Query("SELECT * FROM dbo.ITEquipmentAsset WHERE AssetID=@id", P("@id", SqlDbType.Int, id));
        }

        public static void SaveAsset(int id, string serial, string category, string equipment, string brand, string model,
            string serialNumber, DateTime? purchaseDate, decimal? cost, string warranty, string remarks, string specifications,
            string department = null, DateTime? warrantyExpiry = null, string purchasedFrom = null, string purchaseDocument = null)
        {
            RequireAction("IT_Equipment_Register.aspx");
            if (string.IsNullOrWhiteSpace(serial) || string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Department serial number and category are required.");
            if (serial.Length > 100) throw new ArgumentException("Department serial number is too long.");
            if (cost.HasValue && cost.Value < 0) throw new ArgumentException("Purchase cost cannot be negative.");
            if (purchaseDate.HasValue && warrantyExpiry.HasValue && warrantyExpiry.Value.Date < purchaseDate.Value.Date)
                throw new ArgumentException("Warranty expiry cannot precede the purchase date.");
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    using (var command = new SqlCommand(id == 0 ? @"
INSERT INTO dbo.ITEquipmentAsset (DepartmentSerialNo,Category,EquipmentName,Brand,Model,SerialNumber,PurchaseDate,PurchaseCost,WarrantyText,WarrantyExpiryDate,PurchasedFrom,PurchaseDocument,Remarks,SpecificationsXml,CurrentDepartment,LastManualUpdateUtc)
VALUES (@serial,@category,@equipment,@brand,@model,@serialNumber,@date,@cost,@warranty,@expiry,@from,@document,@remarks,@spec,@department,SYSUTCDATETIME()); SELECT CAST(SCOPE_IDENTITY() AS int);" : @"
UPDATE dbo.ITEquipmentAsset SET Category=@category,EquipmentName=@equipment,Brand=@brand,Model=@model,SerialNumber=@serialNumber,CurrentDepartment=COALESCE(@department,CurrentDepartment),
PurchaseDate=@date,PurchaseCost=@cost,WarrantyText=@warranty,WarrantyExpiryDate=@expiry,
PurchasedFrom=COALESCE(@from,PurchasedFrom),PurchaseDocument=COALESCE(@document,PurchaseDocument),
Remarks=@remarks,SpecificationsXml=COALESCE(@spec,SpecificationsXml),
LastManualUpdateUtc=SYSUTCDATETIME(),UpdatedUtc=SYSUTCDATETIME() WHERE AssetID=@id AND DepartmentSerialNo=@serial;
IF @@ROWCOUNT=0 RAISERROR('Equipment identifier changed or record missing.',16,1);
SELECT @id;", connection, transaction))
                    {
                        command.Parameters.AddRange(new[] {
                            P("@id",SqlDbType.Int,id), P("@serial",SqlDbType.NVarChar,serial.Trim(),100),
                            P("@category",SqlDbType.NVarChar,category.Trim(),60), P("@equipment",SqlDbType.NVarChar,equipment,150),
                            P("@brand",SqlDbType.NVarChar,brand,150),P("@model",SqlDbType.NVarChar,model,150),
                            P("@serialNumber",SqlDbType.NVarChar,serialNumber,150),P("@date",SqlDbType.Date,purchaseDate),
                            P("@cost",SqlDbType.Decimal,cost),P("@warranty",SqlDbType.NVarChar,warranty,250),
                            P("@expiry",SqlDbType.Date,warrantyExpiry),P("@from",SqlDbType.NVarChar,purchasedFrom,250),
                            P("@document",SqlDbType.NVarChar,purchaseDocument,500),
                            P("@remarks",SqlDbType.NVarChar,remarks),P("@spec",SqlDbType.Xml,specifications),
                            P("@department",SqlDbType.NVarChar,department,150)
                        });
                        var savedId = (int)command.ExecuteScalar();
                        Audit(connection, transaction, savedId, null, id == 0 ? "Asset registered" : "Asset updated", "Manual equipment record saved.");
                    }
                    transaction.Commit();
                }
                catch { transaction.Rollback(); throw; }
            }
        }

        public static void Move(int assetId, string movementType, string toBase, string toUser, string officialNumber,
            string nic, string condition, string reason, string reference, string releasing, string receiving, string toDepartment = null)
        {
            RequireAction("IT_Equipment_Movement.aspx");
            if (assetId <= 0 || string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Select equipment and enter a reason.");
            if (movementType != "Allocation" && movementType != "Transfer" && movementType != "Return" && movementType != "Disposal")
                throw new ArgumentException("Invalid movement type.");
            if (movementType == "Disposal")
            {
                var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
                if (session == null || !AccessControlService.IsAdministratorForCurrentUser())
                    throw new UnauthorizedAccessException("Disposal requires administrator approval.");
                if (string.IsNullOrWhiteSpace(reference) || string.IsNullOrWhiteSpace(releasing))
                    throw new ArgumentException("Disposal requires an approval reference and releasing authority.");
            }
            if ((movementType == "Allocation" || movementType == "Transfer") && string.IsNullOrWhiteSpace(toBase) && string.IsNullOrWhiteSpace(toUser))
                throw new ArgumentException("Enter the receiving base or person.");
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    string oldBase, oldUser, oldOfficial, oldDepartment, status;
                    using (var command = new SqlCommand("SELECT CurrentBase,CurrentEndUser,CurrentOfficialNumber,CurrentDepartment,Status FROM dbo.ITEquipmentAsset WITH (UPDLOCK,HOLDLOCK) WHERE AssetID=@id", connection, transaction))
                    {
                        command.Parameters.Add(P("@id",SqlDbType.Int,assetId));
                        using (var reader = command.ExecuteReader())
                        {
                            if (!reader.Read()) throw new ArgumentException("Equipment was not found.");
                            oldBase = Convert.ToString(reader[0]); oldUser = Convert.ToString(reader[1]);
                            oldOfficial = Convert.ToString(reader[2]); oldDepartment = Convert.ToString(reader[3]); status = Convert.ToString(reader[4]);
                        }
                    }
                    if (status == "Disposed" || status == "Condemned") throw new InvalidOperationException("Disposed or condemned equipment cannot be moved.");
                    if (movementType == "Allocation" && status != "Available") throw new InvalidOperationException("Only available equipment can be allocated.");
                    if (movementType == "Transfer" && status != "Allocated") throw new InvalidOperationException("Only allocated equipment can be transferred.");
                    if (movementType == "Return" && status != "Allocated") throw new InvalidOperationException("Only allocated equipment can be returned.");
                    var nextStatus = movementType == "Return" ? "Available" : movementType == "Disposal" ? "Disposed" : "Allocated";
                    using (var command = new SqlCommand(@"INSERT INTO dbo.ITEquipmentMovement
(AssetID,MovementType,FromDepartment,ToDepartment,FromBase,ToBase,FromEndUser,ToEndUser,FromOfficialNumber,ToOfficialNumber,ToNic,ConditionOnMovement,Reason,ReferenceNumber,ReleasingAuthority,ReceivingAuthority,PerformedBy)
VALUES (@id,@type,@fromDepartment,@toDepartment,@fromBase,@toBase,@fromUser,@toUser,@fromOfficial,@toOfficial,@nic,@condition,@reason,@reference,@releasing,@receiving,@actor);
UPDATE dbo.ITEquipmentAsset SET CurrentDepartment=CASE WHEN @type='Return' THEN NULL ELSE COALESCE(@nextDepartment,CurrentDepartment) END,
CurrentBase=@nextBase,CurrentEndUser=@nextUser,CurrentOfficialNumber=@nextOfficial,CurrentNic=@nextNic,
CurrentCondition=@condition,Status=@status,IsDisposed=@disposed,LastManualUpdateUtc=SYSUTCDATETIME(),UpdatedUtc=SYSUTCDATETIME() WHERE AssetID=@id;", connection, transaction))
                    {
                        command.Parameters.AddRange(new[] {
                            P("@id",SqlDbType.Int,assetId),P("@type",SqlDbType.NVarChar,movementType,30),
                            P("@fromBase",SqlDbType.NVarChar,oldBase,150),P("@toBase",SqlDbType.NVarChar,toBase,150),
                            P("@fromDepartment",SqlDbType.NVarChar,oldDepartment,150),P("@toDepartment",SqlDbType.NVarChar,toDepartment,150),
                            P("@fromUser",SqlDbType.NVarChar,oldUser,250),P("@toUser",SqlDbType.NVarChar,toUser,250),
                            P("@fromOfficial",SqlDbType.NVarChar,oldOfficial,100),P("@toOfficial",SqlDbType.NVarChar,officialNumber,100),
                            P("@nic",SqlDbType.NVarChar,nic,30),P("@condition",SqlDbType.NVarChar,condition,100),
                            P("@reason",SqlDbType.NVarChar,reason,1000),P("@reference",SqlDbType.NVarChar,reference,150),
                            P("@releasing",SqlDbType.NVarChar,releasing,250),P("@receiving",SqlDbType.NVarChar,receiving,250),
                            P("@actor",SqlDbType.NVarChar,Actor,100),P("@nextBase",SqlDbType.NVarChar,movementType == "Return" ? null : toBase,150),
                            P("@nextDepartment",SqlDbType.NVarChar,movementType == "Return" ? null : toDepartment,150),
                            P("@nextUser",SqlDbType.NVarChar,movementType == "Return" ? null : toUser,250),
                            P("@nextOfficial",SqlDbType.NVarChar,movementType == "Return" ? null : officialNumber,100),
                            P("@nextNic",SqlDbType.NVarChar,movementType == "Return" ? null : nic,30),
                            P("@status",SqlDbType.NVarChar,nextStatus,40),P("@disposed",SqlDbType.Bit,movementType == "Disposal")
                        });
                        command.ExecuteNonQuery();
                    }
                    Audit(connection,transaction,assetId,null,movementType,reason);
                    transaction.Commit();
                }
                catch { transaction.Rollback(); throw; }
            }
        }

        public static void SaveRepair(int assetId, string jobNumber, DateTime? reported, string defect, string action,
            string supplier, decimal? estimate, string status, string g47Action = null, string g47Recommendation = null,
            string outsideReference = null)
        {
            RequireAction("IT_Equipment_Repair.aspx");
            if (string.IsNullOrWhiteSpace(jobNumber) || string.IsNullOrWhiteSpace(defect))
                throw new ArgumentException("Job number and defect are required.");
            if (estimate.HasValue && estimate.Value < 0) throw new ArgumentException("Repair cost cannot be negative.");
            if (status != "Open" && status != "In Progress" && status != "Outside Repair" && status != "Completed" && status != "Cancelled")
                throw new ArgumentException("Invalid repair status.");
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.ITEquipmentRepair WITH (UPDLOCK,HOLDLOCK) WHERE JobNumber=@job)
UPDATE dbo.ITEquipmentRepair SET AssetID=@id,ReportedUtc=@reported,Defect=@defect,ActionTaken=@action,Supplier=@supplier,
EstimatedCost=@estimate,G47Action=COALESCE(@g47,G47Action),G47Recommendation=COALESCE(@recommendation,G47Recommendation),
OutsideReference=COALESCE(@outside,OutsideReference),Status=@status,CompletedUtc=CASE WHEN @status='Completed' THEN SYSUTCDATETIME() ELSE CompletedUtc END,
LastManualUpdateUtc=SYSUTCDATETIME() WHERE JobNumber=@job
ELSE INSERT INTO dbo.ITEquipmentRepair(AssetID,JobNumber,ReportedUtc,Defect,ActionTaken,Supplier,EstimatedCost,G47Action,G47Recommendation,OutsideReference,Status,CreatedBy,LastManualUpdateUtc)
VALUES(@id,@job,@reported,@defect,@action,@supplier,@estimate,@g47,@recommendation,@outside,@status,@actor,SYSUTCDATETIME());
IF @id IS NOT NULL UPDATE dbo.ITEquipmentAsset SET Status=CASE WHEN @status='Completed' THEN
  CASE WHEN CurrentEndUser IS NULL OR CurrentEndUser='' THEN 'Available' ELSE 'Allocated' END ELSE 'Under Repair' END,
LastManualUpdateUtc=SYSUTCDATETIME(),UpdatedUtc=SYSUTCDATETIME() WHERE AssetID=@id AND Status NOT IN ('Disposed','Condemned');",connection,transaction))
                    {
                        command.Parameters.AddRange(new[] { P("@id",SqlDbType.Int,assetId > 0 ? (object)assetId : null),
                            P("@job",SqlDbType.NVarChar,jobNumber.Trim(),100),P("@reported",SqlDbType.DateTime2,reported),
                            P("@defect",SqlDbType.NVarChar,defect),P("@action",SqlDbType.NVarChar,action),
                            P("@supplier",SqlDbType.NVarChar,supplier,250),P("@estimate",SqlDbType.Decimal,estimate),
                            P("@status",SqlDbType.NVarChar,status,40),P("@actor",SqlDbType.NVarChar,Actor,100),
                            P("@g47",SqlDbType.NVarChar,g47Action),P("@recommendation",SqlDbType.NVarChar,g47Recommendation),
                            P("@outside",SqlDbType.NVarChar,outsideReference,100) });
                        command.ExecuteNonQuery();
                    }
                    Audit(connection,transaction,assetId > 0 ? (int?)assetId : null,null,"Repair saved",jobNumber);
                    transaction.Commit();
                }
                catch { transaction.Rollback(); throw; }
            }
        }

        public static DataTable ReplacementItems(string jobNumber)
        {
            if (!CanView("IT_Equipment_Repair.aspx") && !CanView("IT_Equipment_Reports.aspx"))
                throw new UnauthorizedAccessException("Equipment repair access denied.");
            var result = new DataTable();
            foreach (var name in new[] { "Slot", "Item", "Brand", "Model or pattern", "Serial number", "Quantity", "How used" })
                result.Columns.Add(name);
            if (string.IsNullOrWhiteSpace(jobNumber)) return result;
            var record = Query("SELECT ReplacedItemsXml FROM dbo.ITEquipmentRepair WHERE JobNumber=@job",
                P("@job", SqlDbType.NVarChar, jobNumber.Trim(), 100));
            if (record.Rows.Count == 0 || record.Rows[0][0] == DBNull.Value) return result;
            var root = XDocument.Parse(Convert.ToString(record.Rows[0][0])).Root;
            for (int slot = 1; slot <= 9; slot++)
            {
                var prefix = "Item_" + slot.ToString(CultureInfo.InvariantCulture) + "_";
                var values = new[] { "Item", "Brand", "Model_Patten", "Serial_No", "Quantity", "How_to_Used" }
                    .Select(field => ReplacementField(root, prefix + field)).ToArray();
                if (values.Any(value => !string.IsNullOrWhiteSpace(value)))
                    result.Rows.Add(slot.ToString(CultureInfo.InvariantCulture), values[0], values[1], values[2], values[3], values[4], values[5]);
            }
            return result;
        }

        private static string ReplacementField(XElement root, string name)
        {
            var field = root == null ? null : root.Elements("field").FirstOrDefault(element =>
                string.Equals((string)element.Attribute("name"), name, StringComparison.OrdinalIgnoreCase));
            return field == null ? null : field.Value;
        }

        public static void SaveReplacementItem(string jobNumber, int slot, string item, string brand, string model,
            string serial, string quantity, string howUsed)
        {
            RequireAction("IT_Equipment_Repair.aspx");
            if (string.IsNullOrWhiteSpace(jobNumber) || slot < 1 || slot > 9 || string.IsNullOrWhiteSpace(item))
                throw new ArgumentException("Choose a repair job and an item slot from 1 to 9, then enter the item.");
            if (jobNumber.Length > 100) throw new ArgumentException("Job number is too long.");
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int? assetId; XElement root;
                    using (var command = new SqlCommand("SELECT AssetID,ReplacedItemsXml FROM dbo.ITEquipmentRepair WITH (UPDLOCK,HOLDLOCK) WHERE JobNumber=@job", connection, transaction))
                    {
                        command.Parameters.Add(P("@job", SqlDbType.NVarChar, jobNumber.Trim(), 100));
                        using (var reader = command.ExecuteReader())
                        {
                            if (!reader.Read()) throw new ArgumentException("Save the repair job before adding replacement items.");
                            assetId = reader.IsDBNull(0) ? (int?)null : reader.GetInt32(0);
                            root = reader.IsDBNull(1) ? new XElement("row") : XDocument.Parse(reader.GetSqlXml(1).Value).Root;
                        }
                    }
                    var prefix = "Item_" + slot.ToString(CultureInfo.InvariantCulture) + "_";
                    var fields = new[] { "Item", "Brand", "Model_Patten", "Serial_No", "Quantity", "How_to_Used" };
                    var values = new[] { item, brand, model, serial, quantity, howUsed };
                    for (int i = 0; i < fields.Length; i++)
                    {
                        var name = prefix + fields[i];
                        var field = root.Elements("field").FirstOrDefault(element =>
                            string.Equals((string)element.Attribute("name"), name, StringComparison.OrdinalIgnoreCase));
                        if (field == null) { field = new XElement("field", new XAttribute("name", name)); root.Add(field); }
                        field.Value = values[i] == null ? "" : values[i].Trim();
                    }
                    using (var command = new SqlCommand("UPDATE dbo.ITEquipmentRepair SET ReplacedItemsXml=@xml,LastManualUpdateUtc=SYSUTCDATETIME() WHERE JobNumber=@job", connection, transaction))
                    {
                        command.Parameters.AddRange(new[] { P("@xml", SqlDbType.Xml, root.ToString(SaveOptions.DisableFormatting)),
                            P("@job", SqlDbType.NVarChar, jobNumber.Trim(), 100) });
                        command.ExecuteNonQuery();
                    }
                    Audit(connection, transaction, assetId, null, "Replacement item saved", jobNumber.Trim() + " slot " + slot.ToString(CultureInfo.InvariantCulture));
                    transaction.Commit();
                }
                catch { transaction.Rollback(); throw; }
            }
        }

        public static void Audit(SqlConnection connection, SqlTransaction transaction, int? assetId, long? batchId, string type, string details)
        {
            using (var command = new SqlCommand("INSERT INTO dbo.ITEquipmentAudit(AssetID,BatchID,EventType,PerformedBy,Details) VALUES(@asset,@batch,@type,@actor,@details)",connection,transaction))
            {
                command.Parameters.AddRange(new[] { P("@asset",SqlDbType.Int,assetId), P("@batch",SqlDbType.BigInt,batchId),
                    P("@type",SqlDbType.NVarChar,type,80),P("@actor",SqlDbType.NVarChar,Actor,100),P("@details",SqlDbType.NVarChar,details) });
                command.ExecuteNonQuery();
            }
        }

        public static DateTime? Date(string value)
        {
            DateTime parsed;
            return DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed) ? (DateTime?)parsed : null;
        }

        public static decimal? Money(string value)
        {
            decimal parsed;
            return decimal.TryParse(value, NumberStyles.Currency, CultureInfo.CurrentCulture, out parsed) ? (decimal?)parsed : null;
        }

        public static DataTable FindPersonnel(string identifier)
        {
            RequireView("IT_Equipment_Movement.aspx");
            if (string.IsNullOrWhiteSpace(identifier)) throw new ArgumentException("Enter an NIC or official number.");
            var hrms = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
            using (var connection = new SqlConnection(hrms))
            using (var command = new SqlCommand(@"SELECT TOP (1) NATIONAL_ID,OCGN_SLCG_number,FULL_NAME,BASE,Station
FROM dbo.SLCG_Person WHERE NATIONAL_ID=@key OR OCGN_SLCG_number=@key",connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add(P("@key",SqlDbType.VarChar,identifier.Trim(),100));
                var table = new DataTable(); adapter.Fill(table); return table;
            }
        }
    }
}
