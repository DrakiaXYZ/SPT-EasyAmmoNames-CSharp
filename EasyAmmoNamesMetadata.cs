using SPTarkov.Server.Core.Models.Spt.Mod;

namespace EasyAmmoNames;

public record EasyAmmoNamesMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "mcdewgle.easyammonames";
    public string Name { get; init; } = "Easy Ammo Names";
    public string Author { get; init; } = "McDewgle";
    public List<string>? Contributors { get; init; } = new() { "DrakiaXYZ" };
    public SemanticVersioning.Version Version { get; init; } = new("2.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public bool? IsBundleMod { get; init; }
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; }
}