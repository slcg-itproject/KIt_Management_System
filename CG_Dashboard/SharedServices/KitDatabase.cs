using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

namespace CG_Dashboard
{
    // Kit Management data uses its own dedicated KitManagementDB connection.
    // Identity and permissions remain on CGDash.
    public static class KitDatabase
    {
        private static readonly object SchemaLock = new object();
        private static bool schemaVerified;

        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["KitManagement"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                    throw new ConfigurationErrorsException("The KitManagement database connection must be configured.");

                var kit = new SqlConnectionStringBuilder(setting.ConnectionString);
                var identity = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString);
                if (!string.Equals(kit.InitialCatalog, "KitManagementDB", StringComparison.OrdinalIgnoreCase) ||
                    (string.Equals(kit.DataSource, identity.DataSource, StringComparison.OrdinalIgnoreCase) &&
                     string.Equals(kit.InitialCatalog, identity.InitialCatalog, StringComparison.OrdinalIgnoreCase)))
                    throw new ConfigurationErrorsException("Kit Management data must use the dedicated KitManagementDB database.");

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

        public static void EnsureSchema()
        {
            lock (SchemaLock)
            {
                if (schemaVerified) return;
                using (var connection = CreateConnection())
                using (var command = new SqlCommand(@"
SELECT CASE WHEN COUNT(*) = 14
    AND COL_LENGTH('dbo.Kit_Items', 'ItemCode') IS NOT NULL
    AND COL_LENGTH('dbo.Kit_Item_Entitlements', 'PersonnelCategory') IS NOT NULL
    AND COL_LENGTH('dbo.Kit_Oncharge_Headers', 'EntryToken') IS NOT NULL
    AND COL_LENGTH('dbo.Kit_Stock_Balances', 'QuantityOnHand') IS NOT NULL
    THEN 1 ELSE 0 END
FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN
('Kit_Categories','Kit_Size_Groups','Kit_Sources','Kit_Units','Kit_Replacement_Rules',
 'Kit_Personnel_Groups','Kit_Rank_Notes','Kit_Items','Kit_Item_Entitlements',
 'Kit_Stock_Balances','Kit_Oncharge_Headers','Kit_Oncharge_Items','Kit_Stock_Ledger','Kit_Audit_Log')", connection))
                {
                    connection.Open();
                    if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                        throw new InvalidOperationException("Deploy the KitManagementDB schema before starting this application.");
                }
                schemaVerified = true;
            }
        }
    }
}
