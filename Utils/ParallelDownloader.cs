using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reactive.Disposables;
using System.Threading;
using System.Threading.Tasks;
using CmlLib.Core.Downloader;
using Downloader;
using Kiwi.Utils.Events;

namespace Kiwi.Utils;

public class ParallelDownloader : IDownloader
{
    public int MaxThread { get; }
    public int Retries { get; }
    public bool IgnoreInvalidFiles { get; set; } = true;
    private int _totalFiles;
    private int _proceededFiles;
    private readonly CancellationTokenSource _token = new();

    private readonly object _progressEventLock = new();

    private readonly Downloader _downloader;

    private IProgress<FileProgressChangedEventArgs>? _fileProgress;
    private IProgress<DownloadFileChangedEventArgs>? _downloadProgress;

    private IProgress<DownloadProgressEventArgs>? _downloadProgressChanged;

    public ParallelDownloader() : this(3, 3)
    {
    }

    internal IDisposable HandleDownloadProgress(IProgress<DownloadProgressEventArgs> progress)
    {
        _downloadProgressChanged = progress;
        return Disposable.Create(() => { _downloadProgressChanged = null; Console.WriteLine("unbind"); });
    }

    public ParallelDownloader(int parallelism, int retries)
    {
        MaxThread = parallelism;
        Retries = retries;
        _downloader = new Downloader(Retries);
        _downloader.FileDownloadProgressChanged += FileDownloadProgressChanged;
    }

    public async Task DownloadFiles(DownloadFile[] files,
        IProgress<DownloadFileChangedEventArgs>? fileProgress,
        IProgress<ProgressChangedEventArgs>? downloadProgress)
    {
        if (files.Length == 0)
            return;

        if (_downloader.Status == DownloadStatus.Running)
            throw new InvalidOperationException("Already downloading");

        _downloadProgress = fileProgress;
        _fileProgress = downloadProgress;

        _totalFiles = files.Length;
        _proceededFiles = 0;
        ResetToken();
        fileProgress?.Report(
            new DownloadFileChangedEventArgs(files[0].Type, this, null, files.Length, 0));
        await ForEachAsyncSemaphore(files, MaxThread, DoDownload).ConfigureAwait(false);
    }

    private void ResetToken()
    {
        _token.TryReset();
        _token.Token.Register(ResetToken);
    }

    private async Task ForEachAsyncSemaphore<T>(IEnumerable<T> source, int degreeOfParallelism,
        Func<T, Task> body)
    {
        var tasks = new List<Task>();
        using var throttler = new SemaphoreSlim(degreeOfParallelism);
        foreach (var element in source)
        {
            await throttler.WaitAsync().ConfigureAwait(false);
            async Task Work(T item)
            {
                try
                {
                    await body(item).ConfigureAwait(false);
                }
                finally
                {
                    throttler.Release();
                }
            }
            tasks.Add(Work(element));
        }

        await Task.WhenAll(tasks).WaitAsync(_token.Token).ConfigureAwait(false);
    }

    internal void RequestCancellation()
    {
        try
        {
            _downloader.CancelDownload();
            _token.Cancel();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    private async Task DoDownload(DownloadFile file)
    {
        try
        {
            await _downloader.DownloadFileAsync(file).ConfigureAwait(false);

            if (file.AfterDownload != null)
            {
                foreach (var item in file.AfterDownload)
                {
                    await item.Invoke().ConfigureAwait(false);
                }
            }

            Interlocked.Increment(ref _proceededFiles);
            _downloadProgress?.Report(
                new DownloadFileChangedEventArgs(file.Type, this, file.Name, _totalFiles, _proceededFiles));
        }
        catch (Exception e)
        {
            // ignored
        }
    }

    private void FileDownloadProgressChanged(object? _, DownloadFileProgress e)
    {
        lock (_progressEventLock)
        {
            _fileProgress?.Report(new FileProgressChangedEventArgs(e.TotalBytes, e.ReceivedBytes, e.ProgressPercentage));
            _downloadProgressChanged?.Report(new DownloadProgressEventArgs
            {
                File = e.File,
                DownloadedSize = e.ReceivedBytes,
                FilesDownloaded = _proceededFiles,
                TotalFiles = _totalFiles,
                TotalSize = e.TotalBytes
            });
        }
    }
}