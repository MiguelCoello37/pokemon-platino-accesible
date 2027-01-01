using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The blue tile of a Hearthome Gym trainer room, a place of the room (ST-71): it says where it is from afar, and its
/// mark only when the player stands on it.
/// </summary>
internal sealed class BlueTile : IPointOfInterest
{
    public BlueTile(Tile tile, GymMark mark)
    {
        Tile = tile;
        Tiles = new[] { tile };
        Mark = mark;
    }

    public Tile Tile { get; }

    public GymMark Mark { get; }

    public PointKey Key => new(PointKind.BlueTile, 0);

    public IReadOnlyList<Tile> Tiles { get; }

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => Headings.All;

    public bool ReachedAcrossCounter => false;

    public WalkEnd WalkEnd => WalkEnd.On;

    public Tile NearestTile(Tile player) => Tile;

    public string? Name(SavedGame savedGame, string language) => Messages.Text(MessageId.BlueTile, language);

    public string? Say(OverworldView view, string language)
    {
        var name = Messages.Text(MessageId.BlueTile, language);
        var steps = Steps.To(Tile, view.Player, language);
        var named = view.Player == Tile ? Messages.Text(MessageId.Joined, language, name, Messages.Text(HearthomeGym.Word(Mark), language)) : name;
        return Messages.Text(MessageId.Joined, language, named, steps);
    }
}
