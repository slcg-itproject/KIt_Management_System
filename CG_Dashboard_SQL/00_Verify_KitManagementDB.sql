-- Read-only verification of the dedicated KitManagementDB database.
USE [KitManagementDB];
GO
SET NOCOUNT ON;
SELECT CONVERT(nvarchar(128), SERVERPROPERTY('ServerName')) AS ServerName,
       DB_NAME() AS DatabaseName;

SELECT s.name AS SchemaName, t.name AS TableName, SUM(p.rows) AS [Rows]
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
WHERE t.name LIKE N'Kit[_]%'
GROUP BY s.name, t.name
ORDER BY t.name;

SELECT COUNT(*) AS ForeignKeys,
       SUM(CASE WHEN is_disabled = 1 OR is_not_trusted = 1 THEN 1 ELSE 0 END) AS InvalidForeignKeys
FROM sys.foreign_keys
WHERE parent_object_id IN (SELECT object_id FROM sys.tables WHERE name LIKE N'Kit[_]%');

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE is_disabled = 1 OR is_not_trusted = 1)
    THROW 51002, 'A foreign key is disabled or untrusted.', 1;

SELECT name AS RoleName FROM sys.database_principals WHERE name = N'KitManagementRuntime';
SELECT COUNT(*) AS KitAuditTriggers FROM sys.triggers
WHERE name LIKE 'TR_Audit_Kit[_]%' AND is_disabled = 0;
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
