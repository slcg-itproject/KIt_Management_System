-- HRMS allows FULL_NAME varchar(800) and RANK_RATE varchar(50).
-- The account page stores both values with a separating space.
-- Widening this column preserves existing account values and permits the full name.
IF COL_LENGTH('dbo.SLCG_Electricity_Accounts', 'Certified_officer') IS NOT NULL
   AND EXISTS (
       SELECT 1 FROM sys.columns
       WHERE object_id = OBJECT_ID('dbo.SLCG_Electricity_Accounts')
         AND name = 'Certified_officer'
         AND max_length < 900
   )
BEGIN
    ALTER TABLE dbo.SLCG_Electricity_Accounts
        ALTER COLUMN Certified_officer varchar(900) NULL;
END;
