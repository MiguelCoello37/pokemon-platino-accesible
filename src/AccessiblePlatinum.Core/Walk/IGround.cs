namespace AccessiblePlatinum.Core;

/// <summary>What the search of a way asks of the ground it walks over: the terrain of any map, or a gym's on top of it.</summary>
internal interface IGround
{
    /// <summary>True once something of the ground couldn't be read: what it answered after isn't to be trusted.</summary>
    bool Unreadable { get; }

    /// <summary>Where the walker starts, on a tile at the height their map object has.</summary>
    Spot Start(Tile tile, bool onBridge, int height);

    /// <summary>Where a step in a heading takes the walker; null when the ground doesn't let them take it.</summary>
    Spot? Step(Spot from, Heading heading);

    /// <summary>Where a jump in a heading lands the walker; null when there is none to take.</summary>
    Spot? Jump(Spot from, Heading heading);

    /// <summary>Whether a spot is on the floor of what the way goes to: everywhere, on a ground with one floor.</summary>
    bool AtGoalsLevel(Spot spot);

    /// <summary>Whether a way can end on the next tile, whatever wall or thing is there.</summary>
    bool CanEnd(Spot from, Heading heading);
}
