using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

internal enum LooksKind
{
    /// <summary>Anything but a person or a Pokémon: signs, balls, rocks, soil, doors, the player's own looks.</summary>
    Thing,
    Pokemon,
    Person,
    Rival,
}

/// <summary>What a map object looks like, as far as saying who it is goes: the species of a Pokémon or the name of a person.</summary>
internal readonly record struct Looks(LooksKind Kind, int Species, PersonNameId Name, bool KnownAnywhere)
{
    private const int RivalLooks = 148;
    private const int PlayerMLooks = 0;
    private const int PlayerFLooks = 97;
    private const int RowanLooks = 99;
    private const int PokeBallLooks = 87;
    private const int MomLooks = 140;

    // The people the player knows from the start of the game are named wherever they are (plan core/st-35, D2).
    private static readonly HashSet<int> Known = new() { PlayerMLooks, PlayerFLooks, RowanLooks, MomLooks };

    // Pokémon walking on the map, by species number (pret/pokeplatinum, generated/object_events_gfx.txt).
    private static readonly Dictionary<int, int> SpeciesOfLooks = new()
    {
        [71] = 25,
        [72] = 35,
        [73] = 39,
        [74] = 54,
        [78] = 255,
        [79] = 300,
        [151] = 480,
        [152] = 481,
        [153] = 482,
        [154] = 483,
        [155] = 484,
        [156] = 493,
        [157] = 491,
        [158] = 492,
        [159] = 488,
        [160] = 487,
        [161] = 485,
        [173] = 396,
        [184] = 486,
        [185] = 425,
        [195] = 129,
        [204] = 417,
        [205] = 285,
        [206] = 427,
        [207] = 440,
        [208] = 66,
        [220] = 387,
        [221] = 388,
        [222] = 389,
        [223] = 390,
        [224] = 391,
        [225] = 392,
        [226] = 393,
        [227] = 394,
        [228] = 395,
        [229] = 453,
        [230] = 487,
        [236] = 25,
        [237] = 479,
        [238] = 479,
        [239] = 479,
        [240] = 479,
        [241] = 479,
        [264] = 481,
        [265] = 480,
        [266] = 481,
        [267] = 482,
    };

    // Not a person (plan core/st-35, D3): the dummy and unknown ids, the berry soil and sprout, the signs, balls and rocks,
    // doors, paintings, the unused furniture, the invisible, and every looks of the player (the assistant's are two of them).
    private static readonly int[] ThingIds =
    {
        21, 57, 58, 61, 66, 67, 75, 76, 77, 80, 84, 85, 86, 87, 91, 92, 93, 94, 95, 96, 98, 100, 117, 118, 119, 146, 147, 162,
        174, 182, 183, 190, 191, 192, 202, 203, 209, 243, 244, 245, 246, 247, 250, 251, 262, 4096, 8192, 65535,
    };

    private static readonly (int First, int Last)[] ThingRanges =
    {
        (101, 116), (176, 181), (186, 189), (196, 201), (210, 212), (252, 261), (263, 263), (268, 275),
    };

    /// <summary>The Poké Ball lying on the ground: line 88 of generated/object_events_gfx.txt, id 87 (pret/pokeplatinum, commit 79f40c4; plan core/st-36).</summary>
    public static bool IsPokeBall(int graphicsId) => graphicsId == PokeBallLooks;

    public static Looks Of(int graphicsId)
    {
        if (SpeciesOfLooks.TryGetValue(graphicsId, out var species))
        {
            return new Looks(LooksKind.Pokemon, species, PersonNameId.Person, false);
        }

        if (graphicsId == RivalLooks)
        {
            return new Looks(LooksKind.Rival, 0, PersonNameId.Person, true);
        }

        if (ThingIds.Contains(graphicsId) || ThingRanges.Any(range => graphicsId >= range.First && graphicsId <= range.Last))
        {
            return new Looks(LooksKind.Thing, 0, PersonNameId.Person, false);
        }

        var name = PersonLooks.Names.TryGetValue(graphicsId, out var reviewed) ? reviewed : PersonNameId.Person;
        return new Looks(LooksKind.Person, 0, name, Known.Contains(graphicsId));
    }
}
