using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Whether the game would let the player surf: the badge, nobody travelling with them and a Pokémon that knows Surf
/// (pret/pokeplatinum, commit 79f40c4: src/overlay005/field_control.c, Field_TileBehaviorToScript;
/// res/field/scripts/field_moves.s; docs/implementation/starting-to-surf.md).
/// </summary>
internal static class SurfRule
{
    private const int FenBadge = 3;
    private const int HasPartnerFlag = 0x961;
    private const int SurfMove = 57;

    /// <summary>Null when the saved game can't be read.</summary>
    public static bool? Read(SavedGame save)
    {
        if (save.ReadHasBadge(FenBadge) is not { } badge)
        {
            return null;
        }

        if (!badge)
        {
            return false;
        }

        if (save.ReadFlag(HasPartnerFlag) is not { } partner)
        {
            return null;
        }

        if (partner)
        {
            return false;
        }

        // The game looks at no HP: a fainted Pokémon surfs too (Party_HasMonWithMove).
        return save.ReadTeam()?.Any(pokemon => !pokemon.IsEgg && pokemon.Knows(SurfMove));
    }
}
