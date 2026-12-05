using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class OperationsRecordBrowser : UserControl
    {
        private const int PageSize = 25;
        private static readonly Dictionary<string, string> Tables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Add_Diployment.aspx", "CG_Deployment" },
            { "Drone_operation.aspx", "Drone_Operation" },
            { "Operations_Patrol.aspx", "OperationsPatrol" },
            { "Fishing_vessels_in_Custody.aspx", "Fishing_Vessels_IN_Custody" },
            { "Leisure_Boats_yacht_Movement.aspx", "Leisure_Yacht_movement" },
            { "Long_Distance_Vehicle_Movement.aspx", "Long_Distance_Vehicle_Movement" },
            { "Ship_Craft.aspx", "Ship_Craft" },
            { "SLCG_Ships_Craft.aspx", "Ship_Craft" },
            { "Suspicious_Arrested_Boat.aspx", "Suspicious_Arrested_Boat" },
            { "Vessels_On_Distress_SAR.aspx", "Distress_SAR" },
            { "Wether Forecast.aspx", "Weather_forecast" },
            { "Whale_Watching_Kalpitiya.aspx", "Whele_Watching_Kalpitiya" },
            { "Whale_Watching_Mirissa.aspx", "Whele_Watching_Mirissa" },
            { "Whale_Watching_monitoring.aspx", "Whele_Watching_Duty" }
        };
        private static readonly HashSet<string> AllowedTableOverrides = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "Ship_Craft", "OperationsVehicle", "OperationsDrone", "OperationsAssetMaintenance" };
        public string TableKey { get; set; }
        private readonly List<string> columns = new List<string>();
        private string tableName;
        private string dateColumn;
        private string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private int PageNumber
        {
            get { return (int?)ViewState["PageNumber"] ?? 0; }
            set { ViewState["PageNumber"] = Math.Max(0, value); }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (!string.IsNullOrEmpty(TableKey) && AllowedTableOverrides.Contains(TableKey))
                tableName = TableKey;
            else if (!Tables.TryGetValue(Path.GetFileName(HttpUtility.UrlDecode(Page.Request.Path)), out tableName))
            {
                pnlBrowser.Visible = false;
                return;
            }
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(@"SELECT c.name FROM sys.columns c
                JOIN sys.tables t ON t.object_id=c.object_id
                WHERE t.schema_id=SCHEMA_ID('dbo') AND t.name=@table
                AND c.system_type_id NOT IN (34,35,99,165,173,189)
                ORDER BY c.column_id", connection))
            {
                command.Parameters.Add("@table", SqlDbType.NVarChar, 128).Value = tableName;
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) columns.Add(reader.GetString(0));
            }
            if (columns.Count == 0) { pnlBrowser.Visible = false; return; }
            ddlField.Items.Add(new ListItem("All fields", ""));
            foreach (var column in columns) ddlField.Items.Add(new ListItem(column.Replace('_', ' '), column));
            dateColumn = new[] { "R_Date", "Deployment_Date", "Arrested_Date", "NOP_Date", "ReportedAt", "CreatedAt" }
                .FirstOrDefault(name => columns.Contains(name, StringComparer.OrdinalIgnoreCase));
            txtFrom.Enabled = txtTo.Enabled = dateColumn != null;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (pnlBrowser.Visible && !IsPostBack) BindRecords();
        }

        private static string Quote(string name) { return "[" + name.Replace("]", "]]" ) + "]"; }

        private bool TryDates(out DateTime? from, out DateTime? to)
        {
            from = to = null;
            DateTime value;
            if (!string.IsNullOrWhiteSpace(txtFrom.Text))
            {
                if (!DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out value)) return false;
                from = value;
            }
            if (!string.IsNullOrWhiteSpace(txtTo.Text))
            {
                if (!DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out value)) return false;
                to = value;
            }
            return !from.HasValue || !to.HasValue || from <= to;
        }

        private string FilterSql(DateTime? from, DateTime? to)
        {
            var predicates = new List<string>();
            if (from.HasValue && dateColumn != null) predicates.Add(Quote(dateColumn) + " >= @from");
            if (to.HasValue && dateColumn != null) predicates.Add(Quote(dateColumn) + " < DATEADD(day, 1, @to)");
            if (!string.IsNullOrWhiteSpace(txtValue.Text))
            {
                if (!string.IsNullOrEmpty(ddlField.SelectedValue) && columns.Contains(ddlField.SelectedValue))
                    predicates.Add("CONVERT(nvarchar(4000)," + Quote(ddlField.SelectedValue) + ") LIKE @value");
                else
                    predicates.Add("(" + string.Join(" OR ", columns.Select(c => "CONVERT(nvarchar(4000)," + Quote(c) + ") LIKE @value")) + ")");
            }
            return predicates.Count == 0 ? "" : " WHERE " + string.Join(" AND ", predicates);
        }

        private void AddParameters(SqlCommand command, DateTime? from, DateTime? to)
        {
            if (from.HasValue) command.Parameters.Add("@from", SqlDbType.Date).Value = from.Value;
            if (to.HasValue) command.Parameters.Add("@to", SqlDbType.Date).Value = to.Value;
            if (!string.IsNullOrWhiteSpace(txtValue.Text))
                command.Parameters.Add("@value", SqlDbType.NVarChar, 402).Value = "%" + txtValue.Text.Trim() + "%";
        }

        private string OrderSql()
        {
            var sort = Convert.ToString(ViewState["SortColumn"]);
            if (!columns.Contains(sort, StringComparer.OrdinalIgnoreCase))
                sort = columns.Contains("ID", StringComparer.OrdinalIgnoreCase) ? "ID" :
                    dateColumn ?? columns[0];
            var direction = string.Equals(Convert.ToString(ViewState["SortDirection"]), "ASC", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
            var tie = columns.Contains("ID", StringComparer.OrdinalIgnoreCase) && !sort.Equals("ID", StringComparison.OrdinalIgnoreCase)
                ? ", [ID] DESC" : "";
            return " ORDER BY " + Quote(sort) + " " + direction + tie;
        }

        private void BindRecords()
        {
            if (columns.Count == 0) return;
            DateTime? from, to;
            if (!TryDates(out from, out to))
            {
                lblMessage.Text = "Enter valid dates with From on or before To.";
                return;
            }
            lblMessage.Text = "";
            var source = " FROM dbo." + Quote(tableName) + FilterSql(from, to);
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                int total;
                using (var count = new SqlCommand("SELECT COUNT(*)" + source, connection))
                {
                    AddParameters(count, from, to);
                    total = Convert.ToInt32(count.ExecuteScalar());
                }
                if (PageNumber > 0 && PageNumber * PageSize >= total)
                    PageNumber = Math.Max(0, (total - 1) / PageSize);
                using (var query = new SqlCommand("SELECT " + string.Join(",", columns.Select(Quote)) + source +
                    OrderSql() + " OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY", connection))
                {
                    AddParameters(query, from, to);
                    query.Parameters.Add("@offset", SqlDbType.Int).Value = PageNumber * PageSize;
                    query.Parameters.Add("@size", SqlDbType.Int).Value = PageSize;
                    var data = new DataTable();
                    using (var adapter = new SqlDataAdapter(query)) adapter.Fill(data);
                    gvRecords.DataSource = data;
                    gvRecords.DataBind();
                }
                lblCount.Text = total + " matching records";
                lblPage.Text = "Page " + (PageNumber + 1);
                btnPrevious.Enabled = PageNumber > 0;
                btnNext.Enabled = (PageNumber + 1) * PageSize < total;
                if (total == 0) lblMessage.Text = "No records match these filters.";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { PageNumber = 0; BindRecords(); }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlField.SelectedIndex = 0;
            txtValue.Text = txtFrom.Text = txtTo.Text = "";
            PageNumber = 0;
            BindRecords();
        }
        protected void btnPrevious_Click(object sender, EventArgs e) { PageNumber--; BindRecords(); }
        protected void btnNext_Click(object sender, EventArgs e) { PageNumber++; BindRecords(); }
        protected void gvRecords_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (!columns.Contains(e.SortExpression, StringComparer.OrdinalIgnoreCase)) return;
            var old = Convert.ToString(ViewState["SortColumn"]);
            ViewState["SortDirection"] = string.Equals(old, e.SortExpression, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(Convert.ToString(ViewState["SortDirection"]), "ASC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
            ViewState["SortColumn"] = e.SortExpression;
            PageNumber = 0;
            BindRecords();
        }

        private static string Csv(string value)
        {
            if (!string.IsNullOrEmpty(value) && "=+-@".IndexOf(value[0]) >= 0) value = "'" + value;
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Page.Request.RawUrl)) { Page.Response.Redirect("~/AccessDenied.aspx"); return; }
            DateTime? from, to;
            if (!TryDates(out from, out to)) { lblMessage.Text = "Correct the date range before export."; return; }
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT " + string.Join(",", columns.Select(Quote)) +
                " FROM dbo." + Quote(tableName) + FilterSql(from, to) + OrderSql(), connection))
            {
                AddParameters(command, from, to);
                connection.Open();
                Page.Response.Clear();
                Page.Response.ContentType = "text/csv";
                Page.Response.AddHeader("Content-Disposition", "attachment; filename=operations-records.csv");
                Page.Response.Write("\uFEFF" + string.Join(",", columns.Select(Csv)) + "\r\n");
                using (var reader = command.ExecuteReader(CommandBehavior.SequentialAccess))
                    while (reader.Read())
                    {
                        var values = new string[columns.Count];
                        for (int i = 0; i < values.Length; i++) values[i] = Csv(reader.IsDBNull(i) ? "" : Convert.ToString(reader.GetValue(i), CultureInfo.InvariantCulture));
                        Page.Response.Write(string.Join(",", values) + "\r\n");
                    }
                Page.Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
    }
}
