using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using FluentAvalonia.UI.Controls;
using Kiwi.Utils;
using ReactiveUI;

namespace Kiwi.Components;

[PseudoClasses(":open")]
public partial class KiwiContentDialog : TemplatedControl
{
    private readonly DialogHost _host;
    private TaskCompletionSource<bool>? _taskCompletionSource;

    public KiwiContentDialog()
    {
        _host = new DialogHost();
        PseudoClasses.Set(":open", true);
        DefaultCloseButtonCommand = ReactiveCommand.CreateFromTask(Close);
    }

    protected bool OverrideExistingDialogs { get; set; }
    protected internal DialogManager? Manager { get; private set; }

    public async Task Close()
    {
        Hide();
        await Cleanup();
            _taskCompletionSource?.TrySetResult(true);
    }

    public void Hide()
    {
        IsHitTestVisible = false;
        PseudoClasses.Set(":open", false);
        Focus();
        IsHitTestVisible = true;
    }

    private async Task Cleanup()
    {
        await Task.Delay(300);
        Manager?.SetDialog(null);
    }

    public async Task<bool> Show(DialogManager manager)
    {
        Manager ??= manager;
        _taskCompletionSource = new TaskCompletionSource<bool>();
        ShowCore();
        _host.Content = this;
        var success = Manager.SetDialog(_host, OverrideExistingDialogs);
        return success && await _taskCompletionSource.Task;
    }

    private void ShowCore()
    {
        IsVisible = true;
        PseudoClasses.Set(":open", true);
    }
}