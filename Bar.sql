-- ==============================================================================
-- SRI LANKA COAST GUARD - WARDROOM BAR MANAGEMENT SYSTEM
-- SCRIPT 02: Initial Seed Data for OfficersBarDB & SeniorSailorsBarDB
-- Seeds Default Stations, Categories, and Verified Product Items
-- ==============================================================================

DECLARE @DbName NVARCHAR(100);
DECLARE db_cursor CURSOR FOR 
SELECT 'OfficersBarDB' UNION ALL SELECT 'SeniorSailorsBarDB';

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @DbName;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @SQL NVARCHAR(MAX);
    PRINT 'Seeding initial data into [' + @DbName + ']...';

    SET @SQL = N'
    USE [' + @DbName + '];

    -- 1. SEED DEFAULT STATIONS / LOCATIONS
    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Locations WHERE StationName = ''SLCG ROHANA'')
        INSERT INTO dbo.Bar_Locations (StationName, BaseName, PrinterName, PrinterType, IsActive)
        VALUES (''SLCG ROHANA'', ''SOUTHERN BASE'', ''POS-58-Rohana'', ''58mm'', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Locations WHERE StationName = ''CGHQ'')
        INSERT INTO dbo.Bar_Locations (StationName, BaseName, PrinterName, PrinterType, IsActive)
        VALUES (''CGHQ'', ''HEADQUARTERS'', ''POS-80-CGHQ'', ''80mm'', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Locations WHERE StationName = ''SLCG WARUNA'')
        INSERT INTO dbo.Bar_Locations (StationName, BaseName, PrinterName, PrinterType, IsActive)
        VALUES (''SLCG WARUNA'', ''WESTERN BASE'', ''POS-58-Waruna'', ''58mm'', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Locations WHERE StationName = ''SLCG SURAKSHA'')
        INSERT INTO dbo.Bar_Locations (StationName, BaseName, PrinterName, PrinterType, IsActive)
        VALUES (''SLCG SURAKSHA'', ''NORTHERN BASE'', ''POS-58-Suraksha'', ''58mm'', 1);

    -- 2. SEED ITEM CATEGORIES
    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Arrack & Spirits'')
        INSERT INTO dbo.Bar_Item_Categories (CategoryName, CategoryType, DisplayOrder, IsActive)
        VALUES (''Arrack & Spirits'', ''Spirits'', 1, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Beer'')
        INSERT INTO dbo.Bar_Item_Categories (CategoryName, CategoryType, DisplayOrder, IsActive)
        VALUES (''Beer'', ''Beer'', 2, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Wine'')
        INSERT INTO dbo.Bar_Item_Categories (CategoryName, CategoryType, DisplayOrder, IsActive)
        VALUES (''Wine'', ''Wine'', 3, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Soft Drinks & Mixers'')
        INSERT INTO dbo.Bar_Item_Categories (CategoryName, CategoryType, DisplayOrder, IsActive)
        VALUES (''Soft Drinks & Mixers'', ''SoftDrink'', 4, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Bites & Snacks'')
        INSERT INTO dbo.Bar_Item_Categories (CategoryName, CategoryType, DisplayOrder, IsActive)
        VALUES (''Bites & Snacks'', ''Snack'', 5, 1);

    -- 3. SEED DEFAULT SUPPLIERS
    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Suppliers WHERE SupplierName = ''Ceylon Spirits Distribution'')
        INSERT INTO dbo.Bar_Suppliers (SupplierName, ContactPerson, ContactNo, Address, IsActive)
        VALUES (''Ceylon Spirits Distribution'', ''Mr. Perera'', ''0112345678'', ''Colombo 02'', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Suppliers WHERE SupplierName = ''Lion Brewery PLC'')
        INSERT INTO dbo.Bar_Suppliers (SupplierName, ContactPerson, ContactNo, Address, IsActive)
        VALUES (''Lion Brewery PLC'', ''Sales Department'', ''0118765432'', ''Biyagama'', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Suppliers WHERE SupplierName = ''Elephant House Beverages'')
        INSERT INTO dbo.Bar_Suppliers (SupplierName, ContactPerson, ContactNo, Address, IsActive)
        VALUES (''Elephant House Beverages'', ''Distribution Office'', ''0114567890'', ''Ranala'', 1);

    -- Helper variables for Category IDs
    DECLARE @CatSpirits INT = (SELECT TOP 1 CategoryID FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Arrack & Spirits'');
    DECLARE @CatBeer INT = (SELECT TOP 1 CategoryID FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Beer'');
    DECLARE @CatWine INT = (SELECT TOP 1 CategoryID FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Wine'');
    DECLARE @CatSoft INT = (SELECT TOP 1 CategoryID FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Soft Drinks & Mixers'');
    DECLARE @CatSnack INT = (SELECT TOP 1 CategoryID FROM dbo.Bar_Item_Categories WHERE CategoryName = ''Bites & Snacks'');

    -- 4. SEED STANDARD ITEMS (From Verified Excel Master Data)
    -- Format: ItemCode, ItemName, CategoryID, BottleVolume, TotVolume, PurchaseUnit, SalesUnit, PurchasePrice, SalesPrice
    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-OA'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-OA'', ''OLD ARRACK'', @CatSpirits, 750.00, 30.00, ''Bottle'', ''Tot'', 125.08, 131.33, 10, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-DDA'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-DDA'', ''D/D ARRACK'', @CatSpirits, 750.00, 30.00, ''Bottle'', ''Tot'', 136.40, 143.22, 10, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-BS'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-BS'', ''BLACK SUPIRIER'', @CatSpirits, 750.00, 30.00, ''Bottle'', ''Tot'', 111.81, 117.40, 10, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-RDG'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-RDG'', ''ROCKLAND DRY GIN'', @CatSpirits, 750.00, 30.00, ''Bottle'', ''Tot'', 169.93, 178.43, 10, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-NS'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-NS'', ''NAVY SEAL'', @CatSpirits, 750.00, 30.00, ''Bottle'', ''Tot'', 110.30, 115.82, 10, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-BLL'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-BLL'', ''BEER L/L'', @CatBeer, 625.00, 625.00, ''Bottle'', ''Bottle'', 463.75, 486.94, 24, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-BST'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-BST'', ''BEER STRONG'', @CatBeer, 625.00, 625.00, ''Bottle'', ''Bottle'', 667.80, 701.19, 24, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-DGN'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-DGN'', ''DRY GIN NEW'', @CatSpirits, 750.00, 30.00, ''Bottle'', ''Tot'', 171.11, 180.00, 10, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-RWN'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-RWN'', ''RED WINE'', @CatWine, 750.00, 750.00, ''Bottle'', ''Bottle'', 4230.00, 4441.50, 5, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-TNC'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-TNC'', ''TONIC (500ml)'', @CatSoft, 500.00, 500.00, ''Bottle'', ''Bottle'', 200.00, 210.00, 24, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-SODA'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-SODA'', ''SODA (500ml)'', @CatSoft, 500.00, 500.00, ''Bottle'', ''Bottle'', 110.00, 115.50, 24, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-COLA'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-COLA'', ''COCA COLA 1L'', @CatSoft, 1000.00, 1000.00, ''Bottle'', ''Bottle'', 200.00, 210.00, 12, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-MIX'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-MIX'', ''MIXTURE BITE'', @CatSnack, 1.00, 1.00, ''Packet'', ''Packet'', 80.00, 84.00, 20, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-DAHL'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-DAHL'', ''DAHL BITE'', @CatSnack, 1.00, 1.00, ''Packet'', ''Packet'', 80.00, 84.00, 20, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Bar_Items WHERE ItemCode = ''ITM-PNT'')
        INSERT INTO dbo.Bar_Items (ItemCode, ItemName, CategoryID, BottleVolumeML, TotVolumeML, PurchaseUnit, SalesUnit, CurrentPurchasePrice, CurrentSalesPrice, MinStockAlert, IsActive)
        VALUES (''ITM-PNT'', ''PEANUT BITE'', @CatSnack, 1.00, 1.00, ''Packet'', ''Packet'', 107.80, 113.19, 20, 1);
    ';

    EXEC sp_executesql @SQL;

    FETCH NEXT FROM db_cursor INTO @DbName;
END;

CLOSE db_cursor;
DEALLOCATE db_cursor;
GO

PRINT 'Initial seed completed successfully.';

