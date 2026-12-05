using System;
using System.Data;
using System.Data.SqlClient;

namespace CG_Dashboard
{
    internal static class CertifiedOfficerSearch
    {
        internal static DataTable Find(string connectionString, string keyword)
        {
            DataTable results = new DataTable();
            if (string.IsNullOrWhiteSpace(keyword)) return results;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(@"
SELECT TOP (50) OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE
FROM dbo.SLCG_Person
WHERE OFFICIAL_NO_Navy LIKE @Keyword OR NATIONAL_ID LIKE @Keyword
ORDER BY CASE WHEN OFFICIAL_NO_Navy = @Exact OR NATIONAL_ID = @Exact THEN 0 ELSE 1 END,
         FULL_NAME", connection))
            {
                command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 200).Value = "%" + keyword.Trim() + "%";
                command.Parameters.Add("@Exact", SqlDbType.NVarChar, 200).Value = keyword.Trim();
                using (SqlDataAdapter adapter = new SqlDataAdapter(command)) adapter.Fill(results);
            }
            return results;
        }

        internal static DataTable FindSelected(string connectionString, string identifier)
        {
            DataTable results = new DataTable();
            if (string.IsNullOrWhiteSpace(identifier)) return results;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(@"
SELECT TOP (1) OFFICIAL_NO_Navy, NATIONAL_ID, FULL_NAME, RANK_RATE
FROM dbo.SLCG_Person
WHERE NATIONAL_ID = @Identifier OR OFFICIAL_NO_Navy = @Identifier", connection))
            {
                command.Parameters.Add("@Identifier", SqlDbType.NVarChar, 200).Value = identifier;
                using (SqlDataAdapter adapter = new SqlDataAdapter(command)) adapter.Fill(results);
            }
            return results;
        }

        internal static string Name(DataRow person)
        {
            return (Convert.ToString(person["RANK_RATE"]) + " " + Convert.ToString(person["FULL_NAME"])).Trim();
        }

        internal static string Identifier(DataRow person)
        {
            string nic = Convert.ToString(person["NATIONAL_ID"]).Trim();
            return nic.Length > 0 ? nic : Convert.ToString(person["OFFICIAL_NO_Navy"]).Trim();
        }
    }
}
