using System;
using System.Diagnostics;
using System.IO;
using System.Reactive;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Platform.Storage.FileIO;
using Kiwi.Models;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels.Pages;

public class SettingsViewModel : ViewModelBase
{
    [Reactive]
    public string MinecraftDirectory { get; set; }
    
    [Reactive]
    public int MemoryLimit { get; set; }
    
    [Reactive]
    public short ConcurrentConnectionLimit { get; set; }
    
    public ReactiveCommand<Unit, Unit> BrowsePath { get; }

    private IStorageFolder _path =
        new BclStorageFolder(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));

    public SettingsViewModel()
    {
        BrowsePath = ReactiveCommand.CreateFromTask(async () =>
        {
            var path = await MainWindowViewModel.OpenFolder.Handle(new FolderPickerOpenOptions
            {
                AllowMultiple = false,
                SuggestedStartLocation = _path,
                Title = "Browse a path for Minecraft"
            });
            if (path != null)
                MinecraftDirectory = path;
        });
        var prefs = Provider.PreferencesManager.Preferences;
        MinecraftDirectory = prefs.MinecraftDirectory;
        MemoryLimit = prefs.MemoryLimit;
        ConcurrentConnectionLimit = prefs.ConcurrentConnectionLimit;
    }
}