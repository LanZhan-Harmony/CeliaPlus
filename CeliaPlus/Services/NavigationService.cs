using System;
using System.Collections.Generic;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Models;
using CeliaPlus.Pages;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.Windows.Storage;

namespace CeliaPlus.Services;

internal sealed class NavigationService : INavigationService
{
    internal const string SettingsPageKey = "Settings";
    private const string CurrentPageSettingKey = "CurrentPage";

    private readonly IModelSettingsService _modelSettingsService;
    private readonly IProgressService _progressService;
    private readonly SettingsPage _settingsPage;
    private readonly Dictionary<string, Page> _pages = [];
    private Page? _currentPage;

    public event EventHandler? Navigated;

    public Frame? Frame { get; set; }

    public string? CurrentPageKey { get; set; }

    public NavigationService(
        IModelSettingsService modelSettingsService,
        IProgressService progressService,
        SettingsPage settingsPage
    )
    {
        _modelSettingsService = modelSettingsService;
        _progressService = progressService;
        _settingsPage = settingsPage;
        LoadCurrentPage();
    }

    public string GetInitialPageKey()
    {
        if (CurrentPageKey == SettingsPageKey)
        {
            return SettingsPageKey;
        }

        if (FindModel(CurrentPageKey) is { IsEnabled: true } currentModel)
        {
            return currentModel.Key;
        }

        foreach (var model in _modelSettingsService.Models)
        {
            if (model.IsEnabled)
            {
                return model.Key;
            }
        }

        return SettingsPageKey;
    }

    public bool NavigateTo(string? pageKey)
    {
        var navigationFrame = Frame;
        if (navigationFrame is null)
        {
            return false;
        }

        var targetKey = ResolvePageKey(pageKey);
        if (!_pages.TryGetValue(targetKey, out var page))
        {
            page = CreatePage(targetKey);
            _pages.Add(targetKey, page);
        }

        if (CurrentPageKey == targetKey && _currentPage == page)
        {
            Navigated?.Invoke(this, EventArgs.Empty);
            return true;
        }

        if (
            !navigationFrame.Navigate(
                typeof(NavigationHostPage),
                page,
                new EntranceNavigationTransitionInfo()
            )
        )
        {
            return false;
        }

        navigationFrame.BackStack.Clear();
        _currentPage = page;

        if (CurrentPageKey != targetKey)
        {
            CurrentPageKey = targetKey;
            SaveCurrentPage();
        }

        Navigated?.Invoke(this, EventArgs.Empty);
        return true;
    }

    private string ResolvePageKey(string? pageKey)
    {
        if (pageKey is null)
        {
            return GetInitialPageKey();
        }

        if (pageKey == SettingsPageKey)
        {
            return SettingsPageKey;
        }

        return FindModel(pageKey) is { IsEnabled: true } model ? model.Key : SettingsPageKey;
    }

    private Page CreatePage(string pageKey)
    {
        if (pageKey == SettingsPageKey)
        {
            return _settingsPage;
        }

        var model = FindModel(pageKey);
        return model is null
            ? throw new InvalidOperationException($"Model page not found: {pageKey}.")
            : (Page)new ModelPage(model, _progressService);
    }

    private ModelDefinition? FindModel(string? key)
    {
        if (key is null)
        {
            return null;
        }

        foreach (var model in _modelSettingsService.Models)
        {
            if (model.Key == key)
            {
                return model;
            }
        }

        return null;
    }

    private void LoadCurrentPage()
    {
        var localSettings = ApplicationData.GetDefault().LocalSettings;
        if (
            localSettings.Values.TryGetValue(CurrentPageSettingKey, out var value)
            && value is string pageKey
        )
        {
            CurrentPageKey = pageKey;
        }
    }

    private void SaveCurrentPage()
    {
        if (CurrentPageKey is not null)
        {
            ApplicationData.GetDefault().LocalSettings.Values[CurrentPageSettingKey] =
                CurrentPageKey;
        }
    }
}
