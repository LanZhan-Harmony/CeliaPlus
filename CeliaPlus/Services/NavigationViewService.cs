using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;

namespace CeliaPlus.Services;

internal sealed class NavigationViewService(
    INavigationService navigationService,
    IModelSettingsService modelSettingsService
) : INavigationViewService
{
    private NavigationView? _navigationView;

    public IList<object> MenuItems => _navigationView?.MenuItems ?? [];

    public void Initialize(NavigationView navigationView)
    {
        UnregisterEvents();
        _navigationView = navigationView;
        _navigationView.ItemInvoked += OnItemInvoked;
        navigationService.Navigated += OnNavigated;
        modelSettingsService.Models.CollectionChanged += Models_CollectionChanged;
        SubscribeToModelChanges();

        navigationService.NavigateTo(navigationService.GetInitialPageKey());
        RebuildNavigationMenu();
    }

    public void UnregisterEvents()
    {
        _navigationView?.ItemInvoked -= OnItemInvoked;
        _navigationView = null;

        navigationService.Navigated -= OnNavigated;
        modelSettingsService.Models.CollectionChanged -= Models_CollectionChanged;
        UnsubscribeFromModelChanges();
    }

    public NavigationViewItem? GetSelectedItem(string? pageKey)
    {
        if (pageKey is null || _navigationView is null)
        {
            return null;
        }

        foreach (var item in _navigationView.MenuItems)
        {
            if (IsItemForPage(item, pageKey))
            {
                return item as NavigationViewItem;
            }
        }

        foreach (var item in _navigationView.FooterMenuItems)
        {
            if (IsItemForPage(item, pageKey))
            {
                return item as NavigationViewItem;
            }
        }

        return null;
    }

    public void Refresh()
    {
        RebuildNavigationMenu();
    }

    private void OnItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.InvokedItemContainer is NavigationViewItem item)
        {
            navigationService.NavigateTo(item.Tag as string);
        }
    }

    private void OnNavigated(object? sender, EventArgs args)
    {
        if (_navigationView is not null)
        {
            _navigationView.SelectedItem = GetSelectedItem(navigationService.CurrentPageKey);
        }
    }

    private void RebuildNavigationMenu()
    {
        if (_navigationView is null)
        {
            return;
        }

        _navigationView.MenuItems.Clear();
        foreach (var model in modelSettingsService.Models)
        {
            if (model.IsEnabled)
            {
                _navigationView.MenuItems.Add(CreateNavigationItem(model));
            }
        }

        _navigationView.SelectedItem = GetSelectedItem(navigationService.CurrentPageKey);

        if (
            navigationService.CurrentPageKey != NavigationService.SettingsPageKey
            && FindModel(navigationService.CurrentPageKey) is not { IsEnabled: true }
        )
        {
            navigationService.NavigateTo(NavigationService.SettingsPageKey);
        }
    }

    private NavigationViewItem CreateNavigationItem(ModelDefinition model)
    {
        var icon = new ImageIcon
        {
            Height = 25,
            Margin = new Thickness(-5),
            Source = new BitmapImage(
                new Uri($"ms-appx:///{model.GetIconPath(_navigationView!.ActualTheme)}")
            ),
        };

        return new NavigationViewItem
        {
            Content = model.DisplayName,
            Tag = model.Key,
            Icon = icon,
        };
    }

    private static bool IsItemForPage(object item, string pageKey)
    {
        return item is NavigationViewItem navigationItem && navigationItem.Tag as string == pageKey;
    }

    private ModelDefinition? FindModel(string? key)
    {
        if (key is null)
        {
            return null;
        }

        foreach (var model in modelSettingsService.Models)
        {
            if (model.Key == key)
            {
                return model;
            }
        }

        return null;
    }

    private void Models_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UnsubscribeFromModelChanges();
        SubscribeToModelChanges();
        RebuildNavigationMenu();
    }

    private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ModelDefinition.IsEnabled))
        {
            RebuildNavigationMenu();
        }
    }

    private void SubscribeToModelChanges()
    {
        foreach (var model in modelSettingsService.Models)
        {
            model.PropertyChanged += Model_PropertyChanged;
        }
    }

    private void UnsubscribeFromModelChanges()
    {
        foreach (var model in modelSettingsService.Models)
        {
            model.PropertyChanged -= Model_PropertyChanged;
        }
    }
}
