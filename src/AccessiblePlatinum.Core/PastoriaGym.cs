using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The puzzle of the Pastoria Gym (ST-78): its ten buttons and the water they move. The tiles are the coord events of
/// the map (pret/pokeplatinum, commit 79f40c4: res/field/maps/pastoria_city_gym/events.json), and the saved game keeps
/// the water as docs/implementation/pastoria-gym.md says.
/// </summary>
internal sealed class PastoriaGym : IMapWithGround, IMapWithPoints
{
    public const uint Map = 122;

    /// <summary>Where Crasher Wake stands (events.json of the gym).</summary>
    public static readonly Tile Leader = new(13, 4);

    // The id of the persisted map features of the gym (DYNAMIC_MAP_FEATURES_PASTORIA_GYM); the buffer's first byte is
    // the water.
    private const uint GymFeaturesId = 1;

    // A button's colour is the level it leaves. The buttons of one colour are numbered from left to right and then from
    // top to bottom, and keep their number whatever the water does.
    private static readonly GymButton[] Buttons = InOrder(
        (WaterLevel.Low, 3, 34, 1), (WaterLevel.Low, 9, 14, 2), (WaterLevel.Low, 19, 22, 3), (WaterLevel.Low, 23, 31, 4),
        (WaterLevel.Middle, 10, 30, 1), (WaterLevel.Middle, 17, 9, 2), (WaterLevel.Middle, 19, 13, 3), (WaterLevel.Middle, 19, 24, 4),
        (WaterLevel.High, 3, 6, 1), (WaterLevel.High, 9, 24, 2));

    public bool Has(uint map) => map == Map;

    /// <summary>The water's level decides the way on foot, over none of the buttons that would move it; a player who surfs goes over any water.</summary>
    public bool TryReadGround(WayAsked asked, out IGround? ground)
    {
        ground = null;
        if (asked.Avatar == AvatarState.Surfing)
        {
            return true;
        }

        if (!TryReadWater(asked.View, out var water) || water is not { } level)
        {
            return false;
        }

        ground = new PastoriaGround(asked.Terrain, level, ButtonsThatMove(level));
        return true;
    }

    public IReadOnlyList<IPointOfInterest>? PointsOf(OverworldView view) => ButtonsOf(view);

    /// <summary>The buttons of the view's map: none outside the gym.</summary>
    public static IReadOnlyList<GymButton> ButtonsOf(OverworldView view) =>
        view.Map == Map ? Buttons : System.Array.Empty<GymButton>();

    /// <summary>The button on a tile of the view's map; null where there is none.</summary>
    public static GymButton? ButtonAt(OverworldView view, Tile tile) =>
        ButtonsOf(view).FirstOrDefault(each => each.Tile == tile);

    /// <summary>The tiles of the buttons that would move the water from this level.</summary>
    public static IEnumerable<Tile> ButtonsThatMove(WaterLevel level) =>
        Buttons.Where(each => each.Colour != level).Select(each => each.Tile);

    /// <summary>
    /// False when the saved game can't be read. `level` is null outside the gym, and while the saved game doesn't keep
    /// this gym's water.
    /// </summary>
    public static bool TryReadWater(OverworldView view, out WaterLevel? level)
    {
        level = null;
        if (view.Map != Map)
        {
            return true;
        }

        if (view.SavedGame.ReadMapFeatures() is not { } features)
        {
            return false;
        }

        if (features.Id == GymFeaturesId && features.Buffer[0] <= (byte)WaterLevel.High)
        {
            level = (WaterLevel)features.Buffer[0];
        }

        return true;
    }

    private static GymButton[] InOrder(params (WaterLevel Colour, int X, int Z, int Number)[] buttons) =>
        buttons.Select((each, id) => new GymButton(id, each.Colour, each.Number, new Tile(each.X, each.Z))).ToArray();
}
