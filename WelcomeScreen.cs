using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Principal;
using System.Diagnostics;

namespace BelmontLabsBuildUtility
{
    public class WelcomeScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color DarkBlue = Color.FromArgb(41, 98, 165);
        private static readonly Color LightBlue = Color.FromArgb(230, 240, 250);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color WarningOrange = Color.FromArgb(255, 193, 7);

        private Panel? _adminPanel;

        public WelcomeScreen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = BackgroundGray;
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Hero section
            var heroPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 300,
                BackColor = PrimaryBlue
            };

            // Large welcome icon/logo
            var iconLabel = new Label
            {
                Text = "🏢",
                Font = new Font("Segoe UI Emoji", 72F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 50)
            };
            iconLabel.Location = new Point((heroPanel.Width - iconLabel.Width) / 2, 40);
            heroPanel.Controls.Add(iconLabel);

            // Title
            var titleLabel = new Label
            {
                Text = "Belmont Labs Build Utility",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 150)
            };
            titleLabel.Location = new Point((heroPanel.Width - titleLabel.PreferredWidth) / 2, 150);
            heroPanel.Controls.Add(titleLabel);

            // Subtitle
            var subtitleLabel = new Label
            {
                Text = "Universal Installer & Build Tool",
                Font = new Font("Segoe UI", 16F),
                ForeColor = LightBlue,
                AutoSize = true,
                Location = new Point(0, 200)
            };
            subtitleLabel.Location = new Point((heroPanel.Width - subtitleLabel.PreferredWidth) / 2, 200);
            heroPanel.Controls.Add(subtitleLabel);

            // Version
            var versionLabel = new Label
            {
                Text = "Version 2.0.0",
                Font = new Font("Segoe UI", 11F),
                ForeColor = LightBlue,
                AutoSize = true,
                Location = new Point(0, 245)
            };
            versionLabel.Location = new Point((heroPanel.Width - versionLabel.PreferredWidth) / 2, 245);
            heroPanel.Controls.Add(versionLabel);

            this.Controls.Add(heroPanel);

            // Content panel
            var contentPanel = new Panel
            {
                Location = new Point(100, 330),
                Size = new Size(800, 300),
                BackColor = BackgroundGray
            };

            int yPos = 0;

            // Welcome message
            var welcomeLabel = new Label
            {
                Text = "Welcome to the Belmont Labs Build Utility!",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(0, yPos)
            };
            contentPanel.Controls.Add(welcomeLabel);
            yPos += 50;

            // Description
            var descLabel = new Label
            {
                Text = "This installer will help you install and configure various Belmont Labs software projects.\n\n" +
                       "Features:\n" +
                       "  • Install WhoDAT AddOn for World of Warcraft\n" +
                       "  • Install SyncDAT application\n" +
                       "  • Deploy WhoDASH Web Dashboard\n" +
                       "  • Automatic build and configuration\n" +
                       "  • Easy shortcut creation",
                Font = new Font("Segoe UI", 12F),
                ForeColor = TextLight,
                Location = new Point(0, yPos),
                Size = new Size(780, 180),
                AutoSize = false
            };
            contentPanel.Controls.Add(descLabel);
            yPos += 190;

            this.Controls.Add(contentPanel);

            // Admin recommendation panel
            _adminPanel = CreateAdminPanel();
            this.Controls.Add(_adminPanel);

            // Center content on resize
            this.Resize += (s, e) =>
            {
                if (titleLabel != null)
                    titleLabel.Location = new Point((heroPanel.Width - titleLabel.PreferredWidth) / 2, 150);
                if (subtitleLabel != null)
                    subtitleLabel.Location = new Point((heroPanel.Width - subtitleLabel.PreferredWidth) / 2, 200);
                if (versionLabel != null)
                    versionLabel.Location = new Point((heroPanel.Width - versionLabel.PreferredWidth) / 2, 245);
                
                contentPanel.Location = new Point((this.Width - contentPanel.Width) / 2, 330);
                if (_adminPanel != null)
                    _adminPanel.Location = new Point((this.Width - _adminPanel.Width) / 2, 650);
            };
        }

        private Panel CreateAdminPanel()
        {
            var panel = new Panel
            {
                Location = new Point(200, 650),
                Size = new Size(600, 100),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle
            };

            bool isAdmin = IsRunningAsAdmin();

            if (isAdmin)
            {
                // Running as admin - show success message
                var iconLabel = new Label
                {
                    Text = "✓",
                    Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(40, 167, 69),
                    Location = new Point(15, 30),
                    Size = new Size(40, 40),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panel.Controls.Add(iconLabel);

                var messageLabel = new Label
                {
                    Text = "Running as Administrator",
                    Font = new Font("Segoe UI Semibold", 13F),
                    ForeColor = TextDark,
                    Location = new Point(65, 22),
                    AutoSize = true
                };
                panel.Controls.Add(messageLabel);

                var detailLabel = new Label
                {
                    Text = "You have full installation privileges.",
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = TextLight,
                    Location = new Point(65, 48),
                    AutoSize = true
                };
                panel.Controls.Add(detailLabel);
            }
            else
            {
                // Not running as admin - show warning and elevation button
                var iconLabel = new Label
                {
                    Text = "⚠",
                    Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                    ForeColor = WarningOrange,
                    Location = new Point(15, 30),
                    Size = new Size(40, 40),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panel.Controls.Add(iconLabel);

                var messageLabel = new Label
                {
                    Text = "Administrator Rights Recommended",
                    Font = new Font("Segoe UI Semibold", 12F),
                    ForeColor = TextDark,
                    Location = new Point(65, 18),
                    AutoSize = true
                };
                panel.Controls.Add(messageLabel);

                var detailLabel = new Label
                {
                    Text = "For full installation capabilities, we recommend running as Administrator.",
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = TextLight,
                    Location = new Point(65, 43),
                    Size = new Size(310, 40),
                    AutoSize = false
                };
                panel.Controls.Add(detailLabel);

                // Elevation button
                var elevateButton = new Button
                {
                    Text = "🔒 Run as Administrator",
                    Location = new Point(390, 25),
                    Size = new Size(190, 50),
                    BackColor = DarkBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 10F),
                    Cursor = Cursors.Hand
                };
                elevateButton.FlatAppearance.BorderSize = 0;
                elevateButton.Click += ElevateButton_Click;
                
                Color hoverColor = ControlPaint.Dark(DarkBlue, 0.1f);
                elevateButton.MouseEnter += (s, e) => elevateButton.BackColor = hoverColor;
                elevateButton.MouseLeave += (s, e) => elevateButton.BackColor = DarkBlue;
                
                panel.Controls.Add(elevateButton);
            }

            return panel;
        }

        private void ElevateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = Application.ExecutablePath,
                    UseShellExecute = true,
                    Verb = "runas" // Request UAC elevation
                };

                Process.Start(startInfo);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to restart as administrator: {ex.Message}\n\n" +
                    "You can continue without administrator rights, but some installations may fail.",
                    "Elevation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private bool IsRunningAsAdmin()
        {
            try
            {
                var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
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
            // Screen is being shown
        }

        public void OnLeaving()
        {
            // Screen is being hidden
        }

        public bool CanNavigateNext()
        {
            // Can always proceed from welcome screen
            return true;
        }
    }
}
