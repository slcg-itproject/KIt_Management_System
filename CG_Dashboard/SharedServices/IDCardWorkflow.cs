using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Reporting.WebForms;

namespace CG_Dashboard
{
    public static class IDCardWorkflow
    {
        public const string MediaPage = "/IDCard_Media_Upload.aspx";
        public const string PrintingPage = "/IDCard_Printing.aspx";
        private static string AppConnection { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }
        private static string HrmsConnection { get { return ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString; } }

        public static bool CanUse(string nic, string page, bool actions)
        {
            if (String.Equals(page, MediaPage, StringComparison.OrdinalIgnoreCase)) page = MediaPage;
            else if (String.Equals(page, PrintingPage, StringComparison.OrdinalIgnoreCase)) page = PrintingPage;
            else return false;
            var context = System.Web.HttpContext.Current;
            if (context != null && context.Session != null &&
                string.Equals(nic, Convert.ToString(context.Session["NIC_Number"]), StringComparison.OrdinalIgnoreCase))
                return actions ? AccessControlService.HasActions(page) : AccessControlService.HasAccess(page);
            if (!PermissionManager.IsAccountActive(nic)) return false;
            if (PermissionManager.IsSuperAdminNic(nic)) return true;
            using (var conn = new SqlConnection(AppConnection))
            using (var cmd = new SqlCommand(@"
                SELECT COUNT(1) FROM dbo.UserPagePermissions
                WHERE NIC_Number=@nic AND PageUrl=@page AND AllowAccess=1
                  AND (@actions=0 OR AllowActions=1)", conn))
            {
                cmd.Parameters.AddWithValue("@nic", nic);
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@actions", actions);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static DataTable SearchPersonnel(string search)
        {
            string term = (search ?? "").Trim();
            if (term.Length < 2) return new DataTable();
            using (var conn = new SqlConnection(HrmsConnection))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 50 NATIONAL_ID,OFFICIAL_NO_Navy,OCGN_SLCG_number,
                       NAME_initial,FULL_NAME,RANK_RATE,Station,AVAILABILITY
                FROM dbo.SLCG_Person
                WHERE NATIONAL_ID LIKE @term OR OFFICIAL_NO_Navy LIKE @term
                   OR OCGN_SLCG_number LIKE @term OR NAME_initial LIKE @term
                   OR FULL_NAME LIKE @term
                ORDER BY FULL_NAME,NATIONAL_ID", conn))
            {
                cmd.Parameters.AddWithValue("@term", "%" + term + "%");
                var result = new DataTable();
                new SqlDataAdapter(cmd).Fill(result);
                return result;
            }
        }

        public static DataTable Requests(string search, DateTime? from, DateTime? to, string section)
        {
            if (section != "All" && section != "Pending" && section != "Ready" && section != "Issued")
                throw new InvalidOperationException("Invalid request section.");
            using (var conn = new SqlConnection(AppConnection))
            using (var cmd = new SqlCommand(@"
                WITH cards AS (
                    SELECT c.ID,c.MSG_RefID,c.OfficialNumber,
                           LTRIM(RTRIM(COALESCE(c.Surname,'')+' '+COALESCE(c.OtherNames,''))) PersonName,
                           c.NationalIdentityCardNo,c.CreatedDate,c.DirectorApproval,c.CurrentStage,
                           m.UploadedAt,m.UploadedByNIC,i.IssuedAt,i.IssuedByNIC,
                           CASE WHEN c.DirectorApproval='Approved' AND c.CurrentStage='Approved'
                                THEN 'Approved' ELSE COALESCE(NULLIF(c.DirectorApproval,''),'Pending') END DirectorStatus,
                           CASE WHEN m.CardID IS NOT NULL AND m.PersonNIC=c.NationalIdentityCardNo
                                  AND h.PersonCount=1 AND ISNULL(h.PhotoBytes,0)>0
                                THEN 'Completed' ELSE 'Pending' END MediaStatus,
                           CASE WHEN i.CardID IS NOT NULL THEN 'Issued'
                                WHEN c.DirectorApproval='Approved' AND c.CurrentStage='Approved'
                                  AND m.CardID IS NOT NULL AND m.PersonNIC=c.NationalIdentityCardNo
                                  AND h.PersonCount=1 AND ISNULL(h.PhotoBytes,0)>0 THEN 'Ready to Print'
                                WHEN c.DirectorApproval='Approved' AND c.CurrentStage='Approved'
                                  THEN 'Awaiting Media Upload'
                                ELSE 'Awaiting Director Approval' END PrintingStatus
                    FROM dbo.CG_IdentityCard c
                    LEFT JOIN dbo.IDCard_Media_Upload m ON m.CardID=c.ID
                    LEFT JOIN dbo.IDCard_Issuance i ON i.CardID=c.ID
                    OUTER APPLY (SELECT COUNT(*) PersonCount, MAX(DATALENGTH(p.HRMS_PHOTO)) PhotoBytes
                                 FROM [SLCG_HRMS].dbo.SLCG_Person p
                                 WHERE p.NATIONAL_ID=c.NationalIdentityCardNo) h
                    WHERE (@term='' OR c.MSG_RefID LIKE @like OR c.OfficialNumber LIKE @like
                           OR c.NationalIdentityCardNo LIKE @like OR c.Surname LIKE @like
                           OR c.OtherNames LIKE @like)
                      AND (@from IS NULL OR c.CreatedDate>=@from)
                      AND (@to IS NULL OR c.CreatedDate<DATEADD(day,1,@to))
                )
                SELECT * FROM cards WHERE @section='All'
                    OR (@section='Issued' AND PrintingStatus='Issued')
                    OR (@section='Ready' AND PrintingStatus='Ready to Print')
                    OR (@section='Pending' AND PrintingStatus NOT IN ('Issued','Ready to Print'))
                ORDER BY ID DESC", conn))
            {
                cmd.Parameters.AddWithValue("@term", (search ?? "").Trim());
                cmd.Parameters.AddWithValue("@like", "%" + (search ?? "").Trim() + "%");
                cmd.Parameters.AddWithValue("@from", (object)from ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@to", (object)to ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@section", section);
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        public static DataRow GetRequest(string reference)
        {
            using (var conn = new SqlConnection(AppConnection))
            {
                conn.Open();
                var table = ReadCard(conn, null, reference, false);
                if (table.Rows.Count != 1) throw new InvalidOperationException("Request reference is missing or ambiguous.");
                return table.Rows[0];
            }
        }

        private static DataTable ReadCard(SqlConnection conn, SqlTransaction tx, string reference, bool lockRow)
        {
            string query = @"
                SELECT c.*,m.PersonNIC MediaPersonNIC,m.UploadedAt,m.UploadedByNIC,
                       i.IssuedAt,i.IssuedByNIC,
                       p.NATIONAL_ID HRMS_NIC,p.OFFICIAL_NO_Navy,p.OCGN_SLCG_number,
                       p.FULL_NAME,p.NAME_initial,p.SLCG_ID_TYPE,p.HRMS_PHOTO
                FROM dbo.CG_IdentityCard c {0}
                LEFT JOIN dbo.IDCard_Media_Upload m ON m.CardID=c.ID
                LEFT JOIN dbo.IDCard_Issuance i ON i.CardID=c.ID
                LEFT JOIN [SLCG_HRMS].dbo.SLCG_Person p ON p.NATIONAL_ID=c.NationalIdentityCardNo
                WHERE c.MSG_RefID=@ref";
            using (var cmd = new SqlCommand(string.Format(query, lockRow ? "WITH (UPDLOCK,HOLDLOCK)" : ""), conn, tx))
            {
                cmd.Parameters.AddWithValue("@ref", reference);
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        private static bool Approved(DataRow card)
        {
            return Convert.ToString(card["DirectorApproval"]) == "Approved" &&
                   Convert.ToString(card["CurrentStage"]) == "Approved";
        }

        private static void VerifyPerson(DataRow card, string nic)
        {
            if (!string.Equals(Convert.ToString(card["NationalIdentityCardNo"]).Trim(), nic.Trim(),
                StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(Convert.ToString(card["HRMS_NIC"]).Trim(), nic.Trim(),
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Request and HRMS personnel identifiers do not match uniquely.");
            string official = Convert.ToString(card["OfficialNumber"]).Trim();
            if (official.Length > 0 &&
                !string.Equals(official, Convert.ToString(card["OFFICIAL_NO_Navy"]).Trim(), StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(official, Convert.ToString(card["OCGN_SLCG_number"]).Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Official number does not match the selected HRMS person.");
        }

        public static byte[] ValidateAndNormalizePhoto(byte[] file)
        {
            if (file == null || file.Length == 0 || file.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException("Select a JPG or PNG photograph up to 5 MB.");
            try
            {
                using (var stream = new MemoryStream(file, false))
                using (var image = Image.FromStream(stream, true, true))
                {
                    if (image.RawFormat.Guid != ImageFormat.Jpeg.Guid && image.RawFormat.Guid != ImageFormat.Png.Guid)
                        throw new InvalidOperationException("Only JPG and PNG photographs are supported.");
                    if (image.Width < 250 || image.Height < 300 || image.Width > 6000 || image.Height > 6000)
                        throw new InvalidOperationException("Photograph dimensions must be at least 250×300 and at most 6000×6000 pixels.");
                    using (var bitmap = new Bitmap(image.Width, image.Height))
                    using (var graphics = Graphics.FromImage(bitmap))
                    using (var output = new MemoryStream())
                    {
                        graphics.Clear(Color.White);
                        graphics.DrawImage(image, 0, 0, image.Width, image.Height);
                        bitmap.Save(output, ImageFormat.Jpeg);
                        return output.ToArray();
                    }
                }
            }
            catch (InvalidOperationException) { throw; }
            catch { throw new InvalidOperationException("The uploaded file is not a valid JPG or PNG image."); }
        }

        public static void Upload(string reference, string personNic, byte[] image, string actorNic)
        {
            if (!CanUse(actorNic, MediaPage, true)) throw new UnauthorizedAccessException("Media upload action permission is required.");
            if (string.IsNullOrWhiteSpace(reference) || string.IsNullOrWhiteSpace(personNic))
                throw new InvalidOperationException("Select an approved request and verified person.");
            byte[] photo = ValidateAndNormalizePhoto(image);
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(photo);
            using (var conn = new SqlConnection(AppConnection))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        var cards = ReadCard(conn, tx, reference, true);
                        if (cards.Rows.Count != 1) throw new InvalidOperationException("Request or personnel match is ambiguous.");
                        DataRow card = cards.Rows[0];
                        if (!Approved(card)) throw new InvalidOperationException("Director approval is required before photo upload.");
                        if (card["IssuedAt"] != DBNull.Value) throw new InvalidOperationException("Issued cards cannot have their photograph replaced.");
                        VerifyPerson(card, personNic);
                        int cardId = Convert.ToInt32(card["ID"]);
                        byte[] previous = null;
                        using (var cmd = new SqlCommand("SELECT PhotoSHA256 FROM dbo.IDCard_Media_Upload WITH (UPDLOCK,HOLDLOCK) WHERE CardID=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", cardId);
                            object old = cmd.ExecuteScalar();
                            if (old != null && old != DBNull.Value) previous = (byte[])old;
                        }
                        using (var cmd = new SqlCommand(@"
                            UPDATE [SLCG_HRMS].dbo.SLCG_Person SET HRMS_PHOTO=@photo
                            WHERE NATIONAL_ID=@nic;
                            IF @@ROWCOUNT<>1 THROW 51011,'HRMS photograph update must affect exactly one person',1;
                            IF EXISTS(SELECT 1 FROM dbo.IDCard_Media_Upload WHERE CardID=@id)
                                UPDATE dbo.IDCard_Media_Upload SET PersonNIC=@nic,PhotoSHA256=@hash,
                                    PhotoBytes=@size,UploadedByNIC=@actor,UploadedAt=SYSUTCDATETIME()
                                WHERE CardID=@id;
                            ELSE INSERT dbo.IDCard_Media_Upload
                                (CardID,MSG_RefID,PersonNIC,PhotoSHA256,PhotoBytes,UploadedByNIC)
                                VALUES(@id,@ref,@nic,@hash,@size,@actor);
                            INSERT dbo.IDCard_Media_Audit
                                (CardID,MSG_RefID,PersonNIC,PhotoSHA256,PhotoBytes,PreviousPhotoSHA256,UploadedByNIC)
                            VALUES(@id,@ref,@nic,@hash,@size,@previous,@actor);", conn, tx))
                        {
                            cmd.Parameters.Add("@photo", SqlDbType.VarBinary, -1).Value = photo;
                            cmd.Parameters.AddWithValue("@id", cardId);
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.Parameters.AddWithValue("@nic", personNic.Trim());
                            cmd.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = hash;
                            cmd.Parameters.AddWithValue("@size", photo.Length);
                            cmd.Parameters.AddWithValue("@actor", actorNic.Trim());
                            cmd.Parameters.Add("@previous", SqlDbType.Binary, 32).Value = (object)previous ?? DBNull.Value;
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        private static DataRow ReadyCard(SqlConnection conn, SqlTransaction tx, string reference, bool allowIssued)
        {
            var cards = ReadCard(conn, tx, reference, true);
            if (cards.Rows.Count != 1) throw new InvalidOperationException("Request reference or HRMS match is missing or ambiguous.");
            DataRow card = cards.Rows[0];
            if (!Approved(card)) throw new InvalidOperationException("Director approval is incomplete.");
            VerifyPerson(card, Convert.ToString(card["NationalIdentityCardNo"]));
            if (card["MediaPersonNIC"] == DBNull.Value || card["HRMS_PHOTO"] == DBNull.Value ||
                ((byte[])card["HRMS_PHOTO"]).Length == 0 ||
                !string.Equals(Convert.ToString(card["MediaPersonNIC"]).Trim(),
                    Convert.ToString(card["NationalIdentityCardNo"]).Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Media Unit photograph upload is incomplete.");
            if (!allowIssued && card["IssuedAt"] != DBNull.Value)
                throw new InvalidOperationException("This ID card was already issued.");
            return card;
        }

        public static DataRow Printable(string reference, string actorNic)
        {
            if (!CanUse(actorNic, PrintingPage, true)) throw new UnauthorizedAccessException("Printing action permission is required.");
            using (var conn = new SqlConnection(AppConnection))
            {
                conn.Open();
                return ReadyCard(conn, null, reference, true);
            }
        }

        public static void ConfirmIssue(string reference, string actorNic)
        {
            if (!CanUse(actorNic, PrintingPage, true)) throw new UnauthorizedAccessException("Issuing action permission is required.");
            using (var conn = new SqlConnection(AppConnection))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        DataRow card = ReadyCard(conn, tx, reference, false);
                        using (var cmd = new SqlCommand(@"
                            INSERT dbo.IDCard_Issuance(CardID,MSG_RefID,PersonNIC,IssuedByNIC)
                            VALUES(@id,@ref,@nic,@actor)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", card["ID"]);
                            cmd.Parameters.AddWithValue("@ref", reference);
                            cmd.Parameters.AddWithValue("@nic", Convert.ToString(card["NationalIdentityCardNo"]).Trim());
                            cmd.Parameters.AddWithValue("@actor", actorNic.Trim());
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        private static byte[] Bmp(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            using (var source = new MemoryStream((byte[])value))
            using (var image = Image.FromStream(source))
            using (var output = new MemoryStream())
            {
                image.Save(output, ImageFormat.Bmp);
                return output.ToArray();
            }
        }

        public static byte[] RenderPdf(DataRow card, string reportPath)
        {
            var table = new DataTable("IDPrint");
            foreach (string field in new[] { "NIC_Number","Card_Number","SurName","Other_Name","Rank_Rate",
                "OFFNumberType","OFFNumber","Designation","ExpDate","IssueDate","height","BloaadGroup",
                "IdentificationMark" }) table.Columns.Add(field, typeof(string));
            foreach (string field in new[] { "UserPhoto","UserSignature","IssueSignature","Qr" })
                table.Columns.Add(field, typeof(byte[]));
            var row = table.NewRow();
            row["NIC_Number"] = Convert.ToString(card["NationalIdentityCardNo"]);
            row["Card_Number"] = Convert.ToString(card["CG204ACardNumber"]);
            row["SurName"] = Convert.ToString(card["Surname"]);
            row["Other_Name"] = Convert.ToString(card["OtherNames"]);
            row["Rank_Rate"] = Convert.ToString(card["RankRate"]);
            row["OFFNumberType"] = Convert.ToString(card["SLCG_ID_TYPE"]);
            row["OFFNumber"] = Convert.ToString(card["OfficialNumber"]);
            row["Designation"] = Convert.ToString(card["ShipEstablishment"]);
            row["ExpDate"] = card["NewIdentityCardValidTill"] == DBNull.Value ? "" :
                Convert.ToDateTime(card["NewIdentityCardValidTill"]).ToString("dd.MM.yyyy");
            row["IssueDate"] = card["NewIdentityCardIssueDate"] == DBNull.Value ? "" :
                Convert.ToDateTime(card["NewIdentityCardIssueDate"]).ToString("dd.MM.yyyy");
            row["height"] = Convert.ToString(card["Height"]);
            row["BloaadGroup"] = Convert.ToString(card["BloodGroup"]);
            row["IdentificationMark"] = Convert.ToString(card["IdentificationMark"]);
            row["UserPhoto"] = Bmp(card["HRMS_PHOTO"]) ?? (object)DBNull.Value;
            row["UserSignature"] = Bmp(card["PersonSignature"]) ?? (object)DBNull.Value;
            row["IssueSignature"] = Bmp(card["IssuerSignature"]) ?? (object)DBNull.Value;
            row["Qr"] = Bmp(card["QRCode"]) ?? (object)DBNull.Value;
            table.Rows.Add(row);
            using (var report = new LocalReport())
            {
                report.ReportPath = reportPath;
                report.DataSources.Add(new ReportDataSource("DataSet1", table));
                string mime, encoding, extension;
                string[] streams;
                Warning[] warnings;
                const string deviceInfo = "<DeviceInfo><OutputFormat>PDF</OutputFormat><PageWidth>8.27in</PageWidth>" +
                    "<PageHeight>11.69in</PageHeight><MarginTop>1in</MarginTop><MarginBottom>1in</MarginBottom>" +
                    "<MarginLeft>1in</MarginLeft><MarginRight>1in</MarginRight></DeviceInfo>";
                return report.Render("PDF", deviceInfo, out mime, out encoding, out extension, out streams, out warnings);
            }
        }
    }
}
