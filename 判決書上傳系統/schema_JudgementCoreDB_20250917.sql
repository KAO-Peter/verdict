-- 建立新的資料庫
CREATE DATABASE JudgementCoreDB;
GO

-- 切換到新資料庫
USE JudgementCoreDB;
GO

-- 核心判決表
CREATE TABLE dbo.judgements (
    jid         NVARCHAR(191)  NOT NULL PRIMARY KEY,       -- JSON 的 JID，穩定主鍵
    jyear       NVARCHAR(10)   NOT NULL,                   -- 年度（字串，保留前導零）
    jcase       NVARCHAR(100)  NOT NULL,                   -- 案由/字別
    jno         NVARCHAR(50)   NOT NULL,                   -- 字號
    jdate       DATE           NOT NULL,                   -- 裁判日期（YYYY-MM-DD）
    jtitle      NVARCHAR(255)  NOT NULL,                   -- 標題
    jfull       NVARCHAR(MAX)  NOT NULL,                   -- 判決全文
    jpdf        NVARCHAR(1024) NOT NULL,                   -- 判決 PDF 網址（前端可做超連結）
    folder_date NVARCHAR(10)   NULL,                       -- 來源資料夾日期標記（選用）
    created_at  DATETIME2(0)   NOT NULL
        CONSTRAINT DF_judgements_created_at DEFAULT SYSUTCDATETIME(), -- 建立時間（UTC）
    updated_at  DATETIME2(0)   NULL                        -- 更新時間（UTC）
);

-- 常用查詢索引
CREATE INDEX IX_judgements_jdate ON dbo.judgements(jdate);
CREATE INDEX IX_judgements_case_no ON dbo.judgements(jcase, jno);

-- 全文檢索（可選）
-- CREATE FULLTEXT CATALOG ftc_judgements WITH ACCENT_SENSITIVITY = OFF;
-- CREATE FULLTEXT INDEX ON dbo.judgements (jtitle LANGUAGE 1028, jfull LANGUAGE 1028)
-- KEY INDEX PK__judgemen__... ON ftc_judgements;