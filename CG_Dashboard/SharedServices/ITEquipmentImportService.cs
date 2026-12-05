using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace CG_Dashboard
{
    public sealed class ITEquipmentImportPreview
    {
        public int Examined { get; set; }
        public int NewRecords { get; set; }
        public int ChangedRecords { get; set; }
        public int UnchangedRecords { get; set; }
        public int InvalidRecords { get; set; }
        public List<string> Tables { get; set; } = new List<string>();
        public List<string> Issues { get; set; } = new List<string>();
    }

    public static class ITEquipmentImportService
    {
        // Verified against the original Access file. These table names are not supplied by the upload.
        public static readonly string[] SourceTables = {
            "Desktop_Register", "Laptop_Register", "M_Media_Projector_Register", "Monitor_Register",
            "Printer_Register", "Scaner_Register", "Tab_Register", "UPS_Register", "Ladger_Page",
            "Repair_Job_Master", "Repair_Invoice_Page", "Repair_Out_Side", "Replaced_Item"
        };
        private static readonly Dictionary<string, string> Keys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            {"Desktop_Register","Department_Serial_No"},{"Laptop_Register","Department_Serial_No"},
            {"M_Media_Projector_Register","Department_Serial_No"},{"Monitor_Register","Department_Serial_No"},
            {"Printer_Register","Department_Serial_No"},{"Scaner_Register","Department_Serial_No"},
            {"Tab_Register","Department_Serial_No"},{"UPS_Register","Department_Serial_No"},
            {"Ladger_Page","Department_Serial_No"},{"Repair_Job_Master","Job_Number"},
            {"Repair_Invoice_Page","Job_Number"},{"Repair_Out_Side","Nav190_Reference"},
            {"Replaced_Item","Job_Number"}
        };
        private const long MaxUploadBytes = 750L * 1024 * 1024;

        public static string TemporaryDirectory
        {
            get { return Path.Combine(Path.GetTempPath(), "SLCG-Equipment-Imports"); }
        }

        public static string SaveUpload(System.Web.UI.WebControls.FileUpload upload)
        {
            if (upload == null || !upload.HasFile) throw new ArgumentException("Choose an Access database file.");
            if (!string.Equals(Path.GetExtension(upload.FileName), ".accdb", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Only .accdb files are accepted.");
            if (upload.PostedFile.ContentLength < 1024 || upload.PostedFile.ContentLength > MaxUploadBytes)
                throw new ArgumentException("The Access file must be between 1 KB and 750 MB.");
            Directory.CreateDirectory(TemporaryDirectory);
            CleanupExpiredUploads();
            var path = Path.Combine(TemporaryDirectory, Guid.NewGuid().ToString("N") + ".accdb");
            upload.SaveAs(path);
            try { ValidateFile(path); return path; }
            catch { DeleteTemporary(path); throw; }
        }

        public static void DeleteTemporary(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            var full = Path.GetFullPath(path);
            var root = Path.GetFullPath(TemporaryDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(full)) File.Delete(full);
        }

        private static void CleanupExpiredUploads()
        {
            foreach (var file in Directory.GetFiles(TemporaryDirectory, "*.accdb"))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < DateTime.UtcNow.AddDays(-1)) DeleteTemporary(file);
                }
                catch (IOException) { /* An active upload may still own this file. */ }
                catch (UnauthorizedAccessException) { /* Leave inaccessible files for server maintenance. */ }
            }
        }

        private static void ValidateFile(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var header = new byte[32];
                if (stream.Read(header, 0, header.Length) < header.Length ||
                    !Encoding.ASCII.GetString(header).Contains("Standard ACE DB"))
                    throw new ArgumentException("The uploaded file is not a supported Access database.");
            }
            using (var access = OpenAccess(path))
            {
                var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in access.GetSchema("Tables").Rows)
                    if (Convert.ToString(row["TABLE_TYPE"]) == "TABLE") found.Add(Convert.ToString(row["TABLE_NAME"]));
                foreach (var table in SourceTables)
                    if (!found.Contains(table)) throw new ArgumentException("The uploaded database is missing a required equipment table: " + table);
            }
        }

        private static OleDbConnection OpenAccess(string path)
        {
            var access = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + path + ";Mode=Read;");
            access.Open();
            return access;
        }

        private static IEnumerable<Dictionary<string, object>> Rows(OleDbConnection access, string table)
        {
            using (var command = new OleDbCommand("SELECT * FROM [" + table + "]", access))
            using (var reader = command.ExecuteReader(CommandBehavior.SequentialAccess))
            {
                while (reader.Read())
                {
                    var row = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < reader.FieldCount; i++)
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    yield return row;
                }
            }
        }

        private static string Value(Dictionary<string, object> row, string field)
        {
            object value;
            if (!row.TryGetValue(field, out value) || value == null) return null;
            var text = Convert.ToString(value, CultureInfo.InvariantCulture);
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private static string Xml(Dictionary<string, object> row)
        {
            var root = new XElement("row");
            foreach (var pair in row)
            {
                string value;
                if (pair.Value is DateTime) value = ((DateTime)pair.Value).ToString("o", CultureInfo.InvariantCulture);
                else if (pair.Value is byte[]) value = Convert.ToBase64String((byte[])pair.Value);
                else value = pair.Value == null ? null : Convert.ToString(pair.Value, CultureInfo.InvariantCulture);
                root.Add(new XElement("field", new XAttribute("name", pair.Key), value));
            }
            return root.ToString(SaveOptions.DisableFormatting);
        }

        private static byte[] Hash(string text)
        {
            using (var sha = SHA256.Create()) return sha.ComputeHash(Encoding.UTF8.GetBytes(text));
        }

        private static string Signature(byte[] hash) { return Convert.ToBase64String(hash); }

        private static Dictionary<string, string> ExistingHashes()
        {
            var hashes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var connection = ITEquipmentService.Open())
            using (var command = new SqlCommand("SELECT SourceTable,SourceKey,PayloadHash FROM dbo.ITEquipmentLegacyRow", connection))
            using (var reader = command.ExecuteReader())
                while (reader.Read()) hashes[reader.GetString(0) + "\u001f" + reader.GetString(1)] = Signature((byte[])reader[2]);
            return hashes;
        }

        public static ITEquipmentImportPreview Preview(string path)
        {
            ValidateFile(path);
            var result = new ITEquipmentImportPreview();
            var hashes = ExistingHashes();
            using (var access = OpenAccess(path))
            {
                foreach (var table in SourceTables)
                {
                    int count = 0;
                    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var row in Rows(access, table))
                    {
                        count++; result.Examined++;
                        var key = Value(row, Keys[table]);
                        if (string.IsNullOrEmpty(key) || !seen.Add(key))
                        {
                            result.InvalidRecords++;
                            if (result.Issues.Count < 30) result.Issues.Add(table + " row " + count + ": missing or duplicate key");
                            continue;
                        }
                        var xml = Xml(row);
                        string existing;
                        if (!hashes.TryGetValue(table + "\u001f" + key, out existing)) result.NewRecords++;
                        else if (existing == Signature(Hash(xml))) result.UnchangedRecords++;
                        else result.ChangedRecords++;
                    }
                    result.Tables.Add(table + ": " + count.ToString(CultureInfo.InvariantCulture));
                }
            }
            return result;
        }

        public static long Import(string path, string uploadedName, long fileSize)
        {
            if (!ITEquipmentService.CanImport()) throw new UnauthorizedAccessException("Import permission is required.");
            ValidateFile(path);
            long batchId;
            using (var connection = ITEquipmentService.Open())
            using (var command = new SqlCommand(@"INSERT INTO dbo.ITEquipmentImportBatch(UploadedFileName,FileSizeBytes,UploadedBy,StartedUtc,Status)
VALUES(@name,@size,@actor,SYSUTCDATETIME(),'Running'); SELECT CAST(SCOPE_IDENTITY() AS bigint);", connection))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@name",SqlDbType.NVarChar,Path.GetFileName(uploadedName),260),
                    ITEquipmentService.P("@size",SqlDbType.BigInt,fileSize),ITEquipmentService.P("@actor",SqlDbType.NVarChar,ITEquipmentService.Actor,100) });
                batchId = (long)command.ExecuteScalar();
            }
            try
            {
                using (var connection = ITEquipmentService.Open())
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (var access = OpenAccess(path))
                {
                    try
                    {
                        using (var lockCommand = new SqlCommand("DECLARE @result int; EXEC @result=sp_getapplock @Resource='ITEquipmentImport',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=0; SELECT @result", connection, transaction))
                            if ((int)lockCommand.ExecuteScalar() < 0) throw new InvalidOperationException("Another equipment import is running.");
                        int examined = 0, invalid = 0;
                        foreach (var table in SourceTables)
                        {
                            var stage = StageTable();
                            int ordinal = 0;
                            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            foreach (var row in Rows(access, table))
                            {
                                ordinal++; examined++;
                                var key = Value(row, Keys[table]);
                                if (string.IsNullOrEmpty(key) || !seen.Add(key))
                                {
                                    invalid++;
                                    Issue(connection,transaction,batchId,table,key,"Skipped", "Missing or duplicate source key at row " + ordinal);
                                    key = "__invalid_row_" + ordinal.ToString(CultureInfo.InvariantCulture);
                                }
                                var xml = Xml(row);
                                stage.Rows.Add(batchId,table,key,xml,Hash(xml));
                                if (stage.Rows.Count >= 100) { BulkStage(connection,transaction,stage); stage.Clear(); }
                            }
                            if (stage.Rows.Count > 0) BulkStage(connection,transaction,stage);
                        }
                        int inserted, updated, unchanged;
                        using (var command = new SqlCommand(@"SELECT
SUM(CASE WHEN l.LegacyRowID IS NULL THEN 1 ELSE 0 END),
SUM(CASE WHEN l.LegacyRowID IS NOT NULL AND l.PayloadHash <> s.PayloadHash THEN 1 ELSE 0 END),
SUM(CASE WHEN l.LegacyRowID IS NOT NULL AND l.PayloadHash = s.PayloadHash THEN 1 ELSE 0 END)
FROM dbo.ITEquipmentLegacyStage s LEFT JOIN dbo.ITEquipmentLegacyRow l ON l.SourceTable=s.SourceTable AND l.SourceKey=s.SourceKey WHERE s.BatchID=@batch",connection,transaction))
                        {
                            command.Parameters.Add(ITEquipmentService.P("@batch",SqlDbType.BigInt,batchId));
                            using (var reader = command.ExecuteReader())
                            {
                                reader.Read(); inserted = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                                updated = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                                unchanged = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                            }
                        }
                        using (var command = new SqlCommand(@"UPDATE l SET PayloadXml=s.PayloadXml,PayloadHash=s.PayloadHash,
LastImportBatchID=@batch,ImportedUtc=SYSUTCDATETIME()
FROM dbo.ITEquipmentLegacyRow l JOIN dbo.ITEquipmentLegacyStage s ON s.SourceTable=l.SourceTable AND s.SourceKey=l.SourceKey
WHERE s.BatchID=@batch AND l.PayloadHash<>s.PayloadHash;
INSERT INTO dbo.ITEquipmentLegacyRow(SourceTable,SourceKey,PayloadXml,PayloadHash,LastImportBatchID)
SELECT s.SourceTable,s.SourceKey,s.PayloadXml,s.PayloadHash,@batch FROM dbo.ITEquipmentLegacyStage s
LEFT JOIN dbo.ITEquipmentLegacyRow l ON l.SourceTable=s.SourceTable AND l.SourceKey=s.SourceKey
WHERE s.BatchID=@batch AND l.LegacyRowID IS NULL;",connection,transaction))
                        {
                            command.Parameters.Add(ITEquipmentService.P("@batch",SqlDbType.BigInt,batchId)); command.ExecuteNonQuery();
                        }
                        foreach (var table in SourceTables.Take(8))
                            foreach (var row in Rows(access,table)) UpsertAsset(connection,transaction,batchId,table,row);
                        foreach (var row in Rows(access,"Ladger_Page")) UpsertLedger(connection,transaction,batchId,row);
                        foreach (var row in Rows(access,"Repair_Job_Master")) UpsertRepair(connection,transaction,batchId,row);
                        foreach (var row in Rows(access,"Repair_Out_Side")) AddOutsideRepair(connection,transaction,row);
                        foreach (var row in Rows(access,"Repair_Invoice_Page")) AddInvoice(connection,transaction,row);
                        foreach (var row in Rows(access,"Replaced_Item")) AddReplacedItems(connection,transaction,row);
                        using (var command = new SqlCommand(@"UPDATE dbo.ITEquipmentImportBatch SET Status='Completed',CompletedUtc=SYSUTCDATETIME(),
Examined=@examined,Inserted=@inserted,Updated=@updated,Unchanged=@unchanged,Skipped=@skipped,
Summary='Imported all verified Access tables. Source rows retained; manual SQL changes preserved.' WHERE BatchID=@batch;
DELETE FROM dbo.ITEquipmentLegacyStage WHERE BatchID=@batch;",connection,transaction))
                        {
                            command.Parameters.AddRange(new[] { ITEquipmentService.P("@examined",SqlDbType.Int,examined),
                                ITEquipmentService.P("@inserted",SqlDbType.Int,inserted),ITEquipmentService.P("@updated",SqlDbType.Int,updated),
                                ITEquipmentService.P("@unchanged",SqlDbType.Int,unchanged),ITEquipmentService.P("@skipped",SqlDbType.Int,invalid),
                                ITEquipmentService.P("@batch",SqlDbType.BigInt,batchId) });
                            command.ExecuteNonQuery();
                        }
                        ITEquipmentService.Audit(connection,transaction,null,batchId,"Access import completed","Examined " + examined + " source rows.");
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
                return batchId;
            }
            catch (Exception error)
            {
                using (var connection = ITEquipmentService.Open())
                using (var command = new SqlCommand("UPDATE dbo.ITEquipmentImportBatch SET Status='Failed',CompletedUtc=SYSUTCDATETIME(),Failed=1,Summary=@message WHERE BatchID=@batch",connection))
                {
                    command.Parameters.AddRange(new[] { ITEquipmentService.P("@message",SqlDbType.NVarChar,error.Message),ITEquipmentService.P("@batch",SqlDbType.BigInt,batchId) });
                    command.ExecuteNonQuery();
                }
                throw;
            }
        }

        private static DataTable StageTable()
        {
            var table = new DataTable();
            table.Columns.Add("BatchID",typeof(long)); table.Columns.Add("SourceTable",typeof(string));
            table.Columns.Add("SourceKey",typeof(string)); table.Columns.Add("PayloadXml",typeof(string));
            table.Columns.Add("PayloadHash",typeof(byte[])); return table;
        }

        private static void BulkStage(SqlConnection connection, SqlTransaction transaction, DataTable table)
        {
            using (var bulk = new SqlBulkCopy(connection,SqlBulkCopyOptions.Default,transaction))
            {
                bulk.DestinationTableName = "dbo.ITEquipmentLegacyStage";
                bulk.BatchSize = 100;
                foreach (DataColumn column in table.Columns) bulk.ColumnMappings.Add(column.ColumnName,column.ColumnName);
                bulk.WriteToServer(table);
            }
        }

        private static void Issue(SqlConnection connection, SqlTransaction transaction, long batch, string table, string key, string severity, string message)
        {
            using (var command = new SqlCommand("INSERT INTO dbo.ITEquipmentImportIssue(BatchID,SourceTable,SourceKey,Severity,Message) VALUES(@batch,@table,@key,@severity,@message)",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@batch",SqlDbType.BigInt,batch),
                    ITEquipmentService.P("@table",SqlDbType.NVarChar,table,100),ITEquipmentService.P("@key",SqlDbType.NVarChar,key,150),
                    ITEquipmentService.P("@severity",SqlDbType.NVarChar,severity,20),ITEquipmentService.P("@message",SqlDbType.NVarChar,message,2000) });
                command.ExecuteNonQuery();
            }
        }

        private static void UpsertAsset(SqlConnection connection, SqlTransaction transaction, long batch, string table, Dictionary<string, object> row)
        {
            var serial = Value(row,"Department_Serial_No");
            if (string.IsNullOrEmpty(serial)) return;
            var category = table.Replace("_Register", "").Replace("M_Media_", "Multimedia ").Replace("Scaner", "Scanner").Replace("Tab", "Tablet");
            var cost = ITEquipmentService.Money(Value(row,"Purchased_Cost"));
            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.ITEquipmentAsset WITH (UPDLOCK,HOLDLOCK) WHERE DepartmentSerialNo=@serial)
BEGIN
 IF EXISTS (SELECT 1 FROM dbo.ITEquipmentAsset WHERE DepartmentSerialNo=@serial AND LastManualUpdateUtc IS NOT NULL)
  SELECT 0;
 ELSE
 BEGIN
  UPDATE dbo.ITEquipmentAsset SET Category=@category,
   EquipmentName=COALESCE(@equipment,EquipmentName),Brand=COALESCE(@brand,Brand),Model=COALESCE(@model,Model),
   SerialNumber=COALESCE(@serialNumber,SerialNumber),PurchaseDate=COALESCE(@date,PurchaseDate),
   PurchasedFrom=COALESCE(@from,PurchasedFrom),PurchaseDocument=COALESCE(@document,PurchaseDocument),
   PurchaseCost=COALESCE(@cost,PurchaseCost),WarrantyText=COALESCE(@warranty,WarrantyText),
   Remarks=COALESCE(@remarks,Remarks),SpecificationsXml=@xml,SourceTable=@table,SourceKey=@serial,
   LastImportBatchID=@batch,UpdatedUtc=SYSUTCDATETIME() WHERE DepartmentSerialNo=@serial;
  SELECT 1;
 END
END
ELSE
BEGIN
 INSERT INTO dbo.ITEquipmentAsset(DepartmentSerialNo,Category,EquipmentName,Brand,Model,SerialNumber,PurchaseDate,
 PurchasedFrom,PurchaseDocument,PurchaseCost,WarrantyText,Remarks,SpecificationsXml,SourceTable,SourceKey,LastImportBatchID)
 VALUES(@serial,@category,@equipment,@brand,@model,@serialNumber,@date,@from,@document,@cost,@warranty,@remarks,@xml,@table,@serial,@batch);
 SELECT 1;
END",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@serial",SqlDbType.NVarChar,serial,100),
                    ITEquipmentService.P("@category",SqlDbType.NVarChar,category,60),
                    ITEquipmentService.P("@equipment",SqlDbType.NVarChar,Value(row,"Equipment"),150),
                    ITEquipmentService.P("@brand",SqlDbType.NVarChar,Value(row,"Brand"),150),
                    ITEquipmentService.P("@model",SqlDbType.NVarChar,Value(row,"Model"),150),
                    ITEquipmentService.P("@serialNumber",SqlDbType.NVarChar,Value(row,"Serial_Number") ?? Value(row,"IMEI_Number"),150),
                    ITEquipmentService.P("@date",SqlDbType.Date,ITEquipmentService.Date(Value(row,"Purchased_Donation_Date"))),
                    ITEquipmentService.P("@from",SqlDbType.NVarChar,Value(row,"Purchased_From"),250),
                    ITEquipmentService.P("@document",SqlDbType.NVarChar,Value(row,"Purchased_Document"),500),
                    ITEquipmentService.P("@cost",SqlDbType.Decimal,cost),
                    ITEquipmentService.P("@warranty",SqlDbType.NVarChar,Value(row,"Warranty"),250),
                    ITEquipmentService.P("@remarks",SqlDbType.NVarChar,Value(row,"Remarks")),
                    ITEquipmentService.P("@xml",SqlDbType.Xml,Xml(row)),
                    ITEquipmentService.P("@table",SqlDbType.NVarChar,table,100),
                    ITEquipmentService.P("@batch",SqlDbType.BigInt,batch) });
                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    Issue(connection,transaction,batch,table,serial,"Skipped","Operational asset was changed in SQL; Access values retained in source snapshot.");
            }
        }

        private static void UpsertLedger(SqlConnection connection, SqlTransaction transaction, long batch, Dictionary<string, object> row)
        {
            var serial = Value(row,"Department_Serial_No"); if (string.IsNullOrEmpty(serial)) return;
            var location = Value(row,"User_Base"); var user = Value(row,"End_User");
            var state = Value(row,"Present_Status");
            var activeRepair = state != null && (state.IndexOf("repair",StringComparison.OrdinalIgnoreCase) >= 0 ||
                state.IndexOf("G47",StringComparison.OrdinalIgnoreCase) >= 0 ||
                state.IndexOf("G 47",StringComparison.OrdinalIgnoreCase) >= 0 ||
                state.IndexOf("pending",StringComparison.OrdinalIgnoreCase) >= 0 ||
                state.IndexOf("work shop",StringComparison.OrdinalIgnoreCase) >= 0);
            var status = activeRepair ? "Under Repair" :
                !string.IsNullOrWhiteSpace(user) ? "Allocated" : "Available";
            using (var command = new SqlCommand(@"UPDATE dbo.ITEquipmentAsset SET LedgerNumber=COALESCE(@ledger,LedgerNumber),
CurrentBase=COALESCE(@base,CurrentBase),CurrentEndUser=COALESCE(@user,CurrentEndUser),
CurrentCondition=COALESCE(@condition,CurrentCondition),Status=@status,UpdatedUtc=SYSUTCDATETIME()
WHERE DepartmentSerialNo=@serial AND LastManualUpdateUtc IS NULL;
SELECT @@ROWCOUNT;",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@serial",SqlDbType.NVarChar,serial,100),
                    ITEquipmentService.P("@ledger",SqlDbType.NVarChar,Value(row,"Ledger_Number"),100),
                    ITEquipmentService.P("@base",SqlDbType.NVarChar,location,150),
                    ITEquipmentService.P("@user",SqlDbType.NVarChar,user,250),
                    ITEquipmentService.P("@condition",SqlDbType.NVarChar,state,100),
                    ITEquipmentService.P("@status",SqlDbType.NVarChar,status,40) });
                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    Issue(connection,transaction,batch,"Ladger_Page",serial,"Skipped","No matching asset or SQL-managed assignment; source row retained.");
                else if (!string.IsNullOrWhiteSpace(location) || !string.IsNullOrWhiteSpace(user))
                {
                    using (var snapshot = new SqlCommand(@"INSERT INTO dbo.ITEquipmentMovement
(AssetID,MovementType,ToBase,ToEndUser,ConditionOnMovement,Reason,ReferenceNumber,PerformedBy)
SELECT AssetID,'Legacy assignment',@base,@user,@condition,
'Access ledger snapshot; original allocation date unavailable',@ledger,@actor
FROM dbo.ITEquipmentAsset a WHERE a.DepartmentSerialNo=@serial
AND NOT EXISTS(SELECT 1 FROM dbo.ITEquipmentMovement m WHERE m.AssetID=a.AssetID AND m.MovementType='Legacy assignment')",connection,transaction))
                    {
                        snapshot.Parameters.AddRange(new[] { ITEquipmentService.P("@base",SqlDbType.NVarChar,location,150),
                            ITEquipmentService.P("@user",SqlDbType.NVarChar,user,250),
                            ITEquipmentService.P("@condition",SqlDbType.NVarChar,state,100),
                            ITEquipmentService.P("@ledger",SqlDbType.NVarChar,Value(row,"Ledger_Number"),150),
                            ITEquipmentService.P("@actor",SqlDbType.NVarChar,ITEquipmentService.Actor,100),
                            ITEquipmentService.P("@serial",SqlDbType.NVarChar,serial,100) });
                        snapshot.ExecuteNonQuery();
                    }
                }
            }
        }

        private static void UpsertRepair(SqlConnection connection, SqlTransaction transaction, long batch, Dictionary<string, object> row)
        {
            var job = Value(row,"Job_Number"); if (string.IsNullOrEmpty(job)) return;
            using (var command = new SqlCommand(@"DECLARE @asset int=(SELECT AssetID FROM dbo.ITEquipmentAsset WHERE DepartmentSerialNo=@serial);
IF EXISTS(SELECT 1 FROM dbo.ITEquipmentRepair WITH(UPDLOCK,HOLDLOCK) WHERE JobNumber=@job)
BEGIN
 UPDATE dbo.ITEquipmentRepair SET AssetID=COALESCE(@asset,AssetID),ReportedUtc=COALESCE(@date,ReportedUtc),
 Defect=COALESCE(@defect,Defect),ActionTaken=COALESCE(@action,ActionTaken),
 G47Action=COALESCE(@g47,G47Action),G47Recommendation=COALESCE(@recommendation,G47Recommendation),
 SourcePayloadXml=@xml,LastImportBatchID=@batch
 WHERE JobNumber=@job AND LastManualUpdateUtc IS NULL;
END
ELSE INSERT INTO dbo.ITEquipmentRepair(AssetID,JobNumber,ReportedUtc,Defect,ActionTaken,G47Action,G47Recommendation,SourcePayloadXml,LastImportBatchID)
VALUES(@asset,@job,@date,@defect,@action,@g47,@recommendation,@xml,@batch);",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@serial",SqlDbType.NVarChar,Value(row,"Department_Serial_No"),100),
                    ITEquipmentService.P("@job",SqlDbType.NVarChar,job,100),
                    ITEquipmentService.P("@date",SqlDbType.DateTime2,ITEquipmentService.Date(Value(row,"Date"))),
                    ITEquipmentService.P("@defect",SqlDbType.NVarChar,Value(row,"Description_of_Defect")),
                    ITEquipmentService.P("@action",SqlDbType.NVarChar,Value(row,"Get_Action")),
                    ITEquipmentService.P("@g47",SqlDbType.NVarChar,Value(row,"G47_Action_Attention")),
                    ITEquipmentService.P("@recommendation",SqlDbType.NVarChar,Value(row,"Recommend_to_G47_Action")),
                    ITEquipmentService.P("@xml",SqlDbType.Xml,Xml(row)),ITEquipmentService.P("@batch",SqlDbType.BigInt,batch) });
                command.ExecuteNonQuery();
            }
        }

        private static void AddOutsideRepair(SqlConnection connection, SqlTransaction transaction, Dictionary<string, object> row)
        {
            using (var command = new SqlCommand(@"UPDATE dbo.ITEquipmentRepair SET OutsideReference=COALESCE(@reference,OutsideReference),
Supplier=COALESCE(@supplier,Supplier),EstimatedCost=COALESCE(@cost,EstimatedCost),Status='Outside Repair'
WHERE JobNumber=@job AND LastManualUpdateUtc IS NULL",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@job",SqlDbType.NVarChar,Value(row,"Job_Number"),100),
                    ITEquipmentService.P("@reference",SqlDbType.NVarChar,Value(row,"Nav190_Reference"),100),
                    ITEquipmentService.P("@supplier",SqlDbType.NVarChar,Value(row,"Local_Agent_Supplier"),250),
                    ITEquipmentService.P("@cost",SqlDbType.Decimal,ITEquipmentService.Money(Value(row,"Intial_Cost"))) });
                command.ExecuteNonQuery();
            }
        }

        private static void AddInvoice(SqlConnection connection, SqlTransaction transaction, Dictionary<string, object> row)
        {
            using (var command = new SqlCommand(@"UPDATE dbo.ITEquipmentRepair SET InvoiceDetails=@xml,
Supplier=COALESCE(@supplier,Supplier) WHERE JobNumber=@job AND LastManualUpdateUtc IS NULL",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@job",SqlDbType.NVarChar,Value(row,"Job_Number"),100),
                    ITEquipmentService.P("@xml",SqlDbType.NVarChar,Xml(row)),
                    ITEquipmentService.P("@supplier",SqlDbType.NVarChar,Value(row,"Out_Side_Repair_Supplier"),250) });
                command.ExecuteNonQuery();
            }
        }

        private static void AddReplacedItems(SqlConnection connection, SqlTransaction transaction, Dictionary<string, object> row)
        {
            using (var command = new SqlCommand("UPDATE dbo.ITEquipmentRepair SET ReplacedItemsXml=@xml WHERE JobNumber=@job AND LastManualUpdateUtc IS NULL",connection,transaction))
            {
                command.Parameters.AddRange(new[] { ITEquipmentService.P("@job",SqlDbType.NVarChar,Value(row,"Job_Number"),100),
                    ITEquipmentService.P("@xml",SqlDbType.Xml,Xml(row)) }); command.ExecuteNonQuery();
            }
        }
    }
}
