-- Cleanup script (rollback mode)
USE CG_Dashboard;
GO
BEGIN TRANSACTION InboxCleanup;
BEGIN TRY
    DELETE FROM Electricity_Conformation;
    DELETE FROM Electricity_Forward;
    DELETE FROM SLCG_Electricity_Masterbill;
    DELETE FROM Uniform_Issue_Items;
    DELETE FROM Uniform_Issue;
    DELETE FROM Uniform_Request_Items;
    DELETE FROM Uniform_Request;
    DELETE FROM INBOX;
    SELECT 'POST-CLEANUP' AS Phase,
           'INBOX' AS TableName, COUNT(*) AS RowCount FROM INBOX
    UNION ALL SELECT 'POST-CLEANUP','Electricity_Forward',COUNT(*) FROM Electricity_Forward
    UNION ALL SELECT 'POST-CLEANUP','Electricity_Conformation',COUNT(*) FROM Electricity_Conformation
    UNION ALL SELECT 'POST-CLEANUP','SLCG_Electricity_Masterbill',COUNT(*) FROM SLCG_Electricity_Masterbill
    UNION ALL SELECT 'POST-CLEANUP','Uniform_Issue_Items',COUNT(*) FROM Uniform_Issue_Items
    UNION ALL SELECT 'POST-CLEANUP','Uniform_Issue',COUNT(*) FROM Uniform_Issue
    UNION ALL SELECT 'POST-CLEANUP','Uniform_Request_Items',COUNT(*) FROM Uniform_Request_Items
    UNION ALL SELECT 'POST-CLEANUP','Uniform_Request',COUNT(*) FROM Uniform_Request;
    ROLLBACK TRANSACTION InboxCleanup;
    PRINT 'Rollback completed – no data changed.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION InboxCleanup;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
END CATCH;
GO
