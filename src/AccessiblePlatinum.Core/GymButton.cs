using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>A button on the floor of the Pastoria Gym (glossary: gym button): a place of the gym, stepped on.</summary>
internal sealed class GymButton : IPointOfInterest
{
    private readonly int _number;

    public GymButton(int id, WaterLevel colour, int number, Tile tile)
    {
        Key = new PointKey(PointKind.GymButton, id);
        Colour = colour;
        _number = number;
        Tile = tile;
        Tiles = new[] { tile };
    }

    /// <summary>The level the button takes the water to.</summary>
    public WaterLevel Colour { get; }

    public Tile Tile { get; }

    /// <summary>The colour's name, with no number: what is said of the button that moved the water.</summary>
    public MessageId ColourName => Colour switch
    {
        WaterLevel.Low => MessageId.OrangeButton,
        WaterLevel.Middle => MessageId.GreenButton,
        _ => MessageId.BlueButton,
    };

    /// <summary>The words of the level the button leaves.</summary>
    public MessageId LevelName => Colour switch
    {
        WaterLevel.Low => MessageId.LowWater,
        WaterLevel.Middle => MessageId.MiddleWater,
        _ => MessageId.HighWater,
    };

    public PointKey Key { get; }

    public IReadOnlyList<Tile> Tiles { get; }

    public IReadOnlyCollection<Heading> LastSteps(Tile tile) => Headings.All;

    public bool ReachedAcrossCounter => false;

    public WalkEnd WalkEnd => WalkEnd.On;

    public Tile NearestTile(Tile player) => Tile;

    public string? Name(SavedGame savedGame, string language) => NumberedThing.Named(ColourName, _number, language);

    public string? Say(OverworldView view, string language) =>
        Messages.Text(MessageId.Joined, language, NumberedThing.Named(ColourName, _number, language), Steps.To(Tile, view.Player, language));
}
