namespace AccessiblePlatinum.Core;

/// <summary>
/// The lifts of a map as a walk minds them (plans core/st-91 and core/st-92, section 2; core/st-95): the one the character
/// has stepped on and waits for, and the one that carries them. On a map with none it has nothing to say.
/// </summary>
internal sealed class LiftWatch : Takeover
{
    // Busy frames a lift may take to move once its task has started: 1 traced in Iron Island's cave; the rest is margin.
    private const int MostFramesToMove = 4;

    private readonly MapsWithRules _maps;
    private readonly string _language;
    private uint? _bits;
    private int _busyFrames;

    // Where the character was in the last free frame; null at the start of a walk and after a ride.
    private Tile? _tile;

    // The character has stepped on a lift that is about to carry them: until it does, memory looks as after a ride.
    private bool _boarding;
    private LiftRide? _ride;

    public LiftWatch(MapsWithRules maps, string language)
    {
        _maps = maps;
        _language = language;
    }

    public override WalkFrame? OnFree(OverworldView view)
    {
        _busyFrames = 0;
        _bits = null;
        if (_maps.Of<IMapWithLifts>(view.Map) is not { } map)
        {
            return null;
        }

        if (!map.TryReadBits(view, out var bits))
        {
            return WalkAction.Unreadable;
        }

        _bits = bits;
        if (PlayerIn(view) is not { } player)
        {
            return null;
        }

        // Not where the walk starts nor where a ride has left them: that lift has already moved.
        _boarding = player.Tile == _tile ? _boarding : _tile is not null && RestsAt(view, player);
        _tile = player.Tile;
        return _boarding ? WalkAction.HoldNothing : null;
    }

    public override WalkFrame? OnTaken(OverworldView? view)
    {
        if (view is null)
        {
            return null;
        }

        if (PlayerIn(view) is not { } player)
        {
            // With no ride the task may be the map's exit, with the map already going from memory.
            return _ride is null ? null : WalkAction.Unreadable;
        }

        string? says = null;
        if (_ride is null)
        {
            _ride = Started(view, player);
            if (_ride is null)
            {
                return IsAboutToMove(view, player) ? WalkAction.HoldNothing : null;
            }

            says = WaySentence.Announcing(_ride.Ride, _language);
        }

        return _ride.CanStillBe(FloorTile.Of(player)) ? new WalkFrame(WalkAction.Carried, says) : null;
    }

    public override WalkFrame? OnGivenBack(OverworldView view)
    {
        if (_ride is null)
        {
            return null;
        }

        // Up or down the tile is the same, and the way isn't.
        _ride = null;
        _boarding = false;
        _tile = null;
        return WalkAction.LookAgain;
    }

    private static MapObjectRecord? PlayerIn(OverworldView view) =>
        view.ReadMapObjects() is { } objects ? MapObjects.Player(objects) : null;

    private bool RestsAt(OverworldView view, MapObjectRecord player) =>
        _bits is { } bits && TryRead(view, out var lifts) && lifts.LiftAt(FloorTile.Of(player), bits) is not null;

    // Some lifts move one frame after their task starts.
    private bool IsAboutToMove(OverworldView view, MapObjectRecord player) =>
        ++_busyFrames <= MostFramesToMove && RestsAt(view, player);

    // The ride of the lift that has moved since the last free frame with the player on it; null when the task is something
    // else, or the lifts can't be read.
    private LiftRide? Started(OverworldView view, MapObjectRecord player) =>
        _bits is { } before && TryRead(view, out var lifts) && lifts.LiftMoved(FloorTile.Of(player), before) is { } lift
            ? new LiftRide(lift, lifts.Bits)
            : null;

    private bool TryRead(OverworldView view, out LiftSet lifts)
    {
        lifts = null!;
        return _maps.Of<IMapWithLifts>(view.Map)?.TryRead(view, out lifts) ?? false;
    }
}
