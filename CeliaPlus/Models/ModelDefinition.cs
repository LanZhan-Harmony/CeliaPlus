using System.ComponentModel;
using Microsoft.UI.Xaml;

namespace CeliaPlus.Models;

internal sealed partial class ModelDefinition(
    string key,
    string displayName,
    string source,
    string iconPath,
    bool isAvailableInMainland,
    string? darkIconPath = null
) : INotifyPropertyChanged
{
    private bool isEnabled = isAvailableInMainland;

    internal string Key { get; } = key;

    internal string DisplayName { get; } = displayName;

    internal string Source { get; } = source;

    internal string IconPath { get; } = iconPath;

    internal string? DarkIconPath { get; } = darkIconPath;

    internal bool IsAvailableInMainland { get; } = isAvailableInMainland;

    internal bool IsEnabled
    {
        get => isEnabled;
        set
        {
            if (isEnabled == value)
            {
                return;
            }

            isEnabled = value;
            OnPropertyChanged(nameof(IsEnabled));
        }
    }

    internal string GetIconPath(ElementTheme actualTheme)
    {
        return actualTheme == ElementTheme.Dark && DarkIconPath is not null
            ? DarkIconPath
            : IconPath;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
