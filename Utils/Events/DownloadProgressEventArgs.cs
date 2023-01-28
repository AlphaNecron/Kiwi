using System.Runtime.Intrinsics.Arm;
using CmlLib.Core.Downloader;

namespace Kiwi.Utils.Events;

public class DownloadProgressEventArgs {
    public long FilesDownloaded { get; internal set; }
    public long TotalFiles { get; internal set; }
    public DownloadFile? File { get; internal set; }
    public long DownloadedSize { get; internal init; }
    public long TotalSize { get; internal init; }
    public double PercentDownloaded => (double)FilesDownloaded / TotalFiles * 100.0;
    public double CurrentFilePercent => (double)DownloadedSize / TotalSize * 100.0;
}