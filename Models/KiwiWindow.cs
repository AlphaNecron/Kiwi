using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.ReactiveUI;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Windowing;
using Kiwi.ViewModels;
using ReactiveUI;

namespace Kiwi.Models;

public class KiwiWindow<TViewModel> : ReactiveWindow<TViewModel>, IViewFor<TViewModel> where TViewModel : ViewModelBase, new()
{
    public static readonly StyledProperty<TViewModel?> ViewModelProperty = AvaloniaProperty
        .Register<KiwiWindow<TViewModel>, TViewModel?>(nameof(ViewModel));
    
    protected KiwiProvider Provider => App.KiwiProvider;

    protected KiwiWindow()
    {
        this.GetObservable(DataContextProperty).Subscribe(OnDataContextChanged);
        this.GetObservable(ViewModelProperty).Subscribe(OnViewModelChanged);
        ViewModel = new TViewModel();
    }

    public TViewModel? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (TitleBar == null) return;
        TitleBar.ExtendsContentIntoTitleBar = true;
        TitleBar.TitleBarHitTestType = TitleBarHitTestType.Simple;
    }
    
    private void OnDataContextChanged(object? value)
    {
        if (value is TViewModel viewModel)
            ViewModel = viewModel;
        else
            ViewModel = null;
    }

    private void OnViewModelChanged(object? value)
    {
        if (value == null)
            ClearValue(DataContextProperty);
        else if (DataContext != value) DataContext = value;
    }
}