using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BelmontLabsBuildUtility
{
    /// <summary>
    /// Controls the wizard flow and manages screen transitions
    /// </summary>
    public class WizardController
    {
        private readonly Form _containerForm;
        private readonly List<IWizardScreen> _screens;
        private int _currentScreenIndex = -1;
        private IWizardScreen? _currentScreen;

        public WizardData WizardData { get; } = new WizardData();

        public event EventHandler<WizardNavigationEventArgs>? NavigationChanged;
        public event EventHandler? WizardCompleted;

        public WizardController(Form containerForm)
        {
            _containerForm = containerForm;
            _screens = new List<IWizardScreen>();
        }

        public void AddScreen(IWizardScreen screen)
        {
            _screens.Add(screen);
            screen.Initialize(this);
        }

        public void InsertScreensAfterCurrent(List<IWizardScreen> screensToInsert)
        {
            // Insert screens after the current screen
            int insertIndex = _currentScreenIndex + 1;
            
            foreach (var screen in screensToInsert)
            {
                screen.Initialize(this);
                _screens.Insert(insertIndex, screen);
                insertIndex++;
            }
        }

        public void RemoveScreensAfterIndex(int afterIndex)
        {
            // Remove screens after the given index (used to clear old config screens)
            if (afterIndex < _screens.Count - 1)
            {
                int removeCount = _screens.Count - afterIndex - 1;
                // Keep the last 3 screens (Review, Installation, Completion)
                removeCount = Math.Max(0, removeCount - 3);
                
                if (removeCount > 0)
                {
                    _screens.RemoveRange(afterIndex + 1, removeCount);
                }
            }
        }

        public void ClearAndRebuildScreensAfterProjectSelection()
        {
            // Keep: Welcome, ProjectSelection
            // Remove: All config screens
            // Re-add: Selected config screens (or modify screens) + Review + Installation + Completion
            
            // Find the indices of our fixed screens
            int projectSelectionIndex = -1;
            int reviewIndex = -1;
            int installationIndex = -1;
            int completionIndex = -1;
            
            for (int i = 0; i < _screens.Count; i++)
            {
                if (_screens[i] is ProjectSelectionScreen)
                    projectSelectionIndex = i;
                else if (_screens[i] is ReviewScreen)
                    reviewIndex = i;
                else if (_screens[i] is InstallationProgressScreen)
                    installationIndex = i;
                else if (_screens[i] is CompletionScreen)
                    completionIndex = i;
            }
            
            // Remove all config screens between ProjectSelection and Review
            if (projectSelectionIndex >= 0 && reviewIndex > projectSelectionIndex + 1)
            {
                int removeCount = reviewIndex - projectSelectionIndex - 1;
                _screens.RemoveRange(projectSelectionIndex + 1, removeCount);
            }
            
            // Now insert the config screens for selected projects
            var configScreens = new List<IWizardScreen>();
            
            foreach (var project in WizardData.SelectedProjects)
            {
                // If project is already installed, show modify screen instead of config screen
                if (project.IsAlreadyInstalled)
                {
                    // Add modify screen
                    configScreens.Add(new ModifyInstalledAppScreen());
                }
                else
                {
                    // Add regular config screens for new installations
                    switch (project.ProjectId)
                    {
                        case "whodat-addon":
                            configScreens.Add(new WhoDATAddonConfigScreen());
                            break;
                        case "whodat-uploader":
                            configScreens.Add(new WhoDATUploaderConfigScreen());
                            break;
                        case "whodash-dashboard":
                            configScreens.Add(new WhoDASHConfigScreen());
                            break;
                        case "thegrudge-addon":
                            configScreens.Add(new TheGrudgeConfigScreen());
                            break;
                        case "whochat-addon":
                            configScreens.Add(new WhoCHATConfigScreen());
                            break;
                    }
                }
            }
            
            // Insert config screens after ProjectSelection
            int insertAt = projectSelectionIndex + 1;
            foreach (var screen in configScreens)
            {
                screen.Initialize(this);
                _screens.Insert(insertAt, screen);
                insertAt++;
            }
        }

        public void Start()
        {
            if (_screens.Count == 0)
                throw new InvalidOperationException("No screens added to wizard");

            NavigateToScreen(0);
        }

        public void NavigateNext()
        {
            if (_currentScreenIndex < _screens.Count - 1)
            {
                NavigateToScreen(_currentScreenIndex + 1);
            }
            else
            {
                CompleteWizard();
            }
        }

        public void NavigateBack()
        {
            if (_currentScreenIndex > 0)
            {
                NavigateToScreen(_currentScreenIndex - 1);
            }
        }

        public bool CanNavigateNext()
        {
            return _currentScreen?.CanNavigateNext() ?? false;
        }

        public bool CanNavigateBack()
        {
            return _currentScreenIndex > 0;
        }

        private void NavigateToScreen(int index)
        {
            if (index < 0 || index >= _screens.Count)
                return;

            // Hide current screen
            if (_currentScreen != null)
            {
                _currentScreen.OnLeaving();
                _currentScreen.HideScreen();
            }

            _currentScreenIndex = index;
            _currentScreen = _screens[_currentScreenIndex];

            // Show new screen
            _currentScreen.ShowScreen(_containerForm);
            _currentScreen.OnEntering();

            // Notify navigation changed
            NavigationChanged?.Invoke(this, new WizardNavigationEventArgs
            {
                CurrentStep = _currentScreenIndex + 1,
                TotalSteps = _screens.Count,
                CanGoBack = CanNavigateBack(),
                CanGoNext = CanNavigateNext(),
                IsLastScreen = _currentScreenIndex == _screens.Count - 1
            });
        }

        private void CompleteWizard()
        {
            WizardCompleted?.Invoke(this, EventArgs.Empty);
        }

        public void UpdateNavigationState()
        {
            NavigationChanged?.Invoke(this, new WizardNavigationEventArgs
            {
                CurrentStep = _currentScreenIndex + 1,
                TotalSteps = _screens.Count,
                CanGoBack = CanNavigateBack(),
                CanGoNext = CanNavigateNext(),
                IsLastScreen = _currentScreenIndex == _screens.Count - 1
            });
        }
    }

    /// <summary>
    /// Interface for wizard screens
    /// </summary>
    public interface IWizardScreen
    {
        void Initialize(WizardController controller);
        void ShowScreen(Form containerForm);
        void HideScreen();
        void OnEntering();
        void OnLeaving();
        bool CanNavigateNext();
    }

    /// <summary>
    /// Data shared across wizard screens
    /// </summary>
    public class WizardData
    {
        public List<ProjectSelection> SelectedProjects { get; } = new List<ProjectSelection>();
        public Dictionary<string, ProjectConfiguration> ProjectConfigurations { get; } = new Dictionary<string, ProjectConfiguration>();
    }

    public class ProjectSelection
    {
        public string ProjectId { get; set; } = "";
        public string ProjectName { get; set; } = "";
        public ProjectType Type { get; set; }
        public bool IsAlreadyInstalled { get; set; }
        public string? CurrentInstallPath { get; set; }
    }

    public class ProjectConfiguration
    {
        public string ProjectId { get; set; } = "";
        public string InstallPath { get; set; } = "";
        public bool CreateDesktopShortcut { get; set; }
        public bool CreateStartMenuShortcut { get; set; }
        public Dictionary<string, object> AdditionalSettings { get; } = new Dictionary<string, object>();
    }

    public enum ProjectType
    {
        Addon,
        Application,
        WebDashboard
    }

    public class WizardNavigationEventArgs : EventArgs
    {
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
        public bool CanGoBack { get; set; }
        public bool CanGoNext { get; set; }
        public bool IsLastScreen { get; set; }
    }
}
