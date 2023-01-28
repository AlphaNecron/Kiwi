using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using DynamicData.Binding;
using Kiwi.Utils;
using Microsoft.Identity.Client;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels.Dialogs;

public class DeviceCodeViewModel : ViewModelBase
{
    public DeviceCodeViewModel()
    {
        TimeRemaining = "0s";
        TimeRemainingPercent = 100;
        OpenInBrowser = ReactiveCommand.CreateFromTask(async () =>
        {
            if (Code == null) return;
            await Task.Run(() => KiwiUtils.OpenUrl(Code.VerificationUrl));
            var clip = AvaloniaLocator.Current.GetService<IClipboard>();
            if (clip != null)
                await clip.SetTextAsync(Code.UserCode);
        });
        this.WhenPropertyChanged(vm => vm.Code).Subscribe(c =>
        {
            if (c.Value == null) return;
            var startTime = DateTime.Now;
            var total = c.Value.ExpiresOn - startTime;
            Observable
                .Interval(TimeSpan.FromSeconds(1))
                .Select(_ => total.Subtract(DateTime.Now.Subtract(startTime)))
                .TakeWhile(x => x > TimeSpan.Zero)
                .Subscribe(
                    x =>
                    {
                        TimeRemainingPercent = 100 - x.TotalSeconds / total.TotalSeconds;
                        TimeRemaining = $"{x.Minutes}m {x.Seconds}s";
                    },
                    () =>
                    {
                        TimeRemainingPercent = 0;
                        TimeRemaining = "0s";
                    });
        });
    }

    public ReactiveCommand<Unit, Unit> OpenInBrowser { get; }

    [Reactive]
    public DeviceCodeResult? Code { get; internal set; }

    [Reactive]
    public double TimeRemainingPercent { get; private set; }

    [Reactive]
    public string TimeRemaining { get; private set; }
}