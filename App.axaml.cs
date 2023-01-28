using System;
using System.Diagnostics;
using System.Reactive;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using Kiwi.ViewModels;
using Kiwi.Views;
using ReactiveUI;

namespace Kiwi;

public class App : Application
{
    internal static readonly KiwiProvider KiwiProvider = new("1014894967098970224");

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }
    
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
            desktop.Exit += delegate { KiwiProvider.RpcClient.Deinitialize(); };
        }
        base.OnFrameworkInitializationCompleted();
    }
}