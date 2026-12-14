using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace CG_Dashboard
{
    /// <summary>
    /// Searches SLCG_HRMS personnel for the Bill Registration End User picker.
    /// </summary>
    public sealed class BillHrSearch : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session == null ||
                string.IsNullOrWhiteSpace(Convert.ToString(context.Session["NIC_Number"])) ||
                !AccessControlService.HasAccess("Bill_Register.aspx"))
            {
                context.Response.StatusCode = 403;
                return;
            }

            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();

            string term = (context.Request.QueryString["q"] ?? string.Empty).Trim();
            if (term.Length > 100)
                term = term.Substring(0, 100);

            var serializer = new JavaScriptSerializer();
            if (string.IsNullOrWhiteSpace(term))
            {
                context.Response.Write(serializer.Serialize(new { ok = true, items = new string[0] }));
                return;
            }

            string hrmsConn = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(hrmsConn))
            {
                context.Response.Write(serializer.Serialize(new
                {
                    ok = false,
                    error = "HR DB connection (CGHRMS) is not configured.",
                    items = new string[0]
                }));
                return;
            }

            try
            {
                var items = new List<string>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                using (var con = new SqlConnection(hrmsConn))
                using (var cmd = new SqlCommand(@"
SELECT TOP 15
    LTRIM(RTRIM(
        ISNULL(RANK_RATE, '') + ' ' + ISNULL(NAME_initial, '') + ' ' + ISNULL(NAME_surname, '') +
        CASE WHEN NULLIF(LTRIM(RTRIM(OFFICIAL_NO_Navy)), '') IS NOT NULL THEN ' (' + LTRIM(RTRIM(OFFICIAL_NO_Navy)) + ')'
             WHEN NULLIF(LTRIM(RTRIM(OCGN_SLCG_number)), '') IS NOT NULL THEN ' (' + LTRIM(RTRIM(OCGN_SLCG_number)) + ')'
             ELSE '' END
    )) AS DisplayName
FROM dbo.SLCG_Person
WHERE OFFICIAL_NO_Navy LIKE @q
   OR OCGN_SLCG_number LIKE @q
   OR NATIONAL_ID LIKE @q
   OR NAME_initial LIKE @q
   OR NAME_surname LIKE @q
   OR FULL_NAME LIKE @q
ORDER BY NAME_initial, NAME_surname", con))
                {
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 102).Value = "%" + term + "%";
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string disp = Convert.ToString(reader["DisplayName"]).Trim();
                            if (!string.IsNullOrEmpty(disp) && seen.Add(disp))
                                items.Add(disp);
                        }
                    }
                }

                context.Response.Write(serializer.Serialize(new { ok = true, items = items }));
            }
            catch
            {
                context.Response.Write(serializer.Serialize(new
                {
                    ok = false,
                    error = "HR DB search is temporarily unavailable.",
                    items = new string[0]
                }));
            }
        }
    }
}
