using System;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Models;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;

namespace CeliaPlus.Pages;

internal sealed partial class ModelPage : Page
{
    private readonly IProgressService _progressService;

    internal ModelDefinition Model { get; }

    internal ModelPage(ModelDefinition model, IProgressService progressService)
    {
        Model = model;
        _progressService = progressService;
        InitializeComponent();
        WebView2.Source = new Uri(model.Source);
    }

    private void WebView2_NavigationStarting(
        WebView2 sender,
        CoreWebView2NavigationStartingEventArgs args
    )
    {
        _progressService.Start();
    }

    private void WebView2_NavigationCompleted(
        WebView2 sender,
        CoreWebView2NavigationCompletedEventArgs args
    )
    {
        _progressService.Stop();
    }
}
