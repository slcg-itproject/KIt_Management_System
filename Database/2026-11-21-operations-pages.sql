SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Pages TABLE (PageUrl nvarchar(300) PRIMARY KEY, PageName nvarchar(200));
    INSERT @Pages (PageUrl, PageName) VALUES
        (N'/Add_Diployment.aspx', N'Add Deployment'),
        (N'/Drone_operation.aspx', N'Drone Operation'),
        (N'/Fishing_vessels_in_Custody.aspx', N'Fishing Vessels in Custody'),
        (N'/Leisure_Boats_yacht_Movement.aspx', N'Leisure Boats and Yacht Movement'),
        (N'/Long_Distance_Vehicle_Movement.aspx', N'Long Distance Vehicle Movement'),
        (N'/Ship_Craft.aspx', N'Ship and Craft'),
        (N'/SLCG_Ships_Craft.aspx', N'SLCG Ships and Craft'),
        (N'/Suspicious_Arrested_Boat.aspx', N'Suspicious and Arrested Boats'),
        (N'/Vessels_On_Distress_SAR.aspx', N'Vessels in Distress and SAR'),
        (N'/Wether Forecast.aspx', N'Weather Forecast'),
        (N'/Whale_Watching_Kalpitiya.aspx', N'Whale Watching Kalpitiya'),
        (N'/Whale_Watching_Mirissa.aspx', N'Whale Watching Mirissa'),
        (N'/Whale_Watching_monitoring.aspx', N'Whale Watching Monitoring'),
        (N'/Operations_Patrol.aspx', N'Patrol Operations'),
        (N'/Operations_Dashboard.aspx', N'Operations Dashboard'),
        (N'/Operations_Assets.aspx', N'Operations Assets and Maintenance');

    UPDATE existing
       SET existing.ModuleName = N'Operation Department', existing.IsActive = 1
      FROM dbo.ApplicationPages AS existing
      JOIN @Pages AS source ON source.PageUrl = existing.PageUrl;

    INSERT dbo.ApplicationPages (PageName, PageUrl, ModuleName, IsActive)
    SELECT source.PageName, source.PageUrl, N'Operation Department', 1
      FROM @Pages AS source
     WHERE NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WITH (UPDLOCK, HOLDLOCK)
                       WHERE PageUrl = source.PageUrl);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
