using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The supported ROM versions, by game code and revision.</summary>
public static class RomVersions
{
    private static readonly Dictionary<(string GameCode, byte Revision), RomVersion> Supported = new()
    {
        // Pokémon Platinum, Spanish: game code CPUS, revision 0, read from the header of the user's ROM (2026-12-06).
        [("CPUS", 0)] = new RomVersion(MessageId.GamePlatinum, MessageId.LanguageSpanish, "es", new AddressTable()),
    };

    /// <summary>The supported version with this game code and revision; null when there is none.</summary>
    public static RomVersion? Find(string gameCode, byte revision) =>
        Supported.TryGetValue((gameCode, revision), out var version) ? version : null;
}
