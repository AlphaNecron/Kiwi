using System;
using System.IO;
using CmlLib.Core;
using Newtonsoft.Json;

namespace Kiwi.Models;

public class Preferences : IComparable<Preferences>
{
    [JsonProperty("memoryLimit", Required = Required.Always)]
    public int MemoryLimit { get; private set; }
    
    [JsonProperty("connectionLimit", Required = Required.Always)]
    public short ConcurrentConnectionLimit { get; private set; }

    [JsonProperty("minecraftDirectory", Required = Required.Always)]
    public string MinecraftDirectory { get; private set; } = "";

    public static Preferences Default { get; } = new()
    {
        MemoryLimit = 2048,
        ConcurrentConnectionLimit = 256,
        MinecraftDirectory = MinecraftPath.GetOSDefaultPath()
    };

    public int CompareTo(Preferences? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (ReferenceEquals(null, other)) return 1;
        var memoryLimitComparison = MemoryLimit.CompareTo(other.MemoryLimit);
        if (memoryLimitComparison != 0) return memoryLimitComparison;
        var concurrentConnectionLimitComparison = ConcurrentConnectionLimit.CompareTo(other.ConcurrentConnectionLimit);
        return concurrentConnectionLimitComparison != 0 ? concurrentConnectionLimitComparison : string.Compare(MinecraftDirectory, other.MinecraftDirectory, StringComparison.Ordinal);
    }
}