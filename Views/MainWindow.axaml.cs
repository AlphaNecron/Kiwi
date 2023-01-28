using System;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CmlLib.Core.Auth;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;
using Kiwi.Models;
using Kiwi.Utils;
using Kiwi.ViewModels;
using Kiwi.Views.Dialogs;
using Kiwi.Views.Pages;
using ReactiveUI;

namespace Kiwi.Views;

public partial class MainWindow : KiwiWindow<MainWindowViewModel>
{
    private readonly NavigationTransitionInfo _transition = new SlideNavigationTransitionInfo();
    public MainWindow()
    {
        Provider.DialogManager = new DialogManager(this);
        this.WhenActivated(d =>
        {
            d(MainWindowViewModel.OpenFolder.RegisterHandler(OpenFolder));
            d(MainWindowViewModel.Authenticated.RegisterHandler(HandleAuthentication));
        });
        Provider.DialogManager.Ready += async delegate
        {
            await Provider.DialogManager.Show(new LoginDialog());
        };
    }

    private void HandleAuthentication(InteractionContext<MSession, Unit> ctx)
    {
        ViewModel!.Username = ctx.Input.Username;
        ctx.SetOutput(Unit.Default);
    }

    private async Task OpenFolder(InteractionContext<FolderPickerOpenOptions, string?> ctx)
    {
        if (!StorageProvider.CanPickFolder) ctx.SetOutput(null);
        else
        {
            var folder = await StorageProvider.OpenFolderPickerAsync(ctx.Input);
            if (folder.Any() && folder.First().TryGetUri(out var uri))
                ctx.SetOutput(uri.AbsolutePath);
            else ctx.SetOutput(null);
        }
    }
    
    private void OnNavItemInvoked(object? _, NavigationViewItemInvokedEventArgs e)
    {
        if ((e.InvokedItemContainer as NavigationViewItem)?.Tag is not Type type)
        {
            if (e.IsSettingsInvoked)
                type = typeof(PageSettings);
            else
                return;
        }

        if (type != RootFrame.CurrentSourcePageType)
            RootFrame.Navigate(type, null, _transition);
    }
}