using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;

namespace BelmontLabsBuildUtility
{
    public class InstallationProgressScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color SuccessGreen = Color.FromArgb(40, 167, 69);
        private static readonly Color DangerRed = Color.FromArgb(220, 53, 69);
        private static readonly Color WarningOrange = Color.FromArgb(255, 193, 7);

        private RichTextBox? _logTextBox;
        private ProgressBar? _progressBar;
        private Label? _statusLabel;
        private Label? _currentTaskLabel;
        
        private BuildService? _buildService;
        private InstallationService? _installService;
        
        private bool _installationStarted = false;
        private bool _installationComplete = false;
        private bool _hasErrors = false;

        public InstallationProgressScreen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = BackgroundGray;
            InitializeUI();
            InitializeServices();
        }

        private void InitializeUI()
        {
            // Header
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = PrimaryBlue
            };

            var titleLabel = new Label
            {
                Text = "Installation in Progress",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30)
            };
            headerPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label
            {
                Text = "Please wait while we build and install your selected projects",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(230, 240, 250),
                AutoSize = true,
                Location = new Point(52, 72)
            };
            headerPanel.Controls.Add(subtitleLabel);

            this.Controls.Add(headerPanel);

            // Content card
            var card = new Panel
            {
                Location = new Point(50, 160),
                Size = new Size(900, 550),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Current task label
            _currentTaskLabel = new Label
            {
                Text = "Preparing installation...",
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = TextDark,
                Location = new Point(30, 20),
                Size = new Size(840, 30),
                AutoSize = false
            };
            card.Controls.Add(_currentTaskLabel);

            // Progress bar
            _progressBar = new ProgressBar
            {
                Location = new Point(30, 60),
                Size = new Size(840, 30),
                Style = ProgressBarStyle.Continuous,
                Maximum = 100,
                Value = 0
            };
            card.Controls.Add(_progressBar);

            // Status label
            _statusLabel = new Label
            {
                Text = "Ready to start",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextLight,
                Location = new Point(30, 100),
                Size = new Size(840, 25),
                AutoSize = false
            };
            card.Controls.Add(_statusLabel);

            // Separator
            var separator = new Panel
            {
                Location = new Point(30, 135),
                Size = new Size(840, 1),
                BackColor = Color.FromArgb(226, 232, 240)
            };
            card.Controls.Add(separator);

            // Log header
            var logHeaderLabel = new Label
            {
                Text = "📋 Installation Log (Verbose Mode)",
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = TextDark,
                Location = new Point(30, 150),
                AutoSize = true
            };
            card.Controls.Add(logHeaderLabel);

            // Log text box
            _logTextBox = new RichTextBox
            {
                Location = new Point(30, 180),
                Size = new Size(840, 340),
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.FromArgb(220, 220, 220),
                Font = new Font("Consolas", 9F),
                BorderStyle = BorderStyle.None
            };
            card.Controls.Add(_logTextBox);

            this.Controls.Add(card);

            // Center content
            this.Resize += (s, e) =>
            {
                card.Location = new Point((this.Width - card.Width) / 2, 160);
            };
        }

        private void InitializeServices()
        {
            _buildService = new BuildService();
            _buildService.ProgressChanged += BuildService_ProgressChanged;
            _buildService.OutputReceived += BuildService_OutputReceived;

            _installService = new InstallationService();
            _installService.ProgressChanged += InstallService_ProgressChanged;
        }

        private void BuildService_ProgressChanged(object? sender, InstallProgressEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (_progressBar != null)
                    _progressBar.Value = Math.Min(e.ProgressPercentage, 100);
                if (_statusLabel != null)
                    _statusLabel.Text = e.Message;
                
                LogMessage(e.Message, GetColorForStage(e.Stage));
            }));
        }

        private void BuildService_OutputReceived(object? sender, string output)
        {
            this.BeginInvoke(new Action(() =>
            {
                LogMessage(output, Color.LightGray);
            }));
        }

        private void InstallService_ProgressChanged(object? sender, InstallProgressEventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (_progressBar != null)
                    _progressBar.Value = Math.Min(e.ProgressPercentage, 100);
                if (_statusLabel != null)
                    _statusLabel.Text = e.Message;
                
                LogMessage(e.Message, GetColorForStage(e.Stage));
            }));
        }

        private Color GetColorForStage(InstallStage stage)
        {
            return stage switch
            {
                InstallStage.Error => Color.Red,
                InstallStage.Complete => Color.LightGreen,
                InstallStage.Building => Color.Cyan,
                InstallStage.Copying => Color.Yellow,
                _ => Color.White
            };
        }

        private void LogMessage(string message, Color color)
        {
            if (_logTextBox == null) return;

            if (_logTextBox.InvokeRequired)
            {
                _logTextBox.Invoke(new Action(() => LogMessage(message, color)));
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            _logTextBox.SelectionStart = _logTextBox.TextLength;
            _logTextBox.SelectionLength = 0;
            _logTextBox.SelectionColor = Color.FromArgb(150, 150, 150);
            _logTextBox.AppendText($"[{timestamp}] ");
            _logTextBox.SelectionColor = color;
            _logTextBox.AppendText(message + "\n");
            _logTextBox.ScrollToCaret();
        }

        public async Task StartInstallation()
        {
            if (_installationStarted || _controller == null) return;

            _installationStarted = true;
            _hasErrors = false;

            try
            {
                LogMessage("=" + new string('=', 78), Color.Cyan);
                LogMessage("BELMONT LABS BUILD UTILITY - INSTALLATION LOG", Color.Cyan);
                LogMessage("=" + new string('=', 78), Color.Cyan);
                LogMessage($"Installation started at {DateTime.Now:yyyy-MM-dd HH:mm:ss}", Color.White);
                LogMessage($"Total projects to install: {_controller.WizardData.SelectedProjects.Count}", Color.White);
                LogMessage("", Color.White);

                int projectIndex = 0;
                foreach (var project in _controller.WizardData.SelectedProjects)
                {
                    projectIndex++;
                    
                    if (_currentTaskLabel != null)
                        _currentTaskLabel.Text = $"[{projectIndex}/{_controller.WizardData.SelectedProjects.Count}] Installing {project.ProjectName}...";

                    LogMessage("", Color.White);
                    LogMessage($">>> PROJECT {projectIndex}: {project.ProjectName} ({project.ProjectId})", Color.Yellow);
                    LogMessage(new string('-', 80), Color.DarkGray);

                    var config = _controller.WizardData.ProjectConfigurations[project.ProjectId];

                    try
                    {
                        // Check if this is a modification (update/reinstall/uninstall)
                        bool isModification = config.AdditionalSettings.ContainsKey("ModificationAction");
                        
                        if (isModification)
                        {
                            string action = config.AdditionalSettings["ModificationAction"]?.ToString() ?? "";
                            
                            if (action == "Uninstall")
                            {
                                await UninstallProject(project, config);
                            }
                            else if (action == "UpdateReinstall")
                            {
                                bool deleteConfig = config.AdditionalSettings.ContainsKey("DeleteConfig") && 
                                                   (bool)config.AdditionalSettings["DeleteConfig"];
                                await UpdateReinstallProject(project, config, deleteConfig);
                            }
                        }
                        else
                        {
                            // Normal installation
                            switch (project.ProjectId)
                            {
                                case "whodat-addon":
                                    await InstallAddOn(project, config);
                                    break;
                                case "syncdat":
                                    await InstallUploader(project, config);
                                    break;
                                case "whodash-dashboard":
                                    await InstallDashboard(project, config);
                                    break;
                            }
                        }

                        LogMessage($"✓ {project.ProjectName} installation completed successfully", SuccessGreen);
                    }
                    catch (Exception ex)
                    {
                        _hasErrors = true;
                        LogMessage($"✗ ERROR installing {project.ProjectName}: {ex.Message}", Color.Red);
                        LogMessage($"Error Type: {ex.GetType().Name}", Color.Orange);
                        
                        if (ex.StackTrace != null)
                        {
                            LogMessage("Stack Trace:", Color.DarkGray);
                            foreach (var line in ex.StackTrace.Split('\n'))
                            {
                                LogMessage($"  {line.Trim()}", Color.DarkGray);
                            }
                        }
                    }
                }

                _installationComplete = true;

                LogMessage("", Color.White);
                LogMessage("=" + new string('=', 78), Color.Cyan);
                
                if (_hasErrors)
                {
                    LogMessage("INSTALLATION COMPLETED WITH ERRORS", Color.Orange);
                    if (_currentTaskLabel != null)
                        _currentTaskLabel.Text = "⚠️  Installation completed with some errors";
                }
                else
                {
                    LogMessage("ALL INSTALLATIONS COMPLETED SUCCESSFULLY!", SuccessGreen);
                    if (_currentTaskLabel != null)
                        _currentTaskLabel.Text = "✓ All projects installed successfully!";
                }
                
                LogMessage("=" + new string('=', 78), Color.Cyan);
                LogMessage($"Installation finished at {DateTime.Now:yyyy-MM-dd HH:mm:ss}", Color.White);

                if (_progressBar != null)
                    _progressBar.Value = 100;

                // Enable navigation to next screen
                if (_controller != null)
                    _controller.UpdateNavigationState();
            }
            catch (Exception ex)
            {
                _hasErrors = true;
                LogMessage($"FATAL ERROR: {ex.Message}", DangerRed);
                LogMessage("Installation process failed", DangerRed);
            }
        }

        private async Task InstallAddOn(ProjectSelection project, ProjectConfiguration config)
        {
            LogMessage("Project Type: WoW AddOn", Color.White);
            LogMessage($"Install Path: {config.InstallPath}", Color.White);
            LogMessage("", Color.White);

            // Get the addon source files from embedded resources or source directory
            string basePath = ResourceExtractor.GetBasePath();
            string addonSourcePath = Path.Combine(basePath, "apps", "WhoDATAddOn");

            LogMessage($"Looking for addon files at: {addonSourcePath}", Color.Cyan);

            if (!Directory.Exists(addonSourcePath))
            {
                throw new DirectoryNotFoundException($"AddOn source files not found at: {addonSourcePath}");
            }

            LogMessage("✓ AddOn source files found", SuccessGreen);
            LogMessage($"Copying files to: {config.InstallPath}", Color.Cyan);

            // Create install directory
            if (Directory.Exists(config.InstallPath))
            {
                LogMessage("Target directory exists, removing old files...", Color.Yellow);
                Directory.Delete(config.InstallPath, true);
            }

            Directory.CreateDirectory(config.InstallPath);
            LogMessage("✓ Install directory created", SuccessGreen);

            // Copy files
            await Task.Run(() => CopyDirectory(addonSourcePath, config.InstallPath));

            // Count files
            int fileCount = Directory.GetFiles(config.InstallPath, "*.*", SearchOption.AllDirectories).Length;
            LogMessage($"✓ Copied {fileCount} file(s)", SuccessGreen);

            // Mark as installed
            ConfigManager.MarkAsInstalled(new AppManifest
            {
                Id = project.ProjectId,
                Name = project.ProjectName,
                Version = "1.0.0"
            }, config.InstallPath);

            LogMessage("✓ Installation record saved", SuccessGreen);
        }

        private async Task InstallUploader(ProjectSelection project, ProjectConfiguration config)
        {
            LogMessage("Project Type: Windows Application (C#)", Color.White);
            LogMessage($"Install Path: {config.InstallPath}", Color.White);
            LogMessage($"Desktop Shortcut: {config.CreateDesktopShortcut}", Color.White);
            LogMessage($"Start Menu Shortcut: {config.CreateStartMenuShortcut}", Color.White);
            LogMessage("", Color.White);
            LogMessage("⚠️  This project will be built from source - this may take several minutes", Color.Yellow);
            LogMessage("", Color.White);

            // Get source path
            string basePath = ResourceExtractor.GetBasePath();
            string sourcePath = Path.Combine(basePath, "apps", "SyncDAT");

            LogMessage($"Source Path: {sourcePath}", Color.White);

            if (!Directory.Exists(sourcePath))
            {
                throw new DirectoryNotFoundException($"Uploader source files not found at: {sourcePath}");
            }

            LogMessage("✓ Source files found", SuccessGreen);

            // Build from source
            LogMessage("", Color.White);
            LogMessage(">>> STARTING BUILD PROCESS <<<", Color.Cyan);
            LogMessage("", Color.White);

            var appManifest = new AppManifest
            {
                Id = project.ProjectId,
                Name = "SyncDAT",
                Version = "1.0.0",
                SourcePath = "./apps/SyncDAT",
                ProjectFile = "SyncDAT.csproj",
                BuildConfiguration = "Release",
                TargetFramework = "net8.0-windows"
            };

            var buildOptions = new BuildOptions
            {
                Type = BuildType.SelfContained,
                RuntimeIdentifier = "win-x64",
                PublishSingleFile = true
            };

            string tempBuildPath = Path.Combine(Path.GetTempPath(), "BelmontLabsBuild", "SyncDAT");
            
            if (_buildService == null)
                throw new InvalidOperationException("Build service not initialized");

            var buildResult = await _buildService.BuildFromSource(appManifest, buildOptions, tempBuildPath);

            if (!buildResult.Success)
            {
                throw new Exception($"Build failed: {buildResult.ErrorMessage}");
            }

            LogMessage("", Color.White);
            LogMessage("✓ BUILD COMPLETED SUCCESSFULLY", SuccessGreen);
            LogMessage("", Color.White);

            // Install the built application
            LogMessage(">>> INSTALLING APPLICATION <<<", Color.Cyan);
            LogMessage("", Color.White);

            if (_installService == null)
                throw new InvalidOperationException("Installation service not initialized");

            var installResult = await _installService.InstallApplication(
                appManifest,
                tempBuildPath,
                config.InstallPath,
                config.CreateDesktopShortcut,
                config.CreateStartMenuShortcut
            );

            if (!installResult.Success)
            {
                throw new Exception($"Installation failed: {installResult.ErrorMessage}");
            }

            // Mark as installed
            ConfigManager.MarkAsInstalled(appManifest, config.InstallPath);

            LogMessage("✓ Installation record saved", SuccessGreen);
            
            // Clean up temp build
            try
            {
                if (Directory.Exists(tempBuildPath))
                {
                    Directory.Delete(tempBuildPath, true);
                    LogMessage("✓ Temporary build files cleaned up", Color.DarkGray);
                }
            }
            catch { }
        }

        private async Task InstallDashboard(ProjectSelection project, ProjectConfiguration config)
        {
            LogMessage("Project Type: Web Dashboard (PHP/JS)", Color.White);
            LogMessage($"Deploy Path: {config.InstallPath}", Color.White);
            LogMessage("", Color.White);

            // Get the dashboard source files
            string basePath = ResourceExtractor.GetBasePath();
            string dashboardSourcePath = Path.Combine(basePath, "apps", "WhoDASH");

            LogMessage($"Looking for dashboard files at: {dashboardSourcePath}", Color.Cyan);

            if (!Directory.Exists(dashboardSourcePath))
            {
                throw new DirectoryNotFoundException($"Dashboard source files not found at: {dashboardSourcePath}");
            }

            LogMessage("✓ Dashboard source files found", SuccessGreen);
            LogMessage($"Deploying files to: {config.InstallPath}", Color.Cyan);

            // Create deploy directory
            if (Directory.Exists(config.InstallPath))
            {
                LogMessage("Target directory exists, removing old files...", Color.Yellow);
                Directory.Delete(config.InstallPath, true);
            }

            Directory.CreateDirectory(config.InstallPath);
            LogMessage("✓ Deploy directory created", SuccessGreen);

            // Copy files
            await Task.Run(() => CopyDirectory(dashboardSourcePath, config.InstallPath));

            // Count files
            int fileCount = Directory.GetFiles(config.InstallPath, "*.*", SearchOption.AllDirectories).Length;
            LogMessage($"✓ Deployed {fileCount} file(s)", SuccessGreen);

            // Mark as installed
            ConfigManager.MarkAsInstalled(new AppManifest
            {
                Id = project.ProjectId,
                Name = project.ProjectName,
                Version = "1.0.0"
            }, config.InstallPath);

            LogMessage("✓ Installation record saved", SuccessGreen);
            LogMessage("", Color.White);
            LogMessage("⚠️  IMPORTANT: You need to configure the database connection in the config file", Color.Yellow);
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            // Create destination directory
            Directory.CreateDirectory(destDir);

            // Copy all files
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
                LogMessage($"  Copied: {Path.GetFileName(file)}", Color.DarkGray);
            }

            // Recursively copy subdirectories
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectory(subDir, destSubDir);
            }
        }

        private async Task UninstallProject(ProjectSelection project, ProjectConfiguration config)
        {
            LogMessage("Operation Type: UNINSTALL", Color.Orange);
            LogMessage($"Removing: {project.CurrentInstallPath}", Color.White);
            LogMessage("", Color.White);

            var appManifest = new AppManifest
            {
                Id = project.ProjectId,
                Name = project.ProjectName,
                Version = "1.0.0",
                InstalledPath = project.CurrentInstallPath
            };

            if (_installService == null)
                throw new InvalidOperationException("Installation service not initialized");

            bool success = await _installService.UninstallApplication(appManifest, deleteConfig: false);

            if (!success)
            {
                throw new Exception("Uninstallation failed");
            }

            // Mark as uninstalled
            ConfigManager.MarkAsUninstalled(project.ProjectId);
            LogMessage("✅ Uninstallation record removed", SuccessGreen);
        }

        private async Task UpdateReinstallProject(ProjectSelection project, ProjectConfiguration config, bool deleteConfig)
        {
            LogMessage("Operation Type: UPDATE/REINSTALL", Color.Cyan);
            LogMessage($"Target: {config.InstallPath}", Color.White);
            LogMessage($"Delete Config: {deleteConfig}", Color.White);
            LogMessage("", Color.White);

            // First, uninstall the old version
            LogMessage(">>> STEP 1: Removing old installation <<<", Color.Yellow);
            LogMessage("", Color.White);

            var appManifest = new AppManifest
            {
                Id = project.ProjectId,
                Name = project.ProjectName,
                Version = "1.0.0",
                InstalledPath = project.CurrentInstallPath
            };

            if (_installService == null)
                throw new InvalidOperationException("Installation service not initialized");

            bool uninstallSuccess = await _installService.UninstallApplication(appManifest, deleteConfig);

            if (!uninstallSuccess)
            {
                LogMessage("⚠️ Warning: Uninstall had some issues, continuing with installation...", WarningOrange);
            }
            else
            {
                LogMessage("✅ Old installation removed", SuccessGreen);
            }

            LogMessage("", Color.White);
            LogMessage(">>> STEP 2: Installing fresh copy <<<", Color.Yellow);
            LogMessage("", Color.White);

            // Now perform fresh installation
            switch (project.ProjectId)
            {
                case "whodat-addon":
                    await InstallAddOn(project, config);
                    break;
                case "syncdat":
                    await InstallUploader(project, config);
                    break;
                case "whodash-dashboard":
                    await InstallDashboard(project, config);
                    break;
            }

            LogMessage("", Color.White);
            LogMessage("✅ Update/Reinstall completed successfully", SuccessGreen);
        }

        public void Initialize(WizardController controller)
        {
            _controller = controller;
        }

        public void ShowScreen(Form containerForm)
        {
            this.Parent = containerForm;
            this.Visible = true;
            this.BringToFront();
        }

        public void HideScreen()
        {
            this.Visible = false;
        }

        public void OnEntering()
        {
            // Start installation when screen is shown
            Task.Run(async () => await StartInstallation());
        }

        public void OnLeaving()
        {
            // Nothing to do when leaving
        }

        public bool CanNavigateNext()
        {
            // Can only proceed once installation is complete
            return _installationComplete;
        }
    }
}
