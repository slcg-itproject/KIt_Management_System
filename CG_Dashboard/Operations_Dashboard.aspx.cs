using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Operations_Dashboard : Page
    {
        private sealed class Source
        {
            public readonly string Name, Url, Table, DateColumn, RegionColumn, ExtraCondition;
            public Source(string name, string url, string table, string dateColumn, string regionColumn = null, string extraCondition = null)
            { Name = name; Url = url; Table = table; DateColumn = dateColumn; RegionColumn = regionColumn; ExtraCondition = extraCondition; }
        }

        private static readonly Source[] Sources =
        {
            new Source("Deployments", "Add_Diployment.aspx", "CG_Deployment", "Deployment_Date"),
            new Source("Drone operations", "Drone_operation.aspx", "Drone_Operation", "R_Date", "Region"),
            new Source("Fishing vessels in custody", "Fishing_vessels_in_Custody.aspx", "Fishing_Vessels_IN_Custody", "Arrested_Date", "Regional_Director", "Released_Date IS NULL"),
            new Source("Leisure boat movements", "Leisure_Boats_yacht_Movement.aspx", "Leisure_Yacht_movement", "R_Date"),
            new Source("Vehicle movements", "Long_Distance_Vehicle_Movement.aspx", "Long_Distance_Vehicle_Movement", "R_Date"),
            new Source("Ship and craft records", "Ship_Craft.aspx", "Ship_Craft", "NOP_Date", "AssignedRegion"),
            new Source("Suspicious and arrested boats", "Suspicious_Arrested_Boat.aspx", "Suspicious_Arrested_Boat", "Arrested_Date", "Region"),
            new Source("Distress and SAR incidents", "Vessels_On_Distress_SAR.aspx", "Distress_SAR", "Reported_Date"),
            new Source("Weather forecasts", "Wether Forecast.aspx", "Weather_forecast", "R_Date"),
            new Source("Whale watching Kalpitiya", "Whale_Watching_Kalpitiya.aspx", "Whele_Watching_Kalpitiya", "R_Date"),
            new Source("Whale watching Mirissa", "Whale_Watching_Mirissa.aspx", "Whele_Watching_Mirissa", "R_Date"),
            new Source("Whale watching monitoring", "Whale_Watching_monitoring.aspx", "Whele_Watching_Duty", "R_Date"),
            new Source("Active patrols", "Operations_Patrol.aspx", "OperationsPatrol", "StartDateTime", "Region", "Status=N'Active'"),
            new Source("Operational vehicles", "Operations_Assets.aspx", "OperationsVehicle", "CreatedAt", "AssignedRegion", "OperationalStatus=N'Operational'"),
            new Source("Operational drones", "Operations_Assets.aspx", "OperationsDrone", "CreatedAt", "AssignedRegion", "OperationalStatus=N'Operational'"),
            new Source("Open asset maintenance defects", "Operations_Assets.aspx", "OperationsAssetMaintenance", "ReportedAt", null, "Status IN (N'Open',N'In progress')")
        };

        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack) BindSummary();
        }

        protected void btnSearch_Click(object sender, EventArgs e) { BindSummary(); }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtFrom.Text = txtTo.Text = txtRegion.Text = "";
            BindSummary();
        }

        private bool TryDates(out DateTime? from, out DateTime? to)
        {
            from = to = null;
            DateTime parsed;
            if (!string.IsNullOrWhiteSpace(txtFrom.Text))
            {
                if (!DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)) return false;
                from = parsed;
            }
            if (!string.IsNullOrWhiteSpace(txtTo.Text))
            {
                if (!DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)) return false;
                to = parsed;
            }
            return !from.HasValue || !to.HasValue || from <= to;
        }

        private void BindSummary()
        {
            DateTime? from, to;
            if (!TryDates(out from, out to)) { lblMessage.Text = "Enter a valid date range."; return; }
            var rows = new DataTable();
            rows.Columns.Add("Module", typeof(string));
            rows.Columns.Add("Records", typeof(string));
            rows.Columns.Add("Latest", typeof(string));
            rows.Columns.Add("Url", typeof(string));
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (var source in Sources)
                {
                    if (!AccessControlService.HasAccess(source.Url)) continue;
                    if (!string.IsNullOrWhiteSpace(txtRegion.Text) && source.RegionColumn == null)
                    {
                        rows.Rows.Add(source.Name, "N/A for region", "", source.Url);
                        continue;
                    }
                    var conditions = new List<string>();
                    if (from.HasValue) conditions.Add("[" + source.DateColumn + "]>=@from");
                    if (to.HasValue) conditions.Add("[" + source.DateColumn + "]<DATEADD(day,1,@to)");
                    if (!string.IsNullOrWhiteSpace(txtRegion.Text)) conditions.Add("[" + source.RegionColumn + "]=@region");
                    if (source.ExtraCondition != null) conditions.Add(source.ExtraCondition);
                    var predicate = conditions.Count == 0 ? "" : " WHERE " + string.Join(" AND ", conditions);
                    // All identifiers and extra conditions come from the fixed source registry above.
                    using (var command = new SqlCommand("SELECT COUNT(*),MAX([" + source.DateColumn + "]) FROM dbo.[" + source.Table + "]" + predicate, connection))
                    {
                        if (from.HasValue) command.Parameters.Add("@from", SqlDbType.Date).Value = from.Value;
                        if (to.HasValue) command.Parameters.Add("@to", SqlDbType.Date).Value = to.Value;
                        if (!string.IsNullOrWhiteSpace(txtRegion.Text)) command.Parameters.Add("@region", SqlDbType.NVarChar, 20).Value = txtRegion.Text.Trim();
                        using (var reader = command.ExecuteReader())
                        {
                            reader.Read();
                            var latest = reader.IsDBNull(1) ? "" : Convert.ToDateTime(reader[1]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            rows.Rows.Add(source.Name, Convert.ToString(reader[0]), latest, source.Url);
                        }
                    }
                }
            }
            gvSummary.DataSource = rows;
            gvSummary.DataBind();
            lblMessage.Text = "Updated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + ". Counts come from live records.";
        }
    }
}
