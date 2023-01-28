using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CmlLib.Core.Downloader;
using Downloader;
using Kiwi.Utils.Events;
using RestSharp;
using DownloadProgressChangedEventArgs = Downloader.DownloadProgressChangedEventArgs;

namespace Kiwi.Utils;

public class Downloader : IDisposable
{
    private readonly object _locker = new();
    private DownloadFile? _currentFile;
    private readonly DownloadService _downloader;
    internal event EventHandler? CancellationRequested;
    internal DownloadStatus Status => _downloader.Status;

    public Downloader(int retries)
    {
        _downloader = new DownloadService(new DownloadConfiguration
        {
            ClearPackageOnCompletionWithFailure = true,
            ChunkCount = 6,
            ParallelCount = 3,
            ParallelDownload = true,
            MaxTryAgainOnFailover = retries
        });
        _downloader.DownloadProgressChanged += (_, e) =>
        {
            lock (_locker)
                if (_currentFile != null)
                    FileDownloadProgressChanged?.Invoke(this,
                        new DownloadFileProgress(_currentFile, e.TotalBytesToReceive, e.ProgressedByteSize,
                            e.ReceivedBytesSize, (int)e.ProgressPercentage));
        };
    }

    internal event EventHandler<DownloadFileProgress>? FileDownloadProgressChanged;

    internal void CancelDownload()
    {
        _downloader.CancelAsync();
        CancellationRequested?.Invoke(null, EventArgs.Empty);
    }

    internal async Task DownloadFileAsync(DownloadFile file)
    {
        var directoryName = Path.GetDirectoryName(file.Path);
        if (!string.IsNullOrEmpty(directoryName))
            Directory.CreateDirectory(directoryName);
        lock (_locker) _currentFile = file;
        await _downloader.DownloadFileTaskAsync(file.Url, file.Path);
    }

    public void Dispose()
    {
        _downloader.Dispose();
    }
}