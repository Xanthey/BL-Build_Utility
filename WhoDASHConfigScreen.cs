using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    public class WhoDASHConfigScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        private ProjectSelection? _project;
        
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color DarkBlue = Color.FromArgb(41, 98, 165);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color SuccessGreen = Color.FromArgb(40, 167, 69);

        private TextBox? _pathTextBox;
        private Label? _statusLabel;

        public WhoDASHConfigScreen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = BackgroundGray;
            InitializeUI();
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
                Text = "🌐 WhoDASH Web Dashboard",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30)
            };
            headerPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label
            {
                Text = "Configure your web dashboard deployment",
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
                Location = new Point(100, 180),
                Size = new Size(800, 450),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle
            };

            int yPos = 30;

            // Instructions
            var instructionLabel = new Label
            {
                Text = "Please indicate the location of your www root or a suitable temporary folder to hold the files:",
                Font = new Font("Segoe UI", 13F),
                ForeColor = TextDark,
                Location = new Point(30, yPos),
                Size = new Size(740, 60),
                AutoSize = false
            };
            card.Controls.Add(instructionLabel);
            yPos += 70;

            // Example paths
            var exampleLabel = new Label
            {
                Text = "Common web server paths:",
                Font = new Font("Segoe UI", 11F),
                ForeColor = TextLight,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(exampleLabel);
            yPos += 30;

            var example1Label = new Label
            {
                Text = "• XAMPP: C:\\xampp\\htdocs\\whodash\\",
                Font = new Font("Consolas", 10F),
                ForeColor = DarkBlue,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(example1Label);
            yPos += 25;

            var example2Label = new Label
            {
                Text = "• WAMP: C:\\wamp64\\www\\whodash\\",
                Font = new Font("Consolas", 10F),
                ForeColor = DarkBlue,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(example2Label);
            yPos += 25;

            var example3Label = new Label
            {
                Text = "• IIS: C:\\inetpub\\wwwroot\\whodash\\",
                Font = new Font("Consolas", 10F),
                ForeColor = DarkBlue,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(example3Label);
            yPos += 35;

            // Separator
            var separator = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 1),
                BackColor = Color.FromArgb(226, 232, 240)
            };
            card.Controls.Add(separator);
            yPos += 20;

            // Path selection label
            var pathLabel = new Label
            {
                Text = "Dashboard Deployment Path:",
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = TextDark,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(pathLabel);
            yPos += 35;

            // Path textbox
            _pathTextBox = new TextBox
            {
                Location = new Point(30, yPos),
                Size = new Size(630, 30),
                Font = new Font("Segoe UI", 11F)
            };
            _pathTextBox.TextChanged += PathTextBox_TextChanged;
            card.Controls.Add(_pathTextBox);

            // Browse button
            var browseButton = new Button
            {
                Text = "📁 Browse",
                Location = new Point(670, yPos - 2),
                Size = new Size(100, 35),
                BackColor = DarkBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand
            };
            browseButton.FlatAppearance.BorderSize = 0;
            browseButton.Click += BrowseButton_Click;
            
            Color hoverColor = ControlPaint.Dark(DarkBlue, 0.1f);
            browseButton.MouseEnter += (s, e) => browseButton.BackColor = hoverColor;
            browseButton.MouseLeave += (s, e) => browseButton.BackColor = DarkBlue;
            
            card.Controls.Add(browseButton);
            yPos += 50;

            // Status label
            _statusLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextLight,
                Location = new Point(30, yPos),
                Size = new Size(740, 25),
                AutoSize = false
            };
            card.Controls.Add(_statusLabel);
            yPos += 40;

            // Info box
            var infoPanel = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 90),
                BackColor = Color.FromArgb(240, 249, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            var infoIconLabel = new Label
            {
                Text = "💡",
                Font = new Font("Segoe UI Emoji", 16F),
                Location = new Point(15, 30),
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            infoPanel.Controls.Add(infoIconLabel);

            var infoTextLabel = new Label
            {
                Text = "The dashboard consists of PHP and JavaScript files that need to be hosted on a web server.\n" +
                       "Make sure you have a web server (Apache, Nginx, or IIS) with PHP support installed.\n" +
                       "After installation, you'll need to configure the database connection in the config file.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextDark,
                Location = new Point(55, 8),
                Size = new Size(670, 75),
                AutoSize = false
            };
            infoPanel.Controls.Add(infoTextLabel);

            card.Controls.Add(infoPanel);

            this.Controls.Add(card);

            // Center content
            this.Resize += (s, e) =>
            {
                card.Location = new Point((this.Width - card.Width) / 2, 180);
            };
        }

        private void BrowseButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select deployment directory for WhoDASH Dashboard",
                ShowNewFolderButton = true
            };

            if (!string.IsNullOrEmpty(_pathTextBox?.Text))
            {
                try
                {
                    if (Directory.Exists(_pathTextBox.Text))
                    {
                        dialog.SelectedPath = _pathTextBox.Text;
                    }
                }
                catch { }
            }

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                if (_pathTextBox != null)
                {
                    _pathTextBox.Text = dialog.SelectedPath;
                }
            }
        }

        private void PathTextBox_TextChanged(object? sender, EventArgs e)
        {
            ValidatePath();
            if (_controller != null)
            {
                _controller.UpdateNavigationState();
            }
        }

        private void ValidatePath()
        {
            if (_pathTextBox == null || _statusLabel == null) return;

            string path = _pathTextBox.Text.Trim();

            if (string.IsNullOrEmpty(path))
            {
                _statusLabel.Text = "Please specify a deployment path.";
                _statusLabel.ForeColor = TextLight;
                return;
            }

            try
            {
                // Check if path is valid
                Path.GetFullPath(path);
                
                _statusLabel.Text = "✓ Deployment path is valid.";
                _statusLabel.ForeColor = SuccessGreen;
            }
            catch
            {
                _statusLabel.Text = "❌ Invalid path format.";
                _statusLabel.ForeColor = Color.Red;
            }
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
            // Find the dashboard project
            if (_controller != null)
            {
                _project = _controller.WizardData.SelectedProjects.Find(p => p.ProjectId == "whodash-dashboard");
                
                // Set default path
                if (_pathTextBox != null && string.IsNullOrEmpty(_pathTextBox.Text))
                {
                    if (_project?.IsAlreadyInstalled == true && !string.IsNullOrEmpty(_project.CurrentInstallPath))
                    {
                        _pathTextBox.Text = _project.CurrentInstallPath;
                    }
                    else
                    {
                        // Try to detect common web server paths
                        string? detectedPath = TryDetectWebServerPath();
                        if (!string.IsNullOrEmpty(detectedPath))
                        {
                            _pathTextBox.Text = Path.Combine(detectedPath, "whodash");
                        }
                        else
                        {
                            // Default to a temp folder
                            _pathTextBox.Text = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                                "WhoDASH"
                            );
                        }
                    }
                }
            }
        }

        public void OnLeaving()
        {
            // Save configuration
            if (_controller != null && _pathTextBox != null && _project != null)
            {
                _controller.WizardData.ProjectConfigurations[_project.ProjectId] = new ProjectConfiguration
                {
                    ProjectId = _project.ProjectId,
                    InstallPath = _pathTextBox.Text.Trim(),
                    CreateDesktopShortcut = false, // Web dashboards don't need shortcuts
                    CreateStartMenuShortcut = false
                };
            }
        }

        public bool CanNavigateNext()
        {
            if (_pathTextBox == null) return false;
            
            string path = _pathTextBox.Text.Trim();
            if (string.IsNullOrEmpty(path)) return false;

            try
            {
                Path.GetFullPath(path);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string? TryDetectWebServerPath()
        {
            // Common web server document roots
            var commonPaths = new[]
            {
                @"C:\xampp\htdocs",
                @"C:\wamp64\www",
                @"C:\wamp\www",
                @"C:\inetpub\wwwroot",
                @"C:\Apache24\htdocs"
            };

            foreach (var path in commonPaths)
            {
                if (Directory.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }
    }
}
