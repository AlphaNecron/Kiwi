using System.Linq;
using System.Reactive;
using Avalonia.Collections;
using CmlLib.Core.Version;
using CmlLib.Core.VersionLoader;
using CmlLib.Core.VersionMetadata;
using Kiwi.Views.Dialogs;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels.Pages;

public class PlayViewModel : ViewModelBase
{
    public AvaloniaList<MVersionMetadata> Versions { get; } = new();
    
    public ReactiveCommand<Unit, Unit> LaunchCommand { get; }
    
    [Reactive]
    public MVersionMetadata? SelectedVersion { get; set; }

    public PlayViewModel()
    {
        LaunchCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            if (SelectedVersion != null)
                await Provider.DialogManager.Show(new LaunchDialog().WithVersion(SelectedVersion.GetVersion()));
        }, this.WhenAnyValue(vm => vm.SelectedVersion, selector: ver => ver != null));
        LoadVersions();
    }

    private async void LoadVersions()
    {
        var versions = await Provider.Launcher.GetAllVersionsAsync();
        SelectedVersion = null;
        Versions.Clear();
        Versions.AddRange(versions.Where(version => version.IsLocalVersion));
        if (versions.Any())
            SelectedVersion = Versions.First();
    }
}