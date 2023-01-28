using System.Reactive;
using Avalonia.Platform.Storage;
using CmlLib.Core.Auth;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    [Reactive]
    public string? Username { get; internal set; }

    public static Interaction<MSession, Unit> Authenticated { get; } = new();

    public static Interaction<FolderPickerOpenOptions, string?> OpenFolder { get; } = new();
}