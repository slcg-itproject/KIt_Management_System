-- Add optional metadata to existing PDF libraries. Existing rows and paths are preserved.
IF COL_LENGTH('dbo.CG', 'SubjectTitle') IS NULL ALTER TABLE dbo.CG ADD SubjectTitle nvarchar(250) NULL;
IF COL_LENGTH('dbo.CG', 'ReferenceNo') IS NULL ALTER TABLE dbo.CG ADD ReferenceNo nvarchar(100) NULL;
IF COL_LENGTH('dbo.CG', 'PersonName') IS NULL ALTER TABLE dbo.CG ADD PersonName nvarchar(200) NULL;
IF COL_LENGTH('dbo.CG', 'OriginalFileName') IS NULL ALTER TABLE dbo.CG ADD OriginalFileName nvarchar(260) NULL;
IF COL_LENGTH('dbo.CG', 'IsActive') IS NULL ALTER TABLE dbo.CG ADD IsActive bit NOT NULL CONSTRAINT DF_CG_IsActive DEFAULT (1);

IF COL_LENGTH('dbo.DG_Memo', 'SubjectTitle') IS NULL ALTER TABLE dbo.DG_Memo ADD SubjectTitle nvarchar(250) NULL;
IF COL_LENGTH('dbo.DG_Memo', 'ReferenceNo') IS NULL ALTER TABLE dbo.DG_Memo ADD ReferenceNo nvarchar(100) NULL;
IF COL_LENGTH('dbo.DG_Memo', 'PersonName') IS NULL ALTER TABLE dbo.DG_Memo ADD PersonName nvarchar(200) NULL;
IF COL_LENGTH('dbo.DG_Memo', 'OriginalFileName') IS NULL ALTER TABLE dbo.DG_Memo ADD OriginalFileName nvarchar(260) NULL;
IF COL_LENGTH('dbo.DG_Memo', 'IsActive') IS NULL ALTER TABLE dbo.DG_Memo ADD IsActive bit NOT NULL CONSTRAINT DF_DG_Memo_IsActive DEFAULT (1);

IF COL_LENGTH('dbo.AdminMeeting', 'SubjectTitle') IS NULL ALTER TABLE dbo.AdminMeeting ADD SubjectTitle nvarchar(250) NULL;
IF COL_LENGTH('dbo.AdminMeeting', 'ReferenceNo') IS NULL ALTER TABLE dbo.AdminMeeting ADD ReferenceNo nvarchar(100) NULL;
IF COL_LENGTH('dbo.AdminMeeting', 'PersonName') IS NULL ALTER TABLE dbo.AdminMeeting ADD PersonName nvarchar(200) NULL;
IF COL_LENGTH('dbo.AdminMeeting', 'Participants') IS NULL ALTER TABLE dbo.AdminMeeting ADD Participants nvarchar(500) NULL;
IF COL_LENGTH('dbo.AdminMeeting', 'OriginalFileName') IS NULL ALTER TABLE dbo.AdminMeeting ADD OriginalFileName nvarchar(260) NULL;
IF COL_LENGTH('dbo.AdminMeeting', 'IsActive') IS NULL ALTER TABLE dbo.AdminMeeting ADD IsActive bit NOT NULL CONSTRAINT DF_AdminMeeting_IsActive DEFAULT (1);

IF OBJECT_ID('dbo.BookReferences', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BookReferences (
        BookID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        BookTitle nvarchar(250) NOT NULL,
        AuthorName nvarchar(200) NOT NULL,
        Publisher nvarchar(200) NULL,
        Edition nvarchar(100) NULL,
        PublicationYear smallint NULL,
        ISBN nvarchar(50) NULL,
        SubjectCategory nvarchar(150) NULL,
        Description nvarchar(2000) NULL,
        ShelfLocation nvarchar(150) NULL,
        IsActive bit NOT NULL CONSTRAINT DF_BookReferences_IsActive DEFAULT (1),
        CreatedAt datetime2 NOT NULL CONSTRAINT DF_BookReferences_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        CreatedBy nvarchar(50) NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationPages WHERE PageUrl = '/Book_References.aspx')
    INSERT INTO dbo.ApplicationPages (PageName, PageUrl, ModuleName, IsActive)
    VALUES ('Book Reference Management', '/Book_References.aspx', 'Personnel & Administration', 1);
