using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Collections;
using CmlLib.Utils;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels.Pages;

public class NewsViewModel : ViewModelBase
{
    private Changelogs _changelogs;
    private AvaloniaList<string> Versions { get; } = new();

    private string? _selectedVersion;

    public string? SelectedVersion
    {
        get => _selectedVersion;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedVersion, value);
            this.RaisePropertyChanged(nameof(Html));
        }
    }

    private Dictionary<string, string> _html = new();
    public Task<string> Html => GetHtml();

    private async Task<string> GetHtml()
    {
        if (SelectedVersion == null) return "";
        if (_html.ContainsKey(SelectedVersion)) return _html[SelectedVersion];
        var html = await _changelogs.GetChangelogHtml(SelectedVersion);
        if (html == null) return "";
        _html.Add(SelectedVersion, html);
        Console.WriteLine(html);
        return _html[SelectedVersion];
    }

    public NewsViewModel()
    {
        GetChangelogs();
    }

    private async void GetChangelogs()
    {
        _changelogs = await Changelogs.GetChangelogs();
        Versions.Clear();
        Versions.AddRange(_changelogs.GetAvailableVersions());
        if (Versions.Any())
            SelectedVersion = Versions.First();
    }
}