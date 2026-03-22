using System;
using System.Drawing;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    public class CompletionScreen : Panel, IWizardScreen
    {
        private WizardController? _controller;
        
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color CardWhite = Color.White;
        private static readonly Color TextDark = Color.FromArgb(45, 55, 72);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);
        private static readonly Color SuccessGreen = Color.FromArgb(40, 167, 69);

        public CompletionScreen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = BackgroundGray;
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Success icon
            var iconLabel = new Label
            {
                Text = "✅",
                Font = new Font("Segoe UI Emoji", 120F),
                ForeColor = SuccessGreen,
                AutoSize = true,
                Location = new Point(400, 80),
                Name = "iconLabel"
            };
            this.Controls.Add(iconLabel);

            // Title
            var titleLabel = new Label
            {
                Text = "Installation Complete!",
                Font = new Font("Segoe UI", 36F, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(300, 250),
                Name = "titleLabel"
            };
            this.Controls.Add(titleLabel);

            // Thank you message
            var thankYouLabel = new Label
            {
                Text = "Thank you for trying my projects!",
                Font = new Font("Segoe UI", 18F),
                ForeColor = TextLight,
                AutoSize = true,
                Location = new Point(300, 320),
                Name = "thankYouLabel"
            };
            this.Controls.Add(thankYouLabel);

            // Message card
            var card = new Panel
            {
                Location = new Point(200, 400),
                Size = new Size(600, 200),
                BackColor = CardWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "card"
            };

            var messageLabel = new Label
            {
                Text = "I hope you enjoy using these tools!\n\n" +
                       "If you encounter any issues or have suggestions for improvements, " +
                       "please don't hesitate to reach out.\n\n" +
                       "All installed projects are now ready to use. You can find shortcuts " +
                       "on your desktop or in the Start Menu (where applicable).",
                Font = new Font("Segoe UI", 12F),
                ForeColor = TextDark,
                Location = new Point(30, 30),
                Size = new Size(540, 140),
                TextAlign = ContentAlignment.TopLeft,
                AutoSize = false
            };
            card.Controls.Add(messageLabel);

            this.Controls.Add(card);

            // Credits
            var creditsLabel = new Label
            {
                Text = "— Belmont Labs",
                Font = new Font("Segoe UI", 14F, FontStyle.Italic),
                ForeColor = PrimaryBlue,
                AutoSize = true,
                Location = new Point(400, 630),
                Name = "creditsLabel"
            };
            this.Controls.Add(creditsLabel);

            // Center content on resize
            this.Resize += (s, e) => CenterElements();
        }

        private void CenterElements()
        {
            if (this.Width == 0) return; // Not ready yet

            var iconLabel = this.Controls["iconLabel"];
            var titleLabel = this.Controls["titleLabel"];
            var thankYouLabel = this.Controls["thankYouLabel"];
            var card = this.Controls["card"];
            var creditsLabel = this.Controls["creditsLabel"];

            if (iconLabel != null)
                iconLabel.Location = new Point((this.Width - iconLabel.Width) / 2, 80);
            if (titleLabel != null)
                titleLabel.Location = new Point((this.Width - titleLabel.Width) / 2, 250);
            if (thankYouLabel != null)
                thankYouLabel.Location = new Point((this.Width - thankYouLabel.Width) / 2, 320);
            if (card != null)
                card.Location = new Point((this.Width - card.Width) / 2, 400);
            if (creditsLabel != null)
                creditsLabel.Location = new Point((this.Width - creditsLabel.Width) / 2, 630);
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
            
            // Force layout after being added to parent
            this.PerformLayout();
            CenterElements();
        }

        public void HideScreen()
        {
            this.Visible = false;
        }

        public void OnEntering()
        {
            // Force centering when screen is shown
            CenterElements();
        }

        public void OnLeaving()
        {
            // Screen is being hidden
        }

        public bool CanNavigateNext()
        {
            // This is the last screen, so no "next" navigation
            return false;
        }
    }
}