using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Service for installing applications
    /// </summary>
    public class InstallationService
    {
        public event EventHandler<InstallProgressEventArgs>? ProgressChanged;

        /// <summary>
        /// Install an application
        /// </summary>
        public async Task<InstallResult> InstallApplication(
            AppManifest app, 
            string sourcePath, 
            string installPath,
            bool createDesktopShortcut,
            bool createStartMenuShortcut)
        {
            var result = new InstallResult();

            try
            {
                OnProgressChanged("Preparing installation...", 5, InstallStage.Preparing);

                // Create installation directory
                if (!Directory.Exists(installPath))
                {
                    Directory.CreateDirectory(installPath);
                }

                OnProgressChanged("Copying files...", 20, InstallStage.Copying);

                // Copy files
                await CopyDirectory(sourcePath, installPath);

                OnProgressChanged("Files copied successfully", 60, InstallStage.Copying);

                // Create shortcuts
                if (createDesktopShortcut || createStartMenuShortcut)
                {
                    OnProgressChanged("Creating shortcuts...", 70, InstallStage.CreatingShortcuts);

                    string exePath = Path.Combine(installPath, app.Name + ".exe");
                    
                    if (createDesktopShortcut)
                    {
                        CreateDesktopShortcut(app.Name, exePath, app.Description);
                    }

                    if (createStartMenuShortcut)
                    {
                        CreateStartMenuShortcut(app.Name, exePath, app.Description);
                    }
                }

                OnProgressChanged("Finalizing installation...", 90, InstallStage.Finalizing);

                // Save installation info
                SaveInstallationInfo(app, installPath);

                OnProgressChanged("Installation complete!", 100, InstallStage.Complete);

                result.Success = true;
                result.InstalledPath = installPath;
                result.ExecutablePath = Path.Combine(installPath, app.Name + ".exe");

                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Installation failed: {ex.Message}";
                OnProgressChanged($"Installation failed: {ex.Message}", 0, InstallStage.Error);
                return result;
            }
        }

        /// <summary>
        /// Copy directory recursively
        /// </summary>
        private async Task CopyDirectory(string sourceDir, string destDir)
        {
            await Task.Run(() =>
            {
                var dir = new DirectoryInfo(sourceDir);
                
                if (!dir.Exists)
                    throw new DirectoryNotFoundException($"Source directory not found: {sourceDir}");

                DirectoryInfo[] dirs = dir.GetDirectories();
                
                Directory.CreateDirectory(destDir);

                foreach (FileInfo file in dir.GetFiles())
                {
                    string targetFilePath = Path.Combine(destDir, file.Name);
                    file.CopyTo(targetFilePath, true);
                }

                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestDir = Path.Combine(destDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestDir).Wait();
                }
            });
        }

        /// <summary>
        /// Create a desktop shortcut
        /// </summary>
        private void CreateDesktopShortcut(string name, string targetPath, string description)
        {
            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string shortcutPath = Path.Combine(desktopPath, name + ".lnk");

                CreateShortcut(shortcutPath, targetPath, description);
            }
            catch (Exception ex)
            {
                OnProgressChanged($"Warning: Could not create desktop shortcut: {ex.Message}", 0, InstallStage.CreatingShortcuts);
            }
        }

        /// <summary>
        /// Create a start menu shortcut
        /// </summary>
        private void CreateStartMenuShortcut(string name, string targetPath, string description)
        {
            try
            {
                string startMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                string belmontFolder = Path.Combine(startMenuPath, "Belmont Labs");
                
                if (!Directory.Exists(belmontFolder))
                {
                    Directory.CreateDirectory(belmontFolder);
                }

                string shortcutPath = Path.Combine(belmontFolder, name + ".lnk");

                CreateShortcut(shortcutPath, targetPath, description);
            }
            catch (Exception ex)
            {
                OnProgressChanged($"Warning: Could not create start menu shortcut: {ex.Message}", 0, InstallStage.CreatingShortcuts);
            }
        }

        /// <summary>
        /// Create a Windows shortcut using IWshRuntimeLibrary
        /// </summary>
        private void CreateShortcut(string shortcutPath, string targetPath, string description)
        {
            try
            {
                // Using Windows Script Host to create shortcuts
                Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return;

                dynamic? shell = Activator.CreateInstance(shellType);
                if (shell == null) return;
                
                dynamic? shortcut = shell.CreateShortcut(shortcutPath);
                if (shortcut == null) return;
                
                shortcut.TargetPath = targetPath;
                shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath) ?? "";
                shortcut.Description = description;
                shortcut.Save();

                Marshal.ReleaseComObject(shortcut);
                Marshal.ReleaseComObject(shell);
            }
            catch
            {
                // Fallback: create a simple .url file if COM fails
                CreateUrlShortcut(shortcutPath.Replace(".lnk", ".url"), targetPath);
            }
        }

        /// <summary>
        /// Create a simple URL shortcut as fallback
        /// </summary>
        private void CreateUrlShortcut(string shortcutPath, string targetPath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[InternetShortcut]");
            sb.AppendLine($"URL=file:///{targetPath.Replace('\\', '/')}");
            sb.AppendLine($"IconIndex=0");
            sb.AppendLine($"IconFile={targetPath}");
            
            File.WriteAllText(shortcutPath, sb.ToString());
        }

        /// <summary>
        /// Save installation information
        /// </summary>
        private void SaveInstallationInfo(AppManifest app, string installPath)
        {
            try
            {
                string infoPath = Path.Combine(installPath, "install-info.txt");
                var sb = new StringBuilder();
                sb.AppendLine($"Application: {app.Name}");
                sb.AppendLine($"Version: {app.Version}");
                sb.AppendLine($"Installed: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"Installed by: Belmont Labs Build Utility");
                
                File.WriteAllText(infoPath, sb.ToString());
            }
            catch { }
        }

        /// <summary>
        /// Uninstall an application
        /// </summary>
        public async Task<bool> UninstallApplication(AppManifest app, bool deleteConfig = false)
        {
            try
            {
                if (string.IsNullOrEmpty(app.InstalledPath) || !Directory.Exists(app.InstalledPath))
                {
                    OnProgressChanged("Installation directory not found, cleaning up shortcuts...", 30, InstallStage.Preparing);
                }
                else
                {
                    OnProgressChanged("Removing shortcuts...", 20, InstallStage.Preparing);

                    // Remove shortcuts
                    RemoveShortcuts(app.Name);

                    OnProgressChanged("Removing files...", 50, InstallStage.Copying);

                    // Remove installation directory
                    await Task.Run(() =>
                    {
                        try
                        {
                            Directory.Delete(app.InstalledPath, true);
                            OnProgressChanged($"Removed installation directory: {app.InstalledPath}", 70, InstallStage.Copying);
                        }
                        catch (Exception ex)
                        {
                            OnProgressChanged($"Warning: Could not fully remove directory: {ex.Message}", 70, InstallStage.Copying);
                        }
                    });
                }

                // Optionally delete configuration files
                if (deleteConfig)
                {
                    OnProgressChanged("Removing configuration files...", 80, InstallStage.Copying);
                    await RemoveConfigurationFiles(app);
                }

                OnProgressChanged("Uninstallation complete", 100, InstallStage.Complete);

                return true;
            }
            catch (Exception ex)
            {
                OnProgressChanged($"Uninstallation failed: {ex.Message}", 0, InstallStage.Error);
                return false;
            }
        }

        /// <summary>
        /// Remove configuration files for an application
        /// </summary>
        private async Task RemoveConfigurationFiles(AppManifest app)
        {
            await Task.Run(() =>
            {
                try
                {
                    // Remove from app data
                    string appDataPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "BelmontLabsBuildUtility"
                    );

                    // Remove specific app config files (if they exist)
                    string[] configPatterns = new[]
                    {
                        $"{app.Name.Replace(" ", "")}*.json",
                        $"{app.Name.Replace(" ", "")}*.ini",
                        $"{app.Name.Replace(" ", "")}*.xml",
                        $"{app.Name.Replace(" ", "")}*.config"
                    };

                    if (Directory.Exists(appDataPath))
                    {
                        foreach (var pattern in configPatterns)
                        {
                            foreach (var file in Directory.GetFiles(appDataPath, pattern))
                            {
                                try
                                {
                                    File.Delete(file);
                                    OnProgressChanged($"Deleted config: {Path.GetFileName(file)}", 85, InstallStage.Copying);
                                }
                                catch { }
                            }
                        }
                    }

                    // Also check LocalApplicationData
                    string localAppDataPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "Belmont Labs",
                        app.Name
                    );

                    if (Directory.Exists(localAppDataPath))
                    {
                        Directory.Delete(localAppDataPath, true);
                        OnProgressChanged($"Removed config directory: {localAppDataPath}", 90, InstallStage.Copying);
                    }
                }
                catch (Exception ex)
                {
                    OnProgressChanged($"Warning: Could not fully remove configuration: {ex.Message}", 85, InstallStage.Copying);
                }
            });
        }

        /// <summary>
        /// Remove shortcuts for an application
        /// </summary>
        private void RemoveShortcuts(string appName)
        {
            try
            {
                // Remove desktop shortcut
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string desktopShortcut = Path.Combine(desktopPath, appName + ".lnk");
                if (File.Exists(desktopShortcut))
                    File.Delete(desktopShortcut);

                // Remove start menu shortcut
                string startMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                string belmontFolder = Path.Combine(startMenuPath, "Belmont Labs");
                string startMenuShortcut = Path.Combine(belmontFolder, appName + ".lnk");
                if (File.Exists(startMenuShortcut))
                    File.Delete(startMenuShortcut);
            }
            catch { }
        }

        protected virtual void OnProgressChanged(string message, int progress, InstallStage stage)
        {
            ProgressChanged?.Invoke(this, new InstallProgressEventArgs(message, progress, stage));
        }
    }

    /// <summary>
    /// Result of an installation operation
    /// </summary>
    public class InstallResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? InstalledPath { get; set; }
        public string? ExecutablePath { get; set; }
    }
}