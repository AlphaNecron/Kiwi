using System.Diagnostics;
using Avalonia;
using Avalonia.Platform;

namespace Kiwi.Utils;

public static class KiwiUtils
{
    private static readonly OperatingSystemType OperatingSystem =
        AvaloniaLocator.Current.GetService<IRuntimePlatform>()?.GetRuntimeInfo().OperatingSystem ??
        OperatingSystemType.Unknown;

    internal static void OpenUrl(string url)
    {
        try
        {
            Process.Start(url);
        }
        catch
        {
            switch (OperatingSystem)
            {
                case OperatingSystemType.WinNT:
                    url = url.Replace("&", "^&");
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                    return;
                case OperatingSystemType.Linux:
                    Process.Start("xdg-open", url);
                    return;
                case OperatingSystemType.OSX:
                    Process.Start("open", $"-u {url}");
                    return;
                default:
                    return;
            }
        }
    }
}