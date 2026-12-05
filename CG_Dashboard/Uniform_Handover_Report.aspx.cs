using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Handover_Report : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (IsPostBack) return;
            txtStart.Text = new DateTime(DateTime.Today.Year,DateTime.Today.Month,1).ToString("yyyy-MM-dd");
            txtEnd.Text = DateTime.Today.ToString("yyyy-MM-dd");
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"SELECT SizeID,KitGroup+' / '+KitSize AS DisplayName
FROM dbo.UniformSizes WHERE IsActive=1 ORDER BY KitGroup,KitSize", con))
            {
                con.Open(); ddlItem.DataSource = cmd.ExecuteReader();
                ddlItem.DataTextField = "DisplayName"; ddlItem.DataValueField = "SizeID";
                ddlItem.DataBind(); ddlItem.Items.Insert(0,new ListItem("All items",""));
            }
            Search();
        }

        protected void btnSearch_Click(object sender, EventArgs e) { Search(); }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtPerson.Text=""; txtStart.Text=""; txtEnd.Text="";
            ddlStatus.SelectedIndex=0; ddlItem.SelectedIndex=0; Search();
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
            using (var cmd = new SqlCommand(@"SELECT h.HandoverReference,h.SubmittedDate,h.PersonnelNIC,
h.OfficialNo,h.FullName,h.RankRate,h.Division,h.Station,s.KitGroup,s.KitSize,
d.RequestedQuantity,ISNULL(d.ReusableQuantity,0) AS ReusableQuantity,
ISNULL(d.DestroyedQuantity,0) AS DestroyedQuantity,h.Status
FROM dbo.Uniform_Handover_Master h
JOIN dbo.Uniform_Handover_Details d ON d.HandoverID=h.HandoverID
JOIN dbo.UniformSizes s ON s.SizeID=d.SizeID
WHERE (@person='' OR h.PersonnelNIC LIKE @personLike OR h.OfficialNo LIKE @personLike OR h.FullName LIKE @personLike)
AND (@status='' OR h.Status=@status)
AND (@size IS NULL OR d.SizeID=@size)
AND (@start IS NULL OR h.SubmittedDate>=@start)
AND (@end IS NULL OR h.SubmittedDate<DATEADD(day,1,@end))
ORDER BY h.SubmittedDate DESC,h.HandoverID DESC,s.KitGroup,s.KitSize", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                int size;
                cmd.Parameters.AddWithValue("@person",txtPerson.Text.Trim());
                cmd.Parameters.AddWithValue("@personLike","%"+txtPerson.Text.Trim()+"%");
                cmd.Parameters.AddWithValue("@status",ddlStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@size",int.TryParse(ddlItem.SelectedValue,out size) ? (object)size : DBNull.Value);
                cmd.Parameters.AddWithValue("@start",string.IsNullOrWhiteSpace(txtStart.Text) ? (object)DBNull.Value : start.Date);
                cmd.Parameters.AddWithValue("@end",string.IsNullOrWhiteSpace(txtEnd.Text) ? (object)DBNull.Value : end.Date);
                var table=new DataTable(); adapter.Fill(table); return table;
            }
        }

        private void Search()
        {
            try
            {
                var table=GetResults(); gvHandovers.DataSource=table; gvHandovers.DataBind();
                long returned=0,reusable=0,destroyed=0;
                foreach(DataRow row in table.Rows)
                {
                    returned+=Convert.ToInt64(row["RequestedQuantity"]);
                    reusable+=Convert.ToInt64(row["ReusableQuantity"]);
                    destroyed+=Convert.ToInt64(row["DestroyedQuantity"]);
                }
                lblSummary.Text=Server.HtmlEncode("Date range: "+txtStart.Text+" to "+txtEnd.Text+
                    " | Status: "+ddlStatus.SelectedItem.Text+" | Generated: "+DateTime.Now.ToString("yyyy-MM-dd HH:mm")+
                    " | By: "+Convert.ToString(Session["Login_ID"])+" | Returned: "+returned+
                    " | Reusable: "+reusable+" | Destroyed: "+destroyed);
                lblMessage.Text="";
            }
            catch(Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Uniform handover report: "+ex);
                gvHandovers.DataSource=null; gvHandovers.DataBind(); lblSummary.Text="";
                lblMessage.Text=Server.HtmlEncode(ex is InvalidOperationException ? ex.Message : "Unable to load handover report.");
                lblMessage.CssClass="alert alert-danger d-block";
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            DataTable table;
            try { table=GetResults(); }
            catch(Exception ex) { lblMessage.Text=Server.HtmlEncode(ex.Message); return; }
            var csv=new StringBuilder();
            for(int i=0;i<table.Columns.Count;i++)
            { if(i>0) csv.Append(','); csv.Append(Csv(table.Columns[i].ColumnName)); }
            csv.AppendLine();
            foreach(DataRow row in table.Rows)
            {
                for(int i=0;i<table.Columns.Count;i++)
                { if(i>0) csv.Append(','); csv.Append(Csv(Convert.ToString(row[i]))); }
                csv.AppendLine();
            }
            Response.Clear(); Response.ContentType="text/csv";
            Response.AddHeader("Content-Disposition","attachment; filename=Uniform_Handover_Report.csv");
            Response.ContentEncoding=Encoding.UTF8; Response.Write(csv.ToString()); Response.End();
        }

        private static string Csv(string value)
        {
            value=value ?? "";
            if(value.Length>0 && "=+-@".IndexOf(value[0])>=0) value="'"+value;
            return "\""+value.Replace("\"","\"\"")+"\"";
        }
    }
}
