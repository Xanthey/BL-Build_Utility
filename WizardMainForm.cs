using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace BelmontLabsBuildUtility
{
    public class WizardMainForm : Form
    {
        private WizardController? _wizardController;
        
        private static readonly Color PrimaryBlue = Color.FromArgb(52, 128, 204);
        private static readonly Color DarkBlue = Color.FromArgb(41, 98, 165);
        private static readonly Color BackgroundGray = Color.FromArgb(245, 247, 250);
        private static readonly Color TextLight = Color.FromArgb(113, 128, 150);

        private Panel? _navigationPanel;
        private Button? _backButton;
        private Button? _nextButton;
        private Label? _stepLabel;

        public WizardMainForm()
        {
            InitializeComponent();
            InitializeWizard();
        }

        private void InitializeComponent()
        {
            this.Text = "Belmont Labs Build Utility";
            this.Size = new Size(1000, 900);
            this.MinimumSize = new Size(900, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BackgroundGray;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Navigation panel at bottom
            _navigationPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Step indicator
            _stepLabel = new Label
            {
                Text = "Step 1 of 7",
                Font = new Font("Segoe UI", 11F),
                ForeColor = TextLight,
                Location = new Point(30, 30),
                AutoSize = true
            };
            _navigationPanel.Controls.Add(_stepLabel);

            // Back button
            _backButton = CreateNavigationButton("← Back", 700, false);
            _backButton.Click += BackButton_Click;
            _navigationPanel.Controls.Add(_backButton);

            // Next/Continue button
            _nextButton = CreateNavigationButton("Continue ←", 820, true);
            _nextButton.Click += NextButton_Click;
            _navigationPanel.Controls.Add(_nextButton);

            this.Controls.Add(_navigationPanel);
        }

        private Button CreateNavigationButton(string text, int x, bool isPrimary)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, 20),
                Size = new Size(140, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 11F),
                Cursor = Cursors.Hand
            };

            if (isPrimary)
            {
                button.BackColor = PrimaryBlue;
                button.ForeColor = Color.White;
                Color hoverColor = ControlPaint.Dark(PrimaryBlue, 0.1f);
                button.MouseEnter += (s, e) => button.BackColor = hoverColor;
                button.MouseLeave += (s, e) => button.BackColor = PrimaryBlue;
            }
            else
            {
                button.BackColor = Color.FromArgb(226, 232, 240);
                button.ForeColor = Color.FromArgb(45, 55, 72);
                Color hoverColor = ControlPaint.Dark(Color.FromArgb(226, 232, 240), 0.05f);
                button.MouseEnter += (s, e) => button.BackColor = hoverColor;
                button.MouseLeave += (s, e) => button.BackColor = Color.FromArgb(226, 232, 240);
            }

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void InitializeWizard()
        {
            // Extract embedded resources if running from embedded executable
            ResourceExtractor.EnsureResourcesExtracted();

            _wizardController = new WizardController(this);
            _wizardController.NavigationChanged += WizardController_NavigationChanged;
            _wizardController.WizardCompleted += WizardController_WizardCompleted;

            // Add only the base screens - config screens will be added dynamically
            // based on project selection
            _wizardController.AddScreen(new WelcomeScreen());
            _wizardController.AddScreen(new ProjectSelectionScreen());
            
            // These will be inserted dynamically after project selection:
            // - WhoDATAddonConfigScreen (if selected)
            // - SyncDATConfigScreen (if selected)
            // - WhoDASHConfigScreen (if selected)
            
            // Add the final screens that always appear
            _wizardController.AddScreen(new ReviewScreen());
            _wizardController.AddScreen(new InstallationProgressScreen());
            _wizardController.AddScreen(new CompletionScreen());

            // Start the wizard
            _wizardController.Start();
        }

        private void BackButton_Click(object? sender, EventArgs e)
        {
            _wizardController?.NavigateBack();
        }

        private void NextButton_Click(object? sender, EventArgs e)
        {
            // Special handling for specific screens
            if (_nextButton?.Text == "Close Builder")
            {
                // Close the application
                Application.Exit();
                return;
            }

            _wizardController?.NavigateNext();
        }

        private void WizardController_NavigationChanged(object? sender, WizardNavigationEventArgs e)
        {
            if (_stepLabel == null || _backButton == null || _nextButton == null) return;

            // Update step indicator - but we need to account for dynamic screens
            // For now, show actual current step
            _stepLabel.Text = $"Step {e.CurrentStep} of {e.TotalSteps}";

            // Update back button
            _backButton.Enabled = e.CanGoBack;
            _backButton.Visible = e.CanGoBack;

            // Update next button
            _nextButton.Enabled = e.CanGoNext;

            // Change button text based on screen
            if (e.CurrentStep == e.TotalSteps)
            {
                // Last screen (completion)
                _nextButton.Text = "Close Builder";
                _nextButton.Enabled = true;
            }
            else if (e.CurrentStep == e.TotalSteps - 2)
            {
                // Review screen (before installation)
                _nextButton.Text = "Start Install ⚡";
            }
            else if (e.CurrentStep == e.TotalSteps - 1)
            {
                // Installation screen
                _nextButton.Text = "Finish ←";
            }
            else
            {
                _nextButton.Text = "Continue ←";
            }
        }

        private void WizardController_WizardCompleted(object? sender, EventArgs e)
        {
            // Wizard is complete, user should close the application
        }
    }
}
