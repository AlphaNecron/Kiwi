using System;
using System.Diagnostics;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using CmlLib.Core.Downloader;
using CmlLib.Core.Version;
using Kiwi.Utils;
using Kiwi.Utils.Events;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels.Dialogs;

public class LaunchViewModel : ViewModelBase
{
    [Reactive] public MVersion? Version { get; internal set; }
    
    [Reactive] public DownloadProgressEventArgs? DownloadProgress { get; private set; }

    public ReactiveCommand<Unit, Unit> CancelCommand { get; }
    public ReactiveCommand<Unit, Unit> DownloadCommand { get; }

    internal void HandleDownloadProgressChanged(DownloadProgressEventArgs e)
    {
        DownloadProgress = e;
    }

    internal void Cancel()
    {
        if (Provider.Launcher.FileDownloader is not ParallelDownloader downloader) return;
        downloader.RequestCancellation();
    }

    public LaunchViewModel()
    {
        DownloadCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            try
            {
                if (Version != null)
                {
                    await Provider.Launcher.CheckAndDownloadAsync(Version);
                    var proc = await Provider.Launch(Version);
                    proc.Start();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
            }
        });
        CancelCommand = ReactiveCommand.CreateFromTask(Provider.DialogManager.Clean);
    }
}