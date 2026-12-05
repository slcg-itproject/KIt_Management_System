using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Drone_operation : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private const int PageSize = 25;
        private int CurrentPage
        {
            get { return (int?)ViewState["DronePage"] ?? 0; }
            set { ViewState["DronePage"] = Math.Max(0, value); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack)
            {
                Calendar1.SelectedDate = DateTime.Today;
                Label3.Text = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                BindRecords();
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label3.Text = Calendar1.SelectedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        protected void btnSearchDrone_Click(object sender, EventArgs e) { CurrentPage = 0; BindRecords(); }
        protected void btnClearDrone_Click(object sender, EventArgs e)
        {
            txtDroneKeyword.Text = txtDroneRegion.Text = txtDroneFrom.Text = txtDroneTo.Text = "";
            CurrentPage = 0;
            BindRecords();
        }
        protected void btnPreviousDrone_Click(object sender, EventArgs e) { CurrentPage--; BindRecords(); }
        protected void btnNextDrone_Click(object sender, EventArgs e) { CurrentPage++; BindRecords(); }

        private bool TryFilters(out DateTime? from, out DateTime? to)
        {
            from = to = null;
            DateTime value;
            if (!string.IsNullOrWhiteSpace(txtDroneFrom.Text))
            {
                if (!DateTime.TryParseExact(txtDroneFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out value)) return false;
                from = value;
            }
            if (!string.IsNullOrWhiteSpace(txtDroneTo.Text))
            {
                if (!DateTime.TryParseExact(txtDroneTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out value)) return false;
                to = value;
            }
            return !from.HasValue || !to.HasValue || from.Value <= to.Value;
        }

        private void AddFilters(SqlCommand command, DateTime? from, DateTime? to)
        {
            command.Parameters.Add("@keyword", SqlDbType.NVarChar, 400).Value = txtDroneKeyword.Text.Trim();
            command.Parameters.Add("@region", SqlDbType.NVarChar, 40).Value = txtDroneRegion.Text.Trim();
            command.Parameters.Add("@from", SqlDbType.Date).Value = from.HasValue ? (object)from.Value : DBNull.Value;
            command.Parameters.Add("@to", SqlDbType.Date).Value = to.HasValue ? (object)to.Value : DBNull.Value;
        }

        private void BindRecords()
        {
            DateTime? from, to;
            if (!TryFilters(out from, out to))
            {
                lblDroneMessage.Text = "Enter valid dates with From on or before To.";
                return;
            }
            lblDroneMessage.Text = "";
            const string where = @" WHERE (@from IS NULL OR R_Date >= @from)
                AND (@to IS NULL OR R_Date <= @to)
                AND (@region = '' OR Region LIKE '%' + @region + '%')
                AND (@keyword = '' OR Region LIKE '%' + @keyword + '%' OR Location LIKE '%' + @keyword + '%'
                    OR Remarks LIKE '%' + @keyword + '%' OR F_From LIKE '%' + @keyword + '%'
                    OR F_To LIKE '%' + @keyword + '%')";
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var count = new SqlCommand("SELECT COUNT(*) FROM dbo.Drone_Operation" + where, connection))
                {
                    AddFilters(count, from, to);
                    var total = Convert.ToInt32(count.ExecuteScalar());
                    if (CurrentPage > 0 && CurrentPage * PageSize >= total)
                        CurrentPage = Math.Max(0, (total - 1) / PageSize);
                    lblDroneCount.Text = total + " matching records";
                    lblDronePage.Text = "Page " + (CurrentPage + 1);
                    btnPreviousDrone.Enabled = CurrentPage > 0;
                    btnNextDrone.Enabled = (CurrentPage + 1) * PageSize < total;
                }
                using (var query = new SqlCommand(@"SELECT Region, R_Date AS [Date], F_From AS [From], F_To AS [To], Location, Remarks
                    FROM dbo.Drone_Operation" + where + @"
                    ORDER BY R_Date DESC, ID DESC OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY", connection))
                {
                    AddFilters(query, from, to);
                    query.Parameters.Add("@offset", SqlDbType.Int).Value = CurrentPage * PageSize;
                    query.Parameters.Add("@size", SqlDbType.Int).Value = PageSize;
                    var table = new DataTable();
                    using (var adapter = new SqlDataAdapter(query)) adapter.Fill(table);
                    GridView1.DataSource = table;
                    GridView1.DataBind();
                    if (table.Rows.Count == 0) lblDroneMessage.Text = "No drone operations match these filters.";
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (Calendar1.SelectedDate == DateTime.MinValue || string.IsNullOrWhiteSpace(TextBox7.Text) ||
                TextBox7.Text.Length > 200 || TextBox2.Text.Length > 400 || TextBox5.Text.Length > 20 || TextBox6.Text.Length > 20)
            {
                lblDroneMessage.Text = "Select a date and enter a location. Check the field lengths.";
                return;
            }
            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(@"INSERT INTO dbo.Drone_Operation
                    (Region,R_Date,F_From,F_To,Location,Remarks)
                    VALUES (@region,@date,@from,@to,@location,@remarks)", connection))
                {
                    command.Parameters.Add("@region", SqlDbType.VarChar, 20).Value = DropDownList3.SelectedValue;
                    command.Parameters.Add("@date", SqlDbType.Date).Value = Calendar1.SelectedDate.Date;
                    command.Parameters.Add("@from", SqlDbType.VarChar, 20).Value = TextBox5.Text.Trim();
                    command.Parameters.Add("@to", SqlDbType.VarChar, 20).Value = TextBox6.Text.Trim();
                    command.Parameters.Add("@location", SqlDbType.VarChar, 200).Value = TextBox7.Text.Trim();
                    command.Parameters.Add("@remarks", SqlDbType.VarChar, 400).Value = TextBox2.Text.Trim();
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                TextBox2.Text = TextBox5.Text = TextBox6.Text = TextBox7.Text = "";
                CurrentPage = 0;
                BindRecords();
                lblDroneMessage.Text = "Drone operation saved.";
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("Drone operation save failed: " + error);
                lblDroneMessage.Text = "The drone operation could not be saved.";
            }
        }
    }
}
