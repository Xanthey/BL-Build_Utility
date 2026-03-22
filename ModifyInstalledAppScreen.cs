using System;
using System.Drawing;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    public class ModifyInstalledAppScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        private ProjectSelection? _project;
        
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color DarkBlue = Color.FromArgb(41, 98, 165);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color DangerRed = Color.FromArgb(220, 53, 69);
        private static readonly Color WarningOrange = Color.FromArgb(255, 193, 7);

        private RadioButton? _updateReinstallRadio;
        private RadioButton? _uninstallRadio;
        private CheckBox? _deleteConfigCheckbox;
        private Panel? _deleteConfigPanel;

        public ModifyInstalledAppScreen()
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
                Text = "Modify Installation",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30),
                Name = "titleLabel"
            };
            headerPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label
            {
                Text = "Choose how to modify this installed application",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(230, 240, 250),
                AutoSize = true,
                Location = new Point(52, 72),
                Name = "subtitleLabel"
            };
            headerPanel.Controls.Add(subtitleLabel);

            this.Controls.Add(headerPanel);

            // Content card
            var card = new Panel
            {
                Location = new Point(100, 180),
                Size = new Size(800, 450),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "card"
            };

            int yPos = 30;

            // Current installation info
            var currentInstallLabel = new Label
            {
                Text = "Current Installation:",
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = TextDark,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(currentInstallLabel);
            yPos += 35;

            var installPathLabel = new Label
            {
                Text = "", // Will be set in OnEntering
                Font = new Font("Segoe UI", 11F),
                ForeColor = TextLight,
                Location = new Point(30, yPos),
                Size = new Size(740, 40),
                AutoSize = false,
                Name = "installPathLabel"
            };
            card.Controls.Add(installPathLabel);
            yPos += 50;

            // Separator
            var separator1 = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 1),
                BackColor = Color.FromArgb(226, 232, 240)
            };
            card.Controls.Add(separator1);
            yPos += 20;

            // Options label
            var optionsLabel = new Label
            {
                Text = "What would you like to do?",
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = TextDark,
                Location = new Point(30, yPos),
                AutoSize = true
            };
            card.Controls.Add(optionsLabel);
            yPos += 45;

            // Option 1: Update/Reinstall
            var option1Panel = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 80),
                BackColor = Color.FromArgb(240, 249, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            _updateReinstallRadio = new RadioButton
            {
                Location = new Point(15, 28),
                Size = new Size(25, 25),
                Checked = true
            };
            option1Panel.Controls.Add(_updateReinstallRadio);

            var updateIcon = new Label
            {
                Text = "🔄",
                Font = new Font("Segoe UI Emoji", 18F),
                Location = new Point(50, 23),
                Size = new Size(35, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            option1Panel.Controls.Add(updateIcon);

            var updateLabel = new Label
            {
                Text = "Update/Reinstall",
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = TextDark,
                Location = new Point(95, 18),
                AutoSize = true
            };
            option1Panel.Controls.Add(updateLabel);

            var updateDesc = new Label
            {
                Text = "Replace current installation with fresh files",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextLight,
                Location = new Point(95, 42),
                AutoSize = true
            };
            option1Panel.Controls.Add(updateDesc);

            // Make panel clickable
            option1Panel.Click += (s, e) => { if (_updateReinstallRadio != null) _updateReinstallRadio.Checked = true; };
            foreach (Control ctrl in option1Panel.Controls)
            {
                if (ctrl != _updateReinstallRadio)
                    ctrl.Click += (s, e) => { if (_updateReinstallRadio != null) _updateReinstallRadio.Checked = true; };
            }

            card.Controls.Add(option1Panel);
            yPos += 95;

            // Delete config checkbox (sub-option for update/reinstall)
            _deleteConfigPanel = new Panel
            {
                Location = new Point(60, yPos),
                Size = new Size(710, 35),
                BackColor = CardWhite,
                Name = "deleteConfigPanel"
            };

            _deleteConfigCheckbox = new CheckBox
            {
                Text = "Also delete configuration files (fresh start)",
                Font = new Font("Segoe UI", 11F),
                ForeColor = TextDark,
                Location = new Point(0, 7),
                AutoSize = true
            };
            _deleteConfigPanel.Controls.Add(_deleteConfigCheckbox);

            card.Controls.Add(_deleteConfigPanel);
            yPos += 45;

            // Option 2: Uninstall
            var option2Panel = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 80),
                BackColor = Color.FromArgb(255, 245, 245),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            _uninstallRadio = new RadioButton
            {
                Location = new Point(15, 28),
                Size = new Size(25, 25)
            };
            option2Panel.Controls.Add(_uninstallRadio);

            var uninstallIcon = new Label
            {
                Text = "🗑️",
                Font = new Font("Segoe UI Emoji", 18F),
                Location = new Point(50, 23),
                Size = new Size(35, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            option2Panel.Controls.Add(uninstallIcon);

            var uninstallLabel = new Label
            {
                Text = "Uninstall",
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = DangerRed,
                Location = new Point(95, 18),
                AutoSize = true
            };
            option2Panel.Controls.Add(uninstallLabel);

            var uninstallDesc = new Label
            {
                Text = "Completely remove this application from your system",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextLight,
                Location = new Point(95, 42),
                AutoSize = true
            };
            option2Panel.Controls.Add(uninstallDesc);

            // Make panel clickable
            option2Panel.Click += (s, e) => { if (_uninstallRadio != null) _uninstallRadio.Checked = true; };
            foreach (Control ctrl in option2Panel.Controls)
            {
                if (ctrl != _uninstallRadio)
                    ctrl.Click += (s, e) => { if (_uninstallRadio != null) _uninstallRadio.Checked = true; };
            }

            card.Controls.Add(option2Panel);
            yPos += 95;

            // Warning box
            var warningPanel = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(740, 70),
                BackColor = Color.FromArgb(255, 251, 235),
                BorderStyle = BorderStyle.FixedSingle
            };

            var warningIcon = new Label
            {
                Text = "⚠️",
                Font = new Font("Segoe UI Emoji", 16F),
                Location = new Point(15, 20),
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            warningPanel.Controls.Add(warningIcon);

            var warningText = new Label
            {
                Text = "Uninstalling will remove all program files and shortcuts.\n" +
                       "Your configuration files will be preserved unless you choose to delete them during update.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextDark,
                Location = new Point(55, 12),
                Size = new Size(670, 45),
                AutoSize = false
            };
            warningPanel.Controls.Add(warningText);

            card.Controls.Add(warningPanel);

            this.Controls.Add(card);

            // Radio button change handlers
            if (_updateReinstallRadio != null)
            {
                _updateReinstallRadio.CheckedChanged += (s, e) =>
                {
                    if (_deleteConfigPanel != null && _updateReinstallRadio != null)
                        _deleteConfigPanel.Visible = _updateReinstallRadio.Checked;
                };
            }

            // Center content on resize
            this.Resize += (s, e) =>
            {
                var cardControl = this.Controls["card"];
                if (cardControl != null)
                    cardControl.Location = new Point((this.Width - cardControl.Width) / 2, 180);
            };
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
            // Get the project info
            if (_controller != null)
            {
                // Find the first selected project (there should only be one on modify screen)
                if (_controller.WizardData.SelectedProjects.Count > 0)
                {
                    _project = _controller.WizardData.SelectedProjects[0];
                    
                    // Update header with project name
                    var titleLabel = this.Controls[0].Controls["titleLabel"] as Label;
                    if (titleLabel != null)
                        titleLabel.Text = $"Modify {_project.ProjectName}";
                    
                    // Update install path display
                    var card = this.Controls["card"];
                    if (card != null)
                    {
                        var installPathLabel = card.Controls["installPathLabel"] as Label;
                        if (installPathLabel != null && _project.CurrentInstallPath != null)
                        {
                            installPathLabel.Text = $"📁 Installed at: {_project.CurrentInstallPath}";
                        }
                    }
                }
            }
        }

        public void OnLeaving()
        {
            // Save the modification choice to wizard data
            if (_controller != null && _project != null)
            {
                var config = new ProjectConfiguration
                {
                    ProjectId = _project.ProjectId,
                    InstallPath = _project.CurrentInstallPath ?? "",
                    CreateDesktopShortcut = false, // Will be determined by original settings
                    CreateStartMenuShortcut = false
                };

                // Add modification action info
                if (_uninstallRadio?.Checked == true)
                {
                    config.AdditionalSettings["ModificationAction"] = "Uninstall";
                }
                else
                {
                    config.AdditionalSettings["ModificationAction"] = "UpdateReinstall";
                    config.AdditionalSettings["DeleteConfig"] = _deleteConfigCheckbox?.Checked ?? false;
                }

                _controller.WizardData.ProjectConfigurations[_project.ProjectId] = config;
            }
        }

        public bool CanNavigateNext()
        {
            // Can always proceed from this screen
            return true;
        }
    }
}
