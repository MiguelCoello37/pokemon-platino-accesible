using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>A punching bag of the Veilstone Gym: an obstacle that also says where a hit would send it (ST-73).</summary>
internal sealed class PunchingBag : IPointOfInterest
{
    private readonly NumberedThing _thing;
    private readonly IReadOnlyList<(Heading Heading, BagReach Reach)> _moves;

    public PunchingBag(NumberedThing thing, IReadOnlyList<(Heading Heading, BagReach Reach)> moves)
    {
        _thing = thing;
        _moves = moves;
    }

    public PointKey Key => _thing.Key;

    public IReadOnlyList<Tile> Tiles => _thing.Tiles;

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => _thing.LastSteps(tile);

    public bool ReachedAcrossCounter => false;

    public WalkEnd WalkEnd => WalkEnd.FacingFromRest;

    public Tile NearestTile(Tile player) => _thing.NearestTile(player);

    public string? Name(SavedGame savedGame, string language) => _thing.Name(savedGame, language);

    public string? Say(OverworldView view, string language)
    {
        if (_thing.Say(view, language) is not { } where)
        {
            return null;
        }

        if (_moves.Count == 0)
        {
            return Messages.Text(MessageId.ItDoesntMove, language, where);
        }

        var moves = _moves
            .Select(each => Move(each.Heading, each.Reach, language))
            .Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));
        return Messages.Text(MessageId.ItMoves, language, where, moves);
    }

    private static string Move(Heading heading, BagReach reach, string language)
    {
        var goes = Messages.Text(Goes(heading), language, reach.Tiles);
        return reach.UpToTyres ? Messages.Text(MessageId.UpToTyres, language, goes) : goes;
    }

    private static MessageId Goes(Heading heading) => heading switch
    {
        Heading.Left => MessageId.GoesLeft,
        Heading.Right => MessageId.GoesRight,
        Heading.Up => MessageId.GoesUp,
        _ => MessageId.GoesDown,
    };
}
