using System;
using System.ComponentModel;
using System.IO;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Helpers;
using Microsoft.UI.Xaml;
using Windows.UI.ViewManagement;

namespace CeliaPlus;

internal sealed partial class MainWindow : Window, INotifyPropertyChanged
{
    private readonly UISettings _settings;
    private readonly INavigationService _navigationService;
    private readonly INavigationViewService _navigationViewService;
    private readonly IProgressService _progressService;
    private bool _isProgressRingActive;

    public MainWindow(
        INavigationService navigationService,
        INavigationViewService navigationViewService,
        IProgressService progressService
    )
    {
        _navigationService = navigationService;
        _navigationViewService = navigationViewService;
        _progressService = progressService;

        InitializeComponent();

        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico"));
        ExtendsContentIntoTitleBar = true;

        _settings = new UISettings();
        _settings.ColorValuesChanged += Settings_ColorValuesChanged;
        progressService.StateChanged += ProgressService_StateChanged;

        navigationService.Frame = NavFrame;
        navigationViewService.Initialize(NavView);

        ((FrameworkElement)Content).ActualThemeChanged += Window_ThemeChanged;
    }

    internal bool IsProgressRingActive
    {
        get => _isProgressRingActive;
        private set
        {
            if (_isProgressRingActive == value)
            {
                return;
            }

            _isProgressRingActive = value;
            OnPropertyChanged(nameof(IsProgressRingActive));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void ProgressService_StateChanged(object? sender, EventArgs e)
    {
        IsProgressRingActive = _progressService.IsActive;
    }

    private void Settings_ColorValuesChanged(UISettings sender, object args)
    {
        DispatcherQueue.TryEnqueue(() => TitleBarHelper.ApplySystemThemeToCaptionButtons(this));
    }

    private void Window_ThemeChanged(FrameworkElement sender, object args)
    {
        TitleBarHelper.UpdateTitleBar(this, sender.ActualTheme);
        _navigationViewService.Refresh();
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
