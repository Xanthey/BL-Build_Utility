using System;
using System.Linq;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Handles semantic version comparison (e.g., 3.3.0 vs 3.3.5)
    /// </summary>
    public static class VersionHelper
    {
        /// <summary>
        /// Compare two semantic version strings
        /// </summary>
        /// <returns>
        /// -1 if version1 < version2
        ///  0 if version1 == version2
        ///  1 if version1 > version2
        /// </returns>
        public static int CompareVersions(string version1, string version2)
        {
            try
            {
                var v1 = ParseVersion(version1);
                var v2 = ParseVersion(version2);

                if (v1.Major != v2.Major) return v1.Major.CompareTo(v2.Major);
                if (v1.Minor != v2.Minor) return v1.Minor.CompareTo(v2.Minor);
                if (v1.Patch != v2.Patch) return v1.Patch.CompareTo(v2.Patch);
                
                return 0;
            }
            catch
            {
                // If parsing fails, do string comparison
                return string.Compare(version1, version2, StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Check if newVersion is newer than currentVersion
        /// </summary>
        public static bool IsNewerVersion(string currentVersion, string newVersion)
        {
            return CompareVersions(currentVersion, newVersion) < 0;
        }

        /// <summary>
        /// Parse semantic version string (e.g., "3.3.5" or "v3.3.5")
        /// </summary>
        private static (int Major, int Minor, int Patch) ParseVersion(string version)
        {
            // Remove 'v' prefix if present
            version = version.TrimStart('v', 'V');

            // Split by dots
            var parts = version.Split('.', '-', '_');
            
            int major = 0, minor = 0, patch = 0;

            if (parts.Length > 0) int.TryParse(parts[0], out major);
            if (parts.Length > 1) int.TryParse(parts[1], out minor);
            if (parts.Length > 2) int.TryParse(parts[2], out patch);

            return (major, minor, patch);
        }

        /// <summary>
        /// Extract version from filename (e.g., "WhoDAT-3.3.0.zip" -> "3.3.0")
        /// </summary>
        public static string? ExtractVersionFromFilename(string filename)
        {
            try
            {
                // Remove extension
                var nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(filename);
                
                // Common patterns: AppName-3.3.0 or AppName_v3.3.0
                var parts = nameWithoutExt.Split('-', '_');
                
                // Look for version-like string (contains dots and numbers)
                foreach (var part in parts)
                {
                    if (part.Contains('.') && part.Any(char.IsDigit))
                    {
                        return part.TrimStart('v', 'V');
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Format version string for display
        /// </summary>
        public static string FormatVersion(string version)
        {
            if (string.IsNullOrEmpty(version)) return "Unknown";
            
            // Add 'v' prefix if not present
            if (!version.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                return "v" + version;
            }
            
            return version;
        }
    }
}
