using System;
using Microsoft.UI.Xaml.Controls;

namespace CeliaPlus.Contracts.Services;

internal interface INavigationService
{
    event EventHandler? Navigated;

    Frame? Frame { get; set; }

    string? CurrentPageKey { get; }

    string GetInitialPageKey();

    bool NavigateTo(string? pageKey);
}
