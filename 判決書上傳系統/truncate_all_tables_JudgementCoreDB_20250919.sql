SELECT COUNT(*) AS judgements FROM judgements --總檔案數99010

SELECT TOP(1) created_at FROM judgements ORDER BY created_at ASC
SELECT TOP(1) created_at FROM judgements ORDER BY created_at DESC


USE [JudgementCoreDB];
GO

-- 關閉所有外鍵檢查
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT ALL";

-- 產生並執行 TRUNCATE 語法
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql += 'TRUNCATE TABLE ' + QUOTENAME(s.name) + '.' + QUOTENAME(t.name) + ';' + CHAR(13)
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE t.is_ms_shipped = 0;

PRINT @sql; -- 先檢查產生的語法
EXEC sp_executesql @sql; -- 確認沒問題後執行

-- 重新開啟外鍵檢查
EXEC sp_MSforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL";