using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CeliaPlus.Pages;

public sealed partial class NavigationHostPage : Page
{
    public NavigationHostPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        PagePresenter.Content = e.Parameter as Page;
    }
}
