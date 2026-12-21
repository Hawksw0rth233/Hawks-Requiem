using SPTarkov.Server.Core.Models.Spt.Mod;

namespace Hawks.Requiem;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "team.aminus.requiem";
    public string Name { get; init; } = "Leon Kennedy's Rsh-12 'Requiem' Revolver";
    public string Author { get; init; } = "Hawks";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("0.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.6");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/Hawksw0rth233/Hawks-Requiem";
    public string License { get; init; } = "All rights reserved";
    public bool HasPrepatcher { get; init; } = false;
}
