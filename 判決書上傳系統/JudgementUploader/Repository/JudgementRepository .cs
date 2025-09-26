using Dapper;
using JudgementUploader.IRepository;
using JudgementUploader.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace JudgementUploader.Repository
{
    public class JudgementRepository : IJudgementRepository
    {
        private readonly string _connectionString;

        public JudgementRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>
        /// 批次寫入判決資料
        /// </summary>
        /// <param name="judgements">判決資料集合</param>
        /// <param name="ct">可中斷的 CancellationToken</param>
        public async Task InsertBatchAsync(IEnumerable<Judgement> judgements, CancellationToken ct)
        {
            if (judgements == null)
                throw new ArgumentNullException(nameof(judgements));

            var list = new List<Judgement>(judgements);
            if (list.Count == 0) return;

            const string sql = @"
            INSERT INTO dbo.judgements
            (jid, jyear, jcase, jno, jdate, jtitle, jfull, jpdf, folder_date, updated_at)
            VALUES
            (@Jid, @Jyear, @Jcase, @Jno, @Jdate, @Jtitle, @Jfull, @Jpdf, @FolderDate, @UpdatedAt);";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync(ct);

                // Dapper 批次執行
                await conn.ExecuteAsync(new CommandDefinition(sql, list, cancellationToken: ct));
            }
            catch (OperationCanceledException)
            {
                // 中斷時直接往外拋
                throw;
            }
            catch (SqlException ex)
            {
                throw new Exception($"資料庫錯誤：{ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"批次寫入時發生錯誤：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 使用 SqlBulkCopy 將多筆判決資料一次寫入，效能最佳化版。
        /// 注意：不帶 created_at 欄位，讓資料庫用 DEFAULT（例如 SYSUTCDATETIME()）
        /// </summary>
        public async Task BulkInsertAsync(IEnumerable<Judgement> judgements, CancellationToken ct)
        {
            if (judgements == null)
                throw new ArgumentNullException(nameof(judgements));

            var list = new List<Judgement>(judgements);
            if (list.Count == 0) return;

            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync(ct);

                using var bulk = new SqlBulkCopy(conn)
                {
                    DestinationTableName = "dbo.judgements",
                    BatchSize = list.Count
                };

                // 欄位對應（不包含 created_at，交由 DB DEFAULT）
                bulk.ColumnMappings.Add("jid", "jid");
                bulk.ColumnMappings.Add("jyear", "jyear");
                bulk.ColumnMappings.Add("jcase", "jcase");
                bulk.ColumnMappings.Add("jno", "jno");
                bulk.ColumnMappings.Add("jdate", "jdate");
                bulk.ColumnMappings.Add("jtitle", "jtitle");
                bulk.ColumnMappings.Add("jfull", "jfull");
                bulk.ColumnMappings.Add("jpdf", "jpdf");
                bulk.ColumnMappings.Add("folder_date", "folder_date");
                bulk.ColumnMappings.Add("updated_at", "updated_at");

                using var table = BuildJudgementDataTable(list);
                await Task.Run(() => bulk.WriteToServer(table), ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException ex)
            {
                throw new Exception($"資料庫錯誤：{ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"批次寫入時發生錯誤（BulkInsert）：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 將 Judgement 集合轉成 DataTable，對應 judgements 資料表的欄位
        /// 不包含 created_at 欄位，讓 DB 使用 DEFAULT
        /// </summary>
        private static DataTable BuildJudgementDataTable(IEnumerable<Judgement> rows)
        {
            var table = new DataTable();
            table.Columns.Add("jid", typeof(string));
            table.Columns.Add("jyear", typeof(string));
            table.Columns.Add("jcase", typeof(string));
            table.Columns.Add("jno", typeof(string));
            table.Columns.Add("jdate", typeof(DateTime));
            table.Columns.Add("jtitle", typeof(string));
            table.Columns.Add("jfull", typeof(string));
            table.Columns.Add("jpdf", typeof(string));
            table.Columns.Add("folder_date", typeof(string));
            table.Columns.Add("updated_at", typeof(DateTime));

            foreach (var x in rows)
            {
                table.Rows.Add(
                    x.Jid,
                    x.Jyear,
                    x.Jcase,
                    x.Jno,
                    x.Jdate,
                    x.Jtitle,
                    x.Jfull,
                    x.Jpdf,
                    x.FolderDate,
                    x.UpdatedAt
                );
            }

            return table;
        }
    }
}