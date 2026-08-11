using System.Collections.Generic;
using Microsoft.UI.Xaml.Controls;

namespace CeliaPlus.Contracts.Services;

internal interface INavigationViewService
{
    IList<object> MenuItems { get; }

    void Initialize(NavigationView navigationView);

    void UnregisterEvents();

    NavigationViewItem? GetSelectedItem(string pageKey);

    void Refresh();
}
