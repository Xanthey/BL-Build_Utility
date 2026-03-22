using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    public class ReviewScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color SuccessGreen = Color.FromArgb(40, 167, 69);

        private Panel? _reviewContentPanel;

        public ReviewScreen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = BackgroundGray;
            this.AutoScroll = true;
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
                Text = "Ready to Install",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30)
            };
            headerPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label
            {
                Text = "Review your selections before we begin",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(230, 240, 250),
                AutoSize = true,
                Location = new Point(52, 72)
            };
            headerPanel.Controls.Add(subtitleLabel);

            this.Controls.Add(headerPanel);

            // Content panel for project reviews
            _reviewContentPanel = new Panel
            {
                Location = new Point(100, 150),
                Size = new Size(800, 500),
                BackColor = BackgroundGray,
                AutoScroll = true
            };
            this.Controls.Add(_reviewContentPanel);

            // Center content
            this.Resize += (s, e) =>
            {
                if (_reviewContentPanel != null)
                    _reviewContentPanel.Location = new Point((this.Width - _reviewContentPanel.Width) / 2, 150);
            };
        }

        private void PopulateReviewContent()
        {
            if (_reviewContentPanel == null || _controller == null) return;

            _reviewContentPanel.Controls.Clear();

            int yPos = 0;

            // Summary header
            var summaryLabel = new Label
            {
                Text = $"You've selected {_controller.WizardData.SelectedProjects.Count} project(s) to install:",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = TextDark,
                Location = new Point(0, yPos),
                AutoSize = true
            };
            _reviewContentPanel.Controls.Add(summaryLabel);
            yPos += 50;

            // Create a review card for each project
            foreach (var project in _controller.WizardData.SelectedProjects)
            {
                var config = _controller.WizardData.ProjectConfigurations.ContainsKey(project.ProjectId)
                    ? _controller.WizardData.ProjectConfigurations[project.ProjectId]
                    : null;

                var card = CreateProjectReviewCard(project, config, yPos);
                _reviewContentPanel.Controls.Add(card);
                yPos += 160;
            }

            // Important note
            yPos += 20;
            var notePanel = new Panel
            {
                Location = new Point(0, yPos),
                Size = new Size(780, 100),
                BackColor = Color.FromArgb(255, 251, 235),
                BorderStyle = BorderStyle.FixedSingle
            };

            var noteIconLabel = new Label
            {
                Text = "⚠️",
                Font = new Font("Segoe UI Emoji", 20F),
                Location = new Point(20, 30),
                Size = new Size(40, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            notePanel.Controls.Add(noteIconLabel);

            var noteTextLabel = new Label
            {
                Text = "Please note:\n" +
                       "• The SyncDAT will be compiled from source (may take several minutes)\n" +
                       "• Ensure you have sufficient disk space for all installations\n" +
                       "• Administrator rights may be required for some installation paths",
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextDark,
                Location = new Point(70, 15),
                Size = new Size(690, 70),
                AutoSize = false
            };
            notePanel.Controls.Add(noteTextLabel);

            _reviewContentPanel.Controls.Add(notePanel);
        }

        private Panel CreateProjectReviewCard(ProjectSelection project, ProjectConfiguration? config, int yPos)
        {
            var card = new Panel
            {
                Location = new Point(0, yPos),
                Size = new Size(780, 140),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Project icon and name
            var iconLabel = new Label
            {
                Text = GetProjectIcon(project.ProjectId),
                Font = new Font("Segoe UI Emoji", 24F),
                Location = new Point(20, 20),
                Size = new Size(40, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(iconLabel);

            var nameLabel = new Label
            {
                Text = project.ProjectName,
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = TextDark,
                Location = new Point(70, 25),
                AutoSize = true
            };
            card.Controls.Add(nameLabel);

            // Check if this is a modification
            bool isModification = config != null && config.AdditionalSettings.ContainsKey("ModificationAction");
            
            if (isModification)
            {
                string action = config?.AdditionalSettings["ModificationAction"]?.ToString() ?? "";
                
                if (action == "Uninstall")
                {
                    var actionLabel = new Label
                    {
                        Text = "🗑️ Uninstall",
                        Font = new Font("Segoe UI Semibold", 11F),
                        ForeColor = Color.FromArgb(220, 53, 69),
                        Location = new Point(70, 52),
                        AutoSize = true
                    };
                    card.Controls.Add(actionLabel);
                }
                else if (action == "UpdateReinstall")
                {
                    bool deleteConfig = config?.AdditionalSettings.ContainsKey("DeleteConfig") == true && 
                                       (bool)config.AdditionalSettings["DeleteConfig"];
                    
                    var actionLabel = new Label
                    {
                        Text = deleteConfig ? "🔄 Update/Reinstall (with config deletion)" : "🔄 Update/Reinstall",
                        Font = new Font("Segoe UI Semibold", 11F),
                        ForeColor = Color.FromArgb(23, 162, 184),
                        Location = new Point(70, 52),
                        AutoSize = true
                    };
                    card.Controls.Add(actionLabel);
                }
            }
            else if (project.IsAlreadyInstalled)
            {
                var updateLabel = new Label
                {
                    Text = "🔄 Update/Reinstall",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(255, 193, 7),
                    Location = new Point(70, 52),
                    AutoSize = true
                };
                card.Controls.Add(updateLabel);
            }
            else
            {
                var newLabel = new Label
                {
                    Text = "✨ New Installation",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = SuccessGreen,
                    Location = new Point(70, 52),
                    AutoSize = true
                };
                card.Controls.Add(newLabel);
            }

            int detailsYPos = 85;

            // Installation path (or current path for uninstall)
            if (config != null)
            {
                var pathLabel = new Label
                {
                    Text = $"📁 Path: {config.InstallPath}",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = TextLight,
                    Location = new Point(30, detailsYPos),
                    Size = new Size(720, 20),
                    AutoSize = false,
                    AutoEllipsis = true
                };
                card.Controls.Add(pathLabel);
                detailsYPos += 25;

                // Shortcuts (if applicable and not uninstalling)
                bool isUninstall = config.AdditionalSettings.ContainsKey("ModificationAction") && 
                                  config.AdditionalSettings["ModificationAction"]?.ToString() == "Uninstall";
                
                if (!isUninstall && (config.CreateDesktopShortcut || config.CreateStartMenuShortcut))
                {
                    var shortcutsText = "🔗 Shortcuts: ";
                    if (config.CreateDesktopShortcut && config.CreateStartMenuShortcut)
                        shortcutsText += "Desktop, Start Menu";
                    else if (config.CreateDesktopShortcut)
                        shortcutsText += "Desktop";
                    else if (config.CreateStartMenuShortcut)
                        shortcutsText += "Start Menu";

                    var shortcutsLabel = new Label
                    {
                        Text = shortcutsText,
                        Font = new Font("Segoe UI", 10F),
                        ForeColor = TextLight,
                        Location = new Point(30, detailsYPos),
                        AutoSize = true
                    };
                    card.Controls.Add(shortcutsLabel);
                }
            }

            return card;
        }


        private string GetProjectIcon(string projectId)
        {
            return projectId switch
            {
                "whodat-addon" => "📦",
                "syncdat" => "⬆️",
                "whodash-dashboard" => "🌐",
                _ => "📋"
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
            // Populate the review content when entering
            PopulateReviewContent();
        }

        public void OnLeaving()
        {
            // Nothing to do when leaving
        }

        public bool CanNavigateNext()
        {
            // Can always proceed from review screen
            return true;
        }
    }
}
