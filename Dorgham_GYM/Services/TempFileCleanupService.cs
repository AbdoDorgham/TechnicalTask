using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Dorgham_GYM.Services
{
    public class TempFileCleanupService : BackgroundService
    {
        private readonly string _tempFolder;
        private readonly ILogger<TempFileCleanupService> _logger;
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(12);
        private readonly TimeSpan _maxFileAge = TimeSpan.FromMinutes(30);

        public TempFileCleanupService(IWebHostEnvironment env, ILogger<TempFileCleanupService> logger)
        {
            _tempFolder = Path.Combine(env.WebRootPath, "Images", "temp");
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    CleanupOldFiles();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during temp file cleanup");
                }

                await Task.Delay(_cleanupInterval, stoppingToken);
            }
        }

        private void CleanupOldFiles()
        {
            if (!Directory.Exists(_tempFolder)) return;

            var cutoff = DateTime.Now.Subtract(_maxFileAge);
            var deletedCount = 0;

            foreach (var file in Directory.GetFiles(_tempFolder))
            {
                if (File.GetCreationTime(file) < cutoff)
                {
                    File.Delete(file);
                    deletedCount++;
                }
            }

            if (deletedCount > 0)
                _logger.LogInformation("Temp cleanup: deleted {Count} orphaned file(s)", deletedCount);
        }
    }
}
