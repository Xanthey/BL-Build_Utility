using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Service for building .NET applications from source
    /// </summary>
    public class BuildService
    {
        public event EventHandler<InstallProgressEventArgs>? ProgressChanged;
        public event EventHandler<string>? OutputReceived;

        /// <summary>
        /// Build an application from source
        /// </summary>
        public async Task<BuildResult> BuildFromSource(AppManifest app, BuildOptions options, string outputPath)
        {
            var result = new BuildResult();
            
            try
            {
                // Validate .NET SDK is installed
                OnProgressChanged("Checking for .NET SDK...", 5, InstallStage.Preparing);
                
                if (!await CheckDotNetInstalled())
                {
                    result.Success = false;
                    result.ErrorMessage = ".NET SDK not found. Please install .NET SDK 8.0 or later.";
                    return result;
                }

                // Resolve source path relative to base directory (embedded or source)
                string basePath = ResourceExtractor.GetBasePath();
                string fullSourcePath = Path.GetFullPath(Path.Combine(basePath, app.SourcePath));
                string projectFilePath = Path.Combine(fullSourcePath, app.ProjectFile);
                
                OnProgressChanged($"Source path: {fullSourcePath}", 8, InstallStage.Preparing);
                
                if (!Directory.Exists(fullSourcePath))
                {
                    result.Success = false;
                    result.ErrorMessage = $"Source directory not found: {fullSourcePath}";
                    return result;
                }
                
                // Check if this is a non-.NET project (like Lua addons, scripts, etc.)
                if (app.IsNonDotNetProject)
                {
                    OnProgressChanged("Detected non-.NET project - copying files...", 20, InstallStage.Building);
                    
                    // Just copy the source files directly (no compilation needed)
                    if (Directory.Exists(outputPath))
                    {
                        Directory.Delete(outputPath, true);
                    }
                    Directory.CreateDirectory(outputPath);

                    await Task.Run(() => CopyDirectory(fullSourcePath, outputPath));

                    OnProgressChanged("Files copied successfully", 90, InstallStage.Building);
                    
                    result.Success = true;
                    result.OutputPath = outputPath;
                    return result;
                }
                
                if (!File.Exists(projectFilePath))
                {
                    result.Success = false;
                    result.ErrorMessage = $"Project file not found: {projectFilePath}";
                    return result;
                }

                OnProgressChanged("Cleaning old build artifacts...", 10, InstallStage.Preparing);
                
                // Clean old build artifacts
                await CleanProject(fullSourcePath);

                OnProgressChanged("Building application...", 20, InstallStage.Building);

                // Build the project
                string buildCommand = CreateBuildCommand(app, options, outputPath);
                bool buildSuccess = await RunDotNetCommand(buildCommand, fullSourcePath);

                if (!buildSuccess)
                {
                    result.Success = false;
                    result.ErrorMessage = "Build failed. Check the output log for details.";
                    return result;
                }

                OnProgressChanged("Build completed successfully!", 90, InstallStage.Building);

                result.Success = true;
                result.OutputPath = outputPath;
                result.ExecutablePath = Path.Combine(outputPath, app.Name + ".exe");

                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Build error: {ex.Message}";
                OnProgressChanged($"Build failed: {ex.Message}", 0, InstallStage.Error);
                return result;
            }
        }

        /// <summary>
        /// Check if .NET SDK is installed
        /// </summary>
        private async Task<bool> CheckDotNetInstalled()
        {
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(processInfo);
                if (process == null) return false;

                await process.WaitForExitAsync();
                return process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Clean project build artifacts
        /// </summary>
        private async Task CleanProject(string projectPath)
        {
            string binPath = Path.Combine(projectPath, "bin");
            string objPath = Path.Combine(projectPath, "obj");

            await Task.Run(() =>
            {
                try
                {
                    if (Directory.Exists(binPath))
                        Directory.Delete(binPath, true);
                    if (Directory.Exists(objPath))
                        Directory.Delete(objPath, true);
                }
                catch { }
            });
        }

        /// <summary>
        /// Create the dotnet publish command
        /// </summary>
        private string CreateBuildCommand(AppManifest app, BuildOptions options, string outputPath)
        {
            var sb = new StringBuilder();
            sb.Append($"publish -c {app.BuildConfiguration}");
            sb.Append($" -r {options.RuntimeIdentifier}");
            
            switch (options.Type)
            {
                case BuildType.FrameworkDependent:
                    sb.Append(" --self-contained false");
                    break;
                case BuildType.SelfContained:
                    sb.Append(" --self-contained true");
                    break;
                case BuildType.SelfContainedReadyToRun:
                    sb.Append(" --self-contained true");
                    sb.Append(" -p:PublishReadyToRun=true");
                    break;
            }

            // ALWAYS publish as single file
            sb.Append(" -p:PublishSingleFile=true");
            sb.Append(" -p:IncludeNativeLibrariesForSelfExtract=true");
            
            // Compression is ONLY supported for self-contained builds
            if (options.Type != BuildType.FrameworkDependent)
            {
                sb.Append(" -p:EnableCompressionInSingleFile=true");
            }

            sb.Append($" -o \"{outputPath}\"");

            return sb.ToString();
        }

        /// <summary>
        /// Run a dotnet command and capture output
        /// </summary>
        private async Task<bool> RunDotNetCommand(string arguments, string workingDirectory)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process();
            process.StartInfo = processInfo;

            process.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    OnOutputReceived(e.Data);
                    
                    // Update progress based on output
                    if (e.Data.Contains("Restore completed"))
                        OnProgressChanged("Restoring packages...", 30, InstallStage.Building);
                    else if (e.Data.Contains("Compiling"))
                        OnProgressChanged("Compiling source code...", 50, InstallStage.Building);
                    else if (e.Data.Contains("Publishing"))
                        OnProgressChanged("Publishing application...", 70, InstallStage.Building);
                }
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    OnOutputReceived($"ERROR: {e.Data}");
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            await process.WaitForExitAsync();

            return process.ExitCode == 0;
        }

        protected virtual void OnProgressChanged(string message, int progress, InstallStage stage)
        {
            ProgressChanged?.Invoke(this, new InstallProgressEventArgs(message, progress, stage));
        }

        protected virtual void OnOutputReceived(string output)
        {
            OutputReceived?.Invoke(this, output);
        }

        /// <summary>
        /// Recursively copy a directory and all its contents
        /// </summary>
        private void CopyDirectory(string sourceDir, string destDir)
        {
            // Create destination directory
            Directory.CreateDirectory(destDir);

            // Copy all files
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            // Recursively copy subdirectories
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectory(subDir, destSubDir);
            }
        }
    }

    /// <summary>
    /// Result of a build operation
    /// </summary>
    public class BuildResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? OutputPath { get; set; }
        public string? ExecutablePath { get; set; }
    }
}