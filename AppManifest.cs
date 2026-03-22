using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Represents a single installable application
    /// </summary>
    public class AppManifest
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Version { get; set; } = "";
        public string Description { get; set; } = "";
        public string Author { get; set; } = "Belmont Labs";
        
        // Source build information
        public string SourcePath { get; set; } = "";
        public string ProjectFile { get; set; } = "";
        public string BuildConfiguration { get; set; } = "Release";
        public string TargetFramework { get; set; } = "net8.0-windows";
        
        // Web download information (replaces pre-compiled local files)
        public string DownloadUrl { get; set; } = "";
        
        // Legacy: Pre-compiled executable information (deprecated - use DownloadUrl instead)
        public string ExecutablePath { get; set; } = "";
        public List<string> AdditionalFiles { get; set; } = new List<string>();
        
        // Installation settings
        public string DefaultInstallPath { get; set; } = "";
        public bool CreateDesktopShortcut { get; set; } = true;
        public bool CreateStartMenuShortcut { get; set; } = true;
        public string IconPath { get; set; } = "";
        
        // Dependencies
        public List<string> RequiredDependencies { get; set; } = new List<string>();
        public string MinimumDotNetVersion { get; set; } = "8.0";
        
        // Build options
        public bool SupportsSelfContained { get; set; } = true;
        public bool SupportsFrameworkDependent { get; set; } = true;
        public bool SupportsReadyToRun { get; set; } = true;
        
        [JsonIgnore]
        public bool IsInstalled { get; set; } = false;
        
        [JsonIgnore]
        public string? InstalledPath { get; set; }
        
        [JsonIgnore]
        public DateTime? InstalledDate { get; set; }
        
        /// <summary>
        /// Indicates if this is a non-.NET project (like Lua addons, scripts, etc.)
        /// </summary>
        [JsonIgnore]
        public bool IsNonDotNetProject => string.IsNullOrEmpty(ProjectFile);
    }

    /// <summary>
    /// Collection of all available applications
    /// </summary>
    public class AppsCollection
    {
        public string ManifestVersion { get; set; } = "1.0";
        public List<AppManifest> Applications { get; set; } = new List<AppManifest>();
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Build options selected by user
    /// </summary>
    public class BuildOptions
    {
        public BuildType Type { get; set; } = BuildType.SelfContained;
        public bool EnableReadyToRun { get; set; } = false;
        public bool PublishSingleFile { get; set; } = true;
        public string RuntimeIdentifier { get; set; } = "win-x64";
    }

    /// <summary>
    /// Build type enumeration
    /// </summary>
    public enum BuildType
    {
        FrameworkDependent,
        SelfContained,
        SelfContainedReadyToRun
    }

    /// <summary>
    /// Installation progress event arguments
    /// </summary>
    public class InstallProgressEventArgs : EventArgs
    {
        public string Message { get; set; } = "";
        public int ProgressPercentage { get; set; }
        public InstallStage Stage { get; set; }
        
        public InstallProgressEventArgs(string message, int progress, InstallStage stage)
        {
            Message = message;
            ProgressPercentage = progress;
            Stage = stage;
        }
    }

    public enum InstallStage
    {
        Preparing,
        Building,
        Copying,
        CreatingShortcuts,
        Finalizing,
        Complete,
        Error
    }
}
