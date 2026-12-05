using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Issue_History : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack)
            {
                txtStart.Text = new DateTime(DateTime.Today.Year,DateTime.Today.Month,1).ToString("yyyy-MM-dd");
                txtEnd.Text = DateTime.Today.ToString("yyyy-MM-dd");
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(@"SELECT SizeID,KitGroup+' / '+KitSize AS DisplayName
FROM dbo.UniformSizes WHERE IsActive=1 ORDER BY KitGroup,KitSize", con))
                {
                    con.Open(); ddlItem.DataSource = cmd.ExecuteReader();
                    ddlItem.DataTextField = "DisplayName"; ddlItem.DataValueField = "SizeID";
                    ddlItem.DataBind(); ddlItem.Items.Insert(0, new ListItem("All items", ""));
                }
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(@"SELECT DISTINCT KitGroup FROM dbo.UniformSizes
WHERE IsActive=1 AND KitGroup IS NOT NULL ORDER BY KitGroup", con))
                {
                    con.Open(); ddlCategory.DataSource = cmd.ExecuteReader();
                    ddlCategory.DataTextField = "KitGroup"; ddlCategory.DataValueField = "KitGroup";
                    ddlCategory.DataBind(); ddlCategory.Items.Insert(0, new ListItem("All categories", ""));
                }
                Search();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { Search(); }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCategory.SelectedIndex=0; ddlItem.SelectedIndex=0; txtStart.Text=""; txtEnd.Text="";
            txtPerson.Text=""; txtStation.Text=""; Search();
        }

        private DataTable GetResults()
        {
            DateTime start = DateTime.MinValue, end = DateTime.MinValue;
            if (!string.IsNullOrWhiteSpace(txtStart.Text) &&
                !DateTime.TryParseExact(txtStart.Text,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out start))
                throw new InvalidOperationException("Enter a valid start date.");
            if (!string.IsNullOrWhiteSpace(txtEnd.Text) &&
                !DateTime.TryParseExact(txtEnd.Text,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out end))
                throw new InvalidOperationException("Enter a valid end date.");
            if (!string.IsNullOrWhiteSpace(txtStart.Text) && !string.IsNullOrWhiteSpace(txtEnd.Text) && start>end)
                throw new InvalidOperationException("Start date cannot be later than end date.");
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"SELECT ui.IssueReferenceID,ui.IssueDate,ui.OfficialNo,ui.FullName,
ui.RankRate,ui.Station,s.KitGroup,s.KitSize,ii.IssuedQuantity,
ISNULL(src.NewQuantity,ii.IssuedQuantity) AS NewQuantity,
ISNULL(src.ReusableQuantity,0) AS ReusableQuantity,
ui.IssuedByName,ii.Remarks
FROM dbo.Uniform_Issue ui JOIN dbo.Uniform_Issue_Items ii ON ii.IssueReferenceID=ui.IssueReferenceID
JOIN dbo.UniformSizes s ON s.SizeID=ii.SizeID
LEFT JOIN dbo.Uniform_Stock_Source_Issue_Details src
 ON src.IssueReferenceID=ui.IssueReferenceID AND src.SizeID=ii.SizeID AND src.Fulfilled=1
WHERE ui.IssueStatus='Issued'
AND (@size IS NULL OR ii.SizeID=@size)
AND (@category='' OR s.KitGroup=@category)
AND (@start IS NULL OR ui.IssueDate>=@start)
AND (@end IS NULL OR ui.IssueDate<DATEADD(day,1,@end))
AND (@person='' OR ui.OfficialNo LIKE @personLike OR ui.NICNumber LIKE @personLike OR ui.FullName LIKE @personLike)
AND (@station='' OR ui.Station LIKE @stationLike)
ORDER BY ui.IssueDate DESC,ui.IssueReferenceID,s.KitGroup,s.KitSize", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                int size;
                cmd.Parameters.AddWithValue("@size", int.TryParse(ddlItem.SelectedValue,out size) ? (object)size : DBNull.Value);
                cmd.Parameters.AddWithValue("@category", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@start", string.IsNullOrWhiteSpace(txtStart.Text) ? (object)DBNull.Value : start.Date);
                cmd.Parameters.AddWithValue("@end", string.IsNullOrWhiteSpace(txtEnd.Text) ? (object)DBNull.Value : end.Date);
                cmd.Parameters.AddWithValue("@person", txtPerson.Text.Trim());
                cmd.Parameters.AddWithValue("@personLike", "%"+txtPerson.Text.Trim()+"%");
                cmd.Parameters.AddWithValue("@station", txtStation.Text.Trim());
                cmd.Parameters.AddWithValue("@stationLike", "%"+txtStation.Text.Trim()+"%");
                var table = new DataTable(); adapter.Fill(table); return table;
            }
        }

        private void Search()
        {
            try
            {
                var table = GetResults();
                gvIssues.DataSource = table; gvIssues.DataBind();
                long total = 0;
                foreach (DataRow row in table.Rows) total += Convert.ToInt64(row["IssuedQuantity"]);
                lblSummary.Text = Server.HtmlEncode("Category: "+ddlCategory.SelectedItem.Text+
                    " | Item: "+ddlItem.SelectedItem.Text+
                    " | Date range: "+txtStart.Text+" to "+txtEnd.Text+
                    " | Generated: "+DateTime.Now.ToString("yyyy-MM-dd HH:mm")+
                    " | By: "+Convert.ToString(Session["Login_ID"])+" | Total quantity: "+total);
                lblMessage.Text="";
            }
            catch (Exception ex)
            {
                gvIssues.DataSource=null; gvIssues.DataBind();
                lblSummary.Text="";
                System.Diagnostics.Trace.TraceError("Uniform issue history: "+ex);
                lblMessage.Text=Server.HtmlEncode(ex is InvalidOperationException ? ex.Message : "Unable to load issue history.");
                lblMessage.CssClass="alert alert-danger d-block";
            }
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            DataTable table;
            try { table=GetResults(); }
            catch (Exception ex) { lblMessage.Text=Server.HtmlEncode(ex.Message); return; }
            var text=new StringBuilder();
            foreach (DataColumn column in table.Columns) { if (text.Length>0) text.Append(','); text.Append(Csv(column.ColumnName)); }
            text.AppendLine();
            foreach (DataRow row in table.Rows)
            {
                for (int i=0;i<table.Columns.Count;i++)
                { if (i>0) text.Append(','); text.Append(Csv(Convert.ToString(row[i]))); }
                text.AppendLine();
            }
            Response.Clear(); Response.ContentType="text/csv";
            Response.AddHeader("Content-Disposition","attachment; filename=Uniform_Issue_History.csv");
            Response.ContentEncoding=Encoding.UTF8;
            Response.Write(text.ToString()); Response.End();
        }

        private static string Csv(string value)
        {
            value=value ?? "";
            // Prevent spreadsheet formula execution when report data is opened in Excel.
            if (value.Length>0 && "=+-@".IndexOf(value[0])>=0) value="'"+value;
            return "\""+value.Replace("\"","\"\"")+"\"";
        }
    }
}
