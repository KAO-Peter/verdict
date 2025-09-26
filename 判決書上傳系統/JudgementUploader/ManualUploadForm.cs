using JudgementUploader.IServices;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JudgementUploader
{
    public partial class ManualUploadForm : Form
    {
        private readonly IJudgementService _service;
        private readonly IConfiguration _config;
        private CancellationTokenSource? _cts;

        public ManualUploadForm(IJudgementService service, IConfiguration config)
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _config = config ?? throw new ArgumentNullException(nameof(config));

            // 綁定事件
            btnSelectFiles.Click += BtnSelectFiles_Click;
            btnUpload.Click += BtnUpload_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        /// <summary>
        /// 選擇檔案
        /// </summary>
        private void BtnSelectFiles_Click(object? sender, EventArgs e)
        {
            // 從設定檔讀取 FileFilter，若沒有就用預設值
            var fileFilter = _config.GetValue<string>(
                "UploadSettings:FileFilter",
                "JSON、ZIP 或 RAR 檔案 (*.json;*.zip;*.rar)|*.json;*.zip;*.rar" 
            );

            // 從設定檔讀取 DefaultFolder，若不存在或無效則退回文件夾
            var initialDir = _config.GetValue<string>(
                "UploadSettings:DefaultFolder",
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            );
            if (string.IsNullOrWhiteSpace(initialDir) || !Directory.Exists(initialDir))
            {
                initialDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            using var ofd = new OpenFileDialog
            {
                Title = "選擇檔案",
                Filter = fileFilter,
                Multiselect = true,
                InitialDirectory = initialDir
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                lstSelectedFiles.Items.Clear();
                lstSelectedFiles.Items.AddRange(ofd.FileNames);
                lblCounts.Text = $"0 / {lstSelectedFiles.Items.Count}";
            }
        }

        /// <summary>
        /// 開始上傳（支援進度回報）
        /// </summary>
        private async void BtnUpload_Click(object? sender, EventArgs e)
        {
            if (lstSelectedFiles.Items.Count == 0)
            {
                MessageBox.Show("請先選擇檔案", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnUpload.Enabled = false;
            btnCancel.Enabled = true;
            progressBar.Value = 0;
            lblResult.Text = "上傳中...";
            lblStatus.Text = "";
            txtErrorLog.Clear();

            _cts = new CancellationTokenSource();

            try
            {
                var files = lstSelectedFiles.Items.Cast<string>().ToList();

                // 進度回報（更新狀態文字與進度條）
                var progress = new Progress<(string message, double percent)>(p =>
                {
                    lblStatus.Text = p.message;
                    progressBar.Value = Math.Min(100, (int)p.percent);
                });

                // 錯誤回報（即時追加到錯誤訊息欄）
                var errorProgress = new Progress<string>(err =>
                {
                    txtErrorLog.AppendText(err + Environment.NewLine);
                });

                int totalInserted = await _service.ImportFromJsonFilesAsync(
                    files,
                    _cts.Token,
                    progress,
                    errorProgress
                );

                lblResult.Text = $"匯入完成，共 {totalInserted} 筆";
                lblStatus.Text = "完成";
                progressBar.Value = 100;
            }
            catch (OperationCanceledException)
            {
                lblResult.Text = "已中斷";
                lblStatus.Text = "中斷";
            }
            finally
            {
                btnUpload.Enabled = true;
                btnCancel.Enabled = false;
                _cts?.Dispose();
                _cts = null;
            }
        }

        /// <summary>
        /// 停止上傳
        /// </summary>
        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            btnCancel.Enabled = false;
            lblStatus.Text = "中斷中...";
        }
    }
}