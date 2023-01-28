using System;
using Avalonia;
using Kiwi.Components;
using Kiwi.ViewModels;
using ReactiveUI;

namespace Kiwi.Models;

public class KiwiDialog<TViewModel> : KiwiContentDialog, IViewFor<TViewModel>
    where TViewModel : ViewModelBase, new()
{
    public static readonly StyledProperty<TViewModel?> ViewModelProperty = AvaloniaProperty
        .Register<KiwiDialog<TViewModel>, TViewModel?>(nameof(ViewModel));
    
    protected KiwiProvider Provider => App.KiwiProvider;

    public KiwiDialog()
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