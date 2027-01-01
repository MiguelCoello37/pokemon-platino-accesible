using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>How the steps from the player to a tile are said, sideways first (ST-19).</summary>
internal static class Steps
{
    /// <summary>A direction with no steps isn't said, and none at all is "here".</summary>
    public static string To(Tile tile, Tile player, string language)
    {
        var parts = new List<string>();
        var sideways = tile.X - player.X;
        var ahead = tile.Z - player.Z;
        if (sideways != 0)
        {
            parts.Add(Messages.Text(sideways < 0 ? MessageId.StepsLeft : MessageId.StepsRight, language, Math.Abs(sideways)));
        }

        if (ahead != 0)
        {
            parts.Add(Messages.Text(ahead < 0 ? MessageId.StepsUp : MessageId.StepsDown, language, Math.Abs(ahead)));
        }

        return parts.Count == 0
            ? Messages.Text(MessageId.Here, language)
            : parts.Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));
    }
}
