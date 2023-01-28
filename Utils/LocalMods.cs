using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using ICSharpCode.SharpZipLib.Zip;
using Kiwi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kiwi.Utils;

public static class LocalMods
{
    private static readonly char[] JsonPrefixes = { '{', '}', '"', '[', ']' };

    public static async Task<ModInfo[]> GetModsInDirectory(string directory)
    {
        try
        {
            var list = new List<ModInfo>();
            var files = Directory.GetFiles(directory, "*.jar");
            foreach (var file in files)
                try
                {
                    var info = await ParseInfo(file);
                    if (info == null) continue;
                    list.Add(info);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }

            return list.ToArray();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return Array.Empty<ModInfo>();
        }
    }

    private static ModInfo? FindModInfo(JToken token)
    {
        var tk = token.SelectToken("$..modid");
        var root = tk?.Parent?.Parent;
        return root?.ToObject<ModInfo>();
    }

    private static async Task<ModInfo?> ParseInfo(string path)
    {
        try
        {
            var content = "";
            using var file = new ZipFile(path);
            var entry = file.GetEntry("mcmod.info");
            if (entry == null) return null;
            using var stream = new StreamReader(file.GetInputStream(entry));
            ModInfo? data;
            while (!stream.EndOfStream)
            {
                var line = await stream.ReadLineAsync();
                if (line == null || string.IsNullOrWhiteSpace(line)) continue;
                var pref = line.TrimStart().First();
                if (JsonPrefixes.Contains(pref))
                    content += Environment.NewLine + line;
                else
                    content += " " + line;
            }
            data = FindModInfo(JObject.Parse(content));
            if (data == null) return null;
            if (string.IsNullOrWhiteSpace(data?.LogoFile)) return data;
            var logoEntry = file.GetEntry(data.LogoFile);
            if (logoEntry == null) return data;
            var p = $"{Path.GetTempPath()}\\kiwi0\\{Path.GetRandomFileName()}";
            var fs = File.Create(path);
            await using var ins = file.GetInputStream(logoEntry);
            await ins.CopyToAsync(fs);
            data.Logo = new Bitmap(p);
        }
        catch
        {
            return null;
        }
        return null;
    }
}