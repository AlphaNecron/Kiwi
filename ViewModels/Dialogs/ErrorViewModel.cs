using System.Reactive;
using Kiwi.Components;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels.Dialogs;

public class ErrorViewModel : ViewModelBase
{
    public ErrorViewModel()
    {
        Error = "Unknown error";
        CloseCommand = ReactiveCommand.CreateFromTask<KiwiContentDialog>(async dl =>
        {
            await dl.Close();
            if (dl.Manager != null)
                await dl.Manager.ShowCurrent();
        });
    }

    public ReactiveCommand<KiwiContentDialog, Unit> CloseCommand { get; }

    [Reactive]
    public string Error { get; set; }
}