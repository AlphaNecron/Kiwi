using System;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CmlLib.Core.Downloader;
using CmlLib.Core.Version;
using Kiwi.Models;
using Kiwi.Utils;
using Kiwi.Utils.Events;
using Kiwi.ViewModels.Dialogs;
using ReactiveUI;

namespace Kiwi.Views.Dialogs;

public partial class LaunchDialog : KiwiDialog<LaunchViewModel>
{
    private IDisposable Download()
    {
        ViewModel?.DownloadCommand.Execute();
        return Disposable.Create(() =>
        {
            if (ViewModel == null)
                return;
            ViewModel.Cancel();
        });
    }
    
    public LaunchDialog()
    {
        OverrideExistingDialogs = true;
        this.WhenActivated(d =>
        {
            if (Provider.Launcher.FileDownloader is not ParallelDownloader downloader) return;
            d(Download());
            d(downloader.HandleDownloadProgress(
                new Progress<DownloadProgressEventArgs>(ViewModel!.HandleDownloadProgressChanged)));
        });
    }

    public LaunchDialog WithVersion(MVersion version)
    {
        ViewModel!.Version = version;
        return this;
    }
}