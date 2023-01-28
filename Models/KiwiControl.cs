using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Media;
using Avalonia.ReactiveUI;
using Kiwi.ViewModels;

namespace Kiwi.Models;

public class KiwiControl<TViewModel> : ReactiveUserControl<TViewModel> where TViewModel : ViewModelBase, new()
{
    protected KiwiProvider Provider => App.KiwiProvider;
    public KiwiControl()
    {
        Padding = new Thickness(0, 32, 0, 0);
        ViewModel = new TViewModel();
    }
}