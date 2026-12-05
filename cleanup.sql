-- Cleanup script with COMMIT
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
    COMMIT TRANSACTION InboxCleanup;
    PRINT 'Cleanup committed.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION InboxCleanup;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
END CATCH;
GO
