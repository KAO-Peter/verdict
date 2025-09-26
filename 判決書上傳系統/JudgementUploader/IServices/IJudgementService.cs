using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using JudgementUploader.Models;

namespace JudgementUploader.IServices
{
    public interface IJudgementService
    {
        /// <summary>
        /// 匯入一個或多個檔案或資料夾路徑：
        /// - 單檔模式：直接處理並寫入
        /// - 多檔模式：跨檔案累積，湊滿批次大小再一次寫入
        /// 會自動解析資料夾、ZIP、RAR，並遞迴尋找 JSON。
        /// </summary>
        Task<int> ImportFromJsonFilesAsync(
            IEnumerable<string> filePaths,
            CancellationToken ct,
            IProgress<(string message, double percent)>? progress = null,
            IProgress<string>? errorProgress = null);

        /// <summary>
        /// 單檔處理：讀取 → 驗證 → 清理 → 回傳已處理好的資料集合（不直接寫入 DB）
        /// </summary>
        Task<List<Judgement>> ProcessJsonFileAsync(
            string filePath,
            IProgress<string>? errorProgress,
            CancellationToken ct);

        /// <summary>
        /// 驗證與清理單筆判決資料
        /// </summary>
        bool ValidateAndClean(
            Judgement item,
            int index,
            string fileName,
            IProgress<string>? errorProgress);
    }
}