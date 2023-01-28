using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reactive;
using Avalonia.Collections;
using CmlLib.Core;
using Kiwi.Models;
using Kiwi.Utils;
using ReactiveUI;

namespace Kiwi.ViewModels.Pages;

public class ModsViewModel : ViewModelBase
{
    public ModsViewModel()
    {
        RefreshMods = ReactiveCommand.CreateFromTask(async () =>
        {
            var mods = await LocalMods.GetModsInDirectory(Path.Combine(Provider.PreferencesManager.Preferences.MinecraftDirectory, "mods"));
            if (mods.Any())
            {
                Mods.Clear();
                Mods.AddRange(mods);
            }
        });
    }

    public ReactiveCommand<Unit, Unit> RefreshMods { get; }

    public AvaloniaList<ModInfo> Mods { get; } = new();
}