using JudgementUploader.IRepository;
using JudgementUploader.IServices;
using JudgementUploader.Repository;
using JudgementUploader.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Windows.Forms;

namespace JudgementUploader
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 1. 建立設定來源
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 2. 建立 DI 容器
            var services = new ServiceCollection();

            // 3. 註冊 IConfiguration（方便在任何地方注入設定檔）
            services.AddSingleton<IConfiguration>(configuration);
            services.AddTransient<ManualUploadForm>();

            // 4. 註冊 Logging（可在任何地方注入 ILogger<T>）
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.AddDebug();
            });

            // 5. 取得連線字串（啟動時檢查）
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("缺少資料庫連線字串：DefaultConnection");

            // 6. 註冊 Repository 與 Service
            services.AddSingleton<IJudgementRepository>(sp =>
                new JudgementRepository(connectionString));
            services.AddSingleton<IJudgementService, JudgementService>();

            // 7. 註冊表單
            services.AddTransient<ManualUploadForm>();

            // 8. 建立 ServiceProvider 並啟動應用程式
            using var provider = services.BuildServiceProvider();

            ApplicationConfiguration.Initialize();
            Application.Run(provider.GetRequiredService<ManualUploadForm>());
        }
    }
}