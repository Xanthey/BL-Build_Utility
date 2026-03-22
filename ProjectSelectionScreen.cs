using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    public class ProjectSelectionScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color SuccessGreen = Color.FromArgb(40, 167, 69);

        private readonly List<ProjectCheckBox> _projectCheckBoxes = new List<ProjectCheckBox>();

        public ProjectSelectionScreen()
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
                Text = "Select Projects",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30)
            };
            headerPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label
            {
                Text = "Which projects are we meddling with today?",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(230, 240, 250),
                AutoSize = true,
                Location = new Point(52, 72)
            };
            headerPanel.Controls.Add(subtitleLabel);

            this.Controls.Add(headerPanel);

            // Content area
            var contentPanel = new Panel
            {
                Location = new Point(50, 150),
                Size = new Size(900, 500),
                BackColor = BackgroundGray,
                AutoScroll = true
            };

            // Define available projects
            var projects = new[]
            {
                new {
                    Id = "whodat-addon",
                    Name = "WhoDAT AddOn",
                    Type = ProjectType.Addon,
                    Description = "World of Warcraft addon for tracking character data in Wrath of the Lich King 3.3.5",
                    Icon = "📦",
                    Size = "~150 KB"
                },
                new {
                    Id = "whodat-uploader",
                    Name = "SyncDAT",
                    Type = ProjectType.Application,
                    Description = "Bi-directional sync: uploads WhoDAT.lua and downloads TheGrudge.lua from your WoW SavedVariables folder",
                    Icon = "⬆️",
                    Size = "~65 MB (self-contained)"
                },
                new {
                    Id = "whodash-dashboard",
                    Name = "WhoDASH Web Dashboard",
                    Type = ProjectType.WebDashboard,
                    Description = "Web-based dashboard for viewing and managing WhoDAT character data",
                    Icon = "🌐",
                    Size = "~2 MB (PHP/JS files)"
                },
                new {
                    Id = "thegrudge-addon",
                    Name = "TheGrudge AddOn",
                    Type = ProjectType.Addon,
                    Description = "In-game alerts for your WhoDASH nemeses — never be caught off guard again",
                    Icon = "😈",
                    Size = "~50 KB"
                },
                new {
                    Id = "whochat-addon",
                    Name = "WhoCHAT AddOn",
                    Type = ProjectType.Addon,
                    Description = "MS Teams-style chat interface replacement for World of Warcraft",
                    Icon = "💬",
                    Size = "~200 KB"
                }
            };

            int yPos = 0;
            foreach (var project in projects)
            {
                var projectCard = CreateProjectCard(
                    project.Id,
                    project.Name,
                    project.Type,
                    project.Description,
                    project.Icon,
                    project.Size,
                    yPos
                );
                contentPanel.Controls.Add(projectCard);
                yPos += 140;
            }

            this.Controls.Add(contentPanel);

            // Instructions at bottom
            var instructionsLabel = new Label
            {
                Text = "ðŸ’¡ Tip: You can select multiple projects to install them all in one go!",
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = TextLight,
                Location = new Point(50, 670),
                AutoSize = true
            };
            this.Controls.Add(instructionsLabel);
        }

        private Panel CreateProjectCard(string id, string name, ProjectType type, string description, string icon, string size, int yPos)
        {
            var card = new Panel
            {
                Location = new Point(0, yPos),
                Size = new Size(880, 120),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            // Checkbox
            var checkbox = new CheckBox
            {
                Location = new Point(20, 45),
                Size = new Size(30, 30),
                Tag = new { Id = id, Name = name, Type = type }
            };
            checkbox.CheckedChanged += ProjectCheckBox_CheckedChanged;
            card.Controls.Add(checkbox);

            _projectCheckBoxes.Add(new ProjectCheckBox
            {
                CheckBox = checkbox,
                ProjectId = id,
                ProjectName = name,
                ProjectType = type
            });

            // Icon
            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 32F),
                Location = new Point(60, 35),
                Size = new Size(60, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(iconLabel);

            // Project name
            var nameLabel = new Label
            {
                Text = name,
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = TextDark,
                Location = new Point(130, 20),
                AutoSize = true
            };
            card.Controls.Add(nameLabel);

            // Description
            var descLabel = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 11F),
                ForeColor = TextLight,
                Location = new Point(130, 50),
                Size = new Size(600, 50),
                AutoSize = false
            };
            card.Controls.Add(descLabel);

            // Size info
            var sizeLabel = new Label
            {
                Text = size,
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextLight,
                Location = new Point(750, 45),
                AutoSize = true
            };
            card.Controls.Add(sizeLabel);

            // Check for existing installation
            var installInfo = ConfigManager.GetInstallationInfo(id);
            if (installInfo != null)
            {
                var installedLabel = new Label
                {
                    Text = "âœ“ Already Installed",
                    Font = new Font("Segoe UI Semibold", 10F),
                    ForeColor = SuccessGreen,
                    Location = new Point(730, 20),
                    AutoSize = true
                };
                card.Controls.Add(installedLabel);
                
                // Add "Select to Modify" text
                var modifyLabel = new Label
                {
                    Text = "Select to Modify",
                    Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                    ForeColor = TextLight,
                    Location = new Point(730, 45),
                    AutoSize = true
                };
                card.Controls.Add(modifyLabel);
            }

            // Make entire card clickable
            card.Click += (s, e) => checkbox.Checked = !checkbox.Checked;
            foreach (Control control in card.Controls)
            {
                if (control != checkbox)
                {
                    control.Click += (s, e) => checkbox.Checked = !checkbox.Checked;
                }
            }

            // Highlight effect
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(250, 252, 255);
            card.MouseLeave += (s, e) => card.BackColor = CardWhite;

            return card;
        }

        private void ProjectCheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (_controller != null)
            {
                _controller.UpdateNavigationState();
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
            // Update selected projects in wizard data
            if (_controller != null)
            {
                _controller.WizardData.SelectedProjects.Clear();
            }
        }

        public void OnLeaving()
        {
            // Save selected projects to wizard data
            if (_controller == null) return;

            _controller.WizardData.SelectedProjects.Clear();

            foreach (var projectCb in _projectCheckBoxes.Where(p => p.CheckBox.Checked))
            {
                var installInfo = ConfigManager.GetInstallationInfo(projectCb.ProjectId);
                
                _controller.WizardData.SelectedProjects.Add(new ProjectSelection
                {
                    ProjectId = projectCb.ProjectId,
                    ProjectName = projectCb.ProjectName,
                    Type = projectCb.ProjectType,
                    IsAlreadyInstalled = installInfo != null,
                    CurrentInstallPath = installInfo?.InstallPath
                });
            }
            
            // Rebuild the wizard screens to only include config screens for selected projects
            _controller.ClearAndRebuildScreensAfterProjectSelection();
        }

        public bool CanNavigateNext()
        {
            // Must have at least one project selected
            return _projectCheckBoxes.Any(p => p.CheckBox.Checked);
        }

        private class ProjectCheckBox
        {
            public CheckBox CheckBox { get; set; } = null!;
            public string ProjectId { get; set; } = "";
            public string ProjectName { get; set; } = "";
            public ProjectType ProjectType { get; set; }
        }
    }
}