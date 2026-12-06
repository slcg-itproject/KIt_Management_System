using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace CG_Dashboard
{
    // Each bar has an independently assigned authorization page; historical
    // nomination data is retained only for audit compatibility.
    public static class StockAuthorizationService
    {
        private static string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }

        internal sealed class SchemaCaps
        {
            public bool HasPersonType;
            public bool HasSlcgIdType;
            public bool HasMemberNavy;
            public bool HasMemberSlcg;
            public bool HasMemberIdType;
            public bool HasMemberLogin;
            public bool HasUpCreated;
            public bool HasUpModified;
            public bool HasAuditTable;
            public bool HasAuditPageUrl;
            public bool HasAuditOldNew;
            public bool HasAuditPerformedDate;
            public bool HasAuditRemarks;
        }

        private static SchemaCaps _cachedCaps;
        private static readonly object _capsLock = new object();

        internal static SchemaCaps GetSchemaCaps(SqlConnection conn, SqlTransaction tx = null)
        {
            if (_cachedCaps != null) return _cachedCaps;
            var caps = new SchemaCaps();
            using (var cmd = new SqlCommand(@"
                SELECT
                    CASE WHEN COL_LENGTH('[SLCG_HRMS].dbo.SLCG_Person','PersonType') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('[SLCG_HRMS].dbo.SLCG_Person','SLCG_ID_TYPE') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up','NAVY_Official_Number') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up','SLCG_Official_Number') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up','SLCG_ID_TYPE') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up','Login_ID') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.UserPagePermissions','CreatedDate') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.UserPagePermissions','ModifiedDate') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN OBJECT_ID('" + BarDatabaseHelper.UserDbRef + @".dbo.PermissionAuditLog','U') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.PermissionAuditLog','PageUrl') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.PermissionAuditLog','OldValue') IS NOT NULL AND COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.PermissionAuditLog','NewValue') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.PermissionAuditLog','PerformedDate') IS NOT NULL THEN 1 ELSE 0 END,
                    CASE WHEN COL_LENGTH('" + BarDatabaseHelper.UserDbRef + @".dbo.PermissionAuditLog','Remarks') IS NOT NULL THEN 1 ELSE 0 END", conn, tx))
            {
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        caps.HasPersonType = rd.GetInt32(0) == 1;
                        caps.HasSlcgIdType = rd.GetInt32(1) == 1;
                        caps.HasMemberNavy = rd.GetInt32(2) == 1;
                        caps.HasMemberSlcg = rd.GetInt32(3) == 1;
                        caps.HasMemberIdType = rd.GetInt32(4) == 1;
                        caps.HasMemberLogin = rd.GetInt32(5) == 1;
                        caps.HasUpCreated = rd.GetInt32(6) == 1;
                        caps.HasUpModified = rd.GetInt32(7) == 1;
                        caps.HasAuditTable = rd.GetInt32(8) == 1;
                        caps.HasAuditPageUrl = rd.GetInt32(9) == 1;
                        caps.HasAuditOldNew = rd.GetInt32(10) == 1;
                        caps.HasAuditPerformedDate = rd.GetInt32(11) == 1;
                        caps.HasAuditRemarks = rd.GetInt32(12) == 1;
                    }
                }
            }
            lock (_capsLock) { _cachedCaps = caps; }
            return caps;
        }

        internal static string BuildOfficerPredicate(SchemaCaps caps, string personAlias, string memberAlias)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (caps.HasPersonType)
                parts.Add("UPPER(LTRIM(RTRIM(ISNULL(" + personAlias + ".PersonType,''))))='OFFICER'");
            if (caps.HasSlcgIdType)
                parts.Add("UPPER(ISNULL(" + personAlias + ".SLCG_ID_TYPE,'')) LIKE '%OCGN%'");
            if (caps.HasMemberIdType && !string.IsNullOrEmpty(memberAlias))
                parts.Add("UPPER(ISNULL(" + memberAlias + ".SLCG_ID_TYPE,'')) LIKE '%OCGN%'");
            if (parts.Count == 0) return "1=0";
            return "(" + string.Join(" OR ", parts) + ")";
        }

        internal static string BuildAvailabilityPredicate(string personAlias)
        {
            return "UPPER(LTRIM(RTRIM(ISNULL(" + personAlias + ".AVAILABILITY,'')))) NOT IN ('RETIRED','DEACTIVE','INACTIVE','DISCHARGED','RESIGNED','SUSPENDED')";
        }

        internal static string BuildMemberToPersonOuterApply(SchemaCaps caps, string memberAlias, string personAlias)
        {
            string match = "LTRIM(RTRIM(hp.NATIONAL_ID)) = LTRIM(RTRIM(" + memberAlias + ".NIC_Number))";
            if (caps.HasMemberNavy)
            {
                match += " OR (NULLIF(LTRIM(RTRIM(" + memberAlias + ".NAVY_Official_Number)),'') IS NOT NULL AND (" +
                         "LTRIM(RTRIM(hp.OFFICIAL_NO_Navy))=LTRIM(RTRIM(" + memberAlias + ".NAVY_Official_Number)) OR " +
                         "LTRIM(RTRIM(hp.OCGN_SLCG_number))=LTRIM(RTRIM(" + memberAlias + ".NAVY_Official_Number))))";
            }
            if (caps.HasMemberSlcg)
            {
                match += " OR (NULLIF(LTRIM(RTRIM(" + memberAlias + ".SLCG_Official_Number)),'') IS NOT NULL AND (" +
                         "LTRIM(RTRIM(hp.OCGN_SLCG_number))=LTRIM(RTRIM(" + memberAlias + ".SLCG_Official_Number)) OR " +
                         "LTRIM(RTRIM(hp.OFFICIAL_NO_Navy))=LTRIM(RTRIM(" + memberAlias + ".SLCG_Official_Number))))";
            }
            string extraCols = "";
            if (caps.HasPersonType) extraCols += ", hp.PersonType";
            if (caps.HasSlcgIdType) extraCols += ", hp.SLCG_ID_TYPE";
            return "OUTER APPLY (SELECT TOP 1 hp.NATIONAL_ID, hp.NAME_initial, hp.FULL_NAME, hp.OCGN_SLCG_number, hp.OFFICIAL_NO_Navy, hp.AVAILABILITY" +
                   extraCols + " FROM [SLCG_HRMS].dbo.SLCG_Person hp WHERE " + match +
                   " ORDER BY CASE WHEN LTRIM(RTRIM(hp.NATIONAL_ID))=LTRIM(RTRIM(" + memberAlias + ".NIC_Number)) THEN 0 ELSE 1 END) " + personAlias;
        }

        public static string AuthorizationPage(string bar)
        {
            if (bar == BarDatabaseHelper.SystemOfficers) return "/Officer_Bar_Stock_Authorization.aspx";
            if (bar == BarDatabaseHelper.SystemSeniorSailors) return "/Senior_Sailors_Bar_Stock_Authorization.aspx";
            throw new InvalidOperationException("Unknown bar system.");
        }

        public static bool HasBarPagePermission(string nic, string bar, bool actions)
        {
            if (string.IsNullOrWhiteSpace(nic)) return false;
            var context = HttpContext.Current;
            if (context != null && context.Session != null &&
                string.Equals(nic.Trim(), Convert.ToString(context.Session["NIC_Number"]).Trim(), StringComparison.OrdinalIgnoreCase))
            {
                var page = AuthorizationPage(bar);
                return actions ? AccessControlService.HasActions(page) : AccessControlService.HasAccess(page);
            }
            // The system super administrator can access and act on either bar page.
            // An active application account is still required.
            if (PermissionManager.IsSuperAdminNic(nic) && PermissionManager.IsAccountActive(nic))
            {
                AuthorizationPage(bar);
                return true;
            }
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var caps = GetSchemaCaps(conn);
                string sql = @"
                    SELECT COUNT(1) FROM dbo.UserPagePermissions up
                    JOIN dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(up.NIC_Number))
                    " + BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                    WHERE LTRIM(RTRIM(up.NIC_Number))=LTRIM(RTRIM(@nic)) AND up.PageUrl=@page AND up.AllowAccess=1
                      AND (@actions=0 OR up.AllowActions=1) AND m.U_Status='Active'
                      AND p.NATIONAL_ID IS NOT NULL
                      AND " + BuildOfficerPredicate(caps, "p", "m") + @"
                      AND " + BuildAvailabilityPredicate("p");
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nic", nic.Trim());
                    cmd.Parameters.AddWithValue("@page", AuthorizationPage(bar));
                    cmd.Parameters.AddWithValue("@actions", actions);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public static bool CanViewReference(string nic, string reference)
        {
            if (string.IsNullOrWhiteSpace(nic) || string.IsNullOrWhiteSpace(reference)) return false;
            string bar = reference.StartsWith("BAR-O-", StringComparison.OrdinalIgnoreCase)
                ? BarDatabaseHelper.SystemOfficers : reference.StartsWith("BAR-S-", StringComparison.OrdinalIgnoreCase)
                ? BarDatabaseHelper.SystemSeniorSailors : null;
            if (bar == null) return false;
            if (HasBarPagePermission(nic, bar, false)) return true;
            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            using (var cmd = new SqlCommand(@"
                SELECT COUNT(1) FROM dbo.Bar_Purchases p
                JOIN " + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(p.ReceivedByNIC))
                WHERE p.PurchaseReference=@ref AND LTRIM(RTRIM(p.ReceivedByNIC))=LTRIM(RTRIM(@nic)) AND m.U_Status='Active'", conn))
            {
                cmd.Parameters.AddWithValue("@ref", reference);
                cmd.Parameters.AddWithValue("@nic", nic.Trim());
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static bool CanManageCurrentUser()
        {
            var context = HttpContext.Current;
            string nic = context == null || context.Session == null ? null : context.Session["NIC_Number"] as string;
            string role = context == null || context.Session == null ? null : context.Session["User_type"] as string;
            return !string.IsNullOrWhiteSpace(nic) && PermissionManager.IsAccountActive(nic) &&
                (PermissionManager.IsSuperAdminNic(nic) ||
                 string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase));
        }

        public static DataTable Candidates(string search)
        {
            string term = (search ?? "").Trim();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var caps = GetSchemaCaps(conn);
                string officialExpr = "COALESCE(NULLIF(LTRIM(RTRIM(p.OCGN_SLCG_number)),''),NULLIF(LTRIM(RTRIM(p.OFFICIAL_NO_Navy)),'')" +
                    (caps.HasMemberSlcg ? ",NULLIF(LTRIM(RTRIM(m.SLCG_Official_Number)),'')" : "") +
                    (caps.HasMemberNavy ? ",NULLIF(LTRIM(RTRIM(m.NAVY_Official_Number)),'')" : "") +
                    ",LTRIM(RTRIM(m.NIC_Number)))";
                string extraSearch = "";
                if (caps.HasMemberLogin) extraSearch += " OR m.Login_ID LIKE @like";
                if (caps.HasMemberNavy) extraSearch += " OR m.NAVY_Official_Number LIKE @like";
                if (caps.HasMemberSlcg) extraSearch += " OR m.SLCG_Official_Number LIKE @like";

                string sql = @"
                    SELECT TOP 100 LTRIM(RTRIM(m.NIC_Number)) AS NIC_Number,
                           COALESCE(NULLIF(LTRIM(RTRIM(p.NAME_initial)),''),NULLIF(LTRIM(RTRIM(p.FULL_NAME)),''),LTRIM(RTRIM(m.Name_with_Initials)))
                           + ' (' + " + officialExpr + @" + ' | ' + LTRIM(RTRIM(m.NIC_Number)) + ')' AS DisplayName
                    FROM dbo.Member_Sign_Up m
                    " + BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                    WHERE m.U_Status='Active'
                      AND p.NATIONAL_ID IS NOT NULL
                      AND " + BuildOfficerPredicate(caps, "p", "m") + @"
                      AND " + BuildAvailabilityPredicate("p") + @"
                      AND (@search='' OR m.NIC_Number LIKE @like OR m.Name_with_Initials LIKE @like
                           OR p.NAME_initial LIKE @like OR p.FULL_NAME LIKE @like
                           OR p.OCGN_SLCG_number LIKE @like OR p.OFFICIAL_NO_Navy LIKE @like" + extraSearch + @")
                    ORDER BY DisplayName";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@search", term);
                    cmd.Parameters.AddWithValue("@like", "%" + term + "%");
                    var table = new DataTable();
                    new SqlDataAdapter(cmd).Fill(table);
                    return table;
                }
            }
        }

        public static string DiagnoseOfficerSearch(string search)
        {
            string term = (search ?? "").Trim();
            if (string.IsNullOrEmpty(term)) return "No active officers with an active CG Dashboard account matched.";
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    var caps = GetSchemaCaps(conn);
                    string sql = @"
                        SELECT TOP 3
                            COALESCE(NULLIF(LTRIM(RTRIM(p.NAME_initial)),''),NULLIF(LTRIM(RTRIM(p.FULL_NAME)),''),LTRIM(RTRIM(p.NATIONAL_ID))) AS Name,
                            COALESCE(NULLIF(LTRIM(RTRIM(p.OCGN_SLCG_number)),''),NULLIF(LTRIM(RTRIM(p.OFFICIAL_NO_Navy)),''),'') AS OffNo,
                            LTRIM(RTRIM(p.NATIONAL_ID)) AS NIC,
                            ISNULL(p.AVAILABILITY,'') AS Avail,
                            " + (caps.HasSlcgIdType ? "ISNULL(p.SLCG_ID_TYPE,'')" : "''") + @" AS IdType,
                            " + (caps.HasPersonType ? "ISNULL(p.PersonType,'')" : "''") + @" AS PType,
                            COALESCE(m.U_Status, 'Not Signed Up') AS AcctStatus
                        FROM [SLCG_HRMS].dbo.SLCG_Person p
                        LEFT JOIN dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(p.NATIONAL_ID))
                        WHERE p.NATIONAL_ID LIKE @like OR p.OFFICIAL_NO_Navy LIKE @like
                           OR p.OCGN_SLCG_number LIKE @like OR p.NAME_initial LIKE @like OR p.FULL_NAME LIKE @like";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@like", "%" + term + "%");
                        using (var rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                string name = Convert.ToString(rd["Name"]);
                                string offNo = Convert.ToString(rd["OffNo"]);
                                string nic = Convert.ToString(rd["NIC"]);
                                string avail = Convert.ToString(rd["Avail"]);
                                string idType = Convert.ToString(rd["IdType"]);
                                string pType = Convert.ToString(rd["PType"]);
                                string acct = Convert.ToString(rd["AcctStatus"]);
                                bool isOfficer = idType.IndexOf("OCGN", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                 string.Equals(pType.Trim(), "OFFICER", StringComparison.OrdinalIgnoreCase);
                                if (!isOfficer)
                                    return "HRMS match \"" + name + "\" (" + offNo + ") is not classified as an Officer (SLCG_ID_TYPE: " + (string.IsNullOrEmpty(idType) ? "N/A" : idType) + ").";
                                if (!string.Equals(acct, "Active", StringComparison.OrdinalIgnoreCase))
                                    return "Found Officer \"" + name + "\" (" + offNo + " / NIC: " + nic + "), but CG Dashboard account status is \"" + acct + "\". Activate/create their login in Member Management first.";
                                return "Found Officer \"" + name + "\" (" + offNo + "), Availability: \"" + avail + "\". Verify their HRMS availability status.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Search diagnostic note: " + ex.Message;
            }
            return "No personnel matching \"" + term + "\" were found in HRMS / Member Sign-Up.";
        }

        public static DataTable Assignments()
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
                SELECT a.SlotNumber,a.OfficerNIC,a.IsActive,a.UpdatedByNIC,a.UpdatedDate,
                       COALESCE(NULLIF(p.NAME_initial,''),NULLIF(p.FULL_NAME,''),m.Name_with_Initials) OfficerName,
                       COALESCE(NULLIF(p.OCGN_SLCG_number,''),NULLIF(p.OFFICIAL_NO_Navy,''),'') OfficialNumber
                FROM dbo.Stock_Authorizing_Officers a
                JOIN dbo.Member_Sign_Up m ON m.NIC_Number=a.OfficerNIC
                LEFT JOIN [SLCG_HRMS].dbo.SLCG_Person p ON p.NATIONAL_ID=a.OfficerNIC
                ORDER BY a.SlotNumber", conn))
            {
                conn.Open();
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        public static DataTable History()
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 100 AuditID,SlotNumber,PreviousOfficerNIC,NewOfficerNIC,
                       PreviousIsActive,NewIsActive,ChangedByNIC,ChangedDate,Reason
                FROM dbo.Stock_Authorizing_Officer_Audit ORDER BY AuditID DESC", conn))
            {
                conn.Open();
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        public static void SetAssignment(int slot, string officerNic, bool active, string actorNic, string reason)
        {
            if (!CanManageCurrentUser() || !string.Equals(
                HttpContext.Current.Session["NIC_Number"] as string, actorNic, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Administrator authorization is required.");
            if (slot != 1 && slot != 2) throw new ArgumentOutOfRangeException("slot");
            if (string.IsNullOrWhiteSpace(officerNic) || string.IsNullOrWhiteSpace(reason) ||
                string.IsNullOrWhiteSpace(actorNic))
                throw new InvalidOperationException("Officer and change reason are required.");
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (var cmd = new SqlCommand(@"
                            IF NOT EXISTS (
                                SELECT 1 FROM dbo.Member_Sign_Up m
                                JOIN [SLCG_HRMS].dbo.SLCG_Person p ON p.NATIONAL_ID=m.NIC_Number
                                WHERE m.NIC_Number=@nic AND m.U_Status='Active'
                                  AND p.PersonType='OFFICER'
                                  AND p.AVAILABILITY IN ('ON STATION','OUT OF STATION','Active'))
                                THROW 50021,'Select an active officer with an application account',1;
                            IF NOT EXISTS (SELECT 1 FROM dbo.Member_Sign_Up
                                           WHERE NIC_Number=@actor AND U_Status='Active')
                                THROW 50022,'The administrator account is inactive',1;", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@nic", officerNic);
                            cmd.Parameters.AddWithValue("@actor", actorNic);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(@"
                            DECLARE @old CHAR(20)=NULL,@was BIT=NULL;
                            SELECT @old=OfficerNIC,@was=IsActive
                            FROM dbo.Stock_Authorizing_Officers WITH (UPDLOCK,HOLDLOCK)
                            WHERE SlotNumber=@slot;
                            IF @old IS NULL
                                INSERT dbo.Stock_Authorizing_Officers
                                  (SlotNumber,OfficerNIC,IsActive,UpdatedByNIC)
                                VALUES(@slot,@nic,@active,@actor);
                            ELSE
                                UPDATE dbo.Stock_Authorizing_Officers
                                SET OfficerNIC=@nic,IsActive=@active,UpdatedByNIC=@actor,
                                    UpdatedDate=SYSUTCDATETIME() WHERE SlotNumber=@slot;
                            INSERT dbo.Stock_Authorizing_Officer_Audit
                              (SlotNumber,PreviousOfficerNIC,NewOfficerNIC,PreviousIsActive,
                               NewIsActive,ChangedByNIC,Reason)
                            VALUES(@slot,@old,@nic,@was,@active,@actor,@reason);", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@slot", slot);
                            cmd.Parameters.AddWithValue("@nic", officerNic);
                            cmd.Parameters.AddWithValue("@active", active);
                            cmd.Parameters.AddWithValue("@actor", actorNic);
                            cmd.Parameters.AddWithValue("@reason", reason.Trim());
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static bool IsNominated(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic)) return false;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
                SELECT COUNT(1) FROM dbo.Stock_Authorizing_Officers a
                JOIN dbo.Member_Sign_Up m ON m.NIC_Number=a.OfficerNIC
                JOIN [SLCG_HRMS].dbo.SLCG_Person p ON p.NATIONAL_ID=a.OfficerNIC
                WHERE a.OfficerNIC=@nic AND a.IsActive=1 AND m.U_Status='Active'
                  AND p.PersonType='OFFICER'
                  AND p.AVAILABILITY IN ('ON STATION','OUT OF STATION','Active')", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public static DataTable Dashboard(string bar, string status, string search, DateTime? from, DateTime? to)
        {
            if (bar != "All" && bar != BarDatabaseHelper.SystemOfficers &&
                bar != BarDatabaseHelper.SystemSeniorSailors)
                throw new InvalidOperationException("Invalid bar filter.");
            var result = new DataTable();
            foreach (string current in new[] { BarDatabaseHelper.SystemOfficers, BarDatabaseHelper.SystemSeniorSailors })
            {
                if (bar != "All" && bar != current) continue;
                using (var conn = BarDatabaseHelper.GetBarConnection(current))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 300 p.PurchaseReference,p.ApprovalStatus,p.InvoiceNumber,p.PurchaseDate,p.SubmittedDate,
                           p.ReceivedByNIC,
                           COALESCE(NULLIF(hp.NAME_initial,''),NULLIF(hp.FULL_NAME,''),NULLIF(m.Name_with_Initials,''),p.ReceivedByNIC) AS SubmittedByName,
                           COALESCE(NULLIF(hp.OCGN_SLCG_number,''),NULLIF(hp.OFFICIAL_NO_Navy,''),'') AS SubmittedByOfficialNo,
                           p.ApproverNIC,p.DecisionByNIC,p.DecisionOfficerName,p.DecisionOfficerOfficialNo,
                           p.DecisionDate,p.DecisionReason,
                           s.SupplierName,i.ItemCode,i.ItemName,pi.ReceivedQuantity,pi.StockUnitsReceived,
                           i.PurchaseUnit,i.SalesUnit,pi.UnitCostPrice,
                           pi.SellingPricePerSalesUnit,p.TotalAmount,p.PaymentMethod
                    FROM dbo.Bar_Purchases p
                    JOIN dbo.Bar_Suppliers s ON s.SupplierID=p.SupplierID
                    JOIN dbo.Bar_Purchase_Items pi ON pi.PurchaseID=p.PurchaseID
                    JOIN dbo.Bar_Items i ON i.ItemID=pi.ItemID
                    LEFT JOIN " + BarDatabaseHelper.UserDbRef + @".dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(p.ReceivedByNIC))
                    LEFT JOIN [SLCG_HRMS].dbo.SLCG_Person hp ON LTRIM(RTRIM(hp.NATIONAL_ID))=LTRIM(RTRIM(p.ReceivedByNIC))
                    WHERE p.PurchaseReference IS NOT NULL
                      AND (@status='All' OR p.ApprovalStatus=@status)
                      AND (@search='' OR p.PurchaseReference LIKE @like OR p.InvoiceNumber LIKE @like
                           OR i.ItemName LIKE @like OR i.ItemCode LIKE @like OR s.SupplierName LIKE @like
                           OR p.ReceivedByNIC LIKE @like OR hp.NAME_initial LIKE @like OR m.Name_with_Initials LIKE @like)
                      AND (@from IS NULL OR p.SubmittedDate>=@from)
                      AND (@to IS NULL OR p.SubmittedDate<DATEADD(day,1,@to))
                    ORDER BY p.SubmittedDate DESC,p.PurchaseID DESC,pi.PurchaseItemID", conn))
                {
                    cmd.Parameters.AddWithValue("@status", status ?? "All");
                    cmd.Parameters.AddWithValue("@search", (search ?? "").Trim());
                    cmd.Parameters.AddWithValue("@like", "%" + (search ?? "").Trim() + "%");
                    cmd.Parameters.AddWithValue("@from", (object)from ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@to", (object)to ?? DBNull.Value);
                    conn.Open();
                    var table = new DataTable();
                    new SqlDataAdapter(cmd).Fill(table);
                    if (result.Columns.Count == 0)
                    {
                        result = table.Clone();
                        result.Columns.Add("BarType", typeof(string));
                        result.Columns.Add("OfficersSellingPrice", typeof(decimal));
                        result.Columns.Add("SailorsSellingPrice", typeof(decimal));
                        result.Columns.Add("StatusLabel", typeof(string));
                    }
                    foreach (DataRow row in table.Rows)
                    {
                        var target = result.NewRow();
                        foreach (DataColumn column in table.Columns) target[column.ColumnName] = row[column];
                        target["BarType"] = current == BarDatabaseHelper.SystemOfficers ? "Officers" : "Senior Sailors";
                        target[current == BarDatabaseHelper.SystemOfficers ? "OfficersSellingPrice" : "SailorsSellingPrice"] = row["SellingPricePerSalesUnit"];
                        string state = Convert.ToString(row["ApprovalStatus"]);
                        target["StatusLabel"] = state == "Pending" ? "Pending Authorization" :
                            state == "Approved" ? "Authorized" : "Rejected";
                        result.Rows.Add(target);
                    }
                }
            }
            return result;
        }

        public static void GetStatusCounts(string bar, out int pending, out int approved, out int rejected)
        {
            pending = 0;
            approved = 0;
            rejected = 0;
            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            using (var cmd = new SqlCommand(@"
                SELECT ApprovalStatus, COUNT(1) AS Cnt
                FROM dbo.Bar_Purchases
                WHERE PurchaseReference IS NOT NULL
                GROUP BY ApprovalStatus", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        string st = Convert.ToString(rd["ApprovalStatus"]);
                        int cnt = Convert.ToInt32(rd["Cnt"]);
                        if (string.Equals(st, "Pending", StringComparison.OrdinalIgnoreCase)) pending = cnt;
                        else if (string.Equals(st, "Approved", StringComparison.OrdinalIgnoreCase)) approved = cnt;
                        else if (string.Equals(st, "Rejected", StringComparison.OrdinalIgnoreCase)) rejected = cnt;
                    }
                }
            }
        }

        public static DataTable GetAuthorizingOfficers(string bar, bool actionsOnly = true)
        {
            string pageUrl = AuthorizationPage(bar);
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var caps = GetSchemaCaps(conn);
                string officialExpr = "COALESCE(NULLIF(LTRIM(RTRIM(p.OCGN_SLCG_number)),''),NULLIF(LTRIM(RTRIM(p.OFFICIAL_NO_Navy)),'')" +
                    (caps.HasMemberSlcg ? ",NULLIF(LTRIM(RTRIM(m.SLCG_Official_Number)),'')" : "") +
                    (caps.HasMemberNavy ? ",NULLIF(LTRIM(RTRIM(m.NAVY_Official_Number)),'')" : "") +
                    ",'')";
                string sql = @"
                    SELECT LTRIM(RTRIM(up.NIC_Number)) AS NIC_Number,
                           COALESCE(NULLIF(LTRIM(RTRIM(p.NAME_initial)),''),NULLIF(LTRIM(RTRIM(p.FULL_NAME)),''),LTRIM(RTRIM(m.Name_with_Initials))) AS OfficerName,
                           " + officialExpr + @" AS OfficialNumber,
                           COALESCE(NULLIF(LTRIM(RTRIM(p.NAME_initial)),''),NULLIF(LTRIM(RTRIM(p.FULL_NAME)),''),LTRIM(RTRIM(m.Name_with_Initials)))
                           + CASE WHEN " + officialExpr + @" <> ''
                                  THEN ' (' + " + officialExpr + @" + ')'
                                  ELSE '' END AS DisplayName,
                           up.AllowActions
                    FROM dbo.UserPagePermissions up
                    JOIN dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(up.NIC_Number))
                    " + BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                    WHERE up.PageUrl=@page
                      AND up.AllowAccess=1
                      AND (@actionsOnly=0 OR up.AllowActions=1)
                      AND m.U_Status='Active'
                      AND p.NATIONAL_ID IS NOT NULL
                      AND " + BuildOfficerPredicate(caps, "p", "m") + @"
                      AND " + BuildAvailabilityPredicate("p") + @"
                    ORDER BY OfficerName";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@page", pageUrl);
                    cmd.Parameters.AddWithValue("@actionsOnly", actionsOnly ? 1 : 0);
                    var table = new DataTable();
                    new SqlDataAdapter(cmd).Fill(table);
                    return table;
                }
            }
        }

        public static DataTable GetAuthorizationAssignmentsForManagement(string barFilter = "All")
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var caps = GetSchemaCaps(conn);
                string updatedByExpr = caps.HasUpModified
                    ? "COALESCE(NULLIF(up.ModifiedBy,'')," + (caps.HasUpCreated ? "up.CreatedBy," : "") + "'')"
                    : "''";
                string updatedDateExpr = caps.HasUpModified
                    ? "COALESCE(up.ModifiedDate," + (caps.HasUpCreated ? "up.CreatedDate" : "NULL") + ")"
                    : "NULL";
                string loginExpr = caps.HasMemberLogin ? "COALESCE(m.Login_ID,'')" : "''";
                string pTypeExpr = caps.HasSlcgIdType
                    ? "COALESCE(NULLIF(p.SLCG_ID_TYPE,'')," + (caps.HasPersonType ? "NULLIF(p.PersonType,'')," : "") + "'Unknown')"
                    : (caps.HasPersonType ? "COALESCE(p.PersonType,'Unknown')" : "'Unknown'");
                string eligibleExpr = "CASE WHEN m.U_Status='Active' AND p.NATIONAL_ID IS NOT NULL AND " +
                    BuildOfficerPredicate(caps, "p", "m") + " AND " + BuildAvailabilityPredicate("p") + " THEN 1 ELSE 0 END";
                string sql = @"
                    SELECT LTRIM(RTRIM(up.NIC_Number)) AS NIC_Number,
                           up.PageUrl,
                           CASE WHEN up.PageUrl='/Officer_Bar_Stock_Authorization.aspx' THEN 'Officers' ELSE 'SeniorSailors' END AS BarSystem,
                           CASE WHEN up.PageUrl='/Officer_Bar_Stock_Authorization.aspx' THEN 'Officers'' Bar' ELSE 'Senior Sailors'' Bar' END AS BarLabel,
                           COALESCE(NULLIF(LTRIM(RTRIM(p.NAME_initial)),''),NULLIF(LTRIM(RTRIM(p.FULL_NAME)),''),LTRIM(RTRIM(m.Name_with_Initials)),LTRIM(RTRIM(up.NIC_Number))) AS OfficerName,
                           COALESCE(NULLIF(LTRIM(RTRIM(p.OCGN_SLCG_number)),''),NULLIF(LTRIM(RTRIM(p.OFFICIAL_NO_Navy)),''),'') AS OfficialNumber,
                           " + loginExpr + @" AS LoginID,
                           COALESCE(m.U_Status,'Missing') AS AccountStatus,
                           " + pTypeExpr + @" AS PersonType,
                           COALESCE(NULLIF(LTRIM(RTRIM(p.AVAILABILITY)),''),'Not Specified') AS Availability,
                           up.AllowAccess,
                           up.AllowActions,
                           " + eligibleExpr + @" AS IsEligible,
                           " + updatedByExpr + @" AS UpdatedBy,
                           " + updatedDateExpr + @" AS UpdatedDate
                    FROM dbo.UserPagePermissions up
                    LEFT JOIN dbo.Member_Sign_Up m ON LTRIM(RTRIM(m.NIC_Number))=LTRIM(RTRIM(up.NIC_Number))
                    " + BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                    WHERE up.PageUrl IN ('/Officer_Bar_Stock_Authorization.aspx','/Senior_Sailors_Bar_Stock_Authorization.aspx')
                      AND (up.AllowAccess=1 OR up.AllowActions=1)
                      AND (@barFilter='All'
                           OR (@barFilter='Officers' AND up.PageUrl='/Officer_Bar_Stock_Authorization.aspx')
                           OR (@barFilter='SeniorSailors' AND up.PageUrl='/Senior_Sailors_Bar_Stock_Authorization.aspx'))
                    ORDER BY BarLabel, up.AllowActions DESC, OfficerName";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@barFilter", string.IsNullOrWhiteSpace(barFilter) ? "All" : barFilter);
                    var table = new DataTable();
                    new SqlDataAdapter(cmd).Fill(table);
                    return table;
                }
            }
        }

        public static void SetBarAuthorizationPermission(string officerNic, string bar, bool allowAccess, bool allowActions, string actorNic, string actorLogin, string reason)
        {
            if (!CanManageCurrentUser() ||
                !string.Equals(Convert.ToString(HttpContext.Current?.Session?["NIC_Number"]).Trim(), Convert.ToString(actorNic).Trim(), StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Administrator authorization is required.");
            if (string.IsNullOrWhiteSpace(officerNic))
                throw new InvalidOperationException("Select an officer first.");
            officerNic = officerNic.Trim();
            if (allowActions && !allowAccess)
                throw new InvalidOperationException("Authorizing actions require queue access.");
            string pageUrl = AuthorizationPage(bar);
            string actor = string.IsNullOrWhiteSpace(actorLogin) ? actorNic : actorLogin;

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        var caps = GetSchemaCaps(conn, tx);
                        string targetLogin = officerNic;
                        string storedNic = officerNic;
                        string loginCol = caps.HasMemberLogin ? "COALESCE(m.Login_ID, LTRIM(RTRIM(m.NIC_Number)))" : "LTRIM(RTRIM(m.NIC_Number))";
                        if (allowAccess)
                        {
                            string checkSql = @"
                                SELECT TOP 1 LTRIM(RTRIM(m.NIC_Number)) AS ExactNic, " + loginCol + @" AS LoginVal
                                FROM dbo.Member_Sign_Up m
                                " + BuildMemberToPersonOuterApply(caps, "m", "p") + @"
                                WHERE LTRIM(RTRIM(m.NIC_Number))=@nic AND m.U_Status='Active'
                                  AND p.NATIONAL_ID IS NOT NULL
                                  AND " + BuildOfficerPredicate(caps, "p", "m") + @"
                                  AND " + BuildAvailabilityPredicate("p");
                            using (var check = new SqlCommand(checkSql, conn, tx))
                            {
                                check.Parameters.AddWithValue("@nic", officerNic);
                                using (var rd = check.ExecuteReader())
                                {
                                    if (!rd.Read())
                                        throw new InvalidOperationException("Only active officers (OCGN / OFFICER in HRMS) with an active application account can be assigned bar authorization rights.");
                                    storedNic = Convert.ToString(rd["ExactNic"]);
                                    targetLogin = Convert.ToString(rd["LoginVal"]);
                                }
                            }
                        }
                        else
                        {
                            string lookupSql = "SELECT TOP 1 LTRIM(RTRIM(NIC_Number)) AS ExactNic" +
                                (caps.HasMemberLogin ? ", Login_ID" : ", NIC_Number AS Login_ID") +
                                " FROM dbo.Member_Sign_Up WHERE LTRIM(RTRIM(NIC_Number))=@nic";
                            using (var lookup = new SqlCommand(lookupSql, conn, tx))
                            {
                                lookup.Parameters.AddWithValue("@nic", officerNic);
                                using (var rd = lookup.ExecuteReader())
                                {
                                    if (rd.Read())
                                    {
                                        storedNic = Convert.ToString(rd["ExactNic"]);
                                        if (rd["Login_ID"] != DBNull.Value) targetLogin = Convert.ToString(rd["Login_ID"]);
                                    }
                                }
                            }
                        }

                        string oldState = "None";
                        using (var prev = new SqlCommand("SELECT AllowAccess, AllowActions FROM dbo.UserPagePermissions WITH (UPDLOCK,HOLDLOCK) WHERE LTRIM(RTRIM(NIC_Number))=@nic AND PageUrl=@url", conn, tx))
                        {
                            prev.Parameters.AddWithValue("@nic", storedNic);
                            prev.Parameters.AddWithValue("@url", pageUrl);
                            using (var rd = prev.ExecuteReader())
                            {
                                if (rd.Read())
                                    oldState = "Access=" + rd.GetBoolean(0) + ",Actions=" + rd.GetBoolean(1);
                            }
                        }

                        string upsertSql = caps.HasUpModified && caps.HasUpCreated
                            ? @"IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE LTRIM(RTRIM(NIC_Number))=@nic AND PageUrl=@url)
                                    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions, CreatedBy, CreatedDate)
                                    VALUES (@nic, @url, @a, @b, @by, GETDATE())
                                ELSE
                                    UPDATE dbo.UserPagePermissions
                                    SET AllowAccess=@a, AllowActions=@b, ModifiedBy=@by, ModifiedDate=GETDATE()
                                    WHERE LTRIM(RTRIM(NIC_Number))=@nic AND PageUrl=@url"
                            : @"IF NOT EXISTS (SELECT 1 FROM dbo.UserPagePermissions WHERE LTRIM(RTRIM(NIC_Number))=@nic AND PageUrl=@url)
                                    INSERT INTO dbo.UserPagePermissions (NIC_Number, PageUrl, AllowAccess, AllowActions)
                                    VALUES (@nic, @url, @a, @b)
                                ELSE
                                    UPDATE dbo.UserPagePermissions
                                    SET AllowAccess=@a, AllowActions=@b
                                    WHERE LTRIM(RTRIM(NIC_Number))=@nic AND PageUrl=@url";
                        using (var upsert = new SqlCommand(upsertSql, conn, tx))
                        {
                            upsert.Parameters.AddWithValue("@nic", storedNic);
                            upsert.Parameters.AddWithValue("@url", pageUrl);
                            upsert.Parameters.AddWithValue("@a", allowAccess ? 1 : 0);
                            upsert.Parameters.AddWithValue("@b", allowActions ? 1 : 0);
                            upsert.Parameters.AddWithValue("@by", actor);
                            upsert.ExecuteNonQuery();
                        }

                        if (caps.HasAuditTable)
                        {
                            string newState = allowAccess ? (allowActions ? "Full Authorizer (Access+Actions)" : "Viewer (Access only)") : "Revoked";
                            string cols = "TargetLoginID, ActionType, PermissionDetails, PerformedBy";
                            string vals = "@target, 'StockAuthorizationManagement', @details, @by";
                            if (caps.HasAuditPageUrl) { cols += ", PageUrl"; vals += ", @url"; }
                            if (caps.HasAuditOldNew) { cols += ", OldValue, NewValue"; vals += ", @old, @new"; }
                            if (caps.HasAuditRemarks) { cols += ", Remarks"; vals += ", @remarks"; }

                            using (var audit = new SqlCommand("INSERT INTO dbo.PermissionAuditLog (" + cols + ") VALUES (" + vals + ")", conn, tx))
                            {
                                audit.Parameters.AddWithValue("@target", targetLogin);
                                audit.Parameters.AddWithValue("@url", pageUrl);
                                audit.Parameters.AddWithValue("@details", (bar == BarDatabaseHelper.SystemSeniorSailors ? "Senior Sailors' Bar" : "Officers' Bar") + " stock authorization -> " + newState);
                                audit.Parameters.AddWithValue("@old", oldState);
                                audit.Parameters.AddWithValue("@new", newState);
                                audit.Parameters.AddWithValue("@by", actor);
                                audit.Parameters.AddWithValue("@remarks", string.IsNullOrWhiteSpace(reason) ? (object)DBNull.Value : reason.Trim());
                                audit.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        if (string.Equals(storedNic, Convert.ToString(actorNic).Trim(), StringComparison.OrdinalIgnoreCase))
                            AccessControlService.InvalidateCurrentSession();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public static DataTable GetAuthorizationAuditHistory()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var caps = GetSchemaCaps(conn);
                if (!caps.HasAuditTable)
                {
                    var empty = new DataTable();
                    empty.Columns.Add("PerformedDate", typeof(DateTime));
                    empty.Columns.Add("TargetLoginID", typeof(string));
                    empty.Columns.Add("PermissionDetails", typeof(string));
                    empty.Columns.Add("PerformedBy", typeof(string));
                    empty.Columns.Add("Remarks", typeof(string));
                    return empty;
                }
                string dateCol = caps.HasAuditPerformedDate ? "PerformedDate" : "NULL AS PerformedDate";
                string remCol = caps.HasAuditRemarks ? "Remarks" : "'' AS Remarks";
                string pageCond = caps.HasAuditPageUrl
                    ? " OR PageUrl IN ('/Officer_Bar_Stock_Authorization.aspx','/Senior_Sailors_Bar_Stock_Authorization.aspx')"
                    : "";
                string sql = @"
                    SELECT TOP 50 AuditID, TargetLoginID, ActionType, PermissionDetails, PerformedBy, " + dateCol + ", " + remCol + @"
                    FROM dbo.PermissionAuditLog
                    WHERE ActionType='StockAuthorizationManagement'" + pageCond + @"
                    ORDER BY AuditID DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    var table = new DataTable();
                    new SqlDataAdapter(cmd).Fill(table);
                    return table;
                }
            }
        }

        public static int PendingCount(string bar)
        {
            using (var conn = BarDatabaseHelper.GetBarConnection(bar))
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.Bar_Purchases WHERE ApprovalStatus='Pending'", conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
