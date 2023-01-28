using ReactiveUI;

namespace Kiwi.ViewModels;

public class ViewModelBase : ReactiveObject
{
    protected KiwiProvider Provider => App.KiwiProvider;
}