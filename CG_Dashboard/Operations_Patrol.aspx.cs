using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Operations_Patrol : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack) txtStart.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
        }

        private bool GetPatrolId(out int id)
        {
            return int.TryParse(txtPatrolID.Text, out id) && id > 0;
        }

        private bool ValidateForm(out DateTime start, out DateTime? end, out int officers, out int senior, out int junior)
        {
            start = DateTime.MinValue;
            end = null;
            officers = senior = junior = 0;
            DateTime endValue = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(txtRegion.Text) || string.IsNullOrWhiteSpace(txtLocationFrom.Text) ||
                txtRegion.Text.Length > 20 || txtStation.Text.Length > 100 || txtLocationFrom.Text.Length > 200 ||
                txtLocationTo.Text.Length > 200 || txtRemarks.Text.Length > 1000 ||
                !DateTime.TryParse(txtStart.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out start) ||
                (!string.IsNullOrWhiteSpace(txtEnd.Text) && !DateTime.TryParse(txtEnd.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out endValue)) ||
                !int.TryParse(txtOfficers.Text, out officers) || officers < 0 ||
                !int.TryParse(txtSenior.Text, out senior) || senior < 0 ||
                !int.TryParse(txtJunior.Text, out junior) || junior < 0)
                return false;
            if (!string.IsNullOrWhiteSpace(txtEnd.Text)) end = endValue;
            return !end.HasValue || end.Value >= start;
        }

        private static void AddText(SqlCommand command, string name, int size, string value, bool optional = false)
        {
            command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = optional && string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value : value.Trim();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            DateTime start; DateTime? end; int officers, senior, junior;
            if (!ValidateForm(out start, out end, out officers, out senior, out junior))
            {
                lblStatus.Text = "Enter a region, start time and start location. Check end time and nonnegative personnel counts.";
                return;
            }
            int id = 0;
            var updating = !string.IsNullOrWhiteSpace(txtPatrolID.Text);
            if (updating && !GetPatrolId(out id)) { lblStatus.Text = "Enter a valid patrol ID."; return; }
            var actor = Convert.ToString(Session["NIC_Number"]);
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = updating ? @"UPDATE dbo.OperationsPatrol SET
                                PatrolType=@type, Region=@region, Station=@station, StartDateTime=@start,
                                EndDateTime=@end, LocationFrom=@fromLocation, LocationTo=@toLocation,
                                Officers=@officers, SeniorSailors=@senior, JuniorSailors=@junior,
                                Remarks=@remarks, Status=@status, UpdatedBy=@actor, UpdatedAt=SYSUTCDATETIME()
                                WHERE PatrolID=@id" : @"INSERT dbo.OperationsPatrol
                                (PatrolType,Region,Station,StartDateTime,EndDateTime,LocationFrom,LocationTo,
                                Officers,SeniorSailors,JuniorSailors,Remarks,Status,CreatedBy)
                                VALUES (@type,@region,@station,@start,@end,@fromLocation,@toLocation,
                                @officers,@senior,@junior,@remarks,@status,@actor);
                                SELECT CONVERT(int,SCOPE_IDENTITY())";
                            AddText(command, "@type", 40, ddlPatrolType.SelectedValue);
                            AddText(command, "@region", 20, txtRegion.Text);
                            AddText(command, "@station", 100, txtStation.Text, true);
                            command.Parameters.Add("@start", SqlDbType.DateTime2).Value = start;
                            command.Parameters.Add("@end", SqlDbType.DateTime2).Value = end.HasValue ? (object)end.Value : DBNull.Value;
                            AddText(command, "@fromLocation", 200, txtLocationFrom.Text);
                            AddText(command, "@toLocation", 200, txtLocationTo.Text, true);
                            command.Parameters.Add("@officers", SqlDbType.Int).Value = officers;
                            command.Parameters.Add("@senior", SqlDbType.Int).Value = senior;
                            command.Parameters.Add("@junior", SqlDbType.Int).Value = junior;
                            AddText(command, "@remarks", 1000, txtRemarks.Text, true);
                            AddText(command, "@status", 20, ddlStatus.SelectedValue);
                            AddText(command, "@actor", 50, actor);
                            if (updating)
                            {
                                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                                if (command.ExecuteNonQuery() != 1) { transaction.Rollback(); lblStatus.Text = "Patrol not found."; return; }
                            }
                            else id = Convert.ToInt32(command.ExecuteScalar());
                        }
                        using (var audit = new SqlCommand(@"INSERT dbo.OperationsPatrolAudit (PatrolID,ActionName,ActionBy,Details)
                            VALUES (@id,@action,@actor,@details)", connection, transaction))
                        {
                            audit.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            AddText(audit, "@action", 20, updating ? "Update" : "Create");
                            AddText(audit, "@actor", 50, actor);
                            AddText(audit, "@details", 1000, ddlStatus.SelectedValue);
                            audit.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        txtPatrolID.Text = id.ToString(CultureInfo.InvariantCulture);
                        lblStatus.Text = "Patrol " + id + " saved.";
                    }
                }
                RefreshPersonnel(id);
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("Patrol save failed: " + error);
                lblStatus.Text = "The patrol could not be saved.";
            }
        }

        protected void btnLoad_Click(object sender, EventArgs e)
        {
            int id;
            if (!GetPatrolId(out id)) { lblStatus.Text = "Enter a valid patrol ID."; return; }
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT * FROM dbo.OperationsPatrol WHERE PatrolID=@id", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) { lblStatus.Text = "Patrol not found."; return; }
                    ddlPatrolType.SelectedValue = Convert.ToString(reader["PatrolType"]);
                    ddlStatus.SelectedValue = Convert.ToString(reader["Status"]);
                    txtRegion.Text = Convert.ToString(reader["Region"]);
                    txtStation.Text = Convert.ToString(reader["Station"]);
                    txtStart.Text = Convert.ToDateTime(reader["StartDateTime"]).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
                    txtEnd.Text = reader["EndDateTime"] == DBNull.Value ? "" : Convert.ToDateTime(reader["EndDateTime"]).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
                    txtLocationFrom.Text = Convert.ToString(reader["LocationFrom"]);
                    txtLocationTo.Text = Convert.ToString(reader["LocationTo"]);
                    txtOfficers.Text = Convert.ToString(reader["Officers"]);
                    txtSenior.Text = Convert.ToString(reader["SeniorSailors"]);
                    txtJunior.Text = Convert.ToString(reader["JuniorSailors"]);
                    txtRemarks.Text = Convert.ToString(reader["Remarks"]);
                }
            }
            RefreshPersonnel(id);
            lblStatus.Text = "Patrol " + id + " loaded.";
        }

        private void RefreshPersonnel(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT OfficialNumber, DutyRole FROM dbo.OperationsPatrolPersonnel WHERE PatrolID=@id ORDER BY OfficialNumber", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                var table = new DataTable();
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                gvPersonnel.DataSource = table;
                gvPersonnel.DataBind();
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            int id;
            if (!GetPatrolId(out id) || string.IsNullOrWhiteSpace(txtOfficialNumber.Text) ||
                txtOfficialNumber.Text.Length > 30 || txtDutyRole.Text.Length > 100)
            { lblStatus.Text = "Load a patrol and enter a valid official number."; return; }
            var actor = Convert.ToString(Session["NIC_Number"]);
            try
            {
                using (var hrms = new SqlConnection(ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString))
                using (var lookup = new SqlCommand(@"SELECT TOP (1) 1 FROM dbo.SLCG_Person
                    WHERE OFFICIAL_NO_Navy=@official OR OCGN_SLCG_number=@official", hrms))
                {
                    lookup.Parameters.Add("@official", SqlDbType.VarChar, 30).Value = txtOfficialNumber.Text.Trim();
                    hrms.Open();
                    if (lookup.ExecuteScalar() == null)
                    {
                        lblStatus.Text = "Official number was not found in SLCG HRMS.";
                        return;
                    }
                }
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var command = new SqlCommand(@"INSERT dbo.OperationsPatrolPersonnel (PatrolID,OfficialNumber,DutyRole)
                            VALUES (@id,@official,@role)", connection, transaction))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            AddText(command, "@official", 30, txtOfficialNumber.Text);
                            AddText(command, "@role", 100, txtDutyRole.Text, true);
                            command.ExecuteNonQuery();
                        }
                        using (var audit = new SqlCommand(@"INSERT dbo.OperationsPatrolAudit (PatrolID,ActionName,ActionBy,Details)
                            VALUES (@id,N'Assign',@actor,@details)", connection, transaction))
                        {
                            audit.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            AddText(audit, "@actor", 50, actor);
                            AddText(audit, "@details", 1000, txtOfficialNumber.Text);
                            audit.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }
                RefreshPersonnel(id);
                txtOfficialNumber.Text = txtDutyRole.Text = "";
                lblStatus.Text = "Personnel assigned.";
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("Patrol assignment failed: " + error);
                lblStatus.Text = "Assignment failed. Check the patrol ID and whether this official number is already assigned.";
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtPatrolID.Text = txtRegion.Text = txtStation.Text = txtEnd.Text = txtLocationFrom.Text =
                txtLocationTo.Text = txtRemarks.Text = txtOfficialNumber.Text = txtDutyRole.Text = "";
            txtStart.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
            txtOfficers.Text = txtSenior.Text = txtJunior.Text = "0";
            ddlPatrolType.SelectedIndex = ddlStatus.SelectedIndex = 0;
            gvPersonnel.DataSource = null;
            gvPersonnel.DataBind();
            lblStatus.Text = "New patrol record.";
        }
    }
}
