namespace AccessiblePlatinum.Core;

/// <summary>What a map object that is neither a person nor a Pokémon is, by its looks. Who a person is: <see cref="Looks"/>.</summary>
internal static class ObjectLooks
{
    private const int PokeBallLooks = 87;
    private const int InnerDoorLooks = 202;
    private const int RockToPushLooks = 84;
    private const int RockToBreakLooks = 85;
    private const int TreeToCutLooks = 86;

    /// <summary>The wording of the obstacle with these looks, null for any other: ids 84 to 86 of generated/object_events_gfx.txt (pret/pokeplatinum, commit 79f40c4), the rock to break also traced (docs/implementation/map-objects.md).</summary>
    public static MessageId? ObstacleName(int graphicsId) => graphicsId switch
    {
        RockToPushLooks => MessageId.RockToPush,
        RockToBreakLooks => MessageId.RockToBreak,
        TreeToCutLooks => MessageId.TreeToCut,
        _ => null,
    };

    /// <summary>The wording of a map object the player examines with these looks, null for any other: the briefcase, air vent, book, mossy and icy rock, inner door, cave painting and painting remains of generated/object_events_gfx.txt (pret/pokeplatinum, commit 79f40c4; plan core/st-82).</summary>
    public static MessageId? ExaminedName(int graphicsId) => graphicsId switch
    {
        174 => MessageId.Briefcase,
        182 => MessageId.AirVent,
        183 => MessageId.Book,
        190 => MessageId.MossyRock,
        191 => MessageId.IcyRock,
        InnerDoorLooks => MessageId.InnerDoor,
        203 => MessageId.CavePainting,
        250 or 251 => MessageId.PaintingRemains,
        _ => null,
    };

    /// <summary>Whether these looks are a leaf of a locked door, which may be several objects side by side.</summary>
    public static bool IsInnerDoor(int graphicsId) => graphicsId == InnerDoorLooks;

    /// <summary>The Poké Ball lying on the ground: line 88 of generated/object_events_gfx.txt, id 87 (pret/pokeplatinum, commit 79f40c4; plan core/st-36).</summary>
    public static bool IsPokeBall(int graphicsId) => graphicsId == PokeBallLooks;
}
