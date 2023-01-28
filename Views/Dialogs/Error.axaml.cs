using Avalonia.Markup.Xaml;
using Kiwi.Models;
using Kiwi.ViewModels.Dialogs;

namespace Kiwi.Views.Dialogs;

public partial class ErrorDialog : KiwiDialog<ErrorViewModel>
{
    public ErrorDialog WithError(string err)
    {
        ViewModel!.Error = err;
        return this;
    }
}