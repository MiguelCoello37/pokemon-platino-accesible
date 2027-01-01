using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What a person is called when the game doesn't say it in the map's data: their looks, or their name in the saved game.</summary>
internal readonly record struct PersonCall(LooksKind Kind, int Species, PersonNameId Name);

/// <summary>A person of the map, or a Pokémon walking on it: where they stand, which way they look, and what they are called.</summary>
internal sealed class Person : IPointOfInterest
{
    private readonly PersonCall _call;
    private readonly int? _number;
    private readonly int _facing;
    private readonly Tile _tile;
    private readonly PersonSentence _sentence;

    public Person(int localId, PersonCall call, int? number, Tile tile, int facing, PersonSentence sentence)
    {
        Key = new PointKey(PointKind.Person, localId);
        _call = call;
        _number = number;
        _tile = tile;
        _facing = facing;
        _sentence = sentence;
    }

    public PointKey Key { get; }

    public IReadOnlyList<Tile> Tiles => new[] { _tile };

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => Headings.All;

    public bool ReachedAcrossCounter => true;

    public WalkEnd WalkEnd => WalkEnd.Facing;

    public Tile NearestTile(Tile player) => _tile;

    public string? Name(SavedGame savedGame, string language) => _sentence.NameOf(_call, _number, savedGame, language);

    public string? Say(OverworldView view, string language) => _sentence.Of(_call, _number, _tile, _facing, view.SavedGame, view.Player, language);
}
