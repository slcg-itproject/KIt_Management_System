using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Web;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class HRMSDocument : Page
    {
        private DataTable Record()
        {
            string nic = Session["HRMSDocumentNIC"] as string;
            if (string.IsNullOrWhiteSpace(nic) || !AccessControlService.HasAccess("/SLCG_Registration.aspx"))
                throw new UnauthorizedAccessException();
            var table = new DataTable();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString))
            using (var command = new SqlCommand(@"SELECT TOP 1 FULL_NAME,NATIONAL_ID,OFFICIAL_NO_Navy,OCGN_SLCG_number,RANK_RATE,BRANCH,BASE,Station,mobile,PERMANENT_ADDRESS FROM SLCG_Person WHERE NATIONAL_ID=@nic", connection))
            {
                command.Parameters.Add("@nic", SqlDbType.VarChar, 30).Value = nic;
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(table);
            }
            if (table.Rows.Count != 1) throw new InvalidOperationException("The inserted HRMS record was not found.");
            return table;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            DataRow row = Record().Rows[0];
            generatedDate.Text = DateTime.Now.ToString("dd MMMM yyyy");
            personName.Text = E(row, "FULL_NAME"); personNic.Text = E(row, "NATIONAL_ID");
            navyNo.Text = E(row, "OFFICIAL_NO_Navy"); slcgNo.Text = E(row, "OCGN_SLCG_number");
            rank.Text = E(row, "RANK_RATE"); branch.Text = E(row, "BRANCH");
            station.Text = E(row, "BASE") + " / " + E(row, "Station");
            mobile.Text = E(row, "mobile"); address.Text = E(row, "PERMANENT_ADDRESS");
        }

        private static string E(DataRow row, string column) { return HttpUtility.HtmlEncode(Convert.ToString(row[column])); }
        private static string X(string value) { return System.Security.SecurityElement.Escape(value ?? "") ?? ""; }

        protected void Continue_Click(object sender, EventArgs e)
        {
            Record();
            Session["HRMSServiceSearchNIC"] = Session["HRMSDocumentNIC"];
            Session.Remove("HRMSDocumentNIC");
            Response.Redirect("~/SLCGService.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void ExportWord_Click(object sender, EventArgs e)
        {
            DataRow row = Record().Rows[0];
            var document = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>");
            AddParagraph(document, "SRI LANKA COAST GUARD"); AddParagraph(document, "HRMS PERSONNEL REGISTRATION RECORD");
            foreach (string field in new[] { "FULL_NAME", "NATIONAL_ID", "OFFICIAL_NO_Navy", "OCGN_SLCG_number", "RANK_RATE", "BRANCH", "BASE", "Station", "mobile", "PERMANENT_ADDRESS" })
                AddParagraph(document, field.Replace('_', ' ') + ": " + Convert.ToString(row[field]));
            AddParagraph(document, "Prepared by: ____________________    Verified by: ____________________");
            document.Append("<w:sectPr><w:pgSz w:w=\"11906\" w:h=\"16838\"/><w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1134\"/></w:sectPr></w:body></w:document>");
            using (var stream = new MemoryStream())
            {
                using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
                {
                    Write(zip, "[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/></Types>");
                    Write(zip, "_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
                    Write(zip, "word/document.xml", document.ToString());
                }
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AddHeader("Content-Disposition", "attachment; filename=HRMS-Record.docx");
                Response.BinaryWrite(stream.ToArray());
                Response.Flush();
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private static void AddParagraph(StringBuilder document, string value)
        { document.Append("<w:p><w:r><w:t xml:space=\"preserve\">").Append(X(value)).Append("</w:t></w:r></w:p>"); }
        private static void Write(ZipArchive zip, string name, string xml)
        { using (var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false))) writer.Write(xml); }
    }
}
