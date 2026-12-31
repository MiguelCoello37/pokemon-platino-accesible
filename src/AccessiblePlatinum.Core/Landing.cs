namespace AccessiblePlatinum.Core;

/// <summary>
/// The task the game runs to take a surfing player ashore, expected of each push that goes there. Nothing tells it from a
/// battle or an event on its first frame but the tile the player takes on the next one (plan core/st-83, D2; traced,
/// docs/implementation/surfing.md): one more frame of it, and the tile is the shore's.
/// </summary>
internal sealed class Landing : Takeover
{
    // Busy frames: the player takes the shore's tile after 1, and the task is over after 15 (traced); the rest is margin.
    private const int FramesBeforeTheShore = 4;
    private const int MostFrames = 60;

    private Tile? _shore;
    private int _frames;

    public override WalkFrame? OnPush(WalkPush push)
    {
        _shore = push.Kind == MoveKind.Ashore ? push.Target : null;
        _frames = 0;
        return null;
    }

    public override WalkFrame? OnTaken(OverworldView? view)
    {
        if (_shore is null || view is null)
        {
            return null;
        }

        if (view.ReadMapObjects() is not { } objects || MapObjects.Player(objects) is not { } player)
        {
            return WalkAction.Unreadable;
        }

        _frames++;
        return _frames <= FramesBeforeTheShore || (player.Tile == _shore && _frames <= MostFrames) ? WalkAction.KeepPushing : null;
    }
}
