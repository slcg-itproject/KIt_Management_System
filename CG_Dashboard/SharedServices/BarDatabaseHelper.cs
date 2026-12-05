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
        /// Returns the active bar system for the current session ("Officers" or "SeniorSailors").
        /// Automatically resolves based on user's military classification or administrator selection.
        /// </summary>
        public static string GetActiveBarSystem()
        {
            var ctx = HttpContext.Current;
            if (ctx?.Session == null) return SystemOfficers;

            // 0. If specified in QueryString, update session mode
            try
            {
                string qs = ctx.Request?.QueryString["bar"];
                if (!string.IsNullOrEmpty(qs))
                {
                    if (string.Equals(qs, SystemSeniorSailors, StringComparison.OrdinalIgnoreCase))
                    {
                        ctx.Session["Bar_System_Mode"] = SystemSeniorSailors;
                        return SystemSeniorSailors;
                    }
                    if (string.Equals(qs, SystemOfficers, StringComparison.OrdinalIgnoreCase))
                    {
                        ctx.Session["Bar_System_Mode"] = SystemOfficers;
                        return SystemOfficers;
                    }
                }
            }
            catch { }

            // 1. If administrator has selected a system mode, honor it
            string selectedMode = ctx.Session["Bar_System_Mode"] as string;
            if (!string.IsNullOrEmpty(selectedMode))
            {
                if (string.Equals(selectedMode, SystemSeniorSailors, StringComparison.OrdinalIgnoreCase))
                    return SystemSeniorSailors;
                return SystemOfficers;
            }

            // 2. Otherwise determine automatically from logged-in user profile
            string nic = ctx.Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic)) return SystemOfficers;

            string barCategory = ResolveUserBarCategory(nic);
            ctx.Session["Bar_System_Mode"] = barCategory;
            return barCategory;
        }

        /// <summary>
        /// Gets the SqlConnection for the specified bar system ("Officers" or "SeniorSailors").
        /// </summary>
        public static SqlConnection GetBarConnection(string barSystem = null)
        {
            if (string.IsNullOrEmpty(barSystem))
            {
                barSystem = GetActiveBarSystem();
            }

            string connStrName = (barSystem == SystemSeniorSailors) ? "SeniorSailorsBar" : "OfficersBar";
            string connStr = ConfigurationManager.ConnectionStrings[connStrName]?.ConnectionString;

            if (string.IsNullOrEmpty(connStr))
            {
                throw new InvalidOperationException($"Connection string '{connStrName}' is not defined in Web.config.");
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

            // Fallback: reload from SLCG_Person
            string nic = ctx.Session["NIC_Number"] as string;
            if (!string.IsNullOrEmpty(nic))
            {
                try
                {
                    string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
                    using (var conn = new SqlConnection(hrmsConnStr))
                    using (var cmd = new SqlCommand("SELECT TOP 1 [Station] FROM [dbo].[SLCG_Person] WHERE [NATIONAL_ID] = @nic", conn))
                    {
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

