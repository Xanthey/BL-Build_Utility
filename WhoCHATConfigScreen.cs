using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    public class WhoCHATConfigScreen : Panel, IWizardScreen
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

        public WhoCHATConfigScreen()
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
                Text = "💬 WhoCHAT AddOn",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30)
            };
            headerPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label
            {
                Text = "Configure your WhoCHAT AddOn installation",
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
                Size = new Size(800, 420),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle
            };

            int yPos = 30;

            // Description
            var descLabel = new Label
            {
                Text = "WhoCHAT replaces the default World of Warcraft chat interface with a sleek, " +
                       "Teams-inspired layout — tabbed channels, clean typography, and proper message threading.",
                Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                ForeColor = TextLight,
                Location = new Point(30, yPos),
                Size = new Size(740, 50),
                AutoSize = false
            };
            card.Controls.Add(descLabel);
            yPos += 60;

            // Instructions
            var instructionLabel = new Label
            {
                Text = "Please indicate where your World of Warcraft Wrath of the Lich King 3.3.5 AddOns folder is located:",
                Font = new Font("Segoe UI", 13F),
                ForeColor = TextDark,
                Location = new Point(30, yPos),
                Size = new Size(740, 60),
                AutoSize = false
            };
            card.Controls.Add(instructionLabel);
            yPos += 70;

            // Example path
            var exampleLabel = new Label
            {
                Text = "Usually something like:",
                Font = new Font("Segoe UI", 11F),
                ForeColor = TextLight,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(exampleLabel);
            yPos += 30;

            var examplePathLabel = new Label
            {
                Text = @"X:\World of Warcraft\Interface\AddOns\",
                Font = new Font("Consolas", 11F, FontStyle.Bold),
                ForeColor = DarkBlue,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(examplePathLabel);
            yPos += 40;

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
                Text = "AddOns Folder Path:",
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
                Text = "📂 Browse",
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
                Size = new Size(740, 50),
                AutoSize = false
            };
            card.Controls.Add(_statusLabel);
            yPos += 60;

            // Info box
            var infoPanel = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 70),
                BackColor = Color.FromArgb(240, 249, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            var infoIconLabel = new Label
            {
                Text = "💡",
                Font = new Font("Segoe UI Emoji", 16F),
                Location = new Point(15, 20),
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            infoPanel.Controls.Add(infoIconLabel);

            var infoTextLabel = new Label
            {
                Text = "WhoCHAT will be installed to a 'WhoCHAT' folder inside your AddOns directory.\n" +
                       "Make sure the path points to the 'Interface\\AddOns' folder, not the WhoCHAT subfolder.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextDark,
                Location = new Point(55, 12),
                Size = new Size(670, 45),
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
                Description = @"Select your World of Warcraft Interface\AddOns folder",
                ShowNewFolderButton = false
            };

            if (!string.IsNullOrEmpty(_pathTextBox?.Text))
            {
                try
                {
                    if (Directory.Exists(_pathTextBox.Text))
                        dialog.SelectedPath = _pathTextBox.Text;
                }
                catch { }
            }

            if (dialog.ShowDialog() == DialogResult.OK && _pathTextBox != null)
            {
                _pathTextBox.Text = dialog.SelectedPath;
            }
        }

        private void PathTextBox_TextChanged(object? sender, EventArgs e)
        {
            ValidatePath();
            _controller?.UpdateNavigationState();
        }

        private void ValidatePath()
        {
            if (_pathTextBox == null || _statusLabel == null) return;

            string path = _pathTextBox.Text.Trim();

            if (string.IsNullOrEmpty(path))
            {
                _statusLabel.Text = "Please specify the AddOns folder path.";
                _statusLabel.ForeColor = TextLight;
                return;
            }

            if (!Directory.Exists(path))
            {
                _statusLabel.Text = "\u274c The specified path does not exist.";
                _statusLabel.ForeColor = Color.Red;
                return;
            }

            string folderName = Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar));
            if (!folderName.Equals("AddOns", StringComparison.OrdinalIgnoreCase))
            {
                _statusLabel.Text = "\u26a0\ufe0f  Warning: This doesn't appear to be an 'AddOns' folder. " +
                                    "Make sure you've selected the correct folder.";
                _statusLabel.ForeColor = Color.FromArgb(255, 193, 7);
                return;
            }

            _statusLabel.Text = "\u2714 Path looks good! The addon will be installed to: " +
                                Path.Combine(path, "WhoCHAT");
            _statusLabel.ForeColor = SuccessGreen;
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
            if (_controller != null)
            {
                _project = _controller.WizardData.SelectedProjects.Find(p => p.ProjectId == "whochat-addon");

                if (_pathTextBox != null && string.IsNullOrEmpty(_pathTextBox.Text))
                {
                    // Try to reuse AddOns path already set from another addon config if selected
                    _controller.WizardData.ProjectConfigurations.TryGetValue("whodat-addon", out var whodat);
                    _controller.WizardData.ProjectConfigurations.TryGetValue("thegrudge-addon", out var grudge);
                    var source = whodat ?? grudge;

                    if (source != null && !string.IsNullOrEmpty(source.InstallPath))
                    {
                        _pathTextBox.Text = Path.GetDirectoryName(source.InstallPath) ?? "";
                    }
                    else
                    {
                        string? detectedPath = TryDetectWoWPath();
                        if (!string.IsNullOrEmpty(detectedPath))
                            _pathTextBox.Text = detectedPath;
                        else if (_project?.IsAlreadyInstalled == true && !string.IsNullOrEmpty(_project.CurrentInstallPath))
                            _pathTextBox.Text = Path.GetDirectoryName(_project.CurrentInstallPath) ?? "";
                    }
                }
            }
        }

        public void OnLeaving()
        {
            if (_controller != null && _pathTextBox != null && _project != null)
            {
                string installPath = Path.Combine(_pathTextBox.Text.Trim(), "WhoCHAT");

                _controller.WizardData.ProjectConfigurations[_project.ProjectId] = new ProjectConfiguration
                {
                    ProjectId = _project.ProjectId,
                    InstallPath = installPath,
                    CreateDesktopShortcut = false,
                    CreateStartMenuShortcut = false
                };
            }
        }

        public bool CanNavigateNext()
        {
            if (_pathTextBox == null) return false;
            string path = _pathTextBox.Text.Trim();
            return !string.IsNullOrEmpty(path) && Directory.Exists(path);
        }

        private string? TryDetectWoWPath()
        {
            var commonPaths = new[]
            {
                @"C:\Program Files (x86)\World of Warcraft\Interface\AddOns",
                @"C:\Program Files\World of Warcraft\Interface\AddOns",
                @"D:\World of Warcraft\Interface\AddOns",
                @"E:\World of Warcraft\Interface\AddOns",
                @"C:\Games\World of Warcraft\Interface\AddOns"
            };

            foreach (var path in commonPaths)
            {
                if (Directory.Exists(path))
                    return path;
            }

            return null;
        }
    }
}