using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Extracts embedded resources (apps folder and manifest) from the executable
    /// </summary>
    public static class ResourceExtractor
    {
        private static readonly string ExtractPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BelmontLabsBuildUtility",
            "Resources"
        );

        /// <summary>
        /// Ensure all embedded resources are extracted
        /// </summary>
        public static void EnsureResourcesExtracted()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceNames = assembly.GetManifestResourceNames();

            // Check if we have embedded resources
            bool hasEmbeddedResources = resourceNames.Any(r => r.StartsWith("apps\\") || r == "apps-manifest.json");

            if (!hasEmbeddedResources)
            {
                // No embedded resources, must be running from source directory
                return;
            }

            // Create extraction directory
            if (!Directory.Exists(ExtractPath))
            {
                Directory.CreateDirectory(ExtractPath);
            }

            // Extract apps-manifest.json
            ExtractResource(assembly, "apps-manifest.json", Path.Combine(ExtractPath, "apps-manifest.json"));

            // Extract all apps folder files
            foreach (var resourceName in resourceNames.Where(r => r.StartsWith("apps\\")))
            {
                // Convert resource name back to file path
                string relativePath = resourceName.Replace("\\", Path.DirectorySeparatorChar.ToString());
                string outputPath = Path.Combine(ExtractPath, relativePath);

                ExtractResource(assembly, resourceName, outputPath);
            }
        }

        /// <summary>
        /// Extract a single resource to a file
        /// </summary>
        private static void ExtractResource(Assembly assembly, string resourceName, string outputPath)
        {
            try
            {
                // Create directory if needed
                string? directory = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Skip if file already exists and is recent (within 1 hour)
                if (File.Exists(outputPath))
                {
                    var fileInfo = new FileInfo(outputPath);
                    if (DateTime.Now - fileInfo.LastWriteTime < TimeSpan.FromHours(1))
                    {
                        return; // File is recent, skip extraction
                    }
                }

                // Extract the resource
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null)
                {
                    return; // Resource not found
                }

                using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
                stream.CopyTo(fileStream);
            }
            catch
            {
                // Silently fail - not critical
            }
        }

        /// <summary>
        /// Get the path where resources are extracted
        /// </summary>
        public static string GetResourcePath()
        {
            return ExtractPath;
        }

        /// <summary>
        /// Check if running from embedded resources or from source directory
        /// </summary>
        public static bool IsRunningFromEmbeddedResources()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceNames = assembly.GetManifestResourceNames();
            return resourceNames.Any(r => r.StartsWith("apps\\") || r == "apps-manifest.json");
        }

        /// <summary>
        /// Get the base path for apps and manifest (either extracted or source directory)
        /// </summary>
        public static string GetBasePath()
        {
            if (IsRunningFromEmbeddedResources())
            {
                // Running from embedded resources
                return ExtractPath;
            }
            else
            {
                // Running from source directory
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        /// <summary>
        /// Force re-extraction of all resources
        /// </summary>
        public static void ForceReExtract()
        {
            if (Directory.Exists(ExtractPath))
            {
                try
                {
                    Directory.Delete(ExtractPath, true);
                }
                catch { }
            }

            EnsureResourcesExtracted();
        }
    }
}
