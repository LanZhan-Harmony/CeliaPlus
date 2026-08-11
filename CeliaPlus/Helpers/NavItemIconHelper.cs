using Microsoft.UI.Xaml;

namespace CeliaPlus.Helpers;

internal class NavItemIconHelper
{
    internal static object GetSelectedIcon(DependencyObject obj)
    {
        return obj.GetValue(SelectedIconProperty);
    }

    internal static void SetSelectedIcon(DependencyObject obj, object value)
    {
        obj.SetValue(SelectedIconProperty, value);
    }

    internal static readonly DependencyProperty SelectedIconProperty =
        DependencyProperty.RegisterAttached(
            "SelectedIcon",
            typeof(object),
            typeof(NavItemIconHelper),
            new PropertyMetadata(null)
        );

    /// <summary>
    /// Gets the value of <see cref="ShowNotificationDotProperty" /> for a <see cref="DependencyObject" />
    /// </summary>
    /// <returns>Returns a boolean indicating whether the notification dot should be shown.</returns>
    internal static bool GetShowNotificationDot(DependencyObject obj)
    {
        return (bool)obj.GetValue(ShowNotificationDotProperty);
    }

    /// <summary>
    /// Sets <see cref="ShowNotificationDotProperty" /> on a <see cref="DependencyObject" />
    /// </summary>
    internal static void SetShowNotificationDot(DependencyObject obj, bool value)
    {
        obj.SetValue(ShowNotificationDotProperty, value);
    }

    /// <summary>
    /// An attached property that sets whether or not a notification dot should be shown on an associated <see cref="Microsoft.UI.Xaml.Controls.NavigationViewItem" />
    /// </summary>
    internal static readonly DependencyProperty ShowNotificationDotProperty =
        DependencyProperty.RegisterAttached(
            "ShowNotificationDot",
            typeof(bool),
            typeof(NavItemIconHelper),
            new PropertyMetadata(false)
        );

    /// <summary>
    /// Gets the value of <see cref="UnselectedIconProperty"/> for a <see cref="DependencyObject"/>
    /// </summary>
    /// <returns>Returns the unselected icon as an object.</returns>
    internal static object GetUnselectedIcon(DependencyObject obj)
    {
        return obj.GetValue(UnselectedIconProperty);
    }

    /// <summary>
    /// Sets the value of <see cref="UnselectedIconProperty"/> for a <see cref="DependencyObject"/>
    /// </summary>
    internal static void SetUnselectedIcon(DependencyObject obj, object value)
    {
        obj.SetValue(UnselectedIconProperty, value);
    }

    /// <summary>
    /// An attached property that sets the unselected icon on an associated <see cref="Microsoft.UI.Xaml.Controls.NavigationViewItem" />
    /// </summary>
    internal static readonly DependencyProperty UnselectedIconProperty =
        DependencyProperty.RegisterAttached(
            "UnselectedIcon",
            typeof(object),
            typeof(NavItemIconHelper),
            new PropertyMetadata(null)
        );

    internal static Visibility GetStaticIconVisibility(DependencyObject obj)
    {
        return (Visibility)obj.GetValue(StaticIconVisibilityProperty);
    }

    internal static void SetStaticIconVisibility(DependencyObject obj, Visibility value)
    {
        obj.SetValue(StaticIconVisibilityProperty, value);
    }

    /// <summary>
    /// An attached property that sets the visibility of the static icon in the associated <see cref="Microsoft.UI.Xaml.Controls.NavigationViewItem"/>.
    /// </summary>
    internal static readonly DependencyProperty StaticIconVisibilityProperty =
        DependencyProperty.RegisterAttached(
            "StaticIconVisibility",
            typeof(Visibility),
            typeof(NavItemIconHelper),
            new PropertyMetadata(Visibility.Collapsed)
        );
}
