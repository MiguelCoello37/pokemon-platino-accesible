using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What V says in the Pastoria Gym (ST-79): the button to step on next, worked out at each press from the gym as it is.
/// It keeps nothing between presses and never changes what is selected.
/// </summary>
internal sealed class PastoriaHint : IGymHint
{
    private readonly WayOfMap _ways;
    private readonly Func<bool> _waterMoving;
    private readonly string _language;

    public PastoriaHint(WayOfMap ways, Func<bool> waterMoving, string language)
    {
        _ways = ways;
        _waterMoving = waterMoving;
        _language = language;
    }

    public uint Map => PastoriaGym.Map;

    public string Sentence(OverworldView view)
    {
        if (!PastoriaGym.TryReadWater(view, out var water) || water is not { } level)
        {
            return Text(MessageId.MemoryUnreadable);
        }

        // The water begins to move some frames after the step, and until then the level is the old one.
        if (_waterMoving() || (PastoriaGym.ButtonAt(view, view.Player) is { } on && on.Colour != level))
        {
            return Text(MessageId.NotNow);
        }

        if (!_ways.TryReadStanding(view, out var standing))
        {
            return Text(MessageId.MemoryUnreadable);
        }

        var pool = new PoolFloor(at => new PastoriaGround(standing.Terrain, at), PastoriaGym.ButtonsOf(view), PastoriaGym.Leader,
            standing.Shut, view.Player, standing.PlayerOnBridge, standing.PlayerHeight);
        if (PastoriaWay.Next(pool, level) is not { } found)
        {
            return Text(MessageId.MemoryUnreadable);
        }

        if (found.Open)
        {
            return Text(MessageId.MaleLeaderInReach);
        }

        return found.Button is { } button
            ? Messages.Text(MessageId.ButtonHint, _language, button.Name(view.SavedGame, _language)!)
            : Text(MessageId.NotNow);
    }

    private string Text(MessageId message) => Messages.Text(message, _language);
}
