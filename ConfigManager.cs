using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Manages application manifests and installation tracking
    /// </summary>
    public class ConfigManager
    {
        private static readonly string AppDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BelmontLabsBuildUtility"
        );

        private static readonly string InstallTrackingPath = Path.Combine(AppDataPath, "installed-apps.json");

        /// <summary>
        /// Load the applications manifest
        /// </summary>
        public static AppsCollection LoadManifest(string? customPath = null)
        {
            string manifestFile;
            
            if (customPath != null)
            {
                manifestFile = customPath;
            }
            else
            {
                // Get base path (either embedded resources or source directory)
                string basePath = ResourceExtractor.GetBasePath();
                manifestFile = Path.Combine(basePath, "apps-manifest.json");
            }

            if (!File.Exists(manifestFile))
            {
                // Return default manifest with sample app
                return CreateDefaultManifest();
            }

            try
            {
                string json = File.ReadAllText(manifestFile);
                var manifest = JsonSerializer.Deserialize<AppsCollection>(json);
                return manifest ?? CreateDefaultManifest();
            }
            catch
            {
                return CreateDefaultManifest();
            }
        }

        /// <summary>
        /// Save the applications manifest
        /// </summary>
        public static void SaveManifest(AppsCollection manifest, string? customPath = null)
        {
            string manifestFile;
            
            if (customPath != null)
            {
                manifestFile = customPath;
            }
            else
            {
                // Save to the executable's directory (for portable installs)
                string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
                manifestFile = Path.Combine(exeDirectory, "apps-manifest.json");
            }
            
            EnsureDirectoryExists(Path.GetDirectoryName(manifestFile));

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(manifest, options);
            File.WriteAllText(manifestFile, json);
        }

        /// <summary>
        /// Load installation tracking data
        /// </summary>
        public static Dictionary<string, InstalledAppInfo> LoadInstallationTracking()
        {
            if (!File.Exists(InstallTrackingPath))
            {
                return new Dictionary<string, InstalledAppInfo>();
            }

            try
            {
                string json = File.ReadAllText(InstallTrackingPath);
                var tracking = JsonSerializer.Deserialize<Dictionary<string, InstalledAppInfo>>(json);
                return tracking ?? new Dictionary<string, InstalledAppInfo>();
            }
            catch
            {
                return new Dictionary<string, InstalledAppInfo>();
            }
        }

        /// <summary>
        /// Save installation tracking data
        /// </summary>
        public static void SaveInstallationTracking(Dictionary<string, InstalledAppInfo> tracking)
        {
            EnsureDirectoryExists(AppDataPath);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(tracking, options);
            File.WriteAllText(InstallTrackingPath, json);
        }

        /// <summary>
        /// Mark an application as installed
        /// </summary>
        public static void MarkAsInstalled(AppManifest app, string installPath)
        {
            var tracking = LoadInstallationTracking();
            
            tracking[app.Id] = new InstalledAppInfo
            {
                AppId = app.Id,
                AppName = app.Name,
                Version = app.Version,
                InstallPath = installPath,
                InstalledDate = DateTime.Now
            };

            SaveInstallationTracking(tracking);
        }

        /// <summary>
        /// Mark an application as uninstalled
        /// </summary>
        public static void MarkAsUninstalled(string appId)
        {
            var tracking = LoadInstallationTracking();
            
            if (tracking.ContainsKey(appId))
            {
                tracking.Remove(appId);
                SaveInstallationTracking(tracking);
            }
        }

        /// <summary>
        /// Get installation info for an app
        /// </summary>
        public static InstalledAppInfo? GetInstallationInfo(string appId)
        {
            var tracking = LoadInstallationTracking();
            return tracking.ContainsKey(appId) ? tracking[appId] : null;
        }

        /// <summary>
        /// Update manifest with installation status
        /// </summary>
        public static void UpdateManifestWithInstallStatus(AppsCollection manifest)
        {
            var tracking = LoadInstallationTracking();

            foreach (var app in manifest.Applications)
            {
                if (tracking.ContainsKey(app.Id))
                {
                    var info = tracking[app.Id];
                    app.IsInstalled = true;
                    app.InstalledPath = info.InstallPath;
                    app.InstalledDate = info.InstalledDate;
                }
                else
                {
                    app.IsInstalled = false;
                    app.InstalledPath = null;
                    app.InstalledDate = null;
                }
            }
        }

        /// <summary>
        /// Create default manifest with sample applications
        /// </summary>
        private static AppsCollection CreateDefaultManifest()
        {
            var manifest = new AppsCollection
            {
                ManifestVersion = "1.0",
                LastUpdated = DateTime.Now,
                Applications = new List<AppManifest>()
            };

            return manifest;
        }

        /// <summary>
        /// Ensure a directory exists
        /// </summary>
        private static void EnsureDirectoryExists(string? path)
        {
            if (!string.IsNullOrEmpty(path) && !Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        /// <summary>
        /// Get default installation path for an app
        /// </summary>
        public static string GetDefaultInstallPath(AppManifest app)
        {
            if (!string.IsNullOrEmpty(app.DefaultInstallPath))
            {
                return app.DefaultInstallPath;
            }

            // Use LocalApplicationData instead of Program Files to avoid requiring admin rights
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Belmont Labs",
                app.Name
            );
        }
    }

    /// <summary>
    /// Information about an installed application
    /// </summary>
    public class InstalledAppInfo
    {
        public string AppId { get; set; } = "";
        public string AppName { get; set; } = "";
        public string Version { get; set; } = "";
        public string InstallPath { get; set; } = "";
        public DateTime InstalledDate { get; set; }
    }
}
