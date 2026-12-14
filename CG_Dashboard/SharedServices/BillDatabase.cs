using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

namespace CG_Dashboard
{
    // Bill data has its own connection. Identity and permissions continue to use
    // CGDash; never fall back to it when the bill connection is unavailable.
    public static class BillDatabase
    {
        private static readonly object SchemaLock = new object();
        private static bool schemaVerified;

        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["BillManagement"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                    throw new ConfigurationErrorsException("The BillManagement database connection must be configured.");
                var bill = new SqlConnectionStringBuilder(setting.ConnectionString);
                var identity = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString);
                if (!string.Equals(bill.InitialCatalog, "BillManagementDB", StringComparison.OrdinalIgnoreCase) ||
                    (string.Equals(bill.DataSource, identity.DataSource, StringComparison.OrdinalIgnoreCase) &&
                     string.Equals(bill.InitialCatalog, identity.InitialCatalog, StringComparison.OrdinalIgnoreCase)))
                    throw new ConfigurationErrorsException("Bill data must use the dedicated BillManagementDB database.");
                return setting.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            var actor = session == null ? "deployment" : Convert.ToString(session["Login_ID"] ?? session["NIC_Number"] ?? "unknown");
            var context = Encoding.Unicode.GetBytes(actor.Substring(0, Math.Min(actor.Length, 64)));
            connection.StateChange += (sender, args) =>
            {
                if (args.CurrentState != ConnectionState.Open) return;
                using (var command = new SqlCommand("SET CONTEXT_INFO @actor", connection))
                {
                    command.Parameters.Add("@actor", SqlDbType.VarBinary, 128).Value = context;
                    command.ExecuteNonQuery();
                }
            };
            return connection;
        }

        public static DataTable QuerySharedUsers(string sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.AddRange(parameters);
                var result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        // Schema deployment belongs to the installer, not to page requests.
        public static void EnsureSchema()
        {
            lock (SchemaLock)
            {
                if (schemaVerified) return;
                using (var connection = CreateConnection())
                using (var command = new SqlCommand(@"
SELECT CASE WHEN COUNT(*) = 12
    AND COL_LENGTH('dbo.Bill_Payment_Headers', 'EntryToken') IS NOT NULL
    AND COL_LENGTH('dbo.Bill_Payment_Headers', 'CurrentApprovalLevel') IS NOT NULL
    AND COL_LENGTH('dbo.Bill_Payment_Headers', 'TotalApprovalLevels') IS NOT NULL
    AND COL_LENGTH('dbo.Bill_Designated_Officers', 'ApprovalLevel') IS NOT NULL
    AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Bill_Payment_Headers') AND name='UX_Bill_Payment_EntryToken' AND is_unique=1)
    THEN 1 ELSE 0 END
FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN
('Bill_Types','Bill_SubCategories','Bill_Locations','Bill_Type_Locations','Bill_Registrations',
 'Bill_Custom_Users','Bill_Designated_Officers','Bill_Approval_Config','Bill_Payment_Headers','Bill_Payment_Items','Bill_Payment_Approval_Steps','Bill_Audit_Log')", connection))
                {
                    connection.Open();
                    if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                        throw new InvalidOperationException("Deploy the BillManagementDB schema before starting this application.");
                }
                schemaVerified = true;
            }
        }
    }
}
