using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>An emulator that starts nothing: records the ROMs it was started with; can be missing, outdated or fail.</summary>
public sealed class FakeEmulator : IEmulator
{
    public string Folder => "BizHawk";

    public string RequiredVersion => "2.11.1";

    public string? FoundVersion { get; set; } = "2.11.1";

    public bool CanStart { get; set; } = true;

    public List<string> StartedWith { get; } = new();

    public string? FindVersion() => FoundVersion;

    public bool TryStart(string romPath)
    {
        StartedWith.Add(romPath);
        return CanStart;
    }
}
