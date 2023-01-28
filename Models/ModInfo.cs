using Avalonia.Media.Imaging;
using Newtonsoft.Json;

namespace Kiwi.Models;

public class ModInfo
{
    [JsonProperty("modid")] public string? ModId { get; private set; }

    [JsonProperty("name")] public string? Name { get; private set; }

    [JsonProperty("description")] public string? Description { get; private set; }

    [JsonProperty("version")] public string? Version { get; private set; }

    [JsonProperty("mcversion")] public string? MinecraftVersion { get; private set; }

    [JsonProperty("logoFile")] public string? LogoFile { get; private set; }

    [JsonIgnore] public Bitmap? Logo { get; internal set; }
}