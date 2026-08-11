using System;
using System.Collections.ObjectModel;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Models;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.ApplicationModel;

namespace CeliaPlus.Pages;

internal sealed partial class SettingsPage : Page
{
    private string VersionDescription { get; }

    public SettingsPage(IModelSettingsService modelSettingsService)
    {
        Models = modelSettingsService.Models;
        VersionDescription = GetVersionDescription();
        InitializeComponent();
    }

    internal ObservableCollection<ModelDefinition> Models { get; }

    private void ModelDefinitionTemplateGrid_Tapped(object sender, TappedRoutedEventArgs e)
    {
        if (sender is Grid { DataContext: ModelDefinition modelDefinition })
        {
            modelDefinition.IsEnabled = !modelDefinition.IsEnabled;
        }
    }

    private static string GetVersionDescription()
    {
        var packageVersion = Package.Current.Id.Version;
        var version = new Version(
            packageVersion.Major,
            packageVersion.Minor,
            packageVersion.Build,
            packageVersion.Revision
        );
        return $"版本 {version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
    }
}
