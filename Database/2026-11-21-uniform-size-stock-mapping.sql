-- Existing mapping interface expects this table; it was absent in CG_Dashboard.
IF OBJECT_ID('dbo.UniformSizeStockMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UniformSizeStockMapping (
        MappingID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_UniformSizeStockMapping PRIMARY KEY,
        SizeID int NOT NULL,
        ItemCode nvarchar(50) NOT NULL,
        CreatedBy nvarchar(100) NULL,
        CreatedDate datetime2 NOT NULL CONSTRAINT DF_UniformSizeStockMapping_CreatedDate DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_UniformSizeStockMapping_SizeID UNIQUE (SizeID),
        CONSTRAINT FK_UniformSizeStockMapping_UniformSizes FOREIGN KEY (SizeID) REFERENCES dbo.UniformSizes(SizeID)
    );
END;
