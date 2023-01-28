using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using FluentAvalonia.UI.Controls;
using Kiwi.Components;
using Kiwi.Views.Dialogs;

namespace Kiwi.Utils;

public class DialogManager
{
    private KiwiContentDialog? _currentDialog;
    private OverlayLayer? _layer;

    public DialogManager(TopLevel root)
    {
        root.Initialized += async delegate
        {
            await Task.Yield();
            _layer = root.FindDescendantOfType<VisualLayerManager>()?.OverlayLayer;
            _layer?.Children.Add(new DialogHost());
            Ready?.Invoke(null, EventArgs.Empty);
        };
    }

    public event EventHandler? Ready;

    internal bool SetDialog(Control? host, bool clean = true)
    {
        if (_layer == null) return false;
        if (clean)
            _layer.Children.Clear();
        if (host != null)
            _layer.Children.Add(host);
        return true;
    }

    internal async Task ShowCurrent()
    {
        if (_currentDialog != null)
            await _currentDialog.Show(this);
    }

    internal async Task CloseCurrent()
    {
        if (_currentDialog != null)
            await _currentDialog.Close();
    }

    internal async Task Clean()
    {
        if (_currentDialog != null)
            await _currentDialog.Close();
        _layer?.Children.Clear();
        _currentDialog = null;
    }

    internal async Task ShowError(string err)
    {
        _currentDialog?.Hide();
        await new ErrorDialog().WithError(err).Show(this);
    }

    public async Task<bool> Show(KiwiContentDialog dialog)
    {
        Console.WriteLine(_currentDialog?.Title);
        _currentDialog?.Close();
        _currentDialog = dialog;
        return await dialog.Show(this);
    }
}