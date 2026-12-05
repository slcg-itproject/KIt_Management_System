using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using CG_Dashboard;

internal static class IDCardIntegrationHarness
{
    private static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    private static void Denied(Action action, string message)
    {
        try { action(); throw new Exception(message + " unexpectedly succeeded"); }
        catch (UnauthorizedAccessException) { }
        catch (InvalidOperationException) { }
        catch (SqlException) { }
    }
    private static byte[] Photo()
    {
        using (var bitmap = new Bitmap(320, 420))
        using (var graphics = Graphics.FromImage(bitmap))
        using (var stream = new MemoryStream())
        {
            graphics.Clear(Color.LightBlue);
            graphics.FillEllipse(Brushes.DarkBlue, 80, 60, 160, 160);
            graphics.FillRectangle(Brushes.DarkBlue, 90, 230, 140, 160);
            bitmap.Save(stream, ImageFormat.Jpeg);
            return stream.ToArray();
        }
    }
    private static object Scalar(string database, string sql)
    {
        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings[database].ConnectionString))
        using (var cmd = new SqlCommand(sql, conn))
        { conn.Open(); return cmd.ExecuteScalar(); }
    }
    public static int Main()
    {
        try
        {
            Check(IDCardWorkflow.CanUse("TEST-APP", IDCardWorkflow.MediaPage, true), "Media action grant failed");
            Check(!IDCardWorkflow.CanUse("TEST-OTHER", IDCardWorkflow.MediaPage, true) &&
                  IDCardWorkflow.CanUse("TEST-OTHER", IDCardWorkflow.MediaPage, false), "Media view-only failed");
            Check(IDCardWorkflow.CanUse("TEST-APP2", IDCardWorkflow.PrintingPage, true) &&
                  !IDCardWorkflow.CanUse("TEST-OTHER", IDCardWorkflow.PrintingPage, true), "Printing permissions failed");
            Check(!IDCardWorkflow.CanUse("TEST-SUB", IDCardWorkflow.MediaPage, false), "Ordinary user gained media access");
            Check(IDCardWorkflow.CanUse("882403211v", IDCardWorkflow.MediaPage, true) &&
                  IDCardWorkflow.CanUse("882403211V", IDCardWorkflow.PrintingPage, true), "Super admin access failed");
            foreach (string q in new[] { "9001", "Card Person One", "CARD-NIC-1", "Person" })
                Check(IDCardWorkflow.SearchPersonnel(q).Rows.Count >= 1, "Personnel search failed for " + q);
            Console.WriteLine("Personnel search and access/action permissions passed");

            Denied(() => IDCardWorkflow.Printable("CARD-PENDING-1", "TEST-APP2"), "Pending Director print");
            Denied(() => IDCardWorkflow.Printable("CARD-APPROVED-1", "TEST-APP2"), "Approved without photo print");
            Denied(() => IDCardWorkflow.Upload("CARD-PENDING-1", "CARD-NIC-1", Photo(), "TEST-APP"), "Unapproved upload");
            Denied(() => IDCardWorkflow.Upload("CARD-APPROVED-1", "CARD-NIC-2", Photo(), "TEST-APP"), "Wrong personnel upload");
            Denied(() => IDCardWorkflow.Upload("CARD-APPROVED-1", "CARD-NIC-1", Photo(), "TEST-OTHER"), "View-only upload");
            Denied(() => IDCardWorkflow.Upload("CARD-APPROVED-1", "CARD-NIC-1", new byte[]{1,2,3}, "TEST-APP"), "Invalid image upload");
            byte[] photo = Photo();
            IDCardWorkflow.Upload("CARD-APPROVED-1", "CARD-NIC-1", photo, "TEST-APP");
            Check(Convert.ToInt32(Scalar("CGHRMS", "SELECT DATALENGTH(HRMS_PHOTO) FROM dbo.SLCG_Person WHERE NATIONAL_ID='CARD-NIC-1'")) > 0,
                "Official HRMS photograph not updated");
            Check(Convert.ToInt32(Scalar("CGDash", "SELECT COUNT(*) FROM dbo.IDCard_Media_Audit WHERE MSG_RefID='CARD-APPROVED-1'")) >= 1,
                "Media audit missing");
            Check(IDCardWorkflow.Requests("CARD-APPROVED-1", null, null, "Ready").Rows.Count == 1,
                "Approved plus photo did not become ready");
            Console.WriteLine("Upload, HRMS photo, audit, and readiness passed");

            DataRow card = IDCardWorkflow.Printable("CARD-APPROVED-1", "TEST-APP2");
            foreach (string side in new[] { "IDPRINT.rdlc", "ReportBack.rdlc" })
            {
                byte[] pdf = IDCardWorkflow.RenderPdf(card, Path.Combine("CG_Dashboard", "Reports", side));
                Check(pdf.Length > 5000 && pdf[0] == '%' && pdf[1] == 'P' && pdf[2] == 'D' && pdf[3] == 'F',
                    side + " did not render a PDF");
                File.WriteAllBytes(Path.Combine("tests", side + ".pdf"), pdf);
                Console.WriteLine(side + " PDF bytes=" + pdf.Length);
            }
            Denied(() => IDCardWorkflow.ConfirmIssue("CARD-APPROVED-1", "TEST-OTHER"), "View-only issue");
            IDCardWorkflow.ConfirmIssue("CARD-APPROVED-1", "TEST-APP2");
            Denied(() => IDCardWorkflow.ConfirmIssue("CARD-APPROVED-1", "TEST-APP2"), "Duplicate issue");
            Denied(() => IDCardWorkflow.Upload("CARD-APPROVED-1", "CARD-NIC-1", photo, "TEST-APP"), "Issued photo replacement");
            Check(IDCardWorkflow.Requests("CARD-APPROVED-1", null, null, "Issued").Rows.Count == 1 &&
                  IDCardWorkflow.Requests("CARD-APPROVED-1", null, null, "Ready").Rows.Count == 0,
                  "Issued history or ready removal failed");
            Check(Convert.ToInt32(Scalar("CGDash", "SELECT COUNT(*) FROM dbo.CG_IdentityCard WHERE MSG_RefID='CARD-APPROVED-1'")) == 1,
                  "Original card request was removed");
            Console.WriteLine("Front/back PDF rendering and unique issuance history passed");

            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE dbo.Member_Sign_Up SET U_Status='Deactive' WHERE NIC_Number='882403211v'", conn))
                    Denied(() => cmd.ExecuteNonQuery(), "Protected super admin deactivation");
                using (var cmd = new SqlCommand("DELETE dbo.Member_Sign_Up WHERE NIC_Number='882403211v'", conn))
                    Denied(() => cmd.ExecuteNonQuery(), "Protected super admin deletion");
            }
            Check(IDCardWorkflow.CanUse("882403211v", IDCardWorkflow.PrintingPage, true), "Super admin lost privileges");
            Console.WriteLine("Protected super administrator database checks passed");
            IDCardWorkflow.Upload("CARD-APPROVED-2", "CARD-NIC-2", photo, "TEST-APP");
            Check(IDCardWorkflow.Requests("CARD-APPROVED-2", null, null, "Ready").Rows.Count == 1,
                "Second approved request was not left ready for UI printing tests");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
