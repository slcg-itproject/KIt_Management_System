SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.Ship_Craft', N'ShipCraftID') IS NULL
        ALTER TABLE dbo.Ship_Craft ADD ShipCraftID int IDENTITY(1,1) NOT NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.Ship_Craft') AND type='PK')
        ALTER TABLE dbo.Ship_Craft ADD CONSTRAINT PK_Ship_Craft_ShipCraftID PRIMARY KEY (ShipCraftID);
    IF COL_LENGTH(N'dbo.Ship_Craft', N'Classification') IS NULL
        ALTER TABLE dbo.Ship_Craft ADD Classification nvarchar(60) NULL;
    IF COL_LENGTH(N'dbo.Ship_Craft', N'OfficialNumber') IS NULL
        ALTER TABLE dbo.Ship_Craft ADD OfficialNumber nvarchar(60) NULL;
    IF COL_LENGTH(N'dbo.Ship_Craft', N'AssignedRegion') IS NULL
        ALTER TABLE dbo.Ship_Craft ADD AssignedRegion nvarchar(20) NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Ship_Craft') AND name=N'UX_Ship_Craft_OfficialNumber')
        EXEC sp_executesql N'CREATE UNIQUE INDEX UX_Ship_Craft_OfficialNumber ON dbo.Ship_Craft (OfficialNumber) WHERE OfficialNumber IS NOT NULL';

    IF OBJECT_ID(N'dbo.OperationsVehicle', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsVehicle (
            VehicleID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsVehicle PRIMARY KEY,
            RegistrationNumber nvarchar(30) NOT NULL,
            VehicleType nvarchar(50) NOT NULL,
            AssignedRegion nvarchar(20) NULL,
            AssignedStation nvarchar(100) NULL,
            OperationalStatus nvarchar(30) NOT NULL CONSTRAINT DF_OperationsVehicle_Status DEFAULT (N'Operational'),
            Notes nvarchar(1000) NULL,
            CreatedBy nvarchar(50) NOT NULL,
            CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_OperationsVehicle_CreatedAt DEFAULT (SYSUTCDATETIME()),
            UpdatedBy nvarchar(50) NULL,
            UpdatedAt datetime2(0) NULL,
            CONSTRAINT UQ_OperationsVehicle_Registration UNIQUE (RegistrationNumber),
            CONSTRAINT CK_OperationsVehicle_Status CHECK (OperationalStatus IN (N'Operational',N'Non-operational',N'Inactive'))
        );
    END;

    IF OBJECT_ID(N'dbo.OperationsDrone', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsDrone (
            DroneID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsDrone PRIMARY KEY,
            SerialNumber nvarchar(60) NOT NULL,
            DroneName nvarchar(100) NULL,
            DroneModel nvarchar(100) NULL,
            AssignedRegion nvarchar(20) NULL,
            AssignedStation nvarchar(100) NULL,
            OperationalStatus nvarchar(30) NOT NULL CONSTRAINT DF_OperationsDrone_Status DEFAULT (N'Operational'),
            Notes nvarchar(1000) NULL,
            CreatedBy nvarchar(50) NOT NULL,
            CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_OperationsDrone_CreatedAt DEFAULT (SYSUTCDATETIME()),
            UpdatedBy nvarchar(50) NULL,
            UpdatedAt datetime2(0) NULL,
            CONSTRAINT UQ_OperationsDrone_Serial UNIQUE (SerialNumber),
            CONSTRAINT CK_OperationsDrone_Status CHECK (OperationalStatus IN (N'Operational',N'Non-operational',N'Inactive'))
        );
    END;

    IF OBJECT_ID(N'dbo.OperationsAssetMaintenance', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsAssetMaintenance (
            MaintenanceID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsAssetMaintenance PRIMARY KEY,
            ShipCraftID int NULL,
            VehicleID int NULL,
            DroneID int NULL,
            ReportedAt datetime2(0) NOT NULL,
            CompletedAt datetime2(0) NULL,
            Defect nvarchar(1000) NOT NULL,
            WorkPerformed nvarchar(2000) NULL,
            Cost decimal(18,2) NULL,
            Status nvarchar(30) NOT NULL CONSTRAINT DF_OperationsAssetMaintenance_Status DEFAULT (N'Open'),
            CreatedBy nvarchar(50) NOT NULL,
            CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_OperationsAssetMaintenance_CreatedAt DEFAULT (SYSUTCDATETIME()),
            UpdatedBy nvarchar(50) NULL,
            UpdatedAt datetime2(0) NULL,
            CONSTRAINT FK_OperationsAssetMaintenance_Ship FOREIGN KEY (ShipCraftID) REFERENCES dbo.Ship_Craft(ShipCraftID),
            CONSTRAINT FK_OperationsAssetMaintenance_Vehicle FOREIGN KEY (VehicleID) REFERENCES dbo.OperationsVehicle(VehicleID),
            CONSTRAINT FK_OperationsAssetMaintenance_Drone FOREIGN KEY (DroneID) REFERENCES dbo.OperationsDrone(DroneID),
            CONSTRAINT CK_OperationsAssetMaintenance_OneAsset CHECK (
                (CASE WHEN ShipCraftID IS NULL THEN 0 ELSE 1 END) +
                (CASE WHEN VehicleID IS NULL THEN 0 ELSE 1 END) +
                (CASE WHEN DroneID IS NULL THEN 0 ELSE 1 END) = 1),
            CONSTRAINT CK_OperationsAssetMaintenance_Dates CHECK (CompletedAt IS NULL OR CompletedAt >= ReportedAt),
            CONSTRAINT CK_OperationsAssetMaintenance_Cost CHECK (Cost IS NULL OR Cost >= 0),
            CONSTRAINT CK_OperationsAssetMaintenance_Status CHECK (Status IN (N'Open',N'In progress',N'Completed',N'Cancelled'))
        );
    END;

    IF OBJECT_ID(N'dbo.OperationsAssetAudit', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OperationsAssetAudit (
            AuditID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_OperationsAssetAudit PRIMARY KEY,
            AssetKind nvarchar(20) NOT NULL,
            AssetID int NOT NULL,
            ActionName nvarchar(30) NOT NULL,
            ActionBy nvarchar(50) NOT NULL,
            ActionAt datetime2(0) NOT NULL CONSTRAINT DF_OperationsAssetAudit_At DEFAULT (SYSUTCDATETIME()),
            Details nvarchar(1000) NULL,
            CONSTRAINT CK_OperationsAssetAudit_Kind CHECK (AssetKind IN (N'Ship',N'Vehicle',N'Drone',N'Maintenance'))
        );
    END;

    IF COL_LENGTH(N'dbo.CG_Deployment', N'ShipCraftID') IS NULL
        ALTER TABLE dbo.CG_Deployment ADD ShipCraftID int NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_CG_Deployment_ShipCraft')
        EXEC sp_executesql N'ALTER TABLE dbo.CG_Deployment ADD CONSTRAINT FK_CG_Deployment_ShipCraft FOREIGN KEY (ShipCraftID) REFERENCES dbo.Ship_Craft(ShipCraftID);';
    IF COL_LENGTH(N'dbo.Long_Distance_Vehicle_Movement', N'VehicleID') IS NULL
        ALTER TABLE dbo.Long_Distance_Vehicle_Movement ADD VehicleID int NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_LongDistanceVehicleMovement_Vehicle')
        EXEC sp_executesql N'ALTER TABLE dbo.Long_Distance_Vehicle_Movement ADD CONSTRAINT FK_LongDistanceVehicleMovement_Vehicle FOREIGN KEY (VehicleID) REFERENCES dbo.OperationsVehicle(VehicleID);';
    IF COL_LENGTH(N'dbo.Drone_Operation', N'DroneID') IS NULL
        ALTER TABLE dbo.Drone_Operation ADD DroneID int NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_DroneOperation_Drone')
        EXEC sp_executesql N'ALTER TABLE dbo.Drone_Operation ADD CONSTRAINT FK_DroneOperation_Drone FOREIGN KEY (DroneID) REFERENCES dbo.OperationsDrone(DroneID);';
    IF COL_LENGTH(N'dbo.Drone_Operation', N'OperatorOfficialNumber') IS NULL
        ALTER TABLE dbo.Drone_Operation ADD OperatorOfficialNumber nvarchar(30) NULL;
    IF COL_LENGTH(N'dbo.Drone_Operation', N'MissionPurpose') IS NULL
        ALTER TABLE dbo.Drone_Operation ADD MissionPurpose nvarchar(300) NULL;
    IF COL_LENGTH(N'dbo.Drone_Operation', N'Observations') IS NULL
        ALTER TABLE dbo.Drone_Operation ADD Observations nvarchar(1000) NULL;
    IF COL_LENGTH(N'dbo.Long_Distance_Vehicle_Movement', N'Destination') IS NULL
        ALTER TABLE dbo.Long_Distance_Vehicle_Movement ADD Destination nvarchar(200) NULL;
    IF COL_LENGTH(N'dbo.Long_Distance_Vehicle_Movement', N'Purpose') IS NULL
        ALTER TABLE dbo.Long_Distance_Vehicle_Movement ADD Purpose nvarchar(300) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.OperationsAssetMaintenance') AND name=N'IX_OperationsAssetMaintenance_Reported')
        CREATE INDEX IX_OperationsAssetMaintenance_Reported ON dbo.OperationsAssetMaintenance (ReportedAt DESC, Status);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.OperationsAssetAudit') AND name=N'IX_OperationsAssetAudit_Asset')
        CREATE INDEX IX_OperationsAssetAudit_Asset ON dbo.OperationsAssetAudit (AssetKind, AssetID, ActionAt DESC);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
