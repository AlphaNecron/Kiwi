using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Kiwi.Models;
using Newtonsoft.Json;

namespace Kiwi.Utils;

public class PreferencesManager
{
    private static string _path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create), "Kiwi", "kiwi.preferences.json");
    internal Preferences Preferences { get; private set; } = Preferences.Default;
    public PreferencesManager()
    {
        Load();
    }

    public void Set(Preferences prefs)
    {
        if (Preferences.CompareTo(prefs) == 0)
            return;
        Preferences = prefs;
        Save();
    }

    public async void Load()
    {
        try
        {
            var content = await File.ReadAllTextAsync(_path);
            var prefs = JsonConvert.DeserializeObject<Preferences>(content);
            if (prefs != null)
                Preferences = prefs;
        }
        catch
        {
            Preferences = Preferences.Default;
        }
    }

    public async void Save() => await File.WriteAllTextAsync(_path, JsonConvert.SerializeObject(Preferences, Formatting.Indented));
}