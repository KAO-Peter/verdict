using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using JudgementUploader.IRepository;
using JudgementUploader.IServices;
using JudgementUploader.Models;
using JudgementUploader.Utilities;
using Microsoft.Extensions.Configuration;
using SharpCompress.Archives;
using SharpCompress.Archives.Rar;
using SharpCompress.Common;

namespace JudgementUploader.Services
{
    public class JudgementService : IJudgementService
    {
        private readonly IJudgementRepository _repo;
        private readonly IConfiguration _config;
        private readonly int _batchSize;

        public JudgementService(IJudgementRepository repo, IConfiguration config)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _batchSize = _config.GetValue<int>("UploadSettings:BatchSize", 500);
        }

        public async Task<int> ImportFromJsonFilesAsync(
            IEnumerable<string> filePaths,
            CancellationToken ct,
            IProgress<(string message, double percent)>? progress = null,
            IProgress<string>? errorProgress = null)
        {
            if (filePaths == null) throw new ArgumentNullException(nameof(filePaths));

            // 收集所有要處理的 JSON 檔（支援：檔案、資料夾、ZIP、RAR）
            var allFiles = new List<string>();

            foreach (var input in filePaths)
            {
                ct.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(input)) continue;

                if (Directory.Exists(input))
                {
                    var jsons = Directory.GetFiles(input, "*.json", SearchOption.AllDirectories);
                    allFiles.AddRange(jsons);
                }
                else if (File.Exists(input))
                {
                    var ext = Path.GetExtension(input).ToLowerInvariant();
                    if (ext == ".json")
                    {
                        allFiles.Add(input);
                    }
                    else if (ext == ".zip" || ext == ".rar")
                    {
                        var extracted = await ExtractArchiveAndFindJsonAsync(input, ct, progress, errorProgress);
                        allFiles.AddRange(extracted);
                    }
                    else
                    {
                        errorProgress?.Report($"不支援的檔案格式：{input}");
                    }
                }
                else
                {
                    errorProgress?.Report($"路徑不存在：{input}");
                }
            }

            // 去重（同一路徑避免重複處理）
            allFiles = allFiles.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            int totalFiles = allFiles.Count;
            if (totalFiles == 0)
            {
                progress?.Report(("沒有可處理的 JSON 檔案", 100));
                return 0;
            }

            int processedFiles = 0;
            int insertedTotal = 0;
            var buffer = new List<Judgement>(_batchSize);

            foreach (var file in allFiles)
            {
                ct.ThrowIfCancellationRequested();

                var items = await ProcessJsonFileAsync(file, errorProgress, ct); // 每筆先處理好（驗證、清理）

                if (totalFiles == 1)
                {
                    // 單檔模式：直接寫入
                    if (items.Count > 0)
                    {
                        await WriteBatchAsync(items, ct, errorProgress);
                        insertedTotal += items.Count;
                    }
                }
                else
                {
                    // 多檔模式：跨檔案累積
                    if (items.Count > 0)
                        buffer.AddRange(items);

                    if (buffer.Count >= _batchSize)
                    {
                        await WriteBatchAsync(buffer, ct, errorProgress);
                        insertedTotal += buffer.Count;
                        buffer.Clear();
                    }
                }

                processedFiles++;
                double percent = (processedFiles / (double)totalFiles) * 100;
                progress?.Report(($"已處理 {processedFiles}/{totalFiles} 檔案", percent));
            }

            // 多檔模式尾批
            if (totalFiles > 1 && buffer.Count > 0)
            {
                await WriteBatchAsync(buffer, ct, errorProgress);
                insertedTotal += buffer.Count;
                buffer.Clear();
            }

            progress?.Report(($"全部完成，共寫入 {insertedTotal} 筆資料", 100));
            return insertedTotal;
        }

        public async Task<List<Judgement>> ProcessJsonFileAsync(
            string filePath,
            IProgress<string>? errorProgress,
            CancellationToken ct)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };
            options.Converters.Add(new FlexibleDateTimeConverter());

            var list = new List<Judgement>();

            try
            {
                string json = await File.ReadAllTextAsync(filePath, ct);
                json = json.TrimStart('\uFEFF');

                if (string.IsNullOrWhiteSpace(json))
                {
                    errorProgress?.Report($"檔案為空：{Path.GetFileName(filePath)}");
                    return list;
                }

                if (json.StartsWith("["))
                {
                    var arr = JsonSerializer.Deserialize<List<Judgement>>(json, options);
                    if (arr != null) list.AddRange(arr);
                }
                else if (json.StartsWith("{"))
                {
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                        doc.RootElement.TryGetProperty("data", out var dataProp) &&
                        dataProp.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in dataProp.EnumerateArray())
                        {
                            var obj = el.Deserialize<Judgement>(options);
                            if (obj != null) list.Add(obj);
                        }
                    }
                    else
                    {
                        var item = JsonSerializer.Deserialize<Judgement>(json, options);
                        if (item != null) list.Add(item);
                    }
                }
                else
                {
                    errorProgress?.Report($"檔案 {Path.GetFileName(filePath)} 格式不正確（未知起始字元）");
                    return list;
                }

                // 驗證與清理（每筆在進入批次前就處理好）
                var validList = new List<Judgement>(list.Count);
                int index = 0;
                foreach (var j in list)
                {
                    index++;
                    if (ValidateAndClean(j, index, filePath, errorProgress))
                        validList.Add(j);
                }

                return validList;
            }
            catch (OperationCanceledException) { throw; }
            catch (JsonException ex)
            {
                errorProgress?.Report($"檔案 {Path.GetFileName(filePath)} JSON 解析錯誤：{ex.Message}");
                return list;
            }
            catch (Exception ex)
            {
                errorProgress?.Report($"讀取檔案 {Path.GetFileName(filePath)} 失敗：{ex.Message}");
                return list;
            }
        }

        public bool ValidateAndClean(Judgement item, int index, string fileName, IProgress<string>? errorProgress)
        {
            try
            {
                if (item.Jdate < new DateTime(1753, 1, 1) || item.Jdate > new DateTime(9999, 12, 31))
                {
                    errorProgress?.Report($"檔案 {Path.GetFileName(fileName)} 第 {index} 筆 JDATE 超出範圍：{item.Jdate}");
                    return false;
                }
                if (item.CreatedAt < new DateTime(1753, 1, 1) || item.CreatedAt > new DateTime(9999, 12, 31))
                {
                    item.CreatedAt = DateTime.UtcNow;
                }

                // 你原本的全文清理
                item.Jfull = TextCleaner.CleanJfullContent(item.Jfull);

                return true;
            }
            catch (Exception ex)
            {
                errorProgress?.Report($"檔案 {Path.GetFileName(fileName)} 第 {index} 筆資料錯誤：{ex.Message}");
                return false;
            }
        }

        private async Task WriteBatchAsync(List<Judgement> batch, CancellationToken ct, IProgress<string>? errorProgress)
        {
            try
            {
                if (batch.Count == 0) return;
                await _repo.InsertBatchAsync(batch, ct); // 目前你的 Repository 只有這個方法
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                errorProgress?.Report($"批次寫入失敗：{ex.Message}");
            }
        }

        /// <summary>
        /// 解壓縮 ZIP/RAR 到暫存資料夾並遞迴找出 JSON 檔案
        /// </summary>
        private async Task<List<string>> ExtractArchiveAndFindJsonAsync(
            string archivePath,
            CancellationToken ct,
            IProgress<(string message, double percent)>? progress = null,
            IProgress<string>? errorProgress = null)
        {
            return await Task.Run(() =>
            {
                var extractRoot = _config.GetValue<string>("UploadSettings:ExtractFolder", string.Empty);

                string targetRoot;
                if (!string.IsNullOrWhiteSpace(extractRoot))
                {
                    Directory.CreateDirectory(extractRoot);
                    targetRoot = Path.Combine(extractRoot, Guid.NewGuid().ToString());
                }
                else
                {
                    targetRoot = Path.Combine(Path.GetTempPath(), "JudgementUploader", Guid.NewGuid().ToString());
                }

                Directory.CreateDirectory(targetRoot);

                var ext = Path.GetExtension(archivePath).ToLowerInvariant();
                progress?.Report(($"開始解壓縮：{Path.GetFileName(archivePath)}", 0));

                try
                {
                    if (ext == ".zip")
                    {
                        using var archive = ZipFile.OpenRead(archivePath);
                        int totalEntries = archive.Entries.Count;
                        int processed = 0;

                        foreach (var entry in archive.Entries)
                        {
                            ct.ThrowIfCancellationRequested();

                            var destinationPath = Path.Combine(targetRoot, entry.FullName);

                            if (string.IsNullOrEmpty(entry.Name))
                            {
                                Directory.CreateDirectory(destinationPath);
                            }
                            else
                            {
                                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
                                entry.ExtractToFile(destinationPath, overwrite: true);
                            }

                            processed++;
                            double percent = (processed / (double)totalEntries) * 100;
                            progress?.Report(($"解壓縮中：{processed}/{totalEntries}", percent));
                        }
                    }
                    else if (ext == ".rar")
                    {
                        using var archive = RarArchive.Open(archivePath);
                        int totalEntries = archive.Entries.Count;
                        int processed = 0;

                        foreach (var entry in archive.Entries)
                        {
                            ct.ThrowIfCancellationRequested();

                            if (!entry.IsDirectory)
                            {
                                var destinationPath = Path.Combine(targetRoot, entry.Key);
                                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
                                entry.WriteToFile(destinationPath, new ExtractionOptions { Overwrite = true });
                            }

                            processed++;
                            double percent = (processed / (double)totalEntries) * 100;
                            progress?.Report(($"解壓縮中：{processed}/{totalEntries}", percent));
                        }
                    }
                    else
                    {
                        errorProgress?.Report($"不支援的壓縮格式：{ext}");
                    }
                }
                catch (Exception ex)
                {
                    errorProgress?.Report($"解壓縮檔案 {Path.GetFileName(archivePath)} 時發生錯誤：{ex.Message}");
                }

                var jsonFiles = Directory.GetFiles(targetRoot, "*.json", SearchOption.AllDirectories);
                progress?.Report(($"解壓縮完成，共找到 {jsonFiles.Length} 個 JSON 檔案", 100));

                return jsonFiles.ToList();
            }, ct);
        }
    }

    public static class TextCleaner
    {
        /// <summary>
        /// 清理判決全文內容：
        /// 1. 統一換行符號
        /// 2. 移除段落開頭多餘空格
        /// 3. 壓縮多餘空格（保留詞間空格）
        /// </summary>
        public static string CleanJfullContent(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;

            // 1. 統一換行符號為 \n
            string result = raw.Replace("\r\n", "\n")
                               .Replace("\n\r", "\n")
                               .Replace("\r", "\n");

            // 2. 移除特殊不可見空白字元
            // 全形空格(U+3000)、不換行空格(U+00A0)、零寬空格(U+200B)、BOM(U+FEFF)
            result = result.Replace("\u3000", " ")
                           .Replace("\u00A0", " ")
                           .Replace("\u200B", "")
                           .Replace("\uFEFF", "");

            // 3. 移除控制字元（保留換行）
            result = new string(result.Where(c => !char.IsControl(c) || c == '\n').ToArray());

            // 4. 移除每行開頭的多餘空格
            result = Regex.Replace(result, @"^[ \t]+", "", RegexOptions.Multiline);

            // 5. 壓縮多餘空格（兩個以上空格變成一個）
            result = Regex.Replace(result, @"[ ]{2,}", " ");

            // 6. 移除多餘空行（連續三行以上換成兩行）
            result = Regex.Replace(result, @"\n{3,}", "\n\n");

            // 7. 去掉首尾空白
            result = result.Trim();

            return result;
        }
    }
}