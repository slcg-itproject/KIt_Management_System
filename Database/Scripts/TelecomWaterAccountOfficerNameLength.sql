-- HRMS permits FULL_NAME varchar(800) plus RANK_RATE varchar(50).
-- Account pages save both with a separating space. Existing values are preserved.
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SLCG_Telecommunication_Accounts')
           AND name = 'Certified_officer' AND max_length < 900)
BEGIN
    ALTER TABLE dbo.SLCG_Telecommunication_Accounts
        ALTER COLUMN Certified_officer varchar(900) NULL;
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SLCG_Water_Accounts')
           AND name = 'Certified_officer' AND max_length < 900)
BEGIN
    ALTER TABLE dbo.SLCG_Water_Accounts
        ALTER COLUMN Certified_officer varchar(900) NULL;
END;
