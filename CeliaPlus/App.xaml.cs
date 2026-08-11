using System;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Pages;
using CeliaPlus.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;

namespace CeliaPlus;

public partial class App : Application
{
    private Window? window;

    internal IServiceProvider Services { get; private set; } = null!;

    internal App()
    {
        InitializeComponent();
        ConfigureServices();
    }

    internal void ConfigureServices()
    {
        Services = new ServiceCollection()
            .AddSingleton<IModelSettingsService, ModelSettingsService>()
            .AddSingleton<IProgressService, ProgressService>()
            .AddSingleton<INavigationService, NavigationService>()
            .AddSingleton<INavigationViewService, NavigationViewService>()
            .AddSingleton<MainWindow>()
            .AddTransient<SettingsPage>()
            .BuildServiceProvider();
    }

    internal static T GetService<T>()
        where T : class
    {
        return ((App)Current).Services.GetRequiredService<T>();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        window = GetService<MainWindow>();
        window.Activate();
    }
}
