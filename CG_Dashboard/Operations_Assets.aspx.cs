using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class Operations_Assets : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private string Actor { get { return Convert.ToString(Session["NIC_Number"]); } }
        private static object Optional(string value) { return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim(); }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!IsPostBack) txtReportedAt.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
        }

        private bool TryAssetId(out int id) { return int.TryParse(txtAssetID.Text, out id) && id > 0; }
        private bool TryMaintenanceId(out int id) { return int.TryParse(txtMaintenanceID.Text, out id) && id > 0; }
        private static void AddText(SqlCommand cmd, string name, int size, string value, bool optional = false)
        {
            cmd.Parameters.Add(name, SqlDbType.NVarChar, size).Value = optional ? Optional(value) : (object)value.Trim();
        }

        private bool ValidateAsset()
        {
            var kind = ddlAssetKind.SelectedValue;
            if (txtRegion.Text.Length > 20 || txtStation.Text.Length > 100 || txtNotes.Text.Length > 1000) return false;
            if (kind == "Ship") return !string.IsNullOrWhiteSpace(txtAssetName.Text) && txtAssetName.Text.Length <= 100 &&
                txtIdentifier.Text.Length <= 60 && txtAssetClass.Text.Length <= 60;
            if (kind == "Vehicle") return !string.IsNullOrWhiteSpace(txtIdentifier.Text) && txtIdentifier.Text.Length <= 30 &&
                !string.IsNullOrWhiteSpace(txtAssetClass.Text) && txtAssetClass.Text.Length <= 50;
            return kind == "Drone" && !string.IsNullOrWhiteSpace(txtIdentifier.Text) && txtIdentifier.Text.Length <= 60 &&
                txtAssetName.Text.Length <= 100 && txtAssetClass.Text.Length <= 100;
        }

        protected void btnSaveAsset_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (!ValidateAsset()) { lblStatus.Text = "Enter the required asset identifier, name or type and check field lengths."; return; }
            var updating = !string.IsNullOrWhiteSpace(txtAssetID.Text);
            int id = 0;
            if (updating && !TryAssetId(out id)) { lblStatus.Text = "Enter a valid asset ID."; return; }
            var kind = ddlAssetKind.SelectedValue;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = connection.CreateCommand())
                        {
                            cmd.Transaction = transaction;
                            if (kind == "Ship")
                            {
                                cmd.CommandText = updating ? @"UPDATE dbo.Ship_Craft SET Ship_Craft=@name,Location=@station,
                                    OP_NOP_Status=@status,NOP_Date=@nopDate,Description=@notes,Classification=@class,
                                    OfficialNumber=@identifier,AssignedRegion=@region WHERE ShipCraftID=@id" :
                                    @"INSERT dbo.Ship_Craft (Ship_Craft,Location,OP_NOP_Status,NOP_Date,Description,
                                    Classification,OfficialNumber,AssignedRegion)
                                    VALUES (@name,@station,@status,@nopDate,@notes,@class,@identifier,@region);
                                    SELECT CONVERT(int,SCOPE_IDENTITY())";
                                AddText(cmd, "@name", 100, txtAssetName.Text);
                                AddText(cmd, "@station", 100, txtStation.Text, true);
                                AddText(cmd, "@status", 30, ddlAssetStatus.SelectedValue == "Operational" ? "OP" : "N/OP");
                                cmd.Parameters.Add("@nopDate", SqlDbType.Date).Value = ddlAssetStatus.SelectedValue == "Operational" ? (object)DBNull.Value : DateTime.Today;
                                AddText(cmd, "@notes", 1000, txtNotes.Text, true);
                                AddText(cmd, "@class", 60, txtAssetClass.Text, true);
                                AddText(cmd, "@identifier", 60, txtIdentifier.Text, true);
                                AddText(cmd, "@region", 20, txtRegion.Text, true);
                            }
                            else if (kind == "Vehicle")
                            {
                                cmd.CommandText = updating ? @"UPDATE dbo.OperationsVehicle SET RegistrationNumber=@identifier,
                                    VehicleType=@class,AssignedRegion=@region,AssignedStation=@station,
                                    OperationalStatus=@status,Notes=@notes,UpdatedBy=@actor,UpdatedAt=SYSUTCDATETIME()
                                    WHERE VehicleID=@id" : @"INSERT dbo.OperationsVehicle
                                    (RegistrationNumber,VehicleType,AssignedRegion,AssignedStation,OperationalStatus,Notes,CreatedBy)
                                    VALUES (@identifier,@class,@region,@station,@status,@notes,@actor);
                                    SELECT CONVERT(int,SCOPE_IDENTITY())";
                                AddText(cmd, "@identifier", 30, txtIdentifier.Text);
                                AddText(cmd, "@class", 50, txtAssetClass.Text);
                                AddText(cmd, "@region", 20, txtRegion.Text, true);
                                AddText(cmd, "@station", 100, txtStation.Text, true);
                                AddText(cmd, "@status", 30, ddlAssetStatus.SelectedValue);
                                AddText(cmd, "@notes", 1000, txtNotes.Text, true);
                                AddText(cmd, "@actor", 50, Actor);
                            }
                            else
                            {
                                cmd.CommandText = updating ? @"UPDATE dbo.OperationsDrone SET SerialNumber=@identifier,
                                    DroneName=@name,DroneModel=@class,AssignedRegion=@region,AssignedStation=@station,
                                    OperationalStatus=@status,Notes=@notes,UpdatedBy=@actor,UpdatedAt=SYSUTCDATETIME()
                                    WHERE DroneID=@id" : @"INSERT dbo.OperationsDrone
                                    (SerialNumber,DroneName,DroneModel,AssignedRegion,AssignedStation,OperationalStatus,Notes,CreatedBy)
                                    VALUES (@identifier,@name,@class,@region,@station,@status,@notes,@actor);
                                    SELECT CONVERT(int,SCOPE_IDENTITY())";
                                AddText(cmd, "@identifier", 60, txtIdentifier.Text);
                                AddText(cmd, "@name", 100, txtAssetName.Text, true);
                                AddText(cmd, "@class", 100, txtAssetClass.Text, true);
                                AddText(cmd, "@region", 20, txtRegion.Text, true);
                                AddText(cmd, "@station", 100, txtStation.Text, true);
                                AddText(cmd, "@status", 30, ddlAssetStatus.SelectedValue);
                                AddText(cmd, "@notes", 1000, txtNotes.Text, true);
                                AddText(cmd, "@actor", 50, Actor);
                            }
                            if (updating)
                            {
                                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                                if (cmd.ExecuteNonQuery() != 1) { transaction.Rollback(); lblStatus.Text = "Asset not found."; return; }
                            }
                            else id = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        WriteAudit(connection, transaction, kind, id, updating ? "Update" : "Create", ddlAssetStatus.SelectedValue);
                        transaction.Commit();
                    }
                }
                txtAssetID.Text = id.ToString(CultureInfo.InvariantCulture);
                lblStatus.Text = kind + " asset " + id + " saved.";
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("Operations asset save failed: " + error);
                lblStatus.Text = "Asset could not be saved. Check the identifier for duplicates.";
            }
        }

        private void WriteAudit(SqlConnection connection, SqlTransaction transaction, string kind, int id, string action, string details)
        {
            using (var audit = new SqlCommand(@"INSERT dbo.OperationsAssetAudit
                (AssetKind,AssetID,ActionName,ActionBy,Details) VALUES (@kind,@id,@action,@actor,@details)", connection, transaction))
            {
                AddText(audit, "@kind", 20, kind);
                audit.Parameters.Add("@id", SqlDbType.Int).Value = id;
                AddText(audit, "@action", 30, action);
                AddText(audit, "@actor", 50, Actor);
                AddText(audit, "@details", 1000, details, true);
                audit.ExecuteNonQuery();
            }
        }

        protected void btnLoadAsset_Click(object sender, EventArgs e)
        {
            int id;
            if (!TryAssetId(out id)) { lblStatus.Text = "Enter a valid asset ID."; return; }
            var kind = ddlAssetKind.SelectedValue;
            var sql = kind == "Ship" ? @"SELECT Ship_Craft AS Name,OfficialNumber AS Identifier,
                Classification AS Class,AssignedRegion AS Region,Location AS Station,OP_NOP_Status AS Status,
                Description AS Notes FROM dbo.Ship_Craft WHERE ShipCraftID=@id" : kind == "Vehicle" ?
                @"SELECT CAST(NULL AS nvarchar(100)) AS Name,RegistrationNumber AS Identifier,VehicleType AS Class,
                AssignedRegion AS Region,AssignedStation AS Station,OperationalStatus AS Status,Notes
                FROM dbo.OperationsVehicle WHERE VehicleID=@id" :
                @"SELECT DroneName AS Name,SerialNumber AS Identifier,DroneModel AS Class,
                AssignedRegion AS Region,AssignedStation AS Station,OperationalStatus AS Status,Notes
                FROM dbo.OperationsDrone WHERE DroneID=@id";
            using (var connection = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) { lblStatus.Text = "Asset not found."; return; }
                    txtAssetName.Text = Convert.ToString(reader["Name"]);
                    txtIdentifier.Text = Convert.ToString(reader["Identifier"]);
                    txtAssetClass.Text = Convert.ToString(reader["Class"]);
                    txtRegion.Text = Convert.ToString(reader["Region"]);
                    txtStation.Text = Convert.ToString(reader["Station"]);
                    txtNotes.Text = Convert.ToString(reader["Notes"]);
                    var status = Convert.ToString(reader["Status"]);
                    if (kind == "Ship") status = status == "OP" || status == "1" ? "Operational" : "Non-operational";
                    if (ddlAssetStatus.Items.FindByValue(status) != null) ddlAssetStatus.SelectedValue = status;
                }
            }
            lblStatus.Text = kind + " asset " + id + " loaded.";
        }

        protected void btnNewAsset_Click(object sender, EventArgs e)
        {
            txtAssetID.Text = txtIdentifier.Text = txtAssetName.Text = txtAssetClass.Text =
                txtRegion.Text = txtStation.Text = txtNotes.Text = "";
            ddlAssetStatus.SelectedIndex = 0;
            lblStatus.Text = "New asset record.";
        }

        protected void btnSaveMaintenance_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            int assetId, maintenanceId = 0;
            var updating = !string.IsNullOrWhiteSpace(txtMaintenanceID.Text);
            DateTime reported, completedValue = DateTime.MinValue;
            decimal costValue = 0;
            if (!TryAssetId(out assetId) || (updating && !TryMaintenanceId(out maintenanceId)) ||
                !DateTime.TryParse(txtReportedAt.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out reported) ||
                (!string.IsNullOrWhiteSpace(txtCompletedAt.Text) && !DateTime.TryParse(txtCompletedAt.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out completedValue)) ||
                (!string.IsNullOrWhiteSpace(txtCompletedAt.Text) && completedValue < reported) ||
                (ddlMaintenanceStatus.SelectedValue == "Completed" && string.IsNullOrWhiteSpace(txtCompletedAt.Text)) ||
                string.IsNullOrWhiteSpace(txtDefect.Text) || txtDefect.Text.Length > 1000 || txtWork.Text.Length > 2000 ||
                (!string.IsNullOrWhiteSpace(txtCost.Text) && (!decimal.TryParse(txtCost.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out costValue) || costValue < 0)))
            { lblStatus.Text = "Check the asset ID, dates, defect and nonnegative cost."; return; }
            var kind = ddlAssetKind.SelectedValue;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        using (var cmd = connection.CreateCommand())
                        {
                            cmd.Transaction = transaction;
                            cmd.CommandText = updating ? @"UPDATE dbo.OperationsAssetMaintenance SET
                                ReportedAt=@reported,CompletedAt=@completed,Defect=@defect,WorkPerformed=@work,
                                Cost=@cost,Status=@status,UpdatedBy=@actor,UpdatedAt=SYSUTCDATETIME()
                                WHERE MaintenanceID=@maintenance AND ((@ship IS NOT NULL AND ShipCraftID=@ship) OR
                                (@vehicle IS NOT NULL AND VehicleID=@vehicle) OR (@drone IS NOT NULL AND DroneID=@drone))" :
                                @"INSERT dbo.OperationsAssetMaintenance
                                (ShipCraftID,VehicleID,DroneID,ReportedAt,CompletedAt,Defect,WorkPerformed,Cost,Status,CreatedBy)
                                VALUES (@ship,@vehicle,@drone,@reported,@completed,@defect,@work,@cost,@status,@actor);
                                SELECT CONVERT(int,SCOPE_IDENTITY())";
                            cmd.Parameters.Add("@ship", SqlDbType.Int).Value = kind == "Ship" ? (object)assetId : DBNull.Value;
                            cmd.Parameters.Add("@vehicle", SqlDbType.Int).Value = kind == "Vehicle" ? (object)assetId : DBNull.Value;
                            cmd.Parameters.Add("@drone", SqlDbType.Int).Value = kind == "Drone" ? (object)assetId : DBNull.Value;
                            cmd.Parameters.Add("@reported", SqlDbType.DateTime2).Value = reported;
                            cmd.Parameters.Add("@completed", SqlDbType.DateTime2).Value = string.IsNullOrWhiteSpace(txtCompletedAt.Text) ? (object)DBNull.Value : completedValue;
                            AddText(cmd, "@defect", 1000, txtDefect.Text);
                            AddText(cmd, "@work", 2000, txtWork.Text, true);
                            var cost = cmd.Parameters.Add("@cost", SqlDbType.Decimal);
                            cost.Precision = 18; cost.Scale = 2;
                            cost.Value = string.IsNullOrWhiteSpace(txtCost.Text) ? (object)DBNull.Value : costValue;
                            AddText(cmd, "@status", 30, ddlMaintenanceStatus.SelectedValue);
                            AddText(cmd, "@actor", 50, Actor);
                            if (updating)
                            {
                                cmd.Parameters.Add("@maintenance", SqlDbType.Int).Value = maintenanceId;
                                if (cmd.ExecuteNonQuery() != 1) { transaction.Rollback(); lblStatus.Text = "Maintenance record not found for this asset."; return; }
                            }
                            else maintenanceId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        WriteAudit(connection, transaction, "Maintenance", maintenanceId, updating ? "Update" : "Create", kind + " " + assetId);
                        transaction.Commit();
                    }
                }
                txtMaintenanceID.Text = maintenanceId.ToString(CultureInfo.InvariantCulture);
                lblStatus.Text = "Maintenance record " + maintenanceId + " saved.";
            }
            catch (SqlException error)
            {
                System.Diagnostics.Trace.TraceError("Operations maintenance save failed: " + error);
                lblStatus.Text = "Maintenance record could not be saved. Check that the asset exists.";
            }
        }

        protected void btnLoadMaintenance_Click(object sender, EventArgs e)
        {
            int id;
            if (!TryMaintenanceId(out id)) { lblStatus.Text = "Enter a valid maintenance ID."; return; }
            using (var connection = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.OperationsAssetMaintenance WHERE MaintenanceID=@id", connection))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) { lblStatus.Text = "Maintenance record not found."; return; }
                    var kind = reader["ShipCraftID"] != DBNull.Value ? "Ship" : reader["VehicleID"] != DBNull.Value ? "Vehicle" : "Drone";
                    ddlAssetKind.SelectedValue = kind;
                    txtAssetID.Text = Convert.ToString(reader[kind == "Ship" ? "ShipCraftID" : kind == "Vehicle" ? "VehicleID" : "DroneID"]);
                    txtReportedAt.Text = Convert.ToDateTime(reader["ReportedAt"]).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
                    txtCompletedAt.Text = reader["CompletedAt"] == DBNull.Value ? "" : Convert.ToDateTime(reader["CompletedAt"]).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
                    txtDefect.Text = Convert.ToString(reader["Defect"]);
                    txtWork.Text = Convert.ToString(reader["WorkPerformed"]);
                    txtCost.Text = Convert.ToString(reader["Cost"], CultureInfo.InvariantCulture);
                    ddlMaintenanceStatus.SelectedValue = Convert.ToString(reader["Status"]);
                }
            }
            lblStatus.Text = "Maintenance record " + id + " loaded.";
        }

        protected void btnNewMaintenance_Click(object sender, EventArgs e)
        {
            txtMaintenanceID.Text = txtCompletedAt.Text = txtDefect.Text = txtWork.Text = txtCost.Text = "";
            txtReportedAt.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
            ddlMaintenanceStatus.SelectedIndex = 0;
            lblStatus.Text = "New maintenance record.";
        }
    }
}
