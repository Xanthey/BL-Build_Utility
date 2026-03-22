using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Service for downloading applications from the web
    /// </summary>
    public class DownloadService
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };

        public event EventHandler<InstallProgressEventArgs>? ProgressChanged;
        public event EventHandler<DownloadProgressEventArgs>? DownloadProgressChanged;

        /// <summary>
        /// Download and extract an application from a URL
        /// </summary>
        public async Task<DownloadResult> DownloadAndExtract(AppManifest app, string outputPath)
        {
            var result = new DownloadResult();

            try
            {
                if (string.IsNullOrEmpty(app.DownloadUrl))
                {
                    result.Success = false;
                    result.ErrorMessage = "No download URL specified for this application.";
                    return result;
                }

                OnProgressChanged("Preparing download...", 5, InstallStage.Preparing);

                // Create temporary download path
                string tempPath = Path.Combine(Path.GetTempPath(), "BelmontLabsDownload");
                if (!Directory.Exists(tempPath))
                {
                    Directory.CreateDirectory(tempPath);
                }

                string zipFilePath = Path.Combine(tempPath, $"{app.Name}_{DateTime.Now:yyyyMMddHHmmss}.zip");

                OnProgressChanged($"Downloading from: {app.DownloadUrl}", 10, InstallStage.Building);

                // Download the file
                using (var response = await _httpClient.GetAsync(app.DownloadUrl, HttpCompletionOption.ResponseHeadersRead))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        result.Success = false;
                        result.ErrorMessage = $"Download failed: HTTP {(int)response.StatusCode}";
                        return result;
                    }

                    var totalBytes = response.Content.Headers.ContentLength ?? 0;
                    var totalMB = totalBytes / (1024.0 * 1024.0);

                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(zipFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true))
                    {
                        var buffer = new byte[81920]; // 80KB buffer for better performance
                        long totalRead = 0;
                        int bytesRead;
                        long lastReportedBytes = 0;
                        var reportInterval = totalBytes / 100; // Report every 1% of progress
                        if (reportInterval < 524288) reportInterval = 524288; // At least every 512KB

                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead);
                            totalRead += bytesRead;

                            // Only update UI periodically to avoid overhead
                            if (totalBytes > 0 && (totalRead - lastReportedBytes) >= reportInterval)
                            {
                                lastReportedBytes = totalRead;
                                var progress = (int)((totalRead * 40) / totalBytes) + 10; // 10-50%
                                var downloadedMB = totalRead / (1024.0 * 1024.0);
                                OnProgressChanged($"Downloading... {downloadedMB:F1} MB / {totalMB:F1} MB", progress, InstallStage.Building);
                                OnDownloadProgressChanged(totalRead, totalBytes);
                            }
                        }
                        
                        // Final update
                        if (totalBytes > 0)
                        {
                            OnProgressChanged($"Download complete: {totalMB:F1} MB", 50, InstallStage.Building);
                        }
                    }
                }

                // Check if this is a ZIP file or a direct executable
                bool isZipFile = zipFilePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ||
                                IsZipFile(zipFilePath);

                if (isZipFile)
                {
                    OnProgressChanged("Download complete, extracting files...", 55, InstallStage.Copying);

                    // Create output directory
                    if (Directory.Exists(outputPath))
                    {
                        Directory.Delete(outputPath, true);
                    }
                    Directory.CreateDirectory(outputPath);

                    // Extract the ZIP file
                    await Task.Run(() =>
                    {
                        ZipFile.ExtractToDirectory(zipFilePath, outputPath);
                    });

                    OnProgressChanged("Extraction complete", 90, InstallStage.Copying);
                }
                else
                {
                    OnProgressChanged("Single file download, no extraction needed...", 55, InstallStage.Copying);

                    // It's a direct file download (like .exe), just move it
                    if (Directory.Exists(outputPath))
                    {
                        Directory.Delete(outputPath, true);
                    }
                    Directory.CreateDirectory(outputPath);

                    // Get the filename from the URL
                    string fileName = Path.GetFileName(new Uri(app.DownloadUrl).LocalPath);
                    string destFile = Path.Combine(outputPath, fileName);

                    File.Move(zipFilePath, destFile);

                    OnProgressChanged("Download complete", 90, InstallStage.Copying);
                }

                // Clean up temp file (if it still exists)
                try
                {
                    if (File.Exists(zipFilePath))
                    {
                        File.Delete(zipFilePath);
                    }
                }
                catch { }

                result.Success = true;
                result.OutputPath = outputPath;
                result.ExtractedFiles = Directory.GetFiles(outputPath, "*.*", SearchOption.AllDirectories).Length;

                return result;
            }
            catch (HttpRequestException ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Network error: {ex.Message}";
                OnProgressChanged($"Download failed: {ex.Message}", 0, InstallStage.Error);
                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Download/Extract error: {ex.Message}";
                OnProgressChanged($"Error: {ex.Message}", 0, InstallStage.Error);
                return result;
            }
        }

        /// <summary>
        /// Check if a URL is reachable
        /// </summary>
        public async Task<bool> CheckUrlReachable(string url)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Head, url);
                var response = await _httpClient.SendAsync(request);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        protected virtual void OnProgressChanged(string message, int progress, InstallStage stage)
        {
            ProgressChanged?.Invoke(this, new InstallProgressEventArgs(message, progress, stage));
        }

        protected virtual void OnDownloadProgressChanged(long bytesReceived, long totalBytes)
        {
            DownloadProgressChanged?.Invoke(this, new DownloadProgressEventArgs(bytesReceived, totalBytes));
        }

        /// <summary>
        /// Check if a file is a ZIP file by reading its magic bytes
        /// </summary>
        private bool IsZipFile(string filePath)
        {
            try
            {
                // ZIP files start with 'PK' (0x50 0x4B)
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                if (fs.Length < 2) return false;

                byte[] buffer = new byte[2];
                fs.Read(buffer, 0, 2);

                return buffer[0] == 0x50 && buffer[1] == 0x4B; // 'PK'
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Result of a download operation
    /// </summary>
    public class DownloadResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? OutputPath { get; set; }
        public int ExtractedFiles { get; set; }
    }

    /// <summary>
    /// Download progress event arguments
    /// </summary>
    public class DownloadProgressEventArgs : EventArgs
    {
        public long BytesReceived { get; set; }
        public long TotalBytes { get; set; }
        public double ProgressPercentage => TotalBytes > 0 ? (BytesReceived * 100.0) / TotalBytes : 0;

        public DownloadProgressEventArgs(long bytesReceived, long totalBytes)
        {
            BytesReceived = bytesReceived;
            TotalBytes = totalBytes;
        }
    }
}
