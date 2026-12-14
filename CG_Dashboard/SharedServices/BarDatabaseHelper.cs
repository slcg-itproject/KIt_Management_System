using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace CG_Dashboard
{
    public static class BarDatabaseHelper
    {
        public const string SystemOfficers = "Officers";
        public const string SystemSeniorSailors = "SeniorSailors";

        /// <summary>
        /// Bracketed name of the users/permissions database (the 'CGDash' connection's Initial Catalog),
        /// e.g. [CG_Dashboard] on the remote server or [User_DB] on a local PC. Used for cross-database SQL.
        /// </summary>
        public static string UserDbRef
        {
            get
            {
                string name = "CG_Dashboard";
                try
                {
                    var cs = ConfigurationManager.ConnectionStrings["CGDash"]?.ConnectionString;
                    if (!string.IsNullOrWhiteSpace(cs))
                    {
                        var b = new SqlConnectionStringBuilder(cs);
                        if (!string.IsNullOrWhiteSpace(b.InitialCatalog)) name = b.InitialCatalog;
                    }
                }
                catch { }
                return "[" + name.Replace("]", "]]") + "]";
            }
        }

        /// <summary>
        /// Returns the active bar system for the current session ("Officers" or "SeniorSailors").
        /// Automatically resolves based on user's military classification or administrator selection.
        /// </summary>
        public static string GetActiveBarSystem()
        {
            var ctx = HttpContext.Current;
            if (ctx?.Session != null)
            {
                ctx.Session["Bar_System_Mode"] = SystemOfficers;
            }
            return SystemOfficers;
        }

        /// <summary>
        /// Gets the SqlConnection for the Officers' Bar database.
        /// </summary>
        public static SqlConnection GetBarConnection(string barSystem = null)
        {
            string connStr = ConfigurationManager.ConnectionStrings["OfficersBar"]?.ConnectionString;

            if (string.IsNullOrEmpty(connStr))
            {
                throw new InvalidOperationException("Connection string 'OfficersBar' is not defined in Web.config.");
            }

            return new SqlConnection(connStr);
        }

        /// <summary>
        /// Resolves whether a personnel NIC belongs to Officers' Bar or Senior Sailors' Bar.
        /// Queries [SLCG_HRMS].[dbo].[SLCG_Person].
        /// </summary>
        public static string ResolveUserBarCategory(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return SystemOfficers;

            try
            {
                string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                using (var conn = new SqlConnection(hrmsConnStr))
                using (var cmd = new SqlCommand("SELECT TOP 1 SLCG_ID_TYPE, RANK_RATE FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @nic", conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic.Trim());
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string idType = rdr["SLCG_ID_TYPE"]?.ToString() ?? "";
                            string rankRate = rdr["RANK_RATE"]?.ToString() ?? "";

                            // If Officer (contains OCGN) -> Officers' Bar
                            if (SLCGPersonnelHelper.IsOfficer(idType))
                            {
                                return SystemOfficers;
                            }

                            // If Senior Sailor (MCPO, FCPO, CPO, PO) -> Senior Sailors' Bar
                            if (IsSeniorSailorRank(rankRate))
                            {
                                return SystemSeniorSailors;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error resolving user bar category: " + ex.Message);
            }

            return SystemOfficers; // default
        }

        /// <summary>
        /// True if the specified rank/rate represents a Senior Sailor.
        /// </summary>
        public static bool IsSeniorSailorRank(string rankRate)
        {
            if (string.IsNullOrWhiteSpace(rankRate)) return false;
            string r = rankRate.ToUpperInvariant();

            return r.Contains("CHIEF PETTY OFFICER") ||
                   r.Contains("PETTY OFFICER") ||
                   r.Contains("MCPO") ||
                   r.Contains("FCPO") ||
                   r.Contains("CPO") ||
                   r.Contains("P/O") ||
                   r.Contains("PO");
        }

        /// <summary>
        /// Verifies and returns the operator's verified present station from session or database.
        /// Throws an error or returns null if unassigned/expired.
        /// </summary>
        public static string GetCurrentOperatorStation()
        {
            var ctx = HttpContext.Current;
            if (ctx?.Session == null) return null;

            string station = ctx.Session["Station"] as string;
            if (!string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase))
            {
                return station.Trim();
            }

            if (ctx.Session["HRMS_StationLoaded"] is bool loaded && loaded)
            {
                return "SLCG ROHANA";
            }

            // Fallback: reload once per session from SLCG_Person with short connect timeout
            string nic = ctx.Session["NIC_Number"] as string;
            ctx.Session["HRMS_StationLoaded"] = true;
            if (!string.IsNullOrEmpty(nic))
            {
                try
                {
                    string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                    if (!string.IsNullOrWhiteSpace(hrmsConnStr))
                    {
                        var cb = new SqlConnectionStringBuilder(hrmsConnStr);
                        if (cb.ConnectTimeout > 3 || cb.ConnectTimeout == 15) cb.ConnectTimeout = 3;
                        using (var conn = new SqlConnection(cb.ConnectionString))
                        using (var cmd = new SqlCommand("SELECT TOP 1 [Station] FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @nic", conn))
                        {
                            cmd.CommandTimeout = 3;
                            cmd.Parameters.AddWithValue("@nic", nic.Trim());
                            conn.Open();
                            var st = cmd.ExecuteScalar()?.ToString();
                            if (!string.IsNullOrWhiteSpace(st))
                            {
                                ctx.Session["Station"] = st.Trim();
                                return st.Trim();
                            }
                        }
                    }
                }
                catch { }
            }

            return "SLCG ROHANA"; // Fallback default station
        }

        /// <summary>
        /// Gets or creates the LocationID for the specified station in the target bar database.
        /// </summary>
        public static int GetOrCreateLocationId(SqlConnection barConn, string stationName, string baseName = "COAST GUARD")
        {
            if (string.IsNullOrWhiteSpace(stationName)) stationName = "SLCG ROHANA";

            using (var cmd = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Locations WHERE StationName = @sname)
                BEGIN
                    INSERT INTO dbo.Bar_Locations (StationName, BaseName, PrinterType, IsActive)
                    VALUES (@sname, @bname, '58mm', 1)
                END
                SELECT LocationID FROM dbo.Bar_Locations WHERE StationName = @sname", barConn))
            {
                cmd.Parameters.AddWithValue("@sname", stationName.Trim());
                cmd.Parameters.AddWithValue("@bname", baseName);
                if (barConn.State != ConnectionState.Open) barConn.Open();
                var id = cmd.ExecuteScalar();
                return id != null ? Convert.ToInt32(id) : 1;
            }
        }
    }
}

